Public Class Form1

    Private Sub Form1_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
        Dim sys As New InvoiceMisa.MisaInvoice
        Dim strErr As String = ""
        Dim data As Byte() = Nothing
        sys.V_viewHoaDon("https://testapi.meinvoice.vn/api/integration/webapp/viewrefid?invoiceWithCode=true&refid=b248a7e2-5ac5-41b5-be05-859fc2b2ec9c", "https://testapi.meinvoice.vn/api/integration/webapp/token", "testmisa@yahoo.com", "123456Aa", "6868686868-974", data, strErr)
        Dim frm As New ViewPDF
        frm.dataPDF = data
        frm.ShowDialog()
    End Sub
End Class
