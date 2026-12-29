<%@ Register TagPrefix="v3" Namespace="Kesco.Lib.Web.DataObjectModel.Web.V3" Assembly="DataObjectModel" %>
<%@ Register TagPrefix="cc1" Namespace="Kesco.Lib.Web.DataObjectModel.Web.V3" Assembly="DataObjectModel" %>
<%@ Page language="c#" Codebehind="PassDeal.aspx.cs" AutoEventWireup="True" Inherits="Trade.PassDeal" %>
<!DOCTYPE HTML PUBLIC "-//W3C//DTD HTML 4.0 Transitional//EN" >
<HTML>
<HEAD>
	<title><%RenderTitle(Response.Output);%></title>
	<meta name="vs_snapToGrid" content="True">
	<meta name="vs_showGrid" content="True">
	<style type="text/css">
		.PadInsTable { PADDING-LEFT: 0px }
	</style>
</HEAD>
<body>
	<%RenderSigns(Response.Output);%>
	<%RenderHeader(Response.Output);%>
	<br>
	<table border=0 cellSpacing=0 cellPadding="<%=IsPrintVersion?2:0%>" width="100%">
		<%RenderDocNumDateNameRows(Response.Output, 1);%>

		<tr>
			<td title="<%=pd.RezidentField._Description%>"><%=pd.RezidentField.Name%> :</td>
			<td><cc1:person id="Rezident" Width="100%" runat="server" CLID="4"></cc1:person></td>
		</tr>
		<tr>
			<td title="<%=pd.KontragentField._Description%>" noWrap><%=pd.KontragentField.Name%> :</td>
			<td><cc1:person id="Kontragent" Width="100%" runat="server" CLID="4"></cc1:person></td>
		</tr>
		<tr><td colSpan="2"><hr SIZE="1" width="100%"></td></tr>
		<tr>
			<td vAlign="top"><%=pd.ContractField.Name%> :</td>
			<td>
				<cc1:doc id="Contract" Width="100%" runat="server"></cc1:doc>
				<div id="divKurator"><%RenderDogovorKurator(Response.Output);%></div>
			</td>
		</tr>
		<tr>
			<td vAlign="top" noWrap><%=pd.CurrencyField.Name%> :</td>
			<td><cc1:list id="Currency" Width="120px" runat="server"></cc1:list></td>
		</tr>
		<tr>
			<td vAlign="top"><%=pd.SummaField.Name%> :</td>
			<td class="PadInsTable">
				<table cellPadding="0" cellspacing="0" border="0">
					<tr>
						<td>
							<cc1:number id="Summa" Width="100px" runat="server"></cc1:number>
						</td>
						<td><input id="ValOgovor" type="checkbox" runat="server" onclick="doSrvCmd('SetDisplayKurs',this.checked?'1':'0');"> </td>
						<td>Валютная оговорка
						</td>
					</tr>
				</table>
			</td>
		</tr>
		<tr id="trKonvKurs">
			<td vAlign="top"><%=pd.KonvCursField.Name%> :</td>
			<td vAlign="top" class="PadInsTable">
				<table cellPadding="0" cellspacing="0" width="100%" border="0">
					<tr>
						<td rowspan="2" nowrap><cc1:list id="KonvCurs" Width="320px" runat="server"></cc1:list></td>
						<td><div id="divPlus"><%RenderPlus(Response.Output);%></div></td>
						<td><cc1:number id="SumPercent" Width="40px" runat="server"></cc1:number></td>
						<td><div id="divPercent"><%RenderPercent(Response.Output);%></div></td>
						<td><div id="divKursFromDate"><v3:ShortDate id="KursFromDate" runat="server"></v3:ShortDate></div></td>
						<td rowspan="2" width="100%" align="right" nowrap><div id="divKurs"><v3:Label id="SummaRUR" runat="server" Width="60"></v3:Label></div></td>
					</tr>
					<tr>
						<td colspan="4" align="left">
							<div id="Kurs2DataArea">
								<%RenderKurs2Data(Response.Output);%>
							</div>
						</td>
					</tr>
				</table>
			</td>
		</tr>
		<tr>
			<td vAlign="top"><%=pd.DateOffField.Name%> :</td>
			<td><cc1:date id="DateOff" Width="100px" runat="server"></cc1:date></td>
		</tr>
		<tr><td colSpan="2"><hr SIZE="1" width="100%"></td></tr>

		<tr>
			<td title="<%=pd.BankField._Description%>"><%=pd.BankField.Name%> :</td>
			<td><cc1:person id="Bank" Width="100%" runat="server" CLID="4"></cc1:person></td>
		</tr>
		<tr><td colSpan="2"><hr SIZE="1" width="100%"></td></tr>
	</table>
    <%StartRenderVariablePart(Response.Output, 100, 0, 60);%>
	<%RenderMenu(Response.Output);%>
	<%RenderMessages(Response.Output);%>
	<%RenderClientCode(Response.Output);%>
</body>
</HTML>
