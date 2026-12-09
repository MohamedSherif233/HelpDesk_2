<%@ Page Title="" Language="C#" MasterPageFile="~/HDAdmin.Master" AutoEventWireup="true" CodeBehind="RequestType.aspx.cs" Inherits="HelpDesk_v3.RequestType" %>

<%@ Register Src="~/UserControl/RequestTypeUC.ascx" TagPrefix="uc1" TagName="RequestTypeUC" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="server">
    <uc1:RequestTypeUC runat="server" id="RequestTypeUC" />
</asp:Content>
