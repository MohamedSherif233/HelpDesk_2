<%@ Page Title="" Language="C#" MasterPageFile="~/HelpDesk.Master" AutoEventWireup="true" CodeBehind="RequestInvolvedParties.aspx.cs" Inherits="HelpDesk_v3.RequestInvolvedParties" %>

<%@ Register Src="~/UserControl/RequestInvolvedPartiesUC.ascx" TagPrefix="uc1" TagName="RequestInvolvedPartiesUC" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="server">
    <uc1:RequestInvolvedPartiesUC runat="server" id="RequestInvolvedPartiesUC" />
</asp:Content>
