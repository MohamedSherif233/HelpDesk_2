<%@ Page Title="" Language="C#" MasterPageFile="~/HDAdmin.Master" AutoEventWireup="true" CodeBehind="TKList.aspx.cs" Inherits="HelpDesk_v3.TKList" %>

<%@ Register Src="~/UserControl/TKListUC.ascx" TagPrefix="uc1" TagName="TKListUC" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="server">
    <uc1:TKListUC runat="server" ID="TKListUC" />
</asp:Content>