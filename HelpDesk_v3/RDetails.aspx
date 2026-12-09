<%@ Page Title="" Language="C#" MasterPageFile="~/HDAdmin.Master" AutoEventWireup="true" CodeBehind="RDetails.aspx.cs" Inherits="HelpDesk_v3.RDetails" %>

<%@ Register Src="~/UserControl/ReqDetailsUC.ascx" TagPrefix="uc1" TagName="ReqDetailsUC" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="server">
    <uc1:ReqDetailsUC runat="server" ID="ReqDetailsUC" />
</asp:Content>
