' Static Model
Imports System.Configuration
Imports DB_Component_V2
Imports WebServiceSupplierEB
Imports IntegraUtil
Imports System.Xml
Imports System.Linq
Imports DB_Component_V2.DataBaseCompV2
Imports IntegraElectronicBilling
Imports IntegraServices.Mercado
Imports AmadeusLATAM.MBO.Model
Imports AmadeusLATAM.MBO.AutomatedDocuments.Entities

Public Class clsInvoice
    Implements IDatabase

#Region "MemberVariables"
    Private mdatExpirationDate As Date
    Private mstrNumber As String
    Private mdatInvoiceDate As Date
    Private mintCustomerId As Integer
    Private mintCoinID As Integer
    Private mstrCoinDescription As String
    Private mintFileID As Integer
    Private mintStateId As Integer
    Private mstrUdlFileName As String = "BackOffice.udl"
    Private mstrDBError As String
    Private mintDBErrorId As Integer
    Private objParameters As Collection
    Private mintTravelAgencyBranchId As Integer
    Private mintFileDetails() As Integer
    Private oParams As Collection
    Private mIntAgentID As Integer
    Private mintSalesManID As Integer
    Private mstrObservations As String
    Private mstrCoinID As String
    Private mintId As Integer
    Private mintThirdPartyId As Integer
    Private mdecTotalValue As Decimal
    Private mintThirdParyTypeId As Integer
    Private mBlnBillCompleteFile As Boolean
    Private moFile As Object
    Private mIntSalesTypeId As Integer
    Private mIntDestinationId As Integer
    Private mdtAppliedDeposits As DataTable
    'manuel
    Private mintSummarized As Byte = 0
    Private mstrNotenumber As String
    Private mstrServiceOrder As String
    Private intManual As Integer

#End Region

    Const HEADER As Integer = 0
    Const DETAILS As Integer = 1
    Dim mdtDetails As DataTable
    Dim gintDecimalPrecision As Integer
    Private mstrSerie As String
    Private mstrNumeroInicial As String
    Private mstrNumeroFinal As String
    Private mintIataNew As Integer
    Private strEstacion As String
    Private gintActiveFuncionalityLog As Integer
    Private mFacturaaTrazar As String
    Private mFechaActual As String
    Private strUsuario As String
    Private haveConsecutive As Int16 = 1
    Public Cufe As String
    Private mphaseid As Integer
    'CJaramillo [EB]



#Region "PROPERTIES"




    Public Property Id() As Integer
        Get
            Return mintId
        End Get
        Set(ByVal Value As Integer)
            mintId = Value
        End Set
    End Property
    Public Property Number() As String
        Get
            Return mstrNumber
        End Get
        Set(ByVal Value As String)
            mstrNumber = Value
        End Set
    End Property

    Private ObjElectronicBilling As ElectronicBilling
    Public Property ElectronicBilling() As ElectronicBilling
        Get
            Return ObjElectronicBilling
        End Get
        Set(ByVal value As ElectronicBilling)
            ObjElectronicBilling = value
        End Set
    End Property


#End Region

