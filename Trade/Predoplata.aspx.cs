using System;
using System.Collections;
using System.Collections.Specialized;
using System.Data;

using Kesco.Lib.Web.DataObjectModel.Business.V2.Resources;
using Kesco.Lib.Web.DBManager;

using V2 = Kesco.Lib.Web.DataObjectModel.Business.V2;
using V3 = Kesco.Lib.Web.DataObjectModel.Web.V3;


namespace Trade
{
	public partial class Predoplata : V3.DocPage
	{
		#region Declare control


		//процент предоплаты
		//срок предоплаты

		#endregion

		#region CONST

		const string _Msg_ЛицоНеДоступно = "лицо не доступно";
		const string _Msg_ЛицоНеПроверено = "лицо не проверено";
		const string _Msg_ЛицоНазвание = "у лица отсутствует краткое название";
		const string _Msg_ЛицоАдрес = "не указан адрес";
		const string _Msg_ЛицоАдресЮридический = "у лица отсутствует юридический адрес";
		const string _Msg_ЛицоРеквизиты = "у лица отсутствует реквизиты на {0}";
		const string _Msg_ЛицоИНН = "у лица отсутствует инн";
		const string _Msg_ЛицоКПП = "у лица отсутствует кпп";

		const string _Msg_СчетНеДоступен = "банковский счет не доступен";
		const string _Msg_СчетНеДействует = "банковский счет не действует";
		const string _Msg_СчетВалютаДокумента = "валюта банковского счета не соответствует валюте документа";
		const string _Msg_СчетНеПоДоговору = "банковский счет не соответствует счету в договоре";
		const string _Msg_СчетНеПоПриложению = "банковский счет не соответствует счету в приложении";
		const string _Msg_СчетБанкНеПроверен = "банк не проверен";
		const string _Msg_СчетРеквизитыБанка = "у банка отсутствует реквизиты на {0}";
		const string _Msg_СчетНазваниеБанка = "у банка отсутствует краткое название";
		const string _Msg_СчетКСБанка = "у банка отсутствует кор.счет";
		const string _Msg_СчетНеБанк = "лицо не является банком";
		const string _Msg_СчетПродавца = "банковский счет не соответствует продавцу";
		const string _Msg_СчетПокупателя = "банковский счет не соответствует покупателю";

		const string _Msg_ДокументНеДоступен = "документ не доступен";
		const string _Msg_ДокументНетЭФ = "документ не имеет эл. формы";

		const string _Msg_ДоговорВалюта = "валюта оплаты не соответствует валюте оплаты в договоре";
		const string _Msg_ПриложениеВалюта = "валюта оплаты не соответствует валюте оплаты в приложении";

		#endregion

		public V2.Docs.SCH.Predoplata sch;

		int ParentId
		{
			get
			{
				return GetQueryStringIntParameter("ParentId");
			}
		}


		void SetBinder()
		{
			DocDate.Binder = new V3.Binder(sch, "_Date");

			Currency.Binder = new V3.Binder(sch, "_Currency");

			Prodavets.Binder = new V3.Binder(sch, "_Prodavets");
			ProdavetsName.Binder = new V3.Binder(sch, "_ProdavetsName");
			ProdavetsINN.Binder = new V3.Binder(sch, "_ProdavetsINN");
			ProdavetsKPP.Binder = new V3.Binder(sch, "_ProdavetsKPP");
			ProdavetsAddress.Binder = new V3.Binder(sch, "_ProdavetsAddress");
			ProdavetsKontact.Binder = new V3.Binder(sch, "_ProdavetsKontact");
			ProdavetsRSSklad.Binder = new V3.Binder(sch, "_ProdavetsRSSklad");
			ProdavetsRS.Binder = new V3.Binder(sch, "_ProdavetsRS");
			ProdavetsBank.Binder = new V3.Binder(sch, "_ProdavetsBank");
			ProdavetsBIK.Binder = new V3.Binder(sch, "_ProdavetsBIK");
			ProdavetsKS.Binder = new V3.Binder(sch, "_ProdavetsKS");
			ProdavetsFilial.Binder = new V3.Binder(sch, "_ProdavetsFilial");

			RukovoditelText.Binder = new V3.Binder(sch, "_RukovoditelText");
			BuhgalterText.Binder = new V3.Binder(sch, "_BuhgalterText");
			BuhgalterTextAccount.Binder = new V3.Binder(sch, "_BuhgalterTextAccount");

			Pokupatel.Binder = new V3.Binder(sch, "_Pokupatel");
			PokupatelName.Binder = new V3.Binder(sch, "_PokupatelName");
			PokupatelINN.Binder = new V3.Binder(sch, "_PokupatelINN");
			PokupatelKPP.Binder = new V3.Binder(sch, "_PokupatelKPP");
			PokupatelAddress.Binder = new V3.Binder(sch, "_PokupatelAddress");
			PokupatelKontact.Binder = new V3.Binder(sch, "_PokupatelKontact");
			PokupatelRSSklad.Binder = new V3.Binder(sch, "_PokupatelRSSklad");
			PokupatelRS.Binder = new V3.Binder(sch, "_PokupatelRS");
			PokupatelBank.Binder = new V3.Binder(sch, "_PokupatelBank");
			PokupatelBIK.Binder = new V3.Binder(sch, "_PokupatelBIK");
			PokupatelKS.Binder = new V3.Binder(sch, "_PokupatelKS");
			PokupatelFilial.Binder = new V3.Binder(sch, "_PokupatelFilial");

			Dogovor.Binder = new V3.Binder(sch, "_Dogovor");
			DogovorText.Binder = new V3.Binder(sch, "_DogovorText");
			Prilozhenie.Binder = new V3.Binder(sch, "_Prilozhenie");
			Primechanie.Binder = new V3.Binder(sch, "_Primechanie");

			Srok.Binder = new V3.Binder(sch, "_Srok");
			SrokPostavki.Binder = new V3.Binder(sch, "_SrokPostavki");

			PrePayPercent.Binder = new V3.Binder(sch, "_PrePayPercent");
			PrePaySrok.Binder = new V3.Binder(sch, "_PrePaySrok");
		}


		void SetDataSource()
		{
			if (!postRequest)
				V2.Resources.Currency.FillItems(Currency.Items);
		}


		void SetValidators()
		{
			DocDate.Validator = new V3.RequiredValidator();

			if (sch.CurrencyField.IsRequired)
				Currency.Validator = new V3.RequiredValidator();

			if (sch.ProdavetsField.IsRequired)
				Prodavets.Validator = new V3.RequiredValidator();
			if (sch.ProdavetsNameField.IsRequired)
				ProdavetsName.Validator = new V3.RequiredValidator();
			if (sch.ProdavetsAddressField.IsRequired)
				ProdavetsAddress.Validator = new V3.RequiredValidator();
			if (sch.ProdavetsINNField.IsRequired)
				ProdavetsINN.Validator = new V3.RequiredValidator();
			if (sch.ProdavetsKPPField.IsRequired)
				ProdavetsKPP.Validator = new V3.RequiredValidator();

			if (sch.ProdavetsRSSkladField.IsRequired)
				ProdavetsRSSklad.Validator = new V3.RequiredValidator();
			if (sch.ProdavetsRSField.IsRequired)
				ProdavetsRS.Validator = new V3.RequiredValidator();
			if (sch.ProdavetsBankField.IsRequired)
				ProdavetsBank.Validator = new V3.RequiredValidator();
			if (sch.ProdavetsBIKField.IsRequired)
				ProdavetsBIK.Validator = new V3.RequiredValidator();
			if (sch.ProdavetsKSField.IsRequired)
				ProdavetsKS.Validator = new V3.RequiredValidator();

			if (sch.PokupatelField.IsRequired)
				Pokupatel.Validator = new V3.RequiredValidator();
			if (sch.PokupatelNameField.IsRequired)
				PokupatelName.Validator = new V3.RequiredValidator();
			if (sch.PokupatelINNField.IsRequired)
				PokupatelINN.Validator = new V3.RequiredValidator();

			if (sch.PokupatelAddressField.IsRequired)
				PokupatelAddress.Validator = new V3.RequiredValidator();
			if (sch.PokupatelKPPField.IsRequired)
				PokupatelKPP.Validator = new V3.RequiredValidator();

			if (sch.PokupatelRSSkladField.IsRequired)
				PokupatelRSSklad.Validator = new V3.RequiredValidator();
			if (sch.PokupatelRSField.IsRequired)
				PokupatelRS.Validator = new V3.RequiredValidator();
			if (sch.PokupatelBankField.IsRequired)
				PokupatelBank.Validator = new V3.RequiredValidator();
			//if (sch.PokupatelBIKField.IsRequired)		PokupatelBIK.Validator = new V3.RequiredValidator();
			if (sch.PokupatelKSField.IsRequired)
				PokupatelKS.Validator = new V3.RequiredValidator();

			if (sch.DogovorField.IsRequired)
				Dogovor.Validator = new V3.RequiredValidator();
			if (sch.DogovorTextField.IsRequired)
				DogovorText.Validator = new V3.RequiredValidator();
			if (sch.PrilozhenieField.IsRequired)
				Prilozhenie.Validator = new V3.RequiredValidator();

			if (sch.PrimechanieField.IsRequired)
				Primechanie.Validator = new V3.RequiredValidator();
			if (sch.SrokField.IsRequired)
				Srok.Validator = new V3.RequiredValidator();
			if (sch.SrokPostavkiField.IsRequired)
				SrokPostavki.Validator = new V3.RequiredValidator();

			if (sch.PrePayPercentField.IsRequired)
				PrePayPercent.Validator = new V3.RequiredValidator();
			if (sch.PrePaySrokField.IsRequired)
				PrePaySrok.Validator = new V3.RequiredValidator();
		}


		void SetConstFilter()
		{
			ProdavetsRSSklad.CLID = 18;
			ProdavetsRSSklad.DataSource.Type.Add(V2.Persons.SkladType._RS);
			ProdavetsRSSklad.DataSource.Type.Add(V2.Persons.SkladType._VS);
			ProdavetsRSSklad.DataSource.Type.Add(V2.Persons.SkladType._VSTranzit);
			ProdavetsRSSklad.DataSource.Type.Fixed = ProdavetsRSSklad.DataSource.Type.Enabled = true;

			PokupatelRSSklad.CLID = 18;
			PokupatelRSSklad.DataSource.Type.Add(V2.Persons.SkladType._RS);
			PokupatelRSSklad.DataSource.Type.Add(V2.Persons.SkladType._VS);
			PokupatelRSSklad.DataSource.Type.Add(V2.Persons.SkladType._VSTranzit);
			PokupatelRSSklad.DataSource.Type.Fixed = PokupatelRSSklad.DataSource.Type.Enabled = true;

			SetBaseDocTypes(Dogovor, sch.DogovorField._ID);

			SetBaseDocTypes(Prilozhenie, sch.PrilozhenieField._ID);

			SetBaseDocTypes(ZvkB, sch.ZvkBField._ID);
		}


		void SetHandlers()
		{
			DocDate.V3EV_Changed += new V3.ChangedEventHandler(DateDoc_V3EV_Changed);

			Currency.PreRender += new EventHandler(Currency_PreRender);
			Currency.V3EV_Changed += new V3.ChangedEventHandler(Currency_V3EV_Changed);

			Prodavets.PreRender += new EventHandler(Prodavets_PreRender);
			Prodavets.V3EV_BeforeSearch += new EventHandler(Person_V3EV_BeforeSearch);
			Prodavets.V3EV_Changed += new V3.ChangedEventHandler(Prodavets_V3EV_Changed);
			if (sch.ProdavetsNameField.IsRequired)
				ProdavetsName.V3EV_Changed += new V3.ChangedEventHandler(ProdavetsName_V3EV_Changed);
			if (sch.ProdavetsINNField.IsRequired)
				ProdavetsINN.V3EV_Changed += new V3.ChangedEventHandler(ProdavetsINN_V3EV_Changed);
			if (sch.ProdavetsKPPField.IsRequired)
				ProdavetsKPP.V3EV_Changed += new V3.ChangedEventHandler(ProdavetsKPP_V3EV_Changed);

			if (sch.ProdavetsAddressField.IsRequired)
				ProdavetsAddress.V3EV_Changed += new V3.ChangedEventHandler(ProdavetsAddress_V3EV_Changed);
			if (sch.ProdavetsKontactField.IsRequired)
				ProdavetsKontact.V3EV_Changed += new V3.ChangedEventHandler(ProdavetsKontact_V3EV_Changed);

			ProdavetsRSSklad.PreRender += new EventHandler(ProdavetsRSSklad_PreRender);
			ProdavetsRSSklad.V3EV_BeforeSearch += new EventHandler(ProdavetsRSSklad_V3EV_BeforeSearch);
			ProdavetsRSSklad.V3EV_Changed += new V3.ChangedEventHandler(ProdavetsRSSklad_V3EV_Changed);
			if (sch.ProdavetsRSField.IsRequired)
				ProdavetsRS.V3EV_Changed += new V3.ChangedEventHandler(ProdavetsRS_V3EV_Changed);
			if (sch.ProdavetsBankField.IsRequired)
				ProdavetsBank.V3EV_Changed += new V3.ChangedEventHandler(ProdavetsBank_V3EV_Changed);
			if (sch.ProdavetsBIKField.IsRequired)
				ProdavetsBIK.V3EV_Changed += new V3.ChangedEventHandler(ProdavetsBIK_V3EV_Changed);
			if (sch.ProdavetsKSField.IsRequired)
				ProdavetsKS.V3EV_Changed += new V3.ChangedEventHandler(ProdavetsKS_V3EV_Changed);
			if (sch.ProdavetsFilialField.IsRequired)
				ProdavetsFilial.V3EV_Changed += new V3.ChangedEventHandler(ProdavetsFilial_V3EV_Changed);

			Rukovoditel.PreRender += new EventHandler(Rukovoditel_PreRender);
			Rukovoditel.V3EV_BeforeSearch += new EventHandler(Rukovoditel_V3EV_BeforeSearch);
			Rukovoditel.V3EV_Changed += new V3.ChangedEventHandler(Rukovoditel_V3EV_Changed);
			if (sch.RukovoditelTextField.IsRequired)
				RukovoditelText.V3EV_Changed += new V3.ChangedEventHandler(RukovoditelText_V3EV_Changed);

			Buhgalter.PreRender += new EventHandler(Buhgalter_PreRender);
			Buhgalter.V3EV_Changed += new V3.ChangedEventHandler(Buhgalter_V3EV_Changed);
			if (sch.BuhgalterTextField.IsRequired)
				BuhgalterText.V3EV_Changed += new V3.ChangedEventHandler(BuhgalterText_V3EV_Changed);
			Buhgalter.V3EV_BeforeSearch += new EventHandler(Buhgalter_V3EV_BeforeSearch);

			BuhgalterAccount.PreRender += new EventHandler(BuhgalterAccount_PreRender);
			BuhgalterAccount.V3EV_Changed += new V3.ChangedEventHandler(BuhgalterAccount_V3EV_Changed);
			if (sch.BuhgalterTextAccountField.IsRequired)
				BuhgalterTextAccount.V3EV_Changed += new V3.ChangedEventHandler(BuhgalterTextAccount_V3EV_Changed);
			BuhgalterAccount.V3EV_BeforeSearch += new EventHandler(BuhgalterAccount_V3EV_BeforeSearch);

			Pokupatel.PreRender += new EventHandler(Pokupatel_PreRender);
			Prodavets.V3EV_BeforeSearch += new EventHandler(Person_V3EV_BeforeSearch);
			Pokupatel.V3EV_Changed += new V3.ChangedEventHandler(Pokupatel_V3EV_Changed);
			if (sch.PokupatelNameField.IsRequired)
				PokupatelName.V3EV_Changed += new V3.ChangedEventHandler(PokupatelName_V3EV_Changed);
			if (sch.PokupatelINNField.IsRequired)
				PokupatelINN.V3EV_Changed += new V3.ChangedEventHandler(PokupatelINN_V3EV_Changed);
			if (sch.PokupatelKPPField.IsRequired)
				PokupatelKPP.V3EV_Changed += new V3.ChangedEventHandler(PokupatelKPP_V3EV_Changed);

			if (sch.PokupatelAddressField.IsRequired)
				PokupatelAddress.V3EV_Changed += new V3.ChangedEventHandler(PokupatelAddress_V3EV_Changed);
			if (sch.PokupatelKontactField.IsRequired)
				PokupatelKontact.V3EV_Changed += new V3.ChangedEventHandler(PokupatelKontact_V3EV_Changed);

			PokupatelRSSklad.PreRender += new EventHandler(PokupatelRSSklad_PreRender);
			PokupatelRSSklad.V3EV_BeforeSearch += new EventHandler(PokupatelRSSklad_V3EV_BeforeSearch);
			PokupatelRSSklad.V3EV_Changed += new V3.ChangedEventHandler(PokupatelRSSklad_V3EV_Changed);
			if (sch.PokupatelRSField.IsRequired)
				PokupatelRS.V3EV_Changed += new V3.ChangedEventHandler(PokupatelRS_V3EV_Changed);
			if (sch.PokupatelBankField.IsRequired)
				PokupatelBank.V3EV_Changed += new V3.ChangedEventHandler(PokupatelBank_V3EV_Changed);
			if (sch.PokupatelBIKField.IsRequired)
				PokupatelBIK.V3EV_Changed += new V3.ChangedEventHandler(PokupatelBIK_V3EV_Changed);
			if (sch.PokupatelKSField.IsRequired)
				PokupatelKS.V3EV_Changed += new V3.ChangedEventHandler(PokupatelKS_V3EV_Changed);
			if (sch.PokupatelFilialField.IsRequired)
				PokupatelFilial.V3EV_Changed += new V3.ChangedEventHandler(PokupatelFilial_V3EV_Changed);

			Dogovor.PreRender += new EventHandler(Dogovor_PreRender);
			Dogovor.V3EV_BeforeSearch += new EventHandler(Dogovor_V3EV_BeforeSearch);
			Dogovor.V3EV_Changed += new V3.ChangedEventHandler(Dogovor_V3EV_Changed);

			Prilozhenie.PreRender += new EventHandler(Prilozhenie_PreRender);
			Prilozhenie.V3EV_BeforeSearch += new EventHandler(Prilozhenie_V3EV_BeforeSearch);
			Prilozhenie.V3EV_Changed += new V3.ChangedEventHandler(Prilozhenie_V3EV_Changed);

			if (sch.PrimechanieField.IsRequired)
				Primechanie.V3EV_Changed += new V3.ChangedEventHandler(Primechanie_V3EV_Changed);

			Srok.V3EV_Changed += new V3.ChangedEventHandler(Srok_V3EV_Changed);
			SrokPostavki.V3EV_Changed += new V3.ChangedEventHandler(SrokPostavki_V3EV_Changed);
			SrokPostavki.PreRender += new EventHandler(SrokPostavki_PreRender);
			#region Заявки
			ZvkB.V3EV_BeforeSearch += new EventHandler(ZvkB_V3EV_BeforeSearch);
			ZvkB.V3EV_Changed += new V3.ChangedEventHandler(ZvkB_V3EV_Changed);
			#endregion
		}


