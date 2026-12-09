<%@ Page Title="" Language="C#" MasterPageFile="~/HDAdmin.Master" AutoEventWireup="true" CodeBehind="REQList.aspx.cs" Inherits="HelpDesk_v1.REQList" %>

<%@ Register Src="~/UserControl/REQListUC.ascx" TagPrefix="uc1" TagName="REQListUC" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="server">
    <uc1:REQListUC runat="server" ID="REQListUC" />
</asp:Content>