#Region "Database"
    Public Property UdlFileName() As String Implements IDatabase.UdlFileName
        Get
            Return mstrUdlFileName
        End Get
        Set(ByVal Value As String)
            mstrUdlFileName = Value
        End Set
    End Property
    Public Property DBErrorId() As Integer Implements IDatabase.DBErrorId
        Get
            Return mintDBErrorId
        End Get
        Set(ByVal Value As Integer)
            mintDBErrorId = Value
        End Set
    End Property
    Public Property DBError() As String Implements IDatabase.DBError
        Get
            Return mstrDBError
        End Get
        Set(ByVal Value As String)
            mstrDBError = Value
        End Set
    End Property

    Public Property Phaseid As Integer
        Get
            Return mphaseid
        End Get
        Set(value As Integer)
            mphaseid = value
        End Set
    End Property

    Public Sub AddParameter(ByVal Name As String, ByVal Type As System.Data.DbType, ByVal Value As Object, ByVal Direction As System.Data.ParameterDirection) Implements IDatabase.AddParameter
        Dim oParam = New SqlClient.SqlParameter

        oParam.ParameterName = Name
        oParam.DbType = Type
        oParam.Value = Value
        oParam.Direction = Direction
        objParameters.Add(oParam)
    End Sub
    Private Function AddOParameter(ByVal Name As String, ByVal Value As Object, ByVal Type As DbType)
        Dim oParam As New SqlClient.SqlParameter(Name, Value)
        oParam.DbType = Type
        oParams.Add(oParam)
    End Function
    Private Function AddTxParameter(ByVal Name As String, ByVal Type As System.Data.SqlDbType, ByVal size As Integer, ByVal DsColumn As String)
        Dim oParam As New SqlClient.SqlParameter(Name, Type, size, DsColumn)
        If (Type = SqlDbType.Decimal) Then
            oParam.Precision = CType(18, Byte)
            oParam.Scale = CType(4, Byte)
        End If
        oParams.Add(oParam)
    End Function
    Private Function AddTxParameterSptx(ByVal Name As String, ByVal Type As System.Data.SqlDbType, ByVal Value As Object, ByVal size As Integer, ByVal Direction As Data.ParameterDirection)

        Dim oParam As New SqlClient.SqlParameter(Name, Type, size)
        oParam.Value = Value
        oParam.Direction = Direction
        oParams.Add(oParam)

    End Function
    Private Function AddTxParameterSpDec(ByVal Name As String, ByVal Type As System.Data.SqlDbType, ByVal size As Integer,
                         ByVal Value As Object, ByVal Pres As Byte, ByVal Scale As Byte)

        Dim oParam As New SqlClient.SqlParameter(Name, Type, size)
        oParam.Precision = Pres
        oParam.Scale = Scale
        oParam.Value = Value
        oParams.Add(oParam)

    End Function


#End Region

