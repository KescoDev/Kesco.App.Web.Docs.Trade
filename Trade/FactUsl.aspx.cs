using System;
using System.Collections.Specialized;
using System.Text.RegularExpressions;
using System.Xml;

using Kesco.Lib.Log;
using Kesco.Lib.Web.DataObjectModel.Business.V2.Corporate;
using Kesco.Lib.Web.DBManager;

using V2 = Kesco.Lib.Web.DataObjectModel.Business.V2;
using V3 = Kesco.Lib.Web.DataObjectModel.Web.V3;


namespace Trade
{
	public partial class FactUsl : V3.EntityPage
	{
		#region Fields controls

		public V2.Docs.USL.FactUsl sl;
		public V2.Docs.SCH.Nakladnaya nkl = null;
		public V2.Docs.AKTS.AktUsl akt = null;
		protected V2.Docs.Doc MrisSaleDoc = null;
		protected System.Web.UI.HtmlControls.HtmlTableRow trAgent1;
		#endregion
		protected V3.Select MrisSale;

		#region Properties
		public bool DocSigned
		{
			get
			{
				bool fl = false;

				switch (sl._DocumentType)
				{
					case Kesco.Lib.Web.DocTypes.DocType._TTN:
						fl = nkl.Signed;
						break;
					case Kesco.Lib.Web.DocTypes.DocType._ActUSL:
						fl = akt.Signed;
						break;
				}
				return fl;
			}
		}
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
				return MrisSaleDoc != null ? MrisSaleDoc.CurrencyScale : 2;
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

		public bool ReloadUsl //При загрузке формы DistribUsl терятся информация о позициях которые необходимо загрузить снова
		{
			get
			{
				return El.HasAttribute("ReloadUsl") && El.GetAttribute("ReloadUsl").Equals("1");
			}
			set
			{
				El.SetAttribute("ReloadUsl", value ? "1" : "0");
			}
		}
		#endregion

		void SetBinder()
		{
			Resource.Binder = new V3.Binder(sl, "_Resource");
			ResourceRus.Binder = new V3.Binder(sl, "_ResourceRus");
			ResourceLat.Binder = new V3.Binder(sl, "_ResourceLat");
			Agent1.Binder = new V3.Binder(sl, "_Agent1");
			Agent2.Binder = new V3.Binder(sl, "_Agent2");
			Kolichestvo.Binder = new V3.Binder(sl, "_Kolichestvo");
			Un.Binder = new V3.Binder(sl, "_Unit");
			MCoef.Binder = new V3.Binder(sl, "_MCoef");

			CostOutNDS.Binder = new V3.Binder(sl, "_CostOutNDS");
			StavkaNds.Binder = new V3.Binder(sl, "_StavkaNDS");
			SummaOutNDS.Binder = new V3.Binder(sl, "_SummaOutNDS");
			SummaNDS.Binder = new V3.Binder(sl, "_SummaNDS");
			Vsego.Binder = new V3.Binder(sl, "_Vsego");
		}


		void SetDataSource()
		{
			//if (!postRequest) V2.StavkaNds.FillItems(StavkaNDS.Items);

			V3.Dso4Select.StavkaNDS dsoStavkaNds;
			StavkaNds.DataSource = dsoStavkaNds = new V3.Dso4Select.StavkaNDS();

			var dateNds = sl.Document._Date.Length > 0 ? sl.Document.Date: DateTime.Today;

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
				case Kesco.Lib.Web.DocTypes.DocType._ActUSL:
					if (akt._Ispolnitel.Length > 0 && !akt.Ispolnitel.Unavailable)
					{
						_area = akt.Ispolnitel._Area;
						_areaPerson1 = _area;
					}
					if (akt._Zakazchik.Length > 0 && !akt.Zakazchik.Unavailable)
						_areaPerson2 = akt.Zakazchik._Area;
					break;
			}



			dsoStavkaNds.Areaid.Add(0);
			if (_area.Length > 0)
				dsoStavkaNds.Areaid.Add(int.Parse(_area));

			if (_areaPerson1.Length > 0 && !_areaPerson1.Equals(Area.RussiaID) && _areaPerson2 == Area.RussiaID)
				dsoStavkaNds.Areaid.Add(int.Parse(Area.RussiaID));

			dsoStavkaNds.Areaid.Enabled = dsoStavkaNds.Areaid.Fixed = true;

			StavkaNds.TryFindSingleValue();
		}

