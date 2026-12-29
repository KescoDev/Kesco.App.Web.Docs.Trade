using System;
using System.Collections.Specialized;
using System.IO;
using Kesco.Lib.Web.DataObjectModel.Business.V2.Docs.Filter;
using Kesco.Lib.Web.DBManager;
using V2 = Kesco.Lib.Web.DataObjectModel.Business.V2;
using V3 = Kesco.Lib.Web.DataObjectModel.Web.V3;


namespace Trade
{
	public partial class List : V3.Page
	{
		public delegate void D1 ();
		public class X
		{
			V3.Binder binder;
			D1 refreshDelegate;

			public void D(V3.KescoControl sender, V3.ChangedEventArgs e)
			{
				binder.Value=CollectionSelectChanged(sender,e,binder.Value);
				refreshDelegate();
			}
			string CollectionSelectChanged(V3.KescoControl sender,V3.ChangedEventArgs e, string _ids)
			{
				V3.Select kesSel=(V3.Select)sender;
				StringCollection col = Kesco.Lib.Web.ConvertExtention.Convert.Str2Collection(_ids);
				if(!col.Contains(e.NewValue)) col.Add(e.NewValue);
				kesSel.Value="";
				kesSel.ValueText="";
				return Kesco.Lib.Web.ConvertExtention.Convert.Collection2Str(col);
			}


			public X(V3.Binder binder, D1 refreshDelegate)
			{
				this.binder=binder;
				this.refreshDelegate=refreshDelegate;
			}
		}


		#region Declare Control


		#endregion

		public V2.Docs.Filter.FilterMrisUsl f;

		void SetBinder()
		{

			#region Flags

			EFFlag.Binder =new V3.Binder(f, "_EFFlag");
			ImgDocFlag.Binder =new V3.Binder(f, "_ImgDocFlag");

			FOFlag.Binder = new V3.Binder(f, "_FOFlag");

			Sign0Flag.Binder =new V3.Binder(f, "_Sign0Flag");
			SignMeFlag.Binder =new V3.Binder(f, "_SignMeFlag");
			SignEmlFlag.Binder =new V3.Binder(f, "_SignEmlFlag");
			SignNoEmlFlag.Binder =new V3.Binder(f, "_SignNoEmlFlag");
			Sign1Flag.Binder =new V3.Binder(f, "_Sign1Flag");


			SumFlag.Binder =new V3.Binder(f, "_SumFlag");
			SumMrisFlag.Binder =new V3.Binder(f, "_SumMrisFlag");

			TypeFlag.Binder =new V3.Binder(f, "_TypeFlag");
			DocNameFlag.Binder =new V3.Binder(f, "_DocNameFlag");
			KolFlag.Binder =new V3.Binder(f, "_KolFlag");
			KolMrisFlag.Binder =new V3.Binder(f, "_KolMrisFlag");

			ProdavetsFlag.Binder=new V3.Binder(f, "_ProdavetsFlag");
			PokupatelFlag.Binder=new V3.Binder(f, "_PokupatelFlag");
			GOFlag.Binder=new V3.Binder(f, "_GOFlag");
			GPFlag.Binder=new V3.Binder(f, "_GPFlag");

			DogovorFlag.Binder=new V3.Binder(f, "_DogovorFlag");
			PrilFlag.Binder=new V3.Binder(f, "_PrilFlag");
			OtherParentFlag.Binder=new V3.Binder(f, "_OtherParentFlag");
			SchetFlag.Binder=new V3.Binder(f, "_SchetFlag");
			InvoiceFlag.Binder=new V3.Binder(f, "_InvoiceFlag");
			OtherChildFlag.Binder=new V3.Binder(f, "_OtherChildFlag");
			GOWeselFlag.Binder=new V3.Binder(f, "_GOWeselFlag");
			GPWeselFlag.Binder=new V3.Binder(f, "_GPWeselFlag");
			MrisSaleFlag.Binder=new V3.Binder(f, "_MrisSaleFlag");
			FactUslFlag.Binder=new V3.Binder(f, "_FactUslFlag");
			SkladToFlag.Binder=new V3.Binder(f, "_SkladToFlag");
			SkladFromFlag.Binder=new V3.Binder(f, "_SkladFromFlag");
			NumberFlag.Binder =new V3.Binder(f, "_NumberFlag");

			CurFlag.Binder =new V3.Binder(f, "_CurFlag");

			#endregion

			#region IN
			ProdavetsIn.Binder=new V3.Binder(f, "_ProdavetsIn");
			PokupatelIn.Binder=new V3.Binder(f, "_PokupatelIn");
			GOIn.Binder=new V3.Binder(f, "_GOIn");
			GPIn.Binder=new V3.Binder(f, "_GPIn");

			DogovorIn.Binder=new V3.Binder(f, "_DogovorIn");
			PrilIn.Binder=new V3.Binder(f, "_PrilIn");
			OtherParentIn.Binder=new V3.Binder(f, "_OtherParentIn");
			SchetIn.Binder=new V3.Binder(f, "_SchetIn");
			InvoiceIn.Binder=new V3.Binder(f, "_InvoiceIn");
			OtherChildIn.Binder=new V3.Binder(f, "_OtherChildIn");
			GOWeselIn.Binder=new V3.Binder(f, "_GOWeselIn");
			GPWeselIn.Binder=new V3.Binder(f, "_GPWeselIn");
			MrisSaleIn.Binder=new V3.Binder(f, "_MrisSaleIn");
			FactUslIn.Binder=new V3.Binder(f, "_FactUslIn");

			SkladToIn.Binder=new V3.Binder(f, "_SkladToIn");
			SkladFromIn.Binder=new V3.Binder(f, "_SkladFromIn");
			CurIn.Binder=new V3.Binder(f, "_CurIn");

			#endregion


			idDoc.Binder=new V3.Binder(f,"_idDoc");
			EF.Binder =new V3.Binder(f, "_EF");
			ImgDoc.Binder =new V3.Binder(f, "_ImgDoc");

			FO.Binder =new V3.Binder(f, "_FO");

			SignMe.Binder =new V3.Binder(f, "_SignMe");
			Sign1.Binder =new V3.Binder(f, "_Sign1");
			Sign0.Binder =new V3.Binder(f, "_Sign0");
			SignEml.Binder =new V3.Binder(f, "_SignEml");
			SignNoEml.Binder =new V3.Binder(f, "_SignNoEml");

			KolFrom.Binder =new V3.Binder(f, "_KolFrom");
			KolTo.Binder =new V3.Binder(f, "_KolTo");
			KolMrisFrom.Binder =new V3.Binder(f, "_KolMrisFrom");
			KolMrisTo.Binder =new V3.Binder(f, "_KolMrisTo");

			SumFrom.Binder =new V3.Binder(f, "_SumFrom");
			SumTo.Binder =new V3.Binder(f, "_SumTo");

			SumMrisFrom.Binder =new V3.Binder(f, "_SumMrisFrom");
			SumMrisTo.Binder =new V3.Binder(f, "_SumMrisTo");

			Type.Binder =new V3.Binder(f, "_Type");
			DocName.Binder=new V3.Binder(f, "_DocName");
			DateFrom.Binder=new V3.Binder(f, "_DateFrom");
			DateTo.Binder=new V3.Binder(f, "_DateTo");
			periodType.Binder=new V3.Binder(f, "_PeriodType");
			HowSearch.Binder=new V3.Binder(f, "_HowSearch");
			Number.Binder=new V3.Binder(f, "_Number");
			Cur.Binder=new V3.Binder(f, "_Cur");
		}

		void SetDataSource()
		{
			if (!postRequest)
			{
				HowSearch.Items.Add("1","начинается с");
				HowSearch.Items.Add("2","содержит");

				V2.Resources.Currency.FillItems(Cur.Items);
				Cur.Items.Add("0","у.е.");

				#region In

				ProdavetsIn.Items.Add("1","="); ProdavetsIn.Items.Add("2","<>");
				PokupatelIn.Items.Add("1","="); PokupatelIn.Items.Add("2","<>");
				GOIn.Items.Add("1","="); GOIn.Items.Add("2","<>");
				GPIn.Items.Add("1","="); GPIn.Items.Add("2","<>");
				DogovorIn.Items.Add("1","="); DogovorIn.Items.Add("2","<>");
				PrilIn.Items.Add("1","="); PrilIn.Items.Add("2","<>");
				OtherParentIn.Items.Add("1","="); OtherParentIn.Items.Add("2","<>");
				SchetIn.Items.Add("1","="); SchetIn.Items.Add("2","<>");
				InvoiceIn.Items.Add("1","="); InvoiceIn.Items.Add("2","<>");
				OtherChildIn.Items.Add("1","="); OtherChildIn.Items.Add("2","<>");
				GOWeselIn.Items.Add("1","="); GOWeselIn.Items.Add("2","<>");
				GPWeselIn.Items.Add("1","="); GPWeselIn.Items.Add("2","<>");
				FactUslIn.Items.Add("1","="); FactUslIn.Items.Add("2","<>");
				MrisSaleIn.Items.Add("1","="); MrisSaleIn.Items.Add("2","<>");

				SkladFromIn.Items.Add("1","="); SkladFromIn.Items.Add("2","<>");
				SkladToIn.Items.Add("1","="); SkladToIn.Items.Add("2","<>");
				CurIn.Items.Add("1","="); CurIn.Items.Add("2","<>");

				#endregion
			}

			V3.Dso4Select.TRWesel dsoGOWesel;
			GOWesel.DataSource = dsoGOWesel = new V3.Dso4Select.TRWesel();

			V3.Dso4Select.TRWesel dsoGPWesel;
			GPWesel.DataSource=dsoGPWesel=new V3.Dso4Select.TRWesel();


			NameValueCollection items = new NameValueCollection();

			items.Add("1","за день");
			items.Add("2","за неделю");
			items.Add("3","за месяц");
			items.Add("4","за квартал");
			items.Add("5","за год");
			items.Add("6","произвольно");

			periodType.DataSource = new V3.Dso4Select.Static(items);
		}


