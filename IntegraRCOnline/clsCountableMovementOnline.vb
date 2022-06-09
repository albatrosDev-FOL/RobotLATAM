Imports System.Data
Imports System.Data.SqlClient
'Autor:             Manuel Borroto
'Fecha Creacion:    10/03/2004
'Proposito:         Objeto de manejo de la tabla características de cuentas (puc)
'Modificado por:    
'Fecha Modificado:  

Public Class clsCountableMovementOnline


#Region "Variables"

    Private intOfiID As Integer
    Private intOfi1ID As Integer
    Private mintID As Integer
    Private mintCompanyID As Integer
    Private mintAgencyBranchID As Integer
    Private mstrAgencyBranchName As String
    Private mintDocumentID As Integer
    Private mstrDocumentName As String
    Private mstrDocumentNumber As String
    Private mstrDate As String
    Private mintMonth As Integer
    Private mintYear As Integer
    Private mintAccountID As Integer
    Private mstrAccountName As String
    Private mstrAccountClass As String
    Private mstrAccountGroup As String
    Private mstrAccountGreater As String
    Private mstrSubAccount As String
    Private mstrAuxiliarAccount As String
    Private mintThirdPartyID As Integer
    Private mstrThirdPartyDocument As String
    Private mstrThirdPartyName As String
    Private mintCostCenterID As Integer
    Private mstrCostCenterCode As String
    Private mstrCostCenterName As String
    Private mstrMovementType As String
    Private mdecValue As Decimal
    Private mdecBase As Decimal
    Private mstrDetail As String
    Private mblnClosed As Boolean
    Private mintTransactionID As Integer
    Private mstrTransactionCode As String
    Private mstrTransactionName As String
    Private mdatInitialDate As DateTime
    Private mdatfinalDate As DateTime
    Private mintTravelAgency As Integer
    Private mstrTravelAgencyName As String


    Public Enum enResul
        Ok
        Falta_tercero
        Falta_centro_de_costo
        Falta_base
        Cuenta_no_afectable
        Documento_con_fecha_cerrada
        No_existe_la_cuenta
        Debitos_y_créditos_descuadrados
        No_existen_movimientos_para_revisar
    End Enum

    Private oParams As Collection
    Private mudlFile As String
    Private objParameters As Collection
    Private mdsCountableMovement As dsCountableMovementOnline



#End Region

