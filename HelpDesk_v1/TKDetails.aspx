<%@ Page Title="" Language="C#" MasterPageFile="~/Admin.Master" AutoEventWireup="true" CodeBehind="TKDetails.aspx.cs" Inherits="HelpDesk_v1.TKDetails" %>

<%@ Register Src="~/UserControl/TKDetailsUserControl.ascx" TagPrefix="uc1" TagName="TKDetailsUserControl" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server" >
    <uc1:TKDetailsUserControl runat="server" ID="TKDetailsUserControl" />
</asp:Content>
