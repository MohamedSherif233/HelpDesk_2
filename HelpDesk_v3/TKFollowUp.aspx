<%@ Page Title="" Language="C#" MasterPageFile="~/HDAdmin.Master" AutoEventWireup="true" CodeBehind="TKFollowUp.aspx.cs" Inherits="HelpDesk_v1.TKFollowUp" %>

<%@ Register Src="~/UserControl/TKFollowUpUC.ascx" TagPrefix="uc1" TagName="TKFollowUpUC" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="server">
    <uc1:TKFollowUpUC runat="server" ID="TKFollowUpUC" />
</asp:Content>