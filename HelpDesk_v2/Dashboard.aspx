<%@ Page Title="" Language="C#" MasterPageFile="~/HD.Master" AutoEventWireup="true" CodeBehind="Dashboard.aspx.cs" Inherits="HelpDesk_v2.Dashboard" %>

<%@ Register Src="~/UserControl/DashboardUserControl.ascx" TagPrefix="uc1" TagName="DashboardUserControl" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <uc1:DashboardUserControl runat="server" ID="DashboardUserControl" />
</asp:Content>
