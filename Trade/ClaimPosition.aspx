<%@ Page language="c#" Codebehind="ClaimPosition.aspx.cs" AutoEventWireup="True" Inherits="Trade.ClaimPosition" %>
<%@ Register TagPrefix="cc1" Namespace="Kesco.Lib.Web.DataObjectModel.Web.V3" Assembly="DataObjectModel" %>

<HTML>
	<HEAD>
		<title><%=TTL_Form_ПозицияПретензии%></title>
	</HEAD>
	<body>
		<br>
		<table cellSpacing="0" cellPadding="0" width="100%" border="0">
			<tr>
				<td width="150px">
					<%= LBL_Ресурс %>:
				</td>
				<td width="100%">
					<cc1:Resource id="Resource" runat="server" CLID="25" Width="100%"></cc1:Resource>
				</td>
			</tr>
			<tr>
				<td align="right"><span ondblclick="doSrvCmd('ShowResourceRus');"><%= LBL_Рус %></span>:</td>
				<td>
					<cc1:String id="ResourceText" runat="server" Width="100%"></cc1:String>
				</td>
			</tr>
			<!--tr>				
				<td align="right"><span ondblclick="doSrvCmd('ShowResourceLat');">< %= LBL_Лат % ></span>:</td>
				<td>
					<cc1:String id="ResourceTextLat" runat="server" Width="100%"></cc1:String>
				</td>
			</tr-->
			<tr>
				<td colspan="2" align="right">
					<table cellpadding="0" cellspacing="0" border="0">
						<tr>
							<td noWrap rowspan="2"><%= LBL_ВыборЕдиницыИзмерения %>: </td>
							<td rowspan="2">
								<cc1:unitadv id="UnitAdv" Width="150px" runat="server"></cc1:unitadv>
							</td>
							<td nowrap><%= LBL_ЕдиницаИзмерения %>: </td>
							<td colspan="3" nowrap><cc1:unit id="Un" runat="server"></cc1:unit></td>
						</tr>
						<tr>
							<td><%= LBL_Эквивалент %>: </td>
							<td nowrap><div id="divAdvUnit"><%RenderAdvUnit(Response.Output);%></div></td>
							<td nowrap><cc1:number id="MCoef" runat="server"></cc1:number></td>
							<td nowrap><div id="divOsnUnit"><%RenderOsnUnit(Response.Output);%></div></td>
						</tr>
					</table>
				</td>
			</tr>
			<tr>
				<td>
					<%= LBL_Количество %>:
				</td>
					<td><cc1:number id="Kolichestvo" Width="100px" runat="server"></cc1:number></td>
			</tr>
			<TR>
				<td align="center" colSpan="2">
					<hr SIZE="1">
				</td>
			</TR>
			<tr>
				<td noWrap><%= LBL_ЦенаБезНДС %>:</td>
				<td><cc1:number id="CostOutNDS" Width="100px" runat="server"></cc1:number></td>
			</tr>
			<tr>
				<td noWrap><%= LBL_СуммаБезНДС %>:</td>
				<td><cc1:number id="SummaOutNDS" Width="100px" runat="server"></cc1:number></td>
			</tr>
			<tr>
				<td noWrap width="100"><%= LBL_Валюта %>:</td>
				<td><div id="Currency"><%RenderCurrency(Response.Output);%></div></td>
			</tr>

			<TR>
				<td align="center" colSpan="2">
					<hr SIZE="1">
				</td>
			</TR>
			<tr>
				<td colSpan="2">
					<input type="button" style="BACKGROUND: url(/Styles/ok.gif) buttonface no-repeat left center; HEIGHT: 25px" id="btAccept" value=" <%= BTN_Подтверждаю %>" onclick="if(document.activeElement==this) doSrvCmd('Accept');">
					<input type="button" style="BACKGROUND: url(/Styles/delete.gif) buttonface no-repeat left center; HEIGHT: 25px" id="btDelete" value=" <%= BTN_НаУдаление %>" onclick="if(document.activeElement==this) doSrvCmd('Delete');">
					<input type="button" style="BACKGROUND: url(/Styles/cancel.gif) buttonface no-repeat left center; HEIGHT: 25px" id="btCancel" value="    <%= BTN_Закрыть %>" onclick="if(document.activeElement==this) window.close();">
				</td>
			</tr>
		</table>
		<%RenderClientCode(Response.Output);%>
		<script language="javascript">
<!--
window.returnValue=false;

//-->
		</script>
	</body>
</HTML>
