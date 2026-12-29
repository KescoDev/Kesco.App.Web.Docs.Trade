<!DOCTYPE HTML PUBLIC "-//W3C//DTD HTML 4.0 Transitional//EN" >
<HTML>
	<HEAD>
		<title>Сводная информация</title>
		<meta content="Microsoft Visual Studio .NET 7.1" name="GENERATOR">
		<meta content="C#" name="CODE_LANGUAGE">
		<meta content="JavaScript" name="vs_defaultClientScript">
		<meta content="http://schemas.microsoft.com/intellisense/ie5" name="vs_targetSchema">
		<LINK href="/STYLES/styles.css" type="text/css" rel="stylesheet">
	</HEAD>
	<body onbeforeprint="DisplayToolBar(0);" onafterprint="DisplayToolBar(1);" bgColor="#ffffff" style="FONT-SIZE: 8pt; FONT-FAMILY: Verdana" MS_POSITIONING="GridLayout" LEFTMARGIN="0" TOPMARGIN="0" RIGHTMARGIN="0" BOTTOMMARGIN="0">
		<table bgColor="#ffffff" height="100%" width="100%" cellpadding="0" cellspacing="0">
			<tr height="5">
				<td>
					<table cellSpacing="0" cellPadding="0" width="100%" id="tblToolBar">
						<tr class="menu">
							<td width="80" height="26">
								<A class="unSelectedButton" id="btPreview" onmouseover="this.style.cursor ='hand';this.className ='selectedButton'" onmouseout="this.className ='unSelectedButton'" onclick="printPreview();">&nbsp;<IMG src="/styles/search.gif" align="absMiddle">&nbsp;Просмотр</A>
							</td>
							<td width="80" height="26">
								<A class="unSelectedButton" id="btPrint" onmouseover="this.style.cursor ='hand';this.className ='selectedButton'" onmouseout="this.className ='unSelectedButton'" onclick="window.print();">&nbsp;<IMG src="/styles/print.gif" align="absMiddle">&nbsp;Печать</A>
							</td>
							<td>&nbsp;</td>
						</tr>
					</table>
					<table cellSpacing="0" cellPadding="0" width="100%" bgcolor="#ffffff">
						<tr><td>&nbsp;</td></tr>
						<tr valign="top">
							<td style="PADDING-RIGHT: 3px; TEXT-ALIGN: left"><FONT class="reportName"><span id="rptHeader" style="WIDTH:100%"></span></FONT></td>
						</tr>
					</table>
					<br>
				</td>
			</tr>
			<tr valign="top" style="PADDING-RIGHT: 5px; PADDING-LEFT: 5px">
				<td>
					<div id="filterContent"></div>
					<p></p>
				</td>
			</tr>
			<tr height="100%" valign="top">
				<td>
					<div id="prnContent" style="MARGIN-LEFT: 5px; OVERFLOW: auto; MARGIN-RIGHT: 5px; HEIGHT: 100%"></div>
				</td>
			</tr>
		</table>
		<script language="javascript">
<!--
document.getElementById("rptHeader").innerHTML=opener.window.document.rptHeader + ' на ' + getCurTime();
document.getElementById("filterContent").innerHTML=opener.window.document.filterContent; 
document.getElementById("prnContent").innerHTML=opener.window.document.prnContent;
getCurTime();

function printPreview(){
	var browserStub = '<OBJECT ID="webBrowser" WIDTH=0 HEIGHT=0 CLASSID="CLSID:8856F961-340A-11D0-A96B-00C04FD705A2"></OBJECT>';
	document.body.insertAdjacentHTML('beforeEnd', browserStub); 
	webBrowser.ExecWB(7, 1);
	webBrowser.outerHTML = '';
}

function getCurTime()
{
	var d=new Date();
	return d.toLocaleString();
}

function DisplayToolBar(x)
{
	if (x==1)
	{
		document.getElementById("tblToolBar").style.display='block';
		document.getElementById("prnContent").style.height='100%';
		document.getElementById("prnContent").style.overflow='auto';
	}
	else
	{
		document.getElementById("tblToolBar").style.display='none';
		document.getElementById("prnContent").style.height='';
		document.getElementById("prnContent").style.width='100%';
		document.getElementById("prnContent").style.overflow='visible';
	}
}

//-->
		</script>
	</body>
</HTML>
