<%@ Page Title="" Language="C#" MasterPageFile="~/HelpDesk.Master" AutoEventWireup="true" CodeBehind="PendingTickets.aspx.cs" Inherits="HelpDesk_v3.PendingTickets" %>

<%@ Register Src="~/UserControl/PendingTicketsUC.ascx" TagPrefix="uc1" TagName="PendingTicketsUC" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="server">
    <uc1:PendingTicketsUC runat="server" ID="PendingTicketsUC" />
</asp:Content>