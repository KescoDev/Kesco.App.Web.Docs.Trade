using System;
using System.Collections;
using System.Collections.Specialized;
using System.Data;
using System.Globalization;
using System.Web.UI;
using System.Web.UI.WebControls;
using Kesco.Lib.Web.DataObjectModel.Business.V2.Docs;
using Kesco.Lib.Web.DataObjectModel.Business.V2.Docs.Filter;
using Kesco.Lib.Web.DBManager;
using V2 = Kesco.Lib.Web.DataObjectModel.Business.V2;
using V3 = Kesco.Lib.Web.DataObjectModel.Web.V3;


namespace Trade
{
	public partial class Faktura : V3.DocPage
	{
		#region Declare control




		#endregion

		#region CONST

		private const string _Msg_ЛицоНеДоступно = "лицо не доступно";
		private const string _Msg_ЛицоНеПроверено = "лицо не проверено";
		private const string _Msg_ЛицоНазвание = "у лица отсутствует краткое название";
		private const string _Msg_ЛицоПолноеНазвание = "у лица отсутствует полное название";
		private const string _Msg_ЛицоАдрес = "не указан адрес";
		private const string _Msg_ЛицоАдресЮридический = "у лица отсутствует юридический адрес";
		private const string _Msg_ЛицоРеквизиты = "у лица отсутствует реквизиты на {0}";
		private const string _Msg_ЛицоИНН = "у лица отсутствует ИНН";
		private const string _Msg_ЛицоКПП = "у лица отсутствует КПП";

		private const string _Msg_ДокументНеДоступен = "документ не доступен";
		private const string _Msg_ДокументНетЭФ = "документ не имеет эл. формы";

		private const string _Msg_СрокДоговора = "срок действия договора не соответствует дате счета";

		private const string _Msg_ПриложениеВалюта = "валюта оплаты не соответствует валюте оплаты в приложении";

		private const string _Msg_ОснованиеПродавец = "лицо не соответствует продавцу в документе основании";
		private const string _Msg_ОснованиеИсполнитель = "лицо не соответствует исполнителю в документе основании";
		private const string _Msg_ОснованиеПродавецАдрес = "адрес лица не соответствует адресу продавца в документе основании";
		private const string _Msg_ОснованиеПокупатель = "лицо не соответствует покупателю в документе основании";
		private const string _Msg_ОснованиеЗаказчик = "лицо не соответствует заказчику в документе основании";
		private const string _Msg_ОснованиеПокупательАдрес = "адрес лица не соответствует адресу покупателя в документе основании";
		private const string _Msg_ОснованиеГО = "лицо не соответствует грузоотправителю в документе основании";
		private const string _Msg_ОснованиеГОРеквизиты = "реквизиты лица не соответствуют реквизитам грузоотправителю в документе основании";
		private const string _Msg_ОснованиеГП = "лицо не соответствует грузополучателю в документе основании";
		private const string _Msg_ОснованиеГПРеквизиты = "реквизиты лица не соответствуют реквизитам грузополучателя в документе основании";
		private const string _Msg_ОснованиеДата = "дата документа основания больше даты счета";

		#endregion

		public V2.Docs.SCH.Faktura sch;
		private string _fpokname = "";


		protected override bool numberRequired
		{
			get{ return true; }
		}


		protected override void CreateDoc( ref V2.Docs.Doc doc )
		{
			doc = sch = new V2.Docs.SCH.Faktura( EntityID.ToString() );
		}


		protected override void V3_Init()
		{
			Dogovor.AdvIcons = true;
			base.V3_Init();

			if ( !postRequest )
			{
				if( sch._CorrectingDoc.Length > 0 || sch._CorrectingFlag == "1" )
					ShowHideCorrectingDoc( true );

				if (UserSettings["person1"] == null) UserSettings["person1"] = "0";
				ShowDetails("1");
				if (UserSettings["person2"] == null) UserSettings["person2"] = "0";
				ShowDetails("2");
				if (UserSettings["person3"] == null) UserSettings["person3"] = "0";
				ShowDetails("3");
				if (UserSettings["person4"] == null) UserSettings["person4"] = "0";
				ShowDetails("4");
				if (UserSettings["person5"] == null) UserSettings["person5"] = "0";
				ShowDetails("5");

				ShowFacturaPril = false;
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


		private bool ShowFacturaPril
		{
			get
			{
				if(!El.HasAttribute("ShowFP"))
					El.GetAttribute("ShowFP","0");

				return El.GetAttribute("ShowFP").Equals("1");
			}
			set
			{
				El.SetAttribute("ShowFP",value ? "1" : "0");
			}
		}


		private void SetBinder()
		{
			DocDate.Binder = new V3.Binder(sch, "_Date");
			flagCorrecting.Binder = new V3.Binder(sch, "_CorrectingFlag");
			CorrectingDoc.Binder = new V3.Binder(sch, "_CorrectingDoc");

			DateProvodki.Binder = new V3.Binder(sch, "_DateProvodki");
			DocumentOsnovanie.Binder = new V3.Binder(sch, "_Osnovanie");
			Currency.Binder = new V3.Binder(sch, "_Currency");

			Supplier.Binder = new V3.Binder(sch, "_Supplier");
			SupplierName.Binder = new V3.Binder(sch, "_SupplierName");
			SupplierINN.Binder = new V3.Binder(sch, "_SupplierINN");
			SupplierKPP.Binder = new V3.Binder(sch, "_SupplierKPP");
			SupplierAddress.Binder = new V3.Binder(sch, "_SupplierAddress");

			Prodavets.Binder = new V3.Binder(sch, "_Prodavets");
			ProdavetsName.Binder = new V3.Binder(sch, "_ProdavetsName");
			ProdavetsINN.Binder = new V3.Binder(sch, "_ProdavetsINN");
			ProdavetsKPP.Binder = new V3.Binder(sch, "_ProdavetsKPP");
			ProdavetsAddress.Binder = new V3.Binder(sch, "_ProdavetsAddress");

			RukovoditelText.Binder = new V3.Binder(sch, "_RukovoditelText");
			BuhgalterText.Binder = new V3.Binder(sch, "_BuhgalterText");

			Pokupatel.Binder = new V3.Binder(sch, "_Pokupatel");
			PokupatelName.Binder = new V3.Binder(sch, "_PokupatelName");
			PokupatelINN.Binder = new V3.Binder(sch, "_PokupatelINN");
			PokupatelKPP.Binder = new V3.Binder(sch, "_PokupatelKPP");
			PokupatelAddress.Binder = new V3.Binder(sch, "_PokupatelAddress");

			GOPerson.Binder = new V3.Binder(sch, "_GOPerson");
			GOPersonData.Binder = new V3.Binder(sch, "_GOPersonData");
			GPPerson.Binder = new V3.Binder(sch, "_GPPerson");
			GPPersonData.Binder = new V3.Binder(sch, "_GPPersonData");

			Dogovor.Binder = new V3.Binder(sch, "_Dogovor");
			DogovorText.Binder = new V3.Binder(sch, "_DogovorText");
			Prilozhenie.Binder = new V3.Binder(sch, "_Prilozhenie");

			BillOfLading.Binder = new V3.Binder(sch, "_BillOfLading");

			Primechanie.Binder = new V3.Binder(sch, "_Primechanie");
		}

		private void SetDataSource()
		{
			if (!postRequest) V2.Resources.Currency.FillItems(Currency.Items);
		}

		private void SetValidators()
		{
			DocDate.Validator = new V3.RequiredValidator();

			if (sch.DateProvodkiField.IsRequired) DateProvodki.Validator = new V3.RequiredValidator();
			if (sch.OsnovanieField.IsRequired) DocumentOsnovanie.Validator = new V3.RequiredValidator();
			//if (sch.CurrencyField.IsRequired)			Currency.Validator = new V3.RequiredValidator();

			if (sch.ProdavetsField.IsRequired) Prodavets.Validator = new V3.RequiredValidator();
			if (sch.ProdavetsNameField.IsRequired) ProdavetsName.Validator = new V3.RequiredValidator();
			if (sch.ProdavetsAddressField.IsRequired) ProdavetsAddress.Validator = new V3.RequiredValidator();
			if (sch.ProdavetsINNField.IsRequired) ProdavetsINN.Validator = new V3.RequiredValidator();
			if (sch.ProdavetsKPPField.IsRequired) ProdavetsKPP.Validator = new V3.RequiredValidator();


			if (sch.PokupatelField.IsRequired) Pokupatel.Validator = new V3.RequiredValidator();
			if (sch.PokupatelNameField.IsRequired) PokupatelName.Validator = new V3.RequiredValidator();
			if (sch.PokupatelAddressField.IsRequired) PokupatelAddress.Validator = new V3.RequiredValidator();
			if (sch.PokupatelINNField.IsRequired) PokupatelINN.Validator = new V3.RequiredValidator();
			if (sch.PokupatelKPPField.IsRequired) PokupatelKPP.Validator = new V3.RequiredValidator();

			if (sch.GOPersonField.IsRequired) GOPerson.Validator = new V3.RequiredValidator();
			if (sch.GOPersonDataField.IsRequired) GOPersonData.Validator = new V3.RequiredValidator();

			if (sch.GPPersonField.IsRequired) GPPerson.Validator = new V3.RequiredValidator();
			if (sch.GPPersonDataField.IsRequired) GPPersonData.Validator = new V3.RequiredValidator();

			if (sch.DogovorField.IsRequired) Dogovor.Validator = new V3.RequiredValidator();
			if (sch.DogovorTextField.IsRequired) DogovorText.Validator = new V3.RequiredValidator();
			if (sch.PrilozhenieField.IsRequired) Prilozhenie.Validator = new V3.RequiredValidator();
			if (sch.BillOfLadingField.IsRequired) BillOfLading.Validator = new V3.RequiredValidator();

			if (sch.PrimechanieField.IsRequired) Primechanie.Validator = new V3.RequiredValidator();
		}

		private void SetConstFilter()
		{
			Supplier.DataSource.Check.Value = V2.Persons.CheckType.Checked;
			Supplier.DataSource.Check.Enabled = Supplier.DataSource.Check.Fixed = true;

			#region Продавец

			Prodavets.DataSource.Check.Value = V2.Persons.CheckType.Checked;
			Prodavets.DataSource.Check.Enabled = Prodavets.DataSource.Check.Fixed = true;

			Rukovoditel.DataSource.Type.Value = V2.Persons.PersonTypes.NP;
			Rukovoditel.DataSource.Type.Enabled = Rukovoditel.DataSource.Type.Fixed = true;

			Buhgalter.DataSource.Type.Value = V2.Persons.PersonTypes.NP;
			Buhgalter.DataSource.Type.Enabled = Buhgalter.DataSource.Type.Fixed = true;

			#endregion

			#region Покупатель

			Pokupatel.DataSource.Check.Value = V2.Persons.CheckType.Checked;
			Pokupatel.DataSource.Check.Enabled = Pokupatel.DataSource.Check.Fixed = true;

			#endregion

			if( !sch.New )
			{
				CorrectingDoc.DataSource.IDs.Add( sch._ID, FOptItemFlags.NotEquals );
				CorrectingDoc.DataSource.IDs.Enabled = true;
			}

			SetBaseDocTypes( DocumentOsnovanie, sch.OsnovanieField._ID );

			SetBaseDocTypes( CorrectingDoc, sch.CorrectingDocField._ID );

			SetBaseDocTypes( Dogovor, sch.DogovorField._ID );

			SetBaseDocTypes( Prilozhenie, sch.PrilozhenieField._ID );

			SetBaseDocTypes( BillOfLading, sch.BillOfLadingField._ID );

			SetBaseDocTypes( Platezhki, sch.PlatezhkiField._ID );

			SetBaseDocTypes( Schet, sch.SchetField._ID );
		}

		private void SetHandlers()
		{
			DocDate.V3EV_Changed += new V3.ChangedEventHandler(DateDoc_V3EV_Changed);
			flagCorrecting.V3EV_Changed+=new V3.ChangedEventHandler( flagCorrecting_V3EV_Changed );
			CorrectingDoc.PreRender += new EventHandler(CorrectingDoc_PreRender);
			CorrectingDoc.V3EV_BeforeSearch+=new EventHandler( CorrectingDoc_V3EV_BeforeSearch );
			CorrectingDoc.V3EV_Changed+=new V3.ChangedEventHandler( CorrectingDoc_V3EV_Changed );

			DateProvodki.V3EV_Changed += new V3.ChangedEventHandler(DateProvodki_V3EV_Changed);

			#region Основание

			DocumentOsnovanie.PreRender += new EventHandler(DocumentOsnovanie_PreRender);
			DocumentOsnovanie.V3EV_Changed += new V3.ChangedEventHandler(DocumentOsnovanie_V3EV_Changed);
			DocumentOsnovanie.V3EV_BeforeSearch += new EventHandler(DocumentOsnovanie_V3EV_BeforeSearch);

			#endregion

			Currency.PreRender += new EventHandler(Currency_PreRender);
			Currency.V3EV_Changed += new V3.ChangedEventHandler(Currency_V3EV_Changed);

			#region Реальный поставщик

			Supplier.PreRender += new EventHandler(Supplier_PreRender);
			Supplier.V3EV_BeforeSearch += new EventHandler(Person_V3EV_BeforeSearch);
			Supplier.V3EV_Changed += new V3.ChangedEventHandler(Supplier_V3EV_Changed);

			#endregion

			#region Продавец

			Prodavets.PreRender += new EventHandler(Prodavets_PreRender);
			Prodavets.V3EV_BeforeSearch += new EventHandler(Person_V3EV_BeforeSearch);
			Prodavets.V3EV_Changed += new V3.ChangedEventHandler(Prodavets_V3EV_Changed);

			Rukovoditel.PreRender += new EventHandler(Rukovoditel_PreRender);
			Rukovoditel.V3EV_BeforeSearch += new EventHandler(Rukovoditel_V3EV_BeforeSearch);
			Rukovoditel.V3EV_Changed += new V3.ChangedEventHandler(Rukovoditel_V3EV_Changed);
			if (sch.RukovoditelTextField.IsRequired) RukovoditelText.V3EV_Changed += new V3.ChangedEventHandler(RukovoditelText_V3EV_Changed);

			Buhgalter.PreRender += new EventHandler(Buhgalter_PreRender);
			Buhgalter.V3EV_BeforeSearch += new EventHandler(Buhgalter_V3EV_BeforeSearch);
			Buhgalter.V3EV_Changed += new V3.ChangedEventHandler(Buhgalter_V3EV_Changed);
			if (sch.BuhgalterTextField.IsRequired) BuhgalterText.V3EV_Changed += new V3.ChangedEventHandler(BuhgalterText_V3EV_Changed);

			#endregion

			#region Покупатель

			Pokupatel.PreRender += new EventHandler(Pokupatel_PreRender);
			Pokupatel.V3EV_BeforeSearch += new EventHandler(Person_V3EV_BeforeSearch);
			Pokupatel.V3EV_Changed += new V3.ChangedEventHandler(Pokupatel_V3EV_Changed);
			fFullName.V3EV_Changed += new V3.ChangedEventHandler(fFullName_V3EV_Changed);

			#endregion

			#region Договор

			Dogovor.PreRender += new EventHandler(Dogovor_PreRender);
			Dogovor.V3EV_BeforeSearch += new EventHandler(Dogovor_V3EV_BeforeSearch);
			Dogovor.V3EV_Changed += new V3.ChangedEventHandler(Dogovor_V3EV_Changed);

			Prilozhenie.PreRender += new EventHandler(Prilozhenie_PreRender);
			Prilozhenie.V3EV_BeforeSearch += new EventHandler(Prilozhenie_V3EV_BeforeSearch);
			Prilozhenie.V3EV_Changed += new V3.ChangedEventHandler(Prilozhenie_V3EV_Changed);

			BillOfLading.PreRender += new EventHandler(BillOfLading_PreRender);
			BillOfLading.V3EV_BeforeSearch += new EventHandler( BillOfLading_V3EV_BeforeSearch );
			#endregion

			#region ГО

			GOPerson.PreRender += new EventHandler(GOPerson_PreRender);
			GOPerson.V3EV_BeforeSearch += new EventHandler(Person_V3EV_BeforeSearch);
			GOPerson.V3EV_Changed += new V3.ChangedEventHandler(GOPerson_V3EV_Changed);

			#endregion

			#region ГП

			GPPerson.PreRender += new EventHandler(GPPerson_PreRender);
			GPPerson.V3EV_BeforeSearch += new EventHandler(Person_V3EV_BeforeSearch);
			GPPerson.V3EV_Changed += new V3.ChangedEventHandler(GPPerson_V3EV_Changed);

			#endregion

			#region Платежки

			Platezhki.V3EV_BeforeSearch += new EventHandler(Platezhki_V3EV_BeforeSearch);
			Platezhki.V3EV_Changed += new V3.ChangedEventHandler(Platezhki_V3EV_Changed);

			#endregion

			#region Предоплата

			Schet.V3EV_BeforeSearch += new EventHandler(Schet_V3EV_BeforeSearch);
			Schet.V3EV_Changed += new V3.ChangedEventHandler(Schet_V3EV_Changed);
			Schet.PreRender += new EventHandler(Schet_PreRender);

			#endregion

			if (sch.PrimechanieField.IsRequired) Primechanie.V3EV_Changed += new V3.ChangedEventHandler(Primechanie_V3EV_Changed);
		}

		private void SetControlFocusOrder()
		{
			if (sch.New) ctrlAfterNumber = DocDate;
			DocName.NextControl = DateProvodki;
			DateProvodki.NextControl = Currency;

			Currency.NextControl = Prodavets;
			Prodavets.NextControl = Rukovoditel;

			Rukovoditel.NextControl = RukovoditelText;
			RukovoditelText.NextControl = Buhgalter;

			Buhgalter.NextControl = BuhgalterText;
			BuhgalterText.NextControl = Pokupatel;

			Pokupatel.NextControl = Dogovor;

			Dogovor.NextControl = DogovorText;
			DogovorText.NextControl = Prilozhenie;
			Prilozhenie.NextControl = BillOfLading;
			BillOfLading.NextControl = GOPerson;

			GOPerson.NextControl = GPPerson;
			GPPerson.NextControl = Platezhki;

			Platezhki.NextControl = Primechanie;
		}

		private void SetMasterControl()
		{
			SupplierName.Master = Supplier;
			ProdavetsName.Master = Prodavets;
			PokupatelName.Master = Pokupatel;
			GOPersonData.Master = GOPerson;
			GPPersonData.Master = GPPerson;
		}

		private void SetReadOnly()
		{
			SupplierName.ReadOnly = SupplierINN.ReadOnly = SupplierAddress.ReadOnly =
			ProdavetsName.ReadOnly = ProdavetsINN.ReadOnly = ProdavetsAddress.ReadOnly =
			PokupatelName.ReadOnly = PokupatelINN.ReadOnly = PokupatelAddress.ReadOnly =
			DogovorText.ReadOnly =
			GOPersonData.ReadOnly = GPPersonData.ReadOnly = RukovoditelText.ReadOnly = BuhgalterText.ReadOnly = true;

			flagCorrecting.ReadOnly = CorrectingDoc.ReadOnly = true;

			DocumentOsnovanie.ReadOnly =
			Supplier.ReadOnly =
			Prodavets.ReadOnly =
			Pokupatel.ReadOnly =
			Dogovor.ReadOnly = Prilozhenie.ReadOnly = BillOfLading.ReadOnly =
			Currency.ReadOnly =
			Platezhki.ReadOnly =
			Schet.ReadOnly =
			GOPerson.ReadOnly =
			GPPerson.ReadOnly =
			SupplierKPP.ReadOnly = ProdavetsKPP.ReadOnly = PokupatelKPP.ReadOnly =
				!DocEditable || sch._CorrectingDoc.Length > 0 || sch.IsCorrected;

			// Дата должна быть также редактируема как и номер счета-фактуры
			DateProvodki.ReadOnly = Primechanie.ReadOnly =
				Rukovoditel.ReadOnly = Buhgalter.ReadOnly = !DocEditable;
		}


		private void RefreshControlsReadOnly()
		{
			DocumentOsnovanie.RefreshRequired =
				Supplier.RefreshRequired =
				Prodavets.RefreshRequired =
				Pokupatel.RefreshRequired =
				Dogovor.RefreshRequired =
				Prilozhenie.RefreshRequired =
				BillOfLading.RefreshRequired =
				Currency.RefreshRequired =
				Platezhki.RefreshRequired =
				Schet.RefreshRequired =
				Rukovoditel.RefreshRequired =
				Buhgalter.RefreshRequired =
				GOPerson.RefreshRequired =
				GPPerson.RefreshRequired =
				ProdavetsKPP.RefreshRequired =
				PokupatelKPP.RefreshRequired = true;
		}


		private void SetInitValue()
		{
			Prodavets.WeakList = sch._Persons;
			Pokupatel.WeakList = sch._Persons;
			if (!postRequest)
			{
				if (DocEditable && !IsPrintVersion)
				{
					if (sch.New || !IsInDocView)
						V3CS_SetFocus("DocNumber");
				}

				int docId = DocId;
				bool fl = true;
				if (sch.New || sch.DataUnavailable)
				{
					if (docId != 0)
					{
						V2.Docs.Doc d = new V2.Docs.Doc( docId.ToString() );
						if( d.Unavailable ) fl = false;
						if( d.DataUnavailable ) fl = false;

						if( fl )
						{
							switch( d._Type )
							{
								case Kesco.Lib.Web.DocTypes.DocType._SchetPredoplata:
									fl = false;
									Schet_InfoFullClear();
									Schet_InfoSet(docId.ToString());
									break;
								case Kesco.Lib.Web.DocTypes.DocType._TTN:
								case Kesco.Lib.Web.DocTypes.DocType._Claim:
								case Kesco.Lib.Web.DocTypes.DocType._ActUSL:
									fl = false;

									if( DocumentOsnovanie_FacilityChange( d._ID ) )
									{
										sch._Osnovanie = d._ID;
										SetSchDataBy_DocumentOsnovanie( sch._Osnovanie );
										V3CS_RefreshSales();

										SetNumberByOsnovanie();
									}

									break;
							}
						}
					}
					else
						FillSchByDogovor();
				}

				if (!fl) return;

				if (sch._Osnovanie.Length > 0)
				{
					V2.Docs.Doc d = sch.Osnovanie;
					if (d.Unavailable) return;
					switch (d._Type)
					{
						case Kesco.Lib.Web.DocTypes.DocType._TTN:
							SetReadOnlyBY_TTN();
							V3CS_RefreshDetailsSupplier(false);
							break;
						case Kesco.Lib.Web.DocTypes.DocType._ActUSL:
							SetReadOnlyBY_AktUsl();
							V3CS_RefreshDetailsSupplier(true);
							break;

						default:
							V3CS_RefreshDetailsSupplier(false);
							break;
					}
				}
				else
					V3CS_RefreshDetailsSupplier(false);

			}
		}

		private void FillSchByDogovor()
		{
			System.Collections.Specialized.StringCollection linkDocs = Kesco.Lib.Web.ConvertExtention.Convert.Str2Collection(sch._GetBaseDocs(""));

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
						ShowDetails_Required("2");
					}
					else
					{
						sch._Prodavets = _currentperson;
						Prodavets_InfoClear();
						Prodavets_InfoSet();
						ShowDetails_Required("1");
					}

				}
			}
		}

