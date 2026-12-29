using System;
using System.Collections;
using System.Data;
using System.IO;
using Kesco.Lib.Web.DBManager;
using V2 = Kesco.Lib.Web.DataObjectModel.Business.V2;
using V3 = Kesco.Lib.Web.DataObjectModel.Web.V3;


namespace Trade
{
	public partial class Claim: V3.DocPage
	{
		
		protected V2.Docs.SCH.Claim clm;

		private V3.PersonsDgvSklad pds = null;

		#region Override

		protected override void RemoveBaseDoc( string _document, string _field )
		{
			base.RemoveBaseDoc( _document, _field );
			if( _field.Equals( clm.SchetPredField._ID ) )
			{
				RemovePlatezhkiBySchet( _document );
				V3CS_RefreshSchetPredData();
			}
		}


		protected override void RefreshViewBaseDocs()
		{
			base.RefreshViewBaseDocs();

			V3CS_RefreshSchetPredData();
			V3CS_RefreshPlatezhkiData();
		}


		protected override void CreateDoc(ref V2.Docs.Doc doc)
		{
			doc = clm = new V2.Docs.SCH.Claim(EntityID.ToString());
			clm.LongLiver=true;
		}

		protected override bool CopyDataFrom(string _doc)
		{
			clm.FillFromDoc(_doc);
			return true;
		}

		protected override void V3_Init()
		{
			Dogovor.AdvIcons = true;

			base.V3_Init ();
			if (!postRequest)
			{
				if (DocEditable&&!IsPrintVersion)
					V3CS_SetFocus("DocNumber");


				DateProvodki.ReadOnly=
				Currency.ReadOnly=
				Zayavitel.ReadOnly=
				ZayavitelRS.ReadOnly=
				ZayavitelEml.ReadOnly=
				Narushitel.ReadOnly=
				NarushitelEml.ReadOnly=
				Dogovor.ReadOnly = Prilozhenie.ReadOnly =
				SchetPred.ReadOnly = Platezhki.ReadOnly = !DocEditable;
			}

			if (clm.New) ctrlAfterNumber = DocDate;

			//Дата документа
			DocDate.Binder = new V3.Binder(clm, "_Date");
			DocDate.V3EV_Changed+=new V3.ChangedEventHandler(DateDoc_V3EV_Changed);
			DocDate.Validator= new V3.RequiredValidator();
			DocName.NextControl=Zayavitel;

			//Дата проводки
			DateProvodki.Binder = new V3.Binder(clm, "_DateProvodki");
            DateProvodki.V3EV_Changed += new V3.ChangedEventHandler(DateProvodki_V3EV_Changed);
            DateProvodki.PreRender += new EventHandler(DateProvodki_PreRender);
			if (clm.DateProvodkiField.IsRequired) DateProvodki.Validator= new V3.RequiredValidator();


			//Валюта
			Currency.Binder = new V3.Binder(clm, "_Currency");
			Currency.V3EV_Changed+=new V3.ChangedEventHandler(Currency_V3EV_Changed);
			if (clm.CurrencyField.IsRequired) Currency.Validator= new V3.RequiredValidator();
			if (!postRequest) V2.Resources.Currency.FillItems(Currency.Items);

			//Заявитель
			Zayavitel.Binder= new V3.Binder(clm, "_Zayavitel");
			if (clm.ZayavitelField.IsRequired)		Zayavitel.Validator= new V3.RequiredValidator();
			Zayavitel.DataSource.Check.Value = V2.Persons.CheckType.Checked;
			Zayavitel.DataSource.Check.Enabled =  Zayavitel.DataSource.Check.Fixed=true;
			Zayavitel.WeakList =clm._Persons;
			Zayavitel.PreRender += new EventHandler(Zayavitel_PreRender);
			Zayavitel.V3EV_BeforeSearch+=new EventHandler(Person_V3EV_BeforeSearch);
			Zayavitel.V3EV_Changed+=new V3.ChangedEventHandler(Zayavitel_V3EV_Changed);
			Zayavitel.NextControl=ZayavitelRS;

			// Р/С заявителя
			ZayavitelRS.Binder= new V3.Binder(clm, "_ZayavitelRS");
			if (clm.ZayavitelRSField.IsRequired)	ZayavitelRS.Validator= new V3.RequiredValidator();
			
			ZayavitelRS.DataSource.Type.Add( V2.Persons.SkladType._RS );
			ZayavitelRS.DataSource.Type.Add( V2.Persons.SkladType._VS );
			ZayavitelRS.DataSource.Type.Add( V2.Persons.SkladType._VSTranzit );
			ZayavitelRS.DataSource.Type.Add( V2.Persons.SkladType._VSTekusch );
			ZayavitelRS.DataSource.Type.Add( V2.Persons.SkladType._SpecialCS );
			ZayavitelRS.DataSource.Type.Enabled=ZayavitelRS.DataSource.Type.Fixed=true;
			
			ZayavitelRS.PreRender += new EventHandler(ZayavitelRS_PreRender);
			ZayavitelRS.V3EV_BeforeSearch+=new EventHandler(ZayavitelRS_V3EV_BeforeSearch);
			ZayavitelRS.NextControl=ZayavitelEml;

			ZayavitelEml.Binder= new V3.Binder(clm, "_ZayavitelEml");
			if (clm.ZayavitelEmlField.IsRequired)	ZayavitelEml.Validator= new V3.RequiredValidator();
			ZayavitelEml.PreRender += new EventHandler(ZayavitelEml_PreRender);
			ZayavitelEml.V3EV_BeforeSearch+=new EventHandler(ZayavitelEml_V3EV_BeforeSearch);
			ZayavitelEml.NextControl=Narushitel;

			//Нарушитель
			Narushitel.Binder= new V3.Binder(clm, "_Narushitel");
			if (clm.NarushitelField.IsRequired)		Narushitel.Validator= new V3.RequiredValidator();
			Narushitel.DataSource.Check.Value = V2.Persons.CheckType.Checked;
			Narushitel.DataSource.Check.Enabled =  Narushitel.DataSource.Check.Fixed=true;
			Narushitel.WeakList =clm._Persons;
			Narushitel.PreRender += new EventHandler(Narushitel_PreRender);
			Narushitel.V3EV_BeforeSearch+=new EventHandler(Person_V3EV_BeforeSearch);
			Narushitel.V3EV_Changed += new V3.ChangedEventHandler(Narushitel_V3EV_Changed);
			Narushitel.NextControl=NarushitelEml;

			NarushitelEml.Binder= new V3.Binder(clm, "_NarushitelEml");
			if (clm.NarushitelEmlField.IsRequired)	NarushitelEml.Validator= new V3.RequiredValidator();
			NarushitelEml.DataSource.Type.Value=V2.Persons.PersonTypes.NP;
			NarushitelEml.DataSource.Type.Enabled=NarushitelEml.DataSource.Type.Fixed=true;
			NarushitelEml.PreRender += new EventHandler(NarushitelEml_PreRender);
			NarushitelEml.V3EV_BeforeSearch+=new EventHandler(NarushitelEml_V3EV_BeforeSearch);
			NarushitelEml.NextControl=Dogovor;

			//Договор
			Dogovor.Binder = new V3.Binder(clm, "_Dogovor");
			if (clm.DogovorField.IsRequired)		Dogovor.Validator= new V3.RequiredValidator();
			SetBaseDocTypes( Dogovor, clm.DogovorField._ID );
			Dogovor.PreRender += new EventHandler(Dogovor_PreRender);
			Dogovor.V3EV_BeforeSearch += new EventHandler(Dogovor_V3EV_BeforeSearch);
			Dogovor.V3EV_Changed+=new V3.ChangedEventHandler(Dogovor_V3EV_Changed);
			Dogovor.NextControl=Prilozhenie;

			//Приложение
			Prilozhenie.Binder = new V3.Binder(clm, "_Prilozhenie");
			if (clm.PrilozhenieField.IsRequired)	Prilozhenie.Validator= new V3.RequiredValidator();
			SetBaseDocTypes( Prilozhenie, clm.PrilozhenieField._ID );
			Prilozhenie.PreRender += new EventHandler(Prilozhenie_PreRender);
			Prilozhenie.V3EV_BeforeSearch += new EventHandler(Prilozhenie_V3EV_BeforeSearch);
			Prilozhenie.V3EV_Changed += new V3.ChangedEventHandler(Prilozhenie_V3EV_Changed);
			Prilozhenie.NextControl = SchetPred;

			// Счета и платежные документы
			SetBaseDocTypes( SchetPred, clm.SchetPredField._ID );
			SchetPred.V3EV_BeforeSearch += new EventHandler( SchetPred_V3EV_BeforeSearch );
			SchetPred.V3EV_Changed += new V3.ChangedEventHandler( SchetPred_V3EV_Changed );
			SchetPred.NextControl = Platezhki;

			SetBaseDocTypes( Platezhki, clm.PlatezhkiField._ID );
			Platezhki.V3EV_BeforeSearch += new EventHandler( Platezhki_V3EV_BeforeSearch );
			Platezhki.V3EV_Changed += new V3.ChangedEventHandler( Platezhki_V3EV_Changed );
			Platezhki.NextControl = DocDescription;

			pds = new V3.PersonsDgvSklad(Dogovor,Prilozhenie,Currency,Zayavitel,Narushitel,ZayavitelRS,null);
			pds.Swap+=new EventHandler(pds_Swap);
			pds.Person1_Changed+=new V3.ChangedEventHandler(pds_Person1_Changed);
			pds.Person2_Changed+=new V3.ChangedEventHandler(pds_Person2_Changed);
			//---------------------------------------------------------------------------------
			if (!postRequest && clm.New)
			{
				clm._Date=Kesco.Lib.Web.ConvertExtention.Convert.DateTime2Str(DateTime.Today);

				if(_currentperson.Length>0)
				{
					if (docdir==V3.DocDirs.Out && clm._Zayavitel.Length==0)
					{
						clm._Zayavitel=_currentperson;
						ZayavitelEml.TryFindSingleValue();
					}

					if (docdir==V3.DocDirs.In && clm._Narushitel.Length==0)
					{
						clm._Narushitel=_currentperson;
						NarushitelEml.TryFindSingleValue();
					}
				}
			}

			if (!postRequest && !clm.New && clm.DataUnavailable )
			{
				System.Collections.Specialized.StringCollection bDocs = clm.GetBaseDocs(Kesco.Lib.Web.DocTypes.DocType._Dogovor, true);
				if (bDocs.Count == 1)
				{
					clm._Dogovor =  bDocs[0];
					V2.Docs.Dogovora.Dogovor dgv = new V2.Docs.Dogovora.Dogovor(clm._Dogovor);
					clm._Currency = dgv._Valyuta;
					Dogovor_InfoSet();
				}

				bDocs = clm.GetBaseDocs(Kesco.Lib.Web.DocTypes.DocType._DogovorPrilozhenie, true);
				if (bDocs.Count == 1)
				{
					clm._Prilozhenie = bDocs[0];
					Prilozhenie_InfoSet();
				}
			}
		}

