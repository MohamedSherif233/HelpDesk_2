<%@ Page Title="" Language="C#" MasterPageFile="~/HelpDesk.Master" AutoEventWireup="true" CodeBehind="TicketList.aspx.cs" Inherits="HelpDesk_v3.TicketList" %>

<%@ Register Src="~/UserControl/TicketListUC.ascx" TagPrefix="uc1" TagName="TicketListUC" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="server">
    <uc1:TicketListUC runat="server" ID="TicketListUC" />
</asp:Content>