		#region Override

		protected override void V3_ProcessClientCommand(string name)
		{
			switch (name)
			{
				case "DownUp":
					ShowDetails(ElCmd.GetAttribute("arg0"));
					break;
				case "GetContact":
					GetContact(ElCmd.GetAttribute("arg0"), ElCmd.GetAttribute("arg1"), ElCmd.HasAttribute("arg2") ? ElCmd.GetAttribute("arg2") : null);
					break;
				case "CheckOsn":
					if (!DocEditable) return;
					if (sch._Osnovanie.Length > 0)
						SetSchDataBy_DocumentOsnovanie(sch._Osnovanie);
					else
						V3CS_Alert("Не указан документ основание.");
					break;
				case "DocumentOsnovanie_InfoSet":
					DocumentOsnovanie_InfoSet(ElCmd.GetAttribute("arg0"));
					break;
				case "DocumentOsnovanie_InfoClear":
					DocumentOsnovanie_InfoClear(ElCmd.GetAttribute("arg0"));
					break;

				case "ShowPril":
					ShowFacturaPril = !ShowFacturaPril;
					V3CS_RefreshFacturaPril();
					break;
				case "flagCorrecting_Uncheck":
					flagCorrecting_Uncheck();
					break;
				case "ShowHideCorrectingDoc":
					ShowHideCorrectingDoc( ElCmd.GetAttribute("arg0" ).Equals( "1" ) );
					break;
				case "CorrectingDoc_InfoClear":
					CorrectingDoc_InfoClear( ElCmd.GetAttribute("arg0" ) );
					break;
				case "CorrectingDoc_InfoSet":
					CorrectingDoc_InfoSet();
					break;
				default:
					base.V3_ProcessClientCommand(name);
					break;
			}
		}

		protected override void CheckBeforeSave(Hashtable ht)
		{
			base.CheckBeforeSave(ht);
			bool UE;
			CheckFieldDogovorUE(out UE);

			if( flagCorrecting.Value == "1" )
			{
				if( sch._CorrectingDoc.Length == 0 )
				{
					ht.Add("X0",new V3.OnCheckNotification( MSG_НеУказанКорректируемый, true )); CorrectingDoc.SetFocus(); return;
				}
			}
			else if( sch._CorrectingDoc.Length > 0 ) CorrectingDoc.Value = "";

			if (sch._Date.Length == 0)
			{
				ht.Add("X0", new V3.OnCheckNotification("Не указана дата счета.", true));
				DocDate.SetFocus();
				return;
			}
			if (sch._DateProvodki.Length == 0)
			{
				ht.Add("X0", new V3.OnCheckNotification("Не указана дата проводки счета.", true));
				DateProvodki.SetFocus();
				return;
			}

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


			if (sch.DogovorField.IsRequired && sch._Dogovor.Length == 0)
			{
				ht.Add("X0", new V3.OnCheckNotification("Не заполнено поле '" + sch.DogovorField.Name + "'", true));
				Dogovor.SetFocus();
				return;
			}

			SetKursAndScale(ht); //Получение курса и кратности по дате документа


			if (sch.PrimechanieField.IsRequired && sch._Primechanie.Length == 0)
			{
				ht.Add("X0", new V3.OnCheckNotification("Не заполнено поле '" + sch.PrimechanieField.Name + "'", true));
				Primechanie.SetFocus();
				return;
			}

			if (sch.PrilozhenieField.IsRequired && sch._Prilozhenie.Length == 0)
			{
				ht.Add("X0", new V3.OnCheckNotification("Не заполнено поле '" + sch.PrilozhenieField.Name + "'", true));
				Prilozhenie.SetFocus();
				return;
			}

			if (sch.BillOfLadingField.IsRequired && sch._BillOfLading.Length == 0)
			{
				ht.Add("X0", new V3.OnCheckNotification("Не заполнено поле '" + sch.BillOfLadingField.Name + "'", true));
				BillOfLading.SetFocus();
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
				//if (sch.Dogovor.DataUnavailable){ht.Add("X0",new V3.OnCheckNotification("Документ #"+sch._Dogovor+" не имеет эл.формы.",true)); return;}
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
								if (prl == null) prl = sch.Dogovor.Prilozheniya[i];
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
		}

		protected override void RemoveBaseDoc(string _document, string _field)
		{
			base.RemoveBaseDoc(_document, _field);
			if (_field.Equals(sch.SchetField._ID))
			{
				RemovePlatezhkiBySchet(_document);
				V3CS_RefreshSchetData();
			}
		}

		protected override void RefreshViewBaseDocs()
		{
			base.RefreshViewBaseDocs();
			V3CS_RefreshPlatezhkiData();
		}

		protected override void RefreshView()
		{
			base.RefreshView();

			Prodavets_InfoSet();
			Prodavets.RefreshRequired = true;
			ShowDetails_Required("1");

			Pokupatel_InfoSet();
			Pokupatel.RefreshRequired = true;
			ShowDetails_Required("2");

			Dogovor.RefreshRequired = true;
			Prilozhenie.RefreshRequired = true;

			GOPerson_InfoSet();
			GOPerson.RefreshRequired = true;
			ShowDetails_Required("3");

			GPPerson_InfoSet();
			GPPerson.RefreshRequired = true;
			ShowDetails_Required("4");

			Supplier_InfoSet();
			Supplier.RefreshRequired = true;
			ShowDetails_Required("5");

			DocumentOsnovanie.RefreshRequired = true;

			V3CS_RefreshSchetData();
			V3CS_RefreshPlatezhkiData();
			//V3CS_RefreshPayments();
			//V3CS_RefreshNewLinkDoc();
		}


		protected override void V3_LoadState()
		{
			base.V3_LoadState();
			_fpokname = El.GetAttribute( "fPokName" );
		}

		protected override void V3_SaveState()
		{
			base.V3_SaveState();
			El.SetAttribute( "fPokName", _fpokname );
		}

		#endregion

		#region UE

		private void CheckFieldDogovorUE()
		{
			bool UE;
			CheckFieldDogovorUE(out UE);
		}

		private void CheckFieldDogovorUE(out bool UE)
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


			if( !DocEditable || sch._CorrectingDoc.Length > 0 || sch.IsCorrected ) Currency.ReadOnly = true;
		}


		private void SetKursAndScale(Hashtable ht)
		{
			decimal kurs;
			sch._Kurs = "";
			sch._FormulaDescr = "";


			if (sch._Dogovor.Length == 0) return;
			if (sch.Dogovor.Unavailable || sch.Dogovor.DataUnavailable) return;
			V2.Docs.Doc dc = new V2.Docs.Doc(sch._Dogovor);

			sch._DogovorText = (sch.Dogovor.NameRusFull.Length > 0) ? sch.Dogovor.NameRusFull : sch._DogovorText;

			if (!dc.Type.ChildOf(Kesco.Lib.Web.DocTypes.DocType._Dogovor)) return;
			else
			{
				if (sch._Prilozhenie.Length > 0 && !sch.Prilozhenie.Unavailable && !sch.Prilozhenie.DataUnavailable)
				{
					if (!sch.Prilozhenie.UE) return;
					else
					{
						kurs = sch.Prilozhenie.GetCoefUe2Valuta(sch.Date);
						sch._Currency = sch.Prilozhenie._Valyuta;
						sch._Kurs = (kurs == 1) ? "" : Kesco.Lib.Web.ConvertExtention.Convert.Decimal2Str(kurs, sch.CurrencyScale * 2);
						sch._FormulaDescr = (kurs == 1) ? "" : sch.Prilozhenie.FormulaDescr;
						return;
					}
				}
				else if (!sch.Dogovor.UE) return;
			}

			kurs = sch.Dogovor.GetCoefUe2Valuta(sch.Date);
			sch._Currency = sch.Dogovor._Valyuta;
			sch._Kurs = (kurs == 1) ? "" : Kesco.Lib.Web.ConvertExtention.Convert.Decimal2Str(kurs, sch.CurrencyScale * 2);
			sch._FormulaDescr = (kurs == 1) ? "" : sch.Dogovor.FormulaDescr;
		}

		#endregion

		#region ShowDetails

		protected string p1Display(bool fl)
		{
			if (!DocEditable && fl) return "block";
			return UserSettings["person1"].Equals("1") && fl ? "block" : "none";
		}

		protected string p2Display(bool fl)
		{
			if (!DocEditable && fl) return "block";
			return UserSettings["person2"].Equals("1") && fl ? "block" : "none";
		}

		protected string p3Display(bool fl)
		{
			if (!DocEditable && fl) return "block";
			return UserSettings["person3"].Equals("1") && fl ? "block" : "none";
		}

		protected string p4Display(bool fl)
		{
			if (!DocEditable && fl) return "block";
			return UserSettings["person4"].Equals("1") && fl ? "block" : "none";
		}

		protected string p5Display(bool fl)
		{
			if (!DocEditable && fl) return "block";
			return UserSettings["person5"].Equals("1") && fl ? "block" : "none";
		}


		private void V3CS_RefreshDetailsProdavets()
		{
			if (DocEditable && !IsPrintVersion)
				JS.Write("document.getElementById('p1DownUp').innerHTML=\"<img src='/styles/{0}' border='0'>\";", UserSettings["person1"].Equals("1") ? "ScrollUpEnabled.gif" : "ScrollDownEnabled.gif");

			bool fl = true;
			for (int i = 0; i <= 7; i++)
			{
				switch (i)
				{
					case 0:
						fl = (sch._ProdavetsName.Length > 0);
						break;
					case 1:
						fl = (sch._ProdavetsINN.Length > 0);
						break;
					//case 2: fl=(sch._ProdavetsAddress.Length>0);break;
				}
				JS.Write("if (document.getElementById('tr1_" + i + "')!=null) document.getElementById('tr1_" + i + "').style.display='{0}';", p1Display(fl));
				fl = true;
			}
			//if (p1Display.Equals("block")&&postRequest) V3CS_RefreshContactButton1();
		}

		private void V3CS_RefreshDetailsPokupatel()
		{
			if (DocEditable && !IsPrintVersion)
				JS.Write("document.getElementById('p2DownUp').innerHTML=\"<img src='/styles/{0}' border='0'>\";", UserSettings["person2"].Equals("1") ? "ScrollUpEnabled.gif" : "ScrollDownEnabled.gif");

			bool fl = true;
			for (int i = 0; i < 3; i++)
			{
				switch (i)
				{
					case 0:
						fl = (sch._PokupatelName.Length > 0);
						break;
					case 1:
						fl = (sch._PokupatelINN.Length > 0);
						break;
						//	case 2: fl=(sch._PokupatelAddress.Length>0);break;
				}
				JS.Write("if (document.getElementById('tr2_" + i + "')!=null) document.getElementById('tr2_" + i + "').style.display='{0}';", p2Display(fl));
				fl = true;
			}

			//if (p2Display.Equals("block")&&postRequest) V3CS_RefreshContactButton2();
		}

		private void V3CS_RefreshDetailsGOPerson()
		{
			if (DocEditable && !IsPrintVersion)
				JS.Write("document.getElementById('p3DownUp').innerHTML=\"<img src='/styles/{0}' border='0'>\";", UserSettings["person3"].Equals("1") ? "ScrollUpEnabled.gif" : "ScrollDownEnabled.gif");

			bool fl = true;
			for (int i = 0; i < 1; i++)
			{
				switch (i)
				{
					case 0:
						fl = (sch._GOPersonData.Length > 0);
						break;
				}
				JS.Write("if (document.getElementById('tr3_" + i + "')!=null) document.getElementById('tr3_" + i + "').style.display='{0}';", p3Display(fl));
				fl = true;
			}

			//if (p3Display.Equals("block")&&postRequest) V3CS_RefreshContactButton3();
		}

		private void V3CS_RefreshDetailsGPPerson()
		{
			if (DocEditable && !IsPrintVersion)
				JS.Write("document.getElementById('p4DownUp').innerHTML=\"<img src='/styles/{0}' border='0'>\";", UserSettings["person4"].Equals("1") ? "ScrollUpEnabled.gif" : "ScrollDownEnabled.gif");
			bool fl = true;
			for (int i = 0; i < 1; i++)
			{
				switch (i)
				{
					case 0:
						fl = (sch._GPPersonData.Length > 0);
						break;
				}
				JS.Write("if (document.getElementById('tr4_" + i + "')!=null) document.getElementById('tr4_" + i + "').style.display='{0}';", p4Display(fl));
				fl = true;
			}

			//if (p4Display.Equals("block")&&postRequest) V3CS_RefreshContactButton4();
		}

