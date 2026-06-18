Public Class RO_DVBK02
    Dim CyberMe As New Cyber.ReportsCustom.Sys
    Dim _DtTTCP As DataTable
    Dim DrReturn As DataRow
    Dim DsLookup As DataSet

    Dim CyberVoucher As New Cyber.Voucher.Sys
    Private Sub BCDV_016_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
        V_AddMenuShorcut()
        V_Load()
        V_Addhander()

    End Sub
#Region "Load"
#Region "Chi tiet theo"
#End Region
    Private Sub V_Load()
        CyberMe.V_LoadLoai_BC(ChkVND, ChkNT)
        Me.is_continue = False
        Me.CyberFill.V_FillComBoxValue(Me.CBBMa_Dvcs, Me.DtUnists, "Ma_Dvcs", "Ten_Dvcs", Me.Ma_Dvcs)
        '--------------------------------------------------------------------------------------------------------------------------------------
        ' Load cửa hàng
        Dim _DsTTCP As DataSet
        _DsTTCP = CyberSmLib.SQLExcuteStoreProcedure(AppConn, "CP_LoadReportsTTCP", Me.Ma_Dvcs.Trim + "#" + Me.User_Name.Trim)
        For i As Integer = 0 To _DsTTCP.Tables.Count - 1
            CyberSmodb.SetNotNullTable(_DsTTCP.Tables(i))
        Next
        _DtTTCP = _DsTTCP.Tables(0)
        CyberFill.V_FillComBoxDefaul(Me.CmbMa_TTCP, _DtTTCP, "Ma_TTCP", "Ten_TTCP", "Ngam_Dinh")

        '--------------------------------------------------------------------------------------------------------------------------------------
        '----Set
        TxtM_Ngay_Ct1.Value = Now.Date
        TxtM_Ngay_Ct2.Value = Now.Date
        TxtM_Ngay_Ct1.Text = CyberSmLib.GetKeyValueRegistryDate(Me.sysvar, TxtM_Ngay_Ct1)
        TxtM_Ngay_Ct2.Text = CyberSmLib.GetKeyValueRegistryDate(Me.sysvar, TxtM_Ngay_Ct2)

        TxtMa_TTCP.Text = CyberSmLib.GetKeyValueRegistry(Me.sysvar, TxtMa_TTCP)

        If TxtMa_TTCP.Text.Trim = "" Then TxtTen_TTCP.Text = "" Else TxtTen_TTCP.Text = CyberSmodb.SQLGetvalue(AppConn, "Ten_Kh", "DmKh", "(Ma_kh = N'" + TxtMa_TTCP.Text.Trim + "')", CyberSmLib)

        Me.CyberSmodb.GetValueToControler(Me)
    End Sub
    Private Sub V_Addhander()
        RemoveHandler ButtOK.Click, AddressOf V_Nhan
        RemoveHandler ButtExit.Click, AddressOf V_Exit
        AddHandler ButtOK.Click, AddressOf V_Nhan
        AddHandler ButtExit.Click, AddressOf V_Exit

        '--ma khach hang
        AddHandler TxtMa_TTCP.CyberValiting, AddressOf V_Ma_TTCP
        AddHandler TxtMa_TTCP.CyberLeave, AddressOf L_Ma_TTCP
        '--ma khach hang
        AddHandler Txtuser_name.CyberValiting, AddressOf V_user_name
        AddHandler Txtuser_name.CyberLeave, AddressOf L_user_name

    End Sub
#End Region
#Region "Valid"
#Region "Vali --- user_name"
    Private Sub V_user_name(ByVal sender As System.Object, ByVal e As System.ComponentModel.CancelEventArgs)
        Txtuser_name.V_LookUp(Me.LAN, Me.Para, Me.sysvar, AppConn, DsLookup, "user_name", "Userinfo", "1=1", "1=1")
    End Sub
    Private Sub L_user_name(ByVal sender As System.Object, ByVal e As System.ComponentModel.CancelEventArgs)
        If Txtuser_name.Text = "" Then
            TxtComment.Text = ""
            Exit Sub
        End If
        DrReturn = Txtuser_name.GetRowsSelectData(False)
        If Not DrReturn Is Nothing Then
            Txtuser_name.Text = DrReturn.Item("user_name")
            TxtComment.Text = DrReturn.Item("Comment")
        Else
            Txtuser_name.Text = ""
            TxtComment.Text = ""
        End If
    End Sub
