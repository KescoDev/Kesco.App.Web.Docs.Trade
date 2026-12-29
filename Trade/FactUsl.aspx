<%@ Register TagPrefix="cc1" Namespace="Kesco.Lib.Web.DataObjectModel.Web.V3" Assembly="DataObjectModel" %>
<%@ Page language="c#" Codebehind="FactUsl.aspx.cs" AutoEventWireup="True" Inherits="Trade.FactUsl" %>

<HTML>
  <HEAD>
		<title>Выполненные работы, оказанные услуги</title>
		<base target="_self">
  </HEAD>
	<body>
		<br>
		<table cellSpacing="0" cellPadding="0" width="100%" border="0">
			<tr>
				<td>Услуга:
				</td>
				<td width="100%"><cc1:resource id="Resource" CLID="25" Width="100%" runat="server"></cc1:resource></td>
			</tr>
			<tr>
				<td align="right"><span ondblclick="doSrvCmd('ShowResourceRus');">Рус</span>:
				</td>
				<td><cc1:string id="ResourceRus" Width="100%" runat="server"></cc1:string></td>
			</tr>
			<tr>
				<td align="right"><span ondblclick="doSrvCmd('ShowResourceLat');">Лат</span>:
				</td>
				<td><cc1:string id="ResourceLat" Width="100%" runat="server"></cc1:string></td>
			</tr>
			<TR>
				<td align="center" colSpan="2">
					<hr SIZE="1">
				</td>
			</TR>
			<tr id="trAgent1" style="DISPLAY:none">
				<td></td>
				<td>
					<table cellpadding="0" cellspacing="0" width="100%">
						<tr>
							<td>
								<cc1:flag id="Agent1" Width="100%" runat="server"></cc1:flag>
							</td>
							<td width="100%" nowrap>
								<%RenderAgent1(Response.Output);%>
							</td>
						</tr>
					</table>
				</td>
			</tr>
			<tr id="trAgent2" style="DISPLAY:none">
				<td></td>
				<td>
					<table cellpadding="0" cellspacing="0" width="100%">
						<tr>
							<td>
								<cc1:flag id="Agent2" Width="100%" runat="server"></cc1:flag>
							</td>
							<td width="100%" nowrap>
								<%RenderAgent2(Response.Output);%>
							</td>
						</tr>
					</table>
				</td>
			</tr>
			<TR>
				<td align="center" colSpan="2">
					<hr SIZE="1">
				</td>
			</TR>
			<tr style="HEIGHT:5px" id="tr_0">
				<td colspan="2">
					<div id="Nabors" style="WIDTH:100%">
					</div>
				</td>
			</tr>
			<tr id="tr_7">
				<td colspan="2">
					<table cellpadding="0" cellspacing="0">
						<tr>
							<%if (Editable){%>
							<td noWrap rowspan="2" styles='PADDING-LEFT:0px'>Выбор ед. изм.: </td>
							<td rowspan="2" styles='PADDING-LEFT:0px'>
								<cc1:unitadv id="UnitAdv" Width="150px" runat="server"></cc1:unitadv>
							</td>
							<%}%>
							<td nowrap>Ед. изм.: </td>
							<td colspan="3" nowrap><cc1:unit id="Un" Width="150px" runat="server"></cc1:unit></td>
						</tr>
						<tr>
							<td>Эквивалент: </td>
							<td nowrap><div id="divAdvUnit"><%RenderAdvUnit(Response.Output);%></div></td>
							<td nowrap><cc1:number id="MCoef" runat="server" width="100px"></cc1:number></td>
							<td nowrap><div id="divOsnUnit"><%RenderOsnUnit(Response.Output);%></div></td>
						</tr>
					</table>
				</td>
			</tr>
			<tr id="tr_1">
				<td>Количество:
				</td>
				<td>
					<cc1:number id="Kolichestvo" runat="server" Width="100px"></cc1:number>
				</td>
			</tr>
			<TR id="tr_2">
				<td align="center" colSpan="2">
					<hr SIZE="1">
				</td>
			</TR>
			<tr id="tr_3">
				<td noWrap>Цена без НДС:
				</td>
				<td>
					<table cellSpacing="0" cellPadding="0" width="100%">
						<tr>
							<td width="100"><cc1:number id="CostOutNDS" Width="100px" runat="server"></cc1:number></td>
							<td width="10">&nbsp;</td>
							<td noWrap width="100">Ставка НДС:</td>
							<td><cc1:select id="StavkaNds" Width="100px" runat="server"></cc1:select></td>
						</tr>
					</table>
				</td>
			</tr>
			<tr id="tr_4">
				<td noWrap>Сумма без НДС:
				</td>
				<td>
					<table cellSpacing="0" cellPadding="0" width="100%">
						<tr>
							<td width="100"><cc1:number id="SummaOutNDS" Width="100px" runat="server"></cc1:number></td>
							<td width="10">&nbsp;</td>
							<td noWrap width="100">НДС:</td>
							<td><cc1:number id="SummaNDS" Width="100px" runat="server"></cc1:number></td>
						</tr>
					</table>
				</td>
			</tr>
			<tr id="tr_5">
				<td noWrap>Всего:
				</td>
				<td>
					<table cellSpacing="0" cellPadding="0" width="100%">
						<tr>
							<td width="100"><cc1:number id="Vsego" Width="100px" runat="server"></cc1:number></td>
							<td width="10">&nbsp;</td>
							<td noWrap width="100">Валюта:</td>
							<td>
								<div id="Currency"><%RenderCurrency(Response.Output);%></div>
							</td>
						</tr>
					</table>
				</td>
			</tr>
			<TR id="tr_6">
				<td align="center" colSpan="2">
					<hr SIZE="1">
				</td>
			</TR>
			<tr>
				<td colSpan="2">
					<%if (Editable) {%>
					<input id="btAccept" style="BACKGROUND: url(/Styles/save.gif) buttonface no-repeat left center; HEIGHT: 25px" onclick="if(document.activeElement==this) doSrvCmd('Accept');" type="button" value=" Сохранить">
					<input type="button" style="BACKGROUND: url(/Styles/delete.gif) buttonface no-repeat left center; HEIGHT: 25px" id="btDelete" value=" Удалить" onclick="if(document.activeElement==this) {if (confirm('Вы уверены, что хотите удалить эту позицию?'))doSrvCmd('Delete');}">
					<%}%>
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
