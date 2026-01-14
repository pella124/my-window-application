Public Class Form1

    Private Sub SumCalculateBtm_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles SumCalculateBtm.Click
        Dim firstNumber, secondNumber, Result As Double
        firstNumber = firstNumber_txt.Text
        secondNumber = secondNumber_txt.Text
        Result = firstNumber + secondNumber
        Result_txt.Text = Result

    End Sub
End Class
