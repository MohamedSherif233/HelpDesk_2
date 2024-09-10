<%@ Page Title="" Language="C#" MasterPageFile="~/Admin.Master" AutoEventWireup="true" CodeBehind="TKList.aspx.cs" Inherits="HelpDesk_v1.TkList" %>

<%@ Register Src="~/UserControl/TKListUserControl.ascx" TagPrefix="uc1" TagName="TKListUserControl" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <uc1:TKListUserControl runat="server" ID="TKListUserControl" />
</asp:Content>
