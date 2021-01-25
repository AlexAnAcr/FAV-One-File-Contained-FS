Public Class Progress
    Private Sub Progress_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
        If Read_data.WindowState = 2 Then
            Left = Read_data.Width / 2 - 240
            Top = Read_data.Height / 2 - 145
        ElseIf Read_data.WindowState = 0 Then
            Left = Read_data.Left + 100
            Top = Read_data.Top + 100
        End If
    End Sub
End Class