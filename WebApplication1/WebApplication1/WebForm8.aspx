<%@ Page Language="vb" AutoEventWireup="false" CodeBehind="WebForm8.aspx.vb" Inherits="WebApplication1.WebForm8" 
    UnobtrusiveValidationMode="None"%>

<!DOCTYPE html>
<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <meta http-equiv="Content-Type" content="text/html; charset=utf-8"/>
    <title>Bootstrap WebForms</title>

    <!-- Bootstrap -->
    <link rel="stylesheet" href="https://cdn.jsdelivr.net/npm/bootstrap@5.3.2/dist/css/bootstrap.min.css" />
</head>

<body class="bg-light">

    <!-- ナビゲーションバー -->
    <nav class="navbar navbar-expand-lg navbar-dark bg-dark">
        <div class="container-fluid">
            <a class="navbar-brand" href="#">WebForms App</a>
        </div>
    </nav>

    <form id="form1" runat="server" class="container mt-4">

        <div class="row">

            <!-- 左カラム：登録フォーム -->
            <div class="col-md-4">
                <div class="card p-4 shadow-sm">

                    <h4 class="mb-3">データ登録</h4>

                    <div class="mb-3">
                        <label class="form-label">名前</label>
                        <asp:TextBox ID="txtName" runat="server" CssClass="form-control"></asp:TextBox>
                        <asp:RequiredFieldValidator ID="valName" runat="server"
                            ControlToValidate="txtName" ValidationGroup=" InsertGroup" ErrorMessage="名前は必須です"
                            CssClass="text-danger" Display="Dynamic"></asp:RequiredFieldValidator>
                    </div>

                    <div class="mb-3">
                        <label class="form-label">メール</label>
                        <asp:TextBox ID="txtEmail" runat="server" CssClass="form-control"></asp:TextBox>
                        <asp:RequiredFieldValidator ID="valEmail" runat="server"
                            ControlToValidate="txtEmail" ValidationGroup="InsertGroup" ErrorMessage="メールは必須です"
                            CssClass="text-danger" Display="Dynamic"></asp:RequiredFieldValidator>
                        <asp:RegularExpressionValidator ID="valEmailFormat" runat="server"
                            ControlToValidate="txtEmail"
                            ValidationExpression="^\S+@\S+\.\S+$"
                            ErrorMessage="メール形式が正しくありません"
                            CssClass="text-danger" Display="Dynamic"></asp:RegularExpressionValidator>
                    </div>

                    <asp:Button ID="btnInsert" runat="server" Text="登録" CssClass="btn btn-primary w-100" ValidationGroup="InsertGroup" />

                </div>
            </div>

            <!-- 右カラム：GridView -->
            <div class="col-md-8">
                <h4 class="mb-3">登録済みデータ</h4>

                <asp:GridView ID="GridView1" runat="server" AutoGenerateColumns="False"
                    CssClass="table table-striped table-bordered"
                    DataKeyNames="ID"
                        OnRowEditing="GridView1_RowEditing"
                        OnRowUpdating="GridView1_RowUpdating"
                        OnRowCancelingEdit="GridView1_RowCancelingEdit"
                        OnRowDeleting="GridView1_RowDeleting">

                    <Columns>
                        <asp:BoundField DataField="ID" HeaderText="ID" ReadOnly="True" />
                        <asp:BoundField DataField="Name" HeaderText="名前" />
                        <asp:BoundField DataField="Email" HeaderText="メール" />

                        <asp:CommandField ShowEditButton="True" />

                        <asp:CommandField ShowDeleteButton="True"  />
                    </Columns>

                </asp:GridView>
            </div>

        </div>

    </form>

</body>
</html>