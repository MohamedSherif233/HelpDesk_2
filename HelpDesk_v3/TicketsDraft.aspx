<%@ Page Title="" Language="C#" MasterPageFile="~/HelpDesk.Master" AutoEventWireup="true" CodeBehind="TicketsDraft.aspx.cs" Inherits="HelpDesk_v3.TicketsDraft" %>

<%@ Register Src="~/UserControl/TicketsDraftUC.ascx" TagPrefix="uc1" TagName="TicketsDraftUC" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="server">
    <uc1:TicketsDraftUC runat="server" id="TicketsDraftUC" />
</asp:Content>