		void SetValidators()
		{
		}

		void SetConstFilter()
		{
			Dogovor.DataSource.Type.ItemFlagsDefault=FOptItemFlags.Equals|FOptItemFlags.SameAs|FOptItemFlags.ChildOf;
			Dogovor.DataSource.Type.Add(int.Parse(Kesco.Lib.Web.DocTypes.DocType._Dogovor));
			Dogovor.DataSource.Type.Add(int.Parse(Kesco.Lib.Web.DocTypes.DocType._SchetPredoplata));
			Dogovor.DataSource.Type.Fixed=Dogovor.DataSource.Type.Enabled=true;

			Pril.DataSource.Type.ItemFlagsDefault=FOptItemFlags.Equals|FOptItemFlags.SameAs|FOptItemFlags.ChildOf;
			Pril.DataSource.Type.Add(int.Parse(Kesco.Lib.Web.DocTypes.DocType._DogovorPrilozhenie));
			Pril.DataSource.Type.Fixed=Pril.DataSource.Type.Enabled=true;

			Schet.DataSource.Type.ItemFlagsDefault=FOptItemFlags.Equals|FOptItemFlags.ChildOf;
			Schet.DataSource.Type.Add(int.Parse(Kesco.Lib.Web.DocTypes.DocType._SchetFaktura));
			Schet.DataSource.Type.Fixed=Schet.DataSource.Type.Enabled=true;

			Invoice.DataSource.Type.ItemFlagsDefault=FOptItemFlags.Equals|FOptItemFlags.ChildOf;
			Invoice.DataSource.Type.Add(int.Parse(Kesco.Lib.Web.DocTypes.DocType._Invoice));
			Invoice.DataSource.Type.Fixed=Invoice.DataSource.Type.Enabled=true;

			Type.DataSource.IDs.Add(int.Parse(Kesco.Lib.Web.DocTypes.DocType._ActUSL));
			Type.DataSource.IDs.Add(int.Parse(Kesco.Lib.Web.DocTypes.DocType._TTN));
			Type.DataSource.IDs.Fixed=Type.DataSource.IDs.Enabled=true;

			DocName.MaxLength = 100;

			SkladFrom.DataSource.Type.Add( V2.Persons.SkladType._Virt );
			SkladFrom.DataSource.Type.Add( V2.Persons.SkladType._SkladProduced );
			SkladFrom.DataSource.Type.Add( V2.Persons.SkladType._SkladMaterials );
			SkladFrom.DataSource.Type.Add( V2.Persons.SkladType._Sklad );
			SkladFrom.DataSource.Type.Fixed = SkladFrom.DataSource.Type.Enabled = true;

			SkladTo.DataSource.Type.Add( V2.Persons.SkladType._Virt );
			SkladTo.DataSource.Type.Add( V2.Persons.SkladType._SkladProduced );
			SkladTo.DataSource.Type.Add( V2.Persons.SkladType._SkladMaterials );
			SkladTo.DataSource.Type.Add( V2.Persons.SkladType._Sklad );
			SkladTo.DataSource.Type.Fixed = SkladTo.DataSource.Type.Enabled = true;
		}
		void SetHandlers()
		{

			#region BeforeSearch
			Dogovor.V3EV_BeforeSearch+=new EventHandler(Dogovor_V3EV_BeforeSearch);
			Schet.V3EV_BeforeSearch+=new EventHandler(Schet_V3EV_BeforeSearch);
			Invoice.V3EV_BeforeSearch+=new EventHandler(Invoice_V3EV_BeforeSearch);
			Pril.V3EV_BeforeSearch+=new EventHandler(Pril_V3EV_BeforeSearch);
			#endregion

			#region Changed
			idDoc.V3EV_Changed+=new V3.ChangedEventHandler(idDoc_V3EV_Changed);
			periodType.V3EV_Changed+=new V3.ChangedEventHandler(period_V3EV_Changed);
			DateFrom.V3EV_Changed+=new V3.ChangedEventHandler(DateFrom_V3EV_Changed);
			DateTo.V3EV_Changed+=new V3.ChangedEventHandler(DateTo_V3EV_Changed);

			Prodavets.V3EV_Changed+=new V3.ChangedEventHandler(new X(new V3.Binder(f,"_Prodavets"),new D1(V3CS_RefreshProdavetsData)).D);
			Pokupatel.V3EV_Changed+=new V3.ChangedEventHandler(new X(new V3.Binder(f,"_Pokupatel"),new D1(V3CS_RefreshPokupatelData)).D);
			GO.V3EV_Changed+=new V3.ChangedEventHandler(new X(new V3.Binder(f,"_GO"),new D1(V3CS_RefreshGOData)).D);
			GP.V3EV_Changed+=new V3.ChangedEventHandler(new X(new V3.Binder(f,"_GP"),new D1(V3CS_RefreshGPData)).D);


			Dogovor.V3EV_Changed+=new V3.ChangedEventHandler(new X(new V3.Binder(f,"_Dogovor"),new D1(V3CS_RefreshDogovorData)).D);;
			Pril.V3EV_Changed+=new V3.ChangedEventHandler(new X(new V3.Binder(f,"_Pril"),new D1(V3CS_RefreshPrilData)).D);
			OtherParent.V3EV_Changed+=new V3.ChangedEventHandler(new X(new V3.Binder(f,"_OtherParent"),new D1(V3CS_RefreshOtherParentData)).D);


			Schet.V3EV_Changed+=new V3.ChangedEventHandler(new X(new V3.Binder(f,"_Schet"),new D1(V3CS_RefreshSchetData)).D);
			Invoice.V3EV_Changed+=new V3.ChangedEventHandler(new X(new V3.Binder(f,"_Invoice"),new D1(V3CS_RefreshInvoiceData)).D);
			OtherChild.V3EV_Changed+=new V3.ChangedEventHandler(new X(new V3.Binder(f,"_OtherChild"),new D1(V3CS_RefreshOtherChildData)).D);


			GOWesel.V3EV_Changed+=new V3.ChangedEventHandler(new X(new V3.Binder(f,"_GOWesel"),new D1(V3CS_RefreshGOWeselData)).D);
			GPWesel.V3EV_Changed+=new V3.ChangedEventHandler(new X(new V3.Binder(f,"_GPWesel"),new D1(V3CS_RefreshGPWeselData)).D);

			MrisSale.V3EV_Changed+=new V3.ChangedEventHandler(new X(new V3.Binder(f,"_MrisSale"),new D1(V3CS_RefreshMrisSaleData)).D);
			FactUsl.V3EV_Changed+=new V3.ChangedEventHandler(new X(new V3.Binder(f,"_FactUsl"),new D1(V3CS_RefreshFactUslData)).D);

			SkladTo.V3EV_Changed+=new V3.ChangedEventHandler(new X(new V3.Binder(f,"_SkladTo"),new D1(V3CS_RefreshSkladToData)).D);
			SkladFrom.V3EV_Changed+=new V3.ChangedEventHandler(new X(new V3.Binder(f,"_SkladFrom"),new D1(V3CS_RefreshSkladFromData)).D);

			ItemsPerPage.V3EV_Changed+=new V3.ChangedEventHandler(ItemsPerPage_V3EV_Changed);
			PageNum.V3EV_Changed+=new V3.ChangedEventHandler(PageNum_V3EV_Changed);

			#endregion


			#region Flag
			ProdavetsFlag.V3EV_Changed+=new V3.ChangedEventHandler(ProdavetsFlag_V3EV_Changed);
			PokupatelFlag.V3EV_Changed+=new V3.ChangedEventHandler(PokupatelFlag_V3EV_Changed);
			GOFlag.V3EV_Changed+=new V3.ChangedEventHandler(GOFlag_V3EV_Changed);
			GPFlag.V3EV_Changed+=new V3.ChangedEventHandler(GPFlag_V3EV_Changed);
			DogovorFlag.V3EV_Changed+=new V3.ChangedEventHandler(DogovorFlag_V3EV_Changed);
			PrilFlag.V3EV_Changed+=new V3.ChangedEventHandler(PrilFlag_V3EV_Changed);
			OtherParentFlag.V3EV_Changed+=new V3.ChangedEventHandler(OtherParentFlag_V3EV_Changed);
			SchetFlag.V3EV_Changed+=new V3.ChangedEventHandler(SchetFlag_V3EV_Changed);
			InvoiceFlag.V3EV_Changed+=new V3.ChangedEventHandler(InvoiceFlag_V3EV_Changed);
			OtherChildFlag.V3EV_Changed+=new V3.ChangedEventHandler(OtherChildFlag_V3EV_Changed);
			GOWeselFlag.V3EV_Changed+=new V3.ChangedEventHandler(GOWeselFlag_V3EV_Changed);
			GPWeselFlag.V3EV_Changed+=new V3.ChangedEventHandler(GPWeselFlag_V3EV_Changed);
			FactUslFlag.V3EV_Changed+=new V3.ChangedEventHandler(FactUslFlag_V3EV_Changed);
			MrisSaleFlag.V3EV_Changed+=new V3.ChangedEventHandler(MrisSaleFlag_V3EV_Changed);

			SkladToFlag.V3EV_Changed+=new V3.ChangedEventHandler(SkladToFlag_V3EV_Changed);
			SkladFromFlag.V3EV_Changed+=new V3.ChangedEventHandler(SkladFromFlag_V3EV_Changed);

			NumberFlag.V3EV_Changed+=new V3.ChangedEventHandler(NumberFlag_V3EV_Changed);

			Sign0Flag.V3EV_Changed+=new V3.ChangedEventHandler(Sign0Flag_V3EV_Changed);
		 	Sign1Flag.V3EV_Changed+=new V3.ChangedEventHandler(Sign1Flag_V3EV_Changed);
			SignMeFlag.V3EV_Changed+=new V3.ChangedEventHandler(SignMeFlag_V3EV_Changed);
			SignEmlFlag.V3EV_Changed+=new V3.ChangedEventHandler(SignEmlFlag_V3EV_Changed);
			SignNoEmlFlag.V3EV_Changed+=new V3.ChangedEventHandler(SignNoEmlFlag_V3EV_Changed);
			SumFlag.V3EV_Changed+=new V3.ChangedEventHandler(SumFlag_V3EV_Changed);
			SumMrisFlag.V3EV_Changed+=new V3.ChangedEventHandler(SumMrisFlag_V3EV_Changed);
			TypeFlag.V3EV_Changed+=new V3.ChangedEventHandler(TypeFlag_V3EV_Changed);
			DocNameFlag.V3EV_Changed+=new V3.ChangedEventHandler(DocNameFlag_V3EV_Changed);
			KolFlag.V3EV_Changed+=new V3.ChangedEventHandler(KolFlag_V3EV_Changed);
			KolMrisFlag.V3EV_Changed+=new V3.ChangedEventHandler(KolMrisFlag_V3EV_Changed);

			EFFlag.V3EV_Changed+=new V3.ChangedEventHandler(EFFlag_V3EV_Changed);
			ImgDocFlag.V3EV_Changed+=new V3.ChangedEventHandler(ImgDocFlag_V3EV_Changed);

			FOFlag.V3EV_Changed+=new V3.ChangedEventHandler(FOFlag_V3EV_Changed);

			CurFlag.V3EV_Changed+=new V3.ChangedEventHandler(CurFlag_V3EV_Changed);
			#endregion
		}

