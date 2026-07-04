<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class DMVTTTT
    Inherits Cyber.From.FrmList

    'Form overrides dispose to clean up the component list.
    <System.Diagnostics.DebuggerNonUserCode()>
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
    <System.Diagnostics.DebuggerStepThrough()>
    Private Sub InitializeComponent()
        Me.TxtSL1 = New ClsTextBox.txtSo_luong()
        Me.LabGia_NT2 = New System.Windows.Forms.Label()
        Me.TxtSL3 = New ClsTextBox.txtSo_luong()
        Me.LabGia_NT = New System.Windows.Forms.Label()
        Me.TxtSL2 = New ClsTextBox.txtSo_luong()
        Me.LabGia = New System.Windows.Forms.Label()
        Me.LabMa_Kho = New System.Windows.Forms.Label()
        Me.TxtTen_Vt = New System.Windows.Forms.TextBox()
        Me.TxtMa_Vt = New Cyber.SmLists.TxtLookup()
        Me.TxtNgay_HL = New ClsTextBox.txtDate()
        Me.Label1 = New System.Windows.Forms.Label()
        CType(Me.TxtMa_Vt.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'ButtExit
        '
        Me.ButtExit.Appearance.ForeColor = System.Drawing.Color.Navy
        Me.ButtExit.Appearance.Options.UseForeColor = True
        Me.ButtExit.Location = New System.Drawing.Point(533, 145)
        Me.ButtExit.TabIndex = 7
        '
        'ButtOK
        '
        Me.ButtOK.Appearance.ForeColor = System.Drawing.Color.Navy
        Me.ButtOK.Appearance.Options.UseForeColor = True
        Me.ButtOK.Location = New System.Drawing.Point(431, 145)
        '
        'TxtMa_Dvcs
        '
        Me.TxtMa_Dvcs.Location = New System.Drawing.Point(325, 151)
        Me.TxtMa_Dvcs.TabIndex = 35
        '
        'ChkActi
        '
        Me.ChkActi.Location = New System.Drawing.Point(110, 155)
        Me.ChkActi.TabIndex = 5
        '
        'GroupBoxLine
        '
        Me.GroupBoxLine.Location = New System.Drawing.Point(2, 135)
        Me.GroupBoxLine.Size = New System.Drawing.Size(631, 9)
        '
        'TxtSL1
        '
        Me.TxtSL1.AllowNegative = True
        Me.TxtSL1.Flags = 7680
        Me.TxtSL1.Font = New System.Drawing.Font("Tahoma", 8.25!)
        Me.TxtSL1.ForeColor = System.Drawing.Color.Navy
        Me.TxtSL1.InputMask = "### ### ### ###.#0"
        Me.TxtSL1.Location = New System.Drawing.Point(120, 59)
        Me.TxtSL1.Margin = New System.Windows.Forms.Padding(2)
        Me.TxtSL1.MaxWholeDigits = 14
        Me.TxtSL1.Name = "TxtSL1"
        Me.TxtSL1.RangeMax = 1.7976931348623157E+308R
        Me.TxtSL1.RangeMin = -1.7976931348623157E+308R
        Me.TxtSL1.Size = New System.Drawing.Size(134, 21)
        Me.TxtSL1.TabIndex = 2
        Me.TxtSL1.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        '
        'LabGia_NT2
        '
        Me.LabGia_NT2.Font = New System.Drawing.Font("Tahoma", 8.25!)
        Me.LabGia_NT2.ForeColor = System.Drawing.Color.Navy
        Me.LabGia_NT2.Location = New System.Drawing.Point(9, 62)
        Me.LabGia_NT2.Name = "LabGia_NT2"
        Me.LabGia_NT2.Size = New System.Drawing.Size(106, 15)
        Me.LabGia_NT2.TabIndex = 409
        Me.LabGia_NT2.Tag = "Price Sale NT"
        Me.LabGia_NT2.Text = "XDV trên 60 lượt xe"
        Me.LabGia_NT2.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'TxtSL3
        '
        Me.TxtSL3.AllowNegative = True
        Me.TxtSL3.Flags = 7680
        Me.TxtSL3.Font = New System.Drawing.Font("Tahoma", 8.25!)
        Me.TxtSL3.ForeColor = System.Drawing.Color.Navy
        Me.TxtSL3.InputMask = "### ### ### ###.#0"
        Me.TxtSL3.Location = New System.Drawing.Point(120, 107)
        Me.TxtSL3.Margin = New System.Windows.Forms.Padding(2)
        Me.TxtSL3.MaxWholeDigits = 14
        Me.TxtSL3.Name = "TxtSL3"
        Me.TxtSL3.RangeMax = 1.7976931348623157E+308R
        Me.TxtSL3.RangeMin = -1.7976931348623157E+308R
        Me.TxtSL3.Size = New System.Drawing.Size(134, 21)
        Me.TxtSL3.TabIndex = 4
        Me.TxtSL3.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        '
        'LabGia_NT
        '
        Me.LabGia_NT.Font = New System.Drawing.Font("Tahoma", 8.25!)
        Me.LabGia_NT.ForeColor = System.Drawing.Color.Navy
        Me.LabGia_NT.Location = New System.Drawing.Point(9, 110)
        Me.LabGia_NT.Name = "LabGia_NT"
        Me.LabGia_NT.Size = New System.Drawing.Size(105, 15)
        Me.LabGia_NT.TabIndex = 413
        Me.LabGia_NT.Tag = "Price NT"
        Me.LabGia_NT.Text = "XDV dưới 20 lượt xe"
        Me.LabGia_NT.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'TxtSL2
        '
        Me.TxtSL2.AllowNegative = True
        Me.TxtSL2.Flags = 7680
        Me.TxtSL2.Font = New System.Drawing.Font("Tahoma", 8.25!)
        Me.TxtSL2.ForeColor = System.Drawing.Color.Navy
        Me.TxtSL2.InputMask = "### ### ### ###.#0"
        Me.TxtSL2.Location = New System.Drawing.Point(120, 83)
        Me.TxtSL2.Margin = New System.Windows.Forms.Padding(2)
        Me.TxtSL2.MaxWholeDigits = 14
        Me.TxtSL2.Name = "TxtSL2"
        Me.TxtSL2.RangeMax = 1.7976931348623157E+308R
        Me.TxtSL2.RangeMin = -1.7976931348623157E+308R
        Me.TxtSL2.Size = New System.Drawing.Size(134, 21)
        Me.TxtSL2.TabIndex = 3
        Me.TxtSL2.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        '
        'LabGia
        '
        Me.LabGia.Font = New System.Drawing.Font("Tahoma", 8.25!)
        Me.LabGia.ForeColor = System.Drawing.Color.Navy
        Me.LabGia.Location = New System.Drawing.Point(9, 86)
        Me.LabGia.Name = "LabGia"
        Me.LabGia.Size = New System.Drawing.Size(119, 15)
        Me.LabGia.TabIndex = 411
        Me.LabGia.Tag = "Price"
        Me.LabGia.Text = "XDV từ 20-60 lượt xe"
        Me.LabGia.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'LabMa_Kho
        '
        Me.LabMa_Kho.Font = New System.Drawing.Font("Tahoma", 8.25!)
        Me.LabMa_Kho.ForeColor = System.Drawing.Color.Navy
        Me.LabMa_Kho.Location = New System.Drawing.Point(9, 39)
        Me.LabMa_Kho.Name = "LabMa_Kho"
        Me.LabMa_Kho.Size = New System.Drawing.Size(105, 15)
        Me.LabMa_Kho.TabIndex = 425
        Me.LabMa_Kho.Tag = "Warehouse"
        Me.LabMa_Kho.Text = "Mã vật tư"
        '
        'TxtTen_Vt
        '
        Me.TxtTen_Vt.BackColor = System.Drawing.Color.White
        Me.TxtTen_Vt.BorderStyle = System.Windows.Forms.BorderStyle.None
        Me.TxtTen_Vt.Enabled = False
        Me.TxtTen_Vt.ForeColor = System.Drawing.Color.Navy
        Me.TxtTen_Vt.Location = New System.Drawing.Point(260, 39)
        Me.TxtTen_Vt.Name = "TxtTen_Vt"
        Me.TxtTen_Vt.ReadOnly = True
        Me.TxtTen_Vt.Size = New System.Drawing.Size(359, 14)
        Me.TxtTen_Vt.TabIndex = 424
        Me.TxtTen_Vt.TabStop = False
        '
        'TxtMa_Vt
        '
        Me.TxtMa_Vt._ActilookupPopup = False
        Me.TxtMa_Vt.CyberActilookupPopup = True
        Me.TxtMa_Vt.Dv_ListDetail = Nothing
        Me.TxtMa_Vt.Dv_Master = Nothing
        Me.TxtMa_Vt.FilterClient = ""
        Me.TxtMa_Vt.FilterSQL = ""
        Me.TxtMa_Vt.Location = New System.Drawing.Point(120, 36)
        Me.TxtMa_Vt.Name = "TxtMa_Vt"
        Me.TxtMa_Vt.Properties.Appearance.ForeColor = System.Drawing.Color.Navy
        Me.TxtMa_Vt.Properties.Appearance.Options.UseForeColor = True
        Me.TxtMa_Vt.Properties.TextEditStyle = DevExpress.XtraEditors.Controls.TextEditStyles.Standard
        Me.TxtMa_Vt.Size = New System.Drawing.Size(134, 20)
        Me.TxtMa_Vt.TabIndex = 1
        Me.TxtMa_Vt.Table_Name = ""
        '
        'TxtNgay_HL
        '
        Me.TxtNgay_HL.Flags = 65536
        Me.TxtNgay_HL.Font = New System.Drawing.Font("Tahoma", 8.25!)
        Me.TxtNgay_HL.ForeColor = System.Drawing.Color.Navy
        Me.TxtNgay_HL.isEmpty = True
        Me.TxtNgay_HL.Location = New System.Drawing.Point(120, 12)
        Me.TxtNgay_HL.MaskDate = "dd/MM/yyyy"
        Me.TxtNgay_HL.MaxLength = 10
        Me.TxtNgay_HL.Name = "TxtNgay_HL"
        Me.TxtNgay_HL.RangeMax = New Date(9998, 12, 31, 0, 0, 0, 0)
        Me.TxtNgay_HL.RangeMin = New Date(1900, 1, 1, 0, 0, 0, 0)
        Me.TxtNgay_HL.ShowDayBeforeMonth = False
        Me.TxtNgay_HL.Size = New System.Drawing.Size(134, 21)
        Me.TxtNgay_HL.TabIndex = 0
        Me.TxtNgay_HL.Text = "__/__/____"
        Me.TxtNgay_HL.Value = New Date(1900, 1, 1, 0, 0, 0, 0)
        '
        'Label1
        '
        Me.Label1.Font = New System.Drawing.Font("Tahoma", 8.25!)
        Me.Label1.ForeColor = System.Drawing.Color.Navy
        Me.Label1.Location = New System.Drawing.Point(9, 18)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(105, 15)
        Me.Label1.TabIndex = 427
        Me.Label1.Tag = "Warehouse"
        Me.Label1.Text = "Ngày hiệu lực"
        '
        'DMVTTTT
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.BackColor = System.Drawing.Color.White
        Me.ClientSize = New System.Drawing.Size(635, 178)
        Me.Controls.Add(Me.Label1)
        Me.Controls.Add(Me.TxtNgay_HL)
        Me.Controls.Add(Me.LabMa_Kho)
        Me.Controls.Add(Me.TxtTen_Vt)
        Me.Controls.Add(Me.TxtMa_Vt)
        Me.Controls.Add(Me.TxtSL3)
        Me.Controls.Add(Me.LabGia_NT)
        Me.Controls.Add(Me.TxtSL2)
        Me.Controls.Add(Me.LabGia)
        Me.Controls.Add(Me.TxtSL1)
        Me.Controls.Add(Me.LabGia_NT2)
        Me.KeyPreview = True
        Me.MinimumSize = New System.Drawing.Size(489, 181)
        Me.Name = "DMVTTTT"
        Me.Text = "Danh mục vật tư"
        Me.Controls.SetChildIndex(Me.LabGia_NT2, 0)
        Me.Controls.SetChildIndex(Me.TxtSL1, 0)
        Me.Controls.SetChildIndex(Me.LabGia, 0)
        Me.Controls.SetChildIndex(Me.TxtSL2, 0)
        Me.Controls.SetChildIndex(Me.LabGia_NT, 0)
        Me.Controls.SetChildIndex(Me.TxtSL3, 0)
        Me.Controls.SetChildIndex(Me.TxtMa_Vt, 0)
        Me.Controls.SetChildIndex(Me.TxtTen_Vt, 0)
        Me.Controls.SetChildIndex(Me.LabMa_Kho, 0)
        Me.Controls.SetChildIndex(Me.GroupBoxLine, 0)
        Me.Controls.SetChildIndex(Me.TxtMa_Dvcs, 0)
        Me.Controls.SetChildIndex(Me.ChkActi, 0)
        Me.Controls.SetChildIndex(Me.ButtExit, 0)
        Me.Controls.SetChildIndex(Me.ButtOK, 0)
        Me.Controls.SetChildIndex(Me.TxtNgay_HL, 0)
        Me.Controls.SetChildIndex(Me.Label1, 0)
        CType(Me.TxtMa_Vt.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub
    Friend WithEvents TxtSL1 As ClsTextBox.txtSo_luong
    Friend WithEvents LabGia_NT2 As System.Windows.Forms.Label
    Friend WithEvents TxtSL3 As ClsTextBox.txtSo_luong
    Friend WithEvents LabGia_NT As System.Windows.Forms.Label
    Friend WithEvents TxtSL2 As ClsTextBox.txtSo_luong
    Friend WithEvents LabGia As System.Windows.Forms.Label
    Friend WithEvents LabMa_Kho As System.Windows.Forms.Label
    Friend WithEvents TxtTen_Vt As System.Windows.Forms.TextBox
    Friend WithEvents TxtMa_Vt As Cyber.SmLists.TxtLookup
    Friend WithEvents TxtNgay_HL As ClsTextBox.txtDate
    Friend WithEvents Label1 As Windows.Forms.Label
End Class
