<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class DMLyDoHuy
    Inherits Cyber.From.FrmList

    'Form overrides dispose to clean up the component list.
    <System.Diagnostics.DebuggerNonUserCode()> _
    Protected Overrides Sub Dispose(ByVal disposing As Boolean)
        If disposing AndAlso components IsNot Nothing Then
            components.Dispose()
        End If
        MyBase.Dispose(disposing)
    End Sub

    'Required by the Windows Form Designer
    Private components As System.ComponentModel.IContainer

    'NOTE: The following procedure is required by the Windows Form Designer
    'It can be modified using the Windows Form Designer.  
    'Do not modify it using the code editor.
    <System.Diagnostics.DebuggerStepThrough()> _
    Private Sub InitializeComponent()
        Me.LabMa_Post = New System.Windows.Forms.Label()
        Me.TxtMa_Loi = New System.Windows.Forms.TextBox()
        Me.TxtTen_Loi = New System.Windows.Forms.TextBox()
        Me.LabTen_BP = New System.Windows.Forms.Label()
        Me.TxtTen_Loi2 = New System.Windows.Forms.TextBox()
        Me.LabTen_BP2 = New System.Windows.Forms.Label()
        Me.SuspendLayout()
        '
        'ButtExit
        '
        Me.ButtExit.Appearance.ForeColor = System.Drawing.Color.Navy
        Me.ButtExit.Appearance.Options.UseForeColor = True
        Me.ButtExit.Location = New System.Drawing.Point(682, 87)
        Me.ButtExit.TabIndex = 6
        '
        'ButtOK
        '
        Me.ButtOK.Appearance.ForeColor = System.Drawing.Color.Navy
        Me.ButtOK.Appearance.Options.UseForeColor = True
        Me.ButtOK.Location = New System.Drawing.Point(580, 87)
        Me.ButtOK.TabIndex = 5
        '
        'TxtMa_Dvcs
        '
        Me.TxtMa_Dvcs.Location = New System.Drawing.Point(474, 93)
        Me.TxtMa_Dvcs.TabIndex = 5
        '
        'ChkActi
        '
        Me.ChkActi.Location = New System.Drawing.Point(110, 97)
        Me.ChkActi.TabIndex = 4
        '
        'GroupBoxLine
        '
        Me.GroupBoxLine.Location = New System.Drawing.Point(2, 77)
        Me.GroupBoxLine.TabIndex = 3
        '
        'LabMa_Post
        '
        Me.LabMa_Post.Location = New System.Drawing.Point(5, 8)
        Me.LabMa_Post.Name = "LabMa_Post"
        Me.LabMa_Post.Size = New System.Drawing.Size(100, 13)
        Me.LabMa_Post.TabIndex = 10
        Me.LabMa_Post.Tag = "Currency"
        Me.LabMa_Post.Text = "Mã Hủy"
        '
        'TxtMa_Loi
        '
        Me.TxtMa_Loi.CharacterCasing = System.Windows.Forms.CharacterCasing.Upper
        Me.TxtMa_Loi.ForeColor = System.Drawing.Color.Navy
        Me.TxtMa_Loi.Location = New System.Drawing.Point(110, 4)
        Me.TxtMa_Loi.Name = "TxtMa_Loi"
        Me.TxtMa_Loi.Size = New System.Drawing.Size(149, 21)
        Me.TxtMa_Loi.TabIndex = 0
        '
        'TxtTen_Loi
        '
        Me.TxtTen_Loi.ForeColor = System.Drawing.Color.Navy
        Me.TxtTen_Loi.Location = New System.Drawing.Point(110, 27)
        Me.TxtTen_Loi.Name = "TxtTen_Loi"
        Me.TxtTen_Loi.Size = New System.Drawing.Size(672, 21)
        Me.TxtTen_Loi.TabIndex = 1
        '
        'LabTen_BP
        '
        Me.LabTen_BP.Location = New System.Drawing.Point(5, 31)
        Me.LabTen_BP.Name = "LabTen_BP"
        Me.LabTen_BP.Size = New System.Drawing.Size(100, 13)
        Me.LabTen_BP.TabIndex = 12
        Me.LabTen_BP.Tag = "Name"
        Me.LabTen_BP.Text = "Lý do hủy"
        '
        'TxtTen_Loi2
        '
        Me.TxtTen_Loi2.ForeColor = System.Drawing.Color.Navy
        Me.TxtTen_Loi2.Location = New System.Drawing.Point(110, 50)
        Me.TxtTen_Loi2.Name = "TxtTen_Loi2"
        Me.TxtTen_Loi2.Size = New System.Drawing.Size(672, 21)
        Me.TxtTen_Loi2.TabIndex = 2
        '
        'LabTen_BP2
        '
        Me.LabTen_BP2.Location = New System.Drawing.Point(5, 54)
        Me.LabTen_BP2.Name = "LabTen_BP2"
        Me.LabTen_BP2.Size = New System.Drawing.Size(100, 13)
        Me.LabTen_BP2.TabIndex = 14
        Me.LabTen_BP2.Tag = "English name"
        Me.LabTen_BP2.Text = "Tên tiếng anh"
        '
        'DMLyDoHuy
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.ClientSize = New System.Drawing.Size(784, 120)
        Me.Controls.Add(Me.TxtTen_Loi2)
        Me.Controls.Add(Me.LabTen_BP2)
        Me.Controls.Add(Me.TxtTen_Loi)
        Me.Controls.Add(Me.LabTen_BP)
        Me.Controls.Add(Me.TxtMa_Loi)
        Me.Controls.Add(Me.LabMa_Post)
        Me.KeyPreview = True
        Me.MinimumSize = New System.Drawing.Size(490, 100)
        Me.Name = "DMLyDoHuy"
        Me.Controls.SetChildIndex(Me.GroupBoxLine, 0)
        Me.Controls.SetChildIndex(Me.TxtMa_Dvcs, 0)
        Me.Controls.SetChildIndex(Me.ChkActi, 0)
        Me.Controls.SetChildIndex(Me.ButtExit, 0)
        Me.Controls.SetChildIndex(Me.ButtOK, 0)
        Me.Controls.SetChildIndex(Me.LabMa_Post, 0)
        Me.Controls.SetChildIndex(Me.TxtMa_Loi, 0)
        Me.Controls.SetChildIndex(Me.LabTen_BP, 0)
        Me.Controls.SetChildIndex(Me.TxtTen_Loi, 0)
        Me.Controls.SetChildIndex(Me.LabTen_BP2, 0)
        Me.Controls.SetChildIndex(Me.TxtTen_Loi2, 0)
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub
    Friend WithEvents LabMa_Post As System.Windows.Forms.Label
    Friend WithEvents TxtMa_Loi As System.Windows.Forms.TextBox
    Friend WithEvents TxtTen_Loi As System.Windows.Forms.TextBox
    Friend WithEvents LabTen_BP As System.Windows.Forms.Label
    Friend WithEvents TxtTen_Loi2 As System.Windows.Forms.TextBox
    Friend WithEvents LabTen_BP2 As System.Windows.Forms.Label

End Class
