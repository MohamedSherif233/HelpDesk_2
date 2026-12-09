<%@ Page Title="" Language="C#" MasterPageFile="~/HelpDesk.Master" AutoEventWireup="true" CodeBehind="CreateNewTicket.aspx.cs" Inherits="HelpDesk_v3.CreateNewTicket" %>

<%@ Register Src="~/UserControl/CreateNewTicketUC.ascx" TagPrefix="uc1" TagName="CreateNewTicketUC" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="server">
    <uc1:CreateNewTicketUC runat="server" ID="CreateNewTicketUC" />
</asp:Content>