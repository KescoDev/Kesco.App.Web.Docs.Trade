using System;
using System.Collections.Specialized;
using System.Text.RegularExpressions;
using System.Threading;
using Kesco.Lib.Web.DataObjectModel.Business.V2.Resources;
using Kesco.Lib.Log;
using V2 = Kesco.Lib.Web.DataObjectModel.Business.V2;
using V3 = Kesco.Lib.Web.DataObjectModel.Web.V3;
using Kesco.Lib.Web.DataObjectModel.Business.V2.Corporate;
using Kesco.Lib.Web.DBManager;


namespace Trade
{
	public partial class Mris : V3.EntityPage
	{

		public V2.Docs.MRIS.Sale sl;
		public V2.Docs.SCH.Nakladnaya nkl = null;


		string HelpURL
		{
			get
			{
				Kesco.Lib.Web.DocTypes.DocType dt = new Kesco.Lib.Web.DocTypes.DocType(sl._DocumentType);
				return dt._HelpUrl;
			}
		}
		private int Scale
		{
			get
			{
				return nkl != null ? nkl.CurrencyScale : 2;
			}
		}

		private int UE
		{
			get
			{
				return GetQueryStringIntParameter("ue");
			}
		}

		public bool Editable
		{
			get
			{
				if (Request.QueryString["editable"] == null)
					return false;
				if (!Regex.IsMatch(Request.QueryString["editable"], "^\\d+$", RegexOptions.IgnoreCase))
					return false;
				return int.Parse(Request.QueryString["editable"]) == 1 ? true : false;
			}
		}

		void SetBinder()
		{
			SkladFrom.Binder = new V3.Binder(sl, "_SkladFrom");
			SkladTo.Binder = new V3.Binder(sl, "_SkladTo");
			Resource.Binder = new V3.Binder(sl, "_Resource");
			ResourceRus.Binder = new V3.Binder(sl, "_ResourceRus");
			ResourceLat.Binder = new V3.Binder(sl, "_ResourceLat");
			if (nkl._Postavschik == Global.SlanciId)
			{
				ResourceParent.Binder = new V3.Binder(sl, "_ResourceParent");
				ResourceParent.ReadOnly = false;
			}

			Country.Binder = new V3.Binder(sl, "_Country");
			GTDN.Binder = new V3.Binder(sl, "_GTD");
			Kolichestvo.Binder = new V3.Binder(sl, "_Kolichestvo");
			Un.Binder = new V3.Binder(sl, "_Unit");
			MCoef.Binder = new V3.Binder(sl, "_MCoef");
			Upakovka.Binder = new V3.Binder(sl, "_Upakovka");
			CostOutNDS.Binder = new V3.Binder(sl, "_CostOutNDS");
			StavkaNDS.Binder = new V3.Binder(sl, "_StavkaNDS");
			SummaOutNDS.Binder = new V3.Binder(sl, "_SummaOutNDS");
			SummaNDS.Binder = new V3.Binder(sl, "_SummaNDS");
			Aktsiz.Binder = new V3.Binder(sl, "_Aktsiz");
			Vsego.Binder = new V3.Binder(sl, "_Vsego");
		}

		void SetDataSource()
		{
			if (!postRequest && sl._Resource.Length > 0)
			{
				sl.Resource.FillUpakovkaItems(Upakovka.Items, sl._Unit);
			}


			V3.Dso4Select.StavkaNDS dsoStavkaNds;
			StavkaNDS.DataSource = dsoStavkaNds = new V3.Dso4Select.StavkaNDS();

			var dateNds = sl.Document._Date.Length > 0 ? sl.Document.Date : DateTime.Today;

			dsoStavkaNds.ValidDateFrom.Add(dateNds, FOptItemFlags.EqualsOrLess);
			dsoStavkaNds.ValidDateFrom.Enabled = dsoStavkaNds.ValidDateFrom.Fixed = true;
			dsoStavkaNds.ValidDateTo.Add(dateNds, FOptItemFlags.More);
			dsoStavkaNds.ValidDateTo.Enabled = dsoStavkaNds.ValidDateFrom.Fixed = true;

			string _area = "";
			string _areaPerson1 = "";
			string _areaPerson2 = "";

			switch (sl._DocumentType)
			{
				case Kesco.Lib.Web.DocTypes.DocType._TTN:
					if (nkl._Postavschik.Length > 0 && !nkl.Postavschik.Unavailable)
					{
						_area = nkl.Postavschik._Area;
						_areaPerson1 = _area;
					}
					if (nkl._Platelschik.Length > 0 && !nkl.Platelschik.Unavailable)
						_areaPerson2 = nkl.Platelschik._Area;
					break;

			}

			dsoStavkaNds.Areaid.Add(0);
			if (_area.Length > 0)
				dsoStavkaNds.Areaid.Add(int.Parse(_area));

			if (_areaPerson1.Length > 0 && !_areaPerson1.Equals(Area.RussiaID) && _areaPerson2 == Area.RussiaID)
				dsoStavkaNds.Areaid.Add(int.Parse(Area.RussiaID));

			dsoStavkaNds.Areaid.Enabled = dsoStavkaNds.Areaid.Fixed = true;
			StavkaNDS.TryFindSingleValue();


		}


