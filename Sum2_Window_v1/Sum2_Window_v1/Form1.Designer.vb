<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class Form1
    Inherits System.Windows.Forms.Form

    'Form overrides dispose to clean up the component list.
    <System.Diagnostics.DebuggerNonUserCode()> _
    Protected Overrides Sub Dispose(ByVal disposing As Boolean)
        Try
            If disposing AndAlso components IsNot Nothing Then
                components.Dispose()
            End If
        Finally
            MyBase.Dispose(disposing)
        End Try
    End Sub

    'Required by the Windows Form Designer
    Private components As System.ComponentModel.IContainer

    'NOTE: The following procedure is required by the Windows Form Designer
    'It can be modified using the Windows Form Designer.  
    'Do not modify it using the code editor.
    <System.Diagnostics.DebuggerStepThrough()> _
    Private Sub InitializeComponent()
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(Form1))
        Me.SumCalculateBtm = New System.Windows.Forms.Button()
        Me.Label1 = New System.Windows.Forms.Label()
        Me.Label2 = New System.Windows.Forms.Label()
        Me.Label3 = New System.Windows.Forms.Label()
        Me.secondNumber_txt = New System.Windows.Forms.TextBox()
        Me.firstNumber_txt = New System.Windows.Forms.TextBox()
        Me.Label4 = New System.Windows.Forms.Label()
        Me.Result_txt = New System.Windows.Forms.TextBox()
        Me.SuspendLayout()
        '
        'SumCalculateBtm
        '
        Me.SumCalculateBtm.BackColor = System.Drawing.Color.Navy
        Me.SumCalculateBtm.FlatAppearance.BorderSize = 0
        Me.SumCalculateBtm.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.SumCalculateBtm.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.SumCalculateBtm.ForeColor = System.Drawing.Color.White
        Me.SumCalculateBtm.Location = New System.Drawing.Point(76, 207)
        Me.SumCalculateBtm.Name = "SumCalculateBtm"
        Me.SumCalculateBtm.Size = New System.Drawing.Size(150, 30)
        Me.SumCalculateBtm.TabIndex = 0
        Me.SumCalculateBtm.Text = "Calculate"
        Me.SumCalculateBtm.UseVisualStyleBackColor = False
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label1.ForeColor = System.Drawing.Color.Navy
        Me.Label1.Location = New System.Drawing.Point(72, 24)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(214, 20)
        Me.Label1.TabIndex = 1
        Me.Label1.Text = "SUM OF TWO NUMBERS"
        '
        'Label2
        '
        Me.Label2.AutoSize = True
        Me.Label2.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label2.ForeColor = System.Drawing.Color.Black
        Me.Label2.Location = New System.Drawing.Point(72, 60)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(179, 22)
        Me.Label2.TabIndex = 3
        Me.Label2.Text = "Enter First Number"
        '
        'Label3
        '
        Me.Label3.AutoSize = True
        Me.Label3.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label3.Location = New System.Drawing.Point(72, 126)
        Me.Label3.Name = "Label3"
        Me.Label3.Size = New System.Drawing.Size(195, 22)
        Me.Label3.TabIndex = 4
        Me.Label3.Text = "Enter Scond Number"
        '
        'secondNumber_txt
        '
        Me.secondNumber_txt.BorderStyle = System.Windows.Forms.BorderStyle.None
        Me.secondNumber_txt.Font = New System.Drawing.Font("Microsoft Sans Serif", 10.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.secondNumber_txt.Location = New System.Drawing.Point(76, 151)
        Me.secondNumber_txt.Multiline = True
        Me.secondNumber_txt.Name = "secondNumber_txt"
        Me.secondNumber_txt.Size = New System.Drawing.Size(150, 30)
        Me.secondNumber_txt.TabIndex = 5
        '
        'firstNumber_txt
        '
        Me.firstNumber_txt.BorderStyle = System.Windows.Forms.BorderStyle.None
        Me.firstNumber_txt.Font = New System.Drawing.Font("Microsoft Sans Serif", 10.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.firstNumber_txt.Location = New System.Drawing.Point(76, 85)
        Me.firstNumber_txt.Multiline = True
        Me.firstNumber_txt.Name = "firstNumber_txt"
        Me.firstNumber_txt.Size = New System.Drawing.Size(150, 30)
        Me.firstNumber_txt.TabIndex = 7
        '
        'Label4
        '
        Me.Label4.AutoSize = True
        Me.Label4.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label4.Location = New System.Drawing.Point(72, 267)
        Me.Label4.Name = "Label4"
        Me.Label4.Size = New System.Drawing.Size(67, 22)
        Me.Label4.TabIndex = 8
        Me.Label4.Text = "Result"
        '
        'Result_txt
        '
        Me.Result_txt.BorderStyle = System.Windows.Forms.BorderStyle.None
        Me.Result_txt.Font = New System.Drawing.Font("Microsoft Sans Serif", 10.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Result_txt.Location = New System.Drawing.Point(76, 303)
        Me.Result_txt.Multiline = True
        Me.Result_txt.Name = "Result_txt"
        Me.Result_txt.Size = New System.Drawing.Size(150, 30)
        Me.Result_txt.TabIndex = 9
        '
        'Form1
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(9.0!, 20.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(358, 374)
        Me.Controls.Add(Me.Result_txt)
        Me.Controls.Add(Me.Label4)
        Me.Controls.Add(Me.firstNumber_txt)
        Me.Controls.Add(Me.secondNumber_txt)
        Me.Controls.Add(Me.Label3)
        Me.Controls.Add(Me.Label2)
        Me.Controls.Add(Me.Label1)
        Me.Controls.Add(Me.SumCalculateBtm)
        Me.Icon = CType(resources.GetObject("$this.Icon"), System.Drawing.Icon)
        Me.Name = "Form1"
        Me.Text = "Sum2"
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub
    Friend WithEvents SumCalculateBtm As System.Windows.Forms.Button
    Friend WithEvents Label1 As System.Windows.Forms.Label
    Friend WithEvents Label2 As System.Windows.Forms.Label
    Friend WithEvents Label3 As System.Windows.Forms.Label
    Friend WithEvents secondNumber_txt As System.Windows.Forms.TextBox
    Friend WithEvents firstNumber_txt As System.Windows.Forms.TextBox
    Friend WithEvents Label4 As System.Windows.Forms.Label
    Friend WithEvents Result_txt As System.Windows.Forms.TextBox

End Class
