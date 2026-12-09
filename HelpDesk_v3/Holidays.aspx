<%@ Page Title="" Language="C#" MasterPageFile="~/HDAdmin.Master" AutoEventWireup="true" CodeBehind="Holidays.aspx.cs" Inherits="HelpDesk_v3.Holidays" %>

<%@ Register Src="~/UserControl/HolidaysUC.ascx" TagPrefix="uc1" TagName="HolidaysUC" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="server">
    <uc1:HolidaysUC runat="server" id="HolidaysUC" />
</asp:Content>