		void SetControlFocusOrder()
		{
			if (sch.New)
				ctrlAfterNumber = DocDate;
			DocName.NextControl = Currency;

			Currency.NextControl = Prodavets;
			Prodavets.NextControl = ProdavetsRSSklad;

			ProdavetsRSSklad.NextControl = Rukovoditel;
			Rukovoditel.NextControl = RukovoditelText;
			RukovoditelText.NextControl = Buhgalter;
			Buhgalter.NextControl = BuhgalterText;
			BuhgalterText.NextControl = BuhgalterAccount;
			BuhgalterAccount.NextControl = BuhgalterTextAccount;
			BuhgalterTextAccount.NextControl = Pokupatel;

			Pokupatel.NextControl = PokupatelRSSklad;
			PokupatelRSSklad.NextControl = Dogovor;
			Dogovor.NextControl = Prilozhenie;
			Prilozhenie.NextControl = DocDescription;
			DocDescription.NextControl = Srok;
			//Srok.NextControl=ZvkB;
			Srok.NextControl = PrePayPercent;
			PrePayPercent.NextControl = PrePaySrok;
			PrePaySrok.NextControl = ZvkB;
			ZvkB.NextControl = SrokPostavki;
			SrokPostavki.NextControl = Primechanie;
		}


		void SetMasterControl()
		{
			ProdavetsName.Master = Prodavets;
			ProdavetsRS.Master = ProdavetsRSSklad;
			PokupatelName.Master = Pokupatel;
			PokupatelRS.Master = PokupatelRSSklad;
		}


		void SetReadOnly()
		{
			ProdavetsName.ReadOnly = ProdavetsINN.ReadOnly = ProdavetsAddress.ReadOnly =

			ProdavetsBank.ReadOnly = ProdavetsBIK.ReadOnly = ProdavetsRS.ReadOnly =
			ProdavetsKS.ReadOnly = ProdavetsFilial.ReadOnly =

			PokupatelName.ReadOnly = PokupatelINN.ReadOnly = PokupatelAddress.ReadOnly =

			PokupatelBank.ReadOnly = PokupatelBIK.ReadOnly = PokupatelRS.ReadOnly =
			PokupatelKS.ReadOnly = PokupatelFilial.ReadOnly =
			DogovorText.ReadOnly = true;

			Prodavets.ReadOnly =
				ProdavetsRSSklad.ReadOnly =
				ProdavetsKPP.ReadOnly =
				ProdavetsKontact.ReadOnly =
				PokupatelKontact.ReadOnly =
				Pokupatel.ReadOnly =
				PokupatelRSSklad.ReadOnly =
				PokupatelKPP.ReadOnly =

				Dogovor.ReadOnly = Prilozhenie.ReadOnly =
				Currency.ReadOnly =
				Primechanie.ReadOnly =

				Rukovoditel.ReadOnly = RukovoditelText.ReadOnly =
				Buhgalter.ReadOnly = BuhgalterText.ReadOnly =
				BuhgalterAccount.ReadOnly = BuhgalterTextAccount.ReadOnly =
				Srok.ReadOnly = SrokPostavki.ReadOnly =
				PrePayPercent.ReadOnly = PrePaySrok.ReadOnly =
				ZvkB.ReadOnly = !DocEditable;
		}


		void SetInitValue()
		{
			Prodavets.WeakList = sch._Persons;
			Pokupatel.WeakList = sch._Persons;
			Srok.MinValue = "1";
			Srok.MaxValue = "30";
			Srok.MaxScale = Srok.MinScale = 0;
			PrePayPercent.MaxValue = "100";
			PrePayPercent.MinValue = "0";
			PrePaySrok.MinValue = "1";
			PrePaySrok.MaxValue = "30";

			if (!postRequest)
			{
				if (DocEditable && !IsPrintVersion)
				{
					if (sch.New || !IsInDocView)
						V3CS_SetFocus("DocNumber");
				}

				int parentId = ParentId;
				int docId = DocId;


				if (sch.New || sch.DataUnavailable)
				{
					PrePayPercent.Value = "100";
					PrePaySrok.Value = "7";

					if (parentId != 0)
					{
						V2.Docs.Doc d = new V2.Docs.Doc(parentId.ToString());
						if (!d.Unavailable && !d.DataUnavailable && d._Type.Equals(Kesco.Lib.Web.DocTypes.DocType._SchetPredoplata))
							SetSchDataBy_Sch(d);
					}
					else if (docId != 0)
					{
						if (sch.New || sch.DataUnavailable)
						{
							V2.Docs.Doc d = new V2.Docs.Doc(docId.ToString());
							if (!d.Unavailable && !d.DataUnavailable)
							{
								switch (d._Type)
								{
									case Kesco.Lib.Web.DocTypes.DocType._ZVKBuy:
										FillSchetBy_ZvkB(d._ID);
										break;
									default:
										FillSchByOtg(docId);
										break;
								}
							}
						}
					}
					else
						FillSchByDogovor();
				}


				V2.Docs.SCH.Predoplata.Position[] positions = sch.Positions;
				foreach (V2.Docs.SCH.Predoplata.Position pos in positions)
					pos.LongLiver = true;

				//Добавил Вован 13апреля2007
				if (!sch.New)
					return;
				if (sch._Prodavets.Length > 0)
					if (!sch.Prodavets.Unavailable && sch.Prodavets.HasBProject)
						sch.GenerateNumber = true;
				//Добавил Вован 13апреля2007
			}
		}

		#region Override
		protected override void CreateDoc(ref V2.Docs.Doc doc)
		{
			doc = sch = new V2.Docs.SCH.Predoplata(EntityID.ToString());
		}

		protected override bool CopyDataFrom(string _doc)
		{
			return true;
		}


		protected override void V3_Init()
		{
			Dogovor.AdvIcons = true;
			base.V3_Init();

			if (!postRequest)
			{
				if (UserSettings["person1"] == null)
					UserSettings["person1"] = "0";
				ShowDetails("1");
				if (UserSettings["person2"] == null)
					UserSettings["person2"] = "0";
				ShowDetails("2");
			}

			SetBinder();
			SetDataSource();
			SetValidators();
			SetConstFilter();
			SetHandlers();
			SetControlFocusOrder();
			SetMasterControl();
			SetReadOnly();
			SetInitValue();
		}

		private void ReGenerateNumber()
		{
			sch.GenerateNumber = true;
			this.V3CS_RefreshNumber();
		}

		protected override void V3_ProcessClientCommand(string name)
		{
			switch (name)
			{
				case "ReGenerateNumber":
					ReGenerateNumber();
					break;
				case "DownUp":
					ShowDetails(ElCmd.GetAttribute("arg0"));
					break;
				case "EditPosition":
					EditPosition(
										 ElCmd.GetAttribute("arg0"),    //КодПозиции
										 ElCmd.HasAttribute("arg1") ? ElCmd.GetAttribute("arg1") : null //dialogResult
										 );
					break;
				case "CopyPosition":
					CopyPosition(ElCmd.GetAttribute("arg0"));
					break;
				case "GetContact":
					GetContact(ElCmd.GetAttribute("arg0"), ElCmd.GetAttribute("arg1"), ElCmd.HasAttribute("arg2") ? ElCmd.GetAttribute("arg2") : null);
					break;
				default:
					base.V3_ProcessClientCommand(name);
					break;
			}
		}

		protected override void CheckBeforeSave(Hashtable ht)
		{
			base.CheckBeforeSave(ht);

			if (sch._Date.Length == 0)
			{
				ht.Add("X0", new V3.OnCheckNotification("Не указана дата счета.", true));
				DocDate.SetFocus();
				return;
			}

			bool UE;
			CheckFieldDogovorUE(out UE);
			if (!UE)
			{
				if (sch.CurrencyField.IsRequired && sch._Currency.Length == 0)
				{
					ht.Add("X0", new V3.OnCheckNotification("Не заполнено поле '" + sch.CurrencyField.Name + "'", true));
					Currency.SetFocus();
					return;
				}
			}

			if (sch.ProdavetsField.IsRequired && sch._Prodavets.Length == 0)
			{
				ht.Add("X0", new V3.OnCheckNotification("Не заполнено поле '" + sch.ProdavetsField.Name + "'", true));
				Prodavets.SetFocus();
				return;
			}
			if (sch.ProdavetsNameField.IsRequired && sch._ProdavetsName.Length == 0)
			{
				ht.Add("X0", new V3.OnCheckNotification("Не заполнено поле '" + sch.ProdavetsNameField.Name + "'", true));
				ShowDetails_Required("1");
				ProdavetsName.SetFocus();
				return;
			}
			if (sch.ProdavetsINNField.IsRequired && sch._ProdavetsINN.Length == 0)
			{
				ht.Add("X0", new V3.OnCheckNotification("Не заполнено поле '" + sch.ProdavetsINNField.Name + "'", true));
				ShowDetails_Required("1");
				ProdavetsINN.SetFocus();
				return;
			}
			if (sch.ProdavetsKPPField.IsRequired && sch._ProdavetsKPP.Length == 0)
			{
				ht.Add("X0", new V3.OnCheckNotification("Не заполнено поле '" + sch.ProdavetsKPPField.Name + "'", true));
				ShowDetails_Required("1");
				ProdavetsKPP.SetFocus();
				return;
			}
			if (sch.ProdavetsAddressField.IsRequired && sch._ProdavetsAddress.Length == 0)
			{
				ht.Add("X0", new V3.OnCheckNotification("Не заполнено поле '" + sch.ProdavetsAddressField.Name + "'", true));
				ShowDetails_Required("1");
				ProdavetsAddress.SetFocus();
				return;
			}
			if (sch.ProdavetsKontactField.IsRequired && sch._ProdavetsKontact.Length == 0)
			{
				ht.Add("X0", new V3.OnCheckNotification("Не заполнено поле '" + sch.ProdavetsKontactField.Name + "'", true));
				ShowDetails_Required("1");
				ProdavetsKontact.SetFocus();
				return;
			}
			if (sch.ProdavetsRSSkladField.IsRequired && sch._ProdavetsRSSklad.Length == 0)
			{
				ht.Add("X0", new V3.OnCheckNotification("Не заполнено поле '" + sch.ProdavetsRSSkladField.Name + "'", true));
				ShowDetails_Required("1");
				ProdavetsRSSklad.SetFocus();
				return;
			}
			if (sch.ProdavetsRSField.IsRequired && sch._ProdavetsRS.Length == 0)
			{
				ht.Add("X0", new V3.OnCheckNotification("Не заполнено поле '" + sch.ProdavetsRSField.Name + "'", true));
				ShowDetails_Required("1");
				ProdavetsRS.SetFocus();
				return;
			}
			if (sch.ProdavetsFilialField.IsRequired && sch._ProdavetsFilial.Length == 0)
			{
				ht.Add("X0", new V3.OnCheckNotification("Не заполнено поле '" + sch.ProdavetsFilialField.Name + "'", true));
				ShowDetails_Required("1");
				ProdavetsFilial.SetFocus();
				return;
			}

			if (sch.RukovoditelTextField.IsRequired && sch._RukovoditelText.Length == 0)
			{
				ht.Add("X0", new V3.OnCheckNotification("Не заполнено поле '" + sch.RukovoditelTextField.Name + "'", true));
				ShowDetails_Required("1");
				RukovoditelText.SetFocus();
				return;
			}
			if (sch.BuhgalterTextField.IsRequired && sch._BuhgalterText.Length == 0)
			{
				ht.Add("X0", new V3.OnCheckNotification("Не заполнено поле '" + sch.BuhgalterTextField.Name + "'", true));
				ShowDetails_Required("1");
				BuhgalterText.SetFocus();
				return;
			}

			if (sch.PokupatelField.IsRequired && sch._Pokupatel.Length == 0)
			{
				ht.Add("X0", new V3.OnCheckNotification("Не заполнено поле '" + sch.PokupatelField.Name + "'", true));
				Pokupatel.SetFocus();
				return;
			}
			if (sch.PokupatelNameField.IsRequired && sch._PokupatelName.Length == 0)
			{
				ht.Add("X0", new V3.OnCheckNotification("Не заполнено поле '" + sch.PokupatelNameField.Name + "'", true));
				ShowDetails_Required("2");
				PokupatelName.SetFocus();
				return;
			}
			if (sch.PokupatelINNField.IsRequired && sch._PokupatelINN.Length == 0)
			{
				ht.Add("X0", new V3.OnCheckNotification("Не заполнено поле '" + sch.PokupatelINNField.Name + "'", true));
				ShowDetails_Required("2");
				PokupatelINN.SetFocus();
				return;
			}
			if (sch.PokupatelKPPField.IsRequired && sch._PokupatelKPP.Length == 0)
			{
				ht.Add("X0", new V3.OnCheckNotification("Не заполнено поле '" + sch.PokupatelKPPField.Name + "'", true));
				ShowDetails_Required("2");
				PokupatelKPP.SetFocus();
				return;
			}
			if (sch.PokupatelAddressField.IsRequired && sch._PokupatelAddress.Length == 0)
			{
				ht.Add("X0", new V3.OnCheckNotification("Не заполнено поле '" + sch.PokupatelAddressField.Name + "'", true));
				ShowDetails_Required("2");
				PokupatelAddress.SetFocus();
				return;
			}
			if (sch.PokupatelKontactField.IsRequired && sch._PokupatelKontact.Length == 0)
			{
				ht.Add("X0", new V3.OnCheckNotification("Не заполнено поле '" + sch.PokupatelKontactField.Name + "'", true));
				ShowDetails_Required("2");
				PokupatelKontact.SetFocus();
				return;
			}
			if (sch.PokupatelRSSkladField.IsRequired && sch._PokupatelRSSklad.Length == 0)
			{
				ht.Add("X0", new V3.OnCheckNotification("Не заполнено поле '" + sch.PokupatelRSSkladField.Name + "'", true));
				ShowDetails_Required("2");
				PokupatelRSSklad.SetFocus();
				return;
			}
			if (sch.PokupatelRSField.IsRequired && sch._PokupatelRS.Length == 0)
			{
				ht.Add("X0", new V3.OnCheckNotification("Не заполнено поле '" + sch.PokupatelRSField.Name + "'", true));
				ShowDetails_Required("2");
				PokupatelRS.SetFocus();
				return;
			}
			if (sch.PokupatelFilialField.IsRequired && sch._PokupatelFilial.Length == 0)
			{
				ht.Add("X0", new V3.OnCheckNotification("Не заполнено поле '" + sch.PokupatelFilialField.Name + "'", true));
				ShowDetails_Required("2");
				PokupatelFilial.SetFocus();
				return;
			}
			if (sch.SrokField.IsRequired && sch._Srok.Length == 0)
			{
				ht.Add("X0", new V3.OnCheckNotification("Не заполнено поле '" + sch.SrokField.Name + "'.\n Укажите срок действия счета.\n В случае, если счет входящий и срок действия счета не указан, \n установите разумное(не более 7 дней) значение поля.", true));
				Srok.SetFocus();
				return;
			}

			if (sch.PrePayPercentField.IsRequired && sch._PrePayPercent.Length == 0)
			{
				ht.Add("X0", new V3.OnCheckNotification("Не заполнено поле '" + sch.PrePayPercentField.Name + "'.\n Укажите процент предоплаты.", true));
				PrePayPercent.SetFocus();
				return;
			}
			if (sch.PrePaySrokField.IsRequired && sch._PrePaySrok.Length == 0)
			{
				ht.Add("X0", new V3.OnCheckNotification("Не заполнено поле '" + sch.PrePaySrokField.Name + "'.\n Укажите срок предоплаты.", true));
				PrePaySrok.SetFocus();
				return;
			}

			SetKursAndScale(ht); //Получение курса и кратности по дате документа

			if (sch.PrimechanieField.IsRequired && sch._Primechanie.Length == 0)
			{
				ht.Add("X0", new V3.OnCheckNotification("Не заполнено поле '" + sch.PrimechanieField.Name + "'", true));
				Primechanie.SetFocus();
				return;
			}
			if (sch.PositionField.IsRequired && sch._Positions.Length == 0)
			{
				ht.Add("X0", new V3.OnCheckNotification("У документа не указано ни одной позиции.", true));
				return;
			}


			if (sch.PrilozhenieField.IsRequired && sch._Prilozhenie.Length == 0)
			{
				ht.Add("X0", new V3.OnCheckNotification("Не заполнено поле '" + sch.PrilozhenieField.Name + "'", true));
				Prilozhenie.SetFocus();
				return;
			}

			if (sch.DogovorField.IsRequired && sch._Dogovor.Length == 0)
			{
				ht.Add("X0", new V3.OnCheckNotification("Не заполнено поле '" + sch.DogovorField.Name + "'", true));
				Dogovor.SetFocus();
				return;
			}

			if (sch._Dogovor.Length > 0)
			{
				if (sch.Dogovor.Unavailable)
				{
					ht.Add("X0", new V3.OnCheckNotification("Документ #" + sch._Dogovor + " не доступен.", true));
					return;
				}
				if (sch.Dogovor._Type.Length > 0 && sch.Dogovor.Type.ChildOf(Kesco.Lib.Web.DocTypes.DocType._Dogovor))
				{
					V2.Docs.Dogovora.Prilozhenie prl = null;
					if (sch.Dogovor._VidVzaimoraschetov.Equals("0")) // по договору
					{
						for (int i = 0; i < sch.Dogovor.Prilozheniya.Length; i++)
						{
							if (sch.Dogovor.Prilozheniya[i].Unavailable)
							{
								ht.Add("X0", new V3.OnCheckNotification("Нет прямого доступа к договору, невозможно проверить приложения.", true));
								return;
							}

							if (sch.Dogovor.Prilozheniya[i].DataUnavailable)
							{
								ht.Add("X0", new V3.OnCheckNotification("Невозможно проверить приложение #" + sch.Dogovor.Prilozheniya[i]._ID + ", отсутствует эл.форма.", true));
								return;
							}

							if (sch.Dogovor.Prilozheniya[i].GetValidAtStatus(sch._Date.Length > 0 ? sch.Date : DateTime.Today).Equals(V2.ValidAtStatuses.Valid))
							{
								if (prl == null)
									prl = sch.Dogovor.Prilozheniya[i];
								else
								{
									ht.Add("X0", new V3.OnCheckNotification("На дату " + (sch._Date.Length > 0 ? sch.Date.ToString("dd.MM.yy г.") : DateTime.Today.ToString("dd.MM.yy г.")) + " действует более одного приложения к договору.", true));
									return;
								}
							}
						}
					}
					else if (sch.Dogovor._VidVzaimoraschetov.Equals("1")) //по приложению
					{
						if (sch._Prilozhenie.Length > 0)
						{
							if (sch.Prilozhenie.Unavailable)
							{
								ht.Add("X0", new V3.OnCheckNotification("Документ #" + sch._Prilozhenie + " не доступен.", true));
								return;
							}
							if (sch.Prilozhenie.DataUnavailable)
							{
								ht.Add("X0", new V3.OnCheckNotification("Документ #" + sch._Prilozhenie + " не имеет эл. формы.", true));
								return;
							}
						}
						else
						{
							ht.Add("X0", new V3.OnCheckNotification("Необходимо указать приложение, т.к. в договоре указано: детализация взаиморасчетов - «по приложению»", true));
							return;
						}
					}
				}
			}

			CheckPositionsBeforeSave(ht);
			SetDescription();
		}


