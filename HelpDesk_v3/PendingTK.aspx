<%@ Page Title="" Language="C#" MasterPageFile="~/HDAdmin.Master" AutoEventWireup="true" CodeBehind="PendingTK.aspx.cs" Inherits="HelpDesk_v3.PendingTK" %>

<%@ Register Src="~/UserControl/PendingTKUC.ascx" TagPrefix="uc1" TagName="PendingTKUC" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="server">
    <uc1:PendingTKUC runat="server" ID="PendingTKUC" />
</asp:Content>