<%@ Page Title="" Language="C#" MasterPageFile="~/HDAdmin.Master" AutoEventWireup="true" CodeBehind="KPI_List.aspx.cs" Inherits="HelpDesk_v3.KPI_List" %>

<%@ Register Src="~/UserControl/KPIsListUC.ascx" TagPrefix="uc1" TagName="KPIsListUC" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="server">
    <uc1:KPIsListUC runat="server" id="KPIsListUC" />
</asp:Content>
