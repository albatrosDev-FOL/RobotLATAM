Imports System.IO
Imports System.Windows.Forms
Imports AmadeusLATAM.MBO.UtilitiesA
Imports AmadeusLATAM.MBO.Utilities
Imports Microsoft.Reporting.WinForms

Namespace Print
    Public Class frmSearchDoc
        Inherits System.Windows.Forms.UserControl


#Region " Definicion de Variables de Modulo"

        Public Event Printed(ByVal blnImp As Boolean)
        Private timer As Timer
        Private timer1 As Timer
        Private mReport As Integra_Report.Integra_report.ReportDocument
        Private mtravelagencybranchId As Integer
        Private mstrprefix As String
        Private tipo As Integer = 0
        Private oParams As Collection
        Private dsInvoice As DataSet
        Private MontoLetras As String
        Private strReport As String
        Private objParameters As Collection
        Private strNumero As String = ""    ' add manuel
        Private strNumeroFacturaGenerada As String = ""
        Private bManual As Boolean 'Propiedad indica impresión opción administrador
        Public InitialNumber As String
        Public EndNumber As String
        Private dsFormts As DataSet
        Private Report As String
        Private strSp As String
        Private dr() As DataRow
        Private gstrBackOfficeUDLName As String
        Private gstrDBPassword As String
        Private gstrDBUser As String
        Private gstrDBServerName As String
        Private gstrDBName As String
        Friend WithEvents cboInvoiceFormat As System.Windows.Forms.ComboBox
        Friend WithEvents pnlPrinter As System.Windows.Forms.Panel
        Private mstrNumDoc As String
        Private mDocumentID As Integer
        Private WithEvents PrintViewer As New CrystalDecisions.Windows.Forms.CrystalReportViewer()
        Private odb As UtilitiesA.Utilities
        Private mImprimio As Boolean


#End Region

#Region " Windows Form Designer generated code "

        Public Sub New()
            MyBase.New()

            'This call is required by the Windows Form Designer.
            InitializeComponent()
            'Add any initialization after the InitializeComponent() call

        End Sub

        'Form overrides dispose to clean up the component list.
        Protected Overloads Overrides Sub Dispose(ByVal disposing As Boolean)
            If disposing Then
                If Not (components Is Nothing) Then
                    components.Dispose()
                End If
            End If
            MyBase.Dispose(disposing)
        End Sub

        'Required by the Windows Form Designer
        Private components As System.ComponentModel.IContainer

        <System.Diagnostics.DebuggerStepThrough()> Private Sub InitializeComponent()
            Me.PrintViewer = New CrystalDecisions.Windows.Forms.CrystalReportViewer()
            Me.cboInvoiceFormat = New System.Windows.Forms.ComboBox()
            Me.pnlPrinter = New System.Windows.Forms.Panel()
            Me.pnlPrinter.SuspendLayout()
            Me.SuspendLayout()
            '
            'PrintViewer
            '
            Me.PrintViewer.ActiveViewIndex = -1
            Me.PrintViewer.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
            Me.PrintViewer.Cursor = System.Windows.Forms.Cursors.Default
            Me.PrintViewer.DisplayBackgroundEdge = False
            Me.PrintViewer.DisplayToolbar = False
            Me.PrintViewer.Location = New System.Drawing.Point(62, 0)
            Me.PrintViewer.Name = "PrintViewer"
            Me.PrintViewer.SelectionFormula = ""
            Me.PrintViewer.ShowCloseButton = False
            Me.PrintViewer.ShowExportButton = False
            Me.PrintViewer.ShowGroupTreeButton = False
            Me.PrintViewer.ShowPrintButton = False
            Me.PrintViewer.ShowRefreshButton = False
            Me.PrintViewer.Size = New System.Drawing.Size(225, 36)
            Me.PrintViewer.TabIndex = 1
            '
            'cboInvoiceFormat
            '
            Me.cboInvoiceFormat.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
            Me.cboInvoiceFormat.DropDownWidth = 150
            Me.cboInvoiceFormat.Location = New System.Drawing.Point(3, 17)
            Me.cboInvoiceFormat.Name = "cboInvoiceFormat"
            Me.cboInvoiceFormat.Size = New System.Drawing.Size(53, 21)
            Me.cboInvoiceFormat.TabIndex = 11
            '
            'pnlPrinter
            '
            Me.pnlPrinter.Controls.Add(Me.PrintViewer)
            Me.pnlPrinter.Controls.Add(Me.cboInvoiceFormat)
            Me.pnlPrinter.Dock = System.Windows.Forms.DockStyle.Fill
            Me.pnlPrinter.Location = New System.Drawing.Point(0, 0)
            Me.pnlPrinter.Name = "pnlPrinter"
            Me.pnlPrinter.Size = New System.Drawing.Size(359, 39)
            Me.pnlPrinter.TabIndex = 11
            '
            'frmSearchDoc
            '
            Me.Controls.Add(Me.pnlPrinter)
            Me.Name = "frmSearchDoc"
            Me.Size = New System.Drawing.Size(359, 39)
            Me.pnlPrinter.ResumeLayout(False)
            Me.ResumeLayout(False)

        End Sub