		void SetValidators()
		{
			Resource.Validator = new V3.RequiredValidator();
			ResourceRus.Validator = new V3.RequiredValidator();
			Kolichestvo.Validator = new V3.RequiredValidator();
			CostOutNDS.Validator = new V3.RequiredValidator();
			StavkaNds.Validator = new V3.RequiredValidator();
			SummaOutNDS.Validator = new V3.RequiredValidator();
			SummaNDS.Validator = new V3.RequiredValidator();
			Vsego.Validator = new V3.RequiredValidator();
		}


		void SetConstFilter()
		{
			Resource.DataSource.Root.Add(3);
			Resource.DataSource.Root.Fixed = Resource.DataSource.Root.Enabled = true;
		}


		void SetHandlers()
		{
			Resource.V3EV_Changed += new V3.ChangedEventHandler(Resource_V3EV_Changed);
			ResourceRus.PreRender += new EventHandler(ResourceRus_PreRender);
			ResourceRus.V3EV_Changed += new V3.ChangedEventHandler(ResourceRus_V3EV_Changed);
			ResourceLat.PreRender += new EventHandler(ResourceLat_PreRender);
			ResourceLat.V3EV_Changed += new V3.ChangedEventHandler(ResourceLat_V3EV_Changed);

			Kolichestvo.PreRender += new EventHandler(Kolichestvo_PreRender);
			Kolichestvo.V3EV_Changed += new V3.ChangedEventHandler(Kolichestvo_V3EV_Changed);


			CostOutNDS.PreRender += new EventHandler(CostOutNDS_PreRender);
			CostOutNDS.V3EV_Changed += new V3.ChangedEventHandler(CostOutNDS_V3EV_Changed);

			StavkaNds.PreRender += new EventHandler(StavkaNds_PreRender);
			StavkaNds.V3EV_Changed += new V3.ChangedEventHandler(StavkaNds_V3EV_Changed);

			SummaOutNDS.PreRender += new EventHandler(SummaOutNDS_PreRender);
			SummaOutNDS.V3EV_Changed += new V3.ChangedEventHandler(SummaOutNDS_V3EV_Changed);

			SummaNDS.PreRender += new EventHandler(SummaNDS_PreRender);
			SummaNDS.V3EV_Changed += new V3.ChangedEventHandler(SummaNDS_V3EV_Changed);

			Vsego.PreRender += new EventHandler(Vsego_PreRender);
			Vsego.V3EV_Changed += new V3.ChangedEventHandler(Vsego_V3EV_Changed);

			Agent1.V3EV_Changed += new V3.ChangedEventHandler(Agent1_V3EV_Changed);

			UnitAdv.V3EV_BeforeSearch += new EventHandler(UnitAdv_V3EV_BeforeSearch);
			UnitAdv.V3EV_Changed += new V3.ChangedEventHandler(UnitAdv_V3EV_Changed);
			UnitAdv.PreRender += new EventHandler(UnitAdv_PreRender);
		}


		void SetControlFocusOrder()
		{
			Resource.NextControl = ResourceRus;
			ResourceRus.NextControl = ResourceLat;
			ResourceLat.NextControl = Agent1;
			Agent1.NextControl = Agent2;
			Agent2.NextControl = UnitAdv;
			UnitAdv.NextControl = Kolichestvo;
			Kolichestvo.NextControl = CostOutNDS;
			CostOutNDS.NextControl = StavkaNds;
			StavkaNds.NextControl = SummaOutNDS;
			SummaOutNDS.NextControl = SummaNDS;
			SummaNDS.NextControl = Vsego;
		}


		void SetMasterControl()
		{
		}


		void SetReadOnly()
		{
			Un.ReadOnly = MCoef.ReadOnly = true;

			//if (!postRequest) ResourceLat.ReadOnly=ResourceRus.ReadOnly=true;


			Agent1.ReadOnly =
			Agent2.ReadOnly =
			Resource.ReadOnly =
			Kolichestvo.ReadOnly =
			UnitAdv.ReadOnly =
			CostOutNDS.ReadOnly =
			SummaOutNDS.ReadOnly =
			SummaNDS.ReadOnly =
			Vsego.ReadOnly =
			StavkaNds.ReadOnly =
			ResourceLat.ReadOnly =
			ResourceRus.ReadOnly = !Editable;
		}


