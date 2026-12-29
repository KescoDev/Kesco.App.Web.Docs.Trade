using System;
using V2=Kesco.Lib.Web.DataObjectModel.Business.V2;
using V3=Kesco.Lib.Web.DataObjectModel.Web.V3;


namespace Trade
{
	public partial class PassDeal : V3.DocPage
	{
		#region CONST

		const string _Msg_ДокументНеДоступен="документ не доступен";
		const string _Msg_ДокументНетЭФ="документ не имеет эл. формы";
		const string _Msg_ДоговорНеСоответствуетПоДате="срок действия договора не соответствует дате паспорта";

		#endregion



		public V2.Docs.SCH.PassDeal pd;


		protected override void CreateDoc( ref V2.Docs.Doc doc )
		{
			doc = pd = new V2.Docs.SCH.PassDeal( EntityID.ToString() );
		}


		protected override void V3_Init()
		{
			base.V3_Init ();

			SetBinder();
			SetDataSource();
			SetValidators();
			SetConstFilter();
			SetHandlers();
			SetControlFocusOrder();
			SetReadOnly();
			SetInitValue();
		}


		void SetBinder()
		{
			DocDate.Binder = new V3.Binder(pd, "_Date");
			Rezident.Binder = new V3.Binder(pd, "_Rezident");
			Kontragent.Binder = new V3.Binder(pd, "_Kontragent");
			Contract.Binder = new V3.Binder(pd, "_Contract");
			Currency.Binder = new V3.Binder(pd, "_Currency");
			Summa.Binder = new V3.Binder(pd, "_Summa");
			DateOff.Binder = new V3.Binder(pd, "_Dateoff");
			Bank.Binder = new V3.Binder(pd, "_Bank");
			KonvCurs.Binder = new V3.Binder(pd, "_KonvCurs");
			SumPercent.Binder = new V3.Binder(pd, "_SumPercent");
		}

		void SetDataSource()
		{
			if (!postRequest)
			{
				V2.Resources.Currency.FillItems(Currency.Items);
				pd.KonvCursField.FillItems(KonvCurs.Items);
			}
		}


		void SetValidators()
		{
			DocDate.Validator = new V3.RequiredValidator();

			if (pd.RezidentField.IsRequired)			Rezident.Validator = new V3.RequiredValidator();
			if (pd.KontragentField.IsRequired)			Kontragent.Validator = new V3.RequiredValidator();
			if (pd.ContractField.IsRequired)			Contract.Validator = new V3.RequiredValidator();
			if (pd.CurrencyField.IsRequired)			Currency.Validator = new V3.RequiredValidator();
			if (pd.SummaField.IsRequired)				Summa.Validator = new V3.RequiredValidator();
			if (pd.DateOffField.IsRequired)				DateOff.Validator = new V3.RequiredValidator();
			if (pd.BankField.IsRequired)				Bank.Validator = new V3.RequiredValidator();
		}


		void SetConstFilter()
		{
			Rezident.DataSource.Check.Value = V2.Persons.CheckType.Checked;
			Rezident.DataSource.Check.Enabled=Rezident.DataSource.Check.Fixed=true;

			Kontragent.DataSource.Check.Value = V2.Persons.CheckType.Checked;
			Kontragent.DataSource.Check.Enabled =  Kontragent.DataSource.Check.Fixed=true;

			SetBaseDocTypes( Contract, pd.ContractField._ID );

			Bank.DataSource.Check.Value = V2.Persons.CheckType.Checked;
			Bank.DataSource.Check.Enabled=Bank.DataSource.Check.Fixed=true;

			Bank.DataSource.Type.Value = V2.Persons.PersonTypes.Bank;
			Bank.DataSource.Type.Enabled=Bank.DataSource.Type.Fixed=true;
		}


