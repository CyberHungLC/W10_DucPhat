Imports System.Windows.Forms
Public Class ROTINHMIP
    Dim DrReturn As DataRow
    Dim DsLookup As New DataSet
    Dim FileName As String
    Dim DsData As New DataSet
    Dim tbMaster, tbHeader As New DataTable
    Dim DvMaster, DvHeader As New DataView
 
    Dim DrDmct As DataRow
    Dim _Tab_Boolean As Boolean = False
    Private Sub ROTINHMIP_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
        TxtNgay_Ct.Value = Now.Date
        Me.Save_OK = False
        V_Load()
        V_AddHandler()
        CyberSupport.Translaste(Me, M_LAN, True)
    End Sub
    Protected Overrides Sub V_GetValueParameter()
        MyBase.V_GetValueParameter()
        '----------------------------
    End Sub
    Private Sub V_Load()

        Dim mnItemsMail = New ContextMenu

        Dim mnItemsF4 As New MenuItem("Thêm dòng", AddressOf V_ShortAddItem, Keys.F4)
        Dim mnItemsF8 As New MenuItem("Xóa dòng", AddressOf V_ShortDeleteItem, Keys.F8)

        mnItemsMail.MenuItems.Add(mnItemsF4)
        mnItemsMail.MenuItems.Add(mnItemsF8)

        Me.ContextMenu = mnItemsMail

        TxtNgay_Ct.Value = Now
        TxtHe_So1.Text = "0.5"
        TxtHe_So2.Text = "0.5"
        TxtSo_Ngay.Text = "26"
        TxtCong_thuc.Text = "MAD*(He_So1+He_So2+S_SL+S_SD)/SO_NGAY"

        DsData = CyberSmlib.SQLExcuteStoreProcedure(AppConn, "Cp_LoadHeaderMip", M_Ma_Dvcs & "#" & M_User_Name)
        tbHeader = DsData.Tables(0)
        tbMaster = DsData.Tables(1)
        DvHeader = New DataView(tbHeader)
        DvMaster = New DataView(tbMaster)
        CyberFill.V_FillReports(Master1GRV, M_LAN, DvHeader, DvMaster)
        Master1GRV.GridControl.DataSource = DvMaster

        If Not TxtMa_kho.Text = "" Then TxtTen_kho.Text = CyberSmodb.SQLGetvalue(AppConn, "Ten_kho", "Dmkho", "(Ma_kho= N'" + TxtMa_kho.Text.Trim + "')", CyberSmlib)
        If Not TxtMa_vt.Text = "" Then TxtTen_vt.Text = CyberSmodb.SQLGetvalue(AppConn, "Ten_vt", "Dmvt", "(Ma_vt= N'" + TxtMa_vt.Text.Trim + "')", CyberSmlib)

    End Sub
    Private Sub V_AddHandler()
        AddHandler ButtOK.Click, AddressOf V_Nhan
        AddHandler CmdSelectFile.Click, AddressOf V_SelectFile
        AddHandler CmdLoadData.Click, AddressOf V_LoadData
        AddHandler CmbbXuatExcel.Click, AddressOf V_XuatExcel

        '--Ma_kho
        RemoveHandler TxtMa_kho.CyberValiting, AddressOf V_Ma_kho
        RemoveHandler TxtMa_kho.CyberLeave, AddressOf L_Ma_kho
        AddHandler TxtMa_kho.CyberValiting, AddressOf V_Ma_kho
        AddHandler TxtMa_kho.CyberLeave, AddressOf L_Ma_kho

        '--Ma_vt
        RemoveHandler TxtMa_vt.CyberValiting, AddressOf V_Ma_vt
        RemoveHandler TxtMa_vt.CyberLeave, AddressOf L_Ma_vt
        AddHandler TxtMa_vt.CyberValiting, AddressOf V_Ma_vt
        AddHandler TxtMa_vt.CyberLeave, AddressOf L_Ma_vt
    End Sub
    Private Sub V_Nhan(ByVal sender As System.Object, ByVal e As System.EventArgs)
        Me.Save_OK = False
        Dim dt As Date
        dt = TxtNgay_Ct.Value
        '----------------------------------------------------------------------------
        Dim Field As String = ""
        Dim Value As String = ""
        Dim Dstmp As DataSet
        For i As Integer = 0 To tbMaster.Rows.Count - 1
            For j As Integer = i + 1 To tbMaster.Rows.Count - 1
                If tbMaster.Rows(i)("Ma_vt").ToString.Trim = tbMaster.Rows(j)("Ma_vt").ToString.Trim Then
                    MsgBox("Mã " & tbMaster.Rows(i)("Ma_vt").ToString.Trim & " dòng số " & (i + 1).ToString & " và dòng số " & (j + 1).ToString, MsgBoxStyle.Critical, Sysvar("M_CYBER_VER"))
                    Exit Sub
                End If
            Next
        Next
        Dim arr As Object(,) = New Object(tbMaster.Rows.Count, 1) {}
        Dim iRows As Integer = 0
        For Each DrData As DataRow In tbMaster.Rows
            'If DrData.Item("MIP_TT") <= 0 Then
            '    Continue For
            'End If
            V_GetValueRowDataTable(DrData, Field, Value)
            arr(iRows, 0) = Field
            arr(iRows, 1) = Value
            iRows += 1
            Dstmp = CyberSmlib.SQLExcuteStoreProcedure(AppConn, "CP_INChkMip", Field & "#" & Value & "#" & M_Ma_Dvcs & "#" & M_User_Name)
            If Dstmp.Tables(0).Rows.Count > 0 Then
                If Dstmp.Tables(0).Rows(0)("Status").ToString.Trim.ToUpper = "N" Then
                    MsgBox(Dstmp.Tables(0).Rows(0)("NOTE").ToString.Trim, MsgBoxStyle.Critical, Sysvar("M_CYBER_VER"))
                    Exit Sub
                End If
            End If
        Next
        iRows = 0
        For Each DrData As DataRow In tbMaster.Rows
            'If DrData.Item("MIP_TT") <= 0 Then
            '    Continue For
            'End If
            Dstmp = CyberSmlib.SQLExcuteStoreProcedure(AppConn, "Cp_INSaveMip", arr(iRows, 0) & "#" & arr(iRows, 1) & "#" & M_Ma_Dvcs & "#" & M_User_Name)
            iRows += 1
        Next

        '----------------------------------------------------------------------------       
        MsgBox("Đã thực hiện xong", MsgBoxStyle.OkOnly, Sysvar("M_CYBER_VER"))
        CyberSmlib.FlushMemorySave()
        Me.Close()
    End Sub
    Private Sub V_SelectFile(ByVal sender As System.Object, ByVal e As System.EventArgs)
        Dim tbImport As DataTable
        tbImport = CyberExport.V_ImportDataToGridview(AppConn, Sysvar, Para, Master1GRV, tbMaster, M_LAN)
        If tbImport Is Nothing Then Exit Sub
        For Each dr As DataRow In tbImport.Select("Ma_vt<>''")
            tbMaster.ImportRow(dr)
        Next
        tbMaster.AcceptChanges()
    End Sub
    Private Sub V_XuatExcel(ByVal sender As System.Object, ByVal e As System.EventArgs)
        Dim _Dt_Title As New DataTable
        _Dt_Title.Columns.Add("Title1")
        _Dt_Title.Columns.Add("Title2")
        _Dt_Title.Columns.Add("Tu_ngay")
        Dim _Title As String = Me.Text.Trim
        Dim _Tu_Ngay As String = "NGÀY " & TxtNgay_Ct.Text.Trim
        _Title = _Title.ToUpper
        _Tu_Ngay = _Tu_Ngay.ToUpper
        _Dt_Title.Rows.Add(_Title, _Title, _Tu_Ngay)
        Dim _Dv_Title As DataView = New DataView(_Dt_Title)
        If CyberExport Is Nothing Then CyberExport = New Cyber.Export.Sys
        CyberExport.V_ExportToXls(AppConn, Master1GRV, _Dv_Title, DvMaster, Me.Para, Me.Sysvar, Me.Lan, M_Ma_Dvcs, M_User_Name, "C:\CYBER_DsXE.xls")
    End Sub

