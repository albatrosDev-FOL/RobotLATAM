Imports DB_Component_V2
'Autor:             Manuel Borroto
'Fecha Creacion:    11/03/2004
'Proposito:         Objeto para manejo de las fechas de cierre
'Modificado por:    
'Fecha Modificado:  

Public Class clDateOfClosingOnline

#Region "Variables"

    Private mintID As Integer
    Private mintDay As Integer
    Private mintMonth As Integer
    Private mintYear As Integer
    Private mintCompanyID As Integer
    Private mstrTravelAgencyName As String
    Private mstrWhereClause As String
    Private mudlFile As String
    Private objParameters As Collection

#End Region

#Region "Propertys"

    Public Property udlFile() As String
        Get
            Return mudlFile
        End Get
        Set(ByVal Value As String)
            mudlFile = Value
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

    Public Property Day() As Integer
        Get
            Return mintDay
        End Get
        Set(ByVal Value As Integer)
            mintDay = Value
        End Set
    End Property

    Public Property Month() As Integer
        Get
            Return mintMonth
        End Get
        Set(ByVal Value As Integer)
            mintMonth = Value
        End Set
    End Property

    Public Property Year() As Integer
        Get
            Return mintYear
        End Get
        Set(ByVal Value As Integer)
            mintYear = Value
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

    Public Property TravelAgencyName() As String
        Get
            Return mstrTravelAgencyName
        End Get
        Set(ByVal Value As String)
            mstrTravelAgencyName = Value
        End Set
    End Property
#End Region


#Region "Methods"

    Public Function Save(ByVal CreatorUser As String) As Boolean
        ' el save solo hace update, el registro se debe crear al 
        ' crear la compañia, tampoco hay delete
        Dim objDatabase As New DataBaseCompV2.clsDbOperation

        objDatabase.UDLFileWE = System.Environment.SystemDirectory & "\DatabasesConnections\" & mudlFile
        objDatabase.SPName = "sp_SaveDateOfClosing"
        objDatabase.ResultType = DataBaseCompV2.clsDbOperation.enResultType.rtNonQuery
        objParameters = New Collection
        AddParameter("@intID", DbType.Int32, mintID, ParameterDirection.Input)
        AddParameter("@intDay", DbType.Int32, mintDay, ParameterDirection.Input)
        AddParameter("@intMonth", DbType.Int32, mintMonth, ParameterDirection.Input)
        AddParameter("@intYear", DbType.Int32, mintYear, ParameterDirection.Input)

        If objDatabase.ExecuteSP(objParameters) Then
            Return True
        Else
            Throw New System.Exception("Error al modificar fecha de cierre " _
                + objDatabase.ErrorNumber.ToString)
            Return False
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

    Public Function Load() As Boolean
        Dim objDatabase As New DataBaseCompV2.clsDbOperation
        Dim dsDateOfClosing As DataSet
        Dim objRow As DataRow

        objDatabase.UDLFileWE = System.Environment.SystemDirectory & "\DatabasesConnections\" & mudlFile
        objDatabase.SPName = "sp_LoadDateOfClosing"
        objDatabase.ResultType = DataBaseCompV2.clsDbOperation.enResultType.rtDataset
        objParameters = New Collection

        AddParameter("@intCompanyID", DbType.Int32, mintCompanyID, ParameterDirection.Input)

        If objDatabase.ExecuteSP(objParameters) Then
            dsDateOfClosing = objDatabase.Dataset
        Else
            Throw New System.Exception(objDatabase.ErrorNumber.ToString + _
               " " + objDatabase.ErrorDescription)
        End If

        If Not IsNothing(dsDateOfClosing) Then
            If dsDateOfClosing.Tables(0).Rows.Count <> 0 Then
                objRow = dsDateOfClosing.Tables(0).Rows.Item(0)
                Me.ID = objRow.Item("ID")
                Me.CompanyID = objRow.Item("CompanyID")
                Me.Day = objRow.Item("Day")
                Me.Month = objRow.Item("Month")
                Me.Year = objRow.Item("Year")
                Return True
            Else
                Throw New System.Exception("No existe fecha de cierre en el sistema")
                Return False
            End If
        Else
            Return False
        End If

        objDatabase = Nothing

    End Function

#End Region



End Class


