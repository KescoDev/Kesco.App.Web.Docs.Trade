<%@ Register TagPrefix="V4" Namespace="Kesco.Lib.Web.DataObjectModel.Web.V4" Assembly="DataObjectModel" %>
<%@ Register TagPrefix="cc1" Namespace="Kesco.Lib.Web.DataObjectModel.Web.V3" Assembly="DataObjectModel" %>
<%@ Page language="c#" Codebehind="Nakladnaya.aspx.cs" AutoEventWireup="True" Inherits="Trade.Nakladnaya" %>

<html>
	<head runat="server">
		<title> <%RenderTitle(Response.Output);%>
		</title>
		<link href="/STYLES/styles.css" type=text/css rel=stylesheet>
		<style type=text/css>
			.divDisplayNone { DISPLAY: none }
			.divDisplayBlock { BACKGROUND-COLOR: white; DISPLAY: block }
			td#CorrectingSequel, td#CorrectingSequel a { color:red; }
		</style>
	</head>
	<body>
		<%RenderSigns(Response.Output);%>
		<%RenderHeader(Response.Output);%>
		<div align="right" id="divKuratorSign"><%RenderKuratorSign(Response.Output);%></div>
		<br>

		<table cellSpacing=0 cellPadding=0 width="100%" border=0>
			<%RenderDocNumDateNameRows(Response.Output, 1);%>
		</table>
		<table cellSpacing=0 cellPadding=0 width="100%" border=0>
			<tr>
				<td title="<%=ttn.CorrectingFlagField._Description%>" nowrap>
					<%=ttn.CorrectingFlagField.Name%>:
					<%if(this.DocEditable&&!IsPrintVersion){%><cc1:flag runat="server" id="flagCorrecting"></cc1:flag><%}%>
				</td>
				<td id="tdCorrectingDoc" width="100%" style="display:none;"><cc1:Doc id="CorrectingDoc" runat="server" Width="100%"></cc1:Doc></td>
			</tr>
			<tr>
				<td id="CorrectingSequel" colspan="2"><%RenderCorrectingSequel(Response.Output);%></td>
			</tr>
		</table>
		<br>
		<table id=tblMenu cellSpacing=0 cellPadding=0 style="BORDER-COLLAPSE:collapse" runat="server" onselectstart="event.returnValue=false;" border="0">
			<tbody>
				<tr>
					<td noWrap title="показать данные накладной" >
						<A id="b1" onclick="doSrvCmdAsync('MenuClick',1);"><nobr>&nbsp;<IMG src="/styles/DocMain.gif" align=absMiddle>&nbsp;Данные накладной</nobr></A>
					</td>
					<td nowrap title="показать реквизиты лиц накладной" >
						<A id="b2" onclick="doSrvCmdAsync('MenuClick',2);"><nobr>&nbsp;<IMG src="/styles/file.gif" align="absMiddle">&nbsp;Реквизиты лиц</nobr></A>
					</td>
					<td nowrap title="показать табличную часть с продуктами" >
						<A id="b3" onclick="doSrvCmdAsync('MenuClick',3);"><nobr>&nbsp;<IMG src="/styles/Resource.gif" align="absMiddle">&nbsp;Продукты</nobr></A>
					</td>
					<td nowrap title="показать табличную часть с услугами">
						<A id="b4" onclick="doSrvCmdAsync('MenuClick',4);"><nobr>&nbsp;<IMG src="/styles/service.gif" align="absMiddle">&nbsp;Услуги</nobr></A>
					</td>
					<td nowrap title="показать транспортный раздел накладной">
						<A id="b5" onclick="doSrvCmdAsync('MenuClick',5);"><nobr>&nbsp;<IMG src="/styles/tank.gif" align="absMiddle">&nbsp;Транспорт</nobr></A>
					</td>
				</tr>
			</tbody></table>
		<table cellSpacing="0" cellPadding="0" width="100%" border=0 id="vkl1" style="BORDER-BOTTOM:gray 1px solid; BACKGROUND-COLOR:white">
			<tr>
				<td nowrap title="<%=ttn.DateProvodkiField._Description%>" valign=top >
					<span style="WIDTH:130px"><%=ttn.DateProvodkiField.Name%>:</span>
				</td>
				<td colspan="2">
					<cc1:Date id="DateProvodki" runat="server" Width="100%"></cc1:Date>
				</td>
			</tr>
			<tr id="tr_Cur0">
				<td vAlign="top" title="<%=ttn.CurrencyField._Description%>"><%=ttn.CurrencyField.Name%>:</td>
				<td width="100%" colspan="2"><cc1:list id="Currency" Width="100px" runat="server"></cc1:list></td>
			</tr>
			<tr id="tr_Cur1"><td colspan="3"><hr size="1" width="100%"></td></tr>

			<tr>
				<td title="<%=ttn.PostavschikField._Description%>" valign=top><%=ttn.PostavschikField.Name%>:</td>
				<td colspan="2">
					<cc1:Person id="Postavschik" runat="server" CLID="4" Width="100%"></cc1:Person>
					<div id="PostavschikSklad"><%RenderPostavschikSklad(Response.Output);%></div>
				</td>
			</tr>
			<tr>
				<td title="<%=ttn.PlatelschikField._Description%>" valign=top><%=ttn.PlatelschikField.Name%>:</td>
				<td colspan="2">
					<cc1:Person id="Platelschik" runat="server" CLID="4" Width="100%"></cc1:Person>
					<div id="PlatelschikSklad"><%RenderPlatelschikSklad(Response.Output);%></div>
				</td>
			</tr>
			<tr>
				<td valign="top" title="<%=ttn.DogovorField._Description%>"><%=ttn.DogovorField.Name%>:</td>
				<td colspan="2">
					<cc1:Doc id="Dogovor" runat="server" Width="100%"></cc1:Doc>
					<div id="divKurator"><%RenderDogovorKurator(Response.Output);%></div>
				</td>
			</tr>
			<tr style="DISPLAY:none">
				<td valign="top"></td>
				<td colspan="2"><cc1:String id="DogovorText" runat="server" Width="100%"></cc1:String></td>
			</tr>
			<tr>
				<td valign="top" title="<%=ttn.PrilozhenieField._Description%>"><%=ttn.PrilozhenieField.Name%>:</td>
				<td colspan="2"><cc1:Doc id="Prilozhenie" runat="server" Width="100%"></cc1:Doc></td>
			</tr>
			<tr><td colspan="3"><hr size="1" width="100%"></td></tr>

			<tr>
				<td valign="top" title="<%=ttn.ZvkBField._Description%>"><%=ttn.ZvkBField.Name%>:</td>
				<td colspan="2"><cc1:Doc id="ZvkB" runat="server" Width="100%"></cc1:Doc></td>
			</tr>
			<tr>
				<td title="<%=ttn.AkkredField._Description%>" valign=top><%=ttn.AkkredField.Name%>:</td>
				<td><cc1:Doc id="Akkred" runat="server" Width="100%"></cc1:Doc></td>
			</tr>
			<tr>
				<td title="<%=ttn.BillOfLadingField._Description%>" valign=top><%=ttn.BillOfLadingField.Name%>:</td>
				<td colspan="2">
					<table width="100%" cellpadding=0 cellspacing=0>
						<tr>
							<td valign=top width="100%">
								<span id="BillOfLadingData"><%RenderBillOfLadingData(Response.Output);%></span>
								<cc1:Doc id="BillOfLading" runat="server" Width="100%"></cc1:Doc>
							</td>
						</tr>
					</table>
				</td>
			</tr>
			<tr><td colspan="3"><hr size="1" width="100%"></td></tr>

			<tr>
				<td valign=top title="<%=ttn.SchetPredField._Description%>" nowrap><%=ttn.SchetPredField.Name%>:</td>
				<td colspan="2" valign="top" class="PL">
					<span id="SchetPredData"><%RenderSchetPredData(Response.Output);%></span>
					<cc1:Doc id="SchetPred" runat="server" Width="100%"></cc1:Doc>
				</td>
			</tr>
			<tr>
				<td valign=top title="<%=ttn.PlatezhkiField._Description%>" nowrap><%=ttn.PlatezhkiField.Name%>:</td>
				<td colspan="2" valign="top">
					<span id="PlatezhkiData"><%RenderPlatezhkiData(Response.Output);%></span>
					<cc1:Doc id="Platezhki" runat="server" Width="100%"></cc1:Doc>

					<!--table width="100%" cellpadding=0 cellspacing=0>
						<tr>
							< %if (DocEditable&&!IsPrintVersion){% >
							<td valign=bottom><a href="#" onclick="doSrvCmd('ChoosePP')"><img src="\styles\InDoc.gif" title='выбрать платежные документы' border=0></a></td>
							< %}% >
							<td valign=top width="100%">
								<span id="PlatezhkiData">< %RenderPlatezhkiData(Response.Output);% ></span>
								<Platezhki>
							</td>
						</tr>
					</table-->
				</td>
			</tr>
			<tr><td colspan="3"><hr size="1" width="100%"></td></tr>

			<tr>
				<td valign="top" title="<%=ttn.GOPersonField._Description%>"><%=ttn.GOPersonField.Name%>:</td>
				<td colspan="2"><cc1:Person id="GOPerson" runat="server" CLID="4" Width="100%"></cc1:Person></td>
			</tr>
			<tr>
				<td valign="top" title="<%=ttn.GPPersonField._Description%>"><%=ttn.GPPersonField.Name%>:</td>
				<td colspan="2"><cc1:Person id="GPPerson" runat="server" CLID="4" Width="100%"></cc1:Person></td>
			</tr>
			<tr><td colspan="3"><hr size="1" width="100%"></td></tr>
			<tr>
				<td valign="top" title="<%=ttn.PrimechanieField._Description%>">
					<%=ttn.PrimechanieField.Name%>:<br>
					<span style="FONT-SIZE: 7pt">(для печатных форм)</span>
				</td>
				<td width="100%" colspan="2"><cc1:String id="Primechanie" runat="server" Width="100%" Height="45px" MultiLine="true"></cc1:String></td>
			</tr>
			<tr>
				<td colspan=3>
					<V4:PrintSigners id="PrnSigners" runat="server"></V4:PrintSigners>
				</td>
			</tr>
		</table>
		<div id="divData" class="divDisplayNone"></div>
		<!--Постраничный переход -->
		<div ID="divPager" style="DISPLAY:none">
			<table id="tblPager" width="100%">
				<tr>
					<td nowrap>
						<V4:PagingBar id="Pager" runat="server"></V4:PagingBar>
					</td>
				</tr>
			</table>
		</div>
		<div id="divItogo" style="WIDTH:100%"><%RenderItogo(Response.Output);%></div>
        <br/>
        <%StartRenderVariablePart(Response.Output, 100, 0, 60);%>

		<div id="divFormula"><%RenderFormula(Response.Output);%></div>
		<div id="divAccess" style="WIDTH:100%" align=right><%RenderButtonValidateAccess(Response.Output);%></div>
		<%RenderMenu(Response.Output);%>
		<%RenderClientCode(Response.Output);%>

		<script language="javascript">
			function makeNabor(dvID)
			{
				var rez=Kesco.windowShowModalDialog("DistribDoc.aspx?dvID="+dvID,null,'resizable:0;status:0;help:0');
			}
			function ShowUslugi(mrisID)
			{
				var rez=Kesco.windowShowModalDialog("LinkedDocUslPage.aspx?mrisID="+mrisID,null,'resizable:1');
			}
		</script>
	</body>
</html>