		void SetHandlers()
		{
			DocDate.V3EV_Changed+=new V3.ChangedEventHandler(DateDoc_V3EV_Changed);
			Rezident.PreRender+=new EventHandler(Rezident_PreRender);
			Rezident.V3EV_Changed+=new V3.ChangedEventHandler(Rezident_V3EV_Changed);
			Rezident.V3EV_BeforeSearch+=new EventHandler(Person_V3EV_BeforeSearch);

			Kontragent.PreRender+=new EventHandler(Kontragent_PreRender);
			Kontragent.V3EV_BeforeSearch+=new EventHandler(Person_V3EV_BeforeSearch);
			Kontragent.V3EV_Changed+=new V3.ChangedEventHandler(Kontragent_V3EV_Changed);

			Contract.PreRender+=new EventHandler(Contract_PreRender);
			Contract.V3EV_BeforeSearch+=new EventHandler(Contract_V3EV_BeforeSearch);
			Contract.V3EV_Changed+=new V3.ChangedEventHandler(Contract_V3EV_Changed);

			Currency.V3EV_Changed+=new V3.ChangedEventHandler(Currency_V3EV_Changed);

			Summa.PreRender +=new EventHandler(Summa_PreRender);
			Summa.V3EV_Changed+=new V3.ChangedEventHandler(Summa_V3EV_Changed);

			KonvCurs.V3EV_Changed+=new V3.ChangedEventHandler(KonvCurs_V3EV_Changed);
			SumPercent.V3EV_Changed+=new V3.ChangedEventHandler(SumPercent_V3EV_Changed);

			KursFromDate.V3EV_Changed+=new V3.ChangedEventHandler(KursFromDate_V3EV_Changed);
			SummaRUR.PreRender+=new EventHandler(SummaRUR_PreRender);

			DateOff.V3EV_Changed+=new V3.ChangedEventHandler(DateOff_V3EV_Changed);

			Bank.PreRender+=new EventHandler(Bank_PreRender);
			Bank.V3EV_BeforeSearch+=new EventHandler(Person_V3EV_BeforeSearch);
			Bank.V3EV_Changed+=new V3.ChangedEventHandler(Bank_V3EV_Changed);
		}


		void SetControlFocusOrder()
		{
			if (pd.New) ctrlAfterNumber=DocDate;
			DocName.NextControl=Rezident;
			Rezident.NextControl=Kontragent;
			Kontragent.NextControl=Contract;
			Contract.NextControl=Currency;
			Currency.NextControl=DateOff;
			DateOff.NextControl=Bank;
			Bank.NextControl=DocDescription;
			KonvCurs.NextControl=SumPercent;
		}


		void SetReadOnly()
		{
			Rezident.ReadOnly=
			Kontragent.ReadOnly=
			Contract.ReadOnly=
			Currency.ReadOnly=
			Summa.ReadOnly=
			DateOff.ReadOnly=
			Bank.ReadOnly=
			KonvCurs.ReadOnly=
			SumPercent.ReadOnly=
			ValOgovor.Disabled=!DocEditable;
		}


		void SetInitValue()
		{
			if(!postRequest)
			{
				if (DocEditable&&!IsPrintVersion)
				{
					if (pd.New)
					{
						if(!IsInDocView) V3CS_SetFocus("DocNumber");
					}
				}

				if (pd._KonvCurs.Length>0)
				{
					CheckValOgovor(true);
					ShowRowKonvKurs(true);
					DisplayShortDateKurs();
				}
				else
				{
					ShowRowKonvKurs(false);
				}
			}
		}


		protected override void V3_ProcessClientCommand(string name)
		{
			switch(name)
			{
				case "SetDisplayKurs": SetDisplayKurs(ElCmd.GetAttribute("arg0")); break;
				default: base.V3_ProcessClientCommand (name); break;
			}
		}

