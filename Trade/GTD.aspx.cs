using V2 = Kesco.Lib.Web.DataObjectModel.Business.V2;
using V3 = Kesco.Lib.Web.DataObjectModel.Web.V3;


namespace Trade
{
	public partial class GTD : V3.DocPage
	{
		public V2.Docs.SCH.GTD gtd;


		protected override bool numberRequired
		{
			get{ return true; }
		}


		private void SetBinder()
		{
			DocDate.Binder = new V3.Binder( gtd, "_Date" );
		}


		private void SetDataSource()
		{
		}


		private void SetValidators()
		{
		}


		private void SetConstFilter()
		{
		}


		private void SetHandlers()
		{
		}


		private void SetControlFocusOrder()
		{
			if( gtd.New ) ctrlAfterNumber = DocDate;
			DocName.NextControl = DocDescription;
		}


		private void SetMasterControl()
		{
		}


		private void SetReadOnly()
		{
		}


		private void SetInitValue()
		{
			if( !postRequest )
			{
				if( DocEditable && !IsPrintVersion )
				{
					if( gtd.New )
					{
						gtd._Number = ( Request.QueryString[ "search" ] != null ? Request.QueryString[ "search" ] : "" );
						if( !IsInDocView ) V3CS_SetFocus( "DocNumber" );
					}
				}
			}
		}


		protected override void CreateDoc( ref Kesco.Lib.Web.DataObjectModel.Business.V2.Docs.Doc doc )
		{
			doc = gtd = new V2.Docs.SCH.GTD( EntityID.ToString() );
		}


		protected override void V3_Init()
		{
			base.V3_Init();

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


	}
}