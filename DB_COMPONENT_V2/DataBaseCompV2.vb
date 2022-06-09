Imports System.Data
Imports System.Configuration

'Imports System.Reflection

Namespace DataBaseCompV2
    Public Interface IConnection
        Property UDLFile() As String
        Property UDLFileWE() As String
        Property ConnectionString() As String
        ReadOnly Property Provider() As String
        ReadOnly Property IsOpen() As Boolean
        ReadOnly Property User() As String
        ReadOnly Property Password() As String
        ReadOnly Property ServerName() As String
        ReadOnly Property DBName() As String
        ReadOnly Property Connection() As Object
        ReadOnly Property ErrorNumber() As Integer
        ReadOnly Property ErrorDescription() As String
        Function Open() As Boolean
        Function Close() As Boolean
    End Interface
    Public Interface IOperation
        Property ResultType() As clsDbOperation.enResultType
        ReadOnly Property Dataset() As DataSet
        ReadOnly Property RowsAffected() As Integer
        ReadOnly Property SqlDataReader() As SqlClient.SqlDataReader
        ReadOnly Property OleDbDataReader() As OleDb.OleDbDataReader
        ReadOnly Property Xmlreader() As Xml.XmlReader
        Property ConnectionString() As String
        Property UDLFile() As String
        Property UDLFileWE() As String
        Property SPName() As String
        ReadOnly Property ErrorNumber() As Integer
        ReadOnly Property ErrorDescription() As String
        Function ExecuteSP(Optional ByRef Parameters As Collection = Nothing) As Boolean
        Function ExecuteSPT(Optional ByRef Parameters As Collection = Nothing, Optional ByVal intStar As Integer = 0) As Boolean
    End Interface
    Public Class clsConnection
        Implements IConnection
        'Autor:             Ing. OSCAR JAVIER HERNANDEZ
        'Fecha Creacion:    30/12/2003
        'Proposito:         Objeto de conexion a Base de datos
        'Modificado por:    
        'Fecha Modificado:
#Region "Variables"
        Private mStrUDLFile As String
        Private mStrConnectionString As String
        Private mStrProvider As String
        Private mBlnIsOpen As Boolean
        Private mStrUser As String
        Private mStrPassword As String
        Private mStrServerName As String
        Private mStrDBName As String
        Private mIntTimeOut As Integer
        Private mCnSQLConnection As SqlClient.SqlConnection
        Private mCnOleConnection As OleDb.OleDbConnection
        Private mStrErrorDescription As String
        Private mIntErrorNumber As Integer
#End Region

#Region "Properties"
        Public Property UDLFile() As String Implements IConnection.UDLFile
            Get
                UDLFile = mStrUDLFile
            End Get
            Set(ByVal NewUDLFile As String)
                mStrUDLFile = NewUDLFile
                'Call CreateCnString()
                'CJaramillo 18/01/2019 - Se asignan las cadenas sin encriptar
                Call CreateCnStringWEncryp()
            End Set
        End Property
        Public Property UDLFileWE() As String Implements IConnection.UDLFileWE
            Get
                UDLFile = mStrUDLFile
            End Get
            Set(ByVal NewUDLFile As String)
                mStrUDLFile = NewUDLFile
                Call CreateCnStringWEncryp()
            End Set
        End Property
        Public Property ConnectionString() As String Implements IConnection.ConnectionString
            Get
                ConnectionString = mStrConnectionString
            End Get
            Set(ByVal NewString As String)
                mStrConnectionString = NewString
                Call AssignProperties()

            End Set
        End Property
        Public ReadOnly Property Provider() As String Implements IConnection.Provider
            Get
                Provider = mStrProvider
            End Get
        End Property
        Public ReadOnly Property IsOpen() As Boolean Implements IConnection.IsOpen
            Get
                IsOpen = mBlnIsOpen
            End Get
        End Property
        Public ReadOnly Property User() As String Implements IConnection.User
            Get
                User = mStrUser
            End Get
        End Property
        Public ReadOnly Property Password() As String Implements IConnection.Password
            Get
                Password = mStrPassword
            End Get
        End Property
        Public ReadOnly Property ServerName() As String Implements IConnection.ServerName
            Get
                ServerName = mStrServerName
            End Get
        End Property
        Public ReadOnly Property DBName() As String Implements IConnection.DBName
            Get
                DBName = mStrDBName
            End Get
        End Property
        Friend ReadOnly Property Connection() As Object Implements IConnection.Connection
            Get
                If mStrProvider = "SQL" Or mStrProvider = "SQLOLEDB.1" Then
                    Return mCnSQLConnection

                Else
                    Return mCnOleConnection
                End If


            End Get

        End Property
        Public ReadOnly Property ErrorNumber() As Integer Implements IConnection.ErrorNumber
            Get
                ErrorNumber = mIntErrorNumber
            End Get
        End Property
        Public ReadOnly Property ErrorDescription() As String Implements IConnection.ErrorDescription
            Get
                ErrorDescription = mStrErrorDescription
            End Get
        End Property

