Imports System.Data.SqlClient
Public Class WebForm7
    Inherits System.Web.UI.Page

    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        If Not IsPostBack Then
            LoadGrid()
        End If
    End Sub

    ' GridView にデータを読み込む
    Private Sub LoadGrid()
        Dim connStr As String = ConfigurationManager.ConnectionStrings("WebFormsDBConnection").ConnectionString
        Dim dt As New DataTable()

        Using conn As New SqlConnection(connStr)
            Dim sql As String = "SELECT * FROM Table_1"
            Using cmd As New SqlCommand(sql, conn)
                conn.Open()
                'lblResult.Text = "DB接続成功しました！"
                Using reader As SqlDataReader = cmd.ExecuteReader()
                    dt.Load(reader)
                End Using
            End Using
        End Using

        GridView1.DataSource = dt
        GridView1.DataBind()
    End Sub

    ' 登録ボタン押下
    Protected Sub btnInsert_Click(sender As Object, e As EventArgs) Handles btnInsert.Click
        Dim connStr As String = ConfigurationManager.ConnectionStrings("WebFormsDBConnection").ConnectionString

        Using conn As New SqlConnection(connStr)
            Dim sql As String = "INSERT INTO Table_1 (Name, Email) VALUES (@Name, @Email)"
            Using cmd As New SqlCommand(sql, conn)
                cmd.Parameters.AddWithValue("@Name", txtName.Text)
                cmd.Parameters.AddWithValue("@Email", txtEmail.Text)

                conn.Open()
                cmd.ExecuteNonQuery()
            End Using
        End Using

        ' 登録後に一覧を更新
        LoadGrid()

        ' 入力欄をクリア
        txtName.Text = ""
        txtEmail.Text = ""
    End Sub

End Class