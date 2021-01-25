Public Class Read_data
    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click
        TextBox1.Lines = Main.ReadFile(Main.TreeView1.SelectedNode.FullPath & "/" & Main.ListView1.SelectedItems(0).Text)
    End Sub
    Private Sub Button2_Click(sender As Object, e As EventArgs) Handles Button2.Click
        If TextBox1.Text.IndexOf("<") = -1 And TextBox1.Text.IndexOf(">") = -1 Then
            Main.WriteFile(Main.TreeView1.SelectedNode.FullPath & "/" & Main.ListView1.SelectedItems(0).Text, TextBox1.Lines)
        Else
            MsgBox("Текст содержит недопустимые символы: < >",, "Ошибка")
        End If
    End Sub
    Private Sub Button3_Click(sender As Object, e As EventArgs) Handles Button3.Click
        Me.Close()
    End Sub
End Class
