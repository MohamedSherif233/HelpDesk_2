<%@ Page Title="" Language="C#" MasterPageFile="~/HDAdmin.Master" AutoEventWireup="true" CodeBehind="PendingREQ.aspx.cs" Inherits="HelpDesk_v3.PendingREQ" %>

<%@ Register Src="~/UserControl/PendingREQUC.ascx" TagPrefix="uc1" TagName="PendingREQUC" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="server">
    <uc1:PendingREQUC runat="server" id="PendingREQUC" />
</asp:Content>