		private void CheckPositionsBeforeSave(Hashtable ht)
		{
			if (sch._Positions.Length == 0)
				return;

			foreach (V2.Docs.SCH.Predoplata.Position pos in sch.Positions)
			{
				if (pos._Resource.Length == 0)
				{
					ht.Add("X0", new V3.OnCheckNotification("В позициях счета не указан ресурс", true));
					break;
				}
				if (pos._ResourceText.Length == 0)
				{
					ht.Add("X0", new V3.OnCheckNotification("В позициях счета не указано название ресурса", true));
					break;
				}
				if (pos._CostOutNDS.Length == 0 || (pos._CostOutNDS.Length > 0 && pos.CostOutNDS < 0))
				{
					ht.Add("X0", new V3.OnCheckNotification("В позициях счета не указана цена без ндс", true));
					break;
				}
				if (pos._StavkaNDS.Length == 0)
				{
					ht.Add("X0", new V3.OnCheckNotification("В позициях счета не указана ставка ндс", true));
					break;
				}
				if (pos._SummaOutNDS.Length == 0 || (pos._SummaOutNDS.Length > 0 && pos.SummaOutNDS < 0))
				{
					ht.Add("X0", new V3.OnCheckNotification("В позициях счета не указана сумма без ндс", true));
					break;
				}
				if (pos._SummaNDS.Length == 0)
				{
					ht.Add("X0", new V3.OnCheckNotification("В позициях счета не указана сумма ндс", true));
					break;
				}
				if (pos._Vsego.Length == 0 || (pos._Vsego.Length > 0 && pos.Vsego < 0))
				{
					ht.Add("X0", new V3.OnCheckNotification("В позициях счета не указана общая сумма по позиции", true));
					break;
				}
			}
		}


		private void SetDescription()
		{
			if (sch._Description.Length > 0)
				return;

			if (sch._Prodavets.Length > 0 && !sch.Prodavets.Unavailable)
				sch._Description = sch.Prodavets._Name;

			if (sch._Pokupatel.Length > 0 && !sch.Pokupatel.Unavailable)
				sch._Description += " на " + sch.Pokupatel._Name + ".";

			sch._Description += " Cумма " + sch.VsegoAll.ToString("N2");

			if (sch._Currency.Length > 0 && !sch.Currency.Unavailable)
				sch._Description += System.Web.HttpUtility.HtmlEncode(sch.Currency.CurrencySymbol);

		}
		protected override void RefreshView()
		{
			base.RefreshView();

			V3CS_RefreshDetailsProdavets();
			V3CS_RefreshDetailsPokupatel();

			Prodavets.RefreshRequired = true;
			ProdavetsName.RefreshRequired = true;
			ProdavetsRSSklad.RefreshRequired = true;
			ProdavetsRS.RefreshRequired = true;

			Pokupatel.RefreshRequired = true;
			PokupatelName.RefreshRequired = true;
			PokupatelRSSklad.RefreshRequired = true;
			PokupatelRS.RefreshRequired = true;

			if (postRequest)
			{
				V3CS_RefreshPositions();
				V3CS_RefreshNewLinkDoc();
				V3CS_RefreshPayments();
			}
			else
				V3CS_RefreshChange();

			V3CS_RefreshZvkBData();
		}

		protected override void RemoveBaseDoc(string _document, string _field)
		{
			base.RemoveBaseDoc(_document, _field);
		}

		protected override void RefreshViewBaseDocs()
		{
			base.RefreshViewBaseDocs();
			V3CS_RefreshZvkBData();
		}


		#endregion

		#region DocCopy

		void SetSchDataBy_Sch(V2.Docs.Doc d)
		{
			V2.Docs.SCH.Predoplata schCopy = new V2.Docs.SCH.Predoplata(d._ID);

			sch._Date = schCopy._Date;
			sch._Currency = schCopy._Currency;

			sch._Prodavets = schCopy._Prodavets;
			sch._ProdavetsAddress = schCopy._ProdavetsAddress;
			sch._ProdavetsBank = schCopy._ProdavetsBank;
			sch._ProdavetsBIK = schCopy._ProdavetsBIK;
			sch._ProdavetsFilial = schCopy._ProdavetsFilial;
			sch._ProdavetsINN = schCopy._ProdavetsINN;
			sch._ProdavetsKontact = schCopy._ProdavetsKontact;
			sch._ProdavetsKPP = schCopy._ProdavetsKPP;
			sch._ProdavetsKS = schCopy._ProdavetsKS;
			sch._ProdavetsName = schCopy._ProdavetsName;
			sch._ProdavetsRS = schCopy._ProdavetsRS;
			sch._ProdavetsRSSklad = schCopy._ProdavetsRSSklad;

			sch._Pokupatel = schCopy._Pokupatel;
			sch._PokupatelAddress = schCopy._PokupatelAddress;
			sch._PokupatelBank = schCopy._PokupatelBank;
			sch._PokupatelBIK = schCopy._PokupatelBIK;
			sch._PokupatelFilial = schCopy._PokupatelFilial;
			sch._PokupatelINN = schCopy._PokupatelINN;
			sch._PokupatelKontact = schCopy._PokupatelKontact;
			sch._PokupatelKPP = schCopy._PokupatelKPP;
			sch._PokupatelKS = schCopy._PokupatelKS;
			sch._PokupatelName = schCopy._PokupatelName;
			sch._PokupatelRS = schCopy._PokupatelRS;
			sch._PokupatelRSSklad = schCopy._PokupatelRSSklad;

			sch._Dogovor = schCopy._Dogovor;
			sch._DogovorText = schCopy._DogovorText;
			sch._Prilozhenie = schCopy._Prilozhenie;

			sch._Srok = schCopy._Srok;

			sch._PrePayPercent = schCopy._PrePayPercent;
			sch._PrePaySrok = schCopy._PrePaySrok;

			sch._Description = schCopy._Description;
			sch._Primechanie = schCopy._Primechanie;

			StringCollection colCopy = Kesco.Lib.Web.ConvertExtention.Convert.Str2Collection(schCopy._Positions);
			StringCollection col = new StringCollection();

			V2.Docs.SCH.Predoplata.Position posCopy;
			V2.Docs.SCH.Predoplata.Position pos;
			for (int i = 0; i < colCopy.Count; i++)
			{
				posCopy = new V2.Docs.SCH.Predoplata.Position(colCopy[i]);
				if (posCopy == null || posCopy.Unavailable)
					continue;

				pos = new V2.Docs.SCH.Predoplata.Position(Kesco.Lib.Web.Entities.Entity.GetNewID());
				pos.LongLiver = true;
				pos._SCH = sch._ID;
				pos._OTG = posCopy._OTG;
				pos._Resource = posCopy._Resource;
				pos._ResourceText = posCopy._ResourceText;
				pos._Kolichestvo = posCopy._Kolichestvo;
				pos._Unit = posCopy._Unit;
				pos._MCoef = posCopy._MCoef;

				pos._CostOutNDS = posCopy._CostOutNDS;
				pos._StavkaNDS = posCopy._StavkaNDS;
				pos._SummaNDS = posCopy._SummaNDS;
				pos._SummaOutNDS = posCopy._SummaOutNDS;
				pos._Vsego = posCopy._Vsego;
				pos._Order = posCopy._Order;

				col.Add(pos._ID);
			}

			sch._Positions = Kesco.Lib.Web.ConvertExtention.Convert.Collection2Str(col);

			ShowDetails_Required("1");
			ShowDetails_Required("2");

		}


		#endregion


		#region CopyPosition
		void CopyPosition(string copyId)
		{
			string _sl = "";
			V2.Docs.SCH.Predoplata.Position slCopy = new V2.Docs.SCH.Predoplata.Position(copyId);
			if (slCopy == null)
			{
				V3CS_Alert("Ошибка копирования!\nНе удалось получить данные для копирования.");
				return;
			}

			_sl = Kesco.Lib.Web.Entities.Entity.GetNewID();
			V2.Docs.SCH.Predoplata.Position sl = new V2.Docs.SCH.Predoplata.Position(_sl);
			sl.LongLiver = true;
			sl._SCH = sch._ID;
			sl._Resource = slCopy._Resource;
			sl._ResourceText = slCopy._ResourceText;
			sl._Kolichestvo = slCopy._Kolichestvo;
			sl._Unit = slCopy._Unit;
			sl._CostOutNDS = slCopy._CostOutNDS;
			sl._StavkaNDS = slCopy._StavkaNDS;
			sl._SummaNDS = slCopy._SummaNDS;
			sl._SummaOutNDS = slCopy._SummaOutNDS;
			sl._Vsego = slCopy._Vsego;
			int ord = sch.MaxOrder + 1;
			sl._Order = ord.ToString();


			EditPosition(_sl, null);

		}

		#endregion


		#region UE

		void CheckFieldDogovorUE(out bool UE)
		{
			UE = false;

			if (sch._Dogovor.Length > 0 && !sch.Dogovor.Unavailable && !sch.Dogovor.DataUnavailable)
			{
				V2.Docs.Doc dc = new V2.Docs.Doc(sch._Dogovor);
				if (dc.Type.ChildOf(Kesco.Lib.Web.DocTypes.DocType._Dogovor))
				{
					if (sch._Prilozhenie.Length > 0 && !sch.Prilozhenie.Unavailable && !sch.Prilozhenie.DataUnavailable)
						UE = sch.Prilozhenie.UE;
					else
						UE = sch.Dogovor.UE;


					Currency.ReadOnly = UE;
				}
				else
					Currency.ReadOnly = UE;
			}
			else
				Currency.ReadOnly = UE;

			if (!DocEditable)
				Currency.ReadOnly = true;
		}


		void SetKursAndScale(Hashtable ht)
		{
			decimal kurs;
			sch._Kurs = "";
			sch._FormulaDescr = "";

			if (sch._Dogovor.Length == 0)
				return;
			if (sch.Dogovor.Unavailable || sch.Dogovor.DataUnavailable)
				return;
			V2.Docs.Doc dc = new V2.Docs.Doc(sch._Dogovor);

			sch._DogovorText = (sch.Dogovor.NameRusFull.Length > 0) ? sch.Dogovor.NameRusFull : sch._DogovorText;

			if (!dc.Type.ChildOf(Kesco.Lib.Web.DocTypes.DocType._Dogovor))
				return;
			else
			{
				if (sch._Prilozhenie.Length > 0 && !sch.Prilozhenie.Unavailable && !sch.Prilozhenie.DataUnavailable)
				{
					if (!sch.Prilozhenie.UE)
						return;
					else
					{
						kurs = sch.Prilozhenie.GetCoefUe2Valuta(sch.Date);
						sch._Currency = sch.Prilozhenie._Valyuta;
						sch._Kurs = (kurs == 1) ? "" : Kesco.Lib.Web.ConvertExtention.Convert.Decimal2Str(kurs, sch.CurrencyScale * 2);
						sch._FormulaDescr = (kurs == 1) ? "" : sch.Prilozhenie.FormulaDescr;
						return;
					}
				}
				else if (!sch.Dogovor.UE)
					return;
			}

			kurs = sch.Dogovor.GetCoefUe2Valuta(sch.Date);
			sch._Currency = sch.Dogovor._Valyuta;
			sch._Kurs = (kurs == 1) ? "" : Kesco.Lib.Web.ConvertExtention.Convert.Decimal2Str(kurs, sch.CurrencyScale * 2);
			sch._FormulaDescr = (kurs == 1) ? "" : sch.Dogovor.FormulaDescr;
		}

		#endregion


		#region ShowDetails
		protected string p1Display
		{
			get
			{
				if (!DocEditable)
					return "block";
				return UserSettings["person1"].Equals("1") ? "block" : "none";
			}
		}
		protected string p2Display
		{
			get
			{
				if (!DocEditable)
					return "block";
				return UserSettings["person2"].Equals("1") ? "block" : "none";
			}
		}


		void V3CS_RefreshDetailsProdavets()
		{
			if (DocEditable)
			{
				JS.Write("document.getElementById('p1DownUp').innerHTML=\"<img src='/styles/{0}' border='0'>\";", UserSettings["person1"].Equals("1") ? "ScrollUpEnabled.gif" : "ScrollDownEnabled.gif");
				JS.Write("document.getElementById('trProdavetsRSSklad').style.display='{0}';", p1Display);
			}

			JS.Write("document.getElementById('trProdavetsName').style.display='{0}';", ((sch._ProdavetsName.Length > 0) ? p1Display : "none"));
			JS.Write("document.getElementById('trProdavetsINNKPP').style.display='{0}';", ((sch._ProdavetsINN.Length > 0 || sch._ProdavetsKPP.Length > 0) ? p1Display : "none"));
			JS.Write("document.getElementById('trProdavetsAddress').style.display='{0}';", p1Display);
			JS.Write("document.getElementById('trProdavetsKontact').style.display='{0}';", ((sch._ProdavetsKontact.Length > 0) ? p1Display : "none"));

			JS.Write("document.getElementById('trProdavetsRS').style.display='{0}';", ((sch._ProdavetsRS.Length > 0) ? p1Display : "none"));
			JS.Write("document.getElementById('trProdavetsBank').style.display='{0}';", ((sch._ProdavetsBank.Length > 0) ? p1Display : "none"));
			JS.Write("document.getElementById('trProdavetsBIKKS').style.display='{0}';", ((sch._ProdavetsBIK.Length > 0 || sch._ProdavetsKS.Length > 0) ? p1Display : "none"));
			JS.Write("document.getElementById('trProdavetsFilial').style.display='{0}';", ((sch._ProdavetsFilial.Length > 0) ? p1Display : "none"));

			JS.Write("document.getElementById('trSign1').style.display='{0}';", p1Display);
			JS.Write("document.getElementById('trSign2').style.display='{0}';", p1Display);
			JS.Write("document.getElementById('trSign3').style.display='{0}';", p1Display);
			JS.Write("document.getElementById('trSingSep1').style.display='{0}';", p1Display);
			JS.Write("document.getElementById('trSingSep2').style.display='{0}';", p1Display);


		}

		void V3CS_RefreshDetailsPokupatel()
		{
			if (DocEditable)
			{
				JS.Write("document.getElementById('p2DownUp').innerHTML=\"<img src='/styles/{0}' border='0'>\";", UserSettings["person2"].Equals("1") ? "ScrollUpEnabled.gif" : "ScrollDownEnabled.gif");
				JS.Write("document.getElementById('trPokupatelRSSklad').style.display='{0}';", p2Display);
			}

			JS.Write("document.getElementById('trPokupatelName').style.display='{0}';", ((sch._PokupatelName.Length > 0) ? p2Display : "none"));
			JS.Write("document.getElementById('trPokupatelINNKPP').style.display='{0}';", ((sch._PokupatelINN.Length > 0 || sch._PokupatelKPP.Length > 0) ? p2Display : "none"));
			JS.Write("document.getElementById('trPokupatelAddress').style.display='{0}';", p2Display);
			JS.Write("document.getElementById('trPokupatelKontact').style.display='{0}';", ((sch._PokupatelKontact.Length > 0) ? p2Display : "none"));

			JS.Write("document.getElementById('trPokupatelRS').style.display='{0}';", ((sch._PokupatelRS.Length > 0) ? p2Display : "none"));
			JS.Write("document.getElementById('trPokupatelBank').style.display='{0}';", ((sch._PokupatelBank.Length > 0) ? p2Display : "none"));
			JS.Write("document.getElementById('trPokupatelBIKKS').style.display='{0}';", ((sch._PokupatelBIK.Length > 0 || sch._PokupatelKS.Length > 0) ? p2Display : "none"));
			JS.Write("document.getElementById('trPokupatelFilial').style.display='{0}';", ((sch._PokupatelFilial.Length > 0) ? p2Display : "none"));
		}


		void ShowDetails(string inx)
		{
			ShowDetails(inx, postRequest);
		}
		void ShowDetails(string inx, bool rebuild)
		{
			if (rebuild)
				UserSettings["person" + inx] = UserSettings["person" + inx].Equals("0") ? "1" : "0";

			switch (inx)
			{
				case "1":
					V3CS_RefreshDetailsProdavets();
					break;
				case "2":
					V3CS_RefreshDetailsPokupatel();
					break;
			}

		}
		void ShowDetails_Required(string inx)
		{
			UserSettings["person" + inx] = "0";
			ShowDetails(inx, true);

		}

