using System;
using System.Collections.Specialized;
using Kesco.Lib.Web.DBManager;
using V2 = Kesco.Lib.Web.DataObjectModel.Business.V2;
using V3 = Kesco.Lib.Web.DataObjectModel.Web.V3;
using Kesco.Lib.Web.DataObjectModel.Business.V2.Corporate;


namespace Trade
{
	public partial class PredoplataPosition :  V3.EntityPage
	{
		protected V3.String UnitText;

		public V2.Docs.SCH.Predoplata.Position pos;

		private int UE
		{
			get { return GetQueryStringIntParameter( "ue" ); }
		}

		protected override void V3_Init()
		{
			base.V3_Init();

			if(!postRequest)
			{
				ChannelRead();
				ChannelClose();
			}

			pos = new V2.Docs.SCH.Predoplata.Position(entityID.ToString());


			UnitAdv.V3EV_BeforeSearch +=new EventHandler(UnitAdv_V3EV_BeforeSearch);
			UnitAdv.V3EV_Changed+=new V3.ChangedEventHandler(UnitAdv_V3EV_Changed);

			Un.ReadOnly=MCoef.ReadOnly=true;

			#region Инициализация контролов

			OTG.Binder=new V3.Binder(pos,"_OTG");
			OTG.DataSource.Type.Set( System.Convert.ToInt32( Kesco.Lib.Web.DocTypes.DocType._SZ_OTG ),FOptItemFlags.Equals);
			OTG.DataSource.Type.Fixed=OTG.DataSource.Type.Enabled=true;

			//OTG.DataSource.Person.Clear();
			//if (pos.SCH._Prodavets.Length>0) OTG.DataSource.Person.Add(int.Parse(pos.SCH._Prodavets));
			//if (pos.SCH._Pokupatel.Length>0) OTG.DataSource.Person.Add(int.Parse(pos.SCH._Pokupatel));
			//OTG.DataSource.Person.Fixed=OTG.DataSource.Person.Enabled=(OTG.DataSource.Person.Count>0);
			OTG.PreRender+=new EventHandler(OTG_PreRender);
			OTG.V3EV_Changed +=new V3.ChangedEventHandler(OTG_V3EV_Changed);

			Resource.Binder= new V3.Binder(pos,"_Resource");
			Resource.V3EV_Changed+=new V3.ChangedEventHandler(Resource_V3EV_Changed);
			Resource.NextControl = UnitAdv;

			ResourceText.Binder= new V3.Binder(pos,"_ResourceText");
			Resource.PreRender+=new EventHandler(Resource_PreRender);
			ResourceText.V3EV_Changed+=new V3.ChangedEventHandler(ResourceText_V3EV_Changed);

			Un.Binder= new V3.Binder(pos,"_Unit");
			MCoef.Binder= new V3.Binder(pos,"_MCoef");
			UnitAdv.NextControl =Kolichestvo;

			Kolichestvo.Binder= new V3.Binder(pos,"_Kolichestvo");
			Kolichestvo.PreRender+=new EventHandler(Kolichestvo_PreRender);
			Kolichestvo.V3EV_Changed+=new V3.ChangedEventHandler(Kolichestvo_V3EV_Changed);
			Kolichestvo.NextControl=CostOutNDS;

			CostOutNDS.Binder= new V3.Binder(pos,"_CostOutNDS");
			CostOutNDS.PreRender+=new EventHandler(CostOutNDS_PreRender);
			CostOutNDS.V3EV_Changed+=new V3.ChangedEventHandler(CostOutNDS_V3EV_Changed);
			CostOutNDS.NextControl = StavkaNDS;


			StavkaNDS.Binder= new V3.Binder(pos,"_StavkaNDS");

			V3.Dso4Select.StavkaNDS dsoStavkaNds;
			StavkaNDS.DataSource=dsoStavkaNds=new V3.Dso4Select.StavkaNDS();

			var dateNds = pos.SCH._Date.Length > 0 ? pos.SCH.Date : DateTime.Today;

			dsoStavkaNds.ValidDateFrom.Add(dateNds, FOptItemFlags.EqualsOrLess);
			dsoStavkaNds.ValidDateFrom.Enabled = dsoStavkaNds.ValidDateFrom.Fixed = true;
			dsoStavkaNds.ValidDateTo.Add(dateNds, FOptItemFlags.More);
			dsoStavkaNds.ValidDateTo.Enabled = dsoStavkaNds.ValidDateFrom.Fixed = true;


			string _area = "";
            string _areaPerson1 = "";
            string _areaPerson2 = "";

        
        
            if (pos.SCH._Prodavets.Length > 0 && !pos.SCH.Prodavets.Unavailable)
            {
                _area = pos.SCH.Prodavets._Area;
                _areaPerson1 = _area;
            }
            if (pos.SCH._Pokupatel.Length > 0 && !pos.SCH.Pokupatel.Unavailable)
                _areaPerson2 = pos.SCH.Pokupatel._Area;
        
            dsoStavkaNds.Areaid.Add(0);
            if (_area.Length > 0)
                dsoStavkaNds.Areaid.Add(int.Parse(_area));

            if (_areaPerson1.Length > 0 && !_areaPerson1.Equals(Area.RussiaID) && _areaPerson2 == Area.RussiaID)
                dsoStavkaNds.Areaid.Add(int.Parse(Area.RussiaID));

            dsoStavkaNds.Areaid.Enabled = dsoStavkaNds.Areaid.Fixed = true;
            

			StavkaNDS.PreRender+=new EventHandler(StavkaNDS_PreRender);
			StavkaNDS.V3EV_Changed+=new V3.ChangedEventHandler(StavkaNDS_V3EV_Changed);
			StavkaNDS.TryFindSingleValue();

			StavkaNDS.NextControl = SummaOutNDS;

			SummaOutNDS.Binder= new V3.Binder(pos,"_SummaOutNDS");
			SummaOutNDS.V3EV_Changed+=new V3.ChangedEventHandler(SummaOutNDS_V3EV_Changed);
			SummaOutNDS.NextControl = SummaNDS;

			SummaNDS.Binder= new V3.Binder(pos,"_SummaNDS");
			SummaNDS.V3EV_Changed+=new V3.ChangedEventHandler(SummaNDS_V3EV_Changed);
			SummaNDS.NextControl = Vsego;

			Vsego.Binder= new V3.Binder(pos,"_Vsego");
			Vsego.V3EV_Changed+=new V3.ChangedEventHandler(Vsego_V3EV_Changed);


			#endregion

			#region Validators
			Resource.Validator = new V3.RequiredValidator();
			ResourceText.Validator = new V3.RequiredValidator();
			Kolichestvo.Validator = new V3.RequiredValidator();
			//Unit.Validator = new V3.RequiredValidator();
			CostOutNDS.Validator = new V3.RequiredValidator();
			StavkaNDS.Validator = new V3.RequiredValidator();
			SummaOutNDS.Validator = new V3.RequiredValidator();
			SummaNDS.Validator = new V3.RequiredValidator();
			Vsego.Validator = new V3.RequiredValidator();
			#endregion

			#region Scale
			if(!postRequest)
			{
				if (pos._Resource.Length>0)
					Kolichestvo.MinScale=pos.Resource.GetScale4Unit(pos._Unit,3);
				else
					Kolichestvo.MinScale=3;

				CostOutNDS.MinScale=
					SummaOutNDS.MinScale=
					SummaNDS.MinScale=
					Vsego.MinScale= (pos.SCH._Currency.Length>0&&UE==0)?pos.SCH.Currency.UnitScale:2;

					Resource.SetFocus();
			}

			#endregion

			StringCollection colP = new StringCollection();


			V2.Docs.SCH.Predoplata sch = pos.SCH;
			if (sch==null) return;

			if (sch._Prodavets.Length>0)  {if (!colP.Contains(sch._Prodavets)) colP.Add(sch._Prodavets);}
			if (sch._Pokupatel.Length>0)  {if (!colP.Contains(sch._Pokupatel)) colP.Add(sch._Pokupatel);}
			if (colP.Count>0) Resource.DataSource.PersonList=Kesco.Lib.Web.ConvertExtention.Convert.Collection2Str(colP);
		}


