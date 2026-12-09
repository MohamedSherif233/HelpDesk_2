<%@ Page Title="" Language="C#" MasterPageFile="~/HelpDesk.Master" AutoEventWireup="true" CodeBehind="RequestList.aspx.cs" Inherits="HelpDesk_v1.RequestList" %>

<%@ Register Src="~/UserControl/RequestListUC.ascx" TagPrefix="uc1" TagName="RequestListUC" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="server">
    <uc1:RequestListUC runat="server" ID="RequestListUC" />
</asp:Content>