		void SetInitValue()
		{
			if (!postRequest)
			{
				Resource.SetFocus();
				if (sl._Resource.Length > 0)
					Kolichestvo.MinScale = sl.Resource.GetScale4Unit(sl._Unit, 3);
				else
					Kolichestvo.MinScale = 3;

				CostOutNDS.MinScale =
					SummaOutNDS.MinScale =
					SummaNDS.MinScale =
					Vsego.MinScale = Scale;

				if (CheckPersonBProject(sl.Document._Person1))
					JS.Write("if (document.getElementById('trAgent1')!=null) document.getElementById('trAgent1').style.display='block';");
				if (CheckPersonBProject(sl.Document._Person2))
					JS0.Write("if (document.getElementById('trAgent2')!=null) document.getElementById('trAgent2').style.display='block';");

				V3CS_RefreshDetails();
			}


			StringCollection colP = new StringCollection();

			if (sl._DocumentType.Equals(Kesco.Lib.Web.DocTypes.DocType._TTN))
			{
				if (nkl._Postavschik.Length > 0)
					colP.Add(nkl._Postavschik);
				if (nkl._Platelschik.Length > 0)
					colP.Add(nkl._Platelschik);
				if (nkl._GOPerson.Length > 0)
					colP.Add(nkl._GOPerson);
				if (nkl._GPPerson.Length > 0)
					colP.Add(nkl._GPPerson);
			}
			else if (sl._DocumentType.Equals(Kesco.Lib.Web.DocTypes.DocType._ActUSL))
			{
				if (akt._Ispolnitel.Length > 0)
				{
					if (!colP.Contains(akt._Ispolnitel))
						colP.Add(akt._Ispolnitel);
				}
				if (akt._Zakazchik.Length > 0)
				{
					if (!colP.Contains(akt._Zakazchik))
						colP.Add(akt._Zakazchik);
				}
				if (akt._GOPerson.Length > 0)
				{
					if (!colP.Contains(akt._GOPerson))
						colP.Add(akt._GOPerson);
				}
				if (akt._GPPerson.Length > 0)
				{
					if (!colP.Contains(akt._GPPerson))
						colP.Add(akt._GPPerson);
				}

			}
			if (colP.Count > 0)
				Resource.DataSource.PersonList = Kesco.Lib.Web.ConvertExtention.Convert.Collection2Str(colP);
		}


