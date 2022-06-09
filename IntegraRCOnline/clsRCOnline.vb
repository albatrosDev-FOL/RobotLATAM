'Proposito:  Generacion automatica de Recibos de caja para ventas Online desde el robot, validado y probado para el metodo Save()

'Imports AmadeusLATAM.MBO.AutomatedDocuments.DAL.Managements

    Public Class clsRCOnline

#Region "Variables"
        Public mdecTotalInvoices As Decimal
        Private mdatRCDate As DateTime
        Private mstrConceptSign As String
        Private mintCashBankID As Integer
        Private mstrCashAccountNumber As String
        Private mintTCBankID As Integer
        Private mstrTCAccountNumber As String
        Private mintCompanyID As Integer
        Private mintInitialRC As Integer
        Private mintFinalRC As Integer
        Private mintConceptID As Integer
        Private blnCreditCardAccount As Boolean = False
        Private mstrCoinIATACode As String
        Private mintErrorCode As Integer
        Private mstrObservation As String
        Private mintTreasuryAccountsID As Integer
        Private mErrorCode As String
        'Datasets**************
        Private mdsDocumentDetail As DataSet 'OK
        Private mdsConcepts As DataSet
        Private mdsPaymentDetail As DataSet
        Private mdsAccountMovement As DataSet
        Private mdsBalance As DataSet
        Private mdsSettlements As DataSet
        Private mdsInvoice As DataSet
        Private mdsCont As DataSet
        Private mdsRCToAnullate As New DataSet
        Private mintID As Integer
        Private mintAgencyBranchID As Integer
        Private mintDocumentId As Integer
        Private mstrDocumentnumber As String
        Private mstrCustDocument As String
        Private mintDocumentNumberID As Integer
        Private mintThirdPartyID As Integer
        Private mintCenterCostID As Integer
        Private mintMovementType As Integer
        Private mdecValue As Decimal
        Private decBase As Decimal
        Private mstrDetail As String
        Private mblnClosed As Boolean
        Private intTransactionID As Integer
        Private mintAccountingDocumentID As Integer = 4 'Recibo de Caja
        Private mdecTRMINVOICE As Decimal
        Private objParametersRegistriesDetails As Collection
        Private mintTreasuryTransactionTypeID As Integer
        Private intManual As Integer
        Private mstrMessageError As String
        Private mstrUdlFileName As String
        Private objParameters As Collection
        Private objParameters1 As Collection
        Private mdatFinalDate As DateTime
        Private mdatInitialDate As DateTime
        Private mstrFirstName As String
        Private mstrLAstName As String
        Private mdsRCInvoices As DataSet
    'Private RM_DAL = New RecordManagement()
        '*******TRM************
        Private mdecTRM As Decimal

        'Para el manejo de la moneda combinada
        Private mdecPrimaryMoney As Decimal
        Private mdecSecondaryMoney As Decimal

        'Se agrega Variable para saber si es de Recibo o de Deposito
        Private mintTipo As Integer
#End Region

#Region "Properties"
        Public Property TRM() As Decimal
            Get
                Return mdecTRM
            End Get
            Set(ByVal Value As Decimal)
                mdecTRM = Value
            End Set
        End Property

        Public Property RCDate() As DateTime
            Get
                Return mdatRCDate
            End Get
            Set(ByVal Value As DateTime)
                mdatRCDate = Value
            End Set
        End Property

        Public Property Manual() As Integer
            Get
                Return intManual
            End Get
            Set(ByVal Value As Integer)
                intManual = Value
            End Set
        End Property

        Public Property Observation() As String
            Get
                Return mstrObservation
            End Get
            Set(ByVal Value As String)
                mstrObservation = Value
            End Set
        End Property

        Public Property RCInvoices() As DataSet
            Get
                Return mdsRCInvoices
            End Get
            Set(ByVal Value As DataSet)
                mdsRCInvoices = Value
            End Set
        End Property

        Public Property FinalDate() As DateTime
            Get
                Return mdatFinalDate
            End Get
            Set(ByVal Value As DateTime)
                mdatFinalDate = Value
            End Set
        End Property

        Public Property InitialDate() As DateTime
            Get
                Return mdatInitialDate
            End Get
            Set(ByVal Value As DateTime)
                mdatInitialDate = Value
            End Set
        End Property

        Public Property ErrorCode() As Integer
            Get
                Return mintErrorCode
            End Get
            Set(ByVal Value As Integer)
                mintErrorCode = Value
            End Set
        End Property

        Public Property ErrorDes() As String
            Get
                Return mErrorCode
            End Get
            Set(ByVal Value As String)
                mErrorCode = Value
            End Set
        End Property


        Public Property EnabledCreditCardAccount() As Boolean
            Get
                Return blnCreditCardAccount
            End Get
            Set(ByVal Value As Boolean)
                blnCreditCardAccount = Value
            End Set
        End Property

        Public Property CoinIATACode() As String
            Get
                Return mstrCoinIATACode
            End Get
            Set(ByVal Value As String)
                mstrCoinIATACode = Value
            End Set
        End Property

        Public Property ID() As Integer
            Get
                Return mintID
            End Get
            Set(ByVal Value As Integer)
                mintID = Value
            End Set
        End Property

        Public Property InitialRC() As Integer
            Get
                Return mintInitialRC
            End Get
            Set(ByVal Value As Integer)
                Value = mintInitialRC
            End Set
        End Property

        Public Property FinalRC() As Integer
            Get
                Return mintFinalRC
            End Get
            Set(ByVal Value As Integer)
                Value = mintFinalRC
            End Set
        End Property

        Public Property ConceptID() As Integer
            Get
                Return mintConceptID
            End Get
            Set(ByVal Value As Integer)
                mintConceptID = Value
            End Set
        End Property

        Public Property DocumentNumber() As String
            Get
                Return mstrDocumentnumber
            End Get
            Set(ByVal Value As String)
                mstrDocumentnumber = Value
            End Set
        End Property

        Public Property CustDocument() As String
            Get
                Return mstrCustDocument
            End Get
            Set(ByVal Value As String)
                mstrCustDocument = Value
            End Set
        End Property

        Public Property ThirdPartyID() As Integer
            Get
                Return mintThirdPartyID
            End Get
            Set(ByVal Value As Integer)
                mintThirdPartyID = Value
            End Set
        End Property

        Public Property TravelAgencyBranchID() As Integer
            Get
                Return mintAgencyBranchID
            End Get
            Set(ByVal Value As Integer)
                mintAgencyBranchID = Value
            End Set
        End Property

        Public Property CashBankID() As Integer
            Get
                Return mintCashBankID
            End Get
            Set(ByVal Value As Integer)
                mintCashBankID = Value
            End Set
        End Property

        Public Property TCBankID() As Integer
            Get
                Return mintTCBankID
            End Get
            Set(ByVal Value As Integer)
                mintTCBankID = Value
            End Set
        End Property

        Public Property CompanyID() As Integer
            Get
                Return mintCompanyID
            End Get
            Set(ByVal Value As Integer)
                mintCompanyID = Value
            End Set
        End Property

        Public Property CashAccountNumber() As String
            Get
                Return mstrCashAccountNumber
            End Get
            Set(ByVal Value As String)
                mstrCashAccountNumber = Value
            End Set
        End Property

        Public Property TCAccountNumber() As String
            Get
                Return mstrTCAccountNumber
            End Get
            Set(ByVal Value As String)
                mstrTCAccountNumber = Value
            End Set
        End Property

        Public Property ConceptSign() As String
            Get
                Return mstrConceptSign
            End Get
            Set(ByVal Value As String)
                mstrConceptSign = Value
            End Set
        End Property

        Public Property Value() As Decimal
            Get
                Return mdecValue
            End Get
            Set(ByVal Value As Decimal)
                mdecValue = Value
            End Set
        End Property

        Public Property AccountingDocumentID() As Integer
            Get
                Return mintAccountingDocumentID
            End Get
            Set(ByVal Value As Integer)
                mintAccountingDocumentID = Value
            End Set
        End Property

        Public Property Balance() As DataSet
            Get
                Return mdsBalance
            End Get
            Set(ByVal Value As DataSet)
                mdsBalance = Value
            End Set
        End Property

        Public Property PaymentDetail() As DataSet
            Get
                Return mdsPaymentDetail
            End Get
            Set(ByVal Value As DataSet)
                mdsPaymentDetail = Value
            End Set
        End Property

        Public Property AccountMovement() As DataSet
            Get
                Return mdsAccountMovement
            End Get
            Set(ByVal Value As DataSet)
                mdsAccountMovement = Value
            End Set
        End Property

        Public Property DocumentDetail() As DataSet
            Get
                Return mdsDocumentDetail
            End Get
            Set(ByVal Value As DataSet)
                mdsDocumentDetail = Value
            End Set
        End Property

        Public Property Invoices() As DataSet
            Get
                Return mdsInvoice
            End Get
            Set(ByVal Value As DataSet)
                mdsInvoice = Value
            End Set
        End Property

        Public Property TreasuryTransactionTypeID() As Integer
            Get
                Return mintTreasuryTransactionTypeID
            End Get
            Set(ByVal Value As Integer)
                mintTreasuryTransactionTypeID = Value
            End Set
        End Property

        Public Property ConceptDataset() As DataSet
            Get
                Return mdsConcepts
            End Get
            Set(ByVal Value As DataSet)
                mdsConcepts = Value
            End Set
        End Property

        Public Property UdlFileName() As String
            Get
                Return mstrUdlFileName
            End Get
            Set(ByVal Value As String)
                mstrUdlFileName = Value
            End Set
        End Property

        'Para el manejo de las monedas combinada
        Public Property PrimaryMoney() As Decimal 'Monedad de la factura
            Get
                Return Me.mdecPrimaryMoney
            End Get
            Set(ByVal Value As Decimal)
                Me.mdecPrimaryMoney = Value
            End Set
        End Property

        Public Property SecondaryMoney() As Decimal  ' moneda del RC
            Get
                Return Me.mdecSecondaryMoney
            End Get
            Set(ByVal Value As Decimal)
                Me.mdecSecondaryMoney = Value
            End Set
        End Property

        Public Property Tipo() As Integer
            Get
                Return mintTipo
            End Get
            Set(ByVal Value As Integer)
                mintTipo = Value
            End Set
        End Property

        Public Property TreasuryAccountsID() As Integer
            Get
                Return mintTreasuryAccountsID
            End Get
            Set(ByVal Value As Integer)
                mintTreasuryAccountsID = Value
            End Set
        End Property

