<%@ Page Title="" Language="C#" MasterPageFile="~/HDAdmin.Master" AutoEventWireup="true" CodeBehind="TicketsResolutionPerformance.aspx.cs" Inherits="HelpDesk_v3.TicketsResolutionPerformance" %>

<%@ Register Src="~/UserControl/TicketsResolutionPerformanceUC.ascx" TagPrefix="uc1" TagName="TicketsResolutionPerformanceUC" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="server">
    <uc1:TicketsResolutionPerformanceUC runat="server" id="TicketsResolutionPerformanceUC" />
</asp:Content>
