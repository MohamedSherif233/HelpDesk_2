<%@ Page Title="" Language="C#" MasterPageFile="~/Admin.Master" AutoEventWireup="true" CodeBehind="PendingTk.aspx.cs" Inherits="HelpDesk_v1.PendingTk" %>

<%@ Register Src="~/UserControl/PendingTkUserControl.ascx" TagPrefix="uc1" TagName="PendingTkUserControl" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <uc1:PendingTkUserControl runat="server" ID="PendingTkUserControl" />
</asp:Content>
