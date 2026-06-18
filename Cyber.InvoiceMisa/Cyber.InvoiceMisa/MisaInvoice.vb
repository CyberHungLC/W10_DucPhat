Imports System.Net
Imports System.Xml
Imports Newtonsoft.Json
Imports RestSharp
Imports System.Text
Imports System.IO
Public Class MisaInvoice
    Public Sub New()
        ServicePointManager.SecurityProtocol = CType(768, SecurityProtocolType) Or CType(3072, SecurityProtocolType)
    End Sub
    Public Function V_viewHoaDon(ByVal UrlData As String, ByVal UrlToken As String, ByVal username As String, ByVal pass As String, ByVal tax As String, ByRef data As Byte(), ByRef strError As String) As Boolean
        Dim callAPI As Boolean = False
        Try
            Dim strReturn = ""
            Dim token As String = ""
            Dim objResult As Dictionary(Of String, Object) = V_Gettoken(UrlToken, username, pass, tax, strError)
            If objResult Is Nothing Then
                Return False
            End If
            token = objResult("access_token").ToString
            Dim header As New Dictionary(Of String, String)
            header.Add("taxcode", tax)
            header.Add("Authorization", "Bearer " + token)
            callAPI = CallAPIRestSharp2(UrlData, "GET", header, "", strReturn, strError)
            If callAPI = False Then
                Return callAPI
            End If
            objResult = Newtonsoft.Json.JsonConvert.DeserializeObject(Of Dictionary(Of String, Object))(strReturn)
            data = Convert.FromBase64String(objResult("data"))
 
            Dim frm As New ViewPDF
            frm.dataPDF = data
            frm.ShowDialog()
        Catch ex As Exception
            strError = ex.Message
            callAPI = False
        End Try
        Return callAPI
    End Function
    Public Function CallAPI_DayHoaDon(ByVal dsInput As DataSet, ByRef dtReturn As DataTable, ByRef dtInvoice As DataTable, ByRef strError As String) As Boolean
        Dim callAPI As Boolean
        Dim strReturn = ""
        Try
            Dim token As String = ""
            Dim objResult As Dictionary(Of String, Object) = V_Gettoken(dsInput.Tables(0).Rows(0).Item("UrlToken").ToString, dsInput.Tables(0).Rows(0).Item("user_name").ToString, dsInput.Tables(0).Rows(0).Item("pass").ToString, dsInput.Tables(0).Rows(0).Item("tax").ToString, "")
            If objResult Is Nothing Then
                Return False
            End If
            token = objResult("access_token").ToString
            dsInput.Tables(1).Rows(0).Item("OrganizationUnitID") = objResult("OrganizationUnitID").ToString
            dsInput.Tables(1).Rows(0).Item("UserID") = objResult("UserID").ToString
            dsInput.Tables(1).Rows(0).Item("CompanyID") = objResult("CompanyID").ToString
 
            Dim header As New Dictionary(Of String, String)
            header.Add("taxcode", dsInput.Tables(0).Rows(0).Item("tax").ToString)
            header.Add("Content-Type", "application/json")
            header.Add("Authorization", "Bearer " + token)
            Dim strJson = V_ConvertDataToJson(dsInput, True)

            'MsgBox(strJson) 'lấy json

            callAPI = CallAPIRestSharp(dsInput.Tables(0).Rows(0).Item("Url").ToString,
            dsInput.Tables(0).Rows(0).Item("Method").ToString,
                         header, strJson, strReturn, strError)
            dtReturn = convertJsonStringToDataSet(strReturn).Tables(0)
            dtInvoice = JsonConvert.DeserializeObject(Of DataTable)(dtReturn.Rows(0).Item("Data").ToString)

            If dtReturn.Rows(0).Item("Success").ToString.ToUpper = "FALSE" Then
                strError = dtReturn.Rows(0).Item("error").ToString
                Return False
            End If
             
        Catch ex As Exception
            strError = ex.Message
            Return False
        End Try
        Return callAPI
    End Function
    Public Function V_Gettoken(ByVal urlToken As String, ByVal user As String, ByVal password As String, ByVal taxcode As String, ByVal strError As String) As Dictionary(Of String, Object)
        Dim token As String = ""
        Dim dic As New Dictionary(Of String, String)
        dic.Add("Content-Type", "application/json")
        Dim body As New Dictionary(Of String, String)
        body.Add("taxcode", taxcode)
        body.Add("username", user)
        body.Add("password", password)
        Dim strReturn As String = ""
        If CallAPIRestSharp(urlToken, "POST", dic, Newtonsoft.Json.JsonConvert.SerializeObject(body), strReturn, strError) Then
            Dim objResult As Dictionary(Of String, Object) = Newtonsoft.Json.JsonConvert.DeserializeObject(Of Dictionary(Of String, Object))(strReturn)
            If objResult.ContainsKey("data") And String.IsNullOrEmpty(objResult.ContainsKey("data").ToString) = False Then
                objResult = Newtonsoft.Json.JsonConvert.DeserializeObject(Of Dictionary(Of String, Object))(objResult("data").ToString)
                'token = objResult("access_token")
                Return objResult
            End If
        End If
        Return Nothing
    End Function
    Public Function CallAPI_LayThongTinHoaDon(ByVal dsInput As DataSet, ByRef dtReturn As DataTable, ByRef dtInvoice As DataTable, ByRef strError As String) As Boolean
        Dim strReturn = ""
        Dim callAPI As Boolean
        Try
            callAPI = CallAPIRestSharp(dsInput.Tables(0).Rows(0).Item("Url").ToString,
                                       dsInput.Tables(0).Rows(0).Item("Method").ToString,
                                       Nothing, dsInput.Tables(1).Rows(0).Item("strBody").ToString, strReturn, strError)
            dtReturn = convertJsonStringToDataSet(strReturn).Tables(0)
            dtInvoice = JsonConvert.DeserializeObject(Of DataTable)(dtReturn.Rows(0).Item("Data").ToString)
        Catch ex As Exception
            strError = ex.Message
            Return False
        End Try
        Return callAPI
    End Function
    'Private Function CallAPIRestSharp(ByVal url As String, ByVal strMethod As String, ByVal dtHeader As Dictionary(Of String, String), ByVal strBody As String, ByRef strReturn As String, ByRef strError As String, Optional ByVal strTypeBody As String = "application/json") As Boolean
    '    Dim client As New RestClient(url)
    '    Dim request As New RestRequest("", Method.POST)
    '    request.AddHeader("Content-Type", "application/json")
    '    If dtHeader IsNot Nothing Then
    '        For Each key In dtHeader.Keys
    '            request.AddHeader(key, dtHeader(key))
    '        Next
    '    End If


    '    If Not String.IsNullOrEmpty(strBody) Then

    '        request.AddParameter(strTypeBody, strBody, ParameterType.RequestBody)
    '    End If
    '    Try
    '        Dim Respone As IRestResponse
    '        Select Case strMethod.ToUpper
    '            Case "POST"
    '                Respone = client.ExecuteAsPost(request, "POST")
    '            Case Else
    '                Respone = client.ExecuteAsGet(request, "GET")
    '        End Select


    '        strReturn = Respone.Content
    '        strError = Respone.ErrorMessage
    '        If Respone.StatusCode <> Net.HttpStatusCode.OK Then
    '            Return False
    '        End If
    '    Catch ex As Exception
    '        strError = ex.Message
    '        Return False
    '    End Try
    '    Return True
    'End Function
    Private Function CallAPIRestSharp2(ByVal url As String, ByVal strMethod As String, ByVal dtHeader As Dictionary(Of String, String), ByVal strBody As String, ByRef strReturn As String, ByRef strError As String, Optional ByVal strTypeBody As String = "application/json") As Boolean
        Using client As New WebClient
            If dtHeader IsNot Nothing Then
                For Each key In dtHeader.Keys
                    client.Headers.Add(key, dtHeader(key))
                Next
            End If
            Dim data As Byte() = client.DownloadData(url)
            strReturn = System.Text.Encoding.UTF8.GetString(data)
        End Using
        Return True
    End Function
    Public Function V_LayThongTinHoaDon(ByVal UrlData As String, ByVal UrlToken As String, ByVal username As String, ByVal pass As String, ByVal tax As String, ByVal RefId As String, ByRef dtReturn As DataTable, ByRef strError As String) As Boolean
        Dim strReturn = ""
        Dim callAPI As Boolean
        Try
            Dim token As String = ""
            Dim objResult As Dictionary(Of String, Object) = V_Gettoken(UrlToken, username, pass, tax, strError)
            If objResult Is Nothing Then
                Return False
            End If
            token = objResult("access_token").ToString
            Dim header As New Dictionary(Of String, String)
            header.Add("taxcode", tax)
            header.Add("Authorization", "Bearer " + token)
            callAPI = CallAPIRestSharp(UrlData, "POST", header, "[""" + RefId + """]", strReturn, strError)
            If callAPI = False Then
                Return callAPI
            End If
            objResult = Newtonsoft.Json.JsonConvert.DeserializeObject(Of Dictionary(Of String, Object))(strReturn)
            dtReturn = Newtonsoft.Json.JsonConvert.DeserializeObject(Of DataTable)(objResult.Item("data"))
            Return callAPI
        Catch ex As Exception
            strError = ex.Message
            callAPI = False
        End Try
        Return callAPI
    End Function
    Private Function CallAPIRestSharp(ByVal url As String, ByVal strMethod As String, ByVal dtHeader As Dictionary(Of String, String), ByVal strBody As String, ByRef strReturn As String, ByRef strError As String, Optional ByVal strTypeBody As String = "application/json") As Boolean
        Dim client As New RestClient(url)
        Dim request As New RestRequest("", Method.POST)
        client.Encoding = Encoding.UTF8
        If dtHeader IsNot Nothing Then
            For Each key In dtHeader.Keys
                request.AddHeader(key, dtHeader(key))
            Next
        End If


        If Not String.IsNullOrEmpty(strBody) Then
            request.AddHeader("Content-Type", "application/json")
            request.AddParameter(strTypeBody, strBody, ParameterType.RequestBody)
        End If
        Try
            Dim Respone As IRestResponse
            Select Case strMethod.ToUpper
                Case "POST"
                    Respone = client.ExecuteAsPost(request, "POST")
                Case Else
                    Respone = client.ExecuteAsGet(request, "GET")
            End Select

            Dim iso As Encoding = Encoding.UTF8
            strReturn = iso.GetString(Respone.RawBytes)
            Dim test = Convert.ToBase64String(Respone.RawBytes)
            strError = Respone.ErrorMessage
            If Respone.StatusCode <> Net.HttpStatusCode.OK Then
                Return False
            End If
        Catch ex As Exception
            strError = ex.Message
            Return False
        End Try
        Return True
    End Function
    Private Shared Function BytesToStringConverted(ByVal bytes As Byte()) As String
        Using stream = New MemoryStream(bytes)

            Using streamReader = New StreamReader(stream)
                Return streamReader.ReadToEnd()
            End Using
        End Using
    End Function
    Private Function convertJsonStringToDataSet(ByVal jsonString As String) As DataSet
        Dim xd As New XmlDocument()
        jsonString = "{ ""rootNode"": {" + jsonString.Trim().TrimStart("{"c).TrimEnd("}"c) + "} }"
        xd = DirectCast(Newtonsoft.Json.JsonConvert.DeserializeXmlNode(jsonString), XmlDocument)
        Dim ds As New DataSet()
        ds.ReadXml(New XmlNodeReader(xd))
        Return ds
    End Function
    Public Function V_ConvertDataToJson(ByVal ds As DataSet, Optional ByVal isLoaiBangDau As Boolean = False) As String
        Dim dsData As DataSet = ds.Copy()
        Dim strClmLoaiTru = "", strClmList = ""
        If isLoaiBangDau Then
            dsData.Tables.RemoveAt(0)
        End If
        'bảng đầu tiên PH
        Dim dtData As DataTable = dsData.Tables(0).Copy()
        Dim dtSource As DataTable
        For Each drConfig As DataRow In ds.Tables(ds.Tables.Count - 1).Rows
            'lấy dữ liệu  theo bảng config để gắn theo cột
            dtSource = ds.Tables(Convert.ToInt32(drConfig("Table_Config").ToString())).Copy()

            dtSource.Columns.Remove("RefDetailID")
            dtSource.Columns.Remove("RefID")
            strClmLoaiTru = strClmLoaiTru + drConfig.Item("Column_Loai_Tru").ToString + ","
            strClmList = strClmList + drConfig.Item("Column_Name").ToString + ","
            For Each drData As DataRow In dtData.Rows
                drData.Item(drConfig.Item("Column_Name").ToString) = V_ConvertDatatabletoStrJson(dtSource.Select("1=1"))
                drData.Item("RefID") = drData.Item("GuildID").ToString
            Next
        Next
        dtData.Columns.Remove("GuildID")
        Return V_ConvertDatatabletoStrJson(dtData, strClmLoaiTru, strClmList)
    End Function
    Private Function V_ConvertDatatabletoStrJson(ByVal drs As DataRow(), Optional ByVal strLoaiTru As String = "", Optional ByVal strClmList As String = "") As String
        If drs Is Nothing Or drs.Count = 0 Then
            Return ""
        End If
        Dim dt As DataTable = drs(0).Table.Clone
        For Each dr As DataRow In drs
            dt.Rows.Add(dr.ItemArray)
        Next
        Return V_ConvertDatatabletoStrJson(dt, strLoaiTru, strClmList)
    End Function
    Private Function V_ConvertDatatabletoStrJson(ByVal dt As DataTable, Optional ByVal strClmLoaiTru As String = "", Optional ByVal strClmList As String = "") As String
        Dim clmLoaiTru = strClmLoaiTru.Split(",")
        Dim clmList = strClmList.Split(",")
        Dim strReturn = "["
        Dim quote As String = """"
        Dim jsonItem = ""
        Dim jsonArray = ""
        For Each dr As DataRow In dt.Rows
            jsonItem = ""
            jsonArray = jsonArray & "{"
            For Each dc As DataColumn In dt.Columns
                If clmLoaiTru.Contains(dc.ColumnName) Then
                    Continue For
                End If

                If clmList.Contains(dc.ColumnName) Then
                    jsonItem = jsonItem & quote & dc.ColumnName & quote & ":" & dr.Item(dc).ToString() & ","
                Else
                    Select Case dr.Item(dc).GetType().ToString.ToUpper
                        Case "SYSTEM.INT32", "SYSTEM.DECIMAL"
                            If String.IsNullOrEmpty(dr.Item(dc).ToString().Trim) Then
                                MsgBox("1")
                            End If
                            If dr.Item(dc).ToString().ToUpper.Trim = "NULL" Or String.IsNullOrEmpty(dr.Item(dc).ToString()) Then
                                jsonItem = jsonItem & quote & dc.ColumnName & quote & ":" & "null" & ","
                            Else
                                jsonItem = jsonItem & quote & dc.ColumnName & quote & ":" & dr.Item(dc).ToString() & ","
                            End If
                        Case "SYSTEM.DBNULL"
                            jsonItem = jsonItem & quote & dc.ColumnName & quote & ":" & "null" & ","
                        Case Else
                            If dr.Item(dc).ToString().ToUpper.Trim = "NULL" Then
                                jsonItem = jsonItem & quote & dc.ColumnName & quote & ":" & "null" & ","
                            Else
                                If dc.ColumnName.ToString.ToUpper = "ISMOREVATRATE" OrElse
                                     dc.ColumnName.ToString.ToUpper = "ISPROMOTION" OrElse
                                     dc.ColumnName.ToString.ToUpper = "ISNUMBERED" Then

                                    jsonItem = jsonItem & quote & dc.ColumnName & quote & ":" & IIf(dr.Item(dc).ToString() = "1", "true", "false") & ","
                                Else
                                    jsonItem = jsonItem & quote & dc.ColumnName & quote & ":" & quote & dr.Item(dc).ToString() & quote & ","
                                End If
                            End If
                    End Select
                End If
            Next
            jsonItem = jsonItem.Substring(0, jsonItem.Length - 1)
            jsonArray = jsonArray & jsonItem & "},"
        Next
        jsonArray = jsonArray.Substring(0, jsonArray.Length - 1)
        strReturn = strReturn & jsonArray
        strReturn = strReturn & "]"
        Return strReturn
    End Function
    Private Function V_ConvertDatatabletodic(ByVal drs() As DataRow) As List(Of Dictionary(Of String, Object))
        Dim returndata As New List(Of Dictionary(Of String, Object))
        If drs.Length = 0 Then
            Return returndata
        End If

        For Each dr As DataRow In drs
            Dim dcs As New Dictionary(Of String, Object)
            For Each dc As DataColumn In drs(0).Table.Columns
                dcs.Add(dc.ColumnName, dr(dc))
            Next
            returndata.Add(dcs)
        Next

        Return returndata
    End Function
End Class

