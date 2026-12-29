using System;
using System.IO;
using System.Data.SqlClient;
using Kesco.Lib.Web.DataObjectModel.Business.V2.Docs.Filter;


namespace Trade
{
	public class ExcelExport : System.Web.IHttpHandler
	{

		private string templateBegin =@"<!DOCTYPE HTML PUBLIC '-//W3C//DTD HTML 4.0 Transitional//EN'>
<HTML xmlns:o='urn:schemas-microsoft-com:office:office' xmlns:x='urn:schemas-microsoft-com:office:excel'>
	<HEAD>
		<meta http-equiv='Content-Type' content='text/html; charset=windows-1251'>
		<meta name='ProgId' content='Excel.Sheet'>

		<style> <!--table {mso-displayed-decimal-separator:'\,'; mso-displayed-thousand-separator:' ';}
	@page {margin:.98in .79in .98in .79in; mso-header-margin:.5in; mso-footer-margin:.5in;}
	tr {mso-height-source:auto;}
	col {mso-width-source:auto;}
	br {mso-data-placement:same-cell;}
	.style0 {mso-number-format:General; text-align:general; vertical-align:bottom; white-space:nowrap; mso-rotate:0; mso-background-source:auto; mso-pattern:auto; color:windowtext; font-size:10.0pt; font-weight:400; font-style:normal; text-decoration:none; font-family:'Arial Cyr'; mso-generic-font-family:auto; mso-font-charset:204; border:none; mso-protection:locked visible; mso-style-name:Обычный; mso-style-id:0;}
	td {mso-style-parent:style0; padding-top:1px; padding-right:1px; padding-left:1px; mso-ignore:padding; color:windowtext; font-size:10.0pt; font-weight:400; font-style:normal; text-decoration:none; font-family:'Arial Cyr'; mso-generic-font-family:auto; mso-font-charset:204; mso-number-format:General; text-align:general; vertical-align:bottom; border:none; mso-background-source:auto; mso-pattern:auto; mso-protection:locked visible; white-space:nowrap; mso-rotate:0;}
	.xl24 {mso-style-parent:style0; font-weight:700; font-family:'Arial Cyr', sans-serif; mso-font-charset:204;}
	-->
		</style>
		<!--[if gte mso 9]><xml>
 <x:ExcelWorkbook>
  <x:ExcelWorksheets>
   <x:ExcelWorksheet>
	<x:Name>ОТЧЁТ</x:Name>
	<x:WorksheetOptions>
	 <x:Print>
	  <x:ValidPrinterInfo/>
	  <x:PaperSizeIndex>9</x:PaperSizeIndex>
	  <x:HorizontalResolution>600</x:HorizontalResolution>
	  <x:VerticalResolution>600</x:VerticalResolution>
	 </x:Print>
	 <x:Selected/>
	 <x:FreezePanes/>
	 <x:FrozenNoSplit/>
	 <x:SplitHorizontal>1</x:SplitHorizontal>
	 <x:TopRowBottomPane>1</x:TopRowBottomPane>
	 <x:ActivePane>2</x:ActivePane>
	 <x:Panes>
	  <x:Pane>
	   <x:Number>3</x:Number>
	  </x:Pane>
	  <x:Pane>
	   <x:Number>2</x:Number>
	   <x:ActiveRow>4</x:ActiveRow>
	   <x:ActiveCol>1</x:ActiveCol>
	  </x:Pane>
	 </x:Panes>
	 <x:ProtectContents>False</x:ProtectContents>
	 <x:ProtectObjects>False</x:ProtectObjects>
	 <x:ProtectScenarios>False</x:ProtectScenarios>
	</x:WorksheetOptions>
   </x:ExcelWorksheet>
  </x:ExcelWorksheets>
  <x:WindowHeight>12525</x:WindowHeight>
  <x:WindowWidth>19035</x:WindowWidth>
  <x:WindowTopX>0</x:WindowTopX>
  <x:WindowTopY>135</x:WindowTopY>
  <x:ProtectStructure>False</x:ProtectStructure>
  <x:ProtectWindows>False</x:ProtectWindows>
 </x:ExcelWorkbook>
</xml><![endif]-->
	</HEAD>

	<body link='blue' vlink='purple'>
		<table x:str border='0' cellpadding='0' cellspacing='0' width='1357' style='TABLE-LAYOUT:fixed;WIDTH:1019pt;BORDER-COLLAPSE:collapse' ID='Table1'>";

		private string templateEnd = "</table></body></HTML>";

		private FilterMrisUsl f;

		public void ProcessRequest( System.Web.HttpContext context )
		{
			f = new FilterMrisUsl();

			if( context.Request.QueryString["dogovor"] == "1" )		f._DogovorFlag = "1";
			if( context.Request.QueryString["ef"] == "1" )			f._EFFlag = "1";
			if( context.Request.QueryString["fo"] == "1" )			f._FOFlag = "1";
			if( context.Request.QueryString["factusl"] == "1" )		f._FactUslFlag = "1";
			if( context.Request.QueryString["go"] == "1" )			f._GOFlag = "1";
			if( context.Request.QueryString["gowesel"] == "1" )		f._GOWeselFlag = "1";
			if( context.Request.QueryString["gp"] == "1" )			f._GPFlag = "1";
			if( context.Request.QueryString["gpwesel"] == "1" )		f._GPWeselFlag = "1";
			if( context.Request.QueryString["imgdoc"] == "1" )		f._ImgDocFlag = "1";
			if( context.Request.QueryString["invoice"] == "1" )		f._InvoiceFlag = "1";
			if( context.Request.QueryString["kol"] == "1" )			f._KolFlag = "1";

			if( context.Request.QueryString["kolmris"] == "1" )		f._KolMrisFlag = "1";
			if( context.Request.QueryString["mrissale"] == "1" )	f._MrisSaleFlag = "1";
			if( context.Request.QueryString["number"] == "1" )		f._NumberFlag = "1";
			if( context.Request.QueryString["child"] == "1" )		f._OtherChildFlag = "1";
			if( context.Request.QueryString["parent"] == "1" )		f._OtherParentFlag = "1";
			if( context.Request.QueryString["pok"] == "1" )			f._PokupatelFlag = "1";
			if( context.Request.QueryString["pril"] == "1" )		f._PrilFlag = "1";
			if( context.Request.QueryString["prod"] == "1" )		f._ProdavetsFlag = "1";
			if( context.Request.QueryString["schet"] == "1" )		f._SchetFlag = "1";
			if( context.Request.QueryString["sign0"] == "1" )		f._Sign0Flag = "1";

			if( context.Request.QueryString["sign1"] == "1" )		f._Sign1Flag = "1";
			if( context.Request.QueryString["signeml"] == "1" )		f._SignEmlFlag = "1";
			if( context.Request.QueryString["signme"] == "1" )		f._SignMeFlag = "1";
			if( context.Request.QueryString["signnoeml"] == "1" )	f._SignNoEmlFlag = "1";
			if( context.Request.QueryString["skladfrom"] == "1" )	f._SkladFromFlag = "1";
			if( context.Request.QueryString["skladto"] == "1" )		f._SkladToFlag = "1";
			if( context.Request.QueryString["sum"] == "1" )			f._SumFlag = "1";
			if( context.Request.QueryString["summris"] == "1" )		f._SumMrisFlag = "1";
			if( context.Request.QueryString["type"] == "1" )		f._TypeFlag = "1";
			if( context.Request.QueryString["docname"] == "1" )		f._DocNameFlag = "1";
			if( context.Request.QueryString["cur"] == "1" )			f._CurFlag = "1";

			context.Response.ContentType = "application/vnd.ms-excel";
			try
			{
				TextWriter tw = new StreamWriter(context.Response.OutputStream,System.Text.Encoding.UTF8);
				tw.Write( templateBegin );
				tw.Write( ExportExcel() );
				tw.Write( templateEnd );
				tw.Flush();
			}
			catch(Exception)
			{
				context.Response.Write( "Произошла ошибка в ExcelExport.ashx" );
				context.Response.ContentType = "text/html";
			}
		}


		/// <summary>
		/// Экспорт таблицы в Excel
		/// </summary>
		private string ExportExcel()
		{
			TextWriter w = new StringWriter();
			w.Write( "<tr>" );

			for( int i = 0; i < f.ColOrder.Length; i++ )
				if( f.IsInArray( FilterMrisUsl.columns, f.ColOrder[i].key ) && f.IsInArray( f.ColVisible, f.ColOrder[i].key) )
					w.Write( "<td>" + f.ColOrder[i].caption + "</td>" );
			w.Write( "</tr>" );

			string s = "";
			SqlConnection cn = new SqlConnection( Kesco.Lib.Web.Config.Settings.DS_document );
			SqlCommand cm = new SqlCommand( f.GetSqlClause( ref s ), cn );
			cm.CommandTimeout = 600;

			try
			{
				cn.Open();
				SqlDataReader r = cm.ExecuteReader();

				while( r.Read() )
				{
					w.Write( "<tr>" );
					for( int i = 0; i < f.ColOrder.Length; i++ )
						if( f.IsInArray( FilterMrisUsl.columns, f.ColOrder[i].key ) && f.IsInArray( f.ColVisible, f.ColOrder[i].key ) )
							f.ColOrder[i].RenderData( null, w, r );

					w.Write( "</tr>" );
				}
			}
			catch( Exception ex )
			{
				throw new Kesco.Lib.Log.DetailedException( ex.Message, ex, cm );
			}
			finally
			{
				cn.Close();
			}

			return w.ToString();
		}


		public bool IsReusable
		{
			get { return false; }
		}

	}
}
