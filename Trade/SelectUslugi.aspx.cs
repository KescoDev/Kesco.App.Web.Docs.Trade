using System;
using System.Collections.Specialized;
using System.Data;
using System.Data.SqlClient;
using System.IO;
using System.Web.UI;
using System.Web.UI.WebControls;
using Kesco.Lib.Web.DataObjectModel.Business.V2.Docs.AKTS;
using Kesco.Lib.Web.DataObjectModel.Business.V2.Docs.Filter;
using V2 = Kesco.Lib.Web.DataObjectModel.Business.V2;


namespace Kesco.Lib.Web.DataObjectModel.Web.V3
{
	public partial class SelectUslugi : V3.EntityPage
	{
		#region Properties

		protected DataTable ResData
		{
			get
			{
				if( Session[ "ResData" ] == null )
				{
					DataTable dt = new DataTable();
					dt.Columns.Add( "cod", typeof( int ) );
					dt.Columns.Add( "res", typeof( string ) );
					dt.Columns.Add( "res_lat", typeof( string ) );
					dt.Columns.Add( "unit", typeof( int ) );
					dt.Columns.Add( "price", typeof( decimal ) ).DefaultValue = 0;
					dt.Columns.Add( "kol", typeof( decimal ) ).DefaultValue = 1.0m;
					dt.Columns.Add( "ch_kol", typeof( bool ) ).DefaultValue = false;
					dt.Columns.Add( "percent", typeof( int ) ).DefaultValue = 3;

					Session[ "ResData" ] = dt;
				}

				return (DataTable) Session[ "ResData" ];
			}
		}

		protected int DocID
		{
			get { return GetQueryStringIntParameter( "docid" ); }
		}

		protected DataTable DeliveryTemp
		{
			set { El.SetAttribute( "data", Kesco.Lib.Web.ConvertExtention.Convert.ConvertToString64( value ) ); }
			get
			{
				return !El.HasAttribute( "data" ) ? new DataTable() :
					(DataTable) Kesco.Lib.Web.ConvertExtention.Convert.ConvertFromString64( El.GetAttribute( "data" ) );
			}
		}

		/// <summary>
		/// Коллекция отправок, не подлежащих добавлению в табличную часть акта (дублирование пары отправка+услуга).
		/// Ключ - Id оказанной услуги; значения - Ids участков отправок через запятую.
		/// </summary>
		protected StringDictionary BannedDeliveries = new StringDictionary();

		/// <summary>
		/// Акт выполненных работ, услуг
		/// </summary>
		private V2.Docs.AKTS.AktUsl _akt = null;

		/// <summary>
		/// Акт выполненных работ, услуг
		/// </summary>
		private V2.Docs.AKTS.AktUsl akt
		{
			get
			{
				if( _akt == null )
					_akt = new AktUsl( DocID.ToString() );

				return _akt;
			}
		}

		#endregion

		#region Delcare Controls

		protected V3.Resource Res;
		protected V3.StavkaNDS Percent;

		#endregion

		#region Override

		protected override void V3_Init()
		{
			base.V3_Init();

			Res = new Resource();
			Res.ID = "res";
			Res.Page = this;
			Res.Width = new System.Web.UI.WebControls.Unit( "100%" );
			v3Controls.Add( Res.ID, Res );
			Res.V3EV_Changed += new ChangedEventHandler( Res_V3EV_Changed );
			Res.DataSource.Root.Add( 3 );
			Res.DataSource.Root.Add( 6 );
			Res.DataSource.Root.Fixed = Res.DataSource.Root.Enabled = true;

			if( !postRequest )
			{
				if( Session[ "ResData" ] != null )
				{
					Session.Remove( "ResData" );
				}

				DeliveryTemp = GetTempDelivery();
				V2.Docs.Doc.ClearDeliveryTemporary( Request.QueryString[ "shipguid" ] );
			}
		}


