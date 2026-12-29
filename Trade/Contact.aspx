<%@ Register TagPrefix="cc1" Namespace="Kesco.Lib.Web.DataObjectModel.Web.V3" Assembly="DataObjectModel" %>
<%@ Page language="c#" Codebehind="Contact.aspx.cs" AutoEventWireup="True" Inherits="Trade.Contact" %>

<HTML>
	<HEAD>
		<title>Выбор контакта</title>
	</HEAD>
	<body><br>
		<table cellSpacing="0" cellPadding="0" width="100%" border="0">
			<tr>
				<td>Для лица: </td>
				<td>
					<div id="fPerson"></div></td></tr>
			<tr>
				<td noWrap>выберите контакт:</td>
				<td width="100%"><cc1:conractadv id="fContact" runat="server" Width="100%"></cc1:conractadv></td></tr>
			<tr>
				<td colspan="2">
					<hr size="1" width="100%">
				</td>
			</tr>
			<tr>
				<td colspan="2" align="center">
					<input type="button" style="BACKGROUND: url(/Styles/ok.gif) buttonface no-repeat left center; HEIGHT: 25px" id="btAccept" value="Подтверждаю" onclick="if(document.activeElement==this) doSrvCmd('Accept');">
					<input type="button" style="BACKGROUND: url(/Styles/cancel.gif) buttonface no-repeat left center; HEIGHT: 25px" id="btCancel" value="  Закрыть" onclick="if(document.activeElement==this) {window.returnValue='';window.opener=this; window.close();}">
				</td>
			</tr></table>
		<%RenderClientCode(Response.Output);%>
	</body>
</HTML>
