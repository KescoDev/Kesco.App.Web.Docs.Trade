using Kesco;
using Kesco.Lib.Web.DataObjectModel.Business.V2;
using Kesco.Lib.Web.DataObjectModel.Business.V2.Docs.Dogovora;
using Kesco.Lib.Web.DataObjectModel.Business.V2.Docs.Filter;
using Kesco.Lib.Web.DataObjectModel.Business.V2.Docs.Shipment;
using Kesco.Lib.Web.DataObjectModel.Business.V2.Docs.USL;
using Kesco.Lib.Web.DataObjectModel.Business.V2.Persons;
using Kesco.Lib.Web.DataObjectModel.Web.V3;
using Kesco.Lib.Web.DataObjectModel.Web.V3.Dso4Select;
using Kesco.Lib.Web.DataObjectModel.Web.V4;
using Kesco.Lib.Web.DBManager;

using System;
using System.Collections;
using System.Collections.Specialized;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.IO;
using System.Reflection;
using System.Resources;
using System.Text;
using System.Text.RegularExpressions;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

using Binder = Kesco.Lib.Web.DataObjectModel.Web.V3.Binder;
using CheckBox = System.Web.UI.WebControls.CheckBox;
using Image = System.Web.UI.WebControls.Image;
using Label = System.Web.UI.WebControls.Label;
using Table = System.Web.UI.WebControls.Table;
using Unit = System.Web.UI.WebControls.Unit;
using V2 = Kesco.Lib.Web.DataObjectModel.Business.V2;
using V3 = Kesco.Lib.Web.DataObjectModel.Web.V3;


namespace Trade
{
	public partial class AktUsl : DocPage
	{
		#region CONST
		const string _Msg_ЛицоНеДоступно = "лицо не доступно";
		const string _Msg_ЛицоНеПроверено = "лицо не проверено";
		const string _Msg_ЛицоНазвание = "у лица отсутствует краткое название";
		const string _Msg_ЛицоРеквизиты = "у лица отсутствует реквизиты на {0}";

		const string _Msg_СрокДоговора = "срок действия договора не соответствует дате акта";

		const string _Msg_ДокументНеДоступен = "документ не доступен";
		const string _Msg_ДокументНетЭФ = "документ не имеет эл. формы";

		const string _Msg_ПриложениеВалюта = "валюта оплаты не соответствует валюте оплаты в приложении";

		const string _Msg_СчетНеДоступен = "банковский счет не доступен";
		const string _Msg_СчетНеДействует = "банковский счет не действует";
		const string _Msg_СчетВалютаДокумента = "валюта банковского счета не соответствует валюте документа";
		const string _Msg_СчетНеПоДоговору = "банковский счет не соответствует счету в договоре";
		const string _Msg_СчетНеПоПриложению = "банковский счет не соответствует счету в приложении";
		#endregion

		#region Fields
		public V2.Docs.AKTS.AktUsl akt;
		V2.Docs.USL.FactUsl pos;
		ActUslData dataActUSL;
		#endregion

		#region Properties

		/// <summary>
		/// Словарь, выдающий сообщения на локальном языке
		/// </summary>
		protected ResourceManager resx = new ResourceManager("Trade.AktUsl", Assembly.GetExecutingAssembly());

