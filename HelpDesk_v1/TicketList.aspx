<%@ Page Title="" Language="C#" MasterPageFile="~/HD.Master" AutoEventWireup="true" CodeBehind="TicketList.aspx.cs" Inherits="HelpDesk_v1.TicketList" %>

<%@ Register Src="~/UserControl/TicketListUserControl.ascx" TagPrefix="uc1" TagName="TicketListUserControl" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <uc1:TicketListUserControl runat="server" ID="TicketListUserControl" />
</asp:Content>