#End Region

#Region "RC ANULLATION"

        Public Function ListRcToAnnulate() As DataSet
        Dim objDatabase As DataBaseCompV2.clsDbOperation

        If Me.UdlFileName = "" Then
            Throw New System.Exception("Falta establecer la propiedad UdlFileName")
        End If

        objDatabase = New DataBaseCompV2.clsDbOperation
        objParameters = New Collection
        AddParameter("@intAgencyBranchId", DbType.Int32, mintAgencyBranchID, ParameterDirection.Input)
        AddParameter("@IntDocumentNumber", DbType.Int32, mstrDocumentnumber, ParameterDirection.Input)
        objDatabase.UDLFile = System.Environment.SystemDirectory & "\DatabasesConnections\" & mstrUdlFileName
        objDatabase.SPName = "SP_ListRCAnullationMovement"
        objDatabase.ResultType = DataBaseCompV2.clsDbOperation.enResultType.rtDataset

        If objDatabase.ExecuteSP(objParameters) Then
            Return objDatabase.Dataset
        Else
            Throw New System.Exception(objDatabase.ErrorNumber.ToString + " " + objDatabase.ErrorDescription)
        End If
    End Function

    Public Function SaveRcAnullation(ByVal strUsuario As String) As Boolean
        Dim objDatabase As DataBaseCompV2.clsDbOperation
        'Dim objAuditoria As LogAuditoria.clsLog
        Dim objParameter As SqlClient.SqlParameter

        If Me.UdlFileName = "" Then
            Throw New System.Exception("Falta establecer la propiedad UdlFileName")
            Return False
        End If

        objDatabase = New DataBaseCompV2.clsDbOperation
        objParameters = New Collection
        AddParameter_PTX("@intAgencyBranchID", System.Data.SqlDbType.Int, mintAgencyBranchID, ParameterDirection.Input, 4)
        AddParameter_PTX("@strDocumentNumber", System.Data.SqlDbType.VarChar, mstrDocumentnumber, ParameterDirection.Input, 50)
        AddParameter_PTX("@DocumentId", System.Data.SqlDbType.Int, Me.ID, ParameterDirection.Input, 4)
        objDatabase.UDLFile = System.Environment.SystemDirectory & "\DatabasesConnections\" & mstrUdlFileName
        If objDatabase.OpenCx_Tx() Then
            objDatabase.BeginTrans()
            Try
                objDatabase.SPName = "SP_SaveRCAnullation"
                objDatabase.ResultType = DataBaseCompV2.clsDbOperation.enResultType.rtNonQuery

                objDatabase.ExecuteSP_Tx(objParameters, False)

                objParameter = objParameters.Item(objParameters.Count)
                mstrDocumentnumber = objParameter.Value
                objParameter = Nothing

                Return True

            Catch ex As Exception
                objDatabase.RollBackTrans()
                Throw New System.Exception("No se pudo anular el recibo " + ex.ToString)
                Return False

            Finally
                objDatabase.CloseCx_Tx()
                objDatabase = Nothing
            End Try
        End If

        objDatabase = Nothing
        Return True
    End Function
#End Region