		void SetValidators()
		{
			Resource.Validator = new V3.RequiredValidator();
			ResourceRus.Validator = new V3.RequiredValidator();
			Kolichestvo.Validator = new V3.RequiredValidator();
			Un.Validator = new V3.RequiredValidator();
			SetUnitAdvValidator();
			CostOutNDS.Validator = new V3.RequiredValidator();
			StavkaNDS.Validator = new V3.RequiredValidator();
			SummaOutNDS.Validator = new V3.RequiredValidator();
			SummaNDS.Validator = new V3.RequiredValidator();
			Aktsiz.Validator = new V3.RequiredValidator();
			Vsego.Validator = new V3.RequiredValidator();
		}
		void SetUnitAdvValidator()
		{
			if (sl._Unit.Length > 0)
				UnitAdv.Validator = null;
			else
				UnitAdv.Validator = new V3.RequiredValidator();
		}
		void SetConstFilter()
		{
			SkladFrom.DataSource.Type.Add(V2.Persons.SkladType._SkladProduced);
			SkladFrom.DataSource.Type.Add(V2.Persons.SkladType._SkladMaterials);
			SkladFrom.DataSource.Type.Add(V2.Persons.SkladType._Sklad);
			SkladFrom.DataSource.Type.Add(V2.Persons.SkladType._Virt);
			SkladFrom.DataSource.Type.Fixed = SkladFrom.DataSource.Type.Enabled = true;
			SkladFrom.CLID = 18;
			SkladFrom.DataSource.StoreActual.Value = (sl.Document._Date.Length == 0 ? DateTime.Today : sl.Document.Date);
			SkladFrom.DataSource.StoreActual.Enabled = SkladFrom.DataSource.StoreActual.Fixed = true;

			SkladTo.DataSource.Type.Add(V2.Persons.SkladType._SkladProduced);
			SkladTo.DataSource.Type.Add(V2.Persons.SkladType._SkladMaterials);
			SkladTo.DataSource.Type.Add(V2.Persons.SkladType._Sklad);
			SkladTo.DataSource.Type.Add(V2.Persons.SkladType._Virt);
			SkladTo.DataSource.Type.Fixed = SkladTo.DataSource.Type.Enabled = true;
			SkladTo.CLID = 18;
			SkladTo.DataSource.StoreActual.Value = (sl.Document._Date.Length == 0 ? DateTime.Today : sl.Document.Date);
			SkladTo.DataSource.StoreActual.Enabled = SkladTo.DataSource.StoreActual.Fixed = true;

			Resource.DataSource.Root.Fixed = Resource.DataSource.Root.Enabled = true;
			Resource.DataSource.Root.Add(int.Parse(V2.Resources.Resource._Producty));

			Country.DataSource.Type.Add(2);
			Country.DataSource.Type.Add(5);

			Country.DataSource.Type.Enabled = Country.DataSource.Type.Fixed = true;

			//GTDN.DataSource.Type.Set(int.Parse(Kesco.Lib.Web.DocTypes.DocType._GTD));
			//GTDN.DataSource.Type.Enabled=GTDN.DataSource.Type.Fixed=true;

			if (sl._DocumentType.Equals(Kesco.Lib.Web.DocTypes.DocType._TTN))
			{
				if (nkl._Postavschik.Length > 0)
					SkladFrom.DataSource.Rasporyaditel.Set(int.Parse(nkl._Postavschik));

				if (nkl._Platelschik.Length > 0)
					SkladTo.DataSource.Rasporyaditel.Set(int.Parse(nkl._Platelschik));
			}

			SkladFrom.DataSource.Rasporyaditel.Enabled = SkladFrom.DataSource.Rasporyaditel.Fixed = (SkladFrom.DataSource.Rasporyaditel.Count > 0);
			SkladTo.DataSource.Rasporyaditel.Enabled = SkladTo.DataSource.Rasporyaditel.Fixed = (SkladTo.DataSource.Rasporyaditel.Count > 0);
		}

		void SetHandlers()
		{
			SkladFrom.V3EV_Changed += new V3.ChangedEventHandler(SkladFrom_V3EV_Changed);
			SkladFrom.PreRender += new EventHandler(SkladFrom_PreRender);

			SkladTo.V3EV_Changed += new V3.ChangedEventHandler(SkladTo_V3EV_Changed);
			SkladTo.PreRender += new EventHandler(SkladTo_PreRender);

			Resource.V3EV_Changed += new V3.ChangedEventHandler(Resource_V3EV_Changed);
			Resource.PreRender += new EventHandler(Resource_PreRender);
			Resource.V3EV_BeforeSearch += new EventHandler(Resource_V3EV_BeforeSearch);

			ResourceRus.PreRender += new EventHandler(ResourceRus_PreRender);
			ResourceRus.V3EV_Changed += new V3.ChangedEventHandler(ResourceRus_V3EV_Changed);
			ResourceLat.PreRender += new EventHandler(ResourceLat_PreRender);
			ResourceLat.V3EV_Changed += new V3.ChangedEventHandler(ResourceLat_V3EV_Changed);

			ResourceParent.V3EV_Changed += new V3.ChangedEventHandler(ResourceParent_V3EV_Changed);

			Kolichestvo.PreRender += new EventHandler(Kolichestvo_PreRender);
			Kolichestvo.V3EV_Changed += new V3.ChangedEventHandler(Kolichestvo_V3EV_Changed);
			Upakovka.V3EV_Changed += new V3.ChangedEventHandler(Upakovka_V3EV_Changed);
			CostOutNDS.V3EV_Changed += new V3.ChangedEventHandler(CostOutNDS_V3EV_Changed);
			CostOutNDS.PreRender += new EventHandler(CostOutNDS_PreRender);
			StavkaNDS.V3EV_Changed += new V3.ChangedEventHandler(StavkaNDS_V3EV_Changed);
			SummaOutNDS.V3EV_Changed += new V3.ChangedEventHandler(SummaOutNDS_V3EV_Changed);
			SummaNDS.V3EV_Changed += new V3.ChangedEventHandler(SummaNDS_V3EV_Changed);
			Aktsiz.V3EV_Changed += new V3.ChangedEventHandler(Aktsiz_V3EV_Changed);
			Vsego.V3EV_Changed += new V3.ChangedEventHandler(Vsego_V3EV_Changed);

			GTDN.PreRender += new EventHandler(GTD_PreRender);
			Country.V3EV_Changed += new V3.ChangedEventHandler(Country_V3EV_Changed);


			OstatokType.V3EV_Changed += new V3.ChangedEventHandler(OstatokType_V3EV_Changed);
			ResourceChild.V3EV_Changed += new V3.ChangedEventHandler(ResourceChild_V3EV_Changed);

			BDOst.PreRender += new EventHandler(BDOst_PreRender);
			EDOst.PreRender += new EventHandler(EDOst_PreRender);

			UnitAdv.V3EV_BeforeSearch += new EventHandler(UnitAdv_V3EV_BeforeSearch);
			UnitAdv.V3EV_Changed += new V3.ChangedEventHandler(UnitAdv_V3EV_Changed);

			Kolichestvo.OnClickEvent = CostOutNDS.OnClickEvent = SummaOutNDS.OnClickEvent = SummaNDS.OnClickEvent = Aktsiz.OnClickEvent = Vsego.OnClickEvent = "selectInputText(this);";
		}

		void SetControlFocusOrder()
		{
			SkladFrom.NextControl = SkladTo;
			SkladTo.NextControl = Resource;
			if (Resource.DataSource.IsSlanciResource)
			{
				Resource.NextControl = ResourceParent;
				ResourceParent.NextControl = UnitAdv;
			}
			else
				Resource.NextControl = UnitAdv;
			UnitAdv.NextControl = Upakovka;
			Upakovka.NextControl = OstatokType;
			OstatokType.NextControl = ResourceChild;
			ResourceChild.NextControl = Kolichestvo;
			Kolichestvo.NextControl = CostOutNDS;
			CostOutNDS.NextControl = SummaOutNDS;
			StavkaNDS.NextControl = SummaOutNDS;
			SummaOutNDS.NextControl = SummaNDS;
			SummaNDS.NextControl = Vsego;
			Vsego.NextControl = Country;
			Country.NextControl = GTDN;
		}

		void SetMasterControl()
		{
			ResourceLat.Master =
			ResourceRus.Master = Resource;
		}
		void SetReadOnly()
		{
			Un.ReadOnly = MCoef.ReadOnly = true;
			//			if (!postRequest) ResourceLat.ReadOnly=ResourceRus.ReadOnly=true;

			BDOst.ReadOnly =
				EDOst.ReadOnly =
				BDUnit.ReadOnly =
				EDUnit.ReadOnly =
				DateDocB.ReadOnly =
				DateDocE.ReadOnly = true;

			Resource.ReadOnly =
				ResourceRus.ReadOnly =
				ResourceLat.ReadOnly =
				ResourceParent.ReadOnly =
				Country.ReadOnly =
				Kolichestvo.ReadOnly =
				UnitAdv.ReadOnly =
				Upakovka.ReadOnly =
				CostOutNDS.ReadOnly =
				StavkaNDS.ReadOnly =
				SummaOutNDS.ReadOnly =
				SummaNDS.ReadOnly =
				Aktsiz.ReadOnly =
				SkladFrom.ReadOnly =
				SkladTo.ReadOnly =
				Vsego.ReadOnly =
				GTDN.ReadOnly = !Editable;
		}

