<%@ Page Title="" Language="C#" MasterPageFile="~/HelpDesk.Master" AutoEventWireup="true" CodeBehind="SelectTicketCategory.aspx.cs" Inherits="HelpDesk_v3.SelectTicketCategory" %>

<%@ Register Src="~/UserControl/SelectTicketCategoryUC.ascx" TagPrefix="uc1" TagName="SelectTicketCategoryUC" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="server">

    <uc1:SelectTicketCategoryUC runat="server" ID="SelectTicketCategoryUC" />
</asp:Content>