        void DateProvodki_PreRender(object sender, EventArgs e)
        {
           
        }

        void DateProvodki_V3EV_Changed(V3.KescoControl sender, V3.ChangedEventArgs e)
        {
            
        }


		protected override void V3_ProcessClientCommand(string name)
		{
			switch(name)
			{
				case "CheckEditorLng": CheckEditorLng();	break;
				case "TextPreview": TextPreview();	break;
				case "TextEditor": TextEditor(ElCmd.HasAttribute("arg0")?ElCmd.GetAttribute("arg0"):null);break;
				case "EditPosition": EditPosition(
										 ElCmd.GetAttribute("arg0"),	//КодПозиции
										 ElCmd.HasAttribute("arg1")?ElCmd.GetAttribute("arg1"):null //dialogResult
										 );break;
				default: base.V3_ProcessClientCommand (name); break;
			}
		}

		#endregion

		#region TextEditor

		void CheckEditorLng()
		{

			if (clm.New)
			{
				JS.Write("alert('Для того чтобы открыть редактор текста необходимо сначала сохранить документ!');");
				return;
			}

			bool fl=false;


			if (clm._Narushitel.Length>0 && !clm.Narushitel.Unavailable && clm._HTMLText.Length==0) fl=true;


			if (fl)
			{
				if (clm.Narushitel._Area.Length>0&&clm.Narushitel.NotRusResident)
					JS.Write(@"if(confirm('Исполнитель не является резидентом России.\nАвтоматическая генерация текста акта реализована только на русском языке!\nОткрыть текствый редактор?'))");
			}
			JS.Write("doSrvCmd('TextEditor');");


		}

