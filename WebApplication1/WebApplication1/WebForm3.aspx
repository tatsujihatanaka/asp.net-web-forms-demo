<%@ Page Language="vb" AutoEventWireup="false" CodeBehind="WebForm3.aspx.vb" Inherits="WebApplication1.WebForm3" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
<meta http-equiv="Content-Type" content="text/html; charset=utf-8"/>
    <title></title>
</head>
<body>
    <form id="form1" runat="server">
        <div>
            <asp:Label ID="Label1" runat="server" BackColor="#CCFFFF" Text=" GridView のページング" Width="600px"></asp:Label>
        </div>
        <div>
            <asp:GridView ID="GridView1" runat="server" AllowPaging="True" PageSize="5"
                OnPageIndexChanging="GridView1_PageIndexChanging">
            </asp:GridView>
        </div>
    </form>
</body>
</html>