		#endregion


		#region Handlers

		private void Person_V3EV_BeforeSearch(object sender, EventArgs e)
		{
			if (sender is V3.Person)
				SetPersonRestrictions((V3.Person)sender, sch._Date);
		}


		private void Currency_PreRender(object sender, EventArgs e)
		{
			bool UE;
			CheckFieldDogovorUE(out UE);

			if (!UE && sch._Currency.Length == 0)
				Currency.BackColor = V3.KescoControl.EmergencyColor;
		}


		private void Currency_V3EV_Changed(V3.KescoControl sender, V3.ChangedEventArgs e)
		{
			Dogovor.RefreshRequired =
			Prilozhenie.RefreshRequired =
			ProdavetsRSSklad.RefreshRequired =
			PokupatelRSSklad.RefreshRequired = true;
			V3CS_RefreshPositions();
			V3CS_RefreshNewLinkDoc();
		}


		private void DateDoc_V3EV_Changed(V3.KescoControl sender, V3.ChangedEventArgs e)
		{
			sch._Kurs = "";
			V3CS_RefreshKurs();

			Prodavets.RefreshRequired = Pokupatel.RefreshRequired = Rukovoditel.RefreshRequired = Buhgalter.RefreshRequired = BuhgalterAccount.RefreshRequired = true;

			ProdavetsRSSklad.RefreshRequired = true;
			PokupatelRSSklad.RefreshRequired = true;

			Dogovor.RefreshRequired = Prilozhenie.RefreshRequired = true;
			V3CS_RefreshZvkBData();

			SrokPostavki.RefreshRequired = true;
			if (postRequest)
				V3CS_RefreshPositions();
			this.V3CS_RefreshNumber();
		}


		private void Srok_V3EV_Changed(V3.KescoControl sender, V3.ChangedEventArgs e)
		{
			if (e.NewValue.Length == 0 && e.NewValue.Equals(e.OldValue))
				return;

			//ZvkB.SetFocus();
			PrePayPercent.SetFocus();
		}

		#region Продавец
		private void Prodavets_PreRender(object sender, EventArgs e)
		{
			if (sch._Prodavets.Length == 0)
			{
				Prodavets.ValueText = "";
				return;
			}

			V2.Person p = sch.Prodavets;
			if (p.Unavailable)
			{
				Prodavets.ValueText = "#" + p._ID;
				Prodavets.Ntf.Add(_Msg_ЛицоНеДоступно);
				return;
			}

			if (!p.Checked)
				Prodavets.Ntf.Add(_Msg_ЛицоНеПроверено);

			if (sch.Prodavets._Area.Equals("188"))
				if ((sch._ProdavetsINN.Length == 0) || (p._Inn.Length == 0))
					Prodavets.Ntf.Add(_Msg_ЛицоИНН);

			SetPersonValidAtNtf(Prodavets, sch._Prodavets, sch._Date);

			V2.Person.Card crd = p.GetCard(sch._Date);

			if (crd != null)
			{
				if ((sch._ProdavetsName.Length == 0) || (crd.NameLat.Length == 0 && crd.NameRus.Length == 0))
					Prodavets.Ntf.Add(_Msg_ЛицоНазвание);

				if (sch.Prodavets._Area.Equals("188"))
					if ((sch._ProdavetsKPP.Length == 0) || (crd._Kpp.Length == 0))
						Prodavets.Ntf.Add(_Msg_ЛицоКПП);

				if (sch._ProdavetsAddress.Length == 0)
					Prodavets.Ntf.Add(_Msg_ЛицоАдрес);
				if (crd._Address.Length == 0 && crd._AddressLat.Length == 0)
					Prodavets.Ntf.Add(_Msg_ЛицоАдресЮридический);
			}

			if (sch._Dogovor.Length > 0 && !sch.Dogovor.Unavailable)
				if (sch.Dogovor.GetPersonIndex(sch._Prodavets) <= (sch.Dogovor.DataUnavailable ? -1 : 0))
					Prodavets.Ntf.Add(NTF_SmthIsNotMatchDogovor);

			if (sch._Prilozhenie.Length > 0 && !sch.Prilozhenie.Unavailable)
				if (sch.Prilozhenie.GetPersonIndex(sch._Prodavets) <= (sch.Prilozhenie.DataUnavailable ? -1 : 0))
					Prodavets.Ntf.Add(NTF_SmthIsNotMatchPrilozhenie);
		}

		private void Prodavets_V3EV_Changed(V3.KescoControl sender, V3.ChangedEventArgs e)
		{

			if (e.OldValue.Equals(e.NewValue))
				return;
			sch._Prodavets = e.NewValue;


			if (sch._Persons.Length > 0 && sch._Pokupatel.Length == 0)
			{
				StringCollection personDocs = Kesco.Lib.Web.ConvertExtention.Convert.Str2Collection(sch._Persons);
				if (personDocs.Count == 2)
				{
					ChangeWeakSwap(0, personDocs);
					Prodavets_Changed();
					return;
				}
			} //проставляем второе лицо по документу
			if (sch._Prodavets.Equals(sch._Pokupatel) && sch._Prodavets.Length > 0)
			{
				SwapFullInfo(0, e.OldValue);
				SetDocSigners();
				return;
			} // меняем местами лиц

			Prodavets_Changed();
			if (sch._ProdavetsRSSklad.Length == 0)
				ProdavetsRSSklad.TryFindSingleValue();
			if (sch._Dogovor.Length == 0)
				Dogovor.TryFindSingleValue();

			SetDocSigners();

			//Добавил Вован 13апреля2007
			if (sch._Prodavets.Length == 0)
				return;
			if (!sch.New)
			{
				if (sch.Prodavets.HasBProject)
					if (sch.Type.NumGenType == Kesco.Lib.Web.DocTypes.NumGenTypes.CanBeGenerated || sch.Type.NumGenType == Kesco.Lib.Web.DocTypes.NumGenTypes.MustBeGenerated)
						if ("20".Equals(sch.Type._NumGenMethod) || "30".Equals(sch.Type._NumGenMethod))
							JS.Write("if(confirm({0})) doSrvCmd('ReGenerateNumber');", AddJSArg("Перегенерировать номер при сохранении?"));
				return;
			}
			if (!sch.Prodavets.Unavailable && sch.Prodavets.HasBProject)
				sch.GenerateNumber = true;

			this.V3CS_RefreshNumber();
			//Добавил Вован 13апреля2007
		}

		private void ProdavetsName_V3EV_Changed(V3.KescoControl sender, V3.ChangedEventArgs e)
		{
			V3CS_RefreshChange();
		}

		private void ProdavetsINN_V3EV_Changed(V3.KescoControl sender, V3.ChangedEventArgs e)
		{
			V3CS_RefreshChange();
		}

		private void ProdavetsAddress_V3EV_Changed(V3.KescoControl sender, V3.ChangedEventArgs e)
		{
			V3CS_RefreshChange();
		}


		private void Rukovoditel_PreRender(object sender, EventArgs e)
		{
			SetPersonValidAtNtf(Rukovoditel, Rukovoditel.Value, sch._Date);
		}

		private void Rukovoditel_V3EV_Changed(V3.KescoControl sender, V3.ChangedEventArgs e)
		{
			if (e.OldValue.Equals(e.NewValue))
				return;

			if (e.OldValue.Equals(e.NewValue))
				return;
			sch._RukovoditelText = "";
			if (e.NewValue.Length == 0)
				return;

			V2.Person p = new V2.Person(e.NewValue);
			if (p.Unavailable)
				return;

			V2.Person.CardN crd = (V2.Person.CardN)p.GetCard(sch._Date.Length == 0 ? DateTime.Today : sch.Date);
			sch._RukovoditelText = (crd != null ? crd._FioRus : p._Name);

			V3CS_RefreshChange();
		}

		private void Rukovoditel_V3EV_BeforeSearch(object sender, EventArgs e)
		{
			SetPersonRestrictions(Rukovoditel, sch._Date);

			Rukovoditel.DataSource.Link.Clear();
			Rukovoditel.DataSource.Link._Value = sch._Prodavets;
			Rukovoditel.DataSource.Link.Type = V2.Persons.PersonLinkTypes.Работники;
			Rukovoditel.DataSource.Link.Enabled = Rukovoditel.DataSource.Link.Fixed = (sch._Prodavets.Length > 0);

			Rukovoditel.DataSource.Type.Clear();
			Rukovoditel.DataSource.Type.Value = V2.Persons.PersonTypes.NP;
			Rukovoditel.DataSource.Type.Enabled = Rukovoditel.DataSource.Type.Fixed = true;
		}


		private void Buhgalter_PreRender(object sender, EventArgs e)
		{
			SetPersonValidAtNtf(Buhgalter, Buhgalter.Value, sch._Date);
		}

		private void Buhgalter_V3EV_Changed(V3.KescoControl sender, V3.ChangedEventArgs e)
		{
			if (e.OldValue.Equals(e.NewValue))
				return;
			sch._BuhgalterText = "";
			if (e.NewValue.Length == 0)
				return;

			V2.Person p = new V2.Person(e.NewValue);
			if (p.Unavailable)
				return;

			V2.Person.CardN crd = (V2.Person.CardN)p.GetCard(sch._Date.Length == 0 ? DateTime.Today : sch.Date);
			sch._BuhgalterText = (crd != null ? crd._FioRus : p._Name);

			V3CS_RefreshChange();
		}

		private void Buhgalter_V3EV_BeforeSearch(object sender, EventArgs e)
		{
			SetPersonRestrictions(Buhgalter, sch._Date);

			Buhgalter.DataSource.Link.Clear();
			Buhgalter.DataSource.Link._Value = sch._Prodavets;
			Buhgalter.DataSource.Link.Type = V2.Persons.PersonLinkTypes.Работники;
			Buhgalter.DataSource.Link.Enabled = Buhgalter.DataSource.Link.Fixed = (sch._Prodavets.Length > 0);

			Buhgalter.DataSource.Type.Clear();
			Buhgalter.DataSource.Type.Value = V2.Persons.PersonTypes.NP;
			Buhgalter.DataSource.Type.Enabled = Buhgalter.DataSource.Type.Fixed = true;
		}


		private void BuhgalterAccount_PreRender(object sender, EventArgs e)
		{
			SetPersonValidAtNtf(BuhgalterAccount, BuhgalterAccount.Value, sch._Date);
		}

		private void BuhgalterAccount_V3EV_Changed(V3.KescoControl sender, V3.ChangedEventArgs e)
		{
			if (e.OldValue.Equals(e.NewValue))
				return;
			sch._BuhgalterTextAccount = "";
			if (e.NewValue.Length == 0)
				return;

			V2.Person p = new V2.Person(e.NewValue);
			if (p.Unavailable)
				return;

			V2.Person.CardN crd = (V2.Person.CardN)p.GetCard(sch._Date.Length == 0 ? DateTime.Today : sch.Date);
			sch._BuhgalterTextAccount = (crd != null ? crd._FioRus : p._Name);

			V3CS_RefreshChange();
		}

		private void BuhgalterAccount_V3EV_BeforeSearch(object sender, EventArgs e)
		{
			SetPersonRestrictions(BuhgalterAccount, sch._Date);

			BuhgalterAccount.DataSource.Link.Clear();
			BuhgalterAccount.DataSource.Link._Value = sch._Prodavets;
			BuhgalterAccount.DataSource.Link.Type = V2.Persons.PersonLinkTypes.Работники;
			BuhgalterAccount.DataSource.Link.Enabled = BuhgalterAccount.DataSource.Link.Fixed = (sch._Prodavets.Length > 0);

			BuhgalterAccount.DataSource.Type.Clear();
			BuhgalterAccount.DataSource.Type.Value = V2.Persons.PersonTypes.NP;
			BuhgalterAccount.DataSource.Type.Enabled = BuhgalterAccount.DataSource.Type.Fixed = true;
		}


		void Prodavets_Changed()
		{
			Prodavets_InfoClear();
			Prodavets_InfoSet();
			ShowDetails_Required("1");
		}

		void Prodavets_InfoClear()
		{
			sch._ProdavetsName = "";
			sch._ProdavetsAddress = "";
			sch._ProdavetsKontact = "";
			sch._ProdavetsINN = "";
			sch._ProdavetsKPP = "";
			sch._ProdavetsRSSklad = "";
			sch._ProdavetsRS = "";
			sch._ProdavetsBank = "";
			sch._ProdavetsBIK = "";
			sch._ProdavetsKS = "";
			sch._ProdavetsFilial = "";
			Rukovoditel.Value = "";
			sch._RukovoditelText = "";
			Buhgalter.Value = "";
			sch._BuhgalterText = "";

			if (sch._Prilozhenie.Length > 0 && sch.Prilozhenie.GetPersonIndex(sch._Prodavets) == -1)
			{
				sch._Prilozhenie = "";
			}
			if (sch._Dogovor.Length > 0 && sch.Dogovor.GetPersonIndex(sch._Prodavets) == -1)
			{
				sch._DogovorText = "";
				sch._Dogovor = "";
			}
		}

		void Prodavets_InfoSet()
		{
			if (postRequest)
			{
				V3CS_RefreshPositions();
				V3CS_RefreshNewLinkDoc();
			}
			V3CS_RefreshChange();

			SetDocSigners();
			if (sch._Prodavets.Length == 0)
				return;

			V2.Person p = sch.Prodavets;

			if (p.Unavailable)
				return;
			V2.Person.Card crd = p.GetCard(sch._Date.Length == 0 ? DateTime.Today : sch.Date);
			if (crd == null)
				return;


			sch._ProdavetsINN = p._Inn;
			if (crd != null)
			{
				sch._ProdavetsName = crd.NameRus.Length > 0 ? crd.NameRus : crd.NameLat;
				sch._ProdavetsAddress = crd._Address.Length == 0 ? crd._AddressLat : crd._Address;
				sch._ProdavetsKPP = crd._Kpp;
			}
			else
				sch._ProdavetsName = p._Name;

			sch._ProdavetsKontact = p.GetContacts_TelFax();
		}


		#region РС продавца

		private void ProdavetsRSSklad_PreRender(object sender, EventArgs e)
		{
			if (sch._ProdavetsRSSklad.Length == 0)
			{
				ProdavetsRSSklad.ValueText = "";
				return;
			}

			V2.Persons.Sklad2 s = sch.ProdavetsRSSklad;
			if (s.Unavailable)
			{
				ProdavetsRSSklad.ValueText = "#" + s._ID;
				ProdavetsRSSklad.Ntf.Add(_Msg_СчетНеДоступен);
				return;
			}

			if (sch._Currency.Length > 0 && !sch._Currency.Equals(s._Resource))
				ProdavetsRSSklad.Ntf.Add(_Msg_СчетВалютаДокумента);

			if (!s.Alive)
				ProdavetsRSSklad.Ntf.Add(_Msg_СчетНеДействует);

			if (sch._Dogovor.Length > 0 && !sch.Dogovor.Unavailable && !sch.Dogovor.DataUnavailable && sch.Dogovor.IsValidAt(Kesco.Lib.Web.ConvertExtention.Convert.Str2DateTime(sch._Date, DateTime.Today)))
			{
				if ((sch.Dogovor._Sklad1.Length > 0 && sch._Prodavets.Equals(sch.Dogovor._Person1) && !sch.Dogovor._Sklad1.Equals(s._ID)) ||
					(sch.Dogovor._Sklad2.Length > 0 && sch._Prodavets.Equals(sch.Dogovor._Person2) && !sch.Dogovor._Sklad2.Equals(s._ID)))
					ProdavetsRSSklad.Ntf.Add(_Msg_СчетНеПоДоговору);
			}

			if (sch._Prilozhenie.Length > 0 && !sch.Prilozhenie.Unavailable && !sch.Prilozhenie.DataUnavailable && sch.Prilozhenie.IsValidAt(Kesco.Lib.Web.ConvertExtention.Convert.Str2DateTime(sch._Date, DateTime.Today)))
			{
				if ((sch.Prilozhenie._Sklad1.Length > 0 && sch._Prodavets.Equals(sch.Prilozhenie._Person1) && !sch.Prilozhenie._Sklad1.Equals(s._ID)) ||
					(sch.Prilozhenie._Sklad2.Length > 0 && sch._Prodavets.Equals(sch.Prilozhenie._Person2) && !sch.Prilozhenie._Sklad2.Equals(s._ID)))
					ProdavetsRSSklad.Ntf.Add(_Msg_СчетНеПоПриложению);
			}

			V2.Person p = s.Hranitel;
			V2.Person.Card crd = p.GetCard(sch._Date.Length == 0 ? DateTime.Today : sch.Date);

			if (!p.Checked)
				ProdavetsRSSklad.Ntf.Add(_Msg_СчетБанкНеПроверен);
			if (p._Bik.Length == 0 && p._Swift.Length == 0)
				ProdavetsRSSklad.Ntf.Add(_Msg_СчетНеБанк);
			else
			{
				if (p._Ks.Length == 0 || sch._ProdavetsKS.Length == 0)
					ProdavetsRSSklad.Ntf.Add(_Msg_СчетКСБанка);
			}
			if (crd == null)
				ProdavetsRSSklad.Ntf.Add(string.Format(_Msg_СчетРеквизитыБанка, (sch._Date.Length == 0 ? DateTime.Today : sch.Date).ToString("dd.MM.yyyy")));
			else
			{
				if ((sch._ProdavetsBank.Length == 0) || (crd.NameLat.Length == 0 && crd.NameRus.Length == 0))
					ProdavetsRSSklad.Ntf.Add(_Msg_СчетНазваниеБанка);
			}
			if (!sch._Prodavets.Equals(s._Rasporyaditel))
				ProdavetsRSSklad.Ntf.Add(_Msg_СчетПродавца);

		}


