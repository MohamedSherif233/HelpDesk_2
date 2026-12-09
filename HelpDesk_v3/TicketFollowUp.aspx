<%@ Page Title="" Language="C#" MasterPageFile="~/HelpDesk.Master" AutoEventWireup="true" CodeBehind="TicketFollowUp.aspx.cs" Inherits="HelpDesk_v3.TicketFollowUp" %>

<%@ Register Src="~/UserControl/TicketFollowUpUC.ascx" TagPrefix="uc1" TagName="TicketFollowUpUC" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="server">
    <uc1:TicketFollowUpUC runat="server" ID="TicketFollowUpUC" />
</asp:Content>