<%@ Page Title="" Language="C#" MasterPageFile="~/HelpDesk.Master" AutoEventWireup="true" CodeBehind="Dashboard.aspx.cs" Inherits="HelpDesk_v3.Dashboard" %>

<%@ Register Src="~/UserControl/DashboardUC.ascx" TagPrefix="uc1" TagName="DashboardUC" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="server">
    <uc1:DashboardUC runat="server" ID="DashboardUC" />
</asp:Content>