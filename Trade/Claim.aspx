<%@ Register TagPrefix="cc1" Namespace="Kesco.Lib.Web.DataObjectModel.Web.V3" Assembly="DataObjectModel" %>
<%@ Page language="c#" Codebehind="Claim.aspx.cs" AutoEventWireup="True" Inherits="Trade.Claim" %>
<HTML>
	<HEAD>
		<title><%RenderTitle(Response.Output);%></title>
	</HEAD>
	<body>
		<%RenderSigns(Response.Output);%>
		<%RenderHeader(Response.Output);%>
		<div align="right" id="divKuratorSign"><%RenderKuratorSign(Response.Output);%></div>
		<br>
		<table cellSpacing=0 cellPadding=0 width="100%" border=0>
			<%RenderDocNumDateNameRows(Response.Output, 1);%>

			<tr>
				<td vAlign="top" title="<%=clm.DateProvodkiField._Description%>"><%=clm.DateProvodkiField.Name%>:</td>
				<td>
					<%if (!DocEditable && clm._DateProvodki.Length==0){%>
						<span style="COLOR:red"><b><%=LBL_НеуказанаДатаПроводки%></b></font>
					<%} else {%>
						<cc1:date id="DateProvodki" runat="server"></cc1:date>
					<%}%>
				</td>
			</tr>

			<tr><td colspan="2"><hr size="1" width="100%"></td></tr>
			<tr id="tr_Cur0">
				<td vAlign="top" title="<%=clm.CurrencyField._Description%>"><%=clm.CurrencyField.Name%>:</td>
				<td><cc1:list id="Currency" Width="100px" runat="server"></cc1:list></td>
			</tr>

			<tr id="tr_Cur1"><td colspan="2"><hr size="1" width="100%"></td></tr>

			<tr>
				<td title="<%=clm.ZayavitelField._Description%>"><%=clm.ZayavitelField.Name%>:</td>
				<td><cc1:Person id="Zayavitel" runat="server" CLID="4" Width="100%"></cc1:Person></td>
			</tr>
			<tr>
				<td title="<%=clm.ZayavitelRSField._Description%>"><%=clm.ZayavitelRSField.Name%>:</td>
				<td><cc1:Sklad id="ZayavitelRS" runat="server" CLID="31" Width="100%"></cc1:Sklad></td>
			</tr>
			<tr>
				<td title="<%=clm.ZayavitelEmlField._Description%>"><%=clm.ZayavitelEmlField.Name%>:</td>
				<td><cc1:Person id="ZayavitelEml" runat="server" CLID="4" Width="100%"></cc1:Person></td>
			</tr>
			<tr><td colspan="2"><hr size="1" width="100%"></td></tr>

			<tr>
				<td title="<%=clm.NarushitelField._Description%>"><%=clm.NarushitelField.Name%>:</td>
				<td><cc1:Person id="Narushitel" runat="server" CLID="4" Width="100%"></cc1:Person></td>
			</tr>
			<tr>
				<td title="<%=clm.NarushitelEmlField._Description%>" nowrap><%=clm.NarushitelEmlField.Name%>:</td>
				<td><cc1:Person id="NarushitelEml" runat="server" CLID="4" Width="100%"></cc1:Person></td>
			</tr>
			<tr id="tr2_5"><td colspan="2"><hr size="1" width="100%"></td></tr>

			<tr>
				<td valign=top title="<%=clm.SchetPredField._Description%>" nowrap><%=clm.SchetPredField.Name%>:</td>
				<td valign="top" class="PL">
					<span id="SchetPredData"><%RenderSchetPredData(Response.Output);%></span>
					<cc1:Doc id="SchetPred" runat="server" Width="100%"></cc1:Doc>
				</td>
			</tr>
			<tr>
				<td valign=top title="<%=clm.PlatezhkiField._Description%>" nowrap><%=clm.PlatezhkiField.Name%>:</td>
				<td valign="top">
					<span id="PlatezhkiData"><%RenderPlatezhkiData(Response.Output);%></span>
					<cc1:Doc id="Platezhki" runat="server" Width="100%"></cc1:Doc>
				</td>
			</tr>
			<tr><td colspan="2"><hr size="1" width="100%"></td></tr>

			<tr>
				<td valign="top" title="<%=clm.DogovorField._Description%>"><%=clm.DogovorField.Name%>:</td>
				<td>
					<cc1:Doc id="Dogovor" runat="server" Width="100%"></cc1:Doc>
					&nbsp;<div id="divKurator"><%RenderDogovorKurator(Response.Output);%></div>
				</td>
			</tr>
			<tr>
				<td valign="top" title="<%=clm.PrilozhenieField._Description%>"><%=clm.PrilozhenieField.Name%>:</td>
				<td><cc1:Doc id="Prilozhenie" runat="server" Width="100%"></cc1:Doc></td>
			</tr>
			<tr><td colspan="2"><hr size="1" width="100%"></td></tr>

			<tr>
				<td colSpan="2">
					<table cellSpacing="0" cellPadding="0" width="100%">
						<tr>
							<td><%=clm.PositionField.Name%> :<span id="spKurs"><%RenderKurs(Response.Output);%></span></td>
						</tr>
						<tr>
							<td><div id="Positions"><%RenderPositions(Response.Output);%></div></td>
						</tr>
					</table>
				</td>
			</tr>
			<tr>
				<td colSpan="2">
					<%RenderFormula(Response.Output);%>
				</td>
			</tr>
		</table>
        <%StartRenderVariablePart(Response.Output, 100, 0, 60);%>
		<%RenderMenu(Response.Output);%>
		<%RenderClientCode(Response.Output);%>
	</body>
</HTML>
