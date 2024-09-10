<%@ Page Title="" Language="C#" MasterPageFile="~/Admin.Master" AutoEventWireup="true" CodeBehind="Categories.aspx.cs" Inherits="HelpDesk_v1.Categories" %>

<%@ Register Src="~/UserControl/CategoriesUserControl.ascx" TagPrefix="uc1" TagName="CategoriesUserControl" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">

    <uc1:CategoriesUserControl runat="server" id="CategoriesUserControl" />
</asp:Content>
