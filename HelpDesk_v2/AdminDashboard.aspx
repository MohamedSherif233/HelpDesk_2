<%@ Page Title="" Language="C#" MasterPageFile="~/HD.Master" AutoEventWireup="true" CodeBehind="AdminDashboard.aspx.cs" Inherits="HelpDesk_v2.AdminDashboard" %>

<%@ Register Src="~/UserControl/AdminDashboardUserControl.ascx" TagPrefix="uc1" TagName="AdminDashboardUserControl" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <uc1:AdminDashboardUserControl runat="server" id="AdminDashboardUserControl" />
</asp:Content>