		protected override void V3_ProcessClientCommand(string name)
		{
			switch(name)
			{
				case "Accept": Accept(); break;
				case "Delete": Delete(); break;
				case "DialogRecalc": DialogRecalc(ElCmd.GetAttribute("arg0"),	ElCmd.GetAttribute("arg1"),	ElCmd.GetAttribute("arg2"),
								   (ElCmd.HasAttribute("arg3")?ElCmd.GetAttribute("arg3"):null) //dialogResult
								   );break;
				case "DialogCostRecalc": DialogCostRecalc(ElCmd.GetAttribute("arg0"),	ElCmd.GetAttribute("arg1"),	ElCmd.GetAttribute("arg2"),
								(ElCmd.HasAttribute("arg3")?ElCmd.GetAttribute("arg3"):null) //dialogResult
								);break;

				case "Help": JS.Write("Kesco.windowOpen('hlp/predoplata.htm','_blank','status=no,toolbar=no,menubar=no,location=no,resizable=yes,scrollbars=yes');"); break;
				default: base.V3_ProcessClientCommand (name); break;
			}
		}

		private bool PreSave()
		{
			if (pos._Resource.Length==0)
			{
				V3CS_Alert("Не указазан ресурс.");
				Resource.SetFocus();
				return false;
			}

			if (pos._ResourceText.Length==0)
			{
				V3CS_Alert("Не указазано название ресурса.");
				ResourceText.SetFocus();
				return false;
			}

			if (pos._Kolichestvo.Length==0)
			{
				V3CS_Alert("Не указазано количество.");
				Kolichestvo.SetFocus();
				return false;
			}
//			else if (pos.Kolichestvo<=0)
//			{
//				V3CS_Alert("Количество должно быть больше 0.");
//				Kolichestvo.SetFocus();
//				return false;
//			}

			if (pos._Unit.Length==0&&pos._Resource.Length>0)
			{
				if (pos.Resource.ChildOf(V2.Resources.Resource._Producty))
				{
					V3CS_Alert("Для продуктов единица измерения является обязательной.");
					UnitAdv.SetFocus();
					return false;
				}
			}


			if (pos._CostOutNDS.Length==0)
			{
				V3CS_Alert("Не указазана цена без ндс.");
				CostOutNDS.SetFocus();
				return false;
			}
			else if (pos.CostOutNDS < 0)
			{
				V3CS_Alert("Цена без ндс должна быть больше или равна 0.");
				CostOutNDS.SetFocus();
				return false;
			}

			if (pos._StavkaNDS.Length==0)
			{
				V3CS_Alert("Не указазана ставка ндс.");
				StavkaNDS.SetFocus();
				return false;
			}

			if (pos._SummaOutNDS.Length==0)
			{
				V3CS_Alert("Не указана сумма без ндс.");
				SummaOutNDS.SetFocus();
				return false;
			}
			else if (pos.SummaOutNDS < 0)
			{
				V3CS_Alert("Сумма без ндс должна быть больше или равна 0.");
				SummaOutNDS.SetFocus();
				return false;
			}

			if (pos._SummaNDS.Length==0)
			{
				V3CS_Alert("Не указана сумма ндс.");
				SummaNDS.SetFocus();
				return false;
			}
			else if (pos.SummaOutNDS<0)
			{
				V3CS_Alert("Сумма ндс должна быть больше или равна 0.");
				SummaNDS.SetFocus();
				return false;
			}


			if (pos._Vsego.Length==0)
			{
				V3CS_Alert("Не заполнено поле 'Всего'.");
				SummaOutNDS.SetFocus();
				return false;
			}
			else if (pos.Vsego<0)
			{
				V3CS_Alert("Всего должно быть больше или равна 0.");
				SummaOutNDS.SetFocus();
				return false;
			}


			return true;

		}
		private void Accept()
		{
			if (PreSave())
			{
				StringCollection col = Kesco.Lib.Web.ConvertExtention.Convert.Str2Collection(pos.SCH._Positions);
				if(!col.Contains(pos._ID)) col.Add(pos._ID);
				pos.SCH._Positions= Kesco.Lib.Web.ConvertExtention.Convert.Collection2Str(col);

				ChannelWrite();

				JS.Write("window.returnValue='1';window.close();");

			}
		}
		private void Delete()
		{
			StringCollection col = Kesco.Lib.Web.ConvertExtention.Convert.Str2Collection(pos.SCH._Positions);

			for(int i=col.Count-1;i>=0;i--)
				if(col[i].Equals(pos._ID))
					col.RemoveAt(i);

			pos.SCH._Positions= Kesco.Lib.Web.ConvertExtention.Convert.Collection2Str(col);

			ChannelWrite();
			JS.Write("window.returnValue='1';window.close();");
		}


