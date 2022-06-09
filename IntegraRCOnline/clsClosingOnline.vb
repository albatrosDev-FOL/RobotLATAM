'Author:             ELKIN RODRIGUEZ M
'Creation Date:    11/02/2004
'Purpose:        Travel Agencies table
'Modified By:    
'Update Date:  

Imports DB_Component_V2

Public Class clsClosingOnline

#Region "Variables"
    Private mintID As Integer
    Private mstrOpeningDate As String
    Private mintAccountID As Integer
    Private mstrAddress As String
    Private mstrDescription As String
    Private mstrPhoneNumber As String
    Private mblnClearingFile As Boolean
    Private mdecInitialAmount As Decimal
    Private mintBankID As Integer
    Private mintAccountTypeID As Integer
    Private mstrCoinIATACode As String
    Private mstrCityIATACode As String
    Private mintAgencyBranchID As Integer
    Private mintAgencyID As Integer
    Private mintSearchType As Integer
    Private mdecBalance As Decimal
    Private mintObservationID As Integer
    Private mintDefaultAccount As Integer
    Private mstrUdlFileName As String
    Private objParameters As Collection
    Private mstrUser As String

    '****Search Balances ***
    Private mdatInitialDate As Date
    Private mdatFinalDate As Date
    Private mstrAccountNumber As String
    Private mintOptSearch As Integer
    Private strCuenta As String
    Private mdatDateIssue As Date
    Private mstrDocumentNumber As String
    Private mintThirdParty As Integer

    Private mintConceptId As Integer
    Private mintTreasuryAccountsID As Integer
    Public Enum TipoCuentaEnum
        Origen
        Destino
    End Enum
#End Region

#Region "Properties"
    Public Property ConceptId() As Integer
        Get
            Return mintConceptId
        End Get
        Set(ByVal Value As Integer)
            mintConceptId = Value
        End Set
    End Property
    Public Property ThirdParty() As Integer
        Get
            Return mintThirdParty
        End Get
        Set(ByVal Value As Integer)
            mintThirdParty = Value
        End Set
    End Property
    Public Property InitialDate() As Date
        Get
            Return mdatInitialDate
        End Get
        Set(ByVal Value As Date)
            mdatInitialDate = Value
        End Set
    End Property
    Public Property FinalDate() As Date
        Get
            Return mdatFinalDate
        End Get
        Set(ByVal Value As Date)
            mdatFinalDate = Value
        End Set
    End Property
    Public Property DateIssue() As Date
        Get
            Return mdatDateIssue
        End Get
        Set(ByVal Value As Date)
            mdatDateIssue = Value
        End Set
    End Property

    Public Property OptSearch() As Integer
        Get
            Return mintOptSearch
        End Get
        Set(ByVal Value As Integer)
            mintOptSearch = Value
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

    Public Property DefaultAccount() As Integer
        Get
            Return mintDefaultAccount
        End Get
        Set(ByVal Value As Integer)
            mintDefaultAccount = Value
        End Set
    End Property

    Public Property AccountNumber() As String
        Get
            Return mstrAccountNumber
        End Get
        Set(ByVal Value As String)
            mstrAccountNumber = Value
        End Set
    End Property
    Public Property DocumentNumber() As String
        Get
            Return mstrDocumentNumber
        End Get
        Set(ByVal Value As String)
            mstrDocumentNumber = Value
        End Set
    End Property

    Public Property OpeningDate() As String
        Get
            Return mstrOpeningDate
        End Get
        Set(ByVal Value As String)
            mstrOpeningDate = Value
        End Set
    End Property
    Public Property Account() As Integer
        Get
            Return mintAccountID
        End Get
        Set(ByVal Value As Integer)
            mintAccountID = Value
        End Set
    End Property
    Public Property Address() As String
        Get
            Return mstrAddress
        End Get
        Set(ByVal Value As String)
            mstrAddress = Value
        End Set
    End Property
    Public Property Description() As String
        Get
            Return mstrDescription
        End Get
        Set(ByVal Value As String)
            mstrDescription = Value
        End Set
    End Property
    Public Property PhoneNumber() As String
        Get
            Return mstrPhoneNumber
        End Get
        Set(ByVal Value As String)
            mstrPhoneNumber = Value
        End Set
    End Property
    Public Property ClearingFile() As Boolean
        Get
            Return mblnClearingFile
        End Get
        Set(ByVal Value As Boolean)
            mblnClearingFile = Value
        End Set
    End Property
    Public Property InitialAmount() As Decimal
        Get
            Return mdecInitialAmount
        End Get
        Set(ByVal Value As Decimal)
            mdecInitialAmount = Value
        End Set
    End Property
    Public Property BankID() As Integer
        Get
            Return mintBankID
        End Get
        Set(ByVal Value As Integer)
            mintBankID = Value
        End Set
    End Property
    Public Property BankAccountTypeID() As Integer
        Get
            Return mintAccountTypeID
        End Get
        Set(ByVal Value As Integer)
            mintAccountTypeID = Value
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
    Public Property CityIATACode() As String
        Get
            Return mstrCityIATACode
        End Get
        Set(ByVal Value As String)
            mstrCityIATACode = Value
        End Set
    End Property
    Public Property AgencyBranchID() As Integer
        Get
            Return mintAgencyBranchID
        End Get
        Set(ByVal Value As Integer)
            mintAgencyBranchID = Value
        End Set
    End Property
    Public Property AgencyID() As Integer
        Get
            Return mintAgencyID
        End Get
        Set(ByVal Value As Integer)
            mintAgencyID = Value
        End Set
    End Property

    Public Property SearchType() As Integer
        Get
            Return mintSearchType
        End Get
        Set(ByVal Value As Integer)
            mintSearchType = Value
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
    Public Property ObservationID() As Integer
        Get
            Return mintObservationID
        End Get
        Set(ByVal Value As Integer)
            mintObservationID = Value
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

#End Region