		void SetInitValue()
		{
			if (!postRequest)
			{
				if (sl._Resource.Length > 0)
					Kolichestvo.MinScale = sl.Resource.GetScale4Unit(sl._Unit, 3);
				else
					Kolichestvo.MinScale = 3;

				CostOutNDS.MinScale =
					SummaOutNDS.MinScale =
					SummaNDS.MinScale =
					Aktsiz.MinScale =
					Vsego.MinScale = Scale;

				OstatokType.Items.Add("", "Остаток по транзакциям");
				OstatokType.Items.Add("1", "Остаток по завершенным документам");
				OstatokType.Items.Add("0", "Остаток по подписанным документам");

				if (DateDocB != null && DateDocE != null)
					DateDocB.Value = DateDocE.Value = nkl._Date;

				NameValueCollection col = new NameValueCollection();
				col.Add("TransferTypeOfRest", "");
				Kesco.Lib.Web.Config.Env.DBM_Config.LoadParameters(0, col);
				OstatokType.Value = col["TransferTypeOfRest"];

				GetOstatok();

				V3CS_RefreshGross();

				if (!sl.New && Resource.DataSource.IsSlanciResource && Math.Abs(Int32.Parse(sl._Resource)) < V2.Resources.ResourceSlanci.ID_SHIFT)
					ResourceParent.Value = sl.Resource._Parent;
			}

			if (sl._Aktsiz.Length == 0)
				sl._Aktsiz = "0";
			sl._TypeTransaction = V2.Transactions.TransactionType._Realizatsiya;

			if (!sl._DocumentType.Equals(Kesco.Lib.Web.DocTypes.DocType._TTN))
				return;

			if (!Resource.DataSource.IsSlanciResource)
			{
				StringCollection colP = new StringCollection();

				if (nkl._Postavschik.Length > 0 && !colP.Contains(nkl._Postavschik))
					colP.Add(nkl._Postavschik);
				if (nkl._Platelschik.Length > 0 && !colP.Contains(nkl._Platelschik))
					colP.Add(nkl._Platelschik);
				if (nkl._GOPerson.Length > 0 && !colP.Contains(nkl._GOPerson))
					colP.Add(nkl._GOPerson);
				if (nkl._GPPerson.Length > 0 && !colP.Contains(nkl._GPPerson))
					colP.Add(nkl._GPPerson);

				if (colP.Count > 0)
					Resource.DataSource.PersonList = Kesco.Lib.Web.ConvertExtention.Convert.Collection2Str(colP);
			}
		}