		protected void RenderCurrency(System.IO.TextWriter w)
		{
			w.Write((pos.SCH._Currency.Length>0&&UE==0)?pos.SCH.Currency._Name:"у.е.");
		}


		private void Resource_V3EV_Changed(V3.KescoControl sender, V3.ChangedEventArgs e)
		{
			if (e.OldValue.Equals(e.NewValue)) return;

			pos._Resource = e.NewValue;  //не надо

			ClearUnits();

			if (pos._Resource.Length>0)
			{
				pos._ResourceText = pos.Resource._Name;
				UnitAdv.TryFindSingleValue();
				Kolichestvo.RefreshRequired=true;
			}
			else
			{
				pos._ResourceText="";
			}
			Un.RefreshRequired=true;
			MCoef.RefreshRequired=true;
		}
		private void ResourceText_V3EV_Changed(V3.KescoControl sender, V3.ChangedEventArgs e)
		{
		}


		private void Resource_PreRender(object sender, EventArgs e)
		{
			if (pos._OTG.Length>0&&!pos.OTG.Unavailable&&!pos.OTG.DataUnavailable)
				if (!pos._Resource.Equals(pos.OTG._Resource))  Resource.Ntf.Add("не соответствует служебке");
		}

		private void Kolichestvo_PreRender(object sender, EventArgs e)
		{
			if (pos._Resource.Length>0)
				Kolichestvo.MinScale=Kolichestvo.MaxScale=pos.Resource.GetScale4Unit(pos._Unit,3);
			else
				Kolichestvo.MinScale=Kolichestvo.MaxScale=3;

			if (pos._OTG.Length>0&&!pos.OTG.Unavailable&&!pos.OTG.DataUnavailable)
				if (!pos._Kolichestvo.Equals(pos.OTG._Amount))  Kolichestvo.Ntf.Add("не соответствует служебке");
		}


