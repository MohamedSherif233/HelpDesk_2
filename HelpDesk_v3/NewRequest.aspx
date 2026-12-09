<%@ Page Title="" Language="C#" MasterPageFile="~/HelpDesk.Master" AutoEventWireup="true" CodeBehind="NewRequest.aspx.cs" Inherits="HelpDesk_v3.NewRequest" %>

<%@ Register Src="~/UserControl/NewRequestUC.ascx" TagPrefix="uc1" TagName="NewRequestUC" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="server">

    <uc1:NewRequestUC runat="server" ID="NewRequestUC" />
</asp:Content>