		void SetControlFocusOrder()
		{

		}
		void SetMasterControl()
		{

		}
		void SetReadOnly()
		{
			Prodavets.ReadOnly=ProdavetsIn.ReadOnly=f._ProdavetsFlag.Equals("0");
			Pokupatel.ReadOnly=PokupatelIn.ReadOnly=f._PokupatelFlag.Equals("0");
			GO.ReadOnly=GOIn.ReadOnly=f._GOFlag.Equals("0");
			GP.ReadOnly=GPIn.ReadOnly=f._GPFlag.Equals("0");

			Dogovor.ReadOnly=DogovorIn.ReadOnly=f._DogovorFlag.Equals("0");
			Pril.ReadOnly=PrilIn.ReadOnly=f._PrilFlag.Equals("0");
			OtherParent.ReadOnly=OtherParentIn.ReadOnly=f._OtherParentFlag.Equals("0");
			Schet.ReadOnly=SchetIn.ReadOnly=f._SchetFlag.Equals("0");
			Invoice.ReadOnly=InvoiceIn.ReadOnly=f._InvoiceFlag.Equals("0");
			OtherChild.ReadOnly=OtherChildIn.ReadOnly=f._OtherChildFlag.Equals("0");
			GOWesel.ReadOnly=GOWeselIn.ReadOnly=f._GOWeselFlag.Equals("0");
			GPWesel.ReadOnly=GPWeselIn.ReadOnly=f._GPWeselFlag.Equals("0");
			FactUsl.ReadOnly=FactUslIn.ReadOnly=f._FactUslFlag.Equals("0");
			MrisSale.ReadOnly=MrisSaleIn.ReadOnly=f._MrisSaleFlag.Equals("0");
			SkladFrom.ReadOnly=SkladFromIn.ReadOnly=f._SkladFromFlag.Equals("0");
			SkladTo.ReadOnly=SkladToIn.ReadOnly=f._SkladToFlag.Equals("0");
			Number.ReadOnly=HowSearch.ReadOnly=f._NumberFlag.Equals("0");


			Sign0.ReadOnly=f._Sign0Flag.Equals("0");
			SignMe.ReadOnly=f._SignMeFlag.Equals("0");
			SignEml.ReadOnly=f._SignEmlFlag.Equals("0");
			SignNoEml.ReadOnly=f._SignNoEmlFlag.Equals("0");
			Sign1.ReadOnly=f._Sign1Flag.Equals("0");

			Type.ReadOnly=f._TypeFlag.Equals("0");
			DocName.ReadOnly=f._DocNameFlag.Equals("0");
			KolFrom.ReadOnly=KolTo.ReadOnly=f._KolFlag.Equals("0");
			KolMrisFrom.ReadOnly=KolMrisTo.ReadOnly=f._KolMrisFlag.Equals("0");
			SumFrom.ReadOnly=SumTo.ReadOnly=f._SumFlag.Equals("0");
			SumMrisFrom.ReadOnly=SumMrisTo.ReadOnly=f._SumMrisFlag.Equals("0");

			EF.ReadOnly=f._EFFlag.Equals("0");
			ImgDoc.ReadOnly=f._ImgDocFlag.Equals("0");

			FO.ReadOnly=f._FOFlag.Equals("0");

			Cur.ReadOnly=CurIn.ReadOnly=f._CurFlag.Equals("0");
		}
		void SetInitValue()
		{
			if (!postRequest)
			{
				if (f._PeriodType.Length==0) periodType.Value = "6";
				if (f._HowSearch.Length==0)  HowSearch.Value = "1";

				if (f._ProdavetsIn.Length==0) f._ProdavetsIn="1";
				if (f._PokupatelIn.Length==0) f._PokupatelIn="1";
				if (f._GOIn.Length==0) f._GOIn="1";
				if (f._GPIn.Length==0) f._GPIn="1";
				if (f._DogovorIn.Length==0) f._DogovorIn="1";
				if (f._PrilIn.Length==0) f._PrilIn="1";
				if (f._OtherParentIn.Length==0) f._OtherParentIn="1";
				if (f._SchetIn.Length==0) f._SchetIn="1";
				if (f._InvoiceIn.Length==0) f._InvoiceIn="1";
				if (f._OtherChildIn.Length==0) f._OtherChildIn="1";
				if (f._GOWeselIn.Length==0) f._GOWeselIn="1";
				if (f._GPWeselIn.Length==0) f._GPWeselIn="1";
				if (f._FactUslIn.Length==0) f._FactUslIn="1";
				if (f._MrisSaleIn.Length==0) f._MrisSaleIn="1";

				if (f._SkladFromIn.Length==0) f._SkladFromIn="1";
				if (f._SkladToIn.Length==0) f._SkladToIn="1";
				if (f._CurIn.Length==0) f._CurIn="1";

				ItemsPerPage.Value="15";

				periodChange();
			}
		}


		protected override void V3_Init()
		{
			base.V3_Init();

			f = new V2.Docs.Filter.FilterMrisUsl();
			f.LongLiver=true;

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
			switch(name)
			{
				case "ShowFilterDetais":  V3CS_RefreshFilterDetails(); break;

				case "ShowDetailsProduct":  f.RefreshProductDetails(this,ElCmd.GetAttribute("arg0")); break;
				case "ShowDetailsUsl":  f.RefreshUslDetails(this,ElCmd.GetAttribute("arg0")); break;
				case "ShowItog":  ShowItog(ElCmd.GetAttribute("arg0")); break;
				case "ExportExcel": ExportExcel(); break;
				case "Sort": Sort(ElCmd.GetAttribute("arg0")); break;
				case "CheckDoc": CheckDoc(ElCmd.GetAttribute("arg0"),ElCmd.GetAttribute("arg1"),ElCmd.GetAttribute("arg2"),ElCmd.GetAttribute("arg3"));break;
				case "CheckAllByPage": CheckAllByPage(ElCmd.GetAttribute("arg0"), ElCmd.GetAttribute("arg1")); break;
				case "DistribSale":DistribSale(ElCmd.GetAttribute("arg0"),ElCmd.HasAttribute("arg1")?ElCmd.GetAttribute("arg1"):null); break;

				case "PrintListClear": PrintListClear(); break;
				case "PrintList": PrintList(ElCmd.GetAttribute("arg0")); break;
				case "SaveCols":  f._ColVisible = ElCmd.GetAttribute("arg0");  f._ColOrder = ElCmd.GetAttribute("arg1"); FilterApply(); break;
				case "Search" :  FilterApply(); break;
				case "next" : doDateNext(); break;
				case "prev" : doDatePrev(); break;
				case "FilterClear" : FilterClear(); break;
				case "FilterApply" : FilterApply(); break;
				case "RefreshGridWithWait" :RefreshGridWithWait(); break;
				case "RefreshGrid": RefreshGrid(); break;
				case "NavFirst": NavFirst();break;
				case "NavPrev": NavPrev();	break;
				case "NavNext": NavNext();	break;
				case "NavLast": NavLast();	break;
				default: base.V3_ProcessClientCommand (name); break;
			}
		}
		public void RefreshGridWithWait()
		{
			JS.Write("var g=document.getElementById('{0}');","divSearch");
			StringWriter w = new StringWriter();

			w.Write("<div style=\"position:relative;top:100px;left:120px;\" >");

			w.Write("<table><tr><td>");
			w.Write("<img src=\"?_rc=icon&src=Loading.gif\" n=\"0\" onload=\"if(n==0){n++;");
			w.Write("doSrvCmdAsync('RefreshGrid');");
			w.Write("}\"></td>");

			w.Write("<td>");
			w.Write("Подождите, идет загрузка данных...");
			w.Write("</td></tr></table>");
			w.Write("</div>");

			JS.Write("g.innerHTML='<div style=\"width:'+g.offsetWidth+'px;height:'+g.offsetHeight+'px;backgroundcolor:block;\">'+{0}+'</div>';",AddJSArg(w.ToString()));
		}
		void RefreshGrid()
		{

			V3CS_RefreshSearch();

		}
		protected override void RemoveListItem(string listID, string item)
		{
			switch(listID)
			{
				case "Prodavets": f._Prodavets=RemoveFromCollection(f._Prodavets,item); V3CS_RefreshProdavetsData(); break;
				case "Pokupatel": f._Pokupatel=RemoveFromCollection(f._Pokupatel,item); V3CS_RefreshPokupatelData(); break;
				case "GO": f._GO=RemoveFromCollection(f._GO,item); V3CS_RefreshGOData(); break;
				case "GP": f._GP=RemoveFromCollection(f._GP,item); V3CS_RefreshGPData(); break;

				case "GOWesel": f._GOWesel=RemoveFromCollection(f._GOWesel,item); V3CS_RefreshGOWeselData(); break;
				case "GPWesel": f._GPWesel=RemoveFromCollection(f._GPWesel,item); V3CS_RefreshGPWeselData(); break;

				case "MrisSale": f._MrisSale=RemoveFromCollection(f._MrisSale,item); V3CS_RefreshMrisSaleData(); break;
				case "FactUsl": f._FactUsl=RemoveFromCollection(f._FactUsl,item); V3CS_RefreshFactUslData(); break;

				case "SkladFrom": f._SkladFrom=RemoveFromCollection(f._SkladFrom,item); V3CS_RefreshSkladFromData(); break;
				case "SkladTo": f._SkladTo=RemoveFromCollection(f._SkladTo,item); V3CS_RefreshSkladToData(); break;


				case "Dogovor": f._Dogovor=RemoveFromCollection(f._Dogovor,item); V3CS_RefreshDogovorData(); break;
				case "Pril": f._Pril=RemoveFromCollection(f._Pril,item); V3CS_RefreshPrilData(); break;
				case "OtherParent": f._OtherParent=RemoveFromCollection(f._OtherParent,item); V3CS_RefreshOtherParentData(); break;
				case "Schet": f._Schet=RemoveFromCollection(f._Schet,item); V3CS_RefreshSchetData(); break;
				case "Invoice": f._Invoice=RemoveFromCollection(f._Invoice,item); V3CS_RefreshInvoiceData(); break;
				case "OtherChild": f._OtherChild=RemoveFromCollection(f._OtherChild,item); V3CS_RefreshOtherChildData(); break;

				default:base.RemoveListItem(listID,item); break;
			}

		}
		void Sort(string key)
		{
			if (f._ColSort.Length==0)
				f._ColSort=key;
			else
			{
				string[] arr=f._ColSort.Split(' ');

				if (!arr[0].Equals(key)) f._ColSort=key;
				else if(arr.Length==1) f._ColSort=key + " DESC";
				else f._ColSort=key;
			}
			//JS.Write("alert('"+f._ColSort+"');");
			V3CS_RefreshSearch();
		}

