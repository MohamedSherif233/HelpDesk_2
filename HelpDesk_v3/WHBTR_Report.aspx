<%@ Page Title="" Language="C#" MasterPageFile="~/HDAdmin.Master" AutoEventWireup="true" CodeBehind="WHBTR_Report.aspx.cs" Inherits="HelpDesk_v3.WHBTR_Report" %>

<%@ Register Src="~/UserControl/WHBTR_ReportUC.ascx" TagPrefix="uc1" TagName="WHBTR_ReportUC" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="server">
    <uc1:WHBTR_ReportUC runat="server" id="WHBTR_ReportUC" />
</asp:Content>
