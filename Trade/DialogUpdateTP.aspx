<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="DialogUpdateTP.aspx.cs" Inherits="Trade.DialogUpdateTP" %>

<!DOCTYPE html>

<HTML XMLNS:KESCO>
	<HEAD>
		<title>Выбор действия с табличной частью</title>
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
					Грузоотправитель, грузополучатель, а также транспортные узлы, связанные с отправками в табличной части<br>
					отличаются от соответствующих полей документа.<br>
					Нажмите:<br>
					"<b>Обновить</b>" - для изменения табличной части (позиции с неподходящими отправками будут удалены);<br>
					"<b>Игнорировать</b>" - для сохранения табличной части в том виде, как она есть;<br>
					"<b>Отмена</b>" - для отмены сохранения документа;<br>
				</td>
			</tr>
			<tr>
				<td colspan="2">
					<hr size="1" width="100%">
				</td>
			</tr>
			<tr>
				<td colspan="2" align="center">
					<input type="button" value="Обновить" style="WIDTH:75px" onclick="cmd('update');"/>
					<input type="button" value="Игнорировать" style="WIDTH:100px" onclick="cmd('ignore');"/>
					<input type="button" value="Отмена" style="WIDTH:75px" onclick="cmd('');"/>
				</td>
			</tr>
		</table>
		<script language="javascript">
window.opener = this;
function cmd( x )
{
	window.returnValue = x;
	var version = parseFloat( navigator.appVersion.split( 'MSIE' )[1] );
	if( version < 7 )
		window.opener = this;
	else
		Kesco.windowOpen( '', '_parent', '' );

	window.close();
}
		</script>
	</body>
</HTML>