#Region "Vali --- Ma_kho"
    Private Sub V_Ma_kho(ByVal sender As System.Object, ByVal e As System.ComponentModel.CancelEventArgs)
        TxtMa_kho.V_LookUp(Me.Lan, Me.Para, Me.Sysvar, AppConn, DsLookup, "Ma_kho", "Dmkho", "1=1", "1=1")
    End Sub
    Private Sub L_Ma_kho(ByVal sender As System.Object, ByVal e As System.ComponentModel.CancelEventArgs)
        If TxtMa_kho.Text = "" Then
            TxtTen_kho.Text = ""
            Exit Sub
        End If
        DrReturn = TxtMa_kho.GetRowsSelectData(False)
        If Not DrReturn Is Nothing Then
            TxtMa_kho.Text = DrReturn.Item("ma_kho")
            TxtTen_kho.Text = DrReturn.Item("Ten_kho")
        Else
            TxtMa_kho.Text = ""
            TxtTen_kho.Text = ""
        End If
    End Sub
#End Region
#Region "Vali --- Ma_vt"
    Private Sub V_Ma_vt(ByVal sender As System.Object, ByVal e As System.ComponentModel.CancelEventArgs)
        TxtMa_vt.V_LookUp(Me.Lan, Me.Para, Me.Sysvar, AppConn, DsLookup, "Ma_vt", "Dmvt", "1=1", "1=1")
    End Sub
    Private Sub L_Ma_vt(ByVal sender As System.Object, ByVal e As System.ComponentModel.CancelEventArgs)
        If TxtMa_vt.Text = "" Then
            TxtTen_vt.Text = ""
            Exit Sub
        End If
        DrReturn = TxtMa_vt.GetRowsSelectData(False)
        If Not DrReturn Is Nothing Then
            TxtMa_vt.Text = DrReturn.Item("ma_vt")
            TxtTen_vt.Text = DrReturn.Item("Ten_vt")
        Else
            TxtMa_vt.Text = ""
            TxtTen_vt.Text = ""
        End If
    End Sub