		void TextEditor(string dialogResult)
		{
			if(dialogResult==null)
			{

				ChannelWrite();

				JS.Write("doSrvCmd('TextEditor',Kesco.windowShowModalDialog('editor.aspx?id={0}&type={1}',null,{2}));",
					clm._ID,
					clm._Type,
					AddJSArg(new V3.DialogWindowFeatures(775,600,true,true).ToString()));
				return;
			}

			if(dialogResult.Equals("1"))
			{
				ChannelRead();
			}

//			V3CS_RefreshInfoText();

			ChannelClose();	//очищаем, чтоб не гонять туда-сюда
//			V3CS_RefreshChange();


		}

		void TextPreview()
		{

			JS.Write("Kesco.windowOpen('dhch.ashx?id="+clm._ID+"','_blank','status=no,toolbar=no,menubar=no,location=no,resizable=yes,scrollbars=yes');");

		}

		protected override void RenderMenuButtons(TextWriter w)
		{
			base.RenderMenuButtons (w);
			RenderTextButton(w);
			if (!IsInDocView&&DocEditable&&!clm.DataUnavailable) RenderPreviewButton(w);

		}

		void RenderTextButton(System.IO.TextWriter w)
		{
			if (IsPrintVersion) return;

			if (!DocEditable)
				RenderPreviewButton(w);
			else
				w.Write("<input type='button' style='BACKGROUND: url(/Styles/file.gif) buttonface no-repeat left center; HEIGHT: 25px' id='btTextEditor' value='  " + CMD_EditText + "' onclick=\"if(document.activeElement==this) doSrvCmd('CheckEditorLng');\">");

		}

		void RenderPreviewButton(System.IO.TextWriter w)
		{
			w.Write("<input type='button' style='BACKGROUND: url(/Styles/preview.gif) buttonface no-repeat left center; HEIGHT: 25px' id='btTextPreview' value='  " + CMD_ShowText + "' onclick=\"if(document.activeElement==this) doSrvCmd('TextPreview');\">");
		}


		#endregion
		void EditPosition(string _pos, string dialogResult)
		{
			if (clm._Date.Length==0)
			{
				DocDate.SetFocus();
				V3CS_Alert("Не указана дата претензии.");
				return;
			}

			bool UE;
			CheckFieldDogovorUE(out UE);

			if (clm._Currency.Length==0&&!UE)
			{
				Currency.SetFocus();
				V3CS_Alert("Не указана валюта претензии.");
				return;
			}

			if (clm._Zayavitel.Length==0)
			{
				Zayavitel.SetFocus();
				V3CS_Alert("Не указан заявитель.");
				return;
			}
			if (clm._Narushitel.Length==0)
			{
				Narushitel.SetFocus();
				V3CS_Alert("Не указан нарушитель.");
				return;
			}
			if(_pos.Length==0)
			{
				_pos=Kesco.Lib.Web.Entities.Entity.GetNewID();
				V2.Docs.SCH.Claim.Position pos = new V2.Docs.SCH.Claim.Position(_pos);
				pos.LongLiver=true;
				pos._CLM=clm._ID;
				pos._Resource="";
				pos._ResourceText="";
				pos._Kolichestvo="";
				pos._Unit="";
				pos._CostOutNDS="";
				pos._SummaOutNDS="";
				pos._Order=(clm.MaxOrder+1).ToString();
			}

			if(dialogResult==null)
			{
				ChannelWrite();

				JS.Write("doSrvCmd('EditPosition','{0}',Kesco.windowShowModalDialog('ClaimPosition.aspx?id={0}&ue="+ ((UE)?"1":"0") + "',null,{1}));",
					_pos,
					AddJSArg(new V3.DialogWindowFeatures(550,250,true,true).ToString()));

				return;
			}

			if(dialogResult.Equals("1"))
			{
				ChannelRead();
				V3CS_RefreshPositions();
				if( clm.New && clm._Positions.Length > 0 )
				{
					OpenInDocView = false;
					Save();
				}
			}

			ChannelClose();	//очищаем, чтоб не гонять туда-сюда
		}

	    protected override void CheckBeforeSave(Hashtable ht)
	    {
            if (clm.DateProvodkiField.IsRequired && clm._DateProvodki.Length == 0) { ht.Add("X0", new V3.OnCheckNotification("Не указана дата проводки претензии.", true)); DateProvodki.SetFocus(); return; }

	    }

	
		#region UE

		void CheckFieldDogovorUE(out bool UE)
		{
			UE=false;

			if (clm._Dogovor.Length>0&&!clm.Dogovor.Unavailable&&!clm.Dogovor.DataUnavailable)
			{
				V2.Docs.Doc dc=new V2.Docs.Doc(clm._Dogovor);
				if (dc.Type.ChildOf(Kesco.Lib.Web.DocTypes.DocType._Dogovor))
				{

					if (clm._Prilozhenie.Length>0&&!clm.Prilozhenie.Unavailable&&!clm.Prilozhenie.DataUnavailable)
						UE=clm.Prilozhenie.UE;
					else
						UE=clm.Dogovor.UE;

					Currency.ReadOnly=UE;
				}
				else
					Currency.ReadOnly=UE;
			}
			else
				Currency.ReadOnly=UE;


			if (!DocEditable) Currency.ReadOnly=true;
		}

		#endregion

		#region Render

		void V3CS_RefreshPositions()
		{
			System.IO.StringWriter w = new System.IO.StringWriter();
			RenderPositions(w);
			JS.Write("document.getElementById('Positions').innerHTML={0};",AddJSArg(w.ToString()));
		}

