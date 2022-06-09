Imports DB_Component_V2
'Autor:             Manuel Borroto
'Fecha Creacion:    08/03/2004
'Proposito:         Objeto de manejo de la tabla características de grupos de cuentas (puc)
'Modificado por:    Sandra Rincón
'Modificado por:    Elizabeth González 26/11/2004 
'Fecha Modificado:  12/04/2004

Public Class clsAccountsOnline

#Region "Variables"

    Private mintID As Integer

    Private mintTravelAgencyID As Integer
    Private mstrTravelAgencyName As String

    Private mintAccountCharacteristicID As Integer
    Private mstrAccountCharacteristicName As String

    Private mintAlternatingCodeID As Integer
    Private mstrAlternatingCode As String

    Private mintAccountGroupsNameID As Integer
    Private mstrAccountGroupsName As String

    Private mintSubAccountGroupsNameID As Integer
    Private mstrSubAccountGroupsName As String

    Private mstrAccountClass As String
    Private mstrAccountGroup As String
    Private mstrAccountGreater As String
    Private mstrSubAccount As String
    Private mstrAuxiliarAccount As String
    Private mstrAccountCode As String
    Private mstrName As String
    Private mblnAffectable As Boolean
    Private mblnThirdParty As Boolean
    Private mblnCostCenter As Boolean
    Private mstrCountableNature As String
    Private mblnInflationAdjustment As Boolean
    Private mintAdjustmentDebitCountableCount As Integer
    Private mstrAdjustmentDebitCountableCountCode As String
    Private mintAdjustmentCreditCountableCount As Integer
    Private mstrAdjustmentCreditCountableCountCode As String
    Private mblnAccountGastos As Boolean
    Private mblnInactive As Boolean

    Private mstrUdlFileName As String
    Private objParameters As Collection
    'Private objAuditoria As LogAuditoria.clsLog

#End Region

#Region "Properties"
    Public Property ID() As Integer
        Get
            Return mintID
        End Get
        Set(ByVal value As Integer)
            mintID = value
        End Set
    End Property

    Public Property TravelAgencyID() As Integer
        Get
            Return mintTravelAgencyID
        End Get
        Set(ByVal value As Integer)
            mintTravelAgencyID = value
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

    Public Property AccountCharacteristicID() As Integer
        Get
            Return mintAccountCharacteristicID
        End Get
        Set(ByVal value As Integer)
            mintAccountCharacteristicID = value
        End Set
    End Property

    Public Property AccountCharacteristicName() As String
        Get
            Return mstrAccountCharacteristicName
        End Get
        Set(ByVal Value As String)
            mstrAccountCharacteristicName = Value
        End Set
    End Property

    Public Property AlternatingCodeID() As Integer
        Get
            Return mintAlternatingCodeID
        End Get
        Set(ByVal value As Integer)
            mintAlternatingCodeID = value
        End Set
    End Property

    Public Property AlternatingCode() As String
        Get
            Return mstrAlternatingCode
        End Get
        Set(ByVal Value As String)
            mstrAlternatingCode = Value
        End Set
    End Property

    Public Property AccountGroupsNameID() As Integer
        Get
            Return mintAccountGroupsNameID
        End Get
        Set(ByVal value As Integer)
            mintAccountGroupsNameID = value
        End Set
    End Property

    Public Property AccountGroupsName() As String
        Get
            Return mstrAccountGroupsName
        End Get
        Set(ByVal Value As String)
            mstrAccountGroupsName = Value
        End Set
    End Property

    Public Property SubAccountGroupsNameID() As Integer
        Get
            Return mintSubAccountGroupsNameID
        End Get
        Set(ByVal value As Integer)
            mintSubAccountGroupsNameID = value
        End Set
    End Property

    Public Property SubAccountGroupsName() As String
        Get
            Return mstrSubAccountGroupsName
        End Get
        Set(ByVal Value As String)
            mstrSubAccountGroupsName = Value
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

    Public Property AccountCode() As String
        Get
            Return mstrAccountCode
        End Get
        Set(ByVal Value As String)
            mstrAccountCode = Value
        End Set
    End Property

    Public Property Name() As String
        Get
            Return mstrName
        End Get
        Set(ByVal value As String)
            mstrName = value
        End Set
    End Property

    Public Property Affectable() As Boolean
        Get
            Return mblnAffectable
        End Get
        Set(ByVal value As Boolean)
            mblnAffectable = value
        End Set
    End Property

    Public Property ThirdParty() As Boolean
        Get
            Return mblnThirdParty
        End Get
        Set(ByVal value As Boolean)
            mblnThirdParty = value
        End Set
    End Property

    Public Property CostCenter() As Boolean
        Get
            Return mblnCostCenter
        End Get
        Set(ByVal value As Boolean)
            mblnCostCenter = value
        End Set
    End Property

    Public Property CountableNature() As String
        Get
            Return mstrCountableNature
        End Get
        Set(ByVal value As String)
            mstrCountableNature = value
        End Set
    End Property

    Public Property InflationAdjustment() As Boolean
        Get
            Return mblnInflationAdjustment
        End Get
        Set(ByVal value As Boolean)
            mblnInflationAdjustment = value
        End Set
    End Property

    Public Property AdjustmentDebitCountableCount() As String
        Get
            Return mintAdjustmentDebitCountableCount
        End Get
        Set(ByVal value As String)
            mintAdjustmentDebitCountableCount = value
        End Set
    End Property

    Public Property AdjustmentDebitCountableCountCode() As String
        Get
            Return mstrAdjustmentDebitCountableCountCode
        End Get
        Set(ByVal Value As String)
            mstrAdjustmentDebitCountableCountCode = Value
        End Set
    End Property

    Public Property AdjustmentCreditCountableCount() As String
        Get
            Return mintAdjustmentCreditCountableCount
        End Get
        Set(ByVal value As String)
            mintAdjustmentCreditCountableCount = value
        End Set
    End Property

    Public Property AdjustmentCreditCountableCountCode() As String
        Get
            Return mstrAdjustmentCreditCountableCountCode
        End Get
        Set(ByVal Value As String)
            mstrAdjustmentCreditCountableCountCode = Value
        End Set
    End Property

    Public Property AccountGastos() As Boolean
        Get
            Return mblnAccountGastos
        End Get
        Set(ByVal value As Boolean)
            mblnAccountGastos = value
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

    Public Property Inactive() As Boolean
        Get
            Return mblnInactive
        End Get
        Set(ByVal value As Boolean)
            mblnInactive = value
        End Set
    End Property
