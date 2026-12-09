<%@ Page Title="" Language="C#" MasterPageFile="~/HDAdmin.Master" AutoEventWireup="true" CodeBehind="REQInvolvedParties.aspx.cs" Inherits="HelpDesk_v3.REQInvolvedParties" %>

<%@ Register Src="~/UserControl/REQInvolvedPartiesUC.ascx" TagPrefix="uc1" TagName="REQInvolvedPartiesUC" %>





<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="server">
    <uc1:REQInvolvedPartiesUC runat="server" id="REQInvolvedPartiesUC" />
</asp:Content>
