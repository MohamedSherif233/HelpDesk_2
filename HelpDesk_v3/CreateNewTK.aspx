<%@ Page Title="" Language="C#" MasterPageFile="~/HDAdmin.Master" AutoEventWireup="true" CodeBehind="CreateNewTK.aspx.cs" Inherits="HelpDesk_v3.CreateNewTK" %>

<%@ Register Src="~/UserControl/CreateNewTKUC.ascx" TagPrefix="uc1" TagName="CreateNewTKUC" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="server">
    <uc1:CreateNewTKUC runat="server" id="CreateNewTKUC" />
</asp:Content>
