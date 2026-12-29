using System;
using System.Data;
using System.IO;
using System.Web.UI;
using System.Web.UI.WebControls;
using Kesco.Lib.Web.DataObjectModel.Business.V2.Docs.Filter;
using Kesco.Lib.Web.DataObjectModel.Business.V2.Docs.SCH;
using V2 = Kesco.Lib.Web.DataObjectModel.Business.V2;

namespace Kesco.Lib.Web.DataObjectModel.Web.V3
{
	public partial class AddSumm : V3.EntityPage
	{
        protected V2.Docs.SCH.Nakladnaya ttn;

		#region Property
		protected decimal Summa
		{
			get
			{
				if(!El.HasAttribute("AddSummS"))
					El.SetAttribute("AddSummS","0");

				return decimal.Parse(El.GetAttribute("AddSummS"));
			}
			set
			{
				El.SetAttribute("AddSummS",value.ToString());
			}
		}
		protected int StavkaNds
		{
			get
			{
				if(!El.HasAttribute("StavkaNdsS"))
					El.SetAttribute("StavkaNdsS","3");

				return int.Parse(El.GetAttribute("StavkaNdsS"));
			}
			set
			{
				El.SetAttribute("StavkaNdsS",value.ToString());
			}
		}

		protected int SkladFromId
		{
			get
			{
				if(!El.HasAttribute("SkaldFromS"))
					El.SetAttribute("SkaldFromS","0");

				return int.Parse(El.GetAttribute("SkaldFromS"));
			}
			set
			{
				El.SetAttribute("SkaldFromS",value.ToString());
			}
		}
		protected  int SkladToId
		{
			get
			{
				if(!El.HasAttribute("SkladToS"))
					El.SetAttribute("SkladToS","0");

				return int.Parse(El.GetAttribute("SkladToS"));
			}
			set
			{
				El.SetAttribute("SkladToS",value.ToString());
			}
		}
		protected Sklad DeliverySkladFrom;
		protected Sklad DeliverySkladTo;


		int Post
		{
			get { return GetQueryStringIntParameter( "post" ); }
		}
		int Plat
		{
			get { return GetQueryStringIntParameter( "plat" ); }
		}


		#endregion

