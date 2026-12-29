<%@ Register TagPrefix="V4" Namespace="Kesco.Lib.Web.DataObjectModel.Web.V4" Assembly="DataObjectModel" %>
<%@ Page language="c#" Codebehind="NakladnayaSigned.aspx.cs" AutoEventWireup="True" Inherits="Trade.NakladnayaSigned" %>
<%@ Register TagPrefix="cc1" Namespace="Kesco.Lib.Web.DataObjectModel.Web.V3" Assembly="DataObjectModel" %>
<HTML>
	<HEAD>
		<title><%RenderTitle(Response.Output);%></title>
		<style type=text/css>
			.HG { BACKGROUND-COLOR: gainsboro; }
		</style>
	</HEAD>
	<body>
		<%RenderSigns(Response.Output);%>
		<%RenderHeader(Response.Output);%>
		<br>
		<div id="divData"><%RenderData(Response.Output);%></div>
		<!--Постраничный переход -->
		<div ID="divPager">
			<table id="tblPager" width="100%">
				<tr>
					<td nowrap>
						<V4:PagingBar id="Pager" runat="server"></V4:PagingBar>
					</td>
				</tr>
			</table>
		</div>
		<%RenderMenu(Response.Output);%>
		<%RenderClientCode(Response.Output);%>
	</body>
</HTML>
