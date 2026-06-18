Imports System.IO

Public Class ViewPDF
    Public dataPDF As Byte()
    Private Sub ViewPDF_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
        If dataPDF Is Nothing Then
            MessageBox.Show("Dữ liệu không có")
            Return
        End If
        Dim stream As New MemoryStream(dataPDF)
        PdfViewer1.LoadDocument(stream)
    End Sub
End Class