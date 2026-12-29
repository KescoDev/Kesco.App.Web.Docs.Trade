<%@ Register TagPrefix="cc1" Namespace="Kesco.Lib.Web.DataObjectModel.Web.V3" Assembly="DataObjectModel" %>
<%@ Page language="c#" Codebehind="List.aspx.cs" AutoEventWireup="True" Inherits="Trade.List" %>
<!DOCTYPE HTML PUBLIC "-//W3C//DTD HTML 4.0 Transitional//EN" >
<HTML>
	<HEAD>
		<title>Реализация</title>
		<meta content="Microsoft Visual Studio .NET 7.1" name="GENERATOR">
		<meta content="C#" name="CODE_LANGUAGE">
		<meta content="JavaScript" name="vs_defaultClientScript">
		<meta content="http://schemas.microsoft.com/intellisense/ie5" name="vs_targetSchema">
		<LINK href="/STYLES/styles.css" type="text/css" rel="stylesheet">
		<style type="text/css">
.HMnu0 { BORDER-BOTTOM: gray 1px solid; PADDING-BOTTOM: 3pt; PADDING-LEFT: 1pt; PADDING-RIGHT: 1pt; PADDING-TOP: 2pt }
.HMnu0 .Item A:hover { COLOR: black }
.HMnu0 .Item { BORDER-BOTTOM: gray 1px solid; BORDER-LEFT: gray 1px solid; PADDING-BOTTOM: 1pt; PADDING-LEFT: 6pt; PADDING-RIGHT: 6pt; BACKGROUND: #dcdcdc; COLOR: gray; BORDER-TOP: gray 1px solid; FONT-WEIGHT: normal; BORDER-RIGHT: gray 1px solid; TEXT-DECORATION: none; PADDING-TOP: 1pt }
.HMnu0 .CurItem { BORDER-BOTTOM: gray 1px solid; BORDER-LEFT: gray 1px solid; PADDING-BOTTOM: 4pt; BORDER-RIGHT-STYLE: none; PADDING-LEFT: 6pt; PADDING-RIGHT: 6pt; BACKGROUND: #f5f5f5; COLOR: black; BORDER-TOP: gray 1px solid; FONT-WEIGHT: bold; TEXT-DECORATION: none; PADDING-TOP: 1pt }
.HMnu1 { BORDER-BOTTOM: gray 1px solid; PADDING-BOTTOM: 3pt; PADDING-LEFT: 1pt; PADDING-RIGHT: 1pt; PADDING-TOP: 2pt }
.HMnu1 .ItemH A:hover { COLOR: black }
.HMnu1 .ItemH { BORDER-BOTTOM: gray 1px solid; BORDER-LEFT: gray 1px solid; PADDING-BOTTOM: 1pt; PADDING-LEFT: 6pt; PADDING-RIGHT: 6pt; BACKGROUND: #dcdcdc; COLOR: gray; BORDER-TOP: gray 1px solid; FONT-WEIGHT: normal; BORDER-RIGHT: gray 1px solid; TEXT-DECORATION: none; PADDING-TOP: 1pt }
.HMnu1 .CurItemH { BORDER-LEFT: gray 1px solid; PADDING-BOTTOM: 4pt; PADDING-LEFT: 6pt; PADDING-RIGHT: 6pt; BACKGROUND: #f5f5f5; COLOR: black; BORDER-TOP: gray 1px solid; FONT-WEIGHT: bold; BORDER-RIGHT: gray 1px solid; TEXT-DECORATION: none; PADDING-TOP: 1pt }
.HoverButton { BORDER-BOTTOM: #336699 1px solid; BORDER-LEFT: #336699 1px solid; BACKGROUND-COLOR: #ddeef7; BORDER-TOP: #336699 1px solid; CURSOR: hand; BORDER-RIGHT: #336699 1px solid }
.NormalButton { BORDER-BOTTOM: #ece9d8 1px solid; BORDER-LEFT: #ece9d8 1px solid; BACKGROUND-COLOR: transparent; BORDER-TOP: #ece9d8 1px solid; CURSOR: hand; BORDER-RIGHT: #ece9d8 1px solid }
.DisabledButton { BORDER-BOTTOM: #ece9d8 1px solid; BORDER-LEFT: #ece9d8 1px solid; BACKGROUND-COLOR: transparent; BORDER-TOP: #ece9d8 1px solid; CURSOR: default; BORDER-RIGHT: #ece9d8 1px solid }
		</style>
		<script language="javascript">
var hide=true;
var NormalButtonStyle = "NormalButton";
var HoverButtonStyle = "HoverButton";
var DisabledButton = "DisabledButton";


var SelectedItem;
var SelectedX, SelectedY;
var MouseX, MouseY;

function Move(ClickedItem)
{
	SelectedItem = ClickedItem;
	SelectedX = SelectedItem.offsetLeft; //SelectedItem.style.pixelLeft;
	SelectedY = SelectedItem.offsetTop;//SelectedItem.style.pixelTop;
	MouseX = event.clientX;
	MouseY = event.clientY;
	document.onmousemove = Drag;
	document.onmouseup = Drop;
}


function Drag()
{
	SelectedItem.style.left = SelectedX + (event.clientX - MouseX);
	SelectedItem.style.top = SelectedY + (event.clientY - MouseY);
	return false;
}


function Drop()
{
	document.onmousemove = null;
	document.onmouseup = null;
}


function OnPageNavMouseOver()
{
	var btn=event.srcElement;
	if (btn.src.indexOf("Active")!=-1)
	{
		btn.className = HoverButtonStyle;
	}
}


function OnPageNavMouseOut()
{
	var btn=event.srcElement;
	if (btn.src.indexOf("Active")==-1)
		btn.className = DisabledButton;
	else
		btn.className = NormalButtonStyle;
}


function Highlight()
{
	event.srcElement.className='HoverButton';
}


function DisabledButton()
{
	event.srcElement.className='DisabledButton';
}


function SetStyleNavButton()
{
	var PageNum=parseInt(document.getElementById("PageNumInp").value.replace(' ',''),10);
	var PageCount=document.getElementById("PageCount").innerText.replace(' ','');
	if(PageCount>PageNum)
	{
		document.getElementById('imgNext').src='/STYLES/PageNextActive.gif';
		document.getElementById('imgLast').src='/STYLES/PageLastActive.gif';
	}
	else
	{
		document.getElementById('imgNext').src='/STYLES/PageNext.gif';
		document.getElementById('imgNext').className='DisabledButton';
		document.getElementById('imgLast').src='/STYLES/PageLast.gif';
		document.getElementById('imgLast').className='DisabledButton';
	}

	if(PageNum>1)
	{
		document.getElementById('imgPrev').src='/STYLES/PagePrevActive.gif';;
		document.getElementById('imgFirst').src='/STYLES/PageFirstActive.gif';
	}
	else
	{
		document.getElementById('imgPrev').src='/STYLES/PagePrev.gif';
		document.getElementById('imgPrev').className='DisabledButton';
		document.getElementById('imgFirst').src='/STYLES/PageFirst.gif';
		document.getElementById('imgFirst').className='DisabledButton';
	}
}


function SetDefaultStyle(inx, name, cmd)
{
	document.getElementById(name + "D").style.display='none';
	document.getElementById(name).className='Item';

	if (inx==1)
	{
		if (cmd==0)
		{
			doSrvCmd('FilterClear');
			closeFilterInfo();
		}
		else doSrvCmd('FilterApply');
	}
	else if(inx==2) MakeLC();
}


function ShowTab(DocType)
{
	switch (DocType)
	{
	case 1:
		if (vkl1D.style.display=='none')
		{
		//vkl1.className="selectedButton";
		vkl1D.style.display='block';
		vkl2D.style.display='none';
		vkl3D.style.display='none';
		vkl4D.style.display='none';
		closeFilterInfo ();
		}
		else vkl1D.style.display='none';
	break;
	case 2: 
		if (vkl2D.style.display=='none')
		{
		//vkl2.className="selectedButton";
		vkl1D.style.display='none';
		vkl2D.style.display='block';
		vkl3D.style.display='none';
		vkl4D.style.display='none';
		closeFilterInfo ();
		}
		else vkl2D.style.display='none';
	break;
	case 3: 
		if (vkl3D.style.display=='none')
		{
		//vkl3.className="selectedButton";
		vkl1D.style.display='none';
		vkl2D.style.display='none';
		vkl3D.style.display='block';
		vkl4D.style.display='none';
		closeFilterInfo ();
		}
		else vkl3D.style.display='none';
	break;
	case 4:
		if (vkl4D.style.display=='none')
		{
		//vkl4.className="selectedButton";
		vkl1D.style.display='none';
		vkl2D.style.display='none';
		vkl3D.style.display='none';
		vkl4D.style.display='block';
		closeFilterInfo ();
		}
		else vkl4D.style.display='none';
	break;
	default:
		vkl1D.style.display='none';
		vkl2D.style.display='none';
		vkl3D.style.display='none';
		vkl4D.style.display='none';
		divFilterDetails.style.display='none';
	break;
	}
}


//function ShowTab(DocType)
//{
//	var objTR;
//	var objTD;
//
//	for(var i=0;i<document.getElementById('tabs').children[0].children.length;i++)
//	{
//		objTR=document.getElementById('tabs').children[0].children[i];
//
//		for(var j=0;j<objTR.children.length;j++)
//		{
//			objTD=objTR.children[j];
//
//			for(var k=0;k<objTD.children.length;k++)
//			{
//					if (document.getElementById(objTD.children[k].id + "D")!=null)
//						document.getElementById(objTD.children[k].id + "D").style.display='none';
//
//				document.getElementById(objTD.children[k].id).className="Item";
//			}
//		}
//	}
//
//	event.srcElement.className ="CurItem";
//	document.getElementById(event.srcElement.id + "D").style.display='block';
//}

function ShowTabFilter(inx)
{
	for(var i=0;i<document.getElementById('tabsF').children.length;i++)
	{
		if(document.getElementById('tabsF').children(i).className =="CurItemH")
		{
			document.getElementById('tabsF').children(i).className ="ItemH";
			document.getElementById(document.getElementById('tabsF').children(i).id+"D").style.display='none';
		}
	}
	event.srcElement.className ="CurItemH";
	document.getElementById(event.srcElement.id+"D").style.display='block';
}


function PrintListClear()
{
	document.getElementById("vkl3D").style.display='none';
	document.getElementById("vkl3").className='Item';
	doSrvCmd('PrintListClear');
}


function Print()
{
	var cb;
	var checkedCol="";
	var r=document.getElementById("printColumns").rows;
	for(var i=0;i<r.length;i++)
	{
		cb=r[i].cells(0).all.tags("INPUT")[0];
		if (cb!=undefined)
		{
		if(cb.checked)
			checkedCol+=cb.id+",";
		}
	}
	checkedCol=checkedCol.substring(0,checkedCol.length-1);
	document.getElementById("vkl3D").style.display='none';
	document.getElementById("vkl3").className='Item';
	doSrvCmd('PrintList',checkedCol);
}


function MakeLC()
{
	var cb;
	var checkedCol="";
	var orderCol="";
	var r=document.getElementById("listColumns").rows;
	for(var i=0;i<r.length;i++)
	{
		cb=r[i].cells(0).all.tags("INPUT")[0];
		if(cb.checked)
			checkedCol+=cb.id+",";

		orderCol += cb.id+",";
	}

	checkedCol=checkedCol.substring(0,checkedCol.length-1);
	orderCol=orderCol.substring(0,orderCol.length-1);

	//alert(checkedCol);
	doSrvCmd('SaveCols',checkedCol,orderCol);
}


function tblMouseDown()
{
	if(event.srcElement.tagName=="TD")
		event.srcElement.dragDrop();
}


function fnCancelDefault()
{
	if (event.dataTransfer.effectAllowed!="uninitialized")
		if(event.dataTransfer.getData("Text").indexOf('tf;')==0)
			event.returnValue = false; 
}


function fnGetInfo()
{
	var row_to=event.srcElement.parentElement.rowIndex;
	var row_from = parseInt(event.dataTransfer.getData("Text").replace(/tf;/,""));
	listColumns.moveRow(row_from,row_to);
	//MakeLC();
}


function fnSetInfo()
{
	if(event.srcElement.tagName=="TD")
	{
		var td=event.srcElement;
		var tr=td.parentElement;
		event.dataTransfer.setData("Text","tf;"+tr.rowIndex);
		event.dataTransfer.effectAllowed = "move";
	}
}


function CloseDetails(id,suf)
{
	if (document.getElementById('div'+suf+id)==null) return;

	document.getElementById('div'+suf+id).innerHTML='';
	document.getElementById('div'+suf+id).style.display='none';
}


function ShowDetailsProduct(id)
{
	if (document.getElementById('div'+id)==null) return;
	document.getElementById('div'+id).style.display='block';
	document.getElementById('div'+id).style.zIndex='999';
	doSrvCmd('ShowDetailsProduct',id);
}


function ShowDetailsUsl(id)
{
	if (document.getElementById('divUsl'+id)==null) return;
	document.getElementById('divUsl'+id).style.display='block';
	document.getElementById('divUsl'+id).style.zIndex='999';
	doSrvCmd('ShowDetailsUsl',id);
}


function ShowItog(inx)
{
	doSrvCmd('ShowItog',inx);
}


function ExportExcel()
{
	ShowTab(3);		// убираем див
	if(document.getElementById('divSearch').innerHTML.length==0)
		alert('Выполните поиск перед экспортом данных');
	else
		doSrvCmd('ExportExcel');
}


function ShowFilterInfo()
{
	divFilterDetails.style.display='block'
	doSrvCmd('ShowFilterDetais');
}


function closeFilterInfo()
{
	divFilterDetails.style.display='none';
}


function printRegion(elementId)
{
	var windowUrl = 'print.aspx';
	Kesco.windowOpen(windowUrl, subReport, '_blank');
	subReport.moveTo(screen.availWidth/2-(w/2),screen.availHeight/2-(h/2));
}

//Групповое выделение
function CheckAll(inx)
{
	if (!document.getElementById("tblSearch")) return;

	var chks = document.getElementsByName("dlchk");
	var chkcol="";
	var unchkcol="";

	for (var i = 0; i<chks.length; i++)
	{
		chks.item(i).checked=(inx==1?"checked":"");
		if (chks.item(i).id=="chkAll") continue;
		if (inx==1)
		{
			chkcol += chks.item(i).id
			if (i<chks.length-1) chkcol += ","
		}
		else
		{
			unchkcol += chks.item(i).id
			if (i<chks.length-1) unchkcol += ","
		}
	}

	doSrvCmdAsync("CheckAllByPage",chkcol,unchkcol);
}
		</script>
	</HEAD>
	<body bgColor="#ffffff" MS_POSITIONING="GridLayout">
		<table style="BACKGROUND-COLOR: white; HEIGHT: 50px" onclick="ShowTab(0);" width="100%">
			<tr vAlign="middle" width="100%">
				<td style="TEXT-ALIGN: left; WIDTH: 100%; PADDING-RIGHT: 3px"><FONT class="reportName"><IMG alt="" src="/styles/reports.gif" align="absMiddle">&nbsp;Документы 
						реализации (ТТН, Акты
						выполненных работ, услуг)</FONT></td></tr></table>
		<table cellSpacing="0" cellPadding="0" width="100%" border="0">
			<tr>
				<td class="navi-panel mam-kvn-nav-left mam-kvn-nav-right" vAlign="middle" noWrap width="140" height="26">
					<A class="unSelectedButton1" id="vkl1" onmouseover="this.style.cursor ='hand';this.className ='selectedButton1';" onclick="ShowTab(1);" onmouseout="this.className ='unSelectedButton1'">Расширенный 
						фильтр</A></td>
				<td class=" navi-panel mam-kvn-nav-right" vAlign="middle" width="70" height="26"><A class="unSelectedButton1" id="vkl2" onmouseover="this.style.cursor ='hand';this.className ='selectedButton1';" onclick="ShowTab(2);" onmouseout="this.className ='unSelectedButton1';">Колонки</A></td>
				<td class="navi-panel mam-kvn-nav-right" vAlign="middle" width="70" height="26"><A class="unSelectedButton1" id="vkl3" onmouseover="this.style.cursor ='hand';this.className ='selectedButton1';" onclick="ShowTab(3);" onmouseout="this.className ='unSelectedButton1'">Сводки</A></td>
				<td class="navi-panel mam-kvn-nav-right" vAlign="middle" width="70" height="26"><A class="unSelectedButton1" id="vkl4" onmouseover="this.style.cursor ='hand';this.className ='selectedButton1';" onclick="ShowTab(4);" onmouseout="this.className ='unSelectedButton1'">Операции</A></td>
				<td>&nbsp;</td></tr></table>
		<table cellSpacing="0" cellPadding="0" width="100%" border="0">
			<tr id="tr1"><td id="td12" vAlign="top">
		<div id="vkl1D" style="Z-INDEX: 1000; BORDER-BOTTOM: black 1px solid; POSITION: absolute; BORDER-LEFT: black 1px solid; BACKGROUND-COLOR: #efefef; WIDTH: 680px; DISPLAY: none; HEIGHT: 500px; BORDER-TOP: black 1px solid; BORDER-RIGHT: black 1px solid; LEFT: 2px">
			<table style="WIDTH: 100%; HEIGHT: 100%">
				<tr height="5">
					<td align="center" width="30"><cc1:flag id="TypeFlag" runat="server"></cc1:flag></td>
					<td width="1%"><nobr>Тип документа:</nobr></td>
					<td width="95%"><cc1:doctype id="Type" width="375px" runat="server"></cc1:doctype></td>
				</tr>
				<tr height="5">
					<td align="center" width="30"><cc1:flag id="DocNameFlag" runat="server"></cc1:flag></td>
					<td width="1%"><nobr>Название документа:</nobr></td>
					<td><cc1:string id="DocName" width="375px" runat="server"></cc1:string></td>
				</tr>
				<tr height="5">
					<td align="center" width="30"><cc1:flag id="NumberFlag" runat="server"></cc1:flag></td>
					<td width="1%">Номер:</td>
					<td>
						<table cellSpacing="0" cellPadding="0" border="0">
							<tr>
								<td noWrap><cc1:list id="HowSearch" runat="server" Width="110"></cc1:list></td>
								<td><cc1:string id="Number" runat="server" Width="150"></cc1:string></td>
							</tr>
						</table>
					</td>
				</tr>
				<tr height="5">
					<td colSpan="3">
						<div class="HMnu1"><nobr id="tabsF"><a class="CurItemH" id="vklF1" onmouseover="this.style.cursor='hand';" onclick="ShowTabFilter(1);">&nbsp;Лица</a> <a class="ItemH" id="vklF2" onmouseover="this.style.cursor='hand';" onclick="ShowTabFilter(2);">
									&nbsp;Связи</a> <a class="ItemH" id="vklF3" onmouseover="this.style.cursor='hand';;" onclick="ShowTabFilter(3);">
									&nbsp;Транспотные узлы</a> <a class="ItemH" id="vklF4" onmouseover="this.style.cursor='hand';" onclick="ShowTabFilter(4);">
									&nbsp;Ресурсы</a> <a class="ItemH" id="vklF5" onmouseover="this.style.cursor='hand';" onclick="ShowTabFilter(5);">
									&nbsp;Сумма</a> <a class="ItemH" id="vklF6" onmouseover="this.style.cursor='hand';" onclick="ShowTabFilter(6);">
									&nbsp;Дополнительно</a> </nobr></div>
						<div id="vklF1D" style="WIDTH: 100%; HEIGHT: 100%"><br>
							<table cellSpacing="0" cellPadding="0" width="100%">
								<tr>
									<td vAlign="top" width="5"><cc1:flag id="ProdavetsFlag" runat="server"></cc1:flag></td>
									<td vAlign="top" width="1%">Продавец:</td>
									<td vAlign="top" width="45"><cc1:list id="ProdavetsIn" width="45px" runat="server"></cc1:list></td>
									<td><span id="ProdavetsData"><%RenderProdavetsData(Response.Output);%></span><cc1:person id="Prodavets" runat="server" Width="100%"></cc1:person></td></tr>
								<tr>
									<td vAlign="top" colSpan="4">
										<hr width="100%" SIZE="1">
									</td></tr>
								<tr>
									<td vAlign="top"><cc1:flag id="PokupatelFlag" runat="server"></cc1:flag></td>
									<td vAlign="top">Покупатель:</td>
									<td vAlign="top"><cc1:list id="PokupatelIn" width="45px" runat="server"></cc1:list></td>
									<td><span id="PokupatelData"><%RenderPokupatelData(Response.Output);%></span><cc1:person id="Pokupatel" runat="server" Width="100%"></cc1:person></td></tr>
								<tr>
									<td vAlign="top" colSpan="4">
										<hr width="100%" SIZE="1">
									</td></tr>
								<tr>
									<td vAlign="top"><cc1:flag id="GOFlag" runat="server"></cc1:flag></td>
									<td vAlign="top">Грузоотправитель:</td>
									<td vAlign="top"><cc1:list id="GOIn" width="45px" runat="server"></cc1:list></td>
									<td><span id="GOData"><%RenderGOData(Response.Output);%></span><cc1:person id="GO" runat="server" Width="100%"></cc1:person></td></tr>
								<tr>
									<td vAlign="top" colSpan="4">
										<hr width="100%" SIZE="1">
									</td></tr>
								<tr>
									<td vAlign="top"><cc1:flag id="GPFlag" runat="server"></cc1:flag></td>
									<td vAlign="top">Грузополучатель:</td>
									<td vAlign="top"><cc1:list id="GPIn" width="45px" runat="server"></cc1:list></td>
									<td><span id="GPData"><%RenderGPData(Response.Output);%></span><cc1:person id="GP" runat="server" Width="100%"></cc1:person></td></tr></table></div>
						<div id="vklF2D" style="WIDTH: 100%; DISPLAY: none"><br><i>Документы основания</i>
							<table width="100%">
								<tr>
									<td vAlign="top" width="5"><cc1:flag id="DogovorFlag" runat="server"></cc1:flag></td>
									<td vAlign="top" width="100">Договор:</td>
									<td vAlign="top" width="45"><cc1:list id="DogovorIn" width="45px" runat="server"></cc1:list></td>
									<td><span id="DogovorData"><%RenderDogovorData(Response.Output);%></span><cc1:doc id="Dogovor" runat="server" Width="100%"></cc1:doc></td></tr>
								<tr>
									<td vAlign="top"><cc1:flag id="PrilFlag" runat="server"></cc1:flag></td>
									<td vAlign="top">Приложение:</td>
									<td vAlign="top"><cc1:list id="PrilIn" width="45px" runat="server"></cc1:list></td>
									<td><span id="PrilData"><%RenderPrilData(Response.Output);%></span><cc1:doc id="Pril" runat="server" Width="100%"></cc1:doc></td></tr>
								<tr>
									<td vAlign="top"><cc1:flag id="OtherParentFlag" runat="server"></cc1:flag></td>
									<td vAlign="top">Другие:</td>
									<td vAlign="top"><cc1:list id="OtherParentIn" width="45px" runat="server"></cc1:list></td>
									<td><span id="OtherParentData"><%RenderOtherParentData(Response.Output);%></span><cc1:doc id="OtherParent" runat="server" Width="100%"></cc1:doc></td></tr></table>
							<hr width="100%" SIZE="1">
							<i>Документы вытекающие</i>
							<table width="100%">
								<tr>
									<td vAlign="top" width="5"><cc1:flag id="SchetFlag" runat="server"></cc1:flag></td>
									<td vAlign="top" noWrap width="100">Счет-фактура:</td>
									<td vAlign="top" width="45"><cc1:list id="SchetIn" width="45px" runat="server"></cc1:list></td>
									<td><span id="SchetData"><%RenderSchetData(Response.Output);%></span><cc1:doc id="Schet" runat="server" Width="100%"></cc1:doc></td></tr>
								<tr>
									<td vAlign="top"><cc1:flag id="InvoiceFlag" runat="server"></cc1:flag></td>
									<td vAlign="top">Инвойс:</td>
									<td vAlign="top"><cc1:list id="InvoiceIn" width="45px" runat="server"></cc1:list></td>
									<td><span id="InvoiceData"><%RenderInvoiceData(Response.Output);%></span><cc1:doc id="Invoice" runat="server" Width="100%"></cc1:doc></td></tr>
								<tr>
									<td vAlign="top"><cc1:flag id="OtherChildFlag" runat="server"></cc1:flag></td>
									<td vAlign="top">Другие:</td>
									<td vAlign="top"><cc1:list id="OtherChildIn" width="45px" runat="server"></cc1:list></td>
									<td><span id="OtherChildData"><%RenderOtherChildData(Response.Output);%></span><cc1:doc id="OtherChild" runat="server" Width="100%"></cc1:doc></td></tr></table></div>
						<div id="vklF3D" style="WIDTH: 100%; DISPLAY: none"><br>
							<table width="100%">
								<tr>
									<td vAlign="top" width="5"><cc1:flag id="GOWeselFlag" runat="server"></cc1:flag></td>
									<td vAlign="top" noWrap width="1%">Пункт отправления:</td>
									<td vAlign="top" width="45"><cc1:list id="GOWeselIn" width="45px" runat="server"></cc1:list></td>
									<td><span id="GOWeselData"><%RenderGOWeselData(Response.Output);%></span><cc1:select id="GOWesel" runat="server" Width="100%"></cc1:select></td></tr>
								<tr>
									<td vAlign="top"><cc1:flag id="GPWeselFlag" runat="server"></cc1:flag></td>
									<td vAlign="top" noWrap>Пункт назначения:</td>
									<td vAlign="top"><cc1:list id="GPWeselIn" width="45px" runat="server"></cc1:list></td>
									<td><span id="GPWeselData"><%RenderGPWeselData(Response.Output);%></span><cc1:select id="GPWesel" runat="server" Width="100%"></cc1:select></td></tr></table></div>
						<div id="vklF4D" style="WIDTH: 100%; DISPLAY: none"><br>
							<table width="100%">
								<tr>
									<td vAlign="top" width="5"><cc1:flag id="SkladFromFlag" runat="server"></cc1:flag></td>
									<td vAlign="top" noWrap width="1%">Склад отпр.:</td>
									<td vAlign="top" width="45"><cc1:list id="SkladFromIn" width="45px" runat="server"></cc1:list></td>
									<td><span id="SkladFromData"><%RenderSkladFromData(Response.Output);%></span><cc1:sklad id="SkladFrom" runat="server" Width="100%"></cc1:sklad></td></tr>
								<tr>
									<td vAlign="top" width="5"><cc1:flag id="SkladToFlag" runat="server"></cc1:flag></td>
									<td vAlign="top" noWrap width="1%">Склад пол.:</td>
									<td vAlign="top" width="45"><cc1:list id="SkladToIn" width="45px" runat="server"></cc1:list></td>
									<td><span id="SkladToData"><%RenderSkladToData(Response.Output);%></span><cc1:sklad id="SkladTo" runat="server" Width="100%"></cc1:sklad></td></tr>
								<tr>
									<td vAlign="top" width="5"><cc1:flag id="MrisSaleFlag" runat="server"></cc1:flag></td>
									<td vAlign="top" width="1%">Продукт:</td>
									<td vAlign="top" width="45"><cc1:list id="MrisSaleIn" width="45px" runat="server"></cc1:list></td>
									<td><span id="MrisSaleData"><%RenderMrisSaleData(Response.Output);%></span><cc1:resource id="MrisSale" runat="server" Width="100%"></cc1:resource></td></tr>
								<tr>
									<td vAlign="top"><cc1:flag id="KolMrisFlag" runat="server"></cc1:flag></td>
									<td vAlign="top">Количество:</td>
									<td></td>
									<td>
										<table cellSpacing="0" cellPadding="0">
											<tr>
												<td vAlign="top" noWrap>больше или равно</td>
												<td vAlign="top"><cc1:number id="KolMrisFrom" width="100px" runat="server"></cc1:number></td>
												<td vAlign="top" noWrap>и меньше или равно</td>
												<td vAlign="top"><cc1:number id="KolMrisTo" width="100px" runat="server"></cc1:number></td></tr></table></td></tr>
								<tr>
									<td colSpan="4">
										<hr width="100%" SIZE="1">
									</td></tr>
								<tr>
									<td vAlign="top"><cc1:flag id="FactUslFlag" runat="server"></cc1:flag></td>
									<td vAlign="top">Услуга:</td>
									<td vAlign="top"><cc1:list id="FactUslIn" width="45px" runat="server"></cc1:list></td>
									<td><span id="FactUslData"><%RenderFactUslData(Response.Output);%></span><cc1:resource id="FactUsl" runat="server" Width="100%"></cc1:resource></td></tr>
								<tr>
									<td vAlign="top"><cc1:flag id="KolFlag" runat="server"></cc1:flag></td>
									<td vAlign="top">Количество:</td>
									<td></td>
									<td>
										<table cellSpacing="0" cellPadding="0">
											<tr>
												<td vAlign="top" noWrap>больше или равно</td>
												<td vAlign="top"><cc1:number id="KolFrom" width="100px" runat="server"></cc1:number></td>
												<td vAlign="top" noWrap>и меньше или равно</td>
												<td vAlign="top"><cc1:number id="KolTo" width="100px" runat="server"></cc1:number></td></tr></table></td></tr></table></div>
						<div id="vklF5D" style="WIDTH: 100%; DISPLAY: none"><br>
							<table cellSpacing="0" cellPadding="0">
								<tr>
									<td vAlign="top"><cc1:flag id="CurFlag" runat="server"></cc1:flag></td>
									<td vAlign="top" noWrap>В валюте:</td>
									<td vAlign="top" width="1%"><cc1:list id="CurIn" width="45px" runat="server"></cc1:list></td>
									<td vAlign="top" width="95%" colSpan="3"><cc1:list id="Cur" width="150px" runat="server"></cc1:list></td></tr>
								<tr>
									<td colSpan="6">
										<hr width="100%" SIZE="1">
									</td></tr>
								<tr>
									<td vAlign="top"><cc1:flag id="SumMrisFlag" runat="server"></cc1:flag></td>
									<td vAlign="top">Продуктов:</td>
									<td vAlign="top" noWrap>больше или равна</td>
									<td vAlign="top"><cc1:number id="SumMrisFrom" width="100px" runat="server"></cc1:number></td>
									<td vAlign="top" noWrap>и меньше или равна</td>
									<td vAlign="top"><cc1:number id="SumMrisTo" width="100px" runat="server"></cc1:number></td></tr>
								<tr>
									<td colSpan="6">
										<hr width="100%" SIZE="1">
									</td></tr>
								<tr>
									<td vAlign="top"><cc1:flag id="SumFlag" runat="server"></cc1:flag></td>
									<td vAlign="top">Услуг:</td>
									<td vAlign="top" noWrap>больше или равна</td>
									<td vAlign="top"><cc1:number id="SumFrom" width="100px" runat="server"></cc1:number></td>
									<td vAlign="top" noWrap>и меньше или равна</td>
									<td vAlign="top"><cc1:number id="SumTo" width="100px" runat="server"></cc1:number></td></tr></table></div>
						<div id="vklF6D" style="WIDTH: 100%; DISPLAY: none"><br>
							<table width="100%">
								<tr>
									<td colSpan="2"><i>Подписи</i> </td></tr>
								<tr>
									<td vAlign="top" width="5"><cc1:flag id="Sign0Flag" runat="server"></cc1:flag></td>
									<td vAlign="top" noWrap width="1%">документ подписан/не подписан:</td>
									<td vAlign="top"><cc1:flag id="Sign0" runat="server"></cc1:flag></td></tr>
								<tr>
									<td vAlign="top" width="5"><cc1:flag id="SignMeFlag" runat="server"></cc1:flag></td>
									<td vAlign="top" noWrap>документ мной подписан/не подписан:</td>
									<td vAlign="top"><cc1:flag id="SignMe" runat="server"></cc1:flag></td></tr>
								<tr>
									<td vAlign="top" width="5"><cc1:flag id="SignEmlFlag" runat="server"></cc1:flag></td>
									<td vAlign="top" noWrap>документ подписан сотрудником:</td>
									<td><cc1:employee id="SignEml" width="100%" runat="server"></cc1:employee></td></tr>
								<tr>
									<td vAlign="top" width="5"><cc1:flag id="SignNoEmlFlag" runat="server"></cc1:flag></td>
									<td vAlign="top" noWrap>документ не подписан сотрудником:</td>
									<td><cc1:employee id="SignNoEml" width="100%" runat="server"></cc1:employee></td></tr>
								<tr>
									<td vAlign="top" width="5"><cc1:flag id="Sign1Flag" runat="server"></cc1:flag></td>
									<td vAlign="top" noWrap>документ выполнен/не выполнен:</td>
									<td vAlign="top"><cc1:flag id="Sign1" runat="server"></cc1:flag></td></tr>
								<tr>
									<td colSpan="3"><hr width="100%" SIZE="1"></td></tr>
								<tr>
									<td colSpan="2"><i>Хранение данных</i> </td></tr>
								<tr>
									<td vAlign="top" width="5"><cc1:flag id="EFFlag" runat="server"></cc1:flag></td>
									<td vAlign="top" noWrap>документ имеет/не имеет эл.форму:</td>
									<td vAlign="top"><cc1:flag id="EF" runat="server"></cc1:flag></td></tr>
								<tr>
									<td vAlign="top" width="5"><cc1:flag id="ImgDocFlag" runat="server"></cc1:flag></td>
									<td vAlign="top" noWrap>документ имеет/не имеет изображение:</td>
									<td vAlign="top"><cc1:flag id="ImgDoc" runat="server"></cc1:flag></td></tr>
								<tr>
									<td colSpan="3"><hr width="100%" SIZE="1"></td></tr>
								<tr>
									<td colSpan="2"><i>Фин. операции</i> </td></tr>
								<tr>
									<td vAlign="top" width="5"><cc1:flag id="FOFlag" runat="server"></cc1:flag></td>
									<td vAlign="top" noWrap>документ имеет/не имеет фин. операции:</td>
									<td vAlign="top"><cc1:flag id="FO" runat="server"></cc1:flag></td></tr>
							</table></div></td></tr>
				<tr>
					<td colSpan="3"></td></tr>
				<tr class="gridHeader" style="HEIGHT: 5px">
					<td align="right" colSpan="3"><nobr><A onclick="SetDefaultStyle(1,'vkl1',0);" href="#"><IMG src="/styles/delete.gif" border="0"><nobr>Очистить
									фильтр</nobr></A>&nbsp; <A onclick="SetDefaultStyle(1,'vkl1',1);" href="#"><IMG src="/styles/filterApply.gif" border="0">Применить 
								фильтр</A>
						</nobr></td></tr></table></div></TD></TR><tr id="tr2"><td id="td22" vAlign="top">
				<div id="vkl2D" style="Z-INDEX: 1000; BORDER-BOTTOM: black 1px solid; POSITION: absolute; BORDER-LEFT: black 1px solid; BACKGROUND-COLOR: #efefef; WIDTH: 400px; DISPLAY: none; HEIGHT: 300px; BORDER-TOP: black 1px solid; BORDER-RIGHT: black 1px solid; LEFT: 152px">
					<table height="100%" cellSpacing="0" cellPadding="0" width="100%">
						<TR>
							<td id="GridColumns" colSpan="2"><% RenderListColums(Response.Output); %>
							</td></TR>
						<tr class="gridHeader" style="HEIGHT: 5px">
							<td align="right" colSpan="2"><A onclick="SetDefaultStyle(2,'vkl2');" href="#"><IMG src="/styles/OK.gif" border="0">&nbsp;Применить</A>
							</td></tr></table></div></td></tr><tr id="tr3"><td id="td32" vAlign="top">
				<div id="vkl3D" style="Z-INDEX: 1000; BORDER-BOTTOM: black 1px solid; POSITION: absolute; BORDER-LEFT: black 1px solid; BACKGROUND-COLOR: #efefef; WIDTH: 400px; DISPLAY: none; HEIGHT: 50px; BORDER-TOP: black 1px solid; BORDER-RIGHT: black 1px solid; LEFT: 305px">
					<table height="100%" cellSpacing="0" cellPadding="0" width="100%">
						<tr>
							<td colSpan="2" noWrap><br><A onclick="ShowItog(1);return false;" href="#"><IMG src="/styles/calc.gif" border="0"> Количественный анализ продаж по номенклатуре</A></td>
						</tr>
						<tr>
							<td colSpan="2" noWrap><A onclick="ShowItog(2);return false;" href="#"><IMG src="/styles/calc.gif" border="0"> Количественный анализ продаж по конрагентам</A></td>
						</tr>
						<tr>
							<td colSpan="2" noWrap><A onclick="ShowItog(3);return false;" href="#"><IMG src="/styles/calc.gif" border="0"> Количественный анализ продаж по конрагентам и номенклатуре</A></td>
						</tr>
						<tr>
							<td colSpan="2" noWrap><A onclick="ShowItog(4);return false;" href="#"><IMG src="/styles/calc.gif" border="0"> Количественный анализ продаж по договорам</A></td>
						</tr>
						<tr>
							<td colSpan="2" noWrap><A onclick="ShowItog(5);return false;" href="#"><IMG src="/styles/calc.gif" border="0"> Количественный анализ продаж по договорам и гп</A></td>
						</tr>
						<tr>
							<td colSpan="2"><hr size="1" width="100%"></td>
						</tr>
						<tr>
							<td colSpan="2" noWrap><A onclick="ShowItog(6);return false;" href="#"><IMG src="/styles/calc.gif" border="0"> Суммовой анализ продаж по номенклатуре</A></td>
						</tr>
						<tr>
							<td colSpan="2" noWrap><A onclick="ShowItog(7);return false;" href="#"><IMG src="/styles/calc.gif" border="0"> Суммовой анализ продаж по контрагентам</A></td>
						</tr>
						<tr>
							<td colSpan="2" noWrap><A onclick="ShowItog(8);return false;" href="#"><IMG src="/styles/calc.gif" border="0"> Суммовой анализ продаж по контрагентам и номенклатуре</A></td>
						</tr>
						<tr>
							<td colSpan="2"><hr size="1" width="100%"></td>
						</tr>
						<tr>
							<td colSpan="2">
								<A onclick="ShowItog(9);return false;" href="#">
									<IMG src="/styles/calc.gif" border="0"> Реестр транспортных расходов
									<br><font style="FONT-STYLE: italic; FONT-SIZE: 7pt">(перевыставленных от поставщиков услуг)</font>
								</A>
							</td>
						</tr>
						<tr>
							<td colSpan="2">
								<A onclick="ShowItog(10);return false;" href="#">
									<IMG src="/styles/calc.gif" border="0"> Расширенный реестр транспортных расходов
									<br><font style="FONT-STYLE: italic; FONT-SIZE: 7pt">(перевыставленных от поставщиков услуг)</font>
								</A>
							</td>
						</tr>
						<!--tr>
							<td colSpan="2"><hr size="1" width="100%"></td>
						</tr>
						<tr>
							<td colSpan="2" noWrap><A onclick="ExportExcel();return false;" href="#"><IMG src="/styles/calc.gif" border="0"> Экспорт данных в Excel</A></td>
						</tr-->
						<tr>
							<td colSpan="2">&nbsp;</td>
						</tr>

					</table></div></td></tr><tr id="tr4" style="padding-bottom:3px;"><td id="td42" vAlign="top">
				<div id="vkl4D" style="Z-INDEX: 1000; BORDER-BOTTOM: black 1px solid; POSITION: absolute; BORDER-LEFT: black 1px solid; BACKGROUND-COLOR: #efefef; WIDTH: 300px; DISPLAY: none; HEIGHT: 150px; BORDER-TOP: black 1px solid; BORDER-RIGHT: black 1px solid; LEFT: 457px">
					<table height="100%" cellSpacing="0" cellPadding="0" width="100%">
						<tr vAlign="top">
							<td id="PrintList" colSpan="2">
								<% RenderPrintColums(Response.Output); %>
							</td></tr>
						<tr vAlign="top">
							<td colSpan="2">
								<% RenderLinkNewDoc(Response.Output); %>
							</td></tr></table></div>
				<table style="PADDING-BOTTOM: 3px" class="navi-panel" onclick="ShowTab(0);" cellSpacing="0" cellPadding="0" width="100%" border="0">
					<tr>
						<td align="left" width="50%">
							<table cellSpacing="0" cellPadding="0">
								<tr>
									<td>
										<table>
											<tr vAlign="middle">
												<td>По коду документа:</td>
												<td><cc1:string id="idDoc" width="100px" runat="server"></cc1:string></td>
												<td><A onclick="MakeLC();" href="#" class="lnk-btn">Искать</A></td></tr></table></td></tr>
								<tr>
									<td>
										<table>
											<tr height="5">
												<td id="dateCaption" width="1%">Период:</td>
												<td id="dateCell">
													<table cellSpacing="0" cellPadding="0" width="100%">
														<tr>
															<td noWrap><cc1:select id="periodType" runat="server" Width="110"></cc1:select></td>
															<td><input id="datePrev" onclick="doSrvCmd('prev');" type="button" value="<<" name="datePrev" runat="server"></td>
															<td id="labelS" align="right">с</td>
															<td id="DocDateBlock"><cc1:date id="DateFrom" runat="server" Width="100%"></cc1:date></td>
															<td id="labelPo" align="right">по</td>
															<td><cc1:date id="DateTo" runat="server" Width="100%"></cc1:date></td>
															<td align="left"><input id="dateNext" onclick="doSrvCmd('next');" type="button" value=">>" name="dateNext" runat="server"></td>
															<td width="100%"></td></tr></table></td></tr></table></td></tr>
								<tr>
									<td style="PADDING-TOP: 10px" colSpan="2">
										<table cellSpacing="0" cellPadding="0">
											<tr>
												<td><input class="DisabledButton" id="imgFirst" onmouseover="OnPageNavMouseOver();" title="первая страница" onclick="if(src.indexOf('Active')!=-1) doSrvCmd('NavFirst');" onmouseout="OnPageNavMouseOut();" type="image" src="/STYLES/PageFirst.gif"></td>
												<td><input class="DisabledButton" id="imgPrev" onmouseover="OnPageNavMouseOver();" title="предыдущая страница" onclick="if(src.indexOf('Active')!=-1) doSrvCmd('NavPrev');" onmouseout="OnPageNavMouseOut();" type="image" src="/STYLES/PagePrev.gif"></td>
												<td><cc1:number id="PageNum" width="50px" runat="server" MinValue="1" MinScale="0" MaxScale="0"></cc1:number></td>
												<td>из</td>
												<td><cc1:number id="PageCount" width="50px" runat="server" MinValue="0" MinScale="0" MaxScale="0" ReadOnly="true"></cc1:number>&nbsp;стр.</td>
												<td><input class="DisabledButton" id="imgNext" onmouseover="OnPageNavMouseOver();" title="следующая страница" onclick="if(src.indexOf('Active')!=-1) doSrvCmd('NavNext');" onmouseout="OnPageNavMouseOut();" type="image" src="/STYLES/PageNext.gif"></td>
												<td><input class="DisabledButton" id="imgLast" onmouseover="OnPageNavMouseOver();" title="последняя страница" onclick="if(src.indexOf('Active')!=-1) doSrvCmd('NavLast');" onmouseout="OnPageNavMouseOut();" type="image" src="/STYLES/PageLast.gif"></td>
												<td>записей на странице</td>
												<td><cc1:number id="ItemsPerPage" width="50px" runat="server" MinValue="1" MinScale="0" MaxScale="0" MaxValue="50"></cc1:number></td>
												<td>&nbsp;</td>
												<td align="right" colSpan="9"></td></tr></table></td></tr></table></td>
						<td width="50%"></td></tr></table></td></tr><tr><td vAlign="top" colSpan="2">
				<div id="divSearch" style="BACKGROUND-COLOR: white; WIDTH: 100%; HEIGHT: 75%; OVERFLOW: auto"></div></td></tr>
		</TABLE>
		<div class="div" id="divFilterDetails" style="POSITION: absolute; TOP: 185px; LEFT: 0px" onclick="closeFilterInfo()"></div>
		<div id="printContent"></div>
	</body>
</HTML>
