<%@ Page Title="" Language="C#" MasterPageFile="~/HDAdmin.Master" AutoEventWireup="true" CodeBehind="KPIs.aspx.cs" Inherits="HelpDesk_v3.KPIsValidation" %>

<%@ Register Src="~/UserControl/KPIsUC.ascx" TagPrefix="uc1" TagName="KPIsUC" %>



<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="server">
    <uc1:KPIsUC runat="server" id="KPIsUC" />
</asp:Content>