		private void V3CS_RefreshDetailsSupplier( bool showFirstRow )
		{
			try
			{
				if (DocEditable && !IsPrintVersion)
					JS.Write("document.getElementById('p5DownUp').innerHTML=\"<img src='/styles/{0}' border='0'>\";", UserSettings["person5"].Equals("1") ? "ScrollUpEnabled.gif" : "ScrollDownEnabled.gif");

				bool fl = true;
				bool hasValues = (sch._SupplierName.Length > 0 || sch._SupplierINN.Length > 0 || sch._SupplierKPP.Length > 0 || sch._SupplierAddress.Length > 0);
				for (int i = 0; i <= 3; i++)
				{
					switch (i)
					{
						case 0:
							fl = (sch._SupplierName.Length > 0);
							break;
						case 1:
							fl = (sch._SupplierINN.Length > 0 || sch._SupplierKPP.Length > 0);
							break;
						case 2:
							fl = (sch._SupplierAddress.Length > 0);
							break;
						case 3:
							fl = hasValues;
							break;
					}
					JS.Write("if (document.getElementById('tr5_" + i + "')!=null) document.getElementById('tr5_" + i + "').style.display='{0}';", p5Display(fl));
					fl = true;
				}

				JS.Write("if (document.getElementById('tr_supplier')!=null) document.getElementById('tr_supplier').style.display='{0}';",
						(( !DocEditable ? hasValues && showFirstRow : showFirstRow ) ? "block" : "none"));
			}
			catch( Exception ex )
			{
				throw new Kesco.Lib.Log.DetailedException( ex.Message, ex, JS.ToString() );
			}
		}


		private void ShowDetails(string inx)
		{
			ShowDetails(inx, postRequest);
		}

		private void ShowDetails(string inx, bool rebuild)
		{
			if (rebuild) UserSettings["person" + inx] = UserSettings["person" + inx].Equals("0") ? "1" : "0";

			switch (inx)
			{
				case "1":
					V3CS_RefreshDetailsProdavets();
					break;
				case "2":
					V3CS_RefreshDetailsPokupatel();
					break;
				case "3":
					V3CS_RefreshDetailsGOPerson();
					break;
				case "4":
					V3CS_RefreshDetailsGPPerson();
					break;
				case "5":
					V3CS_RefreshDetailsSupplier( true );
					break;
			}

		}

		private void ShowDetails_Required(string inx)
		{
			UserSettings["person" + inx] = "0";
			ShowDetails(inx, true);
		}

		#endregion

		#region Handlers

		private void Person_V3EV_BeforeSearch(object sender, EventArgs e)
		{
			if( sender is V3.Person )
				SetPersonRestrictions((V3.Person)sender, sch._Date);
		}


		private void CheckKontrolDataSchByDataOsn(V3.KescoControl ctrl, string _inx)
		{
			if (sch._Osnovanie.Length == 0) return;
			if (sch.Osnovanie.Unavailable || sch.Osnovanie.DataUnavailable) return;

			if (sch.Osnovanie._Type.Equals(Kesco.Lib.Web.DocTypes.DocType._TTN))
			{
				V2.Docs.SCH.Nakladnaya nkl = new V2.Docs.SCH.Nakladnaya(sch._Osnovanie);
				switch (_inx)
				{
					case "1":
						if (!nkl._Postavschik.Equals(sch._Prodavets))
						{
							ctrl.Ntf.Add(_Msg_ОснованиеПродавец);
							break;
						}
						if (!nkl._PostavschikAddress.Equals(sch._ProdavetsAddress))
						{
							ctrl.Ntf.Add(_Msg_ОснованиеПродавецАдрес);
						}
						break;
					case "2":
						if (!nkl._Platelschik.Equals(sch._Pokupatel))
						{
							ctrl.Ntf.Add(_Msg_ОснованиеПокупатель);
							break;
						}
						if (!nkl._PlatelschikAddress.Equals(sch._PokupatelAddress))
						{
							ctrl.Ntf.Add(_Msg_ОснованиеПокупательАдрес);
						}
						break;
					case "3":
						if (!nkl._GOPerson.Equals(sch._GOPerson))
						{
							ctrl.Ntf.Add(_Msg_ОснованиеГО);
							break;
						}
						if (!nkl._GOPersonData.Equals(sch._GOPersonData))
						{
							ctrl.Ntf.Add(_Msg_ОснованиеГОРеквизиты);
						}
						break;
					case "4":
						if (!nkl._GPPerson.Equals(sch._GPPerson))
						{
							ctrl.Ntf.Add(_Msg_ОснованиеГП);
							break;
						}
						if (!nkl._GPPersonData.Equals(sch._GPPersonData))
						{
							ctrl.Ntf.Add(_Msg_ОснованиеГПРеквизиты);
						}
						break;
				}

			}
			else if (sch.Osnovanie._Type.Equals(Kesco.Lib.Web.DocTypes.DocType._ActUSL))
			{
				V2.Docs.AKTS.AktUsl akt = new V2.Docs.AKTS.AktUsl(sch._Osnovanie);
				switch (_inx)
				{
					case "1":
						if (!akt._Ispolnitel.Equals(sch._Prodavets)) ctrl.Ntf.Add(_Msg_ОснованиеИсполнитель);
						break;
					case "2":
						if (!akt._Zakazchik.Equals(sch._Pokupatel)) ctrl.Ntf.Add(_Msg_ОснованиеЗаказчик);
						break;
					case "3":
						if (!akt._GOPerson.Equals(sch._GOPerson))
						{
							ctrl.Ntf.Add(_Msg_ОснованиеГО);
							break;
						}
						if (!akt._GOPersonData.Equals(sch._GOPersonData))
						{
							ctrl.Ntf.Add(_Msg_ОснованиеГОРеквизиты);
						}
						break;
					case "4":
						if (!akt._GPPerson.Equals(sch._GPPerson))
						{
							ctrl.Ntf.Add(_Msg_ОснованиеГП);
							break;
						}
						if (!akt._GPPersonData.Equals(sch._GPPersonData))
						{
							ctrl.Ntf.Add(_Msg_ОснованиеГПРеквизиты);
						}
						break;
				}
			}
		}


		#region Корректируемый документ

		private void flagCorrecting_V3EV_Changed( V3.KescoControl sender, V3.ChangedEventArgs e )
		{
			if( !flagCorrecting.Checked && sch._CorrectingDoc.Length > 0 )
			{
				System.Text.StringBuilder sb = new System.Text.StringBuilder();
				sb.Append("ВНИМАНИЕ!!!\nВы уверены, что хотите очистить ссылку на корректируемый документ?!\n");

				JS.Write( "if (confirm({0})) doSrvCmd('flagCorrecting_Uncheck'); else doSrvCmd('ShowHideCorrectingDoc', 1);", AddJSArg( sb.ToString() ) );
				return;
			}

			ShowHideCorrectingDoc( flagCorrecting.Value.Equals( "1" ) );
		}

		private void flagCorrecting_Uncheck()
		{
			ShowHideCorrectingDoc( false );
			sch._CorrectingDoc = "";
			SetReadOnly();
			RefreshControlsReadOnly();
		}

		private void ShowHideCorrectingDoc( bool show )
		{
			JS.Write( "document.getElementById('tdCorrectingDoc').style.display='{0}';", show ? "block" : "none" );
			if( show )
			{
				flagCorrecting.Value = "1";
				CorrectingDoc.Validator = new V3.RequiredValidator();
				CorrectingDoc.RefreshRequired = true;
			}
			else
				CorrectingDoc.Validator = null;
		}

		private void CorrectingDoc_PreRender(object sender, EventArgs e)
		{
			ValidateBaseDocDate(CorrectingDoc, sch.CorrectingDoc);
		}

		private void CorrectingDoc_V3EV_BeforeSearch(object sender, EventArgs e)
		{
			CorrectingDoc.DataSource.Person.Clear();
			if(sch._Prodavets.Length>0) CorrectingDoc.DataSource.Person.Add(int.Parse(sch._Prodavets));
			if(sch._Prodavets.Length>0) CorrectingDoc.DataSource.Person.Add(int.Parse(sch._Prodavets));
			CorrectingDoc.DataSource.Person.Fixed=CorrectingDoc.DataSource.Person.Enabled=(CorrectingDoc.DataSource.Person.Count>0);

			CorrectingDoc.DataSource.LinkedDoc.Clear();
			if (sch._Dogovor.Length>0)CorrectingDoc.DataSource.LinkedDoc.Add(Dogovor.ValueInt);
			CorrectingDoc.DataSource.LinkedDoc.Fixed=CorrectingDoc.DataSource.LinkedDoc.Enabled=(CorrectingDoc.DataSource.LinkedDoc.Count>0);
		}

		private void CorrectingDoc_V3EV_Changed( V3.KescoControl sender, V3.ChangedEventArgs e )
		{
			System.Text.StringBuilder sb = new System.Text.StringBuilder();
			sb.Append( MSG_Attention );
			if( e.NewValue.Length > 0 )
			{
				// Проверка того, что выбранный документ уже откорректирован. В этом случае предлагается заменить документ на вытекающий из него корректирующий счет
				V2.Docs.SCH.Faktura correctingFaktura = new V2.Docs.SCH.Faktura( e.NewValue );
				StringCollection col = Kesco.Lib.Web.ConvertExtention.Convert.Str2Collection( correctingFaktura._GetSequelDocs( sch.CorrectingDocField._ID ) );
				if( col.Count > 1 )
				{
					V3CS_Alert( MSG_Больше1Корректирующего );
					CorrectingDoc_InfoClear( e.OldValue );
				}
				else if( col.Count == 1 && col[0] != sch._ID )
				{
					string original = CorrectingDoc.ValueText;
					do
					{
						sch._CorrectingDoc = col[0];
						correctingFaktura = new V2.Docs.SCH.Faktura( col[0] );
						col = Kesco.Lib.Web.ConvertExtention.Convert.Str2Collection( correctingFaktura._GetSequelDocs( sch.CorrectingDocField._ID ) );
					} while( col.Count >= 1 && col[0] != sch._ID );

					sb.Append( string.Format( MSG_DocAlreadyCorrected, original, CorrectingDoc.ValueText ) );
					sb.Append( MSG_LastDocAsCorrected );
				}
				else
					sb.Append( string.Format( MSG_ChosenCorrected, CorrectingDoc.ValueText) );

				sb.Append( MSG_DataMergedWithCorrected );
			}
			else
			{
				sb.Append( MSG_ConfirmUnlinkCorrected );
			}
			JS.Write( "if (confirm({1})) doSrvCmd('CorrectingDoc_InfoSet'); else doSrvCmd('CorrectingDoc_InfoClear',{0});", AddJSArg( e.OldValue ), AddJSArg( sb.ToString() ) );
		}

		/// <summary>
		/// Возврат старого значения корректируемого документа
		/// </summary>
		/// <param name="oldValue">Id старого документа (или "")</param>
		private void CorrectingDoc_InfoClear( string oldValue )
		{
			sch._CorrectingDoc = oldValue;
			CorrectingDoc.Validator = new V3.RequiredValidator();
		}

		/// <summary>
		/// Действия, выполняемые после изменения значения корректируемого документа
		/// </summary>
		private void CorrectingDoc_InfoSet()
		{
			if( sch._CorrectingDoc.Length > 0 )
				SetSchDataBy_Sch( sch._CorrectingDoc );
			else
			{
				CorrectingDoc.Validator = new V3.RequiredValidator();
				CorrectingDoc.RefreshRequired = true;
			}

			SetReadOnly();
			RefreshControlsReadOnly();
		}

		#endregion


		private void DateProvodki_V3EV_Changed(V3.KescoControl sender, V3.ChangedEventArgs e)
		{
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
			//V3CS_RefreshNewLinkDoc();
		}

		private void DateDoc_V3EV_Changed(V3.KescoControl sender, V3.ChangedEventArgs e)
		{
			if (sch._Osnovanie.Length > 0 && sch._Date.Length > 0)
				SetSchDataBy_DocumentOsnovanie(sch._Osnovanie);

			if (sch._Date.Length > 0 && sch._DateProvodki.Length == 0)
			{
				sch._DateProvodki = sch._Date;
				if (!DocumentOsnovanie.ReadOnly) DocumentOsnovanie.SetFocus();
				else Currency.SetFocus();
			}
			sch._Kurs = "";
			V3CS_RefreshKurs();

			Supplier.RefreshRequired = Prodavets.RefreshRequired = Rukovoditel.RefreshRequired = Buhgalter.RefreshRequired =
				Pokupatel.RefreshRequired = GOPerson.RefreshRequired = GPPerson.RefreshRequired = true;

			Dogovor.RefreshRequired = Prilozhenie.RefreshRequired = DocumentOsnovanie.RefreshRequired = CorrectingDoc.RefreshRequired = BillOfLading.RefreshRequired = true;
			V3CS_RefreshSchetData();
			V3CS_RefreshPlatezhkiData();

			sch._ProdavetsName = Person_GetName( sch._Prodavets );
			sch._SupplierName = Person_GetName( sch._Supplier );
		}


		private string Person_GetName( string personId )
		{
			string name = "", shortName = "";
			if( personId.Length > 0 )
			{
				V2.Person p = new V2.Person(personId);
				if( p == null || p.Unavailable ) return name;

				V2.Person.Card crd = p.GetCard( sch._Date.Length == 0 ? DateTime.Today : sch.Date );
				if( crd == null ) return name;

				if (name.Length == 0) shortName = name = crd.NameRus.Length > 0 ? crd.NameRus : crd.NameLat;

				DateTime date = sch._Date.Length == 0 ? DateTime.Today : sch.Date;

				if( crd.Person._Type.Equals("1") )
				{
					name = ((V2.Person.CardJ) crd)._FullName;

					if( date > new DateTime( 2009, 6, 8 ) && date < new DateTime( 2012, 6, 1 ) )
						name += " (" + shortName + ")";
				}
			}

			return name;
		}


		protected bool Person_PreRender(V3.Person control, string personId, string name, string inn, string kpp, string address)
		{
			if (personId.Length == 0)
			{
				control.ValueText = "";
				return false;
			}

			V2.Person p = new V2.Person(personId);
			if (p.Unavailable)
			{
				control.ValueText = "#" + personId;
				control.Ntf.Add(NTF_PersonIsNotAvailable);
				return false;
			}

			if (!p.Checked) control.Ntf.Add(NTF_PersonIsNotChecked);

			if (((inn.Length == 0) || (p._Inn.Length == 0)) && p.CheckTemplateData) control.Ntf.Add(_Msg_ЛицоИНН);

			SetPersonValidAtNtf(control, personId, sch._Date);

			V2.Person.Card crd = p.GetCard(sch._Date);
			if (crd != null)
			{
				if ((name.Length == 0) || (crd.NameLat.Length == 0 && crd.NameRus.Length == 0))
					control.Ntf.Add(_Msg_ЛицоНазвание);

				if ((kpp.Length == 0) || (crd._Kpp.Length == 0)) control.Ntf.Add(_Msg_ЛицоКПП);

				if (address.Length == 0)
					control.Ntf.Add(_Msg_ЛицоАдрес);
				if (crd._Address.Length == 0 && crd._AddressLat.Length == 0)
					control.Ntf.Add(_Msg_ЛицоАдресЮридический);
			}
			return true;
		}


		#region Реальный поставщик

		private void Supplier_PreRender(object sender, EventArgs e)
		{
			if(!Person_PreRender( Supplier, sch._Supplier, sch._SupplierName, sch._SupplierINN, sch._SupplierKPP, sch._SupplierAddress))
				return;
		}

		private void Supplier_V3EV_Changed(V3.KescoControl sender, V3.ChangedEventArgs e)
		{
			Supplier_InfoClear();
			Supplier_InfoSet();
			ShowDetails_Required("5");
			V3CS_RefreshContactButton5();
		}

		private void Supplier_InfoClear()
		{
			sch._SupplierName = "";
			sch._SupplierINN = "";
			sch._SupplierKPP = "";
			sch._SupplierAddress = "";
		}

		private void Supplier_InfoSet()
		{
			if (sch._Supplier.Length == 0) return;

			V2.Person p = sch.Supplier;
			if (p.Unavailable) return;

			V2.Person.Card crd = p.GetCard(sch._Date.Length == 0 ? DateTime.Today : sch.Date);
			if (crd == null) return;

			sch._SupplierName = Person_GetName(sch._Supplier);
			if (sch._SupplierINN.Length == 0) sch._SupplierINN = p._Inn;
			if (sch._SupplierKPP.Length == 0) sch._SupplierKPP = crd._Kpp;
			if (sch._SupplierAddress.Length == 0) sch._SupplierAddress = crd._Address.Length == 0 ? crd._AddressLat : crd._Address;
		}

		#endregion

		#region Продавец

		private void Prodavets_PreRender(object sender, EventArgs e)
		{
			if(!Person_PreRender( Prodavets, sch._Prodavets, sch._ProdavetsName, sch._ProdavetsINN, sch._ProdavetsKPP, sch._ProdavetsAddress))
				return;

			V2.Person.Card crd = sch.Prodavets.GetCard(sch._Date.Length == 0 ? DateTime.Today : sch.Date);

			if (crd != null && crd.Person._Type.Equals("1") )
				if ((sch._ProdavetsName.Length == 0) || ((V2.Person.CardJ) crd)._FullName.Length == 0)
					Prodavets.Ntf.Add(_Msg_ЛицоПолноеНазвание);

			if( sch._Dogovor.Length > 0 && !sch.Dogovor.Unavailable )
				if( sch.Dogovor.GetPersonIndex( sch._Prodavets ) <= (sch.Dogovor.DataUnavailable ? -1 : 0) )
					Prodavets.Ntf.Add( NTF_SmthIsNotMatchDogovor );

			if( sch._Prilozhenie.Length > 0 && !sch.Prilozhenie.Unavailable )
				if( sch.Prilozhenie.GetPersonIndex( sch._Prodavets ) <= (sch.Prilozhenie.DataUnavailable ? -1 : 0) )
					Prodavets.Ntf.Add( NTF_SmthIsNotMatchPrilozhenie );

			CheckKontrolDataSchByDataOsn(Prodavets, "1");
		}