#Region "Methods"

    Public Function InsertBanksBook() As Boolean
        Dim objDatabase As DataBaseCompV2.clsDbOperation
        Dim objParameter As SqlClient.SqlParameter

        If Me.UdlFileName = "" Then
            Throw New System.Exception("Falta establecer la propiedad UdlFileName")
            Return False
        End If

        objDatabase = New DataBaseCompV2.clsDbOperation

        objParameters = New Collection

        'create         Procedure sp_InsertBanksBook(
        '@datInitialDate DateTime, 
        '@datFinalDate DateTime, 
        '@intBankID int, 
        '@strAccountnumber Varchar(50),
        '@intAgencyBranchID Int
        ') 

        AddParameter("@datInitialDate", DbType.Date, mdatInitialDate, ParameterDirection.Input)
        AddParameter("@datFinalDate", DbType.Date, mdatFinalDate, ParameterDirection.Input)
        AddParameter("@intBankID", DbType.Int32, mintBankID, ParameterDirection.Input)
        AddParameter("@strAccountnumber", DbType.String, mstrAccountNumber, ParameterDirection.Input)
        AddParameter("@intAgencyBranchID", DbType.Int32, mintAgencyBranchID, ParameterDirection.Input)

        objDatabase.UDLFile = System.Environment.SystemDirectory & "\DatabasesConnections\" & mstrUdlFileName
        objDatabase.SPName = "sp_InsertBanksBookReport"
        objDatabase.ResultType = DataBaseCompV2.clsDbOperation.enResultType.rtNonQuery

        If objDatabase.ExecuteSP(objParameters) = False Then
            Throw New System.Exception(objDatabase.ErrorNumber.ToString + " " + objDatabase.ErrorDescription)
            Return False

        Else
            'objAuditoria = New LogAuditoria.clsLog

            'objParameter = objParameters.Item(objParameters.Count - 1)

            'If objParameter.Value = 1 Then
            '  objAuditoria.DocumentValue = 123
            '  objAuditoria.TypeCode = 12
            '  objAuditoria.User = "Prueba"

            'Else
            '  objAuditoria.DocumentValue = 256
            '  objAuditoria.TypeCode = 13
            '  objAuditoria.User = "Prueba"

            'End If

            'objAuditoria.Save()
            Return True
        End If

        objDatabase = Nothing
    End Function
    Public Function ListBoxAccounts() As DataSet
        Dim objDatabase As DataBaseCompV2.clsDbOperation
        If Me.UdlFileName = "" Then
            Throw New System.Exception("Falta establecer la propiedad UdlFileName")
        End If

        objDatabase = New DataBaseCompV2.clsDbOperation
        objParameters = New Collection

        AddParameter("@intAgencyBranchID", DbType.Int32, mintAgencyBranchID, ParameterDirection.Input)


        objDatabase.UDLFile = System.Environment.SystemDirectory & "\DatabasesConnections\" & mstrUdlFileName
        objDatabase.SPName = "Sp_ListBoxAccounts"
        objDatabase.ResultType = DataBaseCompV2.clsDbOperation.enResultType.rtDataset

        If objDatabase.ExecuteSP(objParameters) Then
            Return objDatabase.Dataset
        Else
            Throw New System.Exception(objDatabase.ErrorNumber.ToString + " " + objDatabase.ErrorDescription)
        End If

        objDatabase = Nothing
    End Function

    Public Function ListBankAccounts() As DataSet
        Dim objDatabase As DataBaseCompV2.clsDbOperation
        If Me.UdlFileName = "" Then
            Throw New System.Exception("Falta establecer la propiedad UdlFileName")
        End If

        objDatabase = New DataBaseCompV2.clsDbOperation
        objParameters = New Collection

        AddParameter("@intAgencyID", DbType.Int32, mintAgencyID, ParameterDirection.Input)

        objDatabase.UDLFile = System.Environment.SystemDirectory & "\DatabasesConnections\" & mstrUdlFileName
        objDatabase.SPName = "Sp_ListBankAccounts"
        objDatabase.ResultType = DataBaseCompV2.clsDbOperation.enResultType.rtDataset

        If objDatabase.ExecuteSP(objParameters) Then
            Return objDatabase.Dataset

        Else
            Throw New System.Exception(objDatabase.ErrorNumber.ToString + " " + objDatabase.ErrorDescription)
        End If

        objDatabase = Nothing
    End Function

    Private Function VerifyDefaultAccount()
        Dim objDatabase As DataBaseCompV2.clsDbOperation
        Dim dsAgencies As DataSet
        Dim objRow As DataRow
        Dim mintCount As Integer

        If Me.UdlFileName = "" Then
            Throw New System.Exception("Falta establecer la propiedad UdlFileName")
            Return False
        End If

        objDatabase = New DataBaseCompV2.clsDbOperation

        objParameters = New Collection

        AddParameter("@intAgencyBranchID", DbType.Int32, mintAgencyBranchID, ParameterDirection.Input)

        objDatabase.UDLFile = System.Environment.SystemDirectory & "\DatabasesConnections\" & mstrUdlFileName
        objDatabase.SPName = "SP_VerifyDefaultAccount"
        objDatabase.ResultType = DataBaseCompV2.clsDbOperation.enResultType.rtDataset

        If objDatabase.ExecuteSP(objParameters) Then
            dsAgencies = objDatabase.Dataset

        Else
            Throw New System.Exception(objDatabase.ErrorNumber.ToString + " " + objDatabase.ErrorDescription)
            Return False
        End If

        If Not IsNothing(dsAgencies) Then
            If dsAgencies.Tables(0).Rows.Count <> 0 Then
                objRow = dsAgencies.Tables(0).Rows.Item(0)

                'Number of DeffaultAccounts Already Defined
                Select Case objRow.Item("CountDA")
                    Case Is = 1
                        Throw New System.Exception("¡Ya existe una cuenta de caja por defecto para la sucursal!")
                    Case Is > 1
                        Throw New System.Exception("¡Existe más de una cuenta de caja por defecto para la sucursal!")
                End Select
            End If
        End If
        objDatabase = Nothing
    End Function

    Private Function AddParameter(ByVal Name As String, ByVal Type As DbType, ByVal Value As String, ByVal Direction As Data.ParameterDirection)
        Dim oParam = New SqlClient.SqlParameter

        oParam.ParameterName = Name

        oParam.DbType = Type

        oParam.Value = Value

        oParam.Direction = Direction

        objParameters.Add(oParam)
    End Function
#End Region

