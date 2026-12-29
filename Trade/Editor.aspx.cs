using System;
using System.IO;
using System.Text.RegularExpressions;
using System.Web.UI.WebControls;
using V2 = Kesco.Lib.Web.DataObjectModel.Business.V2;
using V3 = Kesco.Lib.Web.DataObjectModel.Web.V3;


namespace Trade
{
	public partial class Editor : V3.EntityPage
	{

		private V2.Docs.Doc d;
		private V2.Docs.Doc.HTMLRendererParameters p;

		private string TypeDoc
		{
			get
			{
				if( Request.QueryString[ "type" ] == null ) throw new Exception( "Не указан тип документа." );
				if( !Regex.IsMatch( Request.QueryString[ "type" ], "^\\d+$", RegexOptions.IgnoreCase ) ) throw new Exception( "Не корректно указан тип документа." );
				return Request.QueryString[ "type" ];
			}
		}


		protected override void V3_Init()
		{
			base.V3_Init();

			if( !postRequest )
			{
				ChannelRead();
				ChannelClose();
				fkEditor.Height = new Unit( "100%" );
			}

			d = Kesco.Lib.Web.DataObjectModel.Business.V2.Docs.Doc.CreateConcrete( entityID.ToString() );

			d.InitializeHTMLRendererParameters( ref p, this );

			if( !postRequest )
			{
				if( d._HTMLText.Length > 0 ) fkEditor.Value = d._HTMLText;
				else
				{
					switch( TypeDoc )
					{
						case Kesco.Lib.Web.DocTypes.DocType._ActUSL:
							V2.Docs.AKTS.AktUsl akt = new Kesco.Lib.Web.DataObjectModel.Business.V2.Docs.AKTS.AktUsl( entityID.ToString() );
							fkEditor.Value = akt.GetText_AktUsl();
							break;

						case Kesco.Lib.Web.DocTypes.DocType._Claim:
							V2.Docs.SCH.Claim clm = new Kesco.Lib.Web.DataObjectModel.Business.V2.Docs.SCH.Claim( entityID.ToString() );
							fkEditor.Value = clm.GetText();
							break;

						default:
							StringWriter w = new StringWriter();
							d.RenderHTML( w, p );
							fkEditor.Value = w.ToString();
							break;
					}
				}
			}
		}


		protected override void V3_SaveState()
		{
			base.V3_SaveState();
			if( p != null ) p.Serialize( El );
		}


		protected override void V3_LoadState()
		{
			base.V3_LoadState();
			if( p != null ) p.Deserialize( El );
		}


		protected override void V3_ProcessClientCommand( string name )
		{
			switch( name )
			{
				case "Accept":
					Accept( ElCmd.GetAttribute( "arg0" ) );
					break;
				case "Refresh":
					Refresh( ElCmd.GetAttribute( "arg0" ) );
					break;
				case "UnLoad":
					UnLoad( ElCmd.GetAttribute( "arg0" ) );
					break;

				case "HTMLRendererParameters":
					p.ProcessClientCommand( ElCmd.GetAttribute( "arg0" ) );
					break;
				default:
					base.V3_ProcessClientCommand( name );
					break;
			}
		}


		private string GetUnicodeText( string _textDoc )
		{
			StringWriter w = new StringWriter();
			byte[] bytes = System.Text.Encoding.Unicode.GetBytes( _textDoc );
			byte[] wbytes = System.Text.UnicodeEncoding.Convert( System.Text.Encoding.Unicode, System.Text.Encoding.GetEncoding( "windows-1251" ), bytes );
			System.Text.Encoding enc = System.Text.Encoding.GetEncoding( "windows-1251" );

			for( int i = 0; i < wbytes.Length; i++ )
			{
				if( wbytes[ i ] == 63 && bytes[ i * 2 + 1 ] > 0 ) w.Write( "&#{0};", bytes[ i * 2 ] + bytes[ i * 2 + 1 ] * 256 );
				else w.Write( enc.GetChars( wbytes, i, 1 ) );
			}

			return w.ToString().Replace( "<P>&nbsp;</P>", "" );
		}


		private void Accept( string _textDoc )
		{
			switch( TypeDoc )
			{
				case Kesco.Lib.Web.DocTypes.DocType._ActUSL:
					V2.Docs.AKTS.AktUsl akt = new Kesco.Lib.Web.DataObjectModel.Business.V2.Docs.AKTS.AktUsl( entityID.ToString() );
					akt._HTMLText = GetUnicodeText( _textDoc );
					break;

				case Kesco.Lib.Web.DocTypes.DocType._Claim:
					V2.Docs.SCH.Claim clm = new Kesco.Lib.Web.DataObjectModel.Business.V2.Docs.SCH.Claim( entityID.ToString() );
					clm._HTMLText = GetUnicodeText( _textDoc );
					break;

				default:
					d._HTMLText = GetUnicodeText( _textDoc );
					break;
			}

			ChannelWrite();
			Close();
		}


		private void Close()
		{
			JS.Write( "window.returnValue='1';window.close();" );
		}