		private void Prodavets_V3EV_Changed(V3.KescoControl sender, V3.ChangedEventArgs e)
		{
			if (e.OldValue.Equals(e.NewValue)) return;
			sch._Prodavets = e.NewValue;

			if (sch._Persons.Length > 0 && sch._Pokupatel.Length == 0)
			{
				System.Collections.Specialized.StringCollection personDocs = Kesco.Lib.Web.ConvertExtention.Convert.Str2Collection(sch._Persons);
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
			if (sch._Dogovor.Length == 0) Dogovor.TryFindSingleValue();
		}

		private void Prodavets_Changed()
		{
			Prodavets_InfoClear();
			Prodavets_InfoSet();
			ShowDetails_Required("1");
		}

		private void Prodavets_InfoClear()
		{
			sch._ProdavetsName = "";
			sch._ProdavetsAddress = "";
			sch._ProdavetsINN = "";
			sch._ProdavetsKPP = "";

			Rukovoditel.Value = "";
			sch._RukovoditelText = "";
			Buhgalter.Value = "";
			sch._BuhgalterText = "";

			if (sch._Platezhki.Length > 0) Platezhki_InfoClear(sch._Prodavets);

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

		private void Prodavets_InfoSet()
		{
			if (postRequest)
			{
				V3CS_RefreshPlatezhkiData();
				//V3CS_RefreshNewLinkDoc();
			}

			Schet.RefreshRequired = true;

			SetDocSigners();
			if (sch._Prodavets.Length == 0) return;

			Schet_InfoFullClear();
			V2.Person p = sch.Prodavets;

			if (p.Unavailable) return;
			V2.Person.Card crd = p.GetCard(sch._Date.Length == 0 ? DateTime.Today : sch.Date);
			if (crd == null) return;

			if (sch._ProdavetsINN.Length == 0) sch._ProdavetsINN = p._Inn;
			if (sch._ProdavetsAddress.Length == 0) sch._ProdavetsAddress = crd._Address.Length == 0 ? crd._AddressLat : crd._Address;
			if (sch._ProdavetsKPP.Length == 0) sch._ProdavetsKPP = crd._Kpp;
			sch._ProdavetsName = Person_GetName( sch._Prodavets );
		}

		private void Rukovoditel_PreRender(object sender, EventArgs e)
		{
			SetPersonValidAtNtf(Rukovoditel, Rukovoditel.Value, sch._Date);
		}

		private void Rukovoditel_V3EV_Changed(V3.KescoControl sender, V3.ChangedEventArgs e)
		{
			if (e.OldValue.Equals(e.NewValue)) return;

			if (e.OldValue.Equals(e.NewValue)) return;
			sch._RukovoditelText = "";
			if (e.NewValue.Length == 0) return;

			V2.Person p = new V2.Person(e.NewValue);
			if (p.Unavailable) return;

			V2.Person.CardN crd = (V2.Person.CardN) p.GetCard(sch._Date.Length == 0 ? DateTime.Today : sch.Date);
			sch._RukovoditelText = ( crd != null ? crd._FioRus : p._Name );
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

		private void RukovoditelText_V3EV_Changed(V3.KescoControl sender, V3.ChangedEventArgs e)
		{
		}


		private void Buhgalter_PreRender(object sender, EventArgs e)
		{
			SetPersonValidAtNtf(Buhgalter, Buhgalter.Value, sch._Date);
		}

		private void Buhgalter_V3EV_Changed(V3.KescoControl sender, V3.ChangedEventArgs e)
		{
			if (e.OldValue.Equals(e.NewValue)) return;
			sch._BuhgalterText = "";
			if (e.NewValue.Length == 0) return;

			V2.Person p = new V2.Person(e.NewValue);
			if (p.Unavailable) return;

			V2.Person.CardN crd = (V2.Person.CardN) p.GetCard(sch._Date.Length == 0 ? DateTime.Today : sch.Date);
			sch._BuhgalterText = ( crd != null ? crd._FioRus : p._Name );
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

		private void BuhgalterText_V3EV_Changed(V3.KescoControl sender, V3.ChangedEventArgs e)
		{
		}

		#endregion

		#region Покупатель

		private void Pokupatel_PreRender(object sender, EventArgs e)
		{
			if(!Person_PreRender( Pokupatel, sch._Pokupatel, sch._PokupatelName, sch._PokupatelINN, sch._PokupatelKPP, sch._PokupatelAddress))
				return;

			if( sch._Dogovor.Length > 0 && !sch.Dogovor.Unavailable )
				if( sch.Dogovor.GetPersonIndex( sch._Pokupatel ) <= (sch.Dogovor.DataUnavailable ? -1 : 0) )
					Pokupatel.Ntf.Add( NTF_SmthIsNotMatchDogovor );

			if( sch._Prilozhenie.Length > 0 && !sch.Prilozhenie.Unavailable )
				if( sch.Prilozhenie.GetPersonIndex( sch._Pokupatel ) <= (sch.Prilozhenie.DataUnavailable ? -1 : 0) )
					Pokupatel.Ntf.Add( NTF_SmthIsNotMatchPrilozhenie );

			CheckKontrolDataSchByDataOsn(Pokupatel, "2");
		}

		private void Pokupatel_V3EV_Changed(V3.KescoControl sender, V3.ChangedEventArgs e)
		{
			if (e.OldValue.Equals(e.NewValue)) return;
			sch._Pokupatel = e.NewValue;

			if (sch._Persons.Length > 0 && sch._Prodavets.Length == 0)
			{
				System.Collections.Specialized.StringCollection personDocs = Kesco.Lib.Web.ConvertExtention.Convert.Str2Collection(sch._Persons);
				if (personDocs.Count == 2)
				{
					ChangeWeakSwap(1, personDocs);
					Pokupatel_Changed();
					return;
				}
			} //проставляем второе лицо по документу


			if (sch._Prodavets.Equals(sch._Pokupatel) && sch._Pokupatel.Length > 0)
			{
				SwapFullInfo(1, e.OldValue);
				SetDocSigners();
				return;
			} // меняем местами лиц
			Pokupatel_Changed();

			if (sch._Dogovor.Length == 0) Dogovor.TryFindSingleValue();
		}

		private void Pokupatel_Changed()
		{
			Pokupatel_InfoClear();
			Pokupatel_InfoSet();
			ShowDetails_Required("2");
		}

		private void Pokupatel_InfoClear()
		{
			sch._PokupatelName = "";
			sch._PokupatelAddress = "";
			sch._PokupatelINN = "";
			sch._PokupatelKPP = "";

			if (sch._Platezhki.Length > 0) Platezhki_InfoClear(sch._Pokupatel);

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

		private void Pokupatel_InfoSet()
		{
			Pokupatel_InfoSet(true);
		}

		private void Pokupatel_InfoSet(bool clearSch)
		{
			if (postRequest)
			{
				V3CS_RefreshPlatezhkiData();
				//V3CS_RefreshNewLinkDoc();
			}

			Schet.RefreshRequired = true;

			if (sch._Pokupatel.Length == 0) return;
			if (clearSch) Schet_InfoFullClear();
			V2.Person p = sch.Pokupatel;

			if (p.Unavailable) return;
			V2.Person.Card crd = p.GetCard(sch._Date.Length == 0 ? DateTime.Today : sch.Date);
			if (crd == null) return;


			if (sch._PokupatelINN.Length == 0 || _fpokname.Equals("1")) sch._PokupatelINN = p._Inn;
			if (crd != null)
			{
				sch._PokupatelName = crd.NameRus.Length > 0 ? crd.NameRus : crd.NameLat;

				if (_fpokname.Equals("1"))
				{
					string _fn = ((V2.Person.CardJ) crd)._FullName;
					if (_fn.Length > 0) sch._PokupatelName = _fn;
				}

				//if (sch._PokupatelName.Length==0)		sch._PokupatelName=crd.NameRus.Length==0?crd.NameLat:crd.NameRus;
				if (sch._PokupatelAddress.Length == 0 || _fpokname.Equals("1")) sch._PokupatelAddress = crd._Address.Length == 0 ? crd._AddressLat : crd._Address;
				if (sch._PokupatelKPP.Length == 0 || _fpokname.Equals("1")) sch._PokupatelKPP = crd._Kpp;
			}
		}


		private void fFullName_V3EV_Changed(V3.KescoControl sender, V3.ChangedEventArgs e)
		{
			_fpokname = fFullName.Value;

			//Pokupatel_InfoClear();
			Pokupatel_InfoSet(false);
		}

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

			if (sch.Dogovor.Type.ChildOf(Kesco.Lib.Web.DocTypes.DocType._Dogovor))
			{
				if (!sch.Dogovor.IsValidAt(Kesco.Lib.Web.ConvertExtention.Convert.Str2DateTime(sch._Date, DateTime.Today)))
					Dogovor.Ntf.Add( _Msg_СрокДоговора );
//
//				if( !d.SignedByRole( V2.Corporate.Role._АдминистраторДоговоров ) )
//					Dogovor.Ntf.Add( NTF_DogovorIsNotSignedByAdministrator );
			}

			//if (sch._Currency.Length>0&&!d._Valyuta.Equals(sch._Currency))
			//	Dogovor.Ntf.Add(_Msg_ДоговорВалюта);
		}

		private void Dogovor_V3EV_BeforeSearch(object sender, EventArgs e)
		{
			Dogovor.DataSource.Person.Clear();
			if (sch._Prodavets.Length > 0) Dogovor.DataSource.Person.Add(int.Parse(sch._Prodavets));
			if (sch._Pokupatel.Length > 0) Dogovor.DataSource.Person.Add(int.Parse(sch._Pokupatel));

			Dogovor.DataSource.Person.Fixed = Dogovor.DataSource.Person.Enabled = (Dogovor.DataSource.Person.Count > 0);

			Dogovor.DataSource.LinkedDoc.Clear();
			if (sch._Prilozhenie.Length > 0) Dogovor.DataSource.LinkedDoc.Add(Prilozhenie.ValueInt);
			Dogovor.DataSource.LinkedDoc.Fixed = Dogovor.DataSource.LinkedDoc.Enabled = (Dogovor.DataSource.LinkedDoc.Count > 0);
		}


		private void Dogovor_V3EV_Changed(V3.KescoControl sender, V3.ChangedEventArgs e)
		{
			if (e.OldValue.Equals(e.NewValue)) return;

			sch._Dogovor = e.NewValue;
			Dogovor_InfoClear();
			Dogovor_InfoSet();
		}

		private void Dogovor_InfoClear()
		{
			sch._DogovorText = "";
			sch._Kurs = "";
		}

		private void Dogovor_InfoSet()
		{
			Prodavets.RefreshRequired = true;
			Pokupatel.RefreshRequired = true;
			Schet.RefreshRequired = true;


			V3CS_RefreshKurs();
			V3CS_RefreshDogovorKurator();

			if (sch._Dogovor.Length > 0)
			{
				Schet_InfoFullClear();

				V2.Docs.Dogovora.Dogovor d = sch.Dogovor;
				if (d.Unavailable) return;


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
						return;
					}
				}

				if (!d.DataUnavailable)
				{
					//устанавливаем параметры, если они не установлены
					if (sch._Prodavets.Length == 0)
					{
						sch._Prodavets = (sch._Pokupatel.Equals(d._Person1)) ? d._Person2 : d._Person1;
						Prodavets_InfoSet();
						ShowDetails_Required("1");
					}
					if (sch._Pokupatel.Length == 0)
					{
						sch._Pokupatel = (sch._Prodavets.Equals(d._Person2)) ? d._Person1 : d._Person2;
						Pokupatel_InfoSet();
						ShowDetails_Required("2");
					}
				}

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
			if (!d.Type.HasForm) return;
			if (d.DataUnavailable)
			{
				Prilozhenie.Ntf.Add(_Msg_ДокументНетЭФ);
				return;
			}
			if (!d.Signed) Prilozhenie.Ntf.Add( NTF_DocIsNotSigned );

			if (sch._Currency.Length > 0 && !d._Valyuta.Equals(sch._Currency))
				Prilozhenie.Ntf.Add(_Msg_ПриложениеВалюта);
		}

		private void Prilozhenie_V3EV_BeforeSearch(object sender, EventArgs e)
		{
			Prilozhenie.DataSource.Person.Clear();
			if (sch._Prodavets.Length > 0) Prilozhenie.DataSource.Person.Add(int.Parse(sch._Prodavets));
			if (sch._Pokupatel.Length > 0) Prilozhenie.DataSource.Person.Add(int.Parse(sch._Pokupatel));
			Prilozhenie.DataSource.Person.Fixed = Prilozhenie.DataSource.Person.Enabled = (Prilozhenie.DataSource.Person.Count > 0);

			Prilozhenie.DataSource.LinkedDoc.Clear();
			if (sch._Dogovor.Length > 0) Prilozhenie.DataSource.LinkedDoc.Add(Dogovor.ValueInt);
			Prilozhenie.DataSource.LinkedDoc.Fixed = Prilozhenie.DataSource.LinkedDoc.Enabled = (Prilozhenie.DataSource.LinkedDoc.Count > 0);
		}

		private void Prilozhenie_V3EV_Changed(V3.KescoControl sender, V3.ChangedEventArgs e)
		{
			if (e.OldValue.Equals(e.NewValue)) return;
			sch._Prilozhenie = e.NewValue;
			Prilozhenie_InfoSet();
		}

		private void Prilozhenie_InfoSet()
		{
			Dogovor.RefreshRequired = true;
			Prodavets.RefreshRequired = true;
			Pokupatel.RefreshRequired = true;
			Schet.RefreshRequired = true;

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
						ShowDetails_Required("1");
					}
					if (sch._Pokupatel.Length == 0)
					{
						sch._Pokupatel = p._Person2;
						Pokupatel_InfoSet();
						ShowDetails_Required("2");
					}
				}
				if (sch._Dogovor.Length == 0) Dogovor.TryFindSingleValue();
			}
		}


		private void BillOfLading_PreRender(object sender, EventArgs e)
		{
			ValidateBaseDocDate(BillOfLading, sch.BillOfLading);
		}

		private void BillOfLading_V3EV_BeforeSearch( object sender, EventArgs e )
		{
			BillOfLading.DataSource.Person.Clear();
			if(sch._Prodavets.Length>0) BillOfLading.DataSource.Person.Add(int.Parse(sch._Prodavets));
			if(sch._Pokupatel.Length>0) BillOfLading.DataSource.Person.Add(int.Parse(sch._Pokupatel));
			BillOfLading.DataSource.Person.Enabled=(BillOfLading.DataSource.Person.Count>0);
		}

		#endregion

		#region ГО

		private void GOPerson_PreRender(object sender, EventArgs e)
		{
			if (sch._GOPerson.Length == 0)
			{
				GOPerson.ValueText = "";
				return;
			}

			V2.Person p = sch.GOPerson;
			if (p.Unavailable)
			{
				GOPerson.ValueText = "#" + p._ID;
				GOPerson.Ntf.Add(_Msg_ЛицоНеДоступно);
				return;
			}

			if (!p.Checked) GOPerson.Ntf.Add(_Msg_ЛицоНеПроверено);

			SetPersonValidAtNtf(GOPerson, sch._GOPerson, sch._Date);

			V2.Person.Card crd = p.GetCard(sch._Date);
			if (crd != null)
			{
				if ((sch._GOPersonData.Length == 0) || (crd.NameLat.Length == 0 && crd.NameRus.Length == 0))
					GOPerson.Ntf.Add(_Msg_ЛицоНазвание);
			}

			CheckKontrolDataSchByDataOsn(GOPerson, "3");
		}

		private void GOPerson_V3EV_Changed(V3.KescoControl sender, V3.ChangedEventArgs e)
		{
			if (e.OldValue.Equals(e.NewValue)) return;
			sch._GOPerson = e.NewValue;

			if (sch._GOPerson.Equals(sch._GPPerson) && sch._GOPerson.Length > 0)
			{
				SwapFullInfo_GOGP(0, e.OldValue);
				return;
			} // меняем местами лиц

			GOPerson_InfoClear();
			GOPerson_InfoSet();
			ShowDetails_Required("3");
		}

		private void GOPerson_InfoClear()
		{
			sch._GOPersonData = "";
		}

		private void GOPerson_InfoSet()
		{
			if (sch._GOPerson.Length == 0) return;
			V2.Person p = sch.GOPerson;
			if (p.Unavailable) return;
			if (sch._GOPersonData.Length == 0) sch._GOPersonData = SetPerson_DataInfo(p, "", "3");
		}

		#endregion

		#region ГП

		private void GPPerson_PreRender(object sender, EventArgs e)
		{
			if (sch._GPPerson.Length == 0)
			{
				GPPerson.ValueText = "";
				return;
			}

			V2.Person p = sch.GPPerson;
			if (p.Unavailable)
			{
				GPPerson.ValueText = "#" + p._ID;
				GPPerson.Ntf.Add(_Msg_ЛицоНеДоступно);
				return;
			}

			if (!p.Checked) GPPerson.Ntf.Add(_Msg_ЛицоНеПроверено);

			SetPersonValidAtNtf(GPPerson, sch._GPPerson, sch._Date);

			V2.Person.Card crd = p.GetCard(sch._Date);
			if (crd != null)
			{
				if ((sch._GPPersonData.Length == 0) || (crd.NameLat.Length == 0 && crd.NameRus.Length == 0))
					GPPerson.Ntf.Add(_Msg_ЛицоНазвание);
			}
			CheckKontrolDataSchByDataOsn(GPPerson, "4");
		}

		private void GPPerson_V3EV_Changed(V3.KescoControl sender, V3.ChangedEventArgs e)
		{
			if (e.OldValue.Equals(e.NewValue)) return;
			sch._GPPerson = e.NewValue;

			if (sch._GOPerson.Equals(sch._GPPerson) && sch._GPPerson.Length > 0)
			{
				SwapFullInfo_GOGP(1, e.OldValue);
				return;
			} // меняем местами лиц

			GPPerson_InfoClear();
			GPPerson_InfoSet();
			ShowDetails_Required("4");
		}

