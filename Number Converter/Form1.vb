Public Class Form1
    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles btnEnter.Click
        Try
            Dim num As Integer = txTextbox.Text
            RstResult.Text = Convert.ToInt32(num)
        Catch Ex As Exception
            RstResult.Text = "Enter a valid input!"
        Catch ex As Exception
        End Try
    End Sub
End Class
