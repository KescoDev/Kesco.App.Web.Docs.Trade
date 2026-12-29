<%@ Register TagPrefix="fckeditorv2" Namespace="FredCK.FCKeditorV2" Assembly="FredCK.FCKeditorV2" %>
<%@ Page language="c#" Codebehind="Editor.aspx.cs" AutoEventWireup="True" Inherits="Trade.Editor" %>
<!DOCTYPE HTML PUBLIC "-//W3C//DTD HTML 4.0 Transitional//EN" >
<HTML>
	<HEAD>
		<title>Редактор текста</title>
		<script language=javascript>
<!--
window.attachEvent( 'onunload', function(){doSrvCmd('UnLoad',GetText());} );
//-->
		</script>
	</HEAD>
	<body>
		<table height="100%" width="100%" cellspacing="0" cellpadding="0" border="0">
			<tr><td height="100%">
			<FCKeditorV2:FCKeditor id="fkEditor" BasePath="~/FCKeditor/" runat="server"></FCKeditorV2:FCKeditor>
			</td></tr>

			<tr><td>
			<input id="btAccept" style="BACKGROUND: url(/Styles/ok.gif) buttonface no-repeat left center; HEIGHT: 25px" onclick="if(document.activeElement==this) KescoAccept();" type="button" value="Подтверждаю">
			<input type="button" style="BACKGROUND: url(/Styles/Refresh.gif) buttonface no-repeat left center; HEIGHT: 25px" id="btRefresh" value=" Сформировать заново" onclick="if(document.activeElement==this) doSrvCmd('Refresh');">
			<input type="button" style="BACKGROUND: url(/Styles/cancel.gif) buttonface no-repeat left center; HEIGHT: 25px" id="btCancel" value="  Закрыть" onclick="if(document.activeElement==this) window.close();">
			</td></tr>
		</table>

<script language="javascript">
<!--

function GetText()
{
	var editor = FCKeditorAPI.GetInstance("fkEditor");
	return editor.GetHTML();
}

function KescoAccept()
{
	doSrvCmd( 'Accept', GetText() );
}

function KescoRefresh(_textDoc)
{
	var editor = FCKeditorAPI.GetInstance("fkEditor");
	editor.SetHTML( _textDoc );
}
//-->
		</script>
	</body>
</HTML>
