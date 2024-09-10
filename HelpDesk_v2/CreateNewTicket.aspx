<%@ Page Title="" Language="C#" MasterPageFile="~/HD.Master" AutoEventWireup="true" CodeBehind="CreateNewTicket.aspx.cs" Inherits="HelpDesk_v2.CreateNewTicket" %>

<%@ Register Src="~/UserControl/NewTicketUserControl.ascx" TagPrefix="uc1" TagName="NewTicketUserControl" %>




<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <uc1:NewTicketUserControl runat="server" ID="NewTicketUserControl" />

</asp:Content>
