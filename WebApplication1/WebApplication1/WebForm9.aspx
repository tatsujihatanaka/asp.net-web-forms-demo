<%@ Page Language="vb" AutoEventWireup="false" CodeBehind="WebForm9.aspx.vb"
    Inherits="WebApplication1.WebForm9"
    UnobtrusiveValidationMode="None" %>

<!DOCTYPE html>
<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <meta charset="utf-8" />
    <title>WebForms App</title>
    <link rel="stylesheet" href="https://cdn.jsdelivr.net/npm/bootstrap@5.3.2/dist/css/bootstrap.min.css" />
</head>
<body class="bg-light">

    <!-- ナビバー -->
    <nav class="navbar navbar-dark bg-dark">
        <div class="container-fluid">
            <span class="navbar-brand mb-0 h1">WebForms App</span>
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
                        <asp:TextBox ID="txtName" runat="server" CssClass="form-control" ValidationGroup="InsertGroup" />
                        <asp:RequiredFieldValidator ID="valName" runat="server"
                            ControlToValidate="txtName" ErrorMessage="名前は必須です"
                            CssClass="text-danger" Display="Dynamic" ValidationGroup="InsertGroup" />
                    </div>

                    <div class="mb-3">
                        <label class="form-label">メール</label>
                        <asp:TextBox ID="txtEmail" runat="server" CssClass="form-control" ValidationGroup="InsertGroup" />
                        <asp:RequiredFieldValidator ID="valEmail" runat="server"
                            ControlToValidate="txtEmail" ErrorMessage="メールは必須です"
                            CssClass="text-danger" Display="Dynamic" ValidationGroup="InsertGroup" />
                        <asp:RegularExpressionValidator ID="valEmailFormat" runat="server"
                            ControlToValidate="txtEmail"
                            ValidationExpression="^\S+@\S+\.\S+$"
                            ErrorMessage="メール形式が正しくありません"
                            CssClass="text-danger" Display="Dynamic" ValidationGroup="InsertGroup" />
                    </div>

                    <asp:Button ID="btnInsert" runat="server" Text="登録" CssClass="btn btn-primary w-100" ValidationGroup="InsertGroup" />
                </div>
            </div>

            <!-- 右カラム：検索 + GridView -->
            <div class="col-md-8">
                <h4 class="mb-3">登録済みデータ</h4>

                <!-- 検索フォーム -->
                <div class="mb-3">
                    <div class="input-group">
                        <asp:TextBox ID="txtSearch" runat="server" CssClass="form-control" placeholder="名前 または メールで検索" />
                        <asp:Button ID="btnSearch" runat="server" Text="検索" CssClass="btn btn-secondary" />
                        <asp:Button ID="btnClear" runat="server" Text="クリア" CssClass="btn btn-outline-secondary" />
                    </div>
                </div>

                <!-- GridView -->
                <asp:GridView ID="GridView1" runat="server"
                    AutoGenerateColumns="False"
                    CssClass="table table-striped table-bordered"
                    DataKeyNames="ID"
                    AllowPaging="True"
                    AllowSorting="True"
                    PageSize="5"
                    OnPageIndexChanging="GridView1_PageIndexChanging"
                    OnSorting="GridView1_Sorting"
                    OnRowEditing="GridView1_RowEditing"
                    OnRowUpdating="GridView1_RowUpdating"
                    OnRowCancelingEdit="GridView1_RowCancelingEdit"
                    OnRowDeleting="GridView1_RowDeleting">

                    <Columns>
                        <asp:BoundField DataField="ID" HeaderText="ID" ReadOnly="True" SortExpression="ID" />
                        <asp:BoundField DataField="Name" HeaderText="名前" SortExpression="Name" />
                        <asp:BoundField DataField="Email" HeaderText="メール" SortExpression="Email" />
                        <asp:CommandField ShowEditButton="True" />
                        <asp:TemplateField>
                            <ItemTemplate>
                                <asp:LinkButton ID="btnDelete" runat="server"
                                    CommandName="Delete"
                                    Text="削除"
                                    OnClientClick="return confirm('本当に削除しますか？');"
                                    CausesValidation="False" />
                            </ItemTemplate>
                        </asp:TemplateField>
                    </Columns>

                </asp:GridView>
            </div>

        </div>

    </form>
</body>
</html>