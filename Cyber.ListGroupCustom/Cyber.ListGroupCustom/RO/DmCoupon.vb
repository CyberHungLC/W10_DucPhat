Public Class DMCOUPON
    Dim DrReturn As DataRow
    Dim DsLookup As New DataSet
    Private Sub FDMTD1_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
        V_GetChkErro()
        V_Load()
        CyberSupport.Translaste(Me, M_LAN, True)
        CyberSmodb.SetListFixLengthEnabled(Me, Me.Tb_Name, Appconn, Me.Mode, M_User_Name, CyberSmlib)
        'Cyber.ListGroupGL.Sys.SetAutoCode(Appconn, Me.Tb_Name, Me.Mode, CyberSmlib, CyberSmodb, TxtMa_Coupont, TxtNh_Coupont1, TxtNh_Coupont2, TxtNh_Coupont3, TxtNh_Coupont4, TxtNh_Coupont5)
        'TxtMa_Coupont.Focus()
        CyberSupport.Translaste(Me, M_LAN, True)
    End Sub
#Region "Load"
    Protected Overrides Sub V_Load()
        MyBase.V_Load()

        If TxtNh_Coupon1.Text.Trim = "" Then TxtTen_Nh_Coupon1.Text = "" Else TxtTen_Nh_Coupon1.Text = CyberSmodb.SQLGetvalue(Appconn, "Ten_Nh", "DmNhCoupon", "(Loai_Nh = '1' AND Ma_Nh = N'" & TxtNh_Coupon1.Text.Trim & "')", CyberSmlib)
        If TxtNh_Coupon2.Text.Trim = "" Then TxtTen_Nh_Coupon2.Text = "" Else TxtTen_Nh_Coupon2.Text = CyberSmodb.SQLGetvalue(Appconn, "Ten_Nh", "DmNhCoupon", "(Loai_Nh = '2' AND Ma_Nh = N'" & TxtNh_Coupon2.Text.Trim & "')", CyberSmlib)
        If TxtNh_Coupon3.Text.Trim = "" Then TxtTen_Nh_Coupon3.Text = "" Else TxtTen_Nh_Coupon3.Text = CyberSmodb.SQLGetvalue(Appconn, "Ten_Nh", "DmNhCoupon", "(Loai_Nh = '3' AND Ma_Nh = N'" & TxtNh_Coupon3.Text.Trim & "')", CyberSmlib)
        If TxtNh_Coupon4.Text.Trim = "" Then TxtTen_Nh_Coupon4.Text = "" Else TxtTen_Nh_Coupon4.Text = CyberSmodb.SQLGetvalue(Appconn, "Ten_Nh", "DmNhCoupon", "(Loai_Nh = '4' AND Ma_Nh = N'" & TxtNh_Coupon4.Text.Trim & "')", CyberSmlib)
        If TxtNh_Coupon5.Text.Trim = "" Then TxtTen_Nh_Coupon5.Text = "" Else TxtTen_Nh_Coupon5.Text = CyberSmodb.SQLGetvalue(Appconn, "Ten_Nh", "DmNhCoupon", "(Loai_Nh = '5' AND Ma_Nh = N'" & TxtNh_Coupon5.Text.Trim & "')", CyberSmlib)
        If TxtTk_No.Text.Trim = "" Then TxtTen_Tk_No.Text = "" Else TxtTen_Tk_No.Text = CyberSmodb.SQLGetvalue(Appconn, "Ten_Tk", "DmTk", "(Tk = N'" & TxtTk_No.Text.Trim & "')", CyberSmlib)
        If TxtTk_Co.Text.Trim = "" Then TxtTen_Tk_Co.Text = "" Else TxtTen_Tk_Co.Text = CyberSmodb.SQLGetvalue(Appconn, "Ten_Tk", "DmTk", "(Tk = N'" & TxtTk_Co.Text.Trim & "')", CyberSmlib)

        If Me.Mode = "M" Then TxtMa_Dvcs.Text = M_Ma_Dvcs
    End Sub
    Protected Overrides Sub V_Addhander()
        MyBase.V_Addhander()
        'Nh_Coupont1
        RemoveHandler TxtNh_Coupon1.CyberValiting, AddressOf V_Nh_Coupon1
        RemoveHandler TxtNh_Coupon1.CyberLeave, AddressOf L_Nh_Coupon1
        AddHandler TxtNh_Coupon1.CyberValiting, AddressOf V_Nh_Coupon1
        AddHandler TxtNh_Coupon1.CyberLeave, AddressOf L_Nh_Coupon1
        'Nh_Coupont2
        RemoveHandler TxtNh_Coupon2.CyberValiting, AddressOf V_Nh_Coupon2
        RemoveHandler TxtNh_Coupon2.CyberLeave, AddressOf L_Nh_Coupon2
        AddHandler TxtNh_Coupon2.CyberValiting, AddressOf V_Nh_Coupon2
        AddHandler TxtNh_Coupon2.CyberLeave, AddressOf L_Nh_Coupon2
        'Nh_Coupont3
        RemoveHandler TxtNh_Coupon3.CyberValiting, AddressOf V_Nh_Coupon3
        RemoveHandler TxtNh_Coupon3.CyberLeave, AddressOf L_Nh_Coupon3
        AddHandler TxtNh_Coupon3.CyberValiting, AddressOf V_Nh_Coupon3
        AddHandler TxtNh_Coupon3.CyberLeave, AddressOf L_Nh_Coupon3
        'Nh_Coupont4
        RemoveHandler TxtNh_Coupon4.CyberValiting, AddressOf V_Nh_Coupon4
        RemoveHandler TxtNh_Coupon4.CyberLeave, AddressOf L_Nh_Coupon4
        AddHandler TxtNh_Coupon4.CyberValiting, AddressOf V_Nh_Coupon4
        AddHandler TxtNh_Coupon4.CyberLeave, AddressOf L_Nh_Coupon4
        'Nh_Coupont5
        RemoveHandler TxtNh_Coupon5.CyberValiting, AddressOf V_Nh_Coupon5
        RemoveHandler TxtNh_Coupon5.CyberLeave, AddressOf L_Nh_Coupon5
        AddHandler TxtNh_Coupon5.CyberValiting, AddressOf V_Nh_Coupon5
        AddHandler TxtNh_Coupon5.CyberLeave, AddressOf L_Nh_Coupon5
        'Tk_No
        RemoveHandler TxtTk_No.CyberValiting, AddressOf V_Tk_No
        RemoveHandler TxtTk_No.CyberLeave, AddressOf L_Tk_No
        AddHandler TxtTk_No.CyberValiting, AddressOf V_Tk_No
        AddHandler TxtTk_No.CyberLeave, AddressOf L_Tk_No
        'Tk_Co
        RemoveHandler TxtTk_Co.CyberValiting, AddressOf V_Tk_Co
        RemoveHandler TxtTk_Co.CyberLeave, AddressOf L_Tk_Co
        AddHandler TxtTk_Co.CyberValiting, AddressOf V_Tk_Co
        AddHandler TxtTk_Co.CyberLeave, AddressOf L_Tk_Co
    End Sub
    Protected Overrides Sub V_GetValueParameter()
        MyBase.V_GetValueParameter()
    End Sub
