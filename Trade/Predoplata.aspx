<%@ Register TagPrefix="cc1" Namespace="Kesco.Lib.Web.DataObjectModel.Web.V3" Assembly="DataObjectModel" %>
<%@ Page language="c#" Codebehind="Predoplata.aspx.cs" AutoEventWireup="True" Inherits="Trade.Predoplata" %>

<HTML>
  <HEAD>
		<title><%RenderTitle(Response.Output);%></title>
</HEAD>
	<body>

		<%RenderSigns(Response.Output);%>
		<%RenderHeader(Response.Output);%>
		<div id="divChange" align="right"><%RenderChange(Response.Output);%></div><br>
		<table cellSpacing=0 cellPadding="<%=IsPrintVersion?2:0%>" width="100%" border=0>
			<%RenderDocNumDateNameRows(Response.Output, 2);%>
			<tr><td colSpan="3"><hr width="100%" SIZE="1"></td></tr>

			<tr id="tr_Cur0">
				<td vAlign="top"><%=sch.CurrencyField.Name%> :</td>
				<td width="100%" colSpan="2"><cc1:list id="Currency" Width="180px" runat="server"></cc1:list></td>
			</tr>
			<tr id="tr_Cur1"><td colSpan="3"><hr width="100%" SIZE="1"></td></tr>

			<tr>
				<td rowspan="<%=(!IsPrintVersion&&!sch.Signed)?15:14%>" vAlign="top" noWrap>
					<%=sch.ProdavetsField.Name%> :<A id="p1DownUp" onkeydown="if(event.keyCode==13){event.returnValue=false;doSrvCmd('DownUp','1');}" title="показать/скрыть информацию по продавцу" onclick="doSrvCmd('DownUp','1')" href="#"></A>
				</td>
				<td width="100%" colSpan="2"><cc1:person id="Prodavets" Width="100%" runat="server" CLID="4"></cc1:person></td>
			</tr>
			<tr id="trProdavetsName">
				<td vAlign="top" noWrap><%=sch.ProdavetsNameField.Name%> :</td>
				<td><cc1:string id="ProdavetsName" Width="100%" runat="server"></cc1:string></td>
			</tr>
			<tr id="trProdavetsINNKPP">
				<td vAlign="top"><%=sch.ProdavetsINNField.Name%> :</td>
				<td>
					<table cellSpacing="0" cellPadding="0" border="0">
						<tr>
							<td><cc1:string id="ProdavetsINN" Width="100px" runat="server"></cc1:string></td>
							<td style="padding-left:10px;" vAlign="top" noWrap width="120px"><%=sch.ProdavetsKPPField.Name%> :</td>
							<td><cc1:string id="ProdavetsKPP" Width="100px" runat="server"></cc1:string></td>
						</tr>
					</table>
				</td>
			</tr>
			<tr id="trProdavetsAddress">
				<td vAlign="top">
					<%=sch.ProdavetsAddressField.Name%> :<%if(!IsPrintVersion&&DocEditable){%><A onclick="doSrvCmd('GetContact','1')" href="#"><IMG alt="выбрать адрес отличный от юридического" src="/styles/contact.gif" border="0"></A><%}%>
				</td>
				<td><cc1:string id="ProdavetsAddress" Width="100%" runat="server"></cc1:string></td>
			</tr>
			<tr id="trProdavetsKontact">
				<td vAlign="top"><%=sch.ProdavetsKontactField.Name%> :</td>
				<td><cc1:string id="ProdavetsKontact" Width="100%" runat="server"></cc1:string></td>
			</tr>
			<%if(!IsPrintVersion&&!sch.Signed){%>
			<tr id="trProdavetsRSSklad">
				<td vAlign="top" noWrap><%=sch.ProdavetsRSSkladField.Name%> :</td>
				<td width="100%"><cc1:sklad id="ProdavetsRSSklad" Width="100%" runat="server" CLID="31"></cc1:sklad></td>
			</tr>
			<%}%>
			<tr id="trProdavetsRS">
				<td vAlign="top"><%=sch.ProdavetsRSField.Name%> :</td>
				<td><cc1:string id="ProdavetsRS" Width="100%" runat="server"></cc1:string></td>
			</tr>
			<tr id="trProdavetsFilial">
				<td vAlign="top"><%=sch.ProdavetsFilialField.Name%> :</td>
				<td><cc1:string id="ProdavetsFilial" Width="100%" runat="server"></cc1:string></td>
			</tr>
			<tr id="trProdavetsBank">
				<td vAlign="top"><%=sch.ProdavetsBankField.Name%> :</td>
				<td><cc1:string id="ProdavetsBank" Width="100%" runat="server"></cc1:string></td>
			</tr>
			<tr id="trProdavetsBIKKS">
				<td vAlign="top"><%=sch.ProdavetsBIKField.Name%> :</td>
				<td>
					<table cellSpacing="0" cellPadding="0" border="0">
						<tr>
							<td vAlign="top"><cc1:string id="ProdavetsBIK" Width="100px" runat="server"></cc1:string></td>
							<td vAlign="top" style="padding-left:10px;" noWrap Width="150px"><%=sch.ProdavetsKSField.Name%> :</td>
							<td><cc1:string id="ProdavetsKS" Width="150px" runat="server"></cc1:string></td>
						</tr>
					</table>
				</td>
			</tr>
			<tr id="trSingSep1"><td colSpan="2"><hr width="100%" SIZE="1"></td></tr>
			<tr id="trSign1">
				<td vAlign="top"><%=sch.RukovoditelTextField.Name%> :</td>
				<td>
					<table cellSpacing="0" cellPadding="0" width="100%">
						<tr>
							<%if(!IsPrintVersion&&DocEditable){%>
							<td vAlign="top"><cc1:person id="Rukovoditel" Width="150px" runat="server" CLID="4"></cc1:person></td>
							<%}%>
							<td vAlign="top" width="100%"><cc1:string id="RukovoditelText" Width="150px" runat="server"></cc1:string></td>
						</tr>
					</table>
				</td>
			</tr>
			<tr id="trSign2">
				<td vAlign="top"><%=sch.BuhgalterTextField.Name%> :</td>
				<td>
					<table cellSpacing="0" cellPadding="0" width="100%">
						<tr vAlign="top">
							<%if(!IsPrintVersion&&DocEditable){%>
							<td><cc1:person id="Buhgalter" Width="150px" runat="server" CLID="4"></cc1:person></td>
							<%}%>
							<td vAlign="top" width="100%"><cc1:string id="BuhgalterText" Width="150px" runat="server"></cc1:string></td>
						</tr>
					</table>
				</td>
			</tr>
			<tr id="trSign3">
				<td vAlign="top" nowrap><%=sch.BuhgalterTextAccountField.Name%> :</td>
				<td>
					<table cellSpacing="0" cellPadding="0" width="100%">
						<tr vAlign="top">
							<%if(!IsPrintVersion&&DocEditable){%>
							<td><cc1:person id="BuhgalterAccount" Width="150px" runat="server" CLID="4"></cc1:person></td>
							<%}%>
							<td vAlign="top" width="100%"><cc1:string id="BuhgalterTextAccount" Width="150px" runat="server"></cc1:string></td>
						</tr>
					</table>
				</td>
			</tr>
			<tr id="trSingSep2"><td colSpan="2"><hr width="100%" SIZE="1"></td></tr>

			<tr>
				<td rowspan="<%=(!IsPrintVersion&&!sch.Signed)?10:9%>" vAlign="top" noWrap>
					<%=sch.PokupatelField.Name%> :<A id="p2DownUp" onkeydown="if(event.keyCode==13){event.returnValue=false;doSrvCmd('DownUp','2');}" title="показать/скрыть информацию по покупателю" onclick="doSrvCmd('DownUp','2')" href="#"></A> </td>
				<td width="100%" colSpan="2"><cc1:person id="Pokupatel" Width="100%" runat="server" CLID="4"></cc1:person></td>
			</tr>
			<tr id="trPokupatelName">
				<td vAlign="top" noWrap><%=sch.PokupatelNameField.Name%> :</td>
				<td width="100%"><cc1:string id="PokupatelName" Width="100%" runat="server"></cc1:string></td>
			</tr>
			<tr id="trPokupatelINNKPP">
				<td vAlign="top"><%=sch.PokupatelINNField.Name%> :</td>
				<td>
					<table cellSpacing="0" cellPadding="0" border="0">
						<tr>
							<td><cc1:string id="PokupatelINN" Width="100px" runat="server"></cc1:string></td>
							<td style="padding-left:10px;" vAlign="top" noWrap width="120px"><%=sch.PokupatelKPPField.Name%> :</td>
							<td><cc1:string id="PokupatelKPP" Width="100px" runat="server"></cc1:string></td>
						</tr>
					</table>
				</td>
			</tr>
			<tr id="trPokupatelAddress">
				<td vAlign="top" noWrap>
					<%=sch.PokupatelAddressField.Name%> :<%if(!IsPrintVersion&&DocEditable){%><A onclick="doSrvCmd('GetContact','2')" href="#"><IMG alt="выбрать адрес отличный от юридического" src="/styles/contact.gif" border="0"></A><%}%>
				</td>
				<td><cc1:string id="PokupatelAddress" Width="100%" runat="server"></cc1:string></td>
			</tr>
			<tr id="trPokupatelKontact">
				<td vAlign="top"><%=sch.PokupatelKontactField.Name%> :</td>
				<td><cc1:string id="PokupatelKontact" Width="100%" runat="server"></cc1:string></td>
			</tr>
			<%if(!IsPrintVersion&&!sch.Signed){%>
			<tr id="trPokupatelRSSklad">
				<td vAlign="top" noWrap><%=sch.PokupatelRSSkladField.Name%> :</td>
				<td><cc1:sklad id="PokupatelRSSklad" Width="100%" runat="server" CLID="31"></cc1:sklad></td>
			</tr>
			<%}%>
			<tr id="trPokupatelRS">
				<td vAlign="top"><%=sch.PokupatelRSField.Name%> :</td>
				<td><cc1:string id="PokupatelRS" Width="100%" runat="server"></cc1:string></td>
			</tr>
			<tr id="trPokupatelFilial">
				<td vAlign="top"><%=sch.PokupatelFilialField.Name%> :</td>
				<td><cc1:string id="PokupatelFilial" Width="100%" runat="server"></cc1:string></td>
			</tr>
			<tr id="trPokupatelBank">
				<td vAlign="top"><%=sch.PokupatelBankField.Name%> :</td>
				<td><cc1:string id="PokupatelBank" Width="100%" runat="server"></cc1:string></td>
			</tr>
			<tr id="trPokupatelBIKKS">
				<td vAlign="top"><%=sch.PokupatelBIKField.Name%> :</td>
				<td>
					<table cellSpacing="0" cellPadding="0" border="0">
						<tr>
							<td><cc1:string id="PokupatelBIK" Width="100px" runat="server"></cc1:string></td>
							<td style="padding-left:10px;" vAlign="top" noWrap width="150px"><%=sch.PokupatelKSField.Name%> :</td>
							<td width="100px"><cc1:string id="PokupatelKS" Width="150px" runat="server"></cc1:string></td>
						</tr>
					</table>
				</td>
			</tr>

			<tr><td colSpan="3"><hr width="100%" SIZE="1"></td></tr>
			<tr>
				<td rowspan="2" vAlign="top"><%=sch.DogovorField.Name%> :</td>
				<td colSpan="2"><cc1:doc id="Dogovor" Width="100%" runat="server"></cc1:doc>
					&nbsp;<div id="divKurator"><%RenderDogovorKurator(Response.Output);%></div>
				</td>
			</tr>
			<tr style="DISPLAY: none">
				<td colSpan="2"><cc1:string id="DogovorText" Width="100%" runat="server"></cc1:string></td>
			</tr>

			<tr>
				<td vAlign="top"><%=sch.PrilozhenieField.Name%> :</td>
				<td colSpan="2"><cc1:doc id="Prilozhenie" Width="100%" runat="server"></cc1:doc></td>
			</tr>
			<tr>
				<td title="<%=sch.SrokField._Description%>" vAlign=top ><nobr><%=sch.SrokField.Name%> </nobr>:</td>
				<td width="100%" colSpan="2" align="left">
					<table cellSpacing="0" cellPadding="0" width="100%" border="0">
						<tr>
							<td align="left"><cc1:number id="Srok" runat="server" width="30"></cc1:number></td>
							<td width="100%" align="left">дней</td>
						</tr>
					</table>
				</td>
			</tr>
			<tr>
				<td title="<%=sch.PrePayPercentField._Description%>" vAlign=top ><nobr><%=sch.PrePayPercentField.Name%> </nobr>:</td>
				<td width="100%" colSpan="2" align="left">
					<table cellSpacing="0" cellPadding="0" width="100%" border="0">
						<tr>
							<td align="left"><cc1:number id="PrePayPercent" runat="server" width="30"></cc1:number></td>
							<td width="100%" align="left">%</td>
						</tr>
					</table>
				</td>
			</tr>
			<tr>
				<td title="<%=sch.PrePaySrokField._Description%>" vAlign=top ><nobr><%=sch.PrePaySrokField.Name%> </nobr>:</td>
				<td width="100%" colSpan="2" align="left">
					<table cellSpacing="0" cellPadding="0" width="100%" border="0">
						<tr>
							<td align="left"><cc1:number id="PrePaySrok" runat="server" width="30"></cc1:number></td>
							<td width="100%" align="left">дней</td>
						</tr>
					</table>
				</td>
			</tr>
			<tr><td colspan="3"><hr size="1" width="100%"></td></tr>
			<tr>
				<td valign=top title="<%=sch.ZvkBField._Description%>"><%=sch.ZvkBField.Name%> :</td>
				<td colspan="2" valign="top">
					<span id="ZvkBData"><%RenderZvkBData(Response.Output);%></span>
					<cc1:Doc id="ZvkB" runat="server" Width="100%"></cc1:Doc>
				</td>
			</tr>
			<tr>
				<td title="<%=sch.SrokPostavkiField._Description%>" vAlign=top ><nobr><%=sch.SrokPostavkiField.Name%> </nobr>:</td>
				<td colspan="2" valign="top"><cc1:date id="SrokPostavki" runat="server" ></cc1:date></td>
			</tr>
			<tr><td colspan="3"><hr size="1" width="100%"></td></tr>
			<tr>
				<td title="<%=sch.PrimechanieField._Description%>" vAlign=top >
					<%=sch.PrimechanieField.Name%> : <br><nobr><span style="FONT-SIZE: 7pt">(для печатных форм)</span></nobr>
				</td>
				<td width="100%" colSpan="2">
					<cc1:string id="Primechanie" Width="100%" runat="server" MultiLine="true" Height="45px"></cc1:string>
				</td>
			</tr>
			<tr>
				<td colSpan="3">
					<table cellSpacing="0" cellPadding="0" width="100%">
						<tr>
							<td><%=sch.PositionField.Name%>:<span id="spKurs"><%RenderKurs(Response.Output);%></span></td>
						</tr>
						<tr>
							<td>
								<div id="Positions"><%RenderPositions(Response.Output);%></div>
							</td>
						</tr>
					</table>
				</td>
			</tr>
			<tr>
				<td colSpan="3">
					<%RenderFormula(Response.Output);%>
				</td>
			</tr>
			<tr>
				<td colSpan="3">
					<table cellSpacing="0" cellPadding="0" width="100%">
						<tr>
							<td>
								<div id="NewLinkDoc"><%RenderNewLinkDoc(Response.Output);%></div>
							</td>
						</tr>
						<tr>
							<td>
								<div id="PaymentsCaption"><%RenderPaymentsCaption(Response.Output);%></div>
							</td>
						</tr>
						<tr>
							<td>
								<div id="Payments"><%RenderPayments(Response.Output);%></div>
							</td>
						</tr>

					</table>
				</td>
			</tr>
		</table>
		<br>
        <%StartRenderVariablePart(Response.Output, 100, 0, 60);%>
		<%RenderMenu(Response.Output);%>
		<%RenderMessages(Response.Output);%>
		<%RenderClientCode(Response.Output);%>

	</body>
</HTML>
