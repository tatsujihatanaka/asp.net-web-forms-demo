Imports System.Data
Imports System.Data.SqlClient

Public Class WebForm9
    Inherits System.Web.UI.Page

    Private ReadOnly connStr As String = ConfigurationManager.ConnectionStrings("WebFormsDBConnection").ConnectionString

    Protected Sub Page_Load(ByVal sender As Object, ByVal e As EventArgs) Handles Me.Load
        If Not IsPostBack Then
            LoadGrid()
        End If
    End Sub

    ' 一覧読み込み
    Private Sub LoadGrid()
        GridView1.DataSource = GetDataTable(If(String.IsNullOrEmpty(txtSearch.Text), "", txtSearch.Text))
        GridView1.DataBind()
    End Sub

    ' データ取得（検索対応）
    Private Function GetDataTable(Optional search As String = "") As DataTable
        Dim dt As New DataTable()

        Using conn As New SqlConnection(connStr)
            Dim sql As String = "SELECT * FROM Table_1"
            If Not String.IsNullOrEmpty(search) Then
                sql &= " WHERE Name LIKE @Search OR Email LIKE @Search"
            End If

            Using cmd As New SqlCommand(sql, conn)
                If Not String.IsNullOrEmpty(search) Then
                    cmd.Parameters.AddWithValue("@Search", "%" & search & "%")
                End If
                conn.Open()
                dt.Load(cmd.ExecuteReader())
            End Using
        End Using

        Return dt
    End Function

    ' 登録
    Protected Sub btnInsert_Click(sender As Object, e As EventArgs) Handles btnInsert.Click
        If Not Page.IsValid Then Return

        Using conn As New SqlConnection(connStr)
            Dim sql As String = "INSERT INTO Table_1 (Name, Email) VALUES (@Name, @Email)"
            Using cmd As New SqlCommand(sql, conn)
                cmd.Parameters.AddWithValue("@Name", txtName.Text)
                cmd.Parameters.AddWithValue("@Email", txtEmail.Text)
                conn.Open()
                cmd.ExecuteNonQuery()
            End Using
        End Using

        txtName.Text = ""
        txtEmail.Text = ""
        LoadGrid()
    End Sub

    ' 検索
    Protected Sub btnSearch_Click(sender As Object, e As EventArgs) Handles btnSearch.Click
        LoadGrid()
    End Sub

    ' 検索クリア
    Protected Sub btnClear_Click(sender As Object, e As EventArgs) Handles btnClear.Click
        txtSearch.Text = ""
        LoadGrid()
    End Sub

    ' ページング
    Protected Sub GridView1_PageIndexChanging(sender As Object, e As GridViewPageEventArgs)
        GridView1.PageIndex = e.NewPageIndex
        LoadGrid()
    End Sub

    ' ソート
    Protected Sub GridView1_Sorting(sender As Object, e As GridViewSortEventArgs)
        Dim dt As DataTable = GetDataTable(If(String.IsNullOrEmpty(txtSearch.Text), "", txtSearch.Text))

        If dt IsNot Nothing Then
            Dim sortDirection As String = "ASC"

            If ViewState("SortExpression") IsNot Nothing AndAlso
               ViewState("SortExpression").ToString() = e.SortExpression AndAlso
               ViewState("SortDirection") IsNot Nothing AndAlso
               ViewState("SortDirection").ToString() = "ASC" Then

                sortDirection = "DESC"
            End If

            ViewState("SortExpression") = e.SortExpression
            ViewState("SortDirection") = sortDirection

            dt.DefaultView.Sort = e.SortExpression & " " & sortDirection
            GridView1.DataSource = dt
            GridView1.DataBind()
        End If
    End Sub

    ' 編集開始
    Protected Sub GridView1_RowEditing(sender As Object, e As GridViewEditEventArgs)
        GridView1.EditIndex = e.NewEditIndex
        LoadGrid()
    End Sub

    ' 編集キャンセル
    Protected Sub GridView1_RowCancelingEdit(sender As Object, e As GridViewCancelEditEventArgs)
        GridView1.EditIndex = -1
        LoadGrid()
    End Sub

    ' 更新
    Protected Sub GridView1_RowUpdating(sender As Object, e As GridViewUpdateEventArgs)
        Dim id As Integer = CInt(GridView1.DataKeys(e.RowIndex).Value)
        Dim name As String = CType(GridView1.Rows(e.RowIndex).Cells(1).Controls(0), TextBox).Text
        Dim email As String = CType(GridView1.Rows(e.RowIndex).Cells(2).Controls(0), TextBox).Text

        Using conn As New SqlConnection(connStr)
            Dim sql As String = "UPDATE Table_1 SET Name=@Name, Email=@Email WHERE ID=@ID"
            Using cmd As New SqlCommand(sql, conn)
                cmd.Parameters.AddWithValue("@Name", name)
                cmd.Parameters.AddWithValue("@Email", email)
                cmd.Parameters.AddWithValue("@ID", id)
                conn.Open()
                cmd.ExecuteNonQuery()
            End Using
        End Using

        GridView1.EditIndex = -1
        LoadGrid()
    End Sub

    ' 削除
    Protected Sub GridView1_RowDeleting(sender As Object, e As GridViewDeleteEventArgs)
        Dim id As Integer = CInt(GridView1.DataKeys(e.RowIndex).Value)

        Using conn As New SqlConnection(connStr)
            Dim sql As String = "DELETE FROM Table_1 WHERE ID=@ID"
            Using cmd As New SqlCommand(sql, conn)
                cmd.Parameters.AddWithValue("@ID", id)
                conn.Open()
                cmd.ExecuteNonQuery()
            End Using
        End Using

        LoadGrid()
    End Sub

End Class