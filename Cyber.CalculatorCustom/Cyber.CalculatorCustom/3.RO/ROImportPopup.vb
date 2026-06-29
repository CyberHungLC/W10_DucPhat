Imports System.Data.SqlClient

Public Class RoimportPopup
    Dim DrReturn As DataRow
    Dim DsLookup As DataSet
    Dim FileName As String
    Dim DsData As New DataSet
    Dim tbMaster, tbHeader As New DataTable
    Dim DvMaster, DvHeader As New DataView

    Private Sub RoimportDmVT_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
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
        DsData = CyberSmlib.SQLExcuteStoreProcedure(AppConn, "CP_RoGetListDmHLPopupHDK", M_Ma_Dvcs & "#" & M_User_Name)
        tbMaster = DsData.Tables(0)
        tbHeader = DsData.Tables(1)
        DvMaster = New DataView(tbMaster)
        DvHeader = New DataView(tbHeader)
        CyberFill.V_FillReports(Master1GRV, M_LAN, DvHeader, DvMaster)
        Master1GRV.GridControl.DataSource = DvMaster
    End Sub
    Private Sub V_AddHandler()
        RemoveHandler ButtOK.Click, AddressOf V_Nhan
        RemoveHandler CmdSelectFile.Click, AddressOf V_SelectFile

        AddHandler ButtOK.Click, AddressOf V_Nhan
        AddHandler CmdSelectFile.Click, AddressOf V_SelectFile
    End Sub

    Private Sub V_Nhan(ByVal sender As System.Object, ByVal e As System.EventArgs)
        Me.Save_OK = False
        Try
            ' Chuẩn hóa dữ liệu
            For i As Integer = 0 To tbMaster.Rows.Count - 1
                tbMaster.Rows(i).BeginEdit()
                If tbMaster.Columns.Contains("Ma_Dvcs") Then
                    tbMaster.Rows(i).Item("Ma_Dvcs") = M_Ma_Dvcs
                End If

                If tbMaster.Columns.Contains("Gia") AndAlso tbMaster.Columns.Contains("Gia_NT") Then
                    tbMaster.Rows(i).Item("Gia") = tbMaster.Rows(i).Item("Gia_NT")
                End If
                tbMaster.Rows(i).EndEdit()
            Next
            '-------------------------------------------------
            ' Chia XML
            Dim BatchSize As Integer = 3000

            Dim Total As Integer = tbMaster.Rows.Count

            Dim CountBatch As Integer = CInt(Math.Ceiling(CDbl(Total) / CDbl(BatchSize)))

            For iBatch As Integer = 0 To CountBatch - 1
                Dim dt As DataTable = tbMaster.Clone()
                Dim FromRow As Integer = iBatch * BatchSize

                Dim ToRow As Integer = Math.Min(FromRow + BatchSize - 1, Total - 1)
                For i As Integer = FromRow To ToRow
                    dt.ImportRow(tbMaster.Rows(i))
                Next
                '---------------------------------------------
                ' Tạo XML nhỏ
                Dim strXML As String = ""
                strXML = CyberSmodb.V_ConvertDataToXML({"DMHLPopupHDK"}, {dt})

                ' Gọi SQL
                Dim dsChekUpdate As DataSet = CyberSmlib.SQLExcuteStoreProcedure(AppConn, "CP_RoImportDMHLPopupHDK_Save", strXML & "#" & M_Ma_Dvcs & "#" & M_User_Name)

                If dsChekUpdate Is Nothing Then
                    MsgBox("Lỗi lần import: " & (iBatch + 1).ToString)
                    Exit Sub
                End If

                If Not CyberSupport.V_MsgChk(dsChekUpdate.Tables(0), Me.Sysvar, M_LAN) Then
                    dsChekUpdate.Dispose()
                    Exit Sub
                End If

                dsChekUpdate.Dispose()
                dt.Dispose()

                ' cập nhật trạng thái
                Me.Text = "Đang nhập: " & Math.Min((iBatch + 1) * BatchSize, Total).ToString("#,##0") & "/" & Total.ToString("#,##0")
                System.Windows.Forms.Application.DoEvents()
            Next

            If CyberLoading.IsShowWaitFrom Then
                CyberLoading.V_CloseWailtForm()
            End If
            ' Thông báo và đóng cửa sổ

            MsgBox("Đã thực hiện xong " & Total.ToString("#,##0") & " dòng", MsgBoxStyle.OkOnly, Sysvar("M_CYBER_VER"))
            CyberSmlib.FlushMemorySave()
            Me.Save_OK = False
            Me.Close()

        Catch ex As Exception
            If CyberLoading.IsShowWaitFrom Then
                CyberLoading.V_CloseWailtForm()
            End If
            MsgBox(ex.Message, MsgBoxStyle.Critical, Sysvar("M_CYBER_VER"))
        End Try
    End Sub

    Private Sub V_SelectFile(ByVal sender As System.Object, ByVal e As System.EventArgs)
        Dim tbImport As DataTable
        tbImport = CyberExport.V_ImportDataToGridview(AppConn, Sysvar, Para, Master1GRV, tbMaster, M_LAN)
        If tbImport Is Nothing Then Exit Sub
        tbMaster.Clear()
        For Each dr As DataRow In tbImport.Select("So_Khung <> ''")
            tbMaster.ImportRow(dr)
        Next
        tbMaster.AcceptChanges()
    End Sub
End Class
