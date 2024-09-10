<%@ Page Title="" Language="C#" MasterPageFile="~/HD.Master" AutoEventWireup="true" CodeBehind="TicketDetails.aspx.cs" Inherits="HelpDesk_v1.TicketDetails" %>

<%@ Register Src="~/UserControl/TicketDetailsUserControl.ascx" TagPrefix="uc1" TagName="TicketDetailsUserControl" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <uc1:TicketDetailsUserControl runat="server" ID="TicketDetailsUserControl" />

</asp:Content>
