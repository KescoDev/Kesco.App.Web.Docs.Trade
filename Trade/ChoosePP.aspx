<%@ Page language="c#" Codebehind="ChoosePP.aspx.cs" AutoEventWireup="True" Inherits="Trade.ChoosePP" %>
<%@ Register TagPrefix="cc1" Namespace="Kesco.Lib.Web.DataObjectModel.Web.V3" Assembly="DataObjectModel" %>
<!DOCTYPE HTML PUBLIC "-//W3C//DTD HTML 4.0 Transitional//EN" >

<html>
	<head>
		<title>Выбор платежных документов</title>
	</head>
	<body MS_POSITIONING="GridLayout">
		<table>
			<tr>
				<td valign="top" nowrap>
					<a title="показать/скрыть установленный фильтр" href="#" onclick="doSrvCmd('ShowFilter');"><img src='/styles/FilterApply.gif' border="0"></a>
					<a title="обновить список" href="#" onclick="doSrvCmdAsync('RefreshGrid');"><img src='/styles/Refresh.gif' border="0"></a>
				</td>
				<td><span id="spFilter"></span></td>
			</tr>
		</table>
		<div style="width:100%; height:400px; overflow:auto;" id="divDG">
			<%RenderDataGrid(Response.Output);%>
		</div>
		<input type="button" style="BACKGROUND: url(/Styles/ok.gif) buttonface no-repeat left center; HEIGHT: 25px" id="btAccept" value=" Выбрать" onclick="if(document.activeElement==this) doSrvCmd('Accept');">
		<input type="button" style="BACKGROUND: url(/Styles/cancel.gif) buttonface no-repeat left center; HEIGHT: 25px" id="btDelete" value="  Отмена" onclick="if(document.activeElement==this) window.close();">
<!--
		<div id="divCheckItems">
			<%RenderCheckItems(Response.Output);%>
		</div>
		-->
	</body>
	<script language="javascript">
<!--
var SelectedItem;
var SelectedX, SelectedY;
var MouseX, MouseY;
var zinx=1000;

function Move(ClickedItem)
{
zinx++;
SelectedItem = ClickedItem;
SelectedItem.style.zIndex=zinx;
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
//-->
	</script>

</html>
