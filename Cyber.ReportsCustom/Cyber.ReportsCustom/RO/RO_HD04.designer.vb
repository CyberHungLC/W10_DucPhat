<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class RO_HD04
    Inherits Cyber.From.FilterReport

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
        Me.TxtM_Ngay_Ct1 = New ClsTextBox.txtDate1()
        Me.TxtM_Ngay_Ct2 = New ClsTextBox.txtDate1()
        Me.LabM_Ngay_Ct1 = New System.Windows.Forms.Label()
        Me.LabM_Ngay_Ct2 = New System.Windows.Forms.Label()
        Me.GroupBoxLine = New System.Windows.Forms.GroupBox()
        Me.Label6 = New System.Windows.Forms.Label()
        Me.CbbLoai_Phieu = New System.Windows.Forms.ComboBox()
        Me.Label11 = New System.Windows.Forms.Label()
        Me.Txtten_xe = New System.Windows.Forms.TextBox()
        Me.Label10 = New System.Windows.Forms.Label()
        Me.TxtTen_Kx = New System.Windows.Forms.TextBox()
        Me.TxtMa_KX = New Cyber.SmLists.TxtLookup()
        Me.TxtMa_Xe = New System.Windows.Forms.TextBox()
        Me.Label7 = New System.Windows.Forms.Label()
        Me.txtTen_Mau = New System.Windows.Forms.TextBox()
        Me.TxtMa_mau = New Cyber.SmLists.TxtLookup()
        Me.Label4 = New System.Windows.Forms.Label()
        Me.CbbMa_post2 = New System.Windows.Forms.ComboBox()
        Me.CbbMa_Post1 = New System.Windows.Forms.ComboBox()
        Me.Label2 = New System.Windows.Forms.Label()
        Me.TxtNh_Kx2 = New Cyber.SmLists.TxtLookup()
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
        CType(Me.TxtMa_KX.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.TxtMa_mau.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.TxtNh_Kx2.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.TxtNh_Kx1.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.TxtNh_Kx4.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.TxtNh_Kx3.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'ButtExit
        '
        Me.ButtExit.Appearance.ForeColor = System.Drawing.Color.Navy
        Me.ButtExit.Appearance.Options.UseForeColor = True
        Me.ButtExit.Location = New System.Drawing.Point(571, 251)
        Me.ButtExit.TabIndex = 16
        '
        'CBBMa_Dvcs
        '
        Me.CBBMa_Dvcs.Anchor = CType(((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.CBBMa_Dvcs.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.CBBMa_Dvcs.Location = New System.Drawing.Point(107, 216)
        Me.CBBMa_Dvcs.Size = New System.Drawing.Size(560, 21)
        Me.CBBMa_Dvcs.TabIndex = 14
        '
        'Label1
        '
        Me.Label1.Location = New System.Drawing.Point(15, 219)
        Me.Label1.Size = New System.Drawing.Size(62, 13)
        Me.Label1.TabIndex = 14
        '
        'ButtOK
        '
        Me.ButtOK.Appearance.ForeColor = System.Drawing.Color.Navy
        Me.ButtOK.Appearance.Options.UseForeColor = True
        Me.ButtOK.Location = New System.Drawing.Point(467, 251)
        Me.ButtOK.TabIndex = 15
        '
        'LabLoai_NT
        '
        Me.LabLoai_NT.Location = New System.Drawing.Point(15, 192)
        Me.LabLoai_NT.Size = New System.Drawing.Size(62, 13)
        Me.LabLoai_NT.TabIndex = 13
        '
        'ChkVND
        '
        Me.ChkVND.Location = New System.Drawing.Point(107, 192)
        Me.ChkVND.TabIndex = 12
        '
        'ChkNT
        '
        Me.ChkNT.Location = New System.Drawing.Point(221, 192)
        Me.ChkNT.TabIndex = 13
        '
        'TxtM_Ngay_Ct1
        '
        Me.TxtM_Ngay_Ct1.Flags = 0
        Me.TxtM_Ngay_Ct1.ForeColor = System.Drawing.Color.Navy
        Me.TxtM_Ngay_Ct1.IsAllowResize = False
        Me.TxtM_Ngay_Ct1.isEmpty = True
        Me.TxtM_Ngay_Ct1.Location = New System.Drawing.Point(107, 28)
        Me.TxtM_Ngay_Ct1.Margin = New System.Windows.Forms.Padding(0)
        Me.TxtM_Ngay_Ct1.MaskDate = "dd/MM/yyyy"
        Me.TxtM_Ngay_Ct1.MaxLength = 10
        Me.TxtM_Ngay_Ct1.Name = "TxtM_Ngay_Ct1"
        Me.TxtM_Ngay_Ct1.RangeMax = New Date(CType(0, Long))
        Me.TxtM_Ngay_Ct1.RangeMin = New Date(CType(0, Long))
        Me.TxtM_Ngay_Ct1.ShowDayBeforeMonth = False
        Me.TxtM_Ngay_Ct1.Size = New System.Drawing.Size(114, 21)
        Me.TxtM_Ngay_Ct1.TabIndex = 1
        Me.TxtM_Ngay_Ct1.Text = "__/__/____"
        Me.TxtM_Ngay_Ct1.Value = New Date(1900, 1, 1, 0, 0, 0, 0)
        '
        'TxtM_Ngay_Ct2
        '
        Me.TxtM_Ngay_Ct2.Flags = 0
        Me.TxtM_Ngay_Ct2.ForeColor = System.Drawing.Color.Navy
        Me.TxtM_Ngay_Ct2.IsAllowResize = False
        Me.TxtM_Ngay_Ct2.isEmpty = True
        Me.TxtM_Ngay_Ct2.Location = New System.Drawing.Point(325, 28)
        Me.TxtM_Ngay_Ct2.Margin = New System.Windows.Forms.Padding(0)
        Me.TxtM_Ngay_Ct2.MaskDate = "dd/MM/yyyy"
        Me.TxtM_Ngay_Ct2.MaxLength = 10
        Me.TxtM_Ngay_Ct2.Name = "TxtM_Ngay_Ct2"
        Me.TxtM_Ngay_Ct2.RangeMax = New Date(CType(0, Long))
        Me.TxtM_Ngay_Ct2.RangeMin = New Date(CType(0, Long))
        Me.TxtM_Ngay_Ct2.ShowDayBeforeMonth = False
        Me.TxtM_Ngay_Ct2.Size = New System.Drawing.Size(114, 21)
        Me.TxtM_Ngay_Ct2.TabIndex = 2
        Me.TxtM_Ngay_Ct2.Text = "__/__/____"
        Me.TxtM_Ngay_Ct2.Value = New Date(1900, 1, 1, 0, 0, 0, 0)
        '
        'LabM_Ngay_Ct1
        '
        Me.LabM_Ngay_Ct1.AutoSize = True
        Me.LabM_Ngay_Ct1.Location = New System.Drawing.Point(15, 31)
        Me.LabM_Ngay_Ct1.Name = "LabM_Ngay_Ct1"
        Me.LabM_Ngay_Ct1.Size = New System.Drawing.Size(47, 13)
        Me.LabM_Ngay_Ct1.TabIndex = 13
        Me.LabM_Ngay_Ct1.Tag = "Date from"
        Me.LabM_Ngay_Ct1.Text = "Từ ngày"
        '
        'LabM_Ngay_Ct2
        '
        Me.LabM_Ngay_Ct2.AutoSize = True
        Me.LabM_Ngay_Ct2.Location = New System.Drawing.Point(224, 31)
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
        Me.GroupBoxLine.Location = New System.Drawing.Point(4, 234)
        Me.GroupBoxLine.Name = "GroupBoxLine"
        Me.GroupBoxLine.Size = New System.Drawing.Size(668, 9)
        Me.GroupBoxLine.TabIndex = 14
        Me.GroupBoxLine.TabStop = False
        '
        'Label6
        '
        Me.Label6.AutoSize = True
        Me.Label6.Location = New System.Drawing.Point(15, 9)
        Me.Label6.Name = "Label6"
        Me.Label6.Size = New System.Drawing.Size(49, 13)
        Me.Label6.TabIndex = 443
        Me.Label6.Tag = "Type"
        Me.Label6.Text = "Loại lệnh"
        '
        'CbbLoai_Phieu
        '
        Me.CbbLoai_Phieu.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.CbbLoai_Phieu.ForeColor = System.Drawing.Color.Navy
        Me.CbbLoai_Phieu.FormattingEnabled = True
        Me.CbbLoai_Phieu.Location = New System.Drawing.Point(107, 5)
        Me.CbbLoai_Phieu.Name = "CbbLoai_Phieu"
        Me.CbbLoai_Phieu.Size = New System.Drawing.Size(213, 21)
        Me.CbbLoai_Phieu.TabIndex = 0
        '
        'Label11
        '
        Me.Label11.AutoSize = True
        Me.Label11.Location = New System.Drawing.Point(15, 55)
        Me.Label11.Name = "Label11"
        Me.Label11.Size = New System.Drawing.Size(41, 13)
        Me.Label11.TabIndex = 500
        Me.Label11.Tag = "License Plate"
        Me.Label11.Text = "Biển số"
        '
        'Txtten_xe
        '
        Me.Txtten_xe.BackColor = System.Drawing.SystemColors.Control
        Me.Txtten_xe.BorderStyle = System.Windows.Forms.BorderStyle.None
        Me.Txtten_xe.Enabled = False
        Me.Txtten_xe.ForeColor = System.Drawing.Color.Navy
        Me.Txtten_xe.Location = New System.Drawing.Point(235, 55)
        Me.Txtten_xe.Name = "Txtten_xe"
        Me.Txtten_xe.ReadOnly = True
        Me.Txtten_xe.Size = New System.Drawing.Size(432, 14)
        Me.Txtten_xe.TabIndex = 507
        Me.Txtten_xe.TabStop = False
        '
        'Label10
        '
        Me.Label10.AutoSize = True
        Me.Label10.Location = New System.Drawing.Point(15, 77)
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
        Me.TxtTen_Kx.Location = New System.Drawing.Point(235, 77)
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
        Me.TxtMa_KX.Location = New System.Drawing.Point(107, 74)
        Me.TxtMa_KX.Name = "TxtMa_KX"
        Me.TxtMa_KX.Properties.Appearance.ForeColor = System.Drawing.Color.Navy
        Me.TxtMa_KX.Properties.Appearance.Options.UseForeColor = True
        Me.TxtMa_KX.Properties.TextEditStyle = DevExpress.XtraEditors.Controls.TextEditStyles.Standard
        Me.TxtMa_KX.Size = New System.Drawing.Size(114, 20)
        Me.TxtMa_KX.TabIndex = 4
        Me.TxtMa_KX.Table_Name = ""
        '
        'TxtMa_Xe
        '
        Me.TxtMa_Xe.ForeColor = System.Drawing.Color.Navy
        Me.TxtMa_Xe.Location = New System.Drawing.Point(107, 52)
        Me.TxtMa_Xe.Name = "TxtMa_Xe"
        Me.TxtMa_Xe.Size = New System.Drawing.Size(114, 21)
        Me.TxtMa_Xe.TabIndex = 3
        '
        'Label7
        '
        Me.Label7.Location = New System.Drawing.Point(15, 143)
        Me.Label7.Name = "Label7"
        Me.Label7.Size = New System.Drawing.Size(62, 13)
        Me.Label7.TabIndex = 518
        Me.Label7.Tag = "Color"
        Me.Label7.Text = "Mã màu "
        '
        'txtTen_Mau
        '
        Me.txtTen_Mau.BackColor = System.Drawing.SystemColors.Control
        Me.txtTen_Mau.BorderStyle = System.Windows.Forms.BorderStyle.None
        Me.txtTen_Mau.Enabled = False
        Me.txtTen_Mau.ForeColor = System.Drawing.Color.Navy
        Me.txtTen_Mau.Location = New System.Drawing.Point(232, 143)
        Me.txtTen_Mau.Name = "txtTen_Mau"
        Me.txtTen_Mau.ReadOnly = True
        Me.txtTen_Mau.Size = New System.Drawing.Size(447, 14)
        Me.txtTen_Mau.TabIndex = 517
        Me.txtTen_Mau.TabStop = False
        '
        'TxtMa_mau
        '
        Me.TxtMa_mau._ActilookupPopup = False
        Me.TxtMa_mau.CyberActilookupPopup = True
        Me.TxtMa_mau.Dv_ListDetail = Nothing
        Me.TxtMa_mau.Dv_Master = Nothing
        Me.TxtMa_mau.FilterClient = ""
        Me.TxtMa_mau.FilterSQL = ""
        Me.TxtMa_mau.Location = New System.Drawing.Point(107, 140)
        Me.TxtMa_mau.Name = "TxtMa_mau"
        Me.TxtMa_mau.Properties.Appearance.ForeColor = System.Drawing.Color.Navy
        Me.TxtMa_mau.Properties.Appearance.Options.UseForeColor = True
        Me.TxtMa_mau.Properties.AppearanceReadOnly.BackColor = System.Drawing.Color.White
        Me.TxtMa_mau.Properties.AppearanceReadOnly.Options.UseBackColor = True
        Me.TxtMa_mau.Properties.TextEditStyle = DevExpress.XtraEditors.Controls.TextEditStyles.Standard
        Me.TxtMa_mau.Size = New System.Drawing.Size(114, 20)
        Me.TxtMa_mau.TabIndex = 9
        Me.TxtMa_mau.Table_Name = ""
        '
        'Label4
        '
        Me.Label4.AutoSize = True
        Me.Label4.Location = New System.Drawing.Point(362, 168)
        Me.Label4.Name = "Label4"
        Me.Label4.Size = New System.Drawing.Size(77, 13)
        Me.Label4.TabIndex = 522
        Me.Label4.Tag = "Type post to"
        Me.Label4.Text = "Đến mức xử lý"
        '
        'CbbMa_post2
        '
        Me.CbbMa_post2.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.CbbMa_post2.ForeColor = System.Drawing.Color.Navy
        Me.CbbMa_post2.FormattingEnabled = True
        Me.CbbMa_post2.Location = New System.Drawing.Point(455, 163)
        Me.CbbMa_post2.Name = "CbbMa_post2"
        Me.CbbMa_post2.Size = New System.Drawing.Size(213, 21)
        Me.CbbMa_post2.TabIndex = 11
        '
        'CbbMa_Post1
        '
        Me.CbbMa_Post1.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.CbbMa_Post1.ForeColor = System.Drawing.Color.Navy
        Me.CbbMa_Post1.FormattingEnabled = True
        Me.CbbMa_Post1.Location = New System.Drawing.Point(107, 163)
        Me.CbbMa_Post1.Name = "CbbMa_Post1"
        Me.CbbMa_Post1.Size = New System.Drawing.Size(213, 21)
        Me.CbbMa_Post1.TabIndex = 10
        '
        'Label2
        '
        Me.Label2.Location = New System.Drawing.Point(15, 165)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(62, 17)
        Me.Label2.TabIndex = 521
        Me.Label2.Tag = "Type post from"
        Me.Label2.Text = "Từ mức xử lý"
        '
        'TxtNh_Kx2
        '
        Me.TxtNh_Kx2._ActilookupPopup = False
        Me.TxtNh_Kx2.CyberActilookupPopup = True
        Me.TxtNh_Kx2.Dv_ListDetail = Nothing
        Me.TxtNh_Kx2.Dv_Master = Nothing
        Me.TxtNh_Kx2.FilterClient = ""
        Me.TxtNh_Kx2.FilterSQL = ""
        Me.TxtNh_Kx2.Location = New System.Drawing.Point(107, 118)
        Me.TxtNh_Kx2.Name = "TxtNh_Kx2"
        Me.TxtNh_Kx2.Properties.Appearance.ForeColor = System.Drawing.Color.Navy
        Me.TxtNh_Kx2.Properties.Appearance.Options.UseForeColor = True
        Me.TxtNh_Kx2.Properties.TextEditStyle = DevExpress.XtraEditors.Controls.TextEditStyles.Standard
        Me.TxtNh_Kx2.Size = New System.Drawing.Size(114, 20)
        Me.TxtNh_Kx2.TabIndex = 6
        Me.TxtNh_Kx2.Table_Name = ""
        '
        'TxtNh_Kx1
        '
        Me.TxtNh_Kx1._ActilookupPopup = False
        Me.TxtNh_Kx1.CyberActilookupPopup = True
        Me.TxtNh_Kx1.Dv_ListDetail = Nothing
        Me.TxtNh_Kx1.Dv_Master = Nothing
        Me.TxtNh_Kx1.FilterClient = ""
        Me.TxtNh_Kx1.FilterSQL = ""
        Me.TxtNh_Kx1.Location = New System.Drawing.Point(107, 96)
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
        Me.Label17.Location = New System.Drawing.Point(315, 121)
        Me.Label17.Name = "Label17"
        Me.Label17.Size = New System.Drawing.Size(94, 14)
        Me.Label17.TabIndex = 603
        Me.Label17.Tag = "Group 2"
        Me.Label17.Text = "Nhóm kiểu xe 4"
        '
        'TxtTen_Nh_Kx4
        '
        Me.TxtTen_Nh_Kx4.BackColor = System.Drawing.SystemColors.Control
        Me.TxtTen_Nh_Kx4.BorderStyle = System.Windows.Forms.BorderStyle.None
        Me.TxtTen_Nh_Kx4.Enabled = False
        Me.TxtTen_Nh_Kx4.ForeColor = System.Drawing.Color.Navy
        Me.TxtTen_Nh_Kx4.Location = New System.Drawing.Point(528, 119)
        Me.TxtTen_Nh_Kx4.Name = "TxtTen_Nh_Kx4"
        Me.TxtTen_Nh_Kx4.ReadOnly = True
        Me.TxtTen_Nh_Kx4.Size = New System.Drawing.Size(83, 14)
        Me.TxtTen_Nh_Kx4.TabIndex = 602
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
        Me.TxtNh_Kx4.Location = New System.Drawing.Point(408, 118)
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
        Me.Label18.Location = New System.Drawing.Point(315, 99)
        Me.Label18.Name = "Label18"
        Me.Label18.Size = New System.Drawing.Size(94, 14)
        Me.Label18.TabIndex = 601
        Me.Label18.Tag = "Group 3"
        Me.Label18.Text = "Nhóm kiểu xe 3"
        '
        'TxtTen_Nh_Kx3
        '
        Me.TxtTen_Nh_Kx3.BackColor = System.Drawing.SystemColors.Control
        Me.TxtTen_Nh_Kx3.BorderStyle = System.Windows.Forms.BorderStyle.None
        Me.TxtTen_Nh_Kx3.Enabled = False
        Me.TxtTen_Nh_Kx3.ForeColor = System.Drawing.Color.Navy
        Me.TxtTen_Nh_Kx3.Location = New System.Drawing.Point(528, 99)
        Me.TxtTen_Nh_Kx3.Name = "TxtTen_Nh_Kx3"
        Me.TxtTen_Nh_Kx3.ReadOnly = True
        Me.TxtTen_Nh_Kx3.Size = New System.Drawing.Size(83, 14)
        Me.TxtTen_Nh_Kx3.TabIndex = 600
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
        Me.TxtNh_Kx3.Location = New System.Drawing.Point(408, 96)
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
        Me.Label19.Location = New System.Drawing.Point(15, 121)
        Me.Label19.Name = "Label19"
        Me.Label19.Size = New System.Drawing.Size(94, 14)
        Me.Label19.TabIndex = 599
        Me.Label19.Tag = "Group 2"
        Me.Label19.Text = "Nhóm kiểu xe 2"
        '
        'TxtTen_Nh_Kx2
        '
        Me.TxtTen_Nh_Kx2.BackColor = System.Drawing.SystemColors.Control
        Me.TxtTen_Nh_Kx2.BorderStyle = System.Windows.Forms.BorderStyle.None
        Me.TxtTen_Nh_Kx2.Enabled = False
        Me.TxtTen_Nh_Kx2.ForeColor = System.Drawing.Color.Navy
        Me.TxtTen_Nh_Kx2.Location = New System.Drawing.Point(226, 121)
        Me.TxtTen_Nh_Kx2.Name = "TxtTen_Nh_Kx2"
        Me.TxtTen_Nh_Kx2.ReadOnly = True
        Me.TxtTen_Nh_Kx2.Size = New System.Drawing.Size(83, 14)
        Me.TxtTen_Nh_Kx2.TabIndex = 598
        Me.TxtTen_Nh_Kx2.TabStop = False
        '
        'Label20
        '
        Me.Label20.Location = New System.Drawing.Point(15, 99)
        Me.Label20.Name = "Label20"
        Me.Label20.Size = New System.Drawing.Size(94, 14)
        Me.Label20.TabIndex = 597
        Me.Label20.Tag = "Group 1"
        Me.Label20.Text = "Nhóm kiểu xe 1"
        '
        'TxtTen_Nh_Kx1
        '
        Me.TxtTen_Nh_Kx1.BackColor = System.Drawing.SystemColors.Control
        Me.TxtTen_Nh_Kx1.BorderStyle = System.Windows.Forms.BorderStyle.None
        Me.TxtTen_Nh_Kx1.Enabled = False
        Me.TxtTen_Nh_Kx1.ForeColor = System.Drawing.Color.Navy
        Me.TxtTen_Nh_Kx1.Location = New System.Drawing.Point(226, 99)
        Me.TxtTen_Nh_Kx1.Name = "TxtTen_Nh_Kx1"
        Me.TxtTen_Nh_Kx1.ReadOnly = True
        Me.TxtTen_Nh_Kx1.Size = New System.Drawing.Size(83, 14)
        Me.TxtTen_Nh_Kx1.TabIndex = 596
        Me.TxtTen_Nh_Kx1.TabStop = False
        '
        'RO_HD04
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.ClientSize = New System.Drawing.Size(675, 304)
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
        Me.Controls.Add(Me.Label4)
        Me.Controls.Add(Me.CbbMa_post2)
        Me.Controls.Add(Me.CbbMa_Post1)
        Me.Controls.Add(Me.Label2)
        Me.Controls.Add(Me.Label7)
        Me.Controls.Add(Me.txtTen_Mau)
        Me.Controls.Add(Me.TxtMa_mau)
        Me.Controls.Add(Me.TxtMa_Xe)
        Me.Controls.Add(Me.Label10)
        Me.Controls.Add(Me.TxtTen_Kx)
        Me.Controls.Add(Me.TxtMa_KX)
        Me.Controls.Add(Me.Txtten_xe)
        Me.Controls.Add(Me.Label11)
        Me.Controls.Add(Me.Label6)
        Me.Controls.Add(Me.CbbLoai_Phieu)
        Me.Controls.Add(Me.GroupBoxLine)
        Me.Controls.Add(Me.LabM_Ngay_Ct2)
        Me.Controls.Add(Me.LabM_Ngay_Ct1)
        Me.Controls.Add(Me.TxtM_Ngay_Ct2)
        Me.Controls.Add(Me.TxtM_Ngay_Ct1)
        Me.MinimumSize = New System.Drawing.Size(489, 181)
        Me.Name = "RO_HD04"
        Me.Controls.SetChildIndex(Me.TxtM_Ngay_Ct1, 0)
        Me.Controls.SetChildIndex(Me.TxtM_Ngay_Ct2, 0)
        Me.Controls.SetChildIndex(Me.LabM_Ngay_Ct1, 0)
        Me.Controls.SetChildIndex(Me.LabM_Ngay_Ct2, 0)
        Me.Controls.SetChildIndex(Me.GroupBoxLine, 0)
        Me.Controls.SetChildIndex(Me.CbbLoai_Phieu, 0)
        Me.Controls.SetChildIndex(Me.Label6, 0)
        Me.Controls.SetChildIndex(Me.Label11, 0)
        Me.Controls.SetChildIndex(Me.ButtExit, 0)
        Me.Controls.SetChildIndex(Me.CBBMa_Dvcs, 0)
        Me.Controls.SetChildIndex(Me.Label1, 0)
        Me.Controls.SetChildIndex(Me.ButtOK, 0)
        Me.Controls.SetChildIndex(Me.ChkVND, 0)
        Me.Controls.SetChildIndex(Me.ChkNT, 0)
        Me.Controls.SetChildIndex(Me.LabLoai_NT, 0)
        Me.Controls.SetChildIndex(Me.Txtten_xe, 0)
        Me.Controls.SetChildIndex(Me.TxtMa_KX, 0)
        Me.Controls.SetChildIndex(Me.TxtTen_Kx, 0)
        Me.Controls.SetChildIndex(Me.Label10, 0)
        Me.Controls.SetChildIndex(Me.TxtMa_Xe, 0)
        Me.Controls.SetChildIndex(Me.TxtMa_mau, 0)
        Me.Controls.SetChildIndex(Me.txtTen_Mau, 0)
        Me.Controls.SetChildIndex(Me.Label7, 0)
        Me.Controls.SetChildIndex(Me.Label2, 0)
        Me.Controls.SetChildIndex(Me.CbbMa_Post1, 0)
        Me.Controls.SetChildIndex(Me.CbbMa_post2, 0)
        Me.Controls.SetChildIndex(Me.Label4, 0)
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
        CType(Me.TxtMa_KX.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.TxtMa_mau.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.TxtNh_Kx2.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.TxtNh_Kx1.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.TxtNh_Kx4.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.TxtNh_Kx3.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub
    Friend WithEvents TxtM_Ngay_Ct1 As ClsTextBox.txtDate1
    Friend WithEvents TxtM_Ngay_Ct2 As ClsTextBox.txtDate1
    Friend WithEvents LabM_Ngay_Ct1 As System.Windows.Forms.Label
    Friend WithEvents LabM_Ngay_Ct2 As System.Windows.Forms.Label
    Friend WithEvents GroupBoxLine As System.Windows.Forms.GroupBox
    Friend WithEvents Label6 As System.Windows.Forms.Label
    Friend WithEvents CbbLoai_Phieu As System.Windows.Forms.ComboBox
    Friend WithEvents Label11 As System.Windows.Forms.Label
    Friend WithEvents Txtten_xe As System.Windows.Forms.TextBox
    Friend WithEvents Label10 As System.Windows.Forms.Label
    Friend WithEvents TxtTen_Kx As System.Windows.Forms.TextBox
    Friend WithEvents TxtMa_KX As Cyber.SmLists.TxtLookup
    Friend WithEvents TxtMa_Xe As System.Windows.Forms.TextBox
    Friend WithEvents Label7 As System.Windows.Forms.Label
    Friend WithEvents txtTen_Mau As System.Windows.Forms.TextBox
    Friend WithEvents TxtMa_mau As Cyber.SmLists.TxtLookup
    Friend WithEvents Label4 As System.Windows.Forms.Label
    Friend WithEvents CbbMa_post2 As System.Windows.Forms.ComboBox
    Friend WithEvents CbbMa_Post1 As System.Windows.Forms.ComboBox
    Friend WithEvents Label2 As System.Windows.Forms.Label
    Friend WithEvents TxtNh_Kx2 As SmLists.TxtLookup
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
End Class
