<%@ Page Title="" Language="C#" MasterPageFile="~/HDAdmin.Master" AutoEventWireup="true" CodeBehind="Priority.aspx.cs" Inherits="HelpDesk_v3.Priority" %>

<%@ Register Src="~/UserControl/PriorityUC.ascx" TagPrefix="uc1" TagName="PriorityUC" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="server">
    <uc1:PriorityUC runat="server" id="PriorityUC" />
</asp:Content>