#End Region

#Region "Methods"

    Public Function Save(ByVal strUsuario As String) As Boolean
        Dim objDatabase As New DataBaseCompV2.clsDbOperation
        Dim objParameter As SqlClient.SqlParameter

        objDatabase.UDLFile = System.Environment.SystemDirectory & "\DatabasesConnections\" & mstrUdlFileName
        objDatabase.SPName = "sp_SaveAccounts"
        objDatabase.ResultType = DataBaseCompV2.clsDbOperation.enResultType.rtNonQuery
        objParameters = New Collection

        AddParameter("@intID", DbType.Int32, mintID, ParameterDirection.Input)
        AddParameter("@intTravelAgencyID", DbType.Int32, mintTravelAgencyID, ParameterDirection.Input)
        AddParameter("@intAccountCharacteristicID", DbType.Int32, mintAccountCharacteristicID, ParameterDirection.Input)
        AddParameter("@intAlternatingCodeID", DbType.Int32, mintAlternatingCodeID, ParameterDirection.Input)
        AddParameter("@intAccountGroupsNameID", DbType.Int32, mintAccountGroupsNameID, ParameterDirection.Input)
        AddParameter("@intSubAccountGroupsNameID", DbType.Int32, mintSubAccountGroupsNameID, ParameterDirection.Input)
        AddParameter("@strAccountClass", DbType.String, mstrAccountClass, ParameterDirection.Input)
        AddParameter("@strAccountGroup", DbType.String, mstrAccountGroup, ParameterDirection.Input)
        AddParameter("@strAccountGreater", DbType.String, mstrAccountGreater, ParameterDirection.Input)
        AddParameter("@strSubAccount", DbType.String, mstrSubAccount, ParameterDirection.Input)
        AddParameter("@strAuxiliarAccount", DbType.String, mstrAuxiliarAccount, ParameterDirection.Input)
        AddParameter("@strName", DbType.String, mstrName, ParameterDirection.Input)
        AddParameter("@blnAffectable", DbType.Boolean, mblnAffectable, ParameterDirection.Input)
        AddParameter("@blnThirdParty", DbType.Boolean, mblnThirdParty, ParameterDirection.Input)
        AddParameter("@blnCostCenter", DbType.Boolean, mblnCostCenter, ParameterDirection.Input)
        AddParameter("@strCountableNature", DbType.String, mstrCountableNature, ParameterDirection.Input)
        AddParameter("@blnInflationAdjustment", DbType.Boolean, mblnInflationAdjustment, ParameterDirection.Input)
        AddParameter("@intAdjustmentDebitCountableCount", DbType.Int32, mintAdjustmentDebitCountableCount, ParameterDirection.Input)
        AddParameter("@intAdjustmentCreditCountableCount", DbType.Int32, mintAdjustmentCreditCountableCount, ParameterDirection.Input)
        AddParameter("@blnAccountGastos", DbType.Boolean, mblnAccountGastos, ParameterDirection.Input)
        AddParameter("@blnInactive", DbType.Boolean, mblnInactive, ParameterDirection.Input)

        AddParameter("@intTransaction", DbType.Int32, "0", ParameterDirection.Output)

        If objDatabase.ExecuteSP(objParameters) = False Then
            Throw New System.Exception(objDatabase.ErrorNumber.ToString + " " + objDatabase.ErrorDescription)
            Return False
        Else
            objParameter = objParameters.Item(objParameters.Count)

            If objParameter.Value = 1 Then
                If mblnInactive Then
                Else
                End If
            Else

            End If
            Return True
        End If
        objDatabase = Nothing
    End Function

    Public Function Delete(ByVal CreatorUser As String) As Boolean
        Dim objDatabase As New DataBaseCompV2.clsDbOperation
        Dim objParameter As SqlClient.SqlParameter

        objDatabase.UDLFile = System.Environment.SystemDirectory & "\DatabasesConnections\" & mstrUdlFileName
        objDatabase.SPName = "sp_DeleteAccounts"
        objDatabase.ResultType = DataBaseCompV2.clsDbOperation.enResultType.rtNonQuery
        objParameters = New Collection

        AddParameter("@intID", DbType.Int32, mintID, ParameterDirection.Input)
        AddParameter("@intError", DbType.Int32, "0", ParameterDirection.InputOutput)

        If objDatabase.ExecuteSP(objParameters) Then
            objParameter = objParameters.Item(objParameters.Count)
            If objParameter.Value = 0 Then
                Return True
            Else
                Throw New System.Exception("Error al eliminar la cuenta ")
                Return False
            End If
        Else
            Throw New System.Exception("Error al eliminar la cuenta, verifique que no tenga movimiento.")
            Return False
        End If
        objDatabase = Nothing
    End Function

    Public Function UpdateAccountGastos() As Boolean
        Dim objDatabase As New DataBaseCompV2.clsDbOperation

        objDatabase.UDLFile = System.Environment.SystemDirectory & "\DatabasesConnections\" & mstrUdlFileName
        objDatabase.SPName = "sp_UpdateAccountGastos"
        objDatabase.ResultType = DataBaseCompV2.clsDbOperation.enResultType.rtNonQuery
        objParameters = New Collection

        AddParameter("@intID", DbType.Int32, mintID, ParameterDirection.Input)
        AddParameter("@blnAccountGastos", DbType.Boolean, mblnAccountGastos, ParameterDirection.Input)

        If objDatabase.ExecuteSP(objParameters) = False Then
            Throw New System.Exception(objDatabase.ErrorNumber.ToString + " " + objDatabase.ErrorDescription)
            Return False
        Else
            Return True
        End If
        objDatabase = Nothing
    End Function


    Public Function UpdateInactiveAccountState() As Boolean
        Dim objDatabase As New DataBaseCompV2.clsDbOperation

        objDatabase.UDLFile = System.Environment.SystemDirectory & "\DatabasesConnections\" & mstrUdlFileName
        objDatabase.SPName = "sp_UpdateInactiveAccountState"
        objDatabase.ResultType = DataBaseCompV2.clsDbOperation.enResultType.rtNonQuery
        objParameters = New Collection

        AddParameter("@intID", DbType.Int32, mintID, ParameterDirection.Input)
        AddParameter("@blnInactiveAccount", DbType.Boolean, mblnInactive, ParameterDirection.Input)

        If objDatabase.ExecuteSP(objParameters) = False Then
            Throw New System.Exception(objDatabase.ErrorNumber.ToString + " " + objDatabase.ErrorDescription)
            Return False
        Else
            Return True
        End If
        objDatabase = Nothing
    End Function

    Public Function ListConceptsBankAccounts() As DataSet
        Dim objDatabase As New DataBaseCompV2.clsDbOperation
        objDatabase.UDLFile = System.Environment.SystemDirectory & "\DatabasesConnections\" & mstrUdlFileName
        objDatabase.SPName = "ListConceptsBankAccountsPerAccount"
        objDatabase.ResultType = DataBaseCompV2.clsDbOperation.enResultType.rtDataset
        objParameters = New Collection

        AddParameter("@AccountId", DbType.Int32, mintID, ParameterDirection.Input)

        If objDatabase.ExecuteSP(objParameters) Then
            Return objDatabase.Dataset
        Else
            Throw New System.Exception(objDatabase.ErrorNumber.ToString + " " + objDatabase.ErrorDescription)
        End If
        objDatabase = Nothing
    End Function

    Public Function List() As DataSet
        Dim objDatabase As New DataBaseCompV2.clsDbOperation
        objDatabase.UDLFile = System.Environment.SystemDirectory & "\DatabasesConnections\" & mstrUdlFileName
        objDatabase.SPName = "sp_ListAccounts"
        objDatabase.ResultType = DataBaseCompV2.clsDbOperation.enResultType.rtDataset
        objParameters = New Collection

        AddParameter("@intTravelAgencyID", DbType.Int32, mintTravelAgencyID, ParameterDirection.Input)
        AddParameter("@strAccountClass", DbType.String, Mid(mstrAccountCode, 1, 1), ParameterDirection.Input)
        AddParameter("@strAccountGroup", DbType.String, Mid(mstrAccountCode, 2, 1), ParameterDirection.Input)
        AddParameter("@strAccountGreater", DbType.String, Mid(mstrAccountCode, 3, 2), ParameterDirection.Input)
        AddParameter("@strSubAccount", DbType.String, Mid(mstrAccountCode, 5, 2), ParameterDirection.Input)
        AddParameter("@strAuxiliarAccount", DbType.String, Mid(mstrAccountCode, 7, 44), ParameterDirection.Input)
        AddParameter("@strName", DbType.String, mstrName, ParameterDirection.Input)

        If objDatabase.ExecuteSP(objParameters) Then
            Return objDatabase.Dataset
        Else
            Throw New System.Exception(objDatabase.ErrorNumber.ToString + _
                " " + objDatabase.ErrorDescription)
        End If
        objDatabase = Nothing
    End Function

    Public Function ListAll() As DataSet
        Dim objDatabase As New DataBaseCompV2.clsDbOperation
        objDatabase.UDLFile = System.Environment.SystemDirectory & "\DatabasesConnections\" & mstrUdlFileName
        objDatabase.SPName = "sp_ListAllAccounts"
        objDatabase.ResultType = DataBaseCompV2.clsDbOperation.enResultType.rtDataset
        objParameters = New Collection

        AddParameter("@intTravelAgencyID", DbType.Int32, mintTravelAgencyID, ParameterDirection.Input)
        AddParameter("@strAccountClass", DbType.String, Mid(mstrAccountCode, 1, 1), ParameterDirection.Input)
        AddParameter("@strAccountGroup", DbType.String, Mid(mstrAccountCode, 2, 1), ParameterDirection.Input)
        AddParameter("@strAccountGreater", DbType.String, Mid(mstrAccountCode, 3, 2), ParameterDirection.Input)
        AddParameter("@strSubAccount", DbType.String, Mid(mstrAccountCode, 5, 2), ParameterDirection.Input)
        AddParameter("@strAuxiliarAccount", DbType.String, Mid(mstrAccountCode, 7, 44), ParameterDirection.Input)
        AddParameter("@strName", DbType.String, mstrName, ParameterDirection.Input)

        If objDatabase.ExecuteSP(objParameters) Then
            Return objDatabase.Dataset
        Else
            Throw New System.Exception(objDatabase.ErrorNumber.ToString + _
                " " + objDatabase.ErrorDescription)
        End If
        objDatabase = Nothing
    End Function

    Public Function ListAffectables() As DataSet
        Dim objDatabase As New DataBaseCompV2.clsDbOperation
        objDatabase.UDLFile = System.Environment.SystemDirectory & "\DatabasesConnections\" & mstrUdlFileName
        objDatabase.SPName = "sp_ListAffectablesAccounts"
        objDatabase.ResultType = DataBaseCompV2.clsDbOperation.enResultType.rtDataset
        objParameters = New Collection

        AddParameter("@intTravelAgencyID", DbType.Int32, mintTravelAgencyID, ParameterDirection.Input)
        AddParameter("@strAccountClass", DbType.String, Mid(mstrAccountCode, 1, 1), ParameterDirection.Input)
        AddParameter("@strAccountGroup", DbType.String, Mid(mstrAccountCode, 2, 1), ParameterDirection.Input)
        AddParameter("@strAccountGreater", DbType.String, Mid(mstrAccountCode, 3, 2), ParameterDirection.Input)
        AddParameter("@strSubAccount", DbType.String, Mid(mstrAccountCode, 5, 2), ParameterDirection.Input)
        AddParameter("@strAuxiliarAccount", DbType.String, Mid(mstrAccountCode, 7, 44), ParameterDirection.Input)
        AddParameter("@strName", DbType.String, mstrName, ParameterDirection.Input)

        If objDatabase.ExecuteSP(objParameters) Then
            Return objDatabase.Dataset
        Else
            Throw New System.Exception(objDatabase.ErrorNumber.ToString + _
                " " + objDatabase.ErrorDescription)
        End If
        objDatabase = Nothing
    End Function

    Public Function LoadInactive() As Boolean

        Dim objDatabase As New DataBaseCompV2.clsDbOperation
        Dim dsAccount As DataSet
        Dim objRow As DataRow

        objDatabase.UDLFile = System.Environment.SystemDirectory & "\DatabasesConnections\" & mstrUdlFileName
        objDatabase.SPName = "sp_LoadAccountInactive"
        objDatabase.ResultType = DataBaseCompV2.clsDbOperation.enResultType.rtDataset
        objParameters = New Collection

        AddParameter("@intID", DbType.Int32, mintID, ParameterDirection.Input)
        AddParameter("@strAccountClass", DbType.String, Mid(mstrAccountCode, 1, 1), ParameterDirection.Input)
        AddParameter("@strAccountGroup", DbType.String, Mid(mstrAccountCode, 2, 1), ParameterDirection.Input)
        AddParameter("@strAccountGreater", DbType.String, Mid(mstrAccountCode, 3, 2), ParameterDirection.Input)
        AddParameter("@strSubAccount", DbType.String, Mid(mstrAccountCode, 5, 2), ParameterDirection.Input)
        AddParameter("@strAuxiliarAccount", DbType.String, Mid(mstrAccountCode, 7, 44), ParameterDirection.Input)


        If objDatabase.ExecuteSP(objParameters) Then
            dsAccount = objDatabase.Dataset
        Else
            Throw New System.Exception(objDatabase.ErrorNumber.ToString + _
                " " + objDatabase.ErrorDescription)
        End If

        If Not IsNothing(dsAccount) Then
            If dsAccount.Tables(0).Rows.Count <> 0 Then
                objRow = dsAccount.Tables(0).Rows.Item(0)

                Me.ID = objRow.Item("ID")

                If Not IsDBNull(objRow.Item("TravelAgencyID")) Then
                    Me.TravelAgencyID = objRow.Item("TravelAgencyID")
                End If

                If Not IsDBNull(objRow.Item("AccountCharacteristicID")) Then
                    Me.AccountCharacteristicID = objRow.Item("AccountCharacteristicID")
                End If

                If Not IsDBNull(objRow.Item("AccountCharacteristicName")) Then
                    Me.AccountCharacteristicName = objRow.Item("AccountCharacteristicName")
                End If

                If Not IsDBNull(objRow.Item("AlternatingCodeID")) Then
                    Me.AlternatingCodeID = objRow.Item("AlternatingCodeID")
                End If

                If Not IsDBNull(objRow.Item("AlternatingCode")) Then
                    Me.AlternatingCode = objRow.Item("AlternatingCode")
                End If

                If Not IsDBNull(objRow.Item("AccountGroupsNameID")) Then
                    Me.AccountGroupsNameID = objRow.Item("AccountGroupsNameID")
                End If

                If Not IsDBNull(objRow.Item("AccountGroupsName")) Then
                    Me.AccountGroupsName = objRow.Item("AccountGroupsName")
                End If

                If Not IsDBNull(objRow.Item("SubAccountGroupsNameID")) Then
                    Me.SubAccountGroupsNameID = objRow.Item("SubAccountGroupsNameID")
                End If

                If Not IsDBNull(objRow.Item("SubAccountGroupsName")) Then
                    Me.SubAccountGroupsName = objRow.Item("SubAccountGroupsName")
                End If

                If Not IsDBNull(objRow.Item("AccountClass")) Then
                    Me.AccountClass = objRow.Item("AccountClass")
                End If

                If Not IsDBNull(objRow.Item("AccountGroup")) Then
                    Me.AccountGroup = objRow.Item("AccountGroup")
                End If

                If Not IsDBNull(objRow.Item("AccountGreater")) Then
                    Me.AccountGreater = objRow.Item("AccountGreater")
                End If

                If Not IsDBNull(objRow.Item("SubAccount")) Then
                    Me.SubAccount = objRow.Item("SubAccount")
                End If

                If Not IsDBNull(objRow.Item("AuxiliarAccount")) Then
                    Me.AuxiliarAccount = objRow.Item("AuxiliarAccount")
                End If

                If Not IsDBNull(objRow.Item("AccountCode")) Then
                    Me.AccountCode = objRow.Item("AccountCode")
                End If

                If Not IsDBNull(objRow.Item("Name")) Then
                    Me.Name = objRow.Item("Name")
                End If

                If Not IsDBNull(objRow.Item("Affectable")) Then
                    Me.Affectable = objRow.Item("Affectable")
                End If

                If Not IsDBNull(objRow.Item("ThirdParty")) Then
                    Me.ThirdParty = objRow.Item("ThirdParty")
                End If

                If Not IsDBNull(objRow.Item("CostCenter")) Then
                    Me.CostCenter = objRow.Item("CostCenter")
                End If

                If Not IsDBNull(objRow.Item("CountableNature")) Then
                    Me.CountableNature = objRow.Item("CountableNature")
                End If

                If Not IsDBNull(objRow.Item("InflationAdjustment")) Then
                    Me.InflationAdjustment = objRow.Item("InflationAdjustment")
                End If

                If Not IsDBNull(objRow.Item("AdjustmentDebitCountableCount")) Then
                    Me.AdjustmentDebitCountableCount = objRow.Item("AdjustmentDebitCountableCount")
                End If

                If Not IsDBNull(objRow.Item("AdjustmentDebitCountableCountCode")) Then
                    Me.AdjustmentDebitCountableCountCode = objRow.Item("AdjustmentDebitCountableCountCode")
                End If

                If Not IsDBNull(objRow.Item("AdjustmentCreditCountableCount")) Then
                    Me.AdjustmentCreditCountableCount = objRow.Item("AdjustmentCreditCountableCount")
                End If

                If Not IsDBNull(objRow.Item("AdjustmentCreditCountableCountCode")) Then
                    Me.AdjustmentCreditCountableCountCode = objRow.Item("AdjustmentCreditCountableCountCode")
                End If

                If Not IsDBNull(objRow.Item("AccountGasto")) Then
                    Me.AccountGastos = objRow.Item("AccountGasto")
                End If

                If Not IsDBNull(objRow.Item("Inactive")) Then
                    Me.Inactive = objRow.Item("Inactive")
                End If

                Return True
            End If
        Else
            Return False
        End If
        objDatabase = Nothing

    End Function


    Public Function Load() As Boolean
        Dim objDatabase As New DataBaseCompV2.clsDbOperation
        Dim dsAccount As DataSet
        Dim objRow As DataRow

        objDatabase.UDLFile = System.Environment.SystemDirectory & "\DatabasesConnections\" & mstrUdlFileName
        objDatabase.SPName = "sp_LoadAccount"
        objDatabase.ResultType = DataBaseCompV2.clsDbOperation.enResultType.rtDataset
        objParameters = New Collection

        AddParameter("@intID", DbType.Int32, mintID, ParameterDirection.Input)
        AddParameter("@strAccountClass", DbType.String, Mid(mstrAccountCode, 1, 1), ParameterDirection.Input)
        AddParameter("@strAccountGroup", DbType.String, Mid(mstrAccountCode, 2, 1), ParameterDirection.Input)
        AddParameter("@strAccountGreater", DbType.String, Mid(mstrAccountCode, 3, 2), ParameterDirection.Input)
        AddParameter("@strSubAccount", DbType.String, Mid(mstrAccountCode, 5, 2), ParameterDirection.Input)
        AddParameter("@strAuxiliarAccount", DbType.String, Mid(mstrAccountCode, 7, 44), ParameterDirection.Input)


        If objDatabase.ExecuteSP(objParameters) Then
            dsAccount = objDatabase.Dataset
        Else
            Throw New System.Exception(objDatabase.ErrorNumber.ToString + _
                " " + objDatabase.ErrorDescription)
        End If

        If Not IsNothing(dsAccount) Then
            If dsAccount.Tables(0).Rows.Count <> 0 Then
                objRow = dsAccount.Tables(0).Rows.Item(0)

                Me.ID = objRow.Item("ID")

                If Not IsDBNull(objRow.Item("TravelAgencyID")) Then
                    Me.TravelAgencyID = objRow.Item("TravelAgencyID")
                End If

                If Not IsDBNull(objRow.Item("AccountCharacteristicID")) Then
                    Me.AccountCharacteristicID = objRow.Item("AccountCharacteristicID")
                End If

                If Not IsDBNull(objRow.Item("AccountCharacteristicName")) Then
                    Me.AccountCharacteristicName = objRow.Item("AccountCharacteristicName")
                End If

                If Not IsDBNull(objRow.Item("AlternatingCodeID")) Then
                    Me.AlternatingCodeID = objRow.Item("AlternatingCodeID")
                End If

                If Not IsDBNull(objRow.Item("AlternatingCode")) Then
                    Me.AlternatingCode = objRow.Item("AlternatingCode")
                End If

                If Not IsDBNull(objRow.Item("AccountGroupsNameID")) Then
                    Me.AccountGroupsNameID = objRow.Item("AccountGroupsNameID")
                End If

                If Not IsDBNull(objRow.Item("AccountGroupsName")) Then
                    Me.AccountGroupsName = objRow.Item("AccountGroupsName")
                End If

                If Not IsDBNull(objRow.Item("SubAccountGroupsNameID")) Then
                    Me.SubAccountGroupsNameID = objRow.Item("SubAccountGroupsNameID")
                End If

                If Not IsDBNull(objRow.Item("SubAccountGroupsName")) Then
                    Me.SubAccountGroupsName = objRow.Item("SubAccountGroupsName")
                End If

                If Not IsDBNull(objRow.Item("AccountClass")) Then
                    Me.AccountClass = objRow.Item("AccountClass")
                End If

                If Not IsDBNull(objRow.Item("AccountGroup")) Then
                    Me.AccountGroup = objRow.Item("AccountGroup")
                End If

                If Not IsDBNull(objRow.Item("AccountGreater")) Then
                    Me.AccountGreater = objRow.Item("AccountGreater")
                End If

                If Not IsDBNull(objRow.Item("SubAccount")) Then
                    Me.SubAccount = objRow.Item("SubAccount")
                End If

                If Not IsDBNull(objRow.Item("AuxiliarAccount")) Then
                    Me.AuxiliarAccount = objRow.Item("AuxiliarAccount")
                End If

                If Not IsDBNull(objRow.Item("AccountCode")) Then
                    Me.AccountCode = objRow.Item("AccountCode")
                End If

                If Not IsDBNull(objRow.Item("Name")) Then
                    Me.Name = objRow.Item("Name")
                End If

                If Not IsDBNull(objRow.Item("Affectable")) Then
                    Me.Affectable = objRow.Item("Affectable")
                End If

                If Not IsDBNull(objRow.Item("ThirdParty")) Then
                    Me.ThirdParty = objRow.Item("ThirdParty")
                End If

                If Not IsDBNull(objRow.Item("CostCenter")) Then
                    Me.CostCenter = objRow.Item("CostCenter")
                End If

                If Not IsDBNull(objRow.Item("CountableNature")) Then
                    Me.CountableNature = objRow.Item("CountableNature")
                End If

                If Not IsDBNull(objRow.Item("InflationAdjustment")) Then
                    Me.InflationAdjustment = objRow.Item("InflationAdjustment")
                End If

                If Not IsDBNull(objRow.Item("AdjustmentDebitCountableCount")) Then
                    Me.AdjustmentDebitCountableCount = objRow.Item("AdjustmentDebitCountableCount")
                End If

                If Not IsDBNull(objRow.Item("AdjustmentDebitCountableCountCode")) Then
                    Me.AdjustmentDebitCountableCountCode = objRow.Item("AdjustmentDebitCountableCountCode")
                End If

                If Not IsDBNull(objRow.Item("AdjustmentCreditCountableCount")) Then
                    Me.AdjustmentCreditCountableCount = objRow.Item("AdjustmentCreditCountableCount")
                End If

                If Not IsDBNull(objRow.Item("AdjustmentCreditCountableCountCode")) Then
                    Me.AdjustmentCreditCountableCountCode = objRow.Item("AdjustmentCreditCountableCountCode")
                End If

                If Not IsDBNull(objRow.Item("AccountGasto")) Then
                    Me.AccountGastos = objRow.Item("AccountGasto")
                End If

                If Not IsDBNull(objRow.Item("Inactive")) Then
                    Me.Inactive = objRow.Item("Inactive")
                End If

                Return True
            End If
        Else
            Return False
        End If
        objDatabase = Nothing
    End Function

    Public Function LoadAccountSupplier() As Boolean
        Dim objDatabase As New DataBaseCompV2.clsDbOperation
        Dim dsAccount As DataSet
        Dim objRow As DataRow

        objDatabase.UDLFile = System.Environment.SystemDirectory & "\DatabasesConnections\" & mstrUdlFileName
        objDatabase.SPName = "sp_LoadAccountSupplier"
        objDatabase.ResultType = DataBaseCompV2.clsDbOperation.enResultType.rtDataset
        objParameters = New Collection

        AddParameter("@intID", DbType.Int32, mintID, ParameterDirection.Input)

        If objDatabase.ExecuteSP(objParameters) Then
            dsAccount = objDatabase.Dataset
        Else
            Throw New System.Exception(objDatabase.ErrorNumber.ToString + " " + objDatabase.ErrorDescription)
        End If

        If Not IsNothing(dsAccount) Then
            If dsAccount.Tables(0).Rows.Count <> 0 Then
                objRow = dsAccount.Tables(0).Rows.Item(0)
                Me.ID = objRow.Item("AccountID")

                Return True
            End If
        Else
            Return False
        End If
        objDatabase = Nothing
    End Function

    Public Function Delete() As Integer
        Dim objDatabase As New DataBaseCompV2.clsDbOperation
        Dim objParameter As SqlClient.SqlParameter

        objDatabase.UDLFile = System.Environment.SystemDirectory & "\DatabasesConnections\" & mstrUdlFileName
        objDatabase.SPName = "sp_DeleteAccount"
        objDatabase.ResultType = DataBaseCompV2.clsDbOperation.enResultType.rtNonQuery
        objParameters = New Collection

        AddParameter("@intID", DbType.Int32, mintID, ParameterDirection.Input)
        AddParameter("@intError", DbType.Int32, 0, ParameterDirection.Output)

        If objDatabase.ExecuteSP(objParameters) Then
            objParameter = objParameters.Item(objParameters.Count)

            Return objParameter.Value
        Else
            Throw New System.Exception(objDatabase.ErrorNumber.ToString + Space(2) + objDatabase.ErrorDescription)

            Return objDatabase.ErrorNumber
        End If
        objDatabase = Nothing
    End Function

    Public Function ValidateExistAccountMovement() As Boolean
        Dim objDatabase As New DataBaseCompV2.clsDbOperation
        Dim dsAccount As DataSet

        objDatabase.UDLFile = System.Environment.SystemDirectory & "\DatabasesConnections\" & mstrUdlFileName
        objDatabase.SPName = "sp_VerifyAccountMovement"
        objDatabase.ResultType = DataBaseCompV2.clsDbOperation.enResultType.rtDataset
        objParameters = New Collection

        AddParameter("@strAccountClass", DbType.String, mstrAccountClass, ParameterDirection.Input)
        AddParameter("@strAccountGroup", DbType.String, mstrAccountGroup, ParameterDirection.Input)
        AddParameter("@strAccountGreater", DbType.String, mstrAccountGreater, ParameterDirection.Input)
        AddParameter("@strSubAccount", DbType.String, mstrSubAccount, ParameterDirection.Input)
        AddParameter("@strAuxiliarAccount", DbType.String, mstrAuxiliarAccount, ParameterDirection.Input)
        AddParameter("@intTravelAgencyID", DbType.Int32, mintTravelAgencyID, ParameterDirection.Input)

        If objDatabase.ExecuteSP(objParameters) Then
            dsAccount = objDatabase.Dataset
        Else
            Throw New System.Exception(objDatabase.ErrorNumber.ToString + " " + objDatabase.ErrorDescription)
        End If

        If Not IsNothing(dsAccount) Then
            If dsAccount.Tables(0).Rows.Count > 0 Then
                If dsAccount.Tables(0).Rows(0).Item(0) > 0 Then
                    Return True
                Else
                    Return False
                End If
            Else
                Return False
            End If
        Else
            Return False
        End If
        objDatabase = Nothing
    End Function

    Public Function ValidateExistAccountSinInactivo() As Boolean

        Dim objDatabase As New DataBaseCompV2.clsDbOperation
        Dim dsAccount As DataSet

        objDatabase.UDLFile = System.Environment.SystemDirectory & "\DatabasesConnections\" & mstrUdlFileName
        objDatabase.SPName = "sp_ExistAccountSinActive"
        objDatabase.ResultType = DataBaseCompV2.clsDbOperation.enResultType.rtDataset
        objParameters = New Collection

        AddParameter("@strAccountClass", DbType.String, mstrAccountClass, ParameterDirection.Input)
        AddParameter("@strAccountGroup", DbType.String, mstrAccountGroup, ParameterDirection.Input)
        AddParameter("@strAccountGreater", DbType.String, mstrAccountGreater, ParameterDirection.Input)
        AddParameter("@strSubAccount", DbType.String, mstrSubAccount, ParameterDirection.Input)
        AddParameter("@strAuxiliarAccount", DbType.String, mstrAuxiliarAccount, ParameterDirection.Input)
        AddParameter("@intTravelAgencyID", DbType.Int32, mintTravelAgencyID, ParameterDirection.Input)

        If objDatabase.ExecuteSP(objParameters) Then
            dsAccount = objDatabase.Dataset
        Else
            Throw New System.Exception(objDatabase.ErrorNumber.ToString + _
                " " + objDatabase.ErrorDescription)
        End If

        If Not IsNothing(dsAccount) Then
            If dsAccount.Tables(0).Rows.Count > 0 Then
                Return True
            Else
                Return False
            End If
        Else
            Return False
        End If
        objDatabase = Nothing

    End Function

    Public Function ValidateExistAccount() As Boolean
        Dim objDatabase As New DataBaseCompV2.clsDbOperation
        Dim dsAccount As DataSet

        objDatabase.UDLFile = System.Environment.SystemDirectory & "\DatabasesConnections\" & mstrUdlFileName
        objDatabase.SPName = "sp_ExistAccount"
        objDatabase.ResultType = DataBaseCompV2.clsDbOperation.enResultType.rtDataset
        objParameters = New Collection

        AddParameter("@strAccountClass", DbType.String, mstrAccountClass, ParameterDirection.Input)
        AddParameter("@strAccountGroup", DbType.String, mstrAccountGroup, ParameterDirection.Input)
        AddParameter("@strAccountGreater", DbType.String, mstrAccountGreater, ParameterDirection.Input)
        AddParameter("@strSubAccount", DbType.String, mstrSubAccount, ParameterDirection.Input)
        AddParameter("@strAuxiliarAccount", DbType.String, mstrAuxiliarAccount, ParameterDirection.Input)
        AddParameter("@intTravelAgencyID", DbType.Int32, mintTravelAgencyID, ParameterDirection.Input)

        If objDatabase.ExecuteSP(objParameters) Then
            dsAccount = objDatabase.Dataset
        Else
            Throw New System.Exception(objDatabase.ErrorNumber.ToString + _
                " " + objDatabase.ErrorDescription)
        End If

        If Not IsNothing(dsAccount) Then
            If dsAccount.Tables(0).Rows.Count > 0 Then
                Return True
            Else
                Return False
            End If
        Else
            Return False
        End If
        objDatabase = Nothing
    End Function

    Private Sub AddParameter(ByVal Name As String, ByVal Type As DbType, ByVal Value As String, ByVal Direction As Data.ParameterDirection)
        Dim oParam As New SqlClient.SqlParameter

        oParam.ParameterName = Name
        oParam.DbType = Type
        oParam.Value = Value
        oParam.Direction = Direction
        objParameters.Add(oParam)
    End Sub
#End Region

End Class