#Region "SAVE"

    Public Function Save(ByVal InvoiceID As Integer) As Boolean

        LoadRCOnline(InvoiceID)

        Dim objDatabase As DataBaseCompV2.clsDbOperation
        Dim objParameter As SqlClient.SqlParameter
        Dim intIndex As Integer

        ErrorDes = ""
        mintAccountingDocumentID = 4
        mintTreasuryTransactionTypeID = 7
        intManual = 0
        mstrDocumentnumber = 0
        blnCreditCardAccount = False

        If Me.UdlFileName = "" Then
            Throw New System.Exception("Falta establecer la propiedad UdlFileName")
            Return False
        End If
        Dim Result As Boolean


        Result = LoadTreasuryAccounts(mintAgencyBranchID)
        If Not Result Then
            ErrorDes = "Recibo de Caja no creado, parametrización de las cajas y/o concepto incorrecto"
            Return False
        End If

        Result = VerifyIFClosedNew()
        If Not Result Then
            ErrorDes = "Recibo de Caja no creado, existe cierre de tesorería"
            Return False
        End If


        'Result = ClosingContable(mdatRCDate)
        'If Not Result Then
        '    ErrorDes = "Recibo de Caja no creado, existe cierre contable"
        '    Return False
        'End If

        objDatabase = New DataBaseCompV2.clsDbOperation
        objParameters = New Collection
        AddParameter_PTX("@intAccountingDocumentID", System.Data.SqlDbType.Int, mintAccountingDocumentID, ParameterDirection.Input, 4)
        AddParameter_PTX("@intAgencyBranchID", System.Data.SqlDbType.Int, mintAgencyBranchID, ParameterDirection.Input, 4)
        AddTxParameterSpDec("@decAmount", System.Data.SqlDbType.Decimal, 9, mdecValue, CType(18, Byte), CType(4, Byte))
        AddTxParameterSpDec("@decTRM", System.Data.SqlDbType.Decimal, 9, mdecTRM, CType(18, Byte), CType(4, Byte))
        AddParameter_PTX("@intThirdPartyID", System.Data.SqlDbType.Int, mintThirdPartyID, ParameterDirection.Input, 4)
        AddParameter_PTX("@intTransactionTypeID", System.Data.SqlDbType.Int, mintTreasuryTransactionTypeID, ParameterDirection.Input, 4)
        AddParameter_PTX("@strObservation", System.Data.SqlDbType.VarChar, mstrObservation, ParameterDirection.Input, 90)
        AddParameter_PTX("@datDate", System.Data.SqlDbType.DateTime, mdatRCDate, ParameterDirection.Input, 9)
        AddParameter_PTX("@strDocumentNumber", System.Data.SqlDbType.VarChar, 0, ParameterDirection.InputOutput, 50)
        AddParameter_PTX("@bitManual", System.Data.SqlDbType.Int, Me.Manual, ParameterDirection.Input, 1)
        AddParameter_PTX("@strCoinIATACode", System.Data.SqlDbType.VarChar, mstrCoinIATACode, ParameterDirection.Input, 3)
        AddParameter_PTX("@TreasuryDocumentId", System.Data.SqlDbType.Int, 0, ParameterDirection.InputOutput, 4)
        objDatabase.UDLFile = System.Environment.SystemDirectory & "\DatabasesConnections\" & mstrUdlFileName
        If objDatabase.OpenCx_Tx() Then
            objDatabase.BeginTrans()
            Try
                objDatabase.SPName = "sp_SaveRC"
                objDatabase.ResultType = DataBaseCompV2.clsDbOperation.enResultType.rtNonQuery
                objDatabase.ExecuteSP_Tx(objParameters, False)
                mstrDocumentnumber = objParameters.Item(9).Value
                Me.DocumentNumber = mstrDocumentnumber
                Me.ID = objParameters.Item(12).Value
                If mstrDocumentnumber = "-1" Or mstrDocumentnumber = "0" Then
                    ErrorDes = "El Número de recibo ya existe, verifique el consecutivo y que este configurado automaticamente"
                    'Throw New System.Exception("El Número de recibo ya existe, verifique el consecutivo")
                    Return False
                End If

                '******************DATASET DE DETALLES DEL DOCUMENTO****************************

                objDatabase.InsertParameters = CreateRegistryDocumentDetail()
                If ErrorDes <> "" Then
                    objDatabase.RollBackTrans()
                    Return False
                End If
                objDatabase.InsertSpName_Tx = "SP_InsertTreasuryDocumentDetail"
                Call UpDateConceptDetails()
                If ErrorDes <> "" Then
                    objDatabase.RollBackTrans()
                    Return False
                End If
                objDatabase.UpdateDs(mdsDocumentDetail.Tables(0), False)  '***DATASET
                If ErrorDes <> "" Then
                    objDatabase.RollBackTrans()
                    Return False
                End If

                '******************DATASET DE MEDIOS DE PAGO****************************

                objDatabase.InsertParameters = CreateRegistryPaymentDetail()
                If ErrorDes <> "" Then
                    objDatabase.RollBackTrans()
                    Return False
                End If
                objDatabase.InsertSpName_Tx = "SP_InsertTreasuryPaymentsDetail"
                Call UpDatePaymentDetails()
                If ErrorDes <> "" Then
                    objDatabase.RollBackTrans()
                    Return False
                End If
                objDatabase.UpdateDs(mdsPaymentDetail.Tables(0), False)  '***DATASET
                If ErrorDes <> "" Then
                    objDatabase.RollBackTrans()
                    Return False
                End If

                '******************MOVIMIENTO DE TESORERIA******************************

                objDatabase.InsertParameters = CreateRegistryAccountMovement()
                If ErrorDes <> "" Then
                    objDatabase.RollBackTrans()
                    Return False
                End If
                objDatabase.InsertSpName_Tx = "sp_SaveRCTreasuryAccountMovements"
                Call UpDatetTreasuryMovements()
                If ErrorDes <> "" Then
                    objDatabase.RollBackTrans()
                    Return False
                End If
                objDatabase.UpdateDs(mdsAccountMovement.Tables(0), False)  '***DATASET
                If ErrorDes <> "" Then
                    objDatabase.RollBackTrans()
                    Return False
                End If

                '****************************BALANCE************************************

                If UpDatetBalance() > 0 Then
                    objDatabase.InsertParameters = CreateRegistryDetailParamsBalance()
                    If ErrorDes <> "" Then
                        objDatabase.RollBackTrans()
                        Return False
                    End If
                    objDatabase.InsertSpName_Tx = "sp_InsertRC"
                    Call UpdateInsertRC()
                    If ErrorDes <> "" Then
                        objDatabase.RollBackTrans()
                        Return False
                    End If
                    objDatabase.UpdateDs(Balance.Tables("Balance"), False)
                    objParameter = objParameters.Item(objParameters.Count)
                    If ErrorDes <> "" Then
                        objDatabase.RollBackTrans()
                        Return False
                    End If
                End If

                ''*******************CONTABILIZACIÓN************************************


                objDatabase.SPName = "SP_ContabRC"
                objDatabase.ResultType = DataBaseCompV2.clsDbOperation.enResultType.rtNonQuery
                objParameters1 = New Collection
                AddParameter_UUU("@intDocumentNumber", System.Data.SqlDbType.VarChar, Me.DocumentNumber, ParameterDirection.Input, 10)
                AddParameter_UUU("@intAccountingDocumentID", System.Data.SqlDbType.Int, mintAccountingDocumentID, ParameterDirection.Input, 4)
                AddParameter_UUU("@intAgencyBranchID", System.Data.SqlDbType.Int, mintAgencyBranchID, ParameterDirection.Input, 4)
                AddParameter_UUU("@intThirdPartyID", System.Data.SqlDbType.Int, mintThirdPartyID, ParameterDirection.Input, 4)

                Dim TotalMount As Decimal
                For intIndex = 0 To mdsInvoice.Tables(0).Rows.Count - 1
                    TotalMount = TotalMount + Format(mdsInvoice.Tables(0).Rows(intIndex).Item("ValorAplicadoCOP"), "###,###,###.00")
                Next
                ''For intIndex = 0 To mdsConcepts.Tables(0).Rows.Count - 1
                ''    TotalMount = TotalMount + Format(mdsConcepts.Tables(0).Rows(intIndex).Item("Amount"), "###,###,###.00")
                ''Next
                'Configurar borrado
                AddTxParameterSpDecUUU("@pesos", System.Data.SqlDbType.Decimal, 9, TotalMount, CType(18, Byte), CType(4, Byte))
                objDatabase.ExecuteSP_Tx(objParameters1, False)

                If ErrorDes <> "" Then
                    objDatabase.RollBackTrans()
                    Return False
                End If
                '************Auditoria*************************

                objParameter = objParameters.Item(objParameters.Count)

                'Dim auditLog = New LogAuditoria.clsLog
                'auditLog.DocumentValue = CType(mstrDocumentnumber, String)
                'auditLog.TransCode = 156
                'auditLog.TransDate = DateTime.Now
                'auditLog.UserName = "ROBOT_USER"
                'auditLog.Save()
                objDatabase.CommmitTrans()
                Return True
                'objAuditoria = New LogAuditoria.clsLog
                'objParameter = objParameters.Item(objParameters.Count)
                'objAuditoria.UdlFileName = Me.UdlFileName
                'objAuditoria.DocumentValue = CType(mstrDocumentnumber, String)
                'objAuditoria.TypeCode = 156
                'objAuditoria.User = "Automatico Ventas Online"
                'objAuditoria.Save()
                'objDatabase.CommmitTrans()
                'Return True
            Catch ex As Exception
                objDatabase.RollBackTrans()
                ErrorDes = "No se pudo guardar el pago " + ex.Message
                '  Throw New System.Exception("No se pudo guardar el pago " + ex.Message)
                Return False
            Finally
                objDatabase.CloseCx_Tx()
                objDatabase = Nothing
            End Try
        End If
        objDatabase = Nothing
        Return True
    End Function
#End Region

