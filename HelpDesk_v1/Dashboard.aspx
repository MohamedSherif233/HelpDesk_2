<%@ Page Title="" Language="C#" MasterPageFile="~/Admin.Master" AutoEventWireup="true" CodeBehind="Dashboard.aspx.cs" Inherits="HelpDesk_v1.Dashboard" %>

<%@ Register Src="~/UserControl/DashboardUserControl.ascx" TagPrefix="uc1" TagName="DashboardUserControl" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <uc1:DashboardUserControl runat="server" id="DashboardUserControl" />

</asp:Content>
