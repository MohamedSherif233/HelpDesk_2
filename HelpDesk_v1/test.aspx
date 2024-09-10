<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="test.aspx.cs" Inherits="HelpDesk_v1.test" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title></title>
</head>
<body>
    <form id="form1" runat="server">
        <div>
            <asp:TextBox ID="TextBoxTicketId" runat="server" Placeholder="Enter Ticket_Id" />
            <asp:Button ID="ButtonConvertSingle" runat="server" Text="Convert Description for Single Ticket" OnClick="ButtonConvertSingle_Click" />
            <asp:Button ID="ButtonConvertAll" runat="server" Text="Convert All Descriptions" OnClick="ButtonConvertAll_Click" />

        </div>
    </form>
</body>
</html>