		#region Print

		void AddCollection(StringCollection col, string _id)
		{
			if (!_id.Equals("-1")&&_id.Length>0&&!col.Contains(_id)) col.Add(_id);
		}


		void RemoveCollection(StringCollection col, string _id)
		{
			if (!_id.Equals("-1")&&_id.Length>0&&col.Contains(_id)) col.Remove(_id);
		}


		void CheckDoc(string _docids, string _schids, string _invids, string _chk)
		{
			StringCollection colDocs=Kesco.Lib.Web.ConvertExtention.Convert.Str2Collection(f._PrintDocsCol);
			StringCollection colSch=Kesco.Lib.Web.ConvertExtention.Convert.Str2Collection(f._PrintSchCol);
			StringCollection colInvoice=Kesco.Lib.Web.ConvertExtention.Convert.Str2Collection(f._PrintInvCol); //28.11.2007

			if (!_chk.Equals("0")) {AddCollection(colDocs,_docids);AddCollection(colSch,_schids);AddCollection(colInvoice,_invids);}//28.11.2007
			else {RemoveCollection(colDocs,_docids);RemoveCollection(colSch,_schids);RemoveCollection(colInvoice,_invids);}//28.11.2007


			f._PrintDocsCol=Kesco.Lib.Web.ConvertExtention.Convert.Collection2Str(colDocs);
			f._PrintSchCol=Kesco.Lib.Web.ConvertExtention.Convert.Collection2Str(colSch);
			f._PrintInvCol=Kesco.Lib.Web.ConvertExtention.Convert.Collection2Str(colInvoice);
		}


		/// <summary>
		/// Групповое выделение (снятие выделения) строк на странице
		/// </summary>
		/// <param name="_chkcol">Id строк, содержащие коды связанных документов (КодДокумента_КодФактуры_КодИнвойса), для выделения</param>
		/// <param name="_unchkcol">Id строк, содержащие коды связанных документов (КодДокумента_КодФактуры_КодИнвойса), для снятия выделения</param>
		private void CheckAllByPage( string _chkcol, string _unchkcol )
		{
			StringCollection chkcol = new StringCollection();
			chkcol.AddRange( _chkcol.Split( ',' ) );

			StringCollection unchkcol = new StringCollection();
			unchkcol.AddRange( _unchkcol.Split( ',' ) );

			StringCollection colDocs = Kesco.Lib.Web.ConvertExtention.Convert.Str2Collection( f._PrintDocsCol );
			StringCollection colSch = Kesco.Lib.Web.ConvertExtention.Convert.Str2Collection( f._PrintSchCol );
			StringCollection colInvoice = Kesco.Lib.Web.ConvertExtention.Convert.Str2Collection( f._PrintInvCol );

			for( int i = 0; i < unchkcol.Count; i++ )
			{
				if( unchkcol[ i ] == "" ) continue;

				string[] arDocs = unchkcol[ i ].Split( '_' );
				RemoveCollection( colDocs, arDocs[ 0 ] );
				RemoveCollection( colSch, arDocs[ 1 ] );
				RemoveCollection( colInvoice, arDocs[ 2 ] );
			}

			for( int i = 0; i < chkcol.Count; i++ )
			{
				if( chkcol[ i ] == "" ) continue;

				string[] arDocs = chkcol[ i ].Split( '_' );
				AddCollection( colDocs, arDocs[ 0 ] );
				AddCollection( colSch, arDocs[ 1 ] );
				AddCollection( colInvoice, arDocs[ 2 ] );
			}

			f._PrintDocsCol = Kesco.Lib.Web.ConvertExtention.Convert.Collection2Str( colDocs );
			f._PrintSchCol = Kesco.Lib.Web.ConvertExtention.Convert.Collection2Str( colSch );
			f._PrintInvCol = Kesco.Lib.Web.ConvertExtention.Convert.Collection2Str( colInvoice );
		}


		void PrintListClear()
		{
			f._PrintDocsCol="";
			f._PrintSchCol="";
			f._PrintInvCol="";
			V3CS_RefreshSearch();
		}


		void PrintList(string inx)
		{
			StringCollection colInx=Kesco.Lib.Web.ConvertExtention.Convert.Str2Collection(inx);
			StringCollection colPrint=new StringCollection();

			StringCollection colDocs=Kesco.Lib.Web.ConvertExtention.Convert.Str2Collection(f._PrintDocsCol);
			StringCollection colSch=Kesco.Lib.Web.ConvertExtention.Convert.Str2Collection(f._PrintSchCol);
			StringCollection colInvoice=Kesco.Lib.Web.ConvertExtention.Convert.Str2Collection(f._PrintInvCol); //28.11.2007

			if (colInx.Contains("3"))//28.11.2007
			{
				for(int i=0; i<colInvoice.Count;i++)
					if (!colPrint.Contains(colInvoice[i])) colPrint.Add(colInvoice[i]);
			}

			if (colInx.Contains("2"))
			{
				for(int i=0; i<colSch.Count;i++)
					if (!colPrint.Contains(colSch[i])) colPrint.Add(colSch[i]);
			}

			if (colInx.Contains("1"))
			{
				for(int i=0; i<colDocs.Count;i++)
					if (!colPrint.Contains(colDocs[i])) colPrint.Add(colDocs[i]);
			}

			if (colPrint.Count==0)
			{
				JS.Write("alert('Не выбран ни один документ');");
				return;
			}

			//JS.Write("alert('"+Kesco.Lib.Web.ConvertExtention.Convert.Collection2Str(colPrint)+"');");

			PrintDocs(colPrint);

			PrintListClear();
		}

		#endregion


		void FilterClear()
		{
			Changed_DogovorFlag();
			Changed_EFFlag();
			Changed_FOFlag();
			Changed_FactUslFlag();
			Changed_GOFlag();
			Changed_GOWeselFlag();
			Changed_GPFlag();
			Changed_GPWeselFlag();
			Changed_ImgDocFlag();
			Changed_InvoiceFlag();
			Changed_KolFromFlag();
			Changed_KolMrisFlag();
			Changed_MrisSaleFlag();
			Changed_NumberFlag();
			Changed_OtherChildFlag();
			Changed_OtherParentFlag();
			Changed_PokupatelFlag();
			Changed_PrilFlag();
			Changed_ProdavetsFlag();
			Changed_SchetFlag();
			Changed_Sign0Flag();
			Changed_Sign1Flag();
			Changed_SignEmlFlag();
			Changed_SignMeFlag();
			Changed_SignNoEmlFlag();
			Changed_SkladFromFlag();
			Changed_SkladToFlag();
			Changed_SumFromFlag();
			Changed_SumMrisFlag();
			Changed_TypeFlag();
			Changed_DocNameFlag();
			Changed_CurFlag();

			f.Clear();
			PageNum.Value="1";
			RefreshGridWithWait();
		}
		void FilterApply()
		{
			f.Save();
			PageNum.Value="1";
			RefreshGridWithWait();
		}

		bool CheckBeforeSearch()
		{
			if (f._DateFrom.Length==0)
			{
				JS.Write("alert('Не указана дата начала периода реализаций!');");
				return false;
			}

			if (f._DateTo.Length==0)
			{
				JS.Write("alert('Не указана дата конца периода реализаций!');");
				return false;
			}

			DateTime to=Kesco.Lib.Web.ConvertExtention.Convert.Str2DateTime(f._DateTo);
			DateTime from=Kesco.Lib.Web.ConvertExtention.Convert.Str2DateTime(f._DateFrom);

			if (from>to)
			{
				JS.Write("alert('Период указан некорректно!');");
				return false;
			}


			if(to>from.AddYears(1))
			{
				JS.Write("alert('Максимальный период для отчета реализаций 1 год!');");
				return false;
			}
			return true;
		}

