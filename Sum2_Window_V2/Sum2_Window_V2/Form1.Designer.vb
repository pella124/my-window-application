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
        Me.Label1 = New System.Windows.Forms.Label()
        Me.SumCalculateBtm = New Guna.UI2.WinForms.Guna2Button()
        Me.firstNumber_txt = New Guna.UI2.WinForms.Guna2TextBox()
        Me.Label2 = New System.Windows.Forms.Label()
        Me.Label3 = New System.Windows.Forms.Label()
        Me.secondNumber_txt = New Guna.UI2.WinForms.Guna2TextBox()
        Me.Label4 = New System.Windows.Forms.Label()
        Me.Result_txt = New Guna.UI2.WinForms.Guna2TextBox()
        Me.SuspendLayout()
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label1.ForeColor = System.Drawing.Color.Navy
        Me.Label1.Location = New System.Drawing.Point(103, 24)
        Me.Label1.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(214, 20)
        Me.Label1.TabIndex = 0
        Me.Label1.Text = "SUM OF TWO NUMBERS"
        '
        'SumCalculateBtm
        '
        Me.SumCalculateBtm.CheckedState.Parent = Me.SumCalculateBtm
        Me.SumCalculateBtm.CustomImages.Parent = Me.SumCalculateBtm
        Me.SumCalculateBtm.FillColor = System.Drawing.Color.Navy
        Me.SumCalculateBtm.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.SumCalculateBtm.ForeColor = System.Drawing.Color.White
        Me.SumCalculateBtm.HoverState.Parent = Me.SumCalculateBtm
        Me.SumCalculateBtm.Location = New System.Drawing.Point(108, 265)
        Me.SumCalculateBtm.Margin = New System.Windows.Forms.Padding(4, 3, 4, 3)
        Me.SumCalculateBtm.Name = "SumCalculateBtm"
        Me.SumCalculateBtm.ShadowDecoration.Parent = Me.SumCalculateBtm
        Me.SumCalculateBtm.Size = New System.Drawing.Size(183, 33)
        Me.SumCalculateBtm.TabIndex = 1
        Me.SumCalculateBtm.Text = "Calculate"
        '
        'firstNumber_txt
        '
        Me.firstNumber_txt.Cursor = System.Windows.Forms.Cursors.IBeam
        Me.firstNumber_txt.DefaultText = ""
        Me.firstNumber_txt.DisabledState.BorderColor = System.Drawing.Color.FromArgb(CType(CType(208, Byte), Integer), CType(CType(208, Byte), Integer), CType(CType(208, Byte), Integer))
        Me.firstNumber_txt.DisabledState.FillColor = System.Drawing.Color.FromArgb(CType(CType(226, Byte), Integer), CType(CType(226, Byte), Integer), CType(CType(226, Byte), Integer))
        Me.firstNumber_txt.DisabledState.ForeColor = System.Drawing.Color.FromArgb(CType(CType(138, Byte), Integer), CType(CType(138, Byte), Integer), CType(CType(138, Byte), Integer))
        Me.firstNumber_txt.DisabledState.Parent = Me.firstNumber_txt
        Me.firstNumber_txt.DisabledState.PlaceholderForeColor = System.Drawing.Color.FromArgb(CType(CType(138, Byte), Integer), CType(CType(138, Byte), Integer), CType(CType(138, Byte), Integer))
        Me.firstNumber_txt.FocusedState.BorderColor = System.Drawing.Color.FromArgb(CType(CType(94, Byte), Integer), CType(CType(148, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.firstNumber_txt.FocusedState.Parent = Me.firstNumber_txt
        Me.firstNumber_txt.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.firstNumber_txt.ForeColor = System.Drawing.Color.Black
        Me.firstNumber_txt.HoverState.BorderColor = System.Drawing.Color.FromArgb(CType(CType(94, Byte), Integer), CType(CType(148, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.firstNumber_txt.HoverState.Parent = Me.firstNumber_txt
        Me.firstNumber_txt.Location = New System.Drawing.Point(108, 108)
        Me.firstNumber_txt.Margin = New System.Windows.Forms.Padding(5, 6, 5, 6)
        Me.firstNumber_txt.Name = "firstNumber_txt"
        Me.firstNumber_txt.PasswordChar = Global.Microsoft.VisualBasic.ChrW(0)
        Me.firstNumber_txt.PlaceholderText = ""
        Me.firstNumber_txt.SelectedText = ""
        Me.firstNumber_txt.ShadowDecoration.Parent = Me.firstNumber_txt
        Me.firstNumber_txt.Size = New System.Drawing.Size(183, 33)
        Me.firstNumber_txt.TabIndex = 2
        '
        'Label2
        '
        Me.Label2.AutoSize = True
        Me.Label2.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.Label2.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label2.ForeColor = System.Drawing.Color.Black
        Me.Label2.Location = New System.Drawing.Point(103, 69)
        Me.Label2.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(161, 20)
        Me.Label2.TabIndex = 3
        Me.Label2.Text = "Enter First Number"
        '
        'Label3
        '
        Me.Label3.AutoSize = True
        Me.Label3.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.Label3.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label3.ForeColor = System.Drawing.Color.Black
        Me.Label3.Location = New System.Drawing.Point(103, 168)
        Me.Label3.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.Label3.Name = "Label3"
        Me.Label3.Size = New System.Drawing.Size(186, 20)
        Me.Label3.TabIndex = 4
        Me.Label3.Text = "Enter Second Number"
        '
        'secondNumber_txt
        '
        Me.secondNumber_txt.Cursor = System.Windows.Forms.Cursors.IBeam
        Me.secondNumber_txt.DefaultText = ""
        Me.secondNumber_txt.DisabledState.BorderColor = System.Drawing.Color.FromArgb(CType(CType(208, Byte), Integer), CType(CType(208, Byte), Integer), CType(CType(208, Byte), Integer))
        Me.secondNumber_txt.DisabledState.FillColor = System.Drawing.Color.FromArgb(CType(CType(226, Byte), Integer), CType(CType(226, Byte), Integer), CType(CType(226, Byte), Integer))
        Me.secondNumber_txt.DisabledState.ForeColor = System.Drawing.Color.FromArgb(CType(CType(138, Byte), Integer), CType(CType(138, Byte), Integer), CType(CType(138, Byte), Integer))
        Me.secondNumber_txt.DisabledState.Parent = Me.secondNumber_txt
        Me.secondNumber_txt.DisabledState.PlaceholderForeColor = System.Drawing.Color.FromArgb(CType(CType(138, Byte), Integer), CType(CType(138, Byte), Integer), CType(CType(138, Byte), Integer))
        Me.secondNumber_txt.FocusedState.BorderColor = System.Drawing.Color.FromArgb(CType(CType(94, Byte), Integer), CType(CType(148, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.secondNumber_txt.FocusedState.Parent = Me.secondNumber_txt
        Me.secondNumber_txt.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.secondNumber_txt.ForeColor = System.Drawing.Color.Black
        Me.secondNumber_txt.HoverState.BorderColor = System.Drawing.Color.FromArgb(CType(CType(94, Byte), Integer), CType(CType(148, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.secondNumber_txt.HoverState.Parent = Me.secondNumber_txt
        Me.secondNumber_txt.Location = New System.Drawing.Point(108, 196)
        Me.secondNumber_txt.Margin = New System.Windows.Forms.Padding(5, 6, 5, 6)
        Me.secondNumber_txt.Name = "secondNumber_txt"
        Me.secondNumber_txt.PasswordChar = Global.Microsoft.VisualBasic.ChrW(0)
        Me.secondNumber_txt.PlaceholderText = ""
        Me.secondNumber_txt.SelectedText = ""
        Me.secondNumber_txt.ShadowDecoration.Parent = Me.secondNumber_txt
        Me.secondNumber_txt.Size = New System.Drawing.Size(183, 33)
        Me.secondNumber_txt.TabIndex = 5
        '
        'Label4
        '
        Me.Label4.AutoSize = True
        Me.Label4.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.Label4.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label4.ForeColor = System.Drawing.Color.Black
        Me.Label4.Location = New System.Drawing.Point(154, 329)
        Me.Label4.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.Label4.Name = "Label4"
        Me.Label4.Size = New System.Drawing.Size(61, 20)
        Me.Label4.TabIndex = 6
        Me.Label4.Text = "Result"
        '
        'Result_txt
        '
        Me.Result_txt.Cursor = System.Windows.Forms.Cursors.IBeam
        Me.Result_txt.DefaultText = ""
        Me.Result_txt.DisabledState.BorderColor = System.Drawing.Color.FromArgb(CType(CType(208, Byte), Integer), CType(CType(208, Byte), Integer), CType(CType(208, Byte), Integer))
        Me.Result_txt.DisabledState.FillColor = System.Drawing.Color.FromArgb(CType(CType(226, Byte), Integer), CType(CType(226, Byte), Integer), CType(CType(226, Byte), Integer))
        Me.Result_txt.DisabledState.ForeColor = System.Drawing.Color.FromArgb(CType(CType(138, Byte), Integer), CType(CType(138, Byte), Integer), CType(CType(138, Byte), Integer))
        Me.Result_txt.DisabledState.Parent = Me.Result_txt
        Me.Result_txt.DisabledState.PlaceholderForeColor = System.Drawing.Color.FromArgb(CType(CType(138, Byte), Integer), CType(CType(138, Byte), Integer), CType(CType(138, Byte), Integer))
        Me.Result_txt.FocusedState.BorderColor = System.Drawing.Color.FromArgb(CType(CType(94, Byte), Integer), CType(CType(148, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.Result_txt.FocusedState.Parent = Me.Result_txt
        Me.Result_txt.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Result_txt.ForeColor = System.Drawing.Color.Black
        Me.Result_txt.HoverState.BorderColor = System.Drawing.Color.FromArgb(CType(CType(94, Byte), Integer), CType(CType(148, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.Result_txt.HoverState.Parent = Me.Result_txt
        Me.Result_txt.Location = New System.Drawing.Point(108, 356)
        Me.Result_txt.Margin = New System.Windows.Forms.Padding(5, 6, 5, 6)
        Me.Result_txt.Name = "Result_txt"
        Me.Result_txt.PasswordChar = Global.Microsoft.VisualBasic.ChrW(0)
        Me.Result_txt.PlaceholderText = ""
        Me.Result_txt.SelectedText = ""
        Me.Result_txt.ShadowDecoration.Parent = Me.Result_txt
        Me.Result_txt.Size = New System.Drawing.Size(183, 33)
        Me.Result_txt.TabIndex = 7
        '
        'Form1
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(11.0!, 22.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(462, 433)
        Me.Controls.Add(Me.Result_txt)
        Me.Controls.Add(Me.Label4)
        Me.Controls.Add(Me.secondNumber_txt)
        Me.Controls.Add(Me.Label3)
        Me.Controls.Add(Me.Label2)
        Me.Controls.Add(Me.firstNumber_txt)
        Me.Controls.Add(Me.SumCalculateBtm)
        Me.Controls.Add(Me.Label1)
        Me.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.ForeColor = System.Drawing.Color.Black
        Me.Icon = CType(resources.GetObject("$this.Icon"), System.Drawing.Icon)
        Me.Margin = New System.Windows.Forms.Padding(4, 3, 4, 3)
        Me.MaximizeBox = False
        Me.Name = "Form1"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "Sum"
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub
    Friend WithEvents Label1 As System.Windows.Forms.Label
    Friend WithEvents SumCalculateBtm As Guna.UI2.WinForms.Guna2Button
    Friend WithEvents firstNumber_txt As Guna.UI2.WinForms.Guna2TextBox
    Friend WithEvents Label2 As System.Windows.Forms.Label
    Friend WithEvents Label3 As System.Windows.Forms.Label
    Friend WithEvents secondNumber_txt As Guna.UI2.WinForms.Guna2TextBox
    Friend WithEvents Label4 As System.Windows.Forms.Label
    Friend WithEvents Result_txt As Guna.UI2.WinForms.Guna2TextBox

End Class