		private void CostOutNDS_PreRender(object sender, EventArgs e)
		{
			if (pos._OTG.Length>0&&!pos.OTG.Unavailable&&!pos.OTG.DataUnavailable)
				if (!pos._CostOutNDS.Equals(pos.OTG._ResourcePrice))  CostOutNDS.Ntf.Add("не соответствует служебке");
		}


		private void StavkaNDS_PreRender(object sender, EventArgs e)
		{
			if (pos._OTG.Length>0&&!pos.OTG.Unavailable&&!pos.OTG.DataUnavailable)
				if (!pos._StavkaNDS.Equals(pos.OTG._RateVAT))  StavkaNDS.Ntf.Add("не соответствует служебке");
		}


		private void Kolichestvo_V3EV_Changed(V3.KescoControl sender, V3.ChangedEventArgs e)
		{
			if (e.NewValue.Length>=0) pos.Recalc(e.OldValue, "3","Kolichestvo", "0");
		}


		private void CostOutNDS_V3EV_Changed(V3.KescoControl sender, V3.ChangedEventArgs e)
		{
			if (e.NewValue.Length>=0)
			{
				if (pos._StavkaNDS.Length>0
						&& e.NewValue.Length>0
						&& int.Parse(pos._StavkaNDS)>2
						&& pos.CostOutNDS!=0) DialogCostRecalc(e.OldValue, "2","CostOutNDS", null);
				else pos.Recalc(e.OldValue, "2","CostOutNDS", "0");
			}
		}