#Region "BALANCE BRANCH"
    Public Function ListBalanceBranch()
        Dim objDatabase As DataBaseCompV2.clsDbOperation
        If Me.UdlFileName = "" Then
            Throw New System.Exception("Falta establecer la propiedad UdlFileName")
        End If

        objDatabase = New DataBaseCompV2.clsDbOperation
        objParameters = New Collection

        AddParameter("@intAgencyBranchID", DbType.Int32, mintAgencyBranchID, ParameterDirection.Input)
        AddParameter("@datInitialDate", DbType.DateTime, mdatInitialDate, ParameterDirection.Input)
        AddParameter("@datFinalDate", DbType.DateTime, mdatFinalDate, ParameterDirection.Input)
        AddParameter("@strAccountNumber", DbType.String, mstrAccountNumber, ParameterDirection.Input)
        AddParameter("@intBankID", DbType.Int32, mintBankID, ParameterDirection.Input)
        AddParameter("@intOptSearch", DbType.Int32, mintOptSearch, ParameterDirection.Input)

        objDatabase.UDLFile = System.Environment.SystemDirectory & "\DatabasesConnections\" & mstrUdlFileName
        objDatabase.SPName = "SP_ListAccountsBalancePerDate"
        objDatabase.ResultType = DataBaseCompV2.clsDbOperation.enResultType.rtDataset

        If objDatabase.ExecuteSP(objParameters) Then
            Return objDatabase.Dataset
        Else
            Throw New System.Exception(objDatabase.ErrorNumber.ToString + " " + objDatabase.ErrorDescription)
        End If
        objDatabase = Nothing
    End Function

    Public Function DeleteLastBalanceBranch(ByVal strUsuario As String) As Boolean
        Dim objDatabase As DataBaseCompV2.clsDbOperation
        Dim objParameter As SqlClient.SqlParameter
        Dim ColParametersRegistryDetails As Collection

        Dim objCountableMovement As clsCountableMovementOnline
        Dim objValidateResult As clsCountableMovementOnline.enResul

        If Me.UdlFileName = "" Then
            Throw New System.Exception("Falta establecer la propiedad UdlFileName")
            Return False
        End If

        objDatabase = New DataBaseCompV2.clsDbOperation
        objParameters = New Collection

        AddParameter_PTX("@intAgencyBranchID", System.Data.SqlDbType.Int, mintAgencyBranchID, ParameterDirection.Input, 4)

        objDatabase.UDLFile = System.Environment.SystemDirectory & "\DatabasesConnections\" & mstrUdlFileName
        If objDatabase.OpenCx_Tx() Then
            Try
                objDatabase.BeginTrans()

                objDatabase.SPName = "SP_DeleteTreasuryBalanceBranch"
                objDatabase.ResultType = DataBaseCompV2.clsDbOperation.enResultType.rtNonQuery
                objDatabase.ExecuteSP(objParameters)

                objParameter = objParameters.Item(objParameters.Count)
                'mintDocumentnumber = objParameter.Value
                objParameter = Nothing '

                '************Auditoria*************************
                objParameter = objParameters.Item(objParameters.Count)

                'Cierre de Tesorería Cuentas de Caja

                objDatabase.CommmitTrans()
                Return True

            Catch ex As Exception
                Throw New System.Exception("No se pudo realizar el cierre de Tesorería Cuentas Corrientes y De Ahorros" + ex.Message)
                objDatabase.RollBackTrans()
                Return False
            Finally
                objDatabase.CloseCx_Tx()
                objDatabase = Nothing
            End Try
        End If

        objDatabase = Nothing
    End Function

    Public Function BalanceBranch(ByVal strUsuario As String) As Boolean
        Dim objDatabase As DataBaseCompV2.clsDbOperation
        Dim objParameter As SqlClient.SqlParameter
        Dim ColParametersRegistryDetails As Collection

        Dim objCountableMovement As clsCountableMovementOnline
        Dim objValidateResult As clsCountableMovementOnline.enResul

        If Me.UdlFileName = "" Then
            Throw New System.Exception("Falta establecer la propiedad UdlFileName")
            Return False
        End If

        objDatabase = New DataBaseCompV2.clsDbOperation
        objParameters = New Collection

        AddParameter_PTX("@intAgencyBranchID", System.Data.SqlDbType.Int, mintAgencyBranchID, ParameterDirection.Input, 4)

        objDatabase.UDLFile = System.Environment.SystemDirectory & "\DatabasesConnections\" & mstrUdlFileName
        If objDatabase.OpenCx_Tx() Then
            Try
                objDatabase.BeginTrans()

                objDatabase.SPName = "Sp_InsertTreasuryBalanceBranch"
                objDatabase.ResultType = DataBaseCompV2.clsDbOperation.enResultType.rtNonQuery
                objDatabase.ExecuteSP(objParameters)

                objParameter = objParameters.Item(objParameters.Count)
                'mintDocumentnumber = objParameter.Value
                objParameter = Nothing '

                '************Auditoria*************************
                'objAuditoria = New LogAuditoria.clsLog
                objParameter = objParameters.Item(objParameters.Count)

                'Cierre de Tesorería Cuentas de Caja
                objDatabase.CommmitTrans()
                Return True

            Catch ex As Exception
                Throw New System.Exception("No se pudo realizar el cierre de Tesorería Cuentas Corrientes y De Ahorros" + ex.Message)
                objDatabase.RollBackTrans()
                Return False
            Finally
                objDatabase.CloseCx_Tx()
                objDatabase = Nothing
            End Try
        End If

        objDatabase = Nothing
    End Function

    Public Function VerifyIFClosed() As Boolean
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

        AddParameter_PTX("@intAgencyBranchID", System.Data.SqlDbType.Int, mintAgencyBranchID, ParameterDirection.Input, 4)
        AddParameter_PTX("@strcuenta", System.Data.SqlDbType.VarChar, mstrAccountNumber, ParameterDirection.Input, 50)
        AddParameter_PTX("@dteFechaEmision", System.Data.SqlDbType.DateTime, Me.mdatDateIssue, ParameterDirection.Input, 4)
        AddParameter_PTX("@intExists", System.Data.SqlDbType.Int, 0, ParameterDirection.InputOutput, 4)
        objDatabase.UDLFile = System.Environment.SystemDirectory & "\DatabasesConnections\" & mstrUdlFileName
        If objDatabase.OpenCx_Tx() Then
            Try
                objDatabase.BeginTrans()

                objDatabase.SPName = "SP_VerifyIfTreasuryClosed"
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
                Throw New System.Exception("No se puede realizar la verificación del cierre" + ex.Message)
                objDatabase.RollBackTrans()
                Return False
            Finally
                objDatabase.CloseCx_Tx()
                objDatabase = Nothing
            End Try
        End If
    End Function

    'Valida cierre de tesoreria en el caso de transferencias
    Public Function VerifyIFClosedForTransfer(ByRef bankId As Int32) As Boolean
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

        AddParameter_PTX("@intAgencyBranchID", System.Data.SqlDbType.Int, mintAgencyBranchID, ParameterDirection.Input, 4)
        AddParameter_PTX("@strcuenta", System.Data.SqlDbType.VarChar, mstrAccountNumber, ParameterDirection.Input, 50)
        AddParameter_PTX("@dteFechaEmision", System.Data.SqlDbType.DateTime, Me.mdatDateIssue, ParameterDirection.Input, 4)
        AddParameter_PTX("@isBank", System.Data.SqlDbType.Int, 0, ParameterDirection.InputOutput, 4)
        AddParameter_PTX("@intExists", System.Data.SqlDbType.Int, 0, ParameterDirection.InputOutput, 4)
        objDatabase.UDLFile = System.Environment.SystemDirectory & "\DatabasesConnections\" & mstrUdlFileName
        If objDatabase.OpenCx_Tx() Then
            Try
                objDatabase.BeginTrans()

                objDatabase.SPName = "SP_VerifyIfTreasuryClosedTransfer"
                objDatabase.ResultType = DataBaseCompV2.clsDbOperation.enResultType.rtNonQuery
                objDatabase.ExecuteSP(objParameters)

                'Se verifica si la cuenta es un banco o una caja por medio del parametro
                objParameter = objParameters.Item(objParameters.Count - 1)
                bankId = CInt(objParameter.Value)

                objParameter = Nothing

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
                Throw New System.Exception("No se puede realizar la verificación del cierre" + ex.Message)
                objDatabase.RollBackTrans()
                Return False
            Finally
                objDatabase.CloseCx_Tx()
                objDatabase = Nothing
            End Try
        End If
    End Function

    Public Function ObtainDateClosed() As DateTime
        Dim objDatabase As DataBaseCompV2.clsDbOperation
        Dim objParameter As SqlClient.SqlParameter
        Dim dteDateClosed As DateTime

        If Me.UdlFileName = "" Then
            Throw New System.Exception("Falta establecer la propiedad UdlFileName")
            Return New Date(1900, 1, 1)
        End If

        objDatabase = New DataBaseCompV2.clsDbOperation
        objParameters = New Collection

        AddParameter_PTX("@intAgencyBranchID", System.Data.SqlDbType.Int, mintAgencyBranchID, ParameterDirection.Input, 4)
        AddParameter_PTX("@strcuenta", System.Data.SqlDbType.VarChar, mstrAccountNumber, ParameterDirection.Input, 50)
        objDatabase.UDLFile = System.Environment.SystemDirectory & "\DatabasesConnections\" & mstrUdlFileName
        If objDatabase.OpenCx_Tx() Then
            Try
                objDatabase.BeginTrans()

                objDatabase.SPName = "SP_ObtainDateIfTreasuryClosed"
                objDatabase.ResultType = DataBaseCompV2.clsDbOperation.enResultType.rtDataset
                objDatabase.ExecuteSP(objParameters)
                dteDateClosed = objDatabase.Dataset.Tables(0).Rows(0).Item("Fecha")
                objParameter = Nothing '
                objDatabase.CommmitTrans()

                Return dteDateClosed
            Catch ex As Exception
                Throw New System.Exception("No se puede realizar la verificación del cierre" + ex.Message)
                objDatabase.RollBackTrans()
                'Return False 
                Return New Date(1900, 1, 1)
            Finally
                objDatabase.CloseCx_Tx()
                objDatabase = Nothing
            End Try
        End If
    End Function

    Public Function ObtainAccountbyID() As String
        Dim objDatabase As DataBaseCompV2.clsDbOperation
        Dim objParameter As SqlClient.SqlParameter
        Dim cuenta As String = ""

        If Me.UdlFileName = "" Then
            Throw New System.Exception("Falta establecer la propiedad UdlFileName")
            Return cuenta
        End If

        objDatabase = New DataBaseCompV2.clsDbOperation
        objParameters = New Collection

        AddParameter_PTX("@intAgencyBranchID", System.Data.SqlDbType.Int, mintAgencyBranchID, ParameterDirection.Input, 4)
        AddParameter_PTX("@strDocumentNumber", System.Data.SqlDbType.VarChar, Me.mstrDocumentNumber, ParameterDirection.Input, 50)
        AddParameter_PTX("@intThirdParty", System.Data.SqlDbType.Int, Me.mintThirdParty, ParameterDirection.Input, 4)
        objDatabase.UDLFile = System.Environment.SystemDirectory & "\DatabasesConnections\" & mstrUdlFileName
        If objDatabase.OpenCx_Tx() Then
            Try
                objDatabase.BeginTrans()

                objDatabase.SPName = "SP_ObtainAccountByDocumentNumber"
                objDatabase.ResultType = DataBaseCompV2.clsDbOperation.enResultType.rtDataset
                objDatabase.ExecuteSP(objParameters)
                cuenta = objDatabase.Dataset.Tables(0).Rows(0).Item("Cuenta")
                objParameter = Nothing '
                objDatabase.CommmitTrans()

                Return cuenta
            Catch ex As Exception
                Throw New System.Exception("No se puede realizar la verificación del cierre" + ex.Message)
                objDatabase.RollBackTrans()
                'Return False 
                Return cuenta
            Finally
                objDatabase.CloseCx_Tx()
                objDatabase = Nothing
            End Try
        Else
            Return String.Empty
        End If
    End Function

    Public Function VerifyIFClosedByTime1() As Boolean
        Dim objDatabase As DataBaseCompV2.clsDbOperation
        Dim objParameter As SqlClient.SqlParameter
        Dim intExists As Integer

        If Me.UdlFileName = "" Then
            Throw New System.Exception("Falta establecer la propiedad UdlFileName")
            Return False
        End If

        objDatabase = New DataBaseCompV2.clsDbOperation
        objParameters = New Collection

        AddParameter_PTX("@datDate", System.Data.SqlDbType.DateTime, Me.InitialDate, ParameterDirection.Input, 4)
        AddParameter_PTX("@intAgencyBranchID", System.Data.SqlDbType.Int, mintAgencyBranchID, ParameterDirection.Input, 4)
        AddParameter_PTX("@intExists", System.Data.SqlDbType.Int, 0, ParameterDirection.Output, 4)

        objDatabase.UDLFile = System.Environment.SystemDirectory & "\DatabasesConnections\" & mstrUdlFileName
        If objDatabase.OpenCx_Tx() Then
            Try
                objDatabase.BeginTrans()

                objDatabase.SPName = "Sp_VerifyIfDateClosed"
                objDatabase.ResultType = DataBaseCompV2.clsDbOperation.enResultType.rtNonQuery
                objDatabase.ExecuteSP(objParameters)

                objParameter = objParameters.Item(objParameters.Count)
                intExists = CBool(objParameter.Value)

                objParameter = Nothing

                objParameter = objParameters.Item(objParameters.Count)
                objDatabase.CommmitTrans()

                Return intExists

            Catch ex As Exception
                Throw New System.Exception("No se puede realizar la verificación del cierre" + ex.Message)
                objDatabase.RollBackTrans()
                Return False
            Finally
                objDatabase.CloseCx_Tx()
                objDatabase = Nothing
            End Try
        End If
    End Function

    Public Function VerifyIFClosedByTime() As Boolean
        Dim objDatabase As DataBaseCompV2.clsDbOperation
        Dim dsAgencies As DataSet
        Dim objRow As DataRow

        If Me.UdlFileName = "" Then
            Throw New System.Exception("Falta establecer la propiedad UdlFileName")
            Return False
        End If

        objDatabase = New DataBaseCompV2.clsDbOperation

        objParameters = New Collection

        AddParameter_PTX("@datDate", System.Data.SqlDbType.DateTime, Me.InitialDate, ParameterDirection.Input, 4)
        AddParameter_PTX("@intBranchID", System.Data.SqlDbType.Int, mintAgencyBranchID, ParameterDirection.Input, 4)
        AddParameter_PTX("@strcuenta", System.Data.SqlDbType.VarChar, mstrAccountNumber, ParameterDirection.Input, 50)
        AddParameter_PTX("@intExists", System.Data.SqlDbType.Int, 0, ParameterDirection.Output, 4)

        objDatabase.UDLFile = System.Environment.SystemDirectory & "\DatabasesConnections\" & mstrUdlFileName
        objDatabase.SPName = "Sp_VerifyIfDateClosed"
        objDatabase.ResultType = DataBaseCompV2.clsDbOperation.enResultType.rtDataset

        If objDatabase.ExecuteSP(objParameters) Then
            dsAgencies = objDatabase.Dataset

        Else
            Throw New System.Exception(objDatabase.ErrorNumber.ToString + " " + objDatabase.ErrorDescription)
            Return False
        End If

        If Not IsNothing(dsAgencies) Then
            If dsAgencies.Tables(0).Rows.Count <> 0 Then
                objRow = dsAgencies.Tables(0).Rows.Item(0)


                If dsAgencies.Tables(0).Rows.Count <> 0 Then
                    objRow = dsAgencies.Tables(0).Rows.Item(0)

                    Dim blnVal As Boolean = False

                    blnVal = CBool(objRow.Item("Exist"))

                    Return blnVal
                End If
            End If
        End If
        objDatabase = Nothing
    End Function