#Region "Propertys"

    Public Property OfiID() As Integer
        Get
            Return intOfiID
        End Get
        Set(ByVal Value As Integer)
            intOfiID = Value
        End Set
    End Property

    Public Property Ofi1ID() As Integer
        Get
            Return intOfi1ID
        End Get
        Set(ByVal Value As Integer)
            intOfi1ID = Value
        End Set
    End Property


    Public Property TravelAgency() As Integer
        Get
            Return mintTravelAgency
        End Get
        Set(ByVal Value As Integer)
            mintTravelAgency = Value
        End Set
    End Property

    Public Property TravelAgencyName() As String
        Get
            Return mstrTravelAgencyName
        End Get
        Set(ByVal Value As String)
            mstrTravelAgencyName = Value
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

    Public Property FinalDate() As DateTime
        Get
            Return mdatfinalDate
        End Get
        Set(ByVal Value As DateTime)
            mdatfinalDate = Value
        End Set
    End Property

    Public Property udlFile() As String
        Get
            Return mudlFile
        End Get
        Set(ByVal Value As String)
            mudlFile = Value
        End Set
    End Property

    Public Property CountableMovement() As dsCountableMovementOnline
        Get
            mdsCountableMovement = New dsCountableMovementOnline
            Return mdsCountableMovement
        End Get
        Set(ByVal Value As dsCountableMovementOnline)
            mdsCountableMovement = Value
        End Set
    End Property


    Public Property TransactionName() As String
        Get
            Return mstrTransactionName
        End Get
        Set(ByVal Value As String)
            mstrTransactionName = Value
        End Set
    End Property
    Public Property TransactionCode() As String
        Get
            Return mstrTransactionCode
        End Get
        Set(ByVal Value As String)
            mstrTransactionCode = Value
        End Set
    End Property

    Public Property CostCenterName() As String
        Get
            Return CostCenterName
        End Get
        Set(ByVal Value As String)
            CostCenterName = Value
        End Set
    End Property

    Public Property CostCenterCode() As String
        Get
            Return mstrCostCenterCode
        End Get
        Set(ByVal Value As String)
            mstrCostCenterCode = Value
        End Set
    End Property

    Public Property ThirdPartyName() As String
        Get
            Return mstrThirdPartyName
        End Get
        Set(ByVal Value As String)
            mstrThirdPartyName = Value
        End Set
    End Property

    Public Property ThirdPartyDocument() As String
        Get
            Return mstrThirdPartyDocument
        End Get
        Set(ByVal Value As String)
            mstrThirdPartyDocument = Value
        End Set
    End Property

    Public Property AccountName() As String
        Get
            Return mstrAccountName
        End Get
        Set(ByVal Value As String)
            mstrAccountName = Value
        End Set
    End Property

    Public Property AccountID() As Integer
        Get
            Return mintAccountID
        End Get
        Set(ByVal Value As Integer)
            mintAccountID = Value
        End Set
    End Property

    Public Property DocumentName() As String
        Get
            Return mstrDocumentName
        End Get
        Set(ByVal Value As String)
            mstrDocumentName = Value
        End Set
    End Property

    Public Property AgencyBranchName() As String
        Get
            Return mstrAgencyBranchName
        End Get
        Set(ByVal Value As String)
            mstrAgencyBranchName = Value
        End Set
    End Property

    Public Property ID() As Integer
        Get
            Return mintID
        End Get
        Set(ByVal value As Integer)
            mintID = value
        End Set
    End Property

    Public Property CompanyID() As Integer
        Get
            Return mintCompanyID
        End Get
        Set(ByVal value As Integer)
            mintCompanyID = value
        End Set
    End Property

    Public Property AgencyBranchID() As Integer
        Get
            Return mintAgencyBranchID
        End Get
        Set(ByVal value As Integer)
            mintAgencyBranchID = value
        End Set
    End Property

    Public Property DocumentID() As Integer
        Get
            Return mintDocumentID
        End Get
        Set(ByVal value As Integer)
            mintDocumentID = value
        End Set
    End Property

    Public Property DocumentNumber() As String
        Get
            Return mstrDocumentNumber
        End Get
        Set(ByVal value As String)
            mstrDocumentNumber = value
        End Set
    End Property

    Public Property pDate() As String
        Get
            Return mstrDate
        End Get
        Set(ByVal value As String)
            mstrDate = value
        End Set
    End Property

    Public Property Month() As Integer
        Get
            Return mintMonth
        End Get
        Set(ByVal value As Integer)
            mintMonth = value
        End Set
    End Property


    Public Property Year() As Integer
        Get
            Return mintYear
        End Get
        Set(ByVal value As Integer)
            mintYear = value
        End Set
    End Property

    Public Property AccountClass() As String
        Get
            Return mstrAccountClass
        End Get
        Set(ByVal value As String)
            mstrAccountClass = value
        End Set
    End Property

    Public Property AccountGroup() As String
        Get
            Return mstrAccountGroup
        End Get
        Set(ByVal value As String)
            mstrAccountGroup = value
        End Set
    End Property

    Public Property AccountGreater() As String
        Get
            Return mstrAccountGreater
        End Get
        Set(ByVal value As String)
            mstrAccountGreater = value
        End Set
    End Property

    Public Property SubAccount() As String
        Get
            Return mstrSubAccount
        End Get
        Set(ByVal value As String)
            mstrSubAccount = value
        End Set
    End Property

    Public Property AuxiliarAccount() As String
        Get
            Return mstrAuxiliarAccount
        End Get
        Set(ByVal value As String)
            mstrAuxiliarAccount = value
        End Set
    End Property

    Public Property ThirdPartyID() As Integer
        Get
            Return mintThirdPartyID
        End Get
        Set(ByVal value As Integer)
            mintThirdPartyID = value
        End Set
    End Property

    Public Property CostCenterID() As Integer
        Get
            Return mintCostCenterID
        End Get
        Set(ByVal value As Integer)
            mintCostCenterID = value
        End Set
    End Property

    Public Property MovementType() As String
        Get
            Return mstrMovementType
        End Get
        Set(ByVal value As String)
            mstrMovementType = value
        End Set
    End Property

    Public Property Value() As Decimal
        Get
            Return mdecValue
        End Get
        Set(ByVal value As Decimal)
            mdecValue = value
        End Set
    End Property

    Public Property Base() As Decimal
        Get
            Return mdecBase
        End Get
        Set(ByVal value As Decimal)
            mdecBase = value
        End Set
    End Property

    Public Property Detail() As String
        Get
            Return mstrDetail
        End Get
        Set(ByVal value As String)
            mstrDetail = value
        End Set
    End Property

    Public Property Closed() As Boolean
        Get
            Return mblnClosed
        End Get
        Set(ByVal value As Boolean)
            mblnClosed = value
        End Set
    End Property

    Public Property TransactionID() As Integer
        Get
            Return mintTransactionID
        End Get
        Set(ByVal value As Integer)
            mintTransactionID = value
        End Set
    End Property

