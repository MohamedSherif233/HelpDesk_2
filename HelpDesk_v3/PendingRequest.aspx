<%@ Page Title="" Language="C#" MasterPageFile="~/HelpDesk.Master" AutoEventWireup="true" CodeBehind="PendingRequest.aspx.cs" Inherits="HelpDesk_v3.PendingRequest" %>

<%@ Register Src="~/UserControl/PendingRequestUC.ascx" TagPrefix="uc1" TagName="PendingRequestUC" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="server">
    <uc1:PendingRequestUC runat="server" ID="PendingRequestUC" />
</asp:Content>