#Region "Methods"

    Public Function SearchRC() As DataSet
        Dim objDatabase As DataBaseCompV2.clsDbOperation

        If Me.UdlFileName = "" Then
            ErrorDes = "Falta establecer la propiedad UdlFileName"
            Throw New System.Exception("Falta establecer la propiedad UdlFileName")
        End If

        objDatabase = New DataBaseCompV2.clsDbOperation
        objParameters = New Collection
        AddParameter("@intQueryType", DbType.Int32, mintID, ParameterDirection.Input)
        AddParameter("@intAccountingDocumentID", DbType.Int32, 4, ParameterDirection.Input)
        AddParameter("@intAgencyBranchID", DbType.Int32, mintAgencyBranchID, ParameterDirection.Input)
        AddParameter("@intDocumentNumber", DbType.Int32, mstrDocumentnumber, ParameterDirection.Input)
        AddParameter("@strCustomer", DbType.String, mstrCustDocument, ParameterDirection.Input)
        AddParameter("@datInitialDate", DbType.DateTime, mdatInitialDate, ParameterDirection.Input)
        AddParameter("@datFinalDate", DbType.DateTime, mdatFinalDate, ParameterDirection.Input)
        objDatabase.UDLFile = System.Environment.SystemDirectory & "\DatabasesConnections\" & mstrUdlFileName
        objDatabase.SPName = "sp_ListIssuedTreasuryDocuments"
        objDatabase.ResultType = DataBaseCompV2.clsDbOperation.enResultType.rtDataset
        If objDatabase.ExecuteSP(objParameters) Then
            Return objDatabase.Dataset
        Else
            Throw New System.Exception(objDatabase.ErrorNumber.ToString + " " + objDatabase.ErrorDescription)
        End If
    End Function

    Public Function LoadRCOnline(ByVal InvoiceId As Integer) As DataSet
        Dim objDatabase As DataBaseCompV2.clsDbOperation

        If Me.UdlFileName = "" Then
            ErrorDes = "Falta establecer la propiedad UdlFileName"
            Throw New System.Exception("Falta establecer la propiedad UdlFileName")
        End If

        objDatabase = New DataBaseCompV2.clsDbOperation
        objParameters = New Collection
        AddParameter("@IvoiceID", DbType.Int32, InvoiceId, ParameterDirection.Input)
        objDatabase.UDLFileWE = System.Environment.SystemDirectory & "\DatabasesConnections\" & mstrUdlFileName
        objDatabase.SPName = "SP_LoadRCOnline"
        objDatabase.ResultType = DataBaseCompV2.clsDbOperation.enResultType.rtDataset
        If objDatabase.ExecuteSP(objParameters) Then
            Dim RCOnline As DataSet
            Dim dr As DataRow
            Dim DS As DataSet = New DataSet("Invoice")
            Dim mdsConcepts As DataSet = New DataSet("mdsConcepts")
            Dim mdsPaymentDetaila As DataSet = New DataSet("mdsPaymentDetail")
            Dim Tabla As DataTable = DS.Tables.Add("Invoice")
            Dim objConcepts As New clsCreateDatasetsOnline
            mdsConcepts = objConcepts.ConceptsDatasetAndTP
            mdsPaymentDetaila = objConcepts.CreatePaymentMethods
            RCOnline = objDatabase.Dataset
            If RCOnline.Tables(0).Rows.Count > 0 Then

                'DATASET INVOICE
                Tabla.Columns.Add("InvoiceNumber", System.Type.GetType("System.String"))
                Tabla.Columns.Add("InvoiceId", System.Type.GetType("System.Int32"))
                Tabla.Columns.Add("Pesos", System.Type.GetType("System.Decimal"))
                Tabla.Columns.Add("Dolares", System.Type.GetType("System.Decimal"))
                Tabla.Columns.Add("CoinIATACode", System.Type.GetType("System.String"))
                Tabla.Columns.Add("ValorAplicadoCOP", System.Type.GetType("System.Decimal"))
                Tabla.Columns.Add("ValorAplicadoUSD", System.Type.GetType("System.Decimal"))
                Tabla.Columns.Add("CustomerID", System.Type.GetType("System.Int32"))
                Tabla.Columns.Add("TravelAgencyBranchId", System.Type.GetType("System.Int32"))
                Tabla.Columns.Add("TravelAgencyBranchName", System.Type.GetType("System.String"))
                Tabla.Columns.Add("TRMINVOICE", System.Type.GetType("System.String"))

                For Each dr In RCOnline.Tables(0).Rows

                    mintAgencyBranchID = dr.Item("TravelAgencyBranchId")                ''Corresponde al ID de la tabla TravelAgencyBranches de la sucursal seleccionada en la pantalla de configuración ventas online.
                    mintThirdPartyID = dr.Item("ThirdPartyId")                          ''Corresponde al ID de la tabla ThirdParties del cliente identificado con la lectura de los remarks.
                    mdatRCDate = Date.Now                                               ''Fecha creacion de recibo de caja
                    mstrCoinIATACode = dr.Item("CoinIATACode")                          ''Hace referencia a la moneda de creación del documento, el valor por defecto es COP
                    mdecTRM = dr.Item("TRMINVOICE")                                     ''Corresponde al valor de la tasa de cambio utilizada en la creación del RC
                    mstrObservation = "RC automático ventas Online"                     ''Observacionnes: Por defecto debe ser RC automático ventas Online
                    Value = dr.Item("ValorAplicadoCOP")                                   ''Corresponde al valor total pagado en tarjeta de crédito de las facturas
                    mdecTotalInvoices = dr.Item("ValorAplicadoCOP")                         ''Corresponde al valor total de las facturas

                    Dim drRow As DataRow
                    drRow = DS.Tables(0).NewRow
                    drRow.Item("InvoiceNumber") = dr.Item("InvoiceNumber")                           ''Corresponde InvoiceNumber de la tabla Invoice del numero de la factura creado
                    drRow.Item("InvoiceId") = dr.Item("InvoiceId")                                   ''Corresponde ID de la tabla Invoice del numero de la factura creado
                    drRow.Item("Pesos") = dr.Item("Pesos")                                           ''Valor en Pesos
                    drRow.Item("Dolares") = dr.Item("Dolares")                                       ''Valor en Dolares
                    drRow.Item("CoinIATACode") = dr.Item("CoinIATACode")                             ''Hace referencia a la moneda de la factura
                    drRow.Item("ValorAplicadoCOP") = dr.Item("ValorAplicadoCOP")                     ''Valor a aplicar en Pesos
                    drRow.Item("ValorAplicadoUSD") = dr.Item("ValorAplicadoUSD")                     ''Valor a aplicar en Dolares
                    drRow.Item("TravelAgencyBranchId") = dr.Item("TravelAgencyBranchId")             ''Corresponde al ID de la tabla TravelAgencyBranches de la sucursal seleccionada en la pantalla de configuración ventas online.
                    drRow.Item("TRMINVOICE") = dr.Item("TRMINVOICE")                                 ''TRM de la factura
                    DS.Tables(0).Rows.Add(drRow)

                    drRow = mdsPaymentDetaila.Tables(0).NewRow
                    drRow.Item("PaymentMethodID") = dr.Item("PaymentMethodId")                                      ''Por defecto debe ser 1 (Tarjeta de Credito)
                    drRow.Item("DocumentNumber") = 0                                      ''Por defecto debe ser 0 (Automatico)
                    drRow.Item("AccountingDocumentID") = 4                                ''Corresponde al ID de la tabla AccountingDocuments Valor por defecto 4 (Recibo de Caja)
                    drRow.Item("AgencyBranchID") = dr.Item("TravelAgencyBranchId")               ''Corresponde al ID de la tabla TravelAgencyBranches de la sucursal seleccionada en la pantalla de configuración ventas online.
                    drRow.Item("Detail") = "Recibo de caja Automático Ventas Online"      ''Valor por defecto Recibo de caja Automático Ventas Online 
                    drRow.Item("Amount") = dr.Item("Value")                       ''Corresponde al valor total pagado en tarjeta de crédito de las facturas   
                    drRow.Item("CustomerCardsID") = dr.Item("PaymentCardId")                                     ''Corresponde al ID de la tabla: PaymentCards de la tarjeta de crédito del cliente.    
                    drRow.Item("AuthorizationCode") = dr.Item("VoucherNumber")                              ''Corresponde al número de autorización de pago de la tarjeta de crédito
                    drRow.Item("Fecha") = Date.Now                                        ''Fecha creacion de recibo de caja
                    mdsPaymentDetaila.Tables(0).Rows.Add(drRow)

                    mdsInvoice = DS
                    mdsPaymentDetail = mdsPaymentDetaila

                Next
            End If

            'Return objDatabase.Dataset
        Else
            Throw New System.Exception(objDatabase.ErrorNumber.ToString + " " + objDatabase.ErrorDescription)
        End If
    End Function
    Public Function VerifyIFClosedNew() As Boolean
        Dim objDatabase As DataBaseCompV2.clsDbOperation
        Dim objParameter As SqlClient.SqlParameter
        Dim intExists As Integer = 0
        Dim blnResult As Boolean

        If Me.UdlFileName = "" Then
            Throw New System.Exception("Falta establecer la propiedad UdlFileName")
            Return False
        End If

        objDatabase = New DataBaseCompV2.clsDbOperation
        objParameters = New Collection

        AddParameter_PTX("@TreasuryAccountsID", System.Data.SqlDbType.Int, mintTreasuryAccountsID, ParameterDirection.Input, 4) ' Cuenta de caja
        AddParameter_PTX("@TravelAgencyBranchID", System.Data.SqlDbType.Int, mintAgencyBranchID, ParameterDirection.Input, 4)
        AddParameter_PTX("@DateDocument", System.Data.SqlDbType.DateTime, mdatRCDate, ParameterDirection.Input, 4)
        AddParameter_PTX("@Result", System.Data.SqlDbType.Int, 0, ParameterDirection.InputOutput, 4)

        objDatabase.UDLFile = System.Environment.SystemDirectory & "\DatabasesConnections\" & mstrUdlFileName
        If objDatabase.OpenCx_Tx() Then
            Try
                objDatabase.BeginTrans()

                objDatabase.SPName = "sp_VerifyIfTreasuryClosedNew"
                objDatabase.ResultType = DataBaseCompV2.clsDbOperation.enResultType.rtNonQuery
                objDatabase.ExecuteSP(objParameters)

                objParameter = objParameters.Item(objParameters.Count)
                intExists = CInt(objParameter.Value)

                If intExists <= 0 Then
                    blnResult = False
                Else
                    blnResult = True
                End If
                objParameter = Nothing

                objParameter = objParameters.Item(objParameters.Count)
                objDatabase.CommmitTrans()

                Return blnResult

            Catch ex As Exception
                'Throw New System.Exception("No se puede realizar la verificación del cierre" + ex.Message)
                ErrorDes = "No se puede realizar la verificación del cierre " + ex.Message
                objDatabase.RollBackTrans()
                Return False
            Finally
                objDatabase.CloseCx_Tx()
                objDatabase = Nothing
            End Try
        End If
    End Function


    Private Function ClosingContable(ByVal dtDate As DateTime) As Boolean
        Dim objDateOfClosing As clDateOfClosingOnline
        Dim datClosingDate As DateTime

        objDateOfClosing = New clDateOfClosingOnline
        objDateOfClosing.udlFile = Me.UdlFileName
        objDateOfClosing.CompanyID = mintAgencyBranchID

        Try
            objDateOfClosing.Load()
            datClosingDate = New Date(objDateOfClosing.Year, objDateOfClosing.Month, objDateOfClosing.Day)
            If DateDiff(DateInterval.Day, datClosingDate, dtDate) <= 0 Then
                Return False
            Else
                Return True
            End If
        Catch ex As Exception
            ErrorDes = "Imposible traer fecha de Cierre"
            Return False
            'MessageBox.Show("Imposible traer fecha de Cierre", "Facturacion", MessageBoxButtons.OK, MessageBoxIcon.Warning)
        Finally
            objDateOfClosing = Nothing
        End Try
    End Function

    Private Function ObtainAccountbyIDNew(ByVal Document As String, ByVal ThirdParties As Integer) As Integer
        Dim TreasuryAccountID As Integer
        Dim objTreasury As New clsClosingOnline
        Try
            With objTreasury
                .UdlFileName = Me.UdlFileName
                .AgencyBranchID = mintAgencyBranchID
                .ThirdParty = ThirdParties
                .DocumentNumber = Document
            End With
            Dim strCuenta As String = ""
            TreasuryAccountID = objTreasury.ObtainAccountbyIDNewRC(strCuenta)
            mintDocumentNumberID = strCuenta   ' DocumentNumber --- DocumentNumberID
        Catch ex As Exception

        End Try
        Return TreasuryAccountID
    End Function

    Public Function LoadTRMfromDCN(ByVal ThirdPartyID As Integer, ByVal NoteNumber As String, ByVal AccDocID As Integer, ByVal AgencyID As Integer) As Decimal
        Dim objDatabase As DataBaseCompV2.clsDbOperation

        If Me.UdlFileName = "" Then
            Throw New System.Exception("Falta establecer la propiedad UdlFileName")
        End If

        objDatabase = New DataBaseCompV2.clsDbOperation
        objParameters = New Collection
        AddParameter("@thirdpartID", DbType.Int32, ThirdPartyID, ParameterDirection.Input)
        AddParameter("@NoteNumber", DbType.String, NoteNumber, ParameterDirection.Input)
        AddParameter("@AccDocumentid", DbType.Int32, AccDocID, ParameterDirection.Input)
        AddParameter("@TravelAgyBranchId", DbType.Int32, AgencyID, ParameterDirection.Input)
        objDatabase.UDLFile = System.Environment.SystemDirectory & "\DatabasesConnections\" & mstrUdlFileName
        objDatabase.SPName = "sp_obtainsTRMfromDCN"
        objDatabase.ResultType = DataBaseCompV2.clsDbOperation.enResultType.rtDataset

        If objDatabase.ExecuteSP(objParameters) Then
            If Not IsNothing(objDatabase.Dataset) Then
                If objDatabase.Dataset.Tables.Count > 0 Then
                    If objDatabase.Dataset.Tables(0).Rows.Count > 0 Then
                        Return CDec(objDatabase.Dataset.Tables(0).Rows(0).Item("TRM"))
                    End If
                End If
            End If

        Else
            Throw New System.Exception(objDatabase.ErrorNumber.ToString + " " + objDatabase.ErrorDescription)
        End If
        Return True
    End Function

    Public Function LoadTreasuryAccounts(ByVal AgencyID As Integer) As Boolean
        Dim objDatabase As DataBaseCompV2.clsDbOperation

        If Me.UdlFileName = "" Then
            Throw New System.Exception("Falta establecer la propiedad UdlFileName")
        End If

        objDatabase = New DataBaseCompV2.clsDbOperation
        objParameters = New Collection
        AddParameter("@AgencyBranchID", DbType.Int32, AgencyID, ParameterDirection.Input)
        objDatabase.UDLFile = System.Environment.SystemDirectory & "\DatabasesConnections\" & mstrUdlFileName
        objDatabase.SPName = "SP_loadTreasuryAccount"
        objDatabase.ResultType = DataBaseCompV2.clsDbOperation.enResultType.rtDataset

        If objDatabase.ExecuteSP(objParameters) Then
            If Not IsNothing(objDatabase.Dataset) Then
                If objDatabase.Dataset.Tables.Count > 0 Then
                    If objDatabase.Dataset.Tables(0).Rows.Count > 0 Then
                        mintTreasuryAccountsID = objDatabase.Dataset.Tables(0).Rows(0).Item("TreasuryAccountsID")
                        mstrCashAccountNumber = objDatabase.Dataset.Tables(0).Rows(0).Item("Number")
                        mintCashBankID = objDatabase.Dataset.Tables(0).Rows(0).Item("BankID")
                        Return True
                    Else
                        ErrorDes = "Recibo de Caja no creado, parametrización de las cajas incorrecto"
                        Return False
                    End If
                End If
            End If

        Else
            ErrorDes = objDatabase.ErrorNumber.ToString + " " + objDatabase.ErrorDescription
            Return False
            '  Throw New System.Exception(objDatabase.ErrorNumber.ToString + " " + objDatabase.ErrorDescription)
        End If
        Return True
    End Function


    Public Function LoadInvoicesWithBalancePerDate() As DataSet
        Dim objDatabase As DataBaseCompV2.clsDbOperation

        If Me.UdlFileName = "" Then
            Throw New System.Exception("Falta establecer la propiedad UdlFileName")
        End If

        objDatabase = New DataBaseCompV2.clsDbOperation
        objParameters = New Collection
        AddParameter("@intThirdPartyId", DbType.Int32, mintThirdPartyID, ParameterDirection.Input)
        AddParameter("@intAgencyBranchID", DbType.Int32, mintAgencyBranchID, ParameterDirection.Input)
        AddParameter("@datDate", DbType.DateTime, mdatRCDate, ParameterDirection.Input)
        AddParameter("@strCoinIATACode", DbType.String, Me.CoinIATACode, ParameterDirection.Input)
        AddParameter("@trm", DbType.Decimal, Me.TRM, ParameterDirection.Input)
        AddParameter("@Tipo", DbType.Int64, Me.Tipo, ParameterDirection.Input)
        objDatabase.UDLFile = System.Environment.SystemDirectory & "\DatabasesConnections\" & mstrUdlFileName
        objDatabase.SPName = "SP_LoadInvoicesForRCPerDate"
        objDatabase.ResultType = DataBaseCompV2.clsDbOperation.enResultType.rtDataset

        If objDatabase.ExecuteSP(objParameters) Then
            Return objDatabase.Dataset
        Else
            Throw New System.Exception(objDatabase.ErrorNumber.ToString + " " + objDatabase.ErrorDescription)
        End If
    End Function

    Public Function LoadInvoicesWithBalance() As DataSet

        Dim objDatabase As DataBaseCompV2.clsDbOperation
        If Me.UdlFileName = "" Then
            Throw New System.Exception("Falta establecer la propiedad UdlFileName")
        End If
        objDatabase = New DataBaseCompV2.clsDbOperation
        objParameters = New Collection
        AddParameter("@intThirdPartyId", DbType.Int32, mintThirdPartyID, ParameterDirection.Input)
        AddParameter("@intAgencyBranchID", DbType.Int32, mintAgencyBranchID, ParameterDirection.Input)
        AddParameter("@strCoinIATACode", DbType.String, mstrCoinIATACode, ParameterDirection.Input)
        objDatabase.UDLFile = System.Environment.SystemDirectory & "\DatabasesConnections\" & mstrUdlFileName
        objDatabase.SPName = "SP_LoadInvoicesForRC"
        objDatabase.ResultType = DataBaseCompV2.clsDbOperation.enResultType.rtDataset
        If objDatabase.ExecuteSP(objParameters) Then
            Return objDatabase.Dataset

        Else
            Throw New System.Exception(objDatabase.ErrorNumber.ToString + " " + objDatabase.ErrorDescription)
        End If
    End Function

    Private Function ListAccount(ByVal intConceptID As Integer) As DataSet
        Dim objDatabase As DataBaseCompV2.clsDbOperation

        If Me.UdlFileName = "" Then
            Throw New System.Exception("Falta establecer la propiedad UdlFileName")
        End If

        objDatabase = New DataBaseCompV2.clsDbOperation
        objParameters = New Collection
        AddParameter("@intConceptID", DbType.Int32, intConceptID, ParameterDirection.Input)
        objDatabase.UDLFile = System.Environment.SystemDirectory & "\DatabasesConnections\" & mstrUdlFileName
        objDatabase.SPName = "sp_ListCountableAccountsByConcept"
        objDatabase.ResultType = DataBaseCompV2.clsDbOperation.enResultType.rtDataset
        If objDatabase.ExecuteSP(objParameters) Then
            Return objDatabase.Dataset
        Else
            Throw New System.Exception(objDatabase.ErrorNumber.ToString + " " + objDatabase.ErrorDescription)
        End If
    End Function

    Public Function ListRCToPrint() As DataSet
        Dim objDatabase As DataBaseCompV2.clsDbOperation

        If Me.UdlFileName = "" Then
            Throw New System.Exception("Falta establecer la propiedad UdlFileName")
        End If
        objDatabase = New DataBaseCompV2.clsDbOperation
        objParameters = New Collection
        AddParameter("@strRCNumber", DbType.String, CType(DocumentNumber, String), ParameterDirection.Input)
        AddParameter("@AgencyBrancID", DbType.Int32, mintAgencyBranchID, ParameterDirection.Input)
        objDatabase.UDLFile = System.Environment.SystemDirectory & "\DatabasesConnections\" & mstrUdlFileName
        objDatabase.SPName = "SP_ListRCToPrint"
        objDatabase.ResultType = DataBaseCompV2.clsDbOperation.enResultType.rtDataset
        If objDatabase.ExecuteSP(objParameters) Then
            Return objDatabase.Dataset
        Else
            Throw New System.Exception(objDatabase.ErrorNumber.ToString + " " + objDatabase.ErrorDescription)
        End If
    End Function

    Public Function LoadConceptSign() As Boolean
        Dim objDataBase As DataBaseCompV2.clsDbOperation
        Dim dsBasicTable As DataSet
        Dim objRow As DataRow
        objDataBase = New DataBaseCompV2.clsDbOperation
        objDataBase.UDLFile = System.Environment.SystemDirectory & "\DataBasesConnections\" & mstrUdlFileName
        objDataBase.SPName = "SP_ConceptSign"
        objParameters = New Collection
        AddParameter("@intConceptID", DbType.Int32, mintConceptID, ParameterDirection.Input)
        If objDataBase.ExecuteSP(objParameters) Then
            dsBasicTable = objDataBase.Dataset
        Else
            Throw New System.Exception(objDataBase.ErrorNumber.ToString + " " + objDataBase.ErrorDescription)
            Return False
        End If
        If Not IsNothing(dsBasicTable) Then
            If dsBasicTable.Tables(0).Rows.Count <> 0 Then
                objRow = dsBasicTable.Tables(0).Rows.Item(0)
                Me.ConceptSign = objRow.Item("ConceptSign")
            End If
        Else
            Return False
        End If
        objDataBase = Nothing
    End Function

    Public Function ListRangeOfRCToPrint() As DataSet
        Dim objDatabase As DataBaseCompV2.clsDbOperation

        If Me.UdlFileName = "" Then
            Throw New System.Exception("Falta establecer la propiedad UdlFileName")
        End If
        objDatabase = New DataBaseCompV2.clsDbOperation
        objParameters = New Collection
        AddParameter("@intInitialRC", DbType.String, InitialRC, ParameterDirection.Input)
        AddParameter("@intFinalRC", DbType.String, FinalRC, ParameterDirection.Input)
        AddParameter("@AgencyBrancID", DbType.Int32, mintAgencyBranchID, ParameterDirection.Input)
        objDatabase.UDLFile = System.Environment.SystemDirectory & "\DatabasesConnections\" & mstrUdlFileName
        objDatabase.SPName = "SP_ListRangeOfRCToPrint"
        objDatabase.ResultType = DataBaseCompV2.clsDbOperation.enResultType.rtDataset
        If objDatabase.ExecuteSP(objParameters) Then
            Return objDatabase.Dataset
        Else
            Throw New System.Exception(objDatabase.ErrorNumber.ToString + " " + objDatabase.ErrorDescription)
        End If
    End Function

    Public Function ListCustomerPayedRC() As DataSet
        Dim objDatabase As DataBaseCompV2.clsDbOperation
        If Me.UdlFileName = "" Then
            Throw New System.Exception("Falta establecer la propiedad UdlFileName")
        End If

        objDatabase = New DataBaseCompV2.clsDbOperation
        objParameters = New Collection
        AddParameter("@intThirdPartyID", DbType.Int32, mintThirdPartyID, ParameterDirection.Input)
        AddParameter("@intAgencyBranchID", DbType.Int32, mintAgencyBranchID, ParameterDirection.Input)
        objDatabase.UDLFile = System.Environment.SystemDirectory & "\DatabasesConnections\" & mstrUdlFileName
        objDatabase.SPName = "sp_ListThirdPartyPayedRC"
        objDatabase.ResultType = DataBaseCompV2.clsDbOperation.enResultType.rtDataset
        If objDatabase.ExecuteSP(objParameters) Then
            Return objDatabase.Dataset
        Else
            Throw New System.Exception(objDatabase.ErrorNumber.ToString + " " + objDatabase.ErrorDescription)
        End If
    End Function

    Public Function ListTreasuryDocumentsNumbers() As DataSet
        Dim objDatabase As DataBaseCompV2.clsDbOperation

        If Me.UdlFileName = "" Then
            Throw New System.Exception("Falta establecer la propiedad UdlFileName")
        End If
        objDatabase = New DataBaseCompV2.clsDbOperation
        objParameters = New Collection
        AddParameter("@intAgencyBranchID", DbType.Int32, mintAgencyBranchID, ParameterDirection.Input)
        AddParameter("@intAccountingDocumentID", DbType.Int32, mintAccountingDocumentID, ParameterDirection.Input)
        objDatabase.UDLFile = System.Environment.SystemDirectory & "\DatabasesConnections\" & mstrUdlFileName
        objDatabase.SPName = "sp_ListTreasuryDocumentsNumbers"
        objDatabase.ResultType = DataBaseCompV2.clsDbOperation.enResultType.rtDataset

        If objDatabase.ExecuteSP(objParameters) Then
            Return objDatabase.Dataset
        Else
            Throw New System.Exception(objDatabase.ErrorNumber.ToString + " " + objDatabase.ErrorDescription)
        End If
    End Function

    Public Function LoadAccountingDocumentNumber() As DataSet
        Dim objDatabase As DataBaseCompV2.clsDbOperation

        If Me.UdlFileName = "" Then
            Throw New System.Exception("Falta establecer la propiedad UdlFileName")
        End If

        objDatabase = New DataBaseCompV2.clsDbOperation
        objParameters = New Collection
        AddParameter("@intTravelAgencyBranchID", DbType.Int32, mintAgencyBranchID, ParameterDirection.Input)
        AddParameter("@intAccountingDocumentID", DbType.Int32, mintAccountingDocumentID, ParameterDirection.Input)
        objDatabase.UDLFile = System.Environment.SystemDirectory & "\DatabasesConnections\" & mstrUdlFileName
        objDatabase.SPName = "SP_ListAccountingDocumentNumber"
        objDatabase.ResultType = DataBaseCompV2.clsDbOperation.enResultType.rtDataset

        If objDatabase.ExecuteSP(objParameters) Then
            Return objDatabase.Dataset
        Else
            Throw New System.Exception(objDatabase.ErrorNumber.ToString + " " + objDatabase.ErrorDescription)
        End If
    End Function

    Public Function LoadRC() As DataSet
        Dim objDataBase As DataBaseCompV2.clsDbOperation

        objDataBase = New DataBaseCompV2.clsDbOperation
        objDataBase.UDLFile = System.Environment.SystemDirectory & "\DataBasesConnections\" & mstrUdlFileName
        objDataBase.SPName = "sp_LoadRC"
        objParameters = New Collection
        AddParameter("@TreasuryDocumentId", DbType.Int64, Me.ID, ParameterDirection.Input)

        If objDataBase.ExecuteSP(objParameters) Then
            Return objDataBase.Dataset
        Else
            Throw New System.Exception(objDataBase.ErrorNumber.ToString + " " + objDataBase.ErrorDescription)
            Return Nothing
        End If

        objDataBase = Nothing
    End Function

    Private Sub UpDateConceptDetails()

        Dim objDocumetsDetail As New clsCreateDatasetsOnline
        mdsDocumentDetail = objDocumetsDetail.DocumentDetailsDatasetTP()
        objDocumetsDetail = Nothing

        Dim intIndex As Integer
        Dim objRow As DataRow

        '***********************Si hay facturas***************************
        If Me.Invoices.Tables(0).Rows.Count > 0 Then
            Dim dr As DataRow
            For Each dr In Me.Invoices.Tables(0).Rows

                objRow = mdsDocumentDetail.Tables(0).NewRow
                objRow("DocumentNumber") = mstrDocumentnumber
                objRow("AccountingDocumentID") = Me.mintAccountingDocumentID
                objRow("AgencyBranchID") = dr.Item("TravelAgencyBranchId")
                objRow("ConceptID") = 11
                If Me.CoinIATACode = "COP" Then
                    If dr.Item("CoinIATACode") = "COP" Then
                        objRow("ConceptAmount") = Format(dr.Item("ValorAplicadoCOP"), "###,###,###.00")
                    Else
                        objRow("ConceptAmount") = Format(dr.Item("Pesos"), "###,###,###.00")
                    End If
                Else
                    objRow("ConceptAmount") = Format(dr.Item("ValorAplicadoUSD"), "###,###,###.00")
                End If
                objRow("CostCenter") = 0
                If Me.CoinIATACode = "COP" Then
                    If dr.Item("CoinIATACode") = "COP" Then
                        objRow("Base") = Format(dr.Item("ValorAplicadoCOP"), "###,###,###.00")
                    Else
                        objRow("Base") = Format(dr.Item("Pesos"), "###,###,###.00")
                    End If
                Else
                    objRow("Base") = Format(dr.Item("ValorAplicadoUSD"), "###,###,###.00")
                End If
                objRow("ConceptThirdPartyID") = Me.ThirdPartyID
                objRow("GetInvoiceAgencyBranchId") = True
                objRow("TreasuryDocumentId") = Me.ID
                objRow("TRMINVOICE") = dr.Item("TRMINVOICE")
                objRow("COININVOICE") = dr.Item("CoinIATACode")
                mdsDocumentDetail.Tables(0).Rows.Add(objRow)
            Next
        End If

    End Sub

    Private Function UpDatePaymentDetails()
        Dim intIndex As Integer
        For intIndex = 0 To mdsPaymentDetail.Tables(0).Rows.Count - 1
            mdsPaymentDetail.Tables(0).Rows(intIndex).Item("Documentnumber") = mstrDocumentnumber
            mdsPaymentDetail.Tables(0).Rows(intIndex).Item("Fecha") = Me.RCDate
            mdsPaymentDetail.Tables(0).Rows(intIndex).Item("TreasuryDocumentId") = Me.ID
        Next
    End Function

    Private Function UpDatetBalance() As Integer
        Dim objTreasuryMovement As New clsCreateDatasetsOnline
        mdsBalance = objTreasuryMovement.CreateDataSetBalance
        objTreasuryMovement = Nothing
        Dim intIndex As Integer
        Dim objRow As DataRow

        For intIndex = 0 To mdsInvoice.Tables(0).Rows.Count - 1
            objRow = mdsBalance.Tables(0).NewRow
            objRow("InvoiceNumber") = mdsInvoice.Tables(0).Rows(intIndex).Item("InvoiceNumber")
            objRow("Pesos") = Format(mdsInvoice.Tables(0).Rows(intIndex).Item("ValorAplicadoCOP"), "###,###,###.00")
            objRow("Dolares") = Format(mdsInvoice.Tables(0).Rows(intIndex).Item("ValorAplicadoUSD"), "###,###,###.00")
            If Me.CoinIATACode = "COP" Then
                objRow("ValueToPay") = Format(mdsInvoice.Tables(0).Rows(intIndex).Item("ValorAplicadoCOP"), "###,###,###.00")
            Else
                objRow("ValueToPay") = Format(mdsInvoice.Tables(0).Rows(intIndex).Item("ValorAplicadoUSD"), "###,###,###.00")
            End If
            objRow("CoinIATACode") = Me.CoinIATACode
            objRow("InvoiceId") = mdsInvoice.Tables(0).Rows(intIndex).Item("InvoiceId")
            objRow("TravelAgencyBranchId") = Me.mintAgencyBranchID
            mdsBalance.Tables(0).Rows.Add(objRow)
        Next
        Return intIndex
    End Function

    Private Function UpDatetTreasuryMovements()
        Dim objTreasuryMovement As New clsCreateDatasetsOnline
        mdsAccountMovement = objTreasuryMovement.CreateTreasuryMovementsDataset
        objTreasuryMovement = Nothing
        Dim intIndex As Integer
        Dim objRow As DataRow

        For intIndex = 0 To mdsPaymentDetail.Tables(0).Rows.Count - 1
            objRow = mdsAccountMovement.Tables(0).NewRow
            If Me.EnabledCreditCardAccount = True Then
                objRow("BankID") = Me.TCBankID
                objRow("AccountNumber") = Me.TCAccountNumber
            Else
                objRow("BankID") = Me.CashBankID
                objRow("AccountNumber") = Me.CashAccountNumber
            End If
            objRow("Amount") = mdsPaymentDetail.Tables(0).Rows(intIndex).Item("Amount")
            objRow("DocumentNumber") = mstrDocumentnumber
            objRow("ThirdPartyID") = Me.ThirdPartyID
            objRow("AgencyBranchID") = Me.mintAgencyBranchID
            objRow("Date") = Me.RCDate
            objRow("TreasuryDocumentId") = Me.ID
            mdsAccountMovement.Tables(0).Rows.Add(objRow)
        Next
        Return True
    End Function

    Private Function UpDatetContabilization()
        Call CreateContabilizationDS()
        Dim intIndex As Integer
        Dim TotalMount As Decimal
        Dim objRow As DataRow

        objRow = mdsCont.Tables(0).NewRow
        objRow("DocumentNumber") = mstrDocumentnumber
        objRow("AgencyBranchID") = Me.mintAgencyBranchID
        objRow("AccountingDocumentID") = Me.AccountingDocumentID
        objRow("ThirdPartyID") = Me.ThirdPartyID
        For intIndex = 0 To mdsInvoice.Tables(0).Rows.Count - 1
            TotalMount = TotalMount + Format(mdsInvoice.Tables(0).Rows(intIndex).Item("ValorAplicadoCOP"), "###,###,###.00")
        Next
        'estos son los conceptos
        For intIndex = 0 To mdsConcepts.Tables(0).Rows.Count - 1
            TotalMount = TotalMount + Format(mdsConcepts.Tables(0).Rows(intIndex).Item("Amount"), "###,###,###.00")
        Next
        objRow("Pesos") = TotalMount
        mdsCont.Tables(0).Rows.Add(objRow)
        Return True
    End Function

    Private Function AddTxParameterSpDecUUU(ByVal Name As String, ByVal Type As System.Data.SqlDbType, ByVal size As Integer, _
                            ByVal Value As Object, ByVal Pres As Byte, ByVal Scale As Byte)

        Dim oParam As New SqlClient.SqlParameter(Name, Type, size)
        oParam.Precision = Pres
        oParam.Scale = Scale
        oParam.Value = Value
        objParameters1.Add(oParam)
        Return True
    End Function

    Private Function AddParameter_UUU(ByVal Name As String, ByVal Type As System.Data.SqlDbType, ByVal Value As String, ByVal Direction As Data.ParameterDirection, ByVal Size As Integer)
        Dim oParam As New SqlClient.SqlParameter(Name, Type, Size)
        oParam.Value = Value
        oParam.Direction = Direction
        objParameters1.Add(oParam)
        Return True
    End Function

    Private Function AddParameter_PTX(ByVal Name As String, ByVal Type As System.Data.SqlDbType, ByVal Value As String, ByVal Direction As Data.ParameterDirection, ByVal Size As Integer)
        Dim oParam As New SqlClient.SqlParameter(Name, Type, Size)
        oParam.Value = Value
        oParam.Direction = Direction
        objParameters.Add(oParam)
        Return True
    End Function

    Private Function AddParameter(ByVal Name As String, ByVal Type As DbType, ByVal Value As String, ByVal Direction As Data.ParameterDirection)
        Dim oParam = New SqlClient.SqlParameter
        oParam.ParameterName = Name
        oParam.DbType = Type
        oParam.Value = Value
        oParam.Direction = Direction
        objParameters.Add(oParam)
        Return True
    End Function

    Private Function AddTxParameterSpDec(ByVal Name As String, ByVal Type As System.Data.SqlDbType, ByVal size As Integer, _
                        ByVal Value As Object, ByVal Pres As Byte, ByVal Scale As Byte)

        Dim oParam As New SqlClient.SqlParameter(Name, Type, size)
        oParam.Precision = Pres
        oParam.Scale = Scale
        oParam.Value = Value
        objParameters.Add(oParam)
    End Function

    Private Function AddTxParameter_PTXDec(ByVal Name As String, ByVal Type As System.Data.SqlDbType, ByVal size As Integer, _
                        ByVal Value As Object, ByVal Pres As Byte, ByVal Scale As Byte, ByVal DsColumn As String)

        Dim oParam As New SqlClient.SqlParameter(Name, Type, size, DsColumn)
        oParam.Precision = Pres
        oParam.Scale = Scale
        oParam.Value = Value
        objParameters.Add(oParam)
    End Function

    Private Function AddTxParameter_PTXDec1(ByVal Name As String, ByVal Type As System.Data.SqlDbType, ByVal size As Integer, _
                          ByVal Value As Object, ByVal Pres As Byte, ByVal Scale As Byte, ByVal DsColumn As String)

        Dim oParam As New SqlClient.SqlParameter(Name, Type, size, DsColumn)
        oParam.Precision = Pres
        oParam.Scale = Scale
        oParam.Value = Value
        objParametersRegistriesDetails.Add(oParam)
    End Function

    Private Function AddParameter_TX(ByVal Name As String, ByVal Type As System.Data.SqlDbType, ByVal size As Integer, ByVal DsColumn As String)
        Dim oParam As New SqlClient.SqlParameter(Name, Type, size, DsColumn)
        objParametersRegistriesDetails.Add(oParam)
    End Function

    Private Sub InsertDocumentNumberIntoDataSets(ByVal dsDataset As DataSet, ByVal intDocumentNumber As Integer)
        Dim intIndex As Integer
        For intIndex = 0 To dsDataset.Tables(0).Rows.Count - 1
            dsDataset.Tables(0).Rows(intIndex).Item("DocumentNumber") = objParameters.Item("DocumentNumber").value()
        Next
    End Sub

