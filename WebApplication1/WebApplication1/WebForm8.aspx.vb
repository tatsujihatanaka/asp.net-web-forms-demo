Imports System.Data.SqlClient

Public Class WebForm8
    Inherits System.Web.UI.Page

    Private connStr As String = ConfigurationManager.ConnectionStrings("WebFormsDBConnection").ConnectionString

    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        If Not IsPostBack Then
            LoadGrid()
        End If
    End Sub

    ' GridView 読み込み
    Private Sub LoadGrid()
        Dim dt As New DataTable()

        Using conn As New SqlConnection(connStr)
            Dim sql As String = "SELECT * FROM Table_1"
            Using cmd As New SqlCommand(sql, conn)
                conn.Open()
                dt.Load(cmd.ExecuteReader())
            End Using
        End Using

        GridView1.DataSource = dt
        GridView1.DataBind()
    End Sub

    ' INSERT
    Protected Sub btnInsert_Click(sender As Object, e As EventArgs) Handles btnInsert.Click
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

    ' UPDATE
    Protected Sub GridView1_RowUpdating(sender As Object, e As GridViewUpdateEventArgs)
        Dim id As Integer = GridView1.DataKeys(e.RowIndex).Value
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

    ' DELETE
    Protected Sub GridView1_RowDeleting(sender As Object, e As GridViewDeleteEventArgs)
        Dim id As Integer = GridView1.DataKeys(e.RowIndex).Value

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