		protected void RenderPositions(System.IO.TextWriter w)
		{
			V2.Docs.SCH.Claim.Position[] positions = clm.Positions;
			
			System.Globalization.NumberFormatInfo nfiDouble = (System.Globalization.NumberFormatInfo)System.Globalization.NumberFormatInfo.CurrentInfo.Clone();
			nfiDouble.CurrencySymbol="";
			nfiDouble.CurrencyDecimalDigits=0;


			bool fl=false;
			string err="";

			int minScale = clm.CurrencyScale, maxScale = 4;

			bool UE;
			CheckFieldDogovorUE(out UE);


			w.Write(@"
<table class='grid8' width='100%' cellpadding=0 cellspacing=0 border=1 style='border-collapse:collapse;border-color:darkgray'>");
			w.Write("<tr");

			if (clm.PositionField.IsRequired&&positions.Length==0&&!IsPrintVersion)
				w.Write(" style='background-color:#{0:x}{1:x}{2:x};'",V3.KescoControl.EmergencyColor.R,V3.KescoControl.EmergencyColor.G,V3.KescoControl.EmergencyColor.B);

			w.Write(">");
			if(!IsPrintVersion&&_return.Length>0)
				w.Write(@"<td style=""WIDTH:16px"" align=""center"">&nbsp;</td>");

			if(!IsPrintVersion&&DocEditable)
				w.Write(@"
				<td style=""WIDTH:16px"" align=""center"">
					<a href=""#""
						onkeydown=""if(event.keyCode==13){event.returnValue=false;doSrvCmd('EditPosition','');}""
						onclick=""doSrvCmd('EditPosition','');""><img src=""/styles/new.gif"" border=0></a></td>");

			else
				w.Write(@"<td style=""WIDTH:16px"" align=""center"">&nbsp;</td>");

			w.Write(@"
				<td align=""center"" style=""TEXT-DECORATION: underline"">" + LBL_Ресурс + @"</td>
				<td align=""center"" style=""TEXT-DECORATION: underline"">" + TBL_Количество + @"</td>
				<td align=""center"" style=""TEXT-DECORATION: underline"">" + LBL_ЕдиницаИзмерения + @"</td>
				<td align=""center"" style=""TEXT-DECORATION: underline"">" + LBL_ЦенаБезНДС + @"</td>
				<td align=""center"" style=""TEXT-DECORATION: underline"">" + LBL_СуммаБезНДС + @"</td>
			</tr>");

			foreach(V2.Docs.SCH.Claim.Position pos in positions)
			{
				if (pos._Resource.Length!=0)
					nfiDouble.CurrencyDecimalDigits=pos.Resource.GetScale4Unit(pos._Unit,0);

				w.Write("<tr>");
				if(!IsPrintVersion&&_return.Length>0)
				{
					w.Write(@"<td ");
					if (fl) w.Write(" rowspan=2");
					w.Write(">");
					RenderButtonReturn(w,pos._ID);
					w.Write("</td>");
				}

				if(!IsPrintVersion&&DocEditable)
				{
					w.Write("<td ");
					if (fl) w.Write(" rowspan=2");
					w.Write(@"><a href='#' onkeydown=""if(event.keyCode==13){");
					w.Write("event.returnValue=false;doSrvCmd('EditPosition','{0}');",pos._ID);
					w.Write("}");
					w.Write(@""" onclick=""doSrvCmd('EditPosition','{0}');""><IMG src=""/styles/edit.gif"" tabindex='0' border=0/></a></td>",pos._ID);
				}
				else
				{
					w.Write("<td ");
					if (fl) w.Write(" rowspan=2");
					w.Write(">&nbsp;</td>");
				}

				//Ресурс
				w.Write("<td>");
				if(pos._Resource.Length>0)
				{

					err="";
					RenderLinkResource(w,pos._Resource);
					if (err.Length>0) w.Write("<span style='COLOR: red' title='{0}'>",err);
					w.Write(pos._ResourceText);
					if (err.Length>0) w.Write("</span>");
					RenderLinkEnd(w);
				}
				w.Write("</td>");


				//Количество и Ед.Измерения
				w.Write("<td align='right' nowrap>");
				err="";
				if (err.Length>0) w.Write("<span style='COLOR: red' title='{0}'>",err);
				w.Write(pos._Kolichestvo.Length==0?"":pos.Kolichestvo.ToString("C",nfiDouble));
				if (err.Length>0) w.Write("</span>");
				w.Write("</td>");

				w.Write("<td align='left'>");
				err="";
				if (err.Length>0) w.Write("<span style='COLOR: red' title='{0}'>",err);
				w.Write(pos._Unit.Length==0?"":System.Web.HttpUtility.HtmlEncode(pos.Unit._SymbolRus));
				if (err.Length>0) w.Write("</span>");
				w.Write("</td>");

				//Цена без НДС
				w.Write("<td align='right' nowrap>");
				err="";
				if (err.Length>0) w.Write("<span style='COLOR: red' title='{0}'>",err);
				RenderNumber(w,pos._CostOutNDS, minScale, maxScale, " ");
				if (err.Length>0) w.Write("</span>");
				w.Write("</td>");

				//Сумма без НДС
				w.Write("<td align='right' nowrap>");
				RenderNumber(w,pos._SummaOutNDS, minScale, maxScale, " ");
				w.Write("</td>");

				w.Write("</tr>");
			}

			//Итого
			w.Write("<tr>");
			if(!IsPrintVersion&&_return.Length>0)
				w.Write(@"<td style=""WIDTH:16px"" align=""center"">&nbsp;</td>");

			w.Write(@"<td style=""WIDTH:16px"" align=""center"">&nbsp;</td>");
			w.Write("<td colspan='4' align='right'><i>" + TBL_Претензия_Итого + "</i>:</td>");

			w.Write("<td align='right' nowrap>");
				RenderNumber(w, Kesco.Lib.Web.ConvertExtention.Convert.Decimal2Str(clm.SummaOutNDSAll, minScale), minScale, maxScale, " ");
			w.Write("</td>");
			w.Write("</tr>");

			w.Write("</table><br>");
		}


		void V3CS_RefreshDogovorKurator()
		{
			System.IO.StringWriter w = new System.IO.StringWriter();
			RenderDogovorKurator(w);
			JS.Write("document.getElementById('divKurator').innerHTML={0};",AddJSArg(w.ToString()));
		}
		protected void RenderDogovorKurator(System.IO.TextWriter w)
		{
			if (clm._Dogovor.Length==0||clm.Dogovor.Unavailable||clm.Dogovor.DataUnavailable) return;
			if (clm.Dogovor._Kurator.Length==0) return;
			if (clm.Dogovor.Kurator.Unavailable) return;
			w.Write("<nobr>" +  LBL_Куратор +  ": ");
			RenderEmployee(w,clm.Dogovor.Kurator);
			w.Write("</nobr>");
		}


		#region Предоплата и платежки

		protected void V3CS_RefreshSchetPredData()
		{
			StringWriter w = new StringWriter();
			RenderSchetPredData(w);
			JS.Write("document.getElementById('SchetPredData').innerHTML={0};",AddJSArg(w.ToString()));
		}
		protected void RenderSchetPredData( TextWriter w )
		{
			RenderBaseDocsHTML( w, clm.SchetPredField );
		}


		protected void V3CS_RefreshPlatezhkiData()
		{
			System.IO.StringWriter w = new System.IO.StringWriter();
			RenderPlatezhkiData( w );
			JS.Write( "document.getElementById('PlatezhkiData').innerHTML={0};", AddJSArg( w.ToString() ) );
		}
		protected void RenderPlatezhkiData( System.IO.TextWriter w )
		{
			RenderBaseDocsHTML( w, clm.PlatezhkiField );
		}

		#endregion

		protected void RenderFormula(System.IO.TextWriter w)
		{
			w.Write(clm._FormulaDescr+"<br><br>");
		}


		protected void RenderKurs(System.IO.TextWriter w)
		{
			if (clm._Kurs.Length==0) {w.Write(""); return;}

			w.Write("&nbsp;1 у.е. = ");
			RenderNumber(w,clm._Kurs,0,8," ");
			if (clm._Currency.Length>0&&!clm.Currency.Unavailable)  w.Write(clm.Currency.CurrencySymbol);

			if (clm._Date.Length>0)
				w.Write(" (на "+ clm.Date.ToString("dd.MM.yy")+")");
		}


		protected void RenderKuratorSign(System.IO.TextWriter w)
		{
			if (clm.New||clm._Dogovor.Length==0||clm.Dogovor.Unavailable||clm.Dogovor.DataUnavailable)
			{
				w.Write("");
				return;
			}

			V2.Docs.Doc d=new V2.Docs.Doc(clm._Dogovor);
			if (!d.Type.ChildOf(Kesco.Lib.Web.DocTypes.DocType._Dogovor))
			{
				w.Write("");
				return;
			}

			bool fl=false;
			foreach(V2.Docs.Doc.Sign sign in clm.Signs)
				if (sign._Employee.Equals(clm.Dogovor._Kurator)||
					sign._Employee4.Equals(clm.Dogovor._Kurator)) {fl=true; break;}


			if (fl) {w.Write("");return;}

			string _msg="";

			if (this.culture.Equals("ru"))
			{
				_msg += clm.Type.Name;
				_msg += " не подписан куратором договора";
			}
			else
			{
				_msg += clm.Type._NameEng;
				_msg += " is not signed by the curator of the contract";
			}
			w.Write("<font color='red'>{0}</font>",_msg);
		}

		#endregion

		#region Handlers

		private void Person_V3EV_BeforeSearch(object sender, EventArgs e)
		{
			if( sender is V3.Person )
				SetPersonRestrictions((V3.Person)sender, clm._Date);
		}

		private void DateDoc_V3EV_Changed(V3.KescoControl sender, V3.ChangedEventArgs e)
		{
			Narushitel.RefreshRequired = NarushitelEml.RefreshRequired = Zayavitel.RefreshRequired = ZayavitelEml.RefreshRequired = true;
			Dogovor.RefreshRequired = Prilozhenie.RefreshRequired = true;
			V3CS_RefreshSchetPredData();
			V3CS_RefreshPlatezhkiData();
		}

		private void Zayavitel_PreRender(object sender, EventArgs e)
		{
			if( clm._Zayavitel.Length > 0 )
			{
				if( clm._Dogovor.Length > 0 && !clm.Dogovor.Unavailable )
					if( clm.Dogovor.GetPersonIndex( clm._Zayavitel ) <= (clm.Dogovor.DataUnavailable ? -1 : 0) )
						Zayavitel.Ntf.Add( NTF_SmthIsNotMatchDogovor );

				if( clm._Prilozhenie.Length > 0 && !clm.Prilozhenie.Unavailable )
					if( clm.Prilozhenie.GetPersonIndex( clm._Zayavitel ) <= (clm.Prilozhenie.DataUnavailable ? -1 : 0) )
						Zayavitel.Ntf.Add( NTF_SmthIsNotMatchPrilozhenie );

				SetPersonValidAtNtf(Zayavitel, clm._Zayavitel, clm._Date);
			}
		}

		private void Zayavitel_V3EV_Changed(V3.KescoControl sender, V3.ChangedEventArgs e)
		{
			if (e.OldValue.Equals(e.NewValue)) return;
			clm._Zayavitel = e.NewValue;

			if (clm._Persons.Length > 0 && clm._Zayavitel.Length == 0)
			{
				System.Collections.Specialized.StringCollection personDocs = Kesco.Lib.Web.ConvertExtention.Convert.Str2Collection(clm._Persons);
				if (personDocs.Count == 2)
				{
					ChangeWeakSwap(0, personDocs);
					Zayavitel.RefreshRequired = true;
					return;
				}
			} //проставляем второе лицо по документу

			if (clm._Zayavitel.Equals(clm._Narushitel) && clm._Zayavitel.Length > 0)
			{
				SwapFullInfo(0, e.OldValue);
				return;
			} // меняем местами лиц

			if (clm._Dogovor.Length == 0) Dogovor.TryFindSingleValue();
		}

		private void Narushitel_PreRender(object sender, EventArgs e)
		{
			if( clm._Narushitel.Length > 0 )
			{
				if( clm._Dogovor.Length > 0 && !clm.Dogovor.Unavailable )
					if( clm.Dogovor.GetPersonIndex( clm._Narushitel ) <= (clm.Dogovor.DataUnavailable ? -1 : 0) )
						Narushitel.Ntf.Add( NTF_SmthIsNotMatchDogovor );

				if( clm._Prilozhenie.Length > 0 && !clm.Prilozhenie.Unavailable )
					if( clm.Prilozhenie.GetPersonIndex( clm._Narushitel ) <= (clm.Prilozhenie.DataUnavailable ? -1 : 0) )
						Narushitel.Ntf.Add( NTF_SmthIsNotMatchPrilozhenie );

				SetPersonValidAtNtf(Narushitel, clm._Narushitel, clm._Date);
			}
		}

		private void Narushitel_V3EV_Changed(V3.KescoControl sender, V3.ChangedEventArgs e)
		{
			if (e.OldValue.Equals(e.NewValue)) return;
			clm._Narushitel = e.NewValue;

			if (clm._Persons.Length > 0 && clm._Narushitel.Length == 0)
			{
				System.Collections.Specialized.StringCollection personDocs = Kesco.Lib.Web.ConvertExtention.Convert.Str2Collection(clm._Persons);
				if (personDocs.Count == 2)
				{
					ChangeWeakSwap(1, personDocs);
					Narushitel.RefreshRequired = true;
					return;
				}
			} //проставляем второе лицо по документу

			if (clm._Zayavitel.Equals(clm._Narushitel) && clm._Narushitel.Length > 0)
			{
				SwapFullInfo(1, e.OldValue);
				return;
			} // меняем местами лиц

			if (clm._Dogovor.Length == 0) Dogovor.TryFindSingleValue();
		}

		#region Swap

		private void ChangeWeakSwap(int inx, System.Collections.Specialized.StringCollection personDocs)
		{
			if (personDocs.Contains((inx == 0) ? clm._Zayavitel : clm._Narushitel))
			{
				foreach (string _pd in personDocs)
				{
					if (inx == 0)
					{
						if (!clm._Zayavitel.Equals(_pd) && clm._Narushitel.Length == 0)
						{
							clm._Narushitel = _pd;
							Narushitel.RefreshRequired = true;
							break;
						}
					}
					else
					{
						if (!clm._Narushitel.Equals(_pd) && clm._Zayavitel.Length == 0)
						{
							clm._Zayavitel = _pd;
							Zayavitel.RefreshRequired = true;
							break;
						}
					}
				}
				if (clm._Zayavitel.Equals(clm._Narushitel))
				{
					foreach (string _pd in personDocs)
					{
						if (inx == 0)
						{
							if (!_pd.Equals(clm._Zayavitel))
							{
								clm._Narushitel = _pd;
								Narushitel.RefreshRequired = true;
								break;
							}
						}
						else
						{
							if (!_pd.Equals(clm._Narushitel))
							{
								clm._Zayavitel = _pd;
								Zayavitel.RefreshRequired = true;
								break;
							}
						}
					}
				}
			}
		}

		private void SwapFullInfo(int inx, string _oldValue)
		{
			string _Person = "";

			_Person = _oldValue;
			if (inx == 0)
			{
				clm._Narushitel = _Person;
				Narushitel.RefreshRequired = true;
			}
			else
			{
				clm._Zayavitel = _Person;
				Zayavitel.RefreshRequired = true;
			}
		}

		#endregion

		private void ZayavitelEml_PreRender(object sender, EventArgs e)
		{
			SetPersonValidAtNtf(ZayavitelEml, clm._ZayavitelEml, clm._Date);
		}

		private void ZayavitelEml_V3EV_BeforeSearch(object sender, EventArgs e)
		{
			SetPersonRestrictions(ZayavitelEml, clm._Date);

			ZayavitelEml.DataSource.Link.Clear();
			ZayavitelEml.DataSource.Link._Value=Zayavitel.Value;
			ZayavitelEml.DataSource.Link.Type=V2.Persons.PersonLinkTypes.Работники;
			ZayavitelEml.DataSource.Link.Enabled=ZayavitelEml.DataSource.Link.Fixed=(Zayavitel.Value.Length>0);

			ZayavitelEml.DataSource.Type.Clear();
			ZayavitelEml.DataSource.Type.Value = V2.Persons.PersonTypes.NP;
			ZayavitelEml.DataSource.Type.Enabled=ZayavitelEml.DataSource.Type.Fixed=true;
		}

		private void Currency_V3EV_Changed(V3.KescoControl sender, V3.ChangedEventArgs e)
		{
			clm._ZayavitelRS="";
			ZayavitelRS.RefreshRequired=true;
			if(Zayavitel.Value.Length>0)
				ZayavitelRS.TryFindSingleValue();
		}


		private void NarushitelEml_PreRender(object sender, EventArgs e)
		{
			SetPersonValidAtNtf(NarushitelEml, clm._NarushitelEml, clm._Date);
		}

		private void NarushitelEml_V3EV_BeforeSearch(object sender, EventArgs e)
		{
			SetPersonRestrictions(NarushitelEml, clm._Date);

			NarushitelEml.DataSource.Link.Clear();
			NarushitelEml.DataSource.Link._Value=Narushitel.Value;
			NarushitelEml.DataSource.Link.Type=V2.Persons.PersonLinkTypes.Работники;
			NarushitelEml.DataSource.Link.Enabled=NarushitelEml.DataSource.Link.Fixed=(Narushitel.Value.Length>0);

			NarushitelEml.DataSource.Type.Clear();
			NarushitelEml.DataSource.Type.Value = V2.Persons.PersonTypes.NP;
			NarushitelEml.DataSource.Type.Enabled=NarushitelEml.DataSource.Type.Fixed=true;
		}

		private void ZayavitelRS_PreRender(object sender, EventArgs e)
		{
			if(clm._ZayavitelRS.Length>0 && clm._Zayavitel.Length>0)
			{
				V2.Persons.Sklad2 sklad=new V2.Persons.Sklad2(clm._ZayavitelRS);
				if(sklad.Unavailable)
					return;

				if(!clm._Zayavitel.Equals(sklad._Rasporyaditel))
					ZayavitelRS.Ntf.Add("р/с не соответствует заявителю");
			}
		}

		private void ZayavitelRS_V3EV_BeforeSearch(object sender, EventArgs e)
		{
			if(ZayavitelRS.DataSource.Resource.Enabled=Currency.Value.Length>0)
				ZayavitelRS.DataSource.Resource.Add(int.Parse(Currency.Value));

			if (clm._Zayavitel.Length > 0) 
			{
				ZayavitelRS.DataSource.Rasporyaditel.Clear();
				ZayavitelRS.DataSource.Rasporyaditel.Add(clm._Zayavitel);
				ZayavitelRS.DataSource.Rasporyaditel.Enabled = ZayavitelRS.DataSource.Rasporyaditel.Fixed = true; 
			}
		}


		private void Dogovor_PreRender(object sender, EventArgs e)
		{
			if( clm._Dogovor.Length == 0 )
			{
				Dogovor.ValueText = "";
				return;
			}

			ValidateBaseDocDate(Dogovor, clm.Dogovor);

			V2.Docs.Dogovora.Dogovor d = clm.Dogovor;
			if( d.Unavailable )
			{
				Dogovor.ValueText = "#" + d._ID;
				Dogovor.Ntf.Add( NTF_NotAvailable );
				return;
			}
			if (d.DataUnavailable)
			{
				Dogovor.Ntf.Add( "документ не имеет эл. формы" );
				return;
			}

			if( d.Type.ChildOf(Kesco.Lib.Web.DocTypes.DocType._Dogovor) )
			{
				if( !d.IsValidAt(Kesco.Lib.Web.ConvertExtention.Convert.Str2DateTime(clm._Date, DateTime.Today)))
					Dogovor.Ntf.Add( "срок действия договора не соответствует дате документа" );

//				if( !d.SignedByRole( V2.Corporate.Role._АдминистраторДоговоров ) )
//					Dogovor.Ntf.Add( "не подписан администратором договоров" );
			}
		}

		private void Dogovor_V3EV_BeforeSearch(object sender, EventArgs e)
		{
			Dogovor.DataSource.Person.Clear();
			if (clm._Zayavitel.Length > 0) Dogovor.DataSource.Person.Add(int.Parse(clm._Zayavitel));
			if (clm._Narushitel.Length > 0) Dogovor.DataSource.Person.Add(int.Parse(clm._Narushitel));

			Dogovor.DataSource.Person.Fixed = Dogovor.DataSource.Person.Enabled = (Dogovor.DataSource.Person.Count > 0);

			Dogovor.DataSource.LinkedDoc.Clear();
			if (clm._Prilozhenie.Length > 0) Dogovor.DataSource.LinkedDoc.Add(Prilozhenie.ValueInt);
			Dogovor.DataSource.LinkedDoc.Fixed = Dogovor.DataSource.LinkedDoc.Enabled = (Dogovor.DataSource.LinkedDoc.Count > 0);
		}

		private void Dogovor_V3EV_Changed(V3.KescoControl sender, V3.ChangedEventArgs e)
		{
			Dogovor_InfoSet();
		}

		private void Dogovor_InfoSet()
		{
			V3CS_RefreshDogovorKurator();

			if (clm._Dogovor.Length > 0)
			{
				V2.Docs.Dogovora.Dogovor d = clm.Dogovor;
				if (d.Unavailable) return;

				if (clm._Prilozhenie.Length == 0)
				{
					Prilozhenie.TryFindSingleValue();
					if (clm._Prilozhenie.Length != 0)
					{
						Prilozhenie_InfoSet();
						Prilozhenie.RefreshRequired = true;
						return;
					}
				}

				if (!d.DataUnavailable)
				{
					//устанавливаем параметры, если они не установлены
					if (clm._Zayavitel.Length == 0)
					{
						clm._Zayavitel = (clm._Zayavitel.Equals(d._Person1)) ? d._Person2 : d._Person1;
						Zayavitel.RefreshRequired = true;
					}
					if (clm._Narushitel.Length == 0)
					{
						clm._Narushitel = (clm._Narushitel.Equals(d._Person2)) ? d._Person1 : d._Person2;
						Narushitel.RefreshRequired = true;
					}
				}
			}

		}


		private void Prilozhenie_PreRender(object sender, EventArgs e)
		{
			ValidateBaseDocDate(Prilozhenie, clm.Prilozhenie);
		}

		private void Prilozhenie_V3EV_BeforeSearch(object sender, EventArgs e)
		{
			Prilozhenie.DataSource.Person.Clear();
			if (clm._Zayavitel.Length > 0) Prilozhenie.DataSource.Person.Add(int.Parse(clm._Zayavitel));
			if (clm._Narushitel.Length > 0) Prilozhenie.DataSource.Person.Add(int.Parse(clm._Narushitel));
			Prilozhenie.DataSource.Person.Fixed = Prilozhenie.DataSource.Person.Enabled = (Prilozhenie.DataSource.Person.Count > 0);

			Prilozhenie.DataSource.LinkedDoc.Clear();
			if (clm._Dogovor.Length > 0) Prilozhenie.DataSource.LinkedDoc.Add(Dogovor.ValueInt);
			Prilozhenie.DataSource.LinkedDoc.Fixed = Prilozhenie.DataSource.LinkedDoc.Enabled = (Prilozhenie.DataSource.LinkedDoc.Count > 0);
		}

		private void Prilozhenie_V3EV_Changed(V3.KescoControl sender, V3.ChangedEventArgs e)
		{
			if (e.OldValue.Equals(e.NewValue)) return;
			clm._Prilozhenie = e.NewValue;
			Prilozhenie_InfoSet();
		}

		private void Prilozhenie_InfoSet()
		{
			Dogovor.RefreshRequired = true;
			Zayavitel.RefreshRequired = true;
			Narushitel.RefreshRequired = true;

			if (clm._Prilozhenie.Length > 0)
			{
				V2.Docs.Dogovora.Prilozhenie p = clm.Prilozhenie;
				if (!p.Unavailable && !p.DataUnavailable)
				{
					//устанавливаем параметры, если они не установлены
					if (clm._Zayavitel.Length == 0)
					{
						clm._Zayavitel = p._Person1;
						Zayavitel.RefreshRequired = true;
					}
					if (clm._Narushitel.Length == 0)
					{
						clm._Narushitel = p._Person2;
						Narushitel.RefreshRequired = true;
					}
				}
				if (clm._Dogovor.Length == 0) Dogovor.TryFindSingleValue();
			}
		}


		#region Предоплата и платежки

		private void SchetPred_V3EV_BeforeSearch( object sender, EventArgs e )
		{
			SchetPred.DataSource.Person.Clear();
			if( clm._Zayavitel.Length > 0 ) SchetPred.DataSource.Person.Add(int.Parse( clm._Zayavitel ));
			if( clm._Narushitel.Length > 0 ) SchetPred.DataSource.Person.Add(int.Parse( clm._Narushitel ));
			SchetPred.DataSource.Person.Fixed = SchetPred.DataSource.Person.Enabled = ( SchetPred.DataSource.Person.Count > 0 );
		}


		private void SchetPred_V3EV_Changed( V3.KescoControl sender, V3.ChangedEventArgs e )
		{
			if( SchetPred.Value.Length == 0 ) return;
			SchetPred_InfoSet( SchetPred.Value );
		}

		void SchetPred_InfoSet( string _id )
		{
			SchetPred_InfoSet( _id, 1 );
		}

		void SchetPred_InfoSet( string _id, int inx )
		{
			clm.AddBaseDoc( _id, clm.SchetPredField._ID );

			SchetPred.Value = "";
			SchetPred.ValueText = "";

			V3CS_RefreshSchetPredData();
			SetPlatezhkiBySchet( _id, true );
		}


		private void SetPlatezhkiBySchet( string _id, bool fl )
		{
			V2.Docs.DsoDoc dso = new V2.Docs.DsoDoc();

			dso.Type.Add( Kesco.Lib.Web.DocTypes.DocType._PlatezhnoePoruchenie, FOptItemFlags.Equals );
			dso.Type.Add( Kesco.Lib.Web.DocTypes.DocType._Swift, FOptItemFlags.Equals );
			dso.Type.Enabled = true;

			dso.LinkedDoc.Set( int.Parse( _id ), FOptItemFlags.DirectChildOf );
			dso.LinkedDoc.Enabled = true;

			System.Collections.Specialized.StringCollection col = new System.Collections.Specialized.StringCollection();
			col = Kesco.Lib.Web.ConvertExtention.Convert.Str2Collection( clm._Platezhki );
			foreach( DataRow dr in dso.GetData().Rows )
				if( !col.Contains( dr[0].ToString() ) )
					col.Add( dr[0].ToString() );

			clm._Platezhki = Kesco.Lib.Web.ConvertExtention.Convert.Collection2Str( col );

			if( fl ) V3CS_RefreshPlatezhkiData();
		}


		private void RemovePlatezhkiBySchet( string _id )
		{
			System.Collections.Specialized.StringCollection col = Kesco.Lib.Web.ConvertExtention.Convert.Str2Collection( clm._Platezhki );

			for( int i = col.Count - 1; i >= 0; i-- )
			{
				V2.Docs.Doc d = new V2.Docs.Doc( col[i] );
				System.Collections.Specialized.StringCollection colSch = Kesco.Lib.Web.ConvertExtention.Convert.Str2Collection( d._BaseDocsAll );
				if( colSch.Contains( _id ) ) col.RemoveAt( i );
			}

			clm._Platezhki = Kesco.Lib.Web.ConvertExtention.Convert.Collection2Str( col );
			V3CS_RefreshPlatezhkiData();
		}


		private void Platezhki_V3EV_BeforeSearch( object sender, EventArgs e )
		{
			Platezhki.DataSource.Person.Clear();
			if( clm._Zayavitel.Length > 0 ) Platezhki.DataSource.Person.Add( int.Parse( clm._Zayavitel ) );
			if( clm._Narushitel.Length > 0 ) Platezhki.DataSource.Person.Add( int.Parse( clm._Narushitel ) );
			Platezhki.DataSource.Person.Enabled = Platezhki.DataSource.Person.Fixed =(Platezhki.DataSource.Person.Count > 0);
		}


		private void Platezhki_V3EV_Changed( V3.KescoControl sender, V3.ChangedEventArgs e )
		{
			if( Platezhki.Value.Length == 0 ) return;

			Platezhki_Changed( Platezhki.Value, false );

			Platezhki.Value = "";
			Platezhki.ValueText = "";
			V3CS_RefreshPlatezhkiData();
		}


		private void Platezhki_Changed( string _id, bool onlyID )
		{
			clm.AddBaseDoc( _id, clm.PlatezhkiField._ID );
			SetSchetByPlatezhki( _id, onlyID );
		}


		private void SetSchetByPlatezhki( string _id, bool onlyId )
		{
			// Платежка
			V2.Docs.Doc d = new V2.Docs.Doc( _id );
			// Коллекция всех документов оснований платежки
			System.Collections.Specialized.StringCollection colPl = Kesco.Lib.Web.ConvertExtention.Convert.Str2Collection( d._BaseDocsAll );
			// Коллекция всех счетов
			System.Collections.Specialized.StringCollection colSch = Kesco.Lib.Web.ConvertExtention.Convert.Str2Collection( clm._SchetPred );

			bool fl = false;
			for( int i = 0; i < colPl.Count; i++ )
			{
				V2.Docs.Doc dOsn = new V2.Docs.Doc( colPl[i] );
				if( dOsn._Type.Equals( Kesco.Lib.Web.DocTypes.DocType._SchetPredoplata ) && !colSch.Contains( colPl[i] ) )
				{
					// Добавляем счета - основания платежки, которые еще не добавлены в поле "счета-предоплаты" акта
					colSch.Add( colPl[i] );
					clm._SchetPred = Kesco.Lib.Web.ConvertExtention.Convert.Collection2Str( colSch );
					if( colSch.Count == 1 )
					{
						if( !onlyId ) SchetPred_InfoSet( colPl[i] );
						else SchetPred_InfoSet( colPl[i], int.Parse( _id ) );
					}
					if( !onlyId ) SetPlatezhkiBySchet( colPl[i], false );
					fl = true;
				}
			}

			if( fl )
			{
				V3CS_RefreshSchetPredData();
				V3CS_RefreshPlatezhkiData();
			}
		}

		#endregion

		#endregion

		private void pds_Swap(object sender, EventArgs e)
		{
			string _s=NarushitelEml.Value;
			NarushitelEml.Value=ZayavitelEml.Value;
			ZayavitelEml.Value=_s;
			ZayavitelEml.RefreshRequired = NarushitelEml.RefreshRequired = true;
		}

		private void pds_Person1_Changed(V3.KescoControl sender, V3.ChangedEventArgs e)
		{
			clm._ZayavitelEml="";
			ZayavitelEml.RefreshRequired=true;
			if(clm._Zayavitel.Length>0)
				ZayavitelEml.TryFindSingleValue();
		}

		private void pds_Person2_Changed(V3.KescoControl sender, V3.ChangedEventArgs e)
		{
			clm._NarushitelEml="";
			NarushitelEml.RefreshRequired=true;
			if(clm._Narushitel.Length>0)
				NarushitelEml.TryFindSingleValue();
		}

		
	}
}
