<%@ Page Language="vb" AutoEventWireup="false" CodeBehind="WebForm7.aspx.vb" Inherits="WebApplication1.WebForm7" %>

<!DOCTYPE html>
<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <meta http-equiv="Content-Type" content="text/html; charset=utf-8"/>
    <title>Bootstrap デザイン</title>

    <!-- Bootstrap 読み込み -->
    <link rel="stylesheet" href="https://cdn.jsdelivr.net/npm/bootstrap@5.3.2/dist/css/bootstrap.min.css" />
</head>
<body class="bg-light">

    <form id="form1" runat="server" class="container mt-5">

        <h2 class="mb-4">Table_1 データ登録</h2>

        <div class="card p-4 mb-4 shadow-sm">

            <div class="mb-3">
                <label class="form-label">名前</label>
                <asp:TextBox ID="txtName" runat="server" CssClass="form-control"></asp:TextBox>
            </div>

            <div class="mb-3">
                <label class="form-label">メール</label>
                <asp:TextBox ID="txtEmail" runat="server" CssClass="form-control"></asp:TextBox>
            </div>

            <asp:Button ID="btnInsert" runat="server" Text="登録" CssClass="btn btn-primary" />

        </div>

        <h3 class="mb-3">登録済みデータ</h3>

        <asp:GridView ID="GridView1" runat="server" AutoGenerateColumns="True"
            CssClass="table table-striped table-bordered">
        </asp:GridView>

    </form>

</body>
</html>