		#region Swap
		void ChangeWeakSwap(int inx, System.Collections.Specialized.StringCollection personDocs)
		{

			if (personDocs.Contains((inx==0)?pd._Rezident:pd._Kontragent))
			{
				foreach(string _pd in personDocs)
				{
					if (inx==0)
					{
						if (!pd._Rezident.Equals(_pd)&&pd._Kontragent.Length==0)	{pd._Kontragent = _pd;  break;}
					}
					else
					{
						if (!pd._Kontragent.Equals(_pd)&&pd._Rezident.Length==0)	{pd._Rezident = _pd;  break;}
					}
				}
				if (pd._Rezident.Equals(pd._Kontragent))
				{
					foreach(string _pd in personDocs)
					{
						if (inx==0)
						{
							if (!_pd.Equals(pd._Rezident)) {pd._Kontragent = _pd; break;}
						}
						else
						{
							if (!_pd.Equals(pd._Kontragent)) {pd._Rezident = _pd;  break;}
						}
					}

				}
			}

		}

		void SwapFullInfo(int inx, string _oldValue)
		{
			string _Person="";
			_Person = _oldValue;
			if (inx==0)
				pd._Kontragent = _Person;
			else
				pd._Rezident	= _Person;

		}


		#endregion

		#region Handlers

		private void DateDoc_V3EV_Changed(V3.KescoControl sender, V3.ChangedEventArgs e)
		{
			Rezident.RefreshRequired = Kontragent.RefreshRequired = Bank.RefreshRequired = true;
		}

		private void Person_V3EV_BeforeSearch(object sender, EventArgs e)
		{
			if( sender is V3.Person )
				SetPersonRestrictions((V3.Person)sender, pd._Date);
		}

		#region Исполнитель
		private void Rezident_PreRender(object sender, EventArgs e)
		{
			if (pd._Rezident.Length==0)
			{
				Rezident.ValueText="";
				return;
			}

			V2.Person p = pd.Rezident;
			if (p.Unavailable)
			{
				Rezident.ValueText="#"+p._ID;
				Rezident.Ntf.Add(NTF_PersonIsNotAvailable);
				return;
			}

			if(!p.Checked)	Rezident.Ntf.Add(NTF_PersonIsNotChecked);

			SetPersonValidAtNtf(Rezident, pd._Rezident, pd._Date);
		}

		private void Rezident_V3EV_Changed(V3.KescoControl sender, V3.ChangedEventArgs e)
		{

			if (e.OldValue.Equals(e.NewValue)) return;
			pd._Rezident=e.NewValue;


			if (pd._Persons.Length>0&&pd._Kontragent.Length==0)
			{
				System.Collections.Specialized.StringCollection personDocs=Kesco.Lib.Web.ConvertExtention.Convert.Str2Collection(pd._Persons);
				if 	(personDocs.Count==2) {ChangeWeakSwap(0, personDocs);return;}
			} //проставляем второе лицо по документу
			if (pd._Rezident.Equals(pd._Kontragent) && pd._Rezident.Length>0){SwapFullInfo(0,e.OldValue); return;} // меняем местами лиц


			if (pd._Contract.Length==0) Contract.TryFindSingleValue();
		}
		#endregion


		#region Заказчик
		private void Kontragent_PreRender(object sender, EventArgs e)
		{
			if (pd._Kontragent.Length==0)
			{
				Kontragent.ValueText="";
				return;
			}

			V2.Person p = pd.Kontragent;
			if (p.Unavailable)
			{
				Kontragent.ValueText="#"+p._ID;
				Kontragent.Ntf.Add(NTF_PersonIsNotAvailable);
				return;
			}

			if(!p.Checked)	Kontragent.Ntf.Add(NTF_PersonIsNotChecked);

			SetPersonValidAtNtf(Kontragent, pd._Kontragent, pd._Date);
		}

		private void Kontragent_V3EV_Changed(V3.KescoControl sender, V3.ChangedEventArgs e)
		{
			if (e.OldValue.Equals(e.NewValue)) return;
			pd._Kontragent=e.NewValue;

			if (pd._Persons.Length>0&&pd._Rezident.Length==0)
			{
				System.Collections.Specialized.StringCollection personDocs=Kesco.Lib.Web.ConvertExtention.Convert.Str2Collection(pd._Persons);
				if 	(personDocs.Count==2) {ChangeWeakSwap(1, personDocs); return;}
			}  //проставляем второе лицо по документу


			if (pd._Rezident.Equals(pd._Kontragent) && pd._Kontragent.Length>0){SwapFullInfo(1,e.OldValue); return;} // меняем местами лиц


			if (pd._Contract.Length==0) Contract.TryFindSingleValue();
		}
		#endregion