		private void GPPerson_InfoClear()
		{
			sch._GPPersonData = "";
		}

		private void GPPerson_InfoSet()
		{
			if (sch._GPPerson.Length == 0) return;
			V2.Person p = sch.GPPerson;
			if (p.Unavailable) return;
			if (sch._GPPersonData.Length == 0) sch._GPPersonData = SetPerson_DataInfo(p, "", "4");
		}

		#endregion

		#region Платежки

		private void Platezhki_V3EV_BeforeSearch(object sender, EventArgs e)
		{
			Platezhki.DataSource.Person.Clear();
			if (Prodavets.Value.Length > 0) Platezhki.DataSource.Person.Add(int.Parse(Prodavets.Value));
			if (Pokupatel.Value.Length > 0) Platezhki.DataSource.Person.Add(int.Parse(Pokupatel.Value));
			Platezhki.DataSource.Person.Enabled = (Platezhki.DataSource.Person.Count > 0);

		}

		private void Platezhki_V3EV_Changed(V3.KescoControl sender, V3.ChangedEventArgs e)
		{
			if (Platezhki.Value.Length == 0) return;

			Platezhki_Changed(Platezhki.Value);

			Platezhki.Value = "";
			Platezhki.ValueText = "";
			V3CS_RefreshPlatezhkiData();


		}


		private void Platezhki_Changed(string _id)
		{
			Platezhki_Changed(_id, false);
		}

		private void Platezhki_Changed(string _id, bool onlyID)
		{
			sch.AddBaseDoc(_id, sch.PlatezhkiField._ID);
			SetSchetByPlatezhki(_id, onlyID);

		}

		private void Platezhki_InfoClear(string p)
		{
			V2.Docs.Doc d;
			bool b = false;
			for (int i = 0; i < sch.Platezhki.Length; i++)
			{
				d = new V2.Docs.Doc(sch.Platezhki[i]._ID);
				if (d.GetPersonIndex(p) == -1)
				{
					b = true;
					break;
				}
			}
			if (b) sch._Platezhki = "";
		}

		private void Platezhki_InfoFullClear()
		{
			sch._Platezhki = "";
			V3CS_RefreshPlatezhkiData();
		}

		#endregion

		#region Предоплата

		private void Schet_PreRender(object sender, EventArgs e)
		{ 
		}

		private void Schet_V3EV_BeforeSearch(object sender, EventArgs e)
		{
			Schet.DataSource.Person.Clear();
			if (Prodavets.Value.Length > 0) Schet.DataSource.Person.Add(int.Parse(Prodavets.Value));
			if (Pokupatel.Value.Length > 0) Schet.DataSource.Person.Add(int.Parse(Pokupatel.Value));
			Schet.DataSource.Person.Enabled = Schet.DataSource.Person.Fixed = (Schet.DataSource.Person.Count > 0);

			if (sch._Dogovor.Length > 0)
			{
				V2.Docs.Doc d = new Doc(sch._Dogovor);
				if (!d.Unavailable && d.Type.ChildOf(Kesco.Lib.Web.DocTypes.DocType._Dogovor))
				{
					Schet.DataSource.LinkedDoc.Clear();
					if (sch._Prilozhenie.Length > 0) Schet.DataSource.LinkedDoc.Add(Prilozhenie.ValueInt);
					if (sch._Dogovor.Length > 0) Schet.DataSource.LinkedDoc.Add(Dogovor.ValueInt);
					Schet.DataSource.LinkedDoc.Fixed = Schet.DataSource.LinkedDoc.Enabled = (Schet.DataSource.LinkedDoc.Count > 0);
				}
			}
		}

		private void Schet_V3EV_Changed(V3.KescoControl sender, V3.ChangedEventArgs e)
		{
			if (Schet.Value.Length == 0) return;
			Schet_InfoSet(Schet.Value);
		}


		private void Schet_InfoSet(string _id)
		{
			Schet_InfoSet(_id, "");
		}


		private void Schet_InfoSet(string _id, string _plId)
		{
			sch.AddBaseDoc(_id, sch.SchetField._ID);
			if (_plId.Length == 0) SetPlatezhkiBySchet(_id, true);
			Schet_InfoFullSet(_id);
			Schet.Value = "";
			Schet.ValueText = "";

			V3CS_RefreshSchetData();
		}


		private void Schet_InfoFullClear()
		{
			sch._Schets = "";

			V3CS_RefreshSchetData();
			Platezhki_InfoFullClear();
		}


		private void Schet_InfoFullSet(string _id)
		{
			Prodavets.RefreshRequired = true;
			Pokupatel.RefreshRequired = true;

			if (_id.Length == 0) return;
			System.Collections.Specialized.StringCollection col = new System.Collections.Specialized.StringCollection();
			col = Kesco.Lib.Web.ConvertExtention.Convert.Str2Collection(sch._Schets);
			if (col.Count != 1) return;

			V2.Docs.SCH.Predoplata s = new V2.Docs.SCH.Predoplata(_id);
			if (s.Unavailable) return;

			if (!s.DataUnavailable)
			{
				//устанавливаем параметры, если они не установлены
				bool f = false;
				if (sch._Prodavets.Length == 0)
				{
					f = (sch._Pokupatel.Equals(s._Prodavets));
					sch._Prodavets = (f) ? s._Pokupatel : s._Prodavets;
					sch._ProdavetsName = (f) ? s._PokupatelName : s._ProdavetsName;
					sch._ProdavetsINN = (f) ? s._PokupatelINN : s._ProdavetsINN;
					sch._ProdavetsKPP = (f) ? s._PokupatelKPP : s._ProdavetsKPP;
					sch._ProdavetsAddress = (f) ? s._PokupatelAddress : s._ProdavetsAddress;


					if (!f)
					{
						sch._RukovoditelText = s._RukovoditelText;
						sch._BuhgalterText = s._BuhgalterText;
					}
					ShowDetails_Required("1");
				}
				if (sch._Pokupatel.Length == 0)
				{
					f = (sch._Prodavets.Equals(s._Pokupatel));

					sch._Pokupatel = (f) ? s._Prodavets : s._Pokupatel;
					sch._PokupatelName = (f) ? s._ProdavetsName : s._PokupatelName;
					sch._PokupatelINN = (f) ? s._ProdavetsINN : s._PokupatelINN;
					sch._PokupatelKPP = (f) ? s._ProdavetsKPP : s._PokupatelKPP;
					sch._PokupatelAddress = (f) ? s._ProdavetsAddress : s._PokupatelAddress;


					ShowDetails_Required("2");
				}
				if (sch._DogovorText.Length == 0) sch._DogovorText = s._DogovorText;
				if (sch._Dogovor.Length == 0) sch._Dogovor = s._Dogovor;
				if (sch._Prilozhenie.Length == 0) sch._Prilozhenie = s._Prilozhenie;
				if (sch._Currency.Length == 0) sch._Currency = s._Currency;
			}

		}

		#endregion

		#region ДокументОснование

		private void DocumentOsnovanie_V3EV_BeforeSearch(object sender, EventArgs e)
		{
			DocumentOsnovanie.DataSource.Person.Clear();
			if (sch._Prodavets.Length > 0) DocumentOsnovanie.DataSource.Person.Add(int.Parse(sch._Prodavets));
			if (sch._Pokupatel.Length > 0) DocumentOsnovanie.DataSource.Person.Add(int.Parse(sch._Pokupatel));

			DocumentOsnovanie.DataSource.Person.Fixed = DocumentOsnovanie.DataSource.Person.Enabled = (DocumentOsnovanie.DataSource.Person.Count > 0);

			DocumentOsnovanie.DataSource.LinkedDoc.Clear();
			if (sch._Dogovor.Length > 0) DocumentOsnovanie.DataSource.LinkedDoc.Add(int.Parse(sch._Dogovor));
			DocumentOsnovanie.DataSource.LinkedDoc.Fixed = DocumentOsnovanie.DataSource.LinkedDoc.Enabled = (DocumentOsnovanie.DataSource.LinkedDoc.Count > 0);
		}

		private void DocumentOsnovanie_PreRender(object sender, EventArgs e)
		{
			if (sch._Osnovanie.Length == 0)
			{
				DocumentOsnovanie.ValueText = "";
				return;
			}

			ValidateBaseDocDate(DocumentOsnovanie, sch.Osnovanie);

			V2.Docs.Doc d = V2.Docs.Doc.CreateConcrete( sch._Osnovanie );
			if (d.Unavailable)
			{
				DocumentOsnovanie.ValueText = "#" + d._ID;
				DocumentOsnovanie.Ntf.Add(_Msg_ДокументНеДоступен);
				return;
			}
			if (sch._Date.Length > 0 && d._Date.Length > 0)
				if (d.Date > sch.Date) DocumentOsnovanie.Ntf.Add(_Msg_ОснованиеДата);


			if (d.DataUnavailable)
			{
				DocumentOsnovanie.Ntf.Add(_Msg_ДокументНетЭФ);
				return;
			}
			if (!d.Signed) DocumentOsnovanie.Ntf.Add( NTF_DocIsNotSigned );

			// проверка основания на то, что оно откорректировано
			switch( d._Type )
			{
				case Kesco.Lib.Web.DocTypes.DocType._ActUSL:
					if( ( d as V2.Docs.AKTS.AktUsl ).IsCorrected )
						DocumentOsnovanie.Ntf.Add( MSG_HasCorrecting );
					break;
				case Kesco.Lib.Web.DocTypes.DocType._TTN:
					if( ( d as V2.Docs.SCH.Nakladnaya ).IsCorrected )
						DocumentOsnovanie.Ntf.Add( MSG_HasCorrecting );
					break;
			}
		}

		private void DocumentOsnovanie_V3EV_Changed(V3.KescoControl sender, V3.ChangedEventArgs e)
		{
			System.Text.StringBuilder sb = new System.Text.StringBuilder();
			sb.Append("ВНИМАНИЕ!!!\n");
			if (e.NewValue.Length > 0)
			{
				sb.Append(string.Format("В качестве документа основания счета-фактуры Вы указали\n\t\t документ '{0}'!\n", DocumentOsnovanie.ValueText));
				sb.Append("В результате этой операции ВСЕ данные текущего документа\n будут приведены в соответствие с документом основанием.\n");
				sb.Append("Важно:\n");
				sb.Append("\tПозиции счета-фактуры и документа основания - ОБЩИЕ!\n");
				if( e.OldValue.Length > 0 )
					sb.Append("\n\tCвязь со старым документом основанием будет удалена!\n");
				sb.Append("\nВы уверены, что хотите выполнить данную операцию?!\n");
			}
			else
			{
				sb.Append("\nВы уверены, что хотите удалить документ основание?!\n");
			}
			JS.Write( "if (confirm({1})) doSrvCmd('DocumentOsnovanie_InfoSet',{0}); else doSrvCmd('DocumentOsnovanie_InfoClear',{0});", AddJSArg( e.OldValue ), AddJSArg( sb.ToString() ) );
		}


		/// <summary>
		/// Возврат старого значения документа основания
		/// </summary>
		/// <param name="oldValue">Id старого документа (или "")</param>
		private void DocumentOsnovanie_InfoClear( string oldValue )
		{
			sch._Osnovanie = oldValue;
			V3CS_RefreshContactButton();
			V3CS_RefreshSales();

			sch._Supplier = "";
			Supplier.RefreshRequired = true;
			Supplier_InfoClear();
			V3CS_RefreshDetailsSupplier(false);
		}


		/// <summary>
		/// Действия, выполняемые после изменения значения документа основания
		/// </summary>
		/// <param name="oldValue">Id старого документа (или "")</param>
		private void DocumentOsnovanie_InfoSet( string oldValue )
		{
			// В случае смены одного основания на другое выполняется проверка того, что новое будет удовлетворять условиям, предъявляемым к основанию
			if( sch._Osnovanie.Length > 0 )
			{
				if( !DocumentOsnovanie_FacilityChange( sch._Osnovanie ) )
				{
					DocumentOsnovanie_InfoClear( oldValue );
					return;
				}
			}

			SetSchDataBy_DocumentOsnovanie( sch._Osnovanie );
			V3CS_RefreshSales();
			SetNumberByOsnovanie();
		}


		/// <summary>
		/// Проверка основания (документа реализации) на доступность, наличие ЭФ, отсутствие в основаниях других счетов-фактур
		/// </summary>
		/// <param name="osnId">Id документа основания</param>
		/// <returns>соответствует док-т реализации условиям или нет</returns>
		private bool DocumentOsnovanie_FacilityChange( string osnId )
		{
			V2.Docs.Doc d = new V2.Docs.Doc( osnId );
			if( d.Unavailable )
			{
				V3CS_Alert( "Документ основание не доступен!" );
				return false;
			}

			if( d.DataUnavailable )
			{
				V3CS_Alert( "Документ основание не имеет электронной формы!" );
				return false;
			}

			System.Collections.Specialized.StringCollection col = Kesco.Lib.Web.ConvertExtention.Convert.Str2Collection( d._SequelDocsAll );

			for( int i = 0; i < col.Count; i++ )
			{
				V2.Docs.Doc sequelDoc = new V2.Docs.Doc( col[i] );
				if( sequelDoc._Type.Equals( Kesco.Lib.Web.DocTypes.DocType._SchetFaktura ) && !sequelDoc._ID.Equals( sch._ID ) )
				{
					V3CS_Alert( "Уже существует документ\n\t" + sequelDoc.FullName + ",\nоснованием которого является\n\t" + d.FullName );
					return false;
				}
			}

			return true;
		}


		/// <summary>
		/// Проставление номера счету-фактуре по следующему алгоритму:
		/// Если из документа-реализации, на основе которого создается счет-фактура, вытекает инвойс, то:
		///		1. № счета-фактуры = № инвойса.
		///		2. Дата документа и номер - ReadOnly.
		/// Иначе:
		///		1. № счета-фактуры = sp_СозданиеНомераДокумента
		///		2. Дата документа, номер и контрагент - нередактируемые для документов с созданной ЭФ.
		/// Аналогично у инвойсов!
		/// </summary>
		private void SetNumberByOsnovanie()
		{
			if( sch._Osnovanie.Length > 0 )
			{
				DataTable dtInvoice = new DataTable( "Invoice" );
				sch.Osnovanie.LoadSequelDocs( Kesco.Lib.Web.DocTypes.DocType._Invoice, "1145", dtInvoice );

				if( dtInvoice.Rows.Count == 1 )
				{
					V2.Docs.SCH.Invoice.InvoiceDocument inv = new V2.Docs.SCH.Invoice.InvoiceDocument( dtInvoice.Rows[0][0].ToString() );
					if( !inv.Unavailable )
					{
						sch._Number = inv._Number;
						numberReadOnly = true;
						V3CS_RefreshNumber();
						sch._Date = inv._Date;
						DocDate.ReadOnly = true;
						DocDate.RefreshRequired = true;
					}
				}
			}
		}


		#endregion

		private void Primechanie_V3EV_Changed(V3.KescoControl sender, V3.ChangedEventArgs e)
		{

		}

		#endregion

		#region Swap

		private void ChangeWeakSwap(int inx, System.Collections.Specialized.StringCollection personDocs)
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

		private void SwapFullInfo(int inx, string _oldValue)
		{
			string _Person = "";
			string _PersonName = "";
			string _PersonAddress = "";
			string _PersonINN = "";
			string _PersonKPP = "";


			_Person = _oldValue;
			if (inx == 0)
			{
				_PersonAddress = sch._ProdavetsAddress;
				_PersonName = sch._ProdavetsName;
				_PersonINN = sch._ProdavetsINN;
				_PersonKPP = sch._ProdavetsKPP;

				sch._ProdavetsAddress = sch._PokupatelAddress;
				sch._ProdavetsName = sch._PokupatelName;
				sch._ProdavetsINN = sch._PokupatelINN;
				sch._ProdavetsKPP = sch._PokupatelKPP;


				sch._Pokupatel = _Person;
				sch._PokupatelAddress = _PersonAddress;
				sch._PokupatelName = _PersonName;
				sch._PokupatelINN = _PersonINN;
				sch._PokupatelKPP = _PersonKPP;

			}
			else
			{
				_PersonAddress = sch._PokupatelAddress;
				_PersonName = sch._PokupatelName;
				_PersonINN = sch._PokupatelINN;
				_PersonKPP = sch._PokupatelKPP;


				sch._PokupatelAddress = sch._ProdavetsAddress;
				sch._PokupatelName = sch._ProdavetsName;
				sch._PokupatelINN = sch._ProdavetsINN;
				sch._PokupatelKPP = sch._ProdavetsKPP;

				sch._Prodavets = _Person;
				sch._ProdavetsAddress = _PersonAddress;
				sch._ProdavetsName = _PersonName;
				sch._ProdavetsINN = _PersonINN;
				sch._ProdavetsKPP = _PersonKPP;

			}
			Buhgalter.Value = "";
			Rukovoditel.Value = "";
			sch._BuhgalterText = "";
			sch._RukovoditelText = "";

			ShowDetails_Required("1");
			ShowDetails_Required("2");

		}

		private void SwapFullInfo_GOGP(int inx, string _oldValue)
		{
			string _Person = _oldValue;
			string _PersonData;


			if (inx == 0)
			{
				_PersonData = sch._GOPersonData;
				sch._GOPersonData = sch._GPPersonData;

				sch._GPPerson = _Person;
				sch._GPPersonData = _PersonData;

			}
			else
			{
				_PersonData = sch._GPPersonData;
				sch._GPPersonData = sch._GOPersonData;

				sch._GOPerson = _Person;
				sch._GOPersonData = _PersonData;
			}


			ShowDetails_Required("3");
			ShowDetails_Required("4");

		}

		#endregion

		#region SetDataInfo

		private string SetPerson_DataInfo(V2.Person p, string _tr, string _inx)
		{
			return SetPerson_DataInfo(p, _tr, _inx, "");
		}

