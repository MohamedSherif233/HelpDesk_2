<%@ Page Title="" Language="C#" MasterPageFile="~/HDAdmin.Master" AutoEventWireup="true" CodeBehind="TKDetails.aspx.cs" Inherits="HelpDesk_v3.TKDetails" %>

<%@ Register Src="~/UserControl/TKDetailsUC.ascx" TagPrefix="uc1" TagName="TKDetailsUC" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="server">
    <uc1:TKDetailsUC runat="server" ID="TKDetailsUC" />
</asp:Content>