#End Region
#Region "Methods"
        Public Function Open() As Boolean Implements IConnection.Open
            Try
                If mStrProvider = "SQL" Or mStrProvider = "SQLOLEDB.1" Then
                    mCnSQLConnection.Open()
                Else
                    mCnOleConnection.Open()
                End If
                Open = True
                mBlnIsOpen = True
            Catch Ex As Exception
                Open = False
                mStrErrorDescription = Ex.Message
                mIntErrorNumber = Err.Number
                Err.Clear()
            End Try
        End Function

        Public Function Close() As Boolean Implements IConnection.Close
            Try
                If mStrProvider = "SQL" Or mStrProvider = "SQLOLEDB.1" Then
                    If Not IsNothing(mCnSQLConnection) Then
                        If mCnSQLConnection.State = ConnectionState.Open Then
                            mCnSQLConnection.Close()
                        End If
                    End If
                Else
                    If Not IsNothing(mCnOleConnection) Then
                        If mCnOleConnection.State = ConnectionState.Open Then
                            mCnOleConnection.Close()
                        End If
                    End If
                End If
            Catch ex As System.InvalidOperationException

            End Try

        End Function

        Private Function CreateCnString() As Boolean

            'Dim objStreamReader As System.IO.StreamReader

            'If System.IO.File.Exists(mStrUDLFile) = True Then
            '    objStreamReader = New System.IO.StreamReader(mStrUDLFile)
            'Me.ConnectionString = objStreamReader.ReadToEnd
            'objStreamReader.Close()
            'CreateCnString = True
            'Else
            'Return False
            'End If

            'Dim assembly As Reflection.Assembly = Reflection.Assembly.GetExecutingAssembly
            'Dim path As String = assembly.Location
            'Dim config As Configuration = ConfigurationManager.OpenExeConfiguration(path)
            ConfigurationManager.RefreshSection("appSettings")
            Dim objEncriop As New Integra_Base.Integra_Base.Encriptar

            If System.Configuration.ConfigurationManager.AppSettings("Isto").ToString() = "1" Then
                If mStrUDLFile.EndsWith("BackOffice.udl") Then
                    Me.ConnectionString = objEncriop.DesEncriptarCadena(System.Configuration.ConfigurationManager.AppSettings("ConexBOSH").ToString())
                ElseIf mStrUDLFile.EndsWith("AutConnection.udl") Then
                    Me.ConnectionString = objEncriop.DesEncriptarCadena(System.Configuration.ConfigurationManager.AppSettings("ConexAutH").ToString())
                ElseIf mStrUDLFile.EndsWith("AmadeusbookingDataMart.udl") Then
                    Me.ConnectionString = System.Configuration.ConfigurationManager.AppSettings("ConexABDM").ToString()
                End If
            Else
                If mStrUDLFile.EndsWith("BackOffice.udl") Then
                    Me.ConnectionString = objEncriop.DesEncriptarCadena(System.Configuration.ConfigurationManager.AppSettings("ConexBOS").ToString())
                ElseIf mStrUDLFile.EndsWith("AutConnection.udl") Then
                    Me.ConnectionString = objEncriop.DesEncriptarCadena(System.Configuration.ConfigurationManager.AppSettings("ConexAut").ToString())
                ElseIf mStrUDLFile.EndsWith("AmadeusbookingDataMart.udl") Then
                    Me.ConnectionString = System.Configuration.ConfigurationManager.AppSettings("ConexABDM").ToString()
                End If
            End If



            CreateCnString = True
        End Function
        Private Function CreateCnStringWEncryp() As Boolean

            'Dim objStreamReader As System.IO.StreamReader

            'If System.IO.File.Exists(mStrUDLFile) = True Then
            '    objStreamReader = New System.IO.StreamReader(mStrUDLFile)
            'Me.ConnectionString = objStreamReader.ReadToEnd
            'objStreamReader.Close()
            'CreateCnString = True
            'Else
            'Return False
            'End If

            If mStrUDLFile.EndsWith("BackOffice.udl") Then
                Me.ConnectionString = System.Configuration.ConfigurationManager.ConnectionStrings("dbDocAut").ToString()
                'MsgBox(Me.ConnectionString)
            End If
            CreateCnStringWEncryp = True
        End Function

        Private Sub AssignProperties()
            Dim intPositionTemp As Integer
            Dim strCnStringTemp As String
            On Error GoTo AssERR
            If mStrConnectionString <> "" Then
                'set Provider Property
                mStrProvider = FindValue(mStrConnectionString, "Provider=")

                If mStrProvider = "SQL" Then
                    mCnSQLConnection.ConnectionString = mStrConnectionString
                Else
                    If mStrProvider = "SQLOLEDB.1" Then
                        mStrConnectionString = Mid(mStrConnectionString, InStr(mStrConnectionString, "SQLOLEDB.1") + 11)
                        mCnSQLConnection.ConnectionString = mStrConnectionString
                    Else
                        mCnOleConnection.ConnectionString = mStrConnectionString
                    End If
                End If
                'set User and Password Property
                intPositionTemp = InStr(mStrConnectionString, "Integrated Security", CompareMethod.Text)
                If intPositionTemp = 0 Then
                    'set User Property
                    mStrUser = FindValue(mStrConnectionString, "User ID=")
                    'set  Password Property
                    mStrPassword = FindValue(mStrConnectionString, "Password=")
                Else
                    mStrUser = "Windows NT Integrated Security"
                    mStrPassword = ""
                End If
                'set DatabaseName Property
                Select Case mStrProvider
                    Case "Microsoft.Jet.OLEDB.4.0", "Microsoft.Jet.OLEDB.3.51"
                        mStrDBName = FindValue(mStrConnectionString, "Data Source=")
                    Case "SQL", "SQLOLEDB.1"
                        mStrDBName = FindValue(mStrConnectionString, "Initial Catalog=")
                End Select
                'set ServerName Property
                mStrServerName = FindValue(mStrConnectionString, "Data Source=")
            End If
            Exit Sub
