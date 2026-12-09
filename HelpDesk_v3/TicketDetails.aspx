<%@ Page Title="" Language="C#" MasterPageFile="~/HelpDesk.Master" AutoEventWireup="true" CodeBehind="TicketDetails.aspx.cs" Inherits="HelpDesk_v3.TicketDetails" %>

<%@ Register Src="~/UserControl/TicketDetailsUC.ascx" TagPrefix="uc1" TagName="TicketDetailsUC" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="server">
    <uc1:TicketDetailsUC runat="server" ID="TicketDetailsUC" />
</asp:Content>