		protected override void V3_Init()
		{
			base.V3_Init();

			if (!postRequest)
			{
				ChannelRead();
				ChannelClose();
			}

			sl = new V2.Docs.MRIS.Sale(entityID.ToString());
			if (sl._ID == "0")
				throw new LogicalException("Не инициализирован объект ДвижениеНаСкладе. Откройте редактируемую позицию повторно.", "", System.Reflection.Assembly.GetExecutingAssembly().GetName(), Priority.Info);

			if (sl._Document.Length > 0 && sl._DocumentType.Equals(Kesco.Lib.Web.DocTypes.DocType._TTN))
				nkl = new V2.Docs.SCH.Nakladnaya(sl._Document);
			else
				throw new LogicalException("Не указана ТТН, к которой относится позиция ДвижениеНаСкладе. Откройте редактируемую позицию повторно.", "", System.Reflection.Assembly.GetExecutingAssembly().GetName(), Priority.Info);

			if (!postRequest)
			{
				sl._SkladFrom = nkl._SkladFrom;
				;
				sl._SkladTo = nkl._SkladTo;
				Resource.SetFocus();
			}

			if (nkl._Postavschik == Global.SlanciId)
			{
				Resource.DataSource.IsSlanciResource = true;
				Resource.PopupMaxRecords = 20;
				Resource.PopupMaxHeight = 436;

				ResourceParent.ForceAdvSearch = true;
				ResourceParent.Validator = new V3.RequiredValidator();
				ResourceParent.DataSource.Root.Fixed = ResourceParent.DataSource.Root.Enabled = true;
				ResourceParent.DataSource.Root.Add(int.Parse(V2.Resources.Resource._Producty));
			}

			JS.Write("document.getElementById('resParent').style.display='{0}';", (nkl._Postavschik == Global.SlanciId) ? "block" : "none");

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

		protected override void V3_ProcessClientCommand(string name)
		{
			switch (name)
			{
				case "Accept":
					Accept();
					break;
				case "Delete":
					Delete();
					break;
				case "Close":
					Close();
					break;
				case "DialogRecalc":
					DialogRecalc(ElCmd.GetAttribute("arg0"), ElCmd.GetAttribute("arg1"), ElCmd.GetAttribute("arg2"),
										 (ElCmd.HasAttribute("arg3") ? ElCmd.GetAttribute("arg3") : null) //dialogResult
										 );
					break;
				case "DialogCostRecalc":
					DialogCostRecalc(ElCmd.GetAttribute("arg0"), ElCmd.GetAttribute("arg1"), ElCmd.GetAttribute("arg2"), ElCmd.GetAttribute("arg3"),
											 (ElCmd.HasAttribute("arg4") ? ElCmd.GetAttribute("arg4") : null) //dialogResult
											 );
					break;
				case "Help":
					JS.Write("Kesco.windowOpen('" + HelpURL + "','_blank','status=no,toolbar=no,menubar=no,location=no,resizable=yes,scrollbars=yes');");
					break;
				//				case "ShowResourceRus" : ShowResourceRus(); break;
				//				case "ShowResourceLat" : ShowResourceLat(); break;
				default:
					base.V3_ProcessClientCommand(name);
					break;
			}
		}

		void ShowResourceRus()
		{
			if (sl._Resource.Length == 0 || IsPrintVersion)
				return;
			ResourceRus.ReadOnly = !ResourceRus.ReadOnly;
			ResourceRus.RefreshRequired = true;
			if (!ResourceRus.ReadOnly)
				ResourceRus.SetFocus();

		}
		void ShowResourceLat()
		{
			if (sl._Resource.Length == 0 || IsPrintVersion)
				return;
			ResourceLat.ReadOnly = !ResourceLat.ReadOnly;
			ResourceLat.RefreshRequired = true;
			if (!ResourceLat.ReadOnly)
				ResourceLat.SetFocus();
		}


		#region EditPosition
		private bool PreSave()
		{
			nkl.LoadSigns();
			if (nkl._Signs.Length > 0)
			{
				V3CS_Alert("Электронная форма документа подписана - изменение позиции невозможно.\n\n(рекомендуется посмотреть текущее состояние электронной формы в архиве)");
				return false;
			}

			if (nkl._Postavschik.Length > 0 && sl._SkladFrom.Length == 0)
			{
				if (nkl.Postavschik.HasBProject)
				{
					V3CS_Alert("Не указан склад поставщика.");
					SkladFrom.SetFocus();
					return false;
				}
			}
			if (nkl._Platelschik.Length > 0 && sl._SkladTo.Length == 0)
			{
				if (nkl.Platelschik.HasBProject)
				{
					V3CS_Alert("Не указан склад плательщика.");
					SkladFrom.SetFocus();
					return false;
				}
			}

			if (sl._Resource.Length == 0)
			{
				V3CS_Alert("Не указан ресурс.");
				Resource.SetFocus();
				return false;
			}

			if (sl._ResourceRus.Length == 0)
			{
				V3CS_Alert("Не указано название ресурса.");
				ResourceRus.SetFocus();
				return false;
			}

			if (Resource.DataSource.IsSlanciResource && sl._ResourceParent.Length == 0)
			{
				V3CS_Alert("Не указан родительский ресурс.");
				ResourceParent.SetFocus();
				return false;
			}


			if (sl._Kolichestvo.Length == 0)
			{
				V3CS_Alert("Не заполнено поле 'Количество'.");
				Kolichestvo.SetFocus();
				return false;
			}
			//			else if (sl.Kolichestvo<=0)
			//			{
			//				V3CS_Alert("Количество должно быть больше 0.");
			//				Kolichestvo.SetFocus();
			//				return false;
			//			}

			if (sl._Unit.Length == 0)
			{
				V3CS_Alert("Не указана единица измерения.");
				UnitAdv.SetFocus();
				return false;
			}


			if (sl._CostOutNDS.Length == 0)
			{
				V3CS_Alert("Не заполнено поле 'Цена без НДС'.");
				CostOutNDS.SetFocus();
				return false;
			}
			else if (sl.CostOutNDS == 0)
			{
				V3CS_Alert("Цена без НДС должна быть больше или меньше 0.");
				CostOutNDS.SetFocus();
				return false;
			}

			if (sl._StavkaNDS.Length == 0)
			{
				V3CS_Alert("Не заполнено поле 'Cтавка НДС'.");
				StavkaNDS.SetFocus();
				return false;
			}

			if (sl._SummaOutNDS.Length == 0)
			{
				V3CS_Alert("Не заполнено поле 'Сумма без НДС'.");
				SummaOutNDS.SetFocus();
				return false;
			}
			else if (sl.SummaOutNDS == 0)
			{
				V3CS_Alert("Сумма без НДС должна быть больше или меньше 0.");
				SummaOutNDS.SetFocus();
				return false;
			}

			if (sl._SummaNDS.Length == 0)
			{
				V3CS_Alert("Не заполнено поле 'Сумма НДС'");
				SummaNDS.SetFocus();
				return false;
			}

			if (sl._Vsego.Length == 0)
			{
				V3CS_Alert("Не заполнено поле 'Всего'.");
				SummaOutNDS.SetFocus();
				return false;
			}
			else if (sl.Vsego == 0)
			{
				V3CS_Alert("Всего должно быть больше или меньше 0.");
				SummaOutNDS.SetFocus();
				return false;
			}

			if (sl._Country.Length > 0 && !sl._Country.Equals("188") && sl._GTD.Length == 0)
			{
				V3CS_Alert("Необходимо указать таможенную декларацию");
				GTDN.SetFocus();
				return false;
			}
			return true;
		}

		private void Accept()
		{
			if (!PreSave())
				return;

			if (sl._DocumentType.Equals(Kesco.Lib.Web.DocTypes.DocType._TTN))
			{
				StringCollection col = Kesco.Lib.Web.ConvertExtention.Convert.Str2Collection(nkl._MrisSales);
				if (!col.Contains(sl._ID))
					col.Add(sl._ID);
				nkl._MrisSales = Kesco.Lib.Web.ConvertExtention.Convert.Collection2Str(col);
			}

			//Проставить склады для других позиций
			nkl.SetSkladsForAllMris(sl._SkladFrom, sl._SkladTo);

			#region Обработка выбора ресурса ОАО Сланцы

			if (Resource.DataSource.IsSlanciResource && Math.Abs(Int32.Parse(sl._Resource)) > V2.Resources.ResourceSlanci.ID_SHIFT)
			{
				V2.Resources.ResourceSlanci resSlanci = new ResourceSlanci(sl._Resource);
				V2.Resources.Resource resParent = new Resource(sl._ResourceParent);
				string newId = resSlanci.InsertSlanciResource(sl._Unit, resParent._UnitScale, resParent._SpecNDS, sl._ResourceParent);
				sl._Resource = newId;
			}

			#endregion

			if (nkl.New || nkl.DataUnavailable)
				ChannelWrite();
			else
				nkl.ShadowSave(new ThreadStart(nkl.Save));

			JS.Write("window.returnValue='1';window.close();");
		}


		private void Delete()
		{
			ChannelWrite();
			CloseDelete();
		}

		private void Close()
		{
			if (Editable)
			{
				if (!PreSave())
					JS.Write("window.returnValue='3';window.close();");
				else
					JS.Write("window.returnValue='1';window.close();");
			}
			else
				JS.Write("window.close();");
		}
		private void CloseDelete()
		{
			JS.Write("window.returnValue='2';window.close();");
		}

		#endregion

		#region Handlers

		void ClearUnits()
		{
			UnitAdv.Value = "";
			sl._Unit = "";
			sl._MCoef = "";
			SetUnitAdvValidator();

			V3CS_RefreshOsnUnit();
			V3CS_RefreshAdvUnit();
		}

		private void UnitAdv_V3EV_BeforeSearch(object sender, EventArgs e)
		{
			if (sl._Resource.Length == 0)
				return;
			UnitAdv.DataSource.Resource.Add(int.Parse(sl._Resource));
			UnitAdv.DataSource.Resource.Enabled = UnitAdv.DataSource.Resource.Fixed = true;
		}

		private void UnitAdv_V3EV_Changed(V3.KescoControl sender, V3.ChangedEventArgs e)
		{
			string _oldVal = sl._Unit;
			SetUnitInfo(UnitAdv.Value);
			UnitAdv.Value = "";
			SetAdvUnitInfo(_oldVal);
			SetUnitAdvValidator();
		}

		void SetUnitInfo(string _unit)
		{
			if (sl._Resource.Length == 0)
				return;

			V2.Resources.Resource res = new V2.Resources.Resource(sl._Resource);
			if (res.Unavailable)
				return;

			if (_unit.Equals(V2.Resources.Unit.SysIdOsnUnit))
				SetUnitInfoByOsnUnit(res);
			else
				SetUnitInfoByAdvUnit(res, _unit);
			V3CS_RefreshOsnUnit();
			V3CS_RefreshAdvUnit();
		}

		void SetUnitInfoByOsnUnit(V2.Resources.Resource res)
		{
			ClearUnits();
			sl._Unit = res._Unit;
			Un.RefreshRequired = true;
			sl._MCoef = "1";
			MCoef.RefreshRequired = true;
		}

		void SetUnitInfoByAdvUnit(V2.Resources.Resource res, string _unit)
		{
			ClearUnits();

			V2.Resources.Resource.RcExUnit rxu = new V2.Resources.Resource.RcExUnit(_unit);
			if (rxu.Unavailable)
				return;

			sl._Unit = rxu._Unit;
			Un.RefreshRequired = true;
			sl._MCoef = rxu._Coef;
			MCoef.RefreshRequired = true;
		}


		void SetAdvUnitInfo(string _oldVal)
		{
			sl._Upakovka = "";

			if (sl._Unit.Length > 0 & sl._Resource.Length > 0)
				Kolichestvo.RefreshRequired = true;

			sl.Resource.FillUpakovkaItems(Upakovka.Items, sl._Unit);
			Upakovka.RefreshRequired = true;

			if (_oldVal.Length == 0)
			{
				V3CS_RefreshGross();
				return;
			}

			V2.Resources.Unit old = new V2.Resources.Unit(_oldVal);
			if (sl._Kolichestvo.Length > 0 && sl._Resource.Length > 0 && !sl.Resource.Unavailable)
			{
				sl._Kolichestvo = Kesco.Lib.Web.ConvertExtention.Convert.Double2Str(sl.Kolichestvo / sl.Resource.ConvertionCoefficient(old, sl.Unit), sl.Resource.GetScale4Unit(sl._Unit, 0));
				sl._CostOutNDS = Kesco.Lib.Web.ConvertExtention.Convert.Decimal2Str(sl.CostOutNDS * (decimal)sl.Resource.ConvertionCoefficient(old, sl.Unit), Scale);
				sl.Recalc(this, sl._CostOutNDS, "2", "CostOutNDS", "0", Scale);
				V3CS_RefreshGross();
			}

			GetOstatok();
		}


		private void SkladFrom_V3EV_Changed(V3.KescoControl sender, V3.ChangedEventArgs e)
		{
			Kolichestvo.RefreshRequired = true;
			GetOstatok();
		}

		private void SkladTo_V3EV_Changed(V3.KescoControl sender, V3.ChangedEventArgs e)
		{

		}


		private void SkladFrom_PreRender(object sender, EventArgs e)
		{
			if (!sl._DocumentType.Equals(Kesco.Lib.Web.DocTypes.DocType._TTN))
				return;

			Sklad_PreRender(SkladFrom, sl._SkladFrom, nkl._Postavschik, (nkl._Date.Length == 0 ? DateTime.Today : nkl.Date));

			V2.Persons.Sklad2 s = sl.SkladFrom;
			if (s != null && s.ID > 0 && !s.Unavailable && !s._Rasporyaditel.Equals(nkl._Postavschik))
				SkladFrom.Ntf.Add(NTF_SkladPostavshikIsNotMatch);
		}


		private void SkladTo_PreRender(object sender, EventArgs e)
		{
			if (!sl._DocumentType.Equals(Kesco.Lib.Web.DocTypes.DocType._TTN))
				return;

			Sklad_PreRender(SkladTo, sl._SkladTo, nkl._Platelschik, (nkl._Date.Length == 0 ? DateTime.Today : nkl.Date));

			V2.Persons.Sklad2 s = sl.SkladTo;
			if (s != null && s.ID > 0 && !s.Unavailable && !s._Rasporyaditel.Equals(nkl._Platelschik))
				SkladTo.Ntf.Add(NTF_SkladPlatelschikIsNotMatch);
		}


		/// <summary>
		/// Обработка контрола перед его отрисовкой
		/// </summary>
		/// <param name="control">V3-контрол выбора склада (либо отправления, либо назначения)</param>
		/// <param name="skladId">Id склада (свойство движения, на которое быиндится контрол)</param>
		/// <param name="personId">Id лица, которому соответствует этот склад</param>
		/// <param name="date">дата, на которую производится валидация свойств склада и связанных с ним лиц</param>
		private void Sklad_PreRender(V3.Sklad control, string skladId, string personId, DateTime date)
		{
			if (skladId.Length == 0)
			{
				if (personId.Length > 0)
				{
					V2.Person p = new V2.Person(personId);
					if (!p.Unavailable && p.HasBProject)
						control.BackColor = V3.KescoControl.EmergencyColor;
				}

				control.ValueText = "";
				return;
			}

			V2.Persons.Sklad2 s = new V2.Persons.Sklad2(skladId);
			if (s.Unavailable)
			{
				control.ValueText = "#" + s._ID;
				control.Ntf.Add("склад не доступен");
				return;
			}

			if (s._Hranitel.Length > 0)
			{
				V2.Person p = s.Hranitel;
				if (!p.Checked)
					control.Ntf.Add("хранитель не проверен");

				V2.Person.Card crd = p.GetCard(date);
				if (crd == null)
				{
					control.Ntf.Add(string.Format("нет данных по хранителю на {0}", date.ToString("dd.MM.yyyy")));
					control.ValueText = s.Name + " в " + p._Name;
				}
				else
					control.ValueText = s.Name + " в " + (crd.NameRus.Length > 0 ? crd.NameRus : crd.NameLat);
			}

			if (!s.Alive)
				control.Ntf.Add(NTF_NotValid);
		}


		private void Resource_PreRender(object sender, EventArgs e)
		{
			if (sl._Resource.Length == 0)
			{
				Resource.Value = "";
				return;
			}

			if (nkl._Dogovor.Length == 0 || nkl.Dogovor.Unavailable || nkl.Dogovor._Type.Length == 0 || !nkl.Dogovor.Type.ChildOf(Kesco.Lib.Web.DocTypes.DocType._Dogovor))
				return;

			int inx = 1;
			V2.Docs.Dogovora.Dogovor.Position[] positions = null;
			if (nkl._Prilozhenie.Length > 0 && !nkl.Prilozhenie.Unavailable && nkl.Prilozhenie._Positions.Length > 0)
			{
				positions = nkl.Prilozhenie.Positions;
				inx = 2;
			}
			else if (nkl._Dogovor.Length > 0 && !nkl.Dogovor.Unavailable && nkl.Dogovor._Positions.Length > 0)
				positions = nkl.Dogovor.Positions;
			else
				return;

			bool fl = false;
			foreach (V2.Docs.Dogovora.Dogovor.Position p in positions)
			{
				if (!p._Resource.Equals(sl._Resource))
					continue;

				if (sl._CostOutNDS.Equals(p._Cost))
					fl = true;
				break;
			}

			if (!fl && positions.Length > 0)
				Resource.Ntf.Add((inx == 2) ? "не соответствует приложению" : "не соответствует договору");
		}
		private void Resource_V3EV_Changed(V3.KescoControl sender, V3.ChangedEventArgs e)
		{
			if (e.OldValue.Equals(e.NewValue))
				return;

			sl._Resource = e.NewValue;  //не надо
			sl._Upakovka = "";
			ClearUnits();
			Upakovka.Items.Clear();

			if (sl._Resource.Length > 0)
			{
				if (Resource.DataSource.IsSlanciResource && Math.Abs(Int32.Parse(sl._Resource)) > V2.Resources.ResourceSlanci.ID_SHIFT)
				{
					sl._ResourceRus = sl._ResourceLat = "";
					ResourceParent.Value = "";

					V2.Resources.ResourceSlanci resSlanci = new ResourceSlanci(sl._Resource);
					if (resSlanci != null)
					{
						sl._ResourceRus = resSlanci._Name;

						if (resSlanci._UnitKesco.Length > 0)
						{
							sl._Unit = resSlanci._UnitKesco;
							SetUnitAdvValidator();
						}

						if (resSlanci._GroupKesco.Length > 0)
						{
							ResourceParent.Value = resSlanci._GroupKesco;

							V2.Resources.Resource res = new Resource(resSlanci._GroupKesco);

							FillSpecNDSByParentResource(res);
						}
					}

					ResourceParent.RefreshRequired = true;
				}
				else
				{
					sl._ResourceRus = sl.Resource._Name;
					sl._ResourceLat = sl.Resource._NameLat;

					UnitAdv.TryFindSingleValue();

					if (sl._Unit.Length > 0)
					{
						sl.Resource.FillUpakovkaItems(Upakovka.Items, sl._Unit);
						SetUnitAdvValidator();
					}

					FillSpecNDSByParentResource(sl.Resource);

					FillPositionFromDogovor();

					// выбран ресурс Кеско - заполним родителя
					if (Resource.DataSource.IsSlanciResource)
						ResourceParent.Value = sl.Resource._Parent;
				}
				Kolichestvo.RefreshRequired = true;
			}
			else
			{
				sl._ResourceRus = sl._ResourceLat = sl._ResourceParent = "";
			}
			UnitAdv.RefreshRequired = true;
			Un.RefreshRequired = true;
			Upakovka.RefreshRequired = true;
			//			ResourceLat.ReadOnly=ResourceRus.ReadOnly=true;
			ResourceLat.RefreshRequired = ResourceRus.RefreshRequired = true;

			GetOstatok();
			V3CS_RefreshGross();
		}

		private void Resource_V3EV_BeforeSearch(object sender, EventArgs e)
		{

			if (sl._SkladFrom.Length == 0 || sl.SkladFrom.Unavailable || sl.SkladFrom._Resource.Length == 0 || sl.SkladFrom.Resource.Unavailable)
				return;
			Resource.DataSource.Root.Clear();
			Resource.DataSource.Root.Set(int.Parse(sl.SkladFrom._Resource));
			Resource.DataSource.Root.Enabled = Resource.DataSource.Root.Fixed = true;
		}

		private void ResourceRus_PreRender(object sender, EventArgs e)
		{
			if (sl._Resource.Length == 0 || sl.Resource.Unavailable)
				return;
			if (!sl._ResourceRus.Equals(sl.Resource._Name))
				ResourceRus.Ntf.Add("русское название не соответствует продукту");
		}

		private void ResourceRus_V3EV_Changed(V3.KescoControl sender, V3.ChangedEventArgs e)
		{
		}

		private void ResourceLat_PreRender(object sender, EventArgs e)
		{
			if (sl._Resource.Length == 0 || sl.Resource.Unavailable)
				return;
			if (!sl._ResourceLat.Equals(sl.Resource._NameLat))
				ResourceLat.Ntf.Add("латинское название не соответствует продукту");
		}

		private void ResourceLat_V3EV_Changed(V3.KescoControl sender, V3.ChangedEventArgs e)
		{
		}


		private void ResourceParent_V3EV_Changed(V3.KescoControl sender, V3.ChangedEventArgs e)
		{
			if (e.OldValue.Equals(e.NewValue))
				return;

			if (Resource.DataSource.IsSlanciResource)
			{
				V2.Resources.Resource res = new Resource(sl._ResourceParent);
				FillSpecNDSByParentResource(res);

				if (sl._Unit.Length == 0)
				{
					sl._Unit = res._Unit;
					SetUnitAdvValidator();
					UnitAdv.RefreshRequired = true;
				}
			}
		}


		private void FillSpecNDSByParentResource(V2.Resources.Resource res)
		{
			if (res != null && nkl._Postavschik.Length > 0 && !nkl.Postavschik.Unavailable && nkl.Postavschik._Area.Equals("188"))
			{
				if (res._SpecNDS.Equals("1"))
					sl._StavkaNDS = Kesco.Lib.Web.Config.Settings.NDS_SPEC_ID_DEFAULT;
				else
					sl._StavkaNDS = Kesco.Lib.Web.Config.Settings.NDS_ID_DEFAULT;
				StavkaNDS.RefreshRequired = true;
			}
		}


		private void Kolichestvo_PreRender(object sender, EventArgs e)
		{
			if (sl._Resource.Length > 0)
				Kolichestvo.MinScale = Kolichestvo.MaxScale = sl.Resource.GetScale4Unit(sl._Unit, 0);
			else
				Kolichestvo.MinScale = Kolichestvo.MaxScale = 0;
			V3CS_RefreshErCol();
		}

		private void Kolichestvo_V3EV_Changed(V3.KescoControl sender, V3.ChangedEventArgs e)
		{
			if (e.NewValue.Length == 0)
				return;
			sl.Recalc(this, e.OldValue, "3", "Kolichestvo", "0", Scale);
			if (sl._Upakovka.Length > 0)
				V3CS_RefreshGross();
		}


		private void Upakovka_V3EV_Changed(V3.KescoControl sender, V3.ChangedEventArgs e)
		{
			if (e.OldValue.Equals(e.NewValue))
				return;
			if (sl._Upakovka.Equals("-1"))
			{
				sl._Upakovka = "";
				Upakovka.RefreshRequired = true;
			}

			GetOstatok();
			V3CS_RefreshGross();
		}


		private void CostOutNDS_PreRender(object sender, EventArgs e)
		{
		}

		private void CostOutNDS_V3EV_Changed(V3.KescoControl sender, V3.ChangedEventArgs e)
		{
			//if (e.NewValue.Length>=0)  sl.Recalc(this,e.OldValue, "2", "CostOutNDS", "0",Scale);

			if (e.NewValue.Length >= 0)
			{
				if (sl._StavkaNDS.Length > 0
					&& e.NewValue.Length > 0
					&& int.Parse(sl._StavkaNDS) > 2
					&& sl.CostOutNDS != 0)
					DialogCostRecalc(e.OldValue, "2", "CostOutNDS", Scale.ToString(), null);
				else
					sl.Recalc(this, e.OldValue, "2", "CostOutNDS", "0", Scale);
			}
			Resource.RefreshRequired = true;
		}

		private void StavkaNDS_V3EV_Changed(V3.KescoControl sender, V3.ChangedEventArgs e)
		{
			//if (e.NewValue.Length>=0) sl.Recalc(this,e.OldValue,"2","StavkaNDS","0", Scale);

			if (e.NewValue.Length >= 0)
			{
				if (sl._CostOutNDS.Length > 0
					&& !e.NewValue.Equals(e.OldValue)
					&& e.NewValue.Length > 0
					&& int.Parse(sl._StavkaNDS) > 2
					&& sl.CostOutNDS != 0)
					DialogCostRecalc(e.OldValue, "2", "StavkaNDS", Scale.ToString(), null);
				else
					sl.Recalc(this, e.OldValue, "2", "StavkaNDS", "0", Scale);
			}
		}

		private void SummaOutNDS_V3EV_Changed(V3.KescoControl sender, V3.ChangedEventArgs e)
		{
			if (sl._StavkaNDS.Length != 0)
				DialogRecalc(e.OldValue, "4", "SummaOutNDS", null);
		}

		private void SummaNDS_V3EV_Changed(V3.KescoControl sender, V3.ChangedEventArgs e)
		{
			if (sl._StavkaNDS.Length != 0)
				DialogRecalc(e.OldValue, "5", "SummaNDS", null);
		}

		private void Aktsiz_V3EV_Changed(V3.KescoControl sender, V3.ChangedEventArgs e)
		{
		}

		private void Vsego_V3EV_Changed(V3.KescoControl sender, V3.ChangedEventArgs e)
		{
			if (sl._StavkaNDS.Length != 0)
				DialogRecalc(e.OldValue, "8", "Vsego", null);
		}

		private void GTD_PreRender(object sender, EventArgs e)
		{
			if (sl._Country != "188" & sl._Country.Length > 0 && sl._GTD.Length == 0)
				GTDN.BackColor = V3.KescoControl.EmergencyColor;

			if (sl._GTD.Length == 0)
			{
				GTDN.ValueText = "";
				return;
			}

			V2.Docs.Doc d = sl.GTD;
			if (d.Unavailable)
			{
				GTDN.ValueText = "#" + d._ID;
				GTDN.Ntf.Add("документ не доступен");
				return;
			}
		}

		private void Country_V3EV_Changed(V3.KescoControl sender, V3.ChangedEventArgs e)
		{
			GTDN.RefreshRequired = true;
		}


		private void OstatokType_V3EV_Changed(V3.KescoControl sender, V3.ChangedEventArgs e)
		{
			NameValueCollection col = new NameValueCollection();
			col.Add("TransferTypeOfRest", OstatokType.Value);
			Kesco.Lib.Web.Config.Env.DBM_Config.SaveParameters(0, col);
			GetOstatok();
			V3CS_RefreshErCol();
		}

		private void ResourceChild_V3EV_Changed(V3.KescoControl sender, V3.ChangedEventArgs e)
		{
			GetOstatok();
		}

		private void BDOst_PreRender(object sender, EventArgs e)
		{
			BDOst.MinScale = BDOst.MaxScale = GetScale();
		}

		private void EDOst_PreRender(object sender, EventArgs e)
		{
			EDOst.MinScale = EDOst.MaxScale = GetScale();
		}

		#endregion

		#region Recalc
		void DialogRecalc(string oldValue, string inx, string name, string dialogResult)
		{
			if (dialogResult == null)
			{
				JS.Write("doSrvCmd('DialogRecalc','{0}','{1}','{2}',Kesco.windowShowModalDialog('DialogRecalc.aspx',null,{3}));", oldValue, inx, name,
					AddJSArg(new V3.DialogWindowFeatures(420, 190, false, false).ToString()));
				return;
			}

			if (dialogResult != null)
				sl.Recalc(this, oldValue, inx, name, dialogResult, Scale);

		}

		void DialogCostRecalc(string oldValue, string inx, string name, string sc, string dialogResult)
		{
			if (dialogResult == null)
			{
				JS.Write("doSrvCmd('DialogCostRecalc','{0}','{1}','{2}','{3}',Kesco.windowShowModalDialog('DialogCostRecalc.aspx',null,{4}));", oldValue, inx, name, sc,
					AddJSArg(new V3.DialogWindowFeatures(250, 100, false, false).ToString()));
				return;
			}

			if (dialogResult.Equals("1"))
			{
				V2.StavkaNds snds = new V2.StavkaNds(sl._StavkaNDS);


				double d_kol = (sl._Kolichestvo.Length > 0 && !sl._Kolichestvo.Equals("0")) ? sl.Kolichestvo : 1;

				decimal _costOutNDS = sl.CostOutNDS;
				decimal _summaOutNDS = 0;
				decimal _summaNDS = 0;
				decimal _vsego = 0;
				decimal prst = Kesco.Lib.Web.ConvertExtention.Convert.Str2Decimal(snds._Value) * 100;
				int scale = nkl != null && !nkl.Unavailable ? nkl.CurrencyScale : 2;

				_vsego = Kesco.Lib.Web.ConvertExtention.Convert.Round((decimal)(d_kol * (double)_costOutNDS), scale);
				_summaNDS = Kesco.Lib.Web.ConvertExtention.Convert.Round(_vsego / (100 + prst) * prst, scale);
				_summaOutNDS = _vsego - _summaNDS;
				_costOutNDS = Kesco.Lib.Web.ConvertExtention.Convert.Round((decimal)((double)_summaOutNDS / d_kol), scale * 2);


				sl._Kolichestvo = Kesco.Lib.Web.ConvertExtention.Convert.Double2Str(d_kol, (sl._Resource.Length > 0 && sl._Unit.Length > 0 && !sl.Resource.Unavailable ? sl.Resource.GetScale4Unit(sl._Unit, 0) : 0));
				sl._CostOutNDS = Kesco.Lib.Web.ConvertExtention.Convert.Decimal2Str(_costOutNDS, scale);
				sl._SummaOutNDS = Kesco.Lib.Web.ConvertExtention.Convert.Decimal2Str(Kesco.Lib.Web.ConvertExtention.Convert.Round(_summaOutNDS, scale), scale);
				sl._SummaNDS = Kesco.Lib.Web.ConvertExtention.Convert.Decimal2Str(Kesco.Lib.Web.ConvertExtention.Convert.Round(_summaNDS, scale), scale);
				sl._Vsego = Kesco.Lib.Web.ConvertExtention.Convert.Decimal2Str(Kesco.Lib.Web.ConvertExtention.Convert.Round(_vsego, scale), scale);
			}
			else
				sl.Recalc(this, oldValue, inx, name, "0", int.Parse(sc));

			SummaOutNDS.SetFocus();
			SummaOutNDS.RefreshRequired = true;
			Resource.RefreshRequired = true;
		}

		#endregion

		#region Render
		protected void RenderCurrency(System.IO.TextWriter w)
		{
			string _currency = "";
			if (sl._DocumentType.Equals(Kesco.Lib.Web.DocTypes.DocType._TTN))
				_currency = (nkl._Currency.Length > 0 && UE == 0) ? nkl.Currency._Name : "у.е.";
			w.Write(_currency);
		}


		#region Остаток на складе OLD

		void V3CS_RefreshErCol()
		{
			System.IO.StringWriter w = new System.IO.StringWriter();
			RenderErCol(w);
			JS.Write("document.getElementById('divErKol').innerHTML={0};", AddJSArg(w.ToString()));
		}

		protected void RenderErCol(System.IO.TextWriter w)
		{
			w.Write("");
			if (nkl._Date.Length == 0)
				return;
			if (sl._SkladFrom.Length == 0)
				return;
			if (sl._Resource.Length == 0)
				return;
			if (sl._Unit.Length == 0)
				return;
			if (sl._Kolichestvo.Length == 0)
				return;


			string ostatok = V2.Transactions.Transaction.GetOstatokResource(sl._SkladFrom, sl._Resource, sl._Unit, Kesco.Lib.Web.ConvertExtention.Convert.DateTime2Str(nkl.Date.AddDays(1)), ResourceChild.Value.Equals("1"), OstatokType.Value);

			if ((decimal)sl.Kolichestvo > Kesco.Lib.Web.ConvertExtention.Convert.Str2Decimal(ostatok))
				w.Write("количество реализуемого продукта превышает остаток на складе");
		}


		void V3CS_RefreshGross()
		{
			System.IO.StringWriter w = new System.IO.StringWriter();
			RenderGross(w);
			JS.Write("document.getElementById('divGross').innerHTML={0};", AddJSArg(w.ToString()));
		}


		protected void RenderGross(System.IO.TextWriter w)
		{
			if (sl._Kolichestvo.Length == 0 || sl._Upakovka.Length == 0 || sl._Unit.Length == 0)
				return;

			V2.Resources.Resource.RcExUnit rxu = new V2.Resources.Resource.RcExUnit(sl._Upakovka);
			if (rxu.Unavailable)
				return;

			double kolMest = sl.Kolichestvo / sl.Resource.ConvertionCoefficient(sl.Unit, rxu.Unit);
			int fKolMest = (int)Math.Ceiling(kolMest);
			if (fKolMest == 0)
				return;
			w.Write("Количество мест: <i>" + fKolMest + "</i>");
			w.Write("<br>Масса брутто(кг): <i>" + ((fKolMest * Kesco.Lib.Web.ConvertExtention.Convert.Str2Double(rxu._WeightGross))).ToString("N3") + "</i>");
		}

		#endregion


		#region ЕдиницаИзмерения
		void V3CS_RefreshOsnUnit()
		{
			System.IO.StringWriter w = new System.IO.StringWriter();
			RenderOsnUnit(w);
			JS.Write("document.getElementById('divOsnUnit').innerHTML={0};", AddJSArg(w.ToString()));
		}

		protected void RenderOsnUnit(System.IO.TextWriter w)
		{
			if (sl._MCoef.Length == 0)
			{
				w.Write("");
				return;
			}
			if (sl._Resource.Length == 0)
			{
				w.Write("");
				return;
			}
			V2.Resources.Resource res = new V2.Resources.Resource(sl._Resource);
			if (res.Unavailable)
			{
				w.Write("");
				return;
			}

			if (res._Unit.Length == 0 || res.Unit.Unavailable)
			{
				w.Write("");
				return;
			}

			w.Write(res.Unit._SymbolRus);
		}

		void V3CS_RefreshAdvUnit()
		{
			System.IO.StringWriter w = new System.IO.StringWriter();
			RenderAdvUnit(w);
			JS.Write("document.getElementById('divAdvUnit').innerHTML={0};", AddJSArg(w.ToString()));
		}
		protected void RenderAdvUnit(System.IO.TextWriter w)
		{
			if (sl._Unit.Length == 0)
			{
				w.Write("");
				return;
			}
			V2.Resources.Unit un = new V2.Resources.Unit(sl._Unit);
			if (un.Unavailable)
			{
				w.Write("");
				return;
			}

			w.Write("1 " + un._SymbolRus + " = ");

		}

		#endregion
		#endregion

		#region Остаток на складе
		void GetOstatok()
		{
			if (sl._Resource.Length == 0 || sl._SkladFrom.Length == 0 ||
				sl._Unit.Length == 0 || nkl._Date.Length == 0)
			{
				ClearOstatok();
				RefreshOstatok();
				return;
			}

			string Unit_SymbolRus = (sl._Unit.Length > 0 ? sl.Unit._SymbolRus : "");
			string _unit = sl._Unit;

			if (sl._Upakovka.Length > 0)
			{
				V2.Resources.Unit up = new V2.Resources.Unit(sl.Upakovka._Unit);
				Unit_SymbolRus = up._SymbolRus;
				_unit = sl.Upakovka._Unit;
			}

			Unit_SymbolRus = " " + Unit_SymbolRus;


			string ost1 = V2.Transactions.Transaction.GetOstatokResource(sl._SkladFrom, sl._Resource, _unit, nkl._Date, ResourceChild.Value.Equals("1"), OstatokType.Value);
			string ost2 = V2.Transactions.Transaction.GetOstatokResource(sl._SkladFrom, sl._Resource, _unit, Kesco.Lib.Web.ConvertExtention.Convert.DateTime2Str(nkl.Date.AddDays(1)), ResourceChild.Value.Equals("1"), OstatokType.Value);

			BDOst.Value = ost1;
			EDOst.Value = ost2;

			BDUnit.Value = EDUnit.Value = Unit_SymbolRus;

			RefreshOstatok();


		}

		void ClearOstatok()
		{
			BDOst.Value = "";
			EDOst.Value = "";
			BDUnit.Value = "";
			EDUnit.Value = "";
		}

		void RefreshOstatok()
		{
			BDOst.RefreshRequired = true;
			EDOst.RefreshRequired = true;
			BDUnit.RefreshRequired = true;
			EDUnit.RefreshRequired = true;
		}

		int GetScale()
		{
			int scale = 3;

			if (sl._Resource.Length > 0 && sl._Unit.Length > 0)
				scale = sl.Resource.GetScale4Unit(sl._Unit, scale);

			if (sl._Upakovka.Length > 0)
				scale = sl.Resource.GetScale4Unit(sl.Upakovka._Unit, scale);
			return scale;
		}
		#endregion

		void FillPositionFromDogovor()
		{
			V2.Docs.Dogovora.Dogovor.Position[] positions = null;
			if (nkl._Prilozhenie.Length > 0 && !nkl.Prilozhenie.Unavailable && nkl.Prilozhenie._Positions.Length > 0)
				positions = nkl.Prilozhenie.Positions;
			else if (nkl._Dogovor.Length > 0 && !nkl.Dogovor.Unavailable && nkl.Dogovor._Positions.Length > 0)
				positions = nkl.Dogovor.Positions;
			else
				return;

			foreach (V2.Docs.Dogovora.Dogovor.Position p in positions)
			{
				if (!p._Resource.Equals(sl._Resource))
					continue;

				sl._Kolichestvo = p._Kolichestvo.Length == 0 ? (sl._Kolichestvo.Length == 0 ? "1" : sl._Kolichestvo) : p._Kolichestvo;
				sl._Unit = p._Unit.Length > 0 ? p._Unit : sl.Resource._Unit;

				sl._CostOutNDS = p._Cost.Length > 0 ? p._Cost : "0";
				sl._StavkaNDS = p._RateVAT.Length > 0 ? p._RateVAT : Kesco.Lib.Web.Config.Settings.NDS_ID_DEFAULT;
				sl.Recalc(this, "", "2", "CostOutNDS", "0", 2);
			}
		}


	}
}