AssERR:
            mStrErrorDescription = Err.Description
            mIntErrorNumber = Err.Number
            Err.Clear()
        End Sub
        Private Function FindValue(ByVal CompleteString As String, ByVal CnString_Property As String) As String
            Dim pIntPositionTemp As Integer
            Dim pStrResult As String
            Dim pStrCnStringTemp As String
            Dim pIntSemicolonPos As Integer
            Dim pIntLenghtStr As Integer = Len(CnString_Property)

            pIntPositionTemp = InStr(CompleteString, CnString_Property, CompareMethod.Text)
            If pIntPositionTemp = 0 Then
                If CnString_Property = "Provider=" Then
                    pStrResult = "SQL"
                Else
                    pStrResult = ""
                End If
            Else
                pStrCnStringTemp = Mid(mStrConnectionString, pIntPositionTemp + pIntLenghtStr)
                pIntSemicolonPos = InStr(pStrCnStringTemp, ";", CompareMethod.Text) - 1
                If pIntSemicolonPos = -1 Then
                    pStrResult = Mid(pStrCnStringTemp, 1)
                Else
                    pStrResult = Mid(pStrCnStringTemp, 1, pIntSemicolonPos)
                End If
            End If

            Return pStrResult
        End Function

        Protected Overrides Sub Finalize()
            mCnOleConnection = Nothing
            mCnSQLConnection = Nothing
            MyBase.Finalize()
        End Sub

#End Region

        Public Sub New()
            mCnSQLConnection = New SqlClient.SqlConnection
            mCnOleConnection = New OleDb.OleDbConnection
        End Sub
    End Class

    Public Class clsDbOperation
        Implements IOperation
        'Autor:             Ing. OSCAR JAVIER HERNANDEZ
        'Fecha Creacion:    29/12/2003
        'Proposito:         Objeto de operacion de base de datos 
        '                   permite ejecutar Stored Procedures con 
        '                   numero de parametros variable
        'Modificado por:    
        'Fecha Modificado:
