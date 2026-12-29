<%@ Register TagPrefix="cc1" Namespace="Kesco.Lib.Web.DataObjectModel.Web.V3" Assembly="DataObjectModel" %>
<%@ Page language="c#" Codebehind="PredoplataPosition.aspx.cs" AutoEventWireup="True" Inherits="Trade.PredoplataPosition" %>

<HTML>
	<HEAD>
		<title>Позиция счета</title>
	</HEAD>
	<body>
		<br>
		<table cellSpacing="0" cellPadding="0" width="100%" border="0">
			<tr style="DISPLAY:none">
				<td width="200">
					<nobr>Служебная записка:</nobr>
					<font size="1">(резервирование)</font>
				</td>
				<td width="100%">
					<cc1:doc id="OTG" runat="server" Width="100%"></cc1:doc>
				</td>
			</tr>
			<tr style="DISPLAY:none">
				<td align="center" colSpan="2">
					<hr SIZE="1">
				</td>
			</tr>
			<tr>
				<td>
					Ресурс:
				</td>
				<td width="100%">
					<cc1:Resource id="Resource" runat="server" CLID="25" Width="100%"></cc1:Resource>
				</td>
			</tr>
			<tr>
				<td align="right">
				</td>
				<td>
					<cc1:String id="ResourceText" runat="server" Width="100%"></cc1:String>
				</td>
			</tr>
			<tr>
				<td colspan="2" styles='PADDING-LEFT:0px'>
					<table cellpadding="0" cellspacing="0" border=0 width="400px">
						<tr>
							<td noWrap rowspan="2" styles='PADDING-LEFT:0px' width="121">Выбор ед. изм.: </td>
							<td rowspan="2" styles='PADDING-LEFT:0px'>
								<cc1:unitadv id="UnitAdv" Width="150px" runat="server"></cc1:unitadv>
							</td>
							<td nowrap>Ед. изм.: </td>
							<td colspan="3" nowrap><cc1:unit id="Un" runat="server"></cc1:unit></td>
						</tr>
						<tr>
							<td>Эквивалент: </td>
							<td nowrap><div id="divAdvUnit"><%RenderAdvUnit(Response.Output);%></div></td>
							<td nowrap><cc1:number id="MCoef" runat="server" ></cc1:number></td>
							<td nowrap><div id="divOsnUnit"><%RenderOsnUnit(Response.Output);%></div></td>
						</tr>
					</table>
				</td>
			</tr>
			<tr>
				<td>
					Количество:
				</td>
				<td width="100"><cc1:number id="Kolichestvo" Width="100px" runat="server"></cc1:number></td>
			</tr>
			<TR>
				<td align="center" colSpan="2">
					<hr SIZE="1">
				</td>
			</TR>
			<tr>
				<td nowrap>
					Цена без НДС:
				</td>
				<td style="PADDING-LEFT:0px">
					<table cellpadding="0" cellspacing="0" width="100%">
						<tr>
							<td width="100"><cc1:number id="CostOutNDS" Width="100px" runat="server"></cc1:number></td>
							<td width="10">&nbsp;</td>
							<td width="100" nowrap>Ставка НДС:</td>
							<td><cc1:select id="StavkaNDS" Width="100px" runat="server"></cc1:select></td>
						</tr>
					</table>
				</td>
			</tr>
			<tr>
				<td nowrap>
					Сумма без НДС:
				</td>
				<td style="PADDING-LEFT:0px">
					<table cellpadding="0" cellspacing="0" width="100%">
						<tr>
							<td width="100"><cc1:number id="SummaOutNDS" Width="100px" runat="server"></cc1:number></td>
							<td width="10">&nbsp;</td>
							<td width="100" nowrap>НДС:</td>
							<td><cc1:number id="SummaNDS" Width="100px" runat="server"></cc1:number></td>
						</tr>
					</table>
				</td>
			</tr>
			<tr>
				<td nowrap>
					Всего:
				</td>
				<td style="PADDING-LEFT:0px">
					<table cellpadding="0" cellspacing="0" width="100%">
						<tr>
							<td width="100"><cc1:number id="Vsego" Width="100px" runat="server"></cc1:number></td>
							<td width="10">&nbsp;</td>
							<td width="100" nowrap>Валюта:</td>
							<td><div id="Currency"><%RenderCurrency(Response.Output);%></div></td>
						</tr>
					</table>
				</td>
			</tr>

			<TR>
				<td align="center" colSpan="2">
					<hr SIZE="1">
				</td>
			</TR>
			<tr>
				<td colSpan="2">
					<input type="button" style="BACKGROUND: url(/Styles/ok.gif) buttonface no-repeat left center; HEIGHT: 25px" id="btAccept" value="Сохранить" onclick="if(document.activeElement==this) doSrvCmd('Accept');">
					<input type="button" style="BACKGROUND: url(/Styles/delete.gif) buttonface no-repeat left center; HEIGHT: 25px" id="btDelete" value=" Удалить" onclick="if(document.activeElement==this) doSrvCmd('Delete');">
					<input type="button" style="BACKGROUND: url(/Styles/cancel.gif) buttonface no-repeat left center; HEIGHT: 25px" id="btCancel" value="  Закрыть" onclick="if(document.activeElement==this) window.close();">
					<input type="button" style="BACKGROUND: url(/Styles/Information.gif) buttonface no-repeat left center; HEIGHT: 25px" id="btHelp" value="  Справка" onclick="if(document.activeElement==this) doSrvCmd('Help');">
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
