<%@ Page Title="" Language="C#" MasterPageFile="~/HDAdmin.Master" AutoEventWireup="true" CodeBehind="CategorieList.aspx.cs" Inherits="HelpDesk_v3.CategorieList" %>

<%@ Register Src="~/UserControl/CategoriesListUC.ascx" TagPrefix="uc1" TagName="CategoriesListUC" %>



<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="server">
    <uc1:CategoriesListUC runat="server" ID="CategoriesListUC" />
</asp:Content>