		string RemoveFromCollection(string _ids, string _id)
		{
			StringCollection col=Kesco.Lib.Web.ConvertExtention.Convert.Str2Collection(_ids);
			col.Remove(_id);
			return Kesco.Lib.Web.ConvertExtention.Convert.Collection2Str(col);
		}


		void DistribSale(string _sl, string dialogResult)
		{
			if(dialogResult==null)
			{
				JS.Write("doSrvCmd('DistribSale','{0}',Kesco.windowShowModalDialog('distribdoc.aspx?dvid={0}',null,{1}));",
					_sl,
					AddJSArg(new V3.DialogWindowFeatures(600,550,true,true).ToString()));

				return;
			}

			//if(!dialogResult.Equals(""))
			//	JS.Write("doSrvCmd('Reload');");

		}


		#region Постраничный переход
		void NavFirst()
		{
			PageNum.ValueInt=1;
			PageNum.RefreshRequired=true;

			RefreshGridWithWait();


		}
		void NavPrev()
		{
			PageNum.ValueInt=PageNum.ValueInt-1;
			PageNum.RefreshRequired=true;
			RefreshGridWithWait();
		}
		void NavNext()
		{
			PageNum.ValueInt=PageNum.ValueInt+1;
			PageNum.RefreshRequired=true;
			RefreshGridWithWait();
		}
		void NavLast()
		{
			PageNum.ValueInt=PageCount.ValueInt;
			PageNum.RefreshRequired=true;
			RefreshGridWithWait();
		}
		#endregion


		#region Период


		public string GetDocDateBlockStyleDisplay()
		{
			return periodType.Value == "1"?"none":"block";
		}

		public string GetDocDateBlockBattonsDisabled()
		{
			return periodType.Value == "6"?"true":"false";
		}


		private void doDateNext()
		{
			switch (periodType.Value)
			{
				case "1": //за день
					DateTo.ValueDateTime = DateTo.ValueDateTime.AddDays(1);
					DateFrom.ValueDateTime = DateTo.ValueDateTime;
					break;
				case "2":
					DateFrom.ValueDateTime = DateFrom.ValueDateTime.AddDays(7);
					DateTo.ValueDateTime = DateTo.ValueDateTime.AddDays(7);
					break;
				case "3":
					DateFrom.ValueDateTime = DateFrom.ValueDateTime.AddMonths(1);
					DateTo.ValueDateTime = DateFrom.ValueDateTime.AddMonths(1).AddDays(-1);
					break;
				case "4":
					DateFrom.ValueDateTime = DateFrom.ValueDateTime.AddMonths(3);
					DateTo.ValueDateTime = DateFrom.ValueDateTime.AddMonths(3).AddDays(-1);
					break;
				case "5":
					DateFrom.ValueDateTime = DateFrom.ValueDateTime.AddYears(1);
					DateTo.ValueDateTime = DateTo.ValueDateTime.AddYears(1);
					break;
			}
			FilterApply();
		}

		private void doDatePrev()
		{
			switch (periodType.Value)
			{
				case "1": //за день
					DateTo.ValueDateTime = DateTo.ValueDateTime.AddDays(-1);
					DateFrom.ValueDateTime = DateTo.ValueDateTime;
					break;
				case "2":
					DateFrom.ValueDateTime = DateFrom.ValueDateTime.AddDays(-7);
					DateTo.ValueDateTime = DateTo.ValueDateTime.AddDays(-7);
					break;
				case "3":
					DateFrom.ValueDateTime = DateFrom.ValueDateTime.AddMonths(-1);
					DateTo.ValueDateTime = DateFrom.ValueDateTime.AddMonths(1).AddDays(-1);
					break;
				case "4":
					DateFrom.ValueDateTime = DateFrom.ValueDateTime.AddMonths(-3);
					DateTo.ValueDateTime = DateFrom.ValueDateTime.AddMonths(3).AddDays(-1);
					break;
				case "5":
					DateFrom.ValueDateTime = DateFrom.ValueDateTime.AddYears(-1);
					DateTo.ValueDateTime = DateTo.ValueDateTime.AddYears(-1);
					break;
			}
			FilterApply();
		}


		#endregion


		#region Handlers


		#region BeforeSearch

		private void Dogovor_V3EV_BeforeSearch(object sender, EventArgs e)
		{

			Dogovor.DataSource.LinkedDoc.Clear();
			if (f._Pril.Length>0)
			{
				StringCollection col=Kesco.Lib.Web.ConvertExtention.Convert.Str2Collection(f._Pril);
				for(int i=0; i<col.Count; i++)
					Dogovor.DataSource.LinkedDoc.Add(int.Parse(col[i]));
			}

			Dogovor.DataSource.LinkedDoc.Fixed=Dogovor.DataSource.LinkedDoc.Enabled=(Dogovor.DataSource.LinkedDoc.Count>0);
		}

		private void Pril_V3EV_BeforeSearch(object sender, EventArgs e)
		{
			Pril.DataSource.LinkedDoc.Clear();
			if (f._Dogovor.Length>0)
			{
				StringCollection col=Kesco.Lib.Web.ConvertExtention.Convert.Str2Collection(f._Dogovor);
				for(int i=0; i<col.Count; i++)
					Pril.DataSource.LinkedDoc.Add(int.Parse(col[i]));
			}

			Pril.DataSource.LinkedDoc.Fixed=Pril.DataSource.LinkedDoc.Enabled=(Pril.DataSource.LinkedDoc.Count>0);
		}


		private void Schet_V3EV_BeforeSearch(object sender, EventArgs e)
		{

		}

		private void Invoice_V3EV_BeforeSearch(object sender, EventArgs e)
		{

		}


		#endregion

		#region Changed

		private void idDoc_V3EV_Changed(V3.KescoControl sender, V3.ChangedEventArgs e)
		{
			RefreshGridWithWait();
		}

		#region Main
		private void DateFrom_V3EV_Changed(V3.KescoControl sender, V3.ChangedEventArgs e)
		{
			if (e.OldValue.Equals(e.NewValue)) return;

			if (DateTo.Value.Length>0 && DateFrom.Value.Length>0)
				if (DateFrom.ValueDateTime > DateTo.ValueDateTime) DateTo.Value = DateFrom.Value;

			if (periodType.Value != "1"){periodType.Value = "6";periodChangeHTMLJS();}
		}

		private void DateTo_V3EV_Changed(V3.KescoControl sender, V3.ChangedEventArgs e)
		{
			if (e.OldValue.Equals(e.NewValue)) return;

			if (DateTo.Value.Length>0 && DateFrom.Value.Length>0)
				if (DateFrom.ValueDateTime > DateTo.ValueDateTime) DateFrom.Value =DateTo.Value;

			if (periodType.Value != "1"){periodType.Value = "6";periodChangeHTMLJS();}
			else DateFrom.ValueDateTime=DateTo.ValueDateTime;

		}

		private void period_V3EV_Changed(V3.KescoControl sender, V3.ChangedEventArgs e)
		{
			if (e.OldValue.Equals(e.NewValue)) return;
			periodChange();
		}

		void periodChangeHTMLJS()
		{
			JS.Write("document.getElementById('labelS').style.display='{0}';document.getElementById('DocDateBlock').style.display='{0}';document.getElementById('labelPo').style.display='{0}';",GetDocDateBlockStyleDisplay());
			JS.Write("document.getElementById('datePrev').disabled=document.getElementById('dateNext').disabled={0};",(periodType.ReadOnly)?"true":GetDocDateBlockBattonsDisabled());


		}
		void periodChange()
		{

			//DateFrom.RefreshRequired = true;

			periodChangeHTMLJS();
			switch(periodType.Value)
			{
				case "1": //за день
					DateTo.ValueDateTime = DateFrom.ValueDateTime = DateTime.Today;
					RefreshGridWithWait();
					break;
				case "2": //за неделю
					DateFrom.ValueDateTime =  DateTime.Today.AddDays(-1* (int)DateTime.Today.DayOfWeek+1);
					DateTo.ValueDateTime = DateTime.Today.AddDays(7- (int)DateTime.Today.DayOfWeek);
					break;

				case "3": //за месяц
					DateFrom.ValueDateTime =  new DateTime(DateTime.Today.Year,DateTime.Today.Month,1);
//					DateTo.ValueDateTime = new DateTime(DateTime.Today.Year,DateTime.Today.Month+1,1).AddDays(-1);
//					выдавало исключение "out of range" если текущий месяц = 12. Отредактировано. Рахимов Б.С.
					if (DateTime.Today.Month==12) DateTo.ValueDateTime = new DateTime(DateTime.Today.Year+1,1,1).AddDays(-1);
					else DateTo.ValueDateTime = new DateTime(DateTime.Today.Year,DateTime.Today.Month+1,1).AddDays(-1);
					break;
				case "4": //за квартал
					int q = (DateTime.Today.Month-1)%3;
					DateFrom.ValueDateTime =  new DateTime(DateTime.Today.Year,q+1,1);
					DateTo.ValueDateTime = new DateTime(DateTime.Today.Year,q+4,1).AddDays(-1);
					break;
				case "5": //за год
					DateFrom.ValueDateTime =  new DateTime(DateTime.Today.Year,1,1);
					DateTo.ValueDateTime = new DateTime(DateTime.Today.Year+1,1,1).AddDays(-1);
					break;
				case "6":
					if(postRequest) DateFrom.Value = DateTo.Value = "";

					break;
			}
		}

		#endregion


		private void ItemsPerPage_V3EV_Changed(V3.KescoControl sender, V3.ChangedEventArgs e)
		{
			PageNum.Value="1";
			RefreshGridWithWait();
		}

