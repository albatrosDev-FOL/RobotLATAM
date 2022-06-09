Imports DB_Component_V2
Imports System.Data
Imports System.Data.SqlClient
Imports System.Text.RegularExpressions
Imports Suppliers
Imports ThirdParties
Imports AmadeusLATAM.MBO.AutomatedDocuments.DAL


'Autor:             Manuel Borroto
'Fecha Creacion:    03/05/2004
'Proposito:         Lee un archivo Fill de Sabre y carga un expediente
'Modificado por:    Daniel Torres
'Fecha Modificado:  28/08/2006 Se Agrego las modificaciones hechas en venezuela

Public Class clsFillSabre

#Region "Variables"
    Private RM_DAL As Managements.RecordManagement
    Private mintTravelAgencyBranchID As Integer
    Private mstrDirFill As String
    Private mstrDirCopyFill As String
    Private mblnClient7 As Boolean
    Private dsRegistry As DataSet
    Private dsFile As FillSabreU.dsFile
    Private strUser As String
    Private drNewRow As DataRow
    Private intTempo As Integer
    Private intTempoI As Integer
    Private blnContinue As Boolean
    Private strLocator As String
    Private intThirID As Integer
    Private intCant3R As Integer
    Private strExtension As String

    Private objDatabase As DataBaseCompV2.clsDbOperation
    Private oParams As Collection
    Private mudlFile As String
    Private objParameters As Collection
    'Private objAuditoria As LogAuditoria.clsLog
    Private mblnLineaM2 As Boolean
    Private mdsDataset As DataSet
    Private mintDestinationID As Integer
    Private mstrCoinIataCode As String
    Private mblnOtherTaxes As Boolean
    Private mblnBoletoManual As Boolean
    Private mdecTRM As Decimal
    'Inicio Andres Gonzalez 17 Abr 2009
    Private mIntSalesTypeId As Integer
    Private mIntAgentID As Integer
    Private mintSalesManID As Integer
    Private mstrObservations As String
    Private mstrServiceOrder As String
    'Fin Andres Gonzalez 17 Abr 2009
#End Region

#Region "Propertys"

  Public Property Extension() As String
    Get
      Return strExtension
    End Get
    Set(ByVal Value As String)
      strExtension = Value
    End Set
  End Property

  Public Property Cant3R() As Integer
    Get
      Return intCant3R
    End Get
    Set(ByVal Value As Integer)
      intCant3R = Value
    End Set
  End Property

  Public Property ThirID() As Integer
    Get
      Return intThirID
    End Get
    Set(ByVal Value As Integer)
      intThirID = Value
    End Set
  End Property

  Public Property Locator() As String
    Get
      Return strLocator
    End Get
    Set(ByVal Value As String)
      strLocator = Value
    End Set
  End Property

    Public Property ContinueNext() As Boolean
        Get
            Return blnContinue
        End Get
        Set(ByVal Value As Boolean)
            blnContinue = Value
        End Set
    End Property

    Public Property TempoI() As Integer
        Get
            Return intTempoI
        End Get
        Set(ByVal Value As Integer)
            intTempoI = Value
        End Set
    End Property

    Public Property Tempo() As Integer
        Get
            Return intTempo
        End Get
        Set(ByVal Value As Integer)
            intTempo = Value
        End Set
    End Property

    Public Property TravelAgencyBranchID() As Integer
        Get
            Return mintTravelAgencyBranchID
        End Get
        Set(ByVal Value As Integer)
            mintTravelAgencyBranchID = Value
        End Set
    End Property

    Public Property User() As String
        Get
            Return strUser
        End Get
        Set(ByVal Value As String)
            strUser = Value
        End Set
    End Property

    Public Property DirFill() As String
        Get
            Return mstrDirFill
        End Get
        Set(ByVal Value As String)
            mstrDirFill = Value
        End Set
    End Property

    Public Property DirCopyFill() As String
        Get
            Return mstrDirCopyFill
        End Get
        Set(ByVal Value As String)
            mstrDirCopyFill = Value
        End Set
    End Property

    Public Property Client7() As Boolean
        Get
            Return mblnClient7
        End Get
        Set(ByVal Value As Boolean)
            mblnClient7 = Value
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

    Public Property dsReserva() As DataSet
        Get
            Return mdsDataset
        End Get
        Set(ByVal Value As DataSet)
            mdsDataset = Value
        End Set
    End Property

    Public Property DestinationID() As Integer
        Get
            Return mintDestinationID
        End Get
        Set(ByVal Value As Integer)
            mintDestinationID = Value
        End Set
    End Property

    Public Property CoinIataCode() As String
        Get
            Return mstrCoinIataCode
        End Get
        Set(ByVal Value As String)
            mstrCoinIataCode = Value
        End Set
    End Property

    Public Property TRM() As Decimal
        Get
            Return mdecTRM
        End Get
        Set(ByVal Value As Decimal)
            mdecTRM = Value
        End Set
    End Property

    'Inicio Andres Gonzalez 17 Abr 2009
    Public Property Observations() As String
        Get
            Return mstrObservations
        End Get
        Set(ByVal Value As String)
            mstrObservations = Value
        End Set
    End Property
    Public Property SalesManID() As Integer
        Get
            Return mintSalesManID
        End Get
        Set(ByVal Value As Integer)
            mintSalesManID = Value
        End Set
    End Property
    Public Property AgentID() As Integer
        Get
            Return mIntAgentID
        End Get
        Set(ByVal Value As Integer)
            mIntAgentID = Value
        End Set
    End Property
    Public Property SalesTypeId() As Integer
        Get
            Return mIntSalesTypeId
        End Get
        Set(ByVal Value As Integer)
            mIntSalesTypeId = Value
        End Set
    End Property

    Public Property ServiceOrder() As String
        Get
            Return mstrServiceOrder
        End Get
        Set(ByVal Value As String)
            mstrServiceOrder = Value
        End Set
    End Property

    'Fin Andres Gonzalez 17 Abr 2009
#End Region