		private void StavkaNDS_V3EV_Changed(V3.KescoControl sender, V3.ChangedEventArgs e)
		{
			if (e.NewValue.Length>=0)
			{
				if (pos._CostOutNDS.Length>0
					&& !e.NewValue.Equals(e.OldValue)
					&& e.NewValue.Length>0
					&& int.Parse(pos._StavkaNDS)>2
					&& pos.CostOutNDS!=0) DialogCostRecalc(e.OldValue, "2","StavkaNDS", null);
				else pos.Recalc(e.OldValue, "2","StavkaNDS", "0");
			}
		}


		private void SummaOutNDS_V3EV_Changed(V3.KescoControl sender, V3.ChangedEventArgs e)
		{
			if (pos._StavkaNDS.Length!=0) DialogRecalc(e.OldValue,"4","SummaOutNDS",null);
		}

		private void SummaNDS_V3EV_Changed(V3.KescoControl sender, V3.ChangedEventArgs e)
		{
			if (pos._StavkaNDS.Length!=0) DialogRecalc(e.OldValue,"5","SummaNDS",null);
		}

		private void Vsego_V3EV_Changed(V3.KescoControl sender, V3.ChangedEventArgs e)
		{
			if (pos._StavkaNDS.Length!=0) DialogRecalc(e.OldValue,"8","Vsego",null);
		}


		private void OTG_V3EV_Changed(V3.KescoControl sender, V3.ChangedEventArgs e)
		{
			if (e.OldValue.Equals(e.NewValue)) return;

			pos._OTG = e.NewValue;  //не надо
			if (pos._OTG.Length==0) return;
			OTG_InfoClear();
			OTG_InfoSet();
		}

		void OTG_InfoClear()
		{
			pos._Resource="";
			pos._ResourceText="";
			pos._Kolichestvo="";
			pos._Unit="";
			pos._CostOutNDS="";
			pos._StavkaNDS="";
			pos._SummaOutNDS="";
			pos._SummaNDS="";
			pos._Vsego="";

		}
		void OTG_InfoSet()
		{
			if (pos.OTG.Unavailable) return;
			if (pos.OTG.DataUnavailable) return;

			pos._Resource = pos.OTG._Resource;
			if (pos._Resource.Length>0&&!pos.Resource.Unavailable) pos._ResourceText=pos.Resource.Name;
			ClearUnits();

			pos._Unit = pos.OTG._Unit;
			pos._Kolichestvo=pos.OTG._Amount;
			pos._StavkaNDS = pos.OTG._RateVAT;

			try
			{
				pos._CostOutNDS = Kesco.Lib.Web.ConvertExtention.Convert.Str2Decimal(pos.OTG._ResourcePrice).ToString();
			}
			catch
			{
			}
			if (pos._CostOutNDS.Length>0){pos.Recalc(pos._CostOutNDS,"2","CostOutNDS","0");}

			Resource.RefreshRequired=true;
			Kolichestvo.RefreshRequired=true;
			Un.RefreshRequired=true;
			StavkaNDS.RefreshRequired=true;
			CostOutNDS.RefreshRequired=true;

			V3CS_RefreshOsnUnit();
			V3CS_RefreshAdvUnit();
		}