		private void PageNum_V3EV_Changed(V3.KescoControl sender, V3.ChangedEventArgs e)
		{
			RefreshGridWithWait();
		}
		#endregion

		#region Flag
		private void ProdavetsFlag_V3EV_Changed(V3.KescoControl sender, V3.ChangedEventArgs e)
		{
			Changed_ProdavetsFlag();
		}
		void Changed_ProdavetsFlag()
		{
			Prodavets.ReadOnly=ProdavetsIn.ReadOnly=f._ProdavetsFlag.Equals("0"); Prodavets.RefreshRequired=true;ProdavetsIn.RefreshRequired=true; V3CS_RefreshProdavetsData();
		}

		private void PokupatelFlag_V3EV_Changed(V3.KescoControl sender, V3.ChangedEventArgs e)
		{
			Changed_PokupatelFlag();
		}

		void Changed_PokupatelFlag()
		{
			Pokupatel.ReadOnly=PokupatelIn.ReadOnly=f._PokupatelFlag.Equals("0"); Pokupatel.RefreshRequired=true;PokupatelIn.RefreshRequired=true; V3CS_RefreshPokupatelData();
		}

		private void GOFlag_V3EV_Changed(V3.KescoControl sender, V3.ChangedEventArgs e)
		{
			Changed_GOFlag();
		}
		void Changed_GOFlag()
		{
			GO.ReadOnly=GOIn.ReadOnly=f._GOFlag.Equals("0"); GO.RefreshRequired=true;GOIn.RefreshRequired=true; V3CS_RefreshGOData();
		}
		private void GPFlag_V3EV_Changed(V3.KescoControl sender, V3.ChangedEventArgs e)
		{
			Changed_GPFlag();
		}
		void Changed_GPFlag()
		{
			GP.ReadOnly=GPIn.ReadOnly=f._GPFlag.Equals("0"); GP.RefreshRequired=true; GPIn.RefreshRequired=true; V3CS_RefreshGPData();
		}
		private void DogovorFlag_V3EV_Changed(V3.KescoControl sender, V3.ChangedEventArgs e)
		{
			Changed_DogovorFlag();
		}
		void Changed_DogovorFlag()
		{
			Dogovor.ReadOnly=DogovorIn.ReadOnly=f._DogovorFlag.Equals("0"); Dogovor.RefreshRequired=true; DogovorIn.RefreshRequired=true; V3CS_RefreshDogovorData();
		}
		private void PrilFlag_V3EV_Changed(V3.KescoControl sender, V3.ChangedEventArgs e)
		{
			Changed_PrilFlag();
		}
		void Changed_PrilFlag()
		{
			Pril.ReadOnly=PrilIn.ReadOnly=f._PrilFlag.Equals("0"); Pril.RefreshRequired=true; PrilIn.RefreshRequired=true; V3CS_RefreshPrilData();
		}

		private void OtherParentFlag_V3EV_Changed(V3.KescoControl sender, V3.ChangedEventArgs e)
		{
			Changed_OtherParentFlag();
		}
		void Changed_OtherParentFlag()
		{
			OtherParent.ReadOnly=OtherParentIn.ReadOnly=f._OtherParentFlag.Equals("0"); OtherParent.RefreshRequired=true; OtherParentIn.RefreshRequired=true; V3CS_RefreshOtherParentData();
		}


		private void SchetFlag_V3EV_Changed(V3.KescoControl sender, V3.ChangedEventArgs e)
		{
			Changed_SchetFlag();
		}
		void Changed_SchetFlag()
		{
			Schet.ReadOnly=SchetIn.ReadOnly=f._SchetFlag.Equals("0"); Schet.RefreshRequired=true; SchetIn.RefreshRequired=true; V3CS_RefreshSchetData();
		}


		private void InvoiceFlag_V3EV_Changed(V3.KescoControl sender, V3.ChangedEventArgs e)
		{
			Changed_InvoiceFlag();
		}
		void Changed_InvoiceFlag()
		{
			Invoice.ReadOnly=InvoiceIn.ReadOnly=f._InvoiceFlag.Equals("0"); Invoice.RefreshRequired=true; InvoiceIn.RefreshRequired=true; V3CS_RefreshInvoiceData();
		}

		private void OtherChildFlag_V3EV_Changed(V3.KescoControl sender, V3.ChangedEventArgs e)
		{
			Changed_OtherChildFlag();
		}
		void Changed_OtherChildFlag()
		{
			OtherChild.ReadOnly=OtherChildIn.ReadOnly=f._OtherChildFlag.Equals("0"); OtherChild.RefreshRequired=true; OtherChildIn.RefreshRequired=true; V3CS_RefreshOtherChildData();
		}


		private void GOWeselFlag_V3EV_Changed(V3.KescoControl sender, V3.ChangedEventArgs e)
		{
			Changed_GOWeselFlag();
		}
		void Changed_GOWeselFlag()
		{
			GOWesel.ReadOnly=GOWeselIn.ReadOnly=f._GOWeselFlag.Equals("0"); GOWesel.RefreshRequired=true; GOWeselIn.RefreshRequired=true; V3CS_RefreshGOWeselData();
		}


		private void GPWeselFlag_V3EV_Changed(V3.KescoControl sender, V3.ChangedEventArgs e)
		{
			Changed_GPWeselFlag();
		}
		void Changed_GPWeselFlag()
		{
			GPWesel.ReadOnly=GPWeselIn.ReadOnly=f._GPWeselFlag.Equals("0"); GPWesel.RefreshRequired=true; GPWeselIn.RefreshRequired=true; V3CS_RefreshGPWeselData();
		}

		private void FactUslFlag_V3EV_Changed(V3.KescoControl sender, V3.ChangedEventArgs e)
		{
			 Changed_FactUslFlag();
		}
		void Changed_FactUslFlag()
		{
			FactUsl.ReadOnly=FactUslIn.ReadOnly=f._FactUslFlag.Equals("0"); FactUsl.RefreshRequired=true; FactUslIn.RefreshRequired=true; V3CS_RefreshFactUslData();
		}

		private void MrisSaleFlag_V3EV_Changed(V3.KescoControl sender, V3.ChangedEventArgs e)
		{
			 Changed_MrisSaleFlag();
		}
		void Changed_MrisSaleFlag()
		{
			MrisSale.ReadOnly=MrisSaleIn.ReadOnly=f._MrisSaleFlag.Equals("0"); MrisSale.RefreshRequired=true; MrisSaleIn.RefreshRequired=true; V3CS_RefreshMrisSaleData();
		}

		private void SkladToFlag_V3EV_Changed(V3.KescoControl sender, V3.ChangedEventArgs e)
		{
			Changed_SkladToFlag();
		}
		void Changed_SkladToFlag()
		{
			SkladTo.ReadOnly=SkladToIn.ReadOnly=f._SkladToFlag.Equals("0"); SkladTo.RefreshRequired=true; SkladToIn.RefreshRequired=true; V3CS_RefreshSkladToData();
		}

		private void SkladFromFlag_V3EV_Changed(V3.KescoControl sender, V3.ChangedEventArgs e)
		{
			Changed_SkladFromFlag();
		}
		void Changed_SkladFromFlag()
		{
			SkladFrom.ReadOnly=SkladFromIn.ReadOnly=f._SkladFromFlag.Equals("0"); SkladFrom.RefreshRequired=true; SkladFromIn.RefreshRequired=true; V3CS_RefreshSkladFromData();
		}


		private void NumberFlag_V3EV_Changed(V3.KescoControl sender, V3.ChangedEventArgs e)
		{
			Changed_NumberFlag();
		}

		void Changed_NumberFlag()
		{
			Number.ReadOnly=HowSearch.ReadOnly=f._NumberFlag.Equals("0"); Number.RefreshRequired=true; HowSearch.RefreshRequired=true;
		}


		private void Sign0Flag_V3EV_Changed(V3.KescoControl sender, V3.ChangedEventArgs e)
		{
			Changed_Sign0Flag();
		}

		void Changed_Sign0Flag()
		{
			Sign0.ReadOnly=f._Sign0Flag.Equals("0"); Sign0.RefreshRequired=true;
		}

		private void Sign1Flag_V3EV_Changed(V3.KescoControl sender, V3.ChangedEventArgs e)
		{
			Changed_Sign1Flag();
		}
		void Changed_Sign1Flag()
		{
			Sign1.ReadOnly=f._Sign1Flag.Equals("0"); Sign1.RefreshRequired=true;
		}

		private void SignMeFlag_V3EV_Changed(V3.KescoControl sender, V3.ChangedEventArgs e)
		{
			Changed_SignMeFlag();
		}

		void Changed_SignMeFlag()
		{
			SignMe.ReadOnly=f._SignMeFlag.Equals("0"); SignMe.RefreshRequired=true;
		}

		private void SignEmlFlag_V3EV_Changed(V3.KescoControl sender, V3.ChangedEventArgs e)
		{
			Changed_SignEmlFlag();

		}
		void Changed_SignEmlFlag()
		{
			SignEml.ReadOnly=f._SignEmlFlag.Equals("0"); SignEml.RefreshRequired=true;
		}

		private void SignNoEmlFlag_V3EV_Changed(V3.KescoControl sender, V3.ChangedEventArgs e)
		{
			Changed_SignNoEmlFlag();
		}

		void Changed_SignNoEmlFlag()
		{
			SignNoEml.ReadOnly=f._SignNoEmlFlag.Equals("0"); SignNoEml.RefreshRequired=true;
		}
		private void SumFlag_V3EV_Changed(V3.KescoControl sender, V3.ChangedEventArgs e)
		{
			Changed_SumFromFlag();
		}