		private void Contract_PreRender(object sender, EventArgs e)
		{
			if (pd._Contract.Length==0)
			{
				Contract.ValueText="";
				return;
			}

			V2.Docs.Dogovora.Dogovor d = pd.Contract;
			if (d.Unavailable)
			{
				Contract.ValueText="#"+d._ID;
				Contract.Ntf.Add(_Msg_ДокументНеДоступен);
				return;
			}
			if (d.DataUnavailable)
			{
				Contract.Ntf.Add(_Msg_ДокументНетЭФ);
				return;
			}

//			if( !d.SignedByRole( V2.Corporate.Role._АдминистраторДоговоров ) )
//				Contract.Ntf.Add( NTF_DogovorIsNotSignedByAdministrator );

			if (pd.Contract._Type.Equals(Kesco.Lib.Web.DocTypes.DocType._DogovorKontrakt)||
					pd.Contract._Type.Equals(Kesco.Lib.Web.DocTypes.DocType._DogovorPostavka))
				if (!pd.Contract.IsValidAt(Kesco.Lib.Web.ConvertExtention.Convert.Str2DateTime(pd._Date,DateTime.Today)))
					Contract.Ntf.Add(_Msg_ДоговорНеСоответствуетПоДате);
		}
		private void Contract_V3EV_BeforeSearch(object sender, EventArgs e)
		{
			Contract.DataSource.Person.Clear();
			if(pd._Rezident.Length>0) Contract.DataSource.Person.Add(int.Parse(pd._Rezident));
			if(pd._Kontragent.Length>0) Contract.DataSource.Person.Add(int.Parse(pd._Kontragent));
			Contract.DataSource.Person.Fixed=Contract.DataSource.Person.Enabled=(Contract.DataSource.Person.Count>0);
		}
		private void Contract_V3EV_Changed(V3.KescoControl sender, V3.ChangedEventArgs e)
		{
			if (e.OldValue.Equals(e.NewValue)) return;
			pd._Contract=e.NewValue;


			Contract_InfoClear();
			Contract_InfoSet();
		}

		void Contract_InfoClear()
		{

		}

		void Contract_InfoSet()
		{
			V3CS_RefreshDogovorKurator();
			if(pd._Contract.Length>0)
			{

				V2.Docs.Dogovora.Dogovor  d = pd.Contract;
				if (d.Unavailable) return;

				if(!d.DataUnavailable)
				{
					//устанавливаем параметры, если они не установлены
					if (pd._Rezident.Length==0)
					{
						pd._Rezident=(pd._Kontragent.Equals(d._Person1))?d._Person2:d._Person1;

					}
					if (pd._Kontragent.Length==0)
					{
						pd._Kontragent=(pd._Rezident.Equals(d._Person2))?d._Person1:d._Person2;

					}

					if (pd._Currency.Length==0) pd._Currency=pd.Contract._Valyuta;
				}


				Rezident.RefreshRequired=true;
				Kontragent.RefreshRequired=true;

				Currency.RefreshRequired=true;
			}
		}


		private void Currency_V3EV_Changed(V3.KescoControl sender, V3.ChangedEventArgs e)
		{
			Summa.RefreshRequired=true;
			SummaRUR.RefreshRequired = true;
			V3CS_RefreshKurs2Data();
		}

		private void Summa_PreRender(object sender, EventArgs e)
		{
			if (pd._Currency.Length>0)
				Summa.MinScale=Summa.MaxScale=pd.Currency.GetScale4Unit(pd.Currency._Unit,0);
			else
				Summa.MinScale=Summa.MaxScale=0;
		}
		private void Summa_V3EV_Changed(V3.KescoControl sender, V3.ChangedEventArgs e)
		{
			SummaRUR.RefreshRequired = true;
			V3CS_RefreshKurs2Data();
		}