		private void ProdavetsRSSklad_V3EV_BeforeSearch(object sender, EventArgs e)
		{

			ProdavetsRSSklad.DataSource.Rasporyaditel.Clear();
			if (Prodavets.Value.Length > 0)
				ProdavetsRSSklad.DataSource.Rasporyaditel.Add(int.Parse(Prodavets.Value));
			ProdavetsRSSklad.DataSource.Rasporyaditel.Fixed = ProdavetsRSSklad.DataSource.Rasporyaditel.Enabled = (ProdavetsRSSklad.DataSource.Rasporyaditel.Count > 0);

			ProdavetsRSSklad.DataSource.Resource.Clear();
			if (Currency.Value.Length > 0)
				ProdavetsRSSklad.DataSource.Resource.Add(int.Parse(Currency.Value));
			ProdavetsRSSklad.DataSource.Resource.Fixed = ProdavetsRSSklad.DataSource.Resource.Enabled = (ProdavetsRSSklad.DataSource.Resource.Count > 0);

			ProdavetsRSSklad.DataSource.StoreActual.Clear();
			ProdavetsRSSklad.DataSource.StoreActual.Value = (sch._Date.Length == 0 ? DateTime.Today : sch.Date);
			ProdavetsRSSklad.DataSource.StoreActual.Enabled = ProdavetsRSSklad.DataSource.StoreActual.Fixed = true;


		}

		private void ProdavetsRSSklad_V3EV_Changed(V3.KescoControl sender, V3.ChangedEventArgs e)
		{
			if (e.OldValue.Equals(e.NewValue))
				return;

			sch._ProdavetsRSSklad = e.NewValue;
			ProdavetsRSSklad_InfoClear();
			ProdavetsRSSklad_InfoSet();
			ShowDetails_Required("1");
		}

		private void ProdavetsRS_V3EV_Changed(V3.KescoControl sender, V3.ChangedEventArgs e)
		{
			V3CS_RefreshChange();
		}

		private void ProdavetsBIK_V3EV_Changed(V3.KescoControl sender, V3.ChangedEventArgs e)
		{
			V3CS_RefreshChange();
		}

		private void ProdavetsBank_V3EV_Changed(V3.KescoControl sender, V3.ChangedEventArgs e)
		{
			V3CS_RefreshChange();
		}


		void ProdavetsRSSklad_InfoClear()
		{
			sch._ProdavetsRS = "";
			sch._ProdavetsBank = "";
			sch._ProdavetsBIK = "";
			sch._ProdavetsKS = "";
			sch._ProdavetsFilial = "";


		}

		void ProdavetsRSSklad_InfoSet()
		{
			V3CS_RefreshChange();
			if (sch._ProdavetsRSSklad.Length == 0)
				return;

			V2.Persons.Sklad2 s = sch.ProdavetsRSSklad;
			if (s.Unavailable)
				return;


			sch._ProdavetsRS = s.Name;
			sch._ProdavetsFilial = s.Filial;

			if (s.Hranitel.Unavailable)
				return;
			sch._ProdavetsBIK = s.Hranitel._Bik;
			sch._ProdavetsKS = s.Hranitel._Ks;

			V2.Person p = s.Hranitel;

			if (p.Unavailable)
				return;

			V2.Person.Card crd = p.GetCard(sch._Date.Length == 0 ? DateTime.Today : sch.Date);
			if (crd == null)
				return;

			if (crd != null)
				sch._ProdavetsBank = crd.NameRus.Length > 0 ? crd.NameRus : crd.NameLat;


		}

		#endregion
		#endregion

		#region Покупатель
		private void Pokupatel_PreRender(object sender, EventArgs e)
		{
			if (sch._Pokupatel.Length == 0)
			{
				Pokupatel.ValueText = "";
				return;
			}

			V2.Person p = sch.Pokupatel;
			if (p.Unavailable)
			{
				Pokupatel.ValueText = "#" + p._ID;
				Pokupatel.Ntf.Add(_Msg_ЛицоНеДоступно);
				return;
			}

			if (!p.Checked)
				Pokupatel.Ntf.Add(_Msg_ЛицоНеПроверено);

			if (sch.Pokupatel._Area.Equals("188"))
				if ((sch._PokupatelINN.Length == 0) || (p._Inn.Length == 0))
					Pokupatel.Ntf.Add(_Msg_ЛицоИНН);

			SetPersonValidAtNtf(Pokupatel, sch._Pokupatel, sch._Date);

			V2.Person.Card crd = p.GetCard(sch._Date);

			if (crd != null)
			{
				if ((sch._PokupatelName.Length == 0) || (crd.NameLat.Length == 0 && crd.NameRus.Length == 0))
					Pokupatel.Ntf.Add(_Msg_ЛицоНазвание);

				if (sch.Pokupatel._Area.Equals("188"))
					if ((sch._PokupatelKPP.Length == 0) || (crd._Kpp.Length == 0))
						Pokupatel.Ntf.Add(_Msg_ЛицоКПП);

				if (sch._PokupatelAddress.Length == 0)
					Pokupatel.Ntf.Add(_Msg_ЛицоАдрес);
				if (crd._Address.Length == 0 && crd._AddressLat.Length == 0)
					Pokupatel.Ntf.Add(_Msg_ЛицоАдресЮридический);
			}

			if (sch._Dogovor.Length > 0 && !sch.Dogovor.Unavailable)
				if (sch.Dogovor.GetPersonIndex(sch._Pokupatel) <= (sch.Dogovor.DataUnavailable ? -1 : 0))
					Pokupatel.Ntf.Add(NTF_SmthIsNotMatchDogovor);

			if (sch._Prilozhenie.Length > 0 && !sch.Prilozhenie.Unavailable)
				if (sch.Prilozhenie.GetPersonIndex(sch._Pokupatel) <= (sch.Prilozhenie.DataUnavailable ? -1 : 0))
					Pokupatel.Ntf.Add(NTF_SmthIsNotMatchPrilozhenie);
		}


		private void Pokupatel_V3EV_Changed(V3.KescoControl sender, V3.ChangedEventArgs e)
		{
			if (e.OldValue.Equals(e.NewValue))
				return;
			sch._Pokupatel = e.NewValue;

			if (sch._Persons.Length > 0 && sch._Prodavets.Length == 0)
			{
				StringCollection personDocs = Kesco.Lib.Web.ConvertExtention.Convert.Str2Collection(sch._Persons);
				if (personDocs.Count == 2)
				{
					ChangeWeakSwap(1, personDocs);
					Pokupatel_Changed();
					return;
				}
			}  //проставляем второе лицо по документу


			if (sch._Prodavets.Equals(sch._Pokupatel) && sch._Pokupatel.Length > 0)
			{
				SwapFullInfo(1, e.OldValue);
				SetDocSigners();
				return;
			} // меняем местами лиц
			Pokupatel_Changed();

			if (sch._PokupatelRSSklad.Length == 0)
				PokupatelRSSklad.TryFindSingleValue();
			if (sch._Dogovor.Length == 0)
				Dogovor.TryFindSingleValue();


			//Добавил Вован 13апреля2007 - круто!!! ;)
			if (sch.New)
				return;
			if (sch.Type.NumGenType == Kesco.Lib.Web.DocTypes.NumGenTypes.CanBeGenerated || sch.Type.NumGenType == Kesco.Lib.Web.DocTypes.NumGenTypes.MustBeGenerated)
				if ("30".Equals(sch.Type._NumGenMethod))
					JS.Write("if(confirm({0})) doSrvCmd('ReGenerateNumber');", AddJSArg("Перегенерировать номер при сохранении?"));
		}

		private void PokupatelName_V3EV_Changed(V3.KescoControl sender, V3.ChangedEventArgs e)
		{
			V3CS_RefreshChange();
		}

		private void PokupatelINN_V3EV_Changed(V3.KescoControl sender, V3.ChangedEventArgs e)
		{
			V3CS_RefreshChange();
		}

		private void PokupatelAddress_V3EV_Changed(V3.KescoControl sender, V3.ChangedEventArgs e)
		{
			V3CS_RefreshChange();
		}


		void Pokupatel_Changed()
		{
			Pokupatel_InfoClear();
			Pokupatel_InfoSet();
			ShowDetails_Required("2");
		}
		void Pokupatel_InfoClear()
		{
			sch._PokupatelName = "";
			sch._PokupatelAddress = "";
			sch._PokupatelKontact = "";
			sch._PokupatelINN = "";
			sch._PokupatelKPP = "";
			sch._PokupatelRSSklad = "";
			sch._PokupatelRS = "";
			sch._PokupatelBank = "";
			sch._PokupatelBIK = "";
			sch._PokupatelKS = "";
			sch._PokupatelFilial = "";


			if (sch._Prilozhenie.Length > 0 && sch.Prilozhenie.GetPersonIndex(sch._Pokupatel) == -1)
			{
				sch._Prilozhenie = "";
			}
			if (sch._Dogovor.Length > 0 && sch.Dogovor.GetPersonIndex(sch._Pokupatel) == -1)
			{
				sch._DogovorText = "";
				sch._Dogovor = "";
			}


		}

		void Pokupatel_InfoSet()
		{

			if (postRequest)
			{
				V3CS_RefreshPositions();
				V3CS_RefreshNewLinkDoc();
			}
			V3CS_RefreshChange();

			if (sch._Pokupatel.Length == 0)
				return;

			V2.Person p = sch.Pokupatel;

			if (p.Unavailable)
				return;
			V2.Person.Card crd = p.GetCard(sch._Date.Length == 0 ? DateTime.Today : sch.Date);
			if (crd == null)
				return;


			sch._PokupatelINN = p._Inn;
			if (crd != null)
			{
				sch._PokupatelName = crd.NameRus.Length > 0 ? crd.NameRus : crd.NameLat;
				sch._PokupatelAddress = crd._Address.Length == 0 ? crd._AddressLat : crd._Address;
				sch._PokupatelKPP = crd._Kpp;
			}
			else
				sch._PokupatelName = p._Name;

			sch._PokupatelKontact = p.GetContacts_TelFax();
			;

		}


		#region РС покупателя
		private void PokupatelRSSklad_PreRender(object sender, EventArgs e)
		{
			if (sch._PokupatelRSSklad.Length == 0)
			{
				PokupatelRSSklad.ValueText = "";
				return;
			}

			V2.Persons.Sklad2 s = sch.PokupatelRSSklad;
			if (s.Unavailable)
			{
				PokupatelRSSklad.ValueText = "#" + s._ID;
				PokupatelRSSklad.Ntf.Add(_Msg_СчетНеДоступен);
				return;
			}

			if (sch._Currency.Length > 0 && !sch._Currency.Equals(s._Resource))
				PokupatelRSSklad.Ntf.Add(_Msg_СчетВалютаДокумента);

			if (!s.Alive)
				PokupatelRSSklad.Ntf.Add(_Msg_СчетНеДействует);


			V2.Person p = s.Hranitel;
			V2.Person.Card crd = p.GetCard(sch._Date.Length == 0 ? DateTime.Today : sch.Date);

			if (!p.Checked)
				PokupatelRSSklad.Ntf.Add(_Msg_СчетБанкНеПроверен);
			if (p._Bik.Length == 0 && p._Swift.Length == 0)
				PokupatelRSSklad.Ntf.Add(_Msg_СчетНеБанк);
			else
			{
				if (p._Ks.Length == 0 || sch._PokupatelKS.Length == 0)
					PokupatelRSSklad.Ntf.Add(_Msg_СчетКСБанка);
			}
			if (crd == null)
				PokupatelRSSklad.Ntf.Add(string.Format(_Msg_СчетРеквизитыБанка, (sch._Date.Length == 0 ? DateTime.Today : sch.Date).ToString("dd.MM.yyyy")));
			else
			{
				if ((sch._PokupatelBank.Length == 0) || (crd.NameLat.Length == 0 && crd.NameRus.Length == 0))
					PokupatelRSSklad.Ntf.Add(_Msg_СчетНазваниеБанка);
			}
			if (!sch._Pokupatel.Equals(s._Rasporyaditel))
				PokupatelRSSklad.Ntf.Add(_Msg_СчетПокупателя);


		}

		private void PokupatelRSSklad_V3EV_BeforeSearch(object sender, EventArgs e)
		{

			PokupatelRSSklad.DataSource.Rasporyaditel.Clear();
			if (Pokupatel.Value.Length > 0)
				PokupatelRSSklad.DataSource.Rasporyaditel.Add(int.Parse(Pokupatel.Value));
			PokupatelRSSklad.DataSource.Rasporyaditel.Fixed = PokupatelRSSklad.DataSource.Rasporyaditel.Enabled = (PokupatelRSSklad.DataSource.Rasporyaditel.Count > 0);

			PokupatelRSSklad.DataSource.Resource.Clear();
			if (Currency.Value.Length > 0)
				PokupatelRSSklad.DataSource.Resource.Add(int.Parse(Currency.Value));
			PokupatelRSSklad.DataSource.Resource.Fixed = PokupatelRSSklad.DataSource.Resource.Enabled = (PokupatelRSSklad.DataSource.Resource.Count > 0);

			PokupatelRSSklad.DataSource.StoreActual.Clear();
			PokupatelRSSklad.DataSource.StoreActual.Value = (sch._Date.Length == 0 ? DateTime.Today : sch.Date);
			PokupatelRSSklad.DataSource.StoreActual.Enabled = PokupatelRSSklad.DataSource.StoreActual.Fixed = true;

		}

		private void PokupatelRSSklad_V3EV_Changed(V3.KescoControl sender, V3.ChangedEventArgs e)
		{
			if (e.OldValue.Equals(e.NewValue))
				return;

			sch._PokupatelRSSklad = e.NewValue;
			PokupatelRSSklad_InfoClear();
			PokupatelRSSklad_InfoSet();
			ShowDetails_Required("2");
		}

		private void PokupatelRS_V3EV_Changed(V3.KescoControl sender, V3.ChangedEventArgs e)
		{
			V3CS_RefreshChange();
		}

		private void PokupatelBIK_V3EV_Changed(V3.KescoControl sender, V3.ChangedEventArgs e)
		{
			V3CS_RefreshChange();
		}

		private void PokupatelBank_V3EV_Changed(V3.KescoControl sender, V3.ChangedEventArgs e)
		{
			V3CS_RefreshChange();
		}
		void PokupatelRSSklad_InfoClear()
		{
			sch._PokupatelRS = "";
			sch._PokupatelBIK = "";
			sch._PokupatelKS = "";
			sch._PokupatelFilial = "";
			sch._PokupatelBank = "";


		}

		void PokupatelRSSklad_InfoSet()
		{
			if (postRequest)
				V3CS_RefreshNewLinkDoc();
			V3CS_RefreshChange();

			if (sch._PokupatelRSSklad.Length == 0)
				return;

			V2.Persons.Sklad2 s = sch.PokupatelRSSklad;
			if (s.Unavailable)
				return;


			sch._PokupatelRS = s.Name;
			sch._PokupatelFilial = s.Filial;

			if (s.Hranitel.Unavailable)
				return;
			sch._PokupatelBIK = s.Hranitel._Bik;
			sch._PokupatelKS = s.Hranitel._Ks;


			V2.Person p = s.Hranitel;

			if (p.Unavailable)
				return;

			V2.Person.Card crd = p.GetCard(sch._Date.Length == 0 ? DateTime.Today : sch.Date);
			if (crd == null)
				return;

			if (crd != null)
				sch._PokupatelBank = crd.NameRus.Length > 0 ? crd.NameRus : crd.NameLat;


		}

		#endregion
		#endregion


		#region Договора
		private void Dogovor_PreRender(object sender, EventArgs e)
		{
			if (sch._Dogovor.Length == 0)
			{
				Dogovor.ValueText = "";
				return;
			}

			ValidateBaseDocDate(Dogovor, sch.Dogovor);

			V2.Docs.Dogovora.Dogovor d = sch.Dogovor;
			if (d.Unavailable)
			{
				Dogovor.ValueText = "#" + d._ID;
				Dogovor.Ntf.Add(_Msg_ДокументНеДоступен);
				return;
			}
			if (d.DataUnavailable)
			{
				Dogovor.Ntf.Add(_Msg_ДокументНетЭФ);
				return;
			}

			//			if (!d.SignedByRole(V2.Corporate.Role._АдминистраторДоговоров))
			//				Dogovor.Ntf.Add( NTF_DogovorIsNotSignedByAdministrator );

			if (sch._Currency.Length > 0 && !d._Valyuta.Equals(sch._Currency))
				Dogovor.Ntf.Add(_Msg_ДоговорВалюта);

			if (sch.Dogovor.Type.ChildOf(Kesco.Lib.Web.DocTypes.DocType._Dogovor))
				if (!sch.Dogovor.IsValidAt(Kesco.Lib.Web.ConvertExtention.Convert.Str2DateTime(sch._Date, DateTime.Today)))
					Dogovor.Ntf.Add("срок действия договора не соответствует дате счета");

		}


