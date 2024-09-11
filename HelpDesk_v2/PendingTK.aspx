<%@ Page Title="" Language="C#" MasterPageFile="~/HD.Master" AutoEventWireup="true" CodeBehind="PendingTK.aspx.cs" Inherits="HelpDesk_v2.PendingTK" %>

<%@ Register Src="~/UserControl/PendingTKUserControl.ascx" TagPrefix="uc1" TagName="PendingTKUserControl" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <uc1:PendingTKUserControl runat="server" ID="PendingTKUserControl" />
</asp:Content>