#End Region

        Private rptReport As CrystalDecisions.CrystalReports.Engine.ReportDocument
        Private rptReport1 As CrystalDecisions.CrystalReports.Engine.ReportDocument
        Private mblnADO As Boolean
#Region " Propiedades"
        Public Property NumDoc As String
            Get
                Return mstrNumDoc
            End Get
            Set(value As String)
                mstrNumDoc = value
            End Set
        End Property
          Public Property EsADO As Boolean
            Get
                Return mblnADO
            End Get
            Set(value As Boolean)
                mblnADO = value
            End Set
        End Property
        Public Property ElReporte As CrystalDecisions.CrystalReports.Engine.ReportDocument
            Get
                Return rptReport
            End Get
            Set(value As CrystalDecisions.CrystalReports.Engine.ReportDocument)
                rptReport = value
                 mblnADO=False
            End Set
        End Property
         Public Property ElReporte1 As CrystalDecisions.CrystalReports.Engine.ReportDocument
            Get
                Return rptReport1
            End Get
            Set(value As CrystalDecisions.CrystalReports.Engine.ReportDocument)
                rptReport1 = value
                mblnADO=True
            End Set
        End Property

        Public Property Imprimio As Boolean
            Get
                Return mImprimio
            End Get
            Set(value As Boolean)
                mImprimio = value
            End Set
        End Property
        Public Property DocumentID As Integer
            Get
                Return mDocumentID
            End Get
            Set(value As Integer)
                mDocumentID = value
            End Set
        End Property


        Public Property travelagencybranchId() As Integer
            Get
                Return mtravelagencybranchId
            End Get
            Set(ByVal Value As Integer)
                mtravelagencybranchId = Value
            End Set
        End Property

        Public Property Prefix() As String
            Get
                Return mstrprefix
            End Get
            Set(ByVal Value As String)
                mstrprefix = Value
            End Set
        End Property

#End Region