#Region "Generacion CUFE"
    ''' <summary>
    ''' Genera el CUFE de una factura teniendo en cuneta una transaccion
    ''' </summary>
    ''' <param name="odb"></param>
    ''' <returns></returns>
    Public Function GenerateCUFEV2(odb As clsDbOperation, ByVal alkosto As Boolean, ByRef cufe As String, ByVal contingencia As Integer) As Boolean
        Try
            Dim dsSupplier As DataSet = New DataSet
            Dim svcService As SvcElectronicBilling
            cufe = ""
            Dim clearcufe As String = ""
            If alkosto Then
                If generateDummyCufe() Then
                    'CJaramillo [EB] Solo se confirma la transaccion al momento degenerar un CUFe
                    If GeneraCUFE(Me.Id, Me.Number, odb, cufe, clearcufe, contingencia) Then
                        Return True
                    Else
                        Return False
                    End If
                Else
                    Return False
                End If
            Else
                If (establishConnection(svcService, dsSupplier)) Then
                    If generaCUFE(dsSupplier, svcService, odb, cufe) Then
                        Return True
                    Else
                        Return False
                    End If
                Else
                    Return False
                End If

            End If
            Return True
        Catch ex As Exception
            Throw ex
        End Try
    End Function
    Public Function generateDummyCufe() As Boolean
        Dim getCufeDummy As New ClientWS
        Dim res As Boolean = False
        Try
            'getCufeDummy.CreateCUFEDummyWSTest()
            getCufeDummy.DummyWSPetition()
            res = True
        Catch ex As Exception
            'MsgBox(ex.Message)
            Throw ex
        End Try
        Return res
    End Function
    ''' <summary>
    ''' Genera el cufe de una factura
    ''' </summary>
    ''' <param name="InvoiceID"></param>
    ''' <param name="numberInvoice"></param>
    ''' <returns></returns>
    Public Function GeneraCUFE(ByVal InvoiceID As Integer, ByVal numberInvoice As String, odb As clsDbOperation, ByRef cufe As String, ByRef clearCufePhase2 As String, ByVal Contingencia As Integer) As Boolean

        'Dim odb As New DB_Component_V2.DataBaseCompV2.clsDbOperation
        Dim dsXML As DataSet
        Dim objIntegraXML As IntegraUtil.ElectronicBillingXMLAlkosto = New ElectronicBillingXMLAlkosto()
        Dim xmlInvoice As XmlDocument
        Dim nameSpaceUrlAlkosto As String = ""
        Dim nameSpaceRootAlkosto As Integer = 1
        Dim timeOut As Integer = 5

        objParameters = New Collection

        Dim dsPhase As New DataSet
        odb.SPName = "FE_LoadPhaseByCompany"
        odb.ResultType = DataBaseCompV2.clsDbOperation.enResultType.rtDataset
        If odb.ExecuteSP_Tx_Result(objParameters, False) Then
            dsPhase = odb.Dataset
        End If
        mphaseid = Convert.ToInt32(dsPhase.Tables(0).Rows(0)("Fase"))
        Try
            If mphaseid = 1 Then


                AddParameter("@InvoiceId", DbType.Int64, InvoiceID, ParameterDirection.Input)
                AddParameter("@phase", DbType.Int64, mphaseid, ParameterDirection.Input)
                'odb.UDLFile = System.Environment.SystemDirectory & "\DatabasesConnections\" & mstrUdlFileName
                odb.SPName = "FE_loadInfoInvoiceXMLAlkosto"
            Else
                AddParameter("@InvoiceId", DbType.Int64, InvoiceID, ParameterDirection.Input)
                AddParameter("@Contingency", DbType.Int64, Contingencia, ParameterDirection.Input)
                'odb.UDLFile = System.Environment.SystemDirectory & "\DatabasesConnections\" & mstrUdlFileName
                odb.SPName = "FE_loadInfoInvoiceXMLAlkostoPhase2"
            End If

            odb.ResultType = DataBaseCompV2.clsDbOperation.enResultType.rtDataset
            If odb.ExecuteSP_Tx_Result(objParameters, False) Then
                dsXML = odb.Dataset
            End If
            odb = Nothing

            If (ConfigurationManager.AppSettings.AllKeys.Contains("NameSpaceUrlAlkosto")) Then
                nameSpaceUrlAlkosto = ConfigurationManager.AppSettings("NameSpaceUrlAlkosto").ToString()
            End If
            If (ConfigurationManager.AppSettings.AllKeys.Contains("NameSpaceRootAlkosto")) Then
                nameSpaceRootAlkosto = Convert.ToInt32(ConfigurationManager.AppSettings("NameSpaceRootAlkosto"))
            End If
            If (ConfigurationManager.AppSettings.AllKeys.Contains("TimeOutAlkosto")) Then
                timeOut = Convert.ToInt32(ConfigurationManager.AppSettings("TimeOutAlkosto"))
            Else
                timeOut = 5
            End If

            xmlInvoice = objIntegraXML.ObtenerXML("WS_FEGENERAR", "gen", nameSpaceUrlAlkosto, dsXML, If(nameSpaceRootAlkosto.Equals(1), True, False))
            Dim GetCufe As New WebServiceSupplierEB.ClientWS

            'Return GetCufe.CreateCUFEWS(numberInvoice, xmlInvoice, 2, timeOut)
            cufe = GetCufe.CreateCUFEWS(numberInvoice, xmlInvoice, 2, timeOut, True, Phaseid)
            clearCufePhase2 = GetCufe.ClearCufe

            Return True
        Catch ex As Exception
            Throw ex
            'MsgBox("No fue posible generar el CUFE, por favor vuelvalo a intentar." & Environment.NewLine & ex.Message)
            'Return False
        End Try
    End Function
    'Public Sub SendXMLFactura(ByVal PDF As String)
    '    Try



    '        Dim modelInv As New ModelInvoice()
    '        modelInv.Invoiceid = Me.Id.ToString()
    '        modelInv.InvoiceNumber = Me.Number


    '        modelInv.setModel(PDF)
    '        modelInv.callWs()
    '        modelInv.updateProcessWS()

    '    Catch ex As Exception
    '        Throw New Exception(ex.Message)
    '    End Try



    'End Sub
    ''' <summary>
    ''' Establece la conexion con el servicio para revisar su estado
    ''' </summary>
    ''' <param name="svcService"></param>
    ''' <param name="dsSupplier"></param>
    ''' <returns></returns>
    Private Function establishConnection(ByRef svcService As SvcElectronicBilling, ByRef dsSupplier As DataSet) As Boolean
        Try
            Dim supplier As Integer = 0
            Dim odb As New DB_Component_V2.DataBaseCompV2.clsDbOperation
            objParameters = New Collection
            odb.UDLFile = System.Environment.SystemDirectory & "\DatabasesConnections\" & mstrUdlFileName
            odb.SPName = "FE_GetSupplierElectronicBilling"
            odb.ResultType = DataBaseCompV2.clsDbOperation.enResultType.rtDataset
            odb.ExecuteSP(objParameters)
            dsSupplier = odb.Dataset

            If Not dsSupplier Is Nothing Then
                If dsSupplier.Tables.Count > 0 Then
                    supplier = Convert.ToInt32(dsSupplier.Tables(0).Rows(0)("FE_SupplierID"))
                    Select Case supplier
                        Case SupplierType.Ptesa
                            svcService = New SvcPtesa(dsSupplier.Tables(0).Rows(0)("URL").ToString(), Convert.ToInt32(dsSupplier.Tables(0).Rows(0)("TimeOutCufe")), Convert.ToInt32(dsSupplier.Tables(0).Rows(0)("TimeOutGeneral")))
                        Case SupplierType.Innapsis
                            svcService = New SvcInnapsis(dsSupplier.Tables(0).Rows(0)("URL").ToString(), dsSupplier.Tables(0).Rows(0)("headerToken").ToString(), dsSupplier.Tables(0).Rows(0)("urlToken").ToString(), Convert.ToInt32(dsSupplier.Tables(0).Rows(0)("TimeOutCufe")), Convert.ToInt32(dsSupplier.Tables(0).Rows(0)("TimeOutGeneral")))
                    End Select
                End If
            End If
            Return svcService.VerifyStatusPage()
        Catch ex As Exception
            'MsgBox(ex.Message)
            Throw ex
            'Return False
        End Try
    End Function

    Private Function generaCUFE(ByVal dsSupplier As DataSet, ByVal svcService As SvcElectronicBilling, odb As clsDbOperation, ByRef cufe As String) As Boolean
        Try
            'Dim CUFE As String
            'Dim ClearCUFE As String
            DefineSupplierEB(Me.Id, True, dsSupplier, svcService, odb)
            'ClearCUFE = Me.GeneraClearCUFE(Me.Id)
            cufe = ElectronicBilling.GenerateCUFEInvoice(odb)
            'Me.GeneraQR(Me.Id, cufe, ClearCUFE)
            Return True
        Catch ex As Exception
            Throw ex
        End Try
    End Function
    ''' <summary>
    ''' Instacia el servicio del proveedor a utilizar
    ''' </summary>
    ''' <param name="documentId"></param>
    ''' <param name="invoice"></param>
    ''' <param name="dsSupplier"></param>
    ''' <param name="svcService"></param>
    Private Sub DefineSupplierEB(ByVal documentId As Integer, ByVal invoice As Boolean, ByVal dsSupplier As DataSet, ByVal svcService As SvcElectronicBilling, odb As clsDbOperation)
        Try
            Dim supplier As Integer = 0
            If Not dsSupplier Is Nothing Then
                If dsSupplier.Tables.Count > 0 Then
                    supplier = Convert.ToInt32(dsSupplier.Tables(0).Rows(0)("FE_SupplierID"))
                    Select Case supplier
                        Case SupplierType.Alkosto
                            ElectronicBilling = New ElectronicBillingAlkosto()
                        Case SupplierType.Ptesa
                            ElectronicBilling = New ElectronicBillingMercado(svcService, documentId, invoice, dsSupplier.Tables(0), odb)
                        Case SupplierType.Innapsis
                            ElectronicBilling = New ElectronicBillingMercadoInnapsis(svcService, documentId, invoice, dsSupplier.Tables(0), odb)
                    End Select
                End If
            End If
        Catch ex As Exception
            Throw ex
        End Try
    End Sub

    ''' <summary>
    ''' Genera el QR de una factura
    ''' </summary>
    ''' <param name="numberFactura"></param>
    Public Sub generateQrImage(ByVal idInvoice As Integer, ByVal cufe As String)
        Try
            Dim ClearCUFE As String
            ClearCUFE = Me.GeneraClearCUFE(idInvoice)
            Me.GeneraQR(idInvoice, cufe, ClearCUFE)
        Catch ex As Exception
            Throw ex
        End Try
    End Sub

    Public Function GeneraClearCUFE(ByVal InvoiceID As Integer)

        ' A traves de este metodo se genera el CUFE para la Fatruacion Electronica

        Dim CLTec As String
        Dim CodeQR As String
        Dim CUFESHA As String
        Dim odb As New DB_Component_V2.DataBaseCompV2.clsDbOperation
        Dim dr As SqlClient.SqlDataReader
        Dim CUFE As New Integra_Base.Integra_Base.CUFE
        objParameters = New Collection
        Try
            AddParameter("@InvoiceId", DbType.Int64, InvoiceID, ParameterDirection.Input)

            odb.UDLFile = System.Environment.SystemDirectory & "\DatabasesConnections\" & mstrUdlFileName
            odb.SPName = "FE_GenerateCUFE"
            odb.ResultType = DataBaseCompV2.clsDbOperation.enResultType.rtDataReader
            If odb.ExecuteSP(objParameters) Then
                dr = odb.SqlDataReader
                If dr.Read Then
                    Return dr.Item("NumeroFactura").ToString() & dr.Item("FechaFactura").ToString() &
                     dr.Item("ValorFactura").ToString() & "01" & dr.Item("ValorIva").ToString() &
                     "02" & dr.Item("ValorOtrosImp").ToString() & "03" & "0.00" &
                      dr.Item("ValFacImp").ToString() &
                      dr.Item("NitFacturador") &
                      dr.Item("Nit").ToString() &
                       dr.Item("DocAdquiriente").ToString() &
                    dr.Item("ClaveTecnica").ToString()
                    dr = Nothing
                End If
            End If
            odb = Nothing

        Catch ex As Exception
            Throw New Exception(ex.Message)
        End Try
    End Function
    Public Function GeneraQR(ByVal InvoiceID As Integer, ByVal CUFE As String, ByVal ClearCUFE As String)

        ' A traves de este metodo se genera el CUFE para la Fatruacion Electronica

        Dim CodeQR As String
        Dim CUFESHA As String
        Dim odb As New DB_Component_V2.DataBaseCompV2.clsDbOperation
        Dim dr As SqlClient.SqlDataReader
        Dim QR As New Integra_Base.Integra_Base.QRCode
        objParameters = New Collection
        Try
            AddParameter("@InvoiceId", DbType.Int64, InvoiceID, ParameterDirection.Input)

            odb.UDLFile = System.Environment.SystemDirectory & "\DatabasesConnections\" & mstrUdlFileName
            odb.SPName = "FE_GenerateQRdata"
            odb.ResultType = DataBaseCompV2.clsDbOperation.enResultType.rtDataReader
            If odb.ExecuteSP(objParameters) Then
                dr = odb.SqlDataReader
                If dr.Read Then
                    QR.InvoiceNumber = dr.Item("NumeroFactura").ToString
                    QR.DateInvoice = dr.Item("FechaFactura")
                    QR.HourInv = dr.Item("HorFac").ToString()
                    QR.InvoiceValue = dr.Item("ValorFactura")
                    QR.Nit = dr.Item("Nit")
                    QR.DocumentNumber = dr.Item("DocAdquiriente")
                    QR.TaxValue = dr.Item("ValorIva")
                    QR.OtherTaxValue = dr.Item("ValorOtrosImp")
                    QR.OtherTaxesValue = dr.Item("ValFacImp")
                    dr = Nothing
                End If
            End If
            odb = Nothing
            QR.Cufe = CUFE
            CodeQR = QR.GetCodeQR()

            odb = New DB_Component_V2.DataBaseCompV2.clsDbOperation
            objParameters = New Collection
            AddParameter("@InvoiceId", DbType.Int64, InvoiceID, ParameterDirection.Input)
            AddParameter("@CUFE", DbType.String, CUFE, ParameterDirection.Input)
            AddParameter("@QR", DbType.String, CodeQR, ParameterDirection.Input)
            AddParameter("@ClearCUFE", DbType.String, ClearCUFE, ParameterDirection.Input)
            odb.UDLFile = System.Environment.SystemDirectory & "\DatabasesConnections\" & Me.UdlFileName
            odb.SPName = "FE_SaveCUFE"
            odb.ResultType = DB_Component_V2.DataBaseCompV2.clsDbOperation.enResultType.rtNonQuery
            If odb.ExecuteSP(objParameters) Then
                Return True
            Else
                '    Return False
            End If
            'Dim x As System.Xml.Serialization.XmlSerializer = New System.Xml.Serialization.XmlSerializer(QR.GetType())
            'x.Serialize(Console.Out, QR)
            'Console.WriteLine()
            'Console.ReadLine()

        Catch ex As Exception
            Throw New Exception("Error de QR : " + ex.Message)

        End Try


    End Function
    ''' <summary>
    ''' Envia la representacion grafica de una factura
    ''' </summary>
    ''' <param name="type"></param>
    ''' <param name="archivo"></param>
    Public Sub generateGraphicRepresentation(ByVal type As Integer, ByVal archivo As Byte(), ByVal alkosto As Boolean, ByVal idInvoice As Integer)
        Try

            If alkosto Then
                If Util.ValidatePhase2() Then
                    GenerateGraphicRepresentationAlkosto(archivo, idInvoice, type)
                End If

            Else
                If Not IsNothing(ElectronicBilling) Then
                    If ElectronicBilling.Cufe <> "" And Not IsNothing(ElectronicBilling.Cufe) Then
                        ElectronicBilling.SendGraphicRepresentation(type, archivo)
                    End If
                End If
            End If


        Catch ex As Exception
            Throw ex
        End Try
    End Sub

    Private Sub GenerateGraphicRepresentationAlkosto(archivo As Byte(), id As Integer, type As Integer)
        Dim dsInvoice As DataSet
        Dim odb As New DB_Component_V2.DataBaseCompV2.clsDbOperation
        objParameters = New Collection
        odb.UDLFile = System.Environment.SystemDirectory & "\DatabasesConnections\" & mstrUdlFileName
        odb.SPName = "FE_GetDataInvoicePDFAlkosto"
        odb.ResultType = DataBaseCompV2.clsDbOperation.enResultType.rtDataset
        AddParameter("@IdInvoice", DbType.Int32, id, ParameterDirection.Input)
        odb.ExecuteSP(objParameters)
        dsInvoice = odb.Dataset

        Dim GetCufe As New WebServiceSupplierEB.ClientWS
        GetCufe.SendGraphicRepresentation(dsInvoice, archivo, type)
    End Sub
#End Region



End Class ' END CLASS DEFINITION clsInvoice
