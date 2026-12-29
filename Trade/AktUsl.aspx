<%@ Register TagPrefix="V4" Namespace="Kesco.Lib.Web.DataObjectModel.Web.V4" Assembly="DataObjectModel" %>
<%@ Register TagPrefix="cc1" Namespace="Kesco.Lib.Web.DataObjectModel.Web.V3" Assembly="DataObjectModel" %>
<%@ Page language="c#" Codebehind="AktUsl.aspx.cs" AutoEventWireup="True" Inherits="Trade.AktUsl" %>

<!DOCTYPE html>
<HTML>
	<HEAD>
		<title><%RenderTitle(Response.Output);%></title>
		<meta http-equiv="X-UA-Compatible" content="IE=edge"/>
		<style type="text/css">
			.PL { PADDING-LEFT: 0px }
			td#CorrectingSequel, td#CorrectingSequel a { color:red; }
		</style>
	</HEAD>
	<body>
		<div id="refreshDIV" style="POSITION: relative; BACKGROUND-COLOR: white"></div>
		<div id="KescoContent">
			<%RenderSigns(Response.Output);%>
			<%RenderHeader(Response.Output);%>
			<div align="right" id="divKuratorSign"><%RenderKuratorSign(Response.Output);%></div>
			<br>
			<table cellSpacing=0 cellPadding="<%=IsPrintVersion?2:0%>" width="100%" border=0>
				<%RenderDocNumDateNameRows(Response.Output, 2);%>

				<tr><td colspan="3">
					<table cellSpacing=0 cellPadding=0 width="100%" border=0>
						<tr>
							<td title="<%=akt.CorrectingFlagField._Description%>" nowrap>
								<%=akt.CorrectingFlagField.Name%>:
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
					<td nowrap title="<%=akt.DateProvodkiField._Description%>"><%=akt.DateProvodkiField.Name%>:</td>
					<td colspan="2"><cc1:Date id="DateProvodki" runat="server" Width="100%"></cc1:Date></td>
				</tr>
				<tr><td colspan="3"><hr size="1" width="100%"></td></tr>

				<tr id="tr_Cur0">
					<td vAlign="top" title="<%=akt.CurrencyField._Description%>"><%=akt.CurrencyField.Name%>:</td>
					<td width="100%" colspan="2"><cc1:list id="Currency" Width="100px" runat="server"></cc1:list></td>
				</tr>
				<tr id="tr_Cur1"><td colspan="3"><hr size="1" width="100%"></td></tr>

				<tr>
					<td title="<%=akt.IspolnitelField._Description%>"><%=akt.IspolnitelField.Name%>:</td>
					<td colspan="2"><cc1:Person id="Ispolnitel" runat="server" CLID="4" Width="100%"></cc1:Person></td>
				</tr>

				<% if (DocEditable||akt._IspolnitelBS.Length>0){%>
				<tr>
					<td title="<%=akt.IspolnitelBSField._Description%>">
						<% if (DocEditable){%> <%=akt.IspolnitelBSField.Name%>
						<% } else {%><%=akt.IspolnitelBSDataField.Name%><% }%>
						:
					</td>
					<td colspan="2" class="PL">
						<table cellpadding="0" cellspacing="0" width="100%">
							<tr>
								<td><cc1:sklad id="IspolnitelBS" runat="server" CLID="31" Width="100%"></cc1:sklad></td>
							</tr>
							<tr style="DISPLAY:none">
								<td><cc1:string id="IspolnitelBSData" runat="server" Width="100%"></cc1:string></td>
							</tr>
						</table>
					</td>
				</tr>
				<% }%>
				<% if (DocEditable||akt._IspolnitelSuper.Length>0){%>
				<tr>
					<td title="<%=akt.IspolnitelSuperField._Description%>" nowrap valign=top><%=akt.IspolnitelSuperField.Name%>:</td>
					<td colspan="2" class="PL">
						<table cellpadding="0" cellspacing="0" width="100%">
							<tr>
								<% if (DocEditable&&!IsPrintVersion){%>
								<td rowspan="2" valign="top" width="250"><cc1:Person id="IspolnitelSuper" runat="server" CLID="4" Width="100%"></cc1:Person></td>
								<%}%>
								<td><cc1:string id="IspolnitelSuperFIO" runat="server" Width="100%"></cc1:string></td>
							</tr>
							<tr>
								<td><cc1:string id="IspolnitelSuperPost" runat="server" Width="100%"></cc1:string></td>
							</tr>
						</table>
					</td>
				</tr>
				<% }%>
				<% if (DocEditable||akt._BuhgalterText.Length>0){%>
				<tr>
					<td title="<%=akt.BuhgalterTextField._Description%>"><%=akt.BuhgalterTextField.Name%>:</td>
					<td colspan="2" class="PL">
						<table cellpadding="0" cellspacing="0" width="100%">
							<tr>
								<% if (DocEditable&&!IsPrintVersion){%>
								<td rowspan="2" valign="top" width="250"><cc1:Person id="BuhgalterID" runat="server" CLID="4" Width="100%"></cc1:Person></td>
								<%}%>
								<td><cc1:string id="BuhgalterText" runat="server" Width="100%"></cc1:string></td>
							</tr>
						</table>
					</td>
				</tr>
				<% }%>
				<% if (DocEditable||akt._BuhgalterTextAccount.Length>0){%>
				<tr>
					<td title="<%=akt.BuhgalterTextAccountField._Description%>" nowrap><%=akt.BuhgalterTextAccountField.Name%>:</td>
					<td colspan="2" class="PL">
						<table cellpadding="0" cellspacing="0" width="100%">
							<tr>
								<% if (DocEditable&&!IsPrintVersion){%>
								<td rowspan="2" valign="top" width="250"><cc1:Person id="BuhgalterTextAccountID" runat="server" CLID="4" Width="100%"></cc1:Person></td>
								<%}%>
								<td><cc1:string id="BuhgalterTextAccount" runat="server" Width="100%"></cc1:string></td>
							</tr>
						</table>
					</td>
				</tr>
				<% }%>
				<tr><td colspan="3"><hr size="1" width="100%"></td></tr>

				<tr>
					<td title="<%=akt.ZakazchikField._Description%>"><%=akt.ZakazchikField.Name%>:</td>
					<td colspan="2"><cc1:Person id="Zakazchik" runat="server" CLID="4" Width="100%"></cc1:Person></td>
				</tr>
				<% if (DocEditable||akt._ZakazchikSuper.Length>0){%>
				<tr>
					<td title="<%=akt.ZakazchikSuperField._Description%>"><%=akt.ZakazchikSuperField.Name%>:</td>
					<td colspan="2" class="PL">
						<table cellpadding="0" cellspacing="0" width="100%">
							<tr>
								<% if (DocEditable&&!IsPrintVersion){%>
								<td rowspan="2" valign="top" width="250"><cc1:Person id="ZakazchikSuper" runat="server" CLID="4" Width="100%"></cc1:Person></td>
								<%}%>
								<td><cc1:string id="ZakazchikSuperFIO" runat="server" Width="100%"></cc1:string></td>
							</tr>
							<tr>
								<td><cc1:string id="ZakazchikSuperPost" runat="server" Width="100%"></cc1:string></td>
							</tr>
						</table>
					</td>
				</tr>
				<% }%>
				<tr id="tr2_5"><td colspan="3"><hr size="1" width="100%"></td></tr>

				<tr>
					<td valign="top" title="<%=akt.DogovorField._Description%>"><%=akt.DogovorField.Name%>:</td>
					<td colspan="2">
						<cc1:Doc id="Dogovor" runat="server" Width="100%"></cc1:Doc>
						<div id="divKurator"><%RenderDogovorKurator(Response.Output);%></div>
					</td>
				</tr>
				<% if (DocEditable || akt._Prilozhenie.Length>0){%>
				<tr>
					<td valign="top" title="<%=akt.PrilozhenieField._Description%>"><%=akt.PrilozhenieField.Name%>:</td>
					<td colspan="2"><cc1:Doc id="Prilozhenie" runat="server" Width="100%"></cc1:Doc></td>
				</tr>
				<% }%>
				<% if (DocEditable || akt._BillOfLading.Length>0){%>
				<tr>
					<td title="<%=akt.BillOfLadingField._Description%>" valign=top><%=akt.BillOfLadingField.Name%>:</td>
					<td colspan="2"><cc1:Doc id="BillOfLading" runat="server" Width="100%"></cc1:Doc></td>
				</tr>
				<% }%>

				<tr>
					<td valign=top title="<%=akt.SchetPredField._Description%>">
						<%=akt.SchetPredField.Name%>:<br>
						<span style="FONT-SIZE:7pt">(на оплату, на предоплату)</span>
					</td>
					<td colspan="2" valign="top">
						<span id="SchetPredData"><%RenderSchetPredData(Response.Output);%></span>
						<cc1:Doc id="SchetPred" runat="server" Width="100%"></cc1:Doc>
						<span id="SchetPredPrerender"><%RenderSchetPredPrerender(Response.Output);%></span>
					</td>
				</tr>
				<tr>
					<td valign=top title="<%=akt.PlatezhkiField._Description%>"><%=akt.PlatezhkiField.Name%>:</td>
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
									<Platezhki/>
								</td>
							</tr>
						</table-->
					</td>
				</tr>
				<tr><td colspan="3"><hr size="1" width="100%"></td></tr>

				<% if (DocEditable||akt._GOPerson.Length>0){%>
				<tr>
					<td valign="top" title="<%=akt.GOPersonField._Description%>"><%=akt.GOPersonField.Name%>:</td>
					<td colspan="2"><cc1:Person id="GOPerson" runat="server" CLID="4" Width="100%"></cc1:Person></td>
				</tr>
				<tr id="tr3_0">
					<td></td>
					<td valign="top" title="<%=akt.GOPersonWeselField._Description%>"><%=akt.GOPersonWeselField.Name%>:</td>
					<td width="100%"><cc1:select id="GOPersonWesel" runat="server" Width="100%"></cc1:select></td>
				</tr>
				<tr id="tr3_2">
					<td></td>
					<td valign="top" title="<%=akt.GOPersonNoteField._Description%>" nowrap ><%=akt.GOPersonNoteField.Name%>:</td>
					<td><cc1:string id="GOPersonNote" runat="server" Width="100%"></cc1:string></td>
				</tr>
				<tr id="tr3_1">
					<td></td>
					<td valign="top" title="<%=akt.GOPersonDataField._Description%>">
						<%=akt.GOPersonDataField.Name%>
						:<span id="Contact3"><%RenderContactButton3(Response.Output);%></span>
					</td>
					<td><cc1:String id="GOPersonData" runat="server" Width="100%" Height="32px" MultiLine="true"></cc1:String></td>
				</tr>
				<tr><td colspan="3"><hr size="1" width="100%"></td></tr>
				<% }%>

				<% if (DocEditable||akt._GPPerson.Length>0){%>
				<tr>
					<td valign="top" title="<%=akt.GPPersonField._Description%>"><%=akt.GPPersonField.Name%>:</td>
					<td colspan="2"><cc1:Person id="GPPerson" runat="server" CLID="4" Width="100%"></cc1:Person></td>
				</tr>
				<tr id="tr4_0">
					<td></td>
					<td valign="top" title="<%=akt.GPPersonWeselField._Description%>"><%=akt.GPPersonWeselField.Name%>:</td>
					<td width="100%"><cc1:select id="GPPersonWesel" runat="server" Width="100%"></cc1:select></td>
				</tr>
				<tr id="tr4_2">
					<td></td>
					<td valign="top" title="<%=akt.GPPersonNoteField._Description%>" nowrap ><%=akt.GPPersonNoteField.Name%>:</td>
					<td><cc1:string id="GPPersonNote" runat="server" Width="100%"></cc1:string></td>
				</tr>
				<tr id="tr4_1">
					<td></td>
					<td valign="top" title="<%=akt.GPPersonDataField._Description%>">
						<%=akt.GPPersonDataField.Name%>
						:<span id="Contact4"><%RenderContactButton4(Response.Output);%></span>
					</td>
					<td><cc1:String id="GPPersonData" runat="server" Width="100%" Height="32px" MultiLine="true"></cc1:String></td>
				</tr>
				<tr id="tr4_5"><td colspan="3"><hr size="1" width="100%"></td></tr>
				<% }%>

				<% if (DocEditable||akt._Primechanie.Length>0){%>
				<tr>
					<td valign="top" title="<%=akt.PrimechanieField._Description%>">
						<%=akt.PrimechanieField.Name%>
						:<br>
						<span style="FONT-SIZE: 7pt">(для печатных форм)</span>
					</td>
					<td width="100%" colspan="2"><cc1:String id="Primechanie" runat="server" Width="100%" Height="45px" MultiLine="true"></cc1:String></td>
				</tr>
				<tr><td colspan="3"><hr size="1" width="100%"></td></tr>
				<% }%>

				<tr title="<%=akt.UslField._Description%>">
					<td colspan="3" nowrap><br>
						<%=akt.UslField.Name%>:<span id="spKurs"><%RenderKurs(Response.Output);%></span>
						<div id="spDogovorValidate" style="WIDTH:100%" align="right"><%RenderButtonValidateDogovor(Response.Output);%></div>
						<div id="divFlags"><%RenderFlags(Response.Output);%></div>
					</td>
				</tr>
				<tr>
					<td width="100%" colspan="3">
						<div id="Usls">
							<%RenderUsls(Response.Output,"0","0","0");%>
						</div>
					</td>
				</tr>
				<tr>
					<td nowrap colspan="3">
						<V4:PagingBar id="Pager" runat="server"></V4:PagingBar>
					</td>
				</tr>

				<% if (DocEditable||akt._Distribution.Length>0){%>
				<tr>
					<td valign=top title="<%=akt.DistributionField._Description%>"><%=akt.DistributionField.Name%>:</td>
					<td colspan="2" valign="top" class="PL">
						<table width="100%" cellpadding=0 cellspacing=0>
							<tr>
								<td valign=top width="100%">
									<span id="DistributionData"><%RenderDistributionData(Response.Output);%></span>
									<cc1:Doc id="Distribution" runat="server" Width="100%"></cc1:Doc>
								</td>
							</tr>
						</table>
					</td>
				</tr>
				<% }%>
			</table>
            <%StartRenderVariablePart(Response.Output, 100, 0, 60);%>
			<%RenderFormula(Response.Output);%>
			<div id="divInfoText"><%RenderInfoText(Response.Output);%></div>
			<div id="spAccessValidate"><%RenderButtonValidateAccess(Response.Output);%></div>
			<%RenderMenu(Response.Output);%>
			<%RenderMessages(Response.Output);%>
		</div>

		<%RenderClientCode(Response.Output);%>
		<script language="javascript">