		protected override void Render( HtmlTextWriter w )
		{
			string title = "Выбор услуг";

			w.Write( "<base target='_self'>" );
			w.Write( "<title>{0}</title>", title );

			w.Write( "<style type=\"text/css\">" );
			w.Write( Styles.ToString() );
			w.Write( ".nmb{background-color:white;text-align:right;padding-right:2px;}" );
			w.Write( ".gn{font-weight:bold;COLOR: green;text-align:right}" );
			w.Write( ".rn{font-weight:bold;COLOR: red;text-align:right}" );
			w.Write( "\n</style>" );

			w.Write( "<div id='divTbl'>" );
			RenderContentSelectedUsl( w );
			w.Write( "</div>" );

			w.Write( "<div id='divRes'>" );
			RenderContentResource( w );
			w.Write( "</div>" );

			w.Write( @"<input id='OK' style='BACKGROUND: url(/Styles/ok.gif) buttonface no-repeat left center; HEIGHT: 25px' onclick='if(document.activeElement==this) doSrvCmd(""Ok"");' type='button' value='Подтверждаю'>
					<input type='button' style='BACKGROUND: url(/Styles/cancel.gif) buttonface no-repeat left center; HEIGHT: 25px' id='btCancel' value='  Закрыть' onclick='if(document.activeElement==this) window.close();'>" );

			RenderClientCode( w );
		}


		protected override void V3_ProcessClientCommand( string name )
		{
			DataRow[] rows;

			switch( name )
			{
				case "Ok":
					RefreshWithWait( "SaveWithWait" );
					Save();
					V3CS_Close( "1" );
					break;
				case "DelRes":
					if( ElCmd.HasAttribute( "arg0" ) )
					{
						rows = ResData.Select( "cod=" + ElCmd.GetAttribute( "arg0" ) );
						if( rows.Length == 1 )
						{
							ResData.Rows.Remove( rows[ 0 ] );
							ResData.AcceptChanges();
							V3CS_RefreshTable();
						}
					}
					break;
				case "RefreshWithWait":
					RefreshWithWait( ElCmd.GetAttribute( "arg0" ) );
					break;
				case "StorePrice":
					StorePrice( ElCmd.GetAttribute( "arg0" ), ElCmd.GetAttribute( "arg1" ) );
					break;
				case "StoreKol":
					StoreKol( ElCmd.GetAttribute( "arg0" ), ElCmd.GetAttribute( "arg1" ) );
					break;
				case "CheckKol":
					SetCheckKol( ElCmd.GetAttribute( "arg0" ), ElCmd.GetAttribute( "arg1" ).Equals( "1" ) );
					break;
				case "StorePercent":
					StorePercent( ElCmd.GetAttribute( "arg0" ), ElCmd.GetAttribute( "arg1" ) );
					break;
				case "StoreUnit":
					StoreUnit( ElCmd.GetAttribute( "arg0" ), ElCmd.GetAttribute( "arg1" ) );
					break;
				default:
					base.V3_ProcessClientCommand( name );
					break;
			}
		}


		protected override void V3_LoadState()
		{
			base.V3_LoadState();

			StringDictionary banned = new StringDictionary();

			foreach( string pair in El.GetAttribute( "banned" ).Split( ';' ) )
			{
				if( pair.Length == 0 ) continue;

				StringCollection pairs = new StringCollection();
				pairs.AddRange( pair.Split( '=' ) );
				banned.Add( pairs[0], pairs[1] );
			}
			BannedDeliveries = banned;
		}

		protected override void V3_SaveState()
		{
			base.V3_SaveState();

			string banned = "";
			foreach( string key in BannedDeliveries.Keys )
				banned += key + "=" + BannedDeliveries[ key ] + ";";

			El.SetAttribute( "banned", banned.TrimEnd( ';' ) );
		}


		private void StoreUnit( string id, string val )
		{
			try
			{
				DataRow[] rows = ResData.Select( "cod=" + id );
				if( rows.Length == 1 )
				{
					rows[ 0 ][ "unit" ] = System.Convert.ToInt32( val );
					ResData.AcceptChanges();
				}
			}
			catch( FormatException )
			{
				V3CS_RefreshTable();
			}
		}


		private void StorePercent( string id, string val )
		{
			try
			{
				DataRow[] rows = ResData.Select( "cod=" + id );
				if( rows.Length == 1 )
				{
					rows[ 0 ][ "percent" ] = System.Convert.ToInt32( val );
					ResData.AcceptChanges();
				}
			}
			catch( FormatException )
			{
				V3CS_RefreshTable();
			}
		}


		private void SetCheckKol( string id, bool check )
		{
			DataRow[] rows = ResData.Select( "cod=" + id );
			if( rows.Length == 1 )
			{
				rows[ 0 ][ "ch_kol" ] = check;
				ResData.AcceptChanges();
			}
			V3CS_RefreshTable();
		}


		private void StorePrice( string id, string val )
		{
			try
			{
				DataRow[] rows = ResData.Select( "cod=" + id );
				if( rows.Length == 1 )
				{
					decimal price = System.Convert.ToDecimal( val.Replace( '.', ',' ) );
					if( price >= 0 )
					{
						rows[ 0 ][ "price" ] = price;
						ResData.AcceptChanges();
					}
					else
					{
						V3CS_RefreshTable();
					}
				}
			}
			catch( FormatException )
			{
				V3CS_RefreshTable();
			}
		}


		private void StoreKol( string id, string val )
		{
			try
			{
				DataRow[] rows = ResData.Select( "cod=" + id );
				if( rows.Length == 1 )
				{
					decimal kol = System.Convert.ToDecimal( val.Replace( '.', ',' ) );
					if( kol > 0 )
					{
						rows[ 0 ][ "kol" ] = kol;
						ResData.AcceptChanges();
					}
					else
					{
						V3CS_RefreshTable();
					}
				}
			}
			catch( FormatException )
			{
				V3CS_RefreshTable();
			}
		}

		#endregion

		#region Helper

		private void Save()
		{
			SqlConnection conn = new SqlConnection( Kesco.Lib.Web.DataObjectModel.Env.Docs.ConnectionString );
			SqlCommand cmd = null;

			string sql = @"
INSERT INTO vwОказанныеУслуги
(КодДокумента, Агент1, Агент2, КодУчасткаОтправкиВагона, КодРесурса, РесурсРус, РесурсЛат,
Количество, КодЕдиницыИзмерения, ЦенаБезНДС, КодСтавкиНДС, СуммаНДС, СуммаБезНДС, Всего, Порядок,GuidОказаннойУслуги) ";

			string query = "";

			try
			{
				int order = 0;
				string unionall = "UNION ALL ";
				string alert = "";

				AktUsl usl = new AktUsl( DocID.ToString() );
				if( usl != null && !usl.Unavailable )
				{
					order = usl.GetMaxOrderPosition();
				}

				DataTable percentList = GetStavkaNDS();

				foreach( DataRow rowRes in ResData.Rows )
				{
					int resCod = (int) rowRes[ "cod" ];
					string resRus = System.Convert.IsDBNull( rowRes[ "res" ] ) ? "" : rowRes[ "res" ].ToString();
					string resLat = System.Convert.IsDBNull( rowRes[ "res_lat" ] ) ? "" : rowRes[ "res_lat" ].ToString();
					string ei = System.Convert.IsDBNull( rowRes[ "unit" ] ) ? "NULL" : rowRes[ "unit" ].ToString();
					decimal price = System.Convert.IsDBNull( rowRes[ "price" ] ) ? 0 : System.Convert.ToDecimal( rowRes[ "price" ] );
					decimal kol = System.Convert.IsDBNull( rowRes[ "kol" ] ) ? 1 : System.Convert.ToDecimal( rowRes[ "kol" ] );
					bool ch_kol = System.Convert.IsDBNull( rowRes[ "ch_kol" ] ) ? false : System.Convert.ToBoolean( rowRes[ "ch_kol" ] );
					int percent = System.Convert.IsDBNull( rowRes[ "percent" ] ) ? 3 : System.Convert.ToInt32( rowRes[ "percent" ] );

					decimal percentValue = 0.18m;

					DataRow[] rowsPercent = percentList.Select( "КодСтавкиНДС=" + percent.ToString() );
					if( rowsPercent.Length == 1 )
					{
						percentValue = System.Convert.ToDecimal( rowsPercent[ 0 ][ "Величина" ] );
					}

					StringCollection deliveryIds;
					if( BannedDeliveries.ContainsKey( resCod.ToString() ) )
						deliveryIds = Kesco.Lib.Web.ConvertExtention.Convert.Str2Collection( BannedDeliveries[ resCod.ToString() ] );
					else
						deliveryIds = new StringCollection();


					foreach( DataRow rowDelivery in DeliveryTemp.Rows )
					{
						string delivery = System.Convert.IsDBNull( rowDelivery[ "КодОтправкиВагонаУчасток" ] ) ? "NULL" : rowDelivery[ "КодОтправкиВагонаУчасток" ].ToString();

						if( deliveryIds.Contains( delivery ) )
						{
							alert += delivery + " " + resCod + "\n";
							continue;
						}

						if( ch_kol )
						{
							kol = System.Convert.IsDBNull( rowDelivery[ "Количество" ] ) ? 1 : System.Convert.ToDecimal( rowDelivery[ "Количество" ] );
						}

						if( kol == 0 ) kol = 1;

						decimal summaOutNDS = kol * price;
						summaOutNDS = Kesco.Lib.Web.ConvertExtention.Convert.Round( summaOutNDS, 2 );

						decimal vsego = summaOutNDS * ( 1 + percentValue );
						vsego = Kesco.Lib.Web.ConvertExtention.Convert.Round( vsego, 2 );

						decimal summaNDS = vsego - summaOutNDS;

						query += string.Format( @"
SELECT {0} КодДокумента,0,0,{1} КодУчасткаОтправкиВагона,{2} КодРесурса,
	'{3}' РесурсРус,'{4}' РесурсЛат,{5} Количество,{6} КодЕдиницыИзмерения,{7} ЦенаБезНДС,
	{8} КодСтавкиНДС,{9} СуммаНДС,{10} СуммаБезНДС,{11} Всего,{12} Порядок,newid() " + unionall,
												this.DocID, delivery, resCod, resRus, resLat,
												kol.ToString().Replace( ',', '.' ),
												ei,
												price.ToString().Replace( ',', '.' ),
												percent.ToString().Replace( ',', '.' ),
												summaNDS.ToString().Replace( ',', '.' ),
												summaOutNDS.ToString().Replace( ',', '.' ),
												vsego.ToString().Replace( ',', '.' ),
												++order );
					}
				}

				if( query.Length > 0 )
				{
					query = query.Remove( query.Length - unionall.Length, unionall.Length );

					conn.Open();
					cmd = new SqlCommand( sql + query, conn );
					cmd.ExecuteNonQuery();
				}
			}
			catch( Exception ex )
			{
				throw new Log.DetailedException( ex.Message, ex, cmd );
			}
			finally
			{
				if( conn.State == ConnectionState.Open )
					conn.Close();
			}
		}


		private DataTable GetTempDelivery()
		{
			DataTable dt = new DataTable();

			string guid = Request.QueryString[ "shipguid" ];
			if( guid != null && guid.Length > 0 )
			{
				Kesco.Lib.Web.DataObjectModel.Env.Docs.Find( string.Format( "SELECT * FROM ОтправкаВагоновВыгрузка (nolock) WHERE guid={0}", Kesco.Lib.Web.Entities.Entity.GetSqlLiteral( guid.ToString() ) ), dt );
			}
			return dt;
		}


		private System.Web.UI.WebControls.CheckBox NewCheckBox( int id, bool check )
		{
			System.Web.UI.WebControls.CheckBox chk = new System.Web.UI.WebControls.CheckBox();
			chk.ID = Guid.NewGuid().ToString();
			chk.Checked = check;
			chk.Attributes[ "onclick" ] = string.Format( "doSrvCmd('CheckAgent2',{0},this.checked?1:0)", id );
			return chk;
		}

		#endregion

		#region Data Table Resource

		private void V3CS_RefreshTable()
		{
			StringWriter wr = new StringWriter();
			RenderContentSelectedUsl( wr );
			this.RenderDiv( wr.ToString(), "divTbl" );
		}


		private void V3CS_RefreshResource()
		{
			StringWriter wr = new StringWriter();
			RenderContentResource( wr );
			this.RenderDiv( wr.ToString(), "divRes" );
		}


		private void RenderContentResource( TextWriter w )
		{
			w.Write( @"
			<table width='100%'>" );

			w.Write( "<tr>" );

			w.Write( "<td vAlign=top width='10%'>" );
			w.Write( "Услуги" );
			w.Write( "</td>" );

			w.Write( "<td vAlign=top width='90%'>" );
			Res.RenderContent( w );
			w.Write( "</td></tr></table>" );
		}


		private void RenderContentSelectedUsl( TextWriter w )
		{
			Table tbl = new Table();
			TableRow row;

			tbl.CssClass = "grid8";
			tbl.CellPadding = 0;
			tbl.CellSpacing = 0;
			tbl.Width = new System.Web.UI.WebControls.Unit( "100%" );

			row = this.AddNewRow(
				new HTML_TCell( "", true ),
				new HTML_TCell( "Услуги", false ),
				new HTML_TCell( "Ед", false ),
				new HTML_TCell( "Кол-во", false ),
				new HTML_TCell( "", false ),
				new HTML_TCell( "Цена без НДС", false ),
				new HTML_TCell( "%", false ) );
			row.Cells[ 0 ].Width = new System.Web.UI.WebControls.Unit( "2%" );
			row.Cells[ 1 ].Width = new System.Web.UI.WebControls.Unit( "46%" );
			row.Cells[ 2 ].Width = new System.Web.UI.WebControls.Unit( "7%" );
			row.Cells[ 3 ].Width = new System.Web.UI.WebControls.Unit( "18%" );
			row.Cells[ 4 ].Width = new System.Web.UI.WebControls.Unit( "2%" );
			row.Cells[ 5 ].Width = new System.Web.UI.WebControls.Unit( "18%" );
			row.Cells[ 6 ].Width = new System.Web.UI.WebControls.Unit( "7%" );
			row.CssClass = "gridHeader";

			//row.Cells[2].ColumnSpan = 2;

			tbl.Rows.Add( row );

			ImageButton btnImage;

			DataTable percentList = GetStavkaNDS();

			foreach( DataRow rowRes in ResData.Rows )
			{
				int cod = System.Convert.ToInt32( rowRes[ "cod" ] );
				int percent = System.Convert.ToInt32( rowRes[ "percent" ] );
				TableCell cell = new TableCell();

				row = new TableRow();

				btnImage = new ImageButton();
				btnImage.Attributes[ "onclick" ] = string.Format( "doSrvCmd('DelRes','{0}');", rowRes[ "cod" ] );
				btnImage.ImageUrl = "/styles/delete.gif";
				btnImage.Style.Add( "cursor", "hand" );
				cell.Controls.Add( btnImage );
				cell.HorizontalAlign = HorizontalAlign.Center;
				row.Cells.Add( cell );

				cell = new TableCell();
				cell.Text = rowRes[ "res" ].ToString();
				row.Cells.Add( cell );

				cell = new TableCell();
				cell.Text = GetUnitControl( rowRes[ "cod" ].ToString(), System.Convert.IsDBNull( rowRes[ "unit" ] ) ? 0 : System.Convert.ToInt32( rowRes[ "unit" ] ) );
				row.Cells.Add( cell );

				cell = new TableCell();
				cell.Text = GetEditableCell( "StoreKol", rowRes[ "cod" ].ToString(), System.Convert.ToDecimal( rowRes[ "kol" ] ).ToString( "N2" ), "kol", !System.Convert.ToBoolean( rowRes[ "ch_kol" ] ) );
				row.Cells.Add( cell );

				cell = new HTML_TCell( "", false );
				System.Web.UI.WebControls.CheckBox chk = NewCheckBox( System.Convert.ToInt32( rowRes[ "cod" ] ), System.Convert.ToBoolean( rowRes[ "ch_kol" ] ) );
				chk.ToolTip = "Взять количество из участка отправки";
				chk.Attributes[ "onclick" ] = string.Format( "doSrvCmd('CheckKol',{0},this.checked?1:0);", rowRes[ "cod" ] );
				cell.Controls.Add( chk );
				row.Cells.Add( cell );

				cell = new TableCell();
				cell.Text = GetEditableCell( "StorePrice", rowRes[ "cod" ].ToString(), System.Convert.ToDecimal( rowRes[ "price" ] ).ToString( "N2" ), "price", true );
				row.Cells.Add( cell );

				cell = new TableCell();
				cell.Text = GetPercentControl( cod.ToString(), percent, percentList );
				row.Cells.Add( cell );

				tbl.Rows.Add( row );
			}

			HtmlTextWriter wr = new HtmlTextWriter( w );
			tbl.RenderControl( wr );
		}


		private string GetEditableCell( string cmd, string id, string val, string prefixId, bool enable )
		{
			TextBox txt = new TextBox();

			txt.ID = prefixId + id;
			txt.Text = val;
			txt.Attributes[ "onblur" ] = string.Format( "doSrvCmdAsync('{0}','{1}',this.value,'{2}');", cmd, id, prefixId );
			txt.Attributes[ "onkeydown" ] = "if(event.keyCode==13) event.returnValue=false;";
			txt.Style.Add( "align", "right" );
			txt.Attributes.Add( "align", "right" );
			txt.Enabled = enable;

			StringWriter sw = new StringWriter();
			HtmlTextWriter wr = new HtmlTextWriter( sw );
			txt.RenderControl( wr );

			return sw.ToString();
		}


		private string GetPercentControl( string id, int cur, DataTable percent )
		{
			DropDownList dd = new DropDownList();
			dd.ID = "Price" + id;
			dd.Width = new System.Web.UI.WebControls.Unit( "100%" );
			dd.Attributes[ "onchange" ] = string.Format( "doSrvCmdAsync('{0}','{1}',this.value);", "StorePercent", id );

			foreach( DataRow row in percent.Rows )
			{
				dd.Items.Add( new ListItem( row[ "СтавкаНДС" ].ToString(), row[ "КодСтавкиНДС" ].ToString() ) );
			}

			dd.Items.FindByValue( cur.ToString() ).Selected = true;

			StringWriter sw = new StringWriter();
			HtmlTextWriter wr = new HtmlTextWriter( sw );
			dd.RenderControl( wr );

			return sw.ToString();
		}


		private string GetUnitControl( string id, int cur )
		{
			DropDownList dd = new DropDownList();
			dd.ID = "ResEI" + id;
			dd.Width = new System.Web.UI.WebControls.Unit( "100%" );
			dd.Attributes[ "onchange" ] = string.Format( "doSrvCmdAsync('StoreUnit','{0}',this.value);", id );

			dd.Items.Add( new ListItem( "", "0" ) );

			DataTable unitList = GetUnitList( id );
			foreach( DataRow row in unitList.Rows )
			{
				dd.Items.Add( new ListItem( row[ "ЕдРус" ].ToString(), row[ "Код" ].ToString() ) );
			}

			dd.Items.FindByValue( cur.ToString() ).Selected = true;

			StringWriter sw = new StringWriter();
			HtmlTextWriter wr = new HtmlTextWriter( sw );
			dd.RenderControl( wr );

			return sw.ToString();
		}


		private DataTable GetStavkaNDS()
		{
			DataTable dt = new DataTable();
            var _year = DateTime.Today.Year;
            if (akt != null && !akt.Unavailable)
                _year = akt._Date.Length > 0 ? akt.Date.Year : _year;
            

            if( Session[ "StavkaNDS" ] == null )
			{
                Kesco.Lib.Web.DataObjectModel.Env.Docs.Find("SELECT * FROM Справочники.dbo.СтавкиНДС (nolock) WHERE Действует >= " + _year, dt);
				Session[ "StavkaNDS" ] = dt;
			}
			else
			{
				dt = (DataTable) Session[ "StavkaNDS" ];
			}

			return dt;
		}


		private DataTable GetUnitList( string resId )
		{
			DataTable dt = new DataTable();

			Kesco.Lib.Web.DataObjectModel.Env.Docs.Find( string.Format( @"select a.КодЕдиницыИзмерения Код,ei.ЕдиницаРус ЕдРус from
			(
				select КодЕдиницыИзмерения,0 Осн from Справочники..ЕдиницыИзмеренияДополнительные ei where ei.КодРесурса={0}
				union all
				select КодЕдиницыИзмерения,1 Осн from Справочники..Ресурсы where КодРесурса={0} and КодЕдиницыИзмерения is not null
			) a
			inner join Справочники..ЕдиницыИзмерения ei on a.КодЕдиницыИзмерения=ei.КодЕдиницыИзмерения
			order by осн desc", resId ), dt );

			return dt;
		}

		#endregion

		#region Event Controls

		private void Res_V3EV_Changed( KescoControl sender, ChangedEventArgs e )
		{
			if( e.NewValue.Length > 0 )
			{
				// Проверка уникальности отправок + ресурсов
				foreach( DataRow rowDelivery in DeliveryTemp.Rows )
				{
					string delivery = System.Convert.IsDBNull( rowDelivery[ "КодОтправкиВагонаУчасток" ] ) ? "" : rowDelivery[ "КодОтправкиВагонаУчасток" ].ToString();
					if( delivery.Length > 0 && akt.CheckDelivery( delivery, "-1", e.NewValue ) )
					{
						if( !BannedDeliveries.ContainsKey( e.NewValue ) )
							BannedDeliveries.Add( e.NewValue, "" );

						StringCollection deliveryIds = Kesco.Lib.Web.ConvertExtention.Convert.Str2Collection( BannedDeliveries[ e.NewValue ] );
						if( !deliveryIds.Contains( delivery ) )
							deliveryIds.Add( delivery );
						BannedDeliveries[ e.NewValue ] = Kesco.Lib.Web.ConvertExtention.Convert.Collection2Str( deliveryIds );
					}
				}

				V2.Resources.Resource r = new V2.Resources.Resource( e.NewValue );
				if( !r.Unavailable )
				{
					if( ResData.Select( "cod=" + e.NewValue ).Length == 0 )
					{
						DataRow row = ResData.NewRow();

						row[ "cod" ] = r.ID;
						row[ "res" ] = r._Name;
						row[ "res_lat" ] = r._NameLat;
						if( r._Unit.Length == 0 ) row[ "unit" ] = System.DBNull.Value;
						else row[ "unit" ] = int.Parse( r._Unit );

						ResData.Rows.Add( row );
						ResData.AcceptChanges();
					}
					else
					{
						V3CS_Alert( string.Format( "Услуга '{0}' уже добалена", r._Name ) );
					}
				}

				Res.Value = "";
				Res.SetFocus();

				V3CS_RefreshTable();
				V3CS_RefreshResource();
			}
		}

		#endregion

		#region Refresh methods

		private void RefreshWithWait( string commandName )
		{
			RefreshWithWait( commandName, "Подождите идет сохранение документа..." );
		}


		private void RefreshWithWait( string commandName, string text )
		{
			JS.Write( "var g=document.getElementById('divTbl');" );
			StringWriter w = new StringWriter();

			w.Write( "<table><tr><td>" );
			w.Write( "<img id='loadingIcon' src=\"?_rc=icon&src=Loading.gif\" n=\"0\" onload=\"if(n==0){n++;" );
			w.Write( "doSrvCmdAsync('{0}');", commandName );
			w.Write( "}\"></td>" );

			w.Write( "<td>" );
			w.Write( text );
			w.Write( "</td></tr></table>" );

			//JS.Write("document.getElementById('KescoContent').style.display='none'; g.style.display='block'; g.innerHTML='<div style=\"width:'+g.offsetWidth+'px;height:'+g.offsetHeight+'px;backgroundcolor:block;\">'+{0}+'</div>';",AddJSArg(w.ToString()));
			JS.Write( "g.style.display='block'; g.innerHTML='<div style=\"width:'+g.offsetWidth+'px;height:'+g.offsetHeight+'px;backgroundcolor:block;\">'+{0}+'</div>';", AddJSArg( w.ToString() ) );
		}

		#endregion
	}
}