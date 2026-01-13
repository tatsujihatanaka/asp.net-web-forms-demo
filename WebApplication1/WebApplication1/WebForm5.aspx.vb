Imports System.Data.SqlClient
Public Class WebForm5
    Inherits System.Web.UI.Page

    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load

        Dim connStr As String = ConfigurationManager.ConnectionStrings("WebFormsDBConnection").ConnectionString

        Try
            Using conn As New SqlConnection(connStr)
                conn.Open()
                lblResult.Text = "DB接続成功しました！"
            End Using

        Catch ex As Exception
            lblResult.Text = "DB接続エラー: " & ex.Message
        End Try

    End Sub

End Class