		void Changed_SumFromFlag()
		{
			SumFrom.ReadOnly=SumTo.ReadOnly=f._SumFlag.Equals("0"); SumFrom.RefreshRequired=true; SumTo.RefreshRequired=true;
		}
		private void SumMrisFlag_V3EV_Changed(V3.KescoControl sender, V3.ChangedEventArgs e)
		{
			Changed_SumMrisFlag();
		}
		void Changed_SumMrisFlag()
		{
			SumMrisFrom.ReadOnly=SumMrisTo.ReadOnly=f._SumMrisFlag.Equals("0"); SumMrisFrom.RefreshRequired=true; SumMrisTo.RefreshRequired=true;
		}
		private void TypeFlag_V3EV_Changed(V3.KescoControl sender, V3.ChangedEventArgs e)
		{
			Changed_TypeFlag();
		}
		void Changed_TypeFlag()
		{
			Type.ReadOnly=f._TypeFlag.Equals("0"); Type.RefreshRequired=true;
		}

		private void DocNameFlag_V3EV_Changed(V3.KescoControl sender, V3.ChangedEventArgs e)
		{
			Changed_DocNameFlag();
		}
		private void Changed_DocNameFlag()
		{
			DocName.ReadOnly = f._DocNameFlag.Equals("0"); DocName.RefreshRequired=true;
		}

		private void KolFlag_V3EV_Changed(V3.KescoControl sender, V3.ChangedEventArgs e)
		{
			Changed_KolFromFlag();
		}
		void Changed_KolFromFlag()
		{
			KolFrom.ReadOnly=KolTo.ReadOnly=f._KolFlag.Equals("0"); KolFrom.RefreshRequired=true; KolTo.RefreshRequired=true;
		}

		private void KolMrisFlag_V3EV_Changed(V3.KescoControl sender, V3.ChangedEventArgs e)
		{
			Changed_KolMrisFlag();
		}

		void Changed_KolMrisFlag()
		{
			KolMrisFrom.ReadOnly=KolMrisTo.ReadOnly=f._KolMrisFlag.Equals("0"); KolMrisFrom.RefreshRequired=true; KolMrisTo.RefreshRequired=true;
		}
		private void EFFlag_V3EV_Changed(V3.KescoControl sender, V3.ChangedEventArgs e)
		{
			Changed_EFFlag();
		}
		void Changed_EFFlag()
		{
			EF.ReadOnly=f._EFFlag.Equals("0"); EF.RefreshRequired=true;
		}
		private void ImgDocFlag_V3EV_Changed(V3.KescoControl sender, V3.ChangedEventArgs e)
		{
			Changed_ImgDocFlag();
		}

		void Changed_ImgDocFlag()
		{
			ImgDoc.ReadOnly=f._ImgDocFlag.Equals("0"); ImgDoc.RefreshRequired=true;
		}


		private void FOFlag_V3EV_Changed(V3.KescoControl sender, V3.ChangedEventArgs e)
		{
			Changed_FOFlag();
		}
		void Changed_FOFlag()
		{
			FO.ReadOnly=f._FOFlag.Equals("0"); FO.RefreshRequired=true;
		}

		private void CurFlag_V3EV_Changed(V3.KescoControl sender, V3.ChangedEventArgs e)
		{
			Changed_CurFlag();
		}
		void Changed_CurFlag()
		{
			Cur.ReadOnly=CurIn.ReadOnly=f._CurFlag.Equals("0");CurIn.RefreshRequired=true; Cur.RefreshRequired=true;
		}

		#endregion


		#endregion


		#region Render

		void ShowItog(string _inx)
		{
			switch(_inx)
			{
				case "1": f.RefreshItog11(this,FMUQuery.itog1);break;
				case "2": f.RefreshItog12(this,FMUQuery.itog2);break;
				case "3": f.RefreshItog13(this,FMUQuery.itog3);break;
				case "4": f.RefreshItog14(this,FMUQuery.itog4);break;
				case "5": f.RefreshItog15(this,FMUQuery.itog5);break;
				case "6": f.RefreshItog16(this,FMUQuery.itog6);break;
				case "7": f.RefreshItog17(this,FMUQuery.itog7);break;
				case "8": f.RefreshItog18(this,FMUQuery.itog8);break;
				case "9": f.RefreshItog19(this,FMUQuery.itog9);break;
				case "10":f.RefreshItog20(this,FMUQuery.itog10);break;
			}
		}


		protected void V3CS_RefreshProdavetsData()
		{
			System.IO.StringWriter w = new System.IO.StringWriter();
			RenderProdavetsData(w);
			JS.Write("document.getElementById('ProdavetsData').innerHTML={0};",AddJSArg(w.ToString()));

		}
		protected void RenderProdavetsData(System.IO.TextWriter w)
		{
			RenderPersonHTML(w,f._Prodavets,"Prodavets", Prodavets.ReadOnly);
		}


		protected void V3CS_RefreshPokupatelData()
		{
			System.IO.StringWriter w = new System.IO.StringWriter();
			RenderPokupatelData(w);
			JS.Write("document.getElementById('PokupatelData').innerHTML={0};",AddJSArg(w.ToString()));

		}

		protected void RenderPokupatelData(System.IO.TextWriter w){RenderPersonHTML(w,f._Pokupatel,"Pokupatel",Pokupatel.ReadOnly);}


		protected void V3CS_RefreshGOData()
		{
			System.IO.StringWriter w = new System.IO.StringWriter();
			RenderGOData(w);
			JS.Write("document.getElementById('GOData').innerHTML={0};",AddJSArg(w.ToString()));

		}
		protected void RenderGOData(System.IO.TextWriter w){RenderPersonHTML(w,f._GO,"GO",GO.ReadOnly);}


		protected void V3CS_RefreshGPData()
		{
			System.IO.StringWriter w = new System.IO.StringWriter();
			RenderGPData(w);
			JS.Write("document.getElementById('GPData').innerHTML={0};",AddJSArg(w.ToString()));

		}
		protected void RenderGPData(System.IO.TextWriter w){RenderPersonHTML(w,f._GP,"GP",GP.ReadOnly);}


		protected void V3CS_RefreshDogovorData()
		{
			System.IO.StringWriter w = new System.IO.StringWriter();
			RenderDogovorData(w);
			JS.Write("document.getElementById('DogovorData').innerHTML={0};",AddJSArg(w.ToString()));

		}
		protected void RenderDogovorData(System.IO.TextWriter w){RenderDocHTML(w,f._Dogovor,"Dogovor",Dogovor.ReadOnly);}


		protected void V3CS_RefreshPrilData()
		{
			System.IO.StringWriter w = new System.IO.StringWriter();
			RenderPrilData(w);
			JS.Write("document.getElementById('PrilData').innerHTML={0};",AddJSArg(w.ToString()));
		}
		protected void RenderPrilData(System.IO.TextWriter w){RenderDocHTML(w,f._Pril,"Pril",Pril.ReadOnly);}


		protected void V3CS_RefreshOtherParentData()
		{
			System.IO.StringWriter w = new System.IO.StringWriter();
			RenderOtherParentData(w);
			JS.Write("document.getElementById('OtherParentData').innerHTML={0};",AddJSArg(w.ToString()));
		}
		protected void RenderOtherParentData(System.IO.TextWriter w){RenderDocHTML(w,f._OtherParent,"OtherParent",OtherParent.ReadOnly);}


		protected void V3CS_RefreshSchetData()
		{
			System.IO.StringWriter w = new System.IO.StringWriter();
			RenderSchetData(w);
			JS.Write("document.getElementById('SchetData').innerHTML={0};",AddJSArg(w.ToString()));
		}
		protected void RenderSchetData(System.IO.TextWriter w){RenderDocHTML(w,f._Schet,"Schet",Schet.ReadOnly);}


		protected void V3CS_RefreshInvoiceData()
		{
			System.IO.StringWriter w = new System.IO.StringWriter();
			RenderInvoiceData(w);
			JS.Write("document.getElementById('InvoiceData').innerHTML={0};",AddJSArg(w.ToString()));
		}

		protected void RenderInvoiceData(System.IO.TextWriter w){RenderDocHTML(w,f._Invoice,"Invoice",Invoice.ReadOnly);}


		protected void V3CS_RefreshOtherChildData()
		{
			System.IO.StringWriter w = new System.IO.StringWriter();
			RenderOtherChildData(w);
			JS.Write("document.getElementById('OtherChildData').innerHTML={0};",AddJSArg(w.ToString()));
		}
		protected void RenderOtherChildData(System.IO.TextWriter w){RenderDocHTML(w,f._OtherChild,"OtherChild",OtherChild.ReadOnly);}


		protected void V3CS_RefreshGOWeselData()
		{
			System.IO.StringWriter w = new System.IO.StringWriter();
			RenderGOWeselData(w);
			JS.Write("document.getElementById('GOWeselData').innerHTML={0};",AddJSArg(w.ToString()));
		}
		protected void RenderGOWeselData(System.IO.TextWriter w){RenderWeselHTML(w,f._GOWesel,"GOWesel",GOWesel.ReadOnly);}

		protected void V3CS_RefreshGPWeselData()
		{
			System.IO.StringWriter w = new System.IO.StringWriter();
			RenderGPWeselData(w);
			JS.Write("document.getElementById('GPWeselData').innerHTML={0};",AddJSArg(w.ToString()));
		}

		protected void RenderGPWeselData(System.IO.TextWriter w){RenderWeselHTML(w,f._GPWesel,"GPWesel",GPWesel.ReadOnly);}


		protected void V3CS_RefreshMrisSaleData()
		{
			System.IO.StringWriter w = new System.IO.StringWriter();
			RenderMrisSaleData(w);
			JS.Write("document.getElementById('MrisSaleData').innerHTML={0};",AddJSArg(w.ToString()));
		}

		protected void RenderMrisSaleData(System.IO.TextWriter w){RenderResourceHTML(w,f._MrisSale,"MrisSale",MrisSale.ReadOnly);}


		protected void V3CS_RefreshFactUslData()
		{
			System.IO.StringWriter w = new System.IO.StringWriter();
			RenderFactUslData(w);
			JS.Write("document.getElementById('FactUslData').innerHTML={0};",AddJSArg(w.ToString()));
		}
		protected void RenderFactUslData(System.IO.TextWriter w){RenderResourceHTML(w,f._FactUsl,"FactUsl",FactUsl.ReadOnly);}