#Region "Variables"
        'Public Shared eResultType As enResultType
        Private intTxId As Integer
        Public Enum ParamType
            ptInteger
            ptString
            ptDate
        End Enum

        Public Enum enResultType
            rtDataset
            rtDataReader
            rtOleDatareader
            rtNonQuery
            rtXMLReader
        End Enum
        Public Structure stParameter
            Public prValue As Object
            Public prType As ParamType

        End Structure

        Private mObjConnection As New clsConnection
        Private mStrSpName As String
        Private mDsDataSet As DataSet
        Private mSqlDataReader As SqlClient.SqlDataReader
        Private moleDbCommand As OleDb.OleDbCommand
        Private mOleDbDataReader As OleDb.OleDbDataReader
        Private mSqlDataAdapter As New SqlClient.SqlDataAdapter
        Private mOleDbDataAdapter As OleDb.OleDbDataAdapter
        Private mSqlCommand As New SqlClient.SqlCommand
        Private mIntRecordsAff As Integer
        Private mEnResultType As enResultType
        Private mStrErrorDescription As String
        Private mIntErrorNumber As Integer
        Private mIntRowsAffected As Integer
        Private mXmlreader As Xml.XmlReader
        Private mCx As SqlClient.SqlConnection
        Private myTrans As SqlClient.SqlTransaction
#End Region

#Region "Properties"
        Public InsertSpName_Tx As String
        Public UpdateSpName_Tx As String
        Public DeleteSpName_Tx As String
        Public DeleteParameters As Collection
        Public InsertParameters As Collection
        Public UpdateParameters As Collection
        Public UseDeleteCommand As Boolean
        Public Property ResultType() As enResultType Implements IOperation.ResultType
            Get
                ResultType = mEnResultType
            End Get
            Set(ByVal Value As enResultType)
                mEnResultType = Value
            End Set
        End Property
        Public ReadOnly Property Dataset() As DataSet Implements IOperation.Dataset
            Get
                Dataset = mDsDataSet
            End Get
        End Property
        Public ReadOnly Property RowsAffected() As Integer Implements IOperation.RowsAffected
            Get
                Return mIntRowsAffected
            End Get
        End Property
        Public ReadOnly Property SqlDataReader() As SqlClient.SqlDataReader Implements IOperation.SqlDataReader

            Get
                SqlDataReader = mSqlDataReader
            End Get
        End Property
        Public ReadOnly Property OleDbDataReader() As OleDb.OleDbDataReader Implements IOperation.OleDbDataReader
            Get
                OleDbDataReader = mOleDbDataReader
            End Get
        End Property
        Public ReadOnly Property Xmlreader() As Xml.XmlReader Implements IOperation.Xmlreader
            Get
                Return mXmlreader
            End Get
        End Property
        Public Property ConnectionString() As String Implements IOperation.ConnectionString
            Get
                ConnectionString = mObjConnection.ConnectionString
            End Get
            Set(ByVal NewString As String)
                mObjConnection.ConnectionString = NewString
            End Set
        End Property
        Public Property UDLFile() As String Implements IOperation.UDLFile
            Get
                UDLFile = mObjConnection.UDLFile
            End Get
            Set(ByVal NewString As String)
                mObjConnection.UDLFile = NewString
            End Set
        End Property
        Public Property UDLFileWE() As String Implements IOperation.UDLFileWE
            Get
                UDLFile = mObjConnection.UDLFileWE
            End Get
            Set(ByVal NewString As String)
                mObjConnection.UDLFileWE = NewString
            End Set
        End Property
        Public Property SPName() As String Implements IOperation.SPName
            Get
                SPName = mStrSpName
            End Get
            Set(ByVal Value As String)
                mStrSpName = Value
            End Set
        End Property
        Public ReadOnly Property ErrorNumber() As Integer Implements IOperation.ErrorNumber
            Get
                ErrorNumber = mIntErrorNumber
            End Get
        End Property
        Public ReadOnly Property ErrorDescription() As String Implements IOperation.ErrorDescription
            Get
                ErrorDescription = mStrErrorDescription
            End Get
        End Property

#End Region

