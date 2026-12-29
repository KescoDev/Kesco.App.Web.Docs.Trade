<%@ Register TagPrefix="cc1" Namespace="Kesco.Lib.Web.DataObjectModel.Web.V3" Assembly="DataObjectModel" %>
<%@ Page language="c#" Codebehind="Faktura.aspx.cs" AutoEventWireup="True" Inherits="Trade.Faktura" %>

<HTML>
	<HEAD>
		<title><%RenderTitle(Response.Output);%></title>
		<style type=text/css>
			td#CorrectingSequel, td#CorrectingSequel a { color:red; }
		</style>
	</HEAD>
	<body>
		<%RenderSigns(Response.Output);%>
		<%RenderHeader(Response.Output);%>
		<br>
		<table cellspacing="0" cellpadding="<%=IsPrintVersion?2:0%>" border="0" width="100%">
			<%RenderDocNumDateNameRows(Response.Output, 2);%>

			<tr><td colspan="3">
				<table cellSpacing=0 cellPadding=0 width="100%" border=0>
					<tr>
						<td title="<%=sch.CorrectingFlagField._Description%>" nowrap>
							<%=sch.CorrectingFlagField.Name%>:
							<%if(this.DocEditable&&!IsPrintVersion){%><cc1:flag runat="server" id="flagCorrecting"></cc1:flag><%}%>
						</td>
						<td id="tdCorrectingDoc" width="100%" style="display:none;"><cc1:Doc id="CorrectingDoc" runat="server" Width="100%"></cc1:Doc></td>
					</tr>
					<tr style="color:red;">
						<td id="CorrectingSequel" colspan="2"><%RenderCorrectingSequel(Response.Output);%></td>
					</tr>
				</table>
			</td></tr>
			<tr><td colspan="3"><hr size="1" width="100%"></td></tr>

			<tr>
				<td nowrap title="<%=sch.DateProvodkiField._Description%>"><%=sch.DateProvodkiField.Name%>: </td>
				<td colspan="2"><cc1:Date id="DateProvodki" runat="server" Width="100%"></cc1:Date></td>
			</tr>
			<tr><td colspan="3"><hr size="1" width="100%"></td></tr>

			<tr>
				<td nowrap title="<%=sch.OsnovanieField._Description%>">
					<%if (DocEditable&&!IsPrintVersion){%>
					<a href="#" onclick="doSrvCmd('CheckOsn');" title="привести данные счет-фактуры в соответствие с документом основанием">
						<%=sch.OsnovanieField.Name%>
					</a>
					<%}
					else{%><%=sch.OsnovanieField.Name%><%}%>
					:</td>
				<td width="100%" colspan="2"><cc1:doc id="DocumentOsnovanie" Width="100%" runat="server"></cc1:doc></td>
			</tr>
			<tr><td colspan="3"><hr size="1" width="100%"></td></tr>

			<tr id="tr_Cur0">
				<td title="<%=sch.CurrencyField._Description%>"> <%=sch.CurrencyField.Name%>:</td>
				<td width="100%" colspan="2"><cc1:list id="Currency" Width="100px" runat="server"></cc1:list></td>
			</tr>
			<tr id="tr_Cur1"><td colspan="3"><hr size="1" width="100%"></td></tr>

			<tr id="tr_supplier">
				<td rowspan="5" valign="top" nowrap title="<%=sch.SupplierField._Description%>">
					<%=sch.SupplierField.Name%>:<a href="#" title="показать/скрыть информацию по реальному поставщику" id="p5DownUp" onclick="doSrvCmd('DownUp','5')" onkeydown="if(event.keyCode==13){event.returnValue=false;doSrvCmd('DownUp','5');}"></a>
				</td>
				<td width="100%" colspan="2"><cc1:Person id="Supplier" runat="server" CLID="4" Width="100%"></cc1:Person></td>
			</tr>
			<tr id="tr5_0">
				<td nowrap vAlign="top" title="<%=sch.SupplierNameField._Description%>"><%=sch.SupplierNameField.Name%>:</td>
				<td width="100%"><cc1:String id="SupplierName" runat="server" Width="100%"></cc1:String></td>
			</tr>
			<tr id="tr5_1">
				<td title="<%=sch.SupplierINNField._Description%>"><%=sch.SupplierINNField.Name%>:</td>
				<td width="100%">
					<table cellpadding="0" cellspacing="0" width="100%">
						<tr>
							<td style="padding:0px;"><cc1:String id="SupplierINN" runat="server" Width="100px"></cc1:String></td>
							<td width="120" nowrap title="<%=sch.SupplierKPPField._Description%>"><%=sch.SupplierKPPField.Name%>:</td>
							<td style="font-weight:bold" ><cc1:String id="SupplierKPP" runat="server" Width="100px"></cc1:String></td>
						</tr>
					</table>
				</td>
			</tr>
			<tr id="tr5_2">
				<td nowrap title="<%=sch.SupplierAddressField._Description%>">
					<%=sch.SupplierAddressField.Name%> :<span id="Contact5"><%RenderContactButton5(Response.Output);%></span>
				</td>
				<td width="100%" colspan="2"><cc1:String id="SupplierAddress" runat="server" Width="100%"></cc1:String></td>
			</tr>
			<tr id="tr5_3"><td colspan="2"><hr size="1" width="100%"></td></tr>

			<tr>
				<td rowspan="8" valign="top" nowrap title="<%=sch.ProdavetsField._Description%>">
					<%=sch.ProdavetsField.Name%>:<a href="#" title="показать/скрыть информацию по продавцу" id="p1DownUp" onclick="doSrvCmd('DownUp','1')" onkeydown="if(event.keyCode==13){event.returnValue=false;doSrvCmd('DownUp','1');}"></a>
				</td>
				<td width="100%" colspan="2"><cc1:Person id="Prodavets" runat="server" CLID="4" Width="100%"></cc1:Person></td>
			</tr>
			<tr id="tr1_0">
				<td nowrap vAlign="top" title="<%=sch.ProdavetsNameField._Description%>"><%=sch.ProdavetsNameField.Name%>:</td>
				<td width="100%"><cc1:String id="ProdavetsName" runat="server" Width="100%"></cc1:String></td>
			</tr>
			<tr id="tr1_1">
				<td title="<%=sch.ProdavetsINNField._Description%>"><%=sch.ProdavetsINNField.Name%>:</td>
				<td width="100%">
					<table cellpadding="0" cellspacing="0" width="100%">
						<tr>
							<td style="padding:0px;"><cc1:String id="ProdavetsINN" runat="server" Width="100px"></cc1:String></td>
							<td width="120" nowrap style="font-weight:bold" title="<%=sch.ProdavetsKPPField._Description%>"><%=sch.ProdavetsKPPField.Name%>:</td>
							<td style="font-weight:bold"><cc1:String id="ProdavetsKPP" runat="server" Width="100px"></cc1:String></td>
						</tr>
					</table>
				</td>
			</tr>
			<tr id="tr1_2">
				<td title="<%=sch.ProdavetsAddressField._Description%>">
					<%=sch.ProdavetsAddressField.Name%> :<span id="Contact1"><%RenderContactButton1(Response.Output);%></span>
				</td>
				<td width="100%" colspan="2"><cc1:String id="ProdavetsAddress" runat="server" Width="100%"></cc1:String></td>
			</tr>
			<tr id="tr1_3"><td colspan="2"><hr size="1" width="100%"></td></tr>

			<tr id="tr1_4">
				<td nowrap title="<%=sch.RukovoditelTextField._Description%>"><%=sch.RukovoditelTextField.Name%>:</td>
				<td width="100%">
					<table cellpadding="0" cellspacing="0" width="100%">
						<tr>
							<%if(!IsPrintVersion&&DocEditable){%>
							<td style="padding:0px;"><cc1:Person id="Rukovoditel" runat="server" CLID="4" Width="150px"></cc1:Person></td>
							<%}%>
							<td valign="top" style="padding:0px;width:100%;"><cc1:String id="RukovoditelText" runat="server" Width="150px"></cc1:String></td>
						</tr>
					</table>
				</td>
			</tr>
			<tr id="tr1_5">
				<td title="<%=sch.BuhgalterTextField._Description%>"><%=sch.BuhgalterTextField.Name%>:</td>
				<td width="100%">
					<table cellpadding="0" cellspacing="0" width="100%">
						<tr >
							<%if(!IsPrintVersion&&DocEditable){%>
							<td style="padding:0px;"><cc1:Person id="Buhgalter" runat="server" CLID="4" Width="150px"></cc1:Person></td>
							<%}%>
							<td style="padding:0px;width:100%;"><cc1:String id="BuhgalterText" runat="server" Width="150px"></cc1:String></td>
						</tr>
					</table>
				</td>
			</tr>
			<tr id="tr1_6"><td colspan="2"><hr size="1" width="100%"></td></tr>

			<tr>
				<td rowspan="4" valign="top" nowrap title="<%=sch.PokupatelField._Description%>"><%=sch.PokupatelField.Name%>:
					<a href="#" id="p2DownUp" title="показать/скрыть информацию по покупателю" onclick="doSrvCmd('DownUp','2')" onkeydown="if(event.keyCode==13){event.returnValue=false;doSrvCmd('DownUp','2');}"></a>
				</td>
				<td width="100%" colspan="2"><cc1:Person id="Pokupatel" runat="server" CLID="4" Width="100%"></cc1:Person></td>
			</tr>
			<tr id="tr2_0">
				<td nowrap vAlign="top" title="<%=sch.PokupatelNameField._Description%>"><%=sch.PokupatelNameField.Name%>:</td>
				<td width="100%">
					<table width="100%">
						<tr>
							<td width="100%"><cc1:String id="PokupatelName" runat="server" Width="100%"></cc1:String></td>
							<%if(DocEditable && !IsPrintVersion){%>
							<td>
								<table cellpadding=0 cellspacing=0>
									<tr>
										<td><cc1:flag id="fFullName" runat="server"></cc1:flag></td>
										<td nowrap>полное наименование</td>
									</tr>
								</table>
							</td>
							<%}%>
						</tr>
					</table>
				</td>
			</tr>
			<tr id="tr2_1">
				<td title="<%=sch.PokupatelINNField._Description%>"><%=sch.PokupatelINNField.Name%>:</td>
				<td width="100%">
					<table cellpadding="0" cellspacing="0" width="100%">
						<tr>
							<td style="padding:0px;"><cc1:String id="PokupatelINN" runat="server" Width="100px"></cc1:String></td>
							<td width="120" nowrap title="<%=sch.PokupatelINNField._Description%>"><%=sch.PokupatelKPPField.Name%>:</td>
							<td><cc1:String id="PokupatelKPP" runat="server" Width="100px"></cc1:String></td>
						</tr>
					</table>
				</td>
			</tr>
			<tr id="tr2_2">
				<td title="<%=sch.PokupatelAddressField._Description%>">
					<%=sch.PokupatelAddressField.Name%> :<span id="Contact2"><%RenderContactButton2(Response.Output);%></span>
				</td>
				<td width="100%" colspan="2"><cc1:String id="PokupatelAddress" runat="server" Width="100%"></cc1:String></td>
			</tr>
			<tr><td colspan="3"><hr size="1" width="100%"></td></tr>

			<tr>
				<td valign=top title="<%=sch.DogovorField._Description%>"><%=sch.DogovorField.Name%>:</td>
				<td colspan="2">
					<table cellpadding=0 cellspacing=0 width=100%>
						<tr>
							<td style="PADDING:0px">
								<cc1:Doc id="Dogovor" runat="server" Width="100%"></cc1:Doc>
								<div id="divKurator"><%RenderDogovorKurator(Response.Output);%></div>
							</td>
						</tr>
						<tr style="DISPLAY:none">
							<td style="padding:0px;"><cc1:String id="DogovorText" runat="server" Width="100%"></cc1:String></td>
						</tr>
					</table>
				</td>
			</tr>
			<% if (DocEditable || sch._Prilozhenie.Length>0){%>
			<tr>
				<td title="<%=sch.PrilozhenieField._Description%>"><%=sch.PrilozhenieField.Name%>:</td>
				<td colspan="2"><cc1:Doc id="Prilozhenie" runat="server" Width="100%"></cc1:Doc></td>
			</tr>
			<% }%>
			<% if (DocEditable || sch._BillOfLading.Length>0){%>
			<tr>
				<td title="<%=sch.BillOfLadingField._Description%>" valign=top><%=sch.BillOfLadingField.Name%>:</td>
				<td colspan="2"><cc1:Doc id="BillOfLading" runat="server" Width="100%"></cc1:Doc></td>
			</tr>
			<% }%>
			<tr><td colspan="3"><hr size="1" width="100%"></td></tr>

			<tr>
				<td rowspan="2" valign="top" title="<%=sch.GOPersonField._Description%>">
					<%=sch.GOPersonField.Name%>:<a href="#" id="p3DownUp" title="показать/скрыть информацию по грузоотправителю" onclick="doSrvCmd('DownUp','3')" onkeydown="if(event.keyCode==13){event.returnValue=false;doSrvCmd('DownUp','3');}"></a>
				</td>
				<td width="100%" colspan="2"><cc1:Person id="GOPerson" runat="server" CLID="4" Width="100%"></cc1:Person>&nbsp;</td>
			</tr>
			<tr id="tr3_0">
				<td valign="top" title="<%=sch.GOPersonDataField._Description%>">
					<%=sch.GOPersonDataField.Name%>:<span id="Contact3"><%RenderContactButton3(Response.Output);%></span>
				</td>
				<td width="100%"><cc1:String id="GOPersonData" runat="server" Width="100%" Height="32px" MultiLine="true"></cc1:String></td>
			</tr>

			<tr>
				<td rowspan="2" valign="top" title="<%=sch.GPPersonField._Description%>">
					<%=sch.GPPersonField.Name%>:<a href="#" id="p4DownUp" title="показать/скрыть информацию по грузополучателю" onclick="doSrvCmd('DownUp','4')" onkeydown="if(event.keyCode==13){event.returnValue=false;doSrvCmd('DownUp','4');}"></a>
				</td>
				<td width="100%" colspan="2"><cc1:Person id="GPPerson" runat="server" CLID="4" Width="100%"></cc1:Person>&nbsp;</td>
			</tr>
			<tr id="tr4_0">
				<td valign="top" title="<%=sch.GPPersonDataField._Description%>">
					<%=sch.GPPersonDataField.Name%>:<span id="Contact4"><%RenderContactButton4(Response.Output);%></span>
				</td>
				<td width="100%"><cc1:String id="GPPersonData" runat="server" Width="100%" Height="32px" MultiLine="true"></cc1:String></td>
			</tr>
			<tr><td colspan="3"><hr size="1" width="100%"></td></tr>

			<tr>
				<td valign=top title="<%=sch.SchetField._Description%>" nowrap><%=sch.SchetField.Name%>:</td>
				<td colspan="2" valign="top">
					<span id="SchetData"><%RenderSchetData(Response.Output);%></span>
					<cc1:Doc id="Schet" runat="server" Width="100%"></cc1:Doc>
				</td>
			</tr>
			<tr>
				<td valign=top title="<%=sch.PlatezhkiField._Description%>" nowrap><%=sch.PlatezhkiField.Name%>:</td>
				<td colspan="2" valign="top">
					<span id="PlatezhkiData"><%RenderPlatezhkiData(Response.Output);%></span>
					<cc1:Doc id="Platezhki" runat="server" Width="100%"></cc1:Doc>
					<!--table width="100%" cellpadding=0 cellspacing=0>
						<tr>
							< %if (DocEditable&&!IsPrintVersion){% >
							<td valign=bottom><a href="#" onclick="doSrvCmd('ChoosePP')"><img src="\styles\InDoc.gif" title='выбрать платежные документы' border=0></a></td>
							< %}% >
							<td valign=top width="100%">
								<span id="PlatezhkiData"><%RenderPlatezhkiData(Response.Output);%></span>
								<Platezhki>
							</td>
						</tr>
					</table-->
				</td>
			</tr>
			<tr><td colspan="3"><hr size="1" width="100%"></td></tr>

			<tr>
				<td valign="top" title="<%=sch.PrimechanieField._Description%>">
					<%=sch.PrimechanieField.Name%>:<br>
					<span style="FONT-SIZE: 7pt">(дл€ печатных форм)</span>
				</td>
				<td colspan="2" width="100%">
					<cc1:String id="Primechanie" runat="server" Width="100%" Height="45px" MultiLine="true"></cc1:String>
				</td>
			</tr>
			<tr><td colspan="3"><hr size="1" width="100%"></td></tr>

			<tr>
				<td colspan="3">
					<table width="100%" cellpadding="0" cellspacing="0">
						<tr>
							<td style="PADDING-RIGHT:0px; PADDING-LEFT:0px; PADDING-BOTTOM:0px; PADDING-TOP:0px">
								ѕозиции по документу основанию:<span id="spKurs"><%RenderKurs(Response.Output);%></span>
							</td>
						</tr>
						<tr>
							<td>
								<div id="Sales">
									<%RenderSales(Response.Output);%>
								</div>
							</td>
						</tr>
						<tr>
							<td style="PADDING-RIGHT:0px; PADDING-LEFT:0px; PADDING-BOTTOM:0px; PADDING-TOP:0px">
								<a href="javascript:doSrvCmd('ShowPril')"><img border="0" src="/styles/file.gif"/> ѕриложение к счету-фактуре</a>
							</td>
						</tr>
						<tr>
							<td>
								<div id="FacturaPril">
									<%RenderFacturaPril(Response.Output);%>
								</div>
							</td>
						</tr>
					</table>
				</td>
			</tr>
			<tr>
				<td colspan=3>
					<%RenderFormula(Response.Output);%>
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
