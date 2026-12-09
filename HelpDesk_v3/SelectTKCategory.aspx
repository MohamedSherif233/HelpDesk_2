<%@ Page Title="" Language="C#" MasterPageFile="~/HDAdmin.Master" AutoEventWireup="true" CodeBehind="SelectTKCategory.aspx.cs" Inherits="HelpDesk_v3.SelectTKCategory" %>

<%@ Register Src="~/UserControl/SelectTKCategoryUC.ascx" TagPrefix="uc1" TagName="SelectTKCategoryUC" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="server">
    <uc1:SelectTKCategoryUC runat="server" ID="SelectTKCategoryUC" />
</asp:Content>