#End Region

#Region "BALANCE AGENCY"
    Public Function ListBalanceAgency()
        Dim objDatabase As DataBaseCompV2.clsDbOperation
        If Me.UdlFileName = "" Then
            Throw New System.Exception("Falta establecer la propiedad UdlFileName")
        End If

        objDatabase = New DataBaseCompV2.clsDbOperation
        objParameters = New Collection

        AddParameter("@intAgencyID", DbType.Int32, mintAgencyID, ParameterDirection.Input)
        AddParameter("@datInitialDate", DbType.DateTime, mdatInitialDate, ParameterDirection.Input)
        AddParameter("@datFinalDate", DbType.DateTime, mdatFinalDate, ParameterDirection.Input)
        AddParameter("@strAccountNumber", DbType.String, mstrAccountNumber, ParameterDirection.Input)
        AddParameter("@intBankID", DbType.Int32, mintBankID, ParameterDirection.Input)
        AddParameter("@intOptSearch", DbType.Int32, mintOptSearch, ParameterDirection.Input)

        objDatabase.UDLFile = System.Environment.SystemDirectory & "\DatabasesConnections\" & mstrUdlFileName
        objDatabase.SPName = "SP_ListAccountsBalanceAgency"
        objDatabase.ResultType = DataBaseCompV2.clsDbOperation.enResultType.rtDataset

        If objDatabase.ExecuteSP(objParameters) Then
            Return objDatabase.Dataset
        Else
            Throw New System.Exception(objDatabase.ErrorNumber.ToString + " " + objDatabase.ErrorDescription)
        End If
        objDatabase = Nothing
    End Function

    Public Function DeleteLastBalanceAGENCY(ByVal strUsuario As String) As Boolean
        Dim objDatabase As DataBaseCompV2.clsDbOperation
        'Dim objAuditoria As LogAuditoria.clsLog
        Dim objParameter As SqlClient.SqlParameter
        Dim ColParametersRegistryDetails As Collection

        Dim objCountableMovement As clsCountableMovementOnline
        Dim objValidateResult As clsCountableMovementOnline.enResul

        If Me.UdlFileName = "" Then
            Throw New System.Exception("Falta establecer la propiedad UdlFileName")
            Return False
        End If

        objDatabase = New DataBaseCompV2.clsDbOperation
        objParameters = New Collection

        AddParameter_PTX("@intAgencyID", System.Data.SqlDbType.Int, mintAgencyID, ParameterDirection.Input, 4)

        objDatabase.UDLFile = System.Environment.SystemDirectory & "\DatabasesConnections\" & mstrUdlFileName
        If objDatabase.OpenCx_Tx() Then
            Try
                objDatabase.BeginTrans()

                objDatabase.SPName = "SP_DeleteTreasuryBalanceAgency"
                objDatabase.ResultType = DataBaseCompV2.clsDbOperation.enResultType.rtNonQuery
                objDatabase.ExecuteSP(objParameters)

                objParameter = objParameters.Item(objParameters.Count)
                'mintDocumentnumber = objParameter.Value
                objParameter = Nothing '

                '************Auditoria*************************
                'objAuditoria = New LogAuditoria.clsLog
                objParameter = objParameters.Item(objParameters.Count)

                'Cierre de Tesorería Cuentas Corrientes y De Ahorros

            Catch ex As Exception
                Throw New System.Exception("No se pudo realizar el cierre de Tesorería Cuentas Corrientes y De Ahorros" + ex.Message)
                objDatabase.RollBackTrans()
                Return False
            Finally
                objDatabase.CloseCx_Tx()
                objDatabase = Nothing
            End Try
        End If

        objDatabase = Nothing
    End Function

    Public Function InsertBalanceAGENCY(ByVal strUsuario As String) As Boolean
        Dim objDatabase As DataBaseCompV2.clsDbOperation
        Dim objParameter As SqlClient.SqlParameter
        Dim ColParametersRegistryDetails As Collection

        Dim objCountableMovement As clsCountableMovementOnline
        Dim objValidateResult As clsCountableMovementOnline.enResul

        If Me.UdlFileName = "" Then
            Throw New System.Exception("Falta establecer la propiedad UdlFileName")
            Return False
        End If

        objDatabase = New DataBaseCompV2.clsDbOperation
        objParameters = New Collection

        AddParameter_PTX("@intAgencyID", System.Data.SqlDbType.Int, mintAgencyID, ParameterDirection.Input, 4)

        objDatabase.UDLFile = System.Environment.SystemDirectory & "\DatabasesConnections\" & mstrUdlFileName
        If objDatabase.OpenCx_Tx() Then
            Try
                objDatabase.BeginTrans()

                objDatabase.SPName = "Sp_InsertTreasuryBalanceAgency"
                objDatabase.ResultType = DataBaseCompV2.clsDbOperation.enResultType.rtNonQuery
                objDatabase.ExecuteSP(objParameters)

                objParameter = objParameters.Item(objParameters.Count)
                'mintDocumentnumber = objParameter.Value
                objParameter = Nothing '

                '************Auditoria*************************
                objParameter = objParameters.Item(objParameters.Count)

                'Cierre de Tesorería Cuentas Corrientes y De Ahorros
                objDatabase.CommmitTrans()
                Return True

            Catch ex As Exception
                Throw New System.Exception("No se pudo realizar el cierre de Tesorería Cuentas Corrientes y De Ahorros" + ex.Message)
                objDatabase.RollBackTrans()
                Return False
            Finally
                objDatabase.CloseCx_Tx()
                objDatabase = Nothing
            End Try
        End If

        objDatabase = Nothing
    End Function
