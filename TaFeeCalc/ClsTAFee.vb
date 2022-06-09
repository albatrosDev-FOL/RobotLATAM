Imports AmadeusLATAM.MBO.AutomatedDocuments.DAL.Managements

Public Class ClsTAFee

#Region "Variables"

    Private intFileDetailID As Int32
    Private booTa As Boolean
    Private booFee As Boolean
    Private intIDTa As Int32
    Private intIDFee As Int32
    Private mstrUdlFileName As String
    Private objParameters As Collection
    Private blnISDA As Boolean
    Private _RM_DAL_P As RecordManagement
#End Region


#Region "Properties"

    Public Property RM_DAL_P As RecordManagement
        Get
            Return _RM_DAL_P
        End Get
        Set(ByVal value As RecordManagement)
            _RM_DAL_P = value
        End Set
    End Property

    Public Property FileDetailID() As Integer
        Get
            Return intFileDetailID
        End Get
        Set(ByVal value As Integer)
            intFileDetailID = value
        End Set
    End Property

    Public Property Ta() As Boolean
        Get
            Return booTa
        End Get
        Set(ByVal value As Boolean)
            booTa = value
        End Set
    End Property

    Public Property Fee() As Boolean
        Get
            Return booFee
        End Get
        Set(ByVal value As Boolean)
            booFee = value
        End Set
    End Property

    Public Property IDTa() As Integer
        Get
            Return intIDTa
        End Get
        Set(ByVal value As Integer)
            intIDTa = value
        End Set
    End Property

    Public Property IDFee() As Integer
        Get
            Return intIDFee
        End Get
        Set(ByVal value As Integer)
            intIDFee = value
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
    Public Property IsDA() As Boolean
        Get
            Return blnISDA
        End Get
        Set(ByVal Value As Boolean)
            blnISDA = Value
        End Set
    End Property

#End Region

#Region "Methods"

    Public Function Process() As Boolean

        Dim ds As DataSet
        'Dim objDatabase As DataBaseCompV2.clsDbOperation
        'objDatabase = New DataBaseCompV2.clsDbOperation
        


        'If blnISDA Then
        '    objDatabase.UDLFileWE = UdlFileName
        'Else
        '    objDatabase.UDLFile = UdlFileName
        'End If

        'objDatabase.SPName = "sp_FileDetailFeeTA"
        'objDatabase.ResultType = DB_Component_V2.DataBaseCompV2.clsDbOperation.enResultType.rtDataset
        'objParameters = New Collection

        'AddParameter("@FileDetailID", DbType.Int32, Me.FileDetailID, ParameterDirection.Input)
        'AddParameter("@inserta", DbType.Boolean, True, ParameterDirection.Input)

        Try

            ds = RM_DAL_P.InsertTAFeeData(FileDetailID)

            If ds.Tables(0).Rows.Count > 0 Then
                Me.Ta = IIf(IsNothing(ds.Tables(0).Rows(0).Item(0)), 0, ds.Tables(0).Rows(0).Item(0))
                Me.Fee = IIf(IsNothing(ds.Tables(0).Rows(0).Item(1)), 0, ds.Tables(0).Rows(0).Item(1))
                If Me.Fee Then
                    Me.IDFee = ds.Tables(0).Rows(0).Item(2)
                Else
                    Me.IDFee = 0
                End If
                If Me.Ta Then
                    Me.IDTa = ds.Tables(0).Rows(0).Item(3)
                Else
                    Me.IDTa = 0
                End If


            Else
                Return False
                ''Throw New System.Exception(objDatabase.ErrorNumber.ToString + " " + objDatabase.ErrorDescription)

            End If
            Return True
        Catch ex As Exception
			'Throw New System.Exception("TA ó Fee no configurados correctamente.")
			Throw New System.Exception(ex.Message)
		End Try




    End Function


    Private Sub AddParameter(ByVal Name As String, ByVal Type As DbType, ByVal Value As String, ByVal Direction As Data.ParameterDirection)

        'Dim oParam As New SqlClient.SqlParameter
        'oParam.ParameterName = Name
        'oParam.DbType = Type
        'oParam.Value = Value
        'oParam.Direction = Direction
        'objParameters.Add(oParam)

    End Sub

#End Region


End Class
