<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class RO_TH_Son
    Inherits Cyber.From.FilterReport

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
        Me.TxtM_Ngay_Ct1 = New ClsTextBox.txtDate1()
        Me.TxtM_Ngay_Ct2 = New ClsTextBox.txtDate1()
        Me.LabM_Ngay_Ct1 = New System.Windows.Forms.Label()
        Me.LabM_Ngay_Ct2 = New System.Windows.Forms.Label()
        Me.GroupBoxLine = New System.Windows.Forms.GroupBox()
        Me.LabSo_Ct1 = New System.Windows.Forms.Label()
        Me.Label10 = New System.Windows.Forms.Label()
        Me.TxtTen_Kx = New System.Windows.Forms.TextBox()
        Me.TxtMa_KX = New Cyber.SmLists.TxtLookup()
        Me.TxtSo_RO = New System.Windows.Forms.TextBox()
        Me.TxtNh_Kx1 = New Cyber.SmLists.TxtLookup()
        Me.Label17 = New System.Windows.Forms.Label()
        Me.TxtTen_Nh_Kx4 = New System.Windows.Forms.TextBox()
        Me.TxtNh_Kx4 = New Cyber.SmLists.TxtLookup()
        Me.Label18 = New System.Windows.Forms.Label()
        Me.TxtTen_Nh_Kx3 = New System.Windows.Forms.TextBox()
        Me.TxtNh_Kx3 = New Cyber.SmLists.TxtLookup()
        Me.Label19 = New System.Windows.Forms.Label()
        Me.TxtTen_Nh_Kx2 = New System.Windows.Forms.TextBox()
        Me.Label20 = New System.Windows.Forms.Label()
        Me.TxtTen_Nh_Kx1 = New System.Windows.Forms.TextBox()
        Me.TxtNh_Kx2 = New Cyber.SmLists.TxtLookup()
        CType(Me.TxtMa_KX.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.TxtNh_Kx1.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.TxtNh_Kx4.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.TxtNh_Kx3.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.TxtNh_Kx2.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'ButtExit
        '
        Me.ButtExit.Appearance.ForeColor = System.Drawing.Color.Navy
        Me.ButtExit.Appearance.Options.UseForeColor = True
        Me.ButtExit.Location = New System.Drawing.Point(571, 188)
        Me.ButtExit.TabIndex = 19
        '
        'CBBMa_Dvcs
        '
        Me.CBBMa_Dvcs.Anchor = CType(((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.CBBMa_Dvcs.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.CBBMa_Dvcs.Location = New System.Drawing.Point(107, 153)
        Me.CBBMa_Dvcs.Size = New System.Drawing.Size(560, 21)
        Me.CBBMa_Dvcs.TabIndex = 17
        '
        'Label1
        '
        Me.Label1.Location = New System.Drawing.Point(15, 156)
        Me.Label1.Size = New System.Drawing.Size(62, 13)
        '
        'ButtOK
        '
        Me.ButtOK.Appearance.ForeColor = System.Drawing.Color.Navy
        Me.ButtOK.Appearance.Options.UseForeColor = True
        Me.ButtOK.Location = New System.Drawing.Point(467, 188)
        Me.ButtOK.TabIndex = 18
        '
        'LabLoai_NT
        '
        Me.LabLoai_NT.Location = New System.Drawing.Point(15, 129)
        Me.LabLoai_NT.Size = New System.Drawing.Size(62, 13)
        '
        'ChkVND
        '
        Me.ChkVND.Location = New System.Drawing.Point(107, 129)
        Me.ChkVND.TabIndex = 15
        '
        'ChkNT
        '
        Me.ChkNT.Location = New System.Drawing.Point(221, 129)
        Me.ChkNT.TabIndex = 16
        '
        'TxtM_Ngay_Ct1
        '
        Me.TxtM_Ngay_Ct1.Flags = 0
        Me.TxtM_Ngay_Ct1.ForeColor = System.Drawing.Color.Navy
        Me.TxtM_Ngay_Ct1.IsAllowResize = False
        Me.TxtM_Ngay_Ct1.isEmpty = True
        Me.TxtM_Ngay_Ct1.Location = New System.Drawing.Point(107, 7)
        Me.TxtM_Ngay_Ct1.Margin = New System.Windows.Forms.Padding(0)
        Me.TxtM_Ngay_Ct1.MaskDate = "dd/MM/yyyy"
        Me.TxtM_Ngay_Ct1.MaxLength = 10
        Me.TxtM_Ngay_Ct1.Name = "TxtM_Ngay_Ct1"
        Me.TxtM_Ngay_Ct1.RangeMax = New Date(CType(0, Long))
        Me.TxtM_Ngay_Ct1.RangeMin = New Date(CType(0, Long))
        Me.TxtM_Ngay_Ct1.ShowDayBeforeMonth = False
        Me.TxtM_Ngay_Ct1.Size = New System.Drawing.Size(114, 21)
        Me.TxtM_Ngay_Ct1.TabIndex = 0
        Me.TxtM_Ngay_Ct1.Text = "__/__/____"
        Me.TxtM_Ngay_Ct1.Value = New Date(1900, 1, 1, 0, 0, 0, 0)
        '
        'TxtM_Ngay_Ct2
        '
        Me.TxtM_Ngay_Ct2.Flags = 0
        Me.TxtM_Ngay_Ct2.ForeColor = System.Drawing.Color.Navy
        Me.TxtM_Ngay_Ct2.IsAllowResize = False
        Me.TxtM_Ngay_Ct2.isEmpty = True
        Me.TxtM_Ngay_Ct2.Location = New System.Drawing.Point(320, 7)
        Me.TxtM_Ngay_Ct2.Margin = New System.Windows.Forms.Padding(0)
        Me.TxtM_Ngay_Ct2.MaskDate = "dd/MM/yyyy"
        Me.TxtM_Ngay_Ct2.MaxLength = 10
        Me.TxtM_Ngay_Ct2.Name = "TxtM_Ngay_Ct2"
        Me.TxtM_Ngay_Ct2.RangeMax = New Date(CType(0, Long))
        Me.TxtM_Ngay_Ct2.RangeMin = New Date(CType(0, Long))
        Me.TxtM_Ngay_Ct2.ShowDayBeforeMonth = False
        Me.TxtM_Ngay_Ct2.Size = New System.Drawing.Size(114, 21)
        Me.TxtM_Ngay_Ct2.TabIndex = 1
        Me.TxtM_Ngay_Ct2.Text = "__/__/____"
        Me.TxtM_Ngay_Ct2.Value = New Date(1900, 1, 1, 0, 0, 0, 0)
        '
        'LabM_Ngay_Ct1
        '
        Me.LabM_Ngay_Ct1.AutoSize = True
        Me.LabM_Ngay_Ct1.Location = New System.Drawing.Point(15, 10)
        Me.LabM_Ngay_Ct1.Name = "LabM_Ngay_Ct1"
        Me.LabM_Ngay_Ct1.Size = New System.Drawing.Size(47, 13)
        Me.LabM_Ngay_Ct1.TabIndex = 13
        Me.LabM_Ngay_Ct1.Tag = "Date from"
        Me.LabM_Ngay_Ct1.Text = "Từ ngày"
        '
        'LabM_Ngay_Ct2
        '
        Me.LabM_Ngay_Ct2.AutoSize = True
        Me.LabM_Ngay_Ct2.Location = New System.Drawing.Point(250, 11)
        Me.LabM_Ngay_Ct2.Name = "LabM_Ngay_Ct2"
        Me.LabM_Ngay_Ct2.Size = New System.Drawing.Size(54, 13)
        Me.LabM_Ngay_Ct2.TabIndex = 14
        Me.LabM_Ngay_Ct2.Tag = "Date to"
        Me.LabM_Ngay_Ct2.Text = "Đến ngày"
        '
        'GroupBoxLine
        '
        Me.GroupBoxLine.Anchor = CType(((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.GroupBoxLine.Location = New System.Drawing.Point(4, 171)
        Me.GroupBoxLine.Name = "GroupBoxLine"
        Me.GroupBoxLine.Size = New System.Drawing.Size(668, 9)
        Me.GroupBoxLine.TabIndex = 14
        Me.GroupBoxLine.TabStop = False
        '
        'LabSo_Ct1
        '
        Me.LabSo_Ct1.Location = New System.Drawing.Point(15, 34)
        Me.LabSo_Ct1.Name = "LabSo_Ct1"
        Me.LabSo_Ct1.Size = New System.Drawing.Size(62, 15)
        Me.LabSo_Ct1.TabIndex = 493
        Me.LabSo_Ct1.Tag = "No RO"
        Me.LabSo_Ct1.Text = "Số lệnh"
        '
        'Label10
        '
        Me.Label10.AutoSize = True
        Me.Label10.Location = New System.Drawing.Point(15, 57)
        Me.Label10.Name = "Label10"
        Me.Label10.Size = New System.Drawing.Size(42, 13)
        Me.Label10.TabIndex = 515
        Me.Label10.Tag = "Type car"
        Me.Label10.Text = "Kiểu xe"
        '
        'TxtTen_Kx
        '
        Me.TxtTen_Kx.BackColor = System.Drawing.SystemColors.Control
        Me.TxtTen_Kx.BorderStyle = System.Windows.Forms.BorderStyle.None
        Me.TxtTen_Kx.Enabled = False
        Me.TxtTen_Kx.ForeColor = System.Drawing.Color.Navy
        Me.TxtTen_Kx.Location = New System.Drawing.Point(235, 57)
        Me.TxtTen_Kx.Name = "TxtTen_Kx"
        Me.TxtTen_Kx.ReadOnly = True
        Me.TxtTen_Kx.Size = New System.Drawing.Size(432, 14)
        Me.TxtTen_Kx.TabIndex = 514
        Me.TxtTen_Kx.TabStop = False
        '
        'TxtMa_KX
        '
        Me.TxtMa_KX._ActilookupPopup = False
        Me.TxtMa_KX.CyberActilookupPopup = True
        Me.TxtMa_KX.Dv_ListDetail = Nothing
        Me.TxtMa_KX.Dv_Master = Nothing
        Me.TxtMa_KX.FilterClient = ""
        Me.TxtMa_KX.FilterSQL = ""
        Me.TxtMa_KX.Location = New System.Drawing.Point(107, 54)
        Me.TxtMa_KX.Name = "TxtMa_KX"
        Me.TxtMa_KX.Properties.Appearance.ForeColor = System.Drawing.Color.Navy
        Me.TxtMa_KX.Properties.Appearance.Options.UseForeColor = True
        Me.TxtMa_KX.Properties.TextEditStyle = DevExpress.XtraEditors.Controls.TextEditStyles.Standard
        Me.TxtMa_KX.Size = New System.Drawing.Size(114, 20)
        Me.TxtMa_KX.TabIndex = 4
        Me.TxtMa_KX.Table_Name = ""
        '
        'TxtSo_RO
        '
        Me.TxtSo_RO.ForeColor = System.Drawing.Color.Navy
        Me.TxtSo_RO.Location = New System.Drawing.Point(107, 31)
        Me.TxtSo_RO.Name = "TxtSo_RO"
        Me.TxtSo_RO.Size = New System.Drawing.Size(114, 21)
        Me.TxtSo_RO.TabIndex = 2
        '
        'TxtNh_Kx1
        '
        Me.TxtNh_Kx1._ActilookupPopup = False
        Me.TxtNh_Kx1.CyberActilookupPopup = True
        Me.TxtNh_Kx1.Dv_ListDetail = Nothing
        Me.TxtNh_Kx1.Dv_Master = Nothing
        Me.TxtNh_Kx1.FilterClient = ""
        Me.TxtNh_Kx1.FilterSQL = ""
        Me.TxtNh_Kx1.Location = New System.Drawing.Point(107, 76)
        Me.TxtNh_Kx1.Name = "TxtNh_Kx1"
        Me.TxtNh_Kx1.Properties.Appearance.ForeColor = System.Drawing.Color.Navy
        Me.TxtNh_Kx1.Properties.Appearance.Options.UseForeColor = True
        Me.TxtNh_Kx1.Properties.TextEditStyle = DevExpress.XtraEditors.Controls.TextEditStyles.Standard
        Me.TxtNh_Kx1.Size = New System.Drawing.Size(114, 20)
        Me.TxtNh_Kx1.TabIndex = 5
        Me.TxtNh_Kx1.Table_Name = ""
        '
        'Label17
        '
        Me.Label17.Location = New System.Drawing.Point(332, 101)
        Me.Label17.Name = "Label17"
        Me.Label17.Size = New System.Drawing.Size(94, 14)
        Me.Label17.TabIndex = 545
        Me.Label17.Tag = "Group 2"
        Me.Label17.Text = "Nhóm kiểu xe 4"
        '
        'TxtTen_Nh_Kx4
        '
        Me.TxtTen_Nh_Kx4.BackColor = System.Drawing.SystemColors.Control
        Me.TxtTen_Nh_Kx4.BorderStyle = System.Windows.Forms.BorderStyle.None
        Me.TxtTen_Nh_Kx4.Enabled = False
        Me.TxtTen_Nh_Kx4.ForeColor = System.Drawing.Color.Navy
        Me.TxtTen_Nh_Kx4.Location = New System.Drawing.Point(551, 101)
        Me.TxtTen_Nh_Kx4.Name = "TxtTen_Nh_Kx4"
        Me.TxtTen_Nh_Kx4.ReadOnly = True
        Me.TxtTen_Nh_Kx4.Size = New System.Drawing.Size(118, 14)
        Me.TxtTen_Nh_Kx4.TabIndex = 544
        Me.TxtTen_Nh_Kx4.TabStop = False
        '
        'TxtNh_Kx4
        '
        Me.TxtNh_Kx4._ActilookupPopup = False
        Me.TxtNh_Kx4.CyberActilookupPopup = True
        Me.TxtNh_Kx4.Dv_ListDetail = Nothing
        Me.TxtNh_Kx4.Dv_Master = Nothing
        Me.TxtNh_Kx4.FilterClient = ""
        Me.TxtNh_Kx4.FilterSQL = ""
        Me.TxtNh_Kx4.Location = New System.Drawing.Point(432, 98)
        Me.TxtNh_Kx4.Name = "TxtNh_Kx4"
        Me.TxtNh_Kx4.Properties.Appearance.ForeColor = System.Drawing.Color.Navy
        Me.TxtNh_Kx4.Properties.Appearance.Options.UseForeColor = True
        Me.TxtNh_Kx4.Properties.TextEditStyle = DevExpress.XtraEditors.Controls.TextEditStyles.Standard
        Me.TxtNh_Kx4.Size = New System.Drawing.Size(114, 20)
        Me.TxtNh_Kx4.TabIndex = 8
        Me.TxtNh_Kx4.Table_Name = ""
        '
        'Label18
        '
        Me.Label18.Location = New System.Drawing.Point(332, 79)
        Me.Label18.Name = "Label18"
        Me.Label18.Size = New System.Drawing.Size(94, 14)
        Me.Label18.TabIndex = 543
        Me.Label18.Tag = "Group 3"
        Me.Label18.Text = "Nhóm kiểu xe 3"
        '
        'TxtTen_Nh_Kx3
        '
        Me.TxtTen_Nh_Kx3.BackColor = System.Drawing.SystemColors.Control
        Me.TxtTen_Nh_Kx3.BorderStyle = System.Windows.Forms.BorderStyle.None
        Me.TxtTen_Nh_Kx3.Enabled = False
        Me.TxtTen_Nh_Kx3.ForeColor = System.Drawing.Color.Navy
        Me.TxtTen_Nh_Kx3.Location = New System.Drawing.Point(551, 79)
        Me.TxtTen_Nh_Kx3.Name = "TxtTen_Nh_Kx3"
        Me.TxtTen_Nh_Kx3.ReadOnly = True
        Me.TxtTen_Nh_Kx3.Size = New System.Drawing.Size(118, 14)
        Me.TxtTen_Nh_Kx3.TabIndex = 542
        Me.TxtTen_Nh_Kx3.TabStop = False
        '
        'TxtNh_Kx3
        '
        Me.TxtNh_Kx3._ActilookupPopup = False
        Me.TxtNh_Kx3.CyberActilookupPopup = True
        Me.TxtNh_Kx3.Dv_ListDetail = Nothing
        Me.TxtNh_Kx3.Dv_Master = Nothing
        Me.TxtNh_Kx3.FilterClient = ""
        Me.TxtNh_Kx3.FilterSQL = ""
        Me.TxtNh_Kx3.Location = New System.Drawing.Point(432, 76)
        Me.TxtNh_Kx3.Name = "TxtNh_Kx3"
        Me.TxtNh_Kx3.Properties.Appearance.ForeColor = System.Drawing.Color.Navy
        Me.TxtNh_Kx3.Properties.Appearance.Options.UseForeColor = True
        Me.TxtNh_Kx3.Properties.TextEditStyle = DevExpress.XtraEditors.Controls.TextEditStyles.Standard
        Me.TxtNh_Kx3.Size = New System.Drawing.Size(114, 20)
        Me.TxtNh_Kx3.TabIndex = 7
        Me.TxtNh_Kx3.Table_Name = ""
        '
        'Label19
        '
        Me.Label19.Location = New System.Drawing.Point(15, 101)
        Me.Label19.Name = "Label19"
        Me.Label19.Size = New System.Drawing.Size(94, 14)
        Me.Label19.TabIndex = 541
        Me.Label19.Tag = "Group 2"
        Me.Label19.Text = "Nhóm kiểu xe 2"
        '
        'TxtTen_Nh_Kx2
        '
        Me.TxtTen_Nh_Kx2.BackColor = System.Drawing.SystemColors.Control
        Me.TxtTen_Nh_Kx2.BorderStyle = System.Windows.Forms.BorderStyle.None
        Me.TxtTen_Nh_Kx2.Enabled = False
        Me.TxtTen_Nh_Kx2.ForeColor = System.Drawing.Color.Navy
        Me.TxtTen_Nh_Kx2.Location = New System.Drawing.Point(226, 101)
        Me.TxtTen_Nh_Kx2.Name = "TxtTen_Nh_Kx2"
        Me.TxtTen_Nh_Kx2.ReadOnly = True
        Me.TxtTen_Nh_Kx2.Size = New System.Drawing.Size(108, 14)
        Me.TxtTen_Nh_Kx2.TabIndex = 540
        Me.TxtTen_Nh_Kx2.TabStop = False
        '
        'Label20
        '
        Me.Label20.Location = New System.Drawing.Point(15, 79)
        Me.Label20.Name = "Label20"
        Me.Label20.Size = New System.Drawing.Size(94, 14)
        Me.Label20.TabIndex = 539
        Me.Label20.Tag = "Group 1"
        Me.Label20.Text = "Nhóm kiểu xe 1"
        '
        'TxtTen_Nh_Kx1
        '
        Me.TxtTen_Nh_Kx1.BackColor = System.Drawing.SystemColors.Control
        Me.TxtTen_Nh_Kx1.BorderStyle = System.Windows.Forms.BorderStyle.None
        Me.TxtTen_Nh_Kx1.Enabled = False
        Me.TxtTen_Nh_Kx1.ForeColor = System.Drawing.Color.Navy
        Me.TxtTen_Nh_Kx1.Location = New System.Drawing.Point(226, 79)
        Me.TxtTen_Nh_Kx1.Name = "TxtTen_Nh_Kx1"
        Me.TxtTen_Nh_Kx1.ReadOnly = True
        Me.TxtTen_Nh_Kx1.Size = New System.Drawing.Size(108, 14)
        Me.TxtTen_Nh_Kx1.TabIndex = 538
        Me.TxtTen_Nh_Kx1.TabStop = False
        '
        'TxtNh_Kx2
        '
        Me.TxtNh_Kx2._ActilookupPopup = False
        Me.TxtNh_Kx2.CyberActilookupPopup = True
        Me.TxtNh_Kx2.Dv_ListDetail = Nothing
        Me.TxtNh_Kx2.Dv_Master = Nothing
        Me.TxtNh_Kx2.FilterClient = ""
        Me.TxtNh_Kx2.FilterSQL = ""
        Me.TxtNh_Kx2.Location = New System.Drawing.Point(107, 98)
        Me.TxtNh_Kx2.Name = "TxtNh_Kx2"
        Me.TxtNh_Kx2.Properties.Appearance.ForeColor = System.Drawing.Color.Navy
        Me.TxtNh_Kx2.Properties.Appearance.Options.UseForeColor = True
        Me.TxtNh_Kx2.Properties.TextEditStyle = DevExpress.XtraEditors.Controls.TextEditStyles.Standard
        Me.TxtNh_Kx2.Size = New System.Drawing.Size(114, 20)
        Me.TxtNh_Kx2.TabIndex = 6
        Me.TxtNh_Kx2.Table_Name = ""
        '
        'RO_TH_Son
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.ClientSize = New System.Drawing.Size(675, 241)
        Me.Controls.Add(Me.TxtNh_Kx2)
        Me.Controls.Add(Me.TxtNh_Kx1)
        Me.Controls.Add(Me.Label17)
        Me.Controls.Add(Me.TxtTen_Nh_Kx4)
        Me.Controls.Add(Me.TxtNh_Kx4)
        Me.Controls.Add(Me.Label18)
        Me.Controls.Add(Me.TxtTen_Nh_Kx3)
        Me.Controls.Add(Me.TxtNh_Kx3)
        Me.Controls.Add(Me.Label19)
        Me.Controls.Add(Me.TxtTen_Nh_Kx2)
        Me.Controls.Add(Me.Label20)
        Me.Controls.Add(Me.TxtTen_Nh_Kx1)
        Me.Controls.Add(Me.TxtSo_RO)
        Me.Controls.Add(Me.Label10)
        Me.Controls.Add(Me.TxtTen_Kx)
        Me.Controls.Add(Me.TxtMa_KX)
        Me.Controls.Add(Me.LabSo_Ct1)
        Me.Controls.Add(Me.GroupBoxLine)
        Me.Controls.Add(Me.LabM_Ngay_Ct2)
        Me.Controls.Add(Me.LabM_Ngay_Ct1)
        Me.Controls.Add(Me.TxtM_Ngay_Ct2)
        Me.Controls.Add(Me.TxtM_Ngay_Ct1)
        Me.MinimumSize = New System.Drawing.Size(489, 181)
        Me.Name = "RO_TH_Son"
        Me.Controls.SetChildIndex(Me.TxtM_Ngay_Ct1, 0)
        Me.Controls.SetChildIndex(Me.TxtM_Ngay_Ct2, 0)
        Me.Controls.SetChildIndex(Me.LabM_Ngay_Ct1, 0)
        Me.Controls.SetChildIndex(Me.LabM_Ngay_Ct2, 0)
        Me.Controls.SetChildIndex(Me.GroupBoxLine, 0)
        Me.Controls.SetChildIndex(Me.LabSo_Ct1, 0)
        Me.Controls.SetChildIndex(Me.TxtMa_KX, 0)
        Me.Controls.SetChildIndex(Me.TxtTen_Kx, 0)
        Me.Controls.SetChildIndex(Me.Label10, 0)
        Me.Controls.SetChildIndex(Me.TxtSo_RO, 0)
        Me.Controls.SetChildIndex(Me.TxtTen_Nh_Kx1, 0)
        Me.Controls.SetChildIndex(Me.Label20, 0)
        Me.Controls.SetChildIndex(Me.TxtTen_Nh_Kx2, 0)
        Me.Controls.SetChildIndex(Me.Label19, 0)
        Me.Controls.SetChildIndex(Me.TxtNh_Kx3, 0)
        Me.Controls.SetChildIndex(Me.TxtTen_Nh_Kx3, 0)
        Me.Controls.SetChildIndex(Me.Label18, 0)
        Me.Controls.SetChildIndex(Me.TxtNh_Kx4, 0)
        Me.Controls.SetChildIndex(Me.TxtTen_Nh_Kx4, 0)
        Me.Controls.SetChildIndex(Me.Label17, 0)
        Me.Controls.SetChildIndex(Me.TxtNh_Kx1, 0)
        Me.Controls.SetChildIndex(Me.TxtNh_Kx2, 0)
        Me.Controls.SetChildIndex(Me.ButtExit, 0)
        Me.Controls.SetChildIndex(Me.CBBMa_Dvcs, 0)
        Me.Controls.SetChildIndex(Me.Label1, 0)
        Me.Controls.SetChildIndex(Me.ButtOK, 0)
        Me.Controls.SetChildIndex(Me.ChkVND, 0)
        Me.Controls.SetChildIndex(Me.ChkNT, 0)
        Me.Controls.SetChildIndex(Me.LabLoai_NT, 0)
        CType(Me.TxtMa_KX.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.TxtNh_Kx1.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.TxtNh_Kx4.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.TxtNh_Kx3.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.TxtNh_Kx2.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub
    Friend WithEvents TxtM_Ngay_Ct1 As ClsTextBox.txtDate1
    Friend WithEvents TxtM_Ngay_Ct2 As ClsTextBox.txtDate1
    Friend WithEvents LabM_Ngay_Ct1 As System.Windows.Forms.Label
    Friend WithEvents LabM_Ngay_Ct2 As System.Windows.Forms.Label
    Friend WithEvents GroupBoxLine As System.Windows.Forms.GroupBox
    Friend WithEvents LabSo_Ct1 As System.Windows.Forms.Label
    Friend WithEvents Label10 As System.Windows.Forms.Label
    Friend WithEvents TxtTen_Kx As System.Windows.Forms.TextBox
    Friend WithEvents TxtMa_KX As Cyber.SmLists.TxtLookup
    Friend WithEvents TxtSo_RO As System.Windows.Forms.TextBox
    Friend WithEvents TxtNh_Kx1 As SmLists.TxtLookup
    Friend WithEvents Label17 As Label
    Friend WithEvents TxtTen_Nh_Kx4 As TextBox
    Friend WithEvents TxtNh_Kx4 As SmLists.TxtLookup
    Friend WithEvents Label18 As Label
    Friend WithEvents TxtTen_Nh_Kx3 As TextBox
    Friend WithEvents TxtNh_Kx3 As SmLists.TxtLookup
    Friend WithEvents Label19 As Label
    Friend WithEvents TxtTen_Nh_Kx2 As TextBox
    Friend WithEvents Label20 As Label
    Friend WithEvents TxtTen_Nh_Kx1 As TextBox
    Friend WithEvents TxtNh_Kx2 As SmLists.TxtLookup
End Class