#End Region

#Region "DATASETS"
        Private Sub CreateDocumentDetail()
            Dim objPaymentMethods As New clsCreateDatasetsOnline
            mdsDocumentDetail = objPaymentMethods.DocumentDetailsDataset
            objPaymentMethods = Nothing
        End Sub
        Private Sub CreateContabilizationDS()

            Dim objCont As New clsCreateDatasetsOnline
            mdsCont = objCont.ContabilizationDataset
            objCont = Nothing

        End Sub
        Private Sub CreateConceptDataset()

            Dim objConcepts As New clsCreateDatasetsOnline
            mdsConcepts = objConcepts.ConceptsDataset
            objConcepts = Nothing

        End Sub
#End Region

#Region "CreateRegistryDetailsParams"
        Private Function CreateRegistryRCAnullation() As Collection

            objParametersRegistriesDetails = New Collection
            AddParameter_TX("@intInvoiceNumber", System.Data.SqlDbType.VarChar, 10, "InvoiceNumber")
            AddParameter_TX("@decValue", System.Data.SqlDbType.Decimal, 9, "Value")
            AddParameter_TX("@intDocumentNumber", System.Data.SqlDbType.Int, 4, "DocumentNumber")
            AddParameter_TX("@strCoinIATACode", System.Data.SqlDbType.VarChar, 3, "CoinIATACode")
            AddParameter_TX("@intAgencyBranchID", System.Data.SqlDbType.Int, 4, "TravelAgyBranchId")
            AddParameter_TX("@intInvoiceId", System.Data.SqlDbType.Int, 4, "InvoiceId")
            Return objParametersRegistriesDetails

        End Function

        Private Function CreateRegistryCont() As Collection

            objParametersRegistriesDetails = New Collection
            AddParameter_TX("@intDocumentNumber", System.Data.SqlDbType.VarChar, 10, "DocumentNumber")
            AddParameter_TX("@intAgencyBranchID", System.Data.SqlDbType.Int, 4, "AgencyBranchID")
            AddParameter_TX("@intAccountingDocumentID", System.Data.SqlDbType.Int, 4, "AccountingDocumentID")
            AddParameter_TX("@intThirdPartyID", System.Data.SqlDbType.Int, 4, "ThirdPartyID")
            AddParameter_TX("@pesos", System.Data.SqlDbType.Decimal, 4, "Pesos")
            Return objParametersRegistriesDetails

        End Function

        Private Function CreateRegistryDetailsParams() As Collection

            objParametersRegistriesDetails = New Collection
            AddParameter_TX("@intCompanyID", System.Data.SqlDbType.Int, 4, "CompanyID")
            AddParameter_TX("@intAgencyBranchID", System.Data.SqlDbType.Int, 4, "AgencyBranchID")
            AddParameter_TX("@intDocumentID", System.Data.SqlDbType.Int, 4, "DocumentID")
            AddParameter_TX("@strDocumentNumber", System.Data.SqlDbType.VarChar, 10, "DocumentNumber")
            AddParameter_TX("@datDate", System.Data.SqlDbType.DateTime, 8, "[Date]")
            AddParameter_TX("@intMonth", System.Data.SqlDbType.Int, 4, "[Month]")
            AddParameter_TX("@intYear", System.Data.SqlDbType.Int, 4, "[Year]")
            AddParameter_TX("@intAccountID", System.Data.SqlDbType.Int, 4, "AccountID")
            AddParameter_TX("@strAccountClass", System.Data.SqlDbType.Char, 1, "AccountClass")
            AddParameter_TX("@strAccountGroup", System.Data.SqlDbType.Char, 1, "AccountGroup")
            AddParameter_TX("@strAccountGreater", System.Data.SqlDbType.Char, 2, "AccountGreater")
            AddParameter_TX("@strSubAccount", System.Data.SqlDbType.Char, 2, "SubAccount")
            AddParameter_TX("@strAuxiliarAccount", System.Data.SqlDbType.Char, 44, "AuxiliarAccount")
            AddParameter_TX("@intThirdPartyID", System.Data.SqlDbType.Int, 4, "ThridPartyID")
            AddParameter_TX("@intCenterCostID", System.Data.SqlDbType.Int, 4, "CenterCostID")
            AddParameter_TX("@strMovementType", System.Data.SqlDbType.Char, 1, "MovementType")
            AddParameter_TX("@decValue", System.Data.SqlDbType.Decimal, 9, "[Value]")
            AddParameter_TX("@decBase", System.Data.SqlDbType.Decimal, 9, "Base")
            AddParameter_TX("@strDetail", System.Data.SqlDbType.VarChar, 100, "Detail")
            AddParameter_TX("@blnClosed", System.Data.SqlDbType.Bit, 100, "Closed")
            AddParameter_TX("@intTransactionID", System.Data.SqlDbType.Int, 4, "TransactionID")
            Return objParametersRegistriesDetails

        End Function

        Private Function CreateRegistryDetailParamsBalance() As Collection
            Dim oParamo = New SqlClient.SqlParameter
            Dim oParam = New SqlClient.SqlParameter

            objParametersRegistriesDetails = New Collection
            AddParameter_TX("@strInvoiceNumber", System.Data.SqlDbType.VarChar, 100, "InvoiceNumber")
            AddParameter_TX("@decValue", System.Data.SqlDbType.Decimal, 9, "ValueToPay")
            AddParameter_TX("@strCoinIATACode", System.Data.SqlDbType.VarChar, 3, "CoinIATACode")
            AddParameter_TX("@intInvoiceId", System.Data.SqlDbType.Int, 4, "InvoiceID")
            AddParameter_TX("@intTravelAgencyBranchId", System.Data.SqlDbType.Int, 4, "TravelAgencyBranchId")
            AddTxParameter_PTXDec1("@Pesos", SqlDbType.Decimal, 9, 0, CType(18, Byte), CType(4, Byte), "Pesos")
            AddTxParameter_PTXDec1("@Dolares", SqlDbType.Decimal, 9, 0, CType(18, Byte), CType(4, Byte), "dolares")

            oParam.ParameterName = "@strNumero"
            oParam.DbType = System.Data.SqlDbType.VarChar
            oParam.Value = Me.DocumentNumber
            oParam.Direction = ParameterDirection.Input
            objParametersRegistriesDetails.Add(oParam)

            oParamo.ParameterName = "@DocumentId"
            oParamo.DbType = System.Data.SqlDbType.Int
            oParamo.Value = Me.ID
            oParamo.Direction = ParameterDirection.Input
            objParametersRegistriesDetails.Add(oParamo)
            Return objParametersRegistriesDetails
        End Function

        Private Sub UpdateInsertRC()
            Dim intIndex As Integer

            For intIndex = 0 To Balance.Tables("Balance").Rows.Count - 1
                Balance.Tables("Balance").Rows(intIndex).Item("TravelAgencyBranchId") = mintAgencyBranchID
            Next
        End Sub

        Private Function CreateRegistryAccountMovement() As Collection
            objParametersRegistriesDetails = New Collection
            AddParameter_TX("@intBankID", System.Data.SqlDbType.Int, 4, "BankID")
            AddParameter_TX("@strAccountNumber", System.Data.SqlDbType.VarChar, 50, "AccountNumber")
            AddParameter_TX("@decAmount", System.Data.SqlDbType.Decimal, 9, "Amount")
            AddParameter_TX("@strDocumentNumber", System.Data.SqlDbType.VarChar, 50, "DocumentNumber")
            AddParameter_TX("@intThirdPartyID", System.Data.SqlDbType.Int, 4, "ThirdPartyID")
            AddParameter_TX("@intAgencyBranchID", System.Data.SqlDbType.Int, 4, "AgencyBranchID")
            AddParameter_TX("@datDate", System.Data.SqlDbType.DateTime, 10, "Date")
            AddParameter_TX("@intTreasuryDocumentID", System.Data.SqlDbType.Int, 4, "TreasuryDocumentId")
            Return objParametersRegistriesDetails
        End Function

        Private Function CreateRegistryPaymentDetail() As Collection
            objParametersRegistriesDetails = New Collection
            AddParameter_TX("@strDocumentNumber", System.Data.SqlDbType.VarChar, 50, "DocumentNumber")
            AddParameter_TX("@intAccountingDocumentID", System.Data.SqlDbType.Int, 4, "AccountingDocumentID")
            AddParameter_TX("@intAgencyBranchID", System.Data.SqlDbType.Int, 4, "AgencyBranchID")
            AddParameter_TX("@strDetail", System.Data.SqlDbType.VarChar, 50, "Detail")
            AddParameter_TX("@decAmount", System.Data.SqlDbType.Decimal, 9, "Amount")
            AddParameter_TX("@intCustomerCardsID", System.Data.SqlDbType.Int, 4, "CustomerCardsID")
            AddParameter_TX("@intPaymentMethodID", System.Data.SqlDbType.Int, 4, "PaymentMethodID")
            AddParameter_TX("@strAuthorizationCode", System.Data.SqlDbType.VarChar, 50, "AuthorizationCode")
            AddParameter_TX("@datPaymentDate", System.Data.SqlDbType.DateTime, 8, "Fecha")
            AddParameter_TX("@intTreasuryDocumentsID", System.Data.SqlDbType.Int, 4, "TreasuryDocumentId")
            Return objParametersRegistriesDetails
        End Function

        Private Function CreateRegistryDocumentDetail() As Collection
            objParametersRegistriesDetails = New Collection
            AddParameter_TX("@strDocumentNumber", System.Data.SqlDbType.VarChar, 50, "DocumentNumber")
            AddParameter_TX("@intAccountingDocumentID", System.Data.SqlDbType.Int, 4, "AccountingDocumentID")
            AddParameter_TX("@intAgencyBranchID", System.Data.SqlDbType.Int, 4, "AgencyBranchID")
            AddParameter_TX("@intConceptID", System.Data.SqlDbType.Int, 4, "ConceptID")
            AddParameter_TX("@decConceptAmount", System.Data.SqlDbType.Decimal, 9, "ConceptAmount")
            AddParameter_TX("@intCostCenter", System.Data.SqlDbType.Int, 4, "CostCenter")
            AddParameter_TX("@decBase", System.Data.SqlDbType.Decimal, 9, "Base")
            AddParameter_TX("@intConceptThirdpartyID", System.Data.SqlDbType.Int, 4, "ConceptThirdPartyID")
            AddParameter_TX("@TreasuryDocumentId", System.Data.SqlDbType.Int, 4, "TreasuryDocumentId")
            AddParameter_TX("@TRMINVOICE", System.Data.SqlDbType.Decimal, 9, "TRMINVOICE")
            AddParameter_TX("@COININVOICE", System.Data.SqlDbType.VarChar, 3, "COININVOICE")
            Return objParametersRegistriesDetails
        End Function
#End Region

    End Class


