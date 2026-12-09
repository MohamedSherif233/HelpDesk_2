<%@ Page Title="" Language="C#" MasterPageFile="~/HDAdmin.Master" AutoEventWireup="true" CodeBehind="KPIsReport.aspx.cs" Inherits="HelpDesk_v3.KPIsReport" %>

<%@ Register Src="~/UserControl/KPIsReportUC.ascx" TagPrefix="uc1" TagName="KPIsReportUC" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="server">
    <uc1:KPIsReportUC runat="server" id="KPIsReportUC" />
</asp:Content>
