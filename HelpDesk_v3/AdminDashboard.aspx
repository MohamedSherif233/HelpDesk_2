<%@ Page Title="" Language="C#" MasterPageFile="~/HDAdmin.Master" AutoEventWireup="true" CodeBehind="AdminDashboard.aspx.cs" Inherits="HelpDesk_v3.AdminDashboard" %>

<%@ Register Src="~/UserControl/AdminDashboardUC.ascx" TagPrefix="uc1" TagName="AdminDashboardUC" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="server">
    <uc1:AdminDashboardUC runat="server" ID="AdminDashboardUC" />
</asp:Content>