		private void Dogovor_V3EV_BeforeSearch(object sender, EventArgs e)
		{
			Dogovor.DataSource.Person.Clear();
			if (sch._Prodavets.Length > 0)
				Dogovor.DataSource.Person.Add(int.Parse(sch._Prodavets));
			if (sch._Pokupatel.Length > 0)
				Dogovor.DataSource.Person.Add(int.Parse(sch._Pokupatel));

			Dogovor.DataSource.Person.Fixed = Dogovor.DataSource.Person.Enabled = (Dogovor.DataSource.Person.Count > 0);

			Dogovor.DataSource.LinkedDoc.Clear();
			if (sch._Prilozhenie.Length > 0)
				Dogovor.DataSource.LinkedDoc.Add(Prilozhenie.ValueInt);
			Dogovor.DataSource.LinkedDoc.Fixed = Dogovor.DataSource.LinkedDoc.Enabled = (Dogovor.DataSource.LinkedDoc.Count > 0);

		}
		private void Dogovor_V3EV_Changed(V3.KescoControl sender, V3.ChangedEventArgs e)
		{
			if (e.OldValue.Equals(e.NewValue))
				return;

			sch._Dogovor = e.NewValue;
			Dogovor_InfoClear();
			Dogovor_InfoSet();

		}
		void Dogovor_InfoClear()
		{
			sch._DogovorText = "";
			sch._Kurs = "";
		}
		void Dogovor_InfoSet()
		{
			V3CS_RefreshDogovorKurator();
			if (postRequest)
				V3CS_RefreshPositions();
			V3CS_RefreshChange();
			V3CS_RefreshKurs();
			if (sch._Dogovor.Length > 0)
			{
				V2.Docs.Dogovora.Dogovor d = sch.Dogovor;
				if (d.Unavailable)
					return;

				sch._DogovorText = d.FullName;
				if (sch._Prilozhenie.Length == 0)
				{
					//V2.Docs.Dogovora.Dogovor dA=sch.Dogovor.GetActual(Kesco.Lib.Web.ConvertExtention.Convert.Str2DateTime(sch._Date,DateTime.Today));
					//if (!dA._ID.Equals(d._ID))sch._Prilozhenie = dA._ID;
					Prilozhenie.TryFindSingleValue();
					if (sch._Prilozhenie.Length != 0)
					{
						Prilozhenie_InfoSet();
						Prilozhenie.RefreshRequired = true;

					}
				}


				if (!d.DataUnavailable)
				{
					//устанавливаем параметры, если они не установлены
					if (sch._Prodavets.Length == 0)
					{
						sch._Prodavets = (sch._Pokupatel.Equals(d._Person1)) ? d._Person2 : d._Person1;
						Prodavets_InfoSet();
						sch._ProdavetsRSSklad = (sch._Pokupatel.Equals(d._Person1)) ? d._Sklad2 : d._Sklad1;
						ProdavetsRSSklad_InfoSet();
						ShowDetails_Required("1");
					}
					if (sch._Pokupatel.Length == 0)
					{
						sch._Pokupatel = (sch._Prodavets.Equals(d._Person2)) ? d._Person1 : d._Person2;
						Pokupatel_InfoSet();
						sch._PokupatelRSSklad = (sch._Prodavets.Equals(d._Person2)) ? d._Sklad1 : d._Sklad2;
						PokupatelRSSklad_InfoSet();
						ShowDetails_Required("2");
					}
				}


				Prodavets.RefreshRequired = true;
				ProdavetsRSSklad.RefreshRequired = true;
				Pokupatel.RefreshRequired = true;
				PokupatelRSSklad.RefreshRequired = true;

				Currency.RefreshRequired = true;

			}
		}


		private void Prilozhenie_PreRender(object sender, EventArgs e)
		{
			if (sch._Prilozhenie.Length == 0)
			{
				Prilozhenie.ValueText = "";
				return;
			}

			ValidateBaseDocDate(Prilozhenie, sch.Prilozhenie);

			V2.Docs.Dogovora.Prilozhenie d = sch.Prilozhenie;
			if (d.Unavailable)
			{
				Prilozhenie.ValueText = "#" + d._ID;
				Prilozhenie.Ntf.Add(_Msg_ДокументНеДоступен);
				return;
			}
			if (d.DataUnavailable)
			{
				Prilozhenie.Ntf.Add(_Msg_ДокументНетЭФ);
				return;
			}

			if (sch._Dogovor.Length > 0 && !sch.Dogovor.Unavailable && !sch.Dogovor.DataUnavailable && sch.Dogovor.Type.ChildOf(Kesco.Lib.Web.DocTypes.DocType._Dogovor) && sch.Dogovor._VidVzaimoraschetov.Equals("1"))
			{
				if (!sch.Prilozhenie.IsValidAt(Kesco.Lib.Web.ConvertExtention.Convert.Str2DateTime(sch._Date, DateTime.Today)))
					Prilozhenie.Ntf.Add("срок действия приложения не соответствует дате счета");
			}


			//			if (!d.SignedByRole(V2.Corporate.Role._АдминистраторДоговоров))
			//				Prilozhenie.Ntf.Add( NTF_DogovorIsNotSignedByAdministrator );

			if (sch._Currency.Length > 0 && !d._Valyuta.Equals(sch._Currency))
				Prilozhenie.Ntf.Add(_Msg_ПриложениеВалюта);
		}
		private void Prilozhenie_V3EV_BeforeSearch(object sender, EventArgs e)
		{
			Prilozhenie.DataSource.Person.Clear();
			if (sch._Prodavets.Length > 0)
				Prilozhenie.DataSource.Person.Add(int.Parse(sch._Prodavets));
			if (sch._Pokupatel.Length > 0)
				Prilozhenie.DataSource.Person.Add(int.Parse(sch._Pokupatel));
			Prilozhenie.DataSource.Person.Fixed = Prilozhenie.DataSource.Person.Enabled = (Prilozhenie.DataSource.Person.Count > 0);

			Prilozhenie.DataSource.LinkedDoc.Clear();
			if (sch._Dogovor.Length > 0)
				Prilozhenie.DataSource.LinkedDoc.Add(Dogovor.ValueInt);
			Prilozhenie.DataSource.LinkedDoc.Fixed = Prilozhenie.DataSource.LinkedDoc.Enabled = (Prilozhenie.DataSource.LinkedDoc.Count > 0);

		}

		private void Prilozhenie_V3EV_Changed(V3.KescoControl sender, V3.ChangedEventArgs e)
		{
			if (e.OldValue.Equals(e.NewValue))
				return;
			sch._Prilozhenie = e.NewValue;
			Prilozhenie_InfoSet();
		}

		void Prilozhenie_InfoSet()
		{
			if (sch._Prilozhenie.Length > 0)
			{
				V2.Docs.Dogovora.Prilozhenie p = sch.Prilozhenie;
				if (!p.Unavailable && !p.DataUnavailable)
				{
					//устанавливаем параметры, если они не установлены
					if (sch._Prodavets.Length == 0)
					{
						sch._Prodavets = p._Person1;
						Prodavets_InfoSet();
						sch._ProdavetsRSSklad = p._Sklad1;
						ProdavetsRSSklad_InfoSet();
						ShowDetails_Required("1");
					}
					if (sch._Pokupatel.Length == 0)
					{
						sch._Pokupatel = p._Person2;
						Pokupatel_InfoSet();
						sch._PokupatelRSSklad = p._Sklad2;
						PokupatelRSSklad_InfoSet();
						ShowDetails_Required("2");
					}
				}
				if (sch._Dogovor.Length == 0)
					Dogovor.TryFindSingleValue();

				Dogovor.RefreshRequired = true;
				Prodavets.RefreshRequired = true;
				Pokupatel.RefreshRequired = true;

				Currency.RefreshRequired = true;

				if (postRequest)
					V3CS_RefreshPositions();
				else
					V3CS_RefreshChange();


			}
		}

		#endregion

		private void PokupatelKPP_V3EV_Changed(V3.KescoControl sender, V3.ChangedEventArgs e)
		{
			V3CS_RefreshChange();
		}

		private void PokupatelKS_V3EV_Changed(V3.KescoControl sender, V3.ChangedEventArgs e)
		{
			V3CS_RefreshChange();
		}

		private void PokupatelFilial_V3EV_Changed(V3.KescoControl sender, V3.ChangedEventArgs e)
		{
			V3CS_RefreshChange();
		}

		private void Primechanie_V3EV_Changed(V3.KescoControl sender, V3.ChangedEventArgs e)
		{
			V3CS_RefreshChange();
		}

		private void ProdavetsKPP_V3EV_Changed(V3.KescoControl sender, V3.ChangedEventArgs e)
		{
			V3CS_RefreshChange();
		}

		private void ProdavetsKontact_V3EV_Changed(V3.KescoControl sender, V3.ChangedEventArgs e)
		{
			V3CS_RefreshChange();
		}

		private void ProdavetsKS_V3EV_Changed(V3.KescoControl sender, V3.ChangedEventArgs e)
		{
			V3CS_RefreshChange();
		}

		private void ProdavetsFilial_V3EV_Changed(V3.KescoControl sender, V3.ChangedEventArgs e)
		{
			V3CS_RefreshChange();
		}

		private void PokupatelKontact_V3EV_Changed(V3.KescoControl sender, V3.ChangedEventArgs e)
		{
			V3CS_RefreshChange();
		}

		private void BuhgalterText_V3EV_Changed(V3.KescoControl sender, V3.ChangedEventArgs e)
		{
			V3CS_RefreshChange();
		}

		private void RukovoditelText_V3EV_Changed(V3.KescoControl sender, V3.ChangedEventArgs e)
		{
			V3CS_RefreshChange();
		}

		private void BuhgalterTextAccount_V3EV_Changed(V3.KescoControl sender, V3.ChangedEventArgs e)
		{
			V3CS_RefreshChange();
		}

		private void SrokPostavki_V3EV_Changed(V3.KescoControl sender, V3.ChangedEventArgs e)
		{

		}

		private void SrokPostavki_PreRender(object sender, EventArgs e)
		{
			if (sch._SrokPostavki.Length == 0)
				return;
			if (sch._Date.Length == 0)
				return;
			if (sch.Date > sch.SrokPostavki)
				SrokPostavki.Ntf.Add("Срок поставки меньше даты счета");

		}

		#region Заявка на покупку

		private void ZvkB_V3EV_BeforeSearch(object sender, EventArgs e)
		{
			ZvkB.DataSource.Person.Clear();
			if (sch._Prodavets.Length > 0)
				ZvkB.DataSource.Person.Add(int.Parse(sch._Prodavets));
			if (sch._Pokupatel.Length > 0)
				ZvkB.DataSource.Person.Add(int.Parse(sch._Pokupatel));
			ZvkB.DataSource.Person.Enabled = (ZvkB.DataSource.Person.Count > 0);

		}

		private void ZvkB_V3EV_Changed(V3.KescoControl sender, V3.ChangedEventArgs e)
		{
			if (ZvkB.Value.Length == 0)
				return;

			ZvkB_Changed(ZvkB.Value);

			ZvkB.Value = "";
			ZvkB.ValueText = "";
			V3CS_RefreshZvkBData();
		}


		void ZvkB_Changed(string _id)
		{
			ZvkB_Changed(_id, false);
		}
		void ZvkB_Changed(string _id, bool onlyID)
		{
			sch.AddBaseDoc(_id, sch.ZvkBField._ID);
		}

		#endregion


		#endregion


		#region Swap
		void ChangeWeakSwap(int inx, StringCollection personDocs)
		{
			if (personDocs.Contains((inx == 0) ? sch._Prodavets : sch._Pokupatel))
			{
				foreach (string _pd in personDocs)
				{
					if (inx == 0)
					{
						if (!sch._Prodavets.Equals(_pd) && sch._Pokupatel.Length == 0)
						{
							sch._Pokupatel = _pd;
							Pokupatel_Changed();
							break;
						}
					}
					else
					{
						if (!sch._Pokupatel.Equals(_pd) && sch._Prodavets.Length == 0)
						{
							sch._Prodavets = _pd;
							Prodavets_Changed();
							break;
						}
					}
				}
				if (sch._Prodavets.Equals(sch._Pokupatel))
				{
					foreach (string _pd in personDocs)
					{
						if (inx == 0)
						{
							if (!_pd.Equals(sch._Prodavets))
							{
								sch._Pokupatel = _pd;
								Pokupatel_Changed();
								break;
							}
						}
						else
						{
							if (!_pd.Equals(sch._Pokupatel))
							{
								sch._Prodavets = _pd;
								Prodavets_Changed();
								break;
							}
						}
					}

				}
				ShowDetails_Required("1");
				ShowDetails_Required("2");
			}
		}


		void SwapFullInfo(int inx, string _oldValue)
		{
			string _Person = "";
			string _PersonName = "";
			string _PersonINN = "";
			string _PersonKPP = "";
			string _PersonAddress = "";
			string _PersonKontact = "";
			string _PersonRSSklad = "";
			string _PersonRS = "";
			string _PersonBank = "";
			string _PersonBIK = "";
			string _PersonKS = "";
			string _PersonFilial = "";

			_Person = _oldValue;
			if (inx == 0)
			{
				_PersonName = sch._ProdavetsName;
				_PersonINN = sch._ProdavetsINN;
				_PersonKPP = sch._ProdavetsKPP;
				_PersonAddress = sch._ProdavetsAddress;
				_PersonKontact = sch._ProdavetsKontact;
				_PersonRSSklad = sch._ProdavetsRSSklad;
				_PersonRS = sch._ProdavetsRS;
				_PersonBank = sch._ProdavetsBank;
				_PersonBIK = sch._ProdavetsBIK;
				_PersonKS = sch._ProdavetsKS;
				_PersonFilial = sch._ProdavetsFilial;


				sch._ProdavetsName = sch._PokupatelName;
				sch._ProdavetsINN = sch._PokupatelINN;
				sch._ProdavetsKPP = sch._PokupatelKPP;
				sch._ProdavetsAddress = sch._PokupatelAddress;
				sch._ProdavetsKontact = sch._PokupatelKontact;
				sch._ProdavetsRSSklad = sch._PokupatelRSSklad;
				sch._ProdavetsRS = sch._PokupatelRS;
				sch._ProdavetsBank = sch._PokupatelBank;
				sch._ProdavetsBIK = sch._PokupatelBIK;
				sch._ProdavetsKS = sch._PokupatelKS;
				sch._ProdavetsFilial = sch._PokupatelFilial;

				sch._Pokupatel = _Person;
				sch._PokupatelName = _PersonName;
				sch._PokupatelINN = _PersonINN;
				sch._PokupatelKPP = _PersonKPP;
				sch._PokupatelAddress = _PersonAddress;
				sch._PokupatelKontact = _PersonKontact;
				sch._PokupatelRSSklad = _PersonRSSklad;
				sch._PokupatelRS = _PersonRS;
				sch._PokupatelBank = _PersonBank;
				sch._PokupatelBIK = _PersonBIK;
				sch._PokupatelKS = _PersonKS;
				sch._PokupatelFilial = _PersonFilial;

			}
			else
			{

				_PersonName = sch._PokupatelName;
				_PersonINN = sch._PokupatelINN;
				_PersonKPP = sch._PokupatelKPP;
				_PersonAddress = sch._PokupatelAddress;
				_PersonKontact = sch._PokupatelKontact;
				_PersonRSSklad = sch._PokupatelRSSklad;
				_PersonRS = sch._PokupatelRS;
				_PersonBank = sch._PokupatelBank;
				_PersonBIK = sch._PokupatelBIK;
				_PersonKS = sch._PokupatelKS;
				_PersonFilial = sch._PokupatelFilial;


				sch._PokupatelName = sch._ProdavetsName;
				sch._PokupatelINN = sch._ProdavetsINN;
				sch._PokupatelKPP = sch._ProdavetsKPP;
				sch._PokupatelAddress = sch._ProdavetsAddress;
				sch._PokupatelKontact = sch._ProdavetsKontact;
				sch._PokupatelRSSklad = sch._ProdavetsRSSklad;
				sch._PokupatelRS = sch._ProdavetsRS;
				sch._PokupatelBank = sch._ProdavetsBank;
				sch._PokupatelBIK = sch._ProdavetsBIK;
				sch._PokupatelKS = sch._ProdavetsKS;
				sch._PokupatelFilial = sch._ProdavetsFilial;

				sch._Prodavets = _Person;
				sch._ProdavetsName = _PersonName;
				sch._ProdavetsINN = _PersonINN;
				sch._ProdavetsKPP = _PersonKPP;
				sch._ProdavetsAddress = _PersonAddress;
				sch._ProdavetsKontact = _PersonKontact;
				sch._ProdavetsRSSklad = _PersonRSSklad;
				sch._ProdavetsRS = _PersonRS;
				sch._ProdavetsBank = _PersonBank;
				sch._ProdavetsBIK = _PersonBIK;
				sch._ProdavetsKS = _PersonKS;
				sch._ProdavetsFilial = _PersonFilial;
			}
			Buhgalter.Value = "";
			Rukovoditel.Value = "";
			sch._BuhgalterText = "";
			sch._RukovoditelText = "";

			V3CS_RefreshPositions();
			V3CS_RefreshChange();

			ShowDetails_Required("1");
			ShowDetails_Required("2");

		}

		#endregion


		#region SetDataInfo

		#endregion


		#region ShowModalDialog
		void EditPosition(string _pos, string dialogResult)
		{
			if (sch._Date.Length == 0)
			{
				DocDate.SetFocus();
				V3CS_Alert("Не указана дата счета на предоплату.");
				return;
			}

			bool UE;
			CheckFieldDogovorUE(out UE);

			if (sch._Currency.Length == 0 && !UE)
			{
				Currency.SetFocus();
				V3CS_Alert("Не указана валюта счета на предоплату.");
				return;
			}

			if (sch._Prodavets.Length == 0)
			{
				Prodavets.SetFocus();
				V3CS_Alert("Не указан продавец.");
				return;
			}
			if (sch._Pokupatel.Length == 0)
			{
				Pokupatel.SetFocus();
				V3CS_Alert("Не указан покупатель.");
				return;
			}
			if (_pos.Length == 0)
			{
				_pos = Kesco.Lib.Web.Entities.Entity.GetNewID();
				V2.Docs.SCH.Predoplata.Position pos = new V2.Docs.SCH.Predoplata.Position(_pos);
				pos.LongLiver = true;
				pos._SCH = sch._ID;
				pos._OTG = "";
				pos._Resource = "";
				pos._ResourceText = "";
				pos._Kolichestvo = "";
				pos._Unit = "";
				pos._CostOutNDS = "";
				pos._StavkaNDS = "";
				pos._SummaNDS = "";
				pos._SummaOutNDS = "";
				pos._Vsego = "";
				pos._Order = (sch.MaxOrder + 1).ToString();
			}

			if (dialogResult == null)
			{
				ChannelWrite();

				JS.Write("doSrvCmd('EditPosition','{0}',Kesco.windowShowModalDialog('PredoplataPosition.aspx?id={0}&ue=" + ((UE) ? "1" : "0") + "',null,{1}));",
					_pos,
					AddJSArg(new V3.DialogWindowFeatures(570, 250, true, true).ToString()));

				return;
			}

			if (dialogResult.Equals("1"))
			{
				ChannelRead();
				V3CS_RefreshPositions();
				V3CS_RefreshChange();
				if (sch._Positions.Length > 0)
				{
					if (DocId == 0)
					{
						OpenInDocView = false;
						this.Save();
					}
				}
				//JS.Write("doSrvCmd('Save');");

			}

			ChannelClose(); //очищаем, чтоб не гонять туда-сюда
		}

