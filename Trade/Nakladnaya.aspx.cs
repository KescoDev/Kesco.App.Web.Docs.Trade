using System;
using System.Collections;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.IO;
using System.Reflection;
using System.Resources;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Xml;
using System.Collections.Specialized;
using System.Threading;
using System.Web;
using Kesco;
using Kesco.Lib.Web.DataObjectModel.Business.V2;
using Kesco.Lib.Web.DataObjectModel.Business.V2.Docs.Filter;
using Kesco.Lib.Web.DataObjectModel.Business.V2.Docs.MRIS;
using Kesco.Lib.Web.DataObjectModel.Business.V2.Docs.ZVK;
using Kesco.Lib.Web.DBManager;
using Kesco.Lib.Web.DataObjectModel.Web.V3;
using Binder = Kesco.Lib.Web.DataObjectModel.Web.V3.Binder;
using V2 = Kesco.Lib.Web.DataObjectModel.Business.V2;
using V3 = Kesco.Lib.Web.DataObjectModel.Web.V3;
using V4 = Kesco.Lib.Web.DataObjectModel.Web.V4;
using Button = System.Web.UI.WebControls.Button;
using Doc = Kesco.Lib.Web.DataObjectModel.Business.V2.Docs.Doc;
using Sklad = Kesco.Lib.Web.DataObjectModel.Web.V3.Sklad;
using Table = System.Web.UI.WebControls.Table;
using Unit = System.Web.UI.WebControls.Unit;
using System.Configuration;

namespace Trade
{
	public partial class Nakladnaya : V3.DocPage
	{
		protected V2.Docs.SCH.Nakladnaya ttn;
		protected V2.Docs.MRIS.Sale pos;
		protected string naborIn = "";
		protected string naborOut = "";

		#region Property

		/// <summary>
		/// Словарь, выдающий сообщения на локальном языке
		/// </summary>
		protected ResourceManager resx = new ResourceManager("Trade.Nakladnaya", Assembly.GetExecutingAssembly());

		protected bool IsGuid
		{
			get
			{
				return Request.QueryString["shipguid"] != null;
			}
		}
		protected bool FullSaleVisible
		{
			get
			{
				return SelectedView == 0;
			}
			set
			{
				SelectedView = value ? 0 : 1;
			}
		}
		protected int SelectedView
		{
			get
			{
				string sv = El.GetAttribute("SV");
				return sv.Length == 0 ? 0 : int.Parse(sv);
			}
			set
			{
				El.SetAttribute("SV", value.ToString());
			}
		}
		protected string CurrentRow
		{
			get
			{
				return El.GetAttribute("pos") == null ? " " : El.GetAttribute("pos");
			}
			set
			{
				El.SetAttribute("pos", value);
			}
		}


		/// <summary>
		/// Признак действия при проверке табличной части на соответствие ГО/ГП и тр. узлов
		/// "" - проверять в CheckBeforeSave; "update" - привести в соответствие табличную часть; "ignore" - оставить табличную часть как есть
		/// </summary>
		private string mrisAction
		{
			get
			{
				return El.GetAttribute("mrisAction");
			}
			set
			{
				El.SetAttribute("mrisAction", value.ToString());
			}
		}


		/// <summary>
		/// Признак асинхронного запроса на подписание документа: если атрибут задан - документ подписывается, значение определяет тип подписи; если нет - просто сохранение
		/// </summary>
		private string IsSignRequest
		{
			get
			{
				return El.GetAttribute("sign");
			}
			set
			{
				El.SetAttribute("sign", value.ToString());
			}
		}


		private string vkNumber = "1";


		protected override bool numberRequired
		{
			get
			{
				return true;
			}
		}

		#endregion

		#region Declare Control







		protected V3.String PostavschikData;
		protected V3.String PostavschikAddress;
		protected V3.String PostavschikOKPO;
		protected V3.Sklad PostavschikBS;
		protected V3.String PostavschikBSData;


		protected V3.String PlatelschikData;
		protected V3.String PlatelschikAddress;
		protected V3.String PlatelschikOKPO;
		protected V3.Sklad PlatelschikBS;
		protected V3.String PlatelschikBSData;


		protected V3.String GOPersonData;
		protected V3.String GOPersonOKPO;
		protected V3.Sklad GOPersonBS;
		protected V3.String GOPersonBSData;
		protected V3.Select GOPersonWesel;
		protected V3.String GOPersonNote;


		protected V3.String GPPersonData;
		protected V3.String GPPersonOKPO;
		protected V3.Sklad GPPersonBS;
		protected V3.String GPPersonBSData;
		protected V3.Select GPPersonWesel;
		protected V3.String GPPersonNote;


		protected V3.String Doverennost;
		protected V3.String Voditel;
		protected V3.String Avtomobil;
		protected V3.String AvtomobilNomer;
		protected V3.String PritsepNomer;
		protected V3.Doc TTNTr;


		protected V3.Shipment Delivery;
		protected V3.Resource Resource;
		protected V3.Resource ResourceParent;
		protected V3.Number Kolichestvo;
		protected V3.Unit Unit;
		protected V3.Number PriceWithoutNDS;
		protected V3.StavkaNDS Percent;
		protected V3.Number SumWithoutNDS;
		protected V3.Number SumNDS;
		protected V3.Number SumTotal;

		protected V3.Sklad DeliverySkladFrom;
		protected V3.Sklad DeliverySkladTo;
		protected V3.Month MonthResource;

		#endregion


		#region QueryStringParams

		int ParentId
		{
			get
			{
				return GetQueryStringIntParameter("ParentId");
			}
		}

		int AccessId
		{
			get
			{
				return GetQueryStringIntParameter("AccessId");
			}
		}


		int DvId
		{
			get
			{
				return GetQueryStringIntParameter("DvId");
			}
		}

		#endregion


		#region InitVkl

		void SetInitValue()
		{
			Postavschik.WeakList = ttn._Persons;
			Platelschik.WeakList = ttn._Persons;

			//Pager
			Pager.CurrentPageChanged += Pager_CurrentPageChanged;
			Pager.RowsPerPageChanged += Pager_RowsPerPageChanged;


			if (!postRequest)
			{
				int docId = DocId;
				int parentId = ParentId;
				int accessId = AccessId;
				bool fl = true;
				if (ttn.New || ttn.DataUnavailable)
				{
					Doc d = null;
					if (accessId != 0)
						SetNklDataBy_Access(accessId);

					if (DvId != 0)
						SetTTNDataBy_DV(DvId);
					else if (parentId != 0)
					{
						d = new Doc(parentId.ToString());
						if (!d.Unavailable && !d.DataUnavailable && d._Type.Equals(Kesco.Lib.Web.DocTypes.DocType._TTN))
							SetTTNDataBy_TTN(d);
					}
					else
					{
						if (docId != 0)
						{
							d = new Doc(docId.ToString());
							if (d.Unavailable)
								fl = false;
							if (d.DataUnavailable)
								fl = false;

							if (fl)
							{
								switch (d._Type)
								{

									case Kesco.Lib.Web.DocTypes.DocType._SchetFaktura:
										fl = false;
										Schet_InfoSet(d._ID);
										break;
									case Kesco.Lib.Web.DocTypes.DocType._SchetPredoplata:
										fl = false;
										FillTTNBy_SchetPredoplata(d._ID);
										break;
									case Kesco.Lib.Web.DocTypes.DocType._ZVKBuy:
										fl = false;
										FillTTNBy_ZvkBuy(d._ID);
										break;
								}
							}

						}
						else
							FillNklByDogovor();
					}
				}

				if (!fl)
					return;
				Sale[] sales = ttn.MrisSales;
				foreach (Sale sl in sales)
				{
					if (!sl.New && Resource.DataSource.IsSlanciResource && Math.Abs(Int32.Parse(sl._Resource)) < V2.Resources.ResourceSlanci.ID_SHIFT)
						sl._ResourceParent = sl.Resource._Parent;
					sl.LongLiver = true;
				}

				V2.Docs.USL.FactUsl[] usls = ttn.Usls;
				foreach (V2.Docs.USL.FactUsl sl in usls)
					sl.LongLiver = true;

				//this.FullSaleVisible = true; //При первой загрузке по умолчанию отображается таблица с ресурсами
				this.SelectedView = 0;
			}

			SetInitPagerValues();
		}


		private void SetInitPagerValues()
		{
			Pager.RowsPerPage = 20;
			Pager.CurrentPageNumber = 1;
			if (vkNumber == "3")
				Pager.MaxPageNumber = (ttn.MrisSales.Length / Pager.RowsPerPage) + ((ttn.MrisSales.Length % Pager.RowsPerPage) == 0 ? 0 : 1);
			else if (vkNumber == "4")
				Pager.MaxPageNumber = (ttn.Usls.Length / Pager.RowsPerPage) + ((ttn.Usls.Length % Pager.RowsPerPage) == 0 ? 0 : 1);
		}

		private void SetReadOnly()
		{
			Currency.ReadOnly =
			Postavschik.ReadOnly =
			Platelschik.ReadOnly =
			Dogovor.ReadOnly =
			Prilozhenie.ReadOnly =
			ZvkB.ReadOnly =
			Akkred.ReadOnly =
			BillOfLading.ReadOnly =
			SchetPred.ReadOnly =
			Platezhki.ReadOnly =
			GOPerson.ReadOnly =
			GPPerson.ReadOnly =

			PostavschikBS.ReadOnly =
			PlatelschikBS.ReadOnly =
			GOPersonWesel.ReadOnly =
			GOPersonNote.ReadOnly =
			GOPersonBS.ReadOnly =
			GPPersonWesel.ReadOnly =
			GPPersonNote.ReadOnly =
			GPPersonBS.ReadOnly =

			MonthResource.ReadOnly =
			DeliverySkladFrom.ReadOnly =
			DeliverySkladTo.ReadOnly =

			Doverennost.ReadOnly =
			Voditel.ReadOnly =
			Avtomobil.ReadOnly =
			AvtomobilNomer.ReadOnly =
			PritsepNomer.ReadOnly =
			TTNTr.ReadOnly =
				ttn._CorrectingDoc.Length > 0 || ttn.IsCorrected;

			PrnSigners.Editable = ttn._CorrectingDoc.Length == 0 && !ttn.IsCorrected;

			//flagCorrecting.ReadOnly = CorrectingDoc.ReadOnly = SequelFakturaExists();		выполняется проверка непосредственно при попытке изменения значений контроллов
		}


		private void RefreshControlsReadOnly(string vkl)
		{
			switch (vkl)
			{
				case "1":
					Currency.RefreshRequired =
						Postavschik.RefreshRequired =
						Platelschik.RefreshRequired =
						Dogovor.RefreshRequired =
						Prilozhenie.RefreshRequired =
						ZvkB.RefreshRequired =
						Akkred.RefreshRequired =
						BillOfLading.RefreshRequired =
						SchetPred.RefreshRequired =
						Platezhki.RefreshRequired =
						GOPerson.RefreshRequired =
						GPPerson.RefreshRequired = true;
					break;
				case "2":
					PostavschikBS.RefreshRequired =
						PlatelschikBS.RefreshRequired =
						GOPersonWesel.RefreshRequired =
						GOPersonNote.RefreshRequired =
						GOPersonBS.RefreshRequired =
						GPPersonWesel.RefreshRequired =
						GPPersonNote.RefreshRequired =
						GPPersonBS.RefreshRequired = true;
					break;
				case "3":

					break;
				case "5":
					Doverennost.RefreshRequired =
						Voditel.RefreshRequired =
						Avtomobil.RefreshRequired =
						AvtomobilNomer.RefreshRequired =
						PritsepNomer.RefreshRequired =
						TTNTr.RefreshRequired = true;
					break;
			}
		}


		void InitControl_Vkl1()
		{
			#region Binder
			DocDate.Binder = new V3.Binder(ttn, "_Date");
			flagCorrecting.Binder = new V3.Binder(ttn, "_CorrectingFlag");
			CorrectingDoc.Binder = new V3.Binder(ttn, "_CorrectingDoc");

			DateProvodki.Binder = new V3.Binder(ttn, "_DateProvodki");
			Currency.Binder = new V3.Binder(ttn, "_Currency");

			Postavschik.Binder = new V3.Binder(ttn, "_Postavschik");
			Platelschik.Binder = new V3.Binder(ttn, "_Platelschik");
			Dogovor.Binder = new V3.Binder(ttn, "_Dogovor");
			Prilozhenie.Binder = new V3.Binder(ttn, "_Prilozhenie");
			DogovorText.Binder = new V3.Binder(ttn, "_DogovorText");

			ZvkB.Binder = new V3.Binder(ttn, "_ZvkB");
			Akkred.Binder = new Binder(ttn, "_Akkred");

			GOPerson.Binder = new V3.Binder(ttn, "_GOPerson");
			GPPerson.Binder = new V3.Binder(ttn, "_GPPerson");

			Primechanie.Binder = new V3.Binder(ttn, "_Primechanie");

			#endregion

			#region Validator
			DocDate.Validator = new V3.RequiredValidator();

			if (ttn.DateProvodkiField.IsRequired)
				DateProvodki.Validator = new V3.RequiredValidator();
			if (ttn.CurrencyField.IsRequired)
				Currency.Validator = new V3.RequiredValidator();

			if (ttn.PostavschikField.IsRequired)
				Postavschik.Validator = new V3.RequiredValidator();
			if (ttn.PlatelschikField.IsRequired)
				Platelschik.Validator = new V3.RequiredValidator();

			if (ttn.ZvkBField.IsRequired)
				ZvkB.Validator = new V3.RequiredValidator();
			if (ttn.AkkredField.IsRequired)
				Akkred.Validator = new V3.RequiredValidator();

			if (ttn.SchetPredField.IsRequired)
				SchetPred.Validator = new V3.RequiredValidator();
			if (ttn.PlatezhkiField.IsRequired)
				Platezhki.Validator = new V3.RequiredValidator();

			if (ttn.GOPersonField.IsRequired)
				GOPerson.Validator = new V3.RequiredValidator();
			if (ttn.GPPersonField.IsRequired)
				GPPerson.Validator = new V3.RequiredValidator();

			if (ttn.DogovorField.IsRequired)
				Dogovor.Validator = new V3.RequiredValidator();
			if (ttn.PrilozhenieField.IsRequired)
				Prilozhenie.Validator = new V3.RequiredValidator();
			if (ttn.DogovorTextField.IsRequired)
				DogovorText.Validator = new V3.RequiredValidator();

			if (ttn.PrimechanieField.IsRequired)
				Primechanie.Validator = new V3.RequiredValidator();
			#endregion

			DogovorText.ReadOnly = true;

			#region ConstFilter

			Postavschik.DataSource.Check.Value = V2.Persons.CheckType.Checked;
			Postavschik.DataSource.Check.Enabled = Postavschik.DataSource.Check.Fixed = true;

			Platelschik.DataSource.Check.Value = V2.Persons.CheckType.Checked;
			Platelschik.DataSource.Check.Enabled = Platelschik.DataSource.Check.Fixed = true;

			GOPerson.DataSource.Check.Value = V2.Persons.CheckType.Checked;
			GOPerson.DataSource.Check.Enabled = GOPerson.DataSource.Check.Fixed = true;

			GPPerson.DataSource.Check.Value = V2.Persons.CheckType.Checked;
			GPPerson.DataSource.Check.Enabled = GPPerson.DataSource.Check.Fixed = true;

			if (!ttn.New)
			{
				CorrectingDoc.DataSource.IDs.Add(ttn._ID, FOptItemFlags.NotEquals);
				CorrectingDoc.DataSource.IDs.Enabled = true;
			}

			SetBaseDocTypes(CorrectingDoc, ttn.CorrectingDocField._ID);

			SetBaseDocTypes(Dogovor, ttn.DogovorField._ID);

			SetBaseDocTypes(Prilozhenie, ttn.PrilozhenieField._ID);

			SetBaseDocTypes(ZvkB, ttn.ZvkBField._ID);

			SetBaseDocTypes(Akkred, ttn.AkkredField._ID);

			SetBaseDocTypes(BillOfLading, ttn.BillOfLadingField._ID);

			SetBaseDocTypes(SchetPred, ttn.SchetPredField._ID);

			SetBaseDocTypes(Platezhki, ttn.PlatezhkiField._ID);

			#endregion

			#region Handlers
			DocDate.V3EV_Changed += new V3.ChangedEventHandler(DateDoc_V3EV_Changed);

			flagCorrecting.V3EV_Changed += new V3.ChangedEventHandler(flagCorrecting_V3EV_Changed);
			CorrectingDoc.PreRender += new EventHandler(CorrectingDoc_PreRender);
			CorrectingDoc.V3EV_BeforeSearch += new EventHandler(CorrectingDoc_V3EV_BeforeSearch);
			CorrectingDoc.V3EV_Changed += new V3.ChangedEventHandler(CorrectingDoc_V3EV_Changed);

			DateProvodki.PreRender += new EventHandler(DateProvodki_PreRender);
			DateProvodki.V3EV_Changed += new V3.ChangedEventHandler(DateProvodki_V3EV_Changed);

			Currency.PreRender += new EventHandler(Currency_PreRender);
			Currency.V3EV_Changed += new V3.ChangedEventHandler(Currency_V3EV_Changed);

			Postavschik.PreRender += new EventHandler(Postavschik_PreRender);
			Postavschik.V3EV_BeforeSearch += new EventHandler(Person_V3EV_BeforeSearch);
			Postavschik.V3EV_Changed += new V3.ChangedEventHandler(Postavschik_V3EV_Changed);

			Platelschik.PreRender += new EventHandler(Platelschik_PreRender);
			Platelschik.V3EV_BeforeSearch += new EventHandler(Person_V3EV_BeforeSearch);
			Platelschik.V3EV_Changed += new V3.ChangedEventHandler(Platelschik_V3EV_Changed);

			GOPerson.PreRender += new EventHandler(GOPerson_PreRender);
			GOPerson.V3EV_BeforeSearch += new EventHandler(Person_V3EV_BeforeSearch);
			GOPerson.V3EV_Changed += new V3.ChangedEventHandler(GOPerson_V3EV_Changed);

			GPPerson.PreRender += new EventHandler(GPPerson_PreRender);
			GPPerson.V3EV_BeforeSearch += new EventHandler(Person_V3EV_BeforeSearch);
			GPPerson.V3EV_Changed += new V3.ChangedEventHandler(GPPerson_V3EV_Changed);

			Dogovor.PreRender += new EventHandler(Dogovor_PreRender);
			Dogovor.V3EV_BeforeSearch += new EventHandler(Dogovor_V3EV_BeforeSearch);
			Dogovor.V3EV_Changed += new V3.ChangedEventHandler(Dogovor_V3EV_Changed);

			Prilozhenie.PreRender += new EventHandler(Prilozhenie_PreRender);
			Prilozhenie.V3EV_BeforeSearch += new EventHandler(Prilozhenie_V3EV_BeforeSearch);
			Prilozhenie.V3EV_Changed += new V3.ChangedEventHandler(Prilozhenie_V3EV_Changed);

			ZvkB.PreRender += new EventHandler(ZvkB_PreRender);
			ZvkB.V3EV_BeforeSearch += new EventHandler(ZvkB_V3EV_BeforeSearch);
			ZvkB.V3EV_Changed += new V3.ChangedEventHandler(ZvkB_V3EV_Changed);

			Akkred.PreRender += new EventHandler(Akkred_PreRender);
			Akkred.V3EV_BeforeSearch += new EventHandler(Akkred_V3EV_BeforeSearch);

			BillOfLading.V3EV_BeforeSearch += new EventHandler(BillOfLading_V3EV_BeforeSearch);
			BillOfLading.V3EV_Changed += new V3.ChangedEventHandler(BillOfLading_V3EV_Changed);

			SchetPred.V3EV_BeforeSearch += new EventHandler(SchetPred_V3EV_BeforeSearch);
			SchetPred.V3EV_Changed += new V3.ChangedEventHandler(SchetPred_V3EV_Changed);

			Platezhki.V3EV_BeforeSearch += new EventHandler(Platezhki_V3EV_BeforeSearch);
			Platezhki.V3EV_Changed += new V3.ChangedEventHandler(Platezhki_V3EV_Changed);

			#endregion

			#region ControlFocusOrder

			DateProvodki.NextControl = Currency;
			Currency.NextControl = Postavschik;
			Postavschik.NextControl = Platelschik;
			Platelschik.NextControl = Dogovor;
			Dogovor.NextControl = Prilozhenie;
			Prilozhenie.NextControl = ZvkB;

			ZvkB.NextControl = Akkred;
			Akkred.NextControl = BillOfLading;
			BillOfLading.NextControl = SchetPred;

			SchetPred.NextControl = Platezhki;
			Platezhki.NextControl = GOPerson;

			GOPerson.NextControl = GPPerson;
			GPPerson.NextControl = Primechanie;

			Primechanie.NextControl = DocDescription;

			#endregion

			#region Подписанты
			PrnSigners.Editable = DocEditable;

			PrnSigners.LabelSign1 = ttn.SignSupervisorField.Name;
			PrnSigners.LabelSign2 = ttn.SignBuhgalterField.Name;
			PrnSigners.LabelSign3 = ttn.SignOtpustilField.Name;

			#region RS binder
			PrnSigners.PersonSign1FIO.Binder = new Binder(ttn, "_SignSupervisor");
			PrnSigners.PersonSign1POST.Binder = new Binder(ttn, "_SignSupervisorPost");

			PrnSigners.PersonSign2FIO.Binder = new Binder(ttn, "_SignBuhgalter");
			PrnSigners.PersonSign2POST.Binder = new Binder(ttn, "_SignBuhgalterPost");

			PrnSigners.PersonSign3FIO.Binder = new Binder(ttn, "_SignOtpustil");
			PrnSigners.PersonSign3POST.Binder = new Binder(ttn, "_SignOtpustilPost");
			#endregion

			#region RS Handlers
			PrnSigners.PersonSign1.V3EV_BeforeSearch += new EventHandler(PersonSign_V3EV_BeforeSearch);
			PrnSigners.PersonSign2.V3EV_BeforeSearch += new EventHandler(PersonSign_V3EV_BeforeSearch);
			PrnSigners.PersonSign3.V3EV_BeforeSearch += new EventHandler(PersonSign_V3EV_BeforeSearch);
			PrnSigners.PersonSign4.V3EV_BeforeSearch += new EventHandler(Person_V3EV_BeforeSearch);

			PrnSigners.PersonSign1.PreRender += new EventHandler(PersonSign1_PreRender);
			PrnSigners.PersonSign2.PreRender += new EventHandler(PersonSign2_PreRender);
			PrnSigners.PersonSign3.PreRender += new EventHandler(PersonSign3_PreRender);
			PrnSigners.PersonSign4.PreRender += new EventHandler(PersonSign4_PreRender);
			#endregion

			if (postRequest)
			{
				PrnSigners.Person1Company =
					PrnSigners.Person2Company =
					PrnSigners.Person3Company = ttn._Postavschik;

				PrnSigners.Person1SignAuthority = 1;
				PrnSigners.Person2SignAuthority = 2;
			}

			PrnSigners.Person2Visible(true);
			PrnSigners.Person3Visible(true);
			PrnSigners.Person4Visible(false);
			PrnSigners.PersonsVisible();

			PrnSigners.DateWork = ttn._Date;
			#endregion

			if (!postRequest)
			{
				V2.Resources.Currency.FillItems(Currency.Items);
			}
		}


		void InitControl_Vkl2()
		{
			#region Postavschik
			PostavschikData = new V3.String();
			PostavschikData.Width = new Unit("100%");
			PostavschikData.ID = "PostavschikData";
			PostavschikData.Page = this;
			PostavschikData.Binder = new V3.Binder(ttn, "_PostavschikData");
			PostavschikData.ReadOnly = true;
			v3Controls.Add(PostavschikData.ID, PostavschikData);

			PostavschikAddress = new V3.String();
			PostavschikAddress.Width = new Unit("100%");
			PostavschikAddress.ID = "PostavschikAddress";
			PostavschikAddress.Page = this;
			PostavschikAddress.Binder = new V3.Binder(ttn, "_PostavschikAddress");
			PostavschikAddress.ReadOnly = true;
			v3Controls.Add(PostavschikAddress.ID, PostavschikAddress);

			PostavschikOKPO = new V3.String();
			PostavschikOKPO.Width = new Unit("100%");
			PostavschikOKPO.ID = "PostavschikOKPO";
			PostavschikOKPO.Page = this;
			PostavschikOKPO.Binder = new V3.Binder(ttn, "_PostavschikOKPO");
			PostavschikOKPO.ReadOnly = true;
			v3Controls.Add(PostavschikOKPO.ID, PostavschikOKPO);

			PostavschikBS = new V3.Sklad();
			PostavschikBS.CLID = 18;
			PostavschikBS.Width = new Unit("100%");
			PostavschikBS.ID = "PostavschikBS";
			PostavschikBS.Page = this;
			PostavschikBS.Binder = new V3.Binder(ttn, "_PostavschikBS");
			PostavschikBS.DataSource.Type.Add(V2.Persons.SkladType._RS);
			PostavschikBS.DataSource.Type.Add(V2.Persons.SkladType._VS);
			PostavschikBS.DataSource.Type.Add(V2.Persons.SkladType._VSTranzit);
			PostavschikBS.DataSource.Type.Enabled = PostavschikBS.DataSource.Type.Fixed = true;
			if (ttn.PostavschikBSField.IsRequired)
				PostavschikBS.Validator = new V3.RequiredValidator();
			v3Controls.Add(PostavschikBS.ID, PostavschikBS);

			PostavschikBSData = new V3.String();
			PostavschikBSData.Width = new Unit("100%");
			PostavschikBSData.ID = "PostavschikBSData";
			PostavschikBSData.Page = this;
			PostavschikBSData.Binder = new V3.Binder(ttn, "_PostavschikBSData");
			PostavschikBSData.ReadOnly = true;
			v3Controls.Add(PostavschikBSData.ID, PostavschikBSData);


			#endregion

			#region Platelschik

			PlatelschikData = new V3.String();
			PlatelschikData.Width = new Unit("100%");
			PlatelschikData.ID = "PlatelschikData";
			PlatelschikData.Page = this;
			PlatelschikData.Binder = new V3.Binder(ttn, "_PlatelschikData");
			PlatelschikData.ReadOnly = true;
			v3Controls.Add(PlatelschikData.ID, PlatelschikData);

			PlatelschikAddress = new V3.String();
			PlatelschikAddress.Width = new Unit("100%");
			PlatelschikAddress.ID = "PlatelschikAddress";
			PlatelschikAddress.Page = this;
			PlatelschikAddress.Binder = new V3.Binder(ttn, "_PlatelschikAddress");
			PlatelschikAddress.ReadOnly = true;
			v3Controls.Add(PlatelschikAddress.ID, PlatelschikAddress);

			PlatelschikOKPO = new V3.String();
			PlatelschikOKPO.Width = new Unit("100%");
			PlatelschikOKPO.ID = "PlatelschikOKPO";
			PlatelschikOKPO.Page = this;
			PlatelschikOKPO.Binder = new V3.Binder(ttn, "_PlatelschikOKPO");
			PlatelschikOKPO.ReadOnly = true;
			v3Controls.Add(PlatelschikOKPO.ID, PlatelschikOKPO);

			PlatelschikBS = new V3.Sklad();
			PlatelschikBS.Width = new Unit("100%");
			PlatelschikBS.ID = "PlatelschikBS";
			PlatelschikBS.CLID = 18;
			PlatelschikBS.Page = this;
			PlatelschikBS.Binder = new V3.Binder(ttn, "_PlatelschikBS");
			PlatelschikBS.DataSource.Type.Add(V2.Persons.SkladType._RS);
			PlatelschikBS.DataSource.Type.Add(V2.Persons.SkladType._VS);
			PlatelschikBS.DataSource.Type.Add(V2.Persons.SkladType._VSTranzit);
			PlatelschikBS.DataSource.Type.Enabled = PlatelschikBS.DataSource.Type.Fixed = true;
			if (ttn.PlatelschikBSField.IsRequired)
				PlatelschikBS.Validator = new V3.RequiredValidator();
			v3Controls.Add(PlatelschikBS.ID, PlatelschikBS);

			PlatelschikBSData = new V3.String();
			PlatelschikBSData.Width = new Unit("100%");
			PlatelschikBSData.ID = "PlatelschikBSData";
			PlatelschikBSData.Page = this;
			PlatelschikBSData.Binder = new V3.Binder(ttn, "_PlatelschikBSData");
			PlatelschikBSData.ReadOnly = true;
			v3Controls.Add(PlatelschikBSData.ID, PlatelschikBSData);


			#endregion

			#region GO
			GOPersonData = new V3.String();
			GOPersonData.Width = new Unit("100%");
			GOPersonData.ID = "GOPersonData";
			GOPersonData.Page = this;
			GOPersonData.Binder = new V3.Binder(ttn, "_GOPersonData");
			GOPersonData.ReadOnly = true;
			v3Controls.Add(GOPersonData.ID, GOPersonData);

			GOPersonOKPO = new V3.String();
			GOPersonOKPO.Width = new Unit("100%");
			GOPersonOKPO.ID = "GOPersonOKPO";
			GOPersonOKPO.Page = this;
			GOPersonOKPO.Binder = new V3.Binder(ttn, "_GOPersonOKPO");
			GOPersonOKPO.ReadOnly = true;
			v3Controls.Add(GOPersonOKPO.ID, GOPersonOKPO);

			GOPersonBS = new V3.Sklad();
			GOPersonBS.Width = new Unit("100%");
			GOPersonBS.ID = "GOPersonBS";
			GOPersonBS.Page = this;
			GOPersonBS.CLID = 18;
			GOPersonBS.Binder = new V3.Binder(ttn, "_GOPersonBS");
			GOPersonBS.DataSource.Type.Add(V2.Persons.SkladType._RS);
			GOPersonBS.DataSource.Type.Add(V2.Persons.SkladType._VS);
			GOPersonBS.DataSource.Type.Add(V2.Persons.SkladType._VSTranzit);
			GOPersonBS.DataSource.Type.Enabled = GOPersonBS.DataSource.Type.Fixed = true;
			if (ttn.GOPersonBSField.IsRequired)
				GOPersonBS.Validator = new V3.RequiredValidator();
			v3Controls.Add(GOPersonBS.ID, GOPersonBS);

			GOPersonBSData = new V3.String();
			GOPersonBSData.Width = new Unit("100%");
			GOPersonBSData.ID = "GOPersonBSData";
			GOPersonBSData.Page = this;
			GOPersonBSData.Binder = new V3.Binder(ttn, "_GOPersonBSData");
			GOPersonBSData.ReadOnly = true;
			v3Controls.Add(GOPersonBSData.ID, GOPersonBSData);

			GOPersonWesel = new V3.Select();
			GOPersonWesel.Width = new Unit("100%");
			GOPersonWesel.ID = "GOPersonWesel";
			GOPersonWesel.Page = this;
			GOPersonWesel.Binder = new V3.Binder(ttn, "_GOPersonWesel");
			GOPersonWesel.DataSource = new V3.Dso4Select.TRWesel();
			if (ttn.GOPersonWeselField.IsRequired)
				GOPersonWesel.Validator = new V3.RequiredValidator();
			v3Controls.Add(GOPersonWesel.ID, GOPersonWesel);

			GOPersonNote = new V3.String();
			GOPersonNote.Width = new Unit("100%");
			GOPersonNote.ID = "GOPersonNote";
			GOPersonNote.Page = this;
			GOPersonNote.Binder = new V3.Binder(ttn, "_GOPersonNote");
			if (ttn.GOPersonNoteField.IsRequired)
				GOPersonNote.Validator = new V3.RequiredValidator();
			v3Controls.Add(GOPersonNote.ID, GOPersonNote);

			#endregion

			#region GP

			GPPersonData = new V3.String();
			GPPersonData.Width = new Unit("100%");
			GPPersonData.ID = "GPPersonData";
			GPPersonData.Page = this;
			GPPersonData.Binder = new V3.Binder(ttn, "_GPPersonData");
			GPPersonData.ReadOnly = true;
			v3Controls.Add(GPPersonData.ID, GPPersonData);

			GPPersonOKPO = new V3.String();
			GPPersonOKPO.Width = new Unit("100%");
			GPPersonOKPO.ID = "GPPersonOKPO";
			GPPersonOKPO.Page = this;
			GPPersonOKPO.Binder = new V3.Binder(ttn, "_GPPersonOKPO");
			GPPersonOKPO.ReadOnly = true;
			v3Controls.Add(GPPersonOKPO.ID, GPPersonOKPO);

			GPPersonBS = new V3.Sklad();
			GPPersonBS.Width = new Unit("100%");
			GPPersonBS.ID = "GPPersonBS";
			GOPersonBS.CLID = 18;
			GPPersonBS.Page = this;
			GPPersonBS.Binder = new V3.Binder(ttn, "_GPPersonBS");
			GPPersonBS.DataSource.Type.Add(V2.Persons.SkladType._RS);
			GPPersonBS.DataSource.Type.Add(V2.Persons.SkladType._VS);
			GPPersonBS.DataSource.Type.Add(V2.Persons.SkladType._VSTranzit);
			GPPersonBS.DataSource.Type.Enabled = GPPersonBS.DataSource.Type.Fixed = true;
			if (ttn.GPPersonBSField.IsRequired)
				GPPersonBS.Validator = new V3.RequiredValidator();
			v3Controls.Add(GPPersonBS.ID, GPPersonBS);

			GPPersonBSData = new V3.String();
			GPPersonBSData.Width = new Unit("100%");
			GPPersonBSData.ID = "GPPersonBSData";
			GPPersonBSData.Page = this;
			GPPersonBSData.Binder = new V3.Binder(ttn, "_GPPersonBSData");
			GPPersonBSData.ReadOnly = true;
			v3Controls.Add(GPPersonBSData.ID, GPPersonBSData);

			GPPersonWesel = new V3.Select();
			GPPersonWesel.Width = new Unit("100%");
			GPPersonWesel.ID = "GPPersonWesel";
			GPPersonWesel.Page = this;
			GPPersonWesel.Binder = new V3.Binder(ttn, "_GPPersonWesel");
			GPPersonWesel.DataSource = new V3.Dso4Select.TRWesel();
			if (ttn.GPPersonWeselField.IsRequired)
				GPPersonWesel.Validator = new V3.RequiredValidator();
			v3Controls.Add(GPPersonWesel.ID, GPPersonWesel);

			GPPersonNote = new V3.String();
			GPPersonNote.Width = new Unit("100%");
			GPPersonNote.ID = "GPPersonNote";
			GPPersonNote.Page = this;
			GPPersonNote.Binder = new V3.Binder(ttn, "_GPPersonNote");
			if (ttn.GPPersonNoteField.IsRequired)
				GPPersonNote.Validator = new V3.RequiredValidator();
			v3Controls.Add(GPPersonNote.ID, GPPersonNote);

			#endregion

			#region Handlers
			PostavschikBS.PreRender += new EventHandler(PostavschikBS_PreRender);
			PostavschikBS.V3EV_BeforeSearch += new EventHandler(PostavschikBS_V3EV_BeforeSearch);
			PostavschikBS.V3EV_Changed += new V3.ChangedEventHandler(PostavschikBS_V3EV_Changed);


			PlatelschikBS.PreRender += new EventHandler(PlatelschikBS_PreRender);
			PlatelschikBS.V3EV_BeforeSearch += new EventHandler(PlatelschikBS_V3EV_BeforeSearch);
			PlatelschikBS.V3EV_Changed += new V3.ChangedEventHandler(PlatelschikBS_V3EV_Changed);


			GOPersonBS.PreRender += new EventHandler(GOPersonBS_PreRender);
			GOPersonBS.V3EV_BeforeSearch += new EventHandler(GOPersonBS_V3EV_BeforeSearch);
			GOPersonBS.V3EV_Changed += new V3.ChangedEventHandler(GOPersonBS_V3EV_Changed);

			GOPersonWesel.V3EV_Changed += new V3.ChangedEventHandler(GOPersonWesel_V3EV_Changed);
			GOPersonNote.V3EV_Changed += new V3.ChangedEventHandler(GOPersonNote_V3EV_Changed);


			GPPersonBS.PreRender += new EventHandler(GPPersonBS_PreRender);
			GPPersonBS.V3EV_BeforeSearch += new EventHandler(GPPersonBS_V3EV_BeforeSearch);
			GPPersonBS.V3EV_Changed += new V3.ChangedEventHandler(GPPersonBS_V3EV_Changed);

			GPPersonWesel.V3EV_Changed += new V3.ChangedEventHandler(GPPersonWesel_V3EV_Changed);
			GPPersonNote.V3EV_Changed += new V3.ChangedEventHandler(GPPersonNote_V3EV_Changed);
			#endregion

			#region ControlFocusOrder
			PostavschikBS.NextControl = PlatelschikBS;
			PlatelschikBS.NextControl = GOPersonWesel;
			GOPersonWesel.NextControl = GOPersonNote;
			GOPersonNote.NextControl = GOPersonBS;
			GOPersonBS.NextControl = GPPersonWesel;
			GPPersonWesel.NextControl = GPPersonNote;
			GPPersonNote.NextControl = GPPersonBS;
			GPPersonBS.NextControl = DocDescription;

			#endregion
		}

		void InitControl_Vkl3()
		{
			//Склады в позициях
			DeliverySkladFrom = new Sklad();
			DeliverySkladFrom.Width = new Unit("100%");
			DeliverySkladFrom.Page = this;
			DeliverySkladFrom.ID = "DeliverySkladFrom";
			DeliverySkladFrom.CLID = 18;
			DeliverySkladFrom.DataSource.Type.Add(V2.Persons.SkladType._SkladProduced);
			DeliverySkladFrom.DataSource.Type.Add(V2.Persons.SkladType._SkladMaterials);
			DeliverySkladFrom.DataSource.Type.Add(V2.Persons.SkladType._Sklad);
			DeliverySkladFrom.DataSource.Type.Add(V2.Persons.SkladType._Virt);
			DeliverySkladFrom.DataSource.Type.Fixed = DeliverySkladFrom.DataSource.Type.Enabled = true;
			DeliverySkladFrom.V3EV_Changed += new ChangedEventHandler(DeliverySkladFrom_V3EV_Changed);
			DeliverySkladFrom.V3EV_BeforeSearch += new EventHandler(DeliverySkladFrom_V3EV_BeforeSearch);
			DeliverySkladFrom.PreRender += new EventHandler(DeliverySkladFrom_PreRender);
			v3Controls.Add(DeliverySkladFrom.ID, DeliverySkladFrom);

			DeliverySkladTo = new Sklad();
			DeliverySkladTo.Width = new Unit("100%");
			DeliverySkladTo.Page = this;
			DeliverySkladTo.ID = "DeliverySkladTo";
			DeliverySkladTo.CLID = 18;
			DeliverySkladTo.DataSource.Type.Add(V2.Persons.SkladType._SkladProduced);
			DeliverySkladTo.DataSource.Type.Add(V2.Persons.SkladType._SkladMaterials);
			DeliverySkladTo.DataSource.Type.Add(V2.Persons.SkladType._Sklad);
			DeliverySkladTo.DataSource.Type.Add(V2.Persons.SkladType._Virt);
			DeliverySkladTo.DataSource.Type.Fixed = DeliverySkladTo.DataSource.Type.Enabled = true;
			DeliverySkladTo.V3EV_Changed += new ChangedEventHandler(DeliverySkladTo_V3EV_Changed);
			DeliverySkladTo.V3EV_BeforeSearch += new EventHandler(DeliverySkladTo_V3EV_BeforeSearch);
			DeliverySkladTo.PreRender += new EventHandler(DeliverySkladTo_PreRender);
			v3Controls.Add(DeliverySkladTo.ID, DeliverySkladTo);

			MonthResource = new Month();
			MonthResource.Width = new Unit("120px");
			MonthResource.Page = this;
			MonthResource.ID = "MonthResource";
			MonthResource.Binder = new V3.Binder(ttn, "_MonthResource");
			if (ttn.MonthResourceField.IsRequired)
				MonthResource.Validator = new V3.RequiredValidator();
			MonthResource.PreRender += new EventHandler(MonthResource_PreRender);
			v3Controls.Add(MonthResource.ID, MonthResource);

			//---------------------Контролы позиций отправок---------------------
			Delivery = new Shipment();
			Delivery.ReadOnly = true;
			Delivery.Width = new Unit("100%");
			Delivery.Page = this;
			Delivery.ID = "Delivery";
			Delivery.Validator = new V3.RequiredValidator();
			Delivery.V3EV_Changed += new ChangedEventHandler(Delivery_V3EV_Changed);
			v3Controls.Add(Delivery.ID, Delivery);

			//Ресурс
			Resource = new V3.Resource();
			Resource.ReadOnly = true;
			Resource.Width = new Unit("100%");
			Resource.Page = this;
			Resource.ID = "Resource";
			Resource.Validator = new V3.RequiredValidator();
			Resource.DataSource.Root.Fixed = Resource.DataSource.Root.Enabled = true;
			Resource.DataSource.Root.Add(int.Parse(V2.Resources.Resource._Producty));
			Resource.V3EV_Changed += new ChangedEventHandler(Resource_V3EV_Changed);
			v3Controls.Add(Resource.ID, Resource);

			// Ресурс-родитель позиций для ОАО Сланцы
			ResourceParent = new V3.Resource();
			ResourceParent.ID = "ResourceParent";
			ResourceParent.Page = this;
			if (ttn._Postavschik == Global.SlanciId)
			{
				Resource.DataSource.IsSlanciResource = true;
				Resource.PopupMaxRecords = 20;
				Resource.PopupMaxHeight = 436;

				ResourceParent.ReadOnly = true;
				ResourceParent.Width = new Unit("100%");
				ResourceParent.Validator = new V3.RequiredValidator();
				ResourceParent.DataSource.Root.Fixed = ResourceParent.DataSource.Root.Enabled = true;
				ResourceParent.DataSource.Root.Add(int.Parse(V2.Resources.Resource._Producty));
				ResourceParent.V3EV_Changed += new ChangedEventHandler(ResourceParent_V3EV_Changed);
			}
			v3Controls.Add(ResourceParent.ID, ResourceParent);

			//Количество
			Kolichestvo = new V3.Number();
			Kolichestvo.ReadOnly = true;
			Kolichestvo.Width = new Unit("100%");
			Kolichestvo.Page = this;
			Kolichestvo.MinValue = "0";
			Kolichestvo.ID = "Kolichestvo";
			Kolichestvo.Validator = new V3.RequiredValidator();
			v3Controls.Add(Kolichestvo.ID, Kolichestvo);

			//Ед. изм
			Unit = new V3.Unit();
			Unit.ReadOnly = true;
			Unit.ID = "Unit";
			Unit.Width = new Unit("100%");
			Unit.Page = this;
			Unit.Validator = new V3.RequiredValidator();
			v3Controls.Add(Unit.ID, Unit);

			//Цена без НДС
			PriceWithoutNDS = new Number();
			PriceWithoutNDS.ReadOnly = true;
			PriceWithoutNDS.ID = "PriceWithoutNDS";
			PriceWithoutNDS.Width = new Unit("100%");
			PriceWithoutNDS.Page = this;
			PriceWithoutNDS.Validator = new V3.RequiredValidator();
			v3Controls.Add(PriceWithoutNDS.ID, PriceWithoutNDS);

			//Проценты
			Percent = new StavkaNDS();
			Percent.ReadOnly = true;
			Percent.ID = "Percent";
			Percent.Width = new Unit("100%");
			Percent.Page = this;
			Percent.Validator = new V3.RequiredValidator();
			Percent.V3EV_Changed += new ChangedEventHandler(Percent_V3EV_Changed);
			v3Controls.Add(Percent.ID, Percent);

			//Сумма без НДС
			SumWithoutNDS = new Number();
			SumWithoutNDS.ReadOnly = true;
			SumWithoutNDS.ID = "SumWithoutNDS";
			SumWithoutNDS.Width = new Unit("100%");
			SumWithoutNDS.Page = this;
			SumWithoutNDS.Validator = new V3.RequiredValidator();
			v3Controls.Add(SumWithoutNDS.ID, SumWithoutNDS);

			//Сумма с НДС
			SumNDS = new Number();
			SumNDS.ReadOnly = true;
			SumNDS.ID = "SumNDS";
			SumNDS.Width = new Unit("100%");
			SumNDS.Page = this;
			SumNDS.Validator = new V3.RequiredValidator();
			v3Controls.Add(SumNDS.ID, SumNDS);

			//Всего
			SumTotal = new Number();
			SumTotal.ReadOnly = true;
			SumTotal.ID = "SumTotal";
			SumTotal.Width = new Unit("100%");
			SumTotal.Page = this;
			SumTotal.Validator = new V3.RequiredValidator();
			v3Controls.Add(SumTotal.ID, SumTotal);
		}

		void InitControl_Vkl5()
		{
			Doverennost = new V3.String();
			Doverennost.Width = new Unit("100%");
			Doverennost.ID = "Doverennost";
			Doverennost.Page = this;
			Doverennost.Binder = new V3.Binder(ttn, "_Doverennost");
			Doverennost.NextControl = Voditel;
			if (ttn.DoverennostField.IsRequired)
				Doverennost.Validator = new V3.RequiredValidator();
			v3Controls.Add(Doverennost.ID, Doverennost);

			Voditel = new V3.String();
			Voditel.Width = new Unit("100%");
			Voditel.ID = "Voditel";
			Voditel.Page = this;
			Voditel.Binder = new V3.Binder(ttn, "_Voditel");
			Voditel.NextControl = Avtomobil;
			if (ttn.VoditelField.IsRequired)
				Voditel.Validator = new V3.RequiredValidator();
			v3Controls.Add(Voditel.ID, Voditel);

			Avtomobil = new V3.String();
			Avtomobil.Width = new Unit("100%");
			Avtomobil.ID = "Avtomobil";
			Avtomobil.Page = this;
			Avtomobil.Binder = new V3.Binder(ttn, "_Avtomobil");
			Avtomobil.NextControl = AvtomobilNomer;
			if (ttn.AvtomobilField.IsRequired)
				Avtomobil.Validator = new V3.RequiredValidator();
			v3Controls.Add(Avtomobil.ID, Avtomobil);

			AvtomobilNomer = new V3.String();
			AvtomobilNomer.Width = new Unit("100%");
			AvtomobilNomer.ID = "AvtomobilNomer";
			AvtomobilNomer.Page = this;
			AvtomobilNomer.Binder = new V3.Binder(ttn, "_AvtomobilNomer");
			AvtomobilNomer.NextControl = PritsepNomer;
			if (ttn.AvtomobilNomerField.IsRequired)
				AvtomobilNomer.Validator = new V3.RequiredValidator();
			v3Controls.Add(AvtomobilNomer.ID, AvtomobilNomer);

			PritsepNomer = new V3.String();
			PritsepNomer.Width = new Unit("100%");
			PritsepNomer.ID = "PritsepNomer";
			PritsepNomer.Page = this;
			PritsepNomer.Binder = new V3.Binder(ttn, "_PritsepNomer");
			PritsepNomer.NextControl = TTNTr;
			if (ttn.PritsepNomerField.IsRequired)
				PritsepNomer.Validator = new V3.RequiredValidator();
			v3Controls.Add(PritsepNomer.ID, PritsepNomer);

			TTNTr = new V3.Doc();
			TTNTr.Width = new Unit("100%");
			TTNTr.ID = "TTNTr";
			TTNTr.Page = this;
			TTNTr.Binder = new V3.Binder(ttn, "_TTNTr");
			TTNTr.NextControl = DocDescription;
			SetBaseDocTypes(TTNTr, ttn.TTNTrField._ID);
			TTNTr.PreRender += new EventHandler(TTNTr_PreRender);
			TTNTr.V3EV_BeforeSearch += new EventHandler(TTNTr_V3EV_BeforeSearch);
			if (ttn.TTNTrField.IsRequired)
				TTNTr.Validator = new V3.RequiredValidator();
			v3Controls.Add(TTNTr.ID, TTNTr);
		}

		#endregion

		#region Interface

		void MenuClick(string _inx)
		{
			vkNumber = _inx;
			SetInitPagerValues();
			DisplayVKL(_inx);
			GenerateData(_inx);
		}

		void DisplayVKL(string _inx)
		{
			System.Text.StringBuilder sb = new System.Text.StringBuilder();
			for (int i = 1; i <= 5; i++)
				sb.AppendFormat("document.getElementById('b{0}').className='{1}'; ", i, _inx.Equals(i.ToString()) ? "mam-kvn-nav-left mam-kvn-nav-right lnk-btn" : "mam-kvn-nav-left mam-kvn-nav-right ");

			sb.AppendFormat("document.getElementById('divData').className='{0}'; ", !_inx.Equals("1") ? "divDisplayBlock" : "divDisplayNone");
			sb.AppendFormat("document.getElementById('vkl1').className='{0}'; ", _inx.Equals("1") ? "divDisplayBlock" : "divDisplayNone");

			JS.Write(sb.ToString());
			SetPagerVisible(_inx.Equals("3") | _inx.Equals("4") ? true : false);
		}

		void GenerateData(string _inx)
		{
			switch (_inx)
			{
				case "1":
					DateProvodki.SetFocus();
					if (postRequest)
					{
						V3CS_RefreshPostavschikSklad();
						V3CS_RefreshPlatelschikSklad();
						// Проверка на случай того, что на вкладке контролы стали нередактируемыми
						if (ttn._CorrectingDoc.Length > 0)
							RefreshControlsReadOnly("1");
					}
					break;
				case "2":
					RenderVkl2();
					break;
				case "3":
					RenderVkl3();
					break;
				case "4":
					RenderVkl4();
					break;
				case "5":
					RenderVkl5();
					Doverennost.SetFocus();
					break;
			}
		}

		#endregion


		#region Override
		protected override void CreateDoc(ref V2.Docs.Doc doc)
		{
			doc = ttn = new V2.Docs.SCH.Nakladnaya(EntityID.ToString());
		}

		protected override bool CopyDataFrom(string _doc)
		{
			return true;
		}
		protected override void V3_Init()
		{
			Dogovor.AdvIcons = true;

			base.V3_Init();

			if (!postRequest && !DocEditable)
				Response.Redirect("NakladnayaSigned.aspx" + Request.Url.Query, false);

			InitControl_Vkl1();
			InitControl_Vkl2();
			InitControl_Vkl3();
			InitControl_Vkl5();
			SetReadOnly();

			if (!postRequest)
			{
				if (ttn._CorrectingDoc.Length > 0 || ttn._CorrectingFlag == "1")
					ShowHideCorrectingDoc(true);

				DisplayVKL("1");
				if (Request.QueryString["vknumber"] != null && Request.QueryString["vknumber"] != "" && Request.QueryString["vknumber"] != "1")
				{
					GenerateData(Request.QueryString["vknumber"]);
					DisplayVKL(Request.QueryString["vknumber"]);
				}

				if (!ttn.Signed && !IsPrintVersion)
				{
					if (ttn.New || !IsInDocView)
						V3CS_SetFocus("DocNumber");
				}

				if (IsGuid)
					ttn.FillPositionsByGuid(Request.QueryString["shipguid"]);
			}

			SetInitValue();

			if (Session["NewAktTTN2"] != null && Session["NewAktTTN2"].Equals("1"))
			{
				if (Session["TempGUID"] != null)
					JS.Write("doSrvCmd('AddSumm');");
				else
					JS.Write("doSrvCmd('SelectVagon');");
				Session.Remove("NewAktTTN2");
			}

			if (CurrentRow.Length > 0)
			{
				pos = new V2.Docs.MRIS.Sale(CurrentRow);
				BindPosition();
			}
			else
			{
				ClearValidateCurrentPos();
			}
		}


		protected override void V3_ProcessClientCommand(string name)
		{
			switch (name)
			{
				case "AccessValidate":
					AccessValidate(ElCmd.GetAttribute("arg0"));
					break;
				case "ShowUslNabors":
					ShowUslNabors(ElCmd.GetAttribute("arg0"), ElCmd.GetAttribute("arg1"));
					break;
				case "DogovorValidate":
					DogovorValidate();
					break;
				case "EditPosition":
					EditPosition(
										 ElCmd.GetAttribute("arg0"),    //Индекс
										 ElCmd.HasAttribute("arg1") ? ElCmd.GetAttribute("arg1") : null //dialogResult
										 );
					break;
				case "EditPositionUsl":
					EditPositionUsl(
											ElCmd.GetAttribute("arg0"),     //Индекс
											ElCmd.HasAttribute("arg1") ? ElCmd.GetAttribute("arg1") : null //dialogResult
											);
					break;
				case "DeletePosition":
					DeletePosition(ElCmd.GetAttribute("arg0"));
					break;
				case "DeletePositionUsl":
					DeletePositionUsl(ElCmd.GetAttribute("arg0"));
					break;
				case "CopyPosition":
					CopyPosition(ElCmd.GetAttribute("arg0"));
					break;

				case "UpdDiv":
					RecalcRecord(ElCmd.GetAttribute("arg0"), ElCmd.GetAttribute("arg1"), ElCmd.GetAttribute("arg2"));
					break;
				case "UpdDivDelivery":
					RecalcRecord(ElCmd.GetAttribute("arg0"), ElCmd.GetAttribute("arg1"), ElCmd.GetAttribute("arg2"));
					break;
				case "UpdDivUsl":
					RecalcRecordUsl(ElCmd.GetAttribute("arg0"), ElCmd.GetAttribute("arg1"), ElCmd.GetAttribute("arg2"));
					break;
				case "DialogRecalc":
					DialogRecalc(ElCmd.GetAttribute("arg0"), ElCmd.GetAttribute("arg1"), ElCmd.GetAttribute("arg2"), ElCmd.GetAttribute("arg3"), ElCmd.GetAttribute("arg4"),
										 (ElCmd.HasAttribute("arg5") ? ElCmd.GetAttribute("arg5") : null) //dialogResult
										 );
					break;
				case "DialogRecalcUsl":
					DialogRecalcUsl(ElCmd.GetAttribute("arg0"), ElCmd.GetAttribute("arg1"), ElCmd.GetAttribute("arg2"), ElCmd.GetAttribute("arg3"), ElCmd.GetAttribute("arg4"),
											(ElCmd.HasAttribute("arg5") ? ElCmd.GetAttribute("arg5") : null) //dialogResult
											);
					break;
				case "GetUsl":
					GetUsl(ElCmd.GetAttribute("arg0"), ElCmd.HasAttribute("arg1") ? ElCmd.GetAttribute("arg1") : null);
					break;
				case "GetContact":
					GetContact(ElCmd.GetAttribute("arg0"), ElCmd.GetAttribute("arg1"), ElCmd.HasAttribute("arg2") ? ElCmd.GetAttribute("arg2") : null);
					break;

				case "MenuClick":
					MenuClick(ElCmd.GetAttribute("arg0"));
					break;
				case "DistribSale":
					DistribSale(ElCmd.GetAttribute("arg0"), ElCmd.HasAttribute("arg1") ? ElCmd.GetAttribute("arg1") : null);
					break;
				case "DistribUsl":
					DistribUsl(ElCmd.GetAttribute("arg0"), ElCmd.HasAttribute("arg1") ? ElCmd.GetAttribute("arg1") : null);
					break;
				case "ShowResource":
					//this.FullSaleVisible = ElCmd.GetAttribute("arg0")=="0";
					this.SelectedView = int.Parse(ElCmd.GetAttribute("arg0"));
					RenderVkl3();
					V3CS_RefreshItogo();
					break;
				case "NewRow":
					NewRow();
					break;
				case "EditPosDelivery":
					CurrentRow = ElCmd.GetAttribute("arg0");
					EditPositionDelivery();
					break;
				case "CancelPos":
					CancelPosition();
					break;
				case "ApplyPos":
					SavePositionDelivery();
					break;
				case "DelRow":
					DeletePosition(ElCmd.GetAttribute("arg0"));
					break;
				case "SelectVagon":
					SelectVagon(ElCmd.HasAttribute("arg0") ? ElCmd.GetAttribute("arg0") : null);
					break;
				case "AddSumm":
					AddSumm(ElCmd.GetAttribute("arg0"), ElCmd.HasAttribute("arg1") ? ElCmd.GetAttribute("arg1") : null,
								 IsGuid ? Request.QueryString["shipguid"] : ElCmd.HasAttribute("arg2") ? ElCmd.GetAttribute("arg2") : null);
					break;
				case "ChangeField":
					ChangeField(ElCmd.GetAttribute("arg0"), ElCmd.GetAttribute("arg1"), ElCmd.GetAttribute("arg2"));
					break;
				case "RollbackField":
					RollbackField(ElCmd.GetAttribute("arg0"), ElCmd.GetAttribute("arg1"));
					break;
				case "Save":
					IsSignRequest = "";
					base.V3_ProcessClientCommand(name);
					break;
				case "AddSign":
					IsSignRequest = ElCmd.GetAttribute("arg0");
					base.V3_ProcessClientCommand(name);
					break;
				case "DialogUpdateMRIS":
					DialogUpdateMRIS(ElCmd.GetAttribute("arg0"), ElCmd.GetAttribute("arg1"));
					break;
				case "flagCorrecting_Uncheck":
					flagCorrecting_Uncheck();
					break;
				case "ShowHideCorrectingDoc":
					ShowHideCorrectingDoc(ElCmd.GetAttribute("arg0").Equals("1"));
					break;
				case "CorrectingDoc_InfoClear":
					CorrectingDoc_InfoClear(ElCmd.GetAttribute("arg0"));
					break;
				case "CorrectingDoc_InfoSet":
					CorrectingDoc_InfoSet();
					break;
				default:
					base.V3_ProcessClientCommand(name);
					break;
			}
		}


		protected override void OnAfterSave()
		{
			if (ttn._ID.Length > 0 && ttn.ID != 0 && AccessId != 0)
			{

				SqlCommand cm = null;
				SqlConnection cn = null;

				try
				{
					cn = new SqlConnection(Kesco.Lib.Web.Config.Settings.DS_Biznes);
					cm = new SqlCommand(@"UPDATE Счета_Tbl SET КодДокумента=@idDoc WHERE КодСчета=@idSch");
					cm.Parameters.Add("@idDoc", ttn.ID);
					cm.Parameters.Add("@idSch", AccessId);
					cm.Connection = cn;
					cm.Connection.Open();
					cm.ExecuteNonQuery();
				}
				catch (Exception ex)
				{
					Kesco.Lib.Log.Logger.WriteEx(new Kesco.Lib.Log.DetailedException(ex.Message, ex, cm));
				}
				finally
				{
					if (cm != null && cm.Connection.State == ConnectionState.Open)
						cm.Connection.Close();
				}
			}
		}


		protected override void DocPage_V3EV_Closing(object sender, EventArgs e)
		{
			if (Request.QueryString["shipguid"] != null)
				V2.Docs.Doc.ClearDeliveryTemporary(Request.QueryString["shipguid"]);

			base.DocPage_V3EV_Closing(sender, e);
		}


		bool posEditing = false;
		protected void CheckPositions(Hashtable ht)
		{
			if (ttn.MrisSaleField.IsRequired && ttn._MrisSales.Length == 0)
			{
				ht.Add("X0", new V3.OnCheckNotification("Не указано ни одного продукта.", true));
				RenderVkl3();
				return;
			}

			//Склады
			V2.Docs.MRIS.Sale[] sales = ttn.MrisSales;

			if (sales.Length > 0)
			{
				V2.Persons.Sklad2 sPost = null;
				V2.Persons.Sklad2 sPl = null;

				GetSklads(ref sPost, ref sPl);
				//Склад поставщика
				if ((sPost == null) && (ttn._Postavschik.Length > 0 && !ttn.Postavschik.Unavailable && ttn.Postavschik.HasBProject))
				{
					ht.Add("X0", new V3.OnCheckNotification("Не указан склад поставщика.", true));
					RenderVkl3();
				}

				//Склад плательщика
				if ((sPl == null) && (ttn._Platelschik.Length > 0 && !ttn.Platelschik.Unavailable && ttn.Platelschik.HasBProject))
				{
					ht.Add("X1", new V3.OnCheckNotification("Не указан склад плательщика.", true));
					RenderVkl3();
				}
			}

			if (ttn.UslField.IsRequired && ttn._Usls.Length == 0)
			{
				ht.Add("X0", new V3.OnCheckNotification("Не указано ни одной услуги.", true));
				RenderVkl4();
				return;
			}

			System.Collections.Specialized.StringCollection col = Kesco.Lib.Web.ConvertExtention.Convert.Str2Collection(ttn._Usls);
			V2.Docs.USL.FactUsl sl = null;
			for (int i = 0; i < col.Count; i++)
			{
				sl = new V2.Docs.USL.FactUsl(col[i]);
				if (sl == null)
					continue;

				if (sl._Agent1.Equals("1") && sl._Nabors.Length == 0)
				{
					ht.Add("X1", new V3.OnCheckNotification("Не возможно перевыставить услугу " + sl._ResourceRus + " без наборов.", true));
					RenderVkl4();
					break;
				}
			}
		}


		protected override void CheckBeforeSave(Hashtable ht)
		{
			base.CheckBeforeSave(ht);
			CheckRequiredData(ht);
			CheckPositionsBeforeSave(ht);

			CheckGOGPBeforeSave(ht);
		}

		private void CheckRequiredData(Hashtable ht)
		{
			if (ttn._Date.Length == 0)
			{
				ht.Add("X0", new V3.OnCheckNotification("Не указана дата накладной.", true));
				DocDate.SetFocus();
				return;
			}

			if (flagCorrecting.Value == "1")
			{
				if (ttn._CorrectingDoc.Length == 0)
				{
					ht.Add("X0", new V3.OnCheckNotification(MSG_НеУказанКорректируемый, true));
					CorrectingDoc.SetFocus();
					return;
				}
			}
			else if (ttn._CorrectingDoc.Length > 0)
				CorrectingDoc.Value = "";

			if (ttn.DateProvodkiField.IsRequired && ttn._DateProvodki.Length == 0)
			{
				ht.Add("X0", new V3.OnCheckNotification("Не указана дата проводки накладной.", true));
				MenuClick("1");
				DateProvodki.SetFocus();
				return;
			}

			if (ttn._Date.Length > 0 && ttn._DateProvodki.Length > 0 && ttn.Date > ttn.DateProvodki)
			{
				ht.Add("X0", new V3.OnCheckNotification("Дата проводки не может быть меньше даты документа.", true));
				DocDate.SetFocus();
				return;
			}

			bool UE;
			CheckFieldDogovorUE(out UE);

			if (!UE)
			{
				if (ttn.CurrencyField.IsRequired && ttn._Currency.Length == 0)
				{
					ht.Add("X0", new V3.OnCheckNotification("Не указана валюта накладной.", true));
					MenuClick("1");
					Currency.SetFocus();
					return;
				}
			}
			//Поставщик
			if (ttn.PostavschikField.IsRequired && ttn._Postavschik.Length == 0)
			{
				ht.Add("X0", new V3.OnCheckNotification("Не указан поставщик.", true));
				MenuClick("1");
				Postavschik.SetFocus();
				return;
			}
			if (ttn.PostavschikDataField.IsRequired && ttn._PostavschikData.Length == 0)
			{
				ht.Add("X0", new V3.OnCheckNotification("Не указаны реквизиты поставщика.", true));
				MenuClick("2");
				return;
			}
			if (ttn.PostavschikAddressField.IsRequired && ttn._PostavschikAddress.Length == 0)
			{
				ht.Add("X0", new V3.OnCheckNotification("Не указан адрес поставщика.", true));
				MenuClick("2");
				return;
			}

			if (ttn.PostavschikOKPOField.IsRequired && ttn._PostavschikOKPO.Length == 0)
			{
				ht.Add("X0", new V3.OnCheckNotification("Не указан ОКПО поставщика.", true));
				MenuClick("2");
				return;
			}
			if (ttn.PostavschikBSField.IsRequired && ttn._PostavschikBS.Length == 0)
			{
				ht.Add("X0", new V3.OnCheckNotification("Не указан расчетный счет поставщика.", true));
				MenuClick("2");
				PostavschikBS.SetFocus();
				return;
			}

			if (ttn.PostavschikBSDataField.IsRequired && ttn._PostavschikBSData.Length == 0)
			{
				ht.Add("X0", new V3.OnCheckNotification("Не указаны банковские реквизиты поставщика.", true));
				MenuClick("2");
				return;
			}


			if (ttn.SignSupervisorField.IsRequired && ttn._SignSupervisor.Length == 0)
			{
				ht.Add("X0", new V3.OnCheckNotification("Не указан руководитель поставщика.", true));
				MenuClick("2");
				PrnSigners.PersonSign1.SetFocus();
				return;
			}
			if (ttn.SignBuhgalterField.IsRequired && ttn._SignBuhgalter.Length == 0)
			{
				ht.Add("X0", new V3.OnCheckNotification("Не указан бухгалтер поставщика.", true));
				MenuClick("2");
				PrnSigners.PersonSign2.SetFocus();
				return;
			}

			//Плательщик
			if (ttn.PlatelschikField.IsRequired && ttn._Platelschik.Length == 0)
			{
				ht.Add("X0", new V3.OnCheckNotification("Не указан плательщик.", true));
				MenuClick("1");
				Platelschik.SetFocus();
				return;
			}
			if (ttn.PlatelschikDataField.IsRequired && ttn._PlatelschikData.Length == 0)
			{
				ht.Add("X0", new V3.OnCheckNotification("Не указаны реквизиты плательщика.", true));
				MenuClick("2");
				return;
			}
			if (ttn.PlatelschikAddressField.IsRequired && ttn._PlatelschikAddress.Length == 0)
			{
				ht.Add("X0", new V3.OnCheckNotification("Не указан адрес плательщика.", true));
				MenuClick("2");
				return;
			}
			if (ttn.PlatelschikOKPOField.IsRequired && ttn._PlatelschikOKPO.Length == 0)
			{
				ht.Add("X0", new V3.OnCheckNotification("Не указан ОКПО плательщика.", true));
				MenuClick("2");
				return;
			}
			if (ttn.PlatelschikBSField.IsRequired && ttn._PlatelschikBS.Length == 0)
			{
				ht.Add("X0", new V3.OnCheckNotification("Не указан расчетный счет плательщика.", true));
				MenuClick("2");
				PlatelschikBS.SetFocus();
				return;
			}
			else if (ttn._Platelschik.Length > 0 && !ttn.Platelschik.Unavailable)
			{
				if (ttn.Platelschik._Type == "1" && ttn._PlatelschikBS.Length == 0 && PlatelschikBSRequired)
				{
					ht.Add("X0", new V3.OnCheckNotification("Не указан расчетный счет плательщика.", true));
					MenuClick("2");
					PlatelschikBS.SetFocus();
					return;
				}
			}
			if (ttn.PlatelschikBSDataField.IsRequired && ttn._PlatelschikBSData.Length == 0)
			{
				ht.Add("X0", new V3.OnCheckNotification("Не указаны банковские реквизиты плательщика.", true));
				MenuClick("2");
				return;
			}

			SetKursAndScale(); //Получение курса и кратности по дате документа

			//ГО
			if (ttn.GOPersonField.IsRequired && ttn._GOPerson.Length == 0)
			{
				ht.Add("X0", new V3.OnCheckNotification("Не указан грузоотправитель.", true));
				MenuClick("1");
				GOPerson.SetFocus();
				return;
			}

			if (ttn.GOPersonWeselField.IsRequired && ttn._GOPersonWesel.Length == 0)
			{
				ht.Add("X0", new V3.OnCheckNotification("Не указан пункт отправления.", true));
				MenuClick("2");
				GOPersonWesel.SetFocus();
				return;
			}
			if (ttn.GOPersonNoteField.IsRequired && ttn._GOPersonNote.Length == 0)
			{
				ht.Add("X0", new V3.OnCheckNotification("Не указаны отметки грузоотпрвителя.", true));
				MenuClick("2");
				GOPersonNote.SetFocus();
				return;
			}

			if (ttn.GOPersonDataField.IsRequired && ttn._GOPersonData.Length == 0)
			{
				ht.Add("X0", new V3.OnCheckNotification("Не указаны реквизиты грузоотправителя.", true));
				MenuClick("2");
				return;
			}
			if (ttn.GOPersonOKPOField.IsRequired && ttn._GOPersonOKPO.Length == 0)
			{
				ht.Add("X0", new V3.OnCheckNotification("Не указан ОКПО грузоотправителя.", true));
				MenuClick("2");
				return;
			}
			if (ttn.GOPersonBSField.IsRequired && ttn._GOPersonBS.Length == 0)
			{
				ht.Add("X0", new V3.OnCheckNotification("Не указан расчетный счет грузоотправителя.", true));
				MenuClick("2");
				GOPersonBS.SetFocus();
				return;
			}
			if (ttn.GOPersonBSDataField.IsRequired && ttn._GOPersonBSData.Length == 0)
			{
				ht.Add("X0", new V3.OnCheckNotification("Не указаны банковские реквизиты грузоотправителя.", true));
				MenuClick("2");
				return;
			}

			//ГП
			if (ttn.GPPersonField.IsRequired && ttn._GPPerson.Length == 0)
			{
				ht.Add("X0", new V3.OnCheckNotification("Не указан грузополучатель.", true));
				MenuClick("1");
				GPPerson.SetFocus();
				return;
			}

			if (ttn.GPPersonWeselField.IsRequired && ttn._GPPersonWesel.Length == 0)
			{
				ht.Add("X0", new V3.OnCheckNotification("Не указан пункт назначения.", true));
				MenuClick("2");
				GPPersonWesel.SetFocus();
				return;
			}
			if (ttn.GPPersonNoteField.IsRequired && ttn._GPPersonNote.Length == 0)
			{
				ht.Add("X0", new V3.OnCheckNotification("Не указаны отметки грузополучателя.", true));
				MenuClick("2");
				GPPersonNote.SetFocus();
				return;
			}

			if (ttn.GPPersonDataField.IsRequired && ttn._GPPersonData.Length == 0)
			{
				ht.Add("X0", new V3.OnCheckNotification("Не указаны реквизиты грузополучателя.", true));
				MenuClick("2");
				return;
			}
			if (ttn.GPPersonOKPOField.IsRequired && ttn._GPPersonOKPO.Length == 0)
			{
				ht.Add("X0", new V3.OnCheckNotification("Не указан ОКПО грузополучателя.", true));
				MenuClick("2");
				return;
			}
			if (ttn.GPPersonBSField.IsRequired && ttn._GPPersonBS.Length == 0)
			{
				ht.Add("X0", new V3.OnCheckNotification("Не указан расчетный счет грузополучателя.", true));
				MenuClick("2");
				GPPersonBS.SetFocus();
				return;
			}
			if (ttn.GPPersonBSDataField.IsRequired && ttn._GPPersonBSData.Length == 0)
			{
				ht.Add("X0", new V3.OnCheckNotification("Не указаны банковские реквизиты грузополучателя.", true));
				MenuClick("2");
				return;
			}

			if (ttn.PrimechanieField.IsRequired && ttn._Primechanie.Length == 0)
			{
				ht.Add("X0", new V3.OnCheckNotification("Не указано примечание.", true));
				MenuClick("1");
				Primechanie.SetFocus();
				return;
			}


			if (ttn.PrilozhenieField.IsRequired && ttn._Prilozhenie.Length == 0)
			{
				ht.Add("X0", new V3.OnCheckNotification("Не заполнено поле '" + ttn.PrilozhenieField.Name + "'", true));
				MenuClick("1");
				Prilozhenie.SetFocus();
				return;
			}

			if (ttn.DogovorField.IsRequired && ttn._Dogovor.Length == 0)
			{
				ht.Add("X0", new V3.OnCheckNotification("Не заполнено поле '" + ttn.DogovorField.Name + "'", true));
				MenuClick("1");
				Dogovor.SetFocus();
				return;
			}

			if (ttn._Dogovor.Length > 0)
			{
				if (ttn.Dogovor.Unavailable)
				{
					ht.Add("X0", new V3.OnCheckNotification("Документ #" + ttn._Dogovor + " не доступен.", true));
					MenuClick("1");
					return;
				}

				if (ttn.Dogovor._Type.Length > 0 && ttn.Dogovor.Type.ChildOf(Kesco.Lib.Web.DocTypes.DocType._Dogovor))
				{
					V2.Docs.Dogovora.Prilozhenie prl = null;
					if (ttn.Dogovor._VidVzaimoraschetov.Equals("0")) // по договору
					{

						for (int i = 0; i < ttn.Dogovor.Prilozheniya.Length; i++)
						{
							if (ttn.Dogovor.Prilozheniya[i].Unavailable)
							{
								ht.Add("X0", new V3.OnCheckNotification("Нет прямого доступа к договору, невозможно проверить приложения.", true));
								MenuClick("1");
								return;
							}

							if (ttn.Dogovor.Prilozheniya[i].DataUnavailable)
							{
								ht.Add("X0", new V3.OnCheckNotification("Невозможно проверить приложение #" + ttn.Dogovor.Prilozheniya[i]._ID + ", отсутствует эл.форма.", true));
								MenuClick("1");
								return;
							}

							if (ttn.Dogovor.Prilozheniya[i].GetValidAtStatus(ttn._Date.Length > 0 ? ttn.Date : DateTime.Today).Equals(V2.ValidAtStatuses.Valid))
							{
								if (prl == null)
									prl = ttn.Dogovor.Prilozheniya[i];
								else
								{
									ht.Add("X0", new V3.OnCheckNotification("На дату " + (ttn._Date.Length > 0 ? ttn.Date.ToString("dd.MM.yy г.") : DateTime.Today.ToString("dd.MM.yy г.")) + " действует более одного приложения к договору.", true));
									MenuClick("1");
									return;
								}
							}
						}
					}
					else if (ttn.Dogovor._VidVzaimoraschetov.Equals("1")) //по приложению
					{
						if (ttn._Prilozhenie.Length > 0)
						{
							if (ttn.Prilozhenie.Unavailable)
							{
								ht.Add("X0", new V3.OnCheckNotification("Документ #" + ttn._Prilozhenie + " не доступен.", true));
								MenuClick("1");
								return;
							}
							if (ttn.Prilozhenie.DataUnavailable)
							{
								ht.Add("X0", new V3.OnCheckNotification("Документ #" + ttn._Prilozhenie + " не имеет эл. формы.", true));
								MenuClick("1");
								return;
							}
						}
						else
						{
							ht.Add("X0", new V3.OnCheckNotification("Необходимо указать приложение, т.к. в договоре указано: детализация взаиморасчетов - «по приложению»", true));
							MenuClick("1");
							return;
						}
					}
				}
			}

			if (!posEditing)
				CheckPositions(ht);
		}


		private void CheckPositionsBeforeSave(Hashtable ht)
		{

			if (ttn._MrisSales.Length == 0)
				return;
			bool fl = false;

			foreach (V2.Docs.MRIS.Sale pos in ttn.MrisSales)
			{
				if (pos._Resource.Length == 0)
				{
					ht.Add(pos._ID, new V3.OnCheckNotification("В позициях накладной не указан ресурс", true));
					fl = true;
					break;
				}
				if (pos._ResourceRus.Length == 0)
				{
					ht.Add(pos._ID, new V3.OnCheckNotification("В позициях накладной не указано название ресурса", true));
					fl = true;
					break;
				}
				if (pos._CostOutNDS.Length == 0)
				{
					ht.Add(pos._ID, new V3.OnCheckNotification("В позициях накладной не указана цена без ндс", true));
					fl = true;
					break;
				}
				if (pos._StavkaNDS.Length == 0)
				{
					ht.Add(pos._ID, new V3.OnCheckNotification("В позициях накладной не указана ставка ндс", true));
					fl = true;
					break;
				}
				if (pos._SummaOutNDS.Length == 0)
				{
					ht.Add(pos._ID, new V3.OnCheckNotification("В позициях накладной не указана сумма без ндс", true));
					fl = true;
					break;
				}
				if (pos._SummaNDS.Length == 0)
				{
					ht.Add(pos._ID, new V3.OnCheckNotification("В позициях накладной не указана сумма ндс", true));
					fl = true;
					break;
				}
				if (pos._Vsego.Length == 0)
				{
					ht.Add(pos._ID, new V3.OnCheckNotification("В позициях накладной не указана общая сумма по позиции", true));
					fl = true;
					break;
				}
			}

			if (fl)
				MenuClick("3");
		}


		/// <summary>
		/// проверка табличной части по ГО/ГП и транспортным узлам
		/// </summary>
		private void CheckGOGPBeforeSave(Hashtable ht)
		{
			if (ht.Count == 0 && mrisAction == "" && !ttn.New && ttn._MrisSales.Length > 0)
			{
				StringCollection validMRIS = ttn.GetLinkedMRISIds(ttn._GOPerson, ttn._GPPerson, ttn._GOPersonWesel, ttn._GPPersonWesel);
				StringCollection currentMRIS = Kesco.Lib.Web.ConvertExtention.Convert.Str2Collection(ttn._MrisSales);
				StringCollection mris = new StringCollection();
				bool valid = true;

				foreach (string move in currentMRIS)
					if ((move.Length > 0 && move.StartsWith("-")) || (move == CurrentRow))
					{
						V2.Docs.MRIS.Sale m;
						if (move == CurrentRow)
							m = pos;
						else
							m = new Sale(move);

						// текущая редактируемая позиция
						if (m != null && !m.Unavailable && m._Delivery.Length > 0 && m.IsPropModified("shipment"))
							if (!ttn.CheckDeliveryByPersons(m._Delivery, ttn._GOPerson, ttn._GPPerson, ttn._GOPersonWesel, ttn._GPPersonWesel))
								m.RestoreProp("shipment");

						mris.Add(move);
					}
					else if (validMRIS.Contains(move))
						mris.Add(move);
					else
						valid = false;

				if (!valid)
				{
					ht.Add("X0", new OnCheckNotification(resx.GetString("_Msg_ДвиженияГОГП"), true, true));
					DialogUpdateMRIS(null, Kesco.Lib.Web.ConvertExtention.Convert.Collection2Str(mris));
				}
			}
		}


		protected override void RefreshView()
		{
			base.RefreshView();
			Postavschik_InfoSet();
			Postavschik.RefreshRequired = true;
			PostavschikBS_InfoSet();
			PostavschikBS.RefreshRequired = true;

			Platelschik_InfoSet();
			Platelschik.RefreshRequired = true;
			PlatelschikBS_InfoSet();
			PlatelschikBS.RefreshRequired = true;

			Dogovor.RefreshRequired = true;
			Prilozhenie.RefreshRequired = true;

			GOPerson_InfoSet();
			GOPerson.RefreshRequired = true;
			GOPersonBS_InfoSet();
			GOPersonBS.RefreshRequired = true;

			GPPerson_InfoSet();
			GPPerson.RefreshRequired = true;
			GPPersonBS_InfoSet();
			GPPersonBS.RefreshRequired = true;


			V3CS_RefreshButtonValidateDogovor();
			V3CS_RefreshItogo();
		}


		protected override void RemoveBaseDoc(string _document, string _field)
		{
			base.RemoveBaseDoc(_document, _field);
			if (_field.Equals(ttn.SchetPredField._ID))
			{
				RemovePlatezhkiBySchet(_document);
				V3CS_RefreshSchetPredData();
			}
		}


		protected override void RefreshViewBaseDocs()
		{
			base.RefreshViewBaseDocs();

			V3CS_RefreshSchetPredData();
			V3CS_RefreshPlatezhkiData();

			V3CS_RefreshBillOfLadingData();
		}


		protected override void V3_LoadState()
		{
			base.V3_LoadState();
			naborIn = El.GetAttribute("naborIn");
			naborOut = El.GetAttribute("naborOut");
			vkNumber = El.GetAttribute("vkNumber");
		}

		protected override void V3_SaveState()
		{
			base.V3_SaveState();
			El.SetAttribute("naborIn", naborIn);
			El.SetAttribute("naborOut", naborOut);
			El.SetAttribute("vkNumber", vkNumber);
		}


		#endregion


		#region Recalc
		#region MrisSale
		void RecalcRecord(string _id, string _field, string _val)
		{
			V2.Docs.MRIS.Sale sl = new V2.Docs.MRIS.Sale(_id);
			sl.LongLiver = true;

			try
			{
				decimal val = Kesco.Lib.Web.ConvertExtention.Convert.Str2Decimal(_val);
			}
			catch (Exception ex)
			{
				V3CS_Alert(ex.Message);
				RenderVkl3();
				V3CS_SetFocus(sl._ID + _field);
				return;
			}

			if (_field.Equals(ttn._nfKolichestvo))
				RecalcKolichestvo(sl, _val);
			else if (_field.Equals(ttn._nfCostOutNDS))
				RecalcCostOutNDS(sl, _val);
			else if (_field.Equals(ttn._nfSummaOutNDS))
				RecalcSummaOutNDS(sl, _val);
			else if (_field.Equals(ttn._nfSummaNDS))
				RecalcSummaNDS(sl, _val);
			else if (_field.Equals(ttn._nfVsego))
				RecalcVsego(sl, _val);
		}


		void RecalcKolichestvo(V2.Docs.MRIS.Sale sl, string _val)
		{
			string _oldVal = sl._Kolichestvo;
			int scale = (sl._Resource.Length > 0 ? sl.Resource.GetScale4Unit(sl._Unit, 3) : 3);

			sl._Kolichestvo = Kesco.Lib.Web.ConvertExtention.Convert.Decimal2Str(Kesco.Lib.Web.ConvertExtention.Convert.Str2Decimal(_val), scale);
			sl.Recalc(this, _oldVal, "3", ttn._nfKolichestvo, "0", sl.Resource.GetScale4Unit(sl._Unit, 0));
			SavePosition(sl._ID);
			V3CS_SetFocus(sl._ID + ttn._nfCostOutNDS);
		}


		void RecalcCostOutNDS(V2.Docs.MRIS.Sale sl, string _val)
		{
			string _oldVal = sl._CostOutNDS;
			sl._CostOutNDS = Kesco.Lib.Web.ConvertExtention.Convert.Decimal2Str(Kesco.Lib.Web.ConvertExtention.Convert.Str2Decimal(_val), ttn.CurrencyScale);
			sl.Recalc(this, _oldVal, "2", ttn._nfCostOutNDS, "0", 2);
			SavePosition(sl._ID);
			V3CS_SetFocus(sl._ID + ttn._nfSummaOutNDS);
		}

		void RecalcSummaOutNDS(V2.Docs.MRIS.Sale sl, string _val)
		{
			string _oldVal = sl._SummaOutNDS;
			sl._SummaOutNDS = Kesco.Lib.Web.ConvertExtention.Convert.Decimal2Str(Kesco.Lib.Web.ConvertExtention.Convert.Str2Decimal(_val), ttn.CurrencyScale);
			DialogRecalc(sl._ID, _oldVal, "4", ttn._nfSummaOutNDS, sl._ID + ttn._nfSummaNDS, null);
		}

		void RecalcSummaNDS(V2.Docs.MRIS.Sale sl, string _val)
		{
			string _oldVal = sl._SummaNDS;
			sl._SummaNDS = Kesco.Lib.Web.ConvertExtention.Convert.Decimal2Str(Kesco.Lib.Web.ConvertExtention.Convert.Str2Decimal(_val), ttn.CurrencyScale);
			DialogRecalc(sl._ID, _oldVal, "5", ttn._nfSummaNDS, sl._ID + ttn._nfVsego, null);
		}

		void RecalcVsego(V2.Docs.MRIS.Sale sl, string _val)
		{
			string _oldVal = sl._Vsego;
			sl._Vsego = Kesco.Lib.Web.ConvertExtention.Convert.Decimal2Str(Kesco.Lib.Web.ConvertExtention.Convert.Str2Decimal(_val), ttn.CurrencyScale);
			DialogRecalc(sl._ID, _oldVal, "8", ttn._nfVsego, sl._ID + ttn._nfKolichestvo, null);
		}


		void DialogRecalc(string _id, string oldValue, string inx, string name, string _nextControl, string dialogResult)
		{
			if (dialogResult == null)
			{
				JS.Write("doSrvCmdAsync('DialogRecalc','{0}','{1}','{2}','{3}','{4}',Kesco.windowShowModalDialog('DialogRecalc.aspx',null,{5}));",
					_id,
					oldValue,
					inx,
					name,
					_nextControl,
					AddJSArg(new V3.DialogWindowFeatures(420, 190, false, false).ToString()));
				return;
			}

			if (dialogResult != null)
			{
				V2.Docs.MRIS.Sale sl = new V2.Docs.MRIS.Sale(_id);
				sl.LongLiver = true;
				sl.Recalc(this, oldValue, inx, name, dialogResult, 2);
				SavePosition(sl._ID);
				ClearPositionPointer();
				V3CS_SetFocus(_nextControl);
			}
		}

		#endregion

		#region Usl
		void RecalcRecordUsl(string _id, string _field, string _val)
		{
			V2.Docs.USL.FactUsl sl = new V2.Docs.USL.FactUsl(_id);
			sl.LongLiver = true;

			try
			{
				decimal val = Decimal.Parse(_val);
			}
			catch (Exception ex)
			{
				V3CS_Alert(ex.Message);
				RenderVkl3();
				V3CS_SetFocus(sl._ID + _field);
				return;
			}

			if (_field.Equals(ttn._nfKolichestvo))
				RecalcKolichestvoUsl(sl, _val);
			else if (_field.Equals(ttn._nfCostOutNDS))
				RecalcCostOutNDSUsl(sl, _val);
			else if (_field.Equals(ttn._nfSummaOutNDS))
				RecalcSummaOutNDSUsl(sl, _val);
			else if (_field.Equals(ttn._nfSummaNDS))
				RecalcSummaNDSUsl(sl, _val);
			else if (_field.Equals(ttn._nfVsego))
				RecalcVsegoUsl(sl, _val);
		}


		void RecalcKolichestvoUsl(V2.Docs.USL.FactUsl sl, string _val)
		{
			string _oldVal = sl._Kolichestvo;
			int scale = (sl._Resource.Length > 0 ? sl.Resource.GetScale4Unit(sl._Unit, 3) : 3);

			sl._Kolichestvo = Kesco.Lib.Web.ConvertExtention.Convert.Decimal2Str(Kesco.Lib.Web.ConvertExtention.Convert.Str2Decimal(_val), scale);
			sl.Recalc(this, _oldVal, "3", ttn._nfKolichestvo, "0", sl.Resource.GetScale4Unit(sl._Unit, 0));
			SavePositionUsl(sl._ID);
			V3CS_SetFocus(sl._ID + ttn._nfCostOutNDS);
		}


		void RecalcCostOutNDSUsl(V2.Docs.USL.FactUsl sl, string _val)
		{
			string _oldVal = sl._CostOutNDS;
			sl._CostOutNDS = Kesco.Lib.Web.ConvertExtention.Convert.Decimal2Str(Kesco.Lib.Web.ConvertExtention.Convert.Str2Decimal(_val), ttn.CurrencyScale);
			sl.Recalc(this, _oldVal, "2", ttn._nfCostOutNDS, "0", 2);
			SavePositionUsl(sl._ID);
			V3CS_SetFocus(sl._ID + ttn._nfSummaOutNDS);
		}

		void RecalcSummaOutNDSUsl(V2.Docs.USL.FactUsl sl, string _val)
		{
			string _oldVal = sl._SummaOutNDS;
			sl._SummaOutNDS = Kesco.Lib.Web.ConvertExtention.Convert.Decimal2Str(Kesco.Lib.Web.ConvertExtention.Convert.Str2Decimal(_val), ttn.CurrencyScale);
			DialogRecalcUsl(sl._ID, _oldVal, "4", ttn._nfSummaOutNDS, sl._ID + ttn._nfSummaNDS, null);
		}

		void RecalcSummaNDSUsl(V2.Docs.USL.FactUsl sl, string _val)
		{
			string _oldVal = sl._SummaNDS;
			sl._SummaNDS = Kesco.Lib.Web.ConvertExtention.Convert.Decimal2Str(Kesco.Lib.Web.ConvertExtention.Convert.Str2Decimal(_val), ttn.CurrencyScale);
			DialogRecalcUsl(sl._ID, _oldVal, "5", ttn._nfSummaNDS, sl._ID + ttn._nfVsego, null);
		}

		void RecalcVsegoUsl(V2.Docs.USL.FactUsl sl, string _val)
		{
			string _oldVal = sl._Vsego;
			sl._Vsego = Kesco.Lib.Web.ConvertExtention.Convert.Decimal2Str(Kesco.Lib.Web.ConvertExtention.Convert.Str2Decimal(_val), ttn.CurrencyScale);
			DialogRecalcUsl(sl._ID, _oldVal, "8", ttn._nfVsego, sl._ID + ttn._nfKolichestvo, null);
		}


		void DialogRecalcUsl(string _id, string oldValue, string inx, string name, string _nextControl, string dialogResult)
		{
			if (dialogResult == null)
			{
				JS.Write("doSrvCmdAsync('DialogRecalcUsl','{0}','{1}','{2}','{3}','{4}',Kesco.windowShowModalDialog('DialogRecalc.aspx',null,{5}));",
					_id,
					oldValue,
					inx,
					name,
					_nextControl,
					AddJSArg(new V3.DialogWindowFeatures(420, 190, false, false).ToString()));
				return;
			}

			if (dialogResult != null)
			{
				V2.Docs.USL.FactUsl sl = new V2.Docs.USL.FactUsl(_id);
				sl.LongLiver = true;
				sl.Recalc(this, oldValue, inx, name, dialogResult, 2);
				SavePositionUsl(sl._ID);
				V3CS_SetFocus(_nextControl);
			}
		}


		private void DialogUpdateMRIS(string dialogResult, string validMRIS)
		{
			if (dialogResult == null)
			{
				JS.Write(@"
var res = Kesco.windowShowModalDialog('DialogUpdateTP.aspx',null,{0});
if( res != '' ) doSrvCmd('DialogUpdateMRIS', res, '{1}');",
					AddJSArg(new V3.DialogWindowFeatures(420, 190, false, false).ToString()), validMRIS);
			}
			else if (dialogResult == "update")
			{
				// Приведение табличной части в соответствие документу
				mrisAction = "update";
				ttn._MrisSales = validMRIS;
				if (IsSignRequest == "")
					Save();
				else
					AddSign(IsSignRequest);
				IsSignRequest = "";
			}
			else if (dialogResult == "ignore")
			{
				// Сохранение табличной части несмотря на несоответствие
				mrisAction = "ignore";
				if (IsSignRequest == "")
					Save();
				else
					AddSign(IsSignRequest);
				IsSignRequest = "";
			}
			mrisAction = "";
		}

		#endregion

		#endregion

		#region Handlers

		protected void Person_V3EV_BeforeSearch(object sender, EventArgs e)
		{
			if (sender is V3.Person)
				SetPersonRestrictions((V3.Person)sender, ttn._Date);
		}

		protected bool PlatelschikBSRequired
		{
			get
			{
				if (ttn._Platelschik.Equals(ttn._Postavschik))
					return false;
				if (ttn._Platelschik.Length > 0 && ttn.Platelschik._Area.Length > 0 && !V2.Corporate.Area.CustomsUnion.Contains(ttn.Platelschik._Area))
					return false;

				return
					!(ttn._Postavschik.Length == 0 ||
					ttn.Postavschik.Unavailable ||
					!(ttn.Postavschik.NotRusResident || ttn.Postavschik.NotRusResidentPredstavitel) ||
					ttn.Postavschik._Type.Equals(V2.PersonType._Natural));
			}
		}

		private void DateDoc_V3EV_Changed(V3.KescoControl sender, V3.ChangedEventArgs e)
		{
			if (ttn._Date.Length > 0 && ttn._DateProvodki.Length == 0)
			{
				ttn._DateProvodki = ttn._Date;
				Currency.SetFocus();
			}
			ttn._Kurs = "";
			Postavschik.RefreshRequired = Platelschik.RefreshRequired = GOPerson.RefreshRequired = GPPerson.RefreshRequired =
				PrnSigners.PersonSign1.RefreshRequired = PrnSigners.PersonSign2.RefreshRequired = PrnSigners.PersonSign3.RefreshRequired = PrnSigners.PersonSign4.RefreshRequired = true;

			Dogovor.RefreshRequired = Prilozhenie.RefreshRequired = Akkred.RefreshRequired = CorrectingDoc.RefreshRequired = TTNTr.RefreshRequired = ZvkB.RefreshRequired = true;
			V3CS_RefreshSchetPredData();
			V3CS_RefreshPlatezhkiData();
			V3CS_RefreshBillOfLadingData();

			DateProvodki.RefreshRequired = true;
			ttn.USL_ClearNabors();

			PrnSigners.DateWork = ttn._Date;
			PrnSigners.UpdateSignersPosts();

		}


		#region Корректируемый документ

		private void flagCorrecting_V3EV_Changed(V3.KescoControl sender, V3.ChangedEventArgs e)
		{
			if (SequelFakturaExists())
			{
				flagCorrecting.Value = flagCorrecting.Value.Equals("1") ? "0" : "1";
				V3CS_Alert(MSG_НевозможноПриФактуре);
				return;
			}

			if (!flagCorrecting.Checked && ttn._CorrectingDoc.Length > 0)
			{
				System.Text.StringBuilder sb = new System.Text.StringBuilder();
				sb.Append(MSG_Attention);
				sb.Append(MSG_ConfirmUnlinkCorrected);

				JS.Write("if (confirm({0})) doSrvCmd('flagCorrecting_Uncheck'); else doSrvCmd('ShowHideCorrectingDoc', 1);", AddJSArg(sb.ToString()));
				return;
			}

			ShowHideCorrectingDoc(flagCorrecting.Value.Equals("1"));
		}

		private void flagCorrecting_Uncheck()
		{
			ShowHideCorrectingDoc(false);
			ttn._CorrectingDoc = "";

			SetReadOnly();
			RefreshControlsReadOnly(vkNumber);
			if (vkNumber == "3")
				RenderVkl3();
		}

		private void ShowHideCorrectingDoc(bool show)
		{
			JS.Write("document.getElementById('tdCorrectingDoc').style.display='{0}';", show ? "block" : "none");
			if (show)
			{
				flagCorrecting.Value = "1";
				CorrectingDoc.Validator = new RequiredValidator();
				CorrectingDoc.RefreshRequired = true;
			}
			else
				CorrectingDoc.Validator = null;
		}


		private void CorrectingDoc_PreRender(object sender, EventArgs e)
		{
			ValidateBaseDocDate(CorrectingDoc, ttn.CorrectingDoc);
		}

		private void CorrectingDoc_V3EV_BeforeSearch(object sender, EventArgs e)
		{
			CorrectingDoc.DataSource.Person.Clear();
			if (ttn._Postavschik.Length > 0)
				CorrectingDoc.DataSource.Person.Add(int.Parse(ttn._Postavschik));
			if (ttn._Platelschik.Length > 0)
				CorrectingDoc.DataSource.Person.Add(int.Parse(ttn._Platelschik));
			CorrectingDoc.DataSource.Person.Fixed = CorrectingDoc.DataSource.Person.Enabled = (CorrectingDoc.DataSource.Person.Count > 0);

			CorrectingDoc.DataSource.LinkedDoc.Clear();
			if (ttn._Dogovor.Length > 0)
				CorrectingDoc.DataSource.LinkedDoc.Add(Dogovor.ValueInt);
			CorrectingDoc.DataSource.LinkedDoc.Fixed = CorrectingDoc.DataSource.LinkedDoc.Enabled = (CorrectingDoc.DataSource.LinkedDoc.Count > 0);
		}

		private void CorrectingDoc_V3EV_Changed(V3.KescoControl sender, V3.ChangedEventArgs e)
		{
			if (SequelFakturaExists())
			{
				CorrectingDoc_InfoClear(e.OldValue);
				V3CS_Alert(MSG_НевозможноПриФактуре);
				return;
			}

			System.Text.StringBuilder sb = new System.Text.StringBuilder();
			sb.Append(MSG_Attention);
			if (e.NewValue.Length > 0)
			{
				// Проверка того, что выбранный документ уже откорректирован. В этом случае предлагается заменить документ на вытекающую из него корректирующую ТТН
				V2.Docs.SCH.Nakladnaya correctingNakl = new V2.Docs.SCH.Nakladnaya(e.NewValue);
				StringCollection col = Kesco.Lib.Web.ConvertExtention.Convert.Str2Collection(correctingNakl._GetSequelDocs(ttn.CorrectingDocField._ID));
				if (col.Count > 1)
				{
					V3CS_Alert(MSG_Больше1Корректирующего);
					CorrectingDoc_InfoClear(e.OldValue);
				}
				else if (col.Count == 1 && col[0] != ttn._ID)
				{
					string original = CorrectingDoc.ValueText;
					do
					{
						ttn._CorrectingDoc = col[0];
						correctingNakl = new V2.Docs.SCH.Nakladnaya(col[0]);
						col = Kesco.Lib.Web.ConvertExtention.Convert.Str2Collection(correctingNakl._GetSequelDocs(ttn.CorrectingDocField._ID));
					} while (col.Count >= 1 && col[0] != ttn._ID);

					sb.Append(string.Format(MSG_DocAlreadyCorrected, original, CorrectingDoc.ValueText));
					sb.Append(MSG_LastDocAsCorrected);
				}
				else
					sb.Append(string.Format(MSG_ChosenCorrected, CorrectingDoc.ValueText));

				sb.Append(MSG_DataMergedWithCorrected);
			}
			else
			{
				sb.Append(MSG_ConfirmUnlinkCorrected);
			}
			JS.Write("if (confirm({1})) doSrvCmd('CorrectingDoc_InfoSet'); else doSrvCmd('CorrectingDoc_InfoClear',{0});", AddJSArg(e.OldValue), AddJSArg(sb.ToString()));
		}

		/// <summary>
		/// Возврат старого значения корректируемого документа
		/// </summary>
		/// <param name="oldValue">Id старого документа (или "")</param>
		private void CorrectingDoc_InfoClear(string oldValue)
		{
			ttn._CorrectingDoc = oldValue;
			CorrectingDoc.Validator = new RequiredValidator();
		}

		/// <summary>
		/// Действия, выполняемые после изменения значения корректируемого документа
		/// </summary>
		private void CorrectingDoc_InfoSet()
		{
			if (ttn._CorrectingDoc.Length > 0)
			{
				string sDate = ttn._Date;
				SetTTNDataBy_TTN(ttn.CorrectingDoc, true);
				ttn._Date = ttn._DateProvodki = sDate;
			}
			else
			{
				CorrectingDoc.Validator = new RequiredValidator();
				CorrectingDoc.RefreshRequired = true;
			}

			SetReadOnly();
			RefreshControlsReadOnly(vkNumber);
			if (vkNumber == "3")
				RenderVkl3();
		}


		/// <summary>
		/// Проверка наличия вытекающего из ТТН счета-фактуры
		/// </summary>
		/// <returns>true - из реализации вытекает счет-фактура; false - нету</returns>
		private bool SequelFakturaExists()
		{
			ttn.LoadSequelDocs();
			return ttn._GetSequelDocs("791").Length > 0;
		}

		#endregion

		#region VKL1

		private void DateProvodki_PreRender(object sender, EventArgs e)
		{
			if (ttn._DateProvodki.Length > 0 && ttn._Date.Length > 0 && ttn.DateProvodki < ttn.Date)
				DateProvodki.Ntf.Add(resx.GetString("_Msg_ДатаПроводки"));
		}

		private void DateProvodki_V3EV_Changed(V3.KescoControl sender, V3.ChangedEventArgs e)
		{
		}


		private void Currency_PreRender(object sender, EventArgs e)
		{
			bool UE;
			CheckFieldDogovorUE(out UE);

			if (!UE && ttn._Currency.Length == 0)
				Currency.BackColor = V3.KescoControl.EmergencyColor;
		}
		private void Currency_V3EV_Changed(V3.KescoControl sender, V3.ChangedEventArgs e)
		{
			PostavschikBS_InfoClear();
			PostavschikBS_InfoSet();
			PlatelschikBS_InfoClear();
			PlatelschikBS_InfoSet();
			Dogovor.RefreshRequired = true;
			Prilozhenie.RefreshRequired = true;
		}


		private void Postavschik_PreRender(object sender, EventArgs e)
		{
			if (ttn._Postavschik.Length == 0)
			{
				Postavschik.ValueText = "";
				return;
			}

			string ntf = ttn.PreRender_Postavschik();
			if (ntf.Length > 0)
				Postavschik.Ntf.Add(ntf);

			if (ttn.Postavschik.Unavailable)
				Postavschik.ValueText = "#" + ttn._Postavschik;
		}

		private void Postavschik_V3EV_Changed(V3.KescoControl sender, V3.ChangedEventArgs e)
		{
			if (e.OldValue.Equals(e.NewValue))
				return;
			ttn._Postavschik = e.NewValue;

			if (ttn._Persons.Length > 0 && ttn._Platelschik.Length == 0)
			{
				System.Collections.Specialized.StringCollection personDocs = Kesco.Lib.Web.ConvertExtention.Convert.Str2Collection(ttn._Persons);
				if (personDocs.Count == 2)
				{
					ChangeWeakSwap(0, personDocs);
					Postavschik_Changed();
					return;
				}
			} //проставляем второе лицо по документу
			if (ttn._Postavschik.Equals(ttn._Platelschik) && ttn._Postavschik.Length > 0)
			{
				SwapFullInfo(0, e.OldValue);
				SetDocSigners();
				return;
			} // меняем местами лиц

			Postavschik_Changed();
			if (ttn._Dogovor.Length == 0)
				Dogovor.TryFindSingleValue();
		}

		void Postavschik_Changed()
		{
			Postavschik_InfoClear();
			Postavschik_InfoSet();
		}
		void Postavschik_InfoClear()
		{
			ttn._PostavschikBS = "";
			ttn._PostavschikBSData = "";
			ttn._PostavschikData = "";
			ttn._PostavschikAddress = "";
			ttn._PostavschikOKPO = "";
			//ttn._PostavschikSklad="";
			if (ttn._Prilozhenie.Length > 0 && ttn.Prilozhenie.GetPersonIndex(ttn._Postavschik) == -1)
			{
				ttn._Prilozhenie = "";
			}
			if (ttn._Dogovor.Length > 0 && ttn.Dogovor.GetPersonIndex(ttn._Postavschik) == -1)
			{
				ttn._DogovorText = "";
				ttn._Dogovor = "";
			}

			StringCollection col = Kesco.Lib.Web.ConvertExtention.Convert.Str2Collection(ttn._SchetPred);
			for (int i = col.Count - 1; i >= 0; i--)
			{
				Doc d = new Doc(col[i]);
				if (!d.Unavailable && d.GetPersonIndex(ttn._Postavschik) == -1)
					col.RemoveAt(i);
			}
			ttn._SchetPred = Kesco.Lib.Web.ConvertExtention.Convert.Collection2Str(col);

			col = Kesco.Lib.Web.ConvertExtention.Convert.Str2Collection(ttn._Platezhki);
			for (int i = col.Count - 1; i >= 0; i--)
			{
				Doc d = new Doc(col[i]);
				if (!d.Unavailable && d.GetPersonIndex(ttn._Postavschik) == -1)
					col.RemoveAt(i);
			}
			ttn._Platezhki = Kesco.Lib.Web.ConvertExtention.Convert.Collection2Str(col);
		}

		void Postavschik_InfoSet()
		{
			ttn.USL_ClearAgent1();
			ttn.USL_ClearNabors();
			Postavschik_ClearSklad();
			//if(postRequest)	{V3CS_RefreshSales(); V3CS_RefreshUsls();V3CS_RefreshItogo();}

			SetDocSigners();
			if (ttn._Postavschik.Length == 0)
				return;
			V2.Person p = ttn.Postavschik;
			if (p.Unavailable)
				return;
			if (ttn._PostavschikOKPO.Length == 0)
				ttn._PostavschikOKPO = p._Okpo;

			if (ttn._PostavschikBS.Length == 0)
				PostavschikBS.TryFindSingleValue();
			if (ttn._Dogovor.Length == 0)
				Dogovor.TryFindSingleValue();

			V2.Person.Card crd = p.GetCard(ttn._Date.Length == 0 ? DateTime.Today : ttn.Date);
			if (crd == null)
				return;
			if (ttn._PostavschikData.Length == 0)
				ttn._PostavschikData = crd.NameRus.Length > 0 ? crd.NameRus : crd.NameLat;
			if (ttn._PostavschikAddress.Length == 0)
				ttn._PostavschikAddress = ((crd._Address.Length == 0) ? crd._AddressLat : crd._Address);

			TryFindGOGP();
		}


		private void Platelschik_PreRender(object sender, EventArgs e)
		{
			if (ttn._Platelschik.Length == 0)
			{
				Platelschik.ValueText = "";
				return;
			}

			string ntf = ttn.PreRender_Platelschik();
			if (ntf.Length > 0)
				Platelschik.Ntf.Add(ntf);

			if (ttn.Platelschik.Unavailable)
				Platelschik.ValueText = "#" + ttn._Platelschik;
		}

		private void Platelschik_V3EV_Changed(V3.KescoControl sender, V3.ChangedEventArgs e)
		{
			if (e.OldValue.Equals(e.NewValue))
				return;
			ttn._Platelschik = e.NewValue;


			if (!PlatelschikBSRequired)
				PlatelschikBS.Validator = PlatelschikBSData.Validator = null;

			if (ttn._Persons.Length > 0 && ttn._Postavschik.Length == 0)
			{
				System.Collections.Specialized.StringCollection personDocs = Kesco.Lib.Web.ConvertExtention.Convert.Str2Collection(ttn._Persons);
				if (personDocs.Count == 2)
				{
					ChangeWeakSwap(1, personDocs);
					Platelschik_Changed();
					return;
				}
			}       //проставляем второе лицо по документу

			if (ttn._Postavschik.Equals(ttn._Platelschik) && ttn._Platelschik.Length > 0)
			{
				SwapFullInfo(1, e.OldValue);
				SetDocSigners();
				return;
			} // меняем местами лиц
			Platelschik_Changed();

			if (ttn._Dogovor.Length == 0)
				Dogovor.TryFindSingleValue();
		}

		void Platelschik_Changed()
		{
			Platelschik_InfoClear();
			Platelschik_InfoSet();
		}
		void Platelschik_InfoClear()
		{
			ttn._PlatelschikBS = "";
			ttn._PlatelschikBSData = "";
			ttn._PlatelschikData = "";
			ttn._PlatelschikAddress = "";
			ttn._PlatelschikOKPO = "";
			//ttn._PlatelschikSklad="";

			if (ttn._Prilozhenie.Length > 0 && ttn.Prilozhenie.GetPersonIndex(ttn._Platelschik) == -1)
			{
				ttn._Prilozhenie = "";
			}
			if (ttn._Dogovor.Length > 0 && ttn.Dogovor.GetPersonIndex(ttn._Platelschik) == -1)
			{
				ttn._DogovorText = "";
				ttn._Dogovor = "";
			}
			;

			StringCollection col = Kesco.Lib.Web.ConvertExtention.Convert.Str2Collection(ttn._SchetPred);
			for (int i = col.Count - 1; i >= 0; i--)
			{
				Doc d = new Doc(col[i]);
				if (!d.Unavailable && d.GetPersonIndex(ttn._Platelschik) == -1)
					col.RemoveAt(i);
			}
			ttn._SchetPred = Kesco.Lib.Web.ConvertExtention.Convert.Collection2Str(col);

			col = Kesco.Lib.Web.ConvertExtention.Convert.Str2Collection(ttn._Platezhki);
			for (int i = col.Count - 1; i >= 0; i--)
			{
				Doc d = new Doc(col[i]);
				if (!d.Unavailable && d.GetPersonIndex(ttn._Platelschik) == -1)
					col.RemoveAt(i);
			}
			ttn._Platezhki = Kesco.Lib.Web.ConvertExtention.Convert.Collection2Str(col);
		}


		void Platelschik_InfoSet()
		{
			ttn.USL_ClearAgent2();
			Platelschik_ClearSklad();
			//if(postRequest) {V3CS_RefreshSales();V3CS_RefreshUsls();V3CS_RefreshItogo();}


			if (ttn._Platelschik.Length == 0)
				return;
			V2.Person p = ttn.Platelschik;
			if (p.Unavailable)
				return;
			if (ttn._PlatelschikOKPO.Length == 0)
				ttn._PlatelschikOKPO = p._Okpo;

			if (ttn._PlatelschikBS.Length == 0)
				PlatelschikBS.TryFindSingleValue();
			if (ttn._Dogovor.Length == 0)
				Dogovor.TryFindSingleValue();

			V2.Person.Card crd = p.GetCard(ttn._Date.Length == 0 ? DateTime.Today : ttn.Date);
			if (crd == null)
				return;
			if (ttn._PlatelschikData.Length == 0)
				ttn._PlatelschikData = crd.NameRus.Length > 0 ? crd.NameRus : crd.NameLat;
			if (ttn._PlatelschikAddress.Length == 0)
				ttn._PlatelschikAddress = ((crd._Address.Length == 0) ? crd._AddressLat : crd._Address);

			TryFindGOGP();
		}


		#region Подписанты

		private void PersonSign_V3EV_BeforeSearch(object sender, EventArgs e)
		{
			if (sender is V3.Person)
			{
				V3.Person control = (V3.Person)sender;
				SetPersonRestrictions(control, ttn._Date);

				control.DataSource.Link.Clear();
				control.DataSource.Link._Value = ttn._Postavschik;
				control.DataSource.Link.Type = V2.Persons.PersonLinkTypes.Работники;
				control.DataSource.Link.Enabled = control.DataSource.Link.Fixed = (ttn._Postavschik.Length > 0);
			}
		}

		private void PersonSign1_PreRender(object sender, EventArgs e)
		{
			PersonSign_PreRender(PrnSigners.PersonSign1);
		}

		private void PersonSign2_PreRender(object sender, EventArgs e)
		{
			PersonSign_PreRender(PrnSigners.PersonSign2);
		}

		private void PersonSign3_PreRender(object sender, EventArgs e)
		{
			PersonSign_PreRender(PrnSigners.PersonSign3);
		}

		private void PersonSign4_PreRender(object sender, EventArgs e)
		{
			PersonSign_PreRender(PrnSigners.PersonSign4);
		}

		private void PersonSign_PreRender(V3.Person control)
		{
			SetPersonValidAtNtf(control, control.Value, ttn._Date);
		}

		#endregion


		private void GOPerson_PreRender(object sender, EventArgs e)
		{
			if (ttn._GOPerson.Length == 0)
			{
				GOPerson.ValueText = "";
				return;
			}

			string ntf = ttn.PreRender_GOPerson();
			if (ntf.Length > 0)
				GOPerson.Ntf.Add(ntf);

			if (ttn.GOPerson.Unavailable)
				GOPerson.ValueText = "#" + ttn._GOPerson;
		}

		private void GOPerson_V3EV_Changed(V3.KescoControl sender, V3.ChangedEventArgs e)
		{
			RenderJSConfirmOnChange("goPerson", ttn.GOPersonField.ToString(), e);
		}

		void GOPerson_InfoClear()
		{
			ttn._GOPersonBS = "";
			ttn._GOPersonBSData = "";
			ttn._GOPersonData = "";
			//ttn._GOPersonWesel="";
			ttn._GOPersonNote = "";
			ttn._GOPersonOKPO = "";
		}

		void GOPerson_InfoSet()
		{
			if (ttn._GOPerson.Length == 0)
				return;
			V2.Person p = ttn.GOPerson;
			if (p.Unavailable)
				return;
			SetGOPersonData();

			if (ttn._GOPersonOKPO.Length == 0)
				ttn._GOPersonOKPO = p._Okpo;
			if (ttn._GOPersonBS.Length == 0)
				GOPersonBS.TryFindSingleValue();
		}


		private void GPPerson_PreRender(object sender, EventArgs e)
		{
			if (ttn._GPPerson.Length == 0)
			{
				GPPerson.ValueText = "";
				return;
			}

			string ntf = ttn.PreRender_GPPerson();
			if (ntf.Length > 0)
				GPPerson.Ntf.Add(ntf);

			if (ttn.GPPerson.Unavailable)
				GPPerson.ValueText = "#" + ttn._GPPerson;
		}

		private void GPPerson_V3EV_Changed(V3.KescoControl sender, V3.ChangedEventArgs e)
		{
			RenderJSConfirmOnChange("gpPerson", ttn.GPPersonField.ToString(), e);
		}

		void GPPerson_InfoClear()
		{
			ttn._GPPersonBS = "";
			ttn._GPPersonBSData = "";
			ttn._GPPersonData = "";
			//ttn._GPPersonWesel="";
			ttn._GPPersonNote = "";
			ttn._GPPersonOKPO = "";
		}

		void GPPerson_InfoSet()
		{
			if (ttn._GPPerson.Length == 0)
				return;
			V2.Person p = ttn.GPPerson;
			if (p.Unavailable)
				return;

			if (ttn._GPPersonOKPO.Length == 0)
				ttn._GPPersonOKPO = p._Okpo;
			if (ttn._GPPersonBS.Length == 0)
				GPPersonBS.TryFindSingleValue();
			SetGPPersonData();
		}


		private void Dogovor_PreRender(object sender, EventArgs e)
		{
			if (ttn._Dogovor.Length == 0)
			{
				Dogovor.ValueText = "";
				return;
			}

			string ntf = ttn.PreRender_Dogovor();
			if (ntf.Length > 0)
				Dogovor.Ntf.Add(ntf);

			if (ttn.Dogovor.Unavailable)
				Dogovor.ValueText = "#" + ttn._Dogovor;
		}

		private void Dogovor_V3EV_BeforeSearch(object sender, EventArgs e)
		{
			Dogovor.DataSource.Person.Clear();
			if (ttn._Postavschik.Length > 0)
				Dogovor.DataSource.Person.Add(int.Parse(ttn._Postavschik));
			if (ttn._Platelschik.Length > 0)
				Dogovor.DataSource.Person.Add(int.Parse(ttn._Platelschik));

			Dogovor.DataSource.Person.Fixed = Dogovor.DataSource.Person.Enabled = (Dogovor.DataSource.Person.Count > 0);

			Dogovor.DataSource.LinkedDoc.Clear();
			if (ttn._Prilozhenie.Length > 0)
				Dogovor.DataSource.LinkedDoc.Add(Prilozhenie.ValueInt);
			Dogovor.DataSource.LinkedDoc.Fixed = Dogovor.DataSource.LinkedDoc.Enabled = (Dogovor.DataSource.LinkedDoc.Count > 0);

		}
		private void Dogovor_V3EV_Changed(V3.KescoControl sender, V3.ChangedEventArgs e)
		{
			if (e.OldValue.Equals(e.NewValue))
				return;

			ttn._Dogovor = e.NewValue;
			Dogovor_InfoClear();
			Dogovor_InfoSet();
		}

		void Dogovor_InfoClear()
		{
			ttn._DogovorText = "";
			ttn._Kurs = "";

			if (ttn._Prilozhenie.Length > 0)
			{
				ttn._Prilozhenie = "";
				Prilozhenie.RefreshRequired = true;
			}
		}

		void Dogovor_InfoSet()
		{
			V3CS_RefreshDogovorKurator();
			if (ttn._Dogovor.Length > 0)
			{
				V2.Docs.Dogovora.Dogovor d = ttn.Dogovor;
				if (d.Unavailable)
					return;

				ttn._DogovorText = d.FullName;
				if (ttn._Prilozhenie.Length == 0)
				{
					//V2.Docs.Dogovora.Dogovor dA=ttn.Dogovor.GetActual(Kesco.Lib.Web.ConvertExtention.Convert.Str2DateTime(ttn._Date,DateTime.Today));
					//if (!dA._ID.Equals(d._ID))ttn._Prilozhenie = dA._ID;
					Prilozhenie.TryFindSingleValue();
					if (ttn._Prilozhenie.Length != 0 && !ttn.Prilozhenie.DataUnavailable)
					{
						Prilozhenie_InfoSet();
						Prilozhenie.RefreshRequired = true;
						return;
					}
				}


				if (!d.DataUnavailable)
				{
					//устанавливаем параметры, если они не установлены
					if (ttn._Postavschik.Length == 0)
					{
						ttn._Postavschik = (ttn._Platelschik.Equals(d._Person1)) ? d._Person2 : d._Person1;
						Postavschik_InfoSet();
					}
					if (ttn._PostavschikBS.Length == 0)
					{
						ttn._PostavschikBS = (ttn._Platelschik.Equals(d._Person1)) ? d._Sklad2 : d._Sklad1;
						PostavschikBS_InfoSet();
					}


					if (ttn._Platelschik.Length == 0)
					{
						ttn._Platelschik = (ttn._Postavschik.Equals(d._Person2)) ? d._Person1 : d._Person2;
						Platelschik_InfoSet();
					}
					if (ttn._PlatelschikBS.Length == 0)
					{
						ttn._PlatelschikBS = (ttn._Postavschik.Equals(d._Person2)) ? d._Sklad1 : d._Sklad2;
						PlatelschikBS_InfoSet();
					}

					if (ttn._Currency.Length == 0)
						ttn._Currency = ttn.Dogovor._Valyuta;
				}


				Postavschik.RefreshRequired = true;
				PostavschikBS.RefreshRequired = true;
				Platelschik.RefreshRequired = true;
				PlatelschikBS.RefreshRequired = true;
				Prilozhenie.RefreshRequired = true;

				Currency.RefreshRequired = true;

				TryFindGOGP();
			}
		}


		private void Prilozhenie_PreRender(object sender, EventArgs e)
		{
			if (ttn._Dogovor.Length > 0 && !ttn.Dogovor.Unavailable && !ttn.Dogovor.DataUnavailable)
				if (ttn.Dogovor._VidVzaimoraschetov.Equals("1") && ttn._Prilozhenie.Length == 0)
					if (ttn._Prilozhenie.Length == 0)
						Prilozhenie.BackColor = V3.KescoControl.EmergencyColor;

			if (ttn._Prilozhenie.Length == 0)
			{
				Prilozhenie.ValueText = "";
				return;
			}

			string ntf = ttn.PreRender_Prilozhenie();
			if (ntf.Length > 0)
				Prilozhenie.Ntf.Add(ntf);

			if (ttn.Prilozhenie.Unavailable)
				Prilozhenie.ValueText = "#" + ttn._Prilozhenie;
		}

		private void Prilozhenie_V3EV_BeforeSearch(object sender, EventArgs e)
		{
			Prilozhenie.DataSource.Person.Clear();
			if (ttn._Postavschik.Length > 0)
				Prilozhenie.DataSource.Person.Add(int.Parse(ttn._Postavschik));
			if (ttn._Platelschik.Length > 0)
				Prilozhenie.DataSource.Person.Add(int.Parse(ttn._Platelschik));
			Prilozhenie.DataSource.Person.Fixed = Prilozhenie.DataSource.Person.Enabled = (Prilozhenie.DataSource.Person.Count > 0);

			Prilozhenie.DataSource.LinkedDoc.Clear();
			if (ttn._Dogovor.Length > 0)
				Prilozhenie.DataSource.LinkedDoc.Add(Dogovor.ValueInt);
			Prilozhenie.DataSource.LinkedDoc.Fixed = Prilozhenie.DataSource.LinkedDoc.Enabled = (Prilozhenie.DataSource.LinkedDoc.Count > 0);
		}

		private void Prilozhenie_V3EV_Changed(V3.KescoControl sender, V3.ChangedEventArgs e)
		{
			if (e.OldValue.Equals(e.NewValue))
				return;
			ttn._Prilozhenie = e.NewValue;
			Prilozhenie_InfoSet();
		}

		void Prilozhenie_InfoSet()
		{
			if (ttn._Prilozhenie.Length > 0)
			{
				V2.Docs.Dogovora.Prilozhenie p = ttn.Prilozhenie;
				if (!p.Unavailable && !p.DataUnavailable)
				{
					//устанавливаем параметры, если они не установлены
					if (ttn._Postavschik.Length == 0)
					{
						ttn._Postavschik = p._Person1;
						Postavschik_InfoSet();
						ttn._PostavschikBS = p._Sklad1;
						PostavschikBS_InfoSet();
					}
					if (ttn._Platelschik.Length == 0)
					{
						ttn._Platelschik = p._Person2;
						Platelschik_InfoSet();
						ttn._PlatelschikBS = p._Sklad2;
						PlatelschikBS_InfoSet();
					}
				}
				if (ttn._Dogovor.Length == 0)
					Dogovor.TryFindSingleValue();

				Dogovor.RefreshRequired = true;
				Postavschik.RefreshRequired = true;
				PostavschikBS.RefreshRequired = true;
				Platelschik.RefreshRequired = true;
				PlatelschikBS.RefreshRequired = true;

				Currency.RefreshRequired = true;
			}
		}


		/// <summary>
		/// Получение ГО, ГП из последней накладной с такими же поставщиком, плательщиком и договором
		/// </summary>
		private void TryFindGOGP()
		{
			if (ttn._Postavschik.Length > 0 && ttn._Platelschik.Length > 0 && ttn._Dogovor.Length > 0 && (ttn._GOPerson.Length == 0 || ttn._GPPerson.Length == 0))
			{
				DataTable dt = new DataTable();
				Kesco.Lib.Web.DataObjectModel.Env.Docs.Find(@"
SELECT TOP 1 КодЛица3, КодЛица4
FROM vwДокументыДокументыДанные (nolock)
	INNER JOIN vwСвязиДокументов ON vwСвязиДокументов.КодДокументаВытекающего = vwДокументыДокументыДанные.КодДокумента
WHERE КодТипаДокумента = " + Kesco.Lib.Web.DocTypes.DocType._TTN + @"
	AND КодПоляДокумента = 707
	AND КодЛица1 = " + ttn._Postavschik + @"
	AND КодЛица2 = " + ttn._Platelschik + @"
	AND КодДокументаОснования = " + ttn._Dogovor + @"
ORDER BY vwДокументыДокументыДанные.Изменено DESC", dt);

				if (dt.Rows.Count > 0)
				{
					if (ttn._GOPerson.Length == 0)
					{
						ttn._GOPerson = dt.Rows[0]["КодЛица3"].ToString();
						GOPerson_InfoClear();
						GOPerson_InfoSet();
					}
					if (ttn._GPPerson.Length == 0)
					{
						ttn._GPPerson = dt.Rows[0]["КодЛица4"].ToString();
						GPPerson_InfoClear();
						GPPerson_InfoSet();
					}
				}
			}
		}


		private void ZvkB_PreRender(object sender, EventArgs e)
		{
			if (ttn._ZvkB.Length == 0)
			{
				ZvkB.ValueText = "";
				return;
			}

			string ntf = ttn.PreRender_BaseDoc(ttn.ZvkB);
			if (ntf.Length > 0)
				ZvkB.Ntf.Add(ntf);
		}


		private void ZvkB_V3EV_BeforeSearch(object sender, EventArgs e)
		{
			ZvkB.DataSource.Person.Clear();
			if (ttn._Postavschik.Length > 0)
				ZvkB.DataSource.Person.Add(int.Parse(ttn._Postavschik));
			if (ttn._Platelschik.Length > 0)
				ZvkB.DataSource.Person.Add(int.Parse(ttn._Platelschik));

			ZvkB.DataSource.Person.Fixed = ZvkB.DataSource.Person.Enabled = (ZvkB.DataSource.Person.Count > 0);

			ZvkB.DataSource.LinkedDoc.Clear();
			if (ttn._Dogovor.Length > 0)
				ZvkB.DataSource.LinkedDoc.Add(int.Parse(ttn._Dogovor));
			ZvkB.DataSource.LinkedDoc.Fixed = ZvkB.DataSource.LinkedDoc.Enabled = (ZvkB.DataSource.LinkedDoc.Count > 0);
		}


		private void ZvkB_V3EV_Changed(V3.KescoControl sender, V3.ChangedEventArgs e)
		{
			if (e.OldValue.Equals(e.NewValue))
				return;
			ttn._ZvkB = e.NewValue;
		}


		private void Akkred_PreRender(object sender, EventArgs e)
		{
			ValidateBaseDocDate(Akkred, ttn.Akkred);
		}

		private void Akkred_V3EV_BeforeSearch(object sender, EventArgs e)
		{
			Akkred.DataSource.Person.Clear();
			if (ttn._Postavschik.Length > 0)
				Akkred.DataSource.Person.Add(int.Parse(ttn._Postavschik));
			if (ttn._Platelschik.Length > 0)
				Akkred.DataSource.Person.Add(int.Parse(ttn._Platelschik));
			Akkred.DataSource.Person.Enabled = (Akkred.DataSource.Person.Count > 0);
		}

		private void BillOfLading_V3EV_BeforeSearch(object sender, EventArgs e)
		{
			BillOfLading.DataSource.Person.Clear();
			if (ttn._Postavschik.Length > 0)
				BillOfLading.DataSource.Person.Add(int.Parse(ttn._Postavschik));
			if (ttn._Platelschik.Length > 0)
				BillOfLading.DataSource.Person.Add(int.Parse(ttn._Platelschik));
			BillOfLading.DataSource.Person.Enabled = (BillOfLading.DataSource.Person.Count > 0);
		}

		private void BillOfLading_V3EV_Changed(V3.KescoControl sender, V3.ChangedEventArgs e)
		{
			if (BillOfLading.Value.Length == 0)
				return;

			ttn.AddBaseDoc(BillOfLading.Value, ttn.BillOfLadingField._ID);

			BillOfLading.Value = "";
			BillOfLading.ValueText = "";
			V3CS_RefreshBillOfLadingData();
		}

		#region Предоплата и платежки

		private void SchetPred_V3EV_BeforeSearch(object sender, EventArgs e)
		{
			SchetPred.DataSource.Person.Clear();
			if (ttn._Postavschik.Length > 0)
				SchetPred.DataSource.Person.Add(int.Parse(ttn._Postavschik));
			if (ttn._Platelschik.Length > 0)
				SchetPred.DataSource.Person.Add(int.Parse(ttn._Platelschik));
			SchetPred.DataSource.Person.Fixed = SchetPred.DataSource.Person.Enabled = (SchetPred.DataSource.Person.Count > 0);
		}


		private void SchetPred_V3EV_Changed(V3.KescoControl sender, ChangedEventArgs e)
		{
			if (SchetPred.Value.Length == 0)
				return;
			SchetPred_InfoSet(SchetPred.Value);
		}

		void SchetPred_InfoSet(string _id)
		{
			SchetPred_InfoSet(_id, 1);
		}

		void SchetPred_InfoSet(string _id, int inx)
		{
			ttn.AddBaseDoc(_id, ttn.SchetPredField._ID);

			SchetPred.Value = "";
			SchetPred.ValueText = "";

			V3CS_RefreshSchetPredData();
			SetPlatezhkiBySchet(_id, true);
		}


		private void SetPlatezhkiBySchet(string _id, bool fl)
		{
			V2.Docs.DsoDoc dso = new V2.Docs.DsoDoc();

			dso.Type.Add(Kesco.Lib.Web.DocTypes.DocType._PlatezhnoePoruchenie, FOptItemFlags.Equals);
			dso.Type.Add(Kesco.Lib.Web.DocTypes.DocType._Swift, FOptItemFlags.Equals);
			dso.Type.Enabled = true;

			dso.LinkedDoc.Set(int.Parse(_id), FOptItemFlags.DirectChildOf);
			dso.LinkedDoc.Enabled = true;

			System.Collections.Specialized.StringCollection col = Kesco.Lib.Web.ConvertExtention.Convert.Str2Collection(ttn._Platezhki);
			foreach (DataRow dr in dso.GetData().Rows)
				if (!col.Contains(dr[0].ToString()))
					col.Add(dr[0].ToString());

			ttn._Platezhki = Kesco.Lib.Web.ConvertExtention.Convert.Collection2Str(col);

			if (fl)
				V3CS_RefreshPlatezhkiData();
		}


		private void RemovePlatezhkiBySchet(string _id)
		{
			System.Collections.Specialized.StringCollection col = Kesco.Lib.Web.ConvertExtention.Convert.Str2Collection(ttn._Platezhki);

			for (int i = col.Count - 1; i >= 0; i--)
			{
				V2.Docs.Doc d = new V2.Docs.Doc(col[i]);
				System.Collections.Specialized.StringCollection colSch = Kesco.Lib.Web.ConvertExtention.Convert.Str2Collection(d._BaseDocsAll);
				if (colSch.Contains(_id))
					col.RemoveAt(i);
			}

			ttn._Platezhki = Kesco.Lib.Web.ConvertExtention.Convert.Collection2Str(col);
			V3CS_RefreshPlatezhkiData();
		}


		private void Platezhki_V3EV_BeforeSearch(object sender, EventArgs e)
		{
			Platezhki.DataSource.Person.Clear();
			if (ttn._Postavschik.Length > 0)
				Platezhki.DataSource.Person.Add(int.Parse(ttn._Postavschik));
			if (ttn._Platelschik.Length > 0)
				Platezhki.DataSource.Person.Add(int.Parse(ttn._Platelschik));
			Platezhki.DataSource.Person.Enabled = (Platezhki.DataSource.Person.Count > 0);
		}


		private void Platezhki_V3EV_Changed(V3.KescoControl sender, V3.ChangedEventArgs e)
		{
			if (Platezhki.Value.Length == 0)
				return;

			Platezhki_Changed(Platezhki.Value, false);

			Platezhki.Value = "";
			Platezhki.ValueText = "";
			V3CS_RefreshPlatezhkiData();
		}


		private void Platezhki_Changed(string _id, bool onlyID)
		{
			ttn.AddBaseDoc(_id, ttn.PlatezhkiField._ID);
			SetSchetByPlatezhki(_id, onlyID);
		}


		private void SetSchetByPlatezhki(string _id, bool onlyId)
		{
			// Платежка
			V2.Docs.Doc d = new V2.Docs.Doc(_id);
			// Коллекция всех документов оснований платежки
			System.Collections.Specialized.StringCollection colPl = Kesco.Lib.Web.ConvertExtention.Convert.Str2Collection(d._BaseDocsAll);
			// Коллекция всех счетов
			System.Collections.Specialized.StringCollection colSch = Kesco.Lib.Web.ConvertExtention.Convert.Str2Collection(ttn._SchetPred);

			bool fl = false;
			for (int i = 0; i < colPl.Count; i++)
			{
				V2.Docs.Doc dOsn = new V2.Docs.Doc(colPl[i]);
				if (dOsn._Type.Equals(Kesco.Lib.Web.DocTypes.DocType._SchetPredoplata) && !colSch.Contains(colPl[i]))
				{
					// Добавляем счета - основания платежки, которые еще не добавлены в поле "счета-предоплаты" акта
					colSch.Add(colPl[i]);
					ttn._SchetPred = Kesco.Lib.Web.ConvertExtention.Convert.Collection2Str(colSch);
					if (colSch.Count == 1)
					{
						if (!onlyId)
							SchetPred_InfoSet(colPl[i]);
						else
							SchetPred_InfoSet(colPl[i], int.Parse(_id));
					}
					if (!onlyId)
						SetPlatezhkiBySchet(colPl[i], false);
					fl = true;
				}
			}

			if (fl)
			{
				V3CS_RefreshSchetPredData();
				V3CS_RefreshPlatezhkiData();
			}
		}

		#endregion

		private void TTNTr_PreRender(object sender, EventArgs e)
		{
			ValidateBaseDocDate(TTNTr, ttn.TTNTr);
		}

		#endregion

		#region VKL2

		private void PostavschikBS_PreRender(object sender, EventArgs e)
		{
			if (ttn._Postavschik.Length > 0 && !ttn.Postavschik.Unavailable)
			{
				if (ttn.Postavschik._Type == "1" && ttn._PostavschikBS.Length == 0)
				{
					PostavschikBS.BackColor = V3.KescoControl.EmergencyColor;
				}
			}

			if (ttn._PostavschikBS.Length == 0)
			{
				PostavschikBS.ValueText = "";
				return;
			}

			string ntf = ttn.PreRender_PostavschikBS();
			if (ntf.Length > 0)
				PostavschikBS.Ntf.Add(ntf);

			if (ttn.PostavschikBS.Unavailable)
				PostavschikBS.ValueText = "#" + ttn._PostavschikBS;
		}

		private void PostavschikBS_V3EV_BeforeSearch(object sender, EventArgs e)
		{
			PostavschikBS.DataSource.StoreActual.Clear();
			PostavschikBS.DataSource.StoreActual.Value = (ttn._Date.Length == 0 ? DateTime.Today : ttn.Date);
			PostavschikBS.DataSource.StoreActual.Enabled = PostavschikBS.DataSource.StoreActual.Fixed = true;

			PostavschikBS.DataSource.Rasporyaditel.Clear();
			if (ttn._Postavschik.Length > 0)
				PostavschikBS.DataSource.Rasporyaditel.Add(int.Parse(ttn._Postavschik));
			PostavschikBS.DataSource.Rasporyaditel.Fixed = PostavschikBS.DataSource.Rasporyaditel.Enabled = (PostavschikBS.DataSource.Rasporyaditel.Count > 0);

			PostavschikBS.DataSource.Resource.Clear();
			if (ttn._Currency.Length > 0)
				PostavschikBS.DataSource.Resource.Add(int.Parse(ttn._Currency));
			PostavschikBS.DataSource.Resource.Enabled = PostavschikBS.DataSource.Resource.Fixed = (PostavschikBS.DataSource.Resource.Count > 0);
		}
		private void PostavschikBS_V3EV_Changed(V3.KescoControl sender, V3.ChangedEventArgs e)
		{
			if (e.OldValue.Equals(e.NewValue))
				return;
			ttn._PostavschikBS = e.NewValue;
			PostavschikBS_InfoClear();
			PostavschikBS_InfoSet();
			RenderVkl2();
		}
		void PostavschikBS_InfoClear()
		{
			ttn._PostavschikBSData = "";
		}

		void PostavschikBS_InfoSet()
		{
			if (ttn._PostavschikBS.Length == 0)
				return;
			if (ttn._PostavschikBSData.Length > 0)
				return;
			V2.Persons.Sklad2 s = ttn.PostavschikBS;
			if (s.Unavailable)
				return;

			V2.Person p = s.Hranitel;

			if (p.Unavailable)
				return;

			V2.Person.Card crd = p.GetCard(ttn._Date.Length == 0 ? DateTime.Today : ttn.Date);
			if (crd == null)
				return;
			if (crd.NameRus.Length == 0 && crd.NameLat.Length == 0)
				return;

			ttn._PostavschikBSData = "№" + s.Name + " в " + (crd.NameRus.Length > 0 ? crd.NameRus : crd.NameLat);
			if (s.Filial.Length > 0)
				ttn._PostavschikBSData += " в " + s.Filial;
			if (p._Bik.Length > 0 && (ttn._Currency.Equals("183") || ttn._Currency.Length == 0))
				ttn._PostavschikBSData += ", БИК " + p._Bik;
			if (p._Swift.Length > 0 && (!ttn._Currency.Equals("183") && ttn._Currency.Length > 0))
				ttn._PostavschikBSData += ", SWIFT " + p._Swift;

			if (p._Ks.Length > 0)
				ttn._PostavschikBSData += ", КС " + p._Ks;
		}


		private void PlatelschikBS_PreRender(object sender, EventArgs e)
		{
			if (ttn._Platelschik.Length > 0 && !ttn.Platelschik.Unavailable)
				if (ttn.Platelschik._Type == "1" && ttn._PlatelschikBS.Length == 0 && PlatelschikBSRequired)
					PlatelschikBS.BackColor = V3.KescoControl.EmergencyColor;

			if (ttn._PlatelschikBS.Length == 0)
			{
				PlatelschikBS.ValueText = "";
				return;
			}

			string ntf = ttn.PreRender_PlatelschikBS();
			if (ntf.Length > 0)
				PlatelschikBS.Ntf.Add(ntf);

			if (ttn.PlatelschikBS.Unavailable)
				PlatelschikBS.ValueText = "#" + ttn._PlatelschikBS;
		}

		private void PlatelschikBS_V3EV_BeforeSearch(object sender, EventArgs e)
		{
			PlatelschikBS.DataSource.StoreActual.Clear();
			PlatelschikBS.DataSource.StoreActual.Value = (ttn._Date.Length == 0 ? DateTime.Today : ttn.Date);
			PlatelschikBS.DataSource.StoreActual.Enabled = PlatelschikBS.DataSource.StoreActual.Fixed = true;

			PlatelschikBS.DataSource.Rasporyaditel.Clear();
			if (ttn._Platelschik.Length > 0)
				PlatelschikBS.DataSource.Rasporyaditel.Add(int.Parse(ttn._Platelschik));
			PlatelschikBS.DataSource.Rasporyaditel.Enabled = PlatelschikBS.DataSource.Rasporyaditel.Fixed = (PlatelschikBS.DataSource.Rasporyaditel.Count > 0);

			PlatelschikBS.DataSource.Resource.Clear();
			if (ttn._Currency.Length > 0)
				PlatelschikBS.DataSource.Resource.Add(int.Parse(ttn._Currency));
			PlatelschikBS.DataSource.Resource.Enabled = PlatelschikBS.DataSource.Resource.Fixed = (PlatelschikBS.DataSource.Resource.Count > 0);
		}
		private void PlatelschikBS_V3EV_Changed(V3.KescoControl sender, V3.ChangedEventArgs e)
		{
			if (e.OldValue.Equals(e.NewValue))
				return;
			ttn._PlatelschikBS = e.NewValue;
			PlatelschikBS_InfoClear();
			PlatelschikBS_InfoSet();
			RenderVkl2();
		}
		void PlatelschikBS_InfoClear()
		{
			ttn._PlatelschikBSData = "";

		}

		void PlatelschikBS_InfoSet()
		{

			if (ttn._PlatelschikBS.Length == 0)
				return;

			V2.Persons.Sklad2 s = ttn.PlatelschikBS;
			if (s.Unavailable)
				return;

			V2.Person p = s.Hranitel;

			if (p.Unavailable)
				return;

			V2.Person.Card crd = p.GetCard(ttn._Date.Length == 0 ? DateTime.Today : ttn.Date);
			if (crd == null)
				return;
			if (crd.NameRus.Length == 0 && crd.NameLat.Length == 0)
				return;
			ttn._PlatelschikBSData = "№" + s.Name + " в " + (crd.NameRus.Length > 0 ? crd.NameRus : crd.NameLat);
			if (s.Filial.Length > 0)
				ttn._PlatelschikBSData += " в " + s.Filial;
			if (p._Bik.Length > 0 && (ttn._Currency.Equals("183") || ttn._Currency.Length == 0))
				ttn._PlatelschikBSData += ", БИК " + p._Bik;
			if (p._Swift.Length > 0 && (!ttn._Currency.Equals("183") && ttn._Currency.Length > 0))
				ttn._PlatelschikBSData += ", SWIFT " + p._Swift;
			if (p._Ks.Length > 0)
				ttn._PlatelschikBSData += ", КС " + p._Ks;
		}


		private void GOPersonBS_PreRender(object sender, EventArgs e)
		{
			if (ttn._GOPersonBS.Length == 0)
			{
				GOPersonBS.ValueText = "";
				return;
			}

			string ntf = ttn.PreRender_GOPersonBS();
			if (ntf.Length > 0)
				GOPersonBS.Ntf.Add(ntf);

			if (ttn.GOPersonBS.Unavailable)
				GOPersonBS.ValueText = "#" + ttn._GOPersonBS;
		}

		private void GOPersonBS_V3EV_BeforeSearch(object sender, EventArgs e)
		{
			GOPersonBS.DataSource.StoreActual.Clear();
			GOPersonBS.DataSource.StoreActual.Value = (ttn._Date.Length == 0 ? DateTime.Today : ttn.Date);
			GOPersonBS.DataSource.StoreActual.Enabled = GOPersonBS.DataSource.StoreActual.Fixed = true;

			GOPersonBS.DataSource.Rasporyaditel.Clear();
			if (ttn._GOPerson.Length > 0)
				GOPersonBS.DataSource.Rasporyaditel.Add(int.Parse(ttn._GOPerson));
			GOPersonBS.DataSource.Rasporyaditel.Enabled = GOPersonBS.DataSource.Rasporyaditel.Fixed = (GOPersonBS.DataSource.Rasporyaditel.Count > 0);

			GOPersonBS.DataSource.Resource.Clear();
			if (ttn._Currency.Length > 0)
				GOPersonBS.DataSource.Resource.Add(int.Parse(ttn._Currency));
			GOPersonBS.DataSource.Resource.Enabled = GOPersonBS.DataSource.Resource.Fixed = (GOPersonBS.DataSource.Resource.Count > 0);
		}
		private void GOPersonBS_V3EV_Changed(V3.KescoControl sender, V3.ChangedEventArgs e)
		{
			if (e.OldValue.Equals(e.NewValue))
				return;
			ttn._GOPersonBS = e.NewValue;
			GOPersonBS_InfoClear();
			GOPersonBS_InfoSet();
			RenderVkl2();
		}
		void GOPersonBS_InfoClear()
		{
			ttn._GOPersonBSData = "";

		}

		void GOPersonBS_InfoSet()
		{

			if (ttn._GOPersonBS.Length == 0)
				return;

			V2.Persons.Sklad2 s = ttn.GOPersonBS;
			if (s.Unavailable)
				return;

			V2.Person p = s.Hranitel;

			if (p.Unavailable)
				return;

			V2.Person.Card crd = p.GetCard(ttn._Date.Length == 0 ? DateTime.Today : ttn.Date);
			if (crd == null)
				return;

			if (crd.NameRus.Length == 0 && crd.NameLat.Length == 0)
				return;

			ttn._GOPersonBSData = "№" + s.Name + " в " + (crd.NameRus.Length > 0 ? crd.NameRus : crd.NameLat);
			if (s.Filial.Length > 0)
				ttn._GOPersonBSData += " в " + s.Filial;
			if (p._Bik.Length > 0 && (ttn._Currency.Equals("183") || ttn._Currency.Length == 0))
				ttn._GOPersonBSData += ", БИК " + p._Bik;
			if (p._Swift.Length > 0 && (!ttn._Currency.Equals("183") && ttn._Currency.Length > 0))
				ttn._GOPersonBSData += ", SWIFT " + p._Swift;

			if (p._Ks.Length > 0)
				ttn._GOPersonBSData += ", КС " + p._Ks;
		}


		private void GOPersonWesel_V3EV_Changed(V3.KescoControl sender, V3.ChangedEventArgs e)
		{
			RenderJSConfirmOnChange("goWesel", ttn.GOPersonWeselField.ToString(), e);
		}

		private void GOPersonNote_V3EV_Changed(V3.KescoControl sender, V3.ChangedEventArgs e)
		{
			if (e.OldValue.Equals(e.NewValue))
				return;
			ttn._GOPersonNote = e.NewValue;
			SetGOPersonData();
		}

		void SetGOPersonData()
		{

			if (ttn._GOPerson.Length == 0 || ttn.GOPerson.Unavailable)
				ttn._GOPersonData = SetPerson_DataInfo(null, ttn._GOPersonWesel, "3");
			else
				ttn._GOPersonData = SetPerson_DataInfo(ttn.GOPerson, ttn._GOPersonWesel, "3");
		}


		private void GPPersonBS_PreRender(object sender, EventArgs e)
		{
			if (ttn._GPPersonBS.Length == 0)
			{
				GPPersonBS.ValueText = "";
				return;
			}

			string ntf = ttn.PreRender_GPPersonBS();
			if (ntf.Length > 0)
				GPPersonBS.Ntf.Add(ntf);

			if (ttn.GPPersonBS.Unavailable)
				GPPersonBS.ValueText = "#" + ttn._GPPersonBS;
		}

		private void GPPersonBS_V3EV_BeforeSearch(object sender, EventArgs e)
		{
			GPPersonBS.DataSource.StoreActual.Clear();
			GPPersonBS.DataSource.StoreActual.Value = (ttn._Date.Length == 0 ? DateTime.Today : ttn.Date);
			GPPersonBS.DataSource.StoreActual.Enabled = GPPersonBS.DataSource.StoreActual.Fixed = true;

			GPPersonBS.DataSource.Rasporyaditel.Clear();
			if (ttn._GPPerson.Length > 0)
				GPPersonBS.DataSource.Rasporyaditel.Add(int.Parse(ttn._GPPerson));
			GPPersonBS.DataSource.Rasporyaditel.Enabled = GPPersonBS.DataSource.Rasporyaditel.Fixed = (GPPersonBS.DataSource.Rasporyaditel.Count > 0);

			GPPersonBS.DataSource.Resource.Clear();
			if (ttn._Currency.Length > 0)
				GPPersonBS.DataSource.Resource.Add(int.Parse(ttn._Currency));
			GPPersonBS.DataSource.Resource.Enabled = GPPersonBS.DataSource.Resource.Fixed = (GPPersonBS.DataSource.Resource.Count > 0);
		}
		private void GPPersonBS_V3EV_Changed(V3.KescoControl sender, V3.ChangedEventArgs e)
		{
			if (e.OldValue.Equals(e.NewValue))
				return;
			ttn._GPPersonBS = e.NewValue;
			GPPersonBS_InfoClear();
			GPPersonBS_InfoSet();
			RenderVkl2();
		}
		void GPPersonBS_InfoClear()
		{
			ttn._GPPersonBSData = "";
		}

		void GPPersonBS_InfoSet()
		{
			if (ttn._GPPersonBS.Length == 0)
				return;

			V2.Persons.Sklad2 s = ttn.GPPersonBS;
			if (s.Unavailable)
				return;

			V2.Person p = s.Hranitel;

			if (p.Unavailable)
				return;

			V2.Person.Card crd = p.GetCard(ttn._Date.Length == 0 ? DateTime.Today : ttn.Date);
			if (crd == null)
				return;
			if (crd.NameRus.Length == 0 && crd.NameLat.Length == 0)
				return;
			ttn._GPPersonBSData = "№" + s.Name + " в " + (crd.NameRus.Length > 0 ? crd.NameRus : crd.NameLat);
			if (s.Filial.Length > 0)
				ttn._GPPersonBSData += " в " + s.Filial;
			if (p._Bik.Length > 0 && (ttn._Currency.Equals("183") || ttn._Currency.Length == 0))
				ttn._GPPersonBSData += ", БИК " + p._Bik;
			if (p._Swift.Length > 0 && (!ttn._Currency.Equals("183") && ttn._Currency.Length > 0))
				ttn._GPPersonBSData += ", SWIFT " + p._Swift;
			if (p._Ks.Length > 0)
				ttn._GPPersonBSData += ", КС " + p._Ks;
		}


		private void GPPersonWesel_V3EV_Changed(V3.KescoControl sender, V3.ChangedEventArgs e)
		{
			RenderJSConfirmOnChange("gpWesel", ttn.GPPersonWeselField.ToString(), e);
		}

		private void GPPersonNote_V3EV_Changed(V3.KescoControl sender, V3.ChangedEventArgs e)
		{
			if (e.OldValue.Equals(e.NewValue))
				return;
			ttn._GPPersonNote = e.NewValue;
			SetGPPersonData();
		}

		void SetGPPersonData()
		{
			if (ttn._GPPerson.Length == 0 || ttn.GPPerson.Unavailable)
				ttn._GPPersonData = SetPerson_DataInfo(null, ttn._GPPersonWesel, "4");
			else
				ttn._GPPersonData = SetPerson_DataInfo(ttn.GPPerson, ttn._GPPersonWesel, "4");
		}

		#endregion

		#region VKL5
		private void TTNTr_V3EV_BeforeSearch(object sender, EventArgs e)
		{
			TTNTr.DataSource.Person.Clear();
			if (ttn._GOPerson.Length > 0)
				TTNTr.DataSource.Person.Add(ttn._GOPerson);
			TTNTr.DataSource.Person.Fixed = TTNTr.DataSource.Person.Enabled = TTNTr.DataSource.Person.Count > 0;

		}
		#endregion

		/// <summary>
		/// Обработчик изменения полей ГО/ГП и тр. узлов: общее поведение, влияющее на тбаличную часть MRIS-ов
		/// </summary>
		/// <param name="field">поле, значение которого меняем</param>
		/// <param name="filedName">название поля</param>
		/// <param name="e">аргументы события изменения значения контрола (содержат новое и старое значения)</param>
		private void RenderJSConfirmOnChange(string field, string filedName, V3.ChangedEventArgs e)
		{
			if (e.OldValue.Equals(e.NewValue))
				return;

			if (ttn._MrisSales.Length > 0 && !ttn.New)
				// Рендеринг скрипта с подтверждением изменения значения
				JS.Write("if( confirm('{0}') ) doSrvCmd('ChangeField', '{3}', {1}, {2}); else doSrvCmd('RollbackField', '{3}', {2});",
				System.String.Format(resx.GetString("_Msg_ПодтверждениеИзменения"), filedName),
				AddJSArg(e.NewValue), AddJSArg(e.OldValue), field);
			else
				ChangeField(field, e.NewValue, e.OldValue);
		}


		/// <summary>
		/// Изменение значения поля после подтверждения
		/// </summary>
		/// <param name="field">поле, значение которого меняем</param>
		/// <param name="newValue">новое значение</param>
		/// <param name="oldValue">старое значение</param>
		private void ChangeField(string field, string newValue, string oldValue)
		{
			switch (field)
			{
				case "goPerson":
					ttn._GOPerson = newValue;
					if (ttn._GOPerson.Equals(ttn._GPPerson) && ttn._GOPerson.Length > 0)
					{
						// меняем местами лиц
						SwapFullInfo_GOGP(0, oldValue);
						UpdateMRISByGoGpWessels();
						return;
					}
					GOPerson_InfoClear();
					GOPerson_InfoSet();
					break;
				case "gpPerson":
					ttn._GPPerson = newValue;
					if (ttn._GOPerson.Equals(ttn._GPPerson) && ttn._GPPerson.Length > 0)
					{
						// меняем местами лиц
						SwapFullInfo_GOGP(1, oldValue);
						UpdateMRISByGoGpWessels();
						return;
					}
					GPPerson_InfoClear();
					GPPerson_InfoSet();
					break;
				case "goWesel":
					ttn._GOPersonWesel = newValue;
					ttn._GOPersonNote = "";
					if (ttn._GOPersonWesel.Length > 0)
						ttn._GOPersonNote = V2.Docs.Doc.GetTRWeselLastNote(ttn._GOPersonWesel, ttn._Type, ttn.ID, (ttn._Date.Length > 0 ? ttn.Date : DateTime.Today));
					SetGOPersonData();
					break;
				case "gpWesel":
					ttn._GPPersonWesel = newValue;
					ttn._GPPersonNote = "";
					if (ttn._GPPersonWesel.Length > 0)
						ttn._GPPersonNote = V2.Docs.Doc.GetTRWeselLastNote(ttn._GPPersonWesel, ttn._Type, ttn.ID, (ttn._Date.Length > 0 ? ttn.Date : DateTime.Today));
					SetGPPersonData();
					break;
			}

			if (newValue.Length > 0)
				UpdateMRISByGoGpWessels();
		}


		/// <summary>
		/// Откат значения поля
		/// </summary>
		/// <param name="field">поле, значение которого меняем</param>
		/// <param name="oldValue">старое значение</param>
		private void RollbackField(string field, string oldValue)
		{
			switch (field)
			{
				case "goPerson":
					ttn._GOPerson = oldValue;
					break;
				case "gpPerson":
					ttn._GPPerson = oldValue;
					break;
				case "goWesel":
					ttn._GOPersonWesel = oldValue;
					break;
				case "gpWesel":
					ttn._GPPersonWesel = oldValue;
					break;
			}
		}


		/// <summary>
		/// Обновление Id движений на складах по заданным (не пустым) ГО/ГП и транспортным узлам.
		/// Обновление относится к движениям, привязанным к отправкам.
		/// </summary>
		private void UpdateMRISByGoGpWessels()
		{
			if (ttn.New)
				return;

			StringCollection col = ttn.GetLinkedMRISIds(ttn._GOPerson, ttn._GPPerson, ttn._GOPersonWesel, ttn._GPPersonWesel);
			StringCollection validMRIS = new StringCollection();
			foreach (string s in Kesco.Lib.Web.ConvertExtention.Convert.Str2Collection(ttn._MrisSales))
				if (col.Contains(s))
					validMRIS.Add(s);
			ttn._MrisSales = Kesco.Lib.Web.ConvertExtention.Convert.Collection2Str(validMRIS);

			if (ttn.IsPropModified("mrissales"))
			{
				if (SelectedView == 2)
					SelectedView = 0;

				V3CS_RefreshItogo();
			}

			if (CurrentRow.Length > 0 && !col.Contains(CurrentRow))
				ClearPositionPointer();
		}

		#endregion


		#region Swap
		void ChangeWeakSwap(int inx, System.Collections.Specialized.StringCollection personDocs)
		{
			if (personDocs.Contains((inx == 0) ? ttn._Postavschik : ttn._Platelschik))
			{
				foreach (string _pd in personDocs)
				{
					if (inx == 0)
					{
						if (!ttn._Postavschik.Equals(_pd) && ttn._Platelschik.Length == 0)
						{
							ttn._Platelschik = _pd;
							Platelschik_Changed();
							break;
						}
					}
					else
					{
						if (!ttn._Platelschik.Equals(_pd) && ttn._Postavschik.Length == 0)
						{
							ttn._Postavschik = _pd;
							Postavschik_Changed();
							break;
						}
					}
				}
				if (ttn._Postavschik.Equals(ttn._Platelschik))
				{
					foreach (string _pd in personDocs)
					{
						if (inx == 0)
						{
							if (!_pd.Equals(ttn._Postavschik))
							{
								ttn._Platelschik = _pd;
								Platelschik_Changed();
								break;
							}
						}
						else
						{
							if (!_pd.Equals(ttn._Platelschik))
							{
								ttn._Postavschik = _pd;
								Postavschik_Changed();
								break;
							}
						}
					}
				}
			}
		}

		void SwapFullInfo(int inx, string _oldValue)
		{
			string _Person = _oldValue;
			string _PersonAddress;
			string _PersonData;
			string _PersonBS;
			string _PersonBSData;
			string _PersonOKPO;

			if (inx == 0)
			{
				_PersonAddress = ttn._PostavschikAddress;
				_PersonData = ttn._PostavschikData;
				_PersonBS = ttn._PostavschikBS;
				_PersonBSData = ttn._PostavschikBSData;
				_PersonOKPO = ttn._PostavschikOKPO;

				ttn._PostavschikAddress = ttn._PlatelschikAddress;
				ttn._PostavschikData = ttn._PlatelschikData;
				ttn._PostavschikBS = ttn._PlatelschikBS;
				ttn._PostavschikBSData = ttn._PlatelschikBSData;
				ttn._PostavschikOKPO = ttn._PlatelschikOKPO;

				ttn._Platelschik = _Person;
				ttn._PlatelschikAddress = _PersonAddress;
				ttn._PlatelschikData = _PersonData;
				ttn._PlatelschikBS = _PersonBS;
				ttn._PlatelschikBSData = _PersonBSData;
				ttn._PlatelschikOKPO = _PersonOKPO;
			}
			else
			{
				_PersonAddress = ttn._PlatelschikAddress;
				_PersonData = ttn._PlatelschikData;
				_PersonBS = ttn._PlatelschikBS;
				_PersonBSData = ttn._PlatelschikBSData;
				_PersonOKPO = ttn._PlatelschikOKPO;

				ttn._PlatelschikAddress = ttn._PostavschikAddress;
				ttn._PlatelschikData = ttn._PostavschikData;
				ttn._PlatelschikBS = ttn._PostavschikBS;
				ttn._PlatelschikBSData = ttn._PostavschikBSData;
				ttn._PlatelschikOKPO = ttn._PostavschikOKPO;

				ttn._Postavschik = _Person;
				ttn._PostavschikAddress = _PersonAddress;
				ttn._PostavschikData = _PersonData;
				ttn._PostavschikBS = _PersonBS;
				ttn._PostavschikBSData = _PersonBSData;
				ttn._PostavschikOKPO = _PersonOKPO;
			}
			PrnSigners.PersonSign1.Value = "";
			PrnSigners.PersonSign2.Value = "";
			PrnSigners.PersonSign3.Value = "";
			ttn._SignBuhgalter = "";
			ttn._SignBuhgalterPost = "";
			ttn._SignSupervisor = "";
			ttn._SignSupervisorPost = "";
			ttn._SignOtpustil = "";
			ttn._SignOtpustilPost = "";

			Postavschik_ClearSklad();
			Platelschik_ClearSklad();
			ttn.USL_ClearAgent1();
			ttn.USL_ClearAgent2();
		}

		void SwapFullInfo_GOGP(int inx, string _oldValue)
		{
			string _Person = _oldValue;
			string _PersonWesel;
			string _PersonNote;
			string _PersonData;
			string _PersonBS;
			string _PersonBSData;
			string _PersonOKPO;

			if (inx == 0)
			{
				_PersonWesel = ttn._GOPersonWesel;
				_PersonNote = ttn._GOPersonNote;
				_PersonData = ttn._GOPersonData;
				_PersonBS = ttn._GOPersonBS;
				_PersonBSData = ttn._GOPersonBSData;
				_PersonOKPO = ttn._GOPersonOKPO;

				ttn._GOPersonWesel = ttn._GPPersonWesel;
				ttn._GOPersonNote = ttn._GPPersonNote;
				ttn._GOPersonData = ttn._GPPersonData;
				ttn._GOPersonBS = ttn._GPPersonBS;
				ttn._GOPersonBSData = ttn._GPPersonBSData;
				ttn._GOPersonOKPO = ttn._GPPersonOKPO;

				ttn._GPPerson = _Person;
				ttn._GPPersonWesel = _PersonWesel;
				ttn._GPPersonNote = _PersonNote;
				ttn._GPPersonData = _PersonData;
				ttn._GPPersonBS = _PersonBS;
				ttn._GPPersonBSData = _PersonBSData;
				ttn._GPPersonOKPO = _PersonOKPO;
			}
			else
			{
				_PersonWesel = ttn._GPPersonWesel;
				_PersonNote = ttn._GPPersonNote;
				_PersonData = ttn._GPPersonData;
				_PersonBS = ttn._GPPersonBS;
				_PersonBSData = ttn._GPPersonBSData;
				_PersonOKPO = ttn._GPPersonOKPO;

				ttn._GPPersonWesel = ttn._GOPersonWesel;
				ttn._GPPersonNote = ttn._GOPersonNote;
				ttn._GPPersonData = ttn._GOPersonData;
				ttn._GPPersonBS = ttn._GOPersonBS;
				ttn._GPPersonBSData = ttn._GOPersonBSData;
				ttn._GPPersonOKPO = ttn._GOPersonOKPO;

				ttn._GOPerson = _Person;
				ttn._GOPersonWesel = _PersonWesel;
				ttn._GOPersonNote = _PersonNote;
				ttn._GOPersonData = _PersonData;
				ttn._GOPersonBS = _PersonBS;
				ttn._GOPersonBSData = _PersonBSData;
				ttn._GOPersonOKPO = _PersonOKPO;
			}
		}

		#endregion

		#region SetDataInfo
		string SetPerson_DataInfo(V2.Person p, string _tr, string _inx)
		{
			return SetPerson_DataInfo(p, _tr, _inx, "");
		}

		string SetPerson_DataInfo(V2.Person p, string _tr, string _inx, string nk)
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
			switch (_inx)
			{
				case "3":
					_tr += (ttn._GOPersonNote.Length > 0 && _tr.Length > 0) ? " " : "";
					_tr += (ttn._GOPersonNote.Length > 0) ? ttn._GOPersonNote : "";
					break;
				case "4":
					_tr += (ttn._GPPersonNote.Length > 0 && _tr.Length > 0) ? " " : "";
					_tr += (ttn._GPPersonNote.Length > 0) ? ttn._GPPersonNote : "";
					break;
			}

			if (p == null)
				return _tr;

			V2.Person.Card crd = p.GetCard(ttn._Date.Length == 0 ? DateTime.Today : ttn.Date);
			if (crd == null)
				return _tr;

			string _ads = "";
			string _nm = (crd.NameRus.Length > 0 ? crd.NameRus : crd.NameLat) + (_tr.Length > 0 ? " " + _tr : "");

			if (int.Parse(_inx) < 3)
				_ads = ((nk.Length > 0) ? nk : ((crd._Address.Length == 0) ? crd._AddressLat : crd._Address));
			else
			{
				if (nk.Length > 0)
					_ads = nk;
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

		#region Sklads

		void Postavschik_ClearSklad()
		{
			ttn.MRIS_ClearSkladFrom();
			V3CS_RefreshPostavschikSklad();
		}


		void Platelschik_ClearSklad()
		{
			ttn.MRIS_ClearSkladTo();
			V3CS_RefreshPlatelschikSklad();
		}


		V2.Persons.Sklad2 GetSklad(string _inx)
		{
			V2.Persons.Sklad2 s = null;
			V2.Docs.MRIS.Sale[] sales = ttn.MrisSales;

			foreach (V2.Docs.MRIS.Sale sl in sales)
			{
				if (sl._SkladFrom.Length > 0 && _inx.Equals("1"))
					return sl.SkladFrom;
				if (sl._SkladTo.Length > 0 && _inx.Equals("2"))
					return sl.SkladTo;
			}
			return s;
		}


		void GetSklads(ref V2.Persons.Sklad2 sPost, ref V2.Persons.Sklad2 sPl)
		{
			V2.Docs.MRIS.Sale[] sales = ttn.MrisSales;

			foreach (V2.Docs.MRIS.Sale sl in sales)
			{
				if (sPost == null)
					sPost = sl.SkladFrom;
				if (sPl == null)
					sPl = sl.SkladTo;
			}
		}


		#endregion

		#region Render

		#region System
		void RenderBeginTable(System.IO.TextWriter w)
		{
			w.Write("<table style='WIDTH:100%' cellpadding='0' cellspacing='0'>");
		}
		void RenderEndTable(System.IO.TextWriter w)
		{
			w.Write("</table>");
		}

		void RenderGroupHeader(System.IO.TextWriter w, string _label, string _colspan, string _bgColor)
		{
			w.Write("<tr>");
			w.Write("<td noWrap {0} style=\"{1}\">", (_colspan.Length > 0) ? "colspan=" + _colspan : "", (_bgColor.Length > 0) ? "BACKGROUND-COLOR:" + _bgColor : "");
			w.Write(_label);
			w.Write("</td>");
			w.Write("</tr>");

		}
		void RenderControlLine(System.IO.TextWriter w, string _label, V3.KescoControl obj)
		{
			RenderControlLine(w, _label, obj, "");
		}

		void RenderControlLine(System.IO.TextWriter w, string _label, V3.KescoControl obj, string _contactInx)
		{
			w.Write("<tr>");
			w.Write("<td noWrap>");
			w.Write(_label + ":");
			if (_contactInx.Length > 0)
				RenderContactButton(w, _contactInx);
			w.Write("</td>");
			w.Write("<td width='100%'>");
			obj.Render(w);
			w.Write("</td>");
			w.Write("</tr>");
		}

		#endregion

		#region Предоплата и платежки

		protected void V3CS_RefreshSchetPredData()
		{
			StringWriter w = new StringWriter();
			RenderSchetPredData(w);
			JS.Write("document.getElementById('SchetPredData').innerHTML={0};", AddJSArg(w.ToString()));
		}
		protected void RenderSchetPredData(TextWriter w)
		{
			RenderBaseDocsHTML(w, ttn.SchetPredField);
		}


		protected void V3CS_RefreshPlatezhkiData()
		{
			System.IO.StringWriter w = new System.IO.StringWriter();
			RenderPlatezhkiData(w);
			JS.Write("document.getElementById('PlatezhkiData').innerHTML={0};", AddJSArg(w.ToString()));
		}
		protected void RenderPlatezhkiData(System.IO.TextWriter w)
		{
			RenderBaseDocsHTML(w, ttn.PlatezhkiField);
		}

		#endregion

		void RenderEditableDiv(System.IO.StringWriter w, string _id, string _divId)
		{
			RenderEditableDiv(w, _id, _divId, "UpdDiv");
		}
		void RenderEditableDiv(System.IO.StringWriter w, string _id, string _divId, string _cmdName)
		{
			w.Write("<div contenteditable=\"true\" id={0}{1}", _id, _divId);
			w.Write(" onpaste=\"event.returnValue=false;\"");
			w.Write(" ondrop=\"event.returnValue=false;\"");
			w.Write(" onbeforedeactivate=\"if(this.x!=this.innerText)");
			w.Write(" doSrvCmdAsync('{2}','{0}','{1}',this.innerText);\"", _id, _divId, _cmdName);
			w.Write(" onbeforeactivate=\"this.x=this.innerText;\"");
			w.Write(" onclick=\"selectInputText(this);\"");
			w.Write(" onkeydown=\"if(event.keyCode==13) {event.returnValue=false;");
			w.Write(" if(this.x!=this.innerText) doSrvCmdAsync('{2}','{0}','{1}',this.innerText);", _id, _divId, _cmdName);
			w.Write(" }\"");
			w.Write(" style=\"padding-right:2px;\"");
			w.Write(">");
		}

		string GetRenderEditableDiv(string _id, string _divId, string _cmdName, string _oldValue)
		{
			StringWriter w = new StringWriter();

			w.Write("<div contenteditable=\"true\" id={0}{1}", _id, _divId);
			w.Write(" onpaste=\"event.returnValue=false;\"");
			w.Write(" ondrop=\"event.returnValue=false;\"");
			w.Write(" onbeforedeactivate=\"if(this.x!=this.innerText)");
			w.Write(" doSrvCmdAsync('{2}','{0}','{1}',this.innerText);\"", _id, _divId, _cmdName);
			w.Write(" onbeforeactivate=\"this.x=this.innerText;\"");
			w.Write(" onclick=\"selectInputText(this);\"");
			w.Write(" onkeydown=\"if(event.keyCode==13) {event.returnValue=false;");
			w.Write(" if(this.x!=this.innerText) doSrvCmdAsync('{2}','{0}','{1}',this.innerText);", _id, _divId, _cmdName);
			w.Write(" }\"");
			w.Write(" style=\"padding-right:2px; background-color:Transparent;\"");
			w.Write("align=\"right\"");
			w.Write(">");
			w.Write("{0}</div>", _oldValue);

			return w.ToString();
		}

		void RenderVkl2()
		{
			System.IO.StringWriter w = new System.IO.StringWriter();
			string _bgColor = "gainsboro";
			RenderBeginTable(w);
			RenderGroupHeader(w, "<i>Поставщик</i>", "2", _bgColor);
			if (ttn._PostavschikData.Length > 0)
				RenderControlLine(w, ttn.PostavschikDataField._Name, PostavschikData);
			RenderControlLine(w, ttn.PostavschikAddressField._Name, PostavschikAddress, "1");
			if (ttn._PostavschikOKPO.Length > 0)
				RenderControlLine(w, ttn.PostavschikOKPOField._Name, PostavschikOKPO);
			RenderControlLine(w, ttn.PostavschikBSField._Name, PostavschikBS);
			if (ttn._PostavschikBSData.Length > 0)
				RenderControlLine(w, ttn.PostavschikBSDataField._Name, PostavschikBSData);

			RenderGroupHeader(w, "<i>Плательщик</i>", "2", _bgColor);
			if (ttn._PlatelschikData.Length > 0)
				RenderControlLine(w, ttn.PlatelschikDataField._Name, PlatelschikData);
			RenderControlLine(w, ttn.PlatelschikAddressField._Name, PlatelschikAddress, "2");
			if (ttn._PlatelschikOKPO.Length > 0)
				RenderControlLine(w, ttn.PlatelschikOKPOField._Name, PlatelschikOKPO);
			RenderControlLine(w, ttn.PlatelschikBSField._Name, PlatelschikBS);
			if (ttn._PlatelschikBSData.Length > 0)
				RenderControlLine(w, ttn.PlatelschikBSDataField._Name, PlatelschikBSData);

			RenderGroupHeader(w, "<i>Грузоотправитель</i>", "2", _bgColor);
			RenderControlLine(w, ttn.GOPersonWeselField._Name, GOPersonWesel);
			RenderControlLine(w, ttn.GOPersonNoteField._Name, GOPersonNote);
			if (ttn._GOPersonData.Length > 0)
				RenderControlLine(w, ttn.GOPersonDataField._Name, GOPersonData, "3");
			if (ttn._GOPersonOKPO.Length > 0)
				RenderControlLine(w, ttn.GOPersonOKPOField._Name, GOPersonOKPO);
			RenderControlLine(w, ttn.GOPersonBSField._Name, GOPersonBS);
			if (ttn._GOPersonBSData.Length > 0)
				RenderControlLine(w, ttn.GOPersonBSDataField._Name, GOPersonBSData);

			RenderGroupHeader(w, "<i>Грузополучатель</i>", "2", _bgColor);
			RenderControlLine(w, ttn.GPPersonWeselField._Name, GPPersonWesel);
			RenderControlLine(w, ttn.GPPersonNoteField._Name, GPPersonNote);
			if (ttn._GPPersonData.Length > 0)
				RenderControlLine(w, ttn.GPPersonDataField._Name, GPPersonData, "4");
			if (ttn._GPPersonOKPO.Length > 0)
				RenderControlLine(w, ttn.GPPersonOKPOField._Name, GPPersonOKPO);
			RenderControlLine(w, ttn.GPPersonBSField._Name, GPPersonBS);
			if (ttn._GPPersonBSData.Length > 0)
				RenderControlLine(w, ttn.GPPersonBSDataField._Name, GPPersonBSData);

			RenderEndTable(w);
			JS.Write("document.getElementById('divData').innerHTML={0};", AddJSArg(w.ToString()));
		}


		void RenderVkl3()
		{
			System.IO.StringWriter w = new System.IO.StringWriter();

			RenderWarning(w);
			RenderProductSelect(w);//Рендерим RadioButton

			if (!ttn.DataUnavailable)
			{
				DeliverySkladFrom.Value = ttn._SkladFrom;
				DeliverySkladTo.Value = ttn._SkladTo;
			}

			if (SelectedView == 0)                          // По ресурсам
			{
				RenderAddButton(w);
				RenderButtonValidateDogovor(w);
				RenderSkladDelivery(w);
				if (ttn.IsCorrected)
					ttn.RenderMrisDetailsStatic(w, true, this, Pager);
				else
					RenderVkl3_Positions(w);
			}
			else if (SelectedView == 1)             // По вагонам
			{
				RenderSkladDelivery(w);
				if (ttn.IsCorrected)
					ttn.RenderMrisDetailsStatic(w, false, this, Pager);
				else
					RenderTableDeliveries(w);
			}
			else if (SelectedView == 2)             // Группировка
			{
				RenderSkladDelivery(w);
				RenderTableResourceGroup(w);
			}

			JS.Write("document.getElementById('divData').innerHTML={0};", AddJSArg(w.ToString()));
		}

		private void RenderAddButton(StringWriter w)
		{
			if (!IsGuid && !ttn.IsCorrected)
				w.Write(@"<div style=""WIDTH:100%"" align=""right""><a href=""#"" onkeydown=""if(event.keyCode==13){event.returnValue=false;doSrvCmd('EditPosition','');}"" onclick=""doSrvCmd('EditPosition','');""><img src=""/styles/new.gif"" border=0>&nbsp;Добавить продукт</a></div>");
		}


		private void RenderSkladDelivery(StringWriter w)
		{
			TableRow row;

			Table tbl = new Table();
			tbl.Width = new Unit("100%");
			tbl.CellSpacing = 0;
			tbl.CellPadding = 0;
			tbl.BorderStyle = BorderStyle.None;

			StringWriter html = new StringWriter();
			MonthResource.Render(html);
			row = this.AddNewRow(new HTML_TCell(ttn.MonthResourceField.Name, false), new HTML_TCell(html.ToString(), false));
			row.Cells[1].Width = new Unit("100%");
			row.Cells[0].Wrap = false;
			row.Cells[0].BorderStyle = BorderStyle.None;
			row.Cells[1].BorderStyle = BorderStyle.None;
			tbl.Rows.Add(row);

			html = new StringWriter();
			DeliverySkladFrom.Render(html);
			row = this.AddNewRow(new HTML_TCell("Склад поставщика: ", false), new HTML_TCell(html.ToString(), false));
			row.Cells[1].Width = new Unit("100%");
			row.Cells[0].Wrap = false;
			row.Cells[0].BorderStyle = BorderStyle.None;
			row.Cells[1].BorderStyle = BorderStyle.None;
			tbl.Rows.Add(row);

			html = new StringWriter();
			DeliverySkladTo.Render(html);
			row = this.AddNewRow(new HTML_TCell("Склад плательщика: ", false), new HTML_TCell(html.ToString(), false));
			row.Cells[1].Width = new Unit("100%");
			row.Cells[0].Wrap = false;
			row.BorderStyle = BorderStyle.None;
			row.Cells[0].BorderStyle = BorderStyle.None;
			row.Cells[1].BorderStyle = BorderStyle.None;
			tbl.Rows.Add(row);

			HtmlTextWriter wr = new HtmlTextWriter(w);
			tbl.RenderControl(wr);
		}


		private void RenderRequiredMsg(System.IO.TextWriter w)
		{
			w.Write("<span style='COLOR: red' title='{0}'>", "необходимо указать запрашиваемую информацию. Сохранение документа невозможно!");
			w.Write("не указано");
			w.Write("</span>");
		}

		private void RefreshPositions()
		{
			System.IO.StringWriter w = new System.IO.StringWriter();
			RenderProductSelect(w);//Рендерим RadioButton

			RenderAddButton(w);
			RenderSkladDelivery(w);
			RenderVkl3_Positions(w);
			JS.Write("document.getElementById('divData').innerHTML={0};", AddJSArg(w.ToString()));
		}

		void RenderVkl3_Positions(System.IO.StringWriter w)
		{
			//if (ttn._Currency.Length > 0)
			//	 ttn.Currency._PersonID=ttn._Postavschik;

			string _bgColor = "gainsboro";
			if (ttn._MrisSales.Length == 0)
				return;
			V2.Docs.MRIS.Sale[] sales = ttn.MrisSales;

			string countryField = @"<td class='GridCell' noWrap>Страна происхождения</td>";

			string gtdField = @"<td class='GridCell'>ТД</td>";


			bool showCountryField = false;
			bool showGTDField = false;
			foreach (var mrisSale in ttn.MrisSales)
			{
				if (!string.IsNullOrEmpty(mrisSale._Country))
					showCountryField = true;

				if (!string.IsNullOrEmpty(mrisSale._GTD))
					showGTDField = true;
			}

			w.Write("<div style=\"OVERFLOW: auto; HEIGHT: 300px; WIDTH:100%\">");
			w.Write("<table style=\"WIDTH:100%;BORDER-COLOR:gray;BORDER-COLLAPSE: collapse;\" cellpadding=1 cellspacing=0 border=1>");
			w.Write("<tr style=\"TEXT-ALIGN:center; BACKGROUND-COLOR: {0}\" class=\"GridFirstRow GridRow\">");
			if (!IsGuid)
				w.Write("<td class='GridFirstCell GridCell' style='width:3%;'>&nbsp;</td>");
			w.Write(@"
				<td class='GridCell'>Продукт</td>
				<td class='GridCell' noWrap>Кол-во</td>
				<td class='GridCell'>Ед.</td>
				<td class='GridCell' noWrap>Цена без НДС</td>
				<td class='GridCell'>%</td>
				<td class='GridCell' noWrap>Сумма без НДС</td>
				<td class='GridCell' noWrap>Сумма НДС</td>
				<td class='GridCell'>Всего</td>
                {0}
                {1}
			</tr>",
		  showCountryField ? countryField : "",
		  showGTDField ? gtdField : "");

			System.Globalization.NumberFormatInfo nfiDouble = (System.Globalization.NumberFormatInfo)System.Globalization.NumberFormatInfo.CurrentInfo.Clone();
			nfiDouble.CurrencySymbol = "";
			nfiDouble.CurrencyDecimalDigits = 0;


			int scale = ttn.CurrencyScale, maxScale = 4;

			Pager.MaxPageNumber = (ttn.MrisSales.Length / Pager.RowsPerPage) + ((ttn.MrisSales.Length % Pager.RowsPerPage) == 0 ? 0 : 1);
			Pager.SetDisabled(false);

			int pg = Pager.RowsPerPage;
			for (int i = Pager.RowsPerPage * (Pager.CurrentPageNumber - 1); (i < ttn.MrisSales.Length) && pg != 0; i++, pg--)
			{
				V2.Docs.MRIS.Sale sl = sales[i];

				if (sl._Resource.Length != 0)
				{
					//sl.Resource._PersonID=ttn._Postavschik;
					nfiDouble.CurrencyDecimalDigits = sl.Resource.GetScale4Unit(sl._Unit, 0);
				}
				w.Write("<tr class=\"GridRow\">");

				if (!IsGuid)
				{
					w.Write("<td class='GridFirstCell GridCell' style=\"BACKGROUND-COLOR: {0}\">", _bgColor);
					w.Write("<input type='image' src='/styles/copy.gif' title='Копировать позицию документа' style='cursor: hand;' onclick=\"doSrvCmd('CopyPosition','{0}');\"/>", sl._ID);
					w.Write("<input type='image' src='/styles/delete.gif' title='Удалить позицию документа' style='cursor: hand;' onclick=\"if (confirm('Вы уверены, что хотите удалить данную позицию?'))doSrvCmdAsync('DeletePosition','{0}');\"/>", sl._ID);
					w.Write("<input type='image' src='/styles/edit.gif' title='Редактировать позицию документа' style='cursor: hand;' onclick=\"doSrvCmd('EditPosition','{0}');\"/>", sl._ID);
					w.Write("</td>");
				}

				w.Write("<td class=\"GridCell\" style=\"BACKGROUND-COLOR: {0}\">", _bgColor);
				if (sl._Resource.Length > 0)
				{
					RenderLinkResource(w, sl._Resource);
					w.Write(sl._ResourceRus);
					RenderLinkEnd(w);
				}
				w.Write("</td>");

				w.Write("<td class=\"GridCell\" noWrap align=\"right\">");
				w.Write("<table  style=\"WIDTH:100%\" cellpadiing=0 cellspacing=0 border=0>");
				w.Write("<tr class=\"\">");
				w.Write("<td style=\"WIDTH:100%; border-bottom: none;\" align=\"right\">");
				RenderEditableDiv(w, sl._ID, ttn._nfKolichestvo);
				w.Write(sl._Kolichestvo.Length == 0 ? "" : sl.Kolichestvo.ToString("C", nfiDouble));
				w.Write("</div>");
				w.Write("</td>");
				w.Write("<td style=\"border-bottom: none;\">");
				w.Write(!ttn.IsCorrected && (sl._SkladFrom.Length > 0 || sl._SkladTo.Length > 0) ? string.Format(@"<a href=# title='наборы продукта' onclick=""doSrvCmd('DistribSale','{0}');return false;""><img src=""/Styles/Detail.gif"" border=0></a>", sl._ID) : "");
				w.Write("</td>");
				w.Write("</tr>");
				RenderEndTable(w);
				w.Write("</td>");


				w.Write("<td class=\"GridCell\" align=\"center\" style=\"BACKGROUND-COLOR: {0}\">", _bgColor);
				w.Write(sl._Unit.Length == 0 ? "" : System.Web.HttpUtility.HtmlEncode(sl.Unit._SymbolRus));
				w.Write("</td>");


				w.Write("<td class=\"GridCell\" noWrap align=\"right\">");

				if (sl._CostOutNDS.Length == 0)
					RenderRequiredMsg(w);
				else
				{
					RenderEditableDiv(w, sl._ID, ttn._nfCostOutNDS);
					RenderNumber(w, sl._CostOutNDS, scale, maxScale, " ");
				}
				w.Write("</div>");
				w.Write("</td>");

				w.Write("<td class=\"GridCell\" align=\"center\" style=\"BACKGROUND-COLOR: {0}\">", _bgColor);
				if (sl._StavkaNDS.Length == 0)
					RenderRequiredMsg(w);
				else
				{

					var validatFrom = Kesco.Lib.Web.ConvertExtention.Convert.Str2DateTime(sl.StavkaNDS._ValidAtFrom);
					var validatTo = Kesco.Lib.Web.ConvertExtention.Convert.Str2DateTime(sl.StavkaNDS._ValidAtTo);


					var docDate = doc._Date.Length > 0 ? doc.Date : DateTime.Today;

					if (!(validatFrom <= docDate && validatTo > docDate))


					{
						w.Write("<span style='COLOR: red' title='{0}'>", MSG_NDS_ValidAt);
						w.Write(sl.StavkaNDS._Name.TrimEnd(new char[] { ' ', '%' }));
						w.Write("</span>");
					}
					else
					{
						w.Write(sl.StavkaNDS._Name.TrimEnd(new char[] { ' ', '%' }));
					}
				}

				w.Write("</td>");

				w.Write("<td class=\"GridCell\" align=\"right\" noWrap>");

				if (sl._SummaOutNDS.Length == 0)
					RenderRequiredMsg(w);
				else
				{
					RenderEditableDiv(w, sl._ID, ttn._nfSummaOutNDS);
					RenderNumber(w, sl._SummaOutNDS, scale, maxScale, " ");
				}
				w.Write("</div>");
				w.Write("</td>");

				w.Write("<td class=\"GridCell\" align=\"right\" noWrap>");

				if (sl._SummaOutNDS.Length == 0)
					RenderRequiredMsg(w);
				else
				{
					RenderEditableDiv(w, sl._ID, ttn._nfSummaNDS);
					RenderNumber(w, sl._SummaNDS, scale, maxScale, " ");
				}
				w.Write("</div>");
				w.Write("</td>");

				w.Write("<td class=\"GridCell\" align=\"right\" noWrap>");

				if (sl._SummaOutNDS.Length == 0)
					RenderRequiredMsg(w);
				else
				{
					RenderEditableDiv(w, sl._ID, ttn._nfVsego);
					RenderNumber(w, sl._Vsego, scale, maxScale, " ");
				}
				w.Write("</div>");

				if (showCountryField)
					if (!string.IsNullOrEmpty(sl._Country))
					{
						w.Write("<td class=\"GridCell\" align=\"left\" noWrap>");
						w.Write(sl.Country.Name);
						w.Write("</td>");
					}
					else
					{
						w.Write("<td class=\"GridCell\" align=\"left\" noWrap>");
						w.Write("</td>");
					}

				if (showGTDField)
					if (!string.IsNullOrEmpty(sl._GTD))
					{
						w.Write("<td class=\"GridCell\" align=\"left\" noWrap>");

						w.Write(@"<a href='#' onkeydown=""if(event.keyCode==13){");
						w.Write("event.returnValue=false;docView_show({0});", sl.GTD._Number);
						w.Write("}");
						w.Write(@""" onclick=""docView_show({0});"">{1}{2}</a>", sl.GTD.ID, sl.GTD._Number,
						    sl.GTD._Date.Length == 0 ? "" : " от " + sl.GTD.Date.ToString("dd.MM.yyyy") + "г.");
						w.Write("</td>");
					}
					else
					{
						w.Write("<td class=\"GridCell\" align=\"left\" noWrap>");
						w.Write("</td>");
					}

				w.Write("</td>");
				w.Write("</tr>");
			}
			RenderEndTable(w);
			w.Write("</div>");
		}


		void RenderVkl4()
		{
			System.IO.StringWriter w = new System.IO.StringWriter();

			if (!ttn.IsCorrected)
			{
				w.Write("<div style=\"WIDTH:100%\" align=\"right\">");
				w.Write("<a href=\"#\" ");
				w.Write(" onkeydown=\"if(event.keyCode==13){event.returnValue=false;doSrvCmd('EditPositionUsl','');}\" ");
				w.Write(" onclick=\"doSrvCmd('EditPositionUsl','');\">");
				w.Write("<img src=\"/styles/new.gif\" border=0>&nbsp;Добавить услугу");
				w.Write("</a></div>");
			}

			RenderUslFlags(w);
			RenderVkl4_Positions(w);
			JS.Write("document.getElementById('divData').innerHTML={0};", AddJSArg(w.ToString()));
			V3CS_RefreshButtonValidateAccess();
		}


		void RenderVkl4_Positions(System.IO.StringWriter w)
		{
			string _bgColor = "gainsboro";
			if (ttn._Usls.Length == 0)
				return;
			V2.Docs.USL.FactUsl[] sales = ttn.Usls;

			w.Write("<div style= \"OVERFLOW: auto; HEIGHT: 200px; WIDTH:100%\">");
			w.Write("<table  style=\"WIDTH:100%;BORDER-COLOR:gray;BORDER-COLLAPSE: collapse;\" cellpadding=1 cellspacing=0 border=1>");
			w.Write(@"
				<tr style=""TEXT-ALIGN:center; BACKGROUND-COLOR: {0}"" class=""GridFirstRow GridRow"">
					<td class='GridFirstCell GridCell' colspan=2>&nbsp;</td>
					<td class='GridCell'>Услуга</td>
					<td class='GridCell' title='поставщик является агентом'>П.А.</td>
					<td class='GridCell' title='плательщик является агентом'>Пл.А.</td>
					<td class='GridCell' noWrap>Кол-во</td>
					<td class='GridCell'>Ед.</td>
					<td class='GridCell' noWrap>Цена без НДС</td>
					<td class='GridCell'>%</td>
					<td class='GridCell' noWrap>Сумма без НДС</td>
					<td class='GridCell' noWrap>Сумма НДС</td>
					<td class='GridCell'>Всего</td>
				</tr>", _bgColor);

			System.Globalization.NumberFormatInfo nfiDouble = (System.Globalization.NumberFormatInfo)System.Globalization.NumberFormatInfo.CurrentInfo.Clone();
			nfiDouble.CurrencySymbol = "";
			nfiDouble.CurrencyDecimalDigits = 0;

			int scale = ttn.CurrencyScale, maxScale = 4;

			Pager.MaxPageNumber = (sales.Length / Pager.RowsPerPage) + ((sales.Length % Pager.RowsPerPage) == 0 ? 0 : 1);
			Pager.SetDisabled(false);

			int pg = Pager.RowsPerPage;
			for (int i = Pager.RowsPerPage * (Pager.CurrentPageNumber - 1); (i < sales.Length) && pg != 0; i++, pg--)
			{
				V2.Docs.USL.FactUsl sl = sales[i];

				if (sl._Resource.Length != 0)
					nfiDouble.CurrencyDecimalDigits = sl.Resource.GetScale4Unit(sl._Unit, 0);

				w.Write("<tr class=\"GridRow\">");
				w.Write("<td class='GridFirstCell GridCell' style=\"BACKGROUND-COLOR: {0}\">", _bgColor);
				w.Write(@"<a href='#' onkeydown=""if(event.keyCode==13){");
				w.Write("event.returnValue=false;doSrvCmd('EditPositionUsl','{0}');", sl._ID);
				w.Write("}");
				w.Write(@""" onclick=""doSrvCmd('EditPositionUsl','{0}');""><IMG src=""/styles/edit.gif"" tabindex='0' border=0/></a>", sl._ID);
				w.Write("</td>");

				w.Write("<td class='GridCell' style=\"BACKGROUND-COLOR: {0}\">", _bgColor);
				w.Write(@"<a href='#' onkeydown=""if(event.keyCode==13){");
				w.Write("event.returnValue=false;if (confirm('Вы уверены, что хотите удалить данную позицию?'))doSrvCmdAsync('DeletePositionUsl','{0}');", sl._ID);
				w.Write("}");
				w.Write(@""" onclick=""if (confirm('Вы уверены, что хотите удалить данную позицию?')) doSrvCmdAsync('DeletePositionUsl','{0}');""><IMG src=""/styles/delete.gif"" tabindex='0' border=0/></a>", sl._ID);
				w.Write("</td>");


				w.Write("<td class=\"GridCell\" style=\"BACKGROUND-COLOR: {0}\">", _bgColor);
				if (sl._Resource.Length > 0)
				{
					RenderLinkResource(w, sl._Resource);
					w.Write(sl._ResourceRus);
					RenderLinkEnd(w);
				}
				w.Write("</td>");

				w.Write("<td class=\"GridCell\" align=\"center\" style=\"BACKGROUND-COLOR: {0}\">", _bgColor);
				if (sl._Agent1.Equals("1"))
				{
					w.Write("<img src=\"/styles/ok.gif\" border=\"0\">");
				}
				w.Write("</td>");

				w.Write("<td class=\"GridCell\" align=\"center\" style=\"BACKGROUND-COLOR: {0}\">", _bgColor);
				if (sl._Agent2.Equals("1"))
				{
					w.Write("<img src=\"/styles/ok.gif\" border=\"0\">");
				}
				w.Write("</td>");


				w.Write("<td class=\"GridCell\" noWrap align=\"right\">");
				RenderEditableDiv(w, sl._ID, ttn._nfKolichestvo, "UpdDivUsl");
				w.Write(sl._Kolichestvo.Length == 0 ? "" : sl.Kolichestvo.ToString("C", nfiDouble));
				w.Write("</div>");
				w.Write("</td>");


				w.Write("<td class=\"GridCell\" align=\"center\" style=\"BACKGROUND-COLOR: {0}\">", _bgColor);
				w.Write(sl._Unit.Length == 0 ? "" : System.Web.HttpUtility.HtmlEncode(sl.Unit._SymbolRus));
				w.Write("</td>");

				w.Write("<td class=\"GridCell\" noWrap align=\"right\">");
				RenderEditableDiv(w, sl._ID, ttn._nfCostOutNDS, "UpdDivUsl");
				RenderNumber(w, sl._CostOutNDS, scale, maxScale, " ");
				w.Write("</div>");
				w.Write("</td>");

				w.Write("<td class=\"GridCell\" align=\"center\" style=\"BACKGROUND-COLOR: {0}\">", _bgColor);
				if (sl._StavkaNDS.Length == 0)
					RenderRequiredMsg(w);
				else
				{
					var validatFrom = Kesco.Lib.Web.ConvertExtention.Convert.Str2DateTime(sl.StavkaNDS._ValidAtFrom);
					var validatTo = Kesco.Lib.Web.ConvertExtention.Convert.Str2DateTime(sl.StavkaNDS._ValidAtTo);

					var docDate = doc._Date.Length > 0 ? doc.Date : DateTime.Today;
					if (!(validatFrom <= docDate && validatTo > docDate))						
					{
						w.Write("<span style='COLOR: red' title='{0}'>", MSG_NDS_ValidAt);
						w.Write(sl.StavkaNDS._Name.TrimEnd(new char[] { ' ', '%' }));
						w.Write("</span>");
					}
					else
					{
						w.Write(sl.StavkaNDS._Name.TrimEnd(new char[] { ' ', '%' }));
					}

				}

				w.Write("</td>");

				w.Write("<td class=\"GridCell\" align=\"right\" noWrap>");
				RenderEditableDiv(w, sl._ID, ttn._nfSummaOutNDS, "UpdDivUsl");
				RenderNumber(w, sl._SummaOutNDS, scale, maxScale, " ");
				w.Write("</div>");
				w.Write("</td>");

				w.Write("<td class=\"GridCell\" align=\"right\" noWrap>");
				RenderEditableDiv(w, sl._ID, ttn._nfSummaNDS, "UpdDivUsl");
				RenderNumber(w, sl._SummaNDS, scale, maxScale, " ");
				w.Write("</div>");
				w.Write("</td>");

				w.Write("<td class=\"GridCell\" align=\"right\" noWrap>");
				RenderEditableDiv(w, sl._ID, ttn._nfVsego, "UpdDivUsl");
				RenderNumber(w, sl._Vsego, scale, maxScale, " ");
				w.Write("</div>");
				w.Write("</td>");
				w.Write("</tr>");
				if (naborIn.Equals("1"))
					sl.RenderNaborDetails(w, 2, 3, 2);
				if (naborOut.Equals("1"))
					sl.RenderNaborOutDetails(w, 2, 3, 2);

			}
			RenderEndTable(w);
			w.Write("</div>");
		}


		void RenderVkl5()
		{
			System.IO.StringWriter w = new System.IO.StringWriter();

			RenderBeginTable(w);
			RenderControlLine(w, ttn.DoverennostField._Name, Doverennost);
			RenderControlLine(w, ttn.VoditelField._Name, Voditel);
			RenderControlLine(w, ttn.AvtomobilField._Name, Avtomobil);
			RenderControlLine(w, ttn.AvtomobilNomerField._Name, AvtomobilNomer);
			RenderControlLine(w, ttn.PritsepNomerField._Name, PritsepNomer);
			RenderControlLine(w, ttn.TTNTrField._Name, TTNTr);
			RenderEndTable(w);

			JS.Write("document.getElementById('divData').innerHTML={0};", AddJSArg(w.ToString()));
		}

		private void SetPagerVisible(bool vis)
		{
			JS.Write(string.Format("if (document.getElementById('divPager')) document.getElementById('divPager').style.display='{0}';", vis ? "block" : "none"));
		}


		void ShowUslNabors(string _inx, string _check)
		{
			switch (_inx)
			{
				case "1":
					naborIn = _check.Equals("-1") ? "1" : "0";
					break;
				case "2":
					naborOut = _check.Equals("-1") ? "1" : "0";
					break;
			}
			RenderVkl4();
		}
		void RenderContactButton(System.IO.TextWriter w, string _inx)
		{
			w.Write("<a href=\"#\" onclick=\"doSrvCmd('GetContact','{0}');\" id=\"a{0}\"><img border=\"0\" src=\"/styles/contact.gif\" alt=\"выбрать адрес отличный от юридического\"></a>", _inx);
		}


		void V3CS_RefreshDogovorKurator()
		{
			System.IO.StringWriter w = new System.IO.StringWriter();
			RenderDogovorKurator(w);
			JS.Write("document.getElementById('divKurator').innerHTML={0};", AddJSArg(w.ToString()));
		}
		protected void RenderDogovorKurator(System.IO.TextWriter w)
		{
			if (ttn._Dogovor.Length == 0 || ttn.Dogovor.Unavailable || ttn.Dogovor.DataUnavailable)
				return;
			if (ttn.Dogovor._Kurator.Length == 0)
				return;
			if (ttn.Dogovor.Kurator.Unavailable)
				return;
			w.Write("<nobr>Куратор:");
			RenderEmployee(w, ttn.Dogovor.Kurator);
			w.Write("</nobr>");
		}


		void V3CS_RefreshPostavschikSklad()
		{
			System.IO.StringWriter w = new System.IO.StringWriter();
			RenderPostavschikSklad(w);
			JS.Write("if (document.getElementById('PostavschikSklad')) document.getElementById('PostavschikSklad').innerHTML={0};", AddJSArg(w.ToString()));
		}

		protected void RenderPostavschikSklad(System.IO.TextWriter w)
		{
			V2.Persons.Sklad2 s = GetSklad("1");

			if (s != null && !s.Unavailable)
			{
				w.Write("Cо склада:");
				RenderSklad(w, s);
			}
			else if (s == null && ttn._Postavschik.Length > 0 && !ttn.Postavschik.Unavailable && ttn.Postavschik.HasBProject)
			{
				w.Write("<font size='1' color='red'>- не указан склад поставщика</font><br>");
			}
		}

		void V3CS_RefreshPlatelschikSklad()
		{
			System.IO.StringWriter w = new System.IO.StringWriter();
			RenderPlatelschikSklad(w);
			JS.Write("if (document.getElementById('PlatelschikSklad')) document.getElementById('PlatelschikSklad').innerHTML={0};", AddJSArg(w.ToString()));
		}
		protected void RenderPlatelschikSklad(System.IO.TextWriter w)
		{
			V2.Persons.Sklad2 s = GetSklad("2");

			if (s != null && !s.Unavailable)
			{
				w.Write("На склад:");
				RenderSklad(w, s);
			}
			else if (s == null && ttn._Platelschik.Length > 0 && !ttn.Platelschik.Unavailable && ttn.Platelschik.HasBProject)
			{
				w.Write("<font size='1' color='red'>- не указан склад плательщика</font><br>");
			}
		}

		void RenderSklad(System.IO.TextWriter w, V2.Persons.Sklad2 s)
		{
			RenderLinkSklad(w, s._ID);
			if (s._Hranitel.Length > 0 && !s.Hranitel.Unavailable)
				w.Write(s.Name + " в " + s.Hranitel._Name);
			else
				w.Write(s.Name);
			RenderLinkEnd(w);
		}


		void V3CS_RefreshItogo()
		{
			System.IO.StringWriter w = new System.IO.StringWriter();
			RenderItogo(w);
			JS.Write("if (document.getElementById('divItogo')) document.getElementById('divItogo').innerHTML={0};", AddJSArg(w.ToString()));
		}


		protected void RenderItogo(System.IO.TextWriter w)
		{
			if (ttn._MrisSales.Length == 0 && ttn._Usls.Length == 0)
				return;
			double kol = ttn.Kolichestvo_Mris;
			string advText = "";
			int s = 3;

			if (kol > 0 && ttn.MrisSales[0]._Unit.Length > 0)
			{
				advText = "&nbsp;" + ttn.MrisSales[0].Unit._SymbolRus;
				s = ttn.MrisSales[0].Resource.GetScale4Unit(ttn.MrisSales[0]._Unit, s);
				advText += " " + ttn.GetKolichestvoUpakovka();
				advText = advText.Trim();
			}

			string _bgColorS = "gainsboro";
			string _bgColorU = "white";
			w.Write("<table style=\"WIDTH:100%;BORDER-COLLAPSE: collapse;\" cellpadding=1 cellspacing=0 border=1>");
			RenderGroupHeader(w, "<i><b>Итого по накладной:</b></i>", ((kol > 0) ? "5" : "4"), _bgColorS);
			w.Write("<tr>");
			RenderItogoTD(w, "&nbsp;", _bgColorS, "center", false, "");
			if (kol > 0)
				RenderItogoTD(w, "Кол-во", _bgColorS, "center", false, "");

			RenderItogoTD(w, "Сумма без НДС", _bgColorS, "center", false, "");
			RenderItogoTD(w, "Сумма НДС", _bgColorS, "center", false, "");
			RenderItogoTD(w, "Всего", _bgColorS, "center", false, "");
			w.Write("</tr>");

			decimal mris = (ttn._MrisSales.Length > 0 ? ttn.VsegoAll_Mris : 0);
			decimal usls = (ttn._Usls.Length > 0 ? ttn.VsegoAll_USL : 0);
			decimal vsego = mris + usls;
			string sVsego;
			int scale = ttn.CurrencyScale;

			if (ttn._MrisSales.Length > 0)
			{
				if (ttn._Usls.Length == 0)
					sVsego = RenderVsegoMoney1(vsego);
				else
					sVsego = V3.Number.FormatNumber(Kesco.Lib.Web.ConvertExtention.Convert.Decimal2Str(mris, scale), scale, scale, " ");

				w.Write("<tr >");
				RenderItogoTD(w, "Продукты:", _bgColorS, "right", false, "");
				if (kol > 0)
					RenderItogoTD(w, Kesco.Lib.Web.ConvertExtention.Convert.Double2Str(kol, 0), _bgColorU, "right", true, "", s, advText);
				RenderItogoTD(w, Kesco.Lib.Web.ConvertExtention.Convert.Decimal2Str(ttn.SummaOutNDSAll_Mris, scale), _bgColorU, "right", true, "");
				RenderItogoTD(w, Kesco.Lib.Web.ConvertExtention.Convert.Decimal2Str(ttn.SummaNDSAll_Mris, scale), _bgColorU, "right", true, "");
				RenderItogoTD(w, sVsego, _bgColorU, "right", false, "");
				w.Write("</tr>");
			}
			if (ttn._Usls.Length > 0)
			{
				if (ttn._MrisSales.Length == 0)
					sVsego = RenderVsegoMoney1(vsego);
				else
					sVsego = V3.Number.FormatNumber(Kesco.Lib.Web.ConvertExtention.Convert.Decimal2Str(usls, scale), scale, scale, " ");

				w.Write("<tr>");
				RenderItogoTD(w, "Услуги:", _bgColorS, "right", false, "");
				if (kol > 0)
					RenderItogoTD(w, "&nbsp;", _bgColorS, "right", false, "");
				RenderItogoTD(w, Kesco.Lib.Web.ConvertExtention.Convert.Decimal2Str(ttn.SummaOutNDSAll_USL, scale), _bgColorU, "right", true, "");
				RenderItogoTD(w, Kesco.Lib.Web.ConvertExtention.Convert.Decimal2Str(ttn.SummaNDSAll_USL, scale), _bgColorU, "right", true, "");
				RenderItogoTD(w, sVsego, _bgColorU, "right", false, "");
				w.Write("</tr>");
			}

			if (ttn._Usls.Length > 0 && ttn._MrisSales.Length > 0)
			{
				sVsego = RenderVsegoMoney1(vsego);

				w.Write("<tr>");
				RenderItogoTD(w, "Всего:", _bgColorS, "right", false, "");
				if (kol > 0)
					RenderItogoTD(w, "&nbsp;", _bgColorS, "right", false, "");
				RenderItogoTD(w, Kesco.Lib.Web.ConvertExtention.Convert.Decimal2Str(ttn.SummaOutNDSAll, scale), _bgColorU, "right", true, "");
				RenderItogoTD(w, Kesco.Lib.Web.ConvertExtention.Convert.Decimal2Str(ttn.SummaNDSAll, scale), _bgColorU, "right", true, "");
				RenderItogoTD(w, sVsego, _bgColorU, "right", false, "");
				w.Write("</tr>");
			}

			RenderEndTable(w);
		}

		void RenderItogoTD(System.IO.TextWriter w, string _val, string _bgColor, string _align, bool digit, string _class)
		{
			RenderItogoTD(w, _val, _bgColor, _align, digit, _class, 0, "");
		}

		void RenderItogoTD(System.IO.TextWriter w, string _val, string _bgColor, string _align, bool digit, string _class, int s, string advText)
		{
			if (s == 0)
				s = ttn.CurrencyScale;

			w.Write("<td noWrap class=\"{2}\" style=\"BACKGROUND-COLOR:{0}\" align=\"{1}\">", _bgColor, _align, (_class.Length > 0) ? _class : "");
			if (digit)
				RenderNumber(w, _val, s, s, " ");
			else
				w.Write(_val);
			w.Write(advText);
			w.Write("</td>");
		}


		protected void RenderFormula(System.IO.TextWriter w)
		{
			if (ttn._FormulaDescr.Length > 0)
				w.Write(ttn._FormulaDescr + "<br>");
		}


		void V3CS_RefreshButtonValidateAccess()
		{
			System.IO.StringWriter w = new System.IO.StringWriter();
			RenderButtonValidateAccess(w);
			JS.Write("document.getElementById('divAccess').innerHTML={0};", AddJSArg(w.ToString()));
		}
		protected void RenderButtonValidateAccess(System.IO.TextWriter w)
		{
			if (IsPrintVersion || ttn.New || ttn.Signed)
				return;
			bool fl = false;
			bool flOut = false;

			if (ttn._MrisSales.Length > 0)
			{
				System.Collections.Specialized.StringCollection col = Kesco.Lib.Web.ConvertExtention.Convert.Str2Collection(ttn._MrisSales);
				V2.Docs.MRIS.Sale mrisSale = null;


				for (int i = 0; i < col.Count; i++)
				{
					mrisSale = new V2.Docs.MRIS.Sale(col[i]);
					if (!fl && mrisSale._Nabors.Length > 0)
					{
						fl = true;
						break;
					}
					if (!flOut && mrisSale._NaborsRashod.Length > 0)
					{
						flOut = true;
					}
				}

			}
			if (fl || flOut)
				return;

			if (ttn._Usls.Length > 0)
			{
				System.Collections.Specialized.StringCollection col = Kesco.Lib.Web.ConvertExtention.Convert.Str2Collection(ttn._Usls);
				V2.Docs.USL.FactUsl usl = null;


				for (int i = 0; i < col.Count; i++)
				{
					usl = new V2.Docs.USL.FactUsl(col[i]);
					if (!fl && usl._Nabors.Length > 0)
					{
						fl = true;
						break;
					}
					if (!ttn.New && !flOut && usl.DtOUT().Rows.Count > 0)
					{
						flOut = true;
					}
				}
			}
			if (fl || flOut)
				return;
			DataTable dt = GetAccessId();
			if (dt.Rows.Count == 1)
				w.Write("<a href='#' onclick=\"if(document.activeElement==this) doSrvCmd('AccessValidate','" + dt.Rows[0][0].ToString() + "');\"><img border=0 src='/styles/InDoc.gif'>Привести в соответствие с Access</a>");
		}


		DataTable GetAccessId()
		{
			DataTable dt = new DataTable();
			SqlDataAdapter da = null;

			try
			{
				da = new SqlDataAdapter("SELECT КодСчета FROM Счета_tbl (nolock) WHERE КодДокумента=@id", Kesco.Lib.Web.Config.Settings.DS_Biznes);
				da.SelectCommand.Parameters.Add("@id", ttn._ID);
				da.Fill(dt);

				if (dt.Rows.Count != 1)
					dt.Clear();
			}
			catch (Exception) { }
			return dt;
		}


		void V3CS_RefreshButtonValidateDogovor()
		{
			System.IO.StringWriter w = new System.IO.StringWriter();
			RenderButtonValidateDogovor(w);
			JS.Write("if (document.getElementById('divDogovor')) document.getElementById('divDogovor').innerHTML={0};", AddJSArg(w.ToString()));
		}
		protected void RenderButtonValidateDogovor(System.IO.TextWriter w)
		{
			if (ttn.Signed || IsPrintVersion || ttn._Dogovor.Length == 0)
				return;
			if (ttn.Dogovor.Unavailable)
				return;
			if (ttn.Dogovor._Positions.Length == 0)
				return;
			w.Write("<div style='width:100%' align='center'><a href='#' onclick=\"doSrvCmd('DogovorValidate');\">Привести в соответствие с {0} <img border=0 src='\\styles\\InDoc.gif'></a></div>", (ttn._Prilozhenie.Length > 0) ? "приложением к договору" : "договором");
		}


		protected void RenderUslFlags(System.IO.TextWriter w)
		{
			if (ttn._Usls.Length == 0)
				return;

			System.Collections.Specialized.StringCollection col = Kesco.Lib.Web.ConvertExtention.Convert.Str2Collection(ttn._Usls);
			V2.Docs.USL.FactUsl usl = null;
			System.Text.StringBuilder sb = new System.Text.StringBuilder();
			bool fl = false;
			bool flOut = false;

			for (int i = 0; i < col.Count; i++)
			{
				usl = new V2.Docs.USL.FactUsl(col[i]);
				if (!fl && usl._Nabors.Length > 0)
				{
					fl = true;
					sb.Append("<tr>");
					sb.Append("<td>показать услуги, перевыставленные поставщиком</td>");
					sb.AppendFormat("<td><input type=checkbox id='chPostavschik' {0} onclick=\"doSrvCmdAsync('ShowUslNabors',1,this.checked);\"></td>", naborIn.Equals("1") ? "checked" : "");
					sb.Append("</tr>");
				}
				if (!ttn.New && !flOut && usl.DtOUT().Rows.Count > 0)
				{
					flOut = true;
					sb.Append("<tr>");
					sb.Append("<td>показать услуги, перевыставленные плательщиком</td>");
					sb.AppendFormat("<td><input type=checkbox id='chPlatelschik' {0} onclick=\"doSrvCmd('ShowUslNabors',2,this.checked);\"></td>", naborOut.Equals("1") ? "checked" : "");
					sb.Append("</tr>");
				}
			}

			if (sb.ToString().Length > 0)
			{
				w.Write("<table cellpadding=0 cellspacing=0>");
				w.Write(sb.ToString());
				w.Write("</table>");
			}
		}


		protected void RenderKuratorSign(System.IO.TextWriter w)
		{
			if (ttn.New || ttn._Dogovor.Length == 0 || ttn.Dogovor.Unavailable || ttn.Dogovor.DataUnavailable)
			{
				w.Write("");
				return;
			}

			V2.Docs.Doc d = new V2.Docs.Doc(ttn._Dogovor);
			if (!d.Type.ChildOf(Kesco.Lib.Web.DocTypes.DocType._Dogovor))
			{
				w.Write("");
				return;
			}

			bool fl = false;
			foreach (V2.Docs.Doc.Sign sign in ttn.Signs)
				if (sign._Employee.Equals(ttn.Dogovor._Kurator) ||
					sign._Employee4.Equals(ttn.Dogovor._Kurator))
				{
					fl = true;
					break;
				}


			if (fl)
			{
				w.Write("");
				return;
			}

			string _msg = "";

			if (this.culture.Equals("ru"))
			{
				_msg += ttn.Type.Name;
				_msg += " не подписан куратором договора";
			}
			else
			{
				_msg += ttn.Type._NameEng;
				_msg += " is not signed by the curator of the contract";
			}
			w.Write("<font color='red'>{0}</font>", _msg);
		}


		protected void RenderProductSelect(System.IO.TextWriter w)
		{
			RadioButton rd;
			HtmlTextWriter wr = new HtmlTextWriter(w);

			rd = NewRadioButton("Реализация по ресурсам", "gr");
			rd.ID = "radioButton1";
			rd.Checked = this.SelectedView == 0;
			rd.Attributes["onclick"] = "doSrvCmd('ShowResource','0');";
			rd.RenderControl(wr);

			rd = NewRadioButton("Реализация ресурсов по вагонам", "gr");
			rd.ID = "radioButton2";
			rd.Checked = this.SelectedView == 1;
			rd.Attributes["onclick"] = "doSrvCmd('ShowResource','1');";
			rd.RenderControl(wr);

			// При данном варианте табличн6ая часть строится отдельным запросом - нельзя исползовать этот вариант, если движения были изменены
			rd = NewRadioButton("Сгруппировать по ресурсу", "gr");
			rd.ID = "radioButton3";
			rd.Checked = this.SelectedView == 2;
			rd.Enabled = !(this.IsGuid || ttn.IsPropModified("mrissales"));
			rd.Attributes["onclick"] = "doSrvCmd('ShowResource','2');";
			rd.RenderControl(wr);

			if (!IsGuid && !ttn.IsCorrected)
			{
				wr.Write("<br>");

				HyperLink b = new HyperLink();
				if (ttn.New || ttn.DataUnavailable)
				{
					b.Text = "Заполнить участки отправок вагонов";
					b.NavigateUrl = string.Format("javascript:doSrvCmd('AddSumm');");
					b.ForeColor = Color.Blue;
				}
				else
				{
					b.Text = "Выбрать участки отправок вагонов";
					b.NavigateUrl = string.Format("javascript:doSrvCmd('SelectVagon');");
					b.ForeColor = Color.Blue;
				}
				b.RenderControl(wr);
			}
		}


		protected void RenderWarning(TextWriter w)
		{
			if (IsGuid)
			{
				System.Web.UI.WebControls.Label l = new System.Web.UI.WebControls.Label();
				l.ForeColor = Color.Red;
				l.Text = "Для редактирования позиций, документ сначала необходимо сохранить!</br>";

				HtmlTextWriter wr = new HtmlTextWriter(w);
				l.RenderControl(wr);
			}
		}


		protected void V3CS_RefreshBillOfLadingData()
		{
			System.IO.StringWriter w = new System.IO.StringWriter();
			RenderBillOfLadingData(w);
			JS.Write("document.getElementById('BillOfLadingData').innerHTML={0};", AddJSArg(w.ToString()));
		}


		protected void RenderBillOfLadingData(System.IO.TextWriter w)
		{
			RenderBaseDocsHTML(w, ttn.BillOfLadingField);
		}


		protected void RenderCorrectingSequel(System.IO.TextWriter w)
		{
			if (ttn.IsCorrected)
			{
				w.Write(MSG_CorrectedWith);
				RenderLinkDoc(w, ttn._CorrectingSequelDoc);
				w.Write(IsRusLocal ? ttn.CorrectingSequelDoc.FullName : ttn.CorrectingSequelDoc.FullNameEng);
				RenderLinkEnd(w);
			}
		}

		#endregion


		#region UE
		void CheckFieldDogovorUE(out bool UE)
		{
			UE = false;

			if (ttn._Dogovor.Length > 0 && !ttn.Dogovor.Unavailable && !ttn.Dogovor.DataUnavailable)
			{
				V2.Docs.Doc dc = new V2.Docs.Doc(ttn._Dogovor);
				if (dc.Type.ChildOf(Kesco.Lib.Web.DocTypes.DocType._Dogovor))
				{

					if (ttn._Prilozhenie.Length > 0 && !ttn.Prilozhenie.Unavailable && !ttn.Prilozhenie.DataUnavailable)
						UE = ttn.Prilozhenie.UE;
					else
						UE = ttn.Dogovor.UE;

					Currency.ReadOnly = UE;
				}
				else
					Currency.ReadOnly = UE;
			}
			else
				Currency.ReadOnly = UE;

			if (ttn.Signed || ttn._CorrectingDoc.Length > 0 || ttn.IsCorrected)
				Currency.ReadOnly = true;
		}

		void SetKursAndScale()
		{
			decimal kurs;
			ttn._Kurs = "";
			ttn._FormulaDescr = "";


			if (ttn._Dogovor.Length == 0)
				return;
			if (ttn.Dogovor.Unavailable || ttn.Dogovor.DataUnavailable)
				return;
			V2.Docs.Doc dc = new V2.Docs.Doc(ttn._Dogovor);

			if (!dc.Type.ChildOf(Kesco.Lib.Web.DocTypes.DocType._Dogovor))
				return;

			if (ttn.Dogovor.NameRusFull.Length > 0)
				ttn._DogovorText = ttn.Dogovor.NameRusFull;

			if (ttn._Prilozhenie.Length > 0 && !ttn.Prilozhenie.Unavailable && !ttn.Prilozhenie.DataUnavailable)
			{
				if (!ttn.Prilozhenie.UE)
					return;

				kurs = ttn.Prilozhenie.GetCoefUe2Valuta(ttn.Date);
				ttn._Currency = ttn.Prilozhenie._Valyuta;
				ttn._Kurs = (kurs == 1) ? "" : Kesco.Lib.Web.ConvertExtention.Convert.Decimal2Str(kurs, ttn.CurrencyScale * 2);
				ttn._FormulaDescr = (kurs == 1) ? "" : ttn.Prilozhenie.FormulaDescr;
				return;
			}

			if (!ttn.Dogovor.UE)
				return;

			kurs = ttn.Dogovor.GetCoefUe2Valuta(ttn.Date);
			ttn._Currency = ttn.Dogovor._Valyuta;
			ttn._Kurs = (kurs == 1) ? "" : Kesco.Lib.Web.ConvertExtention.Convert.Decimal2Str(kurs, ttn.CurrencyScale * 2);
			ttn._FormulaDescr = (kurs == 1) ? "" : ttn.Dogovor.FormulaDescr;
		}

		#endregion


		#region ShowDialog
		void GetContact(string inx, string _p, string dialogResult)
		{

			switch (inx)
			{
				case "1":
					_p = ttn._Postavschik;
					break;
				case "2":
					_p = ttn._Platelschik;
					break;
				case "3":
					_p = ttn._GOPerson;
					break;
				case "4":
					_p = ttn._GPPerson;
					break;
			}
			if (_p.Length == 0)
			{
				V3CS_Alert("Для выбора контакта необходимо указать лицо!");
				return;
			}
			if (dialogResult == null)
			{

				JS.Write("doSrvCmdAsync('GetContact','{0}','{1}',Kesco.windowShowModalDialog('contact.aspx?personid={1}&inx={0}',null,{2}));",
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
						ttn._PostavschikAddress = dialogResult;
						Postavschik.RefreshRequired = true;
						break;
					case "2":
						ttn._PlatelschikAddress = dialogResult;
						Platelschik.RefreshRequired = true;
						break;
					case "3":
						ttn._GOPersonData = SetPerson_DataInfo(ttn.GOPerson, ttn._GOPersonWesel, inx, dialogResult);
						break;
					case "4":
						ttn._GPPersonData = SetPerson_DataInfo(ttn.GPPerson, ttn._GPPersonWesel, inx, dialogResult);
						break;
				}
			}
		}

		bool CheckBeforeEditPosition()
		{
			Hashtable ht = new Hashtable();
			posEditing = true;
			CheckRequiredData(ht);

			if (ht.Count > 0)
			{
				System.IO.StringWriter w = new System.IO.StringWriter();
				bool critical = false, system = false;
				RenderOnCheckNotifications(w, ht, ref critical, ref system);
				if (critical && !system)
				{
					V3CS_Alert("Редактирование позиции документа не возможно.\n" + w.ToString());
					return false;
				}
			}

			if (Check4Changed())
				return false;

			return true;
		}

		void EditPosition(string _sl, string dialogResult)
		{
			if (dialogResult == "3")
			{
				ChannelClose();
				return;
			}

			if (!CheckBeforeEditPosition())
				return;
			bool UE;
			CheckFieldDogovorUE(out UE);

			if (_sl.Length == 0)
			{
				_sl = Kesco.Lib.Web.Entities.Entity.GetNewID();
				V2.Docs.MRIS.Sale sl = new V2.Docs.MRIS.Sale(_sl);
				V2.Persons.Sklad2 sPost = null;
				V2.Persons.Sklad2 sPl = null;

				GetSklads(ref sPost, ref sPl);

				sl.LongLiver = true;
				sl._TypeTransaction = V2.Transactions.TransactionType._Realizatsiya;
				sl._Document = ttn._ID;
				sl._SkladFrom = (sPost == null) ? "" : sPost._ID;
				sl._SkladTo = (sPl == null) ? "" : sPl._ID;
				sl._Resource = "";
				sl._ResourceRus = "";
				sl._ResourceLat = "";
				sl._Kolichestvo = "";
				sl._Unit = "";
				sl._CostOutNDS = "";
				sl._StavkaNDS = "";
				sl._SummaNDS = "";
				sl._SummaOutNDS = "";
				sl._Vsego = "";
				sl._Aktsiz = "";
				sl._Country = "";
				sl._GTD = "";
				sl._Order = "";
			}

			if (dialogResult == null)
			{
				ChannelWrite();

				JS.Write("doSrvCmd('EditPosition','{0}',Kesco.windowShowModalDialog('mris.aspx?id={0}&ue=" + ((UE) ? "1" : "0") + "&editable={1}',null,{2}));",
					_sl,
					(DocEditable && !ttn.IsCorrected) ? 1 : 0,
					AddJSArg(new V3.DialogWindowFeatures(650, 600, true, true).ToString()));

				return;
			}

			if (dialogResult.Equals("1"))
			{
				if (ttn.New || ttn.DataUnavailable)
				{
					ChannelRead();
					Url4ReloadParams = "&vknumber=3";
					OpenInDocView = false;
					this.Save();
				}
				else
				{
					ttn.LoadData();
					ttn.LoadBaseDocs();
					ttn.ReloadMrisSales();
					RenderVkl3();
					V3CS_RefreshItogo();
				}
			}
			else if (dialogResult.Equals("2"))
			{
				DeletePosition(_sl);
			}

			ChannelClose(); //очищаем, чтоб не гонять туда-сюда
		}


		void EditPositionUsl(string _sl, string dialogResult)
		{

			if (!CheckBeforeEditPosition())
				return;

			bool UE;
			CheckFieldDogovorUE(out UE);


			if (_sl.Length == 0)
			{
				_sl = Kesco.Lib.Web.Entities.Entity.GetNewID();
				V2.Docs.USL.FactUsl sl = new V2.Docs.USL.FactUsl(_sl);
				sl.LongLiver = true;
				sl._Document = ttn._ID;
				sl._Agent1 = "0";
				sl._Agent2 = "0";
				sl._Resource = "";
				sl._ResourceRus = "";
				sl._ResourceLat = "";
				sl._Kolichestvo = "";
				sl._Unit = "";
				sl._CostOutNDS = "";
				sl._StavkaNDS = "";
				sl._SummaNDS = "";
				sl._SummaOutNDS = "";
				sl._Vsego = "";
				sl._Order = "";
			}

			if (dialogResult == null)
			{
				ChannelWrite();

				JS.Write("doSrvCmd('EditPositionUsl','{0}',Kesco.windowShowModalDialog('factusl.aspx?id={0}&ue=" + ((UE) ? "1" : "0") + "&editable={1}',null,{2}));",
					_sl,
					DocEditable ? 1 : 0,
					AddJSArg(new V3.DialogWindowFeatures(550, 330, true, true).ToString()));

				return;
			}

			if (dialogResult.Equals("1"))
			{
				if (ttn.New || ttn.DataUnavailable)
				{
					ChannelRead();
					Url4ReloadParams = "&vknumber=4";
					this.Save();
				}
				else
				{
					ttn.ReloadUsls();
					RenderVkl4();
					V3CS_RefreshItogo();
				}
			}
			else if (dialogResult.Equals("2"))
			{
				DeletePositionUsl(_sl);
			}
			else if (dialogResult.Length > 0 && dialogResult.StartsWith("_"))
			{
				ChannelRead();
				ChannelClose();
				GetUsl(dialogResult.Substring(1), null);
			}
			else
				ChannelClose();

			//очищаем, чтоб не гонять туда-сюда
		}


		void DistribUsl(string _sl, string dialogResult)
		{
			if (dialogResult == null)
			{
				JS.Write("doSrvCmd('DistribUsl','{0}',Kesco.windowShowModalDialog('distribusl.aspx?dvid={0}',null,{1}));",
					_sl,
					AddJSArg(new V3.DialogWindowFeatures(600, 550, true, true).ToString()));

				return;
			}

			if (!dialogResult.Equals(""))
				JS.Write("doSrvCmd('Reload');");

		}

		void DistribSale(string _sl, string dialogResult)
		{
			if (dialogResult == null)
			{
				JS.Write("doSrvCmd('DistribSale','{0}',Kesco.windowShowModalDialog('distribdoc.aspx?dvid={0}',null,{1}));",
					_sl,
					AddJSArg(new V3.DialogWindowFeatures(600, 550, true, true).ToString()));

				return;
			}
		}


		void GetUsl(string _sl, string dialogResult)
		{
			V2.Docs.USL.FactUsl sl = new V2.Docs.USL.FactUsl(_sl);
			bool UE;
			CheckFieldDogovorUE(out UE);
			string _res = "";
			string _unit = "";
			if (sl != null)
			{
				_res = sl._Resource;
				_unit = sl._Unit;
			}

			if (dialogResult == null)
			{
				JS.Write(@"doSrvCmd('GetUsl',{0},Kesco.windowShowModalDialog('distribusl.aspx?dvid={0}&Res={1}&Unit={2}&Person={3}&Date={4}&Cur={5}','{6}',{7}));",
					_sl,
					_res,
					_unit,
					ttn._Postavschik,
					ttn._Date,
					UE ? "-1" : ttn._Currency,
					GetNaborsXML(_sl),
					AddJSArg(new V3.DialogWindowFeatures(600, 550, true, true).ToString()));

				return;
			}

			if (dialogResult.Length > 0)
				ReadXMLPositions(_sl, dialogResult);
			else
				DeletePositionUsl(_sl);

		}


		void DeleteNewUsl(string _sl, bool refresh)
		{
			System.Collections.Specialized.StringCollection col = Kesco.Lib.Web.ConvertExtention.Convert.Str2Collection(ttn._Usls);

			if (col.Contains(_sl))
				col.Remove(_sl);
			ttn._Usls = Kesco.Lib.Web.ConvertExtention.Convert.Collection2Str(col);
			if (refresh)
			{
				RenderVkl4();
				V3CS_RefreshItogo();
			}


		}
		void ReadXMLPositions(string _sl, string _xml)
		{
			DeleteNewUsl(_sl, true);


			XmlDocument doc = new XmlDocument();
			doc.LoadXml(_xml);
			System.Collections.Specialized.StringCollection col;
			System.Collections.Specialized.StringCollection colDel = new System.Collections.Specialized.StringCollection();

			V2.Docs.USL.FactUsl sl = null;
			col = Kesco.Lib.Web.ConvertExtention.Convert.Str2Collection(ttn._Usls);
			for (int i = 0; i < col.Count; i++)
			{
				sl = new V2.Docs.USL.FactUsl(col[i]);
				sl.LongLiver = true;
				if (sl._Resource.Equals(doc.DocumentElement.GetAttribute("res")) &&
					sl._Agent1.Equals("1"))
					colDel.Add(col[i]);
			}

			for (int i = 0; i < colDel.Count; i++)
				col.Remove(colDel[i]);

			ttn._Usls = Kesco.Lib.Web.ConvertExtention.Convert.Collection2Str(col);


			foreach (XmlNode n in doc.DocumentElement.ChildNodes) //создаем новые позиции
				CreatePositions(n, doc.DocumentElement.GetAttribute("res"));

		}

		void CreatePositions(XmlNode n, string _resource)
		{
			System.Collections.Specialized.StringCollection col = Kesco.Lib.Web.ConvertExtention.Convert.Str2Collection(ttn._Usls);
			V2.Docs.USL.FactUsl sl = null;
			bool fl = false;
			for (int i = 0; i < col.Count; i++)
			{
				sl = new V2.Docs.USL.FactUsl(col[i]);
				sl.LongLiver = true;
				if (sl._Resource.Equals(_resource) &&
					sl._Unit.Equals(n.Attributes["unit"].Value) &&
					sl._CostOutNDS.Equals(n.Attributes["cost"].Value) &&
					sl._StavkaNDS.Equals(n.Attributes["nds"].Value) &&
					sl._Agent1.Equals("1"))
				{
					fl = true;
					break;
				}
			}


			decimal nds = 0;
			decimal vs = 0;

			int scale = ttn.CurrencyScale;

			if (!fl)
			{
				V2.Docs.USL.FactUsl sl_New = new V2.Docs.USL.FactUsl(Kesco.Lib.Web.Entities.Entity.GetNewID());
				sl_New._Agent1 = "1";
				sl_New._Agent2 = "0";
				sl_New._Document = ttn._ID;
				sl_New._Resource = _resource;
				if (sl_New._Resource.Length == 0)
					return;
				if (sl_New.Resource.Unavailable)
					return;
				sl_New._ResourceRus = sl_New.Resource._Name;
				sl_New._ResourceLat = sl_New.Resource._NameLat;
				sl_New._Unit = n.Attributes["unit"].Value;
				sl_New._Kolichestvo = n.Attributes["kol"].Value;
				sl_New._CostOutNDS = n.Attributes["cost"].Value;
				sl_New._SummaOutNDS = n.Attributes["sum"].Value;
				sl_New._StavkaNDS = n.Attributes["nds"].Value;

				nds = Kesco.Lib.Web.ConvertExtention.Convert.Round((decimal)((double)Kesco.Lib.Web.ConvertExtention.Convert.Str2Decimal(sl_New._SummaOutNDS) * Kesco.Lib.Web.ConvertExtention.Convert.Str2Double(sl_New.StavkaNDS._Value)), scale);
				sl_New._SummaNDS = Kesco.Lib.Web.ConvertExtention.Convert.Decimal2Str(nds, scale);

				vs = nds + Kesco.Lib.Web.ConvertExtention.Convert.Str2Decimal(sl_New._SummaOutNDS);
				sl_New._Vsego = Kesco.Lib.Web.ConvertExtention.Convert.Decimal2Str(vs, scale);

				col.Add(sl_New._ID);
				sl_New.LongLiver = true;

				AddNaborRecords(n, sl_New);
				ttn._Usls = Kesco.Lib.Web.ConvertExtention.Convert.Collection2Str(col);
				SavePositionUsl(sl_New._ID);
			}
			else
			{
				if (sl == null)
					return;

				double dbl = 0;
				decimal outNds = 0;
				int rcScale = 0;

				if (sl._Resource.Length > 0 && !sl.Resource.Unavailable)
					rcScale = sl.Resource.GetScale4Unit(sl._Unit, 0);

				dbl = Kesco.Lib.Web.ConvertExtention.Convert.Str2Double(n.Attributes["kol"].Value) + Kesco.Lib.Web.ConvertExtention.Convert.Str2Double((sl._Kolichestvo.Length == 0 ? "0" : sl._Kolichestvo));
				sl._Kolichestvo = Kesco.Lib.Web.ConvertExtention.Convert.Double2Str(dbl, rcScale);

				outNds = Kesco.Lib.Web.ConvertExtention.Convert.Round(Kesco.Lib.Web.ConvertExtention.Convert.Str2Decimal(n.Attributes["sum"].Value) + Kesco.Lib.Web.ConvertExtention.Convert.Str2Decimal((sl._SummaOutNDS.Length == 0 ? "0" : sl._SummaOutNDS)), scale);
				sl._SummaOutNDS = Kesco.Lib.Web.ConvertExtention.Convert.Decimal2Str(outNds, scale);

				nds = Kesco.Lib.Web.ConvertExtention.Convert.Round((decimal)((double)outNds * Kesco.Lib.Web.ConvertExtention.Convert.Str2Double(sl.StavkaNDS._Value)), scale);
				sl._SummaNDS = Kesco.Lib.Web.ConvertExtention.Convert.Decimal2Str(nds, scale);

				vs = nds + outNds;
				sl._Vsego = Kesco.Lib.Web.ConvertExtention.Convert.Decimal2Str(vs, scale);

				AddNaborRecords(n, sl);
				sl.LongLiver = true;
				ttn._Usls = Kesco.Lib.Web.ConvertExtention.Convert.Collection2Str(col);

				SavePositionUsl(sl._ID);
			}
		}

		void AddNaborRecords(XmlNode n, V2.Docs.USL.FactUsl sl)
		{
			System.Collections.Specialized.StringCollection col = Kesco.Lib.Web.ConvertExtention.Convert.Str2Collection(sl._Nabors);

			V2.Docs.USL.NaborUsl nUsl = null;
			for (int i = 0; i < col.Count; i++)
			{
				nUsl = new V2.Docs.USL.NaborUsl(col[i]);
				if (nUsl._MoveFrom.Equals(n.Attributes["dv"].Value))
				{
					col.Remove(col[i]);
					break;
				}
			}

			nUsl = new V2.Docs.USL.NaborUsl(Kesco.Lib.Web.Entities.Entity.GetNewID());
			nUsl._Kolichestvo = n.Attributes["kol"].Value;
			nUsl._Summa = n.Attributes["sum"].Value;
			nUsl._MoveFrom = sl._ID;
			nUsl._MoveTo = n.Attributes["dv"].Value;
			nUsl._FreeKol = n.Attributes["freeKol"].Value;
			nUsl.LongLiver = true;
			col.Add(nUsl._ID);

			sl._Nabors = Kesco.Lib.Web.ConvertExtention.Convert.Collection2Str(col);
		}

		string GetNaborsXML(string _sl)
		{
			if (_sl.Length == 0)
				return "";
			V2.Docs.USL.FactUsl sl = new V2.Docs.USL.FactUsl(_sl);
			if (sl == null)
				return "";

			XmlDocument doc = new XmlDocument();
			XmlElement root = doc.CreateElement("root");
			doc.AppendChild(root);

			System.Collections.Specialized.StringCollection col = Kesco.Lib.Web.ConvertExtention.Convert.Str2Collection(ttn._Usls);

			V2.Docs.USL.FactUsl slOld = null;

			XmlElement el;
			double s = 0;
			for (int i = 0; i < col.Count; i++)
			{
				slOld = new V2.Docs.USL.FactUsl(col[i]);
				if (slOld == null)
					continue;
				if (!slOld._Resource.Equals(sl._Resource))
					continue;
				if (slOld._Nabors.Length == 0)
					continue;

				foreach (V2.Docs.USL.NaborUsl nabor in slOld.Nabors)
				{
					el = doc.CreateElement("r");
					el.SetAttribute("kol", nabor._Kolichestvo);
					el.SetAttribute("sum", nabor._Summa);
					el.SetAttribute("dv", nabor._MoveTo); // код движения на склад
					el.SetAttribute("freeKol", nabor._FreeKol); // код движения на склад

					root.AppendChild(el);
					s += nabor.Summa;
				}
			}

			root.SetAttribute("res", sl._Resource);
			root.SetAttribute("Nabor", Kesco.Lib.Web.ConvertExtention.Convert.Double2Str(s, ttn.CurrencyScale));

			return doc.OuterXml;
		}


		private void SelectVagon(string dialogResult)
		{
			if (dialogResult == null)
			{
				// формирование параметров с ограничениями по ГО/ГП для проекта выбора отправок
				string sParams = "";
				if (ttn._GOPerson.Length > 0)
					sParams += "&goperson=" + ttn._GOPerson;
				if (ttn._GOPerson.Length > 0)
					sParams += "&gpperson=" + ttn._GPPerson;
				if (ttn._GOPersonWesel.Length > 0)
					sParams += "&gowesel=" + ttn._GOPersonWesel;
				if (ttn._GOPersonWesel.Length > 0)
					sParams += "&gpwesel=" + ttn._GPPersonWesel;

				if (ttn.New || ttn.DataUnavailable)
				{
					JS.Write("doSrvCmd('SelectVagon',Kesco.windowShowModalDialog('{0}?return=2{2}',null,{1}));",
						Kesco.Lib.Web.Config.Settings.delivery_search,
						AddJSArg(new DialogWindowFeatures(800, 650, true, true).ToString()),
						sParams);
				}
				else
				{
					JS.Write("doSrvCmd('SelectVagon',Kesco.windowShowModalDialog('{0}?return=2&aktusl={1}{3}',null,{2}));",
						Kesco.Lib.Web.Config.Settings.delivery_search,
						ttn._ID,
						AddJSArg(new DialogWindowFeatures(800, 650, true, true).ToString()),
						sParams);
				}
			}
			else if (dialogResult.Length > 0)
			{
				string distinctValue = "", sameValueTTN = "";

				#region Проверка идентичности ГО/ГП, транспортных узлов в выбранных отправках

				StringDictionary values = new StringDictionary();
				ttn.GetAllGPersonsByGUID(dialogResult, ref values);

				if (values.ContainsKey("кодго"))
				{
					StringCollection colGO = Kesco.Lib.Web.ConvertExtention.Convert.Str2Collection(values["кодго"]);
					switch (colGO.Count)
					{
						case 0:
							break;
						case 1:
							if (ttn._GOPerson.Length > 0 && !colGO.Contains(ttn._GOPerson))
								sameValueTTN += (sameValueTTN.Length > 0 ? ", " : "") + ttn.GOPersonField.ToString();
							break;
						case 2:
							if (ttn._GOPerson.Length > 0)
							{
								if (!colGO.Contains(""))
									distinctValue += (distinctValue.Length > 0 ? ", " : "") + ttn.GOPersonField.ToString();
								sameValueTTN += (sameValueTTN.Length > 0 ? ", " : "") + ttn.GOPersonField.ToString();
							}
							break;
						default:
							if (ttn._GOPerson.Length > 0)
							{
								distinctValue += (distinctValue.Length > 0 ? ", " : "") + ttn.GOPersonField.ToString();
								sameValueTTN += (sameValueTTN.Length > 0 ? ", " : "") + ttn.GOPersonField.ToString();
							}
							break;
					}
				}

				if (values.ContainsKey("кодгп"))
				{
					StringCollection colGP = Kesco.Lib.Web.ConvertExtention.Convert.Str2Collection(values["кодгп"]);
					switch (colGP.Count)
					{
						case 0:
							break;
						case 1:
							if (ttn._GPPerson.Length > 0 && !colGP.Contains(ttn._GPPerson))
								sameValueTTN += (sameValueTTN.Length > 0 ? ", " : "") + ttn.GPPersonField.ToString();
							break;
						case 2:
							if (ttn._GPPerson.Length > 0)
							{
								if (!colGP.Contains(""))
									distinctValue += (distinctValue.Length > 0 ? ", " : "") + ttn.GPPersonField.ToString();
								sameValueTTN += (sameValueTTN.Length > 0 ? ", " : "") + ttn.GPPersonField.ToString();
							}
							break;
						default:
							if (ttn._GPPerson.Length > 0)
							{
								distinctValue += (distinctValue.Length > 0 ? ", " : "") + ttn.GPPersonField.ToString();
								sameValueTTN += (sameValueTTN.Length > 0 ? ", " : "") + ttn.GPPersonField.ToString();
							}
							break;
					}
				}

				if (values.ContainsKey("узелотправления"))
				{
					StringCollection colGOWesel = Kesco.Lib.Web.ConvertExtention.Convert.Str2Collection(values["узелотправления"]);
					switch (colGOWesel.Count)
					{
						case 0:
							break;
						case 1:
							if (ttn._GOPersonWesel.Length > 0 && !colGOWesel.Contains(ttn._GOPersonWesel))
								sameValueTTN += (sameValueTTN.Length > 0 ? ", " : "") + ttn.GOPersonWeselField.ToString();
							break;
						case 2:
							if (ttn._GOPersonWesel.Length > 0)
							{
								if (!colGOWesel.Contains(""))
									distinctValue += (distinctValue.Length > 0 ? ", " : "") + ttn.GOPersonWeselField.ToString();
								sameValueTTN += (sameValueTTN.Length > 0 ? ", " : "") + ttn.GOPersonWeselField.ToString();
							}
							break;
						default:
							if (ttn._GOPersonWesel.Length > 0)
							{
								distinctValue += (distinctValue.Length > 0 ? ", " : "") + ttn.GOPersonWeselField.ToString();
								sameValueTTN += (sameValueTTN.Length > 0 ? ", " : "") + ttn.GOPersonWeselField.ToString();
							}
							break;
					}
				}

				if (values.ContainsKey("узелназначения"))
				{
					StringCollection colGPWesel = Kesco.Lib.Web.ConvertExtention.Convert.Str2Collection(values["узелназначения"]);
					switch (colGPWesel.Count)
					{
						case 0:
							break;
						case 1:
							if (ttn._GPPersonWesel.Length > 0 && !colGPWesel.Contains(ttn._GPPersonWesel))
								sameValueTTN += (sameValueTTN.Length > 0 ? ", " : "") + ttn.GPPersonWeselField.ToString();
							break;
						case 2:
							if (ttn._GPPersonWesel.Length > 0)
							{
								if (!colGPWesel.Contains(""))
									distinctValue += (distinctValue.Length > 0 ? ", " : "") + ttn.GPPersonWeselField.ToString();
								sameValueTTN += (sameValueTTN.Length > 0 ? ", " : "") + ttn.GPPersonWeselField.ToString();
							}
							break;
						default:
							if (ttn._GPPersonWesel.Length > 0)
							{
								distinctValue += (distinctValue.Length > 0 ? ", " : "") + ttn.GPPersonWeselField.ToString();
								sameValueTTN += (sameValueTTN.Length > 0 ? ", " : "") + ttn.GPPersonWeselField.ToString();
							}
							break;
					}
				}

				if (distinctValue.Length > 0)
				{
					JS.Write("alert('{0}');", System.String.Format(resx.GetString("_Msg_РазныеСвойства"), distinctValue));
					V2.Docs.Doc.ClearDeliveryTemporary(dialogResult);
					return;
				}
				if (sameValueTTN.Length > 0)
				{
					JS.Write("alert('{0}');", System.String.Format(resx.GetString("_Msg_НеСовпадаютСвойства"), sameValueTTN));
					V2.Docs.Doc.ClearDeliveryTemporary(dialogResult);
					return;
				}

				#endregion

				if (ttn.New || ttn.DataUnavailable)
				{
					if (CheckBeforeEditPosition())
					{
						OpenInDocView = false;
						Url4ReloadParams = "&vknumber=3";
						Save();
						Session["NewAktTTN2"] = "1";
						Session["TempGUID"] = dialogResult;
					}
				}
				else
				{
					JS.Write("doSrvCmd('AddSumm',{0},'guid','{1}');", ttn.ID, dialogResult);
				}
			}
		}


		private void AddSumm(string id, string dialogResult, string guid)
		{
			if (ttn.New || ttn.DataUnavailable)
			{
				if (CheckBeforeEditPosition())
				{
					OpenInDocView = false;
					Url4ReloadParams = "&vknumber=3";
					Session["NewAktTTN2"] = "1";
					Session["TempGUID"] = guid;
					Save();
				}
			}
			else if (dialogResult == null) //Дилог еще не вызван
			{
				if (Session["TempGUID"] != null)
				{
					JS.Write("doSrvCmd('AddSumm','{0}',Kesco.windowShowModalDialog('AddSumm.aspx?docid={0}&shipguid={2}&sf={3}&st={4}&post={5}&plat={6}',null,{1}));",
						ttn._ID,
						AddJSArg(new DialogWindowFeatures(330, 200, true, true).ToString()),
						Session["TempGUID"],
						ttn._SkladFrom,
						ttn._SkladTo,
						ttn._Postavschik,
						ttn._Platelschik);

					Session.Remove("TempGUID");
				}
			}
			else if (dialogResult == "guid")
			{
				JS.Write("doSrvCmd('AddSumm','{0}',Kesco.windowShowModalDialog('AddSumm.aspx?docid={0}&shipguid={2}&sf={3}&st={4}&post={5}&plat={6}',null,{1}));",
					ttn._ID,
					AddJSArg(new DialogWindowFeatures(330, 200, true, true).ToString()),
					guid,
					ttn._SkladFrom,
					ttn._SkladTo,
					ttn._Postavschik,
					ttn._Platelschik);
			}
			else
			{
				if (CheckBeforeEditPosition())
				{
					string[] str = dialogResult.Split(',');

					if (str.Length == 7)
					{
						int stavkaId = int.Parse(str[1]);
						decimal summ = Kesco.Lib.Web.ConvertExtention.Convert.Str2Decimal(str[2]);
						decimal stavka = Kesco.Lib.Web.ConvertExtention.Convert.Str2Decimal(str[3]);

						ttn.FillPositionsByGuid(new Guid(str[6]), stavkaId, summ, stavka);
						ttn.SetSkladsForAllMris(str[4].Equals("0") ? "" : str[4], str[5].Equals("0") ? "" : str[5]);
						DeliverySkladFrom.Value = str[4].Equals("0") ? "" : str[4];
						DeliverySkladFrom.RefreshRequired = true;
						DeliverySkladTo.Value = str[5].Equals("0") ? "" : str[5];
						DeliverySkladTo.RefreshRequired = true;

						if (ttn.New || ttn.DataUnavailable)
						{
							OpenInDocView = false;
							Url4ReloadParams = "&vknumber=3";
							Save();
						}
						else
						{
							ttn.Save();
							RenderVkl3();
							V3CS_RefreshItogo();
						}
					}
				}
			}
		}
		#endregion

		#region FillByDocId

		#region Access
		void SetNklDataBy_Access(int accessId)
		{
			SqlDataAdapter da = null;
			DataTable dt = new DataTable();
			DataTable dtPos = new DataTable();
			DataTable dtPosUSL = new DataTable();

			try
			{
				da = new SqlDataAdapter("SELECT * FROM Счета_tbl WHERE КодСчета=@id", Kesco.Lib.Web.Config.Settings.DS_Biznes);
				da.SelectCommand.Parameters.Add("@id", accessId);
				da.Fill(dt);

				if (dt.Rows.Count != 1)
					return;

				DataRow dr = dt.Rows[0];

				ttn._Number = dr["НомерСчета"].ToString();
				ttn._Date = Kesco.Lib.Web.ConvertExtention.Convert.DateTime2Str((DateTime)dr["ДатаСчета"]);
				ttn._DateProvodki = Kesco.Lib.Web.ConvertExtention.Convert.DateTime2Str((DateTime)dr["ДатаПроводки"]);
				ttn._Currency = dr["КодВалюты"].ToString();

				ttn._Postavschik = dr["КодПродавца"].ToString();
				ttn._PostavschikAddress = dr["АдресПродавца"].ToString();
				ttn._PostavschikData = dr["ПродавецТекст"].ToString();

				if (ttn._Postavschik.Length > 0 && !ttn.Postavschik.Unavailable)
					ttn._PostavschikOKPO = ttn.Postavschik._Okpo;

				ttn._PostavschikBS = SetNklDataBy_AccessBS(dr["РСПродавца"].ToString(), ttn._Postavschik, ttn._Currency);
				PostavschikBS_InfoSet();

				ttn._SignBuhgalter = dr["ПодписьБухгалтераПродавца"].ToString();
				ttn._SignSupervisor = dr["ПодписьПродавца"].ToString();

				ttn._Platelschik = dr["КодПокупателя"].ToString();
				ttn._PlatelschikAddress = dr["АдресПокупателя"].ToString();
				ttn._PlatelschikData = dr["ПокупательТекст"].ToString();

				if (ttn._Platelschik.Length > 0 && !ttn.Platelschik.Unavailable)
					ttn._PlatelschikOKPO = ttn.Platelschik._Okpo;

				ttn._PlatelschikBS = SetNklDataBy_AccessBS(dr["РСПокупателя"].ToString(), ttn._Platelschik, ttn._Currency);
				PlatelschikBS_InfoSet();


				ttn._Dogovor = dr["КодПриложения"].ToString();
				ttn._DogovorText = dr["ДоговорТекст"].ToString();
				ttn._Primechanie = dr["Описание"].ToString();

				da = new SqlDataAdapter(@"SELECT Pos.* FROM ПозицииСчетов  Pos (nolock)
INNER JOIN TITAN.Справочники.dbo.Ресурсы Child ON Child.КодРесурса=Pos.КодРесурса
	INNER JOIN (SELECT * FROM TITAN.Справочники.dbo.Ресурсы WHERE КодРесурса=2) Parent ON Parent.L<=Child.L AND Parent.R>=Child.R
WHERE КодСчета=@id", Kesco.Lib.Web.Config.Settings.DS_Biznes);
				da.SelectCommand.Parameters.Add("@id", accessId);
				da.Fill(dtPos);

				if (dtPos.Rows.Count == 0)
					throw new Exception("У счета в старой базе нет продуктовых позиций.");

				System.Collections.Specialized.StringCollection col = new System.Collections.Specialized.StringCollection();

				bool fl = false;
				V2.Docs.MRIS.Sale sl = null;
				V2.Persons.Sklad2 sPost = null;
				V2.Persons.Sklad2 sPl = null;
				int scale = ttn.CurrencyScale;

				for (int i = 0; i < dtPos.Rows.Count; i++)
				{
					dr = dtPos.Rows[i];

					sl = new V2.Docs.MRIS.Sale(Kesco.Lib.Web.Entities.Entity.GetNewID());

					GetSklads(ref sPost, ref sPl);

					sl.LongLiver = true;
					sl._TypeTransaction = V2.Transactions.TransactionType._Realizatsiya;
					sl._Document = ttn._ID;
					sl._SkladFrom = (sPost == null) ? "" : sPost._ID;
					sl._SkladTo = (sPl == null) ? "" : sPl._ID;
					sl._Resource = dr["КодРесурса"].ToString();
					sl._ResourceRus = dr["РесурсТекст"].ToString();
					sl._ResourceLat = "";
					sl._Kolichestvo = dr["Количество"].Equals(System.DBNull.Value) ? "1" : Kesco.Lib.Web.ConvertExtention.Convert.Double2Str(Kesco.Lib.Web.ConvertExtention.Convert.Round(Kesco.Lib.Web.ConvertExtention.Convert.Str2Double(dr["Количество"].ToString()), 3), 3);
					sl._Unit = SetNklDataBy_AccessUnit(dr["КодПозиции"].ToString());
					sl._CostOutNDS = dr["Цена"].Equals(System.DBNull.Value) ? "0" : Kesco.Lib.Web.ConvertExtention.Convert.Decimal2Str(Kesco.Lib.Web.ConvertExtention.Convert.Round(Kesco.Lib.Web.ConvertExtention.Convert.Str2Decimal(dr["Цена"].ToString()), scale), scale);
					sl._StavkaNDS = SetNklDataBy_AccessStavkaNDS(dr["КодПозиции"].ToString());
					sl._SummaNDS = dr["НДС"].Equals(System.DBNull.Value) ? "0" : Kesco.Lib.Web.ConvertExtention.Convert.Decimal2Str(Kesco.Lib.Web.ConvertExtention.Convert.Round(Kesco.Lib.Web.ConvertExtention.Convert.Str2Decimal(dr["НДС"].ToString()), scale), scale);
					sl._SummaOutNDS = dr["Сумма"].Equals(System.DBNull.Value) ? "0" : Kesco.Lib.Web.ConvertExtention.Convert.Decimal2Str(Kesco.Lib.Web.ConvertExtention.Convert.Round(Kesco.Lib.Web.ConvertExtention.Convert.Str2Decimal(dr["Сумма"].ToString()), scale), scale);
					sl._Vsego = dr["Всего"].Equals(System.DBNull.Value) ? "0" : Kesco.Lib.Web.ConvertExtention.Convert.Decimal2Str(Kesco.Lib.Web.ConvertExtention.Convert.Round(Kesco.Lib.Web.ConvertExtention.Convert.Str2Decimal(dr["Всего"].ToString()), scale), scale);
					sl._Aktsiz = dr["Акциз"].Equals(System.DBNull.Value) ? "0" : Kesco.Lib.Web.ConvertExtention.Convert.Decimal2Str(Kesco.Lib.Web.ConvertExtention.Convert.Round(Kesco.Lib.Web.ConvertExtention.Convert.Str2Decimal(dr["Акциз"].ToString()), scale), scale);
					sl._Country = dr["КодСтраныПроисхождения"].ToString();
					sl._GTD = SetNklDataBy_AccessGTD(dr["КодПозиции"].ToString());

					col.Add(sl._ID);

					if (!fl && dr["КодСтанцииГО"].ToString().Length > 0 && dr["КодСтанцииГП"].ToString().Length > 0)
					{
						SetNklDataBy_AccessGOGP(dr["КодСтанцииГО"].ToString(), dr["КодСтанцииГП"].ToString());

						ttn._GOPersonData = dr["СтанцияГОТекст"].ToString();
						ttn._GPPersonData = dr["СтанцияГПТекст"].ToString();
						SetNklDataBy_AccessGoGpBS(dr["КодПозиции"].ToString());
						fl = true;
					}
				}

				ttn._MrisSales = Kesco.Lib.Web.ConvertExtention.Convert.Collection2Str(col);

				if (ttn._GOPerson.Length > 0 && !ttn.GOPerson.Unavailable)
					ttn._GOPersonOKPO = ttn.GOPerson._Okpo;


				if (ttn._GPPerson.Length > 0 && !ttn.GPPerson.Unavailable)
					ttn._GPPersonOKPO = ttn.GPPerson._Okpo;

				da = new SqlDataAdapter(@"SELECT Pos.* FROM ПозицииСчетов  Pos (nolock)
INNER JOIN TITAN.Справочники.dbo.Ресурсы Child ON Child.КодРесурса=Pos.КодРесурса
	INNER JOIN (SELECT * FROM TITAN.Справочники.dbo.Ресурсы WHERE КодРесурса=3) Parent ON Parent.L<=Child.L AND Parent.R>=Child.R
WHERE КодСчета=@id", Kesco.Lib.Web.Config.Settings.DS_Biznes);
				da.SelectCommand.Parameters.Add("@id", accessId);
				da.Fill(dtPosUSL);


				if (dtPos.Rows.Count == 0)
					return;

				col = new System.Collections.Specialized.StringCollection();

				fl = false;
				V2.Docs.USL.FactUsl usl = null;
				for (int i = 0; i < dtPosUSL.Rows.Count; i++)
				{
					dr = dtPosUSL.Rows[i];
					usl = new V2.Docs.USL.FactUsl(Kesco.Lib.Web.Entities.Entity.GetNewID());
					usl.LongLiver = true;
					usl._Document = ttn._ID;
					usl._Agent1 = "0";
					usl._Agent2 = "0";
					usl._Resource = dr["КодРесурса"].ToString();
					usl._ResourceRus = dr["РесурсТекст"].ToString();
					usl._ResourceLat = "";
					usl._Kolichestvo = dr["Количество"].Equals(System.DBNull.Value) ? "1" : Kesco.Lib.Web.ConvertExtention.Convert.Double2Str(Kesco.Lib.Web.ConvertExtention.Convert.Round(Kesco.Lib.Web.ConvertExtention.Convert.Str2Double(dr["Количество"].ToString()), 3), 3);
					usl._Unit = SetNklDataBy_AccessUnit(dr["КодПозиции"].ToString());
					usl._CostOutNDS = dr["Цена"].Equals(System.DBNull.Value) ? "0" : Kesco.Lib.Web.ConvertExtention.Convert.Decimal2Str(Kesco.Lib.Web.ConvertExtention.Convert.Round(Kesco.Lib.Web.ConvertExtention.Convert.Str2Decimal(dr["Цена"].ToString()), scale), scale);
					usl._StavkaNDS = SetNklDataBy_AccessStavkaNDS(dr["КодПозиции"].ToString());
					usl._SummaNDS = dr["НДС"].Equals(System.DBNull.Value) ? "0" : Kesco.Lib.Web.ConvertExtention.Convert.Decimal2Str(Kesco.Lib.Web.ConvertExtention.Convert.Round(Kesco.Lib.Web.ConvertExtention.Convert.Str2Decimal(dr["НДС"].ToString()), scale), scale);
					usl._SummaOutNDS = dr["Сумма"].Equals(System.DBNull.Value) ? "0" : Kesco.Lib.Web.ConvertExtention.Convert.Decimal2Str(Kesco.Lib.Web.ConvertExtention.Convert.Round(Kesco.Lib.Web.ConvertExtention.Convert.Str2Decimal(dr["Сумма"].ToString()), scale), scale);
					usl._Vsego = dr["Всего"].Equals(System.DBNull.Value) ? "0" : Kesco.Lib.Web.ConvertExtention.Convert.Decimal2Str(Kesco.Lib.Web.ConvertExtention.Convert.Round(Kesco.Lib.Web.ConvertExtention.Convert.Str2Decimal(dr["Всего"].ToString()), scale), scale);

					col.Add(usl._ID);
				}

				ttn._Usls = Kesco.Lib.Web.ConvertExtention.Convert.Collection2Str(col);
			}
			catch (Exception ex)
			{
				throw new Kesco.Lib.Log.DetailedException(ex.Message, ex, da.SelectCommand);
			}
		}


		string SetNklDataBy_AccessGTD(string _pos)
		{
			return "";
		}
		string SetNklDataBy_AccessStavkaNDS(string _pos)
		{
			DataTable dt = new DataTable();
			SqlDataAdapter da = new SqlDataAdapter(@"
SELECT КодСтавкиНДС FROM TITAN.Справочники.dbo.СтавкиНДС SNDS
WHERE CONVERT(money,Величина)=(SELECT CONVERT(money,СтавкаНДС) FROM ПозицииСчетов WHERE КодПозиции=@id)  AND КодСтавкиНДС<>1", Kesco.Lib.Web.Config.Settings.DS_Biznes);
			da.SelectCommand.Parameters.Add("@id", _pos);
			da.Fill(dt);
			if (dt.Rows.Count != 1)
				return "3";

			//if (dt.Rows[0][0].ToString().Equals("0")) return "2";

			return dt.Rows[0][0].ToString();
		}


		string SetNklDataBy_AccessUnit(string _pos)
		{
			DataTable dt = new DataTable();
			SqlDataAdapter da = new SqlDataAdapter(@"
SELECT КодЕдиницыИзмерения FROM TITAN.Справочники.dbo.ЕдиницыИзмерения
WHERE ЕдиницаРус=(SELECT CASE WHEN RTRIM(LTRIM(Единица)) IN ('тн','тн.') THEN 'т' ELSE RTRIM(LTRIM(Единица)) END Единица FROM ПозицииСчетов WHERE КодПозиции=@id)
", Kesco.Lib.Web.Config.Settings.DS_Biznes);
			da.SelectCommand.Parameters.Add("@id", _pos);
			da.Fill(dt);
			if (dt.Rows.Count != 1)
				return "";

			return dt.Rows[0][0].ToString();
		}
		string SetNklDataBy_AccessBS(string _sklad, string _person, string _valuta)
		{
			DataTable dt = new DataTable();
			SqlDataAdapter da = new SqlDataAdapter("SELECT КодСклада FROM vwСклады (nolock) WHERE (Склад=@Sklad OR IBAN=@Sklad) AND КодРаспорядителя=@Person AND КодРесурса=@Resource", Kesco.Lib.Web.Config.Settings.DS_person);
			da.SelectCommand.Parameters.Add("@Sklad", _sklad);
			da.SelectCommand.Parameters.Add("@Person", _person);
			da.SelectCommand.Parameters.Add("@Resource", _valuta);
			da.Fill(dt);

			if (dt.Rows.Count != 1)
				return "";
			return dt.Rows[0][0].ToString();
		}

		void SetNklDataBy_AccessGoGpBS(string _id)
		{
			DataTable dt = new DataTable();
			SqlDataAdapter da = new SqlDataAdapter(@"
SELECT КодСклада FROM
TITAN.Справочники.dbo.vwСклады
WHERE (SELECT CASE WHEN БанковскиеРеквизитыГО IS NULL THEN '' ELSE LEFT(SUBSTRING(БанковскиеРеквизитыГО,CHARINDEX('№',БанковскиеРеквизитыГО)+1, LEN(БанковскиеРеквизитыГО)),20) END БР  FROM ПозицииСчетов WHERE КодПозиции=@id) IN (Склад,IBAN)", Kesco.Lib.Web.Config.Settings.DS_Biznes);
			da.SelectCommand.Parameters.Add("@id", _id);
			da.Fill(dt);

			if (dt.Rows.Count == 1)
			{
				ttn._GOPersonBS = dt.Rows[0][0].ToString();
				GOPersonBS_InfoSet();
			}

			dt.Clear();
			da.SelectCommand.Parameters.Clear();

			da = new SqlDataAdapter(@"
SELECT КодСклада FROM
TITAN.Справочники.dbo.vwСклады
WHERE (SELECT CASE WHEN БанковскиеРеквизитыГП IS NULL THEN '' ELSE LEFT(SUBSTRING(БанковскиеРеквизитыГП,CHARINDEX('№',БанковскиеРеквизитыГП)+1, LEN(БанковскиеРеквизитыГП)),20) END БР  FROM ПозицииСчетов WHERE КодПозиции=@id) IN (Склад,IBAN)", Kesco.Lib.Web.Config.Settings.DS_Biznes);
			da.SelectCommand.Parameters.Add("@id", _id);
			da.Fill(dt);

			if (dt.Rows.Count == 1)
			{
				ttn._GPPersonBS = dt.Rows[0][0].ToString();
				GPPersonBS_InfoSet();
			}
		}

		void SetNklDataBy_AccessGOGP(string _go, string _gp)
		{
			DataTable dt = new DataTable();
			string _sql = "SELECT * FROM СтанцииЖДПредприятия WHERE КодСтанцииЖДПредприятия=@id";
			SqlDataAdapter da = new SqlDataAdapter(_sql, Kesco.Lib.Web.Config.Settings.DS_Biznes);
			da.SelectCommand.Parameters.Add("@id", _go);
			da.Fill(dt);
			if (dt.Rows.Count == 1)
			{
				ttn._GOPerson = dt.Rows[0]["КодОрганизации"].ToString();
				if (!dt.Rows[0]["КодМПС"].ToString().Equals("0"))
					ttn._GOPersonWesel = dt.Rows[0]["КодМПС"].ToString();
			}
			da.SelectCommand.Parameters.Clear();
			dt.Clear();
			da.SelectCommand.Parameters.Add("@id", _gp);
			da.Fill(dt);
			if (dt.Rows.Count == 1)
			{
				ttn._GPPerson = dt.Rows[0]["КодОрганизации"].ToString();
				if (!dt.Rows[0]["КодМПС"].ToString().Equals("0"))
					ttn._GPPersonWesel = dt.Rows[0]["КодМПС"].ToString();
			}

		}


		void NklClear()
		{
			ttn._Number =
				ttn._Date =
				ttn._DateProvodki =
				ttn._Currency =
				ttn._Postavschik =
				ttn._PostavschikAddress =
				ttn._PostavschikBS =
				ttn._PostavschikBSData =
				ttn._SignBuhgalter =
				ttn._SignBuhgalterPost =
				ttn._PostavschikData =
				ttn._PostavschikOKPO =
				ttn._SignSupervisor =
				ttn._SignSupervisorPost =
				ttn._Platelschik =
				ttn._PlatelschikAddress =
				ttn._PlatelschikBS =
				ttn._PlatelschikBSData =
				ttn._PlatelschikData =
				ttn._PlatelschikOKPO =
				ttn._Dogovor =
				ttn._DogovorText =
				ttn._Prilozhenie =

				ttn._GOPerson =
				ttn._GOPersonBS =
				ttn._GOPersonBSData =
				ttn._GOPersonOKPO =
				ttn._GOPersonData =
				ttn._GOPersonNote =
				ttn._GOPersonWesel =

				ttn._GPPerson =
				ttn._GPPersonBS =
				ttn._GPPersonBSData =
				ttn._GPPersonOKPO =
				ttn._GPPersonData =
				ttn._GPPersonNote =
				ttn._GPPersonWesel =


			ttn._Description =
				ttn._Primechanie =

				ttn._Usls = "";
			ttn._MrisSales = "";


		}

		void AccessValidate(string accessId)
		{
			NklClear();
			SetNklDataBy_Access(int.Parse(accessId));

			V3CS_RefreshNumber();
			RenderVkl3();
			V3CS_RefreshItogo();
		}
		#endregion

		#region Dogovor
		void DogovorValidate()
		{
			if (ttn._Dogovor.Length == 0)
			{
				JS.Write("alert('Укажите договор!');");
				return;
			}
			if (ttn.Dogovor.Unavailable)
			{
				JS.Write("alert('Договор не доступен!');");
				return;
			}
			if (ttn._Prilozhenie.Length > 0 && ttn.Prilozhenie.Unavailable)
			{
				JS.Write("alert('Приложение не доступно!');");
				return;
			}
			if (ttn.Dogovor._Positions.Length == 0)
			{
				JS.Write("alert('У договора не ни одной позиции!');");
				return;
			}
			if (ttn._Prilozhenie.Length > 0 && ttn.Prilozhenie._Positions.Length == 0)
			{
				JS.Write("alert('У приложения не ни одной позиции!');");
				return;
			}


			if (ttn._Prilozhenie.Length > 0)
				DogovorValidate_FillPostions(ttn.Prilozhenie.Positions);
			else
				DogovorValidate_FillPostions(ttn.Dogovor.Positions);

			RenderVkl3();
			V3CS_RefreshItogo();

		}

		void DogovorValidate_FillPostions(V2.Docs.Dogovora.Dogovor.Position[] postions)
		{
			V2.Docs.MRIS.Sale sl = null;
			V2.Persons.Sklad2 sPost = null;
			V2.Persons.Sklad2 sPl = null;
			System.Collections.Specialized.StringCollection col = new System.Collections.Specialized.StringCollection();

			foreach (V2.Docs.Dogovora.Dogovor.Position p in postions)
			{
				if (p._Resource.Length == 0)
					continue;
				if (p.Resource.Unavailable)
					continue;
				if (!p.Resource.ChildOf("2"))
					continue;

				sl = new V2.Docs.MRIS.Sale(Kesco.Lib.Web.Entities.Entity.GetNewID());
				sl.LongLiver = true;

				sl._TypeTransaction = V2.Transactions.TransactionType._Realizatsiya;
				sl._Document = ttn._ID;
				sl._SkladFrom = (sPost == null) ? "" : sPost._ID;
				sl._SkladTo = (sPl == null) ? "" : sPl._ID;
				sl._Resource = p._Resource;
				sl._ResourceRus = sl.Resource._Name;
				sl._ResourceLat = sl.Resource._NameLat;
				sl._Kolichestvo = p._Kolichestvo.Length == 0 ? "1" : p._Kolichestvo;
				sl._Unit = p._Unit.Length > 0 ? p._Unit : sl.Resource._Unit;

				sl._CostOutNDS = p._Cost.Length > 0 ? p._Cost : "0";
				sl._StavkaNDS = p._RateVAT.Length > 0 ? p._RateVAT : Kesco.Lib.Web.Config.Settings.NDS_ID_DEFAULT;
				sl.Recalc(this, "", "2", "CostOutNDS", "0", 2);

				sl._Aktsiz = "0";
				sl._Country = "";
				sl._GTD = "";

				col.Add(sl._ID);
			}

			ttn._MrisSales = Kesco.Lib.Web.ConvertExtention.Convert.Collection2Str(col);
		}


		void FillNklByDogovor()
		{
			System.Collections.Specialized.StringCollection linkDocs = Kesco.Lib.Web.ConvertExtention.Convert.Str2Collection(ttn._GetBaseDocs(""));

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
				ttn._Dogovor = _dogovor;
				Dogovor_InfoSet();
			}
			if (p == 1)
			{
				ttn._Prilozhenie = _prilozhenie;
				Prilozhenie_InfoSet();
			}


			if (ttn._Dogovor.Length == 0 && ttn._Prilozhenie.Length == 0)
			{
				if (docdir != V3.DocDirs.Undefined && _currentperson.Length > 0)
				{
					if (docdir == V3.DocDirs.In)
					{

						ttn._Platelschik = _currentperson;
						Platelschik_InfoClear();
						Platelschik_InfoSet();
						PlatelschikBS.TryFindSingleValue();
					}
					else
					{
						ttn._Postavschik = _currentperson;
						Postavschik_InfoClear();
						Postavschik_InfoSet();
						if (ttn._Postavschik.Length == 0)
							PostavschikBS.TryFindSingleValue();
					}

				}
			}
		}

		#endregion

		void Schet_InfoSet(string _id)
		{
			SetTTNDataBy_Schet(_id);
		}
		void SetTTNDataBy_Schet(string _id)
		{
			if (_id.Length == 0)
				return;

			V2.Docs.Doc d = new V2.Docs.Doc(_id);

			if (d.Unavailable)
			{
				return;
			}
			if (d.DataUnavailable)
			{
				return;
			}

			switch (d._Type)
			{
				case Kesco.Lib.Web.DocTypes.DocType._SchetFaktura:
					SetSchDataBy_Faktura(_id);
					break;
				default:
					break;
			}
		}


		void SetSchDataBy_Faktura(string _id)
		{
			V2.Docs.SCH.Faktura sch = new V2.Docs.SCH.Faktura(_id);

			ttn._Currency = sch._Currency;
			//Поставщик
			Postavschik_InfoClear();
			ttn._Postavschik = sch._Prodavets;
			Postavschik_InfoSet();
			ttn._PostavschikData = sch._ProdavetsName;
			ttn._PostavschikAddress = sch._ProdavetsAddress;
			ttn._SignSupervisor = sch._RukovoditelText;
			ttn._SignBuhgalter = sch._BuhgalterText;

			//плательщик
			Platelschik_InfoClear();
			ttn._Platelschik = sch._Pokupatel;
			Platelschik_InfoSet();
			ttn._PlatelschikData = sch._PokupatelName;
			ttn._PlatelschikAddress = sch._PokupatelAddress;

			//Договор
			ttn._Dogovor = sch._Dogovor;
			ttn._DogovorText = sch._DogovorText;
			ttn._Prilozhenie = sch._Prilozhenie;

			//Грузоотправитель
			GOPerson_InfoClear();
			ttn._GOPerson = sch._GOPerson;
			GOPerson_InfoSet();
			ttn._GOPersonData = sch._GOPersonData;

			//Грузополучатель
			GPPerson_InfoClear();
			ttn._GPPerson = sch._GPPerson;
			GPPerson_InfoSet();
			ttn._GPPersonData = sch._GPPersonData;

			ttn._Primechanie = sch._Primechanie;
		}


		void SetTTNDataBy_DV(int dvid)
		{
		}


		void FillTTNBy_SchetPredoplata(string docId)
		{
			V2.Docs.SCH.Predoplata sch = new V2.Docs.SCH.Predoplata(docId);
			if (sch.Unavailable || sch.DataUnavailable)
				return;

			ttn._Date = Kesco.Lib.Web.ConvertExtention.Convert.DateTime2Str(DateTime.Today);
			ttn._DateProvodki = ttn._Date;

			ttn._Currency = sch._Currency;

			ttn._Postavschik = sch._Prodavets;
			Postavschik_InfoClear();
			Postavschik_InfoSet();
			ttn._PostavschikBS = sch._ProdavetsRSSklad;
			PostavschikBS_InfoClear();
			PostavschikBS_InfoSet();

			ttn._SignSupervisor = sch._RukovoditelText;
			ttn._SignBuhgalter = sch._BuhgalterText;

			ttn._Platelschik = sch._Pokupatel;
			Platelschik_InfoClear();
			Platelschik_InfoSet();
			ttn._PlatelschikBS = sch._PokupatelRSSklad;
			PlatelschikBS_InfoClear();
			PlatelschikBS_InfoSet();

			if (sch._Dogovor.Length > 0)
			{
				ttn._Dogovor = sch._Dogovor;
				ttn._Prilozhenie = sch._Prilozhenie;
				Dogovor_InfoClear();
				Dogovor_InfoSet();
				ttn._SchetPred = docId;
			}
			else
				ttn._Dogovor = docId;

			ttn._SchetPred = docId;

			ttn._GPPerson = sch._Pokupatel;
			GPPerson_InfoClear();
			GPPerson_InfoSet();
			ttn._GPPersonBS = sch._PokupatelRSSklad;
			GPPersonBS_InfoClear();
			GPPersonBS_InfoSet();

			V2.Docs.MRIS.Sale sl = null;
			V2.Docs.USL.FactUsl usl = null;
			V2.Docs.SCH.Predoplata.Position pos = null;
			StringCollection colMRIS = new StringCollection();
			StringCollection colUSL = new StringCollection();
			StringCollection colSCH = Kesco.Lib.Web.ConvertExtention.Convert.Str2Collection(sch._Positions);

			for (int i = 0; i < colSCH.Count; i++)
			{
				pos = new V2.Docs.SCH.Predoplata.Position(colSCH[i]);

				if (pos.Resource.ChildOf("2") && pos._Unit.Length > 0)
				{
					string _sl = Kesco.Lib.Web.Entities.Entity.GetNewID();
					sl = new V2.Docs.MRIS.Sale(_sl);
					sl.LongLiver = true;
					sl._Document = ttn._ID;
					sl._TypeTransaction = V2.Transactions.TransactionType._Realizatsiya;
					sl._Resource = pos._Resource;
					sl._ResourceRus = pos._ResourceText;
					sl._ResourceLat = "";
					sl._Kolichestvo = pos._Kolichestvo;
					sl._Unit = pos._Unit;
					sl._CostOutNDS = pos._CostOutNDS;
					sl._StavkaNDS = pos._StavkaNDS;
					sl._SummaNDS = pos._SummaNDS;
					sl._SummaOutNDS = pos._SummaOutNDS;
					sl._Vsego = pos._Vsego;
					sl._Order = "";

					colMRIS.Add(sl._ID);
				}
				else if (pos.Resource.ChildOf("3"))
				{
					string _usl = Kesco.Lib.Web.Entities.Entity.GetNewID();
					usl = new V2.Docs.USL.FactUsl(_usl);
					usl.LongLiver = true;
					usl._Document = ttn._ID;
					usl._Agent1 = "0";
					usl._Agent2 = "0";
					usl._Resource = pos._Resource;
					usl._ResourceRus = pos._ResourceText;
					usl._ResourceLat = "";
					usl._Kolichestvo = pos._Kolichestvo;
					usl._Unit = pos._Unit;
					usl._CostOutNDS = pos._CostOutNDS;
					usl._StavkaNDS = pos._StavkaNDS;
					usl._SummaNDS = pos._SummaNDS;
					usl._SummaOutNDS = pos._SummaOutNDS;
					usl._Vsego = pos._Vsego;
					usl._Order = "";

					colUSL.Add(usl._ID);
				}
			}
			ttn._MrisSales = Kesco.Lib.Web.ConvertExtention.Convert.Collection2Str(colMRIS);
			ttn._Usls = Kesco.Lib.Web.ConvertExtention.Convert.Collection2Str(colUSL);
		}


		void FillTTNBy_ZvkBuy(string docId)
		{
			ZVKBuy zb = new ZVKBuy(docId);
			if (zb.Unavailable || zb.DataUnavailable)
				return;

			ttn._ZvkB = zb._ID;

			#region Проставление ГО/ГП по вытекающему из заявки ЖД реестру

			DataTable dtReestr = new DataTable();
			zb.LoadSequelDocs(Kesco.Lib.Web.DocTypes.DocType._RWReestr, "1662", dtReestr);

			string reestrIds = "";
			foreach (DataRow row in dtReestr.Rows)
				reestrIds += row[0].ToString() + ",";
			reestrIds = reestrIds.TrimEnd(',');

			if (reestrIds.Length > 0)
			{
				StringDictionary values = new StringDictionary();
				ttn.GetAllGPersonsByRWReestrs(reestrIds, ref values);

				if (values.ContainsKey("кодго"))
				{
					StringCollection col = Kesco.Lib.Web.ConvertExtention.Convert.Str2Collection(values["кодго"]);
					if (col.Count == 1)
					{
						ttn._GOPerson = col[0];

						if (values.ContainsKey("отметкиго"))
							ttn._GOPersonNote = values["отметкиго"];
					}
				}

				if (values.ContainsKey("узелотправления"))
				{
					StringCollection col = Kesco.Lib.Web.ConvertExtention.Convert.Str2Collection(values["узелотправления"]);
					if (col.Count == 1)
						ttn._GOPersonWesel = col[0];
				}

				GOPerson_InfoSet();

				if (values.ContainsKey("кодгп"))
				{
					StringCollection col = Kesco.Lib.Web.ConvertExtention.Convert.Str2Collection(values["кодгп"]);
					if (col.Count == 1)
					{
						ttn._GPPerson = col[0];

						if (values.ContainsKey("отметкигп"))
							ttn._GPPersonNote = values["отметкигп"];
					}
				}

				if (values.ContainsKey("узелназначения"))
				{
					StringCollection col = Kesco.Lib.Web.ConvertExtention.Convert.Str2Collection(values["узелназначения"]);
					if (col.Count == 1)
						ttn._GPPersonWesel = col[0];
				}

				GPPerson_InfoSet();

			}

			#endregion

			DataTable dtPred = new DataTable("Predoplata");
			zb.LoadSequelDocs(Kesco.Lib.Web.DocTypes.DocType._SchetPredoplata, "1568", dtPred);

			if (dtPred.Rows.Count == 1)
			{
				V2.Docs.SCH.Predoplata sch = new V2.Docs.SCH.Predoplata(dtPred.Rows[0][0].ToString());
				if (!sch.Unavailable && !sch.DataUnavailable)
				{
					FillTTNBy_SchetPredoplata(sch._ID);
					return;
				}
			}

			ttn._Date = Kesco.Lib.Web.ConvertExtention.Convert.DateTime2Str(DateTime.Today);
			ttn._DateProvodki = ttn._Date;

			ttn._Postavschik = zb._Prodavets;
			Postavschik_InfoClear();
			Postavschik_InfoSet();

			ttn._Platelschik = zb._Pokupatel;
			Platelschik_InfoClear();
			Platelschik_InfoSet();

			if (zb._Dogovor.Length > 0)
			{
				ttn._Dogovor = zb._Dogovor;
				ttn._Prilozhenie = zb._Prilozhenie;
				Dogovor_InfoClear();
				Dogovor_InfoSet();
			}

			string _sl = "";

			V2.Docs.MRIS.Sale pos = null;
			V2.Docs.ZVK.ZVKBuy.Position zpos = null;
			V2.Resources.Resource res = null;

			StringCollection colTtn = new StringCollection();
			StringCollection colZvk = Kesco.Lib.Web.ConvertExtention.Convert.Str2Collection(zb._Positions);

			bool dogAccess = (ttn._Dogovor.Length > 0 && !ttn.Dogovor.Unavailable && !ttn.Dogovor.DataUnavailable && ttn.Dogovor._Positions.Length > 0);

			for (int i = 0; i < colZvk.Count; i++)
			{
				zpos = new V2.Docs.ZVK.ZVKBuy.Position(colZvk[i]);

				_sl = Kesco.Lib.Web.Entities.Entity.GetNewID();
				pos = new V2.Docs.MRIS.Sale(_sl);
				pos.LongLiver = true;
				pos._Document = ttn._ID;

				pos._Resource = zpos._Resource;
				if (pos._Resource.Length > 0)
				{
					res = new V2.Resources.Resource(pos._Resource);
					pos._ResourceRus = res._Name;
					pos._ResourceLat = res._NameLat;
				}

				pos._Kolichestvo = zpos._Kolichestvo;
				pos._Unit = zpos._Unit;
				if (dogAccess)
				{
					foreach (V2.Docs.Dogovora.Dogovor.Position posD in ttn.Dogovor.Positions)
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

				colTtn.Add(pos._ID);
			}
			ttn._MrisSales = Kesco.Lib.Web.ConvertExtention.Convert.Collection2Str(colTtn);
		}

		#endregion

		#region Copy

		void SetTTNDataBy_TTN(V2.Docs.Doc d)
		{
			SetTTNDataBy_TTN(d, false);
		}


		void SetTTNDataBy_TTN(V2.Docs.Doc d, bool copyDeliveryPositions)
		{
			V2.Docs.SCH.Nakladnaya nklCopy = new V2.Docs.SCH.Nakladnaya(d._ID);

			ttn._Date = nklCopy._Date;
			ttn._DateProvodki = nklCopy._DateProvodki;
			ttn._Currency = nklCopy._Currency;

			ttn._Postavschik = nklCopy._Postavschik;
			ttn._PostavschikAddress = nklCopy._PostavschikAddress;
			ttn._PostavschikBS = nklCopy._PostavschikBS;
			ttn._PostavschikBSData = nklCopy._PostavschikBSData;
			ttn._SignBuhgalter = nklCopy._SignBuhgalter;
			ttn._SignBuhgalterPost = nklCopy._SignBuhgalterPost;
			ttn._PostavschikData = nklCopy._PostavschikData;
			ttn._PostavschikOKPO = nklCopy._PostavschikOKPO;
			ttn._SignSupervisor = nklCopy._SignSupervisor;
			ttn._SignSupervisorPost = nklCopy._SignSupervisorPost;

			ttn._Platelschik = nklCopy._Platelschik;
			ttn._PlatelschikAddress = nklCopy._PlatelschikAddress;
			ttn._PlatelschikBS = nklCopy._PlatelschikBS;
			ttn._PlatelschikBSData = nklCopy._PlatelschikBSData;
			ttn._PlatelschikData = nklCopy._PlatelschikData;
			ttn._PlatelschikOKPO = nklCopy._PlatelschikOKPO;

			ttn._Dogovor = nklCopy._Dogovor;
			ttn._DogovorText = nklCopy._DogovorText;
			ttn._Prilozhenie = nklCopy._Prilozhenie;

			ttn._ZvkB = nklCopy._ZvkB;
			ttn._Akkred = nklCopy._Akkred;
			ttn._BillOfLading = nklCopy._BillOfLading;
			ttn._SchetPred = nklCopy._SchetPred;

			if (nklCopy._Platezhki.Length > 0)
			{
				ttn._Platezhki = nklCopy._Platezhki;
				V3CS_RefreshPlatezhkiData();
			}

			ttn._GOPerson = nklCopy._GOPerson;
			ttn._GOPersonBS = nklCopy._GOPersonBS;
			ttn._GOPersonBSData = nklCopy._GOPersonBSData;
			ttn._GOPersonData = nklCopy._GOPersonData;
			ttn._GOPersonNote = nklCopy._GOPersonNote;
			ttn._GOPersonOKPO = nklCopy._GOPersonOKPO;
			ttn._GOPersonWesel = nklCopy._GOPersonWesel;

			ttn._GPPerson = nklCopy._GPPerson;
			ttn._GPPersonBS = nklCopy._GPPersonBS;
			ttn._GPPersonBSData = nklCopy._GPPersonBSData;
			ttn._GPPersonData = nklCopy._GPPersonData;
			ttn._GPPersonNote = nklCopy._GPPersonNote;
			ttn._GPPersonOKPO = nklCopy._GPPersonOKPO;
			ttn._GPPersonWesel = nklCopy._GPPersonWesel;

			ttn._Doverennost = nklCopy._Doverennost;
			ttn._Voditel = nklCopy._Voditel;
			ttn._Avtomobil = nklCopy._Avtomobil;
			ttn._AvtomobilNomer = nklCopy._AvtomobilNomer;
			ttn._PritsepNomer = nklCopy._PritsepNomer;

			ttn._Description = nklCopy._Description;
			ttn._Primechanie = nklCopy._Primechanie;

			System.Collections.Specialized.StringCollection colCopy = null;
			System.Collections.Specialized.StringCollection col = null;

			//Копирование продуктов
			col = new System.Collections.Specialized.StringCollection();
			colCopy = Kesco.Lib.Web.ConvertExtention.Convert.Str2Collection(nklCopy._MrisSales);

			for (int i = 0; i < colCopy.Count; i++)
			{
				V2.Docs.MRIS.Sale mrisCopy = new V2.Docs.MRIS.Sale(colCopy[i]);
				if (mrisCopy == null || mrisCopy.Unavailable)
					continue;

				V2.Docs.MRIS.Sale mris = new V2.Docs.MRIS.Sale(Kesco.Lib.Web.Entities.Entity.GetNewID());
				mris.LongLiver = true;
				mris._TypeTransaction = mrisCopy._TypeTransaction;
				mris._Document = ttn._ID;
				mris._SkladFrom = mrisCopy._SkladFrom;
				mris._SkladTo = mrisCopy._SkladTo;
				mris._Resource = mrisCopy._Resource;
				mris._ResourceRus = mrisCopy._ResourceRus;
				mris._ResourceLat = mrisCopy._ResourceLat;
				mris._Kolichestvo = mrisCopy._Kolichestvo;
				mris._Unit = mrisCopy._Unit;
				mris._MCoef = mrisCopy._MCoef;
				mris._Upakovka = mrisCopy._Upakovka;
				//	mris._MBrutto		= mrisCopy._MBrutto;

				mris._CostOutNDS = mrisCopy._CostOutNDS;
				mris._StavkaNDS = mrisCopy._StavkaNDS;
				mris._SummaNDS = mrisCopy._SummaNDS;
				mris._SummaOutNDS = mrisCopy._SummaOutNDS;
				mris._Vsego = mrisCopy._Vsego;
				mris._Aktsiz = mrisCopy._Aktsiz;
				mris._Country = mrisCopy._Country;
				mris._GTD = mrisCopy._GTD;
				mris._Order = mrisCopy._Order;
				mris._DateMove = mrisCopy._DateMove;

				if (copyDeliveryPositions)
				{
					mris._Delivery = mrisCopy._Delivery;
				}

				col.Add(mris._ID);
			}

			ttn._MrisSales = Kesco.Lib.Web.ConvertExtention.Convert.Collection2Str(col);


			//Копирование услуг
			col = new System.Collections.Specialized.StringCollection();
			colCopy = Kesco.Lib.Web.ConvertExtention.Convert.Str2Collection(nklCopy._Usls);

			for (int i = 0; i < colCopy.Count; i++)
			{
				V2.Docs.USL.FactUsl uslCopy = new V2.Docs.USL.FactUsl(colCopy[i]);
				if (uslCopy == null || uslCopy.Unavailable)
					continue;

				V2.Docs.USL.FactUsl usl = new V2.Docs.USL.FactUsl(Kesco.Lib.Web.Entities.Entity.GetNewID());
				usl.LongLiver = true;
				usl._Document = ttn._ID;
				usl._Agent1 = "0";
				usl._Agent2 = uslCopy._Agent2;
				usl._Resource = uslCopy._Resource;
				usl._ResourceRus = uslCopy._ResourceRus;
				usl._ResourceLat = uslCopy._ResourceLat;
				usl._Kolichestvo = uslCopy._Kolichestvo;
				usl._Unit = uslCopy._Unit;
				usl._CostOutNDS = uslCopy._CostOutNDS;
				usl._StavkaNDS = uslCopy._StavkaNDS;
				usl._SummaNDS = uslCopy._SummaNDS;
				usl._SummaOutNDS = uslCopy._SummaOutNDS;
				usl._Vsego = uslCopy._Vsego;

				if (copyDeliveryPositions)
				{
					usl._DeliveryID = uslCopy._DeliveryID;
					usl._Delivery = uslCopy._Delivery;
					usl._DeliveryVagon = uslCopy._DeliveryVagon;
					usl._NumVagon = uslCopy._NumVagon;
				}

				col.Add(usl._ID);
			}

			ttn._Usls = Kesco.Lib.Web.ConvertExtention.Convert.Collection2Str(col);
		}

		#endregion

		#region Save
		void SavePosition(string _sl)
		{
			if (pos != null && pos._Delivery.Length > 0 && pos.IsPropModified("shipment"))
				if (!ttn.CheckDeliveryByPersons(pos._Delivery, ttn._GOPerson, ttn._GPPerson, ttn._GOPersonWesel, ttn._GPPersonWesel))
				{
					V3CS_Alert(resx.GetString("_Msg_ОтправкаДвиженияГОГП"));
					pos._Delivery = "";
				}

			#region Обработка выбора ресурса ОАО Сланцы

			if (pos != null && Resource.DataSource.IsSlanciResource && Math.Abs(Int32.Parse(pos._Resource)) > V2.Resources.ResourceSlanci.ID_SHIFT)
			{
				V2.Resources.ResourceSlanci resSlanci = new V2.Resources.ResourceSlanci(pos._Resource);
				V2.Resources.Resource resParent = new V2.Resources.Resource(pos._ResourceParent);
				string newId = resSlanci.InsertSlanciResource(pos._Unit, resParent._UnitScale, resParent._SpecNDS, pos._ResourceParent);
				pos._Resource = newId;
			}

			#endregion

			if (ttn.New || ttn.DataUnavailable)
			{
				OpenInDocView = false;
				Url4ReloadParams = "&vknumber=3";
				Save();
			}
			else
			{
				V2.Docs.MRIS.Sale sl = new V2.Docs.MRIS.Sale(_sl);
				sl._Document = ttn._ID;
				sl._SkladFrom = DeliverySkladFrom.Value;
				sl._SkladTo = DeliverySkladTo.Value;
				sl._TypeTransaction = V2.Transactions.TransactionType._Realizatsiya;

				try
				{
					if (ttn.IsPropModified("mrissales"))
						ttn.Save();
					else if (!Check4Changed())
						ttn.ShadowSave(new ThreadStart(sl.Save));
				}
				catch (Exception ex)
				{
					V3CS_Alert("Ошибка сохранения.\n" + ex.Message);

					Kesco.Lib.Log.Logger.WriteEx(new Kesco.Lib.Log.DetailedException("Ошибка сохранения.", ex));
				}

				ttn.ReloadMrisSales();
			}
			RenderVkl3();
			V3CS_RefreshItogo();
		}


		protected void SavePositionDelivery()
		{
			try
			{
				if (pos != null && pos._Delivery.Length > 0 && pos.IsPropModified("shipment"))
					if (!ttn.CheckDeliveryByPersons(pos._Delivery, ttn._GOPerson, ttn._GPPerson, ttn._GOPersonWesel, ttn._GPPersonWesel))
					{
						V3CS_Alert(resx.GetString("_Msg_ОтправкаДвиженияГОГП"));
						pos._Delivery = "";
					}

				if (ttn.New || ttn.DataUnavailable)
				{
					OpenInDocView = false;
					Url4ReloadParams = "&vknumber=3";
					Save();
				}
				else
				{
					pos._Document = ttn._ID;
					pos._SkladFrom = DeliverySkladFrom.Value;
					pos._SkladTo = DeliverySkladTo.Value;
					pos._TypeTransaction = V2.Transactions.TransactionType._Realizatsiya;
					OpenInDocView = false;
					ttn.Save();
					ClearPositionPointer();
					RefreshViewPositions();
				}
			}
			catch (Exception ex)
			{
				V3CS_Alert("Ошибка " + ex.Message);
			}
		}
		void DelRow(string _pos)
		{
			if (!_pos.Equals(CurrentRow))
			{
				StringCollection col = Kesco.Lib.Web.ConvertExtention.Convert.Str2Collection(ttn._MrisSales);
				col.Remove(_pos);
				CurrentRow = "";
				ttn._MrisSales = Kesco.Lib.Web.ConvertExtention.Convert.Collection2Str(col);
				RefreshViewPositions();
			}
		}
		void SavePositionUsl(string _sl)
		{
			if (!ttn.New)
			{
				V2.Docs.USL.FactUsl sl = new V2.Docs.USL.FactUsl(_sl);
				try
				{
					Url4ReloadParams = "&vknumber=4";
					ttn.ShadowSave(new ThreadStart(sl.Save));
				}
				catch (Exception ex)
				{
					V3CS_Alert("Ошибка сохранения.\n" + ex.Message);

					Kesco.Lib.Log.Logger.WriteEx(new Kesco.Lib.Log.DetailedException("Ошибка сохранения.", ex));
				}

				ttn.ReloadUsls();
			}
			RenderVkl4();
			V3CS_RefreshItogo();

		}

		void DeletePosition(string _sl)
		{
			StringCollection col = null;

			col = Kesco.Lib.Web.ConvertExtention.Convert.Str2Collection(ttn._MrisSales);

			for (int i = col.Count - 1; i >= 0; i--)
				if (col[i].Equals(_sl))
					col.RemoveAt(i);


			ttn._MrisSales = Kesco.Lib.Web.ConvertExtention.Convert.Collection2Str(col);

			V2.Docs.MRIS.Sale sl = new V2.Docs.MRIS.Sale(_sl);
			if (!sl.New)
			{
				sl.Delete();
				ttn.ReloadMrisSales();
			}

			ClearValidateCurrentPos();

			RenderVkl3();
			V3CS_RefreshItogo();
		}
		void DeletePositionUsl(string _sl)
		{
			StringCollection col = null;

			col = Kesco.Lib.Web.ConvertExtention.Convert.Str2Collection(ttn._Usls);

			for (int i = col.Count - 1; i >= 0; i--)
				if (col[i].Equals(_sl))
					col.RemoveAt(i);


			ttn._Usls = Kesco.Lib.Web.ConvertExtention.Convert.Collection2Str(col);

			V2.Docs.USL.FactUsl sl = new V2.Docs.USL.FactUsl(_sl);
			if (!sl.New)
			{
				sl.Delete();
				ttn.ReloadUsls();
			}

			RenderVkl4();
			V3CS_RefreshItogo();

		}

		void CopyPosition(string copyId)
		{
			string _sl = "";
			V2.Docs.MRIS.Sale mrisCopy = new V2.Docs.MRIS.Sale(copyId);
			if (mrisCopy == null)
			{
				V3CS_Alert("Ошибка копирования!\nНе удалось получить данные для копирования.");
				return;
			}

			_sl = Kesco.Lib.Web.Entities.Entity.GetNewID();
			V2.Docs.MRIS.Sale mris = new V2.Docs.MRIS.Sale(_sl);
			mris._TypeTransaction = mrisCopy._TypeTransaction;
			mris._Document = ttn._ID;
			mris._SkladFrom = mrisCopy._SkladFrom;
			mris._SkladTo = mrisCopy._SkladTo;
			mris._Resource = mrisCopy._Resource;
			mris._ResourceRus = mrisCopy._ResourceRus;
			mris._ResourceLat = mrisCopy._ResourceLat;
			mris._Kolichestvo = mrisCopy._Kolichestvo;
			mris._Unit = mrisCopy._Unit;
			mris._MCoef = mrisCopy._MCoef;
			mris._Upakovka = mrisCopy._Upakovka;
			//	mris._MBrutto		= mrisCopy._MBrutto;

			mris._CostOutNDS = mrisCopy._CostOutNDS;
			mris._StavkaNDS = mrisCopy._StavkaNDS;
			mris._SummaNDS = mrisCopy._SummaNDS;
			mris._SummaOutNDS = mrisCopy._SummaOutNDS;
			mris._Vsego = mrisCopy._Vsego;
			mris._Aktsiz = mrisCopy._Aktsiz;
			mris._Country = mrisCopy._Country;
			mris._GTD = mrisCopy._GTD;
			mris._DateMove = mrisCopy._DateMove;
			mris._Delivery = mrisCopy._Delivery;

			StringCollection col = Kesco.Lib.Web.ConvertExtention.Convert.Str2Collection(ttn._MrisSales);
			col.Add(mris._ID);
			ttn._MrisSales = Kesco.Lib.Web.ConvertExtention.Convert.Collection2Str(col);

			ttn.Save();

			if (SelectedView == 0)                          // По ресурсам
				RefreshPositions();
			else if (SelectedView == 1)             // По вагонам
				RefreshViewPositions();
		}

		#endregion

		#region Helpers
		private RadioButton NewRadioButton(string header, string group)
		{
			RadioButton rd = new RadioButton();

			rd.Text = header;
			rd.GroupName = group;

			return rd;
		}
		#endregion

		#region Deliviries methods
		protected void RenderTableDeliveries(System.IO.TextWriter w)
		{
			Table tbl = new Table();
			TableRow row;

			tbl.CssClass = "grid8";
			tbl.CellPadding = 0;
			tbl.CellSpacing = 0;
			tbl.Width = new Unit("100%");

			row = this.AddNewRow(
				new HTML_TCell("Отправка", false),
				new HTML_TCell("Ресурс", false),

				new HTML_TCell("Кол-во", false),
				new HTML_TCell("Ед", false),
				new HTML_TCell("Цена без НДС", false),
				new HTML_TCell("%", false),
				new HTML_TCell("Сумма без НДС", false),
				new HTML_TCell("Сумма НДС", false),
				new HTML_TCell("Всего", false),
				new HTML_TCell("...", false));

			if (!IsPrintVersion && DocEditable && !IsGuid)
			{
				row.Cells.AddAt(0, new HTML_TCell(GetAddImage("imgNewRow", "NewRow", ParentId == 0), false));
				row.Cells[0].Width = new Unit("1%");

				row.Cells[1].Width = new Unit("10%");
				row.Cells[2].Width = new Unit("15%");
				row.Cells[3].Width = new Unit("10%");
				row.Cells[4].Width = new Unit("10%");
				row.Cells[5].Width = new Unit("10%");
				row.Cells[6].Width = new Unit("10%");
				row.Cells[7].Width = new Unit("10%");
				row.Cells[8].Width = new Unit("10%");
				row.Cells[9].Width = new Unit("10%");

				row.Cells[10].Width = new Unit("1%");

				if (ttn._Postavschik == Global.SlanciId)
				{
					row.Cells.AddAt(3, new HTML_TCell("Родительский ресурс", false));
					row.Cells[3].Width = new Unit("15%");
				}
			}
			else
			{
				row.Cells[0].Width = new Unit("10%");
				row.Cells[1].Width = new Unit("15%");
				row.Cells[2].Width = new Unit("10%");
				row.Cells[3].Width = new Unit("10%");
				row.Cells[4].Width = new Unit("10%");
				row.Cells[5].Width = new Unit("10%");
				row.Cells[6].Width = new Unit("10%");
				row.Cells[7].Width = new Unit("10%");
				row.Cells[8].Width = new Unit("10%");

				row.Cells[9].Width = new Unit("1%");

				if (ttn._Postavschik == Global.SlanciId)
				{
					row.Cells.AddAt(2, new HTML_TCell("Родительский ресурс", false));
					row.Cells[2].Width = new Unit("15%");
				}
			}

			row.CssClass = "gridHeader";
			tbl.Rows.Add(row);

			Pager.MaxPageNumber = (ttn.MrisSales.Length / Pager.RowsPerPage) + ((ttn.MrisSales.Length % Pager.RowsPerPage) == 0 ? 0 : 1);
			Pager.SetDisabled(false);

			int pg = Pager.RowsPerPage;
			for (int i = Pager.RowsPerPage * (Pager.CurrentPageNumber - 1); (i < ttn.MrisSales.Length) && pg != 0; i++)
			{
				V2.Docs.MRIS.Sale pos = ttn.MrisSales[i];

				if (pos._ID.Equals(CurrentRow))
				{
					row = RenderDynamicRow(pos);
				}
				else
				{
					if (pos._Resource.Length > 0)
					{
						row = RenderStaticRow(pos);
					}
				}

				tbl.Rows.Add(row);

				pg--;
			}

			HtmlTextWriter wr = new HtmlTextWriter(w);
			tbl.RenderControl(wr);
		}
		protected TableRow RenderStaticRow(V2.Docs.MRIS.Sale pos)
		{
			TableRow row = new TableRow();
			TableCell cell;

			if (!IsPrintVersion && DocEditable && !IsGuid)
			{
				cell = new TableCell();
				cell.Width = new Unit("60px");
				cell.Wrap = false;

				ImageButton btnImage;

				btnImage = new ImageButton();
				btnImage.Attributes["onclick"] = string.Format("doSrvCmd('CopyPosition','{0}');", pos._ID);
				btnImage.ImageUrl = "/styles/copy.gif";
				btnImage.Style.Add("cursor", "hand");
				cell.Controls.Add(btnImage);

				btnImage = new ImageButton();
				btnImage.Attributes["onkeydown"] = "if(event.keyCode==13){event.returnValue=false;if (confirm('Вы уверены, что хотите удалить данную позицию?'))doSrvCmdAsync('DelRow','" + pos._ID + "');}";
				btnImage.Attributes["onclick"] = "if (confirm('Вы уверены, что хотите удалить данную позицию?'))doSrvCmdAsync('DelRow','" + pos._ID + "');";
				btnImage.ImageUrl = "/styles/delete.gif";
				btnImage.Style.Add("cursor", "hand");
				cell.Controls.Add(btnImage);

				btnImage = new ImageButton();
				btnImage.Attributes["onclick"] = string.Format("doSrvCmd('EditPosDelivery','{0}');", pos._ID);
				btnImage.ImageUrl = "/styles/edit.gif";
				btnImage.Style.Add("cursor", "hand");
				cell.Controls.Add(btnImage);

				cell.HorizontalAlign = HorizontalAlign.Center;
				row.Cells.Add(cell);
			}

			V2.Docs.Deliveries.Delivery d = null;

			//Отправка
			cell = new TableCell();
			if (pos._Delivery.Length > 0)
			{
				d = pos.Delivery;

				StringWriter sw = new StringWriter();
				RenderLinkDelivery(sw, d._ID);
				sw.Write(d._NumVagon);
				RenderLinkEnd(sw);
				cell.Text = sw.ToString();

				cell.ToolTip = d._Delivery;
			}
			else
				cell.Text = "&nbsp;";
			row.Cells.Add(cell);

			//Ресурс
			cell = new TableCell();
			if (pos._Resource.Length > 0)
			{
				StringWriter sw = new StringWriter();
				RenderLinkResource(sw, pos._Resource);
				sw.Write(pos._ResourceRus);
				cell.Text = sw.ToString();
				RenderLinkEnd(sw);
			}
			else
				cell.Text = "&nbsp;";
			row.Cells.Add(cell);

			if (ttn._Postavschik == Global.SlanciId)
			{
				cell = new TableCell();
				if (pos._ResourceParent.Length > 0)
				{
					StringWriter sw = new StringWriter();
					RenderLinkResource(sw, pos._ResourceParent);
					sw.Write(pos.ResourceParent.Name);
					cell.Text = sw.ToString();
					RenderLinkEnd(sw);
				}
				else
					cell.Text = "&nbsp;";
				row.Cells.Add(cell);
			}

			if (d != null && pos._Resource != d._Resource)
			{
				cell.ForeColor = Color.Red;
				cell.ToolTip = "Ресурс не соответствует отправке";
			}

			//Количество
			cell = new TableCell();
			cell.Wrap = false;
			int scaleKol = !pos.Unavailable && pos._Resource.Length > 0 ? pos.Resource.GetScale4Unit(pos._Unit, 0) : 0;
			cell.Text = Kesco.Lib.Web.ConvertExtention.Convert.Str2Decimal(pos._Kolichestvo).ToString("N" + scaleKol.ToString());
			cell.HorizontalAlign = HorizontalAlign.Right;
			row.Cells.Add(cell);

			if (d != null && Kesco.Lib.Web.ConvertExtention.Convert.Str2Double(pos._Kolichestvo, 0) != Kesco.Lib.Web.ConvertExtention.Convert.Str2Double(d._Kolichestvo, 0))
			{
				cell.ForeColor = Color.Red;
				cell.ToolTip = "Количество не соответствует отправке";
			}

			//Ед. изм
			cell = new TableCell();
			cell.Text = pos._Unit.Length > 0 ? pos.Unit._SymbolRus : "";
			cell.HorizontalAlign = HorizontalAlign.Center;
			row.Cells.Add(cell);

			if (d != null && pos._Unit != d._Unit)
			{
				cell.ForeColor = Color.Red;
				cell.ToolTip = "Единица измерения не соответствует отправке";
			}

			//Цена без НДС
			cell = new TableCell();
			cell.Wrap = false;
			cell.Text = pos._CostOutNDS.Length > 0 ? Kesco.Lib.Web.ConvertExtention.Convert.Str2Double(pos._CostOutNDS).ToString("N2") : "";
			cell.HorizontalAlign = HorizontalAlign.Center;
			row.Cells.Add(cell);

			//%
			cell = new TableCell();
			cell.Wrap = false;
			V2.StavkaNds snds = new StavkaNds(pos._StavkaNDS);
			cell.Text = !snds.Unavailable ? snds._Name : "0 %";
			cell.HorizontalAlign = HorizontalAlign.Center;
			row.Cells.Add(cell);

			//Сумма без НДС
			cell = new TableCell();
			cell.Wrap = false;
			cell.Text = pos._SummaOutNDS.Length > 0 ? Kesco.Lib.Web.ConvertExtention.Convert.Str2Double(pos._SummaOutNDS).ToString("N2") : "";
			cell.HorizontalAlign = HorizontalAlign.Center;
			row.Cells.Add(cell);

			//Сумма НДС
			cell = new TableCell();
			cell.Wrap = false;
			cell.Text = pos._SummaNDS.Length > 0 ? Kesco.Lib.Web.ConvertExtention.Convert.Str2Double(pos._SummaNDS).ToString("N2") : "";
			cell.HorizontalAlign = HorizontalAlign.Center;
			row.Cells.Add(cell);

			//Всего
			cell = new TableCell();
			cell.Wrap = false;
			cell.Text = pos._Vsego.Length > 0 ? Kesco.Lib.Web.ConvertExtention.Convert.Str2Double(pos._Vsego).ToString("N2") : "";
			cell.HorizontalAlign = HorizontalAlign.Center;
			row.Cells.Add(cell);

			//Кнопка с наборами
			cell = new TableCell();
			System.Web.UI.WebControls.Button btn = new Button();
			btn.Text = "...";
			if (!pos.New)
				btn.ToolTip = "Открыть форму набора";
			else
				btn.ToolTip = "Набор невозможен, т.к. позиция не сохранена";
			btn.Enabled = !pos.New;
			btn.Attributes["onclick"] = string.Format("makeNabor({0})", pos._ID);
			cell.Controls.Add(btn);
			cell.Width = new Unit("20px");
			row.Cells.Add(cell);

			return row;
		}
		protected TableRow RenderDynamicRow(V2.Docs.MRIS.MRIS pos)
		{
			TableRow tblRow = new TableRow();
			TableCell cell;

			cell = new TableCell();
			cell.BorderStyle = BorderStyle.None;
			cell.Width = new Unit("40px");

			if (!IsPrintVersion && DocEditable && !IsGuid)
			{
				System.Web.UI.WebControls.ImageButton btnIamge;

				btnIamge = new ImageButton();
				btnIamge.Attributes["onclick"] = string.Format("doSrvCmd('ApplyPos','{0}');", pos._ID);
				btnIamge.ImageUrl = "/styles/Save.gif";
				btnIamge.Style.Add("cursor", "hand");
				cell.Controls.Add(btnIamge);

				btnIamge = new ImageButton();
				btnIamge.Attributes["onclick"] = string.Format("doSrvCmd('CancelPos','{0}');", pos._ID);
				btnIamge.ImageUrl = "/styles/cancel.gif";
				btnIamge.Style.Add("cursor", "hand");
				cell.Controls.Add(btnIamge);
			}
			tblRow.Cells.Add(cell);

			//Отправка
			cell = new TableCell();
			cell.BorderStyle = BorderStyle.None;
			cell.Text = string.Format("<span ID={1}>{0}</span>", Delivery.GetContent(), Delivery.ID);
			tblRow.Cells.Add(cell);

			//Ресурс
			cell = new TableCell();
			cell.BorderStyle = BorderStyle.None;
			cell.Text = Resource.GetRenderContent();
			tblRow.Cells.Add(cell);

			if (ttn._Postavschik == Global.SlanciId)
			{
				cell = new TableCell();
				cell.BorderStyle = BorderStyle.None;
				cell.Text = ResourceParent.GetRenderContent();
				tblRow.Cells.Add(cell);
			}

			//Количество
			cell = new TableCell();
			cell.Text = GetRenderEditableDiv(pos._ID, ttn._nfKolichestvo, "UpdDivDelivery", Kolichestvo.Value);
			tblRow.Cells.Add(cell);

			//Ед. изм
			cell = new TableCell();
			cell.Text = string.Format("<span ID={1}>{0}</span>", Unit.GetContent(), Unit.ID);
			tblRow.Cells.Add(cell);

			//Цена без НДС
			cell = new TableCell();
			cell.Text = GetRenderEditableDiv(pos._ID, ttn._nfCostOutNDS, "UpdDivDelivery", PriceWithoutNDS.Value);
			cell.HorizontalAlign = HorizontalAlign.Center;
			tblRow.Cells.Add(cell);

			//%
			cell = new TableCell();
			cell.Text = string.Format("<span ID={1}>{0}</span>", Percent.GetContent(), Percent.ID);
			cell.HorizontalAlign = HorizontalAlign.Center;
			tblRow.Cells.Add(cell);

			//Сумма без НДС
			cell = new TableCell();
			cell.Text = GetRenderEditableDiv(pos._ID, ttn._nfSummaOutNDS, "UpdDivDelivery", SumWithoutNDS.Value);
			cell.HorizontalAlign = HorizontalAlign.Center;
			tblRow.Cells.Add(cell);

			//Сумма НДС
			cell = new TableCell();
			cell.Text = GetRenderEditableDiv(pos._ID, ttn._nfSummaNDS, "UpdDivDelivery", SumNDS.Value);
			cell.HorizontalAlign = HorizontalAlign.Center;
			tblRow.Cells.Add(cell);

			//Всего
			cell = new TableCell();
			cell.Text = GetRenderEditableDiv(pos._ID, ttn._nfVsego, "UpdDivDelivery", SumTotal.Value);
			cell.HorizontalAlign = HorizontalAlign.Center;
			tblRow.Cells.Add(cell);

			//Кнопулька
			cell = new TableCell();
			System.Web.UI.WebControls.Button btn = new Button();
			btn.Enabled = false;
			btn.Text = "...";
			cell.Width = new Unit("20px");
			cell.Controls.Add(btn);
			tblRow.Cells.Add(cell);

			return tblRow;
		}
		protected void CancelPosition()
		{
			Pager.CurrentPageNumber = Pager.MaxPageNumber - (pos != null && pos.New && (ttn.MrisSales.Length - Pager.RowsPerPage) <= 1 ? 1 : 0);//Переходим на предыдущюю страницу

			ClearValidateCurrentPos();
			ClearPositionPointer();

			ttn.CancelLastPostions();
			ttn.ReloadPositions();
			RenderVkl3();
			V3CS_RefreshItogo();
		}
		protected void ClearValidateCurrentPos()
		{
			Delivery.ReadOnly =
			Resource.ReadOnly =
			ResourceParent.ReadOnly =
			Kolichestvo.ReadOnly =
			Unit.ReadOnly =
			PriceWithoutNDS.ReadOnly =
			Percent.ReadOnly =
			SumWithoutNDS.ReadOnly =
			SumNDS.ReadOnly =
			SumTotal.ReadOnly = true;
		}
		protected void ClearPositionPointer()
		{
			CurrentRow = "";
			pos = null;
		}
		protected void DeletePosition()
		{
			//if(PreSave())
			//{
			Pager.CurrentPageNumber = Pager.MaxPageNumber - ((ttn.MrisSales.Length - Pager.RowsPerPage) <= 1 ? 1 : 0);//Переходим на предыдущюю страницу

			//ClearValidateCurrentPos();
			ClearPositionPointer();

			//ttn.DeletePos(ElCmd.GetAttribute("arg0"));
			DelRow(ElCmd.GetAttribute("arg0"));
			//ttn.Save();
			//RefreshViewPositions();
			//}
		}
		void BindPosition()
		{
			Delivery.Binder = new V3.Binder(pos, "_Delivery");
			Delivery.ReadOnly = false;

			Unit.Binder = new V3.Binder(pos, "_Unit");
			Unit.ReadOnly = false;

			Resource.Binder = new V3.Binder(pos, "_Resource");
			Resource.ReadOnly = false;

			if (ttn._Postavschik == Global.SlanciId)
			{
				ResourceParent.Binder = new V3.Binder(pos, "_ResourceParent");
				ResourceParent.ReadOnly = false;
			}

			Kolichestvo.Binder = new V3.Binder(pos, "_Kolichestvo");
			Kolichestvo.ReadOnly = false;

			PriceWithoutNDS.Binder = new V3.Binder(pos, "_CostOutNDS");
			PriceWithoutNDS.ReadOnly = false;

			Percent.Binder = new V3.Binder(pos, "_StavkaNDS");
			Percent.ReadOnly = false;

			SumWithoutNDS.Binder = new V3.Binder(pos, "_SummaOutNDS");
			SumWithoutNDS.ReadOnly = false;

			SumNDS.Binder = new Binder(pos, "_SummaNDS");
			SumNDS.ReadOnly = false;

			SumTotal.Binder = new V3.Binder(pos, "_Vsego");
			SumTotal.ReadOnly = false;

			if (pos._Resource.Length > 0)
				Kolichestvo.MinScale = pos.Resource.GetScale4Unit(pos._Unit, 0);

		}
		void NewRow()
		{
			Pager.MaxPageNumber = Pager.MaxPageNumber + (ttn.MrisSales.Length == Pager.RowsPerPage ? 1 : 0);
			Pager.CurrentPageNumber = Pager.MaxPageNumber + (ttn.MrisSales.Length == Pager.RowsPerPage ? 1 : 0);//Переходим на последню страницу

			pos = new V2.Docs.MRIS.Sale(Kesco.Lib.Web.Entities.Entity.GetNewID());
			pos._Document = ttn._ID;
			pos.LongLiver = true;

			pos._SummaNDS = "0";
			pos._SummaOutNDS = "0";
			pos._Vsego = "0";
			pos._Kolichestvo = "0";
			pos._CostOutNDS = "0";
			pos._TypeTransaction = V2.Transactions.TransactionType._Realizatsiya;
			pos._StavkaNDS = Kesco.Lib.Web.Config.Settings.NDS_ID_DEFAULT;

			Delivery.SetFocus();

			StringCollection col = Kesco.Lib.Web.ConvertExtention.Convert.Str2Collection(ttn._MrisSales);
			col.Add(pos._ID);
			CurrentRow = pos._ID;
			ttn._MrisSales = Kesco.Lib.Web.ConvertExtention.Convert.Collection2Str(col);

			BindPosition();
			RenderVkl3();
		}
		protected void RefreshViewPositions()
		{
			System.IO.StringWriter w = new System.IO.StringWriter();
			RenderProductSelect(w);//Рендерим RadioButton

			RenderSkladDelivery(w);
			if (ttn.IsCorrected)
				ttn.RenderMrisDetailsStatic(w, false, this, Pager);
			else
				RenderTableDeliveries(w);
			JS.Write("document.getElementById('divData').innerHTML={0};", AddJSArg(w.ToString()));
		}
		protected void EditPositionDelivery()
		{
			if (pos != null)
			{
				if (!ttn.New)
				{
					ttn.CancelLastPostions();
				}
				pos = null;
			}

			pos = ttn.FindPositionByID(CurrentRow);
			if (pos != null)
			{
				BindPosition();
				RenderVkl3();
			}
		}
		#endregion

		#region Deliviries events
		private void Delivery_V3EV_Changed(KescoControl sender, ChangedEventArgs e)
		{
			if (e.NewValue.Length > 0)
			{
				V2.Docs.Deliveries.Delivery d = new V2.Docs.Deliveries.Delivery(e.NewValue);
				if (!d.Unavailable && pos != null)
				{
					pos._Unit = d._Unit;
					pos._Resource = d._Resource;

					if (pos._Resource.Length > 0 && !pos.Resource.Unavailable)
					{
						pos._ResourceRus = pos.Resource._Name;
						pos._ResourceLat = pos.Resource._NameLat;
					}

					pos._Kolichestvo = d._Kolichestvo;

					JS.Write("document.getElementById('{0}').innerHTML='{1}';", pos._ID + ttn._nfKolichestvo, pos.Kolichestvo);
				}
			}
		}


		private void Percent_V3EV_Changed(KescoControl sender, ChangedEventArgs e)
		{
			pos.Recalc(this, e.OldValue, "2", "StavkaNDS", "0", 2);

			JS.Write("document.getElementById('{0}').innerHTML='{1}';", pos._ID + ttn._nfVsego, pos._Vsego);
			JS.Write("document.getElementById('{0}').innerHTML='{1}';", pos._ID + ttn._nfSummaNDS, pos._SummaNDS);

			V3CS_RefreshItogo();
		}
		private void DeliverySkladTo_V3EV_Changed(KescoControl sender, ChangedEventArgs e)
		{
			ttn.SetSkladsForAllMris(DeliverySkladFrom.Value, DeliverySkladTo.Value);
			RenderVkl3();
			DeliverySkladTo.RefreshRequired = true;
		}

		private void DeliverySkladFrom_V3EV_Changed(KescoControl sender, ChangedEventArgs e)
		{
			ttn.SetSkladsForAllMris(DeliverySkladFrom.Value, DeliverySkladTo.Value);
			RenderVkl3();
			DeliverySkladFrom.RefreshRequired = true;
		}
		private void DeliverySkladFrom_V3EV_BeforeSearch(object sender, EventArgs e)
		{
			DeliverySkladFrom.DataSource.StoreActual.Clear();
			DeliverySkladFrom.DataSource.StoreActual.Value = (ttn._Date.Length == 0 ? DateTime.Today : ttn.Date);
			DeliverySkladFrom.DataSource.StoreActual.Enabled = DeliverySkladFrom.DataSource.StoreActual.Fixed = true;

			DeliverySkladFrom.DataSource.Rasporyaditel.Clear();
			if (ttn._Postavschik.Length == 0)
				return;
			DeliverySkladFrom.DataSource.Rasporyaditel.Add(ttn._Postavschik);
			DeliverySkladFrom.DataSource.Rasporyaditel.Enabled = DeliverySkladFrom.DataSource.Rasporyaditel.Fixed = true;
		}


		private void DeliverySkladTo_V3EV_BeforeSearch(object sender, EventArgs e)
		{
			DeliverySkladTo.DataSource.StoreActual.Clear();
			DeliverySkladTo.DataSource.StoreActual.Value = (ttn._Date.Length == 0 ? DateTime.Today : ttn.Date);
			DeliverySkladTo.DataSource.StoreActual.Enabled = DeliverySkladTo.DataSource.StoreActual.Fixed = true;

			DeliverySkladTo.DataSource.Rasporyaditel.Clear();
			if (ttn._Platelschik.Length == 0)
				return;
			DeliverySkladTo.DataSource.Rasporyaditel.Add(ttn._Platelschik);
			DeliverySkladTo.DataSource.Rasporyaditel.Enabled = DeliverySkladTo.DataSource.Rasporyaditel.Fixed = true;
		}

		#endregion

		#region Resource Group methods

		private void Resource_V3EV_Changed(KescoControl sender, ChangedEventArgs e)
		{
			if (e.OldValue.Equals(e.NewValue))
				return;

			if (pos._Resource.Length > 0)
			{
				if (Resource.DataSource.IsSlanciResource && Math.Abs(Int32.Parse(pos._Resource)) > V2.Resources.ResourceSlanci.ID_SHIFT)
				{
					pos._ResourceRus = pos._ResourceLat = pos._Unit = "";
					ResourceParent.Value = "";

					V2.Resources.ResourceSlanci resSlanci = new V2.Resources.ResourceSlanci(pos._Resource);
					if (resSlanci != null)
					{
						pos._ResourceRus = resSlanci._Name;

						if (resSlanci._UnitKesco.Length > 0)
							pos._Unit = resSlanci._UnitKesco;

						if (resSlanci._GroupKesco.Length > 0)
						{
							ResourceParent.Value = resSlanci._GroupKesco;

							V2.Resources.Resource res = new V2.Resources.Resource(resSlanci._GroupKesco);
						}
					}

					Unit.RefreshRequired = true;
					ResourceParent.RefreshRequired = true;
				}
			}
		}

		private void ResourceParent_V3EV_Changed(KescoControl sender, ChangedEventArgs e)
		{
			if (e.OldValue.Equals(e.NewValue))
				return;

			if (Resource.DataSource.IsSlanciResource)
			{
				V2.Resources.Resource res = new V2.Resources.Resource(pos._ResourceParent);

				if (pos._Unit.Length == 0)
				{
					pos._Unit = res._Unit;
					Unit.RefreshRequired = true;
				}
			}
		}


		protected void RenderTableResourceGroup(System.IO.TextWriter w)
		{
			Table tbl = new Table();
			TableRow row;

			tbl.CssClass = "grid8";
			tbl.CellPadding = 0;
			tbl.CellSpacing = 0;
			tbl.Width = new Unit("100%");

			row = this.AddNewRow
				(
					new HTML_TCell("Ресурс", false),
					new HTML_TCell("Кол-во", false),
					new HTML_TCell("Ед", false),
					new HTML_TCell("Цена без НДС", false),
					new HTML_TCell("%", false),
					new HTML_TCell("Сумма без НДС", false),
					new HTML_TCell("Сумма НДС", false),
					new HTML_TCell("Всего", false)
				);


			row.Cells[0].Width = new Unit("25%");
			row.Cells[1].Width = new Unit("5%");
			row.Cells[2].Width = new Unit("5%");
			row.Cells[3].Width = new Unit("5%");
			row.Cells[4].Width = new Unit("5%");
			row.Cells[5].Width = new Unit("5%");
			row.Cells[6].Width = new Unit("5%");
			row.Cells[7].Width = new Unit("5%");

			row.CssClass = "gridHeader";
			tbl.Rows.Add(row);

			DataTable dt = ttn.GetResourceGroup();

			Pager.MaxPageNumber = (dt.Rows.Count / Pager.RowsPerPage) + ((dt.Rows.Count % Pager.RowsPerPage) == 0 ? 0 : 1);
			Pager.CurrentPageNumber = Pager.CurrentPageNumber > Pager.MaxPageNumber ? Pager.MaxPageNumber : Pager.CurrentPageNumber;
			Pager.SetDisabled(false);

			int pg = Pager.RowsPerPage;
			for (int i = Pager.RowsPerPage * (Pager.CurrentPageNumber - 1); (i < dt.Rows.Count) && pg != 0; i++, pg--)
			{
				DataRow pos = dt.Rows[i];

				row = RenderStaticRowResourceGroup(pos);

				tbl.Rows.Add(row);
			}

			HtmlTextWriter wr = new HtmlTextWriter(w);
			tbl.RenderControl(wr);
		}
		protected TableRow RenderStaticRowResourceGroup(DataRow pos)
		{
			TableRow row = new TableRow();
			TableCell cell;

			string Resource = System.Convert.IsDBNull(pos["Ресурс"]) ? "" : pos["Ресурс"].ToString();
			decimal Kolichestvo = System.Convert.IsDBNull(pos["Количество"]) ? 0 : decimal.Parse(pos["Количество"].ToString());
			string EI = System.Convert.IsDBNull(pos["ЕдиницаРус"]) ? "" : pos["ЕдиницаРус"].ToString();
			decimal PriceOutNds = System.Convert.IsDBNull(pos["ЦенаБезНДС"]) ? 0 : decimal.Parse(pos["ЦенаБезНДС"].ToString());
			string Percent = System.Convert.IsDBNull(pos["СтавкиНДС"]) ? "" : pos["СтавкиНДС"].ToString();
			decimal SumOutNds = System.Convert.IsDBNull(pos["СуммаНДС"]) ? 0 : decimal.Parse(pos["СуммаНДС"].ToString());
			decimal SumNds = System.Convert.IsDBNull(pos["СуммаБезНДС"]) ? 0 : decimal.Parse(pos["СуммаБезНДС"].ToString());
			decimal Vsego = System.Convert.IsDBNull(pos["Всего"]) ? 0 : decimal.Parse(pos["Всего"].ToString());
			int Scale = System.Convert.IsDBNull(pos["Точность"]) ? 0 : int.Parse(pos["Точность"].ToString());

			//Ресурс
			cell = new TableCell();
			cell.Text = Resource;
			row.Cells.Add(cell);

			//Количество
			cell = new TableCell();
			cell.Text = Kolichestvo.ToString("N" + Scale.ToString());
			cell.HorizontalAlign = HorizontalAlign.Right;
			row.Cells.Add(cell);

			//Ед. изм
			cell = new TableCell();
			cell.Text = EI;
			cell.HorizontalAlign = HorizontalAlign.Center;
			row.Cells.Add(cell);

			//Цена без НДС
			cell = new TableCell();
			cell.Text = PriceOutNds.ToString("N2");
			cell.HorizontalAlign = HorizontalAlign.Center;
			row.Cells.Add(cell);

			//%
			cell = new TableCell();
			cell.Text = Percent;
			cell.HorizontalAlign = HorizontalAlign.Center;
			row.Cells.Add(cell);

			//Сумма без НДС
			cell = new TableCell();
			cell.Text = SumOutNds.ToString("N2");
			cell.HorizontalAlign = HorizontalAlign.Center;
			row.Cells.Add(cell);

			//Сумма НДС
			cell = new TableCell();
			cell.Text = SumNds.ToString("N2");
			cell.HorizontalAlign = HorizontalAlign.Center;
			row.Cells.Add(cell);

			//Всего
			cell = new TableCell();
			cell.Text = Vsego.ToString("N2");
			cell.HorizontalAlign = HorizontalAlign.Center;
			row.Cells.Add(cell);

			return row;
		}
		#endregion

		#region Pager
		private void Pager_CurrentPageChanged(object sender, EventArgs e)
		{
			if (vkNumber == "3")
				RenderVkl3();
			else if (vkNumber == "4")
				RenderVkl4();
		}
		private void Pager_RowsPerPageChanged(object sender, EventArgs e)
		{
			if (vkNumber == "3")
				RenderVkl3();
			else if (vkNumber == "4")
				RenderVkl4();
		}
		#endregion

		private void SetDocSigners()
		{
			if (ttn._Postavschik.Length == 0 || ttn._SignSupervisor.Length > 0)
				return;
			DataTable dt = ttn.GetDocSigners();
			if (dt.Rows.Count == 0)
				return;

			ttn._SignSupervisor = dt.Rows[0]["Text50_2"].ToString();
			ttn._SignSupervisorPost = dt.Rows[0]["Text50_11"].ToString();
			ttn._SignBuhgalter = dt.Rows[0]["Text50_3"].ToString();
			ttn._SignBuhgalterPost = dt.Rows[0]["Text50_12"].ToString();
		}


		private void DeliverySkladFrom_PreRender(object sender, EventArgs e)
		{
			Sklad_PreRender(DeliverySkladFrom, ttn._SkladFrom, ttn._Postavschik);
		}


		private void DeliverySkladTo_PreRender(object sender, EventArgs e)
		{
			Sklad_PreRender(DeliverySkladTo, ttn._SkladTo, ttn._Platelschik);
		}


		/// <summary>
		/// Обработка контрола выбора склада перед его отрисовкой
		/// </summary>
		/// <param name="control">V3-контрол выбора склада (либо отправления, либо назначения)</param>
		/// <param name="skladId">Id склада (свойство движения, на которое быиндится контрол)</param>
		/// <param name="personId">Id лица, которому соответствует этот склад</param>
		private void Sklad_PreRender(V3.Sklad control, string skladId, string personId)
		{
			if (skladId.Length == 0 && personId.Length > 0)
			{
				V2.Person p = new V2.Person(personId);
				if (!p.Unavailable && p.HasBProject)
					control.BackColor = V3.KescoControl.EmergencyColor;
			}

			if (skladId.Length == 0)
				return;
			V2.Persons.Sklad2 s = new V2.Persons.Sklad2(skladId);
			if (s.Unavailable)
			{
				control.ValueText = "#" + s._ID;
				control.Ntf.Add("склад не доступен");
				return;
			}

			if (!s.Alive)
				control.Ntf.Add(NTF_NotValid);
		}


		private void MonthResource_PreRender(object sender, EventArgs e)
		{

		}

		protected override void RenderMenuButtons(TextWriter w)
		{
			base.RenderMenuButtons(w);
			RenderNewVersionButton(w);
		}

		private void RenderNewVersionButton(TextWriter w)
		{
			w.Write("<input type='button' style='BACKGROUND: url(/Styles/Warning.gif) buttonface no-repeat left center; HEIGHT: 25px' id='btNewVersion' value=' {0}' onclick=\"if(document.activeElement==this) Kesco.windowOpen('{1}','_self','status=no,toolbar=no,menubar=no,location=no,resizable=yes,scrollbars=yes')\">", resx.GetString("cmdNewVersion"), HttpUtility.JavaScriptStringEncode(Kesco.Lib.Web.Config.Settings.UriBuilder(ConfigurationManager.AppSettings["URI_Direction_NewVersion"], Request.QueryString)));
		}

	}
}