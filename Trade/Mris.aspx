<%@ Page language="c#" Codebehind="Mris.aspx.cs" AutoEventWireup="True" Inherits="Trade.Mris" %>
<%@ Register TagPrefix="cc1" Namespace="Kesco.Lib.Web.DataObjectModel.Web.V3" Assembly="DataObjectModel" %>

<HTML>
	<HEAD>
		<title>Реализация/покупка продукта</title>
		<base target="_self">
	</HEAD>
	<body>
		<br>
		<table cellSpacing="0" cellPadding="0" width="100%" border="0">
			<tr>
				<td noWrap width="125px">Склад поставщика:</td>
				<td width="100%"><cc1:sklad id="SkladFrom" CLID="31" Width="100%" runat="server"></cc1:sklad></td>
			</tr>
			<tr>
				<td noWrap>Склад плательщика:</td>
				<td width="100%"><cc1:sklad id="SkladTo" CLID="31" Width="100%" runat="server"></cc1:sklad></td>
			</tr>
			<tr><td colSpan="2"><hr width="100%" SIZE="1"></td></tr>
			<tr>
				<td>Продукт:</td>
				<td width="100%"><cc1:resource id="Resource" CLID="25" Width="100%" runat="server"></cc1:resource></td>
			</tr>
			<tr>
				<td align="right"><!--span ondblclick="doSrvCmd('ShowResourceRus');">Рус</span-->Рус:</td>
				<td><cc1:string id="ResourceRus" Width="100%" runat="server"></cc1:string></td>
			</tr>
			<tr>
				<td align="right"><!--span ondblclick="doSrvCmd('ShowResourceLat');">Лат</span-->Лат:</td>
				<td><cc1:string id="ResourceLat" Width="100%" runat="server"></cc1:string></td>
			</tr>
			<tr id="resParent" style="display:none;">
				<td>Родительский продукт:</td>
				<td width="100%"><cc1:resource id="ResourceParent" CLID="25" Width="100%" runat="server"></cc1:resource></td>
			</tr>
			<tr><td colSpan="2"><hr width="100%" SIZE="1"></td></tr>
			<tr>
				<td colspan="2" styles='PADDING-LEFT:0px'>
					<table cellpadding=0 cellspacing=0 style="BORDER:COLLAPSE:collapse;">
						<tr>
							<%if (Editable){%>
							<td noWrap rowspan="2" width="125px" styles='PADDING-LEFT:0px'>Выбор ед. изм.: </td>
							<td rowspan="2" styles='PADDING-LEFT:0px'><cc1:unitadv id="UnitAdv" Width="150px" runat="server"></cc1:unitadv></td>
							<%}%>
							<td nowrap>Ед. изм.: </td>
							<td colspan="3" nowrap style="PADDING-LEFT:10px"><cc1:unit id="Un" Width="150px" runat="server"></cc1:unit></td>
						</tr>
						<tr>
							<td>Эквивалент: </td>
							<td nowrap style="PADDING-LEFT:10px"><div id="divAdvUnit"><%RenderAdvUnit(Response.Output);%></div></td>
							<td nowrap><cc1:number id="MCoef" runat="server" width="100px"></cc1:number></td>
							<td nowrap><div id="divOsnUnit"><%RenderOsnUnit(Response.Output);%></div></td>
						</tr>
						<tr>
							<td>Упаковка:</td>
							<td colspan=<%if(!Editable){%>'3' style='PADDING-LEFT:10px'<%}else{%>'5'<%}%>><cc1:list id="Upakovka" Width="100px" runat="server"></cc1:list></td>
						</tr>
					</table>
				</td>
			</tr>
		</table>

		<div style="WIDTH:100%; BACKGROUND-COLOR:white">
			<table cellpadding="0" cellspacing="0">
				<tr>
					<td rowspan="2"><cc1:list id="OstatokType" Width="225px" runat="server" tabindex="-1"></cc1:list></td>
					<td rowspan="2" width="145" nowrap>включать подчиненные<br>ресурсы</td>
					<td rowspan="2" width="16"><cc1:flag id="ResourceChild" runat="server"></cc1:flag></td>
					<td nowrap>на начало дня<br><cc1:date id="DateDocB" runat="server"></cc1:date>:</td>
					<td nowrap><cc1:number id="BDOst" runat="server"></cc1:number></td>
					<td nowrap><cc1:string id="BDUnit" runat="server"></cc1:string></td>
				</tr>
				<tr>
					<td nowrap>на конец дня<br><cc1:date id="DateDocE" runat="server"></cc1:date>:</td>
					<td nowrap><cc1:number id="EDOst" runat="server"></cc1:number></td>
					<td nowrap><cc1:string id="EDUnit" runat="server"></cc1:string></td>
				</tr>
			</table>
		</div>

		<table cellSpacing="0" cellPadding="0" width="100%" border="0">
			<tr><td colSpan="2"><hr width="100%" SIZE="1"></td></tr>
			<tr>
				<td valign="top">Количество:</td>
				<td>
					<cc1:number id="Kolichestvo" Width="100px" runat="server"></cc1:number>
					<div id="divErKol" style="FONT-SIZE:7pt;COLOR:red"></div>
					<div id="divGross"></div>
				</td>
			</tr>
			<tr><td colSpan="2"><hr width="100%" SIZE="1"></td></tr>
			<tr>
				<td noWrap>Цена без НДС:</td>
				<td>
					<table cellSpacing="0" cellPadding="0" width="100%">
						<tr>
							<td width="100"><cc1:number id="CostOutNDS" Width="100px" runat="server"></cc1:number></td>
							<td width="10">&nbsp;</td>
							<td noWrap width="100">Ставка НДС:</td>
							<td><cc1:select id="StavkaNDS" Width="100px" runat="server"></cc1:select></td>
						</tr>
					</table>
				</td>
			</tr>
			<tr>
				<td noWrap>Сумма без НДС:</td>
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
			<tr>
				<td noWrap>Акциз:</td>
				<td width="100%"><cc1:number id="Aktsiz" Width="100px" runat="server"></cc1:number></td>
			</tr>
			<tr>
				<td noWrap>Всего:</td>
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
			<tr><td colSpan="2"><hr width="100%" SIZE="1"></td></tr>
			<tr>
				<td noWrap>Страна происхождения:</td>
				<td width="100%"><cc1:area id="Country" Width="100%" runat="server"></cc1:area></td>
			</tr>
			<tr>
				<td noWrap>ТД:</td>
				<td width="100%"><cc1:GTD id="GTDN" DialogWidth="650" DialogHeight="230" Width="100%" runat="server"></cc1:GTD></td>
			</tr>
			<tr><td colSpan="2"><hr width="100%" SIZE="1"></td></tr>
			<tr>
				<td colSpan="2">
					<%if (Editable){%>
					<input id="btAccept" style="BACKGROUND: url(/Styles/save.gif) buttonface no-repeat left center; HEIGHT: 25px" onclick="if(document.activeElement==this) doSrvCmd('Accept');" type="button" value="  Cохранить">
					<input id="btDelete" style="BACKGROUND: url(/Styles/delete.gif) buttonface no-repeat left center; HEIGHT: 25px" onclick="if(document.activeElement==this){if (confirm('Вы уверены, что хотите удалить эту позицию?'))doSrvCmd('Delete');}" type="button" value="  Удалить">
					<%}%>
					<input id="btCancel" style="BACKGROUND: url(/Styles/cancel.gif) buttonface no-repeat left center; HEIGHT: 25px" onclick="if(document.activeElement==this) doSrvCmd('Close');" type="button" value="   Закрыть">
					<input id="btHelp" style="BACKGROUND: url(/Styles/Information.gif) buttonface no-repeat left center; HEIGHT: 25px" onclick="if(document.activeElement==this) doSrvCmd('Help');" type="button" value="   Справка">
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