		protected void V3CS_RefreshSkladToData()
		{
			System.IO.StringWriter w = new System.IO.StringWriter();
			RenderSkladToData(w);
			JS.Write("document.getElementById('SkladToData').innerHTML={0};",AddJSArg(w.ToString()));
		}
		protected void RenderSkladToData(System.IO.TextWriter w){RenderSkladHTML(w,f._SkladTo,"SkladTo",SkladTo.ReadOnly);}

		protected void V3CS_RefreshSkladFromData()
		{
			System.IO.StringWriter w = new System.IO.StringWriter();
			RenderSkladFromData(w);
			JS.Write("document.getElementById('SkladFromData').innerHTML={0};",AddJSArg(w.ToString()));
		}


		protected void RenderSkladFromData(System.IO.TextWriter w){RenderSkladHTML(w,f._SkladFrom,"SkladFrom",SkladFrom.ReadOnly);}


		protected void RenderListColums(System.IO.TextWriter w)
		{

			w.Write("<table class='grid8' id='listColumns' ondrop='fnGetInfo();' ondragstart='fnSetInfo();' ondragover='fnCancelDefault();'>");

			for(int i=0; i<f.ColOrder.Length;i++)
			{
				if (f.ColOrder[i]==null) continue;
				w.Write("<tr>");
					w.Write("<td>");
						w.Write("<input type='checkbox'  id={0} {1} >",f.ColOrder[i].key,(f.IsInArray(f.ColVisible,f.ColOrder[i].key)?"Checked":""));
					w.Write("</td>");
					w.Write(@"<td width='100%' nowrap onmousedown='tblMouseDown();'
									onmouseover='event.srcElement.style.textDecorationUnderline=true;this.style.cursor=""hand"";';
									onmouseout='event.srcElement.style.textDecorationNone=true;this.style.cursor=""default"";'>");
						w.Write(f.ColOrder[i].caption);
					w.Write("</td>");
				w.Write("</tr>");
			}


			w.Write("</table>");
		}

		protected void RenderPrintColums(System.IO.TextWriter w)
		{
			w.Write("<br><table class='grid8' id='printColumns' width='100%' cellpadding=0 cellspacing=0>");

				w.Write("<tr  align='left' class='gridHeader'>");
					w.Write("<td colspan=2>");
						w.Write("Печать выделенных документов");
					w.Write("</td>");
				w.Write("</tr>");
				w.Write("<tr>");
					w.Write("<td>");
						w.Write("<input type='checkbox'  id='1'>");
					w.Write("</td>");
					w.Write("<td width=100%>");
						w.Write("Акты, ТТН");
					w.Write("</td>");
				w.Write("</tr>");
				w.Write("<tr>");
					w.Write("<td>");
						w.Write("<input type='checkbox'  id='2'>");
					w.Write("</td>");
					w.Write("<td>");
						w.Write("Счета-фактуры");
					w.Write("</td>");
				w.Write("</tr>");
				w.Write("<tr>");
					w.Write("<td>");
						w.Write("<input type='checkbox'  id='3'>");
					w.Write("</td>");
					w.Write("<td>");
						w.Write("Инвойсы");
					w.Write("</td>");
				w.Write("</tr>");
				w.Write("<tr class='gridHeader'>");
					w.Write("<td colspan=2 align='right'><nobr>");
						w.Write("<a href='#' onclick='PrintListClear();'><img src='/styles/delete.gif' border=0>&nbsp;Очистить очередь печати</a>");
						w.Write("&nbsp;");
						w.Write("<a href='#' onclick='Print();'><img src='/styles/print.gif' border=0>&nbsp;Печать</a>");
					w.Write("</nobr></td>");
				w.Write("</tr>");
			w.Write("</table>");
		}

		protected void RenderLinkNewDoc(System.IO.TextWriter w)
		{
			w.Write("<br><table class='grid8' width='100%' cellpadding=0 cellspacing=0>");

				w.Write("<tr  align='left' class='gridHeader'>");
					w.Write("<td >");
						w.Write("Создать новый документ");
					w.Write("</td>");
				w.Write("</tr>");

				Kesco.Lib.Web.DocTypes.DocType dt=new Kesco.Lib.Web.DocTypes.DocType(Kesco.Lib.Web.DocTypes.DocType._ActUSL);
				if (!dt.Unavailable&&dt._Url.Length>0)
				{

					w.Write("<tr  align='left'>");
						w.Write("<td>");
							w.Write("<a href='{0}' target='_blank'>{1}{2}</a>",dt._Url,"<img src='/styles/new.gif' border=0>&nbsp;",dt._Name);
						w.Write("</td>");
					w.Write("</tr>");
				}
				dt=new Kesco.Lib.Web.DocTypes.DocType(Kesco.Lib.Web.DocTypes.DocType._TTN);
				if (!dt.Unavailable&&dt._Url.Length>0)
				{
					w.Write("<tr  align='left'>");
						w.Write("<td>");
							w.Write("<a href='{0}' target='_blank'>{1}{2}</a>",dt._Url,"<img src='/styles/new.gif' border=0>&nbsp;",dt._Name);
						w.Write("</td>");
					w.Write("</tr>");
				}
			w.Write("</table>");
		}

		protected void V3CS_RefreshFilterDetails()
		{
			System.IO.StringWriter w = new System.IO.StringWriter();
			f.RenderFilterDetails(w);
			JS.Write("document.getElementById('divFilterDetails').innerHTML={0};",AddJSArg(w.ToString()));
		}

		#endregion


		protected void V3CS_RefreshSearch()
		{
			System.IO.StringWriter w = new System.IO.StringWriter();
			if (!CheckBeforeSearch()) return;
			Search(w);
			
			JS.Write("document.getElementById('divSearch').innerHTML={0};",AddJSArg(w.ToString()));
			//JS.Write("TableCell_ToLocal('tblSearch','chgClm','dd-mm-yyyy hh.mi.ss');");
		}


		protected void Search(System.IO.TextWriter w)
		{
			string _pageNum=PageNum.Value;
			string _itemsPerPage=ItemsPerPage.Value;
			string _pageCount=PageCount.Value;
			string _sRes="";

			//FilterApply ();
			f.Search(this,w,ref _pageNum,ref _itemsPerPage,ref _pageCount, out _sRes);

			PageNum.Value = _pageNum;
			ItemsPerPage.Value=_itemsPerPage;
			PageCount.Value=PageNum.MaxValue =_pageCount;

			PageNum.RefreshRequired=ItemsPerPage.RefreshRequired=PageCount.RefreshRequired=true;
			JS.Write("SetStyleNavButton();");
			JS.Write("window.status = 'Найдено [{0}] записей';",_sRes);
		}


		/// <summary>
		/// Экспорт в Excel - передача включенных параметров фильтрации
		/// </summary>
		private void ExportExcel()
		{
			string param = "";

			param += ( f._DogovorFlag.Equals("1") ? "dogovor=1&" : "" );
			param += ( f._EFFlag.Equals("1") ? "ef=1&" : "" );
			param += ( f._FOFlag.Equals("1") ? "fo=1&" : "" );
			param += ( f._FactUslFlag.Equals("1") ? "factusl=1&" : "" );
			param += ( f._GOFlag.Equals("1") ? "go=1&" : "" );
			param += ( f._GOWeselFlag.Equals("1") ? "gowesel=1&" : "" );
			param += ( f._GPFlag.Equals("1") ? "gp=1&" : "" );
			param += ( f._GPWeselFlag.Equals("1") ? "gpwesel=1&" : "" );
			param += ( f._ImgDocFlag.Equals("1") ? "imgdoc=1&" : "" );
			param += ( f._InvoiceFlag.Equals("1") ? "invoice=1&" : "" );
			param += ( f._KolFlag.Equals("1") ? "kol=1&" : "" );
			param += ( f._KolMrisFlag.Equals("1") ? "kolmris=1&" : "" );
			param += ( f._MrisSaleFlag.Equals("1") ? "mrissale=1&" : "" );
			param += ( f._NumberFlag.Equals("1") ? "number=1&" : "" );
			param += ( f._OtherChildFlag.Equals("1") ? "child=1&" : "" );
			param += ( f._OtherParentFlag.Equals("1") ? "parent=1&" : "" );
			param += ( f._PokupatelFlag.Equals("1") ? "pok=1&" : "" );
			param += ( f._PrilFlag.Equals("1") ? "pril=1&" : "" );
			param += ( f._ProdavetsFlag.Equals("1") ? "prod=1&" : "" );
			param += ( f._SchetFlag.Equals("1") ? "schet=1&" : "" );
			param += ( f._Sign0Flag.Equals("1") ? "sign0=1&" : "" );
			param += ( f._Sign1Flag.Equals("1") ? "sign1=1&" : "" );
			param += ( f._SignEmlFlag.Equals("1") ? "signeml=1&" : "" );
			param += ( f._SignMeFlag.Equals("1") ? "signme=1&" : "" );
			param += ( f._SignNoEmlFlag.Equals("1") ? "signnoeml=1&" : "" );
			param += ( f._SkladFromFlag.Equals("1") ? "skladfrom=1&" : "" );
			param += ( f._SkladToFlag.Equals("1") ? "skladto=1&" : "" );
			param += ( f._SumFlag.Equals("1") ? "sum=1&" : "" );
			param += ( f._SumMrisFlag.Equals("1") ? "summris=1&" : "" );
			param += ( f._TypeFlag.Equals("1") ? "type=1&" : "" );
			param += ( f._DocNameFlag.Equals("1") ? "docname=1&" : "" );
			param += ( f._CurFlag.Equals("1") ? "cur=1&" : "" );

			JS.Write( "Kesco.windowOpen('ExcelExport.ashx?{0}');", param );
		}
	}
}
