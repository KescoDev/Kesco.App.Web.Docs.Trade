<%@ Register TagPrefix="cc1" Namespace="Kesco.Lib.Web.DataObjectModel.Web.V3" Assembly="DataObjectModel" %>
<%@ Page language="c#" Codebehind="GTD.aspx.cs" AutoEventWireup="True" Inherits="Trade.GTD" %>

<HTML>
	<HEAD>
		<title><%RenderTitle(Response.Output);%></title>
	</HEAD>
	<body>
		<%RenderSigns(Response.Output);%>
		<%RenderHeader(Response.Output);%>

		<table cellspacing="0" cellpadding="0" border="0" width="100%">
			<%RenderDocNumDateNameRows(Response.Output, 1);%>
			<tr><td colspan="2"><hr size="1" width="100%"></td></tr>
		</table>
        <%StartRenderVariablePart(Response.Output, 100, 0, 60);%>
		<%RenderMenu(Response.Output);%>
		<%RenderMessages(Response.Output);%>
		<%RenderClientCode(Response.Output);%>
	</body>
</HTML>
