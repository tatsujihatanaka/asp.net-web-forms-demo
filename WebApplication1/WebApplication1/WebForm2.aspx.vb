Public Class WebForm2
    Inherits System.Web.UI.Page

    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load

        If Not IsPostBack Then
            Dim dt As New DataTable()
            dt.Columns.Add("ID")
            dt.Columns.Add("Name")

            dt.Rows.Add("1", "りんご")
            dt.Rows.Add("2", "みかん")

            GridView1.DataSource = dt
            GridView1.DataBind()

            DropDownList1.Items.Add(New ListItem("りんご", "1"))
            DropDownList1.Items.Add(New ListItem("みかん", "2"))
            DropDownList1.Items.Add(New ListItem("ぶどう", "3"))

        End If

    End Sub

End Class