#End Region

    Private Sub AddParameter_PTX(ByVal Name As String, ByVal Type As System.Data.SqlDbType, ByVal Value As String, ByVal Direction As Data.ParameterDirection, ByVal Size As Integer)
        Dim oParam As New SqlClient.SqlParameter(Name, Type, Size)
        oParam.Value = Value
        oParam.Direction = Direction
        objParameters.Add(oParam)
    End Sub




    Public Function ObtainAccountbyIDNewNotesCred(ByRef strCuenta As String, tipoNota As Integer) As Integer
        Dim objDatabase As DataBaseCompV2.clsDbOperation
        Dim objParameter As SqlClient.SqlParameter
        Dim TreasuryAccountID As Integer = 0

        If Me.UdlFileName = "" Then
            Throw New System.Exception("Falta establecer la propiedad UdlFileName")
            Return TreasuryAccountID
        End If

        objDatabase = New DataBaseCompV2.clsDbOperation
        objParameters = New Collection

        AddParameter_PTX("@intAgencyBranchID", System.Data.SqlDbType.Int, mintAgencyBranchID, ParameterDirection.Input, 4)
        AddParameter_PTX("@strDocumentNumber", System.Data.SqlDbType.VarChar, Me.mstrDocumentNumber, ParameterDirection.Input, 50)
        AddParameter_PTX("@intThirdParty", System.Data.SqlDbType.Int, Me.mintThirdParty, ParameterDirection.Input, 4)
        AddParameter_PTX("@intTipoNota", System.Data.SqlDbType.Int, tipoNota, ParameterDirection.Input, 4)
        objDatabase.UDLFile = System.Environment.SystemDirectory & "\DatabasesConnections\" & mstrUdlFileName
        If objDatabase.OpenCx_Tx() Then
            Try
                objDatabase.BeginTrans()

                objDatabase.SPName = "SP_ObtainAccountByDocumentNumberNotasC"
                objDatabase.ResultType = DataBaseCompV2.clsDbOperation.enResultType.rtDataset
                objDatabase.ExecuteSP(objParameters)
                TreasuryAccountID = objDatabase.Dataset.Tables(0).Rows(0).Item("TreasuryAccountsID")
                strCuenta = objDatabase.Dataset.Tables(0).Rows(0).Item("Cuenta")
                objParameter = Nothing '
                objDatabase.CommmitTrans()

                Return TreasuryAccountID
            Catch ex As Exception
                Throw New System.Exception("No se puede realizar la verificación del cierre" + ex.Message)
                objDatabase.RollBackTrans()
                'Return False 
                Return TreasuryAccountID
            Finally
                objDatabase.CloseCx_Tx()
                objDatabase = Nothing
            End Try
        Else
            Return 0
        End If
    End Function
    Public Function ObtainAccountbyIDNew(ByRef strCuenta As String) As Integer
        Dim objDatabase As DataBaseCompV2.clsDbOperation
        Dim objParameter As SqlClient.SqlParameter
        Dim TreasuryAccountID As Integer = 0

        If Me.UdlFileName = "" Then
            Throw New System.Exception("Falta establecer la propiedad UdlFileName")
            Return TreasuryAccountID
        End If

        objDatabase = New DataBaseCompV2.clsDbOperation
        objParameters = New Collection

        AddParameter_PTX("@intAgencyBranchID", System.Data.SqlDbType.Int, mintAgencyBranchID, ParameterDirection.Input, 4)
        AddParameter_PTX("@strDocumentNumber", System.Data.SqlDbType.VarChar, Me.mstrDocumentNumber, ParameterDirection.Input, 50)
        AddParameter_PTX("@intThirdParty", System.Data.SqlDbType.Int, Me.mintThirdParty, ParameterDirection.Input, 4)
        objDatabase.UDLFile = System.Environment.SystemDirectory & "\DatabasesConnections\" & mstrUdlFileName
        If objDatabase.OpenCx_Tx() Then
            Try
                objDatabase.BeginTrans()

                objDatabase.SPName = "SP_ObtainAccountByDocumentNumberNew"
                objDatabase.ResultType = DataBaseCompV2.clsDbOperation.enResultType.rtDataset
                objDatabase.ExecuteSP(objParameters)
                TreasuryAccountID = objDatabase.Dataset.Tables(0).Rows(0).Item("TreasuryAccountsID")
                strCuenta = objDatabase.Dataset.Tables(0).Rows(0).Item("Cuenta")
                objParameter = Nothing '
                objDatabase.CommmitTrans()

                Return TreasuryAccountID
            Catch ex As Exception
                Throw New System.Exception("No se puede realizar la verificación del cierre" + ex.Message)
                objDatabase.RollBackTrans()
                'Return False 
                Return TreasuryAccountID
            Finally
                objDatabase.CloseCx_Tx()
                objDatabase = Nothing
            End Try
        Else
            Return 0
        End If
    End Function
    Public Function ObtainAccountbyIDNewTrans(ByRef strCuenta As String, ByVal TipoCuenta As TipoCuentaEnum) As Integer
        Dim objDatabase As DataBaseCompV2.clsDbOperation
        Dim objParameter As SqlClient.SqlParameter
        Dim TreasuryAccountID As Integer = 0

        If Me.UdlFileName = "" Then
            Throw New System.Exception("Falta establecer la propiedad UdlFileName")
            Return TreasuryAccountID
        End If

        objDatabase = New DataBaseCompV2.clsDbOperation
        objParameters = New Collection

        AddParameter_PTX("@intAgencyBranchID", System.Data.SqlDbType.Int, mintAgencyBranchID, ParameterDirection.Input, 4)
        AddParameter_PTX("@strDocumentNumber", System.Data.SqlDbType.VarChar, Me.mstrDocumentNumber, ParameterDirection.Input, 50)
        AddParameter_PTX("@intTDID", System.Data.SqlDbType.Int, Me.mintThirdParty, ParameterDirection.Input, 4)
        objDatabase.UDLFile = System.Environment.SystemDirectory & "\DatabasesConnections\" & mstrUdlFileName
        If objDatabase.OpenCx_Tx() Then
            Try
                objDatabase.BeginTrans()

                objDatabase.SPName = "SP_ObtainAccountByDocumentNumberNewTrans"
                objDatabase.ResultType = DataBaseCompV2.clsDbOperation.enResultType.rtDataset
                objDatabase.ExecuteSP(objParameters)
                Select Case TipoCuenta
                    Case TipoCuentaEnum.Destino
                        TreasuryAccountID = objDatabase.Dataset.Tables(0).Rows(0).Item("TreasuryAccountsID")
                        strCuenta = objDatabase.Dataset.Tables(0).Rows(0).Item("Cuenta")
                    Case TipoCuentaEnum.Origen
                        TreasuryAccountID = objDatabase.Dataset.Tables(0).Rows(1).Item("TreasuryAccountsID")
                        strCuenta = objDatabase.Dataset.Tables(0).Rows(1).Item("Cuenta")
                End Select

                objParameter = Nothing '
                objDatabase.CommmitTrans()

                Return TreasuryAccountID
            Catch ex As Exception
                Throw New System.Exception("No se puede realizar la verificación del cierre" + ex.Message)
                objDatabase.RollBackTrans()
                'Return False 
                Return TreasuryAccountID
            Finally
                objDatabase.CloseCx_Tx()
                objDatabase = Nothing
            End Try
        Else
            Return 0
        End If
    End Function
    Public Function ObtainAccountbyIDNewRC(ByRef strCuenta As String) As Integer
        Dim objDatabase As DataBaseCompV2.clsDbOperation
        Dim objParameter As SqlClient.SqlParameter
        Dim TreasuryAccountID As Integer = 0

        If Me.UdlFileName = "" Then
            Throw New System.Exception("Falta establecer la propiedad UdlFileName")
            Return TreasuryAccountID
        End If

        objDatabase = New DataBaseCompV2.clsDbOperation
        objParameters = New Collection

        AddParameter_PTX("@intAgencyBranchID", System.Data.SqlDbType.Int, mintAgencyBranchID, ParameterDirection.Input, 4)
        AddParameter_PTX("@strDocumentNumber", System.Data.SqlDbType.VarChar, Me.mstrDocumentNumber, ParameterDirection.Input, 50)
        AddParameter_PTX("@intThirdParty", System.Data.SqlDbType.Int, Me.mintThirdParty, ParameterDirection.Input, 4)
        objDatabase.UDLFile = System.Environment.SystemDirectory & "\DatabasesConnections\" & mstrUdlFileName
        If objDatabase.OpenCx_Tx() Then
            Try
                objDatabase.BeginTrans()

                objDatabase.SPName = "SP_ObtainAccountByDocumentNumberNewRC"
                objDatabase.ResultType = DataBaseCompV2.clsDbOperation.enResultType.rtDataset
                objDatabase.ExecuteSP(objParameters)
                TreasuryAccountID = objDatabase.Dataset.Tables(0).Rows(0).Item("TreasuryAccountsID")
                strCuenta = objDatabase.Dataset.Tables(0).Rows(0).Item("Cuenta")
                objParameter = Nothing '
                objDatabase.CommmitTrans()

                Return TreasuryAccountID
            Catch ex As Exception
                Throw New System.Exception("No se puede realizar la verificación del cierre" + ex.Message)
                objDatabase.RollBackTrans()
                'Return False 
                Return TreasuryAccountID
            Finally
                objDatabase.CloseCx_Tx()
                objDatabase = Nothing
            End Try
        Else
            Return 0
        End If
    End Function



    Public Function ListBalanceBranchNew() As DataSet
        Dim objDatabase As DataBaseCompV2.clsDbOperation
        If Me.UdlFileName = "" Then
            Throw New System.Exception("Falta establecer la propiedad UdlFileName")
        End If

        objDatabase = New DataBaseCompV2.clsDbOperation
        objParameters = New Collection

        AddParameter("@intAgencyBranchID", DbType.Int32, mintAgencyBranchID, ParameterDirection.Input)

        objDatabase.UDLFile = System.Environment.SystemDirectory & "\DatabasesConnections\" & mstrUdlFileName
        objDatabase.SPName = "sp_ObtainsClosingDateofTreasury"
        objDatabase.ResultType = DataBaseCompV2.clsDbOperation.enResultType.rtDataset

        If objDatabase.ExecuteSP(objParameters) Then
            Return objDatabase.Dataset
        Else
            Throw New System.Exception(objDatabase.ErrorNumber.ToString + " " + objDatabase.ErrorDescription)
        End If
        objDatabase = Nothing
    End Function

    Public Function ListBalanceBranchNewByAccount(intAccountID As Integer, dateinitial As DateTime, datefinal As DateTime) As DataSet
        Dim objDatabase As DataBaseCompV2.clsDbOperation
        If Me.UdlFileName = "" Then
            Throw New System.Exception("Falta establecer la propiedad UdlFileName")
        End If

        objDatabase = New DataBaseCompV2.clsDbOperation
        objParameters = New Collection

        AddParameter("@intAgencyBranchID", DbType.Int32, mintAgencyBranchID, ParameterDirection.Input)
        AddParameter("@TreasuryAccountsID", DbType.Int32, intAccountID, ParameterDirection.Input)
        AddParameter("@datInitialDate", DbType.Date, dateinitial, ParameterDirection.Input)
        AddParameter("@datFinalDate", DbType.Date, datefinal, ParameterDirection.Input)





        objDatabase.UDLFile = System.Environment.SystemDirectory & "\DatabasesConnections\" & mstrUdlFileName
        objDatabase.SPName = "sp_ObtainsClosingDateofTreasuryByAccount"
        objDatabase.ResultType = DataBaseCompV2.clsDbOperation.enResultType.rtDataset

        If objDatabase.ExecuteSP(objParameters) Then
            Return objDatabase.Dataset
        Else
            Throw New System.Exception(objDatabase.ErrorNumber.ToString + " " + objDatabase.ErrorDescription)
        End If
        objDatabase = Nothing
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


        AddParameter_PTX("@TreasuryAccountsID", System.Data.SqlDbType.Int, mintTreasuryAccountsID, ParameterDirection.Input, 4)
        AddParameter_PTX("@TravelAgencyBranchID", System.Data.SqlDbType.Int, mintAgencyBranchID, ParameterDirection.Input, 4)
        AddParameter_PTX("@DateDocument", System.Data.SqlDbType.DateTime, Me.mdatDateIssue, ParameterDirection.Input, 4)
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
                Throw New System.Exception("No se puede realizar la verificación del cierre" + ex.Message)
                objDatabase.RollBackTrans()
                Return False
            Finally
                objDatabase.CloseCx_Tx()
                objDatabase = Nothing
            End Try
        End If
    End Function
    Function VerifyDiscountConceptOK() As Boolean
        Dim objDatabase As DataBaseCompV2.clsDbOperation
        Dim objParameter As SqlClient.SqlParameter
        Dim dsConcept As DataSet

        If Me.UdlFileName = "" Then
            Throw New System.Exception("Falta establecer la propiedad UdlFileName")
        End If

        objDatabase = New DataBaseCompV2.clsDbOperation
        objParameters = New Collection

        AddParameter_PTX("@intConceptID", System.Data.SqlDbType.Int, mintConceptId, ParameterDirection.Input, 4)
        objDatabase.UDLFile = System.Environment.SystemDirectory & "\DatabasesConnections\" & mstrUdlFileName
        If objDatabase.OpenCx_Tx() Then
            Try
                objDatabase.BeginTrans()
                objDatabase.SPName = "SP_VerifyDiscountConceptOK"
                objDatabase.ResultType = DataBaseCompV2.clsDbOperation.enResultType.rtDataset
                objDatabase.ExecuteSP(objParameters)
                'dsConcept = objDatabase.Dataset.Tables(0).Rows(0).Item("Fecha")
                dsConcept = objDatabase.Dataset
                objParameter = Nothing
                objDatabase.CommmitTrans()
                'If (IsNothing(dsConcept)) Or (dsConcept.Tables(0).Rows.Count > 1) Or (dsConcept.Tables(0).Rows(0).Item("SettlementTypeID") = "D") Then
                '    'If (dsConcept.Tables(0).Rows.Count = 0) Or (dsConcept.Tables(0).Rows.Count > 1) Or (dsConcept.Tables(0).Rows(0).Item("SettlementTypeID") = "D") Then
                '    Return False
                'Else
                '    Return True
                'End If
                Return True
            Catch ex As Exception
                Throw New System.Exception("No se puede realizar la verificación del concepto")
                objDatabase.RollBackTrans()
                Return False
            Finally
                objDatabase.CloseCx_Tx()
                objDatabase = Nothing
            End Try
        End If
    End Function
    Function VerifyDiscountConceptOKForDep(ByVal ConceptId As Integer) As Boolean
        Dim objDatabase As DataBaseCompV2.clsDbOperation
        Dim objParameter As SqlClient.SqlParameter
        Dim dsConcept As DataSet

        If Me.UdlFileName = "" Then
            Throw New System.Exception("Falta establecer la propiedad UdlFileName")
        End If

        objDatabase = New DataBaseCompV2.clsDbOperation
        objParameters = New Collection

        AddParameter_PTX("@intConceptID", System.Data.SqlDbType.Int, ConceptId, ParameterDirection.Input, 4)
        objDatabase.UDLFile = System.Environment.SystemDirectory & "\DatabasesConnections\" & mstrUdlFileName
        If objDatabase.OpenCx_Tx() Then
            Try
                objDatabase.BeginTrans()
                objDatabase.SPName = "SP_VerifyDiscountConceptOK"
                objDatabase.ResultType = DataBaseCompV2.clsDbOperation.enResultType.rtDataset
                objDatabase.ExecuteSP(objParameters)
                dsConcept = objDatabase.Dataset
                objParameter = Nothing
                objDatabase.CommmitTrans()
                If (IsNothing(dsConcept)) Or (dsConcept.Tables(0).Rows.Count > 1) Or (dsConcept.Tables(0).Rows(0).Item("SettlementTypeID") = "D") Then
                    'If (dsConcept.Tables(0).Rows.Count = 0) Or (dsConcept.Tables(0).Rows.Count > 1) Or (dsConcept.Tables(0).Rows(0).Item("SettlementTypeID") = "D") Then
                    Return False
                Else
                    Return True
                End If
            Catch ex As Exception
                Throw New System.Exception("No se puede realizar la verificación del concepto")
                objDatabase.RollBackTrans()
                Return False
            Finally
                objDatabase.CloseCx_Tx()
                objDatabase = Nothing
            End Try
        End If
    End Function

End Class


