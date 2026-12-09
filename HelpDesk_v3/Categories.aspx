<%@ Page Title="" Language="C#" MasterPageFile="~/HDAdmin.Master" AutoEventWireup="true" CodeBehind="Categories.aspx.cs" Inherits="HelpDesk_v3.Categories" %>

<%@ Register Src="~/UserControl/CategoriesUC.ascx" TagPrefix="uc1" TagName="CategoriesUC" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="server">
    <uc1:CategoriesUC runat="server" ID="CategoriesUC" />
</asp:Content>