//<!--
			function UslShow(name)
			{
				var x=(document.getElementById(name).checked)?1:0;
				doSrvCmd('ShowAdvUsls',name,x);
			}

			function DocFillBySchet(id)
			{
				doSrvCmd('DocFillBySchet',id);
			}
//-->
		</script>
		<script language="vbscript">
			Sub SchetPredConfirmData(id)
				Dim answer
				answer=MsgBox("Привести в соответствие со счетом акт выполненных работ?",36,"Внимание")
				if answer=6 Then DocFillBySchet(id)
			End Sub
		</script>
		<script language="javascript">
			function showDisUsl(dvID)
			{
				var rez=Kesco.windowShowModalDialog("DistribUsl.aspx?dvID="+dvID,null,'resizable:0;status:0;help:0');
			}
			function recalcUslugi(docId)
			{
				//if(confirm('Перевыставить все услуги по данным участкам отправки вагонов автоматически?')) doSrvCmd('RecalcUslugi');
				//else
				doSrvCmd('DistribUsl',docId);
			}

			function updDivActivate(self) //Переходим в фокус div (инициализация)
			{
				self.x=self.innerText;
				self.val_change=0;
			}
			function updDivDeactivate(self,id,divId,cmdName,nextControlId) //Теряем фокус div
			{
				if(self.x!=self.innerText && self.val_change!=1)
				{
					doSrvCmd(cmdName,id,divId,self.innerText);//Post на сервер для пересчета
					updCell(id,divId);

					setTimeout(function(){
						var obj = document.all[nextControlId];
						if(obj) obj.focus();
					},100);
				}
				self.val_change = 0;
			}
			function updDivKeyDown(self,id,divId,cmdName,nextControlId) //Нажали кнопку в div
			{
				if(event.keyCode==13) //Нажали Enter
				{
					event.returnValue=false;//Берем полную обработку ENTER на себя
					if(self.x!=self.innerText)//Если введено новое значение в div
					{
						self.val_change=1;//Указываем что значение было измененно (для избежание повторного POST из updDivDeactivate)
						doSrvCmd(cmdName,id,divId,self.innerText,event.shiftKey ? nextControlId : '');//Post на сервер для пересчета

						updCell(id,divId);

						//Переход через время связан с тем что ...
						setTimeout(function(){
							var obj = document.all[nextControlId];
							if(obj) obj.focus();
						},100);
					}
					else if(event.shiftKey) //Удерживаем SHIFT, тогда добаляем новую строку
					{
						doSrvCmd('NewRow');
					}
					else
					{
						var obj = document.all[nextControlId];
						if(obj) obj.focus();
					}
				}
			}
			function getDivId(propName)
			{
				var res = '';
				switch(propName)
				{
					case "kolichestvo":
						res = "rowKolichestvo";
						break;
					case "costoutnds":
						res = "rowCostOutNDS";
						break;
					case "summaoutnds":
						res = "rowSummaOutNDS";
						break;
					case "summands":
						res = "rowSummaNDS"
						break;
					case "vsego":
						res = "rowVsego";
						break;
				}
				return res;
			}
			function updCell(id,divId)
			{
				var nodes = frmXml.selectNodes("Form/Entity[@id='FactUsl"+id+"']");//Ищем в XML форме наш измененый Entity
				//debugShowAllProp(nodes.length==1 ? nodes[0] : null);

				forEach(nodes.length==1 ? nodes[0] : null,function(node){
					var prop = node.getAttribute('k');//Название свойства
					var value = node.getAttribute('v');//Значение свойства

					if(prop.length>0 && prop.charAt(0)=='@')//Если свойтсво было изменено
					{
						var strProp = prop.substr(1).toLowerCase();

						var realDivId = getDivId(strProp);//Что бы найти id  div нам нужен id с регистром

						var dv = document.all[realDivId];
						if(dv)
						{
							dv.innerText = value;
							dv.x = value;//Значение было расчитано, а не измененоруками
						}
					}
				});

				var divPriceNDS = document.all["rowPriceNDS"];
				if(divPriceNDS)
				{
					divPriceNDS.innerText = getPriceNDS(id);
				}
			}
			function debugShowAllProp(nodes)
			{
				var str= "==========СВОЙСТВА FactUsl==========\n";
				forEach(nodes,function(node){
					str += node.getAttribute('k')+" = "+node.getAttribute('v')+"\n";
				});
				alert(str);
			}
			function forEach(nodes,fn)
			{
				if(nodes)
				{
					for(var i=0;i<nodes.childNodes.length;i++)
					{
						var n = nodes.childNodes[i];
						fn(n);
					}
				}
			}
			function getPriceNDS(id)
			{
				var vsego = 0;
				var kol = 0;

				//Есть измененный данные
				var vNode = frmXml.selectNodes("Form/Entity[@id='FactUsl"+id+"']/P[@k='@vsego']");
				if(vNode.length>0)
				{
					vsego = vNode[0].getAttribute('v');
				}
				else //Нет измененых берем старое "Всего"
				{
					vNode = frmXml.selectNodes("Form/Entity[@id='FactUsl"+id+"']/P[@k='vsego']"); //Берем старые данные
					if(vNode.length>0) vsego = vNode[0].getAttribute('v');
				}

				var kNode = frmXml.selectNodes("Form/Entity[@id='FactUsl"+id+"']/P[@k='@kolichestvo']");
				if(kNode.length>0)
				{
					kol = kNode[0].getAttribute('v');
				}
				else //Нет измененых берем старое "Количество"
				{
					kNode = frmXml.selectNodes("Form/Entity[@id='FactUsl"+id+"']/P[@k='kolichestvo']");
					if(kNode.length>0) kol = kNode[0].getAttribute('v');
				}

				//alert("kol = "+kol.toString() +" vsego = " + vsego.toString());

				return kol==0 ? 0 : (parseFloat(vsego.split(' ').join(''))/parseFloat(kol.split(' ').join(''))).toFixed(2);
			}
			function chkAgentAll(self)
			{
				var str = '';
				var chkVagon = document.all['chkShowVagon'];
				var agent = frmXml.selectNodes("Form");

				if(chkVagon.checked) doSrvCmd('CheckAllGroupAgent2',self.checked ? 1 : 0);
				else doSrvCmd('CheckAllAgent2',self.checked ? 1 : 0);

				forEach(agent[0],function(node){
					var idFact = node.getAttribute('id');
					if(idFact)
					{
						var pat = 'FactUsl';
						if(idFact.indexOf(pat)!=-1)
						{
							var fId = idFact.substr(pat.length,idFact.length-pat.length);
							var ctrl = document.all['chk'+fId];
							if(ctrl && !ctrl.disabled)
							{
								ctrl.checked = self.checked;
								//chkAgent(ctrl,fId);
							}
						}
					}
				});
			}
			function chkAgent(self,id)
			{
				var agent = frmXml.selectNodes("Form/Entity[@id='FactUsl"+id+"']/P[@k='@agent2']");
				if(agent.length==1)
				{
					agent[0].setAttribute('v',self.checked ? '1' : '0');
				}
				else
				{
					//Если тэг типа <P k='@agent' v='1'></P> где k=@agent2 не нашли то добавляем его
					var factNode = frmXml.selectNodes("Form/Entity[@id='FactUsl"+id+"']");
					if(factNode.length==1)
					{
						var pNode = frmXml.createElement('P');

						pNode.setAttribute('k','@agent2');
						pNode.setAttribute('v',self.checked ? '1' : '0');

						factNode[0].appendChild(pNode);
					}
					else
					{
						doSrvCmd('CheckAgent2',id,self.checked ? 1 : 0);
					}
				}
				//showEntity();
			}
			function showEntity()
			{
				var res = '';
				var arrEntity = frmXml.getElementsByTagName("Entity");
				for(var i=0;i<arrEntity.length-1;i++)
				{
					var entity = arrEntity[i];
					var idFact = entity.getAttribute('id');

					if(idFact.indexOf('Fact')!=-1)
					{
						res += '<Entity id='+entity.getAttribute('id')+'>\r\n';
						forEach(entity,function(node){
							res += '\t<'+node.nodeName;
							res += ' v='+node.getAttribute('v');
							res += ' k='+node.getAttribute('k');
							res += '>';
							res += '\t</'+node.nodeName+'>\r\n';
						});
						res += '</Entity>\r\n';
					}
					//alert(res);
				}
				alert(res);
			}
		</script>
	</body>
</HTML>