		protected bool IsGuid
		{
			get
			{
				return Request.QueryString["shipguid"] != null;
			}
		}
		protected int SelectedView
		{
			get
			{
				return int.Parse(El.GetAttribute("SV"));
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
		public bool IsCheckAgent2
		{
			get
			{
				return El.GetAttribute("Agent2").Equals("1");
			}
			set
			{
				El.SetAttribute("Agent2", value ? "1" : "0");
			}
		}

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

		int HotelId
		{
			get
			{
				return GetQueryStringIntParameter("HotelId");
			}
		}
		int HotelCustomerId
		{
			get
			{
				return GetQueryStringIntParameter("HotelCustomerId");
			}
		}

		string HotelDateOut
		{
			get
			{
				string dateOut = "";
				GetQueryStringParameter("HotelDateOut", ref dateOut);
				return dateOut;
			}
		}


		public bool ShowIspUsl
		{
			get
			{
				return UserSettings["ShowIspUsl"] == "1";
			}
		}

		public bool ShowZakUsl
		{
			get
			{
				return UserSettings["ShowZakUsl"] == "1";
			}
		}

		public bool IsEditLocal
		{
			get
			{
				return akt.New && (ParentId != 0 || AccessId != 0);
			}
		}


		/// <summary>
		/// Признак действия при проверке табличной части на соответствие ГО/ГП и тр. узлов
		/// "" - проверять в CheckBeforeSave; "update" - привести в соответствие табличную часть; "ignore" - оставить табличную часть как есть
		/// </summary>
		private string uslsAction
		{
			get
			{
				return El.GetAttribute("UslAction");
			}
			set
			{
				El.SetAttribute("UslAction", value.ToString());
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




		#endregion

		#region Declare control




		protected V3.Select Delivery;
		protected V3.Resource Resource;
		protected V3.String ResourceRus;
		protected V3.String ResourceLat;
		protected V3.Number Kolichestvo;
		protected V3.Unit Unit;
		protected V3.Number PriceWithoutNDS;
		protected V3.StavkaNDS Percent;
		protected V3.Number SumWithoutNDS;
		protected V3.Number SumNDS;
		protected V3.Number SumTotal;

		#endregion

		#region Data ActUSL
		[Serializable]
		private class ActUslData
		{
			#region Fields
			private DataTable _deliveryTemp;
			#endregion

			#region Properties
			public DataTable DeliveryTemp
			{
				get
				{
					if (_deliveryTemp == null)
						_deliveryTemp = new DataTable();

					return _deliveryTemp;
				}
				set
				{
					_deliveryTemp = value;
				}
			}
			#endregion

			#region Constructor
			public ActUslData(Guid guid)
			{
				LoadDeliveryTemp(guid);
			}
			#endregion

			#region Public
			public DataRow FindDelivery(int deliveryId)
			{
				DataRow row = null;

				if (DeliveryTemp.Rows.Count > 0)
				{
					DataRow[] rows = DeliveryTemp.Select(string.Format("КодОтправкиВагонаУчасток={0}", deliveryId));
					row = rows.Length == 1 ? rows[0] : null;
				}
				return row;
			}
			public void SetCheckDelivery(int deliveryId, bool check)
			{
				if (DeliveryTemp.Rows.Count > 0)
				{
					DataRow[] rows = DeliveryTemp.Select(string.Format("КодОтправкиВагонаУчасток={0}", deliveryId));
					if (rows.Length == 1)
					{
						rows[0]["Выбор"] = check;
						DeliveryTemp.AcceptChanges();
					}
				}
			}
			public void SetCheckDelivery(bool check)
			{
				foreach (DataRow row in DeliveryTemp.Rows)
				{
					row["Выбор"] = check;
				}
				DeliveryTemp.AcceptChanges();
			}
			public bool IsCheckDelivery(int deliveryId)
			{
				bool res = false;
				if (DeliveryTemp.Rows.Count > 0)
				{
					DataRow[] rows = DeliveryTemp.Select(string.Format("КодОтправкиВагонаУчасток={0}", deliveryId));
					if (rows.Length == 1)
					{
						res = System.Convert.IsDBNull(rows[0]["Выбор"]) ? false : (bool)rows[0]["Выбор"];
					}
				}

				return res;
			}
			public void Save(int documentId, DataTable ost)
			{
				SqlConnection conn = new SqlConnection(Kesco.Lib.Web.DataObjectModel.Env.Docs.ConnectionString);

				try
				{

					string sql = @"
					INSERT INTO vwОказанныеУслуги
					(КодДокумента, Агент1, Агент2, КодУчасткаОтправкиВагона, КодРесурса, РесурсРус, РесурсЛат,
					Количество, КодЕдиницыИзмерения, ЦенаБезНДС, КодСтавкиНДС, СуммаНДС, СуммаБезНДС, Всего, Порядок)
					SELECT @КодДокумента, 1 Агент1, 0 Агент2, @КодУчасткаОтправкиВагона, КодРесурса, РесурсРус, РесурсЛат,
					@Количество, @КодЕдиницыИзмерения, @ЦенаБезНДС, @КодСтавкиНДС, @СуммаНДС, @СуммаБезНДС, @Всего, Порядок
					FROM vwОказанныеУслуги WHERE КодОказаннойУслуги=@НаборКодОказаннойУслугиВходящей

					INSERT INTO НаборыУслуг(КодОказаннойУслугиВходящей,КодОказаннойУслугиИсходящей,Сумма,Количество,ПроизвольноеКоличество)
					VALUES(@НаборКодОказаннойУслугиВходящей,SCOPE_IDKesco.Lib.Web.Entities.Entity(),@НаборСумма,@НаборКоличество,@НаборПроизвольноеКоличество)
					";

					SqlCommand cmd = new SqlCommand(sql, conn);
					SqlParameter pКодДокумента = cmd.Parameters.Add("@КодДокумента", SqlDbType.Int);
					pКодДокумента.Value = documentId;

					SqlParameter pКодУчасткаОтправкиВагона = cmd.Parameters.Add("@КодУчасткаОтправкиВагона", SqlDbType.Int);
					SqlParameter pКодРесурса = cmd.Parameters.Add("@КодРесурса", SqlDbType.Int);

					SqlParameter pКоличество = cmd.Parameters.Add("@Количество", SqlDbType.Float);
					SqlParameter pКодЕдиницыИзмерения = cmd.Parameters.Add("@КодЕдиницыИзмерения", SqlDbType.Int);
					SqlParameter pЦенаБезНДС = cmd.Parameters.Add("@ЦенаБезНДС", SqlDbType.Money);
					SqlParameter pКодСтавкиНДС = cmd.Parameters.Add("@КодСтавкиНДС", SqlDbType.Int);
					SqlParameter pСуммаНДС = cmd.Parameters.Add("@СуммаНДС", SqlDbType.Money);
					SqlParameter pСуммаБезНДС = cmd.Parameters.Add("@СуммаБезНДС", SqlDbType.Money);
					SqlParameter pВсего = cmd.Parameters.Add("@Всего", SqlDbType.Money);

					//Параметры для наборов
					SqlParameter pНаборСумма = cmd.Parameters.Add("@НаборСумма", SqlDbType.Money);
					SqlParameter pНаборКодОказаннойУслугиВходящей = cmd.Parameters.Add("@НаборКодОказаннойУслугиВходящей", SqlDbType.Int);
					SqlParameter pНаборПроизвольноеКоличество = cmd.Parameters.Add("@НаборПроизвольноеКоличество", SqlDbType.Bit);
					SqlParameter pНаборКоличество = cmd.Parameters.Add("@НаборКоличество", SqlDbType.Float);

					//SqlParameter pАгент2 = cmd.Parameters.Add("@Агент2",SqlDbType.TinyInt);

					conn.Open();

					V2.Docs.USL.FactUsl fu = new V2.Docs.USL.FactUsl("0");
					foreach (DataRow row in this.DeliveryTemp.Rows)
					{
						int deliveryId = (int)row["КодОтправкиВагонаУчасток"];

						if (ost != null && ost.Rows.Count > 0)
						{
							DataRow[] rowsOst = ost.Select(string.Format("КодУчасткаОтправкиВагона={0} AND ДоступноеКоличество>0", deliveryId));
							for (int i = 0; i < rowsOst.Length; i++)
							{
								DataRow rowOst = rowsOst[i];

								fu._Delivery = System.Convert.IsDBNull(row["КодОтправкиВагонаУчасток"]) ? "" : row["КодОтправкиВагонаУчасток"].ToString();
								fu._Kolichestvo = System.Convert.IsDBNull(rowOst["ДоступноеКоличество"]) ? "" : rowOst["ДоступноеКоличество"].ToString();
								fu._SummaNDS = "0";
								fu._SummaOutNDS = "0";
								fu._Vsego = "0";
								fu._CostOutNDS = System.Convert.IsDBNull(rowOst["ЦенаБезНДС"]) ? "" : rowOst["ЦенаБезНДС"].ToString();
								fu._StavkaNDS = System.Convert.IsDBNull(rowOst["КодСтавкиНДС"]) ? "" : rowOst["КодСтавкиНДС"].ToString();
								fu._Unit = System.Convert.IsDBNull(rowOst["КодЕдиницыИзмерения"]) ? "" : rowOst["КодЕдиницыИзмерения"].ToString();
								fu._Resource = System.Convert.IsDBNull(rowOst["КодРесурса"]) ? "" : rowOst["КодРесурса"].ToString();
								fu.Recalc(null, "", "2", "CostOutNDS", "0", 2);

								pКоличество.Value = fu._Kolichestvo;

								if (fu._Unit.Length == 0)
									pКодЕдиницыИзмерения.Value = System.DBNull.Value;
								else
									pКодЕдиницыИзмерения.Value = int.Parse(fu._Unit);

								pЦенаБезНДС.Value = fu.CostOutNDS;

								if (fu._StavkaNDS.Length == 0)
									pКодСтавкиНДС.Value = System.DBNull.Value;
								else
									pКодСтавкиНДС.Value = int.Parse(fu._StavkaNDS);

								pСуммаНДС.Value = fu.SummaNDS;
								pСуммаБезНДС.Value = fu.SummaOutNDS;
								pВсего.Value = fu.Vsego;

								if (fu._Resource.Length == 0)
									pКодРесурса.Value = System.DBNull.Value;
								else
									pКодРесурса.Value = int.Parse(fu._Resource);

								if (fu._Delivery.Length == 0)
									pКодУчасткаОтправкиВагона.Value = System.DBNull.Value;
								else
									pКодУчасткаОтправкиВагона.Value = int.Parse(fu._Delivery);

								pНаборКодОказаннойУслугиВходящей.Value = rowOst["КодОказаннойУслуги"].ToString();
								pНаборКоличество.Value = rowOst["ДоступноеКоличество"];
								pНаборСумма.Value = rowOst["ДоступнаяСумма"];
								pНаборПроизвольноеКоличество.Value = System.Convert.IsDBNull(rowOst["ДоступноеКоличество"]) ? 0 : rowOst["ПроизвольноеКоличество"];

								if (fu.Vsego > 0m)
								{
									cmd.ExecuteNonQuery();
								}
							}
						}
					}
				}
				catch (Exception ex)
				{
					throw ex;
				}
				finally
				{
					if (conn.State == ConnectionState.Open)
						conn.Close();
				}
			}
			#endregion

			#region Helper methods
			private void LoadDeliveryTemp(Guid guid)
			{
				Kesco.Lib.Web.DataObjectModel.Env.Docs.Find(string.Format("SELECT * FROM ОтправкаВагоновВыгрузка (nolock) WHERE guid={0}", Kesco.Lib.Web.Entities.Entity.GetSqlLiteral(guid.ToString())), DeliveryTemp);
				DeliveryTemp.Columns.Add("Выбор", typeof(bool)).DefaultValue = false;
				DeliveryTemp.Columns.Add("КоличествоОстатки", typeof(int)).DefaultValue = 0;
			}
			#endregion
		}
		private void SaveDataActUSL()
		{
			El.SetAttribute("data", Kesco.Lib.Web.ConvertExtention.Convert.ConvertToString64(dataActUSL));
		}
		private void LoadDataActUSL()
		{
			string data = El.GetAttribute("data");
			if (data != null && data.Length > 0)
			{
				dataActUSL = Kesco.Lib.Web.ConvertExtention.Convert.ConvertFromString64(El.GetAttribute("data")) as ActUslData;
			}
		}
		#endregion

		#region Override
		protected override void SetNumber(string newValue)
		{
			base.SetNumber(newValue);
			ChangeHTMLTextByID("020000");
		}

		protected override void CreateDoc(ref V2.Docs.Doc doc)
		{
			doc = akt = new V2.Docs.AKTS.AktUsl(EntityID.ToString());
		}

		protected override bool CopyDataFrom(string _doc)
		{
			return true;
		}

		protected override void V3_Init()
		{
			Dogovor.AdvIcons = true;

			base.V3_Init();

			if (!postRequest && !IsPrintVersion)
			{
				if (akt._CorrectingDoc.Length > 0 || akt._CorrectingFlag == "1")
					ShowHideCorrectingDoc(true);

				if (UserSettings["person3"] == null)
					UserSettings["person3"] = "0";
				ShowDetails_Required("3");

				if (UserSettings["person4"] == null)
					UserSettings["person4"] = "0";
				ShowDetails_Required("4");

				UserSettings["ShowIspUsl"] = "0";
				UserSettings["ShowZakUsl"] = "0";
			}

			if (!postRequest)
			{
				this.SelectedView = 1;

				//Другим способом не удается открыть окно позиции документа после сохранения документа
				if (Session["NewAktUSL"] != null && Session["NewAktUSL"].Equals("1"))
				{
					JS.Write("doSrvCmd('DistribUsl','');");
					Session.Remove("NewAktUSL");
				}
				if (Session["NewAktUSL2"] != null && Session["NewAktUSL2"].Equals("1"))
				{
					JS.Write("doSrvCmd('SelectUslugi','');");
					Session.Remove("NewAktUSL2");
				}
				else
				{
					if (IsGuid)
					{
						dataActUSL = new ActUslData(new Guid(Request.QueryString["shipguid"]));
						SaveDataActUSL();
						akt.FillPositionsByGuid(Request.QueryString["shipguid"]);
					}
				}

				IsCheckAgent2 = false;

				DataTable usl = V2.Docs.AKTS.AktUsl.GetUslsGroup(akt._ID);
				Pager.RowsPerPage = 20;
				Pager.CurrentPageNumber = 1;
				Pager.MaxPageNumber = (usl.Rows.Count / Pager.RowsPerPage) + ((usl.Rows.Count % Pager.RowsPerPage) == 0 ? 0 : 1);
			}
			else
			{
				LoadDataActUSL();
			}

			if (ParentId != 0 || AccessId != 0)
			{
				this.SelectedView = 0;
			}

			SetBinder();
			SetDataSource();
			SetValidators();
			SetConstFilter();
			SetHandlers();
			SetControlFocusOrder();
			SetReadOnly();
			SetInitValue();
			InitUslPosControl();

			//Pager
			Pager.CurrentPageChanged += new EventHandler(Pager_CurrentPageChanged);
			Pager.RowsPerPageChanged += new EventHandler(Pager_RowsPerPageChanged);

			Context.Items["akt"] = akt;

			Currency.RefreshRequired = true;

			if (CurrentRow.Length > 0)
			{
				pos = new V2.Docs.USL.FactUsl(CurrentRow);
				BindPosition();
			}
			else
			{
				ClearValidateCurrentPos();
			}

			V3EV_SaveCanceled += new SaveCanceledHandler(ClearSession);

		}

		private void InitUslPosControl()
		{
			//---------------------Контролы позиций отправок---------------------
			Delivery = new Select();
			Delivery.ReadOnly = true;
			Delivery.Width = new Unit("100%");
			Delivery.Page = this;
			Delivery.ID = "Delivery";
			DeliveryPositionNode dso = new DeliveryPositionNode();
			Delivery.DataSource = dso;
			Delivery.V3EV_Changed += new ChangedEventHandler(Delivery_V3EV_Changed);
			v3Controls.Add(Delivery.ID, Delivery);

			//Ресурс
			Resource = new V3.Resource();
			Resource.ReadOnly = true;
			Resource.Width = new Unit("100%");
			Resource.Page = this;
			Resource.ID = "Resource";
			Resource.DataSource.Root.Add(3);
			Resource.DataSource.Root.Fixed = Resource.DataSource.Root.Enabled = true;
			Resource.Validator = new RequiredValidator();
			Resource.V3EV_BeforeSearch += new EventHandler(Resource_V3EV_BeforeSearch);
			Resource.V3EV_Changed += new ChangedEventHandler(Resource_V3EV_Changed);
			v3Controls.Add(Resource.ID, Resource);

			ResourceRus = new V3.String();
			ResourceRus.ReadOnly = true;
			ResourceRus.Width = new Unit("100%");
			ResourceRus.Page = this;
			ResourceRus.ID = "ResourceRus";
			ResourceRus.Validator = new RequiredValidator();
			ResourceRus.V3EV_Changed += new ChangedEventHandler(ResourceRus_V3EV_Changed);
			v3Controls.Add(ResourceRus.ID, ResourceRus);

			ResourceLat = new V3.String();
			ResourceLat.ReadOnly = true;
			ResourceLat.Width = new Unit("100%");
			ResourceLat.Page = this;
			ResourceLat.ID = "ResourceLat";
			v3Controls.Add(ResourceLat.ID, ResourceLat);

			//Количество
			Kolichestvo = new V3.Number();
			Kolichestvo.ReadOnly = true;
			Kolichestvo.Width = new Unit("100%");
			Kolichestvo.Page = this;
			Kolichestvo.MinValue = "0";
			Kolichestvo.ID = "Kolichestvo";
			Kolichestvo.Validator = new RequiredValidator();
			v3Controls.Add(Kolichestvo.ID, Kolichestvo);

			//Ед. изм
			Unit = new V3.Unit();
			Unit.ReadOnly = true;
			Unit.ID = "Unit";
			Unit.Width = new Unit("100%");
			Unit.Page = this;
			Unit.V3EV_BeforeSearch += new EventHandler(Unit_V3EV_BeforeSearch);
			v3Controls.Add(Unit.ID, Unit);

			//Цена за единицу
			PriceWithoutNDS = new V3.Number();
			PriceWithoutNDS.ReadOnly = true;
			PriceWithoutNDS.ID = "PriceWithoutNDS";
			PriceWithoutNDS.Width = new Unit("100%");
			PriceWithoutNDS.Page = this;
			PriceWithoutNDS.Validator = new RequiredValidator();
			v3Controls.Add(PriceWithoutNDS.ID, PriceWithoutNDS);

			//Проценты
			Percent = new V3.StavkaNDS();

			Percent.ReadOnly = true;
			Percent.ID = "Percent";
			Percent.Width = new Unit("100%");
			Percent.Page = this;

			//Percent.DataSource.Valid.Inverse= false;
			//Percent.DataSource.Valid.Enabled=Percent.DataSource.Valid.Fixed= true;

			var dateNds = akt._Date.Length > 0 ? akt.Date : DateTime.Today;
						
			Percent.DataSource.ValidDateFrom.Add(dateNds, FOptItemFlags.EqualsOrLess);
			Percent.DataSource.ValidDateFrom.Enabled = Percent.DataSource.ValidDateFrom.Fixed = true;
			Percent.DataSource.ValidDateTo.Add(dateNds, FOptItemFlags.More);
			Percent.DataSource.ValidDateTo.Enabled = Percent.DataSource.ValidDateFrom.Fixed = true;

			Percent.DataSource.Areaid.Add(0);
			if (akt._Ispolnitel.Length > 0 && !akt.Ispolnitel.Unavailable)
			{
				if (akt.Ispolnitel._Area.Length > 0)
				{
					var area = akt.Ispolnitel._Area;
					Percent.DataSource.Areaid.Add(int.Parse(area));
					if (!area.Equals(V2.Corporate.Area.RussiaID) && akt._Zakazchik.Length > 0 && !akt.Zakazchik.Unavailable &&
					    akt.Zakazchik._Area == V2.Corporate.Area.RussiaID)
						Percent.DataSource.Areaid.Add(int.Parse(V2.Corporate.Area.RussiaID));
				}
			}

			Percent.DataSource.Areaid.Enabled = Percent.DataSource.Areaid.Fixed = true;

			Percent.Validator = new RequiredValidator();
			Percent.V3EV_Changed += new ChangedEventHandler(Percent_V3EV_Changed);

			v3Controls.Add(Percent.ID, Percent);

			//Сумма без НДС
			SumWithoutNDS = new V3.Number();
			SumWithoutNDS.ReadOnly = true;
			SumWithoutNDS.ID = "SumWithoutNDS";
			SumWithoutNDS.Width = new Unit("100%");
			SumWithoutNDS.Page = this;
			SumWithoutNDS.Validator = new RequiredValidator();
			v3Controls.Add(SumWithoutNDS.ID, SumWithoutNDS);

			//Сумма с НДС
			SumNDS = new V3.Number();
			SumNDS.ReadOnly = true;
			SumNDS.ID = "SumNDS";
			SumNDS.Width = new Unit("100%");
			SumNDS.Page = this;
			SumNDS.Validator = new RequiredValidator();
			v3Controls.Add(SumNDS.ID, SumNDS);

			//Всего
			SumTotal = new V3.Number();
			SumTotal.ReadOnly = true;
			SumTotal.ID = "SumTotal";
			SumTotal.Width = new Unit("100%");
			SumTotal.Page = this;
			SumTotal.Validator = new RequiredValidator();
			v3Controls.Add(SumTotal.ID, SumTotal);
		}


		protected override void V3_ProcessClientCommand(string name)
		{
			bool check;

			switch (name)
			{
				case "CopyAkt":
					SetAktDataBy_Akt_DB();
					break;
				case "DeleteNabors":
					DeleteNabors();
					break;
				case "DogovorValidate":
					DogovorValidate();
					break;
				case "AccessValidate":
					AccessValidate(ElCmd.GetAttribute("arg0"));
					break;
				case "CheckEditorLng":
					CheckEditorLng();
					break;
				case "ShowAdvUsls":
					ShowAdvUsls(ElCmd.GetAttribute("arg0"), ElCmd.GetAttribute("arg1"));
					break;
				case "TextEditor":
					TextEditor(ElCmd.HasAttribute("arg0") ? ElCmd.GetAttribute("arg0") : null);
					break;
				case "TextPreview":
					TextPreview();
					break;
				case "MovePos":
					if (CurrentRow.Length == 0)
					{
						MovePosition(ElCmd.GetAttribute("arg0"), ElCmd.GetAttribute("arg1"));
					}
					break;
				case "DistribUsl":
					DistribUsl(ElCmd.GetAttribute("arg0"),
								ElCmd.HasAttribute("arg1") ? ElCmd.GetAttribute("arg1") : null,
								IsGuid ? Request.QueryString["shipguid"] : null);
					break;
				case "SelectUslugi":
					SelectUslugi(ElCmd.GetAttribute("arg0"),
									ElCmd.HasAttribute("arg1") ? ElCmd.GetAttribute("arg1") : null,
									IsGuid ? Request.QueryString["shipguid"] :
											ElCmd.HasAttribute("arg2") ? ElCmd.GetAttribute("arg2") : null);
					break;
				case "RecalcUslugi":
					RecalcUslugi();
					break;
				case "ChangeRField":
					ClearNaborsOrRepairData(ElCmd.GetAttribute("arg0"), ElCmd.GetAttribute("arg1"), ElCmd.GetAttribute("arg2"));
					break;
				case "GetContact":
					GetContact(ElCmd.GetAttribute("arg0"), ElCmd.GetAttribute("arg1"), ElCmd.HasAttribute("arg2") ? ElCmd.GetAttribute("arg2") : null);
					break;

				case "ShowVagonsUSL":
					V3CS_RefreshUsls(ElCmd.GetAttribute("arg0"), "0", "0");
					break;
				case "DocFillBySchet":
					FillAktBy_SchetPredoplata(ElCmd.GetAttribute("arg0"));
					//RefreshView();
					break;
				case "ShowResource":
					if (pos != null && pos.ID < 0)
					{
						akt.CancelLastPostions();
					}
					ClearPositionPointer();
					this.SelectedView = int.Parse(ElCmd.GetAttribute("arg0"));
					V3CS_RefreshUsls();
					break;
				case "EditPosDelivery":
					if (CurrentRow.Length > 0)
					{
						if (CheckBeforeEditPosition())
						{
							SavePosition(CurrentRow);
							ClearPositionPointer();

							CurrentRow = ElCmd.GetAttribute("arg0");
							Delivery.SetFocus();
							EditPositionDelivery();
						}
					}
					else
					{
						CurrentRow = ElCmd.GetAttribute("arg0");
						Delivery.SetFocus();
						EditPositionDelivery();
					}
					break;
				case "EditPosDeliveryGroup":
					if (CurrentRow.Length > 0)
					{
						if (CheckBeforeEditPosition())
						{
							SavePosition(CurrentRow);
							ClearPositionPointer();

							CurrentRow = ElCmd.GetAttribute("arg0");
							Resource.SetFocus();
							EditPositionDelivery();
						}
					}
					else
					{
						CurrentRow = ElCmd.GetAttribute("arg0");
						Resource.SetFocus();
						EditPositionDelivery();
					}
					break;
				case "CancelPos":
					CancelPosition();
					break;
				case "UpdDivDelivery":
					RecalcRecord(ElCmd.GetAttribute("arg0"),
						ElCmd.GetAttribute("arg1"),
						ElCmd.GetAttribute("arg2"),
						ElCmd.GetAttribute("arg3"));
					break;
				case "ApplyPos":
					if ((akt.New || akt.DataUnavailable) && ParentId == 0 && AccessId == 0)
					{
						if (CheckBeforeEditPosition())
						{
							Hashtable ht = new Hashtable();
							CheckGOGPBeforeSave(ht);
							if (ht.Count == 0)
							{
								OpenInDocView = false;
								Save();
							}
						}
					}
					else
					{
						SavePositionDelivery();
					}
					break;
				case "NewRow":
					if (!akt.New)
					{
						if (CurrentRow.Length > 0)
						{
							if (CheckBeforeEditPosition())
							{
								SavePosition(CurrentRow);
								ClearPositionPointer();
							}
						}
						NewRow(null);
					}
					else
					{
						if (CheckBeforeEditPosition())
						{
							//Session["NewRowPos"]="1";
							//OpenInDocView = false;
							//Save();
							NewRow(null);
						}
					}
					break;
				case "DelRow":
					DeletePos(ElCmd.GetAttribute("arg0"));
					break;
				case "CheckAgent2":
					check = ElCmd.GetAttribute("arg1") == "1";
					int id = int.Parse(ElCmd.GetAttribute("arg0"));
					foreach (V2.Docs.USL.FactUsl sl in akt.Usls)
					{
						if (sl.ID == id)
						{
							sl._Agent2 = check && sl.Vsego > 0m ? "1" : "0";
						}
						sl.LongLiver = true;
					}
					break;
				case "CheckAgent2Group":
					check = ElCmd.GetAttribute("arg1") == "1";
					if (!akt.New)
					{
						V2.Docs.AKTS.AktUsl.SetAgent2(ElCmd.GetAttribute("arg0"), check);
						V3CS_RefreshUsls();
					}
					break;
				case "CheckAllGroupAgent2":
					IsCheckAgent2 = ElCmd.GetAttribute("arg0") == "1";
					foreach (V2.Docs.USL.FactUsl sl in akt.Usls)
					{
						if (sl._Delivery.Length == 0)
						{
							sl._Agent2 = IsCheckAgent2 && sl.Vsego > 0m ? "1" : "0";
						}
						sl.LongLiver = true;
					}
					//V3CS_RefreshUsls();
					break;
				case "CheckAllAgent2":
					IsCheckAgent2 = ElCmd.GetAttribute("arg0") == "1";
					foreach (V2.Docs.USL.FactUsl sl in akt.Usls)
					{
						sl._Agent2 = IsCheckAgent2 && sl.Vsego > 0m ? "1" : "0";
						sl.LongLiver = true;
					}
					//V3CS_RefreshUsls();
					break;
				case "Save":
					IsSignRequest = "";
					if (CheckBeforeEditPosition())
						Save();
					break;
				case "SelectVagon":
					SelectVagon(ElCmd.HasAttribute("arg0") ? ElCmd.GetAttribute("arg0") : null);
					break;
				case "CopyPositionUsl":
					if (CurrentRow.Length > 0)
					{
						if (CheckBeforeEditPosition())
						{
							if (IsEditLocal)
							{
								if (pos != null)
									pos.Save();
							}
							else
							{
								SavePosition(CurrentRow);
							}
							ClearPositionPointer();

							CopyPositionUsl(ElCmd.GetAttribute("arg0"));
						}
					}
					else
						CopyPositionUsl(ElCmd.GetAttribute("arg0"));
					break;
				case "DialogRecalc":
					DialogRecalc(ElCmd.GetAttribute("arg0"), ElCmd.GetAttribute("arg1"), ElCmd.GetAttribute("arg2"), ElCmd.GetAttribute("arg3"), ElCmd.GetAttribute("arg4"),
						(ElCmd.HasAttribute("arg5") ? ElCmd.GetAttribute("arg5") : null) //dialogResult
						);
					break;
				case "DialogCostRecalc":
					DialogCostRecalc(ElCmd.GetAttribute("arg0"), ElCmd.GetAttribute("arg1"), ElCmd.GetAttribute("arg2"),
						(ElCmd.HasAttribute("arg3") ? ElCmd.GetAttribute("arg3") : null));
					break;
				case "ChangeField":
					ChangeField(ElCmd.GetAttribute("arg0"), ElCmd.GetAttribute("arg1"), ElCmd.GetAttribute("arg2"));
					break;
				case "RollbackField":
					RollbackField(ElCmd.GetAttribute("arg0"), ElCmd.GetAttribute("arg1"));
					break;
				case "AddSign":
					IsSignRequest = ElCmd.GetAttribute("arg0");
					base.V3_ProcessClientCommand(name);
					break;
				case "DialogUpdateUsls":
					DialogUpdateUsls(ElCmd.GetAttribute("arg0"), ElCmd.GetAttribute("arg1"));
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
		private void RecalcUslugi()
		{
			try
			{
				if (CheckBeforeEditPosition())
				{
					//OpenInDocView = false;
					akt.Save();
					if (akt.ID > 0)
					{
						dataActUSL.Save(akt.ID, GetOstatki(Ispolnitel.Value));
						V2.Docs.Doc.ClearDeliveryTemporary(Request.QueryString["shipguid"]);
					}
				}
			}
			catch (Exception ex)
			{
				if (akt.ID == 0)
					throw ex;
			}
			finally
			{
				if (akt.ID != 0)
					V3CS_Navigate(this.Url4Reload);
			}
		}


		private void CheckRequiredData(Hashtable ht)
		{
			if (flagCorrecting.Value == "1")
			{
				if (akt._CorrectingDoc.Length == 0)
				{
					ht.Add("X0", new V3.OnCheckNotification(MSG_НеУказанКорректируемый, true));
					CorrectingDoc.SetFocus();
					return;
				}
			}
			else if (akt._CorrectingDoc.Length > 0)
				CorrectingDoc.Value = "";

			if (akt._Date.Length == 0)
			{
				ht.Add("X0", new OnCheckNotification("Не указана дата акта.", true));
				DocDate.SetFocus();
				return;
			}

			if (akt.DateProvodkiField.IsRequired && akt._DateProvodki.Length == 0)
			{
				ht.Add("X0", new OnCheckNotification("Не указана дата проводки накладной.", true));
				DateProvodki.SetFocus();
				return;
			}

			bool UE;
			CheckFieldDogovorUE(out UE);
			if (!UE)
			{
				if (akt.CurrencyField.IsRequired && akt._Currency.Length == 0)
				{
					ht.Add("X0", new OnCheckNotification("Не указана валюта акта.", true));
					Currency.SetFocus();
					return;
				}
			}
			//Исполнитель
			if (akt.IspolnitelField.IsRequired && akt._Ispolnitel.Length == 0)
			{
				ht.Add("X0", new OnCheckNotification("Не указан Исполнитель.", true));
				Ispolnitel.SetFocus();
				return;
			}

			//Заказчик
			if (akt.ZakazchikField.IsRequired && akt._Zakazchik.Length == 0)
			{
				ht.Add("X0", new OnCheckNotification("Не указан Заказчик.", true));
				Zakazchik.SetFocus();
				return;
			}
			//Договора
			if (akt.DogovorField.IsRequired && akt._Dogovor.Length == 0)
			{
				ht.Add("X0", new OnCheckNotification("Не указан договор.", true));
				Dogovor.SetFocus();
				return;
			}

			SetKursAndScale(ht); //Получение курса и кратности по дате документа

			//ГО
			if (akt.GOPersonField.IsRequired && akt._GOPerson.Length == 0)
			{
				ht.Add("X0", new OnCheckNotification("Не указан грузоотправитель.", true));
				GOPerson.SetFocus();
				return;
			}
			if (akt.GOPersonWeselField.IsRequired && akt._GOPersonWesel.Length == 0)
			{
				ht.Add("X0", new OnCheckNotification("Не указан пункт назначения.", true));
				GOPersonWesel.SetFocus();
				return;
			}
			if (akt.GOPersonNoteField.IsRequired && akt._GOPersonNote.Length == 0)
			{
				ht.Add("X0", new OnCheckNotification("Не указаны отметки грузоотправителя.", true));
				GOPersonNote.SetFocus();
				return;
			}
			if (akt.GOPersonDataField.IsRequired && akt._GOPersonData.Length == 0)
			{
				V3CS_Alert("Не указаны реквизиты грузоотправителя.");
				return;
			}

			//ГП
			if (akt.GPPersonField.IsRequired && akt._GPPerson.Length == 0)
			{
				ht.Add("X0", new OnCheckNotification("Не указан грузополучатель.", true));
				GPPerson.SetFocus();
				return;
			}
			if (akt.GPPersonWeselField.IsRequired && akt._GPPersonWesel.Length == 0)
			{
				ht.Add("X0", new OnCheckNotification("Не указан пункт назначения.", true));
				GPPersonWesel.SetFocus();
				return;
			}
			if (akt.GPPersonNoteField.IsRequired && akt._GPPersonNote.Length == 0)
			{
				ht.Add("X0", new OnCheckNotification("Не указаны отметки грузополучателя.", true));
				GPPersonNote.SetFocus();
				return;
			}
			if (akt.GPPersonDataField.IsRequired && akt._GPPersonData.Length == 0)
			{
				V3CS_Alert("Не указаны реквизиты грузополучателя.");
				return;
			}

			if (akt.PrimechanieField.IsRequired && akt._Primechanie.Length == 0)
			{
				ht.Add("X0", new OnCheckNotification("Не указано примечание.", true));
				Primechanie.SetFocus();
				return;
			}

			//if (akt.UslField.IsRequired&&akt._Usls.Length==0){ht.Add("X0",new OnCheckNotification("Не указано ни одной услуги.",true));return;}

			if (akt.PrilozhenieField.IsRequired && akt._Prilozhenie.Length == 0)
			{
				ht.Add("X0", new OnCheckNotification("Не заполнено поле '" + akt.PrilozhenieField.Name + "'", true));
				Prilozhenie.SetFocus();
				return;
			}

			if (akt.BillOfLadingField.IsRequired && akt._BillOfLading.Length == 0)
			{
				ht.Add("X0", new OnCheckNotification("Не заполнено поле '" + akt.BillOfLadingField.Name + "'", true));
				BillOfLading.SetFocus();
				return;
			}

			if (akt.DogovorField.IsRequired && akt._Dogovor.Length == 0)
			{
				ht.Add("X0", new OnCheckNotification("Не заполнено поле '" + akt.DogovorField.Name + "'", true));
				Dogovor.SetFocus();
				return;
			}

			#region проверка договора и приложения

			if (akt._Dogovor.Length > 0)
			{
				if (akt.Dogovor.Unavailable)
				{
					ht.Add("X0", new OnCheckNotification("Документ #" + akt._Dogovor + " не доступен.", true));
					return;
				}
				//if (akt.Dogovor.DataUnavailable){ht.Add("X0",new V3.OnCheckNotification("Документ #"+akt._Dogovor+" не имеет эл.формы.",true)); return;}

				if (akt.Dogovor._Type.Equals(Kesco.Lib.Web.DocTypes.DocType._SchetPredoplata))
				{
					V2.Docs.SCH.Predoplata sch = new V2.Docs.SCH.Predoplata(akt._Dogovor);
					if (!sch.DataUnavailable && sch._Dogovor.Length > 0)
					{
						ht.Add("X0", new OnCheckNotification("В качестве договора указан счет, который сам был выставлен по договору!", true));
						return;
					}
				}

				if (akt.Dogovor._Type.Length > 0 && akt.Dogovor.Type.ChildOf(Kesco.Lib.Web.DocTypes.DocType._Dogovor))
				{
					Prilozhenie prl = null;
					if (akt.Dogovor._VidVzaimoraschetov.Equals("0")) // по договору
					{
						for (int i = 0; i < akt.Dogovor.Prilozheniya.Length; i++)
						{
							if (akt.Dogovor.Prilozheniya[i].Unavailable)
							{
								ht.Add("X0", new OnCheckNotification("Нет прямого доступа к договору, невозможно проверить приложения.", true));
								return;
							}

							if (akt.Dogovor.Prilozheniya[i].DataUnavailable)
							{
								ht.Add("X0", new OnCheckNotification("Невозможно проверить приложение #" + akt.Dogovor.Prilozheniya[i]._ID + ", отсутствует эл.форма.", true));
								return;
							}

							if (akt.Dogovor.Prilozheniya[i].GetValidAtStatus(akt._Date.Length > 0 ? akt.Date : DateTime.Today).Equals(ValidAtStatuses.Valid))
							{
								if (prl == null)
									prl = akt.Dogovor.Prilozheniya[i];
								else
								{
									ht.Add("X0", new OnCheckNotification("На дату " + (akt._Date.Length > 0 ? akt.Date.ToString("dd.MM.yy г.") : DateTime.Today.ToString("dd.MM.yy г.")) + " действует более одного приложения к договору.", true));
									return;
								}
							}
						}
					}
					else if (akt.Dogovor._VidVzaimoraschetov.Equals("1")) //по приложению
					{
						if (akt._Prilozhenie.Length > 0)
						{
							if (akt.Prilozhenie.Unavailable)
							{
								ht.Add("X0", new OnCheckNotification("Документ #" + akt._Prilozhenie + " не доступен.", true));
								return;
							}
							if (akt.Prilozhenie.DataUnavailable)
							{
								ht.Add("X0", new OnCheckNotification("Документ #" + akt._Prilozhenie + " не имеет эл. формы.", true));
								return;
							}
						}
						else
						{
							ht.Add("X0", new OnCheckNotification("Необходимо указать приложение, т.к. в договоре указано: детализация взаиморасчетов - «по приложению»", true));
							return;
						}
					}
				}
			}

			#endregion
		}


		/// <summary>
		/// проверка текущей редактируемой позиции
		/// </summary>
		private void CheckPositionBeforeSave(Hashtable ht)
		{
			//StringCollection col=Kesco.Lib.Web.ConvertExtention.Convert.Str2Collection(akt._Usls);
			//for(int i=0;i<col.Count;i++)
			if (CurrentRow.Length > 0 && pos != null)
			{
				//sl=new V2.Docs.USL.FactUsl(col[i]);
				V2.Docs.USL.FactUsl sl = pos;
				//if (sl==null) continue;

				if (sl._Agent1.Equals("1") && sl._Nabors.Length == 0)
				{
					ht.Add("X1", new OnCheckNotification("Не возможно перевыставить услугу '" + sl._ResourceRus + "' без наборов.", true));
					return;
				}
				if (sl._Kolichestvo.Length == 0 || sl.Kolichestvo <= 0.0)
				{
					ht.Add("X1", new OnCheckNotification("Количество должно быть больше 0!", true));
					return;
				}
				if (sl._SummaNDS.Length == 0)
				{
					ht.Add("X1", new OnCheckNotification("Сумма НДС не указана!", true));
					return;
				}
				if (sl._SummaOutNDS.Length == 0)
				{
					ht.Add("X1", new OnCheckNotification("Сумма без НДС не указана!", true));
					return;
				}
				if (sl._CostOutNDS.Length == 0)
				{
					ht.Add("X1", new OnCheckNotification("Цена без НДС не указана!", true));
					return;
				}
				if (sl._Vsego.Length == 0)
				{
					ht.Add("X1", new OnCheckNotification("Всего не указана!", true));
					return;
				}
				if (pos != null && (pos.ID != sl.ID && pos._Delivery.Length > 0 && pos._Delivery == sl._Delivery && pos._Resource == sl._Resource))
				{
					ht.Add("X1", new OnCheckNotification("Данная отправка и услуга уже существуют в данном акте!", true));
					return;
				}
				if (sl._Resource.Length == 0)
				{
					ht.Add("X1", new OnCheckNotification("Не заполнено поле услуга!", true));
					return;
				}
				if (sl._ResourceRus.Length == 0)
				{
					ht.Add("X1", new OnCheckNotification("Не заполнено поле услуга рус!", true));
					return;
				}
			}
		}


		/// <summary>
		/// проверка табличной части по ГО/ГП и транспортным узлам
		/// </summary>
		private void CheckGOGPBeforeSave(Hashtable ht)
		{
			if (ht.Count == 0 && uslsAction == "" && !akt.New && akt._Usls.Length > 0)
			{
				StringCollection validUsls = akt.GetLinkedUslsIds(akt._GOPerson, akt._GPPerson, akt._GOPersonWesel, akt._GPPersonWesel);
				StringCollection currentUsls = Kesco.Lib.Web.ConvertExtention.Convert.Str2Collection(akt._Usls);
				StringCollection usls = new StringCollection();
				bool valid = true;

				foreach (string usl in currentUsls)
					if ((usl.Length > 0 && usl.StartsWith("-")) || (usl == CurrentRow))
					{
						V2.Docs.USL.FactUsl u;
						if (usl == CurrentRow)
							u = pos;
						else
							u = new V2.Docs.USL.FactUsl(usl);

						// текущая редактируемая позиция
						if (u != null && !u.Unavailable && u._Delivery.Length > 0 && u.IsPropModified("ship"))
							if (!akt.CheckDeliveryPartByPersons(u._Delivery, akt._GOPerson, akt._GPPerson, akt._GOPersonWesel, akt._GPPersonWesel))
								u.RestoreProp("ship");

						usls.Add(usl);
					}
					else if (validUsls.Contains(usl))
						usls.Add(usl);
					else
						valid = false;

				if (!valid)
				{
					ht.Add("X0", new OnCheckNotification(resx.GetString("_Msg_УслугиГОГП"), true, true));
					DialogUpdateUsls(null, Kesco.Lib.Web.ConvertExtention.Convert.Collection2Str(usls));
				}
			}
		}


		protected override void CheckBeforeSave(Hashtable ht)
		{
			base.CheckBeforeSave(ht);
			CheckRequiredData(ht);
			CheckPositionBeforeSave(ht);

			CheckGOGPBeforeSave(ht);
		}

		protected override void RefreshView()
		{
			base.RefreshView();
			Ispolnitel.RefreshRequired = true;
			Zakazchik.RefreshRequired = true;

			Dogovor.RefreshRequired = true;
			Prilozhenie.RefreshRequired = true;

			GOPerson_InfoSet();
			GOPerson.RefreshRequired = true;
			ShowDetails_Required("3");

			GPPerson_InfoSet();
			GPPerson.RefreshRequired = true;
			ShowDetails_Required("4");
			V3CS_RefreshButtonValidateDogovor();
			V3CS_RefreshUsls();

			V3CS_RefreshSchetPredPrerender();
		}


		protected override void RemoveBaseDoc(string _document, string _field)
		{
			base.RemoveBaseDoc(_document, _field);
			if (_field.Equals(akt.SchetPredField._ID))
			{
				RemovePlatezhkiBySchet(_document);
				V3CS_RefreshSchetPredData();
				V3CS_RefreshSchetPredPrerender();
			}
		}


		protected override void RefreshViewBaseDocs()
		{
			base.RefreshViewBaseDocs();
			V3CS_RefreshSchetPredData();
			V3CS_RefreshSchetPredPrerender();

			V3CS_RefreshPlatezhkiData();

			V3CS_RefreshDistributionData();
		}

		protected override void OnAfterSave()
		{
			if (akt._ID.Length > 0 && akt.ID != 0 && AccessId != 0)
			{
				SqlCommand cm = null;
				SqlConnection cn = null;

				try
				{
					cn = new SqlConnection(Kesco.Lib.Web.Config.Settings.DS_Biznes);
					cm = new SqlCommand(@"UPDATE Счета_Tbl SET КодДокумента=@idDoc WHERE КодСчета=@idSch");
					cm.Parameters.Add("@idDoc", akt.ID);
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

			if (HotelId != 0)
				UpdateImportOpera();
		}

		private void UpdateImportOpera()
		{
			SqlCommand cm = new SqlCommand(@"
UPDATE vwИмпортOpera
SET КодОказаннойУслуги = X.КодОказаннойУслуги
FROM vwИмпортOpera
	INNER JOIN (SELECT * FROM vwОказанныеУслуги (nolock) WHERE КодДокумента = @КодДокумента) X ON vwИмпортOpera.КодРесурса = X.КодРесурса AND (РесурсРус LIKE '%' + vwИмпортOpera.Гость + '%' OR vwИмпортOpera.ГостьRu <>'' AND РесурсРус LIKE '%' + vwИмпортOpera.ГостьRu + '%')
WHERE 	vwИмпортOpera.КодЛицаГостиницы = @КодЛицаГостиницы AND
	vwИмпортOpera.КодЗаказчика = @КодЗаказчика AND
	vwИмпортOpera.ДатаВыезда = @ДатаВыезда 
", new SqlConnection(Kesco.Lib.Web.Config.Settings.DS_document));

			cm.Parameters.Add("@КодДокумента", akt._ID);
			cm.Parameters.Add("@КодЛицаГостиницы", akt._Ispolnitel);
			cm.Parameters.Add("@КодЗаказчика", akt._Zakazchik);
			cm.Parameters.Add("@ДатаВыезда", akt._Date);

			try
			{
				cm.Connection.Open();
				cm.ExecuteNonQuery();
			}
			catch (Exception ex)
			{
				throw new Kesco.Lib.Log.DetailedException("Ошибка обновления данных в таблице ИмпортOpera.", ex, cm);
			}
			finally
			{
				if (!cm.Connection.State.Equals(ConnectionState.Closed))
					cm.Connection.Close();
			}


		}


		/// <summary>
		/// Очистка сессии от флагов, используемых в диалогах страницы
		/// </summary>
		private void ClearSession()
		{
			if (Session["NewAktUSL"] != null)
				Session.Remove("NewAktUSL");
			if (Session["NewAktUSL2"] != null)
				Session.Remove("NewAktUSL2");
			if (Session["TempGUID"] != null)
				Session.Remove("TempGUID");
		}


		protected override void DocPage_V3EV_Closing(object sender, EventArgs e)
		{
			ClearSession();
			if (Request.QueryString["shipguid"] != null)
				V2.Docs.Doc.ClearDeliveryTemporary(Request.QueryString["shipguid"]);

			base.DocPage_V3EV_Closing(sender, e);
		}

		#endregion

		#region Access
		void SetAktDataBy_Access(int accessId)
		{
			SqlDataAdapter da = null;
			DataTable dt = new DataTable();
			DataTable dtPos = new DataTable();

			try
			{
				da = new SqlDataAdapter("SELECT * FROM Счета_tbl WHERE КодСчета=@id", Kesco.Lib.Web.Config.Settings.DS_Biznes);
				da.SelectCommand.Parameters.Add("@id", accessId);
				da.Fill(dt);

				if (dt.Rows.Count != 1)
					return;

				DataRow dr = dt.Rows[0];

				akt._Number = dr["НомерСчета"].ToString();
				akt._Date = Kesco.Lib.Web.ConvertExtention.Convert.DateTime2Str((DateTime)dr["ДатаСчета"]);
				akt._DateProvodki = Kesco.Lib.Web.ConvertExtention.Convert.DateTime2Str((DateTime)dr["ДатаПроводки"]);
				akt._Currency = dr["КодВалюты"].ToString();
				akt._Ispolnitel = dr["КодПродавца"].ToString();
				akt._Zakazchik = dr["КодПокупателя"].ToString();
				akt._Dogovor = dr["КодПриложения"].ToString();
				akt._Primechanie = dr["Описание"].ToString();

				da = new SqlDataAdapter("SELECT * FROM ПозицииСчетов WHERE ISNULL(Цена,0)>0 AND КодСчета=@id ORDER BY ПорядокВСчете", Kesco.Lib.Web.Config.Settings.DS_Biznes);
				da.SelectCommand.Parameters.Add("@id", accessId);
				da.Fill(dtPos);

				if (dtPos.Rows.Count == 0)
					return;
				StringCollection col = new StringCollection();

				bool fl = false;
				int scale = akt.CurrencyScale;

				V2.Docs.USL.FactUsl sl = null;
				for (int i = 0; i < dtPos.Rows.Count; i++)
				{
					dr = dtPos.Rows[i];
					sl = new V2.Docs.USL.FactUsl(Kesco.Lib.Web.Entities.Entity.GetNewID());
					sl.LongLiver = true;
					sl._Document = akt._ID;
					sl._Agent1 = "0";
					sl._Agent2 = "0";
					sl._Resource = dr["КодРесурса"].ToString();
					sl._ResourceRus = dr["РесурсТекст"].ToString();
					sl._ResourceLat = "";
					sl._Kolichestvo = dr["Количество"].Equals(DBNull.Value) ? "1" : Kesco.Lib.Web.ConvertExtention.Convert.Double2Str(Kesco.Lib.Web.ConvertExtention.Convert.Round(Kesco.Lib.Web.ConvertExtention.Convert.Str2Double(dr["Количество"].ToString()), 3), 3);
					sl._Unit = SetAktDataBy_AccessUnit(dr["КодПозиции"].ToString());
					sl._CostOutNDS = dr["Цена"].Equals(DBNull.Value) ? "" : Kesco.Lib.Web.ConvertExtention.Convert.Decimal2Str(Kesco.Lib.Web.ConvertExtention.Convert.Round(Kesco.Lib.Web.ConvertExtention.Convert.Str2Decimal(dr["Цена"].ToString()), scale), scale);
					sl._StavkaNDS = SetAktDataBy_AccessStavkaNDS(dr["КодПозиции"].ToString());
					sl._SummaNDS = dr["НДС"].Equals(DBNull.Value) ? "" : Kesco.Lib.Web.ConvertExtention.Convert.Decimal2Str(Kesco.Lib.Web.ConvertExtention.Convert.Round(Kesco.Lib.Web.ConvertExtention.Convert.Str2Decimal(dr["НДС"].ToString()), scale), scale);
					sl._SummaOutNDS = dr["Сумма"].Equals(DBNull.Value) ? "" : Kesco.Lib.Web.ConvertExtention.Convert.Decimal2Str(Kesco.Lib.Web.ConvertExtention.Convert.Round(Kesco.Lib.Web.ConvertExtention.Convert.Str2Decimal(dr["Сумма"].ToString()), scale), scale);
					sl._Vsego = dr["Всего"].Equals(DBNull.Value) ? "" : Kesco.Lib.Web.ConvertExtention.Convert.Decimal2Str(Kesco.Lib.Web.ConvertExtention.Convert.Round(Kesco.Lib.Web.ConvertExtention.Convert.Str2Decimal(dr["Всего"].ToString()), scale), scale);

					col.Add(sl._ID);

					if (!fl && dr["КодСтанцииГО"].ToString().Length > 0 && dr["КодСтанцииГП"].ToString().Length > 0)
					{
						SetAktDataBy_AccessGOGP(dr["КодСтанцииГО"].ToString(), dr["КодСтанцииГП"].ToString());

						akt._GOPersonData = dr["СтанцияГОТекст"].ToString();
						ShowDetails_Required("3");
						akt._GPPersonData = dr["СтанцияГПТекст"].ToString();
						ShowDetails_Required("4");

						fl = true;
					}
				}

				akt._Usls = Kesco.Lib.Web.ConvertExtention.Convert.Collection2Str(col);

				V3CS_RefreshUsls();
			}
			catch (Exception ex)
			{
				throw new Kesco.Lib.Log.DetailedException(ex.Message, ex, da.SelectCommand);
			}
		}

		string SetAktDataBy_AccessUnit(string _pos)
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

		string SetAktDataBy_AccessStavkaNDS(string _pos)
		{
			DataTable dt = new DataTable();
			SqlDataAdapter da = new SqlDataAdapter(@"
SELECT КодСтавкиНДС FROM TITAN.Справочники.dbo.СтавкиНДС SNDS
WHERE CONVERT(money,Величина)=(SELECT CONVERT(money,СтавкаНДС) FROM ПозицииСчетов WHERE КодПозиции=@id)  AND КодСтавкиНДС<>1", Kesco.Lib.Web.Config.Settings.DS_Biznes);
			da.SelectCommand.Parameters.Add("@id", _pos);
			da.Fill(dt);
			if (dt.Rows.Count != 1)
				return "3";

			return dt.Rows[0][0].ToString();
		}

		void SetAktDataBy_AccessGOGP(string _go, string _gp)
		{
			DataTable dt = new DataTable();
			string _sql = "SELECT * FROM СтанцииЖДПредприятия WHERE КодСтанцииЖДПредприятия=@id";
			SqlDataAdapter da = new SqlDataAdapter(_sql, Kesco.Lib.Web.Config.Settings.DS_Biznes);
			da.SelectCommand.Parameters.Add("@id", _go);
			da.Fill(dt);
			if (dt.Rows.Count == 1)
			{
				akt._GOPerson = dt.Rows[0]["КодОрганизации"].ToString();
				if (!dt.Rows[0]["КодМПС"].ToString().Equals("0"))
					akt._GOPersonWesel = dt.Rows[0]["КодМПС"].ToString();
			}
			da.SelectCommand.Parameters.Clear();
			dt.Clear();
			da.SelectCommand.Parameters.Add("@id", _gp);
			da.Fill(dt);
			if (dt.Rows.Count == 1)
			{
				akt._GPPerson = dt.Rows[0]["КодОрганизации"].ToString();
				if (!dt.Rows[0]["КодМПС"].ToString().Equals("0"))
					akt._GPPersonWesel = dt.Rows[0]["КодМПС"].ToString();
			}
		}

		void AktClear()
		{
			akt._Number =
			akt._Date =
			akt._DateProvodki =
			akt._Currency =
			akt._Ispolnitel =
			akt._Zakazchik =
			akt._Dogovor =
			akt._Prilozhenie =
			akt._GOPerson =
			akt._GOPersonData =
			akt._GOPersonNote =
			akt._GOPersonWesel =
			akt._GPPerson =
			akt._GPPersonData =
			akt._GPPersonNote =
			akt._GPPersonWesel =
			akt._Description =
			akt._Primechanie =
			akt._Usls = "";

			V3CS_RefreshNumber();
			V3CS_RefreshUsls();


			ShowDetails("3", true);
			ShowDetails("4", true);
		}

		void AccessValidate(string accessId)
		{
			if (akt.ExistsNaborsOut())
			{
				V3CS_Alert("В акте уже есть перевыставленные услуги. Приведение не возможно!");
				return;
			}
			AktClear();
			SetAktDataBy_Access(int.Parse(accessId));

			V3CS_RefreshNumber();
		}
		void DeleteNabors()
		{
			if (akt._Usls.Length > 0)
			{
				StringCollection col = Kesco.Lib.Web.ConvertExtention.Convert.Str2Collection(akt._Usls);
				StringCollection colDel = new StringCollection();
				V2.Docs.USL.FactUsl usl = null;

				for (int i = 0; i < col.Count; i++)
				{
					usl = new V2.Docs.USL.FactUsl(col[i]);
					if (usl._Nabors.Length > 0)
						colDel.Add(usl._ID);
				}

				for (int i = 0; i < colDel.Count; i++)
				{
					DeleteItemsCollection(col, colDel[i]);
					akt._Usls = Kesco.Lib.Web.ConvertExtention.Convert.Collection2Str(col);
				}
			}

			V3CS_RefreshUsls();
			V3CS_RefreshFlags();
			//V3CS_RefreshButtonDeleteNaborsIspolnitel();
			V3CS_RefreshButtonValidateAccess();
		}

		void DeleteItemsCollection(StringCollection col, string _idUsl)
		{
			for (int i = col.Count - 1; i >= 0; i--)
				if (col[i].Equals(_idUsl))
					col.RemoveAt(i);
		}
		#endregion

		#region DocCopy

		void SetAktDataBy_Akt_DB()
		{
			if (ParentId == 0)
				return;

			V2.Docs.AKTS.AktUsl aktCopy = new V2.Docs.AKTS.AktUsl(ParentId.ToString());


			DateTime dat = Kesco.Lib.Web.ConvertExtention.Convert.Str2DateTime(aktCopy._Date);
			dat = dat.AddMonths(2);
			dat = new DateTime(dat.Year, dat.Month, 1).AddDays(-1);

			akt._Date = Kesco.Lib.Web.ConvertExtention.Convert.DateTime2Str(DateTime.Today);
			akt._DateProvodki = akt._Date;
			doc._Number = "Копия из " + aktCopy._Number;

			akt._Currency = aktCopy._Currency;
			akt._Ispolnitel = aktCopy._Ispolnitel;
			akt._IspolnitelSuper = aktCopy._IspolnitelSuper;
			akt._IspolnitelSuperPost = aktCopy._IspolnitelSuperPost;
			akt._BuhgalterText = aktCopy._BuhgalterText;
			akt._BuhgalterTextAccount = aktCopy._BuhgalterTextAccount;

			akt._Zakazchik = aktCopy._Zakazchik;
			akt._ZakazchikSuper = aktCopy._ZakazchikSuper;
			akt._ZakazchikSuperPost = aktCopy._ZakazchikSuperPost;
			akt._Dogovor = aktCopy._Dogovor;
			akt._Prilozhenie = aktCopy._Prilozhenie;

			akt._GOPerson = aktCopy._GOPerson;
			akt._GOPersonData = aktCopy._GOPersonData;
			akt._GOPersonNote = aktCopy._GOPersonNote;
			akt._GOPersonWesel = aktCopy._GOPersonWesel;

			akt._GPPerson = aktCopy._GPPerson;
			akt._GPPersonData = aktCopy._GPPersonData;
			akt._GPPersonNote = aktCopy._GPPersonNote;
			akt._GPPersonWesel = aktCopy._GPPersonWesel;

			akt._Description = aktCopy._Description;
			akt._Primechanie = aktCopy._Primechanie;

			akt.SaveByCopy(this, ParentId.ToString());
		}


		void SetAktDataBy_Akt(V2.Docs.Doc sourceDoc)
		{
			SetAktDataBy_Akt(sourceDoc, false);
		}


		void SetAktDataBy_Akt(V2.Docs.Doc sourceDoc, bool copyDeliveryPositions)
		{
			V2.Docs.AKTS.AktUsl sourceAkt = new V2.Docs.AKTS.AktUsl(sourceDoc._ID);

			// Создаваемые акты по-умолчанию идут последней датой следующего месяца (пожелание менеджеров, выставляющих акты в конце месяца)
			DateTime dat = Kesco.Lib.Web.ConvertExtention.Convert.Str2DateTime(sourceAkt._Date).AddMonths(2);
			dat = new DateTime(dat.Year, dat.Month, 1).AddDays(-1);

			akt._Date = Kesco.Lib.Web.ConvertExtention.Convert.DateTime2Str(dat);
			akt._DateProvodki = akt._Date;

			akt._Currency = sourceAkt._Currency;
			akt._Ispolnitel = sourceAkt._Ispolnitel;
			akt._IspolnitelBS = sourceAkt._IspolnitelBS;
			akt._IspolnitelSuper = sourceAkt._IspolnitelSuper;
			akt._IspolnitelSuperPost = sourceAkt._IspolnitelSuperPost;
			akt._BuhgalterText = sourceAkt._BuhgalterText;
			akt._BuhgalterTextAccount = sourceAkt._BuhgalterTextAccount;

			akt._Zakazchik = sourceAkt._Zakazchik;
			akt._ZakazchikSuper = sourceAkt._ZakazchikSuper;
			akt._ZakazchikSuperPost = sourceAkt._ZakazchikSuperPost;
			akt._Dogovor = sourceAkt._Dogovor;
			akt._Prilozhenie = sourceAkt._Prilozhenie;

			akt._GOPerson = sourceAkt._GOPerson;
			akt._GOPersonData = sourceAkt._GOPersonData;
			akt._GOPersonNote = sourceAkt._GOPersonNote;
			akt._GOPersonWesel = sourceAkt._GOPersonWesel;

			akt._GPPerson = sourceAkt._GPPerson;
			akt._GPPersonData = sourceAkt._GPPersonData;
			akt._GPPersonNote = sourceAkt._GPPersonNote;
			akt._GPPersonWesel = sourceAkt._GPPersonWesel;

			akt._Description = sourceAkt._Description;
			akt._Primechanie = sourceAkt._Primechanie;

			StringCollection sourceCol = Kesco.Lib.Web.ConvertExtention.Convert.Str2Collection(sourceAkt._Usls);
			StringCollection col = new StringCollection();

			// Копирование услуг акта
			for (int i = 0; i < sourceCol.Count; i++)
			{
				V2.Docs.USL.FactUsl sourceUsl = new V2.Docs.USL.FactUsl(sourceCol[i]);

				// Если услуга недоступна или привязана к отправке, то ее не копируем
				if (sourceUsl == null || sourceUsl.Unavailable || (sourceUsl._DeliveryID.Length > 0 && !copyDeliveryPositions))
					continue;

				V2.Docs.USL.FactUsl usl = new V2.Docs.USL.FactUsl(Kesco.Lib.Web.Entities.Entity.GetNewID());
				usl.LongLiver = true;
				usl._Document = akt._ID;
				usl._Agent1 = "0";
				usl._Agent2 = sourceUsl._Agent2;
				usl._Resource = sourceUsl._Resource;
				usl._ResourceRus = sourceUsl._ResourceRus;
				usl._ResourceLat = sourceUsl._ResourceLat;
				usl._Kolichestvo = sourceUsl._Kolichestvo;
				usl._Unit = sourceUsl._Unit;
				usl._MCoef = sourceUsl._MCoef;

				usl._CostOutNDS = sourceUsl._CostOutNDS;
				usl._StavkaNDS = sourceUsl._StavkaNDS;
				usl._SummaNDS = sourceUsl._SummaNDS;
				usl._SummaOutNDS = sourceUsl._SummaOutNDS;
				usl._Vsego = sourceUsl._Vsego;

				if (copyDeliveryPositions)
				{
					usl._DeliveryID = sourceUsl._DeliveryID;
					usl._Delivery = sourceUsl._Delivery;
					usl._DeliveryVagon = sourceUsl._DeliveryVagon;
					usl._NumVagon = sourceUsl._NumVagon;
				}

				if (akt._CorrectingDoc.Length == 0)
					usl.Save();

				col.Add(usl._ID);
			}

			akt._Usls = Kesco.Lib.Web.ConvertExtention.Convert.Collection2Str(col);

			ShowDetails_Required("3");
			ShowDetails_Required("4");
		}

		#endregion

		#region Fill Akt By Hotel Info
		void SetAktDataBy_HotelInfo()
		{
			akt._Date = HotelDateOut;
			akt._DateProvodki = akt._Date;
			akt._Ispolnitel = HotelId.ToString();
			akt._Zakazchik = HotelCustomerId.ToString();
			akt._Currency = "183";

			//получить последний рассчетный счет исполнителя
			Ispolnitel_InfoSet();
			if (akt._IspolnitelBS.Length == 0)
			{
				akt._IspolnitelBS = GetLastRSValueFromAkts(akt._Type, akt._Date, akt._Ispolnitel, akt._Currency);
				if (akt._IspolnitelBS.Length > 0)
					IspolnitelBS_InfoSet();
			}

			Zakazchik_InfoSet();

			//получить последний договор между исполнителем и заказчиком
			if (akt._Dogovor.Length == 0)
			{
				akt._Dogovor = GetLastDogovorValueFromAkts(akt._Type, akt._Date, akt._Ispolnitel, akt._Zakazchik);
				if (akt._Dogovor.Length > 0)
					Dogovor_InfoSet();
			}

			//получить последних подписантов
			SetDocSigners(1);
			SetDocSigners(2);

			//заполнить позиции

			SqlDataAdapter da = new SqlDataAdapter(@"
SELECT 	ИО.КодРесурса, Ресурсы.РесурсРус + ' ' + CASE WHEN ГостьRu = '' THEN Гость ELSE ГостьRu END + ' ' + CONVERT(varchar, ДатаЗаезда, 104) + ' - ' + CONVERT(varchar, ДатаВыезда, 104) РесурсРус, 
	ISNULL(NULLIF(Ресурсы.РесурсЛат,'') + ' ' + Гость + ' ' + CONVERT(varchar, ДатаЗаезда, 104) + ' - ' + CONVERT(varchar, ДатаВыезда, 104),'') РесурсЛат,  SUM(Количество) Количество, SUM(Всего) Всего,
	Ресурсы.КодЕдиницыИзмерения 
FROM vwИмпортOpera ИО
	INNER JOIN Справочники.dbo.Ресурсы Ресурсы ON ИО.КодРесурса = Ресурсы.КодРесурса
WHERE КодЛицаГостиницы = @КодЛицаГостиницы AND КодЗаказчика = @КодЗаказчика AND ДатаВыезда = @Дата AND КодОказаннойУслуги IS NULL
GROUP BY ИО.КодРесурса, Ресурсы.РесурсРус, Ресурсы.РесурсЛат, ДатаЗаезда, ДатаВыезда, ИО.ГостьRu, ИО.Гость, Ресурсы.КодЕдиницыИзмерения 
ORDER BY ДатаЗаезда", Kesco.Lib.Web.Config.Settings.DS_document);
			da.SelectCommand.Parameters.Add("@КодЛицаГостиницы", akt._Ispolnitel);
			da.SelectCommand.Parameters.Add("@КодЗаказчика", akt._Zakazchik);
			da.SelectCommand.Parameters.Add("@Дата", akt._Date);
			DataTable dt = new DataTable();
			try
			{
				da.Fill(dt);
				if (dt.Rows.Count == 0)
					return;
			}
			catch (Exception ex)
			{
				throw new Kesco.Lib.Log.DetailedException("Ошибка при получении данных выгрузки из Opera.", ex, da.SelectCommand);
			}

			V2.Docs.USL.FactUsl usl = null;
			StringCollection col = new StringCollection();

			for (int i = 0; i < dt.Rows.Count; i++)
			{
				usl = new V2.Docs.USL.FactUsl(Kesco.Lib.Web.Entities.Entity.GetNewID());
				usl.LongLiver = true;

				usl._Document = akt._ID;
				usl._Agent1 = "0";
				usl._Agent2 = "0";
				usl._Delivery = "";
				usl._Resource = dt.Rows[i]["КодРесурса"].ToString();
				usl._ResourceRus = dt.Rows[i]["РесурсРус"].ToString();
				usl._ResourceLat = dt.Rows[i]["РесурсЛат"].ToString();

				usl._Unit = dt.Rows[i]["КодЕдиницыИзмерения"].ToString();

				decimal kol = (decimal)dt.Rows[i]["Количество"];
				decimal vsego = (decimal)dt.Rows[i]["Всего"];
				int scale = akt.CurrencyScale;
				int scalePos = 0;
				if (usl._Resource.Length > 0 && usl._Unit.Length > 0 && !usl.Resource.Unavailable)
					scalePos = usl.Resource.GetScale4Unit(usl._Unit, 0);

				usl._Kolichestvo = Kesco.Lib.Web.ConvertExtention.Convert.Decimal2Str(kol == 0M ? 1 : kol, scalePos);

				usl._StavkaNDS = Kesco.Lib.Web.Config.Settings.NDS_ID_DEFAULT;
				V2.StavkaNds nds = new StavkaNds(usl._StavkaNDS);

				usl._SummaOutNDS = Kesco.Lib.Web.ConvertExtention.Convert.Decimal2Str(Kesco.Lib.Web.ConvertExtention.Convert.Round(vsego * (1 - nds.Value), scale), scale);
				usl._CostOutNDS = Kesco.Lib.Web.ConvertExtention.Convert.Decimal2Str(Kesco.Lib.Web.ConvertExtention.Convert.Round(Kesco.Lib.Web.ConvertExtention.Convert.Str2Decimal(usl._SummaOutNDS) / (kol == 0M ? 1 : kol), scale), scale);
				usl._SummaNDS = Kesco.Lib.Web.ConvertExtention.Convert.Decimal2Str(vsego - Kesco.Lib.Web.ConvertExtention.Convert.Str2Decimal(usl._SummaOutNDS), scale);
				usl._Vsego = Kesco.Lib.Web.ConvertExtention.Convert.Decimal2Str(vsego, scale);

				usl._Order = (i + 1).ToString();
				usl._MCoef = "1";
				col.Add(usl._ID);
			}

			akt._Usls = Kesco.Lib.Web.ConvertExtention.Convert.Collection2Str(col);
			this.SelectedView = 0;
			V3CS_RefreshUsls();

		}

		private string GetLastDogovorValueFromAkts(string type, string date, string ispolnitel, string zakazchik)
		{
			string ret = "";
			SqlDataAdapter da = new SqlDataAdapter(@"
SELECT TOP 1 КодДокументаОснования 
FROM vwДокументыДокументыДанные ДД (nolock)
		INNER JOIN vwСвязиДокументов СВ (nolock) ON ДД._КодДокумента = СВ.КодДокументаВытекающего AND КодПоляДокумента = 584
WHERE КодТипаДокумента = @КодТипаДокумента AND ДатаДокумента <= @Дата AND КодЛица1 = @КодЛица1 AND КодЛица2= @КодЛица2
ORDER BY ДатаДокумента DESC ", Kesco.Lib.Web.Config.Settings.DS_document);
			da.SelectCommand.Parameters.Add("@КодТипаДокумента", type);
			da.SelectCommand.Parameters.Add("@Дата", date);
			da.SelectCommand.Parameters.Add("@КодЛица1", ispolnitel);
			da.SelectCommand.Parameters.Add("@КодЛица2", zakazchik);
			DataTable dt = new DataTable("Akts");
			try
			{
				da.Fill(dt);
				if (dt.Rows.Count == 1)
					ret = dt.Rows[0][0].ToString();
			}
			catch (Exception ex)
			{
				throw new Kesco.Lib.Log.DetailedException("Ошибка при получении последнего договора в актах", ex, da.SelectCommand);
			}

			return ret;
		}

		private string GetLastRSValueFromAkts(string type, string date, string ispolnitel, string currency)
		{
			string ret = "";
			SqlDataAdapter da = new SqlDataAdapter(@"
SELECT TOP 1 КодСклада1 
FROM vwДокументыДокументыДанные ДД (nolock)
WHERE КодТипаДокумента = @КодТипаДокумента AND ДатаДокумента <= @Дата AND КодЛица1 = @КодЛица AND КодРесурса1=@КодРесурса
ORDER BY ДатаДокумента DESC ", Kesco.Lib.Web.Config.Settings.DS_document);
			da.SelectCommand.Parameters.Add("@КодТипаДокумента", type);
			da.SelectCommand.Parameters.Add("@Дата", date);
			da.SelectCommand.Parameters.Add("@КодЛица", ispolnitel);
			da.SelectCommand.Parameters.Add("@КодРесурса", currency);
			DataTable dt = new DataTable("Akts");

			try
			{
				da.Fill(dt);
				if (dt.Rows.Count == 1)
					ret = dt.Rows[0][0].ToString();
			}
			catch (Exception ex)
			{
				throw new Kesco.Lib.Log.DetailedException("Ошибка при получении последнего расчетного счета в актах", ex, da.SelectCommand);
			}
			return ret;
		}

		#endregion

		#region TextEditor

		void CheckEditorLng()
		{

			if (akt.New)
			{
				JS.Write("alert('Для того чтобы открыть редактор текста необходимо сначала сохранить документ!');");
				return;
			}

			bool fl = false;


			if (akt._Ispolnitel.Length > 0 && !akt.Ispolnitel.Unavailable && akt._HTMLText.Length == 0)
				fl = true;


			if (fl)
			{
				if (akt.Ispolnitel._Area.Length > 0 && akt.Ispolnitel.NotRusResident)
					JS.Write(@"if(confirm('Исполнитель не является резидентом России.\nАвтоматическая генерация текста акта реализована только на русском языке!\nОткрыть текствый редактор?'))");
			}
			JS.Write("doSrvCmd('TextEditor');");


		}

		void TextEditor(string dialogResult)
		{
			if (dialogResult == null)
			{
				ChannelWrite();

				JS.Write("doSrvCmd('TextEditor',Kesco.windowShowModalDialog('editor.aspx?id={0}&type={1}',null,{2}));",
					akt._ID,
					akt._Type,
					AddJSArg(new DialogWindowFeatures(775, 600, true, true).ToString()));
				return;
			}

			if (dialogResult.Equals("1"))
			{
				ChannelRead();
			}

			V3CS_RefreshInfoText();

			ChannelClose(); //очищаем, чтоб не гонять туда-сюда
		}

		void TextPreview()
		{

			JS.Write("Kesco.windowOpen('dhch.ashx?id=" + akt._ID + "','_blank','status=no,toolbar=no,menubar=no,location=no,resizable=yes,scrollbars=yes');");

		}


		#endregion

		#region UE

		void CheckFieldDogovorUE(out bool UE)
		{
			UE = false;

			if (akt._Dogovor.Length > 0 && !akt.Dogovor.Unavailable && !akt.Dogovor.DataUnavailable)
			{
				V2.Docs.Doc dc = new V2.Docs.Doc(akt._Dogovor);
				if (dc.Type.ChildOf(Kesco.Lib.Web.DocTypes.DocType._Dogovor))
				{

					if (akt._Prilozhenie.Length > 0 && !akt.Prilozhenie.Unavailable && !akt.Prilozhenie.DataUnavailable)
						UE = akt.Prilozhenie.UE;
					else
						UE = akt.Dogovor.UE;

					Currency.ReadOnly = UE;
				}
				else
					Currency.ReadOnly = UE;
			}
			else
				Currency.ReadOnly = UE;

			if (!DocEditable || akt._CorrectingDoc.Length > 0 || akt.IsCorrected)
				Currency.ReadOnly = true;
		}

		void SetKursAndScale(Hashtable ht)
		{
			akt._Kurs = "";
			akt._FormulaDescr = "";
			decimal kurs;

			if (akt._Dogovor.Length == 0)
				return;
			if (akt.Dogovor.Unavailable || akt.Dogovor.DataUnavailable)
				return;
			V2.Docs.Doc dc = new V2.Docs.Doc(akt._Dogovor);

			if (!dc.Type.ChildOf(Kesco.Lib.Web.DocTypes.DocType._Dogovor))
				return;
			else
			{
				if (akt._Prilozhenie.Length > 0 && !akt.Prilozhenie.Unavailable && !akt.Prilozhenie.DataUnavailable)
				{
					if (!akt.Prilozhenie.UE)
						return;
					else
					{
						kurs = akt.Prilozhenie.GetCoefUe2Valuta(akt.Date);
						akt._Currency = akt.Prilozhenie._Valyuta;
						akt._Kurs = (kurs == 1) ? "" : Kesco.Lib.Web.ConvertExtention.Convert.Decimal2Str(kurs, akt.CurrencyScale * 2);
						akt._FormulaDescr = (kurs == 1) ? "" : akt.Prilozhenie.FormulaDescr;
						return;
					}
				}
				else if (!akt.Dogovor.UE)
					return;
			}
			kurs = akt.Dogovor.GetCoefUe2Valuta(akt.Date);
			akt._Currency = akt.Dogovor._Valyuta;
			akt._Kurs = (kurs == 1) ? "" : Kesco.Lib.Web.ConvertExtention.Convert.Decimal2Str(kurs, akt.CurrencyScale * 2);
			akt._FormulaDescr = (kurs == 1) ? "" : akt.Dogovor.FormulaDescr;
		}

		#endregion

		#region ShowDetails

		void ShowDetails(string inx, bool rebuild)
		{
			if (rebuild)
				UserSettings["person" + inx] = UserSettings["person" + inx].Equals("0") ? "1" : "0";

			switch (inx)
			{
				case "3":
					V3CS_RefreshDetailsGOPerson();
					break;
				case "4":
					V3CS_RefreshDetailsGPPerson();
					break;
			}

		}
		void ShowDetails_Required(string inx)
		{
			UserSettings["person" + inx] = "0";
			ShowDetails(inx, true);
		}


		protected string p3Display(bool fl)
		{

			if (!DocEditable && fl)
				return "block";
			return UserSettings["person3"].Equals("1") && fl ? "block" : "none";

		}
		protected string p4Display(bool fl)
		{

			if (!DocEditable && fl)
				return "block";
			return UserSettings["person4"].Equals("1") && fl ? "block" : "none";

		}


		void V3CS_RefreshDetailsGOPerson()
		{
			bool fl = (akt._GOPersonData.Length > 0);
			JS.Write("if (document.getElementById('tr3_1')!=null) document.getElementById('tr3_1').style.display='{0}';", p3Display(fl));
		}

		void V3CS_RefreshDetailsGPPerson()
		{
			bool fl = (akt._GPPersonData.Length > 0);
			JS.Write("if (document.getElementById('tr4_1')!=null) document.getElementById('tr4_1').style.display='{0}';", p4Display(fl));
		}

		#endregion

		#region Handlers

		#region Корректируемый документ

		private void flagCorrecting_V3EV_Changed(V3.KescoControl sender, V3.ChangedEventArgs e)
		{
			if (SequelFakturaExists())
			{
				flagCorrecting.Value = flagCorrecting.Value.Equals("1") ? "0" : "1";
				V3CS_Alert(MSG_НевозможноПриФактуре);
				return;
			}

			if (!flagCorrecting.Checked && akt._CorrectingDoc.Length > 0)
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
			akt._CorrectingDoc = "";
			SetReadOnly();
		}

		private void ShowHideCorrectingDoc(bool show)
		{
			JS.Write("document.getElementById('tdCorrectingDoc').style.display='{0}';", show ? "block" : "none");
			if (show)
			{
				akt._CorrectingFlag = "1";
				//flagCorrecting.Value = "1";
				CorrectingDoc.Validator = new V3.RequiredValidator();
				CorrectingDoc.RefreshRequired = true;
			}
			else
				CorrectingDoc.Validator = null;
		}

		private void CorrectingDoc_PreRender(object sender, EventArgs e)
		{
			ValidateBaseDocDate(CorrectingDoc, akt.CorrectingDoc);
		}

		private void CorrectingDoc_V3EV_BeforeSearch(object sender, EventArgs e)
		{
			CorrectingDoc.DataSource.Person.Clear();
			if (akt._Ispolnitel.Length > 0)
				CorrectingDoc.DataSource.Person.Add(int.Parse(akt._Ispolnitel));
			if (akt._Zakazchik.Length > 0)
				CorrectingDoc.DataSource.Person.Add(int.Parse(akt._Zakazchik));
			CorrectingDoc.DataSource.Person.Fixed = CorrectingDoc.DataSource.Person.Enabled = (CorrectingDoc.DataSource.Person.Count > 0);

			CorrectingDoc.DataSource.LinkedDoc.Clear();
			if (akt._Dogovor.Length > 0)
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
				// Проверка того, что выбранный документ уже откорректирован. В этом случае предлагается заменить документ на вытекающий из него корректирующий счет
				V2.Docs.AKTS.AktUsl correctingAkt = new V2.Docs.AKTS.AktUsl(e.NewValue);
				StringCollection col = Kesco.Lib.Web.ConvertExtention.Convert.Str2Collection(correctingAkt._GetSequelDocs(akt.CorrectingDocField._ID));
				if (col.Count > 1)
				{
					V3CS_Alert(MSG_Больше1Корректирующего);
					CorrectingDoc_InfoClear(e.OldValue);
				}
				else if (col.Count == 1 && col[0] != akt._ID)
				{
					string original = CorrectingDoc.ValueText;
					do
					{
						akt._CorrectingDoc = col[0];
						correctingAkt = new V2.Docs.AKTS.AktUsl(col[0]);
						col = Kesco.Lib.Web.ConvertExtention.Convert.Str2Collection(correctingAkt._GetSequelDocs(akt.CorrectingDocField._ID));
					} while (col.Count >= 1 && col[0] != akt._ID);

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
			akt._CorrectingDoc = oldValue;
			CorrectingDoc.Validator = new RequiredValidator();
		}

		/// <summary>
		/// Действия, выполняемые после изменения значения корректируемого документа
		/// </summary>
		private void CorrectingDoc_InfoSet()
		{
			if (akt._CorrectingDoc.Length > 0)
			{
				string sDate = akt._Date;
				SetAktDataBy_Akt(akt.CorrectingDoc, true);
				akt._Date = akt._DateProvodki = sDate;

				SelectedView = 0;
				RefreshViewPositions();
			}
			else
			{
				CorrectingDoc.Validator = new V3.RequiredValidator();
				CorrectingDoc.RefreshRequired = true;
			}

			SetReadOnly();

			Currency.RefreshRequired =
				Ispolnitel.RefreshRequired = IspolnitelSuper.RefreshRequired = IspolnitelSuperFIO.RefreshRequired = IspolnitelSuperPost.RefreshRequired =
				IspolnitelBS.RefreshRequired = IspolnitelBSData.RefreshRequired =
				BuhgalterID.RefreshRequired = BuhgalterText.RefreshRequired = BuhgalterTextAccountID.RefreshRequired = BuhgalterTextAccount.RefreshRequired =
				ZakazchikSuper.RefreshRequired = ZakazchikSuperFIO.RefreshRequired = ZakazchikSuperPost.RefreshRequired = Zakazchik.RefreshRequired =
				GOPerson.RefreshRequired = GOPersonWesel.RefreshRequired = GOPersonNote.RefreshRequired =
				GPPerson.RefreshRequired = GPPersonWesel.RefreshRequired = GPPersonNote.RefreshRequired =
				Dogovor.RefreshRequired = Prilozhenie.RefreshRequired = BillOfLading.RefreshRequired =
				SchetPred.RefreshRequired = Platezhki.RefreshRequired =
				Distribution.RefreshRequired = true;

			V3CS_RefreshContactButton3();
			V3CS_RefreshContactButton4();
		}


		/// <summary>
		/// Проверка наличия вытекающего из ТТН счета-фактуры
		/// </summary>
		/// <returns>true - из реализации вытекает счет-фактура; false - нету</returns>
		private bool SequelFakturaExists()
		{
			akt.LoadSequelDocs();
			return akt._GetSequelDocs("791").Length > 0;
		}

		#endregion

		protected bool Person_PreRender(V3.Person control, string personId)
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

			if (!p.Checked)
				control.Ntf.Add(NTF_PersonIsNotChecked);

			SetPersonValidAtNtf(control, personId, akt._Date);

			return true;
		}

		private void Person_V3EV_BeforeSearch(object sender, EventArgs e)
		{
			if (sender is V3.Person)
				SetPersonRestrictions((V3.Person)sender, akt._Date);
		}


		#region Исполнитель
		private void Ispolnitel_PreRender(object sender, EventArgs e)
		{
			if (!Person_PreRender(Ispolnitel, akt._Ispolnitel))
				return;

			if (akt._Dogovor.Length > 0 && !akt.Dogovor.Unavailable)
				if (akt.Dogovor.GetPersonIndex(akt._Ispolnitel) <= (akt.Dogovor.DataUnavailable ? -1 : 0))
					Ispolnitel.Ntf.Add(NTF_SmthIsNotMatchDogovor);

			if (akt._Prilozhenie.Length > 0 && !akt.Prilozhenie.Unavailable)
				if (akt.Prilozhenie.GetPersonIndex(akt._Ispolnitel) <= (akt.Prilozhenie.DataUnavailable ? -1 : 0))
					Ispolnitel.Ntf.Add(NTF_SmthIsNotMatchPrilozhenie);
		}

		private void Ispolnitel_V3EV_Changed(KescoControl sender, ChangedEventArgs e)
		{
			if (!e.OldValue.Equals(e.NewValue))
			{
				Ispolnitel_InfoClear();

				if (akt._Persons.Length > 0 && akt._Zakazchik.Length == 0)
				{
					StringCollection personDocs = Kesco.Lib.Web.ConvertExtention.Convert.Str2Collection(akt._Persons);
					if (personDocs.Count == 2)
					{
						ChangeWeakSwap(0, personDocs);
						Ispolnitel_Changed(e.OldValue);
						return;
					}
				} //проставляем второе лицо по документу
				if (akt._Ispolnitel.Equals(akt._Zakazchik) && akt._Ispolnitel.Length > 0)
				{
					SwapFullInfo(0, e.OldValue);
					SetDocSigners();
					return;
				} // меняем местами лиц

				Ispolnitel_Changed(e.OldValue);

				if (akt._Dogovor.Length == 0)
				{
					Dogovor.TryFindSingleValue();
				}
			}
		}

		void Ispolnitel_Changed()
		{
			Ispolnitel_Changed("");
		}
		void Ispolnitel_Changed(string _oldValue)
		{
			Ispolnitel_InfoSet(_oldValue);
			V3CS_RefreshSchetPredPrerender();
		}


		void Ispolnitel_InfoClear()
		{
			IspolnitelSuper.Value =
				akt._IspolnitelSuper =
					akt._IspolnitelSuperPost =
			BuhgalterID.Value =
				akt._BuhgalterText =
			BuhgalterTextAccountID.Value =
				akt._BuhgalterTextAccount =

			akt._IspolnitelBS =
				akt._IspolnitelBSData = "";


			if (akt._Prilozhenie.Length > 0 && akt.Prilozhenie.GetPersonIndex(akt._Ispolnitel) == -1)
			{
				akt._Prilozhenie = "";
				return;
			}
			if (akt._Dogovor.Length > 0 && akt.Dogovor.GetPersonIndex(akt._Ispolnitel) == -1)
			{
				akt._Dogovor = "";
			}

		}

		void Ispolnitel_InfoSet()
		{
			Ispolnitel_InfoSet("");
		}
		void Ispolnitel_InfoSet(string _oldValue)
		{

			if (ExistNabors())
			{
				JS.Write(@"
if (confirm({0}))
	doSrvCmd('ChangeRField','1','3','" + _oldValue + @"');
else
	doSrvCmd('ChangeRField','2','3','" + _oldValue + @"');",
					AddJSArg("У документа существуют наборы. После изменения испонителя все наборы по документу будут удалены!!!\nВы уверены, что хотите изменить исполнителя?"));
			}
			else
			{
				ChangeHTMLTextByID("050000");
				akt.USL_ClearAgent1();
				V3CS_RefreshUsls();

			}

			IspolnitelBS.TryFindSingleValue();
			SetDocSigners();

		}


		private void IspolnitelSuper_PreRender(object sender, EventArgs e)
		{
			SetPersonValidAtNtf(IspolnitelSuper, IspolnitelSuper.Value, akt._Date);
		}

		private void IspolnitelSuper_V3EV_BeforeSearch(object sender, EventArgs e)
		{
			SetPersonRestrictions(IspolnitelSuper, akt._Date);

			IspolnitelSuper.DataSource.Link.Clear();
			IspolnitelSuper.DataSource.Link._Value = akt._Ispolnitel;
			IspolnitelSuper.DataSource.Link.Type = V2.Persons.PersonLinkTypes.Работники;
			IspolnitelSuper.DataSource.Link.Enabled = IspolnitelSuper.DataSource.Link.Fixed = (akt._Ispolnitel.Length > 0);
		}

		private void IspolnitelSuper_V3EV_Changed(KescoControl sender, ChangedEventArgs e)
		{
			if (e.OldValue.Equals(e.NewValue))
				return;
			akt._IspolnitelSuper = "";
			akt._IspolnitelSuperPost = "";
			if (e.NewValue.Length == 0 || akt._Ispolnitel.Length == 0)
				return;

			V2.Person p = new V2.Person(e.NewValue);
			if (p.Unavailable)
				return;

			V2.Person.CardN crd = (V2.Person.CardN)p.GetCard(akt._Date.Length == 0 ? DateTime.Today : akt.Date);
			akt._IspolnitelSuper = (crd != null ? crd._FioRus : p._Name);

			akt._IspolnitelSuperPost = p.PersonNP_GetPostImenPadeg(akt._Ispolnitel, (akt._Date.Length == 0) ? Kesco.Lib.Web.ConvertExtention.Convert.DateTime2Str(DateTime.Today) : akt._Date);
		}


		private void IspolnitelBS_V3EV_Changed(KescoControl sender, ChangedEventArgs e)
		{
			if (e.OldValue.Equals(e.NewValue))
				return;

			IspolnitelBS_InfoClear();
			IspolnitelBS_InfoSet();
		}
		void IspolnitelBS_InfoClear()
		{
			akt._IspolnitelBSData = "";
		}
		void IspolnitelBS_InfoSet()
		{

			if (akt._IspolnitelBS.Length == 0)
				return;

			V2.Persons.Sklad2 s = akt.IspolnitelBS;
			if (s.Unavailable)
				return;

			akt._IspolnitelBSData = s.Name;

		}

		private void IspolnitelBS_V3EV_BeforeSearch(object sender, EventArgs e)
		{
			IspolnitelBS.DataSource.Rasporyaditel.Clear();
			if (akt._Ispolnitel.Length > 0)
				IspolnitelBS.DataSource.Rasporyaditel.Add(int.Parse(akt._Ispolnitel));
			IspolnitelBS.DataSource.Rasporyaditel.Fixed = IspolnitelBS.DataSource.Rasporyaditel.Enabled = (IspolnitelBS.DataSource.Rasporyaditel.Count > 0);

			IspolnitelBS.DataSource.Resource.Clear();
			if (akt._Currency.Length > 0)
				IspolnitelBS.DataSource.Resource.Add(int.Parse(akt._Currency));
			IspolnitelBS.DataSource.Resource.Enabled = (IspolnitelBS.DataSource.Resource.Count > 0);

			IspolnitelBS.DataSource.StoreActual.Clear();
			IspolnitelBS.DataSource.StoreActual.Value = (akt._Date.Length == 0 ? DateTime.Today : akt.Date);
			IspolnitelBS.DataSource.StoreActual.Enabled = IspolnitelBS.DataSource.StoreActual.Fixed = true;

		}

		private void IspolnitelBS_PreRender(object sender, EventArgs e)
		{
			if (akt._IspolnitelBS.Length == 0)
			{
				IspolnitelBS.ValueText = "";
				return;
			}

			V2.Persons.Sklad2 s = akt.IspolnitelBS;
			if (s.Unavailable)
			{
				IspolnitelBS.ValueText = "#" + s._ID;
				IspolnitelBS.Ntf.Add(_Msg_СчетНеДоступен);
				return;
			}

			if (akt._Currency.Length > 0 && !akt._Currency.Equals(s._Resource))
				IspolnitelBS.Ntf.Add(_Msg_СчетВалютаДокумента);

			if (!s.Alive)
				IspolnitelBS.Ntf.Add(_Msg_СчетНеДействует);

			if (akt._Dogovor.Length > 0 && !akt.Dogovor.Unavailable && !akt.Dogovor.DataUnavailable && akt.Dogovor.IsValidAt(Kesco.Lib.Web.ConvertExtention.Convert.Str2DateTime(akt._Date, DateTime.Today)))
			{
				if ((akt.Dogovor._Sklad1.Length > 0 && akt._Ispolnitel.Equals(akt.Dogovor._Person1) && !akt.Dogovor._Sklad1.Equals(s._ID)) ||
					(akt.Dogovor._Sklad2.Length > 0 && akt._Ispolnitel.Equals(akt.Dogovor._Person2) && !akt.Dogovor._Sklad2.Equals(s._ID)))
					IspolnitelBS.Ntf.Add(_Msg_СчетНеПоДоговору);
			}

			if (akt._Prilozhenie.Length > 0 && !akt.Prilozhenie.Unavailable && !akt.Prilozhenie.DataUnavailable && akt.Prilozhenie.IsValidAt(Kesco.Lib.Web.ConvertExtention.Convert.Str2DateTime(akt._Date, DateTime.Today)))
			{
				if ((akt.Prilozhenie._Sklad1.Length > 0 && akt._Ispolnitel.Equals(akt.Prilozhenie._Person1) && !akt.Prilozhenie._Sklad1.Equals(s._ID)) ||
					(akt.Prilozhenie._Sklad2.Length > 0 && akt._Ispolnitel.Equals(akt.Prilozhenie._Person2) && !akt.Prilozhenie._Sklad2.Equals(s._ID)))
					IspolnitelBS.Ntf.Add(_Msg_СчетНеПоПриложению);
			}
		}


		private void BuhgalterID_PreRender(object sender, EventArgs e)
		{
			SetPersonValidAtNtf(BuhgalterID, BuhgalterID.Value, akt._Date);
		}

		private void BuhgalterID_V3EV_Changed(KescoControl sender, ChangedEventArgs e)
		{
			if (e.OldValue.Equals(e.NewValue))
				return;
			akt._BuhgalterText = "";
			if (e.NewValue.Length == 0 || akt._Ispolnitel.Length == 0)
				return;

			V2.Person p = new V2.Person(e.NewValue);
			if (p.Unavailable)
				return;

			V2.Person.CardN crd = (V2.Person.CardN)p.GetCard(akt._Date.Length == 0 ? DateTime.Today : akt.Date);
			akt._BuhgalterText = (crd != null ? crd._FioRus : p._Name);
		}

		private void BuhgalterID_V3EV_BeforeSearch(object sender, EventArgs e)
		{
			SetPersonRestrictions(BuhgalterID, akt._Date);

			BuhgalterID.DataSource.Link.Clear();
			BuhgalterID.DataSource.Link._Value = akt._Ispolnitel;
			BuhgalterID.DataSource.Link.Type = V2.Persons.PersonLinkTypes.Работники;
			BuhgalterID.DataSource.Link.Enabled = BuhgalterID.DataSource.Link.Fixed = (akt._Ispolnitel.Length > 0);
		}


		private void BuhgalterTextAccountID_PreRender(object sender, EventArgs e)
		{
			SetPersonValidAtNtf(BuhgalterTextAccountID, BuhgalterTextAccountID.Value, akt._Date);
		}

		private void BuhgalterTextAccountID_V3EV_Changed(KescoControl sender, ChangedEventArgs e)
		{
			if (e.OldValue.Equals(e.NewValue))
				return;
			akt._BuhgalterTextAccount = "";
			if (e.NewValue.Length == 0 || akt._Ispolnitel.Length == 0)
				return;

			V2.Person p = new V2.Person(e.NewValue);
			if (p.Unavailable)
				return;

			V2.Person.CardN crd = (V2.Person.CardN)p.GetCard(akt._Date.Length == 0 ? DateTime.Today : akt.Date);
			akt._BuhgalterTextAccount = (crd != null ? crd._FioRus : p._Name);
		}

		private void BuhgalterTextAccountID_V3EV_BeforeSearch(object sender, EventArgs e)
		{
			SetPersonRestrictions(BuhgalterTextAccountID, akt._Date);

			BuhgalterTextAccountID.DataSource.Link.Clear();
			BuhgalterTextAccountID.DataSource.Link._Value = akt._Ispolnitel;
			BuhgalterTextAccountID.DataSource.Link.Type = V2.Persons.PersonLinkTypes.Работники;
			BuhgalterTextAccountID.DataSource.Link.Enabled = BuhgalterTextAccountID.DataSource.Link.Fixed = (akt._Ispolnitel.Length > 0);
		}

		#endregion

		#region Заказчик
		private void Zakazchik_PreRender(object sender, EventArgs e)
		{
			if (!Person_PreRender(Zakazchik, akt._Zakazchik))
				return;

			if (akt._Dogovor.Length > 0 && !akt.Dogovor.Unavailable)
				if (akt.Dogovor.GetPersonIndex(akt._Zakazchik) <= (akt.Dogovor.DataUnavailable ? -1 : 0))
					Zakazchik.Ntf.Add(NTF_SmthIsNotMatchDogovor);

			if (akt._Prilozhenie.Length > 0 && !akt.Prilozhenie.Unavailable)
				if (akt.Prilozhenie.GetPersonIndex(akt._Zakazchik) <= (akt.Prilozhenie.DataUnavailable ? -1 : 0))
					Zakazchik.Ntf.Add(NTF_SmthIsNotMatchPrilozhenie);
		}

		private void Zakazchik_V3EV_Changed(KescoControl sender, ChangedEventArgs e)
		{
			if (e.OldValue.Equals(e.NewValue))
				return;
			akt._Zakazchik = e.NewValue;


			if (akt._Persons.Length > 0 && akt._Ispolnitel.Length == 0)
			{
				StringCollection personDocs = Kesco.Lib.Web.ConvertExtention.Convert.Str2Collection(akt._Persons);
				if (personDocs.Count == 2)
				{
					ChangeWeakSwap(1, personDocs);
					Zakazchik_Changed();
					return;
				}
			}  //проставляем второе лицо по документу


			if (akt._Ispolnitel.Equals(akt._Zakazchik) && akt._Zakazchik.Length > 0)
			{
				SwapFullInfo(1, e.OldValue);
				SetDocSigners();
				return;
			} // меняем местами лиц
			Zakazchik_Changed();

			if (akt._Dogovor.Length == 0)
				Dogovor.TryFindSingleValue();


		}
		void Zakazchik_Changed()
		{
			Zakazchik_InfoClear();
			Zakazchik_InfoSet();
			V3CS_RefreshSchetPredPrerender();
		}
		void Zakazchik_InfoClear()
		{
			ZakazchikSuper.Value =
				akt._ZakazchikSuper =
				akt._ZakazchikSuperPost = "";

			if (akt._Prilozhenie.Length > 0 && akt.Prilozhenie.GetPersonIndex(akt._Zakazchik) == -1)
			{
				akt._Prilozhenie = "";
			}
			if (akt._Dogovor.Length > 0 && akt.Dogovor.GetPersonIndex(akt._Zakazchik) == -1)
			{
				akt._Dogovor = "";
			}
			;

		}
		void Zakazchik_InfoSet()
		{
			akt.USL_ClearAgent2();
			ChangeHTMLTextByID("060000");
			if (postRequest)
			{
				V3CS_RefreshUsls();
			}


		}


		private void ZakazchikSuper_PreRender(object sender, EventArgs e)
		{
			SetPersonValidAtNtf(ZakazchikSuper, ZakazchikSuper.Value, akt._Date);
		}

		private void ZakazchikSuper_V3EV_BeforeSearch(object sender, EventArgs e)
		{
			SetPersonRestrictions(ZakazchikSuper, akt._Date);

			ZakazchikSuper.DataSource.Link.Clear();
			ZakazchikSuper.DataSource.Link._Value = akt._Zakazchik;
			ZakazchikSuper.DataSource.Link.Type = V2.Persons.PersonLinkTypes.Работники;
			ZakazchikSuper.DataSource.Link.Enabled = ZakazchikSuper.DataSource.Link.Fixed = (akt._Zakazchik.Length > 0);
		}

		private void ZakazchikSuper_V3EV_Changed(KescoControl sender, ChangedEventArgs e)
		{

			if (e.OldValue.Equals(e.NewValue))
				return;
			akt._ZakazchikSuper = "";
			akt._ZakazchikSuperPost = "";
			if (e.NewValue.Length == 0 || akt._Zakazchik.Length == 0)
				return;

			V2.Person p = new V2.Person(e.NewValue);
			if (p.Unavailable)
				return;

			V2.Person.CardN crd = (V2.Person.CardN)p.GetCard(akt._Date.Length == 0 ? DateTime.Today : akt.Date);
			akt._ZakazchikSuper = (crd != null ? crd._FioRus : p._Name);

			akt._ZakazchikSuperPost = p.PersonNP_GetPostImenPadeg(akt._Zakazchik, (akt._Date.Length == 0) ? Kesco.Lib.Web.ConvertExtention.Convert.DateTime2Str(DateTime.Today) : akt._Date);
		}

		#endregion

		#region ГО
		private void GOPerson_PreRender(object sender, EventArgs e)
		{
			if (akt._GOPerson.Length == 0)
			{
				GOPerson.ValueText = "";
				return;
			}

			V2.Person p = akt.GOPerson;
			if (p.Unavailable)
			{
				GOPerson.ValueText = "#" + p._ID;
				GOPerson.Ntf.Add(_Msg_ЛицоНеДоступно);
				return;
			}

			if (!p.Checked)
				GOPerson.Ntf.Add(_Msg_ЛицоНеПроверено);

			SetPersonValidAtNtf(GOPerson, akt._GOPerson, akt._Date);

			V2.Person.Card crd = p.GetCard(akt._Date);
			if (crd != null && ((akt._GOPersonData.Length == 0) || (crd.NameLat.Length == 0 && crd.NameRus.Length == 0)))
				GOPerson.Ntf.Add(_Msg_ЛицоНазвание);
		}
		private void GOPerson_V3EV_Changed(KescoControl sender, ChangedEventArgs e)
		{
			RenderJSConfirmOnChange("goPerson", akt.GOPersonField.ToString(), e);
		}

		void GOPerson_InfoClear()
		{
			akt._GOPersonData = "";
			//akt._GOPersonWesel="";
			akt._GOPersonNote = "";
		}
		void GOPerson_InfoSet()
		{

			if (akt._GOPerson.Length == 0)
				return;
			V2.Person p = akt.GOPerson;
			if (p.Unavailable)
				return;
			if (akt._GOPersonData.Length == 0)
				SetGOPersonData();
		}

		private void GOPersonWesel_V3EV_Changed(KescoControl sender, ChangedEventArgs e)
		{
			RenderJSConfirmOnChange("goWesel", akt.GOPersonWeselField.ToString(), e);
		}

		private void GOPersonNote_V3EV_Changed(KescoControl sender, ChangedEventArgs e)
		{
			if (e.OldValue.Equals(e.NewValue))
				return;
			akt._GOPersonNote = e.NewValue;
			SetGOPersonData();
			ShowDetails_Required("3");

		}
		void SetGOPersonData()
		{

			if (akt._GOPerson.Length == 0 || akt.GOPerson.Unavailable)
				akt._GOPersonData = SetPerson_DataInfo(null, akt._GOPersonWesel, "3");
			else
				akt._GOPersonData = SetPerson_DataInfo(akt.GOPerson, akt._GOPersonWesel, "3");


		}
		#endregion

		#region ГП
		private void GPPerson_PreRender(object sender, EventArgs e)
		{
			if (akt._GPPerson.Length == 0)
			{
				GPPerson.ValueText = "";
				return;
			}

			V2.Person p = akt.GPPerson;
			if (p.Unavailable)
			{
				GPPerson.ValueText = "#" + p._ID;
				GPPerson.Ntf.Add(_Msg_ЛицоНеДоступно);
				return;
			}

			if (!p.Checked)
				GPPerson.Ntf.Add(_Msg_ЛицоНеПроверено);

			SetPersonValidAtNtf(GPPerson, akt._GPPerson, akt._Date);

			V2.Person.Card crd = p.GetCard(akt._Date);

			if (crd != null && ((akt._GPPersonData.Length == 0) || (crd.NameLat.Length == 0 && crd.NameRus.Length == 0)))
				GPPerson.Ntf.Add(_Msg_ЛицоНазвание);
		}

		private void GPPerson_V3EV_Changed(KescoControl sender, ChangedEventArgs e)
		{
			RenderJSConfirmOnChange("gpPerson", akt.GPPersonField.ToString(), e);
		}

		void GPPerson_InfoClear()
		{
			akt._GPPersonData = "";
			//akt._GPPersonWesel="";
			akt._GPPersonNote = "";
		}

		void GPPerson_InfoSet()
		{
			if (akt._GPPerson.Length == 0)
				return;
			V2.Person p = akt.GPPerson;
			if (p.Unavailable)
				return;
			if (akt._GPPersonData.Length == 0)
				SetGPPersonData();
		}

		void SetGPPersonData()
		{
			if (akt._GPPerson.Length == 0 || akt.GPPerson.Unavailable)
				akt._GPPersonData = SetPerson_DataInfo(null, akt._GPPersonWesel, "4");
			else
				akt._GPPersonData = SetPerson_DataInfo(akt.GPPerson, akt._GPPersonWesel, "4");
		}

		private void GPPersonWesel_V3EV_Changed(KescoControl sender, ChangedEventArgs e)
		{
			RenderJSConfirmOnChange("gpWesel", akt.GPPersonWeselField.ToString(), e);
		}

		private void GPPersonNote_V3EV_Changed(KescoControl sender, ChangedEventArgs e)
		{
			if (e.OldValue.Equals(e.NewValue))
				return;
			akt._GPPersonNote = e.NewValue;
			SetGPPersonData();
			ShowDetails_Required("4");
		}

		#endregion

		/// <summary>
		/// Обработчик изменения полей ГО/ГП и тр. узлов: общее поведение, влияющее на тбаличную часть оказанных услуг
		/// </summary>
		/// <param name="field">поле, значение которого меняем</param>
		/// <param name="filedName">название поля</param>
		/// <param name="e">аргументы события изменения значения контрола (содержат новое и старое значения)</param>
		private void RenderJSConfirmOnChange(string field, string filedName, V3.ChangedEventArgs e)
		{
			if (e.OldValue.Equals(e.NewValue))
				return;

			if (akt._Usls.Length > 0 && !akt.New)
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
					akt._GOPerson = newValue;
					/*if( akt._GOPerson.Equals( akt._GPPerson ) && akt._GOPerson.Length > 0 )
					{
						// меняем местами лиц
						SwapFullInfo_GOGP( 0, oldValue );
						UpdateUslsByGoGpWessels();
						return;
					}*/
					GOPerson_InfoClear();
					GOPerson_InfoSet();
					ShowDetails_Required("3");
					break;
				case "gpPerson":
					akt._GPPerson = newValue;

					GPPerson_InfoClear();
					GPPerson_InfoSet();
					ShowDetails_Required("4");
					break;
				case "goWesel":
					akt._GOPersonWesel = newValue;
					akt._GOPersonNote = "";
					if (akt._GOPersonWesel.Length > 0)
						akt._GOPersonNote = V2.Docs.Doc.GetTRWeselLastNote(akt._GOPersonWesel, akt._Type, akt.ID, (akt._Date.Length > 0 ? akt.Date : DateTime.Today));
					SetGOPersonData();
					ShowDetails_Required("3");
					break;
				case "gpWesel":
					akt._GPPersonWesel = newValue;
					akt._GPPersonNote = "";
					if (akt._GPPersonWesel.Length > 0)
						akt._GPPersonNote = V2.Docs.Doc.GetTRWeselLastNote(akt._GPPersonWesel, akt._Type, akt.ID, (akt._Date.Length > 0 ? akt.Date : DateTime.Today));
					SetGPPersonData();
					ShowDetails_Required("4");
					break;
			}

			if (newValue.Length > 0)
				UpdateUslsByGoGpWessels();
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
					akt._GOPerson = oldValue;
					break;
				case "gpPerson":
					akt._GPPerson = oldValue;
					break;
				case "goWesel":
					akt._GOPersonWesel = oldValue;
					break;
				case "gpWesel":
					akt._GPPersonWesel = oldValue;
					break;
			}
		}


		/// <summary>
		/// Обновление Id оказанных услуг по заданным (не пустым) ГО/ГП и транспортным узлам.
		/// Обновление относится к услугам, привязанным к отправкам.
		/// </summary>
		private void UpdateUslsByGoGpWessels()
		{
			if (akt.New)
				return;

			StringCollection col = akt.GetLinkedUslsIds(akt._GOPerson, akt._GPPerson, akt._GOPersonWesel, akt._GPPersonWesel);
			StringCollection validUsls = new StringCollection();
			foreach (string s in Kesco.Lib.Web.ConvertExtention.Convert.Str2Collection(akt._Usls))
				if (col.Contains(s))
					validUsls.Add(s);
			akt._Usls = Kesco.Lib.Web.ConvertExtention.Convert.Collection2Str(validUsls);

			if (akt.IsPropModified("usls"))
			{
				if (CurrentRow.Length > 0 && !col.Contains(CurrentRow))
					ClearPositionPointer();

				Hashtable ht = new Hashtable();
				CheckBeforeSave(ht);

				if (ht.Count > 0)
				{
					SelectedView = 0;
					V3CS_RefreshUsls();
				}
				else
				{
					OpenInDocView = false;
					Save();
					V3CS_RefreshUsls();
				}
			}
		}


		#region Договора

		private void Dogovor_PreRender(object sender, EventArgs e)
		{
			if (akt._Dogovor.Length == 0)
			{
				Dogovor.ValueText = "";
				return;
			}

			ValidateBaseDocDate(Dogovor, akt.Dogovor);

			Dogovor d = akt.Dogovor;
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

			//			if( !d.SignedByRole( V2.Corporate.Role._АдминистраторДоговоров ) )
			//				Dogovor.Ntf.Add( NTF_DogovorIsNotSignedByAdministrator );

			if (akt.Dogovor.Type.ChildOf(Kesco.Lib.Web.DocTypes.DocType._Dogovor))
				if (!akt.Dogovor.IsValidAt(Kesco.Lib.Web.ConvertExtention.Convert.Str2DateTime(akt._Date, DateTime.Today)))
					Dogovor.Ntf.Add(_Msg_СрокДоговора);

			if (akt.Dogovor._Type.Equals(Kesco.Lib.Web.DocTypes.DocType._SchetPredoplata))
			{
				V2.Docs.SCH.Predoplata sch = new V2.Docs.SCH.Predoplata(akt._Dogovor);
				if (sch._Dogovor.Length > 0)
					Dogovor.Ntf.Add("счет выставлен по договору");

				if (!AktValidateBySchetPred(1))
					Dogovor.Ntf.Add("данные счета не сооветствуют акту - для приведения данных в соответствие необходимо перевыбрать счет");
			}

			//if (akt._Currency.Length>0&&!d._Valyuta.Equals(akt._Currency))
			//	Dogovor.Ntf.Add(_Msg_ДоговорВалюта);
		}

		private void Dogovor_V3EV_BeforeSearch(object sender, EventArgs e)
		{
			Dogovor.DataSource.Person.Clear();
			if (akt._Ispolnitel.Length > 0)
				Dogovor.DataSource.Person.Add(int.Parse(akt._Ispolnitel));
			if (akt._Zakazchik.Length > 0)
				Dogovor.DataSource.Person.Add(int.Parse(akt._Zakazchik));

			Dogovor.DataSource.Person.Fixed = Dogovor.DataSource.Person.Enabled = (Dogovor.DataSource.Person.Count > 0);

			Dogovor.DataSource.LinkedDoc.Clear();
			if (akt._Prilozhenie.Length > 0)
				Dogovor.DataSource.LinkedDoc.Add(Prilozhenie.ValueInt);
			Dogovor.DataSource.LinkedDoc.Fixed = Dogovor.DataSource.LinkedDoc.Enabled = (Dogovor.DataSource.LinkedDoc.Count > 0);
		}

		private void Dogovor_V3EV_Changed(KescoControl sender, ChangedEventArgs e)
		{
			if (e.OldValue.Equals(e.NewValue))
				return;
			akt._Dogovor = e.NewValue;


			Dogovor_InfoClear();
			Dogovor_InfoSet();
			V3CS_RefreshSchetPredPrerender();
		}

		void Dogovor_InfoClear()
		{
			akt._Kurs = "";
			akt._Prilozhenie = "";
		}

		void Dogovor_InfoSet()
		{
			V3CS_RefreshDogovorKurator();
			V3CS_RefreshButtonValidateDogovor();

			ChangeHTMLTextByID("040000");
			if (akt._Dogovor.Length > 0)
			{
				RemoveSchetBaseDoc(akt._Dogovor);

				if (!akt.Dogovor.Unavailable && !akt.Dogovor.DataUnavailable && akt.Dogovor._Type.Equals(Kesco.Lib.Web.DocTypes.DocType._SchetPredoplata))
				{
					V3CS_RefreshSchetPredConfirmData(akt._Dogovor);
					return;
				}

				Dogovor d = akt.Dogovor;
				if (d.Unavailable)
					return;

				if (akt._Prilozhenie.Length == 0)
				{
					//V2.Docs.Dogovora.Dogovor dA=akt.Dogovor.GetActual(Kesco.Lib.Web.ConvertExtention.Convert.Str2DateTime(akt._Date,DateTime.Today));
					//if (!dA._ID.Equals(d._ID))akt._Prilozhenie = dA._ID;
					Prilozhenie.TryFindSingleValue();
					if (akt._Prilozhenie.Length != 0)
					{
						Prilozhenie_InfoSet();
						Prilozhenie.RefreshRequired = true;
						return;
					}
				}

				if (!d.DataUnavailable)
				{
					//устанавливаем параметры, если они не установлены
					if (akt._Ispolnitel.Length == 0)
					{
						akt._Ispolnitel = (akt._Zakazchik.Equals(d._Person1)) ? d._Person2 : d._Person1;
						Ispolnitel_InfoSet();
					}

					if (akt._IspolnitelBS.Length == 0)
					{
						akt._IspolnitelBS = (akt._Ispolnitel.Equals(d._Person1)) ? d._Sklad1 : d._Sklad2;
						IspolnitelBS_InfoSet();
					}

					if (akt._Zakazchik.Length == 0)
					{
						akt._Zakazchik = (akt._Ispolnitel.Equals(d._Person2)) ? d._Person1 : d._Person2;
						Zakazchik_InfoSet();
					}

					if (akt._Currency.Length == 0)
						akt._Currency = akt.Dogovor._Valyuta;
				}

				Ispolnitel.RefreshRequired = true;
				Zakazchik.RefreshRequired = true;

				Currency.RefreshRequired = true;
			}

			IspolnitelBS.RefreshRequired = true;
			V3CS_RefreshKurs();
		}


		private void Prilozhenie_PreRender(object sender, EventArgs e)
		{
			if (akt._Prilozhenie.Length == 0)
			{
				Prilozhenie.ValueText = "";
				return;
			}

			ValidateBaseDocDate(Prilozhenie, akt.Prilozhenie);

			Prilozhenie d = akt.Prilozhenie;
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
			if (!d.Signed)
				Prilozhenie.Ntf.Add(NTF_DocIsNotSigned);

			if (akt._Currency.Length > 0 && !d._Valyuta.Equals(akt._Currency))
				Prilozhenie.Ntf.Add(_Msg_ПриложениеВалюта);
		}
		private void Prilozhenie_V3EV_BeforeSearch(object sender, EventArgs e)
		{
			Prilozhenie.DataSource.Person.Clear();
			if (akt._Ispolnitel.Length > 0)
				Prilozhenie.DataSource.Person.Add(int.Parse(akt._Ispolnitel));
			if (akt._Zakazchik.Length > 0)
				Prilozhenie.DataSource.Person.Add(int.Parse(akt._Zakazchik));
			Prilozhenie.DataSource.Person.Fixed = Prilozhenie.DataSource.Person.Enabled = (Prilozhenie.DataSource.Person.Count > 0);

			Prilozhenie.DataSource.LinkedDoc.Clear();
			if (akt._Dogovor.Length > 0)
				Prilozhenie.DataSource.LinkedDoc.Add(Dogovor.ValueInt);
			Prilozhenie.DataSource.LinkedDoc.Fixed = Prilozhenie.DataSource.LinkedDoc.Enabled = (Prilozhenie.DataSource.LinkedDoc.Count > 0);
		}

		private void Prilozhenie_V3EV_Changed(KescoControl sender, ChangedEventArgs e)
		{
			if (e.OldValue.Equals(e.NewValue))
				return;
			akt._Prilozhenie = e.NewValue;

			Prilozhenie_InfoSet();
			V3CS_RefreshSchetPredPrerender();
		}

		void Prilozhenie_InfoSet()
		{
			V3CS_RefreshButtonValidateDogovor();
			if (akt._Prilozhenie.Length > 0)
			{
				Prilozhenie p = akt.Prilozhenie;
				if (!p.Unavailable && !p.DataUnavailable)
				{

					//устанавливаем параметры, если они не установлены
					if (akt._Ispolnitel.Length == 0)
					{
						akt._Ispolnitel = p._Person1;
						Ispolnitel_InfoSet();

						akt._IspolnitelBS = p._Sklad1;
						IspolnitelBS_InfoSet();

					}
					if (akt._Zakazchik.Length == 0)
					{
						akt._Zakazchik = p._Person2;
						Zakazchik_InfoSet();
					}

					akt._Currency = p._Valyuta;
				}
				if (akt._Dogovor.Length == 0)
					Dogovor.TryFindSingleValue();

				Dogovor.RefreshRequired = true;
				Ispolnitel.RefreshRequired = true;
				Zakazchik.RefreshRequired = true;

				Currency.RefreshRequired = true;
			}

			IspolnitelBS.RefreshRequired = true;
			V3CS_RefreshKurs();
		}


		private void BillOfLading_PreRender(object sender, EventArgs e)
		{
			if (akt._BillOfLading.Length == 0)
				return;

			ValidateBaseDocDate(BillOfLading, akt.BillOfLading);

			V2.Docs.Doc d = akt.BillOfLading;

			if (d._Persons.Length > 0)
			{
				StringCollection col = Kesco.Lib.Web.ConvertExtention.Convert.Str2Collection(d._Persons);
				if (!col.Contains(akt._Ispolnitel))
					BillOfLading.Ntf.Add(resx.GetString("_Msg_НеСоответствуетИсполнителю"));
				if (!col.Contains(akt._Zakazchik))
					BillOfLading.Ntf.Add(resx.GetString("_Msg_НеСоответствуетЗаказчику"));
			}
		}

		private void BillOfLading_V3EV_BeforeSearch(object sender, EventArgs e)
		{
			BillOfLading.DataSource.Person.Clear();
			if (akt._Ispolnitel.Length > 0)
				BillOfLading.DataSource.Person.Add(int.Parse(akt._Ispolnitel));
			if (akt._Zakazchik.Length > 0)
				BillOfLading.DataSource.Person.Add(int.Parse(akt._Zakazchik));
			BillOfLading.DataSource.Person.Enabled = (BillOfLading.DataSource.Person.Count > 0);
		}

		#endregion

		private void DateDoc_V3EV_Changed(KescoControl sender, ChangedEventArgs e)
		{
			if (akt._Date.Length > 0 && akt._DateProvodki.Length == 0)
			{
				akt._DateProvodki = akt._Date;
				Currency.SetFocus();
			}
			akt._Kurs = "";

			Ispolnitel.RefreshRequired = Zakazchik.RefreshRequired = GOPerson.RefreshRequired = GPPerson.RefreshRequired =
				IspolnitelSuper.RefreshRequired = ZakazchikSuper.RefreshRequired =
				BuhgalterID.RefreshRequired = BuhgalterTextAccountID.RefreshRequired = true;

			Dogovor.RefreshRequired = Prilozhenie.RefreshRequired = BillOfLading.RefreshRequired = true;
			if (akt._CorrectingDoc.Length == 0)
				CorrectingDoc.RefreshRequired = true;
			V3CS_RefreshPlatezhkiData();
			V3CS_RefreshSchetPredData();
			V3CS_RefreshDistributionData();

			V3CS_RefreshKurs();
			V3CS_RefreshUsls();

			if (ExistNabors())
			{
				JS.Write(@"
if (confirm({0}))
	doSrvCmd('ChangeRField','1','1','" + e.OldValue + @"');
else
	doSrvCmd('ChangeRField','2','1','" + e.OldValue + @"');",
					AddJSArg("У документа существуют наборы. После изменения даты все наборы по документу будут удалены!!!\nВы уверены, что хотите изменить дату документа?"));
			}

			ChangeHTMLTextByID("030000");
		}

		private void DateProvodki_V3EV_Changed(KescoControl sender, ChangedEventArgs e)
		{

		}

		private void Currency_PreRender(object sender, EventArgs e)
		{
			bool UE;
			CheckFieldDogovorUE(out UE);

			if (!UE && akt._Currency.Length == 0)
				Currency.BackColor = KescoControl.EmergencyColor;

		}
		private void Currency_V3EV_Changed(KescoControl sender, ChangedEventArgs e)
		{
			IspolnitelBS.RefreshRequired = true;
			Dogovor.RefreshRequired = true;
			Prilozhenie.RefreshRequired = true;
			V3CS_RefreshSchetPredPrerender();


			if (ExistNabors())
			{
				JS.Write(@"
if (confirm({0}))
	doSrvCmd('ChangeRField','1','2','" + e.OldValue + @"');
else
	doSrvCmd('ChangeRField','2','2','" + e.OldValue + @"');",
					AddJSArg("У документа существуют наборы. После изменения валюты все наборы по документу будут удалены!!!\nВы уверены, что хотите изменить валюту документа?"));
			}

		}


		private void Primechanie_V3EV_Changed(KescoControl sender, ChangedEventArgs e)
		{
		}


		void ClearNaborsOrRepairData(string _action, string _inx, string _oldValue)
		{
			if (_action.Equals("2"))
			{
				switch (_inx)
				{
					case "1":
						akt._Date = _oldValue;
						break;
					case "2":
						akt._Currency = _oldValue;
						Currency.RefreshRequired = true;
						break;
					case "3":
						akt._Ispolnitel = _oldValue;
						Ispolnitel.RefreshRequired = true;
						break;
				}
				return;
			}
			else
			{
				akt.USL_ClearAgent1();
				akt.USL_ClearNabors();
				V3CS_RefreshUsls();
			}
		}

		bool ExistNabors()
		{
			StringCollection col = Kesco.Lib.Web.ConvertExtention.Convert.Str2Collection(akt._Usls);
			bool fl = false;
			V2.Docs.USL.FactUsl usl;
			for (int i = 0; i < col.Count; i++)
			{
				usl = new V2.Docs.USL.FactUsl(col[i]);
				if (usl == null)
					continue;
				if (usl._Nabors.Length > 0)
				{
					fl = true;
					break;
				}
			}

			return fl;
		}


		private void SchetPred_PreRender(object sender, EventArgs e)
		{
			//if (!AktValidateBySchetPred())
			//	SchetPred.Ntf.Add("данные счета не сооветствуют акту");
		}

		private void SchetPred_V3EV_BeforeSearch(object sender, EventArgs e)
		{
			SchetPred.DataSource.Person.Clear();
			if (Ispolnitel.Value.Length > 0)
				SchetPred.DataSource.Person.Add(int.Parse(Ispolnitel.Value));
			if (Zakazchik.Value.Length > 0)
				SchetPred.DataSource.Person.Add(int.Parse(Zakazchik.Value));
			SchetPred.DataSource.Person.Enabled = SchetPred.DataSource.Person.Fixed = (SchetPred.DataSource.Person.Count > 0);
		}

		private void SchetPred_V3EV_Changed(KescoControl sender, ChangedEventArgs e)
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
			akt.AddBaseDoc(_id, akt.SchetPredField._ID);

			SchetPred.Value = "";
			SchetPred.ValueText = "";

			V3CS_RefreshSchetPredData();
			V3CS_RefreshSchetPredPrerender();

			StringCollection col = Kesco.Lib.Web.ConvertExtention.Convert.Str2Collection(akt._SchetPred);

			if (col.Count == 1 && inx == 1)
				V3CS_RefreshSchetPredConfirmData(_id);
			else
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

			System.Collections.Specialized.StringCollection col = new System.Collections.Specialized.StringCollection();
			col = Kesco.Lib.Web.ConvertExtention.Convert.Str2Collection(akt._Platezhki);
			foreach (DataRow dr in dso.GetData().Rows)
				if (!col.Contains(dr[0].ToString()))
					col.Add(dr[0].ToString());

			akt._Platezhki = Kesco.Lib.Web.ConvertExtention.Convert.Collection2Str(col);

			if (fl)
				V3CS_RefreshPlatezhkiData();
		}


		private void RemovePlatezhkiBySchet(string _id)
		{
			System.Collections.Specialized.StringCollection col = Kesco.Lib.Web.ConvertExtention.Convert.Str2Collection(akt._Platezhki);

			for (int i = col.Count - 1; i >= 0; i--)
			{
				V2.Docs.Doc d = new V2.Docs.Doc(col[i]);
				System.Collections.Specialized.StringCollection colSch = Kesco.Lib.Web.ConvertExtention.Convert.Str2Collection(d._BaseDocsAll);
				if (colSch.Contains(_id))
					col.RemoveAt(i);
			}

			akt._Platezhki = Kesco.Lib.Web.ConvertExtention.Convert.Collection2Str(col);
			V3CS_RefreshPlatezhkiData();
		}


		private void Platezhki_V3EV_BeforeSearch(object sender, EventArgs e)
		{
			Platezhki.DataSource.Person.Clear();
			if (akt._Ispolnitel.Length > 0)
				Platezhki.DataSource.Person.Add(int.Parse(akt._Ispolnitel));
			if (akt._Zakazchik.Length > 0)
				Platezhki.DataSource.Person.Add(int.Parse(akt._Zakazchik));
			Platezhki.DataSource.Person.Enabled = Platezhki.DataSource.Person.Fixed = (Platezhki.DataSource.Person.Count > 0);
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
			akt.AddBaseDoc(_id, akt.PlatezhkiField._ID);
			SetSchetByPlatezhki(_id, onlyID);
		}


		private void SetSchetByPlatezhki(string _id, bool onlyId)
		{
			// Платежка
			V2.Docs.Doc d = new V2.Docs.Doc(_id);
			// Коллекция всех документов оснований платежки
			System.Collections.Specialized.StringCollection colPl = Kesco.Lib.Web.ConvertExtention.Convert.Str2Collection(d._BaseDocsAll);
			// Коллекция всех счетов
			System.Collections.Specialized.StringCollection colSch = Kesco.Lib.Web.ConvertExtention.Convert.Str2Collection(akt._SchetPred);

			for (int i = 0; i < colPl.Count; i++)
			{
				V2.Docs.Doc dOsn = new V2.Docs.Doc(colPl[i]);
				if (dOsn._Type.Equals(Kesco.Lib.Web.DocTypes.DocType._SchetPredoplata) && !colSch.Contains(colPl[i]))
				{
					// Добавляем счета - основания платежки, которые еще не добавлены в поле "счета-предоплаты" акта
					colSch.Add(colPl[i]);
					akt._SchetPred = Kesco.Lib.Web.ConvertExtention.Convert.Collection2Str(colSch);
					if (colSch.Count == 1)
					{
						if (!onlyId)
							SchetPred_InfoSet(colPl[i]);
						else
							SchetPred_InfoSet(colPl[i], int.Parse(_id));
					}

					if (!onlyId)
						SetPlatezhkiBySchet(colPl[i], false);

					V3CS_RefreshSchetPredData();
					V3CS_RefreshSchetPredPrerender();
					V3CS_RefreshPlatezhkiData();
				}
			}
		}


		private void Distribution_PreRender(object sender, EventArgs e)
		{
			if (akt._Distribution.Length > 0)
			{
				StringCollection c = Kesco.Lib.Web.ConvertExtention.Convert.Str2Collection(akt._Distribution);
				for (int i = 0; i < c.Count; i++)
				{
					V2.Docs.Doc d = V2.Docs.Doc.CreateConcrete(c[i]);

					// проверка основания на то, что оно откорректировано
					switch (d._Type)
					{
						case Kesco.Lib.Web.DocTypes.DocType._ActUSL:
							if ((d as V2.Docs.AKTS.AktUsl).IsCorrected)
								Distribution.Ntf.Add(MSG_HasCorrecting);
							break;
						case Kesco.Lib.Web.DocTypes.DocType._TTN:
							if ((d as V2.Docs.SCH.Nakladnaya).IsCorrected)
								Distribution.Ntf.Add(MSG_HasCorrecting);
							break;
					}
				}
			}
		}


		private void Distribution_V3EV_BeforeSearch(object sender, EventArgs e)
		{
			Distribution.DataSource.Person.Clear();
			if (akt._Zakazchik.Length > 0)
				Distribution.DataSource.Person.Add(int.Parse(akt._Zakazchik));

			Distribution.DataSource.Person.Fixed = Distribution.DataSource.Person.Enabled = (Distribution.DataSource.Person.Count > 0);
		}

		private void Distribution_V3EV_Changed(KescoControl sender, ChangedEventArgs e)
		{
			if (Distribution.Value.Length == 0)
				return;

			Distribution_Changed(Distribution.Value, false);

			Distribution.Value = "";
			Distribution.ValueText = "";
			V3CS_RefreshDistributionData();
		}

		private void Distribution_Changed(string _id, bool onlyID)
		{
			akt.AddBaseDoc(_id, akt.DistributionField._ID);
		}

		#endregion

		#region Swap
		void ChangeWeakSwap(int inx, StringCollection personDocs)
		{

			if (personDocs.Contains((inx == 0) ? akt._Ispolnitel : akt._Zakazchik))
			{
				foreach (string _pd in personDocs)
				{
					if (inx == 0)
					{
						if (!akt._Ispolnitel.Equals(_pd) && akt._Zakazchik.Length == 0)
						{
							akt._Zakazchik = _pd;
							Zakazchik_Changed();
							break;
						}
					}
					else
					{
						if (!akt._Zakazchik.Equals(_pd) && akt._Ispolnitel.Length == 0)
						{
							akt._Ispolnitel = _pd;
							Ispolnitel_Changed();
							break;
						}
					}
				}
				if (akt._Ispolnitel.Equals(akt._Zakazchik))
				{
					foreach (string _pd in personDocs)
					{
						if (inx == 0)
						{
							if (!_pd.Equals(akt._Ispolnitel))
							{
								akt._Zakazchik = _pd;
								Zakazchik_Changed();
								break;
							}
						}
						else
						{
							if (!_pd.Equals(akt._Zakazchik))
							{
								akt._Ispolnitel = _pd;
								Ispolnitel_Changed();
								break;
							}
						}
					}

				}
			}

		}

		void SwapFullInfo(int inx, string _oldValue)
		{
			string _Person = "";
			_Person = _oldValue;
			if (inx == 0)
				akt._Zakazchik = _Person;
			else
				akt._Ispolnitel = _Person;

			akt.USL_ClearAgent1();
			akt.USL_ClearAgent2();
			akt.USL_ClearNabors();

			ChangeHTMLTextByID("050000");
			ChangeHTMLTextByID("060000");

			V3CS_RefreshUsls();
		}


		void SwapFullInfo_GOGP(int inx, string _oldValue)
		{
			string _Person = _oldValue;
			string _PersonWesel;
			string _PersonNote;
			string _PersonData;


			if (inx == 0)
			{
				_PersonWesel = akt._GOPersonWesel;
				_PersonNote = akt._GOPersonNote;
				_PersonData = akt._GOPersonData;

				akt._GOPersonWesel = akt._GPPersonWesel;
				akt._GOPersonNote = akt._GPPersonNote;
				akt._GOPersonData = akt._GPPersonData;

				akt._GPPerson = _Person;
				akt._GPPersonWesel = _PersonWesel;
				akt._GPPersonNote = _PersonNote;
				akt._GPPersonData = _PersonData;
			}
			else
			{

				_PersonWesel = akt._GPPersonWesel;
				_PersonNote = akt._GPPersonNote;
				_PersonData = akt._GPPersonData;

				akt._GPPersonWesel = akt._GOPersonWesel;
				akt._GPPersonNote = akt._GOPersonNote;
				akt._GPPersonData = akt._GOPersonData;

				akt._GOPerson = _Person;
				akt._GOPersonWesel = _PersonWesel;
				akt._GOPersonNote = _PersonNote;
				akt._GOPersonData = _PersonData;
			}
			ShowDetails_Required("3");
			ShowDetails_Required("4");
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
					_tr += (akt._GOPersonNote.Length > 0 && _tr.Length > 0) ? " " : "";
					_tr += (akt._GOPersonNote.Length > 0) ? akt._GOPersonNote : "";
					break;
				case "4":
					_tr += (akt._GPPersonNote.Length > 0 && _tr.Length > 0) ? " " : "";
					_tr += (akt._GPPersonNote.Length > 0) ? akt._GPPersonNote : "";
					break;
			}

			if (p == null)
				return _tr;

			V2.Person.Card crd = p.GetCard(akt._Date.Length == 0 ? DateTime.Today : akt.Date);
			if (crd == null)
				return _tr;

			string _ads = "";
			string _nm = ((crd.NameRus.Length == 0) ? crd.NameLat : crd.NameRus) + ((_tr.Length > 0) ? " " + _tr : "");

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

		#region ShowModalDialog
		void DistribUsl(string id, string dialogResult, string guid)
		{
			if (akt.New)
			{
				if (CheckBeforeEditPosition())
				{
					OpenInDocView = false;
					Save();

					{
						Session["NewAktUSL"] = "1";
						Session["TempGUID"] = guid;

					}
				}
			}
			else if (dialogResult == null) //Дилог еще не вызван
			{
				if (CheckBeforeEditPosition())
				{
					akt.Save();//Такой вызов Сохранения по идее возможен, так как акту уже схоранен и есть в БД

					if (Session["TempGUID"] != null)
					{
						JS.Write("doSrvCmd('DistribUsl','{0}',Kesco.windowShowModalDialog('{3}?docid={0}&shipguid={2}',null,{1}));",
							akt._ID,
							AddJSArg(new DialogWindowFeatures(600, 550, true, true).ToString()),
							Session["TempGUID"],
			    new System.Uri(Page.Request.Url, "distribusl.aspx").AbsoluteUri);

						Session.Remove("TempGUID");
					}
					else
					{
						JS.Write("doSrvCmd('DistribUsl','{0}',Kesco.windowShowModalDialog('{2}?docid={0}',null,{1}));",
							akt._ID,
							AddJSArg(new DialogWindowFeatures(600, 550, true, true).ToString()),
			    new System.Uri(Page.Request.Url, "distribusl.aspx").AbsoluteUri
			    );
					}
				}
			}
			else //Закрыли диалог
			{
				akt.ReloadUsls();
				V3CS_RefreshUsls();

				V3CS_RefreshFlags();
				V3CS_RefreshButtonValidateAccess();
			}
		}
		private void SelectUslugi(string id, string dialogResult, string guid)
		{
			if (akt.New)
			{
				if (CheckBeforeEditPosition())
				{
					OpenInDocView = false;
					Save();

					{
						Session["NewAktUSL2"] = "1";
						Session["TempGUID"] = guid;

					}
				}
			}
			else if (dialogResult == null) //Дилог еще не вызван
			{
				if (Session["TempGUID"] != null)
				{
					JS.Write("doSrvCmd('DistribUsl','{0}',Kesco.windowShowModalDialog('selectuslugi.aspx?docid={0}&shipguid={2}',null,{1}));",
						akt._ID,
						AddJSArg(new DialogWindowFeatures(830, 550, true, true).ToString()),
						Session["TempGUID"]);

					Session.Remove("TempGUID");
				}

			}
			else if (dialogResult == "guid")
			{
				JS.Write("doSrvCmd('DistribUsl','{0}',Kesco.windowShowModalDialog('selectuslugi.aspx?docid={0}&shipguid={2}',null,{1}));",
					akt._ID,
					AddJSArg(new DialogWindowFeatures(830, 550, true, true).ToString()),
					guid);
			}
			else
			{
				akt.ReloadUsls();
				V3CS_RefreshUsls();

				V3CS_RefreshFlags();
				//V3CS_RefreshButtonDeleteNaborsIspolnitel();
				V3CS_RefreshButtonValidateAccess();

				InitPager();
			}
		}
		private void InitPager()
		{
			Pager.RowsPerPage = 10;
			Pager.CurrentPageNumber = 1;
			Pager.MaxPageNumber = (akt.Usls.Length / Pager.RowsPerPage) + ((akt.Usls.Length % Pager.RowsPerPage) == 0 ? 0 : 1);
		}

		void GetContact(string inx, string _p, string dialogResult)
		{
			switch (inx)
			{
				case "3":
					_p = akt._GOPerson;
					break;
				case "4":
					_p = akt._GPPerson;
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
					AddJSArg(new DialogWindowFeatures(600, 130, true, true).ToString()));

				return;
			}

			if (dialogResult != null && dialogResult.Length > 0)
			{
				switch (inx)
				{
					case "3":
						akt._GOPersonData = SetPerson_DataInfo(akt.GOPerson, akt._GOPersonWesel, inx, dialogResult);
						break;
					case "4":
						akt._GPPersonData = SetPerson_DataInfo(akt.GPPerson, akt._GPPersonWesel, inx, dialogResult);
						break;
				}
			}
		}

		#endregion

		#region Render
		void V3CS_RefreshUsls()
		{
			V3CS_RefreshUsls("0", "0", "0");
		}
		void V3CS_RefreshUsls(string _showVagons, string _showIspUsl, string _showZakUsl)
		{
			StringWriter w = new StringWriter();
			RenderUsls(w, _showVagons, _showIspUsl, _showZakUsl);
			JS.Write("document.getElementById('Usls').innerHTML={0};", AddJSArg(w.ToString()));
			V3CS_RefreshSchetPredPrerender();
		}

		protected void RenderUsls(TextWriter w, string _showVagons, string _showIspUsl, string _showZakUsl)
		{
			RenderRadioButton(w);

			if (!IsPrintVersion && DocEditable && !akt.IsCorrected)
				RenderButton(w);

			w.Write("<div id='refreshUsls'>");
			if (this.SelectedView == 0)
			{
				RenderTableDeliveries(w);
			}
			else if (this.SelectedView == 1 && !IsGuid)
			{
				RenderTableGroup(w);
			}
			w.Write("<br>");
			RenderTableItogo(w);
			w.Write("</div>");
		}


		void RenderButton(TextWriter w)
		{
			w.Write("</br>");

			HyperLink b = new HyperLink();

			if (IsGuid)
			{
				b = new HyperLink();

				b.Text = "Перевыставить услуги";
				b.NavigateUrl = string.Format("javascript:recalcUslugi({0});", akt.ID);
				b.ForeColor = Color.Blue;
				HtmlTextWriter sw = new HtmlTextWriter(w);
				b.RenderControl(sw);

				w.Write("&nbsp;&nbsp;&nbsp;");

				b = new HyperLink();
				b.Text = "Заполнить по выбранным отправкам";
				b.NavigateUrl = string.Format("javascript:doSrvCmd('SelectUslugi',{0});", akt.ID);
				b.ForeColor = Color.Blue;
				sw = new HtmlTextWriter(w);
				b.RenderControl(sw);
			}
			else
			{
				b.Text = "Перевыставить услуги";
				b.NavigateUrl = string.Format("javascript:doSrvCmd('DistribUsl',{0});", akt.ID);
				b.ForeColor = Color.Blue;
				HtmlTextWriter sw = new HtmlTextWriter(w);
				b.RenderControl(sw);

				w.Write("&nbsp;&nbsp;&nbsp;");

				b.Text = "Выбрать участки отправок вагонов";
				b.NavigateUrl = string.Format("javascript:doSrvCmd('SelectVagon');");
				b.ForeColor = Color.Blue;
				sw = new HtmlTextWriter(w);
				b.RenderControl(sw);
			}
		}


		protected void V3CS_RefreshContactButton3()
		{
			StringWriter w = new StringWriter();
			RenderContactButton3(w);
			JS.Write("document.getElementById('Contact3').innerHTML={0};", AddJSArg(w.ToString()));

		}
		protected void V3CS_RefreshContactButton4()
		{
			StringWriter w = new StringWriter();
			RenderContactButton4(w);
			JS.Write("document.getElementById('Contact4').innerHTML={0};", AddJSArg(w.ToString()));
		}
		protected void RenderContactButton3(TextWriter w)
		{
			if (!IsPrintVersion && DocEditable && akt._CorrectingDoc.Length == 0 && !akt.IsCorrected)
				w.Write("<a id='cb3' href=\"#\" onclick=\"doSrvCmd('GetContact','3');\"><img border=\"0\" src=\"/styles/contact.gif\" alt=\"выбрать адрес отправки груза\"></a>");
		}
		protected void RenderContactButton4(TextWriter w)
		{
			if (!IsPrintVersion && DocEditable && akt._CorrectingDoc.Length == 0 && !akt.IsCorrected)
				w.Write("<a id='cb4' href=\"#\" onclick=\"doSrvCmd('GetContact','4');\"><img border=\"0\" src=\"/styles/contact.gif\" alt=\"выбрать адрес отправки груза\"></a>");
		}

		protected void RenderFormula(TextWriter w)
		{
			w.Write(akt._FormulaDescr + "<br>");
		}


		protected override void RenderMenuButtons(TextWriter w)
		{
			base.RenderMenuButtons(w);
			RenderTextButton(w);
			if (DocEditable && !akt.DataUnavailable)
				RenderPreviewButton(w);
		}

		void RenderTextButton(TextWriter w)
		{
			if (IsPrintVersion)
				return;

			if (!DocEditable)
				RenderPreviewButton(w);
			else
				w.Write("<input type='button' style='BACKGROUND: url(/Styles/file.gif) buttonface no-repeat left center; HEIGHT: 25px' id='btTextEditor' value='Редактор текста' onclick=\"if(document.activeElement==this) doSrvCmd('CheckEditorLng');\">");

		}

		void RenderPreviewButton(TextWriter w)
		{
			w.Write("<input type='button' style='BACKGROUND: url(/Styles/preview.gif) buttonface no-repeat left center; HEIGHT: 25px' id='btTextPreview' value='Просмотр текста' onclick=\"if(document.activeElement==this) doSrvCmd('TextPreview');\">");

		}


		void V3CS_RefreshInfoText()
		{

			StringWriter w = new StringWriter();
			RenderInfoText(w);
			JS.Write("document.getElementById('divInfoText').innerHTML={0};", AddJSArg(w.ToString()));

		}
		protected void RenderInfoText(TextWriter w)
		{
			if (akt._HTMLText.Length > 0)
			{
				StringBuilder sb = new StringBuilder();

				ArrayList list = new ArrayList();
				foreach (Match m in Regex.Matches(akt._HTMLText, "Akt(\\d{6,6})"))
					list.Add(m.Groups[1].Value);

				if (!list.Contains("010000"))
					sb.Append("- тип документа;<br>");
				if (!list.Contains("020000") && akt._Number.Length > 0)
					sb.Append("- номер документа;<br>");
				if (!list.Contains("030000"))
					sb.Append("- дата документа;<br>");
				if (!list.Contains("040000"))
					sb.Append("- договор;<br>");
				if (!list.Contains("050000"))
					sb.Append("- исполнитель;<br>");
				if (!list.Contains("060000"))
					sb.Append("- заказчик;<br>");

				/* Т.к. печатная форма для услуг по отправкам использует группировку, проводить валидацию по всем услугам неправильно - нумерация позиций
					может в этом случае не совпадать в акте и его П.Ф. Так что валидацию позиций проводим только если нет привязки к вагонам. */
				string posValidation = "";
				StringCollection col = Kesco.Lib.Web.ConvertExtention.Convert.Str2Collection(akt._Usls);
				V2.Docs.USL.FactUsl usl;
				for (int i = 0; i < col.Count; i++)
				{
					usl = new V2.Docs.USL.FactUsl(col[i]);
					if (usl._Delivery.Length > 0)
					{
						posValidation = "";
						break;
					}
					if (!list.Contains("13" + i.ToString().PadLeft(4, '0')))
						posValidation += "- всего по услуге: " + usl._ResourceRus + ";<br>";

					if (!list.Contains("14" + i.ToString().PadLeft(4, '0')))
						posValidation += "- сумма ндс по услуге: " + usl._ResourceRus + ";<br>";
				}
				if (posValidation.Length > 0)
					sb.Append(posValidation);

				if (!list.Contains("150000"))
					sb.Append("- общая сумма по документу;<br>");
				if (!list.Contains("160000"))
					sb.Append("- общая сумма ндс по документу;<br>");


				if (sb.ToString().Length > 0)
				{
					w.Write("<font color='red'>");
					w.Write("Следующие данные в тексте документа не соответсвуют эл.форме:<br>");
					w.Write(sb.ToString());
					w.Write("</font>");
				}
			}
		}


		void ShowAdvUsls(string _name, string _val)
		{
			string _showZakUsl = UserSettings["ShowZakUsl"];
			string _showIspUsl = UserSettings["ShowIspUsl"];

			if (_name.Equals("chIspolnitel"))
				_showIspUsl = UserSettings["ShowIspUsl"] = _val;
			if (_name.Equals("chZakazchik"))
				_showZakUsl = UserSettings["ShowZakUsl"] = _val;

			V3CS_RefreshUsls("0", _showIspUsl, _showZakUsl);
		}
		void V3CS_RefreshFlags()
		{
			StringWriter w = new StringWriter();
			RenderFlags(w);
			JS.Write("document.getElementById('divFlags').innerHTML={0};", AddJSArg(w.ToString()));
		}
		protected void RenderFlags(TextWriter w)
		{
			if (IsPrintVersion || akt.New)
				return;
			if (akt._Usls.Length == 0)
				return;


			StringBuilder sb = new StringBuilder();
			if (akt.ExistsNaborsIn())
			{
				sb.Append("<tr>");
				sb.Append("<td>показать услуги перевыставленные исполнителем</td>");
				sb.Append("<td><input type=checkbox id='chIspolnitel' onclick=\"UslShow('chIspolnitel');\"></td>");
				sb.Append("</tr>");
			}

			if (akt.ExistsFaktUslsInWithoutNabors())
			{
				sb.Append("<tr><td colsapn=\"2\" style=\"color:red;\">" + "Услуги помечены как перевыставленные, но не существует наборов, из которых они набирались" + "</td></tr>");
			}

			if (akt.ExistsNaborsOut())
			{
				sb.Append("<tr>");
				sb.Append("<td>показать услуги перевыставленные заказчиком</td>");
				sb.Append("<td><input type=checkbox id='chZakazchik' onclick=\"UslShow('chZakazchik');\"></td>");
				sb.Append("</tr>");
			}

			if (sb.ToString().Length > 0)
			{
				w.Write("<table style='MARGIN-LEFT: 15px' cellpadding=0 cellspacing=0>");
				w.Write(sb.ToString());
				w.Write("</table>");
			}

		}


		void V3CS_RefreshKurs()
		{
			StringWriter w = new StringWriter();
			RenderKurs(w);
			JS.Write("document.getElementById('spKurs').innerHTML={0};", AddJSArg(w.ToString()));
		}
		protected void RenderKurs(TextWriter w)
		{
			if (akt._Kurs.Length == 0)
			{
				w.Write("");
				return;
			}

			w.Write("&nbsp;1 у.е. = ");
			RenderNumber(w, akt._Kurs, 0, 8, " ");
			if (akt._Currency.Length > 0 && !akt.Currency.Unavailable)
				w.Write(akt.Currency.CurrencySymbol);

			if (akt._Date.Length > 0)
				w.Write(" (на " + akt.Date.ToString("dd.MM.yy") + ")");
		}


		void V3CS_RefreshButtonValidateAccess()
		{
			StringWriter w = new StringWriter();
			RenderButtonValidateAccess(w);
			JS.Write("document.getElementById('spAccessValidate').innerHTML={0};", AddJSArg(w.ToString()));
		}
		protected void RenderButtonValidateAccess(TextWriter w)
		{
			if (IsPrintVersion || akt.New || !DocEditable)
				return;
			DataTable dt = GetAccessId();
			if (dt.Rows.Count == 1)
				w.Write("<br><a href='#' onclick=\"if(document.activeElement==this) doSrvCmd('AccessValidate','" + dt.Rows[0][0].ToString() + "');\"><img border=0 src='/styles/InDoc.gif'>Привести в соответствие с Access</a><br><br>");
		}

		DataTable GetAccessId()
		{
			DataTable dt = new DataTable();
			SqlDataAdapter da = null;

			try
			{
				da = new SqlDataAdapter("SELECT КодСчета FROM Счета_tbl (nolock) WHERE КодДокумента=@id", Kesco.Lib.Web.Config.Settings.DS_Biznes);
				da.SelectCommand.Parameters.Add("@id", akt._ID);
				da.Fill(dt);

				if (dt.Rows.Count != 1)
					dt.Clear();
			}
			catch (Exception) { }
			return dt;
		}


		void V3CS_RefreshDogovorKurator()
		{
			StringWriter w = new StringWriter();
			RenderDogovorKurator(w);
			JS.Write("document.getElementById('divKurator').innerHTML={0};", AddJSArg(w.ToString()));
		}
		protected void RenderDogovorKurator(TextWriter w)
		{
			if (akt._Dogovor.Length == 0 || akt.Dogovor.Unavailable || akt.Dogovor.DataUnavailable)
				return;
			if (akt.Dogovor._Kurator.Length == 0)
				return;
			if (akt.Dogovor.Kurator.Unavailable)
				return;
			w.Write("<nobr>Куратор:");
			RenderEmployee(w, akt.Dogovor.Kurator);
			w.Write("</nobr>");
		}

		void V3CS_RefreshButtonValidateDogovor()
		{
			StringWriter w = new StringWriter();
			RenderButtonValidateDogovor(w);
			JS.Write("document.getElementById('spDogovorValidate').innerHTML={0};", AddJSArg(w.ToString()));
		}
		protected void RenderButtonValidateDogovor(TextWriter w)
		{
			if (!DocEditable || IsPrintVersion || akt._Dogovor.Length == 0)
				return;
			if (akt.Dogovor.Unavailable)
				return;
			if (akt.Dogovor._Positions.Length == 0)
				return;

			w.Write("<a href='#' onclick=\"doSrvCmd('DogovorValidate');\">Привести в соответствие с {0} <img border=0 src='\\styles\\InDoc.gif'></a>", (akt._Prilozhenie.Length > 0) ? "приложением к договору" : "договором");

		}

		protected void RenderKuratorSign(TextWriter w)
		{
			if (akt.New || akt._Dogovor.Length == 0 || akt.Dogovor.Unavailable || akt.Dogovor.DataUnavailable)
			{
				w.Write("");
				return;
			}

			V2.Docs.Doc d = new V2.Docs.Doc(akt._Dogovor);
			if (!d.Type.ChildOf(Kesco.Lib.Web.DocTypes.DocType._Dogovor))
			{
				w.Write("");
				return;
			}

			bool fl = false;
			foreach (V2.Docs.Doc.Sign sign in akt.Signs)
				if (sign._Employee.Equals(akt.Dogovor._Kurator) ||
					sign._Employee4.Equals(akt.Dogovor._Kurator))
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
				_msg += akt.Type.Name;
				_msg += " не подписан куратором договора";
			}
			else
			{
				_msg += akt.Type._NameEng;
				_msg += " is not signed by the curator of the contract";
			}
			w.Write("<font color='red'>{0}</font>", _msg);
		}


		private void V3CS_RefreshSchetPredConfirmData(string _id)
		{
			JS.Write("SchetPredConfirmData(" + _id + ");");
		}
		protected void V3CS_RefreshSchetPredData()
		{
			StringWriter w = new StringWriter();
			RenderSchetPredData(w);
			JS.Write("document.getElementById('SchetPredData').innerHTML={0};", AddJSArg(w.ToString()));

		}

		protected void RenderSchetPredData(TextWriter w)
		{
			RenderBaseDocsHTML(w, akt.SchetPredField);
		}


		protected void V3CS_RefreshSchetPredPrerender()
		{
			StringWriter w = new StringWriter();
			RenderSchetPredPrerender(w);
			JS.Write("document.getElementById('SchetPredPrerender').innerHTML={0};", AddJSArg(w.ToString()));
		}

		protected void RenderSchetPredPrerender(TextWriter w)
		{
			if (!AktValidateBySchetPred())
				w.Write("<font color=red size=1>- данные счета не сооветствуют акту</font>");
			else
				w.Write("");
		}


		protected void V3CS_RefreshPlatezhkiData()
		{
			System.IO.StringWriter w = new System.IO.StringWriter();
			RenderPlatezhkiData(w);
			JS.Write("document.getElementById('PlatezhkiData').innerHTML={0};", AddJSArg(w.ToString()));
		}

		protected void RenderPlatezhkiData(System.IO.TextWriter w)
		{
			RenderBaseDocsHTML(w, akt.PlatezhkiField);
		}


		protected void V3CS_RefreshDistributionData()
		{
			System.IO.StringWriter w = new System.IO.StringWriter();
			RenderDistributionData(w);
			JS.Write("document.getElementById('DistributionData').innerHTML={0};", AddJSArg(w.ToString()));
		}

		protected void RenderDistributionData(System.IO.TextWriter w)
		{
			RenderBaseDocsHTML(w, akt.DistributionField);
		}

		protected void RenderRadioButton(TextWriter w)
		{
			if (!this.IsGuid)
			{
				HtmlTextWriter wr = new HtmlTextWriter(w);

				CheckBox ch = NewCheckBox2(this.SelectedView == 1, "chkShowVagon");
				ch.Enabled = !(SelectedView == 0 && akt.IsPropModified("usls")) && ParentId == 0;
				ch.Text = "Скрыть участки";
				ch.Attributes["onclick"] = "doSrvCmd('ShowResource',this.checked?1:0);";
				ch.RenderControl(wr);
			}
		}

		protected void RenderWarning(TextWriter w)
		{
			if (IsGuid)
			{
				Label l = new Label();
				l.ForeColor = Color.Red;
				l.Text = "Для редактирования позиций, документ сначала необходимо сохранить!</br>";

				HtmlTextWriter wr = new HtmlTextWriter(w);
				l.RenderControl(wr);
			}
		}

		string GetRenderEditableDiv(string _id, string _divId, string _cmdName, string _oldValue, string _nextControlId)
		{
			StringWriter w = new StringWriter();

			w.Write("<div contenteditable=\"true\" id='row{0}'", _divId);
			w.Write(" onpaste=\"event.returnValue=false;\"");
			w.Write(" ondrop=\"event.returnValue=false;\"");
			w.Write(" onbeforedeactivate=updDivDeactivate(this,'{0}','{1}','{2}','{3}');", _id, _divId, _cmdName, _nextControlId);
			w.Write(" onbeforeactivate=updDivActivate(this);");

			if (_nextControlId == akt._nfCostOutNDS || _nextControlId == akt._nfKolichestvo || _nextControlId == akt._nfStavkaNDS ||
			   _nextControlId == akt._nfSummaNDS || _nextControlId == akt._nfSummaOutNDS || _nextControlId == akt._nfVsego)
			{
				w.Write(" onkeydown=updDivKeyDown(this,'{0}','{1}','{2}','row{3}');", _id, _divId, _cmdName, _nextControlId);
			}
			else
			{
				w.Write(" onkeydown=updDivKeyDown(this,'{0}','{1}','{2}','{3}');", _id, _divId, _cmdName, _nextControlId);
			}

			w.Write(" style=\"padding-right:2px; background-color:white; border='1px' \"");
			w.Write("align=\"right\"");
			w.Write(">");
			w.Write("{0}</div>", _oldValue);

			return w.ToString();
		}


		void V3CS_RefreshItogo()
		{
			StringWriter w = new StringWriter();
			//RenderItogo(w);
			JS.Write("if (document.getElementById('divItogo')) document.getElementById('divItogo').innerHTML={0};", AddJSArg(w.ToString()));
		}

		void RenderVkl3()
		{
			StringWriter w = new StringWriter();

			RenderWarning(w);
			RenderUsls(w, "0", "0", "0");
			JS.Write("document.getElementById('Usls').innerHTML={0};", AddJSArg(w.ToString()));

			SetPagerVisible(true);
		}


		protected void RenderCorrectingSequel(System.IO.TextWriter w)
		{
			if (akt.IsCorrected)
			{
				w.Write(MSG_CorrectedWith);
				RenderLinkDoc(w, akt._CorrectingSequelDoc);
				w.Write(IsRusLocal ? akt.CorrectingSequelDoc.FullName : akt.CorrectingSequelDoc.FullNameEng);
				RenderLinkEnd(w);
			}
		}

		#endregion

		#region Postitons
		void CopyPositionUsl(string copyId)
		{
			string _sl = "";
			V2.Docs.USL.FactUsl slCopy = new V2.Docs.USL.FactUsl(copyId);
			if (slCopy == null)
			{
				V3CS_Alert("Ошибка копирования!\nНе удалось получить данные для копирования.");
				return;
			}

			_sl = Kesco.Lib.Web.Entities.Entity.GetNewID();
			V2.Docs.USL.FactUsl sl = new V2.Docs.USL.FactUsl(_sl);
			sl.LongLiver = true;
			sl._Document = akt._ID;
			sl._Agent1 = "0";
			sl._Agent2 = "0";
			sl._Resource = slCopy._Resource;
			sl._ResourceRus = slCopy._ResourceRus;
			sl._ResourceLat = slCopy._ResourceLat;
			sl._Kolichestvo = slCopy._Kolichestvo;
			sl._Unit = slCopy._Unit;
			sl._CostOutNDS = slCopy._CostOutNDS;
			sl._StavkaNDS = slCopy._StavkaNDS;
			sl._SummaNDS = slCopy._SummaNDS;
			sl._SummaOutNDS = slCopy._SummaOutNDS;
			sl._Vsego = slCopy._Vsego;
			sl._Order = "";

			NewRow(sl);

			//EditPosition(_sl,null);
		}
		void MovePosition(string current, string direction)
		{
			StringCollection col;

			col = Kesco.Lib.Web.ConvertExtention.Convert.Str2Collection(akt._Usls);

			int i = col.IndexOf(current);
			col.Remove(current);

			if (direction.Equals("1"))
			{
				i++;
				if (i > col.Count)
					i = col.Count;
			}
			else
			{
				i = i - 1;
				if (i < 0)
					i = 0;
			}
			col.Insert(i, current);

			akt._Usls = Kesco.Lib.Web.ConvertExtention.Convert.Collection2Str(col);
			V3CS_RefreshUsls();
		}


		DataTable GetOstatki(string ispolnitelId)
		{
			DataTable ost = new DataTable();

			if (ispolnitelId.Length != 0)
			{
				SqlDataAdapter da = new SqlDataAdapter("sp_ОстаткиДляНабораУслуг", Kesco.Lib.Web.DataObjectModel.Env.Docs.ConnectionString);
				da.SelectCommand.CommandType = CommandType.StoredProcedure;
				da.SelectCommand.Parameters.Add("@КодВалюты", Currency.Value);
				da.SelectCommand.Parameters.Add("@КодЛицаЗаказчика", ispolnitelId);
				da.SelectCommand.Parameters.Add("@ВключатьУслугиЗаПредыдущийПериод", 1);
				da.SelectCommand.Parameters.Add("@Дата", DocDate.Value);
				da.Fill(ost);

				ost.Columns.Add("ДоступноеКоличество", typeof(decimal), "IIF(ТипПодписи=1,ФактКоличество,РасчетКоличество)");
				ost.Columns.Add("ДоступнаяСумма", typeof(decimal), "IIF(ТипПодписи=1,ФактСумма,РасчетСумма)");

				foreach (DataRow row in ost.Rows)
				{
					if (!System.Convert.IsDBNull(row["КодУчасткаОтправкиВагона"]))
					{
						DataRow rowDelivery = dataActUSL.FindDelivery((int)row["КодУчасткаОтправкиВагона"]);
						if (rowDelivery != null)
						{
							rowDelivery["КоличествоОстатки"] = row["ДоступноеКоличество"];
						}
					}
				}
				dataActUSL.DeliveryTemp.AcceptChanges();
				SaveDataActUSL();
			}
			return ost;
		}
		bool CheckBeforeEditPosition()
		{
			Hashtable ht = new Hashtable();
			CheckRequiredData(ht);
			CheckPositionBeforeSave(ht);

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

		#endregion

		#region FillByDocId
		void FillAktByDogovor()
		{
			StringCollection linkDocs = Kesco.Lib.Web.ConvertExtention.Convert.Str2Collection(akt._GetBaseDocs(""));

			string _dogovor = "";
			int d = 0;
			string _prilozhenie = "";
			int p = 0;
			foreach (string _bd in linkDocs)
			{
				V2.Docs.Doc bd = new V2.Docs.Doc(_bd);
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
				akt._Dogovor = _dogovor;
				Dogovor_InfoSet();
			}
			if (p == 1)
			{
				akt._Prilozhenie = _prilozhenie;
				Prilozhenie_InfoSet();
			}


			if (akt._Dogovor.Length == 0 && akt._Prilozhenie.Length == 0)
			{
				if (docdir != DocDirs.Undefined && _currentperson.Length > 0)
				{
					if (docdir == DocDirs.In)
					{

						akt._Zakazchik = _currentperson;
						Zakazchik_InfoClear();
						Zakazchik_InfoSet();
					}
					else
					{
						akt._Ispolnitel = _currentperson;
						Ispolnitel_InfoClear();
						Ispolnitel_InfoSet();
					}

				}
			}
		}

		void FillAktBy_RWKvitanciya(string docId)
		{

			RWKvitanciya shp = new RWKvitanciya(docId);
			if (shp.Unavailable || shp.DataUnavailable)
				return;

			akt._Date = akt._DateProvodki = shp._Date;
			akt._Zakazchik = shp._Person;

			akt._Dogovor = shp._Dogovor;
			akt._Prilozhenie = shp._Prilozhenie;
			Dogovor_InfoSet();

			akt._GOPerson = shp._GOPerson;
			akt._GOPersonData = shp._GOPersonData;
			akt._GOPersonNote = shp._GOPersonNote;
			akt._GOPersonWesel = shp._GOPersonWesel;

			akt._GPPerson = shp._GPPerson;
			akt._GPPersonData = shp._GPPersonData;
			akt._GPPersonNote = shp._GPPersonNote;
			akt._GPPersonWesel = shp._GPPersonWesel;

			akt._Primechanie = shp._Primechanie;

			ShowDetails_Required("3");
			ShowDetails_Required("4");
		}


		private void FillAktBy_SchetPredoplataExistsEF(V2.Docs.SCH.Predoplata sch)
		{
			akt._Ispolnitel = sch._Prodavets;
			akt._IspolnitelBS = sch._ProdavetsRSSklad;
			SetDocSigners();

			akt._Zakazchik = sch._Pokupatel;
			akt._Currency = sch._Currency;

			if (sch._Dogovor.Length > 0)
			{
				akt._Dogovor = sch._Dogovor;
				akt._Prilozhenie = sch._Prilozhenie;
				Dogovor_InfoSet();
				SchetPred_InfoSet(sch._ID, 0);
			}
			else
			{
				akt._Dogovor = sch._ID;
				RemoveSchetBaseDoc(sch._ID);
			}


			string _sl = "";
			V2.Docs.USL.FactUsl sl = null;
			V2.Docs.SCH.Predoplata.Position pos = null;
			StringCollection colAKT = new StringCollection();
			StringCollection colSCH = Kesco.Lib.Web.ConvertExtention.Convert.Str2Collection(sch._Positions);


			for (int i = 0; i < colSCH.Count; i++)
			{
				pos = new V2.Docs.SCH.Predoplata.Position(colSCH[i]);

				if (!pos.Resource.ChildOf("3"))
					continue;

				_sl = Kesco.Lib.Web.Entities.Entity.GetNewID();
				sl = new V2.Docs.USL.FactUsl(_sl);
				sl.LongLiver = true;
				sl._Document = akt._ID;
				sl._Agent1 = "0";
				sl._Agent2 = "0";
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

				colAKT.Add(sl._ID);
			}

			akt._Usls = Kesco.Lib.Web.ConvertExtention.Convert.Collection2Str(colAKT);
			SelectedView = 0;
			V3CS_RefreshUsls();
		}

		private void FillAktBy_SchetPredoplataNotExistsEF(V2.Docs.SCH.Predoplata sch)
		{
			DataTable dtDogs = new DataTable();
			var types = sch.Type.GetAllDogovoraTypes();
			sch.LoadBaseDocs(types, "", dtDogs);
			if (dtDogs.Rows.Count == 1)
			{
				akt._Date = sch._Date;
				akt._DateProvodki = sch._Date;
				akt._Dogovor = dtDogs.Rows[0]["КодДокумента"].ToString();
				Dogovor_InfoSet();

				if (!akt.Dogovor.Unavailable && !akt.Dogovor.DataUnavailable && akt.Dogovor._Positions.Length > 0)
				{
					SelectedView = 0;
					DogovorValidate_FillPostions(akt.Dogovor.Positions);

				}
			}
		}

		void FillAktBy_SchetPredoplata(string docId)
		{
			V2.Docs.SCH.Predoplata sch = new V2.Docs.SCH.Predoplata(docId);
			if (sch.Unavailable)
				return;

			if (!sch.DataUnavailable)
				FillAktBy_SchetPredoplataExistsEF(sch);
			else
				FillAktBy_SchetPredoplataNotExistsEF(sch);

		}

		void RemoveSchetBaseDoc(string docId)
		{
			StringCollection col = Kesco.Lib.Web.ConvertExtention.Convert.Str2Collection(akt._SchetPred);

			if (col.Contains(docId))
			{
				col.Remove(docId);
				akt.RemoveBaseDoc(docId, akt.SchetPredField._ID);
			}

			akt._SchetPred = Kesco.Lib.Web.ConvertExtention.Convert.Collection2Str(col);
			V3CS_RefreshSchetPredData();
			V3CS_RefreshSchetPredPrerender();
		}

		private bool AktValidateBySchetPred()
		{
			return AktValidateBySchetPred(0);
		}
		private bool AktValidateBySchetPred(int inx)
		{
			StringCollection col = Kesco.Lib.Web.ConvertExtention.Convert.Str2Collection(inx == 0 ? akt._SchetPred : akt._Dogovor);
			if (col.Count == 0)
				return true;

			V2.Docs.SCH.Predoplata sch = new V2.Docs.SCH.Predoplata(col[0]);
			if (sch.Unavailable || sch.DataUnavailable)
				return true;

			if (!akt._Currency.Equals(sch._Currency))
				return false;
			if (!akt._Ispolnitel.Equals(sch._Prodavets))
				return false;
			if (!akt._Zakazchik.Equals(sch._Pokupatel))
				return false;

			if (sch._Dogovor.Length > 0)
				if (!akt._Dogovor.Equals(sch._Dogovor))
					return false;

			if (!akt._Prilozhenie.Equals(sch._Prilozhenie))
				return false;

			if (col.Count == 1)
				if (!Kesco.Lib.Web.ConvertExtention.Convert.Decimal2Str(akt.VsegoAll, akt.CurrencyScale * 2).Equals(sch._Money1))
					return false;

			return true;
		}

		void DogovorValidate()
		{
			if (akt._Dogovor.Length == 0)
			{
				JS.Write("alert('Укажите договор!');");
				return;
			}
			if (akt.Dogovor.Unavailable)
			{
				JS.Write("alert('Договор не доступен!');");
				return;
			}
			if (akt._Prilozhenie.Length > 0 && akt.Prilozhenie.Unavailable)
			{
				JS.Write("alert('Приложение не доступно!');");
				return;
			}
			if (akt.Dogovor._Positions.Length == 0)
			{
				JS.Write("alert('У договора нет ни одной позиции!');");
				return;
			}
			if (akt._Prilozhenie.Length > 0 && akt.Prilozhenie._Positions.Length == 0)
			{
				JS.Write("alert('У приложения не ни одной позиции!');");
				return;
			}


			if (akt._Prilozhenie.Length > 0)
				DogovorValidate_FillPostions(akt.Prilozhenie.Positions);
			else
				DogovorValidate_FillPostions(akt.Dogovor.Positions);

		}

		void DogovorValidate_FillPostions(Dogovor.Position[] postions)
		{
			V2.Docs.USL.FactUsl sl = null;
			StringCollection col = new StringCollection();

			foreach (Dogovor.Position p in postions)
			{
				if (p._Resource.Length == 0)
					continue;
				if (p.Resource.Unavailable)
					continue;
				if (!p.Resource.ChildOf("3"))
					continue;

				sl = new V2.Docs.USL.FactUsl(Kesco.Lib.Web.Entities.Entity.GetNewID());
				sl.LongLiver = true;

				sl._Document = akt._ID;
				sl._Agent1 = "0";
				sl._Agent2 = "0";
				sl._Resource = p._Resource;
				sl._ResourceRus = sl.Resource._Name;
				sl._ResourceLat = sl.Resource._NameLat;

				sl._Kolichestvo = p._Kolichestvo.Length == 0 ? "1" : p._Kolichestvo;
				sl._Unit = p._Unit.Length > 0 ? p._Unit : sl.Resource._Unit;

				sl._CostOutNDS = p._Cost.Length > 0 ? p._Cost : "0";
				sl._StavkaNDS = p._RateVAT.Length > 0 ? p._RateVAT : Kesco.Lib.Web.Config.Settings.NDS_ID_DEFAULT;
				sl.Recalc(this, "", "2", "CostOutNDS", "0", 2);
				col.Add(sl._ID);
			}

			akt._Usls = Kesco.Lib.Web.ConvertExtention.Convert.Collection2Str(col);
			V3CS_RefreshUsls();
		}

		#endregion

		#region Usls Area methods
		protected void RenderTableDeliveries(TextWriter w)
		{
			V2.Docs.USL.FactUsl[] usl = akt.Usls;

			Table tbl = new Table();
			TableRow row;

			tbl.CssClass = "grid8";
			tbl.CellPadding = 0;
			tbl.CellSpacing = 0;
			tbl.Width = new Unit("100%");

			if (!IsPrintVersion && DocEditable && !IsGuid && !akt.IsCorrected)
			{
				HTML_TCell cellAgent2 = new HTML_TCell("Агент", false);
				CheckBox chk = NewCheckBox(IsCheckAgent2);
				chk.ToolTip = "Назначить заказчика агентом, всем услугам";
				chk.Enabled = !IsPrintVersion && DocEditable;
				chk.Attributes["onclick"] = "chkAgentAll(this);";

				cellAgent2.Controls.Add(chk);

				row = this.AddNewRow(
					new HTML_TCell("Отправка вагона", false),
					new HTML_TCell("Услуга", false),
					new HTML_TCell("Кол-во", false),
					new HTML_TCell("Ед", false),
					new HTML_TCell("Цена за единицу", false),
					new HTML_TCell("Сумма без НДС", false),
					new HTML_TCell("%", false),
					new HTML_TCell("Цена с НДС", false),
					new HTML_TCell("Сумма НДС", false),
					new HTML_TCell("Всего", false),
					cellAgent2,
					new HTML_TCell("п/п", false));

				row.Cells.AddAt(0, new HTML_TCell(GetAddImage("imgNewRow", "NewRow", true), false));
				row.Cells[0].Width = new Unit("3%");
				row.Cells[0].ToolTip = "Добавить услугу";

				row.Cells[1].Width = new Unit("10%");
				row.Cells[2].Width = new Unit("30%");
				row.Cells[3].Width = new Unit("5%");
				row.Cells[4].Width = new Unit("5%");
				row.Cells[5].Width = new Unit("5%");
				row.Cells[6].Width = new Unit("5%");
				row.Cells[7].Width = new Unit("5%");
				row.Cells[8].Width = new Unit("5%");
				row.Cells[9].Width = new Unit("5%");
				row.Cells[10].Width = new Unit("5%");
				row.Cells[11].Width = new Unit("2%");
				row.Cells[12].Width = new Unit("2%");
			}
			else
			{
				row = this.AddNewRow(
					new HTML_TCell("Отправка вагона", false),
					new HTML_TCell("Услуга", false),
					new HTML_TCell("Кол-во", false),
					new HTML_TCell("Ед", false),
					new HTML_TCell("Цена за единицу", false),
					new HTML_TCell("Сумма без НДС", false),
					new HTML_TCell("%", false),
					new HTML_TCell("Цена с НДС", false),
					new HTML_TCell("Сумма НДС", false),
					new HTML_TCell("Всего", false),
					new HTML_TCell("", false));

				row.Cells[0].Width = new Unit("10%");
				row.Cells[1].Width = new Unit("30%");
				row.Cells[2].Width = new Unit("5%");
				row.Cells[3].Width = new Unit("5%");
				row.Cells[4].Width = new Unit("5%");
				row.Cells[5].Width = new Unit("5%");
				row.Cells[6].Width = new Unit("5%");
				row.Cells[7].Width = new Unit("5%");
				row.Cells[8].Width = new Unit("5%");
				row.Cells[9].Width = new Unit("5%");
				row.Cells[10].Width = new Unit("2%");
			}

			row.CssClass = "gridHeader";
			tbl.Rows.Add(row);

			Pager.MaxPageNumber = (usl.Length / Pager.RowsPerPage) + ((usl.Length % Pager.RowsPerPage) == 0 ? 0 : 1);
			Pager.SetDisabled(false);

			DataTable ispNabors = ShowIspUsl ? akt.GetNaborsIsp() : new DataTable();
			DataTable zakNabors = ShowZakUsl ? akt.GetNaborsZak() : new DataTable();

			int pg = Pager.RowsPerPage;
			for (int i = Pager.RowsPerPage * (Pager.CurrentPageNumber - 1); (i < usl.Length) && pg != 0; i++, pg--)
			{
				V2.Docs.USL.FactUsl pos = usl[i];

				pos.LongLiver = true;
				if (pos._ID.Equals(CurrentRow))
				{
					row = RenderDynamicRow(pos);

					tbl.Rows.Add(row);

					//РесурсРус контрол
					row = new TableRow();
					row.Cells.Add(new TableCell());
					row.Cells[0].Style["border-bottom"] = "none";
					tbl.Rows.Add(row);

					row.Cells.Add(new TableCell());

					row.Cells.Add(new TableCell());
					ResourceRus.ReadOnly = pos._Agent1.Equals("1");
					row.Cells[2].Text = "<div style='float:left'>Рус:</div>" + "<div style='float:left'>" + ResourceRus.GetContent() + "</div>";
					tbl.Rows.Add(row);

					row.Cells.Add(new TableCell());
					row.Cells[3].ColumnSpan = 10;
					tbl.Rows.Add(row);

					//РесурсЛат контрол
					row = new TableRow();
					row.Cells.Add(new TableCell());

					row.Cells.Add(new TableCell());

					row.Cells.Add(new TableCell());
					ResourceLat.ReadOnly = pos._Agent1.Equals("1");
					row.Cells[2].Text = "<div style='float:left'>Лат:</div>" + "<div style='float:left'>" + ResourceLat.GetContent() + "</div>";

					row.Cells.Add(new TableCell());
					row.Cells[3].ColumnSpan = 10;
					tbl.Rows.Add(row);
				}
				else
				{
					if (pos._Resource.Length > 0)
					{
						row = RenderStaticRow(pos, true);
					}
				}

				tbl.Rows.Add(row);

				IspAgentRowAdd(tbl, pos._ID, ispNabors);

				ZakAgentRowAdd(tbl, pos._ID, zakNabors);
			}

			HtmlTextWriter wr = new HtmlTextWriter(w);
			tbl.RenderControl(wr);
		}
		protected TableRow RenderStaticRow(V2.Docs.USL.FactUsl pos, bool showVagon)
		{
			TableRow row = new TableRow();
			TableCell cell = new TableCell();

			if (!IsPrintVersion && DocEditable && !IsGuid && !akt.IsCorrected)
			{
				ImageButton btnImage = new ImageButton();
				btnImage.Attributes["onclick"] = string.Format("doSrvCmd('CopyPositionUsl','{0}');", pos._ID);
				btnImage.ImageUrl = "/styles/copy.gif";
				btnImage.Style.Add("cursor", "hand");
				btnImage.ToolTip = "Копировать позицию документа";
				cell.Controls.Add(btnImage);
				cell.HorizontalAlign = HorizontalAlign.Center;
				row.Cells.Add(cell);

				btnImage = new ImageButton();
				btnImage.Attributes["onclick"] = string.Format("if(confirm('Удалить услугу из документа?')) doSrvCmd('DelRow','{0}');", pos._ID);
				btnImage.ImageUrl = "/styles/delete.gif";
				btnImage.Style.Add("cursor", "hand");
				btnImage.ToolTip = "Удалить позицию документа";
				cell.Controls.Add(btnImage);
				cell.HorizontalAlign = HorizontalAlign.Center;
				row.Cells.Add(cell);

				btnImage = new ImageButton();
				btnImage.Attributes["onclick"] = string.Format("doSrvCmd('EditPosDelivery','{0}');", pos._ID);
				btnImage.ImageUrl = "/styles/edit.gif";
				btnImage.Style.Add("cursor", "hand");
				btnImage.ToolTip = "Редактировать позицию документа";
				cell.Controls.Add(btnImage);
				cell.HorizontalAlign = HorizontalAlign.Center;
				row.Cells.Add(cell);
			}

			StringWriter srIsp = new StringWriter();
			HtmlTextWriter wr = new HtmlTextWriter(srIsp);
			Image btnImageIsp = new Image();
			btnImageIsp.ImageUrl = "/styles/FlagGreen.gif";
			btnImageIsp.ToolTip = "Исполнитель - агент";
			btnImageIsp.RenderControl(wr);

			StringWriter srZak = new StringWriter();
			wr = new HtmlTextWriter(srZak);
			Image btnImageZak = new Image();
			btnImageZak.ImageUrl = "/styles/FlagOrange.gif";
			btnImageZak.ToolTip = "Заказчик - агент";
			btnImageZak.RenderControl(wr);

			StringWriter sw = new StringWriter();
			if (showVagon)
			{
				//Отправка
				cell = new TableCell();

				if (pos._Delivery.Length > 0)
				{
					HtmlTextWriter dwr = new HtmlTextWriter(sw);
					if (pos._DeliveryID == "")
					{
						V2.Docs.Deliveries.DeliveryPosition deliveryPos = new V2.Docs.Deliveries.DeliveryPosition(pos._Delivery);
						pos._NumVagon = deliveryPos._NumVagon;
						if (deliveryPos._DeliveryId.Length > 0)
						{
							pos._DeliveryID = deliveryPos._DeliveryId;
							pos._DeliveryVagon = deliveryPos.Delivery._Delivery;
						}
					}

					this.RenderLinkDelivery(dwr, pos._DeliveryID);
					dwr.Write(pos._NumVagon);
					this.RenderLinkEnd(dwr);
				}
				cell.Wrap = false;
				cell.Text = sw.ToString();
				cell.ToolTip = pos._DeliveryVagon;
				row.Cells.Add(cell);
			}

			//Ресурс
			sw = new StringWriter();
			RenderLinkResource(sw, pos._Resource);
			sw.Write(pos._ResourceRus);
			RenderLinkEnd(sw);

			cell = new TableCell();
			cell.Text = (pos._IsRecalc.Equals("1") ? srZak.ToString() : "") + (pos._Agent1.Equals("1") ? srIsp.ToString() : "") + sw.ToString();
			row.Cells.Add(cell);

			//Количество
			cell = new TableCell();
			int scaleKol = !pos.Unavailable && pos._Resource.Length > 0 ? pos.Resource.GetScale4Unit(pos._Unit, 0) : 3;
			cell.Text = Kesco.Lib.Web.ConvertExtention.Convert.Str2Decimal(pos._Kolichestvo).ToString("N" + scaleKol.ToString());
			cell.Wrap = false;
			cell.HorizontalAlign = HorizontalAlign.Right;
			row.Cells.Add(cell);

			//Ед. изм
			cell = new TableCell();
			cell.Text = pos._Unit.Length > 0 ? HttpUtility.HtmlEncode(pos.Unit._SymbolRus) : "";
			cell.Wrap = false;
			cell.HorizontalAlign = HorizontalAlign.Center;
			row.Cells.Add(cell);

			//Цена за единицу
			cell = new TableCell();
			cell.Text = pos._CostOutNDS.Length > 0 ? GetDecimalString(Kesco.Lib.Web.ConvertExtention.Convert.Str2Decimal(pos._CostOutNDS), 2) : "";
			cell.Wrap = false;
			cell.HorizontalAlign = HorizontalAlign.Right;
			row.Cells.Add(cell);

			//Сумма без НДС
			cell = new TableCell();
			cell.Text = pos._SummaOutNDS.Length > 0 ? GetDecimalString(Kesco.Lib.Web.ConvertExtention.Convert.Str2Decimal(pos._SummaOutNDS), 2) : "";
			cell.Wrap = false;
			cell.HorizontalAlign = HorizontalAlign.Right;
			row.Cells.Add(cell);

			//%
			cell = new TableCell();
			if (pos._StavkaNDS.Length > 0)
			{
				StavkaNds snds = new StavkaNds(pos._StavkaNDS);
				cell.Text = !snds.Unavailable ? snds._Name : "0 %";
								
				var validatFrom = Kesco.Lib.Web.ConvertExtention.Convert.Str2DateTime(snds._ValidAtFrom);
				var validatTo = Kesco.Lib.Web.ConvertExtention.Convert.Str2DateTime(snds._ValidAtTo);

				var docDate = doc._Date.Length > 0 ? doc.Date : DateTime.Today;

				if (!(validatFrom <= docDate && validatTo > docDate))					
				{
					cell.ForeColor = Color.Red;
					cell.ToolTip = MSG_NDS_ValidAt;
				}

			}
			else
			{
				StavkaNds snds = new StavkaNds("2");
				cell.Text = !snds.Unavailable ? snds._Name : "0 %";
			}


			cell.Wrap = false;
			cell.HorizontalAlign = HorizontalAlign.Center;
			row.Cells.Add(cell);

			//Цена с НДС
			cell = new TableCell();
			if (pos._StavkaNDS.Length > 0 && !pos.StavkaNDS.Unavailable)
			{
				StringWriter wr1 = new StringWriter();
				RenderNumber(wr1, Kesco.Lib.Web.ConvertExtention.Convert.Decimal2Str(Kesco.Lib.Web.ConvertExtention.Convert.Str2Decimal(pos._Vsego) / Kesco.Lib.Web.ConvertExtention.Convert.Str2Decimal(pos._Kolichestvo), akt.CurrencyScale), akt.CurrencyScale, "&nbsp;");
				cell.Text = wr1.ToString();
				cell.Wrap = false;
			}
			cell.HorizontalAlign = HorizontalAlign.Right;
			row.Cells.Add(cell);

			//Сумма НДС
			cell = new TableCell();
			cell.Text = pos._SummaNDS.Length > 0 ? GetDecimalString(Kesco.Lib.Web.ConvertExtention.Convert.Str2Decimal(pos._SummaNDS), 2) : "";
			cell.Wrap = false;
			cell.HorizontalAlign = HorizontalAlign.Right;
			row.Cells.Add(cell);

			//Всего
			cell = new TableCell();
			cell.Text = pos._Vsego.Length > 0 ? GetDecimalString(Kesco.Lib.Web.ConvertExtention.Convert.Str2Decimal(pos._Vsego), 2) : "";
			if (pos.Vsego == 0m)
			{
				cell.ForeColor = Color.Red;
				cell.ToolTip = "Позиция не может быть перевыставлена так как сумма равна 0";
			}
			cell.Wrap = false;
			cell.HorizontalAlign = HorizontalAlign.Right;
			row.Cells.Add(cell);

			if (DocEditable && !IsPrintVersion && !IsGuid && !akt.IsCorrected)
			{
				//Заказчик Агент
				cell = new TableCell();

				CheckBox chk = NewCheckBox2(pos._Agent2.Equals("1") && pos.SummaOutNDS > 0m && pos.Vsego > 0m, "chk" + pos._ID);
				//chk.Attributes["onclick"] = string.Format("doSrvCmd('CheckAgent2',{0},this.checked?1:0)",pos.ID);
				chk.Attributes["onclick"] = string.Format("chkAgent(this,{0})", pos.ID);
				chk.Enabled = !IsPrintVersion && DocEditable && pos.SummaOutNDS > 0m && pos.Vsego > 0m;
				chk.ToolTip = "Заказчик по данной услуге является агентом";
				cell.Controls.Add(chk);
				cell.HorizontalAlign = HorizontalAlign.Center;
				row.Cells.Add(cell);

				if (showVagon)
				{
					//Порядок
					cell = new TableCell();

					ImageButton btnImage;

					btnImage = new ImageButton();
					btnImage.Attributes["onclick"] = string.Format("doSrvCmd('MovePos','{0}','-1','2');", pos._ID);
					btnImage.ImageUrl = "/styles/ScrollUpEnabled.gif";
					btnImage.Style.Add("cursor", "hand");
					cell.Controls.Add(btnImage);
					cell.HorizontalAlign = HorizontalAlign.Center;
					row.Cells.Add(cell);

					btnImage = new ImageButton();
					btnImage.Attributes["onclick"] = string.Format("doSrvCmd('MovePos','{0}','1','2');", pos._ID);
					btnImage.ImageUrl = "/styles/ScrollDownEnabled.gif";
					btnImage.Style.Add("cursor", "hand");
					cell.Controls.Add(btnImage);
					cell.HorizontalAlign = HorizontalAlign.Center;
					row.Cells.Add(cell);
				}

				row.Cells.Add(cell);
			}
			else
			{
				cell = new TableCell();

				CheckBox chk = NewCheckBox2(pos._Agent2.Equals("1") && pos.SummaOutNDS > 0m && pos.Vsego > 0m, "chk" + pos._ID);
				chk.Enabled = !IsPrintVersion && DocEditable && pos.SummaOutNDS > 0m && pos.Vsego > 0m && !akt.IsCorrected;
				chk.ToolTip = "Заказчик по данной услуге является агентом";
				cell.Controls.Add(chk);
				cell.HorizontalAlign = HorizontalAlign.Center;
				row.Cells.Add(cell);
			}

			return row;
		}


		protected TableRow RenderDynamicRow(V2.Docs.USL.FactUsl pos)
		{
			TableRow tblRow = new TableRow();
			TableCell cell;

			if (!IsPrintVersion && DocEditable && !IsGuid && !akt.IsCorrected)
			{
				cell = new TableCell();
				cell.Style["border-bottom"] = "none";
				cell.Width = new Unit("40px");

				ImageButton btnIamge = new ImageButton();
				btnIamge.Attributes["onclick"] = string.Format("doSrvCmd('ApplyPos','{0}');", pos._ID);
				btnIamge.ImageUrl = "/styles/Save.gif";
				btnIamge.Style.Add("cursor", "hand");
				cell.Controls.Add(btnIamge);

				btnIamge = new ImageButton();
				btnIamge.Attributes["onclick"] = string.Format("doSrvCmd('CancelPos','{0}');", pos._ID);
				btnIamge.ImageUrl = "/styles/cancel.gif";
				btnIamge.Style.Add("cursor", "hand");
				cell.Controls.Add(btnIamge);

				tblRow.Cells.Add(cell);
			}

			//Отправка
			cell = new TableCell();
			Delivery.ReadOnly = pos._Agent1.Equals("1");
			cell.Text = string.Format("<span ID={1}>{0}</span>", Delivery.GetContent(), Delivery.ID);
			tblRow.Cells.Add(cell);

			//Ресурс
			cell = new TableCell();
			Resource.ReadOnly = pos._Agent1.Equals("1");
			cell.Text = Resource.GetRenderContent();
			tblRow.Cells.Add(cell);

			//Количество
			cell = new TableCell();
			if (pos._Agent1.Equals("1"))
			{
				int scaleKol = !pos.Unavailable && pos._Resource.Length > 0 ? pos.Resource.GetScale4Unit(pos._Unit, 0) : 0;
				cell.Text = Kesco.Lib.Web.ConvertExtention.Convert.Str2Decimal(pos._Kolichestvo).ToString("N" + scaleKol.ToString());
				cell.HorizontalAlign = HorizontalAlign.Right;
			}
			else
			{
				cell.Text = GetRenderEditableDiv(pos._ID, akt._nfKolichestvo, "UpdDivDelivery", pos._Kolichestvo,
					pos._Unit.Length == 0 ? "UnitInp" : akt._nfCostOutNDS);
			}
			tblRow.Cells.Add(cell);

			//Ед. изм
			cell = new TableCell();
			Unit.ReadOnly = pos._Agent1.Equals("1");
			cell.Text = string.Format("<span ID={1}>{0}</span>", Unit.GetContent(), Unit.ID);
			tblRow.Cells.Add(cell);

			//Цена за единицу
			cell = new TableCell();
			if (pos._Agent1.Equals("1"))
			{
				cell.Text = pos._CostOutNDS.Length > 0 ? GetDecimalString(Kesco.Lib.Web.ConvertExtention.Convert.Str2Decimal(pos._CostOutNDS), 2) : "";
				cell.HorizontalAlign = HorizontalAlign.Right;
			}
			else
			{
				cell.Text = GetRenderEditableDiv(pos._ID, akt._nfCostOutNDS, "UpdDivDelivery", pos._CostOutNDS, akt._nfSummaOutNDS);
			}
			tblRow.Cells.Add(cell);

			//Сумма без НДС
			cell = new TableCell();
			if (pos._Agent1.Equals("1"))
			{
				cell.Text = pos._SummaOutNDS.Length > 0 ? GetDecimalString(Kesco.Lib.Web.ConvertExtention.Convert.Str2Decimal(pos._SummaOutNDS), 2) : "";
				cell.HorizontalAlign = HorizontalAlign.Right;
			}
			else
			{
				cell.Text = GetRenderEditableDiv(pos._ID, akt._nfSummaOutNDS, "UpdDivDelivery", pos._SummaOutNDS, "PercentInp");
			}
			tblRow.Cells.Add(cell);

			//%
			cell = new TableCell();
			Percent.ReadOnly = pos._Agent1.Equals("1");
			cell.Text = string.Format("<span ID={1}>{0}</span>", Percent.GetContent(), pos._StavkaNDS, "imgNewRow");
			cell.HorizontalAlign = HorizontalAlign.Center;
			tblRow.Cells.Add(cell);

			//Цена с НДС
			cell = new TableCell();
			if (pos._StavkaNDS.Length > 0 && !pos.StavkaNDS.Unavailable)
			{
				StringWriter wr = new StringWriter();
				RenderNumber(wr, Kesco.Lib.Web.ConvertExtention.Convert.Decimal2Str(Kesco.Lib.Web.ConvertExtention.Convert.Str2Decimal(pos._Vsego) / Kesco.Lib.Web.ConvertExtention.Convert.Str2Decimal(pos._Kolichestvo), akt.CurrencyScale), akt.CurrencyScale, "&nbsp;");
				cell.Text = "<div id='rowPriceNDS'>" + wr.ToString() + "</div>";
			}
			cell.HorizontalAlign = HorizontalAlign.Right;
			tblRow.Cells.Add(cell);

			//Сумма НДС
			cell = new TableCell();
			cell.Text = GetRenderEditableDiv(pos._ID, akt._nfSummaNDS, "UpdDivDelivery", pos._SummaNDS, akt._nfVsego);
			cell.HorizontalAlign = HorizontalAlign.Center;
			tblRow.Cells.Add(cell);

			//Всего
			cell = new TableCell();
			cell.Text = GetRenderEditableDiv(pos._ID, akt._nfVsego, "UpdDivDelivery", pos._Vsego, pos._Agent1.Equals("1") ? akt._nfVsego : "ResourceRusInp");
			cell.HorizontalAlign = HorizontalAlign.Center;
			tblRow.Cells.Add(cell);

			//Пустые ячейки
			tblRow.Cells.Add(new TableCell());
			tblRow.Cells.Add(new TableCell());

			return tblRow;
		}


		protected void RenderTableGroup(TextWriter w)
		{
			DataTable usl = V2.Docs.AKTS.AktUsl.GetUslsGroup(akt._ID);

			if (CurrentRow.Length == 0 && Pager.RowsPerPage > 0 && usl.Rows.Count > 0)
			{
				if (usl.Rows.Count <= (Pager.CurrentPageNumber - 1) * Pager.RowsPerPage)
				{
					Pager.CurrentPageNumber = 1;
				}
			}
			Table tbl = new Table();
			TableRow row;

			tbl.CssClass = "grid8";
			tbl.CellPadding = 0;
			tbl.CellSpacing = 0;
			tbl.Width = new Unit("100%");

			if (!IsPrintVersion && DocEditable && !IsGuid && !akt.IsCorrected)
			{
				HTML_TCell cellAgent2 = new HTML_TCell("Агент", false);
				CheckBox chk = NewCheckBox(IsCheckAgent2);
				chk.ToolTip = "Назначить заказчика агентом, всем услугам";
				chk.Enabled = !IsPrintVersion && DocEditable;
				chk.Attributes["onclick"] = "chkAgentAll(this);";
				cellAgent2.Controls.Add(chk);

				row = this.AddNewRow(
					new HTML_TCell("Услуга", false),
					new HTML_TCell("Кол-во", false),
					new HTML_TCell("Ед", false),
					new HTML_TCell("Цена за единицу", false),
					new HTML_TCell("Сумма без НДС", false),
					new HTML_TCell("%", false),
					new HTML_TCell("Цена с НДС", false),
					new HTML_TCell("Сумма НДС", false),
					new HTML_TCell("Всего", false),
					cellAgent2);

				row.Cells.AddAt(0, new HTML_TCell(GetAddImage("imgNewRow", "NewRow", true), false));
				row.Cells[0].Width = new Unit("3%");
				row.Cells[0].ToolTip = "Добавить услугу";

				row.Cells[1].Width = new Unit("30%");
				row.Cells[2].Width = new Unit("5%");
				row.Cells[3].Width = new Unit("5%");
				row.Cells[4].Width = new Unit("5%");
				row.Cells[5].Width = new Unit("5%");
				row.Cells[6].Width = new Unit("5%");
				row.Cells[7].Width = new Unit("5%");
				row.Cells[8].Width = new Unit("5%");
				row.Cells[9].Width = new Unit("5%");
				row.Cells[10].Width = new Unit("2%");
			}
			else
			{
				row = this.AddNewRow(
					new HTML_TCell("Услуга", false),
					new HTML_TCell("Кол-во", false),
					new HTML_TCell("Ед", false),
					new HTML_TCell("Цена за единицу", false),
					new HTML_TCell("Сумма без НДС", false),
					new HTML_TCell("%", false),
					new HTML_TCell("Цена с НДС", false),
					new HTML_TCell("Сумма НДС", false),
					new HTML_TCell("Всего", false),
					new HTML_TCell("", false));

				row.Cells[0].Width = new Unit("30%");
				row.Cells[1].Width = new Unit("5%");
				row.Cells[2].Width = new Unit("5%");
				row.Cells[3].Width = new Unit("5%");
				row.Cells[4].Width = new Unit("5%");
				row.Cells[5].Width = new Unit("5%");
				row.Cells[6].Width = new Unit("5%");
				row.Cells[7].Width = new Unit("5%");
				row.Cells[8].Width = new Unit("5%");
				row.Cells[9].Width = new Unit("2%");
			}

			row.CssClass = "gridHeader";
			tbl.Rows.Add(row);

			Pager.MaxPageNumber = (usl.Rows.Count / Pager.RowsPerPage) + ((usl.Rows.Count % Pager.RowsPerPage) == 0 ? 0 : 1);
			Pager.SetDisabled(false);

			DataTable ispNabors = ShowIspUsl ? akt.GetNaborsIsp() : new DataTable();
			DataTable zakNabors = ShowZakUsl ? akt.GetNaborsZak() : new DataTable();

			int pg = Pager.RowsPerPage;
			for (int i = Pager.RowsPerPage * (Pager.CurrentPageNumber - 1); (i < usl.Rows.Count) && pg != 0; i++)
			{
				if (CurrentRow.Length > 0 && ((int)usl.Rows[i]["КодГруппы"] == int.Parse(CurrentRow)))
				{
					row = RenderDynamicRowResourceGroup(usl.Rows[i]);
					tbl.Rows.Add(row);

					//РесурсРус контрол
					row = new TableRow();
					row.Cells.Add(new TableCell());
					row.Cells[0].Style["border-bottom"] = "none";

					row.Cells.Add(new TableCell());
					ResourceRus.ReadOnly = pos._Agent1.Equals("1");
					row.Cells[1].Text = "<div style='float:left'>Рус:</div>" + "<div style='float:left'>" + ResourceRus.GetContent() + "</div>";
					tbl.Rows.Add(row);

					row.Cells.Add(new TableCell());
					row.Cells[2].ColumnSpan = 9;
					tbl.Rows.Add(row);

					//РесурсЛат контрол
					row = new TableRow();
					row.Cells.Add(new TableCell());

					row.Cells.Add(new TableCell());
					ResourceLat.ReadOnly = pos._Agent1.Equals("1");
					row.Cells[1].Text = "<div style='float:left'>Лат:</div>" + "<div style='float:left'>" + ResourceLat.GetContent() + "</div>";

					row.Cells.Add(new TableCell());
					row.Cells[2].ColumnSpan = 9;
					tbl.Rows.Add(row);
				}
				else
				{
					if (System.Convert.ToInt32(usl.Rows[i]["Вагон"]) == 1)
					{
						row = RenderStaticRowResourceGroup(usl.Rows[i]);
					}
					else
					{
						V2.Docs.USL.FactUsl fact = new V2.Docs.USL.FactUsl(System.Convert.ToInt32(usl.Rows[i]["КодГруппы"]).ToString());
						row = RenderStaticRow(fact, false);
					}
					tbl.Rows.Add(row);
				}

				if ((int)usl.Rows[i]["Вагон"] == 0)
				{
					IspAgentRowAdd(tbl, usl.Rows[i]["КодГруппы"].ToString(), ispNabors);

					ZakAgentRowAdd(tbl, usl.Rows[i]["КодГруппы"].ToString(), zakNabors);
				}

				pg--;
			}

			if (CurrentRow.Length > 0 && int.Parse(CurrentRow) < 0)//Добавлям в конец таблицы строку для добавления записи
			{
				row = RenderDynamicRowResourceGroup(null);
				tbl.Rows.Add(row);

				//РесурсРус контрол
				row = new TableRow();
				row.Cells.Add(new TableCell());
				row.Cells[0].Style["border-bottom"] = "none";

				row.Cells.Add(new TableCell());
				ResourceRus.ReadOnly = pos._Agent1.Equals("1");
				row.Cells[1].Text = "<div style='float:left'>Рус:</div>" + "<div style='float:left'>" + ResourceRus.GetContent() + "</div>";
				tbl.Rows.Add(row);

				row.Cells.Add(new TableCell());
				row.Cells[2].ColumnSpan = 9;
				tbl.Rows.Add(row);

				//РесурсЛат контрол
				row = new TableRow();
				row.Cells.Add(new TableCell());

				row.Cells.Add(new TableCell());
				ResourceLat.ReadOnly = pos._Agent1.Equals("1");
				row.Cells[1].Text = "<div style='float:left'>Лат:</div>" + "<div style='float:left'>" + ResourceLat.GetContent() + "</div>";

				row.Cells.Add(new TableCell());
				row.Cells[2].ColumnSpan = 9;
				tbl.Rows.Add(row);
			}

			HtmlTextWriter wr = new HtmlTextWriter(w);
			tbl.RenderControl(wr);
		}


		/// <summary>
		/// Рендеринг HTML строки с позициям по отправкам (Вагон == 1). Они сгруппированы по ресурсу.
		/// </summary>
		private TableRow RenderStaticRowResourceGroup(DataRow pos)
		{
			TableRow row = new TableRow();
			TableCell cell;

			string ResourceRus = System.Convert.IsDBNull(pos["РесурсРус"]) ? "" : pos["РесурсРус"].ToString();
			decimal Kolichestvo = System.Convert.IsDBNull(pos["Количество"]) ? 0 : System.Convert.ToDecimal(pos["Количество"]);
			string EI = System.Convert.IsDBNull(pos["ЕдиницаРус"]) ? "" : pos["ЕдиницаРус"].ToString();
			decimal PriceOutNds = System.Convert.IsDBNull(pos["ЦенаБезНДС"]) ? 0 : System.Convert.ToDecimal(pos["ЦенаБезНДС"]);
			string Percent = System.Convert.IsDBNull(pos["СтавкаНдс"]) ? "" : pos["СтавкаНдс"].ToString();
			decimal SumNds = System.Convert.IsDBNull(pos["СуммаНДС"]) ? 0 : System.Convert.ToDecimal(pos["СуммаНДС"]);
			decimal SumOutNds = System.Convert.IsDBNull(pos["СуммаБезНДС"]) ? 0 : System.Convert.ToDecimal(pos["СуммаБезНДС"]);
			decimal Vsego = System.Convert.IsDBNull(pos["Всего"]) ? 0 : System.Convert.ToDecimal(pos["Всего"]);
			decimal PriceNds = System.Convert.IsDBNull(pos["ЦенаНдс"]) ? 0 : System.Convert.ToDecimal(pos["ЦенаНдс"]);

			if (!IsPrintVersion && DocEditable && !IsGuid && this.SelectedView != 2 && !akt.IsCorrected)
			{
				cell = new TableCell();
				cell.Width = new Unit("2%");

				ImageButton btnImage = new ImageButton();
				btnImage.Attributes["onclick"] = @"if(confirm('Перейти в режим редактирования отправок?')) doSrvCmd('ShowResource','0');";
				btnImage.ImageUrl = "/styles/tank.gif";
				btnImage.ToolTip = "Услуги по отправкам";
				btnImage.Style.Add("cursor", "hand");
				cell.Controls.Add(btnImage);
				cell.HorizontalAlign = HorizontalAlign.Center;
				row.Cells.Add(cell);
			}

			StringWriter srIsp = new StringWriter();
			HtmlTextWriter wr = new HtmlTextWriter(srIsp);
			Image btn = new Image();
			btn.ImageUrl = "/styles/FlagGreen.gif";
			btn.ToolTip = "Исполнитель - агент";
			btn.RenderControl(wr);

			StringWriter srZak = new StringWriter();
			wr = new HtmlTextWriter(srZak);
			btn = new Image();
			btn.ImageUrl = "/styles/FlagGreen.gif";
			btn.ToolTip = "Заказчик - агент";
			btn.RenderControl(wr);

			//Ресурс
			cell = new TableCell();
			StringWriter sw = new StringWriter();
			RenderLinkResource(sw, System.Convert.IsDBNull(pos["КодРесурса"]) ? "" : pos["КодРесурса"].ToString());
			sw.Write(ResourceRus);
			RenderLinkEnd(sw);

			cell.Text = sw.ToString();
			row.Cells.Add(cell);

			//Количество
			cell = new TableCell();
			cell.Text = Kolichestvo.ToString("N3");
			cell.Wrap = false;
			cell.HorizontalAlign = HorizontalAlign.Right;
			row.Cells.Add(cell);

			//Ед. изм
			cell = new TableCell();
			cell.Text = EI;
			cell.Wrap = false;
			cell.HorizontalAlign = HorizontalAlign.Center;
			row.Cells.Add(cell);

			//Цена за единицу
			cell = new TableCell();
			cell.Text = GetDecimalString(PriceOutNds, 2);
			cell.Wrap = false;
			cell.HorizontalAlign = HorizontalAlign.Right;
			row.Cells.Add(cell);

			//Сумма без НДС
			cell = new TableCell();
			cell.Text = GetDecimalString(SumOutNds, 2);
			cell.Wrap = false;
			cell.HorizontalAlign = HorizontalAlign.Right;
			row.Cells.Add(cell);

			//%
			cell = new TableCell();
			cell.Text = Percent;
			cell.Wrap = false;
			cell.HorizontalAlign = HorizontalAlign.Center;
			row.Cells.Add(cell);

			//Цена с НДС
			cell = new TableCell();
			if (Percent.Length > 0)
			{
				StringWriter wr1 = new StringWriter();
				RenderNumber(wr1, Kesco.Lib.Web.ConvertExtention.Convert.Decimal2Str(PriceNds, akt.CurrencyScale), akt.CurrencyScale, "&nbsp;");
				cell.Text = wr1.ToString();
				cell.Wrap = false;
			}
			cell.HorizontalAlign = HorizontalAlign.Right;
			row.Cells.Add(cell);

			//Сумма НДС
			cell = new TableCell();
			cell.Text = GetDecimalString(SumNds, akt.CurrencyScale);
			cell.Wrap = false;
			cell.HorizontalAlign = HorizontalAlign.Right;
			row.Cells.Add(cell);

			//Всего
			cell = new TableCell();
			cell.Text = GetDecimalString(Vsego, akt.CurrencyScale);
			cell.Wrap = false;
			cell.HorizontalAlign = HorizontalAlign.Right;
			row.Cells.Add(cell);

			cell = new TableCell();
			row.Cells.Add(cell);

			return row;
		}

		private TableRow RenderDynamicRowResourceGroup(DataRow dataPos)
		{
			V2.Docs.USL.FactUsl pos =
				new V2.Docs.USL.FactUsl(dataPos == null ? CurrentRow : dataPos["КодГруппы"].ToString());

			TableRow tblRow = new TableRow();
			TableCell cell;

			if (!IsPrintVersion && DocEditable && !IsGuid && !akt.IsCorrected)
			{
				cell = new TableCell();
				cell.Style["border-bottom"] = "none";
				cell.Width = new Unit("40px");

				ImageButton btnIamge = new ImageButton();
				btnIamge.Attributes["onclick"] = string.Format("doSrvCmd('ApplyPos','{0}');", pos._ID);
				btnIamge.ImageUrl = "/styles/Save.gif";
				btnIamge.Style.Add("cursor", "hand");
				cell.Controls.Add(btnIamge);

				btnIamge = new ImageButton();
				btnIamge.Attributes["onclick"] = string.Format("doSrvCmd('CancelPos','{0}');", pos._ID);
				btnIamge.ImageUrl = "/styles/cancel.gif";
				btnIamge.Style.Add("cursor", "hand");
				cell.Controls.Add(btnIamge);

				tblRow.Cells.Add(cell);
			}

			//Ресурс
			cell = new TableCell();
			Resource.ReadOnly = pos._Agent1.Equals("1");
			cell.Text = Resource.GetRenderContent();
			tblRow.Cells.Add(cell);

			//Количество
			cell = new TableCell();
			if (pos._Agent1.Equals("1"))
			{
				cell.Text = pos._Kolichestvo;
			}
			else
			{
				cell.Text = GetRenderEditableDiv(pos._ID, akt._nfKolichestvo, "UpdDivDelivery", pos._Kolichestvo,
					pos._Unit.Length == 0 ? "UnitInp" : akt._nfCostOutNDS);
			}
			cell.HorizontalAlign = HorizontalAlign.Right;
			tblRow.Cells.Add(cell);

			//Ед. изм
			cell = new TableCell();
			Unit.ReadOnly = pos._Agent1.Equals("1");
			cell.Text = string.Format("<span ID={1}>{0}</span>", Unit.GetContent(), Unit.ID);
			tblRow.Cells.Add(cell);

			//Цена за единицу
			cell = new TableCell();
			if (pos._Agent1.Equals("1"))
			{
				cell.Text = pos._CostOutNDS.Length > 0 ? GetDecimalString(Kesco.Lib.Web.ConvertExtention.Convert.Str2Decimal(pos._CostOutNDS), akt.CurrencyScale) : "";
			}
			else
			{
				cell.Text = GetRenderEditableDiv(pos._ID, akt._nfCostOutNDS, "UpdDivDelivery", pos._CostOutNDS, akt._nfSummaOutNDS);
			}
			cell.HorizontalAlign = HorizontalAlign.Right;
			tblRow.Cells.Add(cell);

			//Сумма без НДС
			cell = new TableCell();
			if (pos._Agent1.Equals("1"))
			{
				cell.Text = pos._SummaOutNDS.Length > 0 ? GetDecimalString(Kesco.Lib.Web.ConvertExtention.Convert.Str2Decimal(pos._SummaOutNDS), akt.CurrencyScale) : "";
			}
			else
			{
				cell.Text = GetRenderEditableDiv(pos._ID, akt._nfSummaOutNDS, "UpdDivDelivery", pos._SummaOutNDS, "PercentInp");
			}
			cell.HorizontalAlign = HorizontalAlign.Right;
			tblRow.Cells.Add(cell);

			//%
			cell = new TableCell();
			Percent.ReadOnly = pos._Agent1.Equals("1");
			cell.Text = string.Format("<span ID={1}>{0}</span>", Percent.GetContent(), pos._StavkaNDS, "imgNewRow");
			cell.HorizontalAlign = HorizontalAlign.Center;
			tblRow.Cells.Add(cell);

			//Цена с НДС
			cell = new TableCell();
			if (pos._StavkaNDS.Length > 0 && !pos.StavkaNDS.Unavailable)
			{
				StringWriter wr = new StringWriter();
				RenderNumber(wr, Kesco.Lib.Web.ConvertExtention.Convert.Decimal2Str(Kesco.Lib.Web.ConvertExtention.Convert.Str2Decimal(pos._Vsego) / Kesco.Lib.Web.ConvertExtention.Convert.Str2Decimal(pos._Kolichestvo), akt.CurrencyScale), akt.CurrencyScale, "&nbsp;");
				cell.Text = "<div id='rowPriceNDS'>" + wr.ToString() + "</div>";
			}
			cell.HorizontalAlign = HorizontalAlign.Right;
			tblRow.Cells.Add(cell);

			//Сумма НДС
			cell = new TableCell();
			cell.Text = GetRenderEditableDiv(pos._ID, akt._nfSummaNDS, "UpdDivDelivery", pos._SummaNDS, akt._nfVsego);
			cell.HorizontalAlign = HorizontalAlign.Right;
			tblRow.Cells.Add(cell);

			//Всего
			cell = new TableCell();
			cell.Text = GetRenderEditableDiv(pos._ID, akt._nfVsego, "UpdDivDelivery", pos._Vsego, pos._Agent1.Equals("1") ? akt._nfVsego : "ResourceRusInp");
			cell.HorizontalAlign = HorizontalAlign.Right;
			tblRow.Cells.Add(cell);

			//Пустая ячека
			cell = new TableCell();
			tblRow.Cells.Add(cell);

			return tblRow;
		}


		protected void RenderTableItogo(TextWriter w)
		{
			if (akt.Usls.Length > 0)
			{
				Table tbl = new Table();
				TableRow row;

				tbl.BorderStyle = BorderStyle.Solid;
				tbl.BorderWidth = new Unit("1px");
				tbl.BorderColor = Color.DarkGray;
				tbl.CssClass = "grid8";
				tbl.CellPadding = 0;
				tbl.CellSpacing = 0;
				tbl.Width = new Unit("100%");

				row = this.AddNewRow(
					new HTML_TCell("", false),
					new HTML_TCell("Сумма без НДС", false),
					new HTML_TCell("Сумма НДС", false),
					new HTML_TCell("Всего", false));
				row.Cells[1].HorizontalAlign = HorizontalAlign.Center;
				row.Cells[2].HorizontalAlign = HorizontalAlign.Center;
				row.Cells[3].HorizontalAlign = HorizontalAlign.Center;
				tbl.Rows.Add(row);

				decimal summaOutNDSAll = 0, summaNDSAll = 0, vsegoAll = 0;
				if (akt.New)
				{
					summaOutNDSAll = akt.SummaOutNDSAll;
					summaNDSAll = akt.SummaNDSAll;
					vsegoAll = akt.VsegoAll;
				}
				else
					akt.GetAllSumm(ref summaOutNDSAll, ref summaNDSAll, ref vsegoAll);

				string sVsego = RenderVsegoMoney1(vsegoAll);

				row = this.AddNewRow(
					new HTML_TCell("Итого по услугам:", false),
					new HTML_TCell(summaOutNDSAll.ToString("N2"), false),
					new HTML_TCell(summaNDSAll.ToString("N2"), false),
					new HTML_TCell(sVsego, false));

				row.Cells[0].HorizontalAlign = HorizontalAlign.Right;
				row.Cells[0].Font.Bold = true;

				row.Cells[1].BackColor = Color.White;
				row.Cells[1].HorizontalAlign = HorizontalAlign.Right;

				row.Cells[2].BackColor = Color.White;
				row.Cells[2].HorizontalAlign = HorizontalAlign.Right;

				row.Cells[3].BackColor = Color.White;
				row.Cells[3].HorizontalAlign = HorizontalAlign.Right;

				tbl.Rows.Add(row);

				HtmlTextWriter wr = new HtmlTextWriter(w);
				tbl.RenderControl(wr);
			}
		}
		private void IspAgentRowAdd(Table tbl, string codUsl, DataTable tblNabors)
		{
			if (codUsl != null && codUsl.Length > 0 && ShowIspUsl) //Акт услуг если выставлена галочка
			{
				DataRow[] rowsNabors = tblNabors.Select("КодОказаннойУслуги=" + codUsl);

				foreach (DataRow rowNabor in rowsNabors)
				{
					string aktFullName = rowNabor["Акт"].ToString();
					string aktDoc = System.Convert.IsDBNull(rowNabor["КодДокумента"]) ? "" : rowNabor["КодДокумента"].ToString();
					string aktKol = System.Convert.IsDBNull(rowNabor["Количество"]) ? "" : rowNabor["Количество"].ToString();
					string aktSum = System.Convert.IsDBNull(rowNabor["Сумма"]) ? "" : rowNabor["Сумма"].ToString();
					int scale = (int)rowNabor["Точность2"];

					TableRow row = new TableRow();

					if (!IsPrintVersion && DocEditable && !IsGuid && !akt.IsCorrected)
						row.Cells.Add(new TableCell());

					TableCell cell = new TableCell();
					StringWriter wr = new StringWriter();

					if (aktDoc.Length > 0)
					{
						this.RenderLinkDoc(wr, aktDoc);
						wr.Write(aktFullName);
						this.RenderLinkEnd(wr);
					}
					else
						wr.Write(aktFullName);

					cell.Font.Bold = true;
					cell.Text = wr.ToString();
					if (this.SelectedView == 0)
						cell.ColumnSpan = 2; //Если Табличная часть с отправками
					cell.HorizontalAlign = HorizontalAlign.Right;
					row.Cells.Add(cell);

					cell = new TableCell();
					wr = new StringWriter();
					RenderNumber(wr, aktKol, scale);
					cell.Text = wr.ToString();
					cell.HorizontalAlign = HorizontalAlign.Right;
					row.Cells.Add(cell);

					row.Cells.Add(new TableCell());
					row.Cells.Add(new TableCell());

					cell = new TableCell();
					wr = new StringWriter();
					RenderNumber(wr, aktSum, 2);
					cell.Text = wr.ToString();
					cell.HorizontalAlign = HorizontalAlign.Right;
					row.Cells.Add(cell);

					row.Cells.Add(new TableCell());
					row.Cells.Add(new TableCell());
					row.Cells.Add(new TableCell());
					row.Cells.Add(new TableCell());
					row.Cells.Add(new TableCell());
					if (this.SelectedView == 0 && !IsPrintVersion && DocEditable && !IsGuid && !akt.IsCorrected)
						row.Cells.Add(new TableCell()); //Если Табличная часть с отправками

					tbl.Rows.Add(row);
				}
			}
		}
		private void ZakAgentRowAdd(Table tbl, string codUsl, DataTable tblNabors)
		{
			if (codUsl != null && codUsl.Length > 0 && ShowZakUsl) //Акт услуг если выставлена галочка
			{
				DataRow[] rowsNabors = tblNabors.Select("КодОказаннойУслуги=" + codUsl);

				foreach (DataRow rowNabor in rowsNabors)
				{
					string aktFullName = rowNabor["Акт"].ToString();
					string aktDoc = System.Convert.IsDBNull(rowNabor["КодДокумента"]) ? "" : rowNabor["КодДокумента"].ToString();
					string aktKol = System.Convert.IsDBNull(rowNabor["Количество"]) ? "" : rowNabor["Количество"].ToString();
					string aktSum = System.Convert.IsDBNull(rowNabor["Сумма"]) ? "" : rowNabor["Сумма"].ToString();
					int scale = (int)rowNabor["Точность2"];

					TableRow row = new TableRow();

					if (!IsPrintVersion && DocEditable && !IsGuid && !akt.IsCorrected)
						row.Cells.Add(new TableCell());

					TableCell cell = new TableCell();
					StringWriter wr = new StringWriter();

					if (aktDoc.Length > 0)
					{
						this.RenderLinkDoc(wr, aktDoc);
						wr.Write(aktFullName);
						this.RenderLinkEnd(wr);
					}
					else
						wr.Write(aktFullName);

					cell.Font.Bold = true;
					cell.Text = wr.ToString();
					if (this.SelectedView == 0)
						cell.ColumnSpan = 2; //Если Табличная часть с отправками
					cell.HorizontalAlign = HorizontalAlign.Right;
					row.Cells.Add(cell);

					cell = new TableCell();
					wr = new StringWriter();
					RenderNumber(wr, aktKol, scale);
					cell.Text = wr.ToString();
					cell.HorizontalAlign = HorizontalAlign.Right;
					row.Cells.Add(cell);

					row.Cells.Add(new TableCell());
					row.Cells.Add(new TableCell());

					cell = new TableCell();
					wr = new StringWriter();
					RenderNumber(wr, aktSum, 2);
					cell.Text = wr.ToString();
					cell.HorizontalAlign = HorizontalAlign.Right;
					row.Cells.Add(cell);

					row.Cells.Add(new TableCell());
					row.Cells.Add(new TableCell());
					row.Cells.Add(new TableCell());
					row.Cells.Add(new TableCell());
					row.Cells.Add(new TableCell());
					if (this.SelectedView == 0 && !IsPrintVersion && DocEditable && !IsGuid && !akt.IsCorrected)
						row.Cells.Add(new TableCell()); //Если Табличная часть с отправками

					tbl.Rows.Add(row);
				}
			}
		}
		protected CheckBox NewCheckBox(bool check)
		{
			return NewCheckBox2(check, null);
		}
		protected CheckBox NewCheckBox2(bool check, string id)
		{
			CheckBox chk = new CheckBox();
			chk.Checked = check;
			chk.ID = id != null && id.Length > 0 ? id : Guid.NewGuid().ToString();

			return chk;
		}


		public void DeletePos(string id)
		{
			// Проверка на перевыставление данной услуги - FK_НаборыУслугВходящийGuid не даст удалить ее
			V2.Docs.USL.FactUsl sl = new V2.Docs.USL.FactUsl(id);
			if (!akt.New && sl.DtOUT().Rows.Count > 0)
			{
				V3CS_Alert(resx.GetString("_Msg_УслугаПеревыставлена"));
				return;
			}

			if (SelectedView == 0)
			{
				Pager.CurrentPageNumber = Pager.CurrentPageNumber - (Pager.CurrentPageNumber == Pager.MaxPageNumber && (akt.Usls.Length % Pager.RowsPerPage) == 1 ? 1 : 0);//Переходим на предыдущюю страницу
			}
			else if (SelectedView == 1)
			{
				DataTable dt = V2.Docs.AKTS.AktUsl.GetUslsGroup(akt._ID);
				Pager.CurrentPageNumber = Pager.CurrentPageNumber - (Pager.CurrentPageNumber == Pager.MaxPageNumber && (dt.Rows.Count % Pager.RowsPerPage) == 1 ? 1 : 0);//Переходим на предыдущюю страницу
			}

			ClearPositionPointer();
			ClearValidateCurrentPos();

			StringCollection col = Kesco.Lib.Web.ConvertExtention.Convert.Str2Collection(akt._Usls);

			for (int i = col.Count - 1; i >= 0; i--)
				if (col[i].Equals(id))
					col.RemoveAt(i);

			akt._Usls = Kesco.Lib.Web.ConvertExtention.Convert.Collection2Str(col);

			if (!sl.New)
			{
				sl.Delete();
				akt.ReloadUsls();
			}
			RefreshViewPositions();
		}
		protected void ClearValidateCurrentPos()
		{
			ResourceLat.ReadOnly =
			ResourceRus.ReadOnly =
			Delivery.ReadOnly =
			Resource.ReadOnly =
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
		void BindPosition()
		{
			Delivery.Binder = new Binder(pos, "_Delivery");
			Unit.Binder = new Binder(pos, "_Unit");
			Resource.Binder = new Binder(pos, "_Resource");
			Kolichestvo.Binder = new Binder(pos, "_Kolichestvo");
			PriceWithoutNDS.Binder = new Binder(pos, "_CostOutNDS");
			Percent.Binder = new Binder(pos, "_StavkaNDS");
			SumWithoutNDS.Binder = new Binder(pos, "_SummaOutNDS");
			SumNDS.Binder = new Binder(pos, "_SummaNDS");
			SumTotal.Binder = new Binder(pos, "_Vsego");
			ResourceRus.Binder = new Binder(pos, "_ResourceRus");
			ResourceLat.Binder = new Binder(pos, "_ResourceLat");

			if (pos._Resource.Length > 0)
				Kolichestvo.MinScale = pos.Resource.GetScale4Unit(pos._Unit, 0);

		}

		void NewRow(V2.Docs.USL.FactUsl copy)
		{
			if (CurrentRow.Length == 0 && copy == null)
			{
				if (SelectedView == 0)
				{
					Pager.MaxPageNumber = Pager.MaxPageNumber + (akt.Usls.Length >= Pager.RowsPerPage && akt.Usls.Length % Pager.RowsPerPage == 0 ? 1 : 0);
					Pager.CurrentPageNumber = Pager.MaxPageNumber + (akt.Usls.Length == Pager.RowsPerPage ? 1 : 0);//Переходим на последню страницу

					Delivery.SetFocus();
				}
				else if (SelectedView == 1)
				{
					DataTable dt = V2.Docs.AKTS.AktUsl.GetUslsGroup(akt._ID);
					Pager.MaxPageNumber = Pager.MaxPageNumber + (dt.Rows.Count >= Pager.RowsPerPage && dt.Rows.Count % Pager.RowsPerPage == 0 ? 1 : 0);
					Pager.CurrentPageNumber = Pager.MaxPageNumber + (dt.Rows.Count == Pager.RowsPerPage ? 1 : 0);//Переходим на последню страницу

					Resource.SetFocus();
				}

				pos = new V2.Docs.USL.FactUsl(Kesco.Lib.Web.Entities.Entity.GetNewID());
				pos._Document = akt._ID;
				pos.LongLiver = true;

				pos._SummaNDS = "0";
				pos._SummaOutNDS = "0";
				pos._Vsego = "0";
				pos._Kolichestvo = "1";
				pos._CostOutNDS = "0";
				pos._StavkaNDS = Kesco.Lib.Web.Config.Settings.NDS_ID_DEFAULT;

				StringCollection col = Kesco.Lib.Web.ConvertExtention.Convert.Str2Collection(akt._Usls);
				col.Add(pos._ID);
				CurrentRow = pos._ID;
				akt._Usls = Kesco.Lib.Web.ConvertExtention.Convert.Collection2Str(col);

				BindPosition();
				RenderVkl3();
			}
			else if (copy != null)
			{
				if (SelectedView == 0)
				{
					Pager.MaxPageNumber = Pager.MaxPageNumber + (akt.Usls.Length >= Pager.RowsPerPage && akt.Usls.Length % Pager.RowsPerPage == 0 ? 1 : 0);
					Pager.CurrentPageNumber = Pager.MaxPageNumber + (akt.Usls.Length == Pager.RowsPerPage ? 1 : 0);//Переходим на последню страницу

					Delivery.SetFocus();
				}
				else if (SelectedView == 1)
				{
					DataTable dt = V2.Docs.AKTS.AktUsl.GetUslsGroup(akt._ID);
					Pager.MaxPageNumber = Pager.MaxPageNumber + (dt.Rows.Count >= Pager.RowsPerPage && dt.Rows.Count % Pager.RowsPerPage == 0 ? 1 : 0);
					Pager.CurrentPageNumber = Pager.MaxPageNumber + (dt.Rows.Count == Pager.RowsPerPage ? 1 : 0);//Переходим на последню страницу

					Resource.SetFocus();
				}

				StringCollection col = Kesco.Lib.Web.ConvertExtention.Convert.Str2Collection(akt._Usls);
				col.Add(copy._ID);

				CurrentRow = copy._ID;
				akt._Usls = Kesco.Lib.Web.ConvertExtention.Convert.Collection2Str(col);
				pos = copy;

				BindPosition();
				RenderVkl3();
			}

		}

		protected void CancelPosition()
		{
			if (SelectedView == 0)
			{
				Pager.MaxPageNumber = Pager.MaxPageNumber - ((akt.Usls.Length - 1 >= Pager.RowsPerPage) && (akt.Usls.Length - 1) % Pager.RowsPerPage == 0 ? 1 : 0);
				Pager.CurrentPageNumber = Pager.CurrentPageNumber - (pos != null && (akt.Usls.Length - Pager.RowsPerPage) <= 1 ? 1 : 0);//Переходим на предыдущюю страницу
			}
			else if (SelectedView == 1)
			{
				DataTable dt = V2.Docs.AKTS.AktUsl.GetUslsGroup(akt._ID);
				Pager.MaxPageNumber = Pager.MaxPageNumber - ((dt.Rows.Count - 1 >= Pager.RowsPerPage) && (dt.Rows.Count - 1) % Pager.RowsPerPage == 0 ? 1 : 0);
				Pager.CurrentPageNumber = Pager.CurrentPageNumber - (pos != null && (dt.Rows.Count - Pager.RowsPerPage) < 1 ? 1 : 0);//Переходим на предыдущюю страницу
			}

			foreach (V2.Docs.USL.FactUsl f in akt.Usls)
			{
				if (f._ID.Equals(CurrentRow))
				{
					f.Cancel();
				}
			}

			ClearValidateCurrentPos();
			ClearPositionPointer();

			if (!akt.New)
			{
				akt.CancelLastPostions();
				akt.ReloadUsls();
			}

			RenderVkl3();
			V3CS_RefreshItogo();
		}
		protected void RefreshViewPositions()
		{
			StringWriter w = new StringWriter();
			RenderUsls(w, "0", "0", "0");
			JS.Write("document.getElementById('Usls').innerHTML={0};", AddJSArg(w.ToString()));
		}
		protected void EditPositionDelivery()
		{
			if (pos != null)
			{
				if (!akt.New)
				{
					akt.CancelLastPostions();
				}
				//pos.ClearProps();
				pos = null;
			}

			foreach (V2.Docs.USL.FactUsl fu in akt.Usls)
			{
				if (fu._ID == CurrentRow)
				{
					pos = fu;
					break;
				}
			}

			if (pos != null)
			{
				BindPosition();
				RenderVkl3();
			}
		}


		void SavePosition(string _sl)
		{
			// текущая редактируемая позиция
			if (pos != null && !pos.Unavailable && pos._Delivery.Length > 0 && pos.IsPropModified("ship"))
				if (!akt.CheckDeliveryPartByPersons(pos._Delivery, akt._GOPerson, akt._GPPerson, akt._GOPersonWesel, akt._GPPersonWesel))
				{
					V3CS_Alert(resx.GetString("_Msg_ОтправкаУслугиГОГП"));
					pos._Delivery = "";
				}

			if (akt.New || akt.DataUnavailable)
			{
				if (CheckBeforeEditPosition())
				{
					OpenInDocView = false;
					Save();
				}
			}
			else
			{
				V2.Docs.USL.FactUsl f = new V2.Docs.USL.FactUsl(_sl);
				try
				{
					if (int.Parse(_sl) > 0)
						f.Save();
					else
						akt.Save();
				}
				catch (Exception ex)
				{
					V3CS_Alert("Ошибка сохранения.\n" + ex.Message);

					Kesco.Lib.Log.Logger.WriteEx(ex);
				}

				akt.ReloadUsls();
				if (_sl.Length > 0 && int.Parse(_sl) < 0 && akt.Usls.Length > 0)
				{
					CurrentRow = akt.Usls[akt.Usls.Length - 1]._ID;
					pos = akt.Usls[akt.Usls.Length - 1];
				}

				RenderVkl3();
				V3CS_RefreshItogo();
			}
		}
		protected void SavePositionDelivery()
		{
			try
			{
				// текущая редактируемая позиция
				if (pos != null && (!pos.Unavailable || pos.New) && pos._Delivery.Length > 0 && pos.IsPropModified("ship"))
					if (!akt.CheckDeliveryPartByPersons(pos._Delivery, akt._GOPerson, akt._GPPerson, akt._GOPersonWesel, akt._GPPersonWesel))
					{
						V3CS_Alert(resx.GetString("_Msg_ОтправкаУслугиГОГП"));
						pos._Delivery = "";
					}

				if (akt.New || akt.DataUnavailable)
				{
					if (CheckBeforeEditPosition())
					{
						if (pos != null)
						{
							pos.SaveLocal();
							OpenInDocView = false;
							Save();
						}

						ClearPositionPointer();
						RefreshViewPositions();
					}
				}
				else
				{
					if (CheckBeforeEditPosition())
					{
						pos._Document = akt._ID;
						OpenInDocView = false;
						akt.Save();
						ClearPositionPointer();
						//RefreshViewPositions();
					}
				}
			}
			catch (Exception ex)
			{
				V3CS_Alert("Ошибка " + ex.Message);
			}
			finally
			{
				if (!akt.New && !akt.DataUnavailable)
				{
					if (CurrentRow.Length == 0)
					{
						akt.ReloadUsls();
						RefreshViewPositions();
					}
				}
			}
		}
		void RecalcRecord(string _id, string _field, string _val, string nextControlId)
		{
			V2.Docs.USL.FactUsl sl = new V2.Docs.USL.FactUsl(_id);
			sl.LongLiver = true;

			try
			{
				bool isOk = false;

				if (_val.Length == 0)
					_val = "0";

				if (_field.Equals(akt._nfKolichestvo))
					isOk = RecalcKolichestvo(sl, _val);
				else if (_field.Equals(akt._nfCostOutNDS))
					isOk = RecalcCostOutNDS(sl, _val);
				else if (_field.Equals(akt._nfSummaOutNDS))
					isOk = RecalcSummaOutNDS(sl, _val);
				else if (_field.Equals(akt._nfSummaNDS))
					isOk = RecalcSummaNDS(sl, _val);
				else if (_field.Equals(akt._nfVsego))
					isOk = RecalcVsego(sl, _val);

				// при изменении значения переходим на новую позицию по Shift+Enter
				if (isOk && nextControlId.Length > 0)
				{
					SavePosition(CurrentRow);
					ClearPositionPointer();
					NewRow(null);
				}
			}
			catch (Exception ex)
			{
				V3CS_Alert(ex.Message);
				RenderVkl3();
			}
		}
		bool RecalcKolichestvo(V2.Docs.USL.FactUsl sl, string _val)
		{
			bool isOk;

			string _oldVal = sl._Kolichestvo;

			int scale = (sl._Resource.Length > 0 ? sl.Resource.GetScale4Unit(sl._Unit, 3) : 3);

			sl._Kolichestvo = Kesco.Lib.Web.ConvertExtention.Convert.Decimal2Str(Kesco.Lib.Web.ConvertExtention.Convert.Str2Decimal(_val), scale);

			isOk = CheckBeforeEditPosition();
			sl.Recalc(this, _oldVal, "3", akt._nfKolichestvo, "0", (sl._Resource.Length > 0 ? sl.Resource.GetScale4Unit(sl._Unit, 0) : scale));

			return isOk;
		}
		bool RecalcCostOutNDS(V2.Docs.USL.FactUsl sl, string _val)
		{
			bool isOk;

			string _oldVal = sl._CostOutNDS;
			sl._CostOutNDS = Kesco.Lib.Web.ConvertExtention.Convert.Decimal2Str(Kesco.Lib.Web.ConvertExtention.Convert.Str2Decimal(_val), akt.CurrencyScale);

			isOk = CheckBeforeEditPosition();
			DialogCostRecalc(sl._ID, _oldVal, akt._nfCostOutNDS, null);

			return isOk;
		}
		bool RecalcSummaOutNDS(V2.Docs.USL.FactUsl sl, string _val)
		{
			bool isOk;

			string _oldVal = sl._SummaOutNDS;
			sl._SummaOutNDS = Kesco.Lib.Web.ConvertExtention.Convert.Decimal2Str(Kesco.Lib.Web.ConvertExtention.Convert.Str2Decimal(_val), akt.CurrencyScale);

			isOk = CheckBeforeEditPosition();
			DialogRecalc(sl._ID, _oldVal, "4", akt._nfSummaOutNDS, "PercentInp", null);

			return isOk;
		}
		bool RecalcSummaNDS(V2.Docs.USL.FactUsl sl, string _val)
		{
			bool isOk;

			string _oldVal = sl._SummaNDS;
			sl._SummaNDS = Kesco.Lib.Web.ConvertExtention.Convert.Decimal2Str(Kesco.Lib.Web.ConvertExtention.Convert.Str2Decimal(_val), akt.CurrencyScale);

			isOk = CheckBeforeEditPosition();
			DialogRecalc(sl._ID, _oldVal, "5", akt._nfSummaNDS, akt._nfVsego, null);

			return isOk;
		}
		bool RecalcVsego(V2.Docs.USL.FactUsl sl, string _val)
		{
			bool isOk;

			string _oldVal = sl._Vsego;
			sl._Vsego = Kesco.Lib.Web.ConvertExtention.Convert.Decimal2Str(Kesco.Lib.Web.ConvertExtention.Convert.Str2Decimal(_val), akt.CurrencyScale);

			isOk = CheckBeforeEditPosition();
			DialogRecalc(sl._ID, _oldVal, "8", akt._nfVsego, "ResourceRusInp", null);

			return isOk;
		}
		void DialogRecalc(string _id, string oldValue, string inx, string name, string _nextControl, string dialogResult)
		{
			if (dialogResult == null)
			{
				JS.Write("doSrvCmd('DialogRecalc','{0}','{1}','{2}','{3}','{4}',Kesco.windowShowModalDialog('DialogRecalc.aspx',null,{5}));",
					_id,
					oldValue,
					inx,
					name,
					_nextControl,
					AddJSArg(new DialogWindowFeatures(420, 190, false, false).ToString()));
			}
			else if (dialogResult != null)
			{
				V2.Docs.USL.FactUsl sl = new V2.Docs.USL.FactUsl(_id);
				sl.LongLiver = true;
				sl.Recalc(this, oldValue, inx, name, dialogResult, akt.CurrencyScale);
				//SavePosition(sl._ID);
				//V3CS_SetFocus(_nextControl);
			}
		}
		void DialogCostRecalc(string id, string oldValue, string name, string dialogResult)
		{
			string inx = "2";
			string sc = "2";

			if (dialogResult == null)
			{
				JS.Write("doSrvCmd('DialogCostRecalc','{0}','{1}','{2}',Kesco.windowShowModalDialog('DialogCostRecalc.aspx',null,{3}));", id, oldValue, name,
					AddJSArg(new V3.DialogWindowFeatures(250, 100, false, false).ToString()));
			}
			else
			{

				V2.Docs.USL.FactUsl sl = new V2.Docs.USL.FactUsl(id);
				sl.LongLiver = true;

				if (dialogResult.Equals("1"))
				{
					V2.StavkaNds snds = new V2.StavkaNds(sl._StavkaNDS);

					double d_kol = (sl._Kolichestvo.Length > 0 && !sl._Kolichestvo.Equals("0")) ? sl.Kolichestvo : 1;

					decimal _costOutNDS = sl.CostOutNDS;
					decimal _summaOutNDS = 0;
					decimal _summaNDS = 0;
					decimal _vsego = 0;
					decimal prst = Kesco.Lib.Web.ConvertExtention.Convert.Str2Decimal(snds._Value, 0) * 100;

					int scale = akt.CurrencyScale;
					int scaleKol = (sl._Resource.Length > 0 ? sl.Resource.GetScale4Unit(sl._Unit, 3) : 3);

					_vsego = Kesco.Lib.Web.ConvertExtention.Convert.Round((decimal)(d_kol * (double)_costOutNDS), scale);
					_summaNDS = Kesco.Lib.Web.ConvertExtention.Convert.Round(_vsego / (100 + prst) * prst, scale);
					_summaOutNDS = _vsego - _summaNDS;
					_costOutNDS = Kesco.Lib.Web.ConvertExtention.Convert.Round((decimal)((double)_summaOutNDS / d_kol), scale * 2);

					sl._Kolichestvo = Kesco.Lib.Web.ConvertExtention.Convert.Double2Str(d_kol, scaleKol);
					sl._CostOutNDS = Kesco.Lib.Web.ConvertExtention.Convert.Decimal2Str(_costOutNDS, scale);
					sl._SummaOutNDS = Kesco.Lib.Web.ConvertExtention.Convert.Decimal2Str(Kesco.Lib.Web.ConvertExtention.Convert.Round(_summaOutNDS, scale), scale);
					sl._SummaNDS = Kesco.Lib.Web.ConvertExtention.Convert.Decimal2Str(Kesco.Lib.Web.ConvertExtention.Convert.Round(_summaNDS, scale), scale);
					sl._Vsego = Kesco.Lib.Web.ConvertExtention.Convert.Decimal2Str(Kesco.Lib.Web.ConvertExtention.Convert.Round(_vsego, scale), scale);
				}
				else
				{
					sl.Recalc(this, oldValue, inx, name, "0", int.Parse(sc));
				}
			}
		}


		private void DialogUpdateUsls(string dialogResult, string validUsls)
		{
			if (dialogResult == null)
			{
				JS.Write(@"
var res = Kesco.windowShowModalDialog('DialogUpdateTP.aspx',null,{0});
if( res != '' ) doSrvCmd('DialogUpdateUsls', res, '{1}');",
					AddJSArg(new V3.DialogWindowFeatures(420, 190, false, false).ToString()), validUsls);
			}
			else if (dialogResult == "update")
			{
				// Приведение табличной части в соответствие документу
				uslsAction = "update";
				akt._Usls = validUsls;
				if (IsSignRequest == "")
					Save();
				else
					AddSign(IsSignRequest);
				IsSignRequest = "";
			}
			else if (dialogResult == "ignore")
			{
				// Сохранение табличной части несмотря на несоответствие
				uslsAction = "ignore";
				if (IsSignRequest == "")
					Save();
				else
					AddSign(IsSignRequest);
				IsSignRequest = "";
			}

			uslsAction = "";
		}

		#endregion

		#region Deliviries Area events
		private void Percent_V3EV_Changed(KescoControl sender, ChangedEventArgs e)
		{
			if (pos != null)
			{
				pos.Recalc(this, e.OldValue, "2", "StavkaNDS", "0", 2);
				V3CS_RefreshUsls();
			}
		}
		private void Resource_V3EV_BeforeSearch(object sender, EventArgs e)
		{
			Resource.DataSource.Root.Clear();
			Resource.DataSource.Root.Add(3);
			Resource.DataSource.Root.Fixed = Resource.DataSource.Root.Enabled = true;
		}

		private void Resource_V3EV_Changed(KescoControl sender, ChangedEventArgs e)
		{
			if (e.NewValue.Length > 0)
			{
				if (pos != null && pos._Delivery.Length > 0 && akt.CheckDelivery(pos._Delivery, CurrentRow, e.NewValue))
				{
					pos._Resource = e.OldValue;
					V3CS_RefreshUsls();
					V3CS_Alert(resx.GetString("_Msg_Отправка_Существует"));
				}
				else
				{
					V2.Resources.Resource r = new V2.Resources.Resource(e.NewValue);
					if (r != null && !r.Unavailable)
					{
						if (pos != null)
						{
							pos._ResourceLat = r._NameLat;
							pos._ResourceRus = r._Name;
							pos._Unit = r._Unit;

							// Добавление русскому разванию ресурса периода его действия в случае, если он оказывался в течении месяца и в количестве 1.
							// Перенесено из формирования печатной формы - позиция сохраняется с подготовленным текстом, ПФ этот текст уже не меняет.
							if (pos._Unit == "6" && pos._Kolichestvo == "1")
							{
								pos._ResourceRus += (doc != null && doc._Date.Length > 0 ? " за " + doc.Date.ToString("MMMM yyyy г.").ToLower() : "");
							}

							V3CS_SetFocus("row" + akt._nfKolichestvo);
						}
						V3CS_RefreshUsls();
					}
				}
			}
			else
			{
				if (pos != null)
				{
					pos._ResourceLat = "";
					pos._ResourceRus = "";
					pos._Unit = "";
					V3CS_RefreshUsls();
				}
			}
		}
		private void ResourceRus_V3EV_Changed(KescoControl sender, ChangedEventArgs e)
		{
			V3CS_RefreshUsls();
		}
		private void Unit_V3EV_BeforeSearch(object sender, EventArgs e)
		{
			if (pos._Resource.Length == 0)
				return;
			Unit.DataSource.Resource.Add(int.Parse(pos._Resource));
			Unit.DataSource.Resource.Enabled = Unit.DataSource.Resource.Fixed = true;
		}
		private void Delivery_V3EV_Changed(KescoControl sender, ChangedEventArgs e)
		{
			if (e.NewValue.Length > 0)
			{
				if (pos != null && akt.CheckDelivery(e.NewValue, CurrentRow, (pos != null ? pos._Resource : "")))
				{
					if (pos != null)
					{
						pos._Resource = "";
						pos._ResourceRus = "";
						pos._ResourceLat = "";
						V3CS_RefreshUsls();
					}
					V3CS_Alert(resx.GetString("_Msg_Отправка_Существует"));
				}
				else
				{
					V3CS_SetFocus("ResourceInp");
				}
			}
		}
		#endregion

		#region Pager
		private void Pager_CurrentPageChanged(object sender, EventArgs e)
		{
			RenderVkl3();
		}
		private void Pager_RowsPerPageChanged(object sender, EventArgs e)
		{
			RenderVkl3();
		}
		#endregion

		#region Helper methods
		void SetBinder()
		{
			DocDate.Binder = new Binder(akt, "_Date");
			flagCorrecting.Binder = new V3.Binder(akt, "_CorrectingFlag");
			CorrectingDoc.Binder = new V3.Binder(akt, "_CorrectingDoc");

			DateProvodki.Binder = new Binder(akt, "_DateProvodki");
			Currency.Binder = new Binder(akt, "_Currency");

			Ispolnitel.Binder = new Binder(akt, "_Ispolnitel");
			IspolnitelBS.Binder = new Binder(akt, "_IspolnitelBS");
			IspolnitelBSData.Binder = new Binder(akt, "_IspolnitelBSData");

			IspolnitelSuperFIO.Binder = new Binder(akt, "_IspolnitelSuper");
			IspolnitelSuperPost.Binder = new Binder(akt, "_IspolnitelSuperPost");
			BuhgalterText.Binder = new Binder(akt, "_BuhgalterText");
			BuhgalterTextAccount.Binder = new Binder(akt, "_BuhgalterTextAccount");


			Zakazchik.Binder = new Binder(akt, "_Zakazchik");
			ZakazchikSuperFIO.Binder = new Binder(akt, "_ZakazchikSuper");
			ZakazchikSuperPost.Binder = new Binder(akt, "_ZakazchikSuperPost");

			GOPerson.Binder = new Binder(akt, "_GOPerson");
			GOPersonWesel.Binder = new Binder(akt, "_GOPersonWesel");
			GOPersonNote.Binder = new Binder(akt, "_GOPersonNote");
			GOPersonData.Binder = new Binder(akt, "_GOPersonData");

			GPPerson.Binder = new Binder(akt, "_GPPerson");
			GPPersonWesel.Binder = new Binder(akt, "_GPPersonWesel");
			GPPersonNote.Binder = new Binder(akt, "_GPPersonNote");
			GPPersonData.Binder = new Binder(akt, "_GPPersonData");

			Dogovor.Binder = new Binder(akt, "_Dogovor");
			Prilozhenie.Binder = new Binder(akt, "_Prilozhenie");

			BillOfLading.Binder = new Binder(akt, "_BillOfLading");

			Primechanie.Binder = new Binder(akt, "_Primechanie");
		}


		void SetDataSource()
		{
			if (!postRequest)
			{
				V2.Resources.Currency.FillItems(Currency.Items);
			}

			V3.Dso4Select.TRWesel dsoGOWesel;
			GOPersonWesel.DataSource = dsoGOWesel = new V3.Dso4Select.TRWesel();

			V3.Dso4Select.TRWesel dsoGPWesel;
			GPPersonWesel.DataSource = dsoGPWesel = new V3.Dso4Select.TRWesel();
		}

		void SetValidators()
		{
			DocDate.Validator = new RequiredValidator();
			if (akt.DateProvodkiField.IsRequired)
				DateProvodki.Validator = new RequiredValidator();

			//if (akt.CurrencyField.IsRequired) Currency.Validator= new V3.RequiredValidator();

			if (akt.IspolnitelField.IsRequired)
				Ispolnitel.Validator = new RequiredValidator();
			if (akt.IspolnitelSuperField.IsRequired)
				IspolnitelSuperFIO.Validator = new RequiredValidator();
			if (akt.IspolnitelSuperPostField.IsRequired)
				IspolnitelSuperPost.Validator = new RequiredValidator();

			if (akt.ZakazchikField.IsRequired)
				Zakazchik.Validator = new RequiredValidator();
			if (akt.ZakazchikSuperField.IsRequired)
				ZakazchikSuperFIO.Validator = new RequiredValidator();
			if (akt.ZakazchikSuperPostField.IsRequired)
				ZakazchikSuperPost.Validator = new RequiredValidator();

			if (akt.GOPersonField.IsRequired)
				GOPerson.Validator = new RequiredValidator();
			if (akt.GOPersonWeselField.IsRequired)
				GOPersonWesel.Validator = new RequiredValidator();
			if (akt.GOPersonNoteField.IsRequired)
				GOPersonNote.Validator = new RequiredValidator();
			if (akt.GPPersonField.IsRequired)
				GPPerson.Validator = new RequiredValidator();
			if (akt.GPPersonWeselField.IsRequired)
				GPPersonWesel.Validator = new RequiredValidator();
			if (akt.GPPersonNoteField.IsRequired)
				GPPersonNote.Validator = new RequiredValidator();

			if (akt.DogovorField.IsRequired)
				Dogovor.Validator = new RequiredValidator();
			if (akt.PrilozhenieField.IsRequired)
				Prilozhenie.Validator = new RequiredValidator();

			if (akt.BillOfLadingField.IsRequired)
				BillOfLading.Validator = new RequiredValidator();

			if (akt.PrimechanieField.IsRequired)
				Primechanie.Validator = new RequiredValidator();
		}

		void SetConstFilter()
		{
			#region Исполнитель
			Ispolnitel.DataSource.Check.Value = V2.Persons.CheckType.Checked;
			Ispolnitel.DataSource.Check.Enabled = Ispolnitel.DataSource.Check.Fixed = true;

			IspolnitelSuper.DataSource.Type.Value = V2.Persons.PersonTypes.NP;
			IspolnitelSuper.DataSource.Type.Enabled = IspolnitelSuper.DataSource.Type.Fixed = true;

			BuhgalterID.DataSource.Type.Value = V2.Persons.PersonTypes.NP;
			BuhgalterID.DataSource.Type.Enabled = BuhgalterID.DataSource.Type.Fixed = true;

			BuhgalterTextAccountID.DataSource.Type.Value = V2.Persons.PersonTypes.NP;
			BuhgalterTextAccountID.DataSource.Type.Enabled = BuhgalterTextAccountID.DataSource.Type.Fixed = true;

			IspolnitelBS.CLID = 18;
			IspolnitelBS.DataSource.Type.Add(V2.Persons.SkladType._RS);
			IspolnitelBS.DataSource.Type.Add(V2.Persons.SkladType._VS);
			IspolnitelBS.DataSource.Type.Add(V2.Persons.SkladType._VSTranzit);
			IspolnitelBS.DataSource.Type.Fixed = IspolnitelBS.DataSource.Type.Enabled = true;

			#endregion

			#region Заказчик
			Zakazchik.DataSource.Check.Value = V2.Persons.CheckType.Checked;
			Zakazchik.DataSource.Check.Enabled = Zakazchik.DataSource.Check.Fixed = true;

			ZakazchikSuper.DataSource.Type.Value = V2.Persons.PersonTypes.NP;
			ZakazchikSuper.DataSource.Type.Enabled = ZakazchikSuper.DataSource.Type.Fixed = true;
			#endregion

			#region ГО
			GOPerson.DataSource.Check.Value = V2.Persons.CheckType.Checked;
			GOPerson.DataSource.Check.Enabled = GOPerson.DataSource.Check.Fixed = true;

			#endregion

			#region ГП
			GPPerson.DataSource.Check.Value = V2.Persons.CheckType.Checked;
			GPPerson.DataSource.Check.Enabled = GPPerson.DataSource.Check.Fixed = true;


			#endregion

			if (!akt.New)
			{
				CorrectingDoc.DataSource.IDs.Add(akt._ID, FOptItemFlags.NotEquals);
				CorrectingDoc.DataSource.IDs.Enabled = true;
			}

			SetBaseDocTypes(CorrectingDoc, akt.CorrectingDocField._ID);

			SetBaseDocTypes(Dogovor, akt.DogovorField._ID);

			SetBaseDocTypes(Prilozhenie, akt.PrilozhenieField._ID);

			SetBaseDocTypes(BillOfLading, akt.BillOfLadingField._ID);

			SetBaseDocTypes(Distribution, akt.DistributionField._ID);

			SetBaseDocTypes(SchetPred, akt.SchetPredField._ID);

			SetBaseDocTypes(Platezhki, akt.PlatezhkiField._ID);
		}


		void SetHandlers()
		{
			DocDate.V3EV_Changed += new ChangedEventHandler(DateDoc_V3EV_Changed);
			flagCorrecting.V3EV_Changed += new V3.ChangedEventHandler(flagCorrecting_V3EV_Changed);

			CorrectingDoc.PreRender += new EventHandler(CorrectingDoc_PreRender);
			CorrectingDoc.V3EV_BeforeSearch += new EventHandler(CorrectingDoc_V3EV_BeforeSearch);
			CorrectingDoc.V3EV_Changed += new V3.ChangedEventHandler(CorrectingDoc_V3EV_Changed);

			Currency.PreRender += new EventHandler(Currency_PreRender);
			Currency.V3EV_Changed += new ChangedEventHandler(Currency_V3EV_Changed);

			if (akt.PrimechanieField.IsRequired)
				Primechanie.V3EV_Changed += new ChangedEventHandler(Primechanie_V3EV_Changed);
			if (akt.DateProvodkiField.IsRequired)
				DateProvodki.V3EV_Changed += new ChangedEventHandler(DateProvodki_V3EV_Changed);

			#region Исполнитель
			Ispolnitel.PreRender += new EventHandler(Ispolnitel_PreRender);
			Ispolnitel.V3EV_BeforeSearch += new EventHandler(Person_V3EV_BeforeSearch);
			Ispolnitel.V3EV_Changed += new ChangedEventHandler(Ispolnitel_V3EV_Changed);

			IspolnitelSuper.PreRender += new EventHandler(IspolnitelSuper_PreRender);
			IspolnitelSuper.V3EV_Changed += new ChangedEventHandler(IspolnitelSuper_V3EV_Changed);
			IspolnitelSuper.V3EV_BeforeSearch += new EventHandler(IspolnitelSuper_V3EV_BeforeSearch);

			IspolnitelBS.V3EV_Changed += new ChangedEventHandler(IspolnitelBS_V3EV_Changed);
			IspolnitelBS.V3EV_BeforeSearch += new EventHandler(IspolnitelBS_V3EV_BeforeSearch);
			IspolnitelBS.PreRender += new EventHandler(IspolnitelBS_PreRender);

			BuhgalterID.PreRender += new EventHandler(BuhgalterID_PreRender);
			BuhgalterID.V3EV_Changed += new ChangedEventHandler(BuhgalterID_V3EV_Changed);
			BuhgalterID.V3EV_BeforeSearch += new EventHandler(BuhgalterID_V3EV_BeforeSearch);

			BuhgalterTextAccountID.PreRender += new EventHandler(BuhgalterTextAccountID_PreRender);
			BuhgalterTextAccountID.V3EV_Changed += new ChangedEventHandler(BuhgalterTextAccountID_V3EV_Changed);
			BuhgalterTextAccountID.V3EV_BeforeSearch += new EventHandler(BuhgalterTextAccountID_V3EV_BeforeSearch);

			#endregion

			#region Заказчик
			Zakazchik.PreRender += new EventHandler(Zakazchik_PreRender);
			Zakazchik.V3EV_BeforeSearch += new EventHandler(Person_V3EV_BeforeSearch);
			Zakazchik.V3EV_Changed += new ChangedEventHandler(Zakazchik_V3EV_Changed);

			ZakazchikSuper.PreRender += new EventHandler(ZakazchikSuper_PreRender);
			ZakazchikSuper.V3EV_BeforeSearch += new EventHandler(ZakazchikSuper_V3EV_BeforeSearch);
			ZakazchikSuper.V3EV_Changed += new ChangedEventHandler(ZakazchikSuper_V3EV_Changed);
			#endregion

			#region ГО
			GOPerson.PreRender += new EventHandler(GOPerson_PreRender);
			GOPerson.V3EV_BeforeSearch += new EventHandler(Person_V3EV_BeforeSearch);
			GOPerson.V3EV_Changed += new ChangedEventHandler(GOPerson_V3EV_Changed);
			GOPersonWesel.V3EV_Changed += new ChangedEventHandler(GOPersonWesel_V3EV_Changed);
			//		if (akt.GOPersonDataField.IsRequired) GOPersonData.V3EV_Changed+=new V3.ChangedEventHandler(GOPersonData_V3EV_Changed);
			GOPersonNote.V3EV_Changed += new ChangedEventHandler(GOPersonNote_V3EV_Changed);
			#endregion

			#region ГП
			GPPerson.PreRender += new EventHandler(GPPerson_PreRender);
			GPPerson.V3EV_BeforeSearch += new EventHandler(Person_V3EV_BeforeSearch);
			GPPerson.V3EV_Changed += new ChangedEventHandler(GPPerson_V3EV_Changed);
			GPPersonWesel.V3EV_Changed += new ChangedEventHandler(GPPersonWesel_V3EV_Changed);

			//if (akt.GPPersonDataField.IsRequired) GPPersonData.V3EV_Changed+=new V3.ChangedEventHandler(GPPersonData_V3EV_Changed);
			GPPersonNote.V3EV_Changed += new ChangedEventHandler(GPPersonNote_V3EV_Changed);
			#endregion

			#region Договора
			Dogovor.PreRender += new EventHandler(Dogovor_PreRender);
			Dogovor.V3EV_BeforeSearch += new EventHandler(Dogovor_V3EV_BeforeSearch);
			Dogovor.V3EV_Changed += new ChangedEventHandler(Dogovor_V3EV_Changed);

			Prilozhenie.PreRender += new EventHandler(Prilozhenie_PreRender);
			Prilozhenie.V3EV_BeforeSearch += new EventHandler(Prilozhenie_V3EV_BeforeSearch);
			Prilozhenie.V3EV_Changed += new ChangedEventHandler(Prilozhenie_V3EV_Changed);

			BillOfLading.PreRender += new EventHandler(BillOfLading_PreRender);
			BillOfLading.V3EV_BeforeSearch += new EventHandler(BillOfLading_V3EV_BeforeSearch);
			#endregion

			Distribution.PreRender += new EventHandler(Distribution_PreRender);
			Distribution.V3EV_BeforeSearch += new EventHandler(Distribution_V3EV_BeforeSearch);
			Distribution.V3EV_Changed += new ChangedEventHandler(Distribution_V3EV_Changed);

			#region Предоплата и платежки
			SchetPred.V3EV_BeforeSearch += new EventHandler(SchetPred_V3EV_BeforeSearch);
			SchetPred.V3EV_Changed += new V3.ChangedEventHandler(SchetPred_V3EV_Changed);
			SchetPred.PreRender += new EventHandler(SchetPred_PreRender);

			Platezhki.V3EV_BeforeSearch += new EventHandler(Platezhki_V3EV_BeforeSearch);
			Platezhki.V3EV_Changed += new V3.ChangedEventHandler(Platezhki_V3EV_Changed);
			#endregion
		}


		void SetControlFocusOrder()
		{
			if (akt.New)
				ctrlAfterNumber = DocDate;
			DocName.NextControl = DateProvodki;
			DateProvodki.NextControl = Currency;

			Currency.NextControl = Ispolnitel;
			Ispolnitel.NextControl = IspolnitelBS;
			IspolnitelBS.NextControl = IspolnitelSuper;

			IspolnitelSuper.NextControl = BuhgalterID;
			BuhgalterID.NextControl = BuhgalterTextAccountID;
			BuhgalterTextAccountID.NextControl = Zakazchik;

			IspolnitelSuperFIO.NextControl = IspolnitelSuperPost;
			IspolnitelSuperPost.NextControl = BuhgalterID;

			BuhgalterText.NextControl = BuhgalterTextAccountID;
			BuhgalterTextAccount.NextControl = Zakazchik;

			Zakazchik.NextControl = ZakazchikSuper;
			ZakazchikSuper.NextControl = Dogovor;

			Dogovor.NextControl = Prilozhenie;
			Prilozhenie.NextControl = BillOfLading;
			BillOfLading.NextControl = SchetPred;

			SchetPred.NextControl = Platezhki;
			Platezhki.NextControl = GOPerson;

			GOPerson.NextControl = GOPersonWesel;
			GOPersonWesel.NextControl = GOPersonNote;
			GOPersonNote.NextControl = GPPerson;

			GPPerson.NextControl = GPPersonWesel;
			GPPersonWesel.NextControl = GPPersonNote;

			GPPersonNote.NextControl = Distribution;

			Distribution.NextControl = Primechanie;
		}

		void SetReadOnly()
		{
			CorrectingDoc.ReadOnly =
				DateProvodki.ReadOnly =
				Primechanie.ReadOnly = !DocEditable;

			Currency.ReadOnly =
				GPPersonData.ReadOnly =
				GOPersonData.ReadOnly =
				Ispolnitel.ReadOnly =
				IspolnitelSuper.ReadOnly =
				IspolnitelSuperFIO.ReadOnly =
				IspolnitelSuperPost.ReadOnly =
				IspolnitelBS.ReadOnly =
				IspolnitelBSData.ReadOnly =
				BuhgalterID.ReadOnly =
				BuhgalterText.ReadOnly =
				BuhgalterTextAccountID.ReadOnly =
				BuhgalterTextAccount.ReadOnly =
				ZakazchikSuper.ReadOnly =
				ZakazchikSuperFIO.ReadOnly =
				ZakazchikSuperPost.ReadOnly =
				Zakazchik.ReadOnly =
				GOPerson.ReadOnly =
				GPPerson.ReadOnly =
				GOPersonWesel.ReadOnly =
				GOPersonNote.ReadOnly =
				GOPersonData.ReadOnly =
				GPPersonWesel.ReadOnly =
				GPPersonNote.ReadOnly =
				GPPersonData.ReadOnly =
				Dogovor.ReadOnly = Prilozhenie.ReadOnly = BillOfLading.ReadOnly =
				SchetPred.ReadOnly = Platezhki.ReadOnly =
				Distribution.ReadOnly =
					!DocEditable || akt._CorrectingDoc.Length > 0 || akt.IsCorrected;

			//flagCorrecting.ReadOnly = CorrectingDoc.ReadOnly = SequelFakturaExists();		выполняется проверка непосредственно при попытке изменения значений контроллов
		}

		void SetInitValue()
		{
			Ispolnitel.WeakList = akt._Persons;
			Zakazchik.WeakList = akt._Persons;


			if (!postRequest)
			{
				if (!DocEditable && !IsPrintVersion)
				{
					if (akt.New || !IsInDocView)
						V3CS_SetFocus("DocNumber");

				}

				int docId = DocId;
				int parentId = ParentId;
				int accessId = AccessId;
				int hotelId = HotelId;
				bool fl = true;
				if (akt.New || akt.DataUnavailable)
				{
					V2.Docs.Doc d = null;
					if (accessId != 0)
						SetAktDataBy_Access(accessId);
					else if (parentId != 0)
					{
						d = new V2.Docs.Doc(parentId.ToString());
						//if (!d.Unavailable&&!d.DataUnavailable&&d._Type.Equals(Kesco.Lib.Web.DocTypes.DocType._ActUSL)) RefreshWithWait("CopyAkt","Подождите, идет копирование документа...");
						if (!d.Unavailable && !d.DataUnavailable && d._Type.Equals(Kesco.Lib.Web.DocTypes.DocType._ActUSL))
							SetAktDataBy_Akt(d);
					}
					else if (hotelId != 0)
						SetAktDataBy_HotelInfo();
					else
					{
						if (docId != 0)
						{
							d = new V2.Docs.Doc(docId.ToString());
							if (d.Unavailable)
								fl = false;
							//if (d.DataUnavailable) fl=false;

							if (fl)
							{
								switch (d._Type)
								{

									case Kesco.Lib.Web.DocTypes.DocType._RWKvitanciya:
										fl = false;
										FillAktBy_RWKvitanciya(d._ID);
										break;
									case Kesco.Lib.Web.DocTypes.DocType._SchetPredoplata:
										fl = false;
										FillAktBy_SchetPredoplata(d._ID);
										break;

								}
							}

						}
						else
							FillAktByDogovor();
					}
				}

				if (!fl)
					return;
				V2.Docs.USL.FactUsl[] usls = akt.Usls;
				foreach (V2.Docs.USL.FactUsl sl in usls)
				{
					sl.LongLiver = true;

				}
			}
		}

		void ChangeHTMLTextByID(string _id)
		{
			if (akt._HTMLText.Length == 0)
				return;

			//Match m = Regex.Match(akt._HTMLText,"<span class=spnRQ id=Akt"+_id+"(.+?)>(.+?)</span>",RegexOptions.IgnoreCase);

			//	V3CS_Alert(m.Value);
			string _replaceText = "";
			switch (_id)
			{
				case "020000":
					_replaceText = akt.GetNumberDoc();
					break;
				case "030000":
					_replaceText = akt.GetDateString("дата документа");
					break;
				case "040000":
					_replaceText = akt.GetDogovorName("договор");
					break;
				case "050000":
					_replaceText = akt.GetPersonName(akt._Ispolnitel, 5, "название исполнителя");
					break;
				case "060000":
					_replaceText = akt.GetPersonName(akt._Zakazchik, 6, "название заказчика");
					break;
			}

			akt._HTMLText = Regex.Replace(akt._HTMLText, "<span class=spnRQ id=Akt" + _id + "(.+?)>(.+?)</span>", _replaceText, RegexOptions.IgnoreCase);
		}

		private void SetDocSigners()
		{
			SetDocSigners(1);
		}
		private void SetDocSigners(int inx)
		{
			if (akt._Ispolnitel.Length == 0)
				return;
			DataTable dt = akt.GetDocSigners(inx);
			if (dt.Rows.Count == 0)
				return;

			if (inx == 1)
			{
				if (akt._IspolnitelSuper.Length == 0)
					akt._IspolnitelSuper = dt.Rows[0]["Text50_1"].ToString();
				if (akt._IspolnitelSuperPost.Length == 0)
					akt._IspolnitelSuperPost = dt.Rows[0]["Text100_3"].ToString();

				if (akt._BuhgalterText.Length == 0)
					akt._BuhgalterText = dt.Rows[0]["Text50_3"].ToString();
				if (akt._BuhgalterTextAccount.Length == 0)
					akt._BuhgalterTextAccount = dt.Rows[0]["Text50_4"].ToString();
			}
			else
			{
				if (akt._ZakazchikSuper.Length == 0)
					akt._ZakazchikSuper = dt.Rows[0]["Text50_2"].ToString();
				if (akt._ZakazchikSuperPost.Length == 0)
					akt._ZakazchikSuperPost = dt.Rows[0]["Text100_4"].ToString();
			}
		}

		private void SetPagerVisible(bool vis)
		{
			JS.Write(string.Format("if (document.getElementById('divPager')) document.getElementById('divPager').style.display='{0}';", vis ? "block" : "none"));
		}
		private void SelectVagon(string dialogResult)
		{
			if (dialogResult == null)
			{
				// формирование параметров с ограничениями по ГО/ГП для проекта выбора отправок
				string sParams = "";
				if (akt._GOPerson.Length > 0)
					sParams += "&goperson=" + akt._GOPerson;
				if (akt._GOPerson.Length > 0)
					sParams += "&gpperson=" + akt._GPPerson;
				if (akt._GOPersonWesel.Length > 0)
					sParams += "&gowesel=" + akt._GOPersonWesel;
				if (akt._GOPersonWesel.Length > 0)
					sParams += "&gpwesel=" + akt._GPPersonWesel;

				if (akt.New || akt.DataUnavailable)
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
						akt._ID,
						AddJSArg(new DialogWindowFeatures(800, 650, true, true).ToString()),
						sParams);
				}
			}
			else if (dialogResult.Length > 0)
			{
				string distinctValue = "", sameValueTTN = "";

				#region Проверка идентичности ГО/ГП, транспортных узлов в выбранных отправках

				StringDictionary values = new StringDictionary();
				akt.GetAllGPersonsByGUID(dialogResult, ref values);

				if (values.ContainsKey("кодго"))
				{
					StringCollection colGO = Kesco.Lib.Web.ConvertExtention.Convert.Str2Collection(values["кодго"]);
					switch (colGO.Count)
					{
						case 0:
							break;
						case 1:
							if (akt._GOPerson.Length > 0 && !colGO.Contains(akt._GOPerson))
								sameValueTTN += (sameValueTTN.Length > 0 ? ", " : "") + akt.GOPersonField.ToString();
							break;
						case 2:
							if (akt._GOPerson.Length > 0)
							{
								if (!colGO.Contains(""))
									distinctValue += (distinctValue.Length > 0 ? ", " : "") + akt.GOPersonField.ToString();
								sameValueTTN += (sameValueTTN.Length > 0 ? ", " : "") + akt.GOPersonField.ToString();
							}
							break;
						default:
							if (akt._GOPerson.Length > 0)
							{
								distinctValue += (distinctValue.Length > 0 ? ", " : "") + akt.GOPersonField.ToString();
								sameValueTTN += (sameValueTTN.Length > 0 ? ", " : "") + akt.GOPersonField.ToString();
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
							if (akt._GPPerson.Length > 0 && !colGP.Contains(akt._GPPerson))
								sameValueTTN += (sameValueTTN.Length > 0 ? ", " : "") + akt.GPPersonField.ToString();
							break;
						case 2:
							if (akt._GPPerson.Length > 0)
							{
								if (!colGP.Contains(""))
									distinctValue += (distinctValue.Length > 0 ? ", " : "") + akt.GPPersonField.ToString();
								sameValueTTN += (sameValueTTN.Length > 0 ? ", " : "") + akt.GPPersonField.ToString();
							}
							break;
						default:
							if (akt._GPPerson.Length > 0)
							{
								distinctValue += (distinctValue.Length > 0 ? ", " : "") + akt.GPPersonField.ToString();
								sameValueTTN += (sameValueTTN.Length > 0 ? ", " : "") + akt.GPPersonField.ToString();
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
							if (akt._GOPersonWesel.Length > 0 && !colGOWesel.Contains(akt._GOPersonWesel))
								sameValueTTN += (sameValueTTN.Length > 0 ? ", " : "") + akt.GOPersonWeselField.ToString();
							break;
						case 2:
							if (akt._GOPersonWesel.Length > 0)
							{
								if (!colGOWesel.Contains(""))
									distinctValue += (distinctValue.Length > 0 ? ", " : "") + akt.GOPersonWeselField.ToString();
								sameValueTTN += (sameValueTTN.Length > 0 ? ", " : "") + akt.GOPersonWeselField.ToString();
							}
							break;
						default:
							if (akt._GOPersonWesel.Length > 0)
							{
								distinctValue += (distinctValue.Length > 0 ? ", " : "") + akt.GOPersonWeselField.ToString();
								sameValueTTN += (sameValueTTN.Length > 0 ? ", " : "") + akt.GOPersonWeselField.ToString();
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
							if (akt._GPPersonWesel.Length > 0 && !colGPWesel.Contains(akt._GPPersonWesel))
								sameValueTTN += (sameValueTTN.Length > 0 ? ", " : "") + akt.GPPersonWeselField.ToString();
							break;
						case 2:
							if (akt._GPPersonWesel.Length > 0)
							{
								if (!colGPWesel.Contains(""))
									distinctValue += (distinctValue.Length > 0 ? ", " : "") + akt.GPPersonWeselField.ToString();
								sameValueTTN += (sameValueTTN.Length > 0 ? ", " : "") + akt.GPPersonWeselField.ToString();
							}
							break;
						default:
							if (akt._GPPersonWesel.Length > 0)
							{
								distinctValue += (distinctValue.Length > 0 ? ", " : "") + akt.GPPersonWeselField.ToString();
								sameValueTTN += (sameValueTTN.Length > 0 ? ", " : "") + akt.GPPersonWeselField.ToString();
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

				if (akt.New || akt.DataUnavailable)
				{
					if (CheckBeforeEditPosition())
					{

						OpenInDocView = false;
						Save();

						Session["NewAktUSL2"] = "1";
						Session["TempGUID"] = dialogResult;


					}
				}
				else
				{
					JS.Write("doSrvCmd('SelectUslugi',{0},'guid','{1}');", akt.ID, dialogResult);
				}
			}
		}



		/// <summary>
		/// Приведение числа к строковому представлению с указанной точностью. В случае, если точность приведет к усечению числа, она будет повышена до хранящегося значения.
		/// </summary>
		/// <param name="d">приводимое к строке число</param>
		/// <param name="scale">точность - количество знаков после запятой</param>
		/// <returns>строковое представление числа</returns>
		protected string GetDecimalString(decimal d, int scale)
		{
			string res = "";

			if (scale < 0)
				scale = 0;
			if (System.Decimal.Subtract(d, System.Decimal.Round(d, scale)) != 0)
				res = d.ToString();
			else
				res = d.ToString("N" + scale);

			return res;
		}

		#endregion
	}
}