#End Region

#Region "Methods"

    Public Function Load() As Boolean

        'ESTE METODO NO SE ESTA USANDO, EL SP NUNCA FUE HECHO 

        Dim objDatabase As New DataBaseCompV2.clsDbOperation
        Dim dsMovement As DataSet
        Dim objRow As DataRow

        objDatabase.UDLFile = System.Environment.SystemDirectory & "\DatabasesConnections\" & mudlFile

        objDatabase.SPName = "sp_LoadCountableMovement"
        objDatabase.ResultType = DataBaseCompV2.clsDbOperation.enResultType.rtDataset
        objParameters = New Collection

        AddParameter("@intID", DbType.Int32, mintID, ParameterDirection.Input)

        If objDatabase.ExecuteSP(objParameters) Then

            dsMovement = objDatabase.Dataset

        Else

            Throw New System.Exception(objDatabase.ErrorNumber.ToString + _
                " " + objDatabase.ErrorDescription)

        End If


        If Not IsNothing(dsMovement) Then
            If dsMovement.Tables(0).Rows.Count <> 0 Then
                objRow = dsMovement.Tables(0).Rows.Item(0)

                Me.ID = objRow.Item("ID")
                Me.CompanyID = objRow.Item("CompanyID")
                Me.AgencyBranchID = objRow.Item("AgencyBranchID")
                Me.AgencyBranchName = objRow.Item("AgencyBranchName")
                'TravelAgencyBranches (ID y name varchar 50)
                Me.DocumentID = objRow.Item("DocumentID")
                Me.DocumentName = objRow.Item("DocumentName")
                'AccountingDocuments.name varchar 50
                Me.DocumentNumber = objRow.Item("DocumentNumber")
                Me.pDate = objRow.Item("Date")
                Me.Month = objRow.Item("Month")
                Me.Year = objRow.Item("Year")
                Me.AccountID = objRow.Item("AccountID")
                Me.AccountName = objRow.Item("AccountName")
                Me.AccountClass = objRow.Item("AccountClass")
                Me.AccountGroup = objRow.Item("AccountGroup")
                Me.AccountGreater = objRow.Item("AccountGreater")
                Me.SubAccount = objRow.Item("SubAccount")
                Me.AuxiliarAccount = objRow.Item("AuxiliarAccount")
                Me.ThirdPartyID = objRow.Item("ThirdPartyID")
                Me.ThirdPartyDocument = objRow.Item("ThirdPartyDocument")
                Me.ThirdPartyName = objRow.Item("ThirdPartyName")
                'ThirdParties DocumentNumber varchar 50, FirstName+LastName (varchar 50)
                Me.CostCenterID = objRow.Item("CostCenterID")
                Me.CostCenterCode = objRow.Item("CostCenterCode")
                Me.CostCenterName = objRow.Item("CostCenterName")
                'CostCenters code char 10, name varchar 100
                Me.MovementType = objRow.Item("MovementType")
                Me.Value = objRow.Item("Value")
                Me.Base = objRow.Item("Base")
                Me.Detail = objRow.Item("Detail")
                Me.Closed = objRow.Item("Closed")
                Me.TransactionID = objRow.Item("TransactionID")
                Me.TransactionCode = objRow.Item("TransactionCode")
                Me.TransactionName = objRow.Item("TransactionName")
                'transactions code char 10, name varchar 100
                Return True

            Else

                Throw New System.Exception("No existe el movimiento en el sistema")
                Return False

            End If

        Else

            Return False

        End If

        objDatabase = Nothing

    End Function

    Public Function Save() As Boolean

        Dim objDatabase As New DataBaseCompV2.clsDbOperation
        Dim daMovement As SqlClient.SqlDataAdapter
        Dim objCommUpdate As New SqlClient.SqlCommand
        Dim objCommInsert As New SqlClient.SqlCommand
        Dim objCommDelete As New SqlClient.SqlCommand
        Dim param As SqlParameter
        Dim myTrans As SqlTransaction

        objDatabase.UDLFile = _
            System.Environment.SystemDirectory & "\DatabasesConnections\" & mudlFile

        Dim conString As String = objDatabase.ConnectionString()
        Dim con As New SqlConnection(conString)

        daMovement = New SqlClient.SqlDataAdapter

        ' UPDATE

        objCommUpdate.Connection = con
        objCommUpdate.CommandType = CommandType.StoredProcedure
        objCommUpdate.CommandText = "sp_UpdateCountableMovement"

        daMovement.UpdateCommand = objCommUpdate

        daMovement.UpdateCommand.Parameters.Add _
                   ("@intID", System.Data.SqlDbType.Int, 4, "ID")
        daMovement.UpdateCommand.Parameters.Add _
            ("@intCompanyID", System.Data.SqlDbType.Int, 4, "CompanyID")
        daMovement.UpdateCommand.Parameters.Add _
            ("@intAgencyBranchID", System.Data.SqlDbType.Int, 4, "AgencyBranchID")
        daMovement.UpdateCommand.Parameters.Add _
            ("@intDocumentID", System.Data.SqlDbType.Int, 4, "DocumentID")
        daMovement.UpdateCommand.Parameters.Add _
            ("@strDocumentNumber", System.Data.SqlDbType.VarChar, 10, "DocumentNumber")
        daMovement.UpdateCommand.Parameters.Add _
            ("@datDate", System.Data.SqlDbType.DateTime, 8, "Date")
        daMovement.UpdateCommand.Parameters.Add _
            ("@intMonth", System.Data.SqlDbType.Int, 4, "Month")
        daMovement.UpdateCommand.Parameters.Add _
            ("@intYear", System.Data.SqlDbType.Int, 4, "Year")
        daMovement.UpdateCommand.Parameters.Add _
            ("@intAccountID", System.Data.SqlDbType.Int, 4, "AccountID")
        daMovement.UpdateCommand.Parameters.Add _
            ("@strAccountClass", System.Data.SqlDbType.VarChar, 1, "AccountClass")
        daMovement.UpdateCommand.Parameters.Add _
            ("@strAccountGroup", System.Data.SqlDbType.VarChar, 1, "AccountGroup")
        daMovement.UpdateCommand.Parameters.Add _
            ("@strAccountGreater", System.Data.SqlDbType.VarChar, 2, "AccountGreater")
        daMovement.UpdateCommand.Parameters.Add _
            ("@strSubAccount", System.Data.SqlDbType.VarChar, 2, "SubAccount")
        daMovement.UpdateCommand.Parameters.Add _
            ("@strAuxiliarAccount", System.Data.SqlDbType.VarChar, 44, "AuxiliarAccount")
        daMovement.UpdateCommand.Parameters.Add _
            ("@intThirdPartyID", System.Data.SqlDbType.Int, 4, "ThirdPartyID")
        daMovement.UpdateCommand.Parameters.Add _
            ("@intCenterCostID", System.Data.SqlDbType.Int, 4, "CenterCostID")
        daMovement.UpdateCommand.Parameters.Add _
            ("@strMovementType", System.Data.SqlDbType.VarChar, 1, "MovementType")

        ''''''''
        param = New SqlParameter("@decValue", System.Data.SqlDbType.Decimal, 9, "Value")
        param.Precision = 18
        param.Scale = 2
        daMovement.UpdateCommand.Parameters.Add(param)

        param = New SqlParameter("@decBase", System.Data.SqlDbType.Decimal, 9, "Base")
        param.Precision = 18
        param.Scale = 2
        daMovement.UpdateCommand.Parameters.Add(param)
        '''''''''''''''
        'daMovement.UpdateCommand.Parameters.Add _
        '    ("@decValue", System.Data.SqlDbType.Decimal, 9, "Value")
        'daMovement.UpdateCommand.Parameters.Add _
        '    ("@decBase", System.Data.SqlDbType.Decimal, 9, "Base")

        daMovement.UpdateCommand.Parameters.Add _
            ("@strDetail", System.Data.SqlDbType.VarChar, 4000, "Detail")
        daMovement.UpdateCommand.Parameters.Add _
            ("@blnClosed", System.Data.SqlDbType.Bit, 1, "Closed")
        daMovement.UpdateCommand.Parameters.Add _
            ("@intTransactionID", System.Data.SqlDbType.Int, 4, "TransactionID")

        ' FIN UPDATE

        ' INSERT

        objCommInsert.Connection = con
        objCommInsert.CommandType = CommandType.StoredProcedure
        objCommInsert.CommandText = "sp_InsertCountableMovement"

        daMovement.InsertCommand = objCommInsert

        daMovement.InsertCommand.Parameters.Add _
            ("@intCompanyID", System.Data.SqlDbType.Int, 4, "CompanyID")
        daMovement.InsertCommand.Parameters.Add _
            ("@intAgencyBranchID", System.Data.SqlDbType.Int, 4, "AgencyBranchID")
        daMovement.InsertCommand.Parameters.Add _
            ("@intDocumentID", System.Data.SqlDbType.Int, 4, "DocumentID")
        daMovement.InsertCommand.Parameters.Add _
            ("@strDocumentNumber", System.Data.SqlDbType.VarChar, 10, "DocumentNumber")
        daMovement.InsertCommand.Parameters.Add _
            ("@datDate", System.Data.SqlDbType.DateTime, 8, "Date")
        daMovement.InsertCommand.Parameters.Add _
            ("@intMonth", System.Data.SqlDbType.Int, 4, "Month")
        daMovement.InsertCommand.Parameters.Add _
            ("@intYear", System.Data.SqlDbType.Int, 4, "Year")
        daMovement.InsertCommand.Parameters.Add _
            ("@intAccountID", System.Data.SqlDbType.Int, 4, "AccountID")
        daMovement.InsertCommand.Parameters.Add _
            ("@strAccountClass", System.Data.SqlDbType.VarChar, 1, "AccountClass")
        daMovement.InsertCommand.Parameters.Add _
            ("@strAccountGroup", System.Data.SqlDbType.VarChar, 1, "AccountGroup")
        daMovement.InsertCommand.Parameters.Add _
            ("@strAccountGreater", System.Data.SqlDbType.VarChar, 2, "AccountGreater")
        daMovement.InsertCommand.Parameters.Add _
            ("@strSubAccount", System.Data.SqlDbType.VarChar, 2, "SubAccount")
        daMovement.InsertCommand.Parameters.Add _
            ("@strAuxiliarAccount", System.Data.SqlDbType.VarChar, 44, "AuxiliarAccount")
        daMovement.InsertCommand.Parameters.Add _
            ("@intThirdPartyID", System.Data.SqlDbType.Int, 4, "ThirdPartyID")
        daMovement.InsertCommand.Parameters.Add _
            ("@intCenterCostID", System.Data.SqlDbType.Int, 4, "CenterCostID")
        daMovement.InsertCommand.Parameters.Add _
            ("@strMovementType", System.Data.SqlDbType.VarChar, 1, "MovementType")

        ''''''''
        param = New SqlParameter("@decValue", System.Data.SqlDbType.Decimal, 9, "Value")
        param.Precision = 18
        param.Scale = 2
        daMovement.InsertCommand.Parameters.Add(param)

        param = New SqlParameter("@decBase", System.Data.SqlDbType.Decimal, 9, "Base")
        param.Precision = 18
        param.Scale = 2
        daMovement.InsertCommand.Parameters.Add(param)
        ''''
        'daMovement.InsertCommand.Parameters.Add _
        '    ("@decValue", System.Data.SqlDbType.Decimal, 9, "Value")
        'daMovement.InsertCommand.Parameters.Add _
        '    ("@decBase", System.Data.SqlDbType.Decimal, 9, "Base")

        daMovement.InsertCommand.Parameters.Add _
            ("@strDetail", System.Data.SqlDbType.VarChar, 4000, "Detail")
        daMovement.InsertCommand.Parameters.Add _
            ("@blnClosed", System.Data.SqlDbType.Bit, 1, "Closed")
        daMovement.InsertCommand.Parameters.Add _
            ("@intTransactionID", System.Data.SqlDbType.Int, 4, "TransactionID")

        ' FIN UPDATE

        ' DELETE

        objCommDelete.Connection = con
        objCommDelete.CommandType = CommandType.StoredProcedure
        objCommDelete.CommandText = "sp_DeleteCountableMovement"

        daMovement.DeleteCommand = objCommDelete

        daMovement.DeleteCommand.Parameters.Add _
                                 ("@intID", System.Data.SqlDbType.Int, 4, "ID")

        'FIN DELETE

        con.Open()
        myTrans = con.BeginTransaction()

        daMovement.UpdateCommand.Transaction = myTrans
        daMovement.DeleteCommand.Transaction = myTrans
        daMovement.InsertCommand.Transaction = myTrans

        Try

            daMovement.Update(mdsCountableMovement, "CountableMovement")
            myTrans.Commit()
            Return True

        Catch ex As Exception

            myTrans.Rollback()
            MsgBox(ex.Message)
            Return False

        Finally

            con.Close()

        End Try

        daMovement = Nothing
        objDatabase = Nothing


    End Function

    Private Function CreateCParams() As Collection

        oParams = New Collection

        'AddParameter("@Id", System.Data.SqlDbType.Int, 4, "Id")
        AddParameter("@CompanyID", System.Data.SqlDbType.Int, 4, "CompanyID")
        AddParameter("@AgencyBranchID", System.Data.SqlDbType.Int, 4, "AgencyBranchID")
        AddParameter("@DocumentID", System.Data.SqlDbType.Int, 4, "DocumentID")
        AddParameter("@DocumentNumber", System.Data.SqlDbType.VarChar, 10, "DocumentNumber")
        AddParameter("@Date", System.Data.SqlDbType.DateTime, 8, "Date")
        AddParameter("@Month", System.Data.SqlDbType.Int, 4, "Month")
        AddParameter("@Year", System.Data.SqlDbType.Int, 4, "Year")
        AddParameter("@AccountID", System.Data.SqlDbType.Int, 4, "AccountID")
        AddParameter("@AccountClass", System.Data.SqlDbType.VarChar, 1, "AccountClass")
        AddParameter("@AccountGroup", System.Data.SqlDbType.VarChar, 1, "AccountGroup")
        AddParameter("@AccountGreater", System.Data.SqlDbType.VarChar, 2, "AccountGreater")
        AddParameter("@SubAccount", System.Data.SqlDbType.VarChar, 2, "SubAccount")
        AddParameter("@AuxiliarAccount", System.Data.SqlDbType.VarChar, 44, "AuxiliarAccount")
        AddParameter("@ThirdPartyID", System.Data.SqlDbType.Int, 4, "ThirdPartyID")
        AddParameter("@CenterCostID", System.Data.SqlDbType.Int, 4, "CenterCostID")
        AddParameter("@MovementType", System.Data.SqlDbType.VarChar, 1, "MovementType")
        AddParameter("@Value", System.Data.SqlDbType.Decimal, 9, "Value")
        AddParameter("@Base", System.Data.SqlDbType.Decimal, 9, "Base")
        AddParameter("@Detail", System.Data.SqlDbType.VarChar, 4000, "Detail")
        AddParameter("@Closed", System.Data.SqlDbType.Bit, 1, "Closed")
        AddParameter("@TransactionID", System.Data.SqlDbType.Int, 4, "TransactionID")
        Return oParams

    End Function

    Public Function GetAgency()

        Dim objDatabase As New DataBaseCompV2.clsDbOperation

        objDatabase.UDLFile = System.Environment.SystemDirectory & "\DatabasesConnections\" & mudlFile
        objDatabase.SPName = "sp_GetAgency"
        objDatabase.ResultType = DataBaseCompV2.clsDbOperation.enResultType.rtNonQuery
        objParameters = New Collection

        AddParameter("@intTravelAgencyBranchID", DbType.Int32, mintAgencyBranchID, ParameterDirection.Input)
        AddParameter("@intTravelAgencyID", DbType.Int32, 0, ParameterDirection.InputOutput)
        AddParameter("@strTravelAgencyName", DbType.String, "", ParameterDirection.InputOutput)

        If objDatabase.ExecuteSP(objParameters) Then

            Me.mintTravelAgency = objParameters.Item(2).value()
            Me.mstrTravelAgencyName = objParameters.Item(3).value()

        Else

            Throw New System.Exception(objDatabase.ErrorNumber.ToString + _
                " " + objDatabase.ErrorDescription)

        End If

        objDatabase = Nothing

    End Function

    Public Function Validate() As enResul

        Dim intDay As Integer
        Dim intMonth As Integer
        Dim intYear As Integer

        Dim objAccount As New clsAccountsoNLINE
        Dim objDateOfClosing As New clDateOfClosingOnline

        objAccount.UdlFileName = Me.udlFile
        objDateOfClosing.udlFile = Me.udlFile

        ' aqui el getagency ya debe tener el id de la oficina Me.mintAgencyBranchID
        Me.GetAgency()
        objDateOfClosing.CompanyID = Me.mintCompanyID
        objDateOfClosing.Load()
        intDay = objDateOfClosing.Day
        intMonth = objDateOfClosing.Month
        intYear = objDateOfClosing.Year

        If Not IsNothing(mdsCountableMovement) Then

            Dim decDebito, decCredito As Decimal
            Dim MovRow As DataRow

            For Each MovRow In mdsCountableMovement.CountableMovement.Rows

                ' buscamos la cuenta
                objAccount.ID = MovRow.Item("AccountID")
                If objAccount.Load() Then

                    'tercero
                    If objAccount.ThirdParty = True And _
                        MovRow.Item("ThirdPartyID") = 0 Then

                        Return enResul.Falta_tercero

                    End If

                    'centro de costo
                    If objAccount.CostCenter = True And _
                        MovRow.Item("CenterCostID") = 0 Then

                        Return enResul.Falta_centro_de_costo

                    End If

                    'base
                    If objAccount.AccountCharacteristicID > 0 And _
                        MovRow.Item("base") = 0 Then

                        Return enResul.Falta_base
                    End If


                    'no afectable
                    If Not objAccount.Affectable And _
                        objAccount.AccountCharacteristicID = 0 And _
                        Not objAccount.ThirdParty Then

                        Return enResul.Cuenta_no_afectable

                    End If

                    ' fecha cerrada
                    If MovRow.Item("month") <= intMonth And _
                        MovRow.Item("year") < intYear Or _
                        (MovRow.Item("month") = intMonth And _
                        MovRow.Item("year") = intYear And _
                        Microsoft.VisualBasic.DateAndTime.Day(MovRow.Item("date")) <= _
                        intDay) Then

                        Return enResul.Documento_con_fecha_cerrada

                    End If

                Else
                    Throw New System.Exception("No existe la cuenta " + _
                        CType(MovRow.Item("AccountID"), String))

                    Return enResul.No_existe_la_cuenta

                End If

                If MovRow.Item("MovementType") = "D" Then
                    decDebito = +MovRow.Item("Value")
                Else
                    decCredito = +MovRow.Item("Value")
                End If

            Next

            If decDebito <> decCredito Then

                Return enResul.Debitos_y_créditos_descuadrados

            End If

        Else

            Return enResul.No_existen_movimientos_para_revisar

        End If

    End Function

    Public Function Delete() As Boolean

    End Function


    Public Function TraeOfi()

        Dim objDatabase As New DataBaseCompV2.clsDbOperation

        objDatabase.UDLFile = System.Environment.SystemDirectory & "\DatabasesConnections\" & mudlFile
        objDatabase.SPName = "sp_TraeOfi"
        objDatabase.ResultType = DataBaseCompV2.clsDbOperation.enResultType.rtNonQuery
        objParameters = New Collection

        AddParameter("@intID", DbType.Int32, Me.OfiID, ParameterDirection.Input)
        AddParameter("@intOfiID", DbType.Int32, 0, ParameterDirection.InputOutput)

        If objDatabase.ExecuteSP(objParameters) Then

            Me.Ofi1ID = objParameters.Item(2).Value

        Else

            Throw New System.Exception(objDatabase.ErrorNumber.ToString + _
                " " + objDatabase.ErrorDescription)

        End If
        objDatabase = Nothing


    End Function


    Public Function List() As DataSet

        Dim objDatabase As New DataBaseCompV2.clsDbOperation

        objDatabase.UDLFile = System.Environment.SystemDirectory & "\DatabasesConnections\" & mudlFile
        objDatabase.SPName = "sp_ListCountableMovement"
        objDatabase.ResultType = DataBaseCompV2.clsDbOperation.enResultType.rtDataset
        objParameters = New Collection

        AddParameter("@intCompanyID", DbType.Int32, mintCompanyID, ParameterDirection.Input)
        AddParameter("@datInitialDate", DbType.DateTime, mdatInitialDate, ParameterDirection.Input)
        AddParameter("@datFinalDate", DbType.DateTime, mdatfinalDate, ParameterDirection.Input)
        AddParameter("@intTransactionID", DbType.Int32, mintTransactionID, ParameterDirection.Input)
        AddParameter("@intDocumentID", DbType.Int32, mintDocumentID, ParameterDirection.Input)
        AddParameter("@strDocumentNumber", DbType.String, mstrDocumentNumber, ParameterDirection.Input)

        If objDatabase.ExecuteSP(objParameters) Then

            Return objDatabase.Dataset

        Else

            Throw New System.Exception(objDatabase.ErrorNumber.ToString + _
                " " + objDatabase.ErrorDescription)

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


End Class


