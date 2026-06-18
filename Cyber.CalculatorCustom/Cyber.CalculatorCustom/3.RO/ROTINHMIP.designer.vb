<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class ROTINHMIP
    Inherits Cyber.From.FrmCalculator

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
        Me.LabM_Ngay_Ct1 = New System.Windows.Forms.Label()
        Me.TxtNgay_Ct = New ClsTextBox.txtDate1()
        Me.CmdSelectFile = New System.Windows.Forms.Button()
        Me.Master1 = New DevExpress.XtraGrid.GridControl()
        Me.Master1GRV = New DevExpress.XtraGrid.Views.Grid.GridView()
        Me.RepositoryItemTextEdit1 = New DevExpress.XtraEditors.Repository.RepositoryItemTextEdit()
        Me.RepositoryItemTextEdit2 = New DevExpress.XtraEditors.Repository.RepositoryItemTextEdit()
        Me.Label2 = New System.Windows.Forms.Label()
        Me.Label3 = New System.Windows.Forms.Label()
        Me.Label4 = New System.Windows.Forms.Label()
        Me.Label5 = New System.Windows.Forms.Label()
        Me.Label6 = New System.Windows.Forms.Label()
        Me.Label7 = New System.Windows.Forms.Label()
        Me.TxtTen_kho = New System.Windows.Forms.TextBox()
        Me.TxtMa_kho = New Cyber.SmLists.TxtLookup()
        Me.TxtTen_vt = New System.Windows.Forms.TextBox()
        Me.TxtMa_vt = New Cyber.SmLists.TxtLookup()
        Me.TxtCong_thuc = New System.Windows.Forms.TextBox()
        Me.TxtHe_So1 = New ClsTextBox.txtTien_NT()
        Me.TxtHe_So2 = New ClsTextBox.txtTien_NT()
        Me.TxtSo_Ngay = New ClsTextBox.txtTien_NT()
        Me.CmbbXuatExcel = New System.Windows.Forms.Button()
        Me.CmdLoadData = New System.Windows.Forms.Button()
        CType(Me.Master1, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.Master1GRV, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.RepositoryItemTextEdit1, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.RepositoryItemTextEdit2, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.TxtMa_kho.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.TxtMa_vt.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'GroupBoxLine
        '
        Me.GroupBoxLine.Location = New System.Drawing.Point(2, 492)
        Me.GroupBoxLine.Size = New System.Drawing.Size(978, 8)
        Me.GroupBoxLine.TabIndex = 17
        '
        'ButtOK
        '
        Me.ButtOK.Appearance.ForeColor = System.Drawing.Color.Navy
        Me.ButtOK.Appearance.Options.UseForeColor = True
        Me.ButtOK.Location = New System.Drawing.Point(778, 502)
        Me.ButtOK.TabIndex = 13
        Me.ButtOK.Tag = "&OK"
        Me.ButtOK.Text = "&Chấp nhận"
        '
        'ButtExit
        '
        Me.ButtExit.Appearance.ForeColor = System.Drawing.Color.Navy
        Me.ButtExit.Appearance.Options.UseForeColor = True
        Me.ButtExit.Location = New System.Drawing.Point(880, 502)
        Me.ButtExit.TabIndex = 14
        '
        'LabM_Ngay_Ct1
        '
        Me.LabM_Ngay_Ct1.AutoSize = True
        Me.LabM_Ngay_Ct1.Location = New System.Drawing.Point(14, 9)
        Me.LabM_Ngay_Ct1.Name = "LabM_Ngay_Ct1"
        Me.LabM_Ngay_Ct1.Size = New System.Drawing.Size(77, 13)
        Me.LabM_Ngay_Ct1.TabIndex = 507
        Me.LabM_Ngay_Ct1.Tag = "Voucher date"
        Me.LabM_Ngay_Ct1.Text = "Ngày chứng từ"
        '
        'TxtNgay_Ct
        '
        Me.TxtNgay_Ct.Flags = 0
        Me.TxtNgay_Ct.ForeColor = System.Drawing.Color.Navy
        Me.TxtNgay_Ct.IsAllowResize = False
        Me.TxtNgay_Ct.isEmpty = True
        Me.TxtNgay_Ct.Location = New System.Drawing.Point(96, 5)
        Me.TxtNgay_Ct.Margin = New System.Windows.Forms.Padding(0)
        Me.TxtNgay_Ct.MaskDate = "dd/MM/yyyy"
        Me.TxtNgay_Ct.MaxLength = 10
        Me.TxtNgay_Ct.Name = "TxtNgay_Ct"
        Me.TxtNgay_Ct.RangeMax = New Date(CType(0, Long))
        Me.TxtNgay_Ct.RangeMin = New Date(CType(0, Long))
        Me.TxtNgay_Ct.ShowDayBeforeMonth = False
        Me.TxtNgay_Ct.Size = New System.Drawing.Size(124, 20)
        Me.TxtNgay_Ct.TabIndex = 0
        Me.TxtNgay_Ct.Text = "__/__/____"
        Me.TxtNgay_Ct.Value = New Date(1900, 1, 1, 0, 0, 0, 0)
        '
        'CmdSelectFile
        '
        Me.CmdSelectFile.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.CmdSelectFile.Location = New System.Drawing.Point(873, 67)
        Me.CmdSelectFile.Name = "CmdSelectFile"
        Me.CmdSelectFile.Size = New System.Drawing.Size(104, 31)
        Me.CmdSelectFile.TabIndex = 11
        Me.CmdSelectFile.Tag = "&Import Excel"
        Me.CmdSelectFile.Text = "&Import Excel"
        Me.CmdSelectFile.UseVisualStyleBackColor = True
        '
        'Master1
        '
        Me.Master1.Anchor = CType((((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom) _
            Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.Master1.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Center
        Me.Master1.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Master1.Location = New System.Drawing.Point(0, 143)
        Me.Master1.LookAndFeel.SkinName = "Office 2010 Blue"
        Me.Master1.MainView = Me.Master1GRV
        Me.Master1.Name = "Master1"
        Me.Master1.RepositoryItems.AddRange(New DevExpress.XtraEditors.Repository.RepositoryItem() {Me.RepositoryItemTextEdit1, Me.RepositoryItemTextEdit2})
        Me.Master1.Size = New System.Drawing.Size(979, 352)
        Me.Master1.TabIndex = 12
        Me.Master1.ViewCollection.AddRange(New DevExpress.XtraGrid.Views.Base.BaseView() {Me.Master1GRV})
        '
        'Master1GRV
        '
        Me.Master1GRV.Appearance.FocusedRow.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.Master1GRV.Appearance.FocusedRow.Options.UseBackColor = True
        Me.Master1GRV.Appearance.SelectedRow.BackColor = System.Drawing.Color.Red
        Me.Master1GRV.Appearance.SelectedRow.Options.UseBackColor = True
        Me.Master1GRV.Appearance.ViewCaption.Options.UseTextOptions = True
        Me.Master1GRV.Appearance.ViewCaption.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center
        Me.Master1GRV.Appearance.ViewCaption.TextOptions.VAlignment = DevExpress.Utils.VertAlignment.Center
        Me.Master1GRV.Appearance.ViewCaption.TextOptions.WordWrap = DevExpress.Utils.WordWrap.NoWrap
        Me.Master1GRV.AppearancePrint.EvenRow.Font = New System.Drawing.Font("Tahoma", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Master1GRV.AppearancePrint.EvenRow.Options.UseFont = True
        Me.Master1GRV.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.Style3D
        Me.Master1GRV.CustomizationFormBounds = New System.Drawing.Rectangle(907, 465, 210, 172)
        Me.Master1GRV.GridControl = Me.Master1
        Me.Master1GRV.GroupRowHeight = 30
        Me.Master1GRV.Name = "Master1GRV"
        Me.Master1GRV.OptionsClipboard.CopyColumnHeaders = DevExpress.Utils.DefaultBoolean.[False]
        Me.Master1GRV.OptionsLayout.Columns.AddNewColumns = False
        Me.Master1GRV.OptionsSelection.CheckBoxSelectorColumnWidth = 20
        Me.Master1GRV.OptionsView.ColumnAutoWidth = False
        Me.Master1GRV.OptionsView.ShowGroupPanel = False
        Me.Master1GRV.RowHeight = 21
        '
        'RepositoryItemTextEdit1
        '
        Me.RepositoryItemTextEdit1.AutoHeight = False
        Me.RepositoryItemTextEdit1.Name = "RepositoryItemTextEdit1"
        '
        'RepositoryItemTextEdit2
        '
        Me.RepositoryItemTextEdit2.AutoHeight = False
        Me.RepositoryItemTextEdit2.Name = "RepositoryItemTextEdit2"
        '
        'Label2
        '
        Me.Label2.AutoSize = True
        Me.Label2.Location = New System.Drawing.Point(14, 30)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(43, 13)
        Me.Label2.TabIndex = 514
        Me.Label2.Tag = "Warehouse"
        Me.Label2.Text = "Mã kho"
        '
        'Label3
        '
        Me.Label3.AutoSize = True
        Me.Label3.Location = New System.Drawing.Point(14, 52)
        Me.Label3.Name = "Label3"
        Me.Label3.Size = New System.Drawing.Size(52, 13)
        Me.Label3.TabIndex = 515
        Me.Label3.Tag = "Material code"
        Me.Label3.Text = "Mã vật tư"
        '
        'Label4
        '
        Me.Label4.AutoSize = True
        Me.Label4.Location = New System.Drawing.Point(14, 77)
        Me.Label4.Name = "Label4"
        Me.Label4.Size = New System.Drawing.Size(56, 13)
        Me.Label4.TabIndex = 516
        Me.Label4.Tag = "Recipe"
        Me.Label4.Text = "Công thức"
        '
        'Label5
        '
        Me.Label5.AutoSize = True
        Me.Label5.Location = New System.Drawing.Point(14, 99)
        Me.Label5.Name = "Label5"
        Me.Label5.Size = New System.Drawing.Size(58, 13)
        Me.Label5.TabIndex = 517
        Me.Label5.Tag = "Coefficient O/C"
        Me.Label5.Text = "Hệ số O/C"
        '
        'Label6
        '
        Me.Label6.AutoSize = True
        Me.Label6.Location = New System.Drawing.Point(14, 121)
        Me.Label6.Name = "Label6"
        Me.Label6.Size = New System.Drawing.Size(56, 13)
        Me.Label6.TabIndex = 518
        Me.Label6.Tag = "Coefficient L/T"
        Me.Label6.Text = "Hệ số L/T"
        '
        'Label7
        '
        Me.Label7.AutoSize = True
        Me.Label7.Location = New System.Drawing.Point(229, 99)
        Me.Label7.Name = "Label7"
        Me.Label7.Size = New System.Drawing.Size(88, 13)
        Me.Label7.TabIndex = 519
        Me.Label7.Tag = "Number of working days"
        Me.Label7.Text = "Số ngày làm việc"
        '
        'TxtTen_kho
        '
        Me.TxtTen_kho.BackColor = System.Drawing.Color.White
        Me.TxtTen_kho.Enabled = False
        Me.TxtTen_kho.ForeColor = System.Drawing.Color.Navy
        Me.TxtTen_kho.Location = New System.Drawing.Point(225, 26)
        Me.TxtTen_kho.Name = "TxtTen_kho"
        Me.TxtTen_kho.ReadOnly = True
        Me.TxtTen_kho.Size = New System.Drawing.Size(526, 20)
        Me.TxtTen_kho.TabIndex = 15
        Me.TxtTen_kho.TabStop = False
        '
        'TxtMa_kho
        '
        Me.TxtMa_kho._ActilookupPopup = False
        Me.TxtMa_kho.CyberActilookupPopup = True
        Me.TxtMa_kho.Dv_ListDetail = Nothing
        Me.TxtMa_kho.Dv_Master = Nothing
        Me.TxtMa_kho.FilterClient = ""
        Me.TxtMa_kho.FilterSQL = ""
        Me.TxtMa_kho.Location = New System.Drawing.Point(96, 26)
        Me.TxtMa_kho.Name = "TxtMa_kho"
        Me.TxtMa_kho.Properties.Appearance.ForeColor = System.Drawing.Color.Navy
        Me.TxtMa_kho.Properties.Appearance.Options.UseForeColor = True
        Me.TxtMa_kho.Properties.TextEditStyle = DevExpress.XtraEditors.Controls.TextEditStyles.Standard
        Me.TxtMa_kho.Size = New System.Drawing.Size(124, 20)
        Me.TxtMa_kho.TabIndex = 1
        Me.TxtMa_kho.Table_Name = ""
        '
        'TxtTen_vt
        '
        Me.TxtTen_vt.BackColor = System.Drawing.Color.White
        Me.TxtTen_vt.Enabled = False
        Me.TxtTen_vt.ForeColor = System.Drawing.Color.Navy
        Me.TxtTen_vt.Location = New System.Drawing.Point(225, 48)
        Me.TxtTen_vt.Name = "TxtTen_vt"
        Me.TxtTen_vt.ReadOnly = True
        Me.TxtTen_vt.Size = New System.Drawing.Size(526, 20)
        Me.TxtTen_vt.TabIndex = 16
        Me.TxtTen_vt.TabStop = False
        '
        'TxtMa_vt
        '
        Me.TxtMa_vt._ActilookupPopup = False
        Me.TxtMa_vt.CyberActilookupPopup = True
        Me.TxtMa_vt.Dv_ListDetail = Nothing
        Me.TxtMa_vt.Dv_Master = Nothing
        Me.TxtMa_vt.FilterClient = ""
        Me.TxtMa_vt.FilterSQL = ""
        Me.TxtMa_vt.Location = New System.Drawing.Point(96, 48)
        Me.TxtMa_vt.Name = "TxtMa_vt"
        Me.TxtMa_vt.Properties.Appearance.ForeColor = System.Drawing.Color.Navy
        Me.TxtMa_vt.Properties.Appearance.Options.UseForeColor = True
        Me.TxtMa_vt.Properties.TextEditStyle = DevExpress.XtraEditors.Controls.TextEditStyles.Standard
        Me.TxtMa_vt.Size = New System.Drawing.Size(124, 20)
        Me.TxtMa_vt.TabIndex = 2
        Me.TxtMa_vt.Table_Name = ""
        '
        'TxtCong_thuc
        '
        Me.TxtCong_thuc.Location = New System.Drawing.Point(96, 73)
        Me.TxtCong_thuc.Name = "TxtCong_thuc"
        Me.TxtCong_thuc.Size = New System.Drawing.Size(655, 20)
        Me.TxtCong_thuc.TabIndex = 3
        '
        'TxtHe_So1
        '
        Me.TxtHe_So1.AllowNegative = True
        Me.TxtHe_So1.BackColor = System.Drawing.Color.White
        Me.TxtHe_So1.Flags = 7680
        Me.TxtHe_So1.ForeColor = System.Drawing.Color.Navy
        Me.TxtHe_So1.InputMask = "## ### ### ### ###.##"
        Me.TxtHe_So1.Location = New System.Drawing.Point(96, 95)
        Me.TxtHe_So1.MaxWholeDigits = 16
        Me.TxtHe_So1.Name = "TxtHe_So1"
        Me.TxtHe_So1.RangeMax = 1.7976931348623157E+308R
        Me.TxtHe_So1.RangeMin = -1.7976931348623157E+308R
        Me.TxtHe_So1.Size = New System.Drawing.Size(128, 20)
        Me.TxtHe_So1.TabIndex = 4
        Me.TxtHe_So1.Text = "0.00"
        Me.TxtHe_So1.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        '
        'TxtHe_So2
        '
        Me.TxtHe_So2.AllowNegative = True
        Me.TxtHe_So2.BackColor = System.Drawing.Color.White
        Me.TxtHe_So2.Flags = 7680
        Me.TxtHe_So2.ForeColor = System.Drawing.Color.Navy
        Me.TxtHe_So2.InputMask = "## ### ### ### ###.##"
        Me.TxtHe_So2.Location = New System.Drawing.Point(96, 117)
        Me.TxtHe_So2.MaxWholeDigits = 16
        Me.TxtHe_So2.Name = "TxtHe_So2"
        Me.TxtHe_So2.RangeMax = 1.7976931348623157E+308R
        Me.TxtHe_So2.RangeMin = -1.7976931348623157E+308R
        Me.TxtHe_So2.Size = New System.Drawing.Size(128, 20)
        Me.TxtHe_So2.TabIndex = 5
        Me.TxtHe_So2.Text = "0.00"
        Me.TxtHe_So2.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        '
        'TxtSo_Ngay
        '
        Me.TxtSo_Ngay.AllowNegative = True
        Me.TxtSo_Ngay.BackColor = System.Drawing.Color.White
        Me.TxtSo_Ngay.Flags = 7680
        Me.TxtSo_Ngay.ForeColor = System.Drawing.Color.Navy
        Me.TxtSo_Ngay.InputMask = "## ### ### ### ###"
        Me.TxtSo_Ngay.Location = New System.Drawing.Point(333, 95)
        Me.TxtSo_Ngay.MaxWholeDigits = 13
        Me.TxtSo_Ngay.Name = "TxtSo_Ngay"
        Me.TxtSo_Ngay.RangeMax = 1.7976931348623157E+308R
        Me.TxtSo_Ngay.RangeMin = -1.7976931348623157E+308R
        Me.TxtSo_Ngay.Size = New System.Drawing.Size(136, 20)
        Me.TxtSo_Ngay.TabIndex = 6
        Me.TxtSo_Ngay.Text = "0"
        Me.TxtSo_Ngay.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        '
        'CmbbXuatExcel
        '
        Me.CmbbXuatExcel.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.CmbbXuatExcel.Location = New System.Drawing.Point(759, 67)
        Me.CmbbXuatExcel.Name = "CmbbXuatExcel"
        Me.CmbbXuatExcel.Size = New System.Drawing.Size(106, 31)
        Me.CmbbXuatExcel.TabIndex = 10
        Me.CmbbXuatExcel.Tag = "&Export Excel"
        Me.CmbbXuatExcel.Text = "&Export Excel"
        Me.CmbbXuatExcel.UseVisualStyleBackColor = True
        '
        'CmdLoadData
        '
        Me.CmdLoadData.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.CmdLoadData.Location = New System.Drawing.Point(759, 5)
        Me.CmdLoadData.Name = "CmdLoadData"
        Me.CmdLoadData.Size = New System.Drawing.Size(218, 31)
        Me.CmdLoadData.TabIndex = 7
        Me.CmdLoadData.Tag = "Get data and Count Mip"
        Me.CmdLoadData.Text = "&Lấy dữ liệu Và tính Mip"
        Me.CmdLoadData.UseVisualStyleBackColor = True
        '
        'ROTINHMIP
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.ClientSize = New System.Drawing.Size(982, 556)
        Me.Controls.Add(Me.CmdLoadData)
        Me.Controls.Add(Me.CmbbXuatExcel)
        Me.Controls.Add(Me.TxtSo_Ngay)
        Me.Controls.Add(Me.TxtHe_So2)
        Me.Controls.Add(Me.TxtHe_So1)
        Me.Controls.Add(Me.TxtCong_thuc)
        Me.Controls.Add(Me.TxtTen_vt)
        Me.Controls.Add(Me.TxtMa_vt)
        Me.Controls.Add(Me.TxtTen_kho)
        Me.Controls.Add(Me.TxtMa_kho)
        Me.Controls.Add(Me.Label7)
        Me.Controls.Add(Me.Label6)
        Me.Controls.Add(Me.Label5)
        Me.Controls.Add(Me.Label4)
        Me.Controls.Add(Me.Label3)
        Me.Controls.Add(Me.Label2)
        Me.Controls.Add(Me.Master1)
        Me.Controls.Add(Me.CmdSelectFile)
        Me.Controls.Add(Me.LabM_Ngay_Ct1)
        Me.Controls.Add(Me.TxtNgay_Ct)
        Me.Name = "ROTINHMIP"
        Me.Text = " "
        Me.Controls.SetChildIndex(Me.TxtNgay_Ct, 0)
        Me.Controls.SetChildIndex(Me.LabM_Ngay_Ct1, 0)
        Me.Controls.SetChildIndex(Me.CmdSelectFile, 0)
        Me.Controls.SetChildIndex(Me.Master1, 0)
        Me.Controls.SetChildIndex(Me.Label2, 0)
        Me.Controls.SetChildIndex(Me.Label3, 0)
        Me.Controls.SetChildIndex(Me.Label4, 0)
        Me.Controls.SetChildIndex(Me.Label5, 0)
        Me.Controls.SetChildIndex(Me.Label6, 0)
        Me.Controls.SetChildIndex(Me.Label7, 0)
        Me.Controls.SetChildIndex(Me.TxtMa_kho, 0)
        Me.Controls.SetChildIndex(Me.TxtTen_kho, 0)
        Me.Controls.SetChildIndex(Me.TxtMa_vt, 0)
        Me.Controls.SetChildIndex(Me.TxtTen_vt, 0)
        Me.Controls.SetChildIndex(Me.TxtCong_thuc, 0)
        Me.Controls.SetChildIndex(Me.TxtHe_So1, 0)
        Me.Controls.SetChildIndex(Me.TxtHe_So2, 0)
        Me.Controls.SetChildIndex(Me.TxtSo_Ngay, 0)
        Me.Controls.SetChildIndex(Me.CmbbXuatExcel, 0)
        Me.Controls.SetChildIndex(Me.ButtExit, 0)
        Me.Controls.SetChildIndex(Me.ButtOK, 0)
        Me.Controls.SetChildIndex(Me.GroupBoxLine, 0)
        Me.Controls.SetChildIndex(Me.CmdLoadData, 0)
        CType(Me.Master1, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.Master1GRV, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.RepositoryItemTextEdit1, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.RepositoryItemTextEdit2, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.TxtMa_kho.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.TxtMa_vt.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub
    Friend WithEvents LabM_Ngay_Ct1 As System.Windows.Forms.Label
    Friend WithEvents TxtNgay_Ct As ClsTextBox.txtDate1
    Friend WithEvents CmdSelectFile As System.Windows.Forms.Button
    Friend WithEvents Master1 As DevExpress.XtraGrid.GridControl
    Friend WithEvents Master1GRV As DevExpress.XtraGrid.Views.Grid.GridView
    Friend WithEvents RepositoryItemTextEdit1 As DevExpress.XtraEditors.Repository.RepositoryItemTextEdit
    Friend WithEvents RepositoryItemTextEdit2 As DevExpress.XtraEditors.Repository.RepositoryItemTextEdit
    Friend WithEvents Label2 As System.Windows.Forms.Label
    Friend WithEvents Label3 As System.Windows.Forms.Label
    Friend WithEvents Label4 As System.Windows.Forms.Label
    Friend WithEvents Label5 As System.Windows.Forms.Label
    Friend WithEvents Label6 As System.Windows.Forms.Label
    Friend WithEvents Label7 As System.Windows.Forms.Label
    Friend WithEvents TxtTen_kho As System.Windows.Forms.TextBox
    Friend WithEvents TxtMa_kho As Cyber.SmLists.TxtLookup
    Friend WithEvents TxtTen_vt As System.Windows.Forms.TextBox
    Friend WithEvents TxtMa_vt As Cyber.SmLists.TxtLookup
    Friend WithEvents TxtCong_thuc As System.Windows.Forms.TextBox
    Friend WithEvents TxtHe_So1 As ClsTextBox.txtTien_NT
    Friend WithEvents TxtHe_So2 As ClsTextBox.txtTien_NT
    Friend WithEvents TxtSo_Ngay As ClsTextBox.txtTien_NT
    Friend WithEvents CmbbXuatExcel As System.Windows.Forms.Button
    Friend WithEvents CmdLoadData As System.Windows.Forms.Button

End Class
