<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="DialogCostRecalc.aspx.cs" Inherits="Trade.DialogCostRecalc" %>

<!DOCTYPE html>

<HTML XMLNS:KESCO>
	<HEAD>
		<title>Выбор вида расчета</title>
		<LINK href="/STYLES/styles.css" type=text/css rel=stylesheet>

        <script src='/styles/js/jquery-1.12.4.min.js?v=<%=styles_cache%>' type='text/javascript'></script>
        <script src='/styles/json2.js?v=<%=styles_cache%>' type='text/javascript'></script>
        <script src='/styles/js/jquery.cookie.js?v=<%=styles_cache%>' type='text/javascript'></script>
        <script src='/styles/js/Kesco.js?v=<%=styles_cache%>' type='text/javascript'></script>

        <script>
            <%RenderLocationInfo(Response.Output);%>
        </script>

	</HEAD>
	<body MS_POSITIONING="GridLayout">
		<table  width="100%" height="100%">
			<tr>
				<td colspan="2" height=5px>
					&nbsp;
				</td>
			</tr>
			<tr>
				<td valign="middle" align="center" width="20px">
					<img src="/styles/Information.gif" >
				</td>
				<td align="center">
					&nbsp;Вы указали цену с НДС ?
				</td>
			</tr>		
			<tr>
				<td colspan="2" height=5px>
					&nbsp;
				</td>
			</tr>	
			<tr>
				<td colspan="2" align="center" nowrap>
					<input id="btnYes" name="btnYes" tabindex=2 type="button" value="Да" style="WIDTH:75px" onkeydown="SetFocusBtn(this);" onclick="cmd(1);"> 
					<input id="btnNo" name="btnNo" tabindex=1 type="button" value="Нет" style="WIDTH:75px" onkeydown="SetFocusBtn(this);" onclick="cmd(0);">
				</td>
			</tr>
		</table>
		<script language="javascript">
<!--

    function SetFocusBtn(x) {

        if (x.name == "btnNo" && event.keyCode == 37)
            btnYes.focus();
        else if (x.name == "btnYes" && event.keyCode == 39)
            btnNo.focus();


    }
    //if(document.getElementById("btnNo")) document.getElementById("btnNo").focus();
    function cmd(x) {
        window.returnValue = x;
        var version = parseFloat(navigator.appVersion.split('MSIE')[1]);
        if (version < 7)
            window.opener = this;
        else
            window.open('', '_parent', '');

        window.close();

    }

//-->
		</script>

	</body>
</HTML>
