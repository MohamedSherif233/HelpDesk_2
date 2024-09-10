<%@ Page Title="" Language="C#" MasterPageFile="~/HD.Master" AutoEventWireup="true" CodeBehind="PendingTicKets.aspx.cs" Inherits="HelpDesk_v2.PendingTicKets" %>

<%@ Register Src="~/UserControl/PendingTicKetsUserControl.ascx" TagPrefix="uc1" TagName="PendingTicKetsUserControl" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <uc1:PendingTicKetsUserControl runat="server" ID="PendingTicKetsUserControl" />
</asp:Content>
