<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="DialogRecalc.aspx.cs" Inherits="Trade.DialogRecalc" %>

<!DOCTYPE html>

<HTML XMLNS:KESCO>
	<HEAD>
		<title>Выбор типа перерасчета</title>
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
		<table>
			<tr>
				<td valign="middle" align="center">
					<img src="/styles/Attention.gif">
				</td>
				<td>
					Нажмите:<br>
					"<b>ОК</b>" - для изменения и пересчета связанных
					значений;<br>
					"<b>Пересчет</b>" - для обратного пересчета данного значения;<br>
					"<b>Отмена</b>" - для отмены внесенных изменений;<br>
					"<b>Изменить</b>" - для принудительного изменения значения
					без пересчета.
				</td>
			</tr>
			<tr>
				<td colspan="2">
					<hr size="1" width="100%">
				</td>
			</tr>
			<tr>
				<td colspan="2" align="center">
					<input type="button" value="Ok" style="WIDTH:75px" onclick="cmd(0);"> <input type="button" value="Пересчет" style="WIDTH:75px" onclick="cmd(1);">
					<input type="button" value="Отмена" style="WIDTH:75px" onclick="cmd(2);"> <input type="button" value="Изменить" style="WIDTH:75px" onclick="cmd(3);">
				</td>
			</tr>
		</table>
		<script language="javascript">
<!--
    window.opener = this;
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
