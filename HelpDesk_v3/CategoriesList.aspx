<%@ Page Title="" Language="C#" MasterPageFile="~/HelpDesk.Master" AutoEventWireup="true" CodeBehind="CategoriesList.aspx.cs" Inherits="HelpDesk_v3.CategoriesList" %>

<%@ Register Src="~/UserControl/CategoriesListUC.ascx" TagPrefix="uc1" TagName="CategoriesListUC" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="server">
    <uc1:CategoriesListUC runat="server" ID="CategoriesListUC" />
</asp:Content>