<%@ Page Title="" Language="C#" MasterPageFile="~/HDAdmin.Master" AutoEventWireup="true" CodeBehind="NewREQ.aspx.cs" Inherits="HelpDesk_v3.NewREQ" %>

<%@ Register Src="~/UserControl/NewREQUC.ascx" TagPrefix="uc1" TagName="NewREQUC" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="server">
    <uc1:NewREQUC runat="server" id="NewREQUC" />
</asp:Content>
