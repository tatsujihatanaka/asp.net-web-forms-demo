Public Class WebForm3
    Inherits System.Web.UI.Page

    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        BindGrid()
    End Sub

    Protected Sub GridView1_PageIndexChanging(sender As Object, e As GridViewPageEventArgs) Handles GridView1.PageIndexChanging
        GridView1.PageIndex = e.NewPageIndex
        BindGrid() ' 再表示
    End Sub

    Private Sub BindGrid()
        Dim dt As New DataTable()
        dt.Columns.Add("ID")
        dt.Columns.Add("Name")

        For i = 1 To 30
            dt.Rows.Add(i, "商品" & i)
        Next

        GridView1.DataSource = dt
        GridView1.DataBind()
    End Sub

End Class