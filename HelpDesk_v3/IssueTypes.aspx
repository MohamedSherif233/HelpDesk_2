<%@ Page Title="" Language="C#" MasterPageFile="~/HDAdmin.Master" AutoEventWireup="true" CodeBehind="IssueTypes.aspx.cs" Inherits="HelpDesk_v3.IssueTypes" %>

<%@ Register Src="~/UserControl/IssueTypesUC.ascx" TagPrefix="uc1" TagName="IssueTypesUC" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="server">
    <uc1:IssueTypesUC runat="server" ID="IssueTypesUC" />
</asp:Content>
