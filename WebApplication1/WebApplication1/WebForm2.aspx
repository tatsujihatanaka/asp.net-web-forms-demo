<%@ Page Language="vb" AutoEventWireup="false" CodeBehind="WebForm2.aspx.vb" Inherits="WebApplication1.WebForm2" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
<meta http-equiv="Content-Type" content="text/html; charset=utf-8"/>
    <title></title>
</head>
<body>
    <form id="form1" runat="server">
        <div>
            <asp:Label ID="Label1" runat="server" Text="Label" BackColor="#CCCCCC" Width="600px"></asp:Label>
            <div>
                <asp:TextBox ID="TextBox1" runat="server"></asp:TextBox>SingleLine
                <asp:TextBox ID="TextBox2" runat="server" Rows="3" TextMode="MultiLine"></asp:TextBox>MultiLine
                <asp:Calendar ID="Calendar1" runat="server"></asp:Calendar>Calendar
                <asp:ListBox ID="ListBox1" runat="server">
                    <asp:ListItem>大田区</asp:ListItem>
                    <asp:ListItem>品川区</asp:ListItem>
                </asp:ListBox>ListBox
            </div>
        </div>
        <div>
            <asp:Button ID="Button1" runat="server" Text="Button" />
            <div>
                <asp:Label ID="Label2" runat="server" BackColor="#CCCCCC" Text="GridView1" Width="600px"></asp:Label>
            </div>
        </div>
        <div>
            <asp:GridView ID="GridView1" runat="server"></asp:GridView>

        </div>
        <div>
            <asp:Label ID="Label3" runat="server" BackColor="#CCFFFF" Enabled="False" Text="DropDownList1" Width="600px"></asp:Label>
        </div>
        <div>
            <asp:DropDownList ID="DropDownList1" runat="server">
            </asp:DropDownList>
        </div>
    </form>
</body>
</html>