#Region " Eventos"

        Public Sub Confirmar()
            Try


                If btnConfirmar_Click() Then
                    Me.cmdok_Click()
                End If
            Catch ex As Exception
                Throw ex
            End Try

        End Sub
        Private Sub timer_Click(s As Object, eventarg As EventArgs)
            DirectCast(s, Timer).Stop()

        End Sub
        Public Function ToPDF(ByVal Doc As String) As String
            Try
                Dim bytes As Byte() = New Byte(-1) {}
                Dim content As String = ""
                Dim img As String
                img = String.Empty
                If Doc = "Factura" Then

                    rptReport.ExportToDisk(CrystalDecisions.Shared.ExportFormatType.PortableDocFormat, Configuration.ConfigurationManager.AppSettings("pdfpath").ToString & "\" & Doc & "_" & travelagencybranchId & "_" & DocumentID & ".pdf")
                Else
                    rptReport.ExportToDisk(CrystalDecisions.Shared.ExportFormatType.PortableDocFormat, Configuration.ConfigurationManager.AppSettings("pdfpath").ToString & "\" & Doc & "_" & travelagencybranchId & "_" & DocumentID & ".pdf")

                End If
                Me.mImprimio = True
                rptReport = Nothing
                PrintViewer.ReportSource.close()
                PrintViewer = Nothing
                RaiseEvent Printed(True)
                bytes = File.ReadAllBytes(Configuration.ConfigurationManager.AppSettings("pdfpath").ToString & "\" & Doc & "_" & travelagencybranchId & "_" & DocumentID & ".pdf")
                img = Convert.ToBase64String(bytes)
                Return img
            Catch ex As Exception
                'Return ""
                Throw ex
            End Try


        End Function

        Public Function ToPDFV2(ByVal Doc As String) As Byte()
            Try
                Dim bytes As Byte() = New Byte(-1) {}
                Dim content As String = ""
                If Doc = "Factura" Then
                    If mblnADO
                        rptReport1.ExportToDisk(CrystalDecisions.Shared.ExportFormatType.PortableDocFormat, Configuration.ConfigurationManager.AppSettings("pdfpath").ToString & "\" & Doc & "_" & travelagencybranchId & "_" & DocumentID & ".pdf")
                        Else
                        rptReport.ExportToDisk(CrystalDecisions.Shared.ExportFormatType.PortableDocFormat, Configuration.ConfigurationManager.AppSettings("pdfpath").ToString & "\" & Doc & "_" & travelagencybranchId & "_" & DocumentID & ".pdf")
                    End If
                    
                Else
                    If mblnADO
                             rptReport1.ExportToDisk(CrystalDecisions.Shared.ExportFormatType.PortableDocFormat, Configuration.ConfigurationManager.AppSettings("pdfpath").ToString & "\" & Doc & "_" & travelagencybranchId & "_" & DocumentID & ".pdf")
                        Else
                             rptReport.ExportToDisk(CrystalDecisions.Shared.ExportFormatType.PortableDocFormat, Configuration.ConfigurationManager.AppSettings("pdfpath").ToString & "\" & Doc & "_" & travelagencybranchId & "_" & DocumentID & ".pdf")
                    End If
               
                End If
                Me.mImprimio = True
                rptReport = Nothing
                PrintViewer.ReportSource.close()
                PrintViewer = Nothing
                RaiseEvent Printed(True)
                bytes = File.ReadAllBytes(Configuration.ConfigurationManager.AppSettings("pdfpath").ToString & "\" & Doc & "_" & travelagencybranchId & "_" & DocumentID & ".pdf")
                Return bytes
            Catch ex As Exception
                'Return ""
                Throw ex
            End Try


        End Function
#End Region

#Region " Metodos"

        Public Sub Init(ByVal Doc As String)
            gstrBackOfficeUDLName = "BackOffice.udl"
            Try
                gstrDBPassword = System.Configuration.ConfigurationManager.AppSettings("PwdBD").ToString()
                gstrDBUser = System.Configuration.ConfigurationManager.AppSettings("UserBD").ToString()



                gstrDBServerName = System.Configuration.ConfigurationManager.AppSettings("DBServerName").ToString()
                Select Case Doc
                    Case "Factura"
                        Me.strReport = Configuration.ConfigurationManager.AppSettings("PathReportInvoice").ToString()
                        odb = New UtilitiesA.Utilities
                        Me.cboInvoiceFormat.Location = New System.Drawing.Point(64, 8)
                        dsFormts = odb.getInvoiceParameters(Me.mDocumentID)
                        Me.NumDoc = dsFormts.Tables(0).Rows(0)("invoiceNumber")
                        travelagencybranchId = dsFormts.Tables(0).Rows(0)("travelAgyBranchId")
                        Prefix = dsFormts.Tables(0).Rows(0)("prefix")
                        
                        'Antes
                        'Me.NumDoc = Me.NumDoc.Replace(Prefix, "")
                        GetImageCodeQR(dsFormts.Tables(0).Rows(0)("QRCode"), Me.NumDoc, Directory.GetCurrentDirectory().ToString() & "\CodeQR\")
                        'Cjaramillo - Se realiza replace despues de generar el nombre del QR
                        Me.NumDoc = Me.NumDoc.Replace(Prefix, "")

                        dsFormts = odb.GetReportFormats(travelagencybranchId)
                        cboInvoiceFormat.DisplayMember = "FormatName"
                        cboInvoiceFormat.ValueMember = "ReportName"
                        cboInvoiceFormat.DataSource = dsFormts.Tables(0)
                End Select

            Catch ex As Exception
                Throw ex
            End Try
        End Sub
        Private Sub cmdok_Click()
            Try


                Report = cboInvoiceFormat.SelectedValue
                Dim workRow() As DataRow
                workRow = dsFormts.Tables(0).Select("ReportName='" &
                    cboInvoiceFormat.SelectedValue & "'")

                If IsDBNull(workRow(0).Item("sp")) Then
                    strSp = "sp_FacturaEstandar"
                Else
                    strSp = workRow(0).Item("sp")
                End If
                Me.Imprimir()
            Catch ex As Exception
                Throw ex
            End Try
        End Sub
        Public Function GetImageCodeQR(CodeQR As String, DocumentNumber As String, Ruta As String) As String
            Dim bytes As Byte()
            bytes = Convert.FromBase64String(CodeQR)
            File.WriteAllBytes(Ruta & "\CodeQR" & DocumentNumber & ".png", bytes)
        End Function
        Private Function Imprimir() As Boolean
            Try


                Dim InvoiceNumber As String
                Dim decMonto As Decimal
                Dim strIataCoin As String
                Dim blnresult As Boolean

                Dim ImpOrg As Boolean

                ImpOrg = False

                If Not IsNothing(dsInvoice) Then
                    If dsInvoice.Tables.Count > 0 Then
                        If dsInvoice.Tables(0).Rows.Count > 0 Then
                            InvoiceNumber = dsInvoice.Tables(0).Rows(0)(1)
                            decMonto = dsInvoice.Tables(0).Rows(0)(6)
                            strIataCoin = dsInvoice.Tables(0).Rows(0)(4)
                            dr = dsInvoice.Tables(0).Select("InvoiceNumber='" & InvoiceNumber & "'")
                            travelagencybranchId = dsInvoice.Tables(0).Rows(0)(9)
                            If dr.GetLength(0) > 0 Then
                                Me.CargarInfo()
                                blnresult = True
                            End If
                        Else
                            blnresult = False
                        End If
                    Else
                        blnresult = False
                    End If
                Else
                    blnresult = False
                End If
                Return blnresult
            Catch ex As Exception
                Throw ex
            End Try
        End Function
        Private Sub CargarInfo()
            PrintInvoice(NumDoc, NumDoc, Report, cboInvoiceFormat.SelectedValue, strSp, travelagencybranchId, True)
        End Sub
        Private Sub PrintInvoice(ByVal InitialInvoiceNumber As String, ByVal EndInvoiceNumber As String, ByVal ReportName As String, ByVal Format As String, ByVal SP As String, ByVal AgyBranchId As String, ByVal vOriginal As Boolean)

            Dim oCrParam As New CrystalDecisions.Shared.ParameterField
            Dim MyTable As CrystalDecisions.CrystalReports.Engine.Table
            Dim myLogin As CrystalDecisions.Shared.TableLogOnInfo

            Try
                If IsADOReport(Format) = False Then
                    If (Me.IsHandleCreated = False) Then
                        Dim Handle As IntPtr = Me.Handle
                    End If

                    Try
                        rptReport.Load(strReport, CrystalDecisions.Shared.OpenReportMethod.OpenReportByTempCopy)
                    Catch ex As Exception

                        Me.strReport = Configuration.ConfigurationManager.AppSettings("PathReportInvoice").ToString()
                        Try
                            rptReport.Load(strReport, CrystalDecisions.Shared.OpenReportMethod.OpenReportByTempCopy)
                        Catch ex1 As Exception
                            rptReport.Load(strReport, CrystalDecisions.Shared.OpenReportMethod.OpenReportByTempCopy)
                        End Try

                    End Try

                    rptReport.SetDatabaseLogon(gstrDBUser, gstrDBPassword, gstrDBServerName, "Backoffice")
                    rptReport.SetParameterValue("@InitialInvoiceNumber", InitialInvoiceNumber)
                    rptReport.SetParameterValue("@EndInvoiceNumber", EndInvoiceNumber)
                    rptReport.SetParameterValue("@travelagencybranchId", CInt(AgyBranchId.ToString))
                    rptReport.SetParameterValue("PicturePath", Directory.GetCurrentDirectory().ToString() & "\CodeQR\CodeQR")
                    rptReport.SetParameterValue("@prefix", Prefix.ToString())
                    For Each MyTable In rptReport.Database.Tables
                        myLogin = MyTable.LogOnInfo
                        myLogin.ConnectionInfo.Password = gstrDBPassword
                        myLogin.ConnectionInfo.UserID = gstrDBUser
                        MyTable.ApplyLogOnInfo(myLogin)
                    Next
                    PrintDocument(rptReport)

                Else
                    Dim dsFac As New DataSet
                    Dim parameters As New DataSet
                    'dsFac = odb.getFacturar(parameters.Tables(0).Rows.Item("invoiceNumber").ToString(), parameters.Tables(0).Rows.Item("invoiceNumber").ToString(), parameters.Tables(0).Rows.Item("travelAgencyBranchId").ToString(), SP)
                     dsFac = odb.getFacturar(InitialInvoiceNumber,InitialInvoiceNumber ,CInt(AgyBranchId.ToString()) , SP, Prefix.ToString())

                    Dim row As DataRow
                    Dim strFac As String
                    Dim strMoneda As String
                    strFac = ""
                    For Each row In dsFac.Tables(0).Rows
                        If row.Item("InvoiceNumber") <> strFac Then
                            strMoneda = row.Item("CoinIATACode")
                            strFac = row.Item("InvoiceNumber")
                            MontoLetras = ValorLetras(row.Item("totFactura"), strMoneda)
                        End If
                        row.BeginEdit()
                        row.Item("Monto") = MontoLetras
                        row.EndEdit()
                    Next


                     'Dim rptReport1 As New Integra_Report.Integra_report.ReportDocument
                     rptReport1 = New Integra_Report.Integra_report.ReportDocument
                     Dim tbCurrent As CrystalDecisions.CrystalReports.Engine.Table

                    rptReport1.Load(Configuration.ConfigurationManager.AppSettings("PathReportInvoice").ToString(), CrystalDecisions.Shared.OpenReportMethod.OpenReportByTempCopy)
                     rptReport1.SetParameterValue("PicturePath", Directory.GetCurrentDirectory().ToString() & "\CodeQR\CodeQR")
                    rptReport1.SetParameterValue("@prefix", Prefix.ToString())
                    tbCurrent = rptReport1.Database.Tables(0)
                    tbCurrent.SetDataSource(dsFac.Tables(0))
                    PrintDocument(rptReport1)




                   



                End If
            Catch ex As Exception
                Throw New Exception("Imposible Generar Reporte " + ex.Message)
            End Try

        End Sub
        Public Function ValorLetras(ByVal decValue As Decimal, ByVal strIataCoin As String) As String
            Dim objCoin As Coins.ClsCoins
            Dim intPosInitial As Integer
            Dim MontoLetras As String
            Dim strValue As String
            Dim booBanderaDe As Boolean

            booBanderaDe = False
            strValue = CStr(decValue)
            If InStr(strValue, ".", CompareMethod.Text) = 0 Then
                strValue = strValue + ".0000"
            End If

            If (decValue Mod 1000000) = 0 Then
                booBanderaDe = True
            End If

            objCoin = New Coins.ClsCoins

            Try
                MontoLetras = WrittenAmount(decValue, False)
                With objCoin
                    .UdlFileName = gstrBackOfficeUDLName
                    .IataCode = strIataCoin
                    .Load()
                    If booBanderaDe = True Then
                        MontoLetras = MontoLetras & " DE " & .Name.ToUpper
                    Else
                        intPosInitial = InStr(MontoLetras, " CON ", CompareMethod.Text)
                        If intPosInitial = 0 Then
                            MontoLetras = MontoLetras & Space(1) & .Name.ToUpper
                        Else
                            If CInt(decValue) = 1000000 Then
                                MontoLetras = Mid(MontoLetras, 1, intPosInitial - 1) & " DE " &
                                .Name.ToUpper & Space(1) & Mid(MontoLetras, intPosInitial + 1, Len(MontoLetras)) &
                                Space(1) & .DecimalDescription.ToUpper
                            Else
                                MontoLetras = Mid(MontoLetras, 1, intPosInitial - 1) & Space(1) &
                                .Name.ToUpper & Space(1) & Mid(MontoLetras, intPosInitial + 1, Len(MontoLetras)) &
                                Space(1) & .DecimalDescription.ToUpper
                            End If
                        End If
                    End If
                End With
                Return MontoLetras
            Catch ex As Exception
                Throw New Exception("Se ha generado un error en valor letras: " + ex.Message)
            Finally
                objCoin = Nothing
            End Try
        End Function
        Public Function WrittenAmount(ByVal decValue As Decimal, Optional ByVal blnO_Final As Boolean = True) As String

            Dim dblCentavos As Double
            Dim intContDec As Integer
            Dim intContCent As Integer
            Dim intContMil As Integer
            Dim intContMillon As Integer
            Dim strNumLetras As String
            Dim strDecimalLetras As String
            Dim strNumero As New ArrayList
            Dim strDecenas As New ArrayList
            Dim strCentenas As New ArrayList
            Dim blnNegativo As Boolean
            Dim blnPlural As Boolean

            'Se Carga la Moneda y la descripción de los centavos para la moneda local.

            If Int(decValue) = 0.0# Then

                strNumLetras = "CERO"

            End If

            strNumero.Add(vbNullString)
            strNumero.Add("UN")
            strNumero.Add("DOS")
            strNumero.Add("TRES")
            strNumero.Add("CUATRO")
            strNumero.Add("CINCO")
            strNumero.Add("SEIS")
            strNumero.Add("SIETE")
            strNumero.Add("OCHO")
            strNumero.Add("NUEVE")
            strNumero.Add("DIEZ")
            strNumero.Add("ONCE")
            strNumero.Add("DOCE")
            strNumero.Add("TRECE")
            strNumero.Add("CATORCE")
            strNumero.Add("QUINCE")
            strNumero.Add("DIECISEIS")
            strNumero.Add("DIECISIETE")
            strNumero.Add("DIECIOCHO")
            strNumero.Add("DIECINUEVE")
            strNumero.Add("VEINTE")
            strDecenas.Add(vbNullString)
            strDecenas.Add(vbNullString)
            strDecenas.Add("VEINTI")
            strDecenas.Add("TREINTA")
            strDecenas.Add("CUARENTA")
            strDecenas.Add("CINCUENTA")
            strDecenas.Add("SESENTA")
            strDecenas.Add("SETENTA")
            strDecenas.Add("OCHENTA")
            strDecenas.Add("NOVENTA")
            strDecenas.Add("CIEN")
            strCentenas.Add(vbNullString)
            strCentenas.Add("CIENTO")
            strCentenas.Add("DOSCIENTOS")
            strCentenas.Add("TRESCIENTOS")
            strCentenas.Add("CUATROCIENTOS")
            strCentenas.Add("QUINIENTOS")
            strCentenas.Add("SEISCIENTOS")
            strCentenas.Add("SETECIENTOS")
            strCentenas.Add("OCHOCIENTOS")
            strCentenas.Add("NOVECIENTOS")
            If decValue < 0.0# Then

                blnNegativo = True

                decValue = Math.Abs(decValue)

            End If

            If Int(decValue) <> decValue Then

                dblCentavos = Math.Abs(decValue - Int(decValue))

                decValue = Int(decValue)

            End If

            Do While decValue >= 1000000.0#

                intContMillon = intContMillon + 1

                decValue = decValue - 1000000.0#

            Loop



            Do While decValue >= 1000.0#

                intContMil = intContMil + 1

                decValue = decValue - 1000.0#

            Loop



            Do While decValue >= 100.0#

                intContCent = intContCent + 1

                decValue = decValue - 100.0#

            Loop



            If Not (decValue > 10.0# And decValue <= 20.0#) Then

                Do While decValue >= 10.0#

                    intContDec = intContDec + 1

                    decValue = decValue - 10.0#

                Loop

            End If



            If intContMillon > 0 Then

                If intContMillon >= 1 Then   'si el número es >1000000 usa recursividad

                    strNumLetras = WrittenAmount(intContMillon, False)

                    If Not blnPlural Then blnPlural = (intContMillon > 1)

                    intContMillon = 0

                End If

                strNumLetras = Trim(strNumLetras) & strNumero(intContMillon) & " MILLON"

                'IIf(blnPlural, "ES ", " ")
                If blnPlural Then
                    strNumLetras = strNumLetras & "ES "
                Else
                    strNumLetras = strNumLetras & " "
                End If
            End If



            If intContMil > 0 Then

                If intContMil >= 1 Then   'si el número es >100000 usa recursividad

                    strNumLetras = strNumLetras & WrittenAmount(intContMil, False)

                    intContMil = 0

                End If

                strNumLetras = Trim(strNumLetras) & strNumero(intContMil) & " MIL "

            End If



            If intContCent > 0 Then

                If intContCent = 1 And intContDec = 0 And decValue = 0.0# Then

                    strNumLetras = strNumLetras & "CIEN"

                Else

                    strNumLetras = strNumLetras & strCentenas(intContCent) & " "

                End If

            End If



            If intContDec >= 1 Then

                If intContDec = 1 Then

                    strNumLetras = strNumLetras & strNumero(10)

                Else

                    strNumLetras = strNumLetras & strDecenas(intContDec)

                End If



                If intContDec >= 3 And decValue > 0.0# Then

                    strNumLetras = strNumLetras & " Y "

                End If

            Else

                If decValue >= 0.0# And decValue <= 20.0# Then

                    strNumLetras = strNumLetras & strNumero(decValue)

                    If decValue = 1.0# And blnO_Final Then

                        strNumLetras = strNumLetras & "O"

                    End If

                    If dblCentavos > 0.0# Then

                        strDecimalLetras = WrittenAmount(Format$(CInt(dblCentavos * 100.0#), "00"), True)

                        strNumLetras = Trim(strNumLetras) & " CON " & strDecimalLetras '& " CENTAVOS"

                    End If

                    WrittenAmount = strNumLetras

                    Exit Function

                End If

            End If



            If decValue > 0.0# Then

                strNumLetras = strNumLetras & strNumero(decValue)

                If decValue = 1.0# And blnO_Final Then

                    strNumLetras = strNumLetras & "O"

                End If

            End If



            If dblCentavos > 0.0# Then

                strDecimalLetras = WrittenAmount(Format$(CInt(dblCentavos * 100.0#), "00"), True)

                strNumLetras = strNumLetras & " CON " + strDecimalLetras '& " CENTAVOS"

            End If



            WrittenAmount = IIf(blnNegativo, "(" & strNumLetras & ")", strNumLetras)

        End Function
        Private Function IsADOReport(ByVal Format As String) As Boolean
            ' Dim odb As New u
            Dim IsADO As Boolean
            Dim row As DataRow
            Dim dsFormts1 As New DataSet
            dsFormts = odb.GetReportFormats(Me.travelagencybranchId)
            For Each row In dsFormts.Tables(0).Rows
                If row.Item("ReportName") = Format Then
                    IsADO = row.Item("IsADO")
                End If
            Next

            Return IsADO
        End Function
        Private Function btnConfirmar_Click() As Boolean
            Try


                Dim blnResult As Boolean

                Me.dsInvoice = odb.getInvoice(mDocumentID)
                If dsInvoice.Tables(0).Rows.Count = 0 Then

                    blnResult = False
                Else
                    blnResult = True
                End If
                Return blnResult
            Catch ex As Exception
                Throw ex
            End Try
        End Function
        Private Function PrintDocument(ByVal Report As CrystalDecisions.CrystalReports.Engine.ReportDocument)

            Try
                PrintViewer.ReportSource = Report
                PrintViewer.ParameterFieldInfo = Report.ParameterFields
                PrintViewer.Refresh()
            Catch ex As Exception
                MsgBox(ex.InnerException.ToString())
            End Try

        End Function

#End Region

        Private Overloads Function AddParameter(ByVal Name As String, ByVal Type As DbType, ByVal Value As String, ByVal Direction As Data.ParameterDirection)
            Dim oParam = New SqlClient.SqlParameter
            oParam.ParameterName = Name
            oParam.DbType = Type
            oParam.Value = Value
            oParam.Direction = Direction
            objParameters.Add(oParam)
        End Function
        Private Sub frmSearchDoc_Load(sender As Object, e As EventArgs) Handles Me.Load
            rptReport = ElReporte
            rptReport1=ElReporte
        End Sub

    End Class
End Namespace

