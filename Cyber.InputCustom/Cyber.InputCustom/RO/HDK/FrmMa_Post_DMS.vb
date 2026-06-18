Public Class FrmMa_Post_DMS
    Public Property Ma_Post_DMS() As String
        Get
            Ma_Post_DMS = M_Ma_Post_DMS
        End Get
        Set(ByVal Value As String)
            M_Ma_Post_DMS = Value
        End Set
    End Property
    Dim M_Ma_Post_DMS As String = ""
    Dim _DtPost As DataTable
    Dim Dt_Ma_Post_DMS As DataTable
    Dim Dv_Ma_Post_DMS As DataView

    Private Sub FrmUpdateRoHang_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
        Me.Save_OK = False
        V_Load()
        AddHandler ButtOK.Click, AddressOf V_Nhan
    End Sub
    Protected Overrides Sub V_GetValueParameter()
        MyBase.V_GetValueParameter()
        '----------------------------
    End Sub
    Private Sub V_Load()
        GetCombo()
    End Sub

    Sub GetCombo()
        'Dim Mau_Repo As String = ""
        ''---
        'Dim DsCombo As New DataSet
        'DsCombo = CyberSmlib.SQLExcuteStoreProcedure(AppConn, "CP_GetComboboxMa_Post_DMS", M_Ma_Dvcs + "#" + M_User_Name)
        '_DtPost = DsCombo.Tables(0)
        'Mau_Repo = DsCombo.Tables(1).Rows(0).Item("Ma_Post_DMS")
        'CyberFill.V_FillComBoxValue(Me.CbbMa_Post_DMS, _DtPost, "Ma_Post_DMS", "Ten_Post_DMS", Mau_Repo)


        Dim DsTmp As DataSet = CyberSmlib.SQLExcuteStoreProcedure(AppConn, "CP_GetComboboxMa_Post_DMS", M_Ma_Dvcs & "#" & M_User_Name)
        Dt_Ma_Post_DMS = DsTmp.Tables(0).Copy
        DsTmp.Dispose()
        Dv_Ma_Post_DMS = New DataView(Dt_Ma_Post_DMS)
        CyberFill.V_FillComBoxValue(CbbMa_Post_DMS, Dv_Ma_Post_DMS, "Ma_Post_DMS", "Ten_Post_DMS", M_Ma_Post_DMS)
    End Sub

    Private Sub V_Nhan(ByVal sender As System.Object, ByVal e As System.EventArgs)
        Me.Save_OK = True
        Dim M_strParameterStore As String = ""
        'Me.Tag = M_strParameterStore
        Me.Ma_Post_DMS = CbbMa_Post_DMS.SelectedValue
        M_Ma_Post_DMS = CbbMa_Post_DMS.SelectedValue
        'CyberSmlib.FlushMemorySave()
        Me.Close()
    End Sub
End Class