		protected override void V3_Init()
		{
			base.V3_Init();

			sl = new V2.Docs.USL.FactUsl(entityID.ToString());
			if (sl._ID == "0")
				throw new LogicalException("Не инициализирован объект ОказанныеУслуги. Откройте редактируемую позицию повторно.", "", System.Reflection.Assembly.GetExecutingAssembly().GetName(), Priority.Info);

			if (!postRequest)
			{
				ChannelRead();
				ChannelClose();

				if (sl != null && !sl.Unavailable && sl.Resource != null && !sl.Resource.Unavailable && sl._ResourceRus.Length == 0)
					sl._ResourceRus = sl.Resource._Name;

				ReloadUsl = false;
			}

			if (sl._Document.Length > 0)
			{
				switch (sl._DocumentType)
				{
					case Kesco.Lib.Web.DocTypes.DocType._TTN:
						MrisSaleDoc = nkl = new V2.Docs.SCH.Nakladnaya(sl._Document);
						break;
					case Kesco.Lib.Web.DocTypes.DocType._ActUSL:
						MrisSaleDoc = akt = new V2.Docs.AKTS.AktUsl(sl._Document);
						break;
					default:
						throw new Exception("Тип документа не определен.");
				}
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

		protected override void V3_ProcessClientCommand(string name)
		{
			switch (name)
			{
				case "Accept":
					Accept();
					break;
				case "Help":
					JS.Write("Kesco.windowOpen('" + HelpURL + "','_blank', 'status=no,toolbar=no,menubar=no,location=no,resizable=yes,scrollbars=yes');");
					break;
				case "Delete":
					Delete();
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
				case "ShowResourceRus":
					break;
				case "ShowResourceLat":
					break;
				case "DistribUsl":
					DistribUsl(ElCmd.HasAttribute("arg0") ? ElCmd.GetAttribute("arg0") : null);
					break;//dialogResult);
				case "Agent":
					sl._Agent1 = ElCmd.GetAttribute("arg0");
					Agent1.RefreshRequired = true;
					if (sl._Agent1.Equals("0"))
						Agent1_Changed();
					break;
				default:
					base.V3_ProcessClientCommand(name);
					break;
			}
		}


		void DistribUsl(string dialogResult)
		{
			if (dialogResult == null)
			{
				if (sl._Document.Length == 0)
				{
					V3CS_Alert("Документ основание не определен.");
					return;
				}
				if (!sl.Document.New && sl.Document.Unavailable)
				{
					V3CS_Alert("Документ основание не доступен.");
					return;
				}
				if (sl.Document._Person1.Length == 0)
				{
					V3CS_Alert("Не указан исполнитель.");
					return;
				}
				if (sl.Document.Person1.Unavailable)
				{
					V3CS_Alert("Лицо(исполнитель) не доступно.");
					return;
				}
				if (sl.Document._Date.Length == 0)
				{
					V3CS_Alert("Не указана дата документа.");
					return;
				}
				if (sl._Resource.Length == 0)
				{
					V3CS_Alert("Не указана услуга.");
					V3CS_SetFocus(Resource.ID);
					return;
				}
				if (sl._Agent1 == "0")
				{
					V3CS_Alert("Лицо(исполнитель) не является агентом.");
					return;
				}
				if (sl.Document._Resource1 == "")
				{
					V3CS_Alert("Не указана валюта оплаты.");
					return;
				}

				string _dateDoc = Kesco.Lib.Web.ConvertExtention.Convert.DateTime2Str(sl.Document.Date);

				JS.Write(@"doSrvCmd('DistribUsl',
						Kesco.windowShowModalDialog('distribusl.aspx?docid={0}&dvid={1}&Res={2}&Person={3}&Unit={4}&Date={5}&Cur={6}&Shipment={7}','{8}',{9}));",
					sl._Document,
					sl._ID,
					sl._Resource,
					sl.Document._Person1,
					sl._Unit,
					_dateDoc,
					UE != 0 ? "-1" : sl.Document._Resource1,
					"",
					GetNaborsXML(),
					AddJSArg(new V3.DialogWindowFeatures(600, 550, true, true).ToString()));
			}
			else if (dialogResult.Length > 0)
			{
				int start = dialogResult.IndexOf(',');
				string newID = dialogResult.Substring(0, start);

				if (newID.Length > 0)
				{
					V2.Docs.USL.FactUsl newSL = new V2.Docs.USL.FactUsl(newID);

					entityID = int.Parse(newID);

					sl._CostOutNDS = newSL._CostOutNDS;
					sl._Kolichestvo = newSL._Kolichestvo;
					sl._SummaNDS = newSL._SummaNDS;
					sl._SummaOutNDS = newSL._SummaOutNDS;
					//sl._Unit = newSL._Unit;
					//sl._UnitEx = newSL._UnitEx;
					sl._Vsego = newSL._Vsego;
					sl._DocumentType = newSL._DocumentType;
					sl._Document = newSL._Document;
				}

				if (start != -1)
				{
					string nabor = dialogResult.Substring(++start, dialogResult.Length - start);
					sl._Nabors = nabor;
				}

				ReloadUsl = true;

				V3CS_RefreshDetails();

				Kolichestvo.RefreshRequired =
				CostOutNDS.RefreshRequired =
				SummaOutNDS.RefreshRequired =
				SummaNDS.RefreshRequired =
				Vsego.RefreshRequired = true;
			}
		}


		string GetNaborsXML()
		{
			if (sl._Nabors.Length == 0)
				return "";

			XmlDocument doc = new XmlDocument();
			XmlElement root = doc.CreateElement("root");
			doc.AppendChild(root);


			XmlElement el;
			double s = 0;
			foreach (V2.Docs.USL.NaborUsl nabor in sl.Nabors)
			{
				el = doc.CreateElement("r");
				el.SetAttribute("kol", nabor._Kolichestvo);
				el.SetAttribute("sum", nabor._Summa);
				el.SetAttribute("dv", nabor._MoveTo); // код движения на склад
				el.SetAttribute("freeKol", nabor._FreeKol);
				root.AppendChild(el);
				s += nabor.Summa;
			}

			root.SetAttribute("res", sl._Resource);
			root.SetAttribute("Nabor", Kesco.Lib.Web.ConvertExtention.Convert.Double2Str(s, 2));


			return doc.OuterXml;
		}

		#region EditPosition

		private bool PreSave()
		{
			if (akt != null)
			{
				akt.LoadSigns();
				if (akt._Signs.Length > 0)
				{
					V3CS_Alert("Электронная форма документа подписана.\n\n(рекомендуется посмотреть текущее состояние электронной формы в архиве)");
					return false;
				}
			}
			if (nkl != null)
			{
				nkl.LoadSigns();
				if (nkl._Signs.Length > 0)
				{
					V3CS_Alert("Электронная форма документа подписана.\n\n(рекомендуется посмотреть текущее состояние электронной формы в архиве)");
					return false;
				}
			}

			if (sl._Resource.Length == 0)
			{
				V3CS_Alert("Не указазан ресурс.");
				Resource.SetFocus();
				return false;
			}

			if (sl._ResourceRus.Length == 0)
			{
				V3CS_Alert("Не указазано название ресурса.");
				ResourceRus.SetFocus();
				return false;
			}

			if (sl._Agent1.Equals("1") && sl._Nabors.Length == 0)
				return true;


			if (sl._Kolichestvo.Length == 0)
			{
				V3CS_Alert("Не заполнено поле 'Количество'.");
				Kolichestvo.SetFocus();
				return false;
			}
			else if (sl.Kolichestvo <= 0)
			{
				V3CS_Alert("Количество должно быть больше 0.");
				Kolichestvo.SetFocus();
				return false;
			}


			if (sl._CostOutNDS.Length == 0)
			{
				V3CS_Alert("Не заполнено поле 'Цена без НДС'.");
				CostOutNDS.SetFocus();
				return false;
			}
			else
				if (sl.CostOutNDS == 0)
			{
				V3CS_Alert("Цена без НДС должна быть больше или меньше 0.");
				CostOutNDS.SetFocus();
				return false;
			}

			if (sl._StavkaNDS.Length == 0)
			{
				V3CS_Alert("Не заполнено поле 'Cтавка НДС.");
				StavkaNds.SetFocus();
				return false;
			}

			if (sl._SummaOutNDS.Length == 0)
			{
				V3CS_Alert("Не заполнено поле 'Cумма без НДС.");
				SummaOutNDS.SetFocus();
				return false;
			}
			else
			if (sl.SummaOutNDS == 0)
			{
				V3CS_Alert("Сумма без НДС должна быть больше или меньше 0.");
				SummaOutNDS.SetFocus();
				return false;
			}

			if (sl._SummaNDS.Length == 0)
			{
				V3CS_Alert("Не заполнено поле 'Cумма НДС.");
				SummaNDS.SetFocus();
				return false;
			}


			if (sl._Vsego.Length == 0)
			{
				V3CS_Alert("Не заполнено поле 'Всего'.");
				SummaOutNDS.SetFocus();
				return false;
			}
			else
			if (sl.Vsego == 0)
			{
				V3CS_Alert("Всего должно быть больше или меньше 0.");
				SummaOutNDS.SetFocus();
				return false;
			}

			return true;
		}


		void Accept_NKL()
		{
			//if (nkl._MrisSales.Length==0)
			//{
			//	V3CS_Alert("Сохранение документа только с услугами не возможно, т.к. в документе не указано ни одного продукта!");
			//	return;
			//}

			if (sl._Agent1.Equals("1") && sl._Nabors.Length == 0)
			{
				ChannelWrite();
				CloseNabor();
			}
			else if (nkl.New || nkl.DataUnavailable)
			{
				ChannelWrite();
				Close();
			}
			else
			{
				nkl.Save();
				Close();
			}

		}

		void Accept_AKT()
		{

			if (sl._Agent1.Equals("1") && sl._Nabors.Length == 0)
			{
				ChannelWrite();
				CloseNabor();
			}
			else if (akt.New || akt.DataUnavailable)
			{
				ChannelWrite();
				Close();
			}
			else
			{
				akt.Save();
				Close();
			}
		}
		private void Accept()
		{
			if (!PreSave())
				return;

			StringCollection col = null;

			switch (sl._DocumentType)
			{
				case Kesco.Lib.Web.DocTypes.DocType._TTN:

					if (ReloadUsl)
						nkl.ReloadUsls(); //Перезагружаем все позиции в том случае если добавляется новая запись

					col = Kesco.Lib.Web.ConvertExtention.Convert.Str2Collection(nkl._Usls);
					if (!col.Contains(sl._ID))
						col.Add(sl._ID);
					nkl._Usls = Kesco.Lib.Web.ConvertExtention.Convert.Collection2Str(col);
					Accept_NKL();
					break;
				case Kesco.Lib.Web.DocTypes.DocType._ActUSL:
					if (ReloadUsl)
						akt.ReloadUsls(); //Перезагружаем все позиции в том случае если добавляется новая запись
					col = Kesco.Lib.Web.ConvertExtention.Convert.Str2Collection(akt._Usls);
					if (!col.Contains(sl._ID))
						col.Add(sl._ID);
					akt._Usls = Kesco.Lib.Web.ConvertExtention.Convert.Collection2Str(col);
					Accept_AKT();
					break;
				default:
					Close();
					break;
			}
		}

		private void Delete()
		{
			ChannelWrite();
			CloseDelete();
		}

		private void Close()
		{
			JS.Write("window.returnValue='1';window.close();");
		}

		private void CloseDelete()
		{
			JS.Write("window.returnValue='2';window.close();");
		}

		private void CloseNabor()
		{
			JS.Write("window.returnValue='_" + sl._ID + "';window.close();");
		}

		#endregion

		#region Handlers

		private void Resource_V3EV_Changed(V3.KescoControl sender, V3.ChangedEventArgs e)
		{
			if (e.OldValue.Equals(e.NewValue))
				return;

			sl._Resource = e.NewValue;  //не надо
			sl._Unit = "";

			ClearUnits();

			sl._Nabors = "";

			if (sl._Resource.Length > 0)
			{
				sl._ResourceRus = sl.Resource._Name;
				sl._ResourceLat = sl.Resource._NameLat;

				UnitAdv.TryFindSingleValue();

				// Добавление русскому разванию ресурса периода его действия в случае, если он оказывался в течении месяца и в количестве 1.
				// Перенесено из формирования печатной формы - позиция сохраняется с подготовленным текстом, ПФ этот текст уже не меняет.
				if (sl._Unit == "6" && sl._Kolichestvo == "1" && sl._DocumentType.Length > 0)
				{
					V2.Docs.Doc doc = null;
					switch (sl._DocumentType)
					{
						case Kesco.Lib.Web.DocTypes.DocType._TTN:
							doc = nkl;
							break;
						case Kesco.Lib.Web.DocTypes.DocType._ActUSL:
							doc = akt;
							break;
					}
					sl._ResourceRus += (doc != null && doc._Date.Length > 0 ? " за " + doc.Date.ToString("MMMM yyyy г.").ToLower() : "");
				}

				Kolichestvo.RefreshRequired = true;
			}
			else
			{
				sl._ResourceRus = "";
				sl._ResourceLat = "";
			}
			UnitAdv.RefreshRequired = true;
			Un.RefreshRequired = true;
			//ResourceLat.ReadOnly=ResourceRus.ReadOnly=true;
			ResourceLat.RefreshRequired = ResourceRus.RefreshRequired = true;
			V3CS_RefreshDetails();
		}


		private void ResourceRus_PreRender(object sender, EventArgs e)
		{
			if (sl._Resource.Length == 0 || sl.Resource.Unavailable)
				return;
			if (!sl._ResourceRus.Equals(sl.Resource._Name))
				ResourceRus.Ntf.Add("русское название не соответствует услуге");
		}
		private void ResourceRus_V3EV_Changed(V3.KescoControl sender, V3.ChangedEventArgs e)
		{

		}
		private void ResourceLat_PreRender(object sender, EventArgs e)
		{
			if (sl._Resource.Length == 0 || sl.Resource.Unavailable)
				return;
			if (!sl._ResourceRus.Equals(sl.Resource._Name))
				ResourceLat.Ntf.Add("латинское название не соответствует продукту");
		}
		private void ResourceLat_V3EV_Changed(V3.KescoControl sender, V3.ChangedEventArgs e)
		{

		}


		private void Agent1_V3EV_Changed(V3.KescoControl sender, V3.ChangedEventArgs e)
		{
			if (sl._Nabors.Length > 0 && sl._Agent1.Equals("0"))
				JS.Write(@"if (confirm('В результате данной операции наборы по данной услуге будут удалены!\nВы уверены?'))
						doSrvCmd('Agent','0');
				else
						doSrvCmd('Agent','1');");
			else
				Agent1_Changed();

		}

		void Agent1_Changed()
		{
			if (sl._Agent1.Equals("0"))
				sl._Nabors = "";

			Kolichestvo.RefreshRequired =
				CostOutNDS.RefreshRequired =
				StavkaNds.RefreshRequired =
				SummaOutNDS.RefreshRequired =
				SummaNDS.RefreshRequired =
				Un.RefreshRequired =
				MCoef.RefreshRequired =
				Vsego.RefreshRequired = true;

			if (sl._Agent1.Equals("1"))
				DisplayRowAgent(false);
			else
				DisplayRowAgent(true);

			V3CS_RefreshDetails();
		}

		private void Kolichestvo_PreRender(object sender, EventArgs e)
		{
			if (sl._Resource.Length > 0)
				Kolichestvo.MinScale = Kolichestvo.MaxScale = sl.Resource.GetScale4Unit(sl._Unit, 0);
			else
				Kolichestvo.MinScale = Kolichestvo.MaxScale = 0;


			if (!Editable)
			{
				Kolichestvo.ReadOnly = true;
			}
			else
			{
				if (sl._Agent1 == "1")
					Kolichestvo.ReadOnly = true;
				else
					Kolichestvo.ReadOnly = false;
			}
		}

		private void Kolichestvo_V3EV_Changed(V3.KescoControl sender, V3.ChangedEventArgs e)
		{
			if (e.NewValue.Length >= 0)
				sl.Recalc(this, e.OldValue, "3", "Kolichestvo", "0", Scale);
		}


		void SetAdvUnitInfo(string _oldVal)
		{
			Kolichestvo.RefreshRequired = true;

			if (_oldVal.Length == 0)
				return;

			V2.Resources.Unit old = new V2.Resources.Unit(_oldVal);
			if (sl._Kolichestvo.Length > 0 && sl._Resource.Length > 0 && !sl.Resource.Unavailable)
				sl._Kolichestvo = Kesco.Lib.Web.ConvertExtention.Convert.Double2Str(sl.Kolichestvo / sl.Resource.ConvertionCoefficient(old, sl.Unit), sl.Resource.GetScale4Unit(sl._Unit, 0));
			V3CS_RefreshDetails();
		}


		private void CostOutNDS_PreRender(object sender, EventArgs e)
		{
			if (!Editable)
				CostOutNDS.ReadOnly = true;
			else
			{
				if (sl._Agent1 == "1")
					CostOutNDS.ReadOnly = true;
				else
					CostOutNDS.ReadOnly = false;
			}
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
		}


		private void StavkaNds_PreRender(object sender, EventArgs e)
		{
			if (!Editable)
				StavkaNds.ReadOnly = true;
			else
			{
				if (sl._Agent1 == "1")
					StavkaNds.ReadOnly = true;
				else
					StavkaNds.ReadOnly = false;
			}
		}

		private void StavkaNds_V3EV_Changed(V3.KescoControl sender, V3.ChangedEventArgs e)
		{
			//if (e.NewValue.Length>=0) sl.Recalc(this,e.OldValue,"2","StavkaNDS","0",Scale);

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


		private void SummaOutNDS_PreRender(object sender, EventArgs e)
		{
			if (!Editable)
				SummaOutNDS.ReadOnly = true;
			else
			{
				if (sl._Agent1 == "1")
					SummaOutNDS.ReadOnly = true;
				else
					SummaOutNDS.ReadOnly = false;
			}
		}
		private void SummaOutNDS_V3EV_Changed(V3.KescoControl sender, V3.ChangedEventArgs e)
		{
			if (sl._StavkaNDS.Length != 0)
				DialogRecalc(e.OldValue, "4", "SummaOutNDS", null);
		}


		private void SummaNDS_PreRender(object sender, EventArgs e)
		{
			if (!Editable)
				SummaNDS.ReadOnly = true;
			else
			{
				if (sl._Agent1 == "1")
					SummaNDS.ReadOnly = true;
				else
					SummaNDS.ReadOnly = false;
			}
		}


		private void SummaNDS_V3EV_Changed(V3.KescoControl sender, V3.ChangedEventArgs e)
		{
			if (sl._StavkaNDS.Length != 0)
				DialogRecalc(e.OldValue, "5", "SummaNDS", null);
		}


		private void Vsego_PreRender(object sender, EventArgs e)
		{
			if (!Editable)
				Vsego.ReadOnly = true;
			else
			{
				if (sl._Agent1 == "1")
					Vsego.ReadOnly = true;
				else
					Vsego.ReadOnly = false;
			}
		}
		private void Vsego_V3EV_Changed(V3.KescoControl sender, V3.ChangedEventArgs e)
		{
			if (sl._StavkaNDS.Length != 0)
				DialogRecalc(e.OldValue, "8", "Vsego", null);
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
		}

		private void UnitAdv_PreRender(object sender, EventArgs e)
		{
			if (!Editable)
				UnitAdv.ReadOnly = true;
			else
			{
				if (sl._Agent1 == "1")
					UnitAdv.ReadOnly = true;
				else
					UnitAdv.ReadOnly = false;
			}
		}


		void ClearUnits()
		{
			UnitAdv.Value = "";
			sl._Unit = "";
			sl._MCoef = "";
			V3CS_RefreshOsnUnit();
			V3CS_RefreshAdvUnit();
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


		#endregion

		protected string pDisplay(bool fl)
		{
			return fl ? "block" : "none";

		}

		void DisplayRowAgent(bool fl)
		{
			for (int i = 0; i <= 7; i++)
			{
				JS.Write("if (document.getElementById('tr_" + i + "')!=null) document.getElementById('tr_" + i + "').style.display='{0}';", pDisplay(fl));
			}

			bool bp = false;

			if (sl._Document.Length != 0 && (!sl.Document.New && sl.Document.Unavailable || sl.Document.New))
				if (sl.Document._Person2.Length > 0)
					bp = CheckPersonBProject(sl.Document._Person2);

			bp = fl && bp;

			//			JS.Write("if (document.getElementById('trAgent2')!=null) document.getElementById('trAgent2').style.display='{0}';",pDisplay(bp));

			if (!fl)
				JS.Write("window.dialogHeight='200px';");
			else
				JS.Write("window.dialogHeight='450px';");

		}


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
				int scale = Scale;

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

		}

		#endregion

		#region Render

		protected void RenderCurrency(System.IO.TextWriter w)
		{
			string _currency = "";

			switch (sl._DocumentType)
			{
				case Kesco.Lib.Web.DocTypes.DocType._TTN:
					_currency = (nkl._Currency.Length > 0 && UE == 0) ? nkl.Currency._Name : "у.е.";
					break;
				case Kesco.Lib.Web.DocTypes.DocType._ActUSL:
					_currency = (akt._Currency.Length > 0 && UE == 0) ? akt.Currency._Name : "у.е.";
					break;

			}
			w.Write(_currency);
		}


		protected void RenderAgent1(System.IO.TextWriter w)
		{

			if (sl._Document.Length == 0)
			{
				w.Write("Лицо1 - агент");
				return;
			}
			if (!sl.Document.New && sl.Document.Unavailable)
			{
				w.Write("Лицо1 - агент");
				return;
			}

			if (!CheckPersonBProject(sl.Document._Person1))
				return;

			switch (sl.Document._Type)
			{
				case Kesco.Lib.Web.DocTypes.DocType._TTN:
					V2.Docs.SCH.Nakladnaya nklA = new V2.Docs.SCH.Nakladnaya(sl._Document);
					if (nklA._Postavschik.Length == 0 || nklA.Postavschik.Unavailable)
						w.Write(nklA.PostavschikField.Name + " - агент");
					else
						w.Write(nklA.Postavschik._Name + " - агент");
					break;
				case Kesco.Lib.Web.DocTypes.DocType._ActUSL:
					V2.Docs.AKTS.AktUsl aktA = new V2.Docs.AKTS.AktUsl(sl._Document);
					if (aktA._Ispolnitel.Length == 0 || aktA.Ispolnitel.Unavailable)
						w.Write(aktA.IspolnitelField.Name + " - агент");
					else
						w.Write(aktA.Ispolnitel._Name + " - агент");
					break;
			}
		}
		protected void RenderAgent2(System.IO.TextWriter w)
		{
			if (sl._Document.Length == 0)
			{
				w.Write("Лицо2 - агент");
				return;
			}
			if (!sl.Document.New && sl.Document.Unavailable)
			{
				w.Write("Лицо1 - агент");
				return;
			}

			if (!CheckPersonBProject(sl.Document._Person2))
				return;


			switch (sl.Document._Type)
			{
				case Kesco.Lib.Web.DocTypes.DocType._TTN:
					V2.Docs.SCH.Nakladnaya nklA = new V2.Docs.SCH.Nakladnaya(sl._Document);
					if (nklA._Platelschik.Length == 0 || nklA.Platelschik.Unavailable)
						w.Write(nklA.PlatelschikField.Name + " - агент");
					else
						w.Write(nklA.Platelschik._Name + " - агент");
					break;
				case Kesco.Lib.Web.DocTypes.DocType._ActUSL:
					V2.Docs.AKTS.AktUsl aktA = new V2.Docs.AKTS.AktUsl(sl._Document);
					if (aktA._Zakazchik.Length == 0 || aktA.Zakazchik.Unavailable)
						w.Write(aktA.ZakazchikField.Name + " - агент");
					else
						w.Write(aktA.Zakazchik._Name + " - агент");
					break;
			}
		}


		void V3CS_RefreshDetails()
		{
			System.IO.StringWriter w = new System.IO.StringWriter();
			RenderDetails(w);
			JS.Write("document.getElementById('Nabors').innerHTML={0};", AddJSArg(w.ToString()));
		}
		protected void RenderDetails(System.IO.TextWriter w)
		{
			if (sl._Agent1 != "1")
				return;

			w.Write("<table cellSpacing='0' cellPadding='0' width='100%' class='grid8'>");
			w.Write("<tr class='gridHeader'>");
			w.Write("<td>набрано из &nbsp");
			w.Write(@"<a href='#'><img id='bDetail' title='редактировать наборы' onclick=""doSrvCmd('DistribUsl')"" src='/Styles/detail.gif' border=0></a>");
			w.Write("</td>");
			w.Write("<td noWrap>в кол-ве</td>");
			w.Write("<td noWrap>на сумму</td>");
			w.Write("</tr>");
			sl.RenderDetails(w, "white", 0, 0, 0, "60%", "150px", false, false, 0, false);
			w.Write("</table>");
		}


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

		bool CheckPersonBProject(string _p)
		{
			if (_p.Length == 0)
				return false;
			V2.Person p = new V2.Person(_p);
			if (p.Unavailable)
				return false;
			if (!p.HasBProject)
				return false;

			return true;
		}

	}
}