		void GetContact(string inx, string _p, string dialogResult)
		{

			switch (inx)
			{
				case "1":
					_p = sch._Prodavets;
					break;
				case "2":
					_p = sch._Pokupatel;
					break;
			}
			if (_p.Length == 0)
			{
				V3CS_Alert("Для выбора контакта необходимо указать лицо!");
				return;
			}
			if (dialogResult == null)
			{

				JS.Write("doSrvCmd('GetContact','{0}','{1}',Kesco.windowShowModalDialog('contact.aspx?personid={1}',null,{2}));",
					inx,
					_p,
					AddJSArg(new V3.DialogWindowFeatures(600, 130, true, true).ToString()));

				return;
			}


			if (dialogResult != null && dialogResult.Length > 0)
			{
				switch (inx)
				{
					case "1":
						sch._ProdavetsAddress = dialogResult;
						Prodavets.RefreshRequired = true;
						break;
					case "2":
						sch._PokupatelAddress = dialogResult;
						Pokupatel.RefreshRequired = true;
						break;
				}
			}


		}


		#endregion


		#region Render

		void RenderButtonCopy(System.IO.TextWriter w, string copyId)
		{
			w.Write("<a href='#' title='копировать позицию документа' ");

			w.Write(" onkeydown=\"");
			w.Write("if(event.keyCode==13||event.keyCode==32)");
			w.Write("doSrvCmd('CopyPosition','{0}');", copyId);
			w.Write("\"");


			w.Write(" onclick=\"");
			w.Write("doSrvCmd('CopyPosition','{0}');", copyId);
			w.Write("\"");

			w.Write(">");

			w.Write("<img src=\"/styles/Copy.gif\" border=0 style=\"vertical-align:middle;\"");


			w.Write(" style=\"padding-right:4px;\" tabindex=\"1\" />");
			w.Write("</a>");
		}

		void V3CS_RefreshPositions()
		{
			System.IO.StringWriter w = new System.IO.StringWriter();
			RenderPositions(w);
			JS.Write("document.getElementById('Positions').innerHTML={0};", AddJSArg(w.ToString()));
		}