#End Region
#Region "Valid --- Ma_TTCP"
    Private Sub V_Ma_TTCP(ByVal sender As System.Object, ByVal e As System.ComponentModel.CancelEventArgs)
        TxtMa_TTCP.V_LookUp(Me.LAN, Me.Para, Me.sysvar, AppConn, DsLookup, "Ma_TTCP", "DmTTCP", "1=1", "1=1")
    End Sub
    Private Sub L_Ma_TTCP(ByVal sender As System.Object, ByVal e As System.ComponentModel.CancelEventArgs)
        DrReturn = TxtMa_TTCP.GetRowsSelectData(True)
        If Not DrReturn Is Nothing Then
            TxtMa_TTCP.Text = DrReturn.Item("Ma_TTCP")
            TxtTen_TTCP.Text = DrReturn.Item("Ten_TTCP")
        Else
            TxtMa_TTCP.Text = ""
            TxtTen_TTCP.Text = ""
            Exit Sub
        End If
    End Sub
#End Region
#End Region
#Region "Button"
    Private Sub V_Nhan(ByVal sender As System.Object, ByVal e As System.EventArgs)
        Dim Dt1 As Date = TxtM_Ngay_Ct1.Value
        Dim Dt2 As Date = TxtM_Ngay_Ct2.Value
        Dim _Ma_Dvcs_Filter As String = Me.CBBMa_Dvcs.SelectedValue.ToString.Trim

        Dim M_strParameterStore As String = Dt1.ToString("yyyyMMdd") & "#" & Dt2.ToString("yyyyMMdd").Trim
        M_strParameterStore = M_strParameterStore & "#" & TxtSo_RO.Text.Trim
        M_strParameterStore = M_strParameterStore & "#" & Txtuser_name.Text.Trim
        M_strParameterStore = M_strParameterStore & "#" & TxtMa_TTCP.Text.Trim
        M_strParameterStore = M_strParameterStore & "#" & CyberMe.V_GetValueCombox(CmbMa_TTCP)
        M_strParameterStore = M_strParameterStore & "#" & CyberMe.GetLoai_BC(ChkVND, ChkNT)
        M_strParameterStore = M_strParameterStore & "#" & _Ma_Dvcs_Filter
        M_strParameterStore = M_strParameterStore & "#" & Me.User_Name.Trim
        '-----------------------------------------------------------------------------
        Me.is_continue = True
        Dim M_strFieldValue As String = ""
        Dim M_strFieldName As String = ""
        CyberSmodb.GetValueControler(Me, M_strFieldName, M_strFieldValue, "")
        Me.Tag_Field = M_strFieldName
        Me.Tag_Value = M_strFieldValue
        CyberSmLib.SaveRegistry(Me, Me.sysvar)
        Me.Tag = M_strParameterStore
        Me.Close()
    End Sub
    Private Sub V_Exit(ByVal sender As System.Object, ByVal e As System.EventArgs)
        Me.Close()
    End Sub
    Private Sub V_AddMenuShorcut()
        Dim mnItems = New ContextMenu
        Dim mnItemsNhan As New MenuItem(IIf(Me.LAN = "V", "Chấp nhận", "OK"), AddressOf V_Nhan, Keys.Control + Keys.Enter)
        Dim mnItemsExit As New MenuItem(IIf(Me.LAN = "V", "Quay ra", "Exit"), AddressOf V_Exit, Keys.Escape)
        mnItems.MenuItems.Add(mnItemsNhan)
        mnItems.MenuItems.Add(mnItemsExit)
        Me.ContextMenu = mnItems
    End Sub
#End Region
End Class