		#region Override
		protected override void V3_Init()
		{
			base.V3_Init();

            string id = Request.QueryString["id"];
            var ttn = new Nakladnaya(id);

			if(!postRequest)
			{
				if(Request.QueryString["sf"]!=null) this.SkladFromId = int.Parse(Request.QueryString["sf"].Length==0?"0":Request.QueryString["sf"]);
				if(Request.QueryString["st"]!=null) this.SkladToId = int.Parse(Request.QueryString["st"].Length==0?"0":Request.QueryString["st"]);
			}

			//Склады в позициях
			DeliverySkladFrom = new Sklad();
			DeliverySkladFrom.Width = new System.Web.UI.WebControls.Unit("100%");
			DeliverySkladFrom.Page=this;
			DeliverySkladFrom.ID="DeliverySkladFrom";
            DeliverySkladFrom.CLID = 18;            
			DeliverySkladFrom.DataSource.Type.Add( V2.Persons.SkladType._SkladProduced );
			DeliverySkladFrom.DataSource.Type.Add( V2.Persons.SkladType._SkladMaterials );
			DeliverySkladFrom.DataSource.Type.Add( V2.Persons.SkladType._Sklad );
			DeliverySkladFrom.DataSource.Type.Add( V2.Persons.SkladType._Virt );
			DeliverySkladFrom.DataSource.Type.Fixed=DeliverySkladFrom.DataSource.Type.Enabled=true;

            DeliverySkladFrom.DataSource.StoreActual.Value = (ttn._Date.Length == 0 ? DateTime.Today : ttn.Date);
            DeliverySkladFrom.DataSource.StoreActual.Enabled = DeliverySkladFrom.DataSource.StoreActual.Fixed = true;

			DeliverySkladFrom.NextControl = DeliverySkladTo;

			if (Post>0)
			{
				DeliverySkladFrom.DataSource.Rasporyaditel.Add(Post);
				DeliverySkladFrom.DataSource.Rasporyaditel.Fixed=DeliverySkladFrom.DataSource.Rasporyaditel.Enabled=true;
			}

			DeliverySkladFrom.V3EV_Changed += new ChangedEventHandler(DeliverySkladFrom_V3EV_Changed);
			//DeliverySkladFrom.V3EV_BeforeSearch+=new EventHandler(DeliverySkladFrom_V3EV_BeforeSearch);
			//DeliverySkladFrom.PreRender+=new EventHandler(DeliverySkladFrom_PreRender);
			v3Controls.Add( DeliverySkladFrom.ID, DeliverySkladFrom );

			DeliverySkladTo = new Sklad();
			DeliverySkladTo.Width = new System.Web.UI.WebControls.Unit("100%");
			DeliverySkladTo.Page=this;
			DeliverySkladTo.ID="DeliverySkladTo";
            DeliverySkladTo.CLID = 18;
			DeliverySkladTo.DataSource.Type.Add( V2.Persons.SkladType._SkladProduced );
			DeliverySkladTo.DataSource.Type.Add( V2.Persons.SkladType._SkladMaterials );
			DeliverySkladTo.DataSource.Type.Add( V2.Persons.SkladType._Sklad );
			DeliverySkladTo.DataSource.Type.Add( V2.Persons.SkladType._Virt );
			DeliverySkladTo.DataSource.Type.Fixed=DeliverySkladTo.DataSource.Type.Enabled=true;

            DeliverySkladTo.DataSource.StoreActual.Value = (ttn._Date.Length == 0 ? DateTime.Today : ttn.Date);
            DeliverySkladTo.DataSource.StoreActual.Enabled = DeliverySkladTo.DataSource.StoreActual.Fixed = true;

			if (Plat>0)
			{
				DeliverySkladTo.DataSource.Rasporyaditel.Add(Plat);
				DeliverySkladTo.DataSource.Rasporyaditel.Fixed=DeliverySkladTo.DataSource.Rasporyaditel.Enabled=true;
			}

			DeliverySkladTo.V3EV_Changed+=new ChangedEventHandler(DeliverySkladTo_V3EV_Changed);
			//DeliverySkladTo.V3EV_BeforeSearch+=new EventHandler(DeliverySkladTo_V3EV_BeforeSearch);
			//DeliverySkladTo.PreRender+=new EventHandler(DeliverySkladTo_PreRender);
			v3Controls.Add(DeliverySkladTo.ID, DeliverySkladTo);
		}
		protected override void Render( HtmlTextWriter w )
		{
			string title = "Суммы по отравкам";

			w.Write( "<base target='_self'>" );
			w.Write( "<title>{0}</title>", title );

			w.Write( "<style type=\"text/css\">" );
			w.Write( Styles.ToString() );
			w.Write(".nmb{background-color:white;text-align:right;padding-right:2px;}");
			w.Write(".gn{font-weight:bold;COLOR: green;text-align:right}");
			w.Write(".rn{font-weight:bold;COLOR: red;text-align:right}");
			w.Write( "\n</style>" );

			w.Write("<div id='divTbl'>");
			RenderContentSumm(w);
			w.Write("</div>");

			w.Write(@"<input id='OK' style='BACKGROUND: url(/Styles/ok.gif) buttonface no-repeat left center; HEIGHT: 25px' onclick='if(document.activeElement==this) doSrvCmd(""Ok"");' type='button' value='Подтверждаю'>
					<input type='button' style='BACKGROUND: url(/Styles/cancel.gif) buttonface no-repeat left center; HEIGHT: 25px' id='btCancel' value='  Закрыть' onclick='if(document.activeElement==this) window.close();'>");

			RenderClientCode(w);
		}

		protected override void V3_ProcessClientCommand(string name)
		{
			switch(name)
			{
				case "StoreSumm":
					StoreSumm(ElCmd.GetAttribute("arg0"));
					break;
				case "StorePercent":
					StoreStavka(ElCmd.GetAttribute("arg1"));
					break;
				case "Ok":
					V3CS_Close("1,"+GetResult());
					break;
				default:
					base.V3_ProcessClientCommand (name);
					break;
			}

		}

		private void StoreStavka(string s)
		{
			try
			{
				if(s.Length>0)
				{
					this.StavkaNds = int.Parse(s);
				}
			}catch(FormatException)
			{
				V3CS_RefreshContentSumm();
			}
		}

		private void StoreSumm(string sum)
		{
			try
			{
				if(sum.Length>0)
					this.Summa =  Kesco.Lib.Web.ConvertExtention.Convert.Str2Decimal(sum);
			}
			catch(Exception)
			{
				V3CS_RefreshContentSumm();
			}
		}

		#endregion

		#region Events
		protected void DeliverySkladFrom_V3EV_Changed(KescoControl sender,ChangedEventArgs e)
		{
			if( e.NewValue.Length > 0 )
				this.SkladFromId = int.Parse(e.NewValue);

			V3CS_RenderSkladFrom();

			sender.Value = "";

			DeliverySkladTo.SetFocus();
		}
		protected void DeliverySkladTo_V3EV_Changed(KescoControl sender,ChangedEventArgs e)
		{
			if( e.NewValue.Length > 0 )
				this.SkladToId = int.Parse(e.NewValue);

			V3CS_RenderSkladTo();

			sender.Value = "";

			V3CS_SetFocus( "StoreSumm" );
		}
		#endregion

		#region Render
		private void RenderContentSumm(TextWriter w)
		{
			Table tbl = new Table();
			TableRow row;
			tbl.CellPadding = 0;
			tbl.CellSpacing = 0;

			row = this.AddNewRow(
				new HTML_TCell("",false),
				new HTML_TCell("",false));
			row.Cells[0].Width = new System.Web.UI.WebControls.Unit("150px");
			row.Cells[1].Width = new System.Web.UI.WebControls.Unit("150px");

			row.Cells[0].HorizontalAlign = HorizontalAlign.Left;
			row.Cells[1].HorizontalAlign = HorizontalAlign.Left;

			row.Cells[0].VerticalAlign = VerticalAlign.Top;
			row.Cells[1].VerticalAlign = VerticalAlign.Top;

			tbl.Rows.Add(row);

			DataTable percentList = GetStavkaNDS();
			TableCell cell;

			StringWriter wr2 = new StringWriter();

			row = new TableRow();
			cell = new TableCell();
			cell.ColumnSpan = 2;
			this.RenderSkladFrom(wr2);
			cell.Text = "Склад поставщика: <b>"+ string.Format("<div id='divSklad1'>{0}</div>",wr2.ToString()) + "</b>" +
				string.Format( "<span id=\"{0}\">", DeliverySkladFrom.ID ) + DeliverySkladFrom.GetContent() + "</span>";
			row.Cells.Add(cell);
			tbl.Rows.Add(row);

			row = new TableRow();
			cell = new TableCell();
			cell.ColumnSpan = 2;
			wr2 = new StringWriter();
			this.RenderSkladTo(wr2);
			cell.Text = "Склад плательщика: <b>" + string.Format("<div id='divSklad2'>{0}</div>",wr2.ToString()) + "</b>" +
				string.Format( "<span id=\"{0}\">", DeliverySkladTo.ID ) + DeliverySkladTo.GetContent() + "</span>";
			row.Cells.Add(cell);
			tbl.Rows.Add(row);

			row = new TableRow();

			cell = new TableCell();
			cell.ColumnSpan = 2;
			cell.Text="<hr size=1 width='100%'>";
			row.Cells.Add(cell);
			tbl.Rows.Add(row);

			//----
			row = new TableRow();

			cell = new TableCell();
			cell.Text = "Цена: <br>"+GetEditableCell("StoreSumm",this.Summa.ToString("N2"),true);
			row.Cells.Add(cell);

			cell = new TableCell();
			cell.Text = "Ставка НДС: <br>"+GetPercentControl("StoreStavka",this.StavkaNds,percentList);
			row.Cells.Add(cell);

			tbl.Rows.Add(row);


			row = new TableRow();

			cell = new TableCell();
			cell.ColumnSpan = 2;
			cell.Text="<hr size=1 width='100%'>";
			row.Cells.Add(cell);
			tbl.Rows.Add(row);

			HtmlTextWriter wr = new HtmlTextWriter(w);
			tbl.RenderControl(wr);
		}
		private void V3CS_RefreshContentSumm()
		{
			StringWriter wr = new StringWriter();
			RenderContentSumm(wr);
			this.RenderDiv(wr.ToString(),"divTbl");
		}
		private void V3CS_RenderSkladFrom()
		{
			StringWriter wr = new StringWriter();
			RenderSkladFrom(wr);
			this.RenderDiv(wr.ToString(),"divSklad1");
		}
		private void V3CS_RenderSkladTo()
		{
			StringWriter wr = new StringWriter();
			RenderSkladTo(wr);
			this.RenderDiv(wr.ToString(),"divSklad2");
		}
		private void RenderSkladFrom(TextWriter w)
		{
			if(this.SkladFromId!=0)
			{
				V2.Persons.Sklad2 s = new V2.Persons.Sklad2(this.SkladFromId.ToString());
				w.Write(s.Unavailable ? "" : s._Name);
			}
			else
			{
				w.Write("");
			}
		}
		private void RenderSkladTo(TextWriter w)
		{
			if(this.SkladToId!=0)
			{
				V2.Persons.Sklad2 s = new V2.Persons.Sklad2(this.SkladToId.ToString());
				w.Write(s.Unavailable ? "" : s._Name);
			}
			else
			{
				w.Write("");
			}

		}
		#endregion

		#region Helper
		private DataTable GetStavkaNDS()
		{
			DataTable dt = new DataTable();

			if(Session["StavkaNDS"]==null)
			{
				Kesco.Lib.Web.DataObjectModel.Env.Docs.Find("select * from Справочники..СтавкиНДС (nolock) WHERE Действует=1",dt);
				Session["StavkaNDS"] = dt;
			}
			else
			{
				dt = (DataTable)Session["StavkaNDS"];
			}

			return dt;
		}
		private string GetEditableCell(string cmd,string val,bool enable)
		{
			TextBox txt = new TextBox();

			txt.ID = "StoreSumm";
			txt.Text = val;
			txt.Attributes["onblur"] = string.Format("doSrvCmdAsync('{0}',this.value);",cmd);
			txt.Attributes["onkeydown"] = "if(event.keyCode==13){doSrvCmd('" + cmd + "',this.value); if(document.getElementById('StoreStavka'))document.getElementById('StoreStavka').focus();}";

			txt.Style.Add("align","right");
			txt.Attributes.Add("align","right");
			txt.Enabled = enable;

			StringWriter sw = new StringWriter();
			HtmlTextWriter wr = new HtmlTextWriter(sw);
			txt.RenderControl(wr);

			return sw.ToString();
		}
		private string GetPercentControl(string id,int cur,DataTable percent)
		{
			DropDownList dd = new DropDownList();
			dd.ID = id;
			dd.Width = new System.Web.UI.WebControls.Unit("100%");
			dd.Attributes["onchange"]=string.Format("doSrvCmdAsync('{0}','{1}',this.value);","StorePercent",id);

			foreach(DataRow row in percent.Rows)
			{
				dd.Items.Add(new ListItem(row["СтавкаНДС"].ToString(),row["КодСтавкиНДС"].ToString()));
			}

			dd.Items.FindByValue(cur.ToString()).Selected = true;

			StringWriter sw = new StringWriter();
			HtmlTextWriter wr = new HtmlTextWriter(sw);
			dd.RenderControl(wr);

			return sw.ToString();
		}
		private string GetResult()
		{
			string res = "";
			string percent = "0";

			DataTable dt = GetStavkaNDS();
			DataRow []rows = dt.Select("КодСтавкиНДС="+this.StavkaNds.ToString());
			if(rows.Length==1)
			{
				percent = (System.Convert.ToDouble(rows[0]["Величина"])).ToString("N2").Replace(',','.');
			}
			res += this.StavkaNds.ToString()+","+this.Summa.ToString("N2").Replace(',','.')+","+percent+","+this.SkladFromId.ToString()+","+this.SkladToId.ToString();
			res += ","+(Request.QueryString["shipguid"]==null?"":Request.QueryString["shipguid"]);
			return res;
		}
		#endregion
	}
}