#End Region
#Region "Valid"
#Region "Vali --- Nh_Coupon1"
    Private Sub V_Nh_Coupon1(ByVal sender As System.Object, ByVal e As System.EventArgs)
        TxtNh_Coupon1.V_LookUp(M_LAN, M_Para, oSysvar, Appconn, DsLookup, "Ma_Nh", "DmNhCoupon", "1=1", "Loai_Nh ='1'")
    End Sub
    Private Sub L_Nh_Coupon1(ByVal sender As System.Object, ByVal e As System.EventArgs)
        DrReturn = TxtNh_Coupon1.GetRowsSelectData(True)
        If Not DrReturn Is Nothing Then
            TxtNh_Coupon1.Text = DrReturn.Item("Ma_Nh")
            TxtTen_Nh_Coupon1.Text = DrReturn.Item("Ten_Nh")
        Else
            TxtNh_Coupon1.Text = ""
            TxtTen_Nh_Coupon1.Text = ""
        End If
    End Sub
#End Region
#Region "Vali --- Nh_Coupon2"
    Private Sub V_Nh_Coupon2(ByVal sender As System.Object, ByVal e As System.EventArgs)
        TxtNh_Coupon2.V_LookUp(M_LAN, M_Para, oSysvar, Appconn, DsLookup, "Ma_Nh", "DmNhCoupon", "1=1", "Loai_Nh ='2'")
    End Sub
    Private Sub L_Nh_Coupon2(ByVal sender As System.Object, ByVal e As System.EventArgs)
        DrReturn = TxtNh_Coupon2.GetRowsSelectData(True)
        If Not DrReturn Is Nothing Then
            TxtNh_Coupon2.Text = DrReturn.Item("Ma_Nh")
            TxtTen_Nh_Coupon2.Text = DrReturn.Item("Ten_Nh")
        Else
            TxtNh_Coupon2.Text = ""
            TxtTen_Nh_Coupon2.Text = ""
        End If
    End Sub
#End Region
#Region "Vali --- Nh_Coupon3"
    Private Sub V_Nh_Coupon3(ByVal sender As System.Object, ByVal e As System.EventArgs)
        TxtNh_Coupon3.V_LookUp(M_LAN, M_Para, oSysvar, Appconn, DsLookup, "Ma_Nh", "DmNhCoupon", "1=1", "Loai_Nh ='3'")
    End Sub
    Private Sub L_Nh_Coupon3(ByVal sender As System.Object, ByVal e As System.EventArgs)
        DrReturn = TxtNh_Coupon3.GetRowsSelectData(True)
        If Not DrReturn Is Nothing Then
            TxtNh_Coupon3.Text = DrReturn.Item("Ma_Nh")
            TxtTen_Nh_Coupon3.Text = DrReturn.Item("Ten_Nh")
        Else
            TxtNh_Coupon3.Text = ""
            TxtTen_Nh_Coupon3.Text = ""
        End If
    End Sub
