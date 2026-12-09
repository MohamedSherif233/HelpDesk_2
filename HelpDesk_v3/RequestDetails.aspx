<%@ Page Title="" Language="C#" MasterPageFile="~/HelpDesk.Master" AutoEventWireup="true" CodeBehind="RequestDetails.aspx.cs" Inherits="HelpDesk_v1.RequestDetails" %>

<%@ Register Src="~/UserControl/RequestDetailsUC.ascx" TagPrefix="uc1" TagName="RequestDetailsUC" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="server">
    <uc1:RequestDetailsUC runat="server" ID="RequestDetailsUC" />
</asp:Content>