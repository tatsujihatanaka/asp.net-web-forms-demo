<%@ Page Language="vb" AutoEventWireup="false" CodeBehind="WebForm6.aspx.vb" Inherits="WebApplication1.WebForm6" %>

<!DOCTYPE html>
<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <meta http-equiv="Content-Type" content="text/html; charset=utf-8"/>
    <title>Table_1 登録</title>
</head>
<body>
    <form id="form1" runat="server">
        <div>
            <asp:Label ID="lblResult" runat="server" Text="結果がここに表示されます" BackColor="#CCFFFF" Width="1000px"></asp:Label>
        </div>
        <div>

            名前：<asp:TextBox ID="txtName" runat="server"></asp:TextBox><br />
            メール：<asp:TextBox ID="txtEmail" runat="server"></asp:TextBox><br />
            <asp:Button ID="btnInsert" runat="server" Text="登録" />

            <hr />

            <asp:GridView ID="GridView1" runat="server" AutoGenerateColumns="True"></asp:GridView>

        </div>
        <div>
            <asp:Label ID="LabelFoot" runat="server" Text="LabelFoot" BackColor="#CCFFFF" Width="1000px"></asp:Label>
        </div>
    </form>
</body>
</html>