#End Region
#Region "Vali --- Nh_Coupon4"
    Private Sub V_Nh_Coupon4(ByVal sender As System.Object, ByVal e As System.EventArgs)
        TxtNh_Coupon4.V_LookUp(M_LAN, M_Para, oSysvar, Appconn, DsLookup, "Ma_Nh", "DmNhCoupon", "1=1", "Loai_Nh ='4'")
    End Sub
    Private Sub L_Nh_Coupon4(ByVal sender As System.Object, ByVal e As System.EventArgs)
        DrReturn = TxtNh_Coupon4.GetRowsSelectData(True)
        If Not DrReturn Is Nothing Then
            TxtNh_Coupon4.Text = DrReturn.Item("Ma_Nh")
            TxtTen_Nh_Coupon4.Text = DrReturn.Item("Ten_Nh")
        Else
            TxtNh_Coupon4.Text = ""
            TxtTen_Nh_Coupon4.Text = ""
        End If
    End Sub
#End Region
#Region "Vali --- Nh_Coupon5"
    Private Sub V_Nh_Coupon5(ByVal sender As System.Object, ByVal e As System.EventArgs)
        TxtNh_Coupon5.V_LookUp(M_LAN, M_Para, oSysvar, Appconn, DsLookup, "Ma_Nh", "DmNhCoupon", "1=1", "Loai_Nh ='5'")
    End Sub
    Private Sub L_Nh_Coupon5(ByVal sender As System.Object, ByVal e As System.EventArgs)
        DrReturn = TxtNh_Coupon5.GetRowsSelectData(True)
        If Not DrReturn Is Nothing Then
            TxtNh_Coupon5.Text = DrReturn.Item("Ma_Nh")
            TxtTen_Nh_Coupon5.Text = DrReturn.Item("Ten_Nh")
        Else
            TxtNh_Coupon5.Text = ""
            TxtTen_Nh_Coupon5.Text = ""
        End If
    End Sub
#End Region
#Region "Vali --- Tk_No"
    Private Sub V_Tk_No(ByVal sender As System.Object, ByVal e As System.EventArgs)
        TxtTk_No.V_LookUp(M_LAN, M_Para, oSysvar, Appconn, DsLookup, "Tk", "DmTk", "1=1", "1=1")
    End Sub
    Private Sub L_Tk_No(ByVal sender As System.Object, ByVal e As System.EventArgs)
        DrReturn = TxtTk_No.GetRowsSelectData(True)
        If Not DrReturn Is Nothing Then
            TxtTk_No.Text = DrReturn.Item("Tk")
            TxtTen_Tk_No.Text = DrReturn.Item("Ten_Tk")
        Else
            TxtTk_No.Text = ""
            TxtTen_Tk_No.Text = ""
        End If
    End Sub
#End Region
#Region "Vali --- Tk_Co"
    Private Sub V_Tk_Co(ByVal sender As System.Object, ByVal e As System.EventArgs)
        TxtTk_Co.V_LookUp(M_LAN, M_Para, oSysvar, Appconn, DsLookup, "Tk", "DmTk", "1=1", "1=1")
    End Sub
    Private Sub L_Tk_Co(ByVal sender As System.Object, ByVal e As System.EventArgs)
        DrReturn = TxtTk_Co.GetRowsSelectData(True)
        If Not DrReturn Is Nothing Then
            TxtTk_Co.Text = DrReturn.Item("Tk")
            TxtTen_Tk_Co.Text = DrReturn.Item("Ten_Tk")
        Else
            TxtTk_Co.Text = ""
            TxtTen_Tk_Co.Text = ""
        End If
    End Sub
#End Region
#End Region
#Region "Buuton"
    Protected Overrides Sub V_Save(ByVal sender As Object, ByVal e As System.EventArgs)
        Dim _Value As String = V_GetCode(Me, Mode, M_Ma_Dvcs, M_User_Name)
        'If Not _Value.Trim = "" Then TxtMa_Coupont.Text = _Value
        CyberSmodb.AddValueToRow(Me.DrNew, Me)
        If Not CyberSmlistSys.SaveToSQLOfList(Appconn, oSysvar, Me, CyberSmodb, CyberSmlib, CyberSupport) Then Exit Sub
        MyBase.V_Save(sender, e) '// khong xoa doan nay
    End Sub
    Protected Overrides Sub V_Exit(ByVal sender As Object, ByVal e As System.EventArgs) ''// Su ly truoc khi thoat truong trinh viet vao day
        MyBase.V_Exit(sender, e) '// khong xoa doan nay
    End Sub
#End Region
End Class