		private string SetPerson_DataInfo(V2.Person p, string _tr, string _inx, string nk)
		{
			if (_tr.Length > 0)
			{
				V2.TRWesel tr = new V2.TRWesel(_tr);
				if (!tr.Unavailable)
				{
					switch (tr._Type)
					{
						case "1":
							_tr = "ст. " + tr._Name + "(" + tr._ID.PadLeft(6, '0') + ")";
							break;
						default:
							_tr = "";
							break;
					}
				}
				else
					_tr = "";

			}
			if (p == null) return _tr;
			V2.Person.Card crd = p.GetCard(sch._Date.Length == 0 ? DateTime.Today : sch.Date);
			if (crd == null) return _tr;

			string _nm = (crd.NameRus.Length > 0 ? crd.NameRus : crd.NameLat) + (_tr.Length > 0 ? " " + _tr : "");
			string _ads = "";

			if (int.Parse(_inx) < 3)
				_ads = ((nk.Length > 0) ? nk : ((crd._Address.Length == 0) ? crd._AddressLat : crd._Address));
			else
			{
				if (nk.Length > 0) _ads = nk;
				else
				{
					V3.Dso4Select.Contact dsoCon = new V3.Dso4Select.Contact();
					dsoCon.Person.Set(p.ID, FOptItemFlags.Equals);
					dsoCon.Person.Enabled = dsoCon.Person.Fixed = true;
					dsoCon.Type.Set(1, FOptItemFlags.Equals);
					dsoCon.Type.Enabled = dsoCon.Type.Fixed = true;
					DataTable dt = dsoCon.GetData();
					if (dt.Rows.Count == 1)
						_ads = dt.Rows[0]["Контакт"].ToString();
				}
			}

			return _nm + ((_nm.Length > 0 && _ads.Length > 0) ? ", " : "") + _ads;

		}

		#endregion

		#region ShowModalDialog

		private void GetContact(string inx, string _p, string dialogResult)
		{
			switch (inx)
			{
				case "1":
					_p = sch._Prodavets;
					break;
				case "2":
					_p = sch._Pokupatel;
					break;
				case "3":
					_p = sch._GOPerson;
					break;
				case "4":
					_p = sch._GPPerson;
					break;
				case "5":
					_p = sch._Supplier;
					break;
			}
			if (_p.Length == 0)
			{
				V3CS_Alert("Для выбора контакта необходимо указать лицо!");
				return;
			}
			if (dialogResult == null)
			{
				JS.Write("doSrvCmd('GetContact','{0}','{1}',Kesco.windowShowModalDialog('contact.aspx?personid={1}&inx={0}',null,{2}));",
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
					case "3":
						sch._GOPersonData = SetPerson_DataInfo(sch.GOPerson, "", "3", dialogResult);
						break;
					case "4":
						sch._GPPersonData = SetPerson_DataInfo(sch.GPPerson, "", "4", dialogResult);
						break;
					case "5":
						sch._SupplierAddress = dialogResult;
						Supplier.RefreshRequired = true;
						break;
				}
			}
		}

		#endregion

		#region Render

		private void V3CS_RefreshSales()
		{
			System.IO.StringWriter w = new System.IO.StringWriter();
			RenderSales(w);
			JS.Write("document.getElementById('Sales').innerHTML={0};", AddJSArg(w.ToString()));
		}


		protected void RenderSales(System.IO.TextWriter w)
		{
			if (sch._Osnovanie.Length == 0)
			{
				w.Write("<i>&nbsp;отсутствуют</i>");
				return;
			}

			V2.Docs.Doc d = sch.Osnovanie;
			if (d.Unavailable || d.DataUnavailable)
			{
				w.Write("<i>&nbsp;не доступны</i>");
				return;
			}

			switch (d._Type)
			{
				case Kesco.Lib.Web.DocTypes.DocType._TTN:
					RenderTTNPositions(w, d._ID);
					break;
				case Kesco.Lib.Web.DocTypes.DocType._ActUSL:
					RenderAktUslPositions(w, d._ID);
					break;
				case Kesco.Lib.Web.DocTypes.DocType._Claim:
					RenderClaimPositions(w, d._ID);
					break;
				default:
					w.Write("<i>не реализовано</i>");
					break;
			}
		}