		void DialogRecalc(string oldValue, string inx,string name,string dialogResult)
		{
			if(dialogResult==null)
			{
				JS.Write("doSrvCmd('DialogRecalc','{0}','{1}','{2}',Kesco.windowShowModalDialog('DialogRecalc.aspx',null,{3}));", oldValue,inx,name,
					AddJSArg(new V3.DialogWindowFeatures(420,190,false,false).ToString()));
				return;
			}

			if(dialogResult!=null) pos.Recalc(oldValue, inx,name, dialogResult);
		}
		void DialogCostRecalc(string oldValue, string inx,string name,string dialogResult)
		{
			if(dialogResult==null)
			{
				JS.Write("doSrvCmd('DialogCostRecalc','{0}','{1}','{2}',Kesco.windowShowModalDialog('DialogCostRecalc.aspx',null,{3}));", oldValue,inx,name,
					AddJSArg(new V3.DialogWindowFeatures(250,100,false,false).ToString()));
				return;
			}

			if(dialogResult.Equals("1"))
			{
				V2.StavkaNds snds=new V2.StavkaNds(pos._StavkaNDS);

				double d_kol=(pos._Kolichestvo.Length>0&&!pos._Kolichestvo.Equals("0"))?pos.Kolichestvo:1;

				decimal _costOutNDS = pos.CostOutNDS;
				decimal _summaOutNDS = 0;
				decimal _summaNDS = 0;
				decimal _vsego = 0;
				decimal prst =Kesco.Lib.Web.ConvertExtention.Convert.Str2Decimal(snds._Value)*100;

				int scale = pos._SCH.Length > 0 && !pos.SCH.Unavailable ? pos.SCH.CurrencyScale : 2;

				_vsego = Kesco.Lib.Web.ConvertExtention.Convert.Round((decimal)(d_kol*(double)_costOutNDS), scale);
				_summaNDS = Kesco.Lib.Web.ConvertExtention.Convert.Round(_vsego/(100+prst)*prst, scale);
				_summaOutNDS = _vsego - _summaNDS;
				_costOutNDS = Kesco.Lib.Web.ConvertExtention.Convert.Round((decimal)((double)_summaOutNDS/d_kol), scale * 2);

				pos._Kolichestvo=Kesco.Lib.Web.ConvertExtention.Convert.Double2Str(d_kol, (pos._Resource.Length > 0 && pos._Unit.Length > 0 && !pos.Resource.Unavailable ? pos.Resource.GetScale4Unit( pos._Unit, 0 ) : 0));
				pos._CostOutNDS=Kesco.Lib.Web.ConvertExtention.Convert.Decimal2Str(_costOutNDS, scale);
				pos._SummaOutNDS = Kesco.Lib.Web.ConvertExtention.Convert.Decimal2Str(Kesco.Lib.Web.ConvertExtention.Convert.Round(_summaOutNDS, scale), scale);
				pos._SummaNDS=Kesco.Lib.Web.ConvertExtention.Convert.Decimal2Str(Kesco.Lib.Web.ConvertExtention.Convert.Round(_summaNDS, scale), scale);
				pos._Vsego=Kesco.Lib.Web.ConvertExtention.Convert.Decimal2Str(Kesco.Lib.Web.ConvertExtention.Convert.Round(_vsego, scale), scale);
			}
			else pos.Recalc(oldValue, inx, name, "0");

			SummaOutNDS.SetFocus();
			SummaOutNDS.RefreshRequired=true;

		}


		private void OTG_PreRender(object sender, EventArgs e)
		{
			if (pos._OTG.Length==0)
			{
				OTG.ValueText="";
				return;
			}

			if (pos.OTG.Unavailable)
			{
				OTG.ValueText="#"+pos._OTG;
				OTG.Ntf.Add("документ не доступен");
				return;
			}
			if (pos.OTG.DataUnavailable)
			{
				OTG.Ntf.Add("документ не имеет электронной формы");
				return;
			}

			if (!pos.OTG.Signed)
				OTG.Ntf.Add("электронная форма не подписана");


			//if (pos.OTG._ReserveDate.Length==0&&pos.OTG.Signed)
			//	OTG.Ntf.Add("документ подписан к отгрузке");


			if (pos.SCH._Date.Length>0)
			{
				if (pos.OTG.Date>pos.SCH.Date) OTG.Ntf.Add("дата счета меньше даты служебки");
				if (pos.OTG._ReserveDate.Length>0)
				{
					if (pos.OTG.ReserveDate<pos.SCH.Date) OTG.Ntf.Add("дата резерва меньше даты счета");


					if (pos.SCH._Srok.Length>0)
					{
						System.TimeSpan diff = pos.OTG.ReserveDate.Subtract(pos.SCH.Date);

						if (diff.Days<int.Parse(pos.SCH._Srok))
							OTG.Ntf.Add("срок оплаты счета превышает дату резерва");

					}
				}

			}
			if (pos.SCH._Currency.Length>0)
			{
				if (!pos.OTG._Currency.Equals(pos.SCH._Currency)) OTG.Ntf.Add("валюта счета не соответствует служебке");
			}

			if (pos.SCH._Pokupatel.Length>0)
			{
				if (!pos.OTG._Buyer.Equals(pos.SCH._Pokupatel)) OTG.Ntf.Add("не соответствует покупателю счета");
			}

			if (pos.SCH._Dogovor.Length>0)
			{
				if (!pos.OTG._SupplyAgreement.Equals(pos.SCH._Dogovor)) OTG.Ntf.Add("не соответствует договору счета");
			}

			if (pos.SCH._Prilozhenie.Length>0)
			{
				if (!pos.OTG._AgreementAppendix.Equals(pos.SCH._Prilozhenie)) OTG.Ntf.Add("не соответствует приложению счета");
			}
		}


