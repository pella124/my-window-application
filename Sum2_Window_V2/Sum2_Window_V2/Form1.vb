Public Class Form1

    Private Sub SumCalculateBtm_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles SumCalculateBtm.Click
        Dim firstnumber, secondnumber, result As Double
        firstnumber = firstNumber_txt.Text
        secondnumber = secondNumber_txt.Text
        result = firstnumber + secondnumber
        Result_txt.Text = result

    End Sub
End Class