#End Region
#Region "Them, Xoa ...."
    Private Sub V_ShortAddItem(ByVal sender As System.Object, ByVal e As System.EventArgs)
        Dim iRow As Integer = Master1GRV.FocusedRowHandle
        V_AddItem(iRow)
    End Sub
    Private Sub V_ShortDeleteItem(ByVal sender As System.Object, ByVal e As System.EventArgs)
        Dim iRow As Integer = Master1GRV.FocusedRowHandle
        If iRow < 0 Then Exit Sub
        If Not CyberSupport.V_DeleteItemVoucher(Sysvar, M_LAN, "", iRow, DvMaster, AppConn) Then Exit Sub
        DvMaster.Delete(iRow)
        DvMaster.Table.AcceptChanges()
    End Sub
    Private Sub V_AddItem(Optional ByVal iRow As Integer = -1)
        Dim DrvOld As DataRowView
        If iRow >= 0 Then DrvOld = DvMaster.Item(iRow) Else DrvOld = Nothing
        DvMaster.Table.Rows.Add()
        CyberSmodb.SetValueBlankRow(DvMaster.Table.Rows(DvMaster.Table.Rows.Count - 1))
        'CyberSupport.SetCarryOn(DrvOld, DvMaster.Table.Rows(DvMaster.Table.Rows.Count - 1), New DataView(M_DsHead.Tables(1)))
        iRow = DvMaster.Count - 1
        CyberFill.V_ForcusCell(Master1GRV, iRow, 0)

    End Sub
#End Region
    Private Sub V_LoadData(ByVal sender As System.Object, ByVal e As System.EventArgs)
        Tinh_Toan("0")
    End Sub
    Private Sub Tinh_Toan(ByVal M_Loai As String)
        Dim _strField, _strValue As String
        CyberSmodb.GetValueControler(Me, _strField, _strValue)

        Dim _dsTmp As DataSet
        _dsTmp = CyberSmlib.SQLExcuteStoreProcedure(AppConn, "CP_INTINHMIP", M_Loai & "#" & _strField.Trim & "#" & _strValue.Trim & "#" & M_Ma_Dvcs.Trim & "#" & M_User_Name.Trim)
        CyberSmodb.SetNotNullTable(_dsTmp.Tables(0))

        tbMaster.Clear()
        For i As Integer = 0 To _dsTmp.Tables(0).Rows.Count - 1
            tbMaster.ImportRow(_dsTmp.Tables(0).Rows(i))
        Next
    End Sub
    Sub V_GetValueRowDataTable(ByVal drData As DataRow, ByRef Field As String, ByRef Value As String)
        For Each dcData As DataColumn In drData.Table.Columns
            Field &= dcData.ColumnName.Trim & "!~!"
            Value &= drData(dcData.ColumnName.Trim).ToString.Trim & "!~!"
        Next
    End Sub

    
End Class