		private void RenderRequiredMsg(System.IO.TextWriter w)
		{
			w.Write("<span style='COLOR: red' title='{0}'>", "необходимо указать запрашиваемую информацию. Сохранение документа невозможно!");
			w.Write("не указано");
			w.Write("</span>");
		}
		protected void RenderPositions(System.IO.TextWriter w)
		{
			V2.Docs.SCH.Predoplata.Position[] positions = sch.Positions;

			w.Write(@"
<table width=""100%"" cellpadding=""0"" cellspacing=""0"" border=1>");
			w.Write("<tr");

			if (sch.PositionField.IsRequired && positions.Length == 0 && !IsPrintVersion)
				w.Write(" style='background-color:#{0:x}{1:x}{2:x};'", V3.KescoControl.EmergencyColor.R, V3.KescoControl.EmergencyColor.G, V3.KescoControl.EmergencyColor.B);

			w.Write(">");
			if (!IsPrintVersion && _return.Length > 0)
				w.Write(@"<td style=""WIDTH:16px"" align=""center"">&nbsp;</td>");

			if (!IsPrintVersion && DocEditable)
				w.Write(@"
				<td style=""WIDTH:40px"" align=""center"">
					<a href=""#"" title='создать позицию документа'
						onkeydown=""if(event.keyCode==13){event.returnValue=false;doSrvCmd('EditPosition','');}""
						onclick=""doSrvCmd('EditPosition','');""><img src=""/styles/new.gif"" border=0></a></td>");

			else
				w.Write(@"<td style=""WIDTH:16px"" align=""center"">&nbsp;</td>");

			w.Write(@"
				<td align=""center"" style=""TEXT-DECORATION: underline"">Ресурс</td>
				<td align=""center"" style=""TEXT-DECORATION: underline"">Кол-во</td>
				<td align=""center"" style=""TEXT-DECORATION: underline"">Ед.</td>
				<td align=""center"" style=""TEXT-DECORATION: underline"">Цена без НДС</td>
				<td align=""center"" style=""TEXT-DECORATION: underline"">%</td>
				<td align=""center"" style=""TEXT-DECORATION: underline"">Сумма без НДС</td>
				<td align=""center"" style=""TEXT-DECORATION: underline"">НДС</td>
				<td align=""center"" style=""TEXT-DECORATION: underline"">Всего</td>

			</tr>");

			System.Globalization.NumberFormatInfo nfiDouble = (System.Globalization.NumberFormatInfo)System.Globalization.NumberFormatInfo.CurrentInfo.Clone();
			nfiDouble.CurrencySymbol = "";
			nfiDouble.CurrencyDecimalDigits = 0;


			bool fl = false;
			string err = "";

			int minScale = sch.CurrencyScale, maxScale = 4;

			bool UE;
			CheckFieldDogovorUE(out UE);

			foreach (V2.Docs.SCH.Predoplata.Position pos in positions)
			{
				fl = (pos._OTG.Length > 0);

				if (pos._Resource.Length != 0)
					nfiDouble.CurrencyDecimalDigits = pos.Resource.GetScale4Unit(pos._Unit, 0);

				w.Write("<tr>");
				if (!IsPrintVersion && _return.Length > 0)
				{
					w.Write("<td ");
					if (fl)
						w.Write(" rowspan=2");
					w.Write(">");
					RenderButtonReturn(w, pos._ID);
					w.Write("</td>");
				}

				if (!IsPrintVersion && DocEditable)
				{
					w.Write("<td ");
					if (fl)
						w.Write(" rowspan=2 valign='top'");
					w.Write(" nowrap>");
					RenderButtonCopy(w, pos._ID);
					w.Write(@"<a href='#' title='редактировать позицию документа' onkeydown=""if(event.keyCode==13){");
					w.Write("event.returnValue=false;doSrvCmd('EditPosition','{0}');", pos._ID);
					w.Write("}");
					w.Write(@""" onclick=""doSrvCmd('EditPosition','{0}');""><IMG src=""/styles/edit.gif"" tabindex='0' border=0/></a></td>", pos._ID);
				}
				else
				{
					w.Write("<td ");
					if (fl)
						w.Write(" rowspan=2");
					w.Write(">&nbsp;</td>");
				}
				if (fl)
				{
					w.Write("<td colspan=8>");

					if (!pos.OTG.Unavailable)
					{
						err = ErrorGetText(ErrorOTG(pos.OTG));
						RenderLinkDoc(w, pos._OTG);
						if (err.Length > 0)
							w.Write("<span style='COLOR: red' title='{0}'>", err);
						w.Write("{0}", pos.OTG.FullName);
						RenderLinkEnd(w);
						if (err.Length > 0)
							w.Write("</span>");
					}
					else
						w.Write("<font color='red'>Документ основание с кодом #{0} не доступен</font>", pos._OTG);

					w.Write("</td>");
					w.Write("</tr>");
					w.Write("<tr >");
				}


				//Ресурс
				w.Write("<td>");
				if (pos._Resource.Length > 0)
				{

					err = ErrorGetText(ErrorResource(pos));
					RenderLinkResource(w, pos._Resource);
					if (err.Length > 0)
						w.Write("<span style='COLOR: red' title='{0}'>", err);
					w.Write(pos._ResourceText);
					if (err.Length > 0)
						w.Write("</span>");
					RenderLinkEnd(w);
				}
				w.Write("</td>");


				//Количество и Ед.Измерения

				w.Write("<td align='right' nowrap>");
				err = ErrorGetText(ErrorKolichestvo(pos));
				if (err.Length > 0)
					w.Write("<span style='COLOR: red' title='{0}'>", err);
				w.Write(pos._Kolichestvo.Length == 0 ? "" : pos.Kolichestvo.ToString("C", nfiDouble));
				if (err.Length > 0)
					w.Write("</span>");
				w.Write("</td>");

				w.Write("<td align='left'>");
				err = ErrorGetText(ErrorUnit(pos));
				if (err.Length > 0)
					w.Write("<span style='COLOR: red' title='{0}'>", err);
				w.Write(pos._Unit.Length == 0 ? "&nbsp;" : System.Web.HttpUtility.HtmlEncode(pos.Unit._SymbolRus));
				if (err.Length > 0)
					w.Write("</span>");
				w.Write("</td>");

				//Цена без НДС
				w.Write("<td align='right' nowrap>");
				if (pos._CostOutNDS.Length == 0)
					RenderRequiredMsg(w);
				else
				{
					err = ErrorGetText(ErrorCostOutNDS(pos));
					if (err.Length > 0)
						w.Write("<span style='COLOR: red' title='{0}'>", err);
					RenderNumber(w, pos._CostOutNDS, minScale, maxScale, " ");
					if (err.Length > 0)
						w.Write("</span>");
				}
				w.Write("</td>");

				//%
				w.Write("<td align='center' nowrap>");
				if (pos._StavkaNDS.Length == 0)
					RenderRequiredMsg(w);
				else
				{
					err = ErrorGetText(ErrorStavkaNDS(pos));
					if (err.Length > 0)
						w.Write("<span style='COLOR: red' title='{0}'>", err);
					if (pos._StavkaNDS.Length > 0)
						w.Write(pos.StavkaNDS._Name.TrimEnd(new char[] { ' ', '%' }));
					if (err.Length > 0)
						w.Write("</span>");
				}
				w.Write("</td>");

				//Сумма без НДС
				w.Write("<td align='right' nowrap>");
				if (pos._SummaOutNDS.Length == 0)
					RenderRequiredMsg(w);
				else
					RenderNumber(w, pos._SummaOutNDS, minScale, maxScale, " ");
				w.Write("</td>");

				//НДС
				w.Write("<td align='right' nowrap>");
				if (pos._SummaNDS.Length == 0)
					RenderRequiredMsg(w);
				else
					RenderNumber(w, pos._SummaNDS, minScale, maxScale, " ");
				w.Write("</td>");


				//Всего
				w.Write("<td align='right' nowrap>");
				if (pos._Vsego.Length == 0)
					RenderRequiredMsg(w);
				else
					RenderNumber(w, pos._Vsego, minScale, maxScale, " ");
				w.Write("</td>");


				w.Write("</tr>");
			}

			//Итого

			w.Write("<tr>");
			if (!IsPrintVersion && _return.Length > 0)
				w.Write(@"<td style=""WIDTH:16px"" align=""center"">&nbsp;</td>");

			w.Write(@"<td style=""WIDTH:16px"" align=""center"">&nbsp;</td>");
			w.Write("<td colspan='5' align='right'><i>Итого по счету</i>:</td>");
			w.Write("<td align='right' nowrap>");
			RenderNumber(w, sch.SummaOutNDSAll.ToString(), minScale, maxScale, " ");
			if (sch._Currency.Length > 0 && !UE)
			{
				RenderLinkResource(w, sch._Currency);
				w.Write(System.Web.HttpUtility.HtmlEncode(sch.Currency.CurrencySymbol));
				RenderLinkEnd(w);
			}
			else if (UE)
				w.Write("у.е.");

			w.Write("</td>");
			w.Write("<td align='right' nowrap>");
			RenderNumber(w, sch.SummaNDSAll.ToString(), minScale, maxScale, " ");
			if (sch._Currency.Length > 0 && !UE)
			{
				RenderLinkResource(w, sch._Currency);
				w.Write(System.Web.HttpUtility.HtmlEncode(sch.Currency.CurrencySymbol));
				RenderLinkEnd(w);
			}
			else if (UE)
				w.Write("у.е.");

			w.Write("</td>");
			w.Write("<td align='right' nowrap>");
			w.Write(RenderVsegoMoney1(sch.VsegoAll));

			if (sch._Currency.Length > 0 && !UE)
			{
				RenderLinkResource(w, sch._Currency);
				w.Write(System.Web.HttpUtility.HtmlEncode(sch.Currency.CurrencySymbol));
				RenderLinkEnd(w);
			}
			else if (UE)
				w.Write("у.е.");

			w.Write("</td>");
			w.Write("</tr>");

			w.Write("</table><br>");
			V3CS_RefreshChange();
		}


		void V3CS_RefreshChange()
		{
			System.IO.StringWriter w = new System.IO.StringWriter();
			RenderChange(w);
			JS.Write("document.getElementById('divChange').innerHTML={0};", AddJSArg(w.ToString()));
		}
		protected void RenderChange(System.IO.TextWriter w)
		{

		}

		StringCollection ErrorOTG(V2.Docs.SZ.OTG otg)
		{
			StringCollection col = new StringCollection();


			if (otg.DataUnavailable)
			{
				col.Add("документ не имеет электронной формы");
				return col;
			}

			if (!otg.Signed)
				col.Add("электронная форма не подписана");


			//	if (otg._ReserveDate.Length==0&&otg.Signed)
			//		col.Add("документ подписан к отгрузке");


			if (sch._Date.Length > 0)
			{
				if (otg.Date > sch.Date)
					col.Add("дата счета меньше даты служебки");
				if (otg._ReserveDate.Length > 0)
				{
					if (otg.ReserveDate < sch.Date)
						col.Add("дата резерва меньше даты счета");

					if (sch._Srok.Length > 0)
					{
						System.TimeSpan diff = otg.ReserveDate.Subtract(sch.Date);

						if (diff.Days < int.Parse(sch._Srok))
							col.Add("срок оплаты счета превышает дату резерва");

					}
				}
			}

			if (sch._Currency.Length > 0)
			{
				if (!otg._Currency.Equals(sch._Currency))
					col.Add("валюта счета не соответствует служебке");
			}

			if (sch._Pokupatel.Length > 0)
			{
				if (!otg._Buyer.Equals(sch._Pokupatel))
					col.Add("не соответствует покупателю счета");
			}

			if (sch._Dogovor.Length > 0)
			{
				if (!otg._SupplyAgreement.Equals(sch._Dogovor))
					col.Add("не соответствует договору счета");
			}

			if (sch._Prilozhenie.Length > 0)
			{
				if (!otg._AgreementAppendix.Equals(sch._Prilozhenie))
					col.Add("не соответствует приложению счета");
			}

			return col;

		}
		StringCollection ErrorResource(V2.Docs.SCH.Predoplata.Position pos)
		{
			StringCollection col = new StringCollection();

			if (pos._OTG.Length > 0 && !pos.OTG.Unavailable && !pos.OTG.DataUnavailable)
				if (!pos._Resource.Equals(pos.OTG._Resource))
					col.Add("не соответствует служебке");

			return col;
		}


		StringCollection ErrorKolichestvo(V2.Docs.SCH.Predoplata.Position pos)
		{
			StringCollection col = new StringCollection();

			if (pos._OTG.Length > 0 && !pos.OTG.Unavailable && !pos.OTG.DataUnavailable)
				if (!pos._Kolichestvo.Equals(pos.OTG._Amount))
					col.Add("не соответствует служебке");

			return col;
		}

		StringCollection ErrorStavkaNDS(V2.Docs.SCH.Predoplata.Position pos)
		{
			StringCollection col = new StringCollection();

			if (pos._OTG.Length > 0 && !pos.OTG.Unavailable && !pos.OTG.DataUnavailable)
				if (!pos._StavkaNDS.Equals(pos.OTG._RateVAT))
					col.Add("не соответствует служебке");

			if (pos._StavkaNDS.Length == 0)
				return col;


			var validatFrom = Kesco.Lib.Web.ConvertExtention.Convert.Str2DateTime(pos.StavkaNDS._ValidAtFrom);
			var validatTo = Kesco.Lib.Web.ConvertExtention.Convert.Str2DateTime(pos.StavkaNDS._ValidAtFrom);

			var docDate = doc._Date.Length > 0 ? doc.Date : DateTime.Today;
			if (!(validatFrom <= docDate && validatTo > docDate))
				col.Add(MSG_NDS_ValidAt);

			return col;
		}

		StringCollection ErrorCostOutNDS(V2.Docs.SCH.Predoplata.Position pos)
		{
			StringCollection col = new StringCollection();
			return col;

		}

		StringCollection ErrorUnit(V2.Docs.SCH.Predoplata.Position pos)
		{
			StringCollection col = new StringCollection();

			if (pos._OTG.Length > 0 && !pos.OTG.Unavailable && !pos.OTG.DataUnavailable)
				if (!pos._Unit.Equals(pos.OTG._Unit))
					col.Add("не соответствует лужебке");

			return col;
		}


		string ErrorGetText(StringCollection col)
		{
			string ret = "";
			for (int i = 0; i < col.Count; i++)
				ret += col[i] + ";\n";

			return ret;
		}


		protected void RenderPaymentsCaption(System.IO.TextWriter w)
		{
			if (!sch.New)
				w.Write("<br>Документы оплат по счету:");
		}

		void V3CS_RefreshNewLinkDoc()
		{

			System.IO.StringWriter w = new System.IO.StringWriter();
			RenderNewLinkDoc(w);
			JS.Write("document.getElementById('NewLinkDoc').innerHTML={0};", AddJSArg(w.ToString()));

		}
		protected void RenderNewLinkDoc(System.IO.TextWriter w)
		{
			if (!sch.New && !sch.Finished && !IsPrintVersion)
			{
				w.Write(GetSZLink());
				//w.Write(GetPPLink());
			}

		}
		string GetPPLink()
		{
			string ret = "";
			string ppType = "0";
			if (sch._Pokupatel.Length == 0)
				return ret;
			if (sch.Pokupatel.Unavailable)
				return ret;
			if (sch._Currency.Length == 0)
				return ret;


			if (sch.Pokupatel.HasBProject)
				return ret;

			if (sch._Currency.Equals(Kesco.Lib.Web.DataObjectModel.Env._RusCurrency))
				ppType = "2066";
			else
				ppType = "2259";

			Kesco.Lib.Web.DocTypes.DocType dt = new Kesco.Lib.Web.DocTypes.DocType(ppType);
			if (dt.Unavailable)
				return ret;

			ret = string.Format("<br>&nbsp;<a href='{0}' target='_blank'>{1}{2}</a>", dt._Url + "?DocId=" + sch._ID, "<img border=0 src='/styles/new.gif' title='создать документ'>", dt._Name);
			return ret;
		}

		string GetSZLink()
		{
			string ret = "";
			string szType = "0";
			if (sch._Pokupatel.Length == 0)
				return ret;
			if (sch.Pokupatel.Unavailable)
				return ret;

			if (!sch.Pokupatel.HasBProject)
				return ret;

			if (sch._PokupatelRSSklad.Length == 0)
				return ret;
			if (sch.PokupatelRSSklad.Unavailable)
				return ret;
			if (!sch.PokupatelRSSklad.Alive)
				return ret;

			if (sch.PokupatelRSSklad.Hranitel.Unavailable)
				return ret;

			if (sch._Currency.Length == 0)
				return ret;

			if (sch._Currency.Equals(Kesco.Lib.Web.DataObjectModel.Env._RusCurrency))
			{
				if (sch.PokupatelRSSklad.Hranitel._Area.Equals("188") || sch.PokupatelRSSklad.Hranitel._Area.Equals(""))
					szType = "2294";
				else
					szType = "2327";
			}
			else
				szType = "2295";

			Kesco.Lib.Web.DocTypes.DocType dt = new Kesco.Lib.Web.DocTypes.DocType(szType.ToString());
			if (dt.Unavailable)
				return ret;

			ret = string.Format("<br>&nbsp;<a href='{0}' target='_blank'>{1}{2}</a>", dt._Url + "?DocId=" + sch._ID, "<img border=0 src='/styles/new.gif' title='создать документ'>", dt._Name);

			return ret;
		}


		void V3CS_RefreshPayments()
		{
			System.IO.StringWriter w = new System.IO.StringWriter();
			RenderPayments(w);
			JS.Write("document.getElementById('Payments').innerHTML={0};", AddJSArg(w.ToString()));
		}


		protected void RenderPayments(System.IO.TextWriter w)
		{
			V2.Docs.DsoDoc dso = new V2.Docs.DsoDoc();

			//dso.Type.Set(2066,FOptItemFlags.Equals|FOptItemFlags.ChildOf|FOptItemFlags.SameAs);
			dso.Type.Add(Kesco.Lib.Web.DocTypes.DocType._PlatezhnoePoruchenie, FOptItemFlags.Equals);
			dso.Type.Add(Kesco.Lib.Web.DocTypes.DocType._Swift, FOptItemFlags.Equals);
			dso.Type.Enabled = true;

			dso.LinkedDoc.Set(sch.ID, FOptItemFlags.DirectChildOf);
			dso.LinkedDoc.Enabled = true;

			DataTable dt = dso.GetData();
			if (dt.Rows.Count == 0)
			{
				if (!sch.New)
					w.Write("<i><span width='40px'>&nbsp;</span>информация отсутствует</i>");
				return;
			}

			w.Write(@"
				<table width=""100%"" cellpadding=""0"" cellspacing=""0"" border=1>");

			decimal s = 0;
			bool fl = false;


			V2.Docs.Payments.PP d;
			foreach (DataRow dr in dt.Rows)
			{
				d = new V2.Docs.Payments.PP(dr[0].ToString());
				if (d.Unavailable || d.DataUnavailable)
					continue;
				d.Populate(dr, V2.Docs.Payments.PP.DefaultMapping);
				d.Populate(dr, V2.Docs.Payments.PP.DataMapping);

				if (!sch._Currency.Equals(d._Resource1))
				{
					fl = true;
					continue;
				}

				w.Write("<tr>");

				w.Write("<td>");
				RenderLinkDoc(w, d._ID);
				w.Write(d.FullName);
				RenderLinkEnd(w);
				w.Write("[");
				w.Write(d._Naznachenie);
				w.Write("]");
				w.Write("</td>");

				w.Write("<td align='right' width='150px'><nobr>");
				RenderNumber(w, d._Summa, 2);
				if (sch._Currency.Length > 0 && !sch.Currency.Unavailable)
					w.Write(System.Web.HttpUtility.HtmlEncode(sch.Currency.CurrencySymbol));

				w.Write("</nobr>");

				w.Write("</td>");
				w.Write("</tr>");
				s += d.Summa;
			}
			if (s > 0)
			{
				w.Write("<tr>");
				w.Write("<td align='right'><i>Оплачено по счету</i>:</td>");
				w.Write("<td align='right'><nobr>");
				RenderNumber(w, s.ToString(), 2);
				if (sch._Currency.Length > 0 && !sch.Currency.Unavailable)
					w.Write(System.Web.HttpUtility.HtmlEncode(sch.Currency.CurrencySymbol));
				w.Write("</nobr></td>");
				w.Write("</tr>");
				if (!sch.VsegoAll.Equals(s))
				{
					decimal diff = sch.VsegoAll - s;
					w.Write("<tr style='COLOR:{0};'>", diff > 0 ? "red" : "blue");
					w.Write("<td align='right'><i>{0}</i>:</td>", diff > 0 ? "Не оплачено по счету" : "Переплата по счету");
					w.Write("<td align='right'><nobr>");
					RenderNumber(w, Math.Abs(diff).ToString(), 2);
					if (sch._Currency.Length > 0 && !sch.Currency.Unavailable)
						w.Write(System.Web.HttpUtility.HtmlEncode(sch.Currency.CurrencySymbol));
					w.Write("</nobr></td>");
					w.Write("</tr>");
				}
			}
			else
			{
				w.Write("<tr>");
				w.Write("<td>");
				w.Write("<i><span width='40px'>&nbsp;</span>информация отсутствует</i>");
				w.Write("</td>");
				w.Write("</tr>");
			}
			w.Write("</table>");

			if (!fl)
				return;

			w.Write("<br>Документы оплат по счету, но не соответсвующие данным счета:");

			w.Write(@"<table width=""100%"" cellpadding=""0"" cellspacing=""0"" border=1>");


			foreach (DataRow dr in dt.Rows)
			{

				d = new V2.Docs.Payments.PP(dr[0].ToString());
				if (d.Unavailable || d.DataUnavailable)
					continue;
				d.Populate(dr, V2.Docs.Payments.PP.DefaultMapping);
				d.Populate(dr, V2.Docs.Payments.PP.DataMapping);
				if (sch._Currency.Equals(d._Resource1))
					continue;

				w.Write("<tr >");

				w.Write("<td>");
				RenderLinkDoc(w, d._ID);
				w.Write(d.FullName);
				RenderLinkEnd(w);
				w.Write("[");
				w.Write(d._Naznachenie);
				w.Write("]");
				w.Write("</td>");


				w.Write("<td align='right' width='150px' style='COLOR:red;'><nobr>");
				RenderNumber(w, d._Summa, 2);
				if (d._Resource1.Length > 0)
				{
					V2.Resources.Currency val = new Currency(d._Resource1);
					if (!val.Unavailable)
						w.Write(System.Web.HttpUtility.HtmlEncode(val.CurrencySymbol));
				}
				w.Write("</nobr>");
				w.Write("</td>");

				w.Write("</tr>");
			}
			w.Write("</table>");
		}


		protected void RenderSch(System.IO.TextWriter w)
		{
			if (!sch.New && !IsPrintVersion)
			{
				string s = sch.SaveCommandText;

				if (sch.ModifiedCounter == 0)
				{
					Kesco.Lib.Web.DocTypes.DocType dt = new Kesco.Lib.Web.DocTypes.DocType(Kesco.Lib.Web.DocTypes.DocType._ActUSL);
					w.Write(string.Format("&nbsp;<a href='{0}' target='_blank'>{1}{2}</a>", dt._Url + "?DocId=" + sch._ID, "<img border=0 src='/styles/new.gif' title='создать документ'>", dt._Name));
				}
			}
		}


		protected void RenderFormula(System.IO.TextWriter w)
		{
			w.Write(sch._FormulaDescr + "<br><br>");
		}


		void V3CS_RefreshKurs()
		{
			System.IO.StringWriter w = new System.IO.StringWriter();
			RenderKurs(w);
			JS.Write("document.getElementById('spKurs').innerHTML={0};", AddJSArg(w.ToString()));
		}
		protected void RenderKurs(System.IO.TextWriter w)
		{
			if (sch._Kurs.Length == 0)
			{
				w.Write("");
				return;
			}

			w.Write("&nbsp;1 у.е. = ");
			RenderNumber(w, sch._Kurs, 0, 8, " ");
			if (sch._Currency.Length > 0 && !sch.Currency.Unavailable)
				w.Write(sch.Currency.CurrencySymbol);

			if (sch._Date.Length > 0)
				w.Write(" (на " + sch.Date.ToString("dd.MM.yy") + ")");
		}


		void V3CS_RefreshDogovorKurator()
		{
			System.IO.StringWriter w = new System.IO.StringWriter();
			RenderDogovorKurator(w);
			JS.Write("document.getElementById('divKurator').innerHTML={0};", AddJSArg(w.ToString()));
		}


		protected void RenderDogovorKurator(System.IO.TextWriter w)
		{
			if (sch._Dogovor.Length == 0 || sch.Dogovor.Unavailable || sch.Dogovor.DataUnavailable)
				return;
			if (sch.Dogovor._Kurator.Length == 0)
				return;
			if (sch.Dogovor.Kurator.Unavailable)
				return;
			w.Write("<nobr>Куратор:");
			RenderEmployee(w, sch.Dogovor.Kurator);
			w.Write("</nobr>");
		}


		protected void V3CS_RefreshZvkBData()
		{
			System.IO.StringWriter w = new System.IO.StringWriter();
			RenderZvkBData(w);
			JS.Write("document.getElementById('ZvkBData').innerHTML={0};", AddJSArg(w.ToString()));
		}


		protected void RenderZvkBData(System.IO.TextWriter w)
		{
			RenderBaseDocsHTML(w, sch.ZvkBField);
		}

		#endregion

		#region FillByDocId

		void FillSchByDogovor()
		{
			StringCollection linkDocs = Kesco.Lib.Web.ConvertExtention.Convert.Str2Collection(sch._GetBaseDocs(""));

			V2.Docs.Doc bd;
			string _dogovor = "";
			int d = 0;
			string _prilozhenie = "";
			int p = 0;
			foreach (string _bd in linkDocs)
			{
				bd = new V2.Docs.Doc(_bd);
				if (bd.Type.ChildOf(Kesco.Lib.Web.DocTypes.DocType._Dogovor))
				{
					_dogovor = _bd;
					d++;
				}
				if (bd._Type.Equals(Kesco.Lib.Web.DocTypes.DocType._DogovorPrilozhenie))
				{
					_prilozhenie = _bd;
					p++;
				}
			}

			if (d == 1)
			{
				sch._Dogovor = _dogovor;
				Dogovor_InfoSet();
			}
			if (p == 1)
			{
				sch._Prilozhenie = _prilozhenie;
				Prilozhenie_InfoSet();
			}

			if (sch._Dogovor.Length == 0 && sch._Prilozhenie.Length == 0)
			{
				if (docdir != V3.DocDirs.Undefined && _currentperson.Length > 0)
				{
					if (docdir == V3.DocDirs.In)
					{
						sch._Pokupatel = _currentperson;
						Pokupatel_InfoClear();
						Pokupatel_InfoSet();
						PokupatelRSSklad.TryFindSingleValue();
						ShowDetails_Required("2");
					}
					else
					{
						sch._Prodavets = _currentperson;
						Prodavets_InfoClear();
						Prodavets_InfoSet();
						ProdavetsRSSklad.TryFindSingleValue();
						ShowDetails_Required("1");
					}

				}
			}
		}

		void FillSchByOtg(int docid)
		{
			V2.Docs.SZ.OTG otg = new V2.Docs.SZ.OTG(docid.ToString());

			if (otg.Unavailable)
				return;
			if (otg.DataUnavailable)
				return;
			if (!otg.Signed)
				return;

			sch._Date = otg._Date;
			sch._Currency = otg._Currency;

			sch._Prodavets = otg._Person1;
			Prodavets_InfoClear();
			Prodavets_InfoSet();
			ProdavetsRSSklad.TryFindSingleValue();
			ShowDetails_Required("1");

			sch._Pokupatel = otg._Buyer;
			Pokupatel_InfoClear();
			Pokupatel_InfoSet();
			PokupatelRSSklad.TryFindSingleValue();
			ShowDetails_Required("2");

			sch._Dogovor = otg._SupplyAgreement;
			Dogovor_InfoClear();
			sch._Prilozhenie = otg._AgreementAppendix;
			Dogovor_InfoSet();

			string _pos = Kesco.Lib.Web.Entities.Entity.GetNewID();
			V2.Docs.SCH.Predoplata.Position pos = new V2.Docs.SCH.Predoplata.Position(_pos);
			pos.LongLiver = true;
			pos._SCH = sch._ID;
			pos._OTG = docid.ToString();
			pos._Resource = otg._Resource;
			if (pos._Resource.Length > 0 && !pos.Resource.Unavailable)
				pos._ResourceText = pos.Resource.Name;

			pos._Kolichestvo = otg._Amount;
			pos._Unit = otg._Unit;
			pos._CostOutNDS = otg._ResourcePrice;
			pos._StavkaNDS = otg._RateVAT;

			try
			{
				pos._CostOutNDS = Kesco.Lib.Web.ConvertExtention.Convert.Str2Decimal(pos.OTG._ResourcePrice).ToString();
			}
			catch
			{
			}

			if (pos._CostOutNDS.Length > 0)
			{
				pos.Recalc(pos._CostOutNDS, "2", "CostOutNDS", "0");
			}
			pos._Order = (sch.MaxOrder + 1).ToString();

			StringCollection col = Kesco.Lib.Web.ConvertExtention.Convert.Str2Collection(pos.SCH._Positions);
			if (!col.Contains(pos._ID))
				col.Add(pos._ID);
			pos.SCH._Positions = Kesco.Lib.Web.ConvertExtention.Convert.Collection2Str(col);
		}

		void FillSchetBy_ZvkB(string docId)
		{
			V2.Docs.ZVK.ZVKBuy zvk = new V2.Docs.ZVK.ZVKBuy(docId);
			if (zvk.Unavailable || zvk.DataUnavailable)
				return;

			sch._Date = Kesco.Lib.Web.ConvertExtention.Convert.DateTime2Str(DateTime.Today);
			sch._Prodavets = zvk._Prodavets;
			Prodavets_InfoClear();
			Prodavets_InfoSet();

			sch._Pokupatel = zvk._Pokupatel;
			Pokupatel_InfoClear();
			Pokupatel_InfoSet();

			sch._Dogovor = zvk._Dogovor;
			sch._Prilozhenie = zvk._Prilozhenie;
			Dogovor_InfoSet();

			if (sch._Dogovor.Length > 0 && !sch.Dogovor.Unavailable && !sch.Dogovor.DataUnavailable)
			{
				if (sch._ProdavetsRSSklad.Length == 0)
				{
					if (sch._Prodavets.Equals(sch.Dogovor._Person1))
						sch._ProdavetsRSSklad = sch.Dogovor._Sklad1;
					else if (sch._Prodavets.Equals(sch.Dogovor._Person2))
						sch._ProdavetsRSSklad = sch.Dogovor._Sklad2;
					ProdavetsRSSklad_InfoSet();
				}

				if (sch._PokupatelRSSklad.Length == 0)
				{
					if (sch._Pokupatel.Equals(sch.Dogovor._Person1))
						sch._PokupatelRSSklad = sch.Dogovor._Sklad1;
					else if (sch._Pokupatel.Equals(sch.Dogovor._Person2))
						sch._PokupatelRSSklad = sch.Dogovor._Sklad2;
					PokupatelRSSklad_InfoSet();
				}
			}

			sch._ZvkB = zvk._ID;

			string _sl = "";

			V2.Docs.SCH.Predoplata.Position pos = null;
			V2.Docs.ZVK.ZVKBuy.Position zpos = null;
			V2.Resources.Resource res = null;

			StringCollection colSch = new StringCollection();
			StringCollection colZvk = Kesco.Lib.Web.ConvertExtention.Convert.Str2Collection(zvk._Positions);

			bool dogAccess = (sch._Dogovor.Length > 0 && !sch.Dogovor.Unavailable && !sch.Dogovor.DataUnavailable && sch.Dogovor._Positions.Length > 0);


			for (int i = 0; i < colZvk.Count; i++)
			{
				zpos = new V2.Docs.ZVK.ZVKBuy.Position(colZvk[i]);
				if (i == 0)
					sch._Currency = zpos._Currency;
				_sl = Kesco.Lib.Web.Entities.Entity.GetNewID();
				pos = new V2.Docs.SCH.Predoplata.Position(_sl);
				pos.LongLiver = true;
				pos._SCH = sch._ID;

				pos._Resource = zpos._Resource;
				if (pos._Resource.Length > 0)
				{
					res = new Resource(pos._Resource);
					pos._ResourceText = res._Name;
				}

				pos._Kolichestvo = zpos._Kolichestvo;
				pos._Unit = zpos._Unit;

				if (dogAccess)
				{
					foreach (V2.Docs.Dogovora.Dogovor.Position posD in sch.Dogovor.Positions)
					{
						if (pos._Resource.Length > 0 && !pos.Resource.Unavailable && posD._Resource.Length > 0)
						{
							if (pos.Resource.ChildOf(posD._Resource) || posD._Resource.Equals(pos._Resource))
							{
								pos._StavkaNDS = posD._RateVAT;
								break;
							}
						}
					}
				}
				pos._Order = i.ToString();

				colSch.Add(pos._ID);
			}
			sch._Positions = Kesco.Lib.Web.ConvertExtention.Convert.Collection2Str(colSch);

			ShowDetails_Required("1");
			ShowDetails_Required("2");

			if (sch._ProdavetsRSSklad.Length == 0)
				ProdavetsRSSklad.TryFindSingleValue();
			if (sch._PokupatelRSSklad.Length == 0)
				PokupatelRSSklad.TryFindSingleValue();
		}

		#endregion

		private void SetDocSigners()
		{
			if (sch._Prodavets.Length == 0 || sch._RukovoditelText.Length > 0)
				return;
			DataTable dt = sch.GetDocSigners();
			if (dt.Rows.Count == 0)
				return;

			sch._RukovoditelText = dt.Rows[0]["Text100_2"].ToString();
			sch._BuhgalterText = dt.Rows[0]["Text100_3"].ToString();
			sch._BuhgalterTextAccount = dt.Rows[0]["Text100_6"].ToString();
		}

	}
}