#Region "Methods"

    Public Function LoadFill() As Boolean
        RM_DAL = New Managements.RecordManagement()

        'Se crea el dataset con tablas temporales para leer al IUR
        CreateDSRegistry()
        Dim intNumFiles As Integer
        Dim objStreamReader As System.IO.StreamReader
        'Dim blnHasClient As Boolean ' los que no tengan remark de cliente no los cargamos
        Dim strFill As String

        mblnLineaM2 = True
        ' Do While Me.Continue

        'Dim dirs As String() = _
        '    System.IO.Directory.GetFiles(Me.mstrDirFill, Trim(Me.strLocator) & "*.Fil")




        Dim dirs As String() = _
            System.IO.Directory.GetFiles(Me.mstrDirFill, Trim(Me.strLocator) & "*." & Me.Extension)


        Dim dir As String

        If dirs.Length = 0 Then
            Throw New System.Exception("No se encontro un archivo FIL para este Localizador, bájelo nuevamente")
            Exit Function
        End If

        ' se lee solo el ultimo fil, confirmar la configuración en sabre:
        'INTERFACE VOIDS ALOWED - NO

        dir = dirs(dirs.Length - 1)

        If Me.mstrDirFill.StartsWith("\\") Then
            Dim arrFile As String() = dir.Split("\")
            'System.IO.File.Copy(dir, System.Windows.Forms.Application.StartupPath & "\" & Me.strLocator & ".FIL")
            System.IO.File.Move(dir, System.Windows.Forms.Application.StartupPath & "\" & arrFile(arrFile.Length - 1))
            dir = System.Windows.Forms.Application.StartupPath & "\" & arrFile(arrFile.Length - 1)
        End If
        'For Each dir In dirs


        objStreamReader = New System.IO.StreamReader(dir)
        strFill = objStreamReader.ReadLine()

        ' verificamos que el fill sea emision de tkt y facturacion (1 y 2)
        ' parece que en el caso de tkt manual es 2
        'blnHasClient = False
        If strFill.Substring(0, 2) = "AA" And _
                strFill.Substring(11, 2) = "M0" And _
                (strFill.Substring(13, 1) = "1" Or _
                 strFill.Substring(13, 1) = "2") Then

            drNewRow = dsRegistry.Tables("Readed").NewRow
            drNewRow("FileName") = dir
            drNewRow("Content") = strFill
            dsRegistry.Tables("Readed").Rows.Add(drNewRow)

            Do While objStreamReader.Peek() >= 0

                strFill = objStreamReader.ReadLine()

                If strFill <> "" And strFill.Length >= 5 Then

                    'oct. 20/06 Edgar Piraneque
                    'Ajuste para recibir Interfaz contable M8
                    If strFill.Substring(0, 2) = "M1" Or _
                       strFill.Substring(0, 2) = "M2" Or _
                       strFill.Substring(0, 2) = "M3" Or _
                       strFill.Substring(0, 2) = "M5" Or _
                       strFill.Substring(0, 2) = "M6" Or _
                       strFill.Substring(0, 2) = "M8" Then
                        'nonecesitamos m9
                        '  Or _
                        '(strFill.Substring(0, 2) = "M9" And _
                        ' strFill.Substring(4, 2) = "CL") Then

                        '' ahora se va sin remark de cliente
                        'If (strFill.Substring(0, 2) = "M9" And _
                        '    strFill.Substring(4, 2) = "CL") Then

                        '    blnHasClient = True

                        'End If

                        drNewRow = dsRegistry.Tables("Readed").NewRow
                        drNewRow("FileName") = dir
                        drNewRow("Content") = strFill
                        dsRegistry.Tables("Readed").Rows.Add(drNewRow)
                    End If
                End If
            Loop

            objStreamReader.Close()

            'If blnHasClient Then

            Me.DataFill()

            'End If

            dsRegistry.Tables("Readed").Clear()


            ' AQUI COPIAMOS EL FILL Y LO BORRAMOS

            Dim Source As String = dir

            dir = dirs(dirs.Length - 1)

            'Dim Destination As String = Me.mstrDirCopyFill & _
            'dir.Substring(Len(Me.mstrDirFill), Len(dir) - Len(Me.mstrDirFill))

            'System.IO.File.Copy(Source, Destination, True)
            'System.IO.File.Delete(Source)


        Else
            ' AQUI COPIAMOS EL FILL Y LO BORRAMOS
            ' SON LOS QUE NO EMITEN FACTURA

            objStreamReader.Close()

            Dim Source As String = dir

            dir = dirs(dirs.Length - 1)

            'Dim Destination As String = Me.mstrDirCopyFill & _
            '     dir.Substring(Len(Me.mstrDirFill), Len(dir) - Len(Me.mstrDirFill))

            'System.IO.File.Copy(Source, Destination, True)
            'System.IO.File.Delete(Source)

            Throw New System.Exception("Problemas con el archivo FIL, bájelo nuevamente")

        End If

        ' Next


        'Loop


    End Function

    Private Function CreateDSRegistry()
        dsRegistry = New DataSet

        Dim tblReaded As New DataTable("Readed")
        Dim dcColumn As DataColumn

        tblReaded.Columns.Add("FileName", System.Type.GetType("System.String"))
        tblReaded.Columns.Add("Content", System.Type.GetType("System.String"))

        dsRegistry.Tables.Add(tblReaded)

        Dim tblPNR As New DataTable("PNR")
        tblPNR.Columns.Add("pnrLocator", System.Type.GetType("System.String"))
        tblPNR.Columns.Add("ThirdID", System.Type.GetType("System.Int32"))
        tblPNR.Columns.Add("CRS", System.Type.GetType("System.String"))
        tblPNR.Columns.Add("Operator", System.Type.GetType("System.String"))
        tblPNR.Columns.Add("Manual", System.Type.GetType("System.String"))
        dsRegistry.Tables.Add(tblPNR)

        'm1
        Dim tblPassenger As New DataTable("Passenger")
        tblPassenger.Columns.Add("Pax", System.Type.GetType("System.String"))
        tblPassenger.Columns.Add("PaxNo", System.Type.GetType("System.Int32"))
        tblPassenger.Columns.Add("CantM3", System.Type.GetType("System.Int32"))
        dsRegistry.Tables.Add(tblPassenger)

        'm2
        Dim tblTax As New DataTable("Tax")

        tblTax.Columns.Add("Mon", System.Type.GetType("System.String"))
        tblTax.Columns.Add("PaxType", System.Type.GetType("System.String"))
        tblTax.Columns.Add("TaxValue1", System.Type.GetType("System.Decimal"))
        tblTax.Columns.Add("TaxCode1", System.Type.GetType("System.String"))
        tblTax.Columns.Add("TaxValue2", System.Type.GetType("System.Decimal"))
        tblTax.Columns.Add("TaxCode2", System.Type.GetType("System.String"))
        tblTax.Columns.Add("TaxValue3", System.Type.GetType("System.Decimal"))
        tblTax.Columns.Add("TaxCode3", System.Type.GetType("System.String"))
        tblTax.Columns.Add("PaxNo", System.Type.GetType("System.Int32"))
        tblTax.Columns.Add("Boleto", System.Type.GetType("System.String"))
        tblTax.Columns.Add("M2_ForeignFare", System.Type.GetType("System.Decimal"))
        tblTax.Columns.Add("M2_ForeignFare_Currency", System.Type.GetType("System.String"))
        dsRegistry.Tables.Add(tblTax)

        'm3
        Dim tblItinerary As New DataTable("Itinerary")
        tblItinerary.Columns.Add("FlyDate", System.Type.GetType("System.DateTime"))
        tblItinerary.Columns.Add("Segment", System.Type.GetType("System.String"))
        tblItinerary.Columns.Add("Segment1", System.Type.GetType("System.String"))
        tblItinerary.Columns.Add("Aeroline", System.Type.GetType("System.String"))
        tblItinerary.Columns.Add("FlyNumber", System.Type.GetType("System.String"))
        tblItinerary.Columns.Add("fClass", System.Type.GetType("System.String"))
        dcColumn = New DataColumn
        dcColumn.DataType = System.Type.GetType("System.Int32")
        dcColumn.ColumnName = "Number"
        dcColumn.ReadOnly = False
        dcColumn.Unique = True

        tblItinerary.Columns.Add(dcColumn)

        dsRegistry.Tables.Add(tblItinerary)

        'm5
        Dim tbltKT As New DataTable("Tkt")
        tbltKT.Columns.Add("Mon", System.Type.GetType("System.String"))
        tbltKT.Columns.Add("PaxNo", System.Type.GetType("System.Int32"))
        tbltKT.Columns.Add("Aeroline", System.Type.GetType("System.String"))
        tbltKT.Columns.Add("Serie", System.Type.GetType("System.String"))
        tbltKT.Columns.Add("Numero", System.Type.GetType("System.String"))
        tbltKT.Columns.Add("Fare", System.Type.GetType("System.Decimal"))
        tbltKT.Columns.Add("Revisado", System.Type.GetType("System.Boolean"))
        tbltKT.Columns.Add("Tax1", System.Type.GetType("System.Decimal"))
        tbltKT.Columns.Add("Tax2", System.Type.GetType("System.Decimal"))
        tbltKT.Columns.Add("Tax3", System.Type.GetType("System.Decimal"))
        ' es cuando el tkt se repite solo para dar segunda forma de pago
        tbltKT.Columns.Add("blnRegisForPago", System.Type.GetType("System.Boolean"))
        tbltKT.Columns.Add("ForPag", System.Type.GetType("System.String"))
        tbltKT.Columns.Add("CodTar", System.Type.GetType("System.String"))
        tbltKT.Columns.Add("NumTar", System.Type.GetType("System.String"))
        ' D domestico F internacional
        tbltKT.Columns.Add("Tipo", System.Type.GetType("System.String"))
        tbltKT.Columns.Add("Electronico", System.Type.GetType("System.Boolean"))
        tbltKT.Columns.Add("Conjuncion", System.Type.GetType("System.Int32"))
        tbltKT.Columns.Add("TktConjuncion", System.Type.GetType("System.String"))

        dsRegistry.Tables.Add(tbltKT)
    End Function

    Private Function DataFill()
        'Dim aSlach As New Collection

        Dim aMonth As New Collection
        aMonth.Add(1, "JAN")
        aMonth.Add(2, "FEB")
        aMonth.Add(3, "MAR")
        aMonth.Add(4, "APR")
        aMonth.Add(5, "MAY")
        aMonth.Add(6, "JUN")
        aMonth.Add(7, "JUL")
        aMonth.Add(8, "AUG")
        aMonth.Add(9, "SEP")
        aMonth.Add(10, "OCT")
        aMonth.Add(11, "NOV")
        aMonth.Add(12, "DEC")

        Dim drNewRow As DataRow
        Dim drNewRow1 As DataRow
        Dim row As DataRow
        Dim strAuxiliar As String
        Dim strIdentify As String
        Dim intItemM6 As Integer
        Dim intCountM2 As Integer
        Dim intItemM2 As Integer

        If mblnLineaM2 = True Then
            For Each row In dsRegistry.Tables("Readed").Rows

                strAuxiliar = row.Item("Content")

                'Registro M0 general
                If strAuxiliar.Substring(0, 2) = "AA" Then

                    If strAuxiliar.Substring(11, 2) = "M0" Then

                        drNewRow = dsRegistry.Tables("PNR").NewRow
                        drNewRow("pnrLocator") = strAuxiliar.Substring(53, 8)

                        If strAuxiliar.Substring(13, 1) = "2" Then   ' manual
                            drNewRow("Manual") = "S"
                            mblnBoletoManual = True
                        Else
                            drNewRow("Manual") = "N"
                            mblnBoletoManual = False
                        End If

                        drNewRow("ThirdID") = Me.ThirID

                        'If Me.mblnClient7 Then
                        '    ' esta es la que debemos siempre leer
                        '    drNewRow("ThirdID") = CType(strAuxiliar.Substring(19, 7), Integer)
                        'Else
                        '    drNewRow("ThirdID") = CType(Trim(strAuxiliar.Substring(16, 3) & _
                        '         strAuxiliar.Substring(19, 7)), Integer)
                        'End If
                        drNewRow("CRS") = strAuxiliar.Substring(88, 5)
                        drNewRow("Operator") = strAuxiliar.Substring(133, 3)
                        dsRegistry.Tables("PNR").Rows.Add(drNewRow)

                    End If

                ElseIf strAuxiliar.Substring(0, 2) = "M1" Then ' registro M1 pasajeros

                    drNewRow = dsRegistry.Tables("Passenger").NewRow
                    drNewRow("Pax") = strAuxiliar.Substring(3, 30)
                    drNewRow("PaxNo") = CType(strAuxiliar.Substring(2, 2), Integer)
                    drNewRow("CantM3") = CType(strAuxiliar.Substring(124, 2), Integer)
                    dsRegistry.Tables("Passenger").Rows.Add(drNewRow)

                    ' separé la cantidad de m3 a un valor unico
                    Me.Cant3R = CType(strAuxiliar.Substring(124, 2), Integer)

                ElseIf strAuxiliar.Substring(0, 2) = "M2" Then ' registro M2 itinerario
                    intCountM2 = intCountM2 + 1

                    drNewRow = dsRegistry.Tables("Tax").NewRow
                    drNewRow("Mon") = strAuxiliar.Substring(76, 3)
                    drNewRow("PaxNo") = CType(strAuxiliar.Substring(2, 2), Integer)
                    drNewRow("PaxType") = strAuxiliar.Substring(4, 3)

                    'M2_ForeignFare 
                    drNewRow("M2_ForeignFare") = CType(strAuxiliar.Substring(37, 8), Decimal)
                    drNewRow("M2_ForeignFare_Currency") = strAuxiliar.Substring(34, 3)


                    If Trim(strAuxiliar.Substring(46, 7)) <> "" And _
                    IsNumeric(Trim(strAuxiliar.Substring(46, 7))) Then
                        drNewRow("TaxValue1") = CType(strAuxiliar.Substring(46, 7), Integer)
                    Else
                        drNewRow("TaxValue1") = 0
                    End If
                    drNewRow("TaxCode1") = strAuxiliar.Substring(53, 2)
                    If Trim(strAuxiliar.Substring(56, 7)) <> "" And _
                    IsNumeric(Trim(strAuxiliar.Substring(56, 7))) Then
                        drNewRow("TaxValue2") = CType(strAuxiliar.Substring(56, 7), Integer)
                    Else
                        drNewRow("TaxValue2") = 0
                    End If
                    drNewRow("TaxCode2") = strAuxiliar.Substring(63, 2)

                    If Trim(strAuxiliar.Substring(66, 7)) <> "" And _
                    IsNumeric(Trim(strAuxiliar.Substring(66, 7))) Then
                        drNewRow("TaxValue3") = CType(strAuxiliar.Substring(66, 7), Integer)
                    Else
                        drNewRow("TaxValue3") = 0
                    End If
                    drNewRow("TaxCode3") = strAuxiliar.Substring(73, 2)
                    drNewRow("Boleto") = strAuxiliar.Substring(Len(strAuxiliar) - 13, 12)
                    dsRegistry.Tables("Tax").Rows.Add(drNewRow)

                ElseIf strAuxiliar.Substring(0, 2) = "M3" Then ' registro M3 itinerario
                    ' eliminamos los registros raros en m3
                    'If strAuxiliar.Length > 65 Then
                    If strAuxiliar.Substring(4, 1) = "1" Then
                        drNewRow = dsRegistry.Tables("Itinerary").NewRow
                        drNewRow("FlyDate") = New Date(Year(Today()), _
                            aMonth.Item(strAuxiliar.Substring(11, 3)), _
                            CType(strAuxiliar.Substring(9, 2), Integer))
                        drNewRow("Segment") = strAuxiliar.Substring(18, 3)
                        drNewRow("Segment1") = strAuxiliar.Substring(38, 3)
                        drNewRow("Aeroline") = strAuxiliar.Substring(58, 2)
                        drNewRow("FlyNumber") = strAuxiliar.Substring(60, 5)
                        drNewRow("fClass") = strAuxiliar.Substring(65, 2)
                        drNewRow("Number") = CType(strAuxiliar.Substring(2, 2), Integer)
                        dsRegistry.Tables("Itinerary").Rows.Add(drNewRow)

                    Else
                        ' rebajamos el cantm3 en uno

                        Dim regis As Integer
                        regis = dsRegistry.Tables("Passenger").Rows.Count() - 1

                        dsRegistry.Tables("Passenger").Rows(regis).Item("CantM3") = _
                            dsRegistry.Tables("Passenger").Rows(regis).Item("CantM3") - 1

                        Me.Cant3R = Me.Cant3R - 1

                    End If

                ElseIf strAuxiliar.Substring(0, 2) = "M5" Then ' registro M5 TKT
                    'Revisa Itinerario para incluir segmentos Void
                    Call RevisarItinerario()

                    Dim intLongi As Integer
                    drNewRow = dsRegistry.Tables("Tkt").NewRow
                    drNewRow("blnRegisForPago") = False
                    drNewRow("Revisado") = False
                    drNewRow("Electronico") = False
                    drNewRow("Conjuncion") = 0
                    drNewRow("TktConjuncion") = ""

                    If strAuxiliar.Substring(7, 1) = "M" Then
                        drNewRow("blnRegisForPago") = True
                    ElseIf strAuxiliar.Substring(7, 1) = "E" Then
                        drNewRow("Revisado") = True
                    End If

                    'Or strAuxiliar.Substring(7, 1) = "A"

                    drNewRow("PaxNo") = CType(strAuxiliar.Substring(4, 2), Integer)
                    drNewRow("Aeroline") = strAuxiliar.Substring(8, 2)
                    drNewRow("Serie") = strAuxiliar.Substring(11, 4)
                    drNewRow("Numero") = strAuxiliar.Substring(15, 6)

                    Dim aSlach As New Collection
                    strAuxiliar = strAuxiliar + "/"
                    Dim intLong As Integer
                    Dim n As Integer
                    Dim cont As Integer
                    cont = 1
                    intLong = Len(strAuxiliar)

                    For n = 0 To intLong - 1

                        If strAuxiliar.Substring(n, 1) = "/" Then
                            aSlach.Add(n)
                            cont = cont + 1
                        End If
                    Next

                    ' adicionada condicion para los manuales
                    If dsRegistry.Tables("PNR").Rows(0).Item("Manual") = "N" Then

                        Dim iniStr As Integer
                        iniStr = aSlach.Item(3) - 8

                        If IsNumeric(strAuxiliar.Substring(aSlach.Item(2) + 1, 1)) = False _
                            And strAuxiliar.Substring(aSlach.Item(2) + 1, 1) <> " " Then

                            drNewRow("Mon") = strAuxiliar.Substring(aSlach.Item(2) + 1, 3)

                        End If

                        drNewRow("Fare") = CType(Trim(strAuxiliar.Substring(iniStr, 8)), Decimal)

                        If strAuxiliar.Substring(aSlach.Item(3) + 1, 3) <> "ONE" And _
                            strAuxiliar.Substring(aSlach.Item(3) + 1, 3) <> "PER" And _
                            strAuxiliar.Substring(aSlach.Item(3) + 1, 3) <> "ALL" Then
                            'hay impuesto 1


                            If IsNumeric(Trim(strAuxiliar.Substring(aSlach.Item(3) + 1, 7))) Then
                                drNewRow("Tax1") = _
                                    CType(Trim(strAuxiliar.Substring(aSlach.Item(3) + 1, 7)), Decimal)
                            Else
                                drNewRow("Tax1") = 0

                            End If

                            If strAuxiliar.Substring(aSlach.Item(4) + 1, 3) <> "ONE" And _
                                               strAuxiliar.Substring(aSlach.Item(4) + 1, 3) <> "PER" And _
                                               strAuxiliar.Substring(aSlach.Item(4) + 1, 3) <> "ALL" Then

                                ' hay impuesto 2
                                intLongi = aSlach.Item(5) - aSlach.Item(4) - 1
                                If IsNumeric(strAuxiliar.Substring(aSlach.Item(4) + 1, intLongi)) Then
                                    ' se valido pues en algunos archivos bajan con letras y sin los 7 espacios
                                    drNewRow("Tax2") = strAuxiliar.Substring(aSlach.Item(4) + 1, intLongi)

                                Else
                                    If IsNumeric(strAuxiliar.Substring(aSlach.Item(4) + 2, intLongi - 1)) Then

                                        drNewRow("Tax2") = strAuxiliar.Substring(aSlach.Item(4) + 2, intLongi - 1)

                                    End If

                                End If


                                If strAuxiliar.Substring(aSlach.Item(5) + 1, 3) <> "ONE" And _
                                                                 strAuxiliar.Substring(aSlach.Item(5) + 1, 3) <> "PER" And _
                                                                 strAuxiliar.Substring(aSlach.Item(5) + 1, 3) <> "ALL" Then
                                    ' hay impuesto 3

                                    intLongi = aSlach.Item(6) - aSlach.Item(5) - 1
                                    If IsNumeric(strAuxiliar.Substring(aSlach.Item(5) + 1, intLongi)) Then
                                        ' se valido pues en algunos archivos bajan con letras y sin los 7 espacios
                                        drNewRow("Tax3") = strAuxiliar.Substring(aSlach.Item(5) + 1, intLongi)

                                    Else

                                        If IsNumeric(strAuxiliar.Substring(aSlach.Item(5) + 2, intLongi - 1)) Then

                                            drNewRow("Tax3") = strAuxiliar.Substring(aSlach.Item(5) + 2, intLongi - 1)

                                        End If

                                    End If

                                Else
                                    drNewRow("ForPag") = strAuxiliar.Substring(aSlach.Item(6) + 1, 2)

                                    If IsNumeric(strAuxiliar.Substring(aSlach.Item(7) + 1, 1)) And _
                                    strAuxiliar.Substring(aSlach.Item(7) + 1, 1) <> "1" And _
                                     drNewRow("blnRegisForPago") = False And CType(dsRegistry.Tables("Itinerary").Rows(dsRegistry.Tables("Itinerary").Rows.Count - 1).Item("Number"), Integer) / 4 > 1 Then
                                        drNewRow("Conjuncion") = CType(strAuxiliar.Substring(aSlach.Item(7) + 1, 1), Integer)
                                    End If

                                    If strAuxiliar.Substring(aSlach.Item(6) + 1, 2) = "CC" Then

                                        drNewRow("CodTar") = strAuxiliar.Substring(aSlach.Item(6) + 3, 2)
                                        drNewRow("NumTar") = strAuxiliar.Substring(aSlach.Item(6) + 5, 16)

                                    End If
                                    drNewRow("Tipo") = strAuxiliar.Substring(aSlach.Item(8) + 1, 1)

                                    If drNewRow("Revisado") Then
                                        Dim pattern As String = "E-@(?<EXChaTKT>[0-9]*)"

                                        For Each match As Match In Regex.Matches(strAuxiliar, pattern, RegexOptions.IgnoreCase)
                                            drNewRow("TktConjuncion") = match.Groups("EXChaTKT").Value
                                        Next



                                        'If Len(strAuxiliar.Substring(aSlach.Item(8) + 1, aSlach.Item(9) - aSlach.Item(8) + 1)) > 13 Then
                                        '    drNewRow("TktConjuncion") = strAuxiliar.Substring(aSlach.Item(9) - 13, 13)
                                        'End If
                                    End If


                                    ''''''''''''''''' ver si es electronico
                                    If aSlach.Count > 8 Then

                                        If Len(strAuxiliar) > aSlach.Item(9) + 1 Then

                                            If strAuxiliar.Substring(aSlach.Item(9) + 1, 1) = "E" Then
                                                drNewRow("Electronico") = True
                                            End If

                                        End If

                                    End If
                                    ''''''''''''''''''''''''''''


                                End If

                            Else
                                drNewRow("ForPag") = strAuxiliar.Substring(aSlach.Item(5) + 1, 2)

                                If IsNumeric(strAuxiliar.Substring(aSlach.Item(6) + 1, 1)) And _
                                strAuxiliar.Substring(aSlach.Item(6) + 1, 1) <> "1" And _
                                     drNewRow("blnRegisForPago") = False And CType(dsRegistry.Tables("Itinerary").Rows(dsRegistry.Tables("Itinerary").Rows.Count - 1).Item("Number"), Integer) / 4 > 1 Then
                                    drNewRow("Conjuncion") = CType(strAuxiliar.Substring(aSlach.Item(6) + 1, 1), Integer)
                                End If

                                If strAuxiliar.Substring(aSlach.Item(5) + 1, 2) = "CC" Then

                                    drNewRow("CodTar") = strAuxiliar.Substring(aSlach.Item(5) + 3, 2)
                                    drNewRow("NumTar") = strAuxiliar.Substring(aSlach.Item(5) + 5, 16)

                                End If
                                drNewRow("Tipo") = strAuxiliar.Substring(aSlach.Item(7) + 1, 1)

                                ''''''''''''''''' ver si es electronico
                                If aSlach.Count > 7 Then

                                    If Len(strAuxiliar) > aSlach.Item(8) + 1 Then

                                        If strAuxiliar.Substring(aSlach.Item(8) + 1, 1) = "E" Then
                                            drNewRow("Electronico") = True
                                        End If

                                    End If

                                End If
                                ''''''''''''''''''''''''''''

                            End If

                        Else

                            drNewRow("ForPag") = strAuxiliar.Substring(aSlach.Item(4) + 1, 2)

                            If IsNumeric(strAuxiliar.Substring(aSlach.Item(5) + 1, 1)) And _
                            strAuxiliar.Substring(aSlach.Item(5) + 1, 1) <> "1" And _
                            drNewRow("blnRegisForPago") = False And dsRegistry.Tables("Itinerary").Rows.Count / 4 > 1 Then
                                drNewRow("Conjuncion") = CType(strAuxiliar.Substring(aSlach.Item(5) + 1, 1), Integer)
                            End If

                            If strAuxiliar.Substring(aSlach.Item(4) + 1, 2) = "CC" Then

                                drNewRow("CodTar") = strAuxiliar.Substring(aSlach.Item(4) + 3, 2)
                                drNewRow("NumTar") = strAuxiliar.Substring(aSlach.Item(4) + 5, 16)

                            End If

                            drNewRow("Tipo") = strAuxiliar.Substring(aSlach.Item(6) + 1, 1)

                            ''''''''''''''''' ver si es electronico
                            If aSlach.Count > 6 Then

                                If Len(strAuxiliar) > aSlach.Item(7) + 1 Then

                                    If strAuxiliar.Substring(aSlach.Item(7) + 1, 1) = "E" Then
                                        drNewRow("Electronico") = True
                                    End If

                                End If

                            End If


                        End If

                    Else    ' es manual *************           *       ********************
                        drNewRow("Tax3") = 0

                        Dim iniStr As Integer

                        iniStr = aSlach.Item(4) - aSlach.Item(3) - 1

                        drNewRow("Mon") = strAuxiliar.Substring(aSlach.Item(3) + 1, 3)

                        If Not IsNumeric(Mid(Trim(strAuxiliar.Substring(aSlach.Item(3) + 1, iniStr)), 1, 3)) Then
                            drNewRow("Fare") = CType(Trim(strAuxiliar.Substring(aSlach.Item(3) + 4, iniStr - 3)), Decimal)
                        Else
                            drNewRow("Fare") = CType(Trim(strAuxiliar.Substring(aSlach.Item(3) + 1, iniStr)), Decimal)
                        End If

                        iniStr = aSlach.Item(5) - aSlach.Item(4) - 1

                        If IsNumeric(Trim(strAuxiliar.Substring(aSlach.Item(4) + 1, iniStr))) Then
                            drNewRow("Tax1") = _
                                CType(Trim(strAuxiliar.Substring(aSlach.Item(4) + 1, iniStr)), Decimal)
                        Else
                            drNewRow("Tax1") = _
                                              CType(Trim(strAuxiliar.Substring(aSlach.Item(4) + 2, iniStr - 1)), Decimal)
                        End If

                        iniStr = aSlach.Item(6) - aSlach.Item(5) - 2

                        If IsNumeric(Trim(strAuxiliar.Substring(aSlach.Item(5) + 2, iniStr))) Then
                            drNewRow("Tax2") = _
                                CType(Trim(strAuxiliar.Substring(aSlach.Item(5) + 2, iniStr)), Decimal)
                        End If

                        drNewRow("ForPag") = strAuxiliar.Substring(aSlach.Item(7) + 1, 2)

                        If drNewRow("ForPag") = "CC" Then
                            drNewRow("CodTar") = strAuxiliar.Substring(aSlach.Item(7) + 3, 2)
                            drNewRow("NumTar") = strAuxiliar.Substring(aSlach.Item(7) + 5, 16)
                        End If

                        If drNewRow("Revisado") = True Then
                            drNewRow("Tipo") = strAuxiliar.Substring(aSlach.Item(10) + 1, 1)
                            drNewRow("TktConjuncion") = strAuxiliar.Substring(aSlach.Item(10) + 7, 10)
                        ElseIf Len(strAuxiliar) > aSlach.Item(8) + 5 Then
                            If drNewRow("Revisado") = False And _
                                strAuxiliar.Substring(aSlach.Item(8) + 5, 1) = "Q" Then

                                drNewRow("Tipo") = strAuxiliar.Substring(aSlach.Item(9) + 1, 1)
                                iniStr = strAuxiliar.Length - aSlach.Item(9) - 5
                                drNewRow("Tax3") = strAuxiliar.Substring(aSlach.Item(9) + 4, iniStr)
                            Else
                                If Len(strAuxiliar) < aSlach.Item(9) + 1 Then
                                    drNewRow("Tipo") = strAuxiliar.Substring(aSlach.Item(9) + 1, 1)
                                Else
                                    drNewRow("Tipo") = strAuxiliar.Substring(aSlach.Item(9) - 1, 1)
                                End If
                            End If
                        Else
                            If aSlach.Item(9) + 1 >= Len(strAuxiliar) Then
                                drNewRow("Tipo") = strAuxiliar.Substring(aSlach.Item(9) - 1, 1)
                            Else
                                drNewRow("Tipo") = strAuxiliar.Substring(aSlach.Item(9) + 1, 1)
                            End If
                        End If
                        drNewRow1 = dsRegistry.Tables("Tax").NewRow
                        drNewRow1("Mon") = drNewRow("Mon")
                        drNewRow1("PaxNo") = drNewRow("PaxNo")
                        drNewRow1("PaxType") = ""
                        drNewRow1("TaxValue1") = drNewRow("Tax1")
                        drNewRow1("TaxCode1") = "YS"
                        drNewRow1("TaxValue2") = drNewRow("Tax2")
                        drNewRow1("TaxCode2") = "CO"
                        drNewRow1("TaxValue3") = drNewRow("Tax3")
                        drNewRow1("TaxCode3") = "ZZ"
                        drNewRow1("Boleto") = drNewRow("Aeroline") + drNewRow("Serie") + drNewRow("Numero")

                        dsRegistry.Tables("Tax").Rows.Add(drNewRow1)
                    End If

                    dsRegistry.Tables("Tkt").Rows.Add(drNewRow)
                    '
                    'ElseIf strAuxiliar.Substring(0, 2) = "M8" And strAuxiliar.Substring(4, 4) = "S*TA" Then

                    '    Dim intIdSprod As Integer
                    '    Dim intIniValor As Integer
                    '    Dim intFinValor As Integer
                    '    Dim dblValor As Integer
                    '    Dim intInduser As Integer
                    '    Dim strSerie As String
                    '    Dim strNro As String
                    '    Dim strTicket As String
                    '    Dim strBusca As String
                    '    Dim objDatabase As New DataBaseCompV2.clsDbOperation
                    '    objDatabase.UDLFileWE = System.Environment.SystemDirectory & "\DatabasesConnections\" & Me.udlFile
                    '    objDatabase.SPName = "sp_GetIdsubproduct"
                    '    objDatabase.ResultType = DB_Component_V2.DataBaseCompV2.clsDbOperation.enResultType.rtNonQuery
                    '    objParameters = New Collection

                    '    AddParameter("@IdSubproduct", DbType.Int16, 0, ParameterDirection.InputOutput)

                    '    If objDatabase.ExecuteSP(objParameters) Then
                    '        intIdSprod = objParameters.Item(1).value()
                    '    End If

                    '    intIniValor = InStr(strAuxiliar, "VEF") + 4
                    '    intFinValor = InStr(intIniValor, strAuxiliar, "/")
                    '    dblValor = CDbl(strAuxiliar.Substring(intIniValor, intFinValor))

                    '    intInduser = strAuxiliar.Substring(strAuxiliar.Length - 1)
                    '    strBusca = "PaxNo = " & intInduser & ""

                    '    Dim foundRow() As DataRow = dsRegistry.Tables("Tkt").Select(strBusca)
                    '    strSerie = foundRow(0).Item("Serie")
                    '    strNro = foundRow(0).Item("Numero")
                    '    strTicket = strSerie & "-" & strNro

                    '    drNewRow = dsReserva.Tables("FileDetails").NewRow
                    '    drNewRow("SubProductId") = intIdSprod
                    '    drNewRow("FareWithTaxes") = dblValor
                    '    drNewRow("Fare") = dblValor
                    '    drNewRow("AmadeusValidationValue") = strTicket
                    '    dsReserva.Tables("FileDetails").Rows.Add(drNewRow)

                ElseIf strAuxiliar.Substring(0, 2) = "M6" Then
                    '************************************************************
                    '31/03/2009 RICOJ                                              
                    'Acondicionar descargas desde sabre para registrar todos 
                    'los impuestos que esten detallados y que existan en Integra
                    '************************************************************
                    Dim arrTaxDetail As String()
                    Dim ds As DataSet
                    Dim dr As DataRow
                    Dim strTaxCode As String
                    Dim dblTotalTax3 As Double = 0
                    Dim Patron As Regex
                    Dim iMatch As Match
                    Dim CountItem As Integer
                    'Dim strGenericTax As String = dsRegistry.Tables("Tax").Rows(intItemM6)("TaxCode3")
                    Dim strGenericTax As String = "XT" ' = dsRegistry.Tables("Tax").Rows(intItemM2)("TaxCode3")
                    Dim intCountM6 As Integer
                    Dim mintItem As Integer
                    Dim dtrRow As DataRow
                    Dim intItemTaxeGeneric As Integer
                    'Dim dtrM6() As DataRow = dsRegistry.Tables("Readed").Select("Content.Substring(0,2)= 'M6'")
                    'intCountM6 = dtrM6.GetLength(1)

                    If dsRegistry.Tables("Tax").Rows(intItemM2)("TaxCode1") = strGenericTax Then
                        intItemTaxeGeneric = 1
                    ElseIf dsRegistry.Tables("Tax").Rows(intItemM2)("TaxCode2") = strGenericTax Then
                        intItemTaxeGeneric = 2
                    ElseIf dsRegistry.Tables("Tax").Rows(intItemM2)("TaxCode3") = strGenericTax Then
                        intItemTaxeGeneric = 3
                    Else
                        strGenericTax = String.Empty
                    End If

                    intCountM6 = 0
                    For Each dtrRow In dsRegistry.Tables("Readed").Rows
                        If dtrRow.Item("Content").Substring(0, 2) = "M6" Then
                            intCountM6 = intCountM6 + 1
                        End If
                    Next


                    ds = LoadTaxes()


                    strTaxCode = String.Empty
                    For Each dr In ds.Tables(0).Rows
                        If Patron.IsMatch(dr("AmadeusCode"), "[A-Za-z]") Then
                            strTaxCode = strTaxCode + "," + dr("AmadeusCode")
                            'strTaxCode = strTaxCode + IIf(strTaxCode = "", "", "|") + dr("AmadeusCode")
                        End If
                    Next
                    If strTaxCode <> String.Empty Then strTaxCode = strTaxCode + ","

                    For mintItem = intItemM6 To (intItemM6 + intCountM2 - intCountM6)
                        Dim PaxType As String = dsRegistry.Tables("Tax").Rows(mintItem)("PaxType")

                        arrTaxDetail = Patron.Split(strAuxiliar, "END[A-Z0-9\s\.]*" + strGenericTax)

                        If (arrTaxDetail.Length > 1 And strAuxiliar.Substring(2, 3) = PaxType) Then
                            If arrTaxDetail(1).Trim() <> String.Empty Then
                                Dim strLine As String = arrTaxDetail(1)

                                dblTotalTax3 = dsRegistry.Tables("Tax").Rows(mintItem)("TaxValue3")

                                'arrTaxDetail = Patron.Split(strLine, strTaxCode)
                                arrTaxDetail = Patron.Split(strLine, "[A-Z]{2}")
                                CountItem = 0
                                'For Each iMatch In Patron.Matches(strLine, strTaxCode)
                                For Each iMatch In Patron.Matches(strLine, "[A-Z]{2}")
                                    arrTaxDetail(CountItem) = arrTaxDetail(CountItem).Replace(" ", "")
                                    If IsNumeric(arrTaxDetail(CountItem)) Then
                                        If Double.Parse(arrTaxDetail(CountItem)) > 0 Then
                                            If arrTaxDetail(CountItem).Trim() <> "" Then
                                                If strTaxCode.IndexOf("," + iMatch.Value() + ",") >= 0 Then
                                                    drNewRow = dsRegistry.Tables("Tax").NewRow
                                                    drNewRow("Mon") = dsRegistry.Tables("Tax").Rows(mintItem)("Mon")
                                                    drNewRow("PaxNo") = dsRegistry.Tables("Tax").Rows(mintItem)("PaxNo")
                                                    drNewRow("PaxType") = dsRegistry.Tables("Tax").Rows(mintItem)("PaxType")
                                                    drNewRow("TaxCode1") = ""
                                                    drNewRow("TaxValue1") = 0
                                                    drNewRow("TaxCode2") = ""
                                                    drNewRow("TaxValue2") = 0
                                                    drNewRow("TaxCode3") = iMatch.Value()
                                                    drNewRow("TaxValue3") = arrTaxDetail(CountItem)
                                                    drNewRow("Boleto") = dsRegistry.Tables("Tax").Rows(mintItem)("Boleto")
                                                    dsRegistry.Tables("Tax").Rows.Add(drNewRow)

                                                    dblTotalTax3 = dblTotalTax3 - Double.Parse(arrTaxDetail(CountItem))
                                                End If
                                            End If
                                            'CountItem = CountItem + 1
                                        End If
                                    End If
                                    CountItem = CountItem + 1
                                Next
                                'Se actualiza el tercer impuesto dado que se van a registrar los impuestos detallados
                                Try
                                    If dblTotalTax3 <> dsRegistry.Tables("Tax").Rows(mintItem)("TaxValue" & intItemTaxeGeneric) Then
                                        If Math.Abs(dblTotalTax3) <= 0.001 Then dblTotalTax3 = 0.0
                                        dsRegistry.Tables("Tax").Rows(mintItem)("TaxCode" & intItemTaxeGeneric) = "ZZ"
                                        dsRegistry.Tables("Tax").Rows(mintItem)("TaxValue" & intItemTaxeGeneric) = dblTotalTax3
                                        'End If
                                    End If
                                Catch

                                End Try

                                intItemM2 = intItemM2 + 1
                            End If
                        End If

                    Next mintItem

                    'If CountItem > 0 Then intItemM2 = intItemM2 + CountItem - 1
                    intItemM6 = intItemM6 + 1


                    'Dim arrTaxDetail As String()
                    'Dim ds As DataSet
                    'Dim dr As DataRow
                    'Dim strTaxCode As String
                    'Dim dblTotalTax3 As Double = 0
                    'Dim Patron As Regex
                    'Dim iMatch As Match
                    'Dim CountItem As Integer
                    'Dim strGenericTax As String = dsRegistry.Tables("Tax").Rows(intItemM6)("TaxCode3")
                    'Dim intCountM6 As Integer
                    'Dim mintItem As Integer
                    'Dim dtrRow As DataRow
                    ''Dim dtrM6() As DataRow = dsRegistry.Tables("Readed").Select("Content.Substring(0,2)= 'M6'")
                    ''intCountM6 = dtrM6.GetLength(1)

                    'For Each dtrRow In dsRegistry.Tables("Readed").Rows
                    '  If dtrRow.Item("Content").Substring(0, 2) = "M6" Then
                    '    intCountM6 = intCountM6 + 1
                    '  End If
                    'Next


                    'ds = LoadTaxes()
                    'For Each dr In ds.Tables(0).Rows
                    '  If Patron.IsMatch(dr("AmadeusCode"), "[A-Za-z]") Then
                    '    'If Not IsNumeric(dr("AmadeusCode")) Then
                    '    strTaxCode = strTaxCode + IIf(strTaxCode = "", "", "|") + dr("AmadeusCode")
                    '  End If
                    'Next

                    'For mintItem = intItemM6 To (intItemM6 + intCountM2 - intCountM6)
                    '  arrTaxDetail = Patron.Split(strAuxiliar, "END[A-Z0-9\s\.]*" + strGenericTax)
                    '  If (arrTaxDetail.Length > 1) Then
                    '    Dim strLine As String = arrTaxDetail(1)

                    '    dblTotalTax3 = dsRegistry.Tables("Tax").Rows(mintItem)("TaxValue3")

                    '    arrTaxDetail = Patron.Split(strLine, strTaxCode)
                    '    CountItem = 0
                    '    For Each iMatch In Patron.Matches(strLine, strTaxCode)
                    '      arrTaxDetail(CountItem) = arrTaxDetail(CountItem).Replace(" ", "")
                    '      If IsNumeric(arrTaxDetail(CountItem)) Then
                    '        If Double.Parse(arrTaxDetail(CountItem)) > 0 Then
                    '          drNewRow = dsRegistry.Tables("Tax").NewRow
                    '          drNewRow("Mon") = dsRegistry.Tables("Tax").Rows(mintItem)("Mon")
                    '          drNewRow("PaxNo") = dsRegistry.Tables("Tax").Rows(mintItem)("PaxNo")
                    '          drNewRow("PaxType") = dsRegistry.Tables("Tax").Rows(mintItem)("PaxType")
                    '          drNewRow("TaxCode1") = ""
                    '          drNewRow("TaxValue1") = 0
                    '          drNewRow("TaxCode2") = ""
                    '          drNewRow("TaxValue2") = 0
                    '          drNewRow("TaxCode3") = iMatch.Value()
                    '          drNewRow("TaxValue3") = arrTaxDetail(CountItem)
                    '          drNewRow("Boleto") = dsRegistry.Tables("Tax").Rows(mintItem)("Boleto")
                    '          dsRegistry.Tables("Tax").Rows.Add(drNewRow)

                    '          dblTotalTax3 = dblTotalTax3 - Double.Parse(arrTaxDetail(CountItem))
                    '          'CountItem = CountItem + 1
                    '        End If
                    '      End If
                    '      CountItem = CountItem + 1
                    '    Next
                    '    'Se actualiza el tercer impuesto dado que se van a registrar los impuestos detallados
                    '    If dblTotalTax3 <> dsRegistry.Tables("Tax").Rows(mintItem)("TaxValue3") Then
                    '      dsRegistry.Tables("Tax").Rows(mintItem)("TaxCode3") = "ZZ"
                    '      dsRegistry.Tables("Tax").Rows(mintItem)("TaxValue3") = dblTotalTax3
                    '    End If
                    '  End If
                    'Next mintItem

                    'intItemM6 = intItemM6 + 1


                ElseIf strAuxiliar.Substring(0, 2) = "M9" Then ' remark de cliente
                    ' 5X/-CL/1

                    Dim intLong As Integer
                    intLong = strAuxiliar.Length

                    dsRegistry.Tables("PNR").Rows(0).BeginEdit()

                    dsRegistry.Tables("PNR").Rows(0).Item("ThirdID") = _
                        CType(strAuxiliar.Substring(7, intLong - 7), Integer)

                    dsRegistry.Tables("PNR").Rows(0).EndEdit()

                End If

            Next

            '''''''''''''''''''''''''''''''''''''''''''
            Dim workRow() As DataRow
            Dim intNum As Integer
            Dim strNum As String
            Dim intNum1 As Integer
            Dim nn1 As Integer
            Dim intIndex3 As Integer
            Dim strBoleto As String
            Dim blnSiHay As Boolean
            Dim intNumeroBoletos As Integer

            workRow = dsRegistry.Tables("Tkt").Select("Conjuncion > 0")

            Dim u As Integer
            Dim i As New Integer

            If workRow.GetLength(0) > 0 Then
                For i = 0 To workRow.GetLength(0) - 1
                    intNumeroBoletos = Math.Ceiling(CType(dsRegistry.Tables("Itinerary").Rows(dsRegistry.Tables("Itinerary").Rows.Count - 1).Item("Number"), Integer) / 4) - 1

                    '          For u = 1 To CType(workRow(i).Item("Conjuncion") - 1, Integer)
                    For u = 1 To intNumeroBoletos
                        blnSiHay = False

                        strBoleto = workRow(i).Item("Aeroline") & workRow(i).Item("Serie") & workRow(i).Item("Numero")

                        For intIndex3 = 0 To dsRegistry.Tables("Tax").Rows.Count - 1
                            If dsRegistry.Tables("Tax").Rows(intIndex3).Item("Boleto") = strBoleto Then
                                blnSiHay = True
                                Exit For
                            End If
                        Next

                        If blnSiHay = True Then
                            drNewRow1 = dsRegistry.Tables("Tkt").NewRow

                            drNewRow1("blnRegisForPago") = False
                            drNewRow1("Revisado") = workRow(i).Item("Revisado")
                            drNewRow1("Electronico") = workRow(i).Item("Electronico")
                            drNewRow1("Conjuncion") = 1
                            drNewRow1("TktConjuncion") = workRow(i).Item("Serie") & workRow(i).Item("Numero")

                            drNewRow1("Mon") = workRow(i).Item("Mon")
                            drNewRow1("PaxNo") = workRow(i).Item("PaxNo")
                            drNewRow1("Aeroline") = workRow(i).Item("Aeroline")
                            drNewRow1("Serie") = workRow(i).Item("Serie")

                            intNum = CType(workRow(i).Item("Numero"), Integer)
                            intNum = intNum + u
                            strNum = Trim(CType(intNum, String))
                            intNum1 = 6 - strNum.Length
                            If intNum1 > 0 Then
                                For nn1 = 1 To intNum1
                                    strNum = "0" + strNum
                                Next
                            End If
                            drNewRow1("Numero") = strNum
                            drNewRow1("Fare") = 0
                            drNewRow1("Tax1") = 0
                            drNewRow1("Tax2") = 0
                            drNewRow1("Tax3") = 0
                            drNewRow1("ForPag") = ""
                            drNewRow1("CodTar") = ""
                            drNewRow1("NumTar") = ""
                            drNewRow1("Tipo") = workRow(i).Item("Tipo")

                            dsRegistry.Tables("Tkt").Rows.Add(drNewRow1)
                        End If
                    Next
                Next

                'Ordena los Boletos por numero
                Call RevisarBoleto()
            End If

            workRow = Nothing
            ''''''''''''''''''''''''''''''''''''''''''''''''''''''''
            If dsRegistry.Tables("Itinerary").Rows.Count > 0 Then
                '26/07/2006 Se modifica el guardar expediente por guardar en el dataset
                Call CreateDataset()
                'Me.Save()
            Else
                Throw New System.Exception("Reserva sin Itinerario Aereo")
            End If
            'Me.Save()

            dsRegistry.Tables("PNR").Clear()
            dsRegistry.Tables("Passenger").Clear()
            dsRegistry.Tables("Tax").Clear()
            dsRegistry.Tables("Itinerary").Clear()
            dsRegistry.Tables("Tkt").Clear()
        Else
            Throw New System.Exception("Reserva sin Linea de Impuestos por favor verifique")
        End If
    End Function

    Private Function CreateDataset()
        Try
            Dim drRow As DataRow
            Dim intIndex As Integer
            Dim decTax1 As Decimal
            Dim decTax2 As Decimal
            Dim decTax3 As Decimal
            Dim drRow1() As DataRow
            Dim drRow2 As DataRow
            Dim strPax As String
            Dim intLength As Integer
            Dim intCantM3 As Integer
            Dim n1 As Integer
            Dim pos As Integer
            Dim sitax As Boolean
            Dim intSupplier As Integer
            Dim dsAgyBranch As DataSet
            Dim intIndex1 As Integer
            Dim blnEsta As Boolean
            Dim intConjuntion As Integer
            Dim blnMismoBoleto As Boolean
            Dim intFiledetailsid As Integer

            If dsRegistry.Tables("Tkt").Rows.Count > 0 Then
                'Encabezado del Expediente
                drRow = Me.dsReserva.Tables("File").NewRow

                drRow(0) = 1
                drRow(1) = Now
                drRow(2) = Trim(dsRegistry.Tables("PNR").Rows(0).Item("pnrLocator"))
                drRow(3) = Me.TravelAgencyBranchID
                drRow(4) = Me.User
                drRow(5) = Me.ThirID
                drRow(6) = 1
                drRow(7) = Me.CoinIataCode
                drRow(8) = ""
                drRow(9) = Me.Observations
                drRow(10) = Me.SalesManID
                drRow(11) = Me.AgentID
                drRow(12) = Me.SalesTypeId
                drRow(13) = Me.ServiceOrder
                drRow(14) = Me.DestinationID

                Me.dsReserva.Tables("File").Rows.Add(drRow)

                intConjuntion = 1

                'Detalle del Expediente
                For intIndex = 0 To dsRegistry.Tables("Tkt").Rows.Count - 1
                    strPax = dsRegistry.Tables("Tkt").Rows(intIndex).Item("Aeroline") + dsRegistry.Tables("Tkt").Rows(intIndex).Item("Serie") + dsRegistry.Tables("Tkt").Rows(intIndex).Item("Numero")
                    blnEsta = False

                    For intIndex1 = 0 To dsRegistry.Tables("Tax").Rows.Count - 1
                        If dsRegistry.Tables("Tax").Rows(intIndex1).Item("Boleto") = strPax Or dsRegistry.Tables("Tkt").Rows(intIndex).Item("Conjuncion") = 1 Then
                            blnEsta = True
                            Exit For
                        End If
                    Next

                    blnMismoBoleto = False
                    decTax1 = 0
                    decTax2 = 0
                    decTax3 = 0

                    If blnEsta = True Then
                        If IsDBNull(dsRegistry.Tables("Tkt").Rows(intIndex).Item("Tax1")) Then
                            decTax1 = 0
                        Else
                            decTax1 = dsRegistry.Tables("Tkt").Rows(intIndex).Item("Tax1")
                        End If

                        If IsDBNull(dsRegistry.Tables("Tkt").Rows(intIndex).Item("Tax2")) Then
                            decTax2 = 0
                        Else
                            decTax2 = dsRegistry.Tables("Tkt").Rows(intIndex).Item("Tax2")
                        End If

                        If IsDBNull(dsRegistry.Tables("Tkt").Rows(intIndex).Item("Tax3")) Then
                            decTax3 = 0
                        Else
                            decTax3 = dsRegistry.Tables("Tkt").Rows(intIndex).Item("Tax3")
                        End If

                        For intIndex1 = 0 To Me.dsReserva.Tables("FileDetails").Rows.Count - 1
                            If dsRegistry.Tables("Tkt").Rows(intIndex).Item("Serie") + "-" + dsRegistry.Tables("Tkt").Rows(intIndex).Item("Numero") = Me.dsReserva.Tables("FileDetails").Rows(intIndex1).Item(4) Then
                                blnMismoBoleto = True
                                intFiledetailsid = Me.dsReserva.Tables("FileDetails").Rows(intIndex1).Item(0)
                                Me.dsReserva.Tables("FileDetails").Rows(intIndex1).Item(2) = Me.dsReserva.Tables("FileDetails").Rows(intIndex1).Item(2) + dsRegistry.Tables("Tkt").Rows(intIndex).Item("Fare") + decTax1 + decTax2 + decTax3
                                Me.dsReserva.Tables("FileDetails").Rows(intIndex1).Item(3) = Me.dsReserva.Tables("FileDetails").Rows(intIndex1).Item(3) + dsRegistry.Tables("Tkt").Rows(intIndex).Item("Fare")
                                Exit For
                            End If
                        Next

                        If blnMismoBoleto = False Then
                            drRow = Nothing

                            drRow = Me.dsReserva.Tables("FileDetails").NewRow
                            drRow(0) = intIndex + 1

                            If dsRegistry.Tables("Tkt").Rows(intIndex).Item("Tipo") = "D" Then
                                drRow(1) = 3
                            Else
                                drRow(1) = 4
                            End If

                            drRow(2) = dsRegistry.Tables("Tkt").Rows(intIndex).Item("Fare") + decTax1 + decTax2 + decTax3
                            drRow(3) = dsRegistry.Tables("Tkt").Rows(intIndex).Item("Fare")
                            drRow(4) = dsRegistry.Tables("Tkt").Rows(intIndex).Item("Serie") + "-" + dsRegistry.Tables("Tkt").Rows(intIndex).Item("Numero")
                            drRow(5) = 1
                            drRow(6) = Me.TRM


                            strPax = dsRegistry.Tables("Tkt").Rows(intIndex).Item("PaxNo")
                            drRow1 = dsRegistry.Tables("Passenger").Select("PaxNo=" & strPax)

                            If drRow1.GetLength(0) > 0 Then
                                strPax = drRow1(0).Item("Pax")
                                intCantM3 = drRow1(0).Item("CantM3")

                                If strPax <> "" Then
                                    intLength = strPax.Length

                                    For n1 = 0 To intLength - 1
                                        If strPax.Substring(n1, 1) = "/" Then
                                            pos = n1
                                            Exit For
                                        End If
                                    Next
                                End If
                            End If

                            drRow(7) = strPax.Substring(pos + 1, intLength - (pos + 1))
                            drRow(8) = strPax.Substring(1, pos - 1)

                            drRow1 = Nothing

                            drRow1 = dsRegistry.Tables("Tax").Select("PaxNo=" & dsRegistry.Tables("Tkt").Rows(intIndex).Item("PaxNo"))
                            If drRow1.GetLength(0) > 0 Then
                                drRow(9) = drRow1(0).Item("PaxType")
                                sitax = True
                                drRow("ForeignFare") = drRow1(0).Item("M2_ForeignFare")
                            Else
                                drRow(9) = ""
                                sitax = False
                            End If

                            drRow(10) = 0
                            drRow(11) = 0
                            drRow(12) = 0
                            drRow(13) = 2
                            drRow(14) = Me.DestinationID
                            drRow(15) = intIndex + 1

                            'SupplierId
                            'objDatabase = New DataBaseCompV2.clsDbOperation
                            'objDatabase.UDLFileWE = System.Environment.SystemDirectory & "\DatabasesConnections\" & mudlFile
                            'objDatabase.SPName = "sp_GetSupplierAcronym"

                            'objParameters = New Collection
                            'objDatabase.ResultType = DB_Component_V2.DataBaseCompV2.clsDbOperation.enResultType.rtNonQuery

                            'AddParameter("@strAcronym", DbType.String, dsRegistry.Tables("Tkt").Rows(intIndex).Item("Aeroline"), ParameterDirection.Input)
                            'AddParameter("@intSupplierID", DbType.Int32, 0, ParameterDirection.InputOutput)

                            'If objDatabase.ExecuteSP(objParameters) Then
                            '    If objParameters.Item(2).value = 0 Then
                            '        Throw New System.Exception("No existe Aerolinea " + dsRegistry.Tables("Tkt").Rows(intIndex).Item("Aeroline"))
                            '    Else
                            '        drRow(16) = objParameters.Item(2).value
                            '        intSupplier = objParameters.Item(2).value
                            '    End If
                            'Else
                            '    Throw New System.Exception(objDatabase.ErrorNumber.ToString + _
                            '        " " + objDatabase.ErrorDescription)
                            'End If


                            'SupplierId
                            Dim SupplierAcronym As Integer = System.Convert.ToInt32(RM_DAL.LoadSupplierAcronym(dsRegistry.Tables("Tkt").Rows(intIndex).Item("Aeroline")))
                            If SupplierAcronym = 0 Then
                                Throw New System.Exception("No existe Aerolinea " + dsRegistry.Tables("Tkt").Rows(intIndex).Item("Aeroline"))
                            Else
                                drRow(16) = SupplierAcronym
                                intSupplier = SupplierAcronym
                            End If


                            ' Adiciona Nombre del proveedor
                            ' DUQUER, 15/04/2009
                            'Dim lSupplier As New clsSuppliers
                            'lSupplier.UdlFileName = mudlFile
                            'lSupplier.ID = intSupplier
                            'lSupplier.Load()

                            Dim lSupplier As DataTable = RM_DAL.LoadSupplier(intSupplier)

                            drRow("SupplierName") = String.Format("{0} {1}", lSupplier.Rows(0)("FirstName"), lSupplier.Rows(0)("LastName"))

                            'objDatabase = Nothing
                            drRow(17) = 2
                            drRow(18) = "-"
                            drRow(19) = "-"
                            drRow(20) = "-"
                            drRow(21) = 0
                            drRow(22) = Now
                            drRow(23) = 0
                            drRow(24) = 1
                            'drRow(25) = 0
                            drRow(26) = ""
                            'drRow(27) = CDec(mstrTarifaMaxima)
                            'drRow(28) = CDec(mstrTarifaMinima)
                            'drRow(29) = 0
                            'drRow(30) = "-"

                            Me.dsReserva.Tables("FileDetails").Rows.Add(drRow)

                            'Impuestos Asociados a este expediente
                            strPax = dsRegistry.Tables("Tkt").Rows(intIndex).Item("Aeroline") + dsRegistry.Tables("Tkt").Rows(intIndex).Item("Serie") + dsRegistry.Tables("Tkt").Rows(intIndex).Item("Numero")
                            Call Impuestos(intIndex + 1, strPax)

                            'Boletos
                            drRow2 = Nothing

                            drRow2 = Me.dsReserva.Tables("Ticket").NewRow

                            drRow2(0) = intIndex + 1
                            drRow2(1) = intIndex + 1
                            drRow2(2) = intSupplier
                            drRow2(3) = dsRegistry.Tables("Tkt").Rows(intIndex).Item("Serie")
                            drRow2(4) = dsRegistry.Tables("Tkt").Rows(intIndex).Item("Numero")
                            If dsRegistry.Tables("Tkt").Rows(intIndex).Item("Conjuncion") = 1 And dsRegistry.Tables("Tkt").Rows(intIndex).Item("Fare") + decTax1 + decTax2 + decTax3 = 0 Then
                                drRow2(5) = dsRegistry.Tables("Tkt").Rows(intIndex).Item("Conjuncion")
                            Else
                                drRow2(5) = 0
                            End If

                            drRow2(6) = dsRegistry.Tables("Tkt").Rows(intIndex).Item("Revisado")
                            drRow2(7) = dsRegistry.Tables("Tkt").Rows(intIndex).Item("Electronico")
                            drRow2(8) = intIndex + 1

                            If dsRegistry.Tables("Tkt").Rows(intIndex).Item("Conjuncion") = 1 Then
                                drRow2(9) = dsRegistry.Tables("Tkt").Rows(intIndex).Item("TktConjuncion")
                            Else
                                drRow2(9) = ""
                            End If
                            drRow2(10) = 0
                            drRow2(11) = -1


                            'objDatabase = New DataBaseCompV2.clsDbOperation

                            'objDatabase.UDLFileWE = System.Environment.SystemDirectory & "\DatabasesConnections\" & mudlFile

                            'objDatabase.SPName = "sp_LoadAgencyBranch"
                            'objDatabase.ResultType = DB_Component_V2.DataBaseCompV2.clsDbOperation.enResultType.rtDataset
                            'objParameters = New Collection

                            'AddParameter("@intID", DbType.Int32, Me.TravelAgencyBranchID, ParameterDirection.Input)

                            'If objDatabase.ExecuteSP(objParameters) Then
                            '    dsAgyBranch = objDatabase.Dataset
                            '    If Not IsNothing(dsAgyBranch) Then
                            '        If dsAgyBranch.Tables(0).Rows.Count <> 0 Then
                            '            drRow2(12) = dsAgyBranch.Tables(0).Rows(0).Item("IataCode")
                            '        End If
                            '    End If
                            'Else
                            '    Throw New System.Exception(objDatabase.ErrorNumber.ToString + " " + objDatabase.ErrorDescription)
                            'End If


                            'IATA code
                            dsAgyBranch = RM_DAL.LoadAgencyBranch(Me.TravelAgencyBranchID)
                            If Not IsNothing(dsAgyBranch) Then
                                If dsAgyBranch.Tables(0).Rows.Count <> 0 Then
                                    drRow2(12) = dsAgyBranch.Tables(0).Rows(0).Item("IataCode")
                                End If
                            End If



                            dsAgyBranch = Nothing

                            drRow2(13) = 0

                            Me.dsReserva.Tables("Ticket").Rows.Add(drRow2)

                            If dsRegistry.Tables("Tkt").Rows(intIndex).Item("Conjuncion") = 1 Then
                                drRow2 = Nothing
                                drRow2 = Me.dsReserva.Tables("SecondTicket").NewRow

                                drRow2(0) = intIndex + 1
                                drRow2(1) = dsRegistry.Tables("Tkt").Rows(intIndex).Item("TktConjuncion")
                                drRow2(2) = 0
                                drRow2(3) = 0
                                drRow2(4) = intIndex + 1

                                Me.dsReserva.Tables("SecondTicket").Rows.Add(drRow2)

                            ElseIf dsRegistry.Tables("Tkt").Rows(intIndex).Item("Revisado") Then
                                drRow2 = Nothing
                                drRow2 = Me.dsReserva.Tables("SecondTicket").NewRow
                                drRow2(0) = intIndex + 1
                                drRow2(1) = dsRegistry.Tables("Tkt").Rows(intIndex).Item("TktConjuncion")
                                drRow2(2) = 0
                                drRow2(3) = 0
                                drRow2(4) = intIndex + 1

                                Me.dsReserva.Tables("SecondTicket").Rows.Add(drRow2)
                            End If

                            'Itinerarios
                            If dsRegistry.Tables("Tkt").Rows(intIndex).Item("Conjuncion") = 1 And dsRegistry.Tables("Tkt").Rows(intIndex).Item("Fare") + decTax1 + decTax2 + decTax3 = 0 Then
                                intConjuntion = intConjuntion + 1
                            End If

                            If dsRegistry.Tables("Tkt").Rows(intIndex).Item("Conjuncion") = 1 And dsRegistry.Tables("Tkt").Rows(intIndex).Item("Fare") + decTax1 + decTax2 + decTax3 = 0 Then
                                Call Itinerario(intIndex + 1, dsRegistry.Tables("Tkt").Rows(intIndex).Item("Aeroline"), intConjuntion, dsRegistry.Tables("Tkt").Rows(intIndex).Item("Conjuncion"))
                            Else
                                Call Itinerario(intIndex + 1, dsRegistry.Tables("Tkt").Rows(intIndex).Item("Aeroline"), intConjuntion, 0)
                                intConjuntion = 1
                            End If

                            'Pagos
                            drRow2 = Nothing
                            drRow2 = Me.dsReserva.Tables("Payments").NewRow

                            drRow2(0) = intIndex + 1
                            drRow2(1) = intIndex + 1
                            drRow2(3) = dsRegistry.Tables("Tkt").Rows(intIndex).Item("Fare") + decTax1 + decTax2 + decTax3

                            If dsRegistry.Tables("Tkt").Rows(intIndex).Item("ForPag") = "CC" Then
                                drRow2(2) = 1

                                'PaymentCardId
                                'objDatabase = New DataBaseCompV2.clsDbOperation
                                'objDatabase.UDLFileWE = System.Environment.SystemDirectory & "\DatabasesConnections\" & mudlFile

                                'objDatabase.SPName = "sp_GetPaymentMethod"
                                'objParameters = New Collection
                                'objDatabase.ResultType = DB_Component_V2.DataBaseCompV2.clsDbOperation.enResultType.rtNonQuery

                                'AddParameter("@intCustomerID", DbType.Int32, Me.ThirID, ParameterDirection.Input)
                                'AddParameter("@strCodTar", DbType.String, dsRegistry.Tables("Tkt").Rows(intIndex).Item("CodTar"), ParameterDirection.Input)
                                'AddParameter("@strNumTar", DbType.String, dsRegistry.Tables("Tkt").Rows(intIndex).Item("NumTar"), ParameterDirection.Input)
                                'AddParameter("@strPax", DbType.String, dsRegistry.Tables("Passenger").Rows(dsRegistry.Tables("Tkt").Rows(intIndex).Item("PaxNo") - 1).Item("Pax"), _
                                '    ParameterDirection.Input)
                                'AddParameter("@intPaymentID", DbType.Int32, 0, ParameterDirection.InputOutput)

                                drRow2(4) = RM_DAL.LoadPaymentMethod(Me.ThirID, dsRegistry.Tables("Tkt").Rows(intIndex).Item("CodTar"), dsRegistry.Tables("Tkt").Rows(intIndex).Item("NumTar"), dsRegistry.Tables("Passenger").Rows(dsRegistry.Tables("Tkt").Rows(intIndex).Item("PaxNo") - 1).Item("Pax"))


                                'If objDatabase.ExecuteSP(objParameters) Then
                                '     = objParameters.Item(5).value
                                'Else
                                '    Throw New System.Exception(objDatabase.ErrorNumber.ToString + objDatabase.ErrorDescription)
                                'End If
                                'objDatabase = Nothing

                                drRow2(7) = "Tarjeta de Credito"
                            Else
                                drRow2(2) = 2
                                drRow2(4) = 0
                                drRow2(7) = "Efectivo"
                            End If

                            drRow2(5) = ""
                            drRow2(6) = intIndex + 1
                            drRow2(8) = ""
                            If IsDBNull(dsRegistry.Tables("Tkt").Rows(intIndex).Item("NumTar")) Then
                                drRow2(9) = ""
                            Else
                                drRow2(9) = dsRegistry.Tables("Tkt").Rows(intIndex).Item("NumTar")
                            End If
                            Me.dsReserva.Tables("Payments").Rows.Add(drRow2)
                        Else
                            'Pagos forma diferente
                            drRow2 = Nothing
                            drRow2 = Me.dsReserva.Tables("Payments").NewRow

                            drRow2(0) = intIndex + 1
                            drRow2(1) = intFiledetailsid
                            drRow2(3) = dsRegistry.Tables("Tkt").Rows(intIndex).Item("Fare") + decTax1 + decTax2 + decTax3

                            If dsRegistry.Tables("Tkt").Rows(intIndex).Item("ForPag") = "CC" Then
                                drRow2(2) = 1

                                'PaymentCardId
                                'objDatabase = New DataBaseCompV2.clsDbOperation
                                'objDatabase.UDLFileWE = System.Environment.SystemDirectory & "\DatabasesConnections\" & mudlFile

                                'objDatabase.SPName = "sp_GetPaymentMethod"
                                'objParameters = New Collection
                                'objDatabase.ResultType = DB_Component_V2.DataBaseCompV2.clsDbOperation.enResultType.rtNonQuery

                                'AddParameter("@intCustomerID", DbType.Int32, Me.ThirID, ParameterDirection.Input)
                                'AddParameter("@strCodTar", DbType.String, dsRegistry.Tables("Tkt").Rows(intIndex).Item("CodTar"), ParameterDirection.Input)
                                'AddParameter("@strNumTar", DbType.String, dsRegistry.Tables("Tkt").Rows(intIndex).Item("NumTar"), ParameterDirection.Input)
                                'AddParameter("@strPax", DbType.String, dsRegistry.Tables("Passenger").Rows(dsRegistry.Tables("Tkt").Rows(intIndex).Item("PaxNo") - 1).Item("Pax"), _
                                '    ParameterDirection.Input)
                                'AddParameter("@intPaymentID", DbType.Int32, 0, ParameterDirection.InputOutput)

                                drRow2(4) = RM_DAL.LoadPaymentMethod(Me.ThirID, dsRegistry.Tables("Tkt").Rows(intIndex).Item("CodTar"), dsRegistry.Tables("Tkt").Rows(intIndex).Item("NumTar"), dsRegistry.Tables("Passenger").Rows(dsRegistry.Tables("Tkt").Rows(intIndex).Item("PaxNo") - 1).Item("Pax"))

                                'If objDatabase.ExecuteSP(objParameters) Then
                                '    drRow2(4) = objParameters.Item(5).value
                                'Else
                                '    Throw New System.Exception(objDatabase.ErrorNumber.ToString + objDatabase.ErrorDescription)
                                'End If
                                ' objDatabase = Nothing

                                drRow2(7) = "Tarjeta de Credito"
                            Else
                                drRow2(2) = 2
                                drRow2(4) = 0
                                drRow2(7) = "Efectivo"
                            End If

                            drRow2(5) = ""
                            drRow2(6) = intFiledetailsid
                            drRow2(8) = ""
                            If IsDBNull(dsRegistry.Tables("Tkt").Rows(intIndex).Item("NumTar")) Then
                                drRow2(9) = ""
                            Else
                                drRow2(9) = dsRegistry.Tables("Tkt").Rows(intIndex).Item("NumTar")
                            End If
                            Me.dsReserva.Tables("Payments").Rows.Add(drRow2)
                        End If
                    End If
                Next
            Else
                Throw New System.Exception("Reserva sin Tiquete por favor verifique")
            End If
        Catch ex As Exception

        End Try
    End Function

    Private Sub RevisarBoleto()
        Dim intIndex As Integer
        Dim intNumero As Integer
        Dim drRow As DataRow
        Dim dvView As DataView
        Dim drRow1() As DataRow
        Dim dtDataTable As DataTable
        Dim intIndex1 As Integer

        dtDataTable = dsRegistry.Tables("Tkt").Clone

        For intIndex = 0 To dsRegistry.Tables("Tkt").Rows.Count - 1
            drRow = dtDataTable.NewRow

            drRow("Mon") = dsRegistry.Tables("Tkt").Rows(intIndex).Item("Mon")
            drRow("PaxNo") = dsRegistry.Tables("Tkt").Rows(intIndex).Item("PaxNo")
            drRow("Aeroline") = dsRegistry.Tables("Tkt").Rows(intIndex).Item("Aeroline")
            drRow("Serie") = dsRegistry.Tables("Tkt").Rows(intIndex).Item("Serie")
            drRow("Numero") = dsRegistry.Tables("Tkt").Rows(intIndex).Item("Numero")
            drRow("Fare") = dsRegistry.Tables("Tkt").Rows(intIndex).Item("Fare")
            drRow("Revisado") = dsRegistry.Tables("Tkt").Rows(intIndex).Item("Revisado")
            drRow("Tax1") = dsRegistry.Tables("Tkt").Rows(intIndex).Item("Tax1")
            drRow("Tax2") = dsRegistry.Tables("Tkt").Rows(intIndex).Item("Tax2")
            drRow("Tax3") = dsRegistry.Tables("Tkt").Rows(intIndex).Item("Tax3")
            drRow("blnRegisForPago") = dsRegistry.Tables("Tkt").Rows(intIndex).Item("blnRegisForPago")
            drRow("ForPag") = dsRegistry.Tables("Tkt").Rows(intIndex).Item("ForPag")
            drRow("CodTar") = dsRegistry.Tables("Tkt").Rows(intIndex).Item("CodTar")
            drRow("NumTar") = dsRegistry.Tables("Tkt").Rows(intIndex).Item("NumTar")
            drRow("Tipo") = dsRegistry.Tables("Tkt").Rows(intIndex).Item("Tipo")
            drRow("Electronico") = dsRegistry.Tables("Tkt").Rows(intIndex).Item("Electronico")
            drRow("Conjuncion") = dsRegistry.Tables("Tkt").Rows(intIndex).Item("Conjuncion")
            drRow("TktConjuncion") = dsRegistry.Tables("Tkt").Rows(intIndex).Item("TktConjuncion")

            dtDataTable.Rows.Add(drRow)
        Next

        dvView = New DataView(dtDataTable)

        intNumero = CType(dsRegistry.Tables("Tkt").Rows(0).Item("Numero"), Integer)

        dsRegistry.Tables("Tkt").Clear()

        drRow = Nothing

        For intIndex = 0 To dtDataTable.Rows.Count - 1
            drRow1 = dtDataTable.Select("Numero=" & CStr(intNumero))

            For intIndex1 = 0 To drRow1.GetLength(0) - 1
                drRow = dsRegistry.Tables("Tkt").NewRow
                drRow("Mon") = drRow1(intIndex1).Item("Mon")
                drRow("PaxNo") = drRow1(intIndex1).Item("PaxNo")
                drRow("Aeroline") = drRow1(intIndex1).Item("Aeroline")
                drRow("Serie") = drRow1(intIndex1).Item("Serie")
                drRow("Numero") = drRow1(intIndex1).Item("Numero")
                drRow("Fare") = drRow1(intIndex1).Item("Fare")
                drRow("Revisado") = drRow1(intIndex1).Item("Revisado")
                drRow("Tax1") = drRow1(intIndex1).Item("Tax1")
                drRow("Tax2") = drRow1(intIndex1).Item("Tax2")
                drRow("Tax3") = drRow1(intIndex1).Item("Tax3")
                drRow("blnRegisForPago") = drRow1(intIndex1).Item("blnRegisForPago")
                drRow("ForPag") = drRow1(intIndex1).Item("ForPag")
                drRow("CodTar") = drRow1(intIndex1).Item("CodTar")
                drRow("NumTar") = drRow1(intIndex1).Item("NumTar")
                drRow("Tipo") = drRow1(intIndex1).Item("Tipo")
                drRow("Electronico") = drRow1(intIndex1).Item("Electronico")
                drRow("Conjuncion") = drRow1(intIndex1).Item("Conjuncion")
                drRow("TktConjuncion") = drRow1(intIndex1).Item("TktConjuncion")

                dsRegistry.Tables("Tkt").Rows.Add(drRow)
                drRow = Nothing
            Next

            intNumero = intNumero + 1
        Next
    End Sub

    Private Sub RevisarItinerario()
        Dim intIndex As Integer
        Dim intNumero As Integer
        Dim drRow As DataRow
        Dim dvView As DataView
        Dim drRow1() As DataRow
        Dim intIndex1 As Integer
        Dim intIndex2 As Integer
        Dim dtDataTable As DataTable


        dvView = New DataView(dsRegistry.Tables("Itinerary"))

        For intIndex = 0 To dvView.Table.Rows.Count - 1
            If intIndex < dvView.Table.Rows.Count - 1 Then
                If CType(dvView.Table.Rows(intIndex).Item("Number"), Integer) + 1 < CType(dvView.Table.Rows(intIndex + 1).Item("Number"), Integer) Or _
                   (UCase(dvView.Table.Rows(intIndex).Item("Segment1")) <> UCase(dvView.Table.Rows(intIndex + 1).Item("Segment")) And _
                    UCase(dvView.Table.Rows(intIndex + 1).Item("Segment")) <> "000" And UCase(dvView.Table.Rows(intIndex).Item("Segment")) <> "000") Then
                    drRow = dsRegistry.Tables("Itinerary").NewRow
                    drRow(0) = dvView.Table.Rows(intIndex).Item("FlyDate")
                    drRow(1) = "000"
                    drRow(2) = "000"
                    drRow(3) = dvView.Table.Rows(intIndex).Item("Aeroline")
                    drRow(4) = ""
                    drRow(5) = ""
                    drRow(6) = CType(dvView.Table.Rows(intIndex).Item("Number"), Integer) + 1

                    If CType(dvView.Table.Rows(intIndex).Item("Number"), Integer) + 1 = CType(dvView.Table.Rows(intIndex + 1).Item("Number"), Integer) Then
                        intNumero = dsRegistry.Tables("Itinerary").Rows(dsRegistry.Tables("Itinerary").Rows.Count - 1).Item("Number")
                        intIndex2 = dsRegistry.Tables("Itinerary").Rows.Count - 1

                        For intIndex1 = intIndex + 1 To dsRegistry.Tables("Itinerary").Rows.Count - 1
                            dsRegistry.Tables("Itinerary").Rows(intIndex2).Item("Number") = intNumero + 1
                            intNumero -= 1
                            intIndex2 -= 1
                        Next
                    End If

                    dsRegistry.Tables("Itinerary").Rows.Add(drRow)

                    Call OrdenarDataset()
                    intIndex = 0
                End If
            End If
        Next
    End Sub

    Private Sub OrdenarDataset()
        Dim intIndex As Integer
        Dim drRow As DataRow
        Dim drRow1() As DataRow
        Dim dtDataTable As DataTable

        dtDataTable = dsRegistry.Tables("Itinerary").Clone

        For intIndex = 0 To dsRegistry.Tables("Itinerary").Rows.Count - 1
            drRow = dtDataTable.NewRow
            drRow(0) = dsRegistry.Tables("Itinerary").Rows(intIndex).Item("FlyDate")
            drRow(1) = dsRegistry.Tables("Itinerary").Rows(intIndex).Item("Segment")
            drRow(2) = dsRegistry.Tables("Itinerary").Rows(intIndex).Item("Segment1")
            drRow(3) = dsRegistry.Tables("Itinerary").Rows(intIndex).Item("Aeroline")
            drRow(4) = dsRegistry.Tables("Itinerary").Rows(intIndex).Item("FlyNumber")
            drRow(5) = dsRegistry.Tables("Itinerary").Rows(intIndex).Item("fClass")
            drRow(6) = dsRegistry.Tables("Itinerary").Rows(intIndex).Item("Number")

            dtDataTable.Rows.Add(drRow)

            drRow = Nothing
        Next

        dsRegistry.Tables("Itinerary").Clear()

        For intIndex = 0 To dtDataTable.Rows.Count
            drRow1 = dtDataTable.Select("number=" & CStr(intIndex + 1))
            If drRow1.GetLength(0) > 0 Then
                drRow = dsRegistry.Tables("Itinerary").NewRow
                drRow(0) = drRow1(0).Item("FlyDate")
                drRow(1) = drRow1(0).Item("Segment")
                drRow(2) = drRow1(0).Item("Segment1")
                drRow(3) = drRow1(0).Item("Aeroline")
                drRow(4) = drRow1(0).Item("FlyNumber")
                drRow(5) = drRow1(0).Item("fClass")
                drRow(6) = drRow1(0).Item("Number")

                dsRegistry.Tables("Itinerary").Rows.Add(drRow)
                drRow = Nothing
            End If
        Next
    End Sub

    Private Sub Impuestos(ByVal intFiledetailsID As Integer, ByVal strBoleto As String)
        Dim drRow As DataRow
        Dim intIndex As Integer
        Dim strTaxName As String
        Dim intCount As Integer

        For intIndex = 0 To dsRegistry.Tables("Tax").Rows.Count - 1
            If dsRegistry.Tables("Tax").Rows(intIndex).Item("Boleto") = strBoleto Then
                If dsRegistry.Tables("Tax").Rows(intIndex).Item("Taxvalue1") > 0 Then
                    If Me.dsReserva.Tables("FileTaxes").Rows.Count > 0 Then
                        intCount = Me.dsReserva.Tables("FileTaxes").Rows.Count
                    Else
                        intCount = 0
                    End If

                    strTaxName = TaxName(dsRegistry.Tables("Tax").Rows(intIndex).Item("TaxCode1"))

                    drRow = Me.dsReserva.Tables("FileTaxes").NewRow
                    drRow(0) = intCount + 1

                    If mblnOtherTaxes = False Then
                        drRow(1) = dsRegistry.Tables("Tax").Rows(intIndex).Item("TaxCode1")
                    Else
                        drRow(1) = "ZZ"
                    End If

                    drRow(2) = dsRegistry.Tables("Tax").Rows(intIndex).Item("Taxvalue1")
                    drRow(3) = intFiledetailsID
                    drRow(4) = intFiledetailsID
                    drRow(5) = strTaxName

                    Me.dsReserva.Tables("FileTaxes").Rows.Add(drRow)
                End If

                drRow = Nothing

                If Not IsDBNull(dsRegistry.Tables("Tax").Rows(intIndex).Item("Taxvalue2")) Then
                    If dsRegistry.Tables("Tax").Rows(intIndex).Item("Taxvalue2") > 0 Then
                        If Me.dsReserva.Tables("FileTaxes").Rows.Count > 0 Then
                            intCount = Me.dsReserva.Tables("FileTaxes").Rows.Count
                        Else
                            intCount = 0
                        End If

                        strTaxName = TaxName(dsRegistry.Tables("Tax").Rows(intIndex).Item("TaxCode2"))
                        drRow = Me.dsReserva.Tables("FileTaxes").NewRow
                        drRow(0) = intCount + 1

                        If mblnOtherTaxes = False Then
                            drRow(1) = dsRegistry.Tables("Tax").Rows(intIndex).Item("TaxCode2")
                        Else
                            drRow(1) = "ZZ"
                        End If

                        drRow(2) = dsRegistry.Tables("Tax").Rows(intIndex).Item("Taxvalue2")
                        drRow(3) = intFiledetailsID
                        drRow(4) = intFiledetailsID
                        drRow(5) = strTaxName

                        Me.dsReserva.Tables("FileTaxes").Rows.Add(drRow)
                    End If

                    drRow = Nothing
                End If


                If Not IsDBNull(dsRegistry.Tables("Tax").Rows(intIndex).Item("Taxvalue3")) Then
                    If dsRegistry.Tables("Tax").Rows(intIndex).Item("Taxvalue3") > 0 Then
                        If Me.dsReserva.Tables("FileTaxes").Rows.Count > 0 Then
                            intCount = Me.dsReserva.Tables("FileTaxes").Rows.Count
                        Else
                            intCount = 0
                        End If

                        strTaxName = TaxName(dsRegistry.Tables("Tax").Rows(intIndex).Item("TaxCode3"))
                        drRow = Me.dsReserva.Tables("FileTaxes").NewRow
                        drRow(0) = intCount + 1

                        If mblnOtherTaxes = False Then
                            drRow(1) = dsRegistry.Tables("Tax").Rows(intIndex).Item("TaxCode3")
                        Else
                            drRow(1) = "ZZ"
                        End If

                        drRow(2) = dsRegistry.Tables("Tax").Rows(intIndex).Item("Taxvalue3")
                        drRow(3) = intFiledetailsID
                        drRow(4) = intFiledetailsID
                        drRow(5) = strTaxName

                        Me.dsReserva.Tables("FileTaxes").Rows.Add(drRow)
                    End If
                End If
            End If
        Next
    End Sub

    Private Function TaxName(ByVal strTaxCode As String) As String
        Dim ds As DataSet
        Dim dr() As DataRow
        Const FIXTAXCODE As String = "ZZ"

        ds = LoadTaxes()
        dr = ds.Tables(0).Select("AmadeusCode='" & strTaxCode & "'")

        If dr.GetLength(0) > 0 Then
            mblnOtherTaxes = False
            Return dr(0).Item("Name")
        Else
            dr = ds.Tables(0).Select("AmadeusCode='" & FIXTAXCODE & "'")
            If dr.GetLength(0) > 0 Then
                mblnOtherTaxes = True
                Return dr(0).Item("Name")
            End If
        End If
    End Function

    Private Function LoadTaxes1() As DataSet
        Dim odb As New DB_Component_V2.DataBaseCompV2.clsDbOperation
        Dim ds As DataSet

        odb.UDLFileWE = System.Environment.SystemDirectory & "/databasesconnections/" & Me.udlFile
        odb.SPName = "sp_listTaxes"
        odb.ResultType = DB_Component_V2.DataBaseCompV2.clsDbOperation.enResultType.rtDataset
        oParams = New Collection

        AddOParameter("@intTypeID", 0, DbType.Int64)
        AddOParameter("@strName ", "", DbType.String)

        If odb.ExecuteSP(oParams) Then
            Return odb.Dataset
        Else
            Return Nothing
        End If
    End Function
    Private Function LoadTaxes() As DataSet
        Try

            Return RM_DAL.Loadtaxes()


            'MsgBox("dsfsdfs")
            'Dim odb As New DB_Component_V2.DataBaseCompV2.clsDbOperation
            'Dim ds As DataSet
            ''objDatabase = New DB_Component_V2.DataBaseCompV2.clsDbOperation
            'odb.UDLFileWE = System.Environment.SystemDirectory & "/databasesconnections/" & Me.udlFile
            'odb.SPName = "sp_listTaxes"
            'odb.ResultType = DB_Component_V2.DataBaseCompV2.clsDbOperation.enResultType.rtDataset
            'oParams = New Collection

            'AddOParameter("@intTypeID", 0, DbType.Int64)
            'AddOParameter("@strName ", "", DbType.String)

            'If odb.ExecuteSP(oParams) Then
            '    Return odb.Dataset
            'Else
            '    Return Nothing
            'End If
        Catch ex As Exception

        End Try
    End Function
    Private Sub Itinerario(ByVal intFileDetailsID As Integer, _
                           ByVal strAerolinea As String, _
                           ByVal intConjuntion As Integer, _
                           ByVal bConjuntedSegments As Integer)
        Dim drRow As DataRow
        Dim intIndex As Integer
        Dim intClassID As Integer
        Dim intCount As Integer
        Dim intIndex1 As Integer
        Dim intIndex2 As Integer
        Dim blnsiHay As Boolean

        If Me.dsReserva.Tables("Itinerary").Rows.Count > 0 Then
            intCount = Me.dsReserva.Tables("Itinerary").Rows.Count
        Else
            intCount = 0
        End If

        If bConjuntedSegments = 1 Then
            intIndex1 = (4 * intConjuntion) - 4
        End If


        For intIndex = intIndex1 To dsRegistry.Tables("Itinerary").Rows.Count - 1
            blnsiHay = False

            For intIndex2 = 0 To dsRegistry.Tables("Tax").Rows.Count - 1
                If dsRegistry.Tables("Itinerary").Rows(intIndex).Item("Aeroline") = strAerolinea Then
                    blnsiHay = True
                    Exit For
                End If
            Next

            If bConjuntedSegments = 0 And intIndex < 4 Then
                If blnsiHay = True Then
                    If (dsRegistry.Tables("Itinerary").Rows(intIndex).Item("Aeroline") = strAerolinea) Then
                        drRow = Me.dsReserva.Tables("Itinerary").NewRow
                        drRow(0) = intCount + 1

                        'class
                        'objDatabase = New DataBaseCompV2.clsDbOperation
                        'objDatabase.UDLFileWE = System.Environment.SystemDirectory & "\DatabasesConnections\" & mudlFile
                        'objDatabase.SPName = "sp_GetAirClass"

                        'objParameters = New Collection
                        'objDatabase.ResultType = DB_Component_V2.DataBaseCompV2.clsDbOperation.enResultType.rtNonQuery
                        'AddParameter("@strName", DbType.String, _
                        '    dsRegistry.Tables("Itinerary").Rows(intIndex).Item("fClass"), _
                        '    ParameterDirection.Input)
                        'AddParameter("@intClassID", DbType.Int32, 0, ParameterDirection.InputOutput)

                        Dim ClassID As Object = RM_DAL.LoadAirClass(dsRegistry.Tables("Itinerary").Rows(intIndex).Item("fClass"))

                        intClassID = 0

                        If Not IsDBNull(ClassID) Then
                            intClassID = System.Convert.ToInt32(RM_DAL.LoadAirClass(dsRegistry.Tables("Itinerary").Rows(intIndex).Item("fClass")))
                        End If




                        'If objDatabase.ExecuteSP(objParameters) Then
                        '    intClassID = objParameters.Item(2).value
                        'Else
                        '    Throw New System.Exception(objDatabase.ErrorNumber.ToString + " " + objDatabase.ErrorDescription)
                        'End If
                        'objDatabase = Nothing

                        drRow(1) = intClassID
                        drRow(2) = dsRegistry.Tables("Itinerary").Rows(intIndex).Item("FlyDate")
                        drRow(3) = dsRegistry.Tables("Itinerary").Rows(intIndex).Item("FlyDate")
                        drRow(4) = dsRegistry.Tables("Itinerary").Rows(intIndex).Item("FlyNumber")
                        drRow(5) = intFileDetailsID
                        drRow(6) = dsRegistry.Tables("Itinerary").Rows(intIndex).Item("Segment")
                        drRow(7) = dsRegistry.Tables("Itinerary").Rows(intIndex).Item("Segment1")
                        drRow(8) = 0
                        drRow(9) = intFileDetailsID
                        drRow(10) = dsRegistry.Tables("Itinerary").Rows(intIndex).Item("fClass")

                        Me.dsReserva.Tables("Itinerary").Rows.Add(drRow)

                        drRow = Nothing
                    End If
                Else
                    drRow = Me.dsReserva.Tables("Itinerary").NewRow
                    drRow(0) = intCount + 1

                    'class
                    'objDatabase = New DataBaseCompV2.clsDbOperation
                    'objDatabase.UDLFileWE = System.Environment.SystemDirectory & "\DatabasesConnections\" & mudlFile
                    'objDatabase.SPName = "sp_GetAirClass"

                    'objParameters = New Collection
                    'objDatabase.ResultType = DB_Component_V2.DataBaseCompV2.clsDbOperation.enResultType.rtNonQuery
                    'AddParameter("@strName", DbType.String, _
                    '    dsRegistry.Tables("Itinerary").Rows(intIndex).Item("fClass"), _
                    '    ParameterDirection.Input)
                    'AddParameter("@intClassID", DbType.Int32, 0, ParameterDirection.InputOutput)

                    'If objDatabase.ExecuteSP(objParameters) Then
                    '    intClassID = objParameters.Item(2).value
                    'Else
                    '    Throw New System.Exception(objDatabase.ErrorNumber.ToString + " " + objDatabase.ErrorDescription)
                    'End If
                    'objDatabase = Nothing
                    'aca es 
                    intClassID = System.Convert.ToInt32(RM_DAL.LoadAirClass(dsRegistry.Tables("Itinerary").Rows(intIndex).Item("fClass")))

                    drRow(1) = intClassID
                    drRow(2) = dsRegistry.Tables("Itinerary").Rows(intIndex).Item("FlyDate")
                    drRow(3) = dsRegistry.Tables("Itinerary").Rows(intIndex).Item("FlyDate")
                    drRow(4) = dsRegistry.Tables("Itinerary").Rows(intIndex).Item("FlyNumber")
                    drRow(5) = intFileDetailsID
                    drRow(6) = dsRegistry.Tables("Itinerary").Rows(intIndex).Item("Segment")
                    drRow(7) = dsRegistry.Tables("Itinerary").Rows(intIndex).Item("Segment1")
                    drRow(8) = 0
                    drRow(9) = intFileDetailsID
                    drRow(10) = dsRegistry.Tables("Itinerary").Rows(intIndex).Item("fClass")

                    Me.dsReserva.Tables("Itinerary").Rows.Add(drRow)

                    drRow = Nothing
                End If
            ElseIf bConjuntedSegments = 1 And intIndex <= (4 * intConjuntion) - 1 Then
                If blnsiHay = True Then
                    If (dsRegistry.Tables("Itinerary").Rows(intIndex).Item("Aeroline") = strAerolinea) Then
                        drRow = Me.dsReserva.Tables("Itinerary").NewRow
                        drRow(0) = intCount + 1

                        'class
                        'objDatabase = New DataBaseCompV2.clsDbOperation
                        'objDatabase.UDLFileWE = System.Environment.SystemDirectory & "\DatabasesConnections\" & mudlFile
                        'objDatabase.SPName = "sp_GetAirClass"

                        'objParameters = New Collection
                        'objDatabase.ResultType = DB_Component_V2.DataBaseCompV2.clsDbOperation.enResultType.rtNonQuery
                        'AddParameter("@strName", DbType.String, _
                        '    dsRegistry.Tables("Itinerary").Rows(intIndex).Item("fClass"), _
                        '    ParameterDirection.Input)
                        'AddParameter("@intClassID", DbType.Int32, 0, ParameterDirection.InputOutput)

                        'If objDatabase.ExecuteSP(objParameters) Then
                        '    intClassID = objParameters.Item(2).value
                        'Else
                        '    Throw New System.Exception(objDatabase.ErrorNumber.ToString + " " + objDatabase.ErrorDescription)
                        'End If
                        'objDatabase = Nothing

                        intClassID = System.Convert.ToInt32(RM_DAL.LoadAirClass(dsRegistry.Tables("Itinerary").Rows(intIndex).Item("fClass")))

                        drRow(1) = intClassID
                        drRow(2) = dsRegistry.Tables("Itinerary").Rows(intIndex).Item("FlyDate")
                        drRow(3) = dsRegistry.Tables("Itinerary").Rows(intIndex).Item("FlyDate")
                        drRow(4) = dsRegistry.Tables("Itinerary").Rows(intIndex).Item("FlyNumber")
                        drRow(5) = intFileDetailsID
                        drRow(6) = dsRegistry.Tables("Itinerary").Rows(intIndex).Item("Segment")
                        drRow(7) = dsRegistry.Tables("Itinerary").Rows(intIndex).Item("Segment1")
                        drRow(8) = 0
                        drRow(9) = intFileDetailsID
                        drRow(10) = dsRegistry.Tables("Itinerary").Rows(intIndex).Item("fClass")

                        Me.dsReserva.Tables("Itinerary").Rows.Add(drRow)

                        drRow = Nothing
                    End If
                Else
                    drRow = Me.dsReserva.Tables("Itinerary").NewRow
                    drRow(0) = intCount + 1

                    'class
                    'objDatabase = New DataBaseCompV2.clsDbOperation
                    'objDatabase.UDLFileWE = System.Environment.SystemDirectory & "\DatabasesConnections\" & mudlFile
                    'objDatabase.SPName = "sp_GetAirClass"

                    'objParameters = New Collection
                    'objDatabase.ResultType = DB_Component_V2.DataBaseCompV2.clsDbOperation.enResultType.rtNonQuery
                    'AddParameter("@strName", DbType.String, _
                    '    dsRegistry.Tables("Itinerary").Rows(intIndex).Item("fClass"), _
                    '    ParameterDirection.Input)
                    'AddParameter("@intClassID", DbType.Int32, 0, ParameterDirection.InputOutput)

                    'If objDatabase.ExecuteSP(objParameters) Then
                    '    intClassID = objParameters.Item(2).value
                    'Else
                    '    Throw New System.Exception(objDatabase.ErrorNumber.ToString + " " + objDatabase.ErrorDescription)
                    'End If
                    'objDatabase = Nothing

                    intClassID = System.Convert.ToInt32(RM_DAL.LoadAirClass(dsRegistry.Tables("Itinerary").Rows(intIndex).Item("fClass")))

                    drRow(1) = intClassID
                    drRow(2) = dsRegistry.Tables("Itinerary").Rows(intIndex).Item("FlyDate")
                    drRow(3) = dsRegistry.Tables("Itinerary").Rows(intIndex).Item("FlyDate")
                    drRow(4) = dsRegistry.Tables("Itinerary").Rows(intIndex).Item("FlyNumber")
                    drRow(5) = intFileDetailsID
                    drRow(6) = dsRegistry.Tables("Itinerary").Rows(intIndex).Item("Segment")
                    drRow(7) = dsRegistry.Tables("Itinerary").Rows(intIndex).Item("Segment1")
                    drRow(8) = 0
                    drRow(9) = intFileDetailsID
                    drRow(10) = dsRegistry.Tables("Itinerary").Rows(intIndex).Item("fClass")

                    Me.dsReserva.Tables("Itinerary").Rows.Add(drRow)

                    drRow = Nothing
                End If
            End If

            intCount = intCount + 1
        Next
    End Sub


    Private Function Save()

        Me.intTempo = 1
        Me.intTempoI = 1

        ' File
        SaveFile()

        ' FileDetail    (incluye otras tablas)
        SaveFileDetail()

        ' Guardar
        Transact()


    End Function

    Private Function SaveFile()

        dsFile = New FillSabreU.dsFile
        drNewRow = dsFile.File.NewRow
        drNewRow("ID") = 0  ' mandamos temporal para que funcione
        drNewRow("CreationDate") = Today
        drNewRow("PNR") = Trim(dsRegistry.Tables("PNR").Rows(0).Item("pnrLocator"))
        drNewRow("AgencyBranchId") = Me.mintTravelAgencyBranchID
        drNewRow("UserCode") = Me.User
        drNewRow("CustomerId") = dsRegistry.Tables("PNR").Rows(0).Item("ThirdID")
        drNewRow("FileStateId") = 1


        Dim noMon As Boolean = False

        If IsDBNull(dsRegistry.Tables("Tkt").Rows(0).Item("Mon")) = False Then
            If dsRegistry.Tables("Tkt").Rows(0).Item("Mon") <> "" Then
                drNewRow("CoinIATACode") = dsRegistry.Tables("Tkt").Rows(0).Item("Mon")
            Else
                noMon = True
            End If
        Else
            noMon = True
        End If

        If noMon = True Then
            If IsDBNull(Trim(dsRegistry.Tables("Tax").Rows(0).Item("Mon"))) = False Then
                If Trim(dsRegistry.Tables("Tax").Rows(0).Item("Mon")) <> "" Then
                    drNewRow("CoinIATACode") = dsRegistry.Tables("Tax").Rows(0).Item("Mon")
                    noMon = False
                End If
            End If
        End If

        If noMon = True Then

            objDatabase = New DataBaseCompV2.clsDbOperation
            Dim dsMon As DataSet
            objDatabase.UDLFileWE = System.Environment.SystemDirectory & "\DatabasesConnections\" & mudlFile
            objDatabase.SPName = "sp_GetLocalCoin"
            objDatabase.ResultType = DB_Component_V2.DataBaseCompV2.clsDbOperation.enResultType.rtDataset

            If objDatabase.ExecuteSP() Then

                dsMon = objDatabase.Dataset

                If Not IsNothing(dsMon) Then
                    If dsMon.Tables(0).Rows.Count <> 0 Then

                        drNewRow("CoinIATACode") = dsMon.Tables(0).Rows(0).Item("IATACode")

                    End If
                End If

            Else

                Throw New System.Exception(objDatabase.ErrorNumber.ToString + _
                    " " + objDatabase.ErrorDescription)

            End If
            objDatabase = Nothing
            dsMon = Nothing

        End If


        'If dsRegistry.Tables("Tkt").Rows(0).Item("Mon") <> "" Then
        '    drNewRow("CoinIATACode") = dsRegistry.Tables("Tkt").Rows(0).Item("Mon")
        'ElseIf Trim(dsRegistry.Tables("Tax").Rows(0).Item("Mon")) <> "" Then
        '    drNewRow("CoinIATACode") = dsRegistry.Tables("Tax").Rows(0).Item("Mon")
        'Else ' mandamos todo a local    

        '    objDatabase = New DataBaseCompV2.clsDbOperation
        '    Dim dsMon As DataSet
        '    objDatabase.UDLFileWE = System.Environment.SystemDirectory & "\DatabasesConnections\" & mudlFile
        '    objDatabase.SPName = "sp_GetLocalCoin"
        '    objDatabase.ResultType = DB_Component_V2.DataBaseCompV2.clsDbOperation.enResultType.rtDataset

        '    If objDatabase.ExecuteSP() Then

        '        dsMon = objDatabase.Dataset

        '        If Not IsNothing(dsMon) Then
        '            If dsMon.Tables(0).Rows.Count <> 0 Then

        '                drNewRow("CoinIATACode") = dsMon.Tables(0).Rows(0).Item("IATACode")

        '            End If
        '        End If

        '    Else

        '        Throw New System.Exception(objDatabase.ErrorNumber.ToString + _
        '            " " + objDatabase.ErrorDescription)

        '    End If
        '    objDatabase = Nothing
        '    dsMon = Nothing

        'End If

        'IATA code
        Dim dsAgyBranch As DataSet
        objDatabase = New DataBaseCompV2.clsDbOperation

        objDatabase.UDLFileWE = System.Environment.SystemDirectory & "\DatabasesConnections\" & mudlFile

        objDatabase.SPName = "sp_LoadAgencyBranch"
        objDatabase.ResultType = DB_Component_V2.DataBaseCompV2.clsDbOperation.enResultType.rtDataset
        objParameters = New Collection

        AddParameter("@intID", DbType.Int32, Me.TravelAgencyBranchID, ParameterDirection.Input)

        If objDatabase.ExecuteSP(objParameters) Then

            dsAgyBranch = objDatabase.Dataset

            If Not IsNothing(dsAgyBranch) Then
                If dsAgyBranch.Tables(0).Rows.Count <> 0 Then

                    drNewRow("IATACode") = dsAgyBranch.Tables(0).Rows(0).Item("IataCode")

                End If
            End If

        Else

            Throw New System.Exception(objDatabase.ErrorNumber.ToString + _
                " " + objDatabase.ErrorDescription)

        End If

        dsAgyBranch = Nothing
        ' fin iata code

        dsFile.File.Rows.Add(drNewRow)
        objDatabase = Nothing
    End Function

    Private Function SaveFileDetail()

        Dim intElement As Integer
        intElement = 1

        Dim row As DataRow
        Dim intulConse As Integer
        intulConse = 0

        Dim decTax1 As Decimal
        Dim decTax2 As Decimal
        Dim decTax3 As Decimal

        For Each row In dsRegistry.Tables("Tkt").Rows()

            If IsDBNull(row.Item("Tax1")) Then
                decTax1 = 0
            Else
                decTax1 = row.Item("Tax1")
            End If
            If IsDBNull(row.Item("Tax2")) Then
                decTax2 = 0
            Else
                decTax2 = row.Item("Tax2")
            End If
            If IsDBNull(row.Item("Tax3")) Then
                decTax3 = 0
            Else
                decTax3 = row.Item("Tax3")
            End If


            If row.Item("blnRegisForPago") Then

                ' ojo aquí el conse debe ser el mismo, chequear como funciona el savepayment 

                ''Payment
                'dsFile.FileDetails.Rows(intulConse - 1).Item("FareWithTaxes") = _
                '    dsFile.FileDetails.Rows(intulConse - 1).Item("FareWithTaxes") + _
                '    row.Item("Fare") + decTax1 + decTax2 + decTax3

                'dsFile.FileDetails.Rows(intulConse - 1).Item("Fare") = _
                '                    dsFile.FileDetails.Rows(intulConse - 1).Item("Fare") + _
                '                    row.Item("Fare")


                'Payment
                dsFile.FileDetails.Rows(dsFile.FileDetails.Rows.Count - 1).Item("FareWithTaxes") = _
                    dsFile.FileDetails.Rows(dsFile.FileDetails.Rows.Count - 1).Item("FareWithTaxes") + _
                    row.Item("Fare") + decTax1 + decTax2 + decTax3

                dsFile.FileDetails.Rows(dsFile.FileDetails.Rows.Count - 1).Item("Fare") = _
                    dsFile.FileDetails.Rows(dsFile.FileDetails.Rows.Count - 1).Item("Fare") + _
                    row.Item("Fare")


                SavePayment(intElement - 1, row, intulConse, decTax1 + decTax2 + decTax3)

                intulConse = intulConse + 1


            Else    ' no es reg de forma pago

                drNewRow = dsFile.FileDetails.NewRow
                drNewRow("Element") = intElement

                ' ULTIMA ADICION
                drNewRow("PAYMENTMODIFIED") = False
                drNewRow("ForeignFare") = 0

                If row.Item("Tipo") = "D" Then      ' domestico

                    drNewRow("ProductId") = 3

                Else

                    drNewRow("ProductId") = 12

                End If

                ' estos tax vienen del m5, los que se guardan en tax son de m2

                drNewRow("FareWithTaxes") = row.Item("Fare") + decTax1 + _
                    decTax2 + decTax3
                drNewRow("Fare") = row.Item("Fare")
                drNewRow("AmadeusValidationValue") = row.Item("Serie") & "-" & _
                    row.Item("Numero")

                ''''''''''''''''''   tasa de cambio  '''''''''''''''''''''''''''''''''
                objDatabase = New DataBaseCompV2.clsDbOperation
                objDatabase.UDLFileWE = System.Environment.SystemDirectory & "\DatabasesConnections\" & mudlFile
                objDatabase.SPName = "sp_GetSDailyTRM"

                objParameters = New Collection
                objDatabase.ResultType = DB_Component_V2.DataBaseCompV2.clsDbOperation.enResultType.rtNonQuery

                AddParameter("@intTravelAgencyBranchId", DbType.Int32, Me.TravelAgencyBranchID, ParameterDirection.Input)

                'AddParameter("@strCoinIATACode", DbType.String, _
                '    dsFile.File.Rows(dsFile.File.Rows.Count() - 1).Item("CoinIATACode"), _
                '    ParameterDirection.Input)

                AddParameter("@strCoinIATACode", DbType.String, "USD", ParameterDirection.Input)
                AddParameter("@datFecha", DbType.Date, Today, ParameterDirection.Input)
                AddParameter("@decVal", DbType.Decimal, 1, ParameterDirection.InputOutput)

                ''''  pendiente abajo
                If objDatabase.ExecuteSP(objParameters) Then

                    drNewRow("TMR") = objParameters.Item(4).value

                Else

                    drNewRow("TMR") = 1

                End If

                objDatabase = Nothing

                ''''''''''''''''''''''''''''''''''''''''''''''''''''

                Dim workRow() As DataRow
                workRow = dsRegistry.Tables("Passenger").Select("PaxNo=" & _
                    row.Item("PaxNo"))

                Dim intCantM3 As Integer

                If workRow.GetLength(0) > 0 Then

                    Dim strName As String
                    strName = workRow(0).Item("Pax")
                    intCantM3 = workRow(0).Item("CantM3")
                    If strName <> "" Then

                        Dim l As Integer
                        l = strName.Length
                        Dim n1 As Integer
                        Dim pos As Integer
                        For n1 = 0 To l - 1
                            If strName.Substring(n1, 1) = "/" Then
                                pos = n1
                                Exit For
                            End If
                        Next

                        drNewRow("PaxFirstName") = strName.Substring(pos + 1, l - (pos + 1))
                        drNewRow("PaxLastName") = strName.Substring(1, pos - 1)

                    End If

                End If
                workRow = Nothing

                ' los registros m2 son proporcionales a los m1 y van en el mismo orden
                ' drNewRow("PaxType") = dsRegistry.Tables("Tax").Rows(row.Item("PaxNo") - 1).Item("PaxType")
                '' para cuando vienen mas pasajeros que m2 buscamos el impuesto desde 
                ''el numero de registro de m5
                Dim workuu As DataRow()
                Dim sitax As Boolean
                workuu = dsRegistry.Tables("Tax").Select("PaxNo=" & row.Item("PaxNo"))
                If workuu.GetLength(0) > 0 Then
                    drNewRow("PaxType") = workuu(0).Item("PaxType")
                    sitax = True
                Else
                    sitax = False
                End If

                '''''''
                drNewRow("ProductStateId") = 2

                'SupplierId
                objDatabase = New DataBaseCompV2.clsDbOperation
                objDatabase.UDLFileWE = System.Environment.SystemDirectory & "\DatabasesConnections\" & mudlFile
                objDatabase.SPName = "sp_GetSupplierAcronym"

                objParameters = New Collection
                objDatabase.ResultType = DB_Component_V2.DataBaseCompV2.clsDbOperation.enResultType.rtNonQuery

                AddParameter("@strAcronym", DbType.String, row.Item("Aeroline"), ParameterDirection.Input)
                AddParameter("@intSupplierID", DbType.Int32, 0, ParameterDirection.InputOutput)

                Dim intSupplier As Integer

                If objDatabase.ExecuteSP(objParameters) Then

                    If objParameters.Item(2).value = 0 Then
                        Throw New System.Exception("No existe Aerolinea " + row.Item("Aeroline"))
                    Else

                        drNewRow("SupplierId") = objParameters.Item(2).value
                        intSupplier = objParameters.Item(2).value

                        ' Adiciona Nombre del proveedor
                        ' DUQUER, 15/04/2009
                        Dim lSupplier As New clsSuppliers
                        lSupplier.UdlFileName = System.Environment.SystemDirectory & "\DatabasesConnections\" & mudlFile
                        lSupplier.ID = intSupplier
                        lSupplier.Load()
                        drNewRow("SupplierName") = lSupplier.ThirdParty.FirstName + " " + lSupplier.ThirdParty.LastName

                    End If

                Else

                    Throw New System.Exception(objDatabase.ErrorNumber.ToString + _
                        " " + objDatabase.ErrorDescription)

                End If

                objDatabase = Nothing
                drNewRow("Id") = intulConse
                drNewRow("FileId") = 0

                dsFile.FileDetails.Rows.Add(drNewRow)


                ' ticket    ***************************************
                SaveTicket(intElement, row, intSupplier, intulConse)


                ' itinerario    ***********************************
                'SaveItinerary(intElement, Me.Cant3R)
                SaveItinerary(intElement, dsRegistry.Tables("Itinerary").Rows.Count)

                If Len(row.Item("TktConjuncion")) > 0 And row.Item("Conjuncion") = 1 Then
                Else
                    If sitax Then
                        SaveTaxes(intElement, row, intulConse, workuu)
                    Else    ' no hay registro M2
                        SaveTaxesOn(intElement, row, intulConse)
                    End If
                    ' file taxes    ***********************************
                    'Payment
                    SavePayment(intElement, row, intulConse, decTax1 + decTax2 + decTax3)

                End If



                intulConse = intulConse + 1
                intElement = intElement + 1
            End If
        Next
    End Function

    Private Function SaveTaxesOn(ByVal intElement As Integer, _
            ByVal row As DataRow, ByVal intulconse As Integer)


        If IsDBNull(row.Item("Tax1")) = False Then
            If row.Item("Tax1") > 0 Then

                drNewRow = dsFile.FileTaxes.NewRow
                drNewRow("Element") = intElement

                objDatabase = New DataBaseCompV2.clsDbOperation
                objDatabase.UDLFileWE = System.Environment.SystemDirectory & "\DatabasesConnections\" & mudlFile
                objDatabase.SPName = "sp_GetTaxID"
                objParameters = New Collection
                objDatabase.ResultType = DB_Component_V2.DataBaseCompV2.clsDbOperation.enResultType.rtNonQuery
                AddParameter("@strTaxCode", DbType.String, "YS", ParameterDirection.Input)
                AddParameter("@intTaxID", DbType.Int32, 0, ParameterDirection.InputOutput)

                If objDatabase.ExecuteSP(objParameters) Then

                    drNewRow("TaxId") = objParameters.Item(2).value

                Else

                    Throw New System.Exception(objDatabase.ErrorNumber.ToString + _
                        " " + objDatabase.ErrorDescription)

                End If
                objDatabase = Nothing

                drNewRow("Value") = row.Item("Tax1")
                drNewRow("FileDetailsId") = 0
                drNewRow("ID") = Me.intTempo
                Me.intTempo = Me.intTempo + 1

                dsFile.FileTaxes.Rows.Add(drNewRow)

            End If
        End If

        If IsDBNull(row.Item("Tax2")) = False Then
            If row.Item("Tax2") > 0 Then

                drNewRow = dsFile.FileTaxes.NewRow
                drNewRow("Element") = intElement

                objDatabase = New DataBaseCompV2.clsDbOperation
                objDatabase.UDLFileWE = System.Environment.SystemDirectory & "\DatabasesConnections\" & mudlFile
                objDatabase.SPName = "sp_GetTaxID"
                objParameters = New Collection
                objDatabase.ResultType = DB_Component_V2.DataBaseCompV2.clsDbOperation.enResultType.rtNonQuery
                AddParameter("@strTaxCode", DbType.String, "CO", ParameterDirection.Input)
                AddParameter("@intTaxID", DbType.Int32, 0, ParameterDirection.InputOutput)

                If objDatabase.ExecuteSP(objParameters) Then

                    drNewRow("TaxId") = objParameters.Item(2).value

                Else

                    Throw New System.Exception(objDatabase.ErrorNumber.ToString + _
                        " " + objDatabase.ErrorDescription)

                End If
                objDatabase = Nothing

                drNewRow("Value") = row.Item("Tax2")
                drNewRow("FileDetailsId") = 0
                drNewRow("ID") = Me.intTempo
                Me.intTempo = Me.intTempo + 1

                dsFile.FileTaxes.Rows.Add(drNewRow)

            End If
        End If

        If IsDBNull(row.Item("Tax3")) = False Then
            If row.Item("Tax3") > 0 Then

                drNewRow = dsFile.FileTaxes.NewRow
                drNewRow("Element") = intElement

                objDatabase = New DataBaseCompV2.clsDbOperation
                objDatabase.UDLFileWE = System.Environment.SystemDirectory & "\DatabasesConnections\" & mudlFile
                objDatabase.SPName = "sp_GetTaxID"
                objParameters = New Collection
                objDatabase.ResultType = DB_Component_V2.DataBaseCompV2.clsDbOperation.enResultType.rtNonQuery
                AddParameter("@strTaxCode", DbType.String, "ZZ", ParameterDirection.Input)
                AddParameter("@intTaxID", DbType.Int32, 0, ParameterDirection.InputOutput)

                If objDatabase.ExecuteSP(objParameters) Then

                    drNewRow("TaxId") = objParameters.Item(2).value

                Else

                    Throw New System.Exception(objDatabase.ErrorNumber.ToString + _
                        " " + objDatabase.ErrorDescription)

                End If
                objDatabase = Nothing

                drNewRow("Value") = row.Item("Tax3")
                drNewRow("FileDetailsId") = 0
                drNewRow("ID") = Me.intTempo
                Me.intTempo = Me.intTempo + 1

                dsFile.FileTaxes.Rows.Add(drNewRow)

            End If
        End If


    End Function

    Private Function SaveRevi(ByVal intElement As Integer, _
           ByVal row As DataRow, ByVal intulconse As Integer)

        Dim drNewRow8 As DataRow
        drNewRow8 = dsFile.Revi.NewRow
        drNewRow8("Element") = intElement
        drNewRow8("FileDetailId") = 0
        drNewRow8("TicketNumber") = row.Item("TktConjuncion")
        drNewRow8("TicketValue") = row.Item("Fare")
        drNewRow8("CouponNumber") = 0
        dsFile.Revi.Rows.Add(drNewRow8)

    End Function

    Private Function SaveTicket(ByVal intElement As Integer, _
       ByVal row As DataRow, ByVal intSupplier As Integer, ByVal intulconse As Integer)

        drNewRow = dsFile.Ticket.NewRow

        drNewRow("Element") = intElement
        drNewRow("SupplierId") = intSupplier
        drNewRow("SerieNumber") = row.Item("Serie")
        drNewRow("TicketNumber") = row.Item("Numero")
        'drNewRow("IsChecked") = row.Item("Revisado")
        drNewRow("ID") = intulconse
        drNewRow("FileDetailId") = 0

        If Len(row.Item("TktConjuncion")) > 0 And row.Item("Conjuncion") = 1 Then
            drNewRow("IsConjunted") = True
            SaveRevi(intElement, row, intulconse)
        Else
            drNewRow("IsConjunted") = False
        End If

        If Len(row.Item("TktConjuncion")) > 0 And row.Item("Revisado") = True Then
            drNewRow("IsChecked") = True
            SaveRevi(intElement, row, intulconse)
        Else
            drNewRow("IsChecked") = False
        End If

        drNewRow("IsElectronic") = row.Item("Electronico")
        drNewRow("StockSpecialId") = -1
        ''''''''''''''
        Dim ulfile As Integer
        ulfile = dsFile.File.Rows.Count
        drNewRow("IATACode") = dsFile.File.Rows(ulfile - 1).Item("IATACode")

        dsFile.Ticket.Rows.Add(drNewRow)

    End Function

    Private Function SaveItinerary(ByVal intElement As Integer, ByVal intCantM3 As Integer)

        ' los itinerarios estan en el pasajero (pos 125,2), es la cantidad de registros
        Dim n As Integer
        For n = 1 To intCantM3      '- 1

            drNewRow = dsFile.Itinerary.NewRow

            drNewRow("Element") = intElement
            drNewRow("DepartureDate") = _
                dsRegistry.Tables("Itinerary").Rows(n - 1).Item("FlyDate")
            drNewRow("ArrivalDate") = _
                                dsRegistry.Tables("Itinerary").Rows(n - 1).Item("FlyDate")
            drNewRow("DepartureAirportIATACode") = _
              dsRegistry.Tables("Itinerary").Rows(n - 1).Item("Segment")
            drNewRow("ArrivalAirportIATACode") = _
                              dsRegistry.Tables("Itinerary").Rows(n - 1).Item("Segment1")

            '  class
            objDatabase = New DataBaseCompV2.clsDbOperation
            objDatabase.UDLFileWE = System.Environment.SystemDirectory & "\DatabasesConnections\" & mudlFile
            objDatabase.SPName = "sp_GetAirClass"

            objParameters = New Collection
            objDatabase.ResultType = DB_Component_V2.DataBaseCompV2.clsDbOperation.enResultType.rtNonQuery
            AddParameter("@strName", DbType.String, _
                dsRegistry.Tables("Itinerary").Rows(n - 1).Item("fClass"), _
                ParameterDirection.Input)
            AddParameter("@intClassID", DbType.Int32, 0, ParameterDirection.InputOutput)

            If objDatabase.ExecuteSP(objParameters) Then

                drNewRow("AirClassId") = objParameters.Item(2).value

            Else

                Throw New System.Exception(objDatabase.ErrorNumber.ToString + _
                    " " + objDatabase.ErrorDescription)

            End If
            objDatabase = Nothing


            drNewRow("FlightNumber") = _
                dsRegistry.Tables("Itinerary").Rows(n - 1).Item("FlyNumber")
            drNewRow("Id") = Me.intTempoI
            Me.intTempoI = Me.intTempoI + 1

            drNewRow("FiledetailId") = 0

            dsFile.Itinerary.Rows.Add(drNewRow)

        Next

    End Function

    Private Function SaveTaxes(ByVal intElement As Integer, _
            ByVal row As DataRow, ByVal intulconse As Integer, ByVal workuu() As DataRow)

        ' If dsRegistry.Tables("Tax").Rows.Count >= row.Item("PaxNo") - 1 Then

        drNewRow = dsFile.FileTaxes.NewRow

        drNewRow("Element") = intElement
        objDatabase = New DataBaseCompV2.clsDbOperation
        objDatabase.UDLFileWE = System.Environment.SystemDirectory & "\DatabasesConnections\" & mudlFile
        objDatabase.SPName = "sp_GetTaxID"

        objParameters = New Collection
        objDatabase.ResultType = DB_Component_V2.DataBaseCompV2.clsDbOperation.enResultType.rtNonQuery

        'AddParameter("@strTaxCode", DbType.String, _
        '    dsRegistry.Tables("Tax").Rows(row.Item("PaxNo") - 1).Item("TaxCode1"), _
        '    ParameterDirection.Input)

        '''
        AddParameter("@strTaxCode", DbType.String, _
            workuu(0).Item("TaxCode1"), ParameterDirection.Input)
        '''
        AddParameter("@intTaxID", DbType.Int32, 0, ParameterDirection.InputOutput)

        If objDatabase.ExecuteSP(objParameters) Then

            drNewRow("TaxId") = objParameters.Item(2).value

        Else

            Throw New System.Exception(objDatabase.ErrorNumber.ToString + _
                " " + objDatabase.ErrorDescription)

        End If
        objDatabase = Nothing

        'drNewRow("Value") = _
        '    dsRegistry.Tables("Tax").Rows(row.Item("PaxNo") - 1).Item("TaxValue1")
        '''
        drNewRow("Value") = workuu(0).Item("TaxValue1")
        '''

        drNewRow("FileDetailsId") = 0

        drNewRow("ID") = Me.intTempo
        Me.intTempo = Me.intTempo + 1

        dsFile.FileTaxes.Rows.Add(drNewRow)

        'If dsRegistry.Tables("Tax").Rows(row.Item("PaxNo") - 1).Item("TaxValue2") > 0 Then

        If workuu(0).Item("TaxValue2") > 0 Then

            drNewRow = dsFile.FileTaxes.NewRow

            drNewRow("Element") = intElement
            objDatabase = New DataBaseCompV2.clsDbOperation
            objDatabase.UDLFileWE = System.Environment.SystemDirectory & "\DatabasesConnections\" & mudlFile
            objDatabase.SPName = "sp_GetTaxID"
            objParameters = New Collection
            objDatabase.ResultType = DB_Component_V2.DataBaseCompV2.clsDbOperation.enResultType.rtNonQuery

            'AddParameter("@strTaxCode", DbType.String, _
            '    dsRegistry.Tables("Tax").Rows(row.Item("PaxNo") - 1).Item("TaxCode2"), _
            '    ParameterDirection.Input)
            AddParameter("@strTaxCode", DbType.String, _
                 workuu(0).Item("TaxCode2"), ParameterDirection.Input)

            AddParameter("@intTaxID", DbType.Int32, 0, ParameterDirection.InputOutput)

            If objDatabase.ExecuteSP(objParameters) Then

                drNewRow("TaxId") = objParameters.Item(2).value

            Else

                Throw New System.Exception(objDatabase.ErrorNumber.ToString + _
                    " " + objDatabase.ErrorDescription)

            End If
            objDatabase = Nothing

            'drNewRow("Value") = _
            '    dsRegistry.Tables("Tax").Rows(row.Item("PaxNo") - 1).Item("TaxValue2")
            drNewRow("Value") = workuu(0).Item("TaxValue2")

            drNewRow("FileDetailsId") = 0
            drNewRow("ID") = Me.intTempo
            Me.intTempo = Me.intTempo + 1

            dsFile.FileTaxes.Rows.Add(drNewRow)

        End If

        'If dsRegistry.Tables("Tax").Rows(row.Item("PaxNo") - 1).Item("TaxValue3") > 0 Then
        If workuu(0).Item("TaxValue3") > 0 Then

            drNewRow = dsFile.FileTaxes.NewRow
            drNewRow("Element") = intElement
            objDatabase = New DataBaseCompV2.clsDbOperation
            objDatabase.UDLFileWE = System.Environment.SystemDirectory & "\DatabasesConnections\" & mudlFile
            objDatabase.SPName = "sp_GetTaxID"
            objParameters = New Collection
            objDatabase.ResultType = DB_Component_V2.DataBaseCompV2.clsDbOperation.enResultType.rtNonQuery

            'AddParameter("@strTaxCode", DbType.String, _
            '    dsRegistry.Tables("Tax").Rows(row.Item("PaxNo") - 1).Item("TaxCode3"), _
            '    ParameterDirection.Input)
            AddParameter("@strTaxCode", DbType.String, _
                 workuu(0).Item("TaxCode3"), ParameterDirection.Input)

            AddParameter("@intTaxID", DbType.Int32, 0, ParameterDirection.InputOutput)

            If objDatabase.ExecuteSP(objParameters) Then

                drNewRow("TaxId") = objParameters.Item(2).value

            Else

                Throw New System.Exception(objDatabase.ErrorNumber.ToString + _
                    " " + objDatabase.ErrorDescription)

            End If
            objDatabase = Nothing

            'drNewRow("Value") = _
            '    dsRegistry.Tables("Tax").Rows(row.Item("PaxNo") - 1).Item("TaxValue3")
            drNewRow("Value") = workuu(0).Item("TaxValue3")

            drNewRow("FileDetailsId") = 0
            drNewRow("ID") = Me.intTempo
            Me.intTempo = Me.intTempo + 1

            dsFile.FileTaxes.Rows.Add(drNewRow)

        End If

        ' End If


    End Function

    Private Function SavePayment(ByVal intElement As Integer, _
        ByVal row As DataRow, ByVal intulconse As Integer, ByVal decTaxes As Decimal)


        'PaymentMethodId   
        drNewRow = dsFile.Payments.NewRow
        drNewRow("Element") = intElement
        drNewRow("FileDetailId") = 0
        drNewRow("Value") = row.Item("Fare") + decTaxes
        drNewRow("ID") = intulconse
        drNewRow("authorization") = ""

        If row.Item("ForPag") = "CC" Then

            drNewRow("PaymentMethodId") = 1

            'PaymentCardId
            objDatabase = New DataBaseCompV2.clsDbOperation
            objDatabase.UDLFileWE = System.Environment.SystemDirectory & "\DatabasesConnections\" & mudlFile

            objDatabase.SPName = "sp_GetPaymentMethod"
            objParameters = New Collection
            objDatabase.ResultType = DB_Component_V2.DataBaseCompV2.clsDbOperation.enResultType.rtNonQuery

            AddParameter("@intCustomerID", DbType.Int32, _
                dsFile.File.Rows(0).Item("CustomerId"), ParameterDirection.Input)
            AddParameter("@strCodTar", DbType.String, _
                row.Item("CodTar"), ParameterDirection.Input)
            AddParameter("@strNumTar", DbType.String, _
                            row.Item("NumTar"), ParameterDirection.Input)
            AddParameter("@strPax", DbType.String, _
                dsRegistry.Tables("Passenger").Rows(row.Item("PaxNo") - 1).Item("Pax"), _
                ParameterDirection.Input)
            AddParameter("@intPaymentID", DbType.Int32, 0, ParameterDirection.InputOutput)

            If objDatabase.ExecuteSP(objParameters) Then

                drNewRow("PaymentCardId") = objParameters.Item(5).value

            Else

                Throw New System.Exception(objDatabase.ErrorNumber.ToString + _
                    " " + objDatabase.ErrorDescription)

            End If

            objDatabase = Nothing


        Else

            drNewRow("PaymentMethodId") = 2

        End If


        dsFile.Payments.Rows.Add(drNewRow)

    End Function

    Private Function Transact()

        Dim myTrans As SqlTransaction
        Dim objDatabase As DataBaseCompV2.clsDbOperation
        Dim param As SqlParameter
        Dim conString As String
        Dim con As SqlConnection

        ' esto es solo para obtener el string de con
        objDatabase = New DataBaseCompV2.clsDbOperation
        objDatabase.UDLFileWE = _
                System.Environment.SystemDirectory & "\DatabasesConnections\" & mudlFile
        conString = objDatabase.ConnectionString()
        con = New SqlConnection(conString)

        ' INSERT de FILE

        Dim daMovement As SqlClient.SqlDataAdapter
        Dim objCommInsert As New SqlClient.SqlCommand

        daMovement = New SqlClient.SqlDataAdapter
        objCommInsert.Connection = con
        objCommInsert.CommandType = CommandType.StoredProcedure
        objCommInsert.CommandText = "sp_ins_File"

        daMovement.InsertCommand = objCommInsert

        param = New SqlParameter("@ID", System.Data.SqlDbType.Int, 4, "ID")
        param.Direction = ParameterDirection.InputOutput
        daMovement.InsertCommand.Parameters.Add(param)
        daMovement.InsertCommand.Parameters.Add _
          ("@PNR", System.Data.SqlDbType.VarChar, 10, "PNR")
        daMovement.InsertCommand.Parameters.Add _
          ("@AgencyBranchId", System.Data.SqlDbType.Int, 4, "AgencyBranchId")
        daMovement.InsertCommand.Parameters.Add _
          ("@UserCode", System.Data.SqlDbType.Char, 10, "UserCode")
        daMovement.InsertCommand.Parameters.Add _
          ("@CustomerId", System.Data.SqlDbType.Int, 4, "CustomerId")
        daMovement.InsertCommand.Parameters.Add _
          ("@FileStateId", System.Data.SqlDbType.Int, 4, "FileStateId")
        daMovement.InsertCommand.Parameters.Add _
          ("@CoinIATACode", System.Data.SqlDbType.VarChar, 3, "CoinIATACode")
        daMovement.InsertCommand.Parameters.Add _
          ("@IATACode", System.Data.SqlDbType.VarChar, 3, "IATACode")

        '''''''''''''''''''''''''''''''''''
        ' INSERT de FILEDETAILS

        Dim daMovementFD As SqlClient.SqlDataAdapter
        Dim objCommInsertFD As New SqlClient.SqlCommand

        daMovementFD = New SqlClient.SqlDataAdapter
        objCommInsertFD.Connection = con
        objCommInsertFD.CommandType = CommandType.StoredProcedure
        objCommInsertFD.CommandText = "sp_InsFDetail"

        daMovementFD.InsertCommand = objCommInsertFD

        param = New SqlParameter("@ID", System.Data.SqlDbType.Int, 4, "ID")
        param.Direction = ParameterDirection.InputOutput
        daMovementFD.InsertCommand.Parameters.Add(param)

        daMovementFD.InsertCommand.Parameters.Add _
            ("@ProductId", System.Data.SqlDbType.Int, 4, "ProductId")
        daMovementFD.InsertCommand.Parameters.Add _
            ("@FareWithTaxes", System.Data.SqlDbType.Decimal, 9, "FareWithTaxes")
        daMovementFD.InsertCommand.Parameters.Add _
            ("@FareWithOutTaxes", System.Data.SqlDbType.Decimal, 9, "Fare")
        daMovementFD.InsertCommand.Parameters.Add _
            ("@AmadeusValidationValue", System.Data.SqlDbType.VarChar, 50, "AmadeusValidationValue")
        daMovementFD.InsertCommand.Parameters.Add _
            ("@FileId", System.Data.SqlDbType.Int, 4, "FileId")
        daMovementFD.InsertCommand.Parameters.Add _
            ("@TMR", System.Data.SqlDbType.Int, 4, "TMR")
        daMovementFD.InsertCommand.Parameters.Add _
            ("@PaxFirstName", System.Data.SqlDbType.VarChar, 30, "PaxFirstName")
        daMovementFD.InsertCommand.Parameters.Add _
            ("@PaxLastName", System.Data.SqlDbType.VarChar, 30, "PaxLastName")
        daMovementFD.InsertCommand.Parameters.Add _
            ("@PaxType", System.Data.SqlDbType.VarChar, 5, "PaxType")
        daMovementFD.InsertCommand.Parameters.Add _
            ("@CEmyId", System.Data.SqlDbType.Int, 4, "CEmyId")
        daMovementFD.InsertCommand.Parameters.Add _
            ("@CReasonCodeId", System.Data.SqlDbType.Int, 4, "CReasonCodeId")
        daMovementFD.InsertCommand.Parameters.Add _
            ("@CCostCenterId", System.Data.SqlDbType.Int, 4, "CCostCenterId")
        daMovementFD.InsertCommand.Parameters.Add _
            ("@ProductStateId", System.Data.SqlDbType.Int, 4, "ProductStateId")
        daMovementFD.InsertCommand.Parameters.Add _
            ("@DestinationID", System.Data.SqlDbType.Int, 4, "DestinationID")
        daMovementFD.InsertCommand.Parameters.Add _
            ("@SupplierId", System.Data.SqlDbType.Int, 4, "SupplierId")
        daMovementFD.InsertCommand.Parameters.Add _
            ("@ReferenceValue", System.Data.SqlDbType.Decimal, 9, "ReferenceValue")
        daMovementFD.InsertCommand.Parameters.Add _
          ("@ReferenceDate", System.Data.SqlDbType.DateTime, 8, "ReferenceDate")
        daMovementFD.InsertCommand.Parameters.Add _
          ("@PAYMENTMODIFIED", System.Data.SqlDbType.Bit, 1, "PAYMENTMODIFIED")
        daMovementFD.InsertCommand.Parameters.Add _
          ("@ForeignFare", System.Data.SqlDbType.Decimal, 9, "ForeignFare")

        '''''''''''''''''''''''''''''''''''
        ' Ticket
        Dim daMovementT As SqlClient.SqlDataAdapter
        Dim objCommInsertT As New SqlClient.SqlCommand

        daMovementT = New SqlClient.SqlDataAdapter
        objCommInsertT.Connection = con
        objCommInsertT.CommandType = CommandType.StoredProcedure
        objCommInsertT.CommandText = "sp_InsTicketS"

        daMovementT.InsertCommand = objCommInsertT

        daMovementT.InsertCommand.Parameters.Add _
            ("@FileDetailId", System.Data.SqlDbType.Int, 4, "FileDetailId")
        daMovementT.InsertCommand.Parameters.Add _
            ("@SupplierId", System.Data.SqlDbType.Int, 4, "SupplierId")
        daMovementT.InsertCommand.Parameters.Add _
            ("@SerieNumber", System.Data.SqlDbType.VarChar, 4, "SerieNumber")
        daMovementT.InsertCommand.Parameters.Add _
            ("@TicketNumber", System.Data.SqlDbType.VarChar, 10, "TicketNumber")
        daMovementT.InsertCommand.Parameters.Add _
            ("@IsConjunted", System.Data.SqlDbType.Bit, 1, "IsConjunted")
        daMovementT.InsertCommand.Parameters.Add _
            ("@IsChecked", System.Data.SqlDbType.Bit, 1, "IsChecked")
        daMovementT.InsertCommand.Parameters.Add _
            ("@IsElectronic", System.Data.SqlDbType.Bit, 1, "IsElectronic")

        daMovementT.InsertCommand.Parameters.Add _
            ("@StockSpecialId", System.Data.SqlDbType.Int, 4, "StockSpecialId")
        daMovementT.InsertCommand.Parameters.Add _
            ("@IATACode", System.Data.SqlDbType.Int, 4, "IATACode")

        '''''''''''''''''''''''''
        ' Revisados

        Dim daRevi As SqlClient.SqlDataAdapter
        Dim objCommInsertRevi As New SqlClient.SqlCommand

        daRevi = New SqlClient.SqlDataAdapter
        objCommInsertRevi.Connection = con
        objCommInsertRevi.CommandType = CommandType.StoredProcedure
        objCommInsertRevi.CommandText = "sp_InsRevisado"

        daRevi.InsertCommand = objCommInsertRevi

        daRevi.InsertCommand.Parameters.Add _
            ("@FileDetailId", System.Data.SqlDbType.Int, 4, "FileDetailId")
        daRevi.InsertCommand.Parameters.Add _
            ("@TicketNumber", System.Data.SqlDbType.VarChar, 15, "TicketNumber")
        daRevi.InsertCommand.Parameters.Add _
            ("@TicketValue", System.Data.SqlDbType.Decimal, 9, "TicketValue")

        daRevi.InsertCommand.Parameters.Add _
            ("@CouponNumber", System.Data.SqlDbType.Int, 4, "CouponNumber")


        '''''''''''''''''''''''''''''''''''
        ' FileTaxes
        Dim daMovementTa As SqlClient.SqlDataAdapter
        Dim objCommInsertTa As New SqlClient.SqlCommand

        daMovementTa = New SqlClient.SqlDataAdapter
        objCommInsertTa.Connection = con
        objCommInsertTa.CommandType = CommandType.StoredProcedure
        objCommInsertTa.CommandText = "sp_InsTaxFile"

        daMovementTa.InsertCommand = objCommInsertTa

        daMovementTa.InsertCommand.Parameters.Add _
            ("@TaxId", System.Data.SqlDbType.Int, 4, "TaxId")
        daMovementTa.InsertCommand.Parameters.Add _
            ("@Value", System.Data.SqlDbType.Decimal, 9, "Value")
        daMovementTa.InsertCommand.Parameters.Add _
            ("@FileDetailsId", System.Data.SqlDbType.Int, 4, "FileDetailsId")


        '''''''''''''''''''''''''''''''''''
        '  Itinerary

        Dim daMovementI As SqlClient.SqlDataAdapter
        Dim objCommInsertI As New SqlClient.SqlCommand

        daMovementI = New SqlClient.SqlDataAdapter
        objCommInsertI.Connection = con
        objCommInsertI.CommandType = CommandType.StoredProcedure
        objCommInsertI.CommandText = "sp_InsSItinerary"

        daMovementI.InsertCommand = objCommInsertI

        daMovementI.InsertCommand.Parameters.Add _
            ("@AirClassId", System.Data.SqlDbType.Int, 4, "AirClassId")
        daMovementI.InsertCommand.Parameters.Add _
            ("@DepartureDate", System.Data.SqlDbType.DateTime, 8, "DepartureDate")
        daMovementI.InsertCommand.Parameters.Add _
            ("@ArrivalDate", System.Data.SqlDbType.DateTime, 8, "ArrivalDate")
        daMovementI.InsertCommand.Parameters.Add _
            ("@FlightNumber", System.Data.SqlDbType.VarChar, 5, "FlightNumber")
        daMovementI.InsertCommand.Parameters.Add _
            ("@FiledetailId", System.Data.SqlDbType.Int, 4, "FiledetailId")
        daMovementI.InsertCommand.Parameters.Add _
            ("@DepartureAirportIATACode", System.Data.SqlDbType.VarChar, 3, "DepartureAirportIATACode")
        daMovementI.InsertCommand.Parameters.Add _
           ("@ArrivalAirportIATACode", System.Data.SqlDbType.VarChar, 3, "ArrivalAirportIATACode")
        daMovementI.InsertCommand.Parameters.Add _
            ("@Refund", System.Data.SqlDbType.Bit, 1, "Refund")


        '''''''''''''''''''''''''''''''''''
        '  Payments
        Dim daMovementP As SqlClient.SqlDataAdapter
        Dim objCommInsertP As New SqlClient.SqlCommand

        daMovementP = New SqlClient.SqlDataAdapter
        objCommInsertP.Connection = con
        objCommInsertP.CommandType = CommandType.StoredProcedure
        objCommInsertP.CommandText = "SP_INS_PAYMENT"

        daMovementP.InsertCommand = objCommInsertP

        daMovementP.InsertCommand.Parameters.Add _
            ("@FiledetailId", System.Data.SqlDbType.Int, 4, "FiledetailId")
        daMovementP.InsertCommand.Parameters.Add _
            ("@PaymentMethodId", System.Data.SqlDbType.Int, 4, "PaymentMethodId")
        daMovementP.InsertCommand.Parameters.Add _
            ("@Value", System.Data.SqlDbType.Decimal, 9, "Value")
        daMovementP.InsertCommand.Parameters.Add _
            ("@PaymentCardId", System.Data.SqlDbType.Int, 4, "PaymentCardId")
        daMovementP.InsertCommand.Parameters.Add _
            ("@VoucherNumber", System.Data.SqlDbType.VarChar, 15, "VoucherNumber")

        daMovementP.InsertCommand.Parameters.Add _
           ("@authorization", System.Data.SqlDbType.VarChar, 50, "authorization")


        Dim intFID As Integer
        Dim row As DataRow

        con.Open()
        myTrans = con.BeginTransaction()

        daMovement.InsertCommand.Transaction = myTrans
        daMovementFD.InsertCommand.Transaction = myTrans
        daMovementT.InsertCommand.Transaction = myTrans
        daRevi.InsertCommand.Transaction = myTrans
        daMovementTa.InsertCommand.Transaction = myTrans
        daMovementI.InsertCommand.Transaction = myTrans
        daMovementP.InsertCommand.Transaction = myTrans


        Try

            daMovement.Update(dsFile, "File")
            intFID = dsFile.File.Rows(0).Item("ID")

            For Each row In dsFile.FileDetails.Rows
                row.BeginEdit()
                row.Item("FileId") = intFID
                row.EndEdit()
            Next
            daMovementFD.Update(dsFile.FileDetails)


            Dim workRow() As DataRow

            For Each row In dsFile.Ticket.Rows

                workRow = dsFile.FileDetails.Select("Element=" & _
                                row.Item("Element"))

                If workRow.GetLength(0) > 0 Then

                    row.BeginEdit()
                    row.Item("FileDetailId") = workRow(0).Item("ID")
                    row.EndEdit()

                End If

            Next
            daMovementT.Update(dsFile, "Ticket")


            For Each row In dsFile.Revi.Rows

                workRow = dsFile.FileDetails.Select("Element=" & _
                                row.Item("Element"))

                If workRow.GetLength(0) > 0 Then

                    row.BeginEdit()
                    row.Item("FileDetailId") = workRow(0).Item("ID")
                    row.EndEdit()

                End If

            Next
            daRevi.Update(dsFile, "Revi")


            For Each row In dsFile.FileTaxes.Rows

                workRow = dsFile.FileDetails.Select("Element=" & _
                                row.Item("Element"))

                If workRow.GetLength(0) > 0 Then

                    row.BeginEdit()
                    row.Item("FileDetailsId") = workRow(0).Item("ID")
                    row.EndEdit()

                End If

            Next
            daMovementTa.Update(dsFile, "FileTaxes")


            For Each row In dsFile.Itinerary.Rows

                workRow = dsFile.FileDetails.Select("Element=" & _
                                row.Item("Element"))

                If workRow.GetLength(0) > 0 Then

                    row.BeginEdit()
                    row.Item("FileDetailId") = workRow(0).Item("ID")
                    row.EndEdit()

                End If

            Next
            daMovementI.Update(dsFile, "Itinerary")


            For Each row In dsFile.Payments.Rows

                workRow = dsFile.FileDetails.Select("Element=" & _
                                row.Item("Element"))

                If workRow.GetLength(0) > 0 Then

                    row.BeginEdit()
                    row.Item("FileDetailId") = workRow(0).Item("ID")
                    row.EndEdit()

                End If

            Next
            daMovementP.Update(dsFile, "Payments")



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

    Private Function AddParameter(ByVal Name As String, ByVal Type As DbType, ByVal Value As String, ByVal Direction As Data.ParameterDirection)
        Dim oParam = New SqlClient.SqlParameter
        oParam.ParameterName = Name
        oParam.DbType = Type
        oParam.Value = Value
        oParam.Direction = Direction
        objParameters.Add(oParam)
    End Function

    Private Function AddOParameter(ByVal Name As String, ByVal Value As Object, ByVal Type As DbType)
        Dim oParam As New SqlClient.SqlParameter(Name, Value)
        oParam.DbType = Type
        oParams.Add(oParam)
    End Function
#End Region

End Class