		#region ЕдиницаИзмерения
		void V3CS_RefreshOsnUnit()
		{
			System.IO.StringWriter w = new System.IO.StringWriter();
			RenderOsnUnit(w);
			JS.Write("document.getElementById('divOsnUnit').innerHTML={0};",AddJSArg(w.ToString()));
		}

		protected void RenderOsnUnit(System.IO.TextWriter w)
		{
			if (pos._MCoef.Length==0) {w.Write(""); return;}
			if (pos._Resource.Length==0) {w.Write(""); return;}
			V2.Resources.Resource res=new V2.Resources.Resource(pos._Resource);
			if (res.Unavailable){w.Write(""); return;}

			if (res._Unit.Length==0||res.Unit.Unavailable) {w.Write(""); return;}

			w.Write(res.Unit._SymbolRus);
		}

		void V3CS_RefreshAdvUnit()
		{
			System.IO.StringWriter w = new System.IO.StringWriter();
			RenderAdvUnit(w);
			JS.Write("document.getElementById('divAdvUnit').innerHTML={0};",AddJSArg(w.ToString()));
		}
		protected void RenderAdvUnit(System.IO.TextWriter w)
		{
			if (pos._Unit.Length==0) {w.Write(""); return;}
			V2.Resources.Unit un = new V2.Resources.Unit(pos._Unit);
			if (un.Unavailable) {w.Write(""); return;}

			w.Write("1 " + un._SymbolRus + " = ");
		}

		#endregion


		private void UnitAdv_V3EV_BeforeSearch(object sender, EventArgs e)
		{
			if (pos._Resource.Length==0) return;
			UnitAdv.DataSource.Resource.Add(int.Parse(pos._Resource));
			UnitAdv.DataSource.Resource.Enabled= UnitAdv.DataSource.Resource.Fixed= true;
		}


		private void UnitAdv_V3EV_Changed(V3.KescoControl sender, V3.ChangedEventArgs e)
		{
			SetUnitInfo(UnitAdv.Value);
			UnitAdv.Value="";
		}


		void ClearUnits()
		{
			UnitAdv.Value="";
			pos._Unit="";
			pos._MCoef="";
			V3CS_RefreshOsnUnit();
			V3CS_RefreshAdvUnit();
		}


		void SetUnitInfo(string _unit)
		{
			if (pos._Resource.Length==0) return;

			V2.Resources.Resource res=new V2.Resources.Resource(pos._Resource);
			if (res.Unavailable) return;

			if (_unit.Equals(V2.Resources.Unit.SysIdOsnUnit)) SetUnitInfoByOsnUnit(res);
			else SetUnitInfoByAdvUnit(res, _unit);
			V3CS_RefreshOsnUnit();
			V3CS_RefreshAdvUnit();
		}


		void SetUnitInfoByOsnUnit(V2.Resources.Resource res)
		{
			ClearUnits();
			pos._Unit= res._Unit; Un.RefreshRequired=true;
			pos._MCoef= "1"; MCoef.RefreshRequired=true;
		}


		void SetUnitInfoByAdvUnit(V2.Resources.Resource res, string _unit)
		{
			ClearUnits();

			V2.Resources.Resource.RcExUnit rxu = new V2.Resources.Resource.RcExUnit(_unit);
			if (rxu.Unavailable) return;

			pos._Unit=  rxu._Unit; Un.RefreshRequired=true;
			pos._MCoef= rxu._Coef; MCoef.RefreshRequired=true;
		}

	}
}