		private void KonvCurs_V3EV_Changed(V3.KescoControl sender, V3.ChangedEventArgs e)
		{
			SummaRUR.RefreshRequired = true;
			V3CS_RefreshPlus();
			V3CS_RefreshPercent();
			DisplayShortDateKurs();
			V3CS_RefreshKurs2Data();

		}

		private void SumPercent_V3EV_Changed(V3.KescoControl sender, V3.ChangedEventArgs e)
		{
			SummaRUR.RefreshRequired = true;
			V3CS_RefreshKurs2Data();
		}


		private void KursFromDate_V3EV_Changed(V3.KescoControl sender, V3.ChangedEventArgs e)
		{
			if (pd._Currency.Length==0)
			{
				V3CS_Alert("Не указана валюта цены!");
				return;
			}

			if (e.NewValue.Length != 0)
				pd._SumPercent= Kesco.Lib.Web.ConvertExtention.Convert.Decimal2Str(GetKursForCurrentCurrency(), pd.CurrencyScale * 2);
			SummaRUR.RefreshRequired = true;
			V3CS_RefreshKurs2Data();
		}
		private void SummaRUR_PreRender(object sender, EventArgs e)
		{
			if (pd._Summa.Length == 0 || pd._Currency.Length == 0 || pd.Currency._Oklt.Equals("RUB")
				|| pd._SumPercent.Length == 0 || pd._KonvCurs.Length == 0)
			{
				((V3.Label) sender).Value = "";
				return;
			}
			System.IO.StringWriter w = new System.IO.StringWriter();

			DateTime d = (pd._Date.Length!=0) ? pd.Date : DateTime.Today;

			if (!pd._KonvCurs.Equals("2"))
				w.Write("<span style=\"color:gray;\">на {0}:</span> ", d.ToString("dd.MM.yyyy"));

			RenderNumber(w, Kesco.Lib.Web.ConvertExtention.Convert.Decimal2Str(pd.ConvertSummaToRUR(d), pd.CurrencyScale), pd.CurrencyScale);
			w.Write(" " + Kesco.Lib.Web.DataObjectModel.Env.RusCurrency.CurrencySymbol);
			((V3.Label) sender).Value = w.ToString();
		}


		private void DateOff_V3EV_Changed(V3.KescoControl sender, V3.ChangedEventArgs e)
		{
		}

		private void Bank_PreRender( object sender, EventArgs e )
		{
			SetPersonValidAtNtf(Bank, pd._Bank, pd._Date);
		}

		private void Bank_V3EV_Changed(V3.KescoControl sender, V3.ChangedEventArgs e)
		{

		}

		#endregion

		#region UE
		protected bool ContractUE
		{
			get
			{
				bool UE=false;

				if (pd._Contract.Length>0&&!pd.Contract.Unavailable&&!pd.Contract.DataUnavailable)
				{
					V2.Docs.Doc dc=new V2.Docs.Doc(pd._Contract);
					if (dc._Type.Equals(Kesco.Lib.Web.DocTypes.DocType._DogovorKontrakt)||dc._Type.Equals(Kesco.Lib.Web.DocTypes.DocType._DogovorPostavka))
						UE=pd.Contract.UE;
				}

				return UE;
			}
		}

		#endregion

		#region KonvKurs

		private void SetDisplayKurs(string _ckecked)
		{
			if (_ckecked.Equals("1"))
			{
				if (pd._Contract.Length==0)
				{
					V3CS_Alert("Невозможно использовать валютную оговорку, т.к. не указан контракт!");
					CheckValOgovor(false);
					return;
				}
				if (!ContractUE)
				{
					V3CS_Alert("Невозможно использовать валютную оговорку, т.к. расчеты по контракту не в у.е.!");
					CheckValOgovor(false);

					return;
				}

				ShowRowKonvKurs(true);
				return;
			}

			pd._KonvCurs="";
			pd._SumPercent="";
			V3CS_RefreshPlus();
			V3CS_RefreshPercent();
			ShowRowKonvKurs(false);

		}

