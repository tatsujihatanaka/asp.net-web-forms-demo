Imports System.Data.SqlClient

Public Class WebForm4
    Inherits System.Web.UI.Page

    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        If Not IsPostBack Then
            LoadGrid()
        End If
    End Sub

    Private Sub LoadGrid()
        Dim connStr As String = ConfigurationManager.ConnectionStrings("WebFormsDBConnection").ConnectionString
        Dim dt As New DataTable()

        Try
            Using conn As New SqlConnection(connStr)
                Dim sql As String = "SELECT * FROM Table_1"
                Using cmd As New SqlCommand(sql, conn)
                    lblResult.Text = "DB接続成功しました！"
                    conn.Open()
                    Using reader As SqlDataReader = cmd.ExecuteReader()
                        dt.Load(reader)
                    End Using
                End Using
            End Using

            GridView1.DataSource = dt
            GridView1.DataBind()

        Catch ex As Exception
            ' エラー内容を画面に表示（必要ならラベルを追加）
            Response.Write("DB接続エラー: " & ex.Message)
        End Try
    End Sub

End Class