#Region "Methods"

        Public Function BeginTrans() As Boolean
            Dim dt As New DateTime
            ' Start a local transaction
            Try
                dt = Now
                intTxId = dt.Millisecond
                myTrans = mCx.BeginTransaction(IsolationLevel.ReadCommitted, "DBComponentTx" & intTxId)
            Catch ex As Exception
                Return False
            End Try

        End Function
        Public Function CommmitTrans() As Boolean
            Try
                myTrans.Commit()
                Return True
            Catch ex As Exception
                Return False
            End Try
        End Function
        Public Function RollBackTrans() As Boolean
            Try
                myTrans.Rollback("DBComponentTx" & intTxId)
                Return True
            Catch ex As SqlClient.SqlException
                If Not myTrans.Connection Is Nothing Then
                    Throw New System.Exception("Un error de tipo " & ex.GetType().ToString() & _
                                      " ocurrio mientras se intentaba realizar roll back de la Transaccion.")

                End If
            End Try

        End Function
        Public Function OpenCx_Tx() As Boolean
            If mCx.State <> ConnectionState.Open Then
                Try
                    mCx.ConnectionString = mObjConnection.Connection.ConnectionString
                    mCx.Open()
                    Return True
                Catch ex As Exception
                    Return False
                End Try
            Else
                Return True
            End If
        End Function
        Public Function CloseCx_Tx() As Boolean
            Try
                mCx.Close()
                Return True
            Catch ex As Exception
                Return False
            End Try

        End Function


        Public Function UpdateDs(ByVal DtTable As DataTable, ByVal bAutoRollBack As Boolean)
            Dim daUpdateDs As New SqlClient.SqlDataAdapter
            Dim intRowAffected As Integer
            'Add Insert Command to DataAdapter
            If InsertSpName_Tx <> "" Then
                Dim cmInsert As New SqlClient.SqlCommand(InsertSpName_Tx, mCx, myTrans)
                cmInsert.CommandTimeout = CInt(System.Configuration.ConfigurationManager.AppSettings.Item("TimeOut"))
                Dim oParam As SqlClient.SqlParameter
                cmInsert.CommandType = CommandType.StoredProcedure
                If Not InsertParameters Is Nothing Then
                    For Each oParam In InsertParameters
                        cmInsert.Parameters.Add(oParam)
                    Next
                End If
                daUpdateDs.InsertCommand = cmInsert
            End If

            'Add Update Command to DataAdapter

            If UpdateSpName_Tx <> "" Then
                Dim cmUpdate As New SqlClient.SqlCommand(UpdateSpName_Tx, mCx, myTrans)
                cmUpdate.CommandTimeout = CInt(System.Configuration.ConfigurationManager.AppSettings.Item("TimeOut"))
                Dim oParam2 As SqlClient.SqlParameter
                cmUpdate.CommandType = CommandType.StoredProcedure
                If Not UpdateParameters Is Nothing Then
                    For Each oParam2 In UpdateParameters
                        cmUpdate.Parameters.Add(oParam2)
                    Next
                End If
                daUpdateDs.UpdateCommand = Nothing
                daUpdateDs.UpdateCommand = cmUpdate
            End If

            ''''
            '24/05/2006 ojh   Agrega funcionalidad al componente de recibir 
            'registros del Dataset en estado Deleted
            'Add Update Command to DataAdapter
            If UseDeleteCommand Then
                If DeleteSpName_Tx <> "" Then
                    Dim cmDelete As New SqlClient.SqlCommand(DeleteSpName_Tx, mCx, myTrans)
                    cmDelete.CommandTimeout = CInt(System.Configuration.ConfigurationManager.AppSettings.Item("TimeOut"))
                    Dim oParam1 As SqlClient.SqlParameter

                    cmDelete.CommandType = CommandType.StoredProcedure
                    If Not DeleteParameters Is Nothing Then
                        For Each oParam1 In DeleteParameters
                            cmDelete.Parameters.Add(oParam1)
                        Next
                    End If
                    daUpdateDs.DeleteCommand = cmDelete
                End If
            End If


            Try

                intRowAffected = daUpdateDs.Update(DtTable)

            Catch ex1 As Exception

                If intRowAffected <> 0 Then

                End If
                If bAutoRollBack Then
                    myTrans.Rollback("DBComponentTx")
                Else
                    Throw New Exception(ex1.Message)
                End If
            End Try

        End Function

        'Public Function UpdateDs(ByVal DtTable As DataTable, ByVal bAutoRollBack As Boolean)
        '    Dim daUpdateDs As New SqlClient.SqlDataAdapter
        '    Dim intRowAffected As Integer
        '    'Add Insert Command to DataAdapter
        '    If InsertSpName_Tx <> "" Then
        '        Dim cmInsert As New SqlClient.SqlCommand(InsertSpName_Tx, mCx, myTrans)
        '        cmInsert.CommandTimeout = CInt(System.Configuration.ConfigurationManager.AppSettings.Item("TimeOut"))
        '        Dim oParam As SqlClient.SqlParameter
        '        cmInsert.CommandType = CommandType.StoredProcedure
        '        If Not InsertParameters Is Nothing Then
        '            For Each oParam In InsertParameters
        '                cmInsert.Parameters.Add(oParam)
        '            Next
        '        End If
        '        daUpdateDs.InsertCommand = cmInsert
        '    End If



        '    'Add Update Command to DataAdapter

        '    If UpdateSpName_Tx <> "" Then
        '        Dim cmUpdate As New SqlClient.SqlCommand(UpdateSpName_Tx, mCx, myTrans)
        '        cmUpdate.CommandTimeout = CInt(System.Configuration.ConfigurationManager.AppSettings.Item("TimeOut"))
        '        Dim oParam2 As SqlClient.SqlParameter
        '        cmUpdate.CommandType = CommandType.StoredProcedure
        '        If Not UpdateParameters Is Nothing Then
        '            For Each oParam2 In UpdateParameters
        '                cmUpdate.Parameters.Add(oParam2)
        '            Next
        '        End If
        '        daUpdateDs.UpdateCommand = cmUpdate
        '    End If

        '    ''''
        '    '24/05/2006 ojh   Agrega funcionalidad al componente de recibir 
        '    'registros del Dataset en estado Deleted
        '    'Add Update Command to DataAdapter
        '    If UseDeleteCommand Then
        '        If DeleteSpName_Tx <> "" Then
        '            Dim cmDelete As New SqlClient.SqlCommand(DeleteSpName_Tx, mCx, myTrans)
        '            cmDelete.CommandTimeout = CInt(System.Configuration.ConfigurationManager.AppSettings.Item("TimeOut"))
        '            Dim oParam1 As SqlClient.SqlParameter

        '            cmDelete.CommandType = CommandType.StoredProcedure
        '            If Not DeleteParameters Is Nothing Then
        '                For Each oParam1 In DeleteParameters
        '                    cmDelete.Parameters.Add(oParam1)
        '                Next
        '            End If
        '            daUpdateDs.DeleteCommand = cmDelete
        '        End If
        '    End If
        '    ''''

        '    Try

        '        intRowAffected = daUpdateDs.Update(DtTable)

        '    Catch ex1 As Exception
        '        If intRowAffected <> 0 Then

        '        End If
        '        If bAutoRollBack Then
        '            myTrans.Rollback("DBComponentTx")
        '        Else
        '            Throw New Exception(ex1.Message)
        '        End If
        '    End Try

        'End Function

        Public Function ExecuteSP_Tx(ByRef Parameters As Collection, ByVal bAutoRollBack As Boolean) As Boolean
            Dim strParTemp As String = " "
            Dim oParam As SqlClient.SqlParameter

            mSqlDataAdapter = Nothing
            'Create Parameter String




            mSqlCommand = New SqlClient.SqlCommand(SPName, mCx, myTrans)
            mSqlCommand.CommandType = CommandType.StoredProcedure
            mSqlCommand.CommandTimeout = CInt(System.Configuration.ConfigurationManager.AppSettings.Item("TimeOut"))
            If Not Parameters Is Nothing Then
                For Each oParam In Parameters
                    mSqlCommand.Parameters.Add(oParam)

                Next
            End If
            Try
                mIntRowsAffected = mSqlCommand.ExecuteNonQuery
            Catch Ex As Exception
                mIntErrorNumber = Err.Number
                mStrErrorDescription = Ex.Message
                If bAutoRollBack Then
                    Throw New Exception(Ex.Message)
                    myTrans.Rollback("DBComponentTx")
                Else
                    Throw New Exception(Ex.Message)
                End If
            End Try

            Return True

        End Function
        ''' <summary>
        ''' Ejejcuta una operacion desde una transaccion, teniendo en cuenta el tipo de resultado a retornar [EB] - Cjaramillo 26/12/2018
        ''' </summary>
        ''' <param name="Parameters"></param>
        ''' <param name="bAutoRollBack"></param>
        ''' <returns></returns>
        Public Function ExecuteSP_Tx_Result(ByRef Parameters As Collection, ByVal bAutoRollBack As Boolean) As Boolean
            Dim strParTemp As String = " "
            Dim oParam As SqlClient.SqlParameter

            mSqlDataAdapter = Nothing
            'Create Parameter String




            mSqlCommand = New SqlClient.SqlCommand(SPName, mCx, myTrans)
            mSqlCommand.CommandType = CommandType.StoredProcedure
            mSqlCommand.CommandTimeout = CInt(System.Configuration.ConfigurationManager.AppSettings.Item("TimeOut"))
            If Not Parameters Is Nothing Then
                For Each oParam In Parameters
                    mSqlCommand.Parameters.Add(oParam)

                Next
            End If
            Try
                Select Case mEnResultType
                    Case enResultType.rtDataReader
                        mSqlDataReader = mSqlCommand.ExecuteReader()

                    Case enResultType.rtDataset

                        mSqlDataAdapter = New SqlClient.SqlDataAdapter
                        '            mSqlCommand.CommandTimeout = 0
                        mSqlDataAdapter.SelectCommand = mSqlCommand
                        mDsDataSet = New DataSet
                        mSqlDataAdapter.Fill(mDsDataSet)

                        'da.Fill(ds, 0, 10, "Products")
                        mObjConnection.Close()


                    Case enResultType.rtOleDatareader
                        moleDbCommand = New OleDb.OleDbCommand
                        moleDbCommand.Connection = mObjConnection.Connection
                        moleDbCommand.CommandType = CommandType.StoredProcedure
                        moleDbCommand.CommandText = mStrSpName
                        For Each oParam In Parameters
                            moleDbCommand.Parameters.Add(oParam)
                        Next
                        mOleDbDataReader = moleDbCommand.ExecuteReader

                    Case enResultType.rtNonQuery
                        mIntRowsAffected = mSqlCommand.ExecuteNonQuery
                        mObjConnection.Close()


                    Case enResultType.rtXMLReader
                        mXmlreader = mSqlCommand.ExecuteXmlReader

                End Select
            Catch Ex As Exception
                mIntErrorNumber = Err.Number
                mStrErrorDescription = Ex.Message
                If bAutoRollBack Then
                    Throw New Exception(Ex.Message)
                    myTrans.Rollback("DBComponentTx")
                Else
                    Throw New Exception(Ex.Message)
                End If
            End Try

            Return True

        End Function

        Public Function ExecuteSP(Optional ByRef Parameters As Collection = Nothing) As Boolean Implements IOperation.ExecuteSP
            Dim strParTemp As String = " "
            Dim oParam As SqlClient.SqlParameter
            'If Me.SPName = "sp_printvoucher" Then
            '    Parameters.Remove(2)
            '    Parameters.Remove(2)
            'End If


            REM mSqlDataAdapter = Nothing
            'Create Parameter String
            Try
                If mEnResultType <> GlobalTypes.enResultType.rtOleDatareader Then
                    If Not Parameters Is Nothing Then
                        For Each oParam In Parameters
                            mSqlCommand.Parameters.Add(oParam)
                        Next
                    End If
                End If
            Catch ExPara As Exception
                mIntErrorNumber = Err.Number
                mStrErrorDescription = ExPara.Message
                Return False
            End Try

            'Abre la Conexion
            If Not mObjConnection.IsOpen Then
                If IsNothing(mObjConnection.ConnectionString) Then
                    mObjConnection.ConnectionString = Me.ConnectionString
                End If
                If Not mObjConnection.Open() Then
                    mIntErrorNumber = mObjConnection.ErrorNumber
                    mStrErrorDescription = mObjConnection.ErrorDescription & "Open"
                    'ContextUtil.SetAbort()
                    ExecuteSP = False
                    Exit Function
                End If
            End If

            'mSqlCommand = New SqlClient.SqlCommand
            mSqlCommand.Connection = mObjConnection.Connection
            mSqlCommand.CommandType = CommandType.StoredProcedure
            mSqlCommand.CommandText = SPName
            mSqlCommand.CommandTimeout = CInt(System.Configuration.ConfigurationManager.AppSettings.Item("TimeOut"))


            REM mSqlCommand.CommandTimeout = CType( _
            REM System.Configuration.ConfigurationSettings.AppSettings.Item("pTimeOUT"), Integer)


            Try
                Select Case mEnResultType
                    Case enResultType.rtDataReader
                        mSqlDataReader = mSqlCommand.ExecuteReader()

                    Case enResultType.rtDataset

                        mSqlDataAdapter = New SqlClient.SqlDataAdapter
                        '            mSqlCommand.CommandTimeout = 0
                        mSqlDataAdapter.SelectCommand = mSqlCommand
                        mDsDataSet = New DataSet
                        mSqlDataAdapter.Fill(mDsDataSet)

                        'da.Fill(ds, 0, 10, "Products")
                        mObjConnection.Close()


                    Case enResultType.rtOleDatareader
                        moleDbCommand = New OleDb.OleDbCommand
                        moleDbCommand.Connection = mObjConnection.Connection
                        moleDbCommand.CommandType = CommandType.StoredProcedure
                        moleDbCommand.CommandText = mStrSpName
                        For Each oParam In Parameters
                            moleDbCommand.Parameters.Add(oParam)
                        Next
                        mOleDbDataReader = moleDbCommand.ExecuteReader

                    Case enResultType.rtNonQuery
                        mIntRowsAffected = mSqlCommand.ExecuteNonQuery
                        mObjConnection.Close()


                    Case enResultType.rtXMLReader
                        mXmlreader = mSqlCommand.ExecuteXmlReader

                End Select
            Catch Ex As Exception
                mIntErrorNumber = Err.Number
                mStrErrorDescription = Ex.Message
                Return False
            End Try
            'ContextUtil.SetComplete()
            Return True

        End Function
        Public Function ExecuteSPT(Optional ByRef Parameters As Collection = Nothing, Optional ByVal intStar As Integer = 0) As Boolean Implements IOperation.ExecuteSPT
            Dim strParTemp As String = " "
            Dim oParam As SqlClient.SqlParameter
            'If Me.SPName = "sp_printvoucher" Then
            '    Parameters.Remove(2)
            '    Parameters.Remove(2)
            'End If
            REM mSqlDataAdapter = Nothing
            'Create Parameter String
            Try
                If mEnResultType <> GlobalTypes.enResultType.rtOleDatareader Then
                    If Not Parameters Is Nothing Then
                        For Each oParam In Parameters
                            mSqlCommand.Parameters.Add(oParam)
                        Next
                    End If
                End If
            Catch ExPara As Exception
                mIntErrorNumber = Err.Number
                mStrErrorDescription = ExPara.Message
                Return False
            End Try

            'Abre la Conexion
            If Not mObjConnection.IsOpen Then
                If IsNothing(mObjConnection.ConnectionString) Then
                    mObjConnection.ConnectionString = "Data Source=BOGLEGONZALEZ\SQL2005; Initial Catalog=Backoffice; User ID=sa; Password=SQL2005."
                End If
                If Not mObjConnection.Open() Then
                    mIntErrorNumber = mObjConnection.ErrorNumber
                    mStrErrorDescription = mObjConnection.ErrorDescription & "Open"
                    'ContextUtil.SetAbort()
                    ExecuteSPT = False
                    Exit Function
                End If
            End If

            'mSqlCommand = New SqlClient.SqlCommand
            mSqlCommand.Connection = mObjConnection.Connection
            mSqlCommand.CommandType = CommandType.StoredProcedure
            mSqlCommand.CommandText = SPName
            mSqlCommand.CommandTimeout = CInt(System.Configuration.ConfigurationManager.AppSettings.Item("TimeOut"))


            REM mSqlCommand.CommandTimeout = CType( _
            REM System.Configuration.ConfigurationSettings.AppSettings.Item("pTimeOUT"), Integer)


            Try
                Select Case mEnResultType
                    Case enResultType.rtDataReader
                        mSqlDataReader = mSqlCommand.ExecuteReader()

                    Case enResultType.rtDataset

                        mSqlDataAdapter = New SqlClient.SqlDataAdapter
                        '            mSqlCommand.CommandTimeout = 0
                        mSqlDataAdapter.SelectCommand = mSqlCommand
                        mDsDataSet = New DataSet
                        mSqlDataAdapter.Fill(mDsDataSet, intStar, 2, "Traza")
                        mObjConnection.Close()


                    Case enResultType.rtOleDatareader
                        moleDbCommand = New OleDb.OleDbCommand
                        moleDbCommand.Connection = mObjConnection.Connection
                        moleDbCommand.CommandType = CommandType.StoredProcedure
                        moleDbCommand.CommandText = mStrSpName
                        For Each oParam In Parameters
                            moleDbCommand.Parameters.Add(oParam)
                        Next
                        mOleDbDataReader = moleDbCommand.ExecuteReader

                    Case enResultType.rtNonQuery
                        mIntRowsAffected = mSqlCommand.ExecuteNonQuery
                        mObjConnection.Close()


                    Case enResultType.rtXMLReader
                        mXmlreader = mSqlCommand.ExecuteXmlReader

                End Select
            Catch Ex As Exception
                mIntErrorNumber = Err.Number
                mStrErrorDescription = Ex.Message
                Return False
            End Try
            'ContextUtil.SetComplete()
            Return True

        End Function

#End Region

        Protected Overrides Sub Finalize()
            mObjConnection.Close()
            mObjConnection = Nothing
            MyBase.Finalize()
        End Sub

        Public Sub New()
            ' mObjConnection = New clsConnection
            mCx = New SqlClient.SqlConnection
        End Sub
        ''' <summary>
        ''' Retorna el valor de un parametro por Output
        ''' </summary>
        ''' <param name="str_Parametername"></param>
        ''' <returns></returns>
        Public Function getParameter_Tx(str_Parametername As String) As Object
            Return mSqlCommand.Parameters(str_Parametername).Value
        End Function
    End Class

End Namespace