		private void ShowRowKonvKurs(bool visible)
		{
			JS.Write("if (document.getElementById('trKonvKurs')) document.getElementById('trKonvKurs').style.display='"+(visible?"block":"none") +"';");
		}

		private void CheckValOgovor(bool check)
		{
			JS.Write("if (document.getElementById('ValOgovor')) document.getElementById('ValOgovor').checked=" + (check?"true":"false") + ";");
		}


		#endregion

		#region Render

		void V3CS_RefreshDogovorKurator()
		{
			System.IO.StringWriter w = new System.IO.StringWriter();
			RenderDogovorKurator(w);
			JS.Write("document.getElementById('divKurator').innerHTML={0};",AddJSArg(w.ToString()));
		}

		protected void RenderDogovorKurator(System.IO.TextWriter w)
		{
			if (pd._Contract.Length==0||pd.Contract.Unavailable||pd.Contract.DataUnavailable) return;
			if (pd.Contract._Kurator.Length==0) return;
			if (pd.Contract.Kurator.Unavailable) return;
			w.Write("<nobr>Куратор:");
			RenderEmployee(w,pd.Contract.Kurator);
			w.Write("</nobr>");
		}


		void V3CS_RefreshPlus()
		{
			System.IO.StringWriter w = new System.IO.StringWriter();
			RenderPlus(w);
			JS.Write("if (document.getElementById('divPlus')) document.getElementById('divPlus').innerHTML={0};",AddJSArg(w.ToString()));

		}
		protected void RenderPlus(System.IO.TextWriter w)
		{
			if (!pd._KonvCurs.Equals("2")) w.Write("+");
			else w.Write("=");
		}


		void V3CS_RefreshPercent()
		{
			System.IO.StringWriter w = new System.IO.StringWriter();
			RenderPercent(w);
			JS.Write("if (document.getElementById('divPercent')) document.getElementById('divPercent').innerHTML={0};",AddJSArg(w.ToString()));
		}
		protected void RenderPercent(System.IO.TextWriter w)
		{
			if (!pd._KonvCurs.Equals("2")) w.Write("%");
			else w.Write("р.");
		}

		void V3CS_RefreshKurs2Data()
		{
			System.IO.StringWriter w = new System.IO.StringWriter();
			RenderKurs2Data(w);

			if (w.ToString().Length == 0 || IsPrintVersion || !DocEditable)
				JS.Write("document.getElementById('Kurs2DataArea').style.display = 'none';");
			else
				JS.Write("document.getElementById('Kurs2DataArea').style.display = 'block';document.getElementById('Kurs2DataArea').innerHTML={0};", AddJSArg(w.ToString()));
		}
		protected void RenderKurs2Data(System.IO.TextWriter w)
		{
			if (pd.Currency == null || pd._Currency == "183" || pd._KonvCurs != "2" || KursFromDate.Value.Length == 0)
				return;

			if (Kesco.Lib.Web.ConvertExtention.Convert.Decimal2Str(GetKursForCurrentCurrency(), pd.CurrencyScale) == pd._SumPercent)
				w.Write(string.Format("<span>на дату: {0}</span>", KursFromDate.ValueDateTime.ToShortDateString()));

		}


		protected decimal GetKursForCurrentCurrency()
		{
			return pd.Currency.GetKursCbrf(KursFromDate.ValueDateTime);

		}

		protected void DisplayShortDateKurs()
		{
			JS.Write(string.Format("document.getElementById('divKursFromDate').style.display = '{0}';", (pd._Currency.Length == 0 || !pd._KonvCurs.Equals("2") || IsPrintVersion || !DocEditable ? "none" : "block")));
		}
		#endregion

	}
}