		protected void RenderTTNPositions(System.IO.TextWriter w, string id)
		{
			V2.Docs.SCH.Nakladnaya nkl = new V2.Docs.SCH.Nakladnaya(id);

			DataTable tbl = V2.Docs.SCH.Nakladnaya.GetMrisSales(id);
			DataTable tblUsl = V2.Docs.AKTS.AktUsl.GetUslsGroup(id);

			w.Write(@"
			<table width=""100%"" cellpadding=""0"" cellspacing=""0"" class=""grid8"">
			<tr class=""gridHeader"">
				<td align=""center"" >Продукт/Услуга</td>
				<td align=""center"" >Кол-во</td>
				<td align=""center"" >Ед.</td>
				<td align=""center"" >Цена без НДС</td>
				<td align=""center"" >%</td>
				<td align=""center"" >Сумма без НДС</td>
				<td align=""center"" >НДС</td>
				<td align=""center"" >Всего</td>
			</tr>");

			System.Globalization.NumberFormatInfo nfiDouble = (System.Globalization.NumberFormatInfo) System.Globalization.NumberFormatInfo.CurrentInfo.Clone();
			nfiDouble.CurrencySymbol = "";
			nfiDouble.CurrencyDecimalDigits = 0;

			bool UE;
			CheckFieldDogovorUE(out UE);

			int minScale = nkl.CurrencyScale, maxScale = 4;

			#region MRIS

			RenderTableUsl(w, tbl, nkl._Currency.Length > 0 ? nkl.Currency : null);

			//Итого
			w.Write("<tr>");
			w.Write("<td colspan='5' align='right'><i>Итого по продуктам</i>:</td>");
			w.Write("<td align='right' nowrap>");
			RenderNumber(w, nkl.SummaOutNDSAll_Mris.ToString(), minScale, maxScale, " ");

			w.Write("</td>");
			w.Write("<td  align='right' nowrap>");
			RenderNumber(w, nkl.SummaNDSAll_Mris.ToString(), minScale, maxScale, " ");

			w.Write("</td>");
			w.Write("<td  align='right' nowrap>");
			RenderNumber(w, nkl.VsegoAll_Mris.ToString(), minScale, maxScale, " ");

			w.Write("</td>");
			w.Write("</tr>");

			#endregion

			#region USLS

			RenderTableUsl(w, tblUsl, nkl._Currency.Length > 0 ? nkl.Currency : null);

			//Итого

			w.Write("<tr>");
			w.Write("<td colspan='5' align='right'><i>Итого по оказанным услугам</i>:</td>");
			w.Write("<td  align='right' nowrap>");
			RenderNumber(w, nkl.SummaOutNDSAll_USL.ToString(), minScale, maxScale, " ");

			w.Write("</td>");
			w.Write("<td  align='right' nowrap>");
			RenderNumber(w, nkl.SummaNDSAll_USL.ToString(), minScale, maxScale, " ");

			w.Write("</td>");
			w.Write("<td  align='right' nowrap>");
			RenderNumber(w, nkl.VsegoAll_USL.ToString(), minScale, maxScale, " ");

			w.Write("</td>");
			w.Write("</tr>");

			#endregion

			#region Итого

			w.Write("<tr>");
			w.Write("<td colspan='5' align='right'>Всего по счету:</td>");
			w.Write("<td  align='right' nowrap>");
			RenderNumber(w, nkl.SummaOutNDSAll.ToString(), minScale, maxScale, " ");
			if (nkl._Currency.Length > 0)
			{
				RenderLinkResource(w, nkl._Currency);
				w.Write(System.Web.HttpUtility.HtmlEncode(nkl.Currency.CurrencySymbol));
				RenderLinkEnd(w);
			}
			else if (UE)
				w.Write("у.е.");

			w.Write("</td>");
			w.Write("<td align='right' nowrap>");
			RenderNumber(w, nkl.SummaNDSAll.ToString(), minScale, maxScale, " ");
			if (nkl._Currency.Length > 0)
			{
				RenderLinkResource(w, nkl._Currency);
				w.Write(System.Web.HttpUtility.HtmlEncode(nkl.Currency.CurrencySymbol));
				RenderLinkEnd(w);
			}
			else if (UE)
				w.Write("у.е.");

			w.Write("</td>");
			w.Write("<td align='right' nowrap>");
			w.Write( RenderVsegoMoney1( nkl.VsegoAll ) );

			if (nkl._Currency.Length > 0)
			{
				RenderLinkResource(w, nkl._Currency);
				w.Write(System.Web.HttpUtility.HtmlEncode(nkl.Currency.CurrencySymbol));
				RenderLinkEnd(w);
			}
			else if (UE)
				w.Write("у.е.");
			w.Write("</td>");
			w.Write("</tr>");

			#endregion

			w.Write("</table><br>");
		}


		protected void RenderAktUslPositions(System.IO.TextWriter w, string id)
		{
			V2.Docs.AKTS.AktUsl akt = new V2.Docs.AKTS.AktUsl(id);
			DataTable tbl = V2.Docs.AKTS.AktUsl.GetUslsGroup(id);

			w.Write(@"
			<table width=""100%"" cellpadding=""0"" cellspacing=""0"" class=""grid8"">
			<tr class=""gridHeader"">
				<td align=""center"" >Продукт/Услуга</td>
				<td align=""center"" >Кол-во</td>
				<td align=""center"" >Ед.</td>
				<td align=""center"" >Цена без НДС</td>
				<td align=""center"" >%</td>
				<td align=""center"" >Сумма без НДС</td>
				<td align=""center"" >НДС</td>
				<td align=""center"" >Всего</td>
			</tr>");

			System.Globalization.NumberFormatInfo nfiDouble = (System.Globalization.NumberFormatInfo) System.Globalization.NumberFormatInfo.CurrentInfo.Clone();
			nfiDouble.CurrencySymbol = "";
			nfiDouble.CurrencyDecimalDigits = 0;

			int minScale = akt.CurrencyScale, maxScale = 4;

			#region USLS

			bool UE;
			CheckFieldDogovorUE(out UE);

			RenderTableUsl(w, tbl, akt._Currency.Length > 0 ? akt.Currency : null);

			//Итого
			w.Write("<tr>");
			w.Write("<td colspan='5' align='right'><i>Итого по оказанным услугам</i>:</td>");
			w.Write("<td  align='right' nowrap>");
			RenderNumber(w, akt.SummaOutNDSAll.ToString(), minScale, maxScale, " ");

			w.Write("</td>");
			w.Write("<td  align='right' nowrap>");
			RenderNumber(w, akt.SummaNDSAll.ToString(), minScale, maxScale, " ");

			w.Write("</td>");
			w.Write("<td  align='right' nowrap>");
			RenderNumber(w, akt.VsegoAll.ToString(), minScale, maxScale, " ");

			w.Write("</td>");
			w.Write("</tr>");

			#endregion

			#region Итого

			w.Write("<tr>");
			w.Write("<td colspan='5' align='right'>Всего по счету:</td>");
			w.Write("<td align='right' nowrap>");
			RenderNumber(w, akt.SummaOutNDSAll.ToString(), minScale, maxScale, " ");

			if (akt._Currency.Length > 0 && !UE)
			{
				RenderLinkResource(w, akt._Currency);
				w.Write(System.Web.HttpUtility.HtmlEncode(akt.Currency.CurrencySymbol));
				RenderLinkEnd(w);
			}
			else if (UE)
				w.Write("у.е.");

			w.Write("</td>");
			w.Write("<td align='right' nowrap>");
			RenderNumber(w, akt.SummaNDSAll.ToString(), minScale, maxScale, " ");
			if (akt._Currency.Length > 0 && !UE)
			{
				RenderLinkResource(w, akt._Currency);
				w.Write(System.Web.HttpUtility.HtmlEncode(akt.Currency.CurrencySymbol));
				RenderLinkEnd(w);
			}
			else if (UE)
				w.Write("у.е.");

			w.Write("</td>");
			w.Write("<td align='right' nowrap>");
			w.Write( RenderVsegoMoney1( akt.VsegoAll ) );

			if (akt._Currency.Length > 0 && !UE)
			{
				RenderLinkResource(w, akt._Currency);
				w.Write(System.Web.HttpUtility.HtmlEncode(akt.Currency.CurrencySymbol));
				RenderLinkEnd(w);
			}
			else if (UE)
				w.Write("у.е.");

			w.Write("</td>");
			w.Write("</tr>");

			#endregion

			w.Write("</table><br>");
		}


		protected void RenderClaimPositions(System.IO.TextWriter w, string id)
		{
			V2.Docs.SCH.Claim clm = new V2.Docs.SCH.Claim(id);
			V2.Docs.SCH.Claim.Position[] positions = clm.Positions;

			w.Write(@"
			<table width=""100%"" cellpadding=""0"" cellspacing=""0"" class=""grid8"">
			<tr class=""gridHeader"">
				<td align=""center"" >Претензия</td>
				<td align=""center"" >Кол-во</td>
				<td align=""center"" >Ед.</td>
				<td align=""center"" >Цена</td>
				<td align=""center"" >Сумма</td>
			</tr>");

			System.Globalization.NumberFormatInfo nfiDouble = (System.Globalization.NumberFormatInfo) System.Globalization.NumberFormatInfo.CurrentInfo.Clone();
			nfiDouble.CurrencySymbol = "";
			nfiDouble.CurrencyDecimalDigits = 0;

			int minScale = clm.CurrencyScale, maxScale = 4;

			#region USLS

			bool UE;
			CheckFieldDogovorUE(out UE);
			foreach (V2.Docs.SCH.Claim.Position pos in positions)
			{
				if (pos._Resource.Length != 0)
					nfiDouble.CurrencyDecimalDigits = pos.Resource.GetScale4Unit(pos._Unit, 0);

				w.Write("<tr>");

				//Ресурс
				w.Write("<td>");
				if (pos._Resource.Length > 0)
				{
					RenderLinkResource(w, pos._Resource);
					w.Write(pos._ResourceText);
					RenderLinkEnd(w);
				}
				w.Write("</td>");

				//Количество и Ед.Измерения
				w.Write("<td align='right' nowrap>{0}</td><td align='center'>{1}</td>",
				        pos._Kolichestvo.Length == 0 ? "" : pos.Kolichestvo.ToString("C", nfiDouble),
				        pos._Unit.Length == 0 ? "&nbsp;" : pos.Unit._SymbolRus
					);

				//Цена без НДС
				w.Write("<td align='right' nowrap>");
				RenderNumber(w, pos._CostOutNDS, minScale, maxScale, " ");
				w.Write("</td>");

				//Сумма без НДС
				w.Write("<td align='right' nowrap>");
				RenderNumber(w, pos._SummaOutNDS, minScale, maxScale, " ");
				w.Write("</td>");

				w.Write("</tr>");
			}

			//Итого

			w.Write("<tr>");
			w.Write("<td colspan='4' align='right'><i>Итого по притензиям</i>:</td>");
			w.Write("<td align='right' nowrap>");
			w.Write( RenderVsegoMoney1( clm.SummaOutNDSAll ) );

			w.Write("</td>");
			w.Write("</tr>");

			#endregion

			w.Write("</table><br>");
		}


		protected void V3CS_RefreshPlatezhkiData()
		{
			System.IO.StringWriter w = new System.IO.StringWriter();
			RenderPlatezhkiData(w);
			JS.Write("document.getElementById('PlatezhkiData').innerHTML={0};", AddJSArg(w.ToString()));
		}


		protected void RenderPlatezhkiData(System.IO.TextWriter w)
		{
			RenderBaseDocsHTML(w, sch.PlatezhkiField);
		}


		protected void V3CS_RefreshSchetData()
		{
			System.IO.StringWriter w = new System.IO.StringWriter();
			RenderSchetData(w);
			JS.Write("document.getElementById('SchetData').innerHTML={0};", AddJSArg(w.ToString()));
		}


		protected void RenderSchetData(System.IO.TextWriter w)
		{
			RenderBaseDocsHTML(w, sch.SchetField);
		}


		private void V3CS_RefreshContactButton()
		{
			V3CS_RefreshContactButton1();
			V3CS_RefreshContactButton2();
			V3CS_RefreshContactButton3();
			V3CS_RefreshContactButton4();
			V3CS_RefreshContactButton5();
		}

		protected void V3CS_RefreshContactButton1()
		{
			System.IO.StringWriter w = new System.IO.StringWriter();
			RenderContactButton1(w);
			JS.Write("document.getElementById('Contact1').innerHTML={0};", AddJSArg(w.ToString()));
		}

		protected void V3CS_RefreshContactButton2()
		{
			System.IO.StringWriter w = new System.IO.StringWriter();
			RenderContactButton2(w);
			JS.Write("document.getElementById('Contact2').innerHTML={0};", AddJSArg(w.ToString()));
		}

		protected void V3CS_RefreshContactButton3()
		{
			System.IO.StringWriter w = new System.IO.StringWriter();
			RenderContactButton3(w);
			JS.Write("document.getElementById('Contact3').innerHTML={0};", AddJSArg(w.ToString()));
		}

		protected void V3CS_RefreshContactButton4()
		{
			System.IO.StringWriter w = new System.IO.StringWriter();
			RenderContactButton4(w);
			JS.Write("document.getElementById('Contact4').innerHTML={0};", AddJSArg(w.ToString()));
		}

		protected void V3CS_RefreshContactButton5()
		{
			System.IO.StringWriter w = new System.IO.StringWriter();
			RenderContactButton5(w);
			JS.Write("document.getElementById('Contact5').innerHTML={0};", AddJSArg(w.ToString()));
		}

		protected void RenderContactButton1(System.IO.TextWriter w)
		{
			if (!IsPrintVersion && DocEditable && (sch._Osnovanie.Length == 0 || sch._ProdavetsAddress.Length == 0))
				w.Write("<a href=\"#\" onclick=\"doSrvCmd('GetContact','1');\"><img border=\"0\" src=\"/styles/contact.gif\" alt=\"выбрать адрес отличный от юридического\"></a>");
		}

		protected void RenderContactButton2(System.IO.TextWriter w)
		{
			if (!IsPrintVersion && DocEditable && (sch._Osnovanie.Length == 0 || sch._PokupatelAddress.Length == 0))
				w.Write("<a href=\"#\" onclick=\"doSrvCmd('GetContact','2');\"><img border=\"0\" src=\"/styles/contact.gif\" alt=\"выбрать адрес отличный от юридического\"></a>");
		}

		protected void RenderContactButton3(System.IO.TextWriter w)
		{
			if (!IsPrintVersion && DocEditable && (sch._Osnovanie.Length == 0 || sch._GOPersonData.Length == 0))
				w.Write("<a href=\"#\" onclick=\"doSrvCmd('GetContact','3');\"><img border=\"0\" src=\"/styles/contact.gif\" alt=\"выбрать адрес отправки груза\"></a>");
		}

		protected void RenderContactButton4(System.IO.TextWriter w)
		{
			if (!IsPrintVersion && DocEditable && (sch._Osnovanie.Length == 0 || sch._GPPersonData.Length == 0))
				w.Write("<a href=\"#\" onclick=\"doSrvCmd('GetContact','4');\"><img border=\"0\" src=\"/styles/contact.gif\" alt=\"выбрать адрес отправки груза\"></a>");
		}

		protected void RenderContactButton5(System.IO.TextWriter w)
		{
			if (!IsPrintVersion && DocEditable && (sch._Osnovanie.Length == 0 || sch._SupplierAddress.Length == 0))
				w.Write("<a href=\"#\" onclick=\"doSrvCmd('GetContact','5');\"><img border=\"0\" src=\"/styles/contact.gif\" alt=\"выбрать адрес отличный от юридического\"></a>");
		}


		protected void RenderPaymentsCaption(System.IO.TextWriter w)
		{
			//if (!sch.New) w.Write("Документы оплат по счету-фактуре:");
		}

		private void V3CS_RefreshNewLinkDoc()
		{
			//System.IO.StringWriter w = new System.IO.StringWriter();
			//RenderNewLinkDoc(w);
			//JS.Write("document.getElementById('NewLinkDoc').innerHTML={0};",AddJSArg(w.ToString()));
		}

		protected void RenderNewLinkDoc(System.IO.TextWriter w)
		{
			//if (!sch.New&&!IsPrintVersion)
			//{
			//w.Write(GetSZLink());
			//	w.Write(GetPPLink());
			//}
		}

		

		protected void RenderPayments(System.IO.TextWriter w)
		{
			V2.Docs.DsoDoc dso = new V2.Docs.DsoDoc();

			//dso.Type.Set(2066,FOptItemFlags.Equals|FOptItemFlags.ChildOf|FOptItemFlags.SameAs);
			dso.Type.Add(2066, FOptItemFlags.Equals);
			dso.Type.Add(2259, FOptItemFlags.Equals);
			dso.Type.Enabled = true;

			dso.LinkedDoc.Set(sch.ID, FOptItemFlags.DirectChildOf);
			dso.LinkedDoc.Enabled = true;

			DataTable dt = dso.GetData();
			if (dt.Rows.Count == 0)
			{
				if (!sch.New) w.Write("<i><span width='40px'>&nbsp;</span>информация отсутствует</i>");
				return;
			}

			w.Write(@"
<table width=""100%"" cellpadding=""0"" cellspacing=""0"" border=1>");
			decimal s = 0;

			V2.Docs.Payments.PP d;
			foreach (DataRow dr in dt.Rows)
			{
				w.Write("<tr>");

				d = new V2.Docs.Payments.PP(dr[0].ToString());
				d.Populate(dr, V2.Docs.Payments.PP.DefaultMapping);
				d.Populate(dr, V2.Docs.Payments.PP.DataMapping);

				w.Write("<td>");
				RenderLinkDoc(w, d._ID);
				w.Write(d.FullName);
				RenderLinkEnd(w);
				w.Write("[");
				w.Write(d._Naznachenie);
				w.Write("]");

				w.Write("</td>");

				w.Write("<td align='right' noWrap>");
				RenderNumber(w, d._Summa, 2);
				w.Write("</td>");
				w.Write("</tr>");
				s += d.Summa;
			}
			w.Write("<tr>");
			w.Write("<td align='right'><i>Оплачено по счету</i>:</td>");
			w.Write("<td align='right' noWrap>");
			RenderNumber(w, s.ToString(), 2);
			w.Write("</td>");
			w.Write("</tr>");
			w.Write("</table>");
		}


		protected void RenderFormula(System.IO.TextWriter w)
		{
			w.Write(sch._FormulaDescr + "<br><br>");
		}


		private void V3CS_RefreshKurs()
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
			if (sch._Currency.Length > 0 && !sch.Currency.Unavailable) w.Write(sch.Currency.CurrencySymbol);

			if (sch._Date.Length > 0)
				w.Write(" (на " + sch.Date.ToString("dd.MM.yy") + ")");

		}


		private void V3CS_RefreshDogovorKurator()
		{
			System.IO.StringWriter w = new System.IO.StringWriter();
			RenderDogovorKurator(w);
			JS.Write("document.getElementById('divKurator').innerHTML={0};", AddJSArg(w.ToString()));
		}

		protected void RenderDogovorKurator(System.IO.TextWriter w)
		{
			if (sch._Dogovor.Length == 0 || sch.Dogovor.Unavailable || sch.Dogovor.DataUnavailable) return;
			if (sch.Dogovor._Kurator.Length == 0) return;
			if (sch.Dogovor.Kurator.Unavailable) return;
			w.Write("<nobr>Куратор:");
			RenderEmployee(w, sch.Dogovor.Kurator);
			w.Write("</nobr>");
		}


		private void V3CS_RefreshFacturaPril()
		{
			System.IO.StringWriter w = new System.IO.StringWriter();
			RenderFacturaPril(w);
			JS.Write("document.getElementById('FacturaPril').innerHTML={0};", AddJSArg(w.ToString()));
		}
		protected void RenderFacturaPril(System.IO.TextWriter w)
		{
			if(ShowFacturaPril)
			{
				DataTable tblSch = sch.GetFacturaPril();
				if(tblSch.Rows.Count==0)
				{
					w.Write("&nbsp;В документе основании нет информации об отправках");
					return;
				}

				Table tbl = new Table();
				TableRow row;

				tbl.CssClass = "grid8";
				tbl.CellPadding = 0;
				tbl.CellSpacing = 0;

				row = this.AddNewRow(
					new HTML_TCell("Дата открузки",false),
					new HTML_TCell("Накладная",false),
					new HTML_TCell("Вагон",false),
					new HTML_TCell("Количество",false),
					new HTML_TCell("Ед. изм",false));
				row.CssClass = "gridHeader";
				tbl.Rows.Add(row);

				int ei = 0;
				string eiText = "";
				double sum = 0;

				DataRow []rowsSch = tblSch.Select("","КодЕдиницыИзмерения");
				if(rowsSch.Length>0)
				{
					ei = System.Convert.IsDBNull(rowsSch[0]["КодЕдиницыИзмерения"]) ? 0 : (int)rowsSch[0]["КодЕдиницыИзмерения"];
					eiText = System.Convert.IsDBNull(rowsSch[0]["Единица"]) ? "" : rowsSch[0]["Единица"].ToString();
				}

				foreach(DataRow rowSch in rowsSch)
				{
					TableCell cell;

					int eiNew = System.Convert.IsDBNull(rowSch["КодЕдиницыИзмерения"]) ? 0 : (int)rowSch["КодЕдиницыИзмерения"];
					if(ei!=eiNew)
					{
						TableRow rowItogo = new TableRow();

						cell = new TableCell();
						cell.ColumnSpan = 3;
						cell.HorizontalAlign = HorizontalAlign.Right;
						cell.Font.Bold = true;
						cell.Text = "Итого:&nbsp;";
						rowItogo.Cells.Add(cell);

						cell = new TableCell();
						cell.HorizontalAlign = HorizontalAlign.Right;
						cell.Font.Bold = true;
						cell.Text = sum.ToString("N3");
						rowItogo.Cells.Add(cell);

						cell = new TableCell();
						cell.HorizontalAlign = HorizontalAlign.Center;
						cell.Font.Bold = true;
						cell.Text = eiText;
						rowItogo.Cells.Add(cell);

						tbl.Rows.Add(rowItogo);
						sum = 0;
						ei = eiNew;
					}

					//Дата открузки
					row = new TableRow();

					cell = new TableCell();
					cell.Text = System.Convert.IsDBNull(rowSch["ДатаОтгрузки"]) ? "" : ((DateTime)rowSch["ДатаОтгрузки"]).ToString("dd.MM.yyyy");
					cell.HorizontalAlign = HorizontalAlign.Center;
					row.Cells.Add(cell);

					//Накладная
					cell = new TableCell();
					cell.Text = System.Convert.IsDBNull(rowSch["Накладная"]) ? "" : rowSch["Накладная"].ToString();
					cell.HorizontalAlign = HorizontalAlign.Center;
					row.Cells.Add(cell);

					//Вагон
					cell = new TableCell();
					cell.Text = System.Convert.IsDBNull(rowSch["Вагон"]) ? "" : rowSch["Вагон"].ToString();
					cell.HorizontalAlign = HorizontalAlign.Center;
					row.Cells.Add(cell);

					//Количество
					cell = new TableCell();
					cell.Text = System.Convert.IsDBNull(rowSch["Количество"]) ? "" : ((double)rowSch["Количество"]).ToString("N3");
					cell.HorizontalAlign = HorizontalAlign.Right;
					row.Cells.Add(cell);

					//Ед. изм
					cell = new TableCell();
					eiText = cell.Text = System.Convert.IsDBNull(rowSch["Единица"]) ? "" : rowSch["Единица"].ToString();
					cell.HorizontalAlign = HorizontalAlign.Center;
					row.Cells.Add(cell);

					tbl.Rows.Add(row);

					sum+=(double)rowSch["Количество"];
				}

				if(rowsSch.Length>0)
				{
					TableRow rowItogo = new TableRow();
					TableCell cell;

					cell = new TableCell();
					cell.ColumnSpan = 3;
					cell.HorizontalAlign = HorizontalAlign.Right;
					cell.Font.Bold = true;
					cell.Text = "Итого:&nbsp;";
					rowItogo.Cells.Add(cell);

					cell = new TableCell();
					cell.HorizontalAlign = HorizontalAlign.Right;
					cell.Font.Bold = true;
					cell.Text = sum.ToString("N3");
					rowItogo.Cells.Add(cell);

					cell = new TableCell();
					cell.HorizontalAlign = HorizontalAlign.Center;
					cell.Font.Bold = true;
					cell.Text = eiText;
					rowItogo.Cells.Add(cell);

					tbl.Rows.Add(rowItogo);
				}

				HtmlTextWriter wr = new HtmlTextWriter(w);
				tbl.RenderControl(wr);
			}
			else
			{
				w.Write("");
			}
		}


		protected void RenderCorrectingSequel( System.IO.TextWriter w )
		{
			if( sch.IsCorrected )
			{
				w.Write( MSG_CorrectedWith );
				RenderLinkDoc( w, sch._CorrectingSequelDoc );
				w.Write( IsRusLocal ? sch.CorrectingSequelDoc.FullName : sch.CorrectingSequelDoc.FullNameEng );
				RenderLinkEnd( w );
			}
		}

		#endregion

		#region Работа с платежками и счетами на предоплату

		private void SetPlatezhkiBySchet(string _id, bool fl)
		{
			V2.Docs.DsoDoc dso = new V2.Docs.DsoDoc();

			//dso.Type.Set(2066,FOptItemFlags.Equals|FOptItemFlags.ChildOf|FOptItemFlags.SameAs);
			dso.Type.Add( Kesco.Lib.Web.DocTypes.DocType._PlatezhnoePoruchenie, FOptItemFlags.Equals);
			dso.Type.Add( Kesco.Lib.Web.DocTypes.DocType._Swift, FOptItemFlags.Equals);
			dso.Type.Enabled = true;

			dso.LinkedDoc.Set(int.Parse(_id), FOptItemFlags.DirectChildOf);
			dso.LinkedDoc.Enabled = true;

			System.Collections.Specialized.StringCollection col = new System.Collections.Specialized.StringCollection();
			col = Kesco.Lib.Web.ConvertExtention.Convert.Str2Collection(sch._Platezhki);
			foreach (DataRow dr in dso.GetData().Rows)
				if (!col.Contains(dr[0].ToString())) col.Add(dr[0].ToString());


			sch._Platezhki = Kesco.Lib.Web.ConvertExtention.Convert.Collection2Str(col);

			if (fl) V3CS_RefreshPlatezhkiData();

		}

		private void RemovePlatezhkiBySchet(string _id)
		{
			System.Collections.Specialized.StringCollection col = Kesco.Lib.Web.ConvertExtention.Convert.Str2Collection(sch._Platezhki);

			for (int i = col.Count - 1; i >= 0; i--)
			{
				V2.Docs.Doc d = new V2.Docs.Doc(col[i]);
				System.Collections.Specialized.StringCollection colSch = Kesco.Lib.Web.ConvertExtention.Convert.Str2Collection(d._BaseDocsAll);
				if (colSch.Contains(_id)) col.RemoveAt(i);
			}

			sch._Platezhki = Kesco.Lib.Web.ConvertExtention.Convert.Collection2Str(col);
			V3CS_RefreshPlatezhkiData();
		}

		private void SetSchetByPlatezhki(string _id, bool onlyId)
		{
			//Платежки
			V2.Docs.Doc d = new V2.Docs.Doc(_id);
			//Коллекция Всех документов оснований платежек
			System.Collections.Specialized.StringCollection colPl = Kesco.Lib.Web.ConvertExtention.Convert.Str2Collection(d._BaseDocsAll);
			//Коллекция Всех счетов
			System.Collections.Specialized.StringCollection colSch = Kesco.Lib.Web.ConvertExtention.Convert.Str2Collection(sch._Schets);

			bool fl = false;
			for (int i = 0; i < colPl.Count; i++)
			{
				V2.Docs.Doc dOsn = new V2.Docs.Doc(colPl[i]);
				if (dOsn._Type.Equals( Kesco.Lib.Web.DocTypes.DocType._SchetPredoplata ) && !colSch.Contains(colPl[i]))
				{
					colSch.Add(colPl[i]);
					sch._Schets = Kesco.Lib.Web.ConvertExtention.Convert.Collection2Str(colSch);
					if (colSch.Count == 1)
					{
						if (!onlyId) Schet_InfoSet(colPl[i]);
						else Schet_InfoSet(colPl[i], _id);
					}
					if (!onlyId) SetPlatezhkiBySchet(colPl[i], false);
					fl = true;
				}
			}

			if (fl)
			{
				V3CS_RefreshSchetData();
				V3CS_RefreshPlatezhkiData();
			}
		}

		#endregion

		#region Работа с документом основанием

		private void SetSchDataBy_Sch( string _id )
		{
			V2.Docs.SCH.Faktura fak = new V2.Docs.SCH.Faktura( _id );

			sch._Currency = fak._Currency;

			//Реальный поставщик
			Supplier_InfoClear();
			sch._Supplier = fak._Supplier;
			sch._SupplierINN = fak._SupplierINN;
			sch._SupplierAddress = fak._SupplierAddress;
			sch._SupplierKPP = fak._SupplierKPP;
			sch._SupplierName = fak._SupplierName;
			ShowDetails_Required("5");

			sch._Prodavets = fak._Prodavets;
			sch._ProdavetsINN = fak._ProdavetsINN;
			sch._ProdavetsAddress = fak._ProdavetsAddress;
			sch._ProdavetsKPP = fak._ProdavetsKPP;
			sch._ProdavetsName = fak._ProdavetsName;

			sch._RukovoditelText = fak._RukovoditelText;
			sch._BuhgalterText = fak._BuhgalterText;
			ShowDetails_Required("1");

			//Покупатель
			Pokupatel_InfoClear();
			sch._Pokupatel = fak._Pokupatel;
			sch._PokupatelINN = fak._PokupatelINN;
			sch._PokupatelAddress = fak._PokupatelAddress;
			sch._PokupatelKPP = fak._PokupatelKPP;
			sch._PokupatelName = fak._PokupatelName;
			ShowDetails_Required("2");

			//Договор
			sch._Dogovor = fak._Dogovor;
			sch._DogovorText = fak._DogovorText;
			sch._Prilozhenie = fak._Prilozhenie;

			//Грузоотправитель
			sch._GOPerson = fak._GOPerson;
			sch._GOPersonData = fak._GOPersonData;
			ShowDetails_Required("3");

			//Грузополучатель
			sch._GPPerson = fak._GPPerson;
			sch._GPPersonData = fak._GPPersonData;
			ShowDetails_Required("4");

			// Счет
			sch._Schets = fak._Schets;
			V3CS_RefreshSchetData();

			// Платежки
			sch._Platezhki = fak._Platezhki;
			V3CS_RefreshPlatezhkiData();

			sch._Primechanie = fak._Primechanie;

			CheckFieldDogovorUE();

			SetReadOnlyBY_TTN();
		}


		private void SetSchDataBy_DocumentOsnovanie(string _id)
		{
			if (_id.Length == 0)
			{
				SetReadOnly();

				V3CS_RefreshContactButton();
				return;
			}
			V2.Docs.Doc d = new V2.Docs.Doc(_id);

			if (d.Unavailable)
			{
				DocumentOsnovanie.Value = "";
				return;
			}
			if (d.DataUnavailable)
			{
				DocumentOsnovanie.Value = "";
				return;
			}

			switch (d._Type)
			{
				case Kesco.Lib.Web.DocTypes.DocType._TTN:
					SetSchDataBy_TTN(_id);
					break;
				case Kesco.Lib.Web.DocTypes.DocType._ActUSL:
					SetSchDataBy_ActUSL(_id);
					break;
				case Kesco.Lib.Web.DocTypes.DocType._Claim:
					SetSchDataBy_Claim(_id);
					break;
				default:
					DocumentOsnovanie.Value = "";
					break;

			}
			V3CS_RefreshContactButton();
		}


		private void SetSchDataBy_TTN(string _id)
		{
			V3CS_RefreshDetailsSupplier(false);

			V2.Docs.SCH.Nakladnaya nkl = new V2.Docs.SCH.Nakladnaya(_id);

			sch._Currency = nkl._Currency;
			//Продавец
			Prodavets_InfoClear();
			sch._Prodavets = nkl._Postavschik;
			sch._ProdavetsName = nkl._PostavschikData;
			Prodavets_InfoSet();
			sch._ProdavetsAddress = nkl._PostavschikAddress;
			sch._RukovoditelText = nkl._SignSupervisor;
			sch._BuhgalterText = nkl._SignBuhgalter;
			ShowDetails_Required("1");

			//Покупатель
			Pokupatel_InfoClear();
			sch._Pokupatel = nkl._Platelschik;
			Pokupatel_InfoSet();
			sch._PokupatelName = nkl._PlatelschikData;
			sch._PokupatelAddress = nkl._PlatelschikAddress;
			ShowDetails_Required("2");

			//Договор
			sch._Dogovor = nkl._Dogovor;
			sch._DogovorText = nkl._DogovorText;
			sch._Prilozhenie = nkl._Prilozhenie;

			sch._BillOfLading = nkl._BillOfLading;
			sch._Schets = nkl._SchetPred;
			sch._Platezhki = nkl._Platezhki;

			//Грузоотправитель
			GOPerson_InfoClear();
			sch._GOPerson = nkl._GOPerson;
			sch._GOPersonData = nkl._GOPersonData;
			ShowDetails_Required("3");

			//Грузополучатель
			GPPerson_InfoClear();
			sch._GPPerson = nkl._GPPerson;
			sch._GPPersonData = nkl._GPPersonData;
			ShowDetails_Required("4");

			// Счет
			if( nkl._SchetPred.Length > 0 )
			{
				sch._Schets = nkl._SchetPred;
				V3CS_RefreshSchetData();
			}
			// Платежки
			if( nkl._Platezhki.Length > 0 )
			{
				sch._Platezhki = nkl._Platezhki;
				V3CS_RefreshPlatezhkiData();
			}

			sch._Primechanie = nkl._Primechanie;

			CheckFieldDogovorUE();

			// Проставление корректируемого счета на основе ТТН (вытекающий счет из корректируемой ТТН - если она указана для текущего документа)
			if( nkl._CorrectingDoc.Length > 0 )
			{
				V2.Docs.SCH.Nakladnaya correctingNakl = new V2.Docs.SCH.Nakladnaya( nkl._CorrectingDoc );
				StringCollection col = Kesco.Lib.Web.ConvertExtention.Convert.Str2Collection( correctingNakl._GetSequelDocs( sch.OsnovanieField._ID ) );
				if( col.Count == 1 )
				{
					sch._CorrectingDoc = col[0];
					ShowHideCorrectingDoc( true );

					V2.Docs.SCH.Faktura fak = sch.CorrectingDoc;
					sch._ProdavetsKPP = fak._ProdavetsKPP;
					//подписантов правильнее брать из ТТН, т.к. они могли быть измененены, а в корректирующей ТТН будет указана актуальная информация
					//sch._RukovoditelText = fak._RukovoditelText;
					//sch._BuhgalterText = fak._BuhgalterText;
					sch._PokupatelKPP = fak._PokupatelKPP;
					sch._BillOfLading = fak._BillOfLading;

					// Платежки должны совпадать у корректирующих документов
					if( fak._Platezhki.Length > 0 )
					{
						sch._Platezhki = fak._Platezhki;
						V3CS_RefreshPlatezhkiData();
					}
				}
			}

			SetReadOnlyBY_TTN();
		}


		private void SetSchDataBy_ActUSL(string _id)
		{
			V3CS_RefreshDetailsSupplier(true);

			V2.Docs.AKTS.AktUsl akt = new V2.Docs.AKTS.AktUsl(_id);

			sch._Currency = akt._Currency;
			//Продавец
			Prodavets_InfoClear();
			sch._Prodavets = akt._Ispolnitel;
			Prodavets_InfoSet();
			sch._RukovoditelText = akt._IspolnitelSuper;
			sch._BuhgalterText = akt._BuhgalterText;
			ShowDetails_Required("1");

			//Покупатель
			Pokupatel_InfoClear();
			sch._Pokupatel = akt._Zakazchik;
			Pokupatel_InfoSet();
			ShowDetails_Required("2");

			//Договор
			Dogovor_InfoClear();
			sch._Dogovor = akt._Dogovor;
			Dogovor_InfoSet();
			sch._Prilozhenie = akt._Prilozhenie;

			//Грузоотправитель
			GOPerson_InfoClear();
			sch._GOPerson = akt._GOPerson;
			sch._GOPersonData = akt._GOPersonData;
			ShowDetails_Required("3");

			//Грузополучатель
			GPPerson_InfoClear();
			sch._GPPerson = akt._GPPerson;
			sch._GPPersonData = akt._GPPersonData;
			ShowDetails_Required("4");

			sch._Primechanie = akt._Primechanie;

			CheckFieldDogovorUE();

			// Проставление корректируемого счета на основе ТТН (вытекающий счет из корректируемой ТТН - если она указана для текущего документа)
			if( akt._CorrectingDoc.Length > 0 )
			{
				V2.Docs.AKTS.AktUsl correctingAkt = new V2.Docs.AKTS.AktUsl( akt._CorrectingDoc );
				StringCollection col = Kesco.Lib.Web.ConvertExtention.Convert.Str2Collection( correctingAkt._GetSequelDocs( sch.OsnovanieField._ID ) );
				if( col.Count == 1 )
				{
					sch._CorrectingDoc = col[0];
					ShowHideCorrectingDoc( true );

					V2.Docs.SCH.Faktura fak = sch.CorrectingDoc;
					sch._ProdavetsKPP = fak._ProdavetsKPP;
					//подписантов правильнее брать из акта, т.к. они могли быть измененены, а в корректирующем акте будет указана актуальная информация
					//sch._RukovoditelText = fak._RukovoditelText;
					//sch._BuhgalterText = fak._BuhgalterText;
					sch._PokupatelKPP = fak._PokupatelKPP;
					sch._BillOfLading = fak._BillOfLading;

					// Платежки должны совпадать у корректирующих документов
					if( fak._Platezhki.Length > 0 )
					{
						sch._Platezhki = fak._Platezhki;
						V3CS_RefreshPlatezhkiData();
					}

					//Реальный поставщик
					Supplier_InfoClear();
					sch._Supplier = fak._Supplier;
					sch._SupplierINN = fak._SupplierINN;
					sch._SupplierAddress = fak._SupplierAddress;
					sch._SupplierKPP = fak._SupplierKPP;
					sch._SupplierName = fak._SupplierName;
					ShowDetails_Required("5");
				}
			}

			SetReadOnlyBY_AktUsl();
		}


		private void SetSchDataBy_Claim(string _id)
		{
			V3CS_RefreshDetailsSupplier(false);

			V2.Docs.SCH.Claim clm = new V2.Docs.SCH.Claim(_id);

			sch._Currency = clm._Currency;
			//Продавец
			Prodavets_InfoClear();
			sch._Prodavets = clm._Zayavitel;
			Prodavets_InfoSet();
			ShowDetails_Required("1");

			//Покупатель
			Pokupatel_InfoClear();
			sch._Pokupatel = clm._Narushitel;
			Pokupatel_InfoSet();
			ShowDetails_Required("2");

			//Договор
			Dogovor_InfoClear();
			sch._Dogovor = clm._Dogovor;
			Dogovor_InfoSet();
			sch._Prilozhenie = clm._Prilozhenie;

			//Грузоотправитель
			GOPerson_InfoClear();


			//Грузополучатель
			GPPerson_InfoClear();

			CheckFieldDogovorUE();
			SetReadOnlyBY_Claim();
		}


		private void SetReadOnlyBY_TTN()
		{
			if( sch._Osnovanie.Length == 0 ) return;

			Currency.ReadOnly = (sch._Currency.Length > 0 || !DocEditable);
			Currency.RefreshRequired = true;
			Prodavets.ReadOnly = (sch._Prodavets.Length > 0 || !DocEditable);
			Prodavets.RefreshRequired = true;
			ProdavetsName.ReadOnly = (sch._ProdavetsName.Length > 0 || !DocEditable);
			ProdavetsName.RefreshRequired = true;
			ProdavetsAddress.ReadOnly = (sch._ProdavetsAddress.Length > 0 || !DocEditable);
			ProdavetsAddress.RefreshRequired = true;

			Pokupatel.ReadOnly = (sch._Pokupatel.Length > 0 || !DocEditable);
			Pokupatel.RefreshRequired = true;
			PokupatelName.ReadOnly = (sch._PokupatelName.Length > 0 || !DocEditable);
			PokupatelName.RefreshRequired = true;
			PokupatelAddress.ReadOnly = (sch._PokupatelAddress.Length > 0 || !DocEditable);
			PokupatelAddress.RefreshRequired = true;

			Dogovor.ReadOnly = (sch._Dogovor.Length > 0 || !DocEditable);
			Dogovor.RefreshRequired = true;
			DogovorText.ReadOnly = (sch._DogovorText.Length > 0 || !DocEditable);
			DogovorText.RefreshRequired = true;
			Prilozhenie.ReadOnly = (sch._Prilozhenie.Length > 0 || !DocEditable);
			Prilozhenie.RefreshRequired = true;

			BillOfLading.ReadOnly = (sch._BillOfLading.Length > 0 || !DocEditable);
			BillOfLading.RefreshRequired = true;
			Schet.ReadOnly = (sch._Schets.Length > 0 || !DocEditable);
			Schet.RefreshRequired = true;
			Platezhki.ReadOnly = (sch._Platezhki.Length > 0 || !DocEditable);
			Platezhki.RefreshRequired = true;

			GOPerson.ReadOnly = (sch._GOPerson.Length > 0 || !DocEditable);
			GOPerson.RefreshRequired = true;
			GOPersonData.ReadOnly = (sch._GOPersonData.Length > 0 || !DocEditable);
			GOPersonData.RefreshRequired = true;

			GPPerson.ReadOnly = (sch._GPPerson.Length > 0 || !DocEditable);
			GPPerson.RefreshRequired = true;
			GPPersonData.ReadOnly = (sch._GPPersonData.Length > 0 || !DocEditable);
			GPPersonData.RefreshRequired = true;

			// При наличии корректируемого счета делаем нередактируемыми поля
			if( sch._CorrectingDoc.Length > 0 )
			{
				Dogovor.ReadOnly = Prilozhenie.ReadOnly = BillOfLading.ReadOnly =
				Platezhki.ReadOnly =
				Schet.ReadOnly =
				SupplierKPP.ReadOnly =
				ProdavetsKPP.ReadOnly =
				RukovoditelText.ReadOnly =
				BuhgalterText.ReadOnly =
				PokupatelKPP.ReadOnly = true;
			}
		}

		private void SetReadOnlyBY_AktUsl()
		{
			if (sch._Osnovanie.Length == 0) return;

			Currency.ReadOnly = (sch._Currency.Length > 0 || !DocEditable);
			Currency.RefreshRequired = true;

			Supplier.ReadOnly = (sch._Supplier.Length > 0 || !DocEditable);
			Supplier.RefreshRequired = true;
			Prodavets.ReadOnly = (sch._Prodavets.Length > 0 || !DocEditable);
			Prodavets.RefreshRequired = true;
			Pokupatel.ReadOnly = (sch._Pokupatel.Length > 0 || !DocEditable);
			Pokupatel.RefreshRequired = true;

			Dogovor.ReadOnly = (sch._Dogovor.Length > 0 || !DocEditable);
			Dogovor.RefreshRequired = true;
			Prilozhenie.ReadOnly = (sch._Prilozhenie.Length > 0 || !DocEditable);
			Prilozhenie.RefreshRequired = true;

			GOPerson.ReadOnly = (sch._GOPerson.Length > 0 || !DocEditable);
			GOPerson.RefreshRequired = true;
			GOPersonData.ReadOnly = (sch._GOPersonData.Length > 0 || !DocEditable);
			GOPersonData.RefreshRequired = true;

			GPPerson.ReadOnly = (sch._GPPerson.Length > 0 || !DocEditable);
			GPPerson.RefreshRequired = true;
			GPPersonData.ReadOnly = (sch._GPPersonData.Length > 0 || !DocEditable);
			GPPersonData.RefreshRequired = true;

			// При наличии корректируемого счета делаем нередактируемыми поля
			if( sch._CorrectingDoc.Length > 0 )
			{
				Dogovor.ReadOnly = Prilozhenie.ReadOnly = BillOfLading.ReadOnly =
					Platezhki.ReadOnly =
					Schet.ReadOnly =
					SupplierKPP.ReadOnly =
					ProdavetsKPP.ReadOnly =
					RukovoditelText.ReadOnly =
					BuhgalterText.ReadOnly =
					PokupatelKPP.ReadOnly = true;
			}
		}

		private void SetReadOnlyBY_Claim()
		{
			if (sch._Osnovanie.Length == 0) return;

			Currency.ReadOnly = (sch._Currency.Length > 0 || !DocEditable);
			Currency.RefreshRequired = true;

			Prodavets.ReadOnly = (sch._Prodavets.Length > 0 | !DocEditable);
			Prodavets.RefreshRequired = true;
			Pokupatel.ReadOnly = (sch._Pokupatel.Length > 0 || !DocEditable);
			Pokupatel.RefreshRequired = true;

			Dogovor.ReadOnly = (sch._Dogovor.Length > 0 || !DocEditable);
			Dogovor.RefreshRequired = true;
			Prilozhenie.ReadOnly = (sch._Prilozhenie.Length > 0 || !DocEditable);
			Prilozhenie.RefreshRequired = true;
		}

		#endregion

		private void SetDocSigners()
		{
			if (sch._Prodavets.Length == 0 || sch._RukovoditelText.Length > 0) return;
			DataTable dt = sch.GetDocSigners();
			if (dt.Rows.Count == 0) return;

			sch._RukovoditelText = dt.Rows[0]["Text100_2"].ToString();
			sch._BuhgalterText = dt.Rows[0]["Text100_3"].ToString();
		}

		private void RenderTableUsl(System.IO.TextWriter w, DataTable tbl, V2.Resources.Currency currency)
		{
			int minScale = currency != null ? currency.UnitScale : 2, maxScale = 4;

			foreach (DataRow row in tbl.Rows)
			{
				string _ResourceRus = System.Convert.IsDBNull(row["РесурсРус"]) ? "" : row["РесурсРус"].ToString();
				string _Kolichestvo = System.Convert.IsDBNull(row["Количество"]) ? "" : row["Количество"].ToString();
				string _Unit = System.Convert.IsDBNull(row["ЕдиницаРус"]) ? "" : row["ЕдиницаРус"].ToString();
				string _UnitId = System.Convert.IsDBNull(row["КодЕдиницыИзмерения"]) ? "" : row["КодЕдиницыИзмерения"].ToString();
				string _CostOutNDS = System.Convert.IsDBNull(row["ЦенаБезНдс"]) ? "" : row["ЦенаБезНдс"].ToString();
				string _StavkaNDS = System.Convert.IsDBNull(row["СтавкаНдс"]) ? "" : row["СтавкаНдс"].ToString();
				string _SummaOutNDS = System.Convert.IsDBNull(row["СуммаБезНдс"]) ? "" : row["СуммаБезНдс"].ToString();
				string _SummaNDS = System.Convert.IsDBNull(row["СуммаНдс"]) ? "" : row["СуммаНдс"].ToString();
				string _Vsego = System.Convert.IsDBNull(row["Всего"]) ? "" : row["Всего"].ToString();
				string codRes = System.Convert.IsDBNull(row["КодРесурса"]) ? "" : row["КодРесурса"].ToString();

				w.Write("<tr>");

				NumberFormatInfo nfiDouble = (NumberFormatInfo)NumberFormatInfo.CurrentInfo.Clone();
				nfiDouble.CurrencySymbol = "";
				nfiDouble.CurrencyDecimalDigits = 0;

				//Ресурс
				w.Write("<td>");
				if (codRes.Length > 0)
				{
					nfiDouble.CurrencyDecimalDigits = new V2.Resources.Resource( codRes ).GetScale4Unit(_UnitId,0);

					RenderLinkResource(w, codRes);
					w.Write(_ResourceRus);
					RenderLinkEnd(w);
				}
				w.Write("</td>");

				//Количество и Ед.Измерения
				w.Write("<td align='right' nowrap>{0}</td><td align='left'>{1}</td>",
					_Kolichestvo.Length == 0 ? "" : Kesco.Lib.Web.ConvertExtention.Convert.Str2Decimal( _Kolichestvo ).ToString( "C", nfiDouble ),
					_Unit.Length == 0 ? "&nbsp;" : _Unit
				);

				//Цена без НДС
				w.Write("<td align='right' nowrap>");
				RenderNumber(w, Kesco.Lib.Web.ConvertExtention.Convert.Str2Decimal(_CostOutNDS).ToString( "N2"), minScale, maxScale, " ");
				w.Write("</td>");

				//%
				w.Write("<td align='center' nowrap>");
				w.Write(_StavkaNDS);
				w.Write("</td>");

				//Сумма без НДС
				w.Write("<td align='right' nowrap>");
				RenderNumber(w, _SummaOutNDS, minScale, maxScale, " ");
				w.Write("</td>");

				//НДС
				w.Write("<td align='right' nowrap>");
				RenderNumber(w, _SummaNDS, minScale, maxScale, " ");
				w.Write("</td>");

				//Всего
				w.Write("<td align='right' nowrap>");
				RenderNumber(w, _Vsego, minScale, maxScale, " ");
				w.Write("</td>");

				w.Write("</tr>");
			}
		}

	}
}