		private void Refresh( string dialogResult )
		{
			if( dialogResult.Equals( "0" ) )
			{
				JS.Write( "document.body.removeChild(document.getElementById('divMenu'));" );
			}
			else if( dialogResult.Equals( "1" ) )
			{
				JS.Write( "document.body.removeChild(document.getElementById('divMenu'));" );
				string _text = "";
				switch( TypeDoc )
				{
					case Kesco.Lib.Web.DocTypes.DocType._ActUSL:
						V2.Docs.AKTS.AktUsl akt = new Kesco.Lib.Web.DataObjectModel.Business.V2.Docs.AKTS.AktUsl( entityID.ToString() );
						_text = akt.GetText_AktUsl();
						break;

					case Kesco.Lib.Web.DocTypes.DocType._Claim:
						V2.Docs.SCH.Claim clm = new Kesco.Lib.Web.DataObjectModel.Business.V2.Docs.SCH.Claim( entityID.ToString() );
						_text = clm.GetText();
						break;

					default:
						StringWriter w = new StringWriter();
						d.RenderHTML( w, p );
						_text = w.ToString();
						break;

				}
				JS.Write( "KescoRefresh({0});", AddJSArg( _text ) );

			}
			else if( dialogResult.Equals( "2" ) )
			{
				JS.Write( "document.body.removeChild(document.getElementById('divMenu'));" );
				string _text = "";
				switch( TypeDoc )
				{
					case Kesco.Lib.Web.DocTypes.DocType._ActUSL:
						V2.Docs.AKTS.AktUsl akt = new Kesco.Lib.Web.DataObjectModel.Business.V2.Docs.AKTS.AktUsl( entityID.ToString() );
						_text = akt.GetText_AktUsl_Table();
						break;
				}
				JS.Write( "KescoRefresh({0});", AddJSArg( _text ) );
			}
			else
			{
				StringWriter dw = new StringWriter();

				dw.Write( "<table style=\"position:absolute;top:0px;left:0px\" width=\"100%\" height=\"100%\">" );
				dw.Write( "<tr><td width=\"50%\"></td><td height=\"50%\"></td><td></td width=\"50%\"></tr>" );
				dw.Write( "<tr><td width=\"50%\" ></td><td style=\"width:300px;height:60px;padding:10px;background-color:silver;border:1px solid black\" valign=\"top\">" );
				dw.Write( "<nobr><span style=\"font-size:11pt\"><b>Вы уверены, что хотите перестроить текст?</b></span></nobr>" );

				if( p != null ) p.Render( dw );

				dw.Write( "<br>" );
				dw.Write( "<br>" );
				dw.Write( "<div align=\"right\"><nobr>" );

				if( TypeDoc.Equals( Kesco.Lib.Web.DocTypes.DocType._ActUSL ) )
				{
					dw.Write( "<Input type=\"button\" style=\"BACKGROUND-COLOR:buttonface\" value=\"Да. В текстовом виде\" onclick=\"doSrvCmd('Refresh','1');\"/>" );
					dw.Write( "<Input type=\"button\" style=\"BACKGROUND-COLOR:buttonface\" value=\"Да. В табличном виде\" onclick=\"doSrvCmd('Refresh','2');\"/>" );
				}
				else
				{
					dw.Write( "<Input type=\"button\" style=\"BACKGROUND-COLOR:buttonface\" value=\"Перестроить\" onclick=\"doSrvCmd('Refresh','1');\"/>" );
				}

				dw.Write( "<Input type=\"button\" style=\"BACKGROUND-COLOR:buttonface\" value=\"Отмена\" onclick=\"doSrvCmd('Refresh','0');\"/>" );

				dw.Write( "</nobr></div>" );

				dw.Write( "</td><td width=\"50%\"></td></tr>" );
				dw.Write( "<tr><td></td><td height=\"50%\"></td><td></td></tr>" );
				dw.Write( "</table>" );

				JS.Write( "var d = document.createElement('DIV');d.id='divMenu';d.innerHTML={0};document.body.appendChild(d);", AddJSArg( dw.ToString() ) );
			}
		}


		private void UnLoad( string _textDoc )
		{
			_textDoc = GetUnicodeText( _textDoc );
			switch( TypeDoc )
			{
				case Kesco.Lib.Web.DocTypes.DocType._ActUSL:
					V2.Docs.AKTS.AktUsl akt = new Kesco.Lib.Web.DataObjectModel.Business.V2.Docs.AKTS.AktUsl( entityID.ToString() );
					if( !akt._HTMLText.Equals( _textDoc ) )
						JS.Write( @"if(confirm('Текст документа был изменен! Записать?')) KescoAccept();" );
					break;
				case Kesco.Lib.Web.DocTypes.DocType._Claim:
					V2.Docs.SCH.Claim clm = new Kesco.Lib.Web.DataObjectModel.Business.V2.Docs.SCH.Claim( entityID.ToString() );
					if( !clm._HTMLText.Equals( _textDoc ) )
						JS.Write( @"if(confirm('Текст документа был изменен! Записать?')) KescoAccept();" );
					break;
				default:

					if( !d._HTMLText.Equals( _textDoc ) )
						JS.Write( @"if(confirm('Текст документа был изменен! Записать?')) KescoAccept();" );
					break;
			}
		}

	}
}