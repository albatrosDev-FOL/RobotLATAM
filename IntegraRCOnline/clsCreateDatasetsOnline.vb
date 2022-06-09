
Public Class clsCreateDatasetsOnline
    Public Function CreateInvoiceDataset() As DataSet
        'InvoiceId()
        'BalanceValue()
        'InvoiceNumber()
        'CustomerId()
        Dim dsBalance As DataSet
        Dim dtDataTable As DataTable
        Dim dcDataColumn As DataColumn

        dsBalance = New DataSet

        '*********DAtaTable CustomerBills*****************************
        dtDataTable = New DataTable("Invoice")

        'InvoiceId"
        dcDataColumn = New DataColumn("InvoiceId", System.Type.GetType("System.Int32"))
        dcDataColumn.ReadOnly = False
        dtDataTable.Columns.Add(dcDataColumn)

        'BalanceValue"
        dcDataColumn = New DataColumn("BalanceValue", System.Type.GetType("System.Decimal"))
        dcDataColumn.ReadOnly = False
        dtDataTable.Columns.Add(dcDataColumn)

        'ValorAplicado"
        dcDataColumn = New DataColumn("ValorAplicado", System.Type.GetType("System.Decimal"))
        dcDataColumn.ReadOnly = False
        dtDataTable.Columns.Add(dcDataColumn)
        'valor en pesos
        dcDataColumn = New DataColumn("Pesos", System.Type.GetType("System.Decimal"))
        dcDataColumn.ReadOnly = False
        dtDataTable.Columns.Add(dcDataColumn)

        'InvoiceNumber"
        dcDataColumn = New DataColumn("InvoiceNumber", System.Type.GetType("System.String"))
        dcDataColumn.ReadOnly = False
        dtDataTable.Columns.Add(dcDataColumn)

        'CustomerId"
        dcDataColumn = New DataColumn("CustomerId", System.Type.GetType("System.Int32"))
        dcDataColumn.ReadOnly = False
        dtDataTable.Columns.Add(dcDataColumn)


        'TravelAgencyBranchId
        dcDataColumn = New DataColumn("TravelAgencyBranchId", System.Type.GetType("System.Int32"))
        dcDataColumn.ReadOnly = False
        dtDataTable.Columns.Add(dcDataColumn)

        'TravelAgencyBranchName
        dcDataColumn = New DataColumn("TravelAgencyBranchName", System.Type.GetType("System.String"))
        dcDataColumn.ReadOnly = False
        dtDataTable.Columns.Add(dcDataColumn)

        dsBalance.Tables.Add(dtDataTable)
        Return dsBalance
        dtDataTable = Nothing
        dcDataColumn = Nothing
    End Function

    Public Function CreateInvoiceDatasetRC() As DataSet
        'InvoiceId()
        'BalanceValue()
        'InvoiceNumber()
        'CustomerId()
        Dim dsBalance As DataSet
        Dim dtDataTable As DataTable
        Dim dcDataColumn As DataColumn

        dsBalance = New DataSet

        '*********DAtaTable CustomerBills*****************************
        dtDataTable = New DataTable("Invoice")

        'InvoiceId"
        dcDataColumn = New DataColumn("InvoiceId", System.Type.GetType("System.Int32"))
        dcDataColumn.ReadOnly = False
        dtDataTable.Columns.Add(dcDataColumn)

        'Saldo en Pesos"
        dcDataColumn = New DataColumn("Pesos", System.Type.GetType("System.Decimal"))
        dcDataColumn.ReadOnly = False
        dtDataTable.Columns.Add(dcDataColumn)

        'Saldo en Dolares
        dcDataColumn = New DataColumn("Dolares", System.Type.GetType("System.Decimal"))
        dcDataColumn.ReadOnly = False
        dtDataTable.Columns.Add(dcDataColumn)

        'ValorAplicado"
        dcDataColumn = New DataColumn("ValorAplicado", System.Type.GetType("System.Decimal"))
        dcDataColumn.ReadOnly = False
        dtDataTable.Columns.Add(dcDataColumn)

        'ValorAplicadoCOP"
        dcDataColumn = New DataColumn("ValorAplicadoCOP", System.Type.GetType("System.Decimal"))
        dcDataColumn.ReadOnly = False
        dtDataTable.Columns.Add(dcDataColumn)

        'ValorAplicadoUSD"
        dcDataColumn = New DataColumn("ValorAplicadoUSD", System.Type.GetType("System.Decimal"))
        dcDataColumn.ReadOnly = False
        dtDataTable.Columns.Add(dcDataColumn)


        'InvoiceNumber"
        dcDataColumn = New DataColumn("InvoiceNumber", System.Type.GetType("System.String"))
        dcDataColumn.ReadOnly = False
        dtDataTable.Columns.Add(dcDataColumn)

        'CustomerId"
        dcDataColumn = New DataColumn("CustomerId", System.Type.GetType("System.Int32"))
        dcDataColumn.ReadOnly = False
        dtDataTable.Columns.Add(dcDataColumn)

        'TravelAgencyBranchId
        dcDataColumn = New DataColumn("TravelAgencyBranchId", System.Type.GetType("System.Int32"))
        dcDataColumn.ReadOnly = False
        dtDataTable.Columns.Add(dcDataColumn)

        'TravelAgencyBranchName
        dcDataColumn = New DataColumn("TravelAgencyBranchName", System.Type.GetType("System.String"))
        dcDataColumn.ReadOnly = False
        dtDataTable.Columns.Add(dcDataColumn)

        '' TRM INVOICE MONEDA DE FACTURA
        dcDataColumn = New DataColumn("TRMINVOICE", System.Type.GetType("System.Decimal"))
        dcDataColumn.ReadOnly = False
        dtDataTable.Columns.Add(dcDataColumn)

        'Moneda
        dcDataColumn = New DataColumn("CoinIATACode", System.Type.GetType("System.String"))
        dcDataColumn.ReadOnly = False
        dtDataTable.Columns.Add(dcDataColumn)

        dsBalance.Tables.Add(dtDataTable)
        Return dsBalance
        dtDataTable = Nothing
        dcDataColumn = Nothing
    End Function

    Public Function ConceptsDataset() As DataSet
        Dim dsConcepts
        Dim dtDataTable As DataTable
        Dim dcDataColumn As DataColumn

        dsConcepts = New DataSet
        dtDataTable = New DataTable("Concepts")

        dcDataColumn = New DataColumn("ConceptID", System.Type.GetType("System.Int32"))
        dcDataColumn.ReadOnly = False
        dtDataTable.Columns.Add(dcDataColumn)

        dcDataColumn = New DataColumn("Description", System.Type.GetType("System.String"))
        dcDataColumn.ReadOnly = False
        dtDataTable.Columns.Add(dcDataColumn)

        dcDataColumn = New DataColumn("Amount", System.Type.GetType("System.Decimal"))
        dcDataColumn.ReadOnly = False
        dtDataTable.Columns.Add(dcDataColumn)

        dcDataColumn = New DataColumn("CostCenter", System.Type.GetType("System.Int32"))
        dcDataColumn.ReadOnly = False
        dtDataTable.Columns.Add(dcDataColumn)

        dcDataColumn = New DataColumn("Base", System.Type.GetType("System.Decimal"))
        dcDataColumn.ReadOnly = False
        dtDataTable.Columns.Add(dcDataColumn)

        dsConcepts.Tables.Add(dtDataTable)
        dtDataTable = Nothing
        dcDataColumn = Nothing
        Return dsConcepts
    End Function

    Public Function DepositDataset() As DataSet
        Dim dsDeposit
        Dim dtDataTable As DataTable
        Dim dcDataColumn As DataColumn

        dsDeposit = New DataSet
        dtDataTable = New DataTable("Deposit")

        dcDataColumn = New DataColumn("DepositID", System.Type.GetType("System.Int32"))
        dcDataColumn.ReadOnly = False
        dtDataTable.Columns.Add(dcDataColumn)

        dcDataColumn = New DataColumn("DocumentNumber", System.Type.GetType("System.String"))
        dcDataColumn.ReadOnly = False
        dtDataTable.Columns.Add(dcDataColumn)

        dcDataColumn = New DataColumn("Amount", System.Type.GetType("System.Decimal"))
        dcDataColumn.ReadOnly = False
        dtDataTable.Columns.Add(dcDataColumn)

        dcDataColumn = New DataColumn("Saldo", System.Type.GetType("System.Decimal"))
        dcDataColumn.ReadOnly = False
        dtDataTable.Columns.Add(dcDataColumn)

        dcDataColumn = New DataColumn("TravelAgencyBranchID", System.Type.GetType("System.Int32"))
        dcDataColumn.ReadOnly = False
        dtDataTable.Columns.Add(dcDataColumn)

        dcDataColumn = New DataColumn("State", System.Type.GetType("System.String"))
        dcDataColumn.ReadOnly = False
        dtDataTable.Columns.Add(dcDataColumn)

        dsDeposit.Tables.Add(dtDataTable)
        dtDataTable = Nothing
        dcDataColumn = Nothing
        Return dsDeposit
    End Function

    Public Function ConceptsDatasetAndTP() As DataSet
        Dim dsConcepts
        Dim dtDataTable As DataTable
        Dim dcDataColumn As DataColumn

        dsConcepts = New DataSet
        dtDataTable = New DataTable("Concepts")

        dcDataColumn = New DataColumn("ConceptID", System.Type.GetType("System.Int32"))
        dcDataColumn.ReadOnly = False
        dtDataTable.Columns.Add(dcDataColumn)

        dcDataColumn = New DataColumn("Description", System.Type.GetType("System.String"))
        dcDataColumn.ReadOnly = False
        dtDataTable.Columns.Add(dcDataColumn)

        dcDataColumn = New DataColumn("Amount", System.Type.GetType("System.Decimal"))
        dcDataColumn.ReadOnly = False
        dtDataTable.Columns.Add(dcDataColumn)

        dcDataColumn = New DataColumn("CostCenter", System.Type.GetType("System.Int32"))
        dcDataColumn.ReadOnly = False
        dtDataTable.Columns.Add(dcDataColumn)

        dcDataColumn = New DataColumn("Base", System.Type.GetType("System.Decimal"))
        dcDataColumn.ReadOnly = False
        dtDataTable.Columns.Add(dcDataColumn)

        dcDataColumn = New DataColumn("ThirdPartyID", System.Type.GetType("System.Int32"))
        dcDataColumn.ReadOnly = False
        dtDataTable.Columns.Add(dcDataColumn)

        dsConcepts.Tables.Add(dtDataTable)
        dtDataTable = Nothing
        dcDataColumn = Nothing
        Return dsConcepts
    End Function

    Public Function RCAnullationDataset() As DataSet
        Dim dsRCAnullation
        Dim dtDataTable As DataTable
        Dim dcDataColumn As DataColumn

        'InvoiceNumber
        'Value
        'DocumentNumber
        'CoinIATACode
        'TravelAgyBranchId
        'InvoiceId
        dsRCAnullation = New DataSet
        dtDataTable = New DataTable("RCAnullation")

        dcDataColumn = New DataColumn("InvoiceNumber", System.Type.GetType("System.Int32"))
        dcDataColumn.ReadOnly = False
        dtDataTable.Columns.Add(dcDataColumn)

        dcDataColumn = New DataColumn("Value", System.Type.GetType("System.Decimal"))
        dcDataColumn.ReadOnly = False
        dtDataTable.Columns.Add(dcDataColumn)

        dcDataColumn = New DataColumn("DocumentNumber", System.Type.GetType("System.Int32"))
        dcDataColumn.ReadOnly = False
        dtDataTable.Columns.Add(dcDataColumn)

        dcDataColumn = New DataColumn("CoinIATACode", System.Type.GetType("System.String"))
        dcDataColumn.ReadOnly = False
        dtDataTable.Columns.Add(dcDataColumn)

        dcDataColumn = New DataColumn("TravelAgyBranchId", System.Type.GetType("System.Int32"))
        dcDataColumn.ReadOnly = False
        dtDataTable.Columns.Add(dcDataColumn)

        dcDataColumn = New DataColumn("InvoiceId", System.Type.GetType("System.Int32"))
        dcDataColumn.ReadOnly = False
        dtDataTable.Columns.Add(dcDataColumn)

        dsRCAnullation.Tables.Add(dtDataTable)
        dtDataTable = Nothing
        dcDataColumn = Nothing
        Return dsRCAnullation
    End Function

    Public Function ContabilizationDataset() As DataSet
        Dim dsConcepts
        Dim dtDataTable As DataTable
        Dim dcDataColumn As DataColumn

        dsConcepts = New DataSet
        dtDataTable = New DataTable("Contabilization")

        dcDataColumn = New DataColumn("DocumentNumber", System.Type.GetType("System.String"))
        dcDataColumn.ReadOnly = False
        dtDataTable.Columns.Add(dcDataColumn)

        dcDataColumn = New DataColumn("AgencyBranchID", System.Type.GetType("System.Int32"))
        dcDataColumn.ReadOnly = False
        dtDataTable.Columns.Add(dcDataColumn)

        dcDataColumn = New DataColumn("AccountingDocumentID", System.Type.GetType("System.Int32"))
        dcDataColumn.ReadOnly = False
        dtDataTable.Columns.Add(dcDataColumn)

        dcDataColumn = New DataColumn("ThirdPartyID", System.Type.GetType("System.Int32"))
        dcDataColumn.ReadOnly = False
        dtDataTable.Columns.Add(dcDataColumn)

        dcDataColumn = New DataColumn("Pesos", System.Type.GetType("System.Decimal"))
        dcDataColumn.ReadOnly = False
        dtDataTable.Columns.Add(dcDataColumn)

        dsConcepts.Tables.Add(dtDataTable)
        dtDataTable = Nothing
        dcDataColumn = Nothing
        Return dsConcepts
    End Function

    Public Function SettlementsDataset() As DataSet
        Dim mdsSettlements As DataSet
        Dim dtDataTable As DataTable
        Dim dcDataColumn As DataColumn

        mdsSettlements = New DataSet

        dtDataTable = New DataTable("Settlements")

        dcDataColumn = New DataColumn("ID", System.Type.GetType("System.Int32"))
        dcDataColumn.ReadOnly = False
        dtDataTable.Columns.Add(dcDataColumn)

        dcDataColumn = New DataColumn("CompanyID", System.Type.GetType("System.Int32"))
        dcDataColumn.ReadOnly = False
        dtDataTable.Columns.Add(dcDataColumn)

        dcDataColumn = New DataColumn("AgencyBranchID", System.Type.GetType("System.Int32"))
        dcDataColumn.ReadOnly = False
        dtDataTable.Columns.Add(dcDataColumn)

        dcDataColumn = New DataColumn("DocumentID", System.Type.GetType("System.Int32"))
        dcDataColumn.ReadOnly = False
        dtDataTable.Columns.Add(dcDataColumn)

        dcDataColumn = New DataColumn("DocumentNumber", System.Type.GetType("System.String"))
        dcDataColumn.ReadOnly = False
        dtDataTable.Columns.Add(dcDataColumn)

        dcDataColumn = New DataColumn("Date", System.Type.GetType("System.DateTime"))
        dcDataColumn.ReadOnly = False
        dtDataTable.Columns.Add(dcDataColumn)

        dcDataColumn = New DataColumn("Month", System.Type.GetType("System.Int32"))
        dcDataColumn.ReadOnly = False
        dtDataTable.Columns.Add(dcDataColumn)

        dcDataColumn = New DataColumn("Year", System.Type.GetType("System.Int32"))
        dcDataColumn.ReadOnly = False
        dtDataTable.Columns.Add(dcDataColumn)

        dcDataColumn = New DataColumn("AccountID", System.Type.GetType("System.Int32"))
        dcDataColumn.ReadOnly = False
        dtDataTable.Columns.Add(dcDataColumn)

        dcDataColumn = New DataColumn("AccountClass", System.Type.GetType("System.String"))
        dcDataColumn.ReadOnly = False
        dtDataTable.Columns.Add(dcDataColumn)

        dcDataColumn = New DataColumn("AccountGroup", System.Type.GetType("System.String"))
        dcDataColumn.ReadOnly = False
        dtDataTable.Columns.Add(dcDataColumn)

        dcDataColumn = New DataColumn("AccountGreater", System.Type.GetType("System.String"))
        dcDataColumn.ReadOnly = False
        dtDataTable.Columns.Add(dcDataColumn)

        dcDataColumn = New DataColumn("SubAccount", System.Type.GetType("System.String"))
        dcDataColumn.ReadOnly = False
        dtDataTable.Columns.Add(dcDataColumn)

        dcDataColumn = New DataColumn("AuxiliarAccount", System.Type.GetType("System.String"))
        dcDataColumn.ReadOnly = False
        dtDataTable.Columns.Add(dcDataColumn)

        dcDataColumn = New DataColumn("ThirdPartyID", System.Type.GetType("System.Int32"))
        dcDataColumn.ReadOnly = False
        dtDataTable.Columns.Add(dcDataColumn)

        dcDataColumn = New DataColumn("CenterCostID", System.Type.GetType("System.Int32"))
        dcDataColumn.ReadOnly = False
        dtDataTable.Columns.Add(dcDataColumn)

        dcDataColumn = New DataColumn("MovementType", System.Type.GetType("System.String"))
        dcDataColumn.ReadOnly = False
        dtDataTable.Columns.Add(dcDataColumn)

        dcDataColumn = New DataColumn("Value", System.Type.GetType("System.Decimal"))
        dcDataColumn.ReadOnly = False
        dtDataTable.Columns.Add(dcDataColumn)

        dcDataColumn = New DataColumn("Credit", System.Type.GetType("System.Decimal"))
        dcDataColumn.ReadOnly = False
        dtDataTable.Columns.Add(dcDataColumn)

        dcDataColumn = New DataColumn("Debit", System.Type.GetType("System.Decimal"))
        dcDataColumn.ReadOnly = False
        dtDataTable.Columns.Add(dcDataColumn)

        dcDataColumn = New DataColumn("Base", System.Type.GetType("System.Decimal"))
        dcDataColumn.ReadOnly = False
        dtDataTable.Columns.Add(dcDataColumn)

        dcDataColumn = New DataColumn("Detail", System.Type.GetType("System.String"))
        dcDataColumn.ReadOnly = False
        dtDataTable.Columns.Add(dcDataColumn)

        dcDataColumn = New DataColumn("Closed", System.Type.GetType("System.Boolean"))
        dcDataColumn.ReadOnly = False
        dtDataTable.Columns.Add(dcDataColumn)

        dcDataColumn = New DataColumn("TransactionID", System.Type.GetType("System.Int32"))
        dcDataColumn.ReadOnly = False
        dtDataTable.Columns.Add(dcDataColumn)

        '''Mod : ojh
        dcDataColumn = New DataColumn("Nit", System.Type.GetType("System.String"))
        dcDataColumn.ReadOnly = False
        dcDataColumn.AllowDBNull = True
        dtDataTable.Columns.Add(dcDataColumn)

        dcDataColumn = New DataColumn("ThirdPartyName", System.Type.GetType("System.String"))
        dcDataColumn.ReadOnly = False
        dcDataColumn.AllowDBNull = True
        dtDataTable.Columns.Add(dcDataColumn)


        '''

        mdsSettlements.Tables.Add(dtDataTable)
        dtDataTable = Nothing
        dcDataColumn = Nothing

        Return mdsSettlements
    End Function

    Public Function EgresoDataset() As DataSet
        Dim mdsSettlements As DataSet
        Dim dtDataTable As DataTable
        Dim dcDataColumn As DataColumn

        mdsSettlements = New DataSet

        dtDataTable = New DataTable("Settlements")

        dcDataColumn = New DataColumn("ID", System.Type.GetType("System.Int32"))
        dcDataColumn.ReadOnly = False
        dtDataTable.Columns.Add(dcDataColumn)

        dcDataColumn = New DataColumn("CompanyID", System.Type.GetType("System.Int32"))
        dcDataColumn.ReadOnly = False
        dtDataTable.Columns.Add(dcDataColumn)

        dcDataColumn = New DataColumn("AgencyBranchID", System.Type.GetType("System.Int32"))
        dcDataColumn.ReadOnly = False
        dtDataTable.Columns.Add(dcDataColumn)

        dcDataColumn = New DataColumn("DocumentID", System.Type.GetType("System.Int32"))
        dcDataColumn.ReadOnly = False
        dtDataTable.Columns.Add(dcDataColumn)

        dcDataColumn = New DataColumn("DocumentNumber", System.Type.GetType("System.String"))
        dcDataColumn.ReadOnly = False
        dtDataTable.Columns.Add(dcDataColumn)

        dcDataColumn = New DataColumn("Date", System.Type.GetType("System.DateTime"))
        dcDataColumn.ReadOnly = False
        dtDataTable.Columns.Add(dcDataColumn)

        dcDataColumn = New DataColumn("Month", System.Type.GetType("System.Int32"))
        dcDataColumn.ReadOnly = False
        dtDataTable.Columns.Add(dcDataColumn)

        dcDataColumn = New DataColumn("Year", System.Type.GetType("System.Int32"))
        dcDataColumn.ReadOnly = False
        dtDataTable.Columns.Add(dcDataColumn)

        dcDataColumn = New DataColumn("AccountID", System.Type.GetType("System.Int32"))
        dcDataColumn.ReadOnly = False
        dtDataTable.Columns.Add(dcDataColumn)

        dcDataColumn = New DataColumn("AccountClass", System.Type.GetType("System.String"))
        dcDataColumn.ReadOnly = False
        dtDataTable.Columns.Add(dcDataColumn)

        dcDataColumn = New DataColumn("AccountGroup", System.Type.GetType("System.String"))
        dcDataColumn.ReadOnly = False
        dtDataTable.Columns.Add(dcDataColumn)

        dcDataColumn = New DataColumn("AccountGreater", System.Type.GetType("System.String"))
        dcDataColumn.ReadOnly = False
        dtDataTable.Columns.Add(dcDataColumn)

        dcDataColumn = New DataColumn("SubAccount", System.Type.GetType("System.String"))
        dcDataColumn.ReadOnly = False
        dtDataTable.Columns.Add(dcDataColumn)

        dcDataColumn = New DataColumn("AuxiliarAccount", System.Type.GetType("System.String"))
        dcDataColumn.ReadOnly = False
        dtDataTable.Columns.Add(dcDataColumn)

        dcDataColumn = New DataColumn("ThirdPartyID", System.Type.GetType("System.Int32"))
        dcDataColumn.ReadOnly = False
        dtDataTable.Columns.Add(dcDataColumn)

        dcDataColumn = New DataColumn("CenterCostID", System.Type.GetType("System.Int32"))
        dcDataColumn.ReadOnly = False
        dtDataTable.Columns.Add(dcDataColumn)

        dcDataColumn = New DataColumn("MovementType", System.Type.GetType("System.String"))
        dcDataColumn.ReadOnly = False
        dtDataTable.Columns.Add(dcDataColumn)

        dcDataColumn = New DataColumn("Value", System.Type.GetType("System.Decimal"))
        dcDataColumn.ReadOnly = False
        dtDataTable.Columns.Add(dcDataColumn)

        dcDataColumn = New DataColumn("Base", System.Type.GetType("System.Decimal"))
        dcDataColumn.ReadOnly = False
        dtDataTable.Columns.Add(dcDataColumn)

        dcDataColumn = New DataColumn("Detail", System.Type.GetType("System.String"))
        dcDataColumn.ReadOnly = False
        dtDataTable.Columns.Add(dcDataColumn)

        dcDataColumn = New DataColumn("Closed", System.Type.GetType("System.Boolean"))
        dcDataColumn.ReadOnly = False
        dtDataTable.Columns.Add(dcDataColumn)

        dcDataColumn = New DataColumn("TransactionID", System.Type.GetType("System.Int32"))
        dcDataColumn.ReadOnly = False
        dtDataTable.Columns.Add(dcDataColumn)

        mdsSettlements.Tables.Add(dtDataTable)
        dtDataTable = Nothing
        dcDataColumn = Nothing

        Return mdsSettlements
    End Function

    Public Function DocumentDetailsDatasetTP() As DataSet
        Dim dsDocumentDetails As DataSet
        Dim dtDataTable As DataTable
        Dim dcDataColumn As DataColumn

        dsDocumentDetails = New DataSet
        dtDataTable = New DataTable("DocumentDetails")

        'DocumentNumber
        dcDataColumn = New DataColumn("DocumentNumber", System.Type.GetType("System.String"))
        dcDataColumn.ReadOnly = False
        dtDataTable.Columns.Add(dcDataColumn)

        'AccountingDocumentID
        dcDataColumn = New DataColumn("AccountingDocumentID", System.Type.GetType("System.Int32"))
        dcDataColumn.ReadOnly = False
        dtDataTable.Columns.Add(dcDataColumn)

        'AgencyBranchID
        dcDataColumn = New DataColumn("AgencyBranchID", System.Type.GetType("System.Int32"))
        dcDataColumn.ReadOnly = False
        dtDataTable.Columns.Add(dcDataColumn)

        'ConceptID
        dcDataColumn = New DataColumn("ConceptID", System.Type.GetType("System.Int32"))
        dcDataColumn.ReadOnly = False
        dtDataTable.Columns.Add(dcDataColumn)

        'ConceptAmount
        dcDataColumn = New DataColumn("ConceptAmount", System.Type.GetType("System.Decimal"))
        dcDataColumn.ReadOnly = False
        dtDataTable.Columns.Add(dcDataColumn)

        '@intCostCenter int, 
        dcDataColumn = New DataColumn("CostCenter", System.Type.GetType("System.Int32"))
        dcDataColumn.ReadOnly = False
        dtDataTable.Columns.Add(dcDataColumn)

        '@decBase  decimal(18,2)
        dcDataColumn = New DataColumn("Base", System.Type.GetType("System.Decimal"))
        dcDataColumn.ReadOnly = False
        dtDataTable.Columns.Add(dcDataColumn)

        '@intConceptThirdPartyID int
        dcDataColumn = New DataColumn("ConceptThirdPartyID", System.Type.GetType("System.Int32"))
        dcDataColumn.ReadOnly = False
        dtDataTable.Columns.Add(dcDataColumn)
        'Indica si se toma el Sucursal de la Factura o del Recibo
        dcDataColumn = New DataColumn("GetInvoiceAgencyBranchId", System.Type.GetType("System.Int32"))
        dcDataColumn.ReadOnly = False
        dtDataTable.Columns.Add(dcDataColumn)

        'Id del encabezado del Documento
        dcDataColumn = New DataColumn("TreasuryDocumentId", System.Type.GetType("System.Int32"))
        dcDataColumn.ReadOnly = False
        dtDataTable.Columns.Add(dcDataColumn)

        '' TRMINVOICE TRM DE CADA FACTURA
        dcDataColumn = New DataColumn("TRMINVOICE", System.Type.GetType("System.Decimal"))
        dcDataColumn.ReadOnly = False
        dtDataTable.Columns.Add(dcDataColumn)

        '' COININVOICE MONEDA DE CADA FACTURA
        dcDataColumn = New DataColumn("COININVOICE", System.Type.GetType("System.String"))
        dcDataColumn.ReadOnly = False
        dtDataTable.Columns.Add(dcDataColumn)

        dsDocumentDetails.Tables.Add(dtDataTable)
        dtDataTable = Nothing
        dcDataColumn = Nothing
        Return dsDocumentDetails
    End Function

    Public Function DocumentDetailsDataset() As DataSet
        Dim dsDocumentDetails As DataSet
        Dim dtDataTable As DataTable
        Dim dcDataColumn As DataColumn

        dsDocumentDetails = New DataSet
        dtDataTable = New DataTable("DocumentDetails")

        'DocumentNumber
        dcDataColumn = New DataColumn("DocumentNumber", System.Type.GetType("System.Int32"))
        dcDataColumn.ReadOnly = False
        dtDataTable.Columns.Add(dcDataColumn)

        'AccountingDocumentID
        dcDataColumn = New DataColumn("AccountingDocumentID", System.Type.GetType("System.Int32"))
        dcDataColumn.ReadOnly = False
        dtDataTable.Columns.Add(dcDataColumn)

        'AgencyBranchID
        dcDataColumn = New DataColumn("AgencyBranchID", System.Type.GetType("System.Int32"))
        dcDataColumn.ReadOnly = False
        dtDataTable.Columns.Add(dcDataColumn)

        'ConceptID
        dcDataColumn = New DataColumn("ConceptID", System.Type.GetType("System.Int32"))
        dcDataColumn.ReadOnly = False
        dtDataTable.Columns.Add(dcDataColumn)

        'ConceptAmount
        dcDataColumn = New DataColumn("ConceptAmount", System.Type.GetType("System.Decimal"))
        dcDataColumn.ReadOnly = False
        dtDataTable.Columns.Add(dcDataColumn)

        dsDocumentDetails.Tables.Add(dtDataTable)
        dtDataTable = Nothing
        dcDataColumn = Nothing
        Return dsDocumentDetails
    End Function

    Public Function OutComeDocumentDetailsDataset() As DataSet
        Dim dsDocumentDetails As DataSet
        Dim dtDataTable As DataTable
        Dim dcDataColumn As DataColumn

        dsDocumentDetails = New DataSet
        dtDataTable = New DataTable("DocumentDetails")

        'DocumentNumber
        dcDataColumn = New DataColumn("DocumentNumber", System.Type.GetType("System.Int32"))
        dcDataColumn.ReadOnly = False
        dtDataTable.Columns.Add(dcDataColumn)

        'AccountingDocumentID
        dcDataColumn = New DataColumn("AccountingDocumentID", System.Type.GetType("System.Int32"))
        dcDataColumn.ReadOnly = False
        dtDataTable.Columns.Add(dcDataColumn)

        'AgencyBranchID
        dcDataColumn = New DataColumn("AgencyBranchID", System.Type.GetType("System.Int32"))
        dcDataColumn.ReadOnly = False
        dtDataTable.Columns.Add(dcDataColumn)

        'ConceptID
        dcDataColumn = New DataColumn("ConceptID", System.Type.GetType("System.Int32"))
        dcDataColumn.ReadOnly = False
        dtDataTable.Columns.Add(dcDataColumn)

        'ConceptAmount
        dcDataColumn = New DataColumn("ConceptAmount", System.Type.GetType("System.Decimal"))
        dcDataColumn.ReadOnly = False
        dtDataTable.Columns.Add(dcDataColumn)

        'CostCenter
        dcDataColumn = New DataColumn("CostCenter", System.Type.GetType("System.Int32"))
        dcDataColumn.ReadOnly = False
        dtDataTable.Columns.Add(dcDataColumn)

        dsDocumentDetails.Tables.Add(dtDataTable)
        dtDataTable = Nothing
        dcDataColumn = Nothing
        Return dsDocumentDetails
    End Function

    Public Function NotesDocumentDetailsDataset() As DataSet
        Dim dsDocumentDetails As DataSet
        Dim dtDataTable As DataTable
        Dim dcDataColumn As DataColumn

        dsDocumentDetails = New DataSet
        dtDataTable = New DataTable("DocumentDetails")

        'DocumentNumber
        dcDataColumn = New DataColumn("DocumentNumber", System.Type.GetType("System.Int32"))
        dcDataColumn.ReadOnly = False
        dtDataTable.Columns.Add(dcDataColumn)

        'AccountingDocumentID
        dcDataColumn = New DataColumn("AccountingDocumentID", System.Type.GetType("System.Int32"))
        dcDataColumn.ReadOnly = False
        dtDataTable.Columns.Add(dcDataColumn)

        'AgencyBranchID
        dcDataColumn = New DataColumn("AgencyBranchID", System.Type.GetType("System.Int32"))
        dcDataColumn.ReadOnly = False
        dtDataTable.Columns.Add(dcDataColumn)

        'ConceptID
        dcDataColumn = New DataColumn("ConceptID", System.Type.GetType("System.Int32"))
        dcDataColumn.ReadOnly = False
        dtDataTable.Columns.Add(dcDataColumn)

        'ConceptAmount
        dcDataColumn = New DataColumn("ConceptAmount", System.Type.GetType("System.Decimal"))
        dcDataColumn.ReadOnly = False
        dtDataTable.Columns.Add(dcDataColumn)

        'CostCenter
        dcDataColumn = New DataColumn("CostCenter", System.Type.GetType("System.Int32"))
        dcDataColumn.ReadOnly = False
        dtDataTable.Columns.Add(dcDataColumn)

        'Base
        dcDataColumn = New DataColumn("Base", System.Type.GetType("System.Decimal"))
        dcDataColumn.ReadOnly = False
        dtDataTable.Columns.Add(dcDataColumn)

        '@intConceptThirdPartyID int
        dcDataColumn = New DataColumn("ConceptThirdPartyID", System.Type.GetType("System.Int32"))
        dcDataColumn.ReadOnly = False
        dtDataTable.Columns.Add(dcDataColumn)

        '@intConceptThirdPartyID int
        dcDataColumn = New DataColumn("TreasuryDocumentID", System.Type.GetType("System.Int32"))
        dcDataColumn.ReadOnly = False
        dtDataTable.Columns.Add(dcDataColumn)



        dsDocumentDetails.Tables.Add(dtDataTable)
        dtDataTable = Nothing
        dcDataColumn = Nothing
        Return dsDocumentDetails
    End Function

    Public Function CreatePaymentMethods() As DataSet
        Dim dsPaymentMethods As DataSet
        Dim dtDataTable As DataTable
        Dim dcDataColumn As DataColumn

        dsPaymentMethods = New DataSet
        dtDataTable = New DataTable("PaymentMethod")

        'PaymentMethodID
        dcDataColumn = New DataColumn("PaymentMethodID", System.Type.GetType("System.Int32"))
        dcDataColumn.ReadOnly = False
        dtDataTable.Columns.Add(dcDataColumn)

        'DocumentNumber
        dcDataColumn = New DataColumn("DocumentNumber", System.Type.GetType("System.Int32"))
        dcDataColumn.ReadOnly = False
        dtDataTable.Columns.Add(dcDataColumn)

        'AccountingDocumentID
        dcDataColumn = New DataColumn("AccountingDocumentID", System.Type.GetType("System.Int32"))
        dcDataColumn.ReadOnly = False
        dtDataTable.Columns.Add(dcDataColumn)

        'AgencyBranchID
        dcDataColumn = New DataColumn("AgencyBranchID", System.Type.GetType("System.Int32"))
        dcDataColumn.ReadOnly = False
        dtDataTable.Columns.Add(dcDataColumn)

        'Detail
        dcDataColumn = New DataColumn("Detail", System.Type.GetType("System.String"))
        dcDataColumn.ReadOnly = False
        dtDataTable.Columns.Add(dcDataColumn)

        'Amount
        dcDataColumn = New DataColumn("Amount", System.Type.GetType("System.Decimal"))
        dcDataColumn.ReadOnly = False
        dtDataTable.Columns.Add(dcDataColumn)

        'CustomerCardsID
        dcDataColumn = New DataColumn("CustomerCardsID", System.Type.GetType("System.Int32"))
        dcDataColumn.ReadOnly = False
        dtDataTable.Columns.Add(dcDataColumn)

        'AuthorizationCode
        dcDataColumn = New DataColumn("AuthorizationCode", System.Type.GetType("System.String"))
        dcDataColumn.ReadOnly = False
        dtDataTable.Columns.Add(dcDataColumn)

        'PaymentMethodName
        dcDataColumn = New DataColumn("PaymentMethodName", System.Type.GetType("System.String"))
        dcDataColumn.ReadOnly = False
        dtDataTable.Columns.Add(dcDataColumn)

        'Number
        dcDataColumn = New DataColumn("Number", System.Type.GetType("System.String"))
        dcDataColumn.ReadOnly = False
        dtDataTable.Columns.Add(dcDataColumn)

        'Fecha
        dcDataColumn = New DataColumn("Fecha", System.Type.GetType("System.DateTime"))
        dcDataColumn.ReadOnly = False
        dtDataTable.Columns.Add(dcDataColumn)

        'TreasuryDocumentId
        dcDataColumn = New DataColumn("TreasuryDocumentId", System.Type.GetType("System.Int32"))
        dcDataColumn.ReadOnly = False
        dtDataTable.Columns.Add(dcDataColumn)



        dsPaymentMethods.Tables.Add(dtDataTable)
        dtDataTable = Nothing
        dcDataColumn = Nothing

        Return dsPaymentMethods
    End Function

    Public Function CreateTreasuryMovementsDataset() As DataSet
        Dim dsTreasuryMovements As DataSet
        Dim dtDataTable As DataTable
        Dim dcDataColumn As DataColumn

        dsTreasuryMovements = New DataSet
        dtDataTable = New DataTable("TreasuryMovements")

        'BankID 
        dcDataColumn = New DataColumn("BankID", System.Type.GetType("System.Int32"))
        dcDataColumn.ReadOnly = False
        dtDataTable.Columns.Add(dcDataColumn)

        'AccountNumber
        dcDataColumn = New DataColumn("AccountNumber", System.Type.GetType("System.String"))
        dcDataColumn.ReadOnly = False
        dtDataTable.Columns.Add(dcDataColumn)

        'Amount
        dcDataColumn = New DataColumn("Amount", System.Type.GetType("System.Decimal"))
        dcDataColumn.ReadOnly = False
        dtDataTable.Columns.Add(dcDataColumn)

        'DocumentNumber 
        dcDataColumn = New DataColumn("DocumentNumber", System.Type.GetType("System.String"))
        dcDataColumn.ReadOnly = False
        dtDataTable.Columns.Add(dcDataColumn)

        'ThirdPartyID 
        dcDataColumn = New DataColumn("ThirdPartyID", System.Type.GetType("System.Int32"))
        dcDataColumn.ReadOnly = False
        dtDataTable.Columns.Add(dcDataColumn)

        'AgencyBranchID 
        dcDataColumn = New DataColumn("AgencyBranchID", System.Type.GetType("System.Int32"))
        dcDataColumn.ReadOnly = False
        dtDataTable.Columns.Add(dcDataColumn)

        'Date 
        dcDataColumn = New DataColumn("Date", System.Type.GetType("System.DateTime"))
        dcDataColumn.ReadOnly = False
        dtDataTable.Columns.Add(dcDataColumn)

        'TreasuryDocumentId
        dcDataColumn = New DataColumn("TreasuryDocumentId", System.Type.GetType("System.Int32"))
        dcDataColumn.ReadOnly = False
        dtDataTable.Columns.Add(dcDataColumn)


        dsTreasuryMovements.Tables.Add(dtDataTable)
        dtDataTable = Nothing
        dcDataColumn = Nothing

        Return dsTreasuryMovements
    End Function

    Public Function CreateDataSetBills() As DataSet
        'Movimiento de Cartera: 
        '1. Realiza el balance con el número de la factura Tabla: Balance
        '   Actualiza el campo Balance value
        '2. Si el saldo es cero chequea la factura como pagada Tabla: Invoice
        '   Actualiza los campos DocStateID con el número de la Factura
        '3. Crea el movimiento en la tabla Movement por cada factura  Tabla: Movement
        '   Actualiza los campos:
        Dim dsBills As DataSet
        Dim dtDataTable As DataTable
        Dim dcDataColumn As DataColumn

        dsBills = New DataSet

        '*********DAtaTable CustomerBills*****************************
        dtDataTable = New DataTable("CustomerBills")

        'InvoiceId"
        dcDataColumn = New DataColumn("InvoiceId", System.Type.GetType("System.Int32"))
        dcDataColumn.ReadOnly = False
        dtDataTable.Columns.Add(dcDataColumn)

        'CustomerId"
        dcDataColumn = New DataColumn("CustomerId", System.Type.GetType("System.Int32"))
        dcDataColumn.ReadOnly = False
        dtDataTable.Columns.Add(dcDataColumn)

        'InvoiceNumber"
        dcDataColumn = New DataColumn("InvoiceNumber", System.Type.GetType("System.String"))
        dcDataColumn.ReadOnly = False
        dtDataTable.Columns.Add(dcDataColumn)

        'CoinIATACode"
        dcDataColumn = New DataColumn("CoinIATACode", System.Type.GetType("System.String"))
        dcDataColumn.ReadOnly = False
        dtDataTable.Columns.Add(dcDataColumn)

        'BalanceValue"
        dcDataColumn = New DataColumn("BalanceValue", System.Type.GetType("System.Decimal"))
        dcDataColumn.ReadOnly = False
        dtDataTable.Columns.Add(dcDataColumn)

        'ValueToPay"
        dcDataColumn = New DataColumn("ValueToPay", System.Type.GetType("System.Decimal"))
        dcDataColumn.ReadOnly = False
        dtDataTable.Columns.Add(dcDataColumn)

        'CheckToPay"
        dcDataColumn = New DataColumn("CheckToPay", System.Type.GetType("System.Boolean"))
        dcDataColumn.ReadOnly = False
        dtDataTable.Columns.Add(dcDataColumn)

        dsBills.Tables.Add(dtDataTable)

        '*********DAtaTable CustomerBills*****************************
        dtDataTable = New DataTable("Movement")

        'InvoiceId"
        dcDataColumn = New DataColumn("InvoiceId", System.Type.GetType("System.Int32"))
        dcDataColumn.ReadOnly = False
        dtDataTable.Columns.Add(dcDataColumn)

        'ThirdPartyID"
        dcDataColumn = New DataColumn("ThirdPartyID", System.Type.GetType("System.Int32"))
        dcDataColumn.ReadOnly = False
        dtDataTable.Columns.Add(dcDataColumn)

        'InvoiceNumber"
        dcDataColumn = New DataColumn("InvoiceNumber", System.Type.GetType("System.String"))
        dcDataColumn.ReadOnly = False
        dtDataTable.Columns.Add(dcDataColumn)

        'BalanceValue"
        dcDataColumn = New DataColumn("BalanceValue", System.Type.GetType("System.Decimal"))
        dcDataColumn.ReadOnly = False
        dtDataTable.Columns.Add(dcDataColumn)

        'ValueToPay"
        dcDataColumn = New DataColumn("ValueToPay", System.Type.GetType("System.Decimal"))
        dcDataColumn.ReadOnly = False
        dtDataTable.Columns.Add(dcDataColumn)

        'CheckToPay"
        dcDataColumn = New DataColumn("CheckToPay", System.Type.GetType("System.Boolean"))
        dcDataColumn.ReadOnly = False
        dtDataTable.Columns.Add(dcDataColumn)

        dsBills.Tables.Add(dtDataTable)
        dtDataTable = Nothing
        dcDataColumn = Nothing
        Return dsBills
    End Function

    Public Function CreateDataSetBalance() As DataSet
        Dim dsBalance As DataSet
        Dim dtDataTable As DataTable
        Dim dcDataColumn As DataColumn

        dsBalance = New DataSet

        '*********DAtaTable CustomerBills*****************************
        dtDataTable = New DataTable("Balance")


        'InvoiceNumber"
        dcDataColumn = New DataColumn("InvoiceNumber", System.Type.GetType("System.String"))
        dcDataColumn.ReadOnly = False
        dtDataTable.Columns.Add(dcDataColumn)

        'pesos
        dcDataColumn = New DataColumn("Pesos", System.Type.GetType("System.Decimal"))
        dcDataColumn.ReadOnly = False
        dtDataTable.Columns.Add(dcDataColumn)

        'dolares
        dcDataColumn = New DataColumn("Dolares", System.Type.GetType("System.Decimal"))
        dcDataColumn.ReadOnly = False
        dtDataTable.Columns.Add(dcDataColumn)

        'ValueToPay"
        dcDataColumn = New DataColumn("ValueToPay", System.Type.GetType("System.Decimal"))
        dcDataColumn.ReadOnly = False
        dtDataTable.Columns.Add(dcDataColumn)



        'CoinIATACode"
        dcDataColumn = New DataColumn("CoinIATACode", System.Type.GetType("System.String"))
        dcDataColumn.ReadOnly = False
        dtDataTable.Columns.Add(dcDataColumn)

        'InvoiceId"
        dcDataColumn = New DataColumn("InvoiceId", System.Type.GetType("System.Int32"))
        dcDataColumn.ReadOnly = False
        dtDataTable.Columns.Add(dcDataColumn)

        'TravelAgencyBranchId"
        dcDataColumn = New DataColumn("TravelAgencyBranchId", System.Type.GetType("System.Int32"))
        dcDataColumn.ReadOnly = False
        dtDataTable.Columns.Add(dcDataColumn)

        'ThirdPartyID"
        dcDataColumn = New DataColumn("ThirdPartyID", System.Type.GetType("System.Int32"))
        dcDataColumn.ReadOnly = False
        dtDataTable.Columns.Add(dcDataColumn)

        'TravelAgencyBranchId"
        dcDataColumn = New DataColumn("Numero", System.Type.GetType("System.Int32"))
        dcDataColumn.ReadOnly = False
        dtDataTable.Columns.Add(dcDataColumn)

        'TRMForApply
        dcDataColumn = New DataColumn("TRMForApply", System.Type.GetType("System.Decimal"))
        dcDataColumn.ReadOnly = False
        dtDataTable.Columns.Add(dcDataColumn)

        dsBalance.Tables.Add(dtDataTable)
        Return dsBalance
        dtDataTable = Nothing
        dcDataColumn = Nothing
    End Function

    Public Function CreateDataSetBalance1() As DataSet
        Dim dsBalance As DataSet
        Dim dtDataTable As DataTable
        Dim dcDataColumn As DataColumn

        dsBalance = New DataSet

        '*********DAtaTable CustomerBills*****************************
        dtDataTable = New DataTable("Balance1")

        'InvoiceId"
        dcDataColumn = New DataColumn("InvoiceId", System.Type.GetType("System.Int32"))
        dcDataColumn.ReadOnly = False
        dtDataTable.Columns.Add(dcDataColumn)

        'CoinIATACode"
        dcDataColumn = New DataColumn("CoinIATACode", System.Type.GetType("System.String"))
        dcDataColumn.ReadOnly = False
        dtDataTable.Columns.Add(dcDataColumn)

        'TRM
        dcDataColumn = New DataColumn("TRM", System.Type.GetType("System.Decimal"))
        dcDataColumn.ReadOnly = False
        dtDataTable.Columns.Add(dcDataColumn)

        'Valor
        dcDataColumn = New DataColumn("Valor", System.Type.GetType("System.Decimal"))
        dcDataColumn.ReadOnly = False
        dtDataTable.Columns.Add(dcDataColumn)

        'DepositoID
        dcDataColumn = New DataColumn("DepositID", System.Type.GetType("System.Int32"))
        dcDataColumn.ReadOnly = False
        dtDataTable.Columns.Add(dcDataColumn)

        dsBalance.Tables.Add(dtDataTable)
        Return dsBalance
        dtDataTable = Nothing
        dcDataColumn = Nothing
    End Function

    Public Function CreatePaymentMethodsTransfer() As DataSet
        Dim dsPaymentMethods As DataSet
        Dim dtDataTable As DataTable
        Dim dcDataColumn As DataColumn

        dsPaymentMethods = New DataSet
        dtDataTable = New DataTable("PaymentMethod")

        'PaymentMethodID
        dcDataColumn = New DataColumn("PaymentMethodID", System.Type.GetType("System.Int32"))
        dcDataColumn.ReadOnly = False
        dtDataTable.Columns.Add(dcDataColumn)

        'DocumentNumber
        dcDataColumn = New DataColumn("DocumentNumber", System.Type.GetType("System.String"))
        dcDataColumn.ReadOnly = False
        dtDataTable.Columns.Add(dcDataColumn)

        'AccountingDocumentID
        dcDataColumn = New DataColumn("AccountingDocumentID", System.Type.GetType("System.Int32"))
        dcDataColumn.ReadOnly = False
        dtDataTable.Columns.Add(dcDataColumn)

        'AgencyBranchID
        dcDataColumn = New DataColumn("AgencyBranchID", System.Type.GetType("System.Int32"))
        dcDataColumn.ReadOnly = False
        dtDataTable.Columns.Add(dcDataColumn)

        'Detail
        dcDataColumn = New DataColumn("Detail", System.Type.GetType("System.String"))
        dcDataColumn.ReadOnly = False
        dtDataTable.Columns.Add(dcDataColumn)

        'Amount
        dcDataColumn = New DataColumn("Amount", System.Type.GetType("System.Decimal"))
        dcDataColumn.ReadOnly = False
        dtDataTable.Columns.Add(dcDataColumn)

        'CustomerCardsID
        dcDataColumn = New DataColumn("CustomerCardsID", System.Type.GetType("System.Int32"))
        dcDataColumn.ReadOnly = False
        dtDataTable.Columns.Add(dcDataColumn)

        'AuthorizationCode
        dcDataColumn = New DataColumn("AuthorizationCode", System.Type.GetType("System.String"))
        dcDataColumn.ReadOnly = False
        dtDataTable.Columns.Add(dcDataColumn)

        'PaymentMethodName
        dcDataColumn = New DataColumn("PaymentMethodName", System.Type.GetType("System.String"))
        dcDataColumn.ReadOnly = False
        dtDataTable.Columns.Add(dcDataColumn)

        'Number
        dcDataColumn = New DataColumn("Number", System.Type.GetType("System.String"))
        dcDataColumn.ReadOnly = False
        dtDataTable.Columns.Add(dcDataColumn)

        'Fecha
        dcDataColumn = New DataColumn("Fecha", System.Type.GetType("System.DateTime"))
        dcDataColumn.ReadOnly = False
        dtDataTable.Columns.Add(dcDataColumn)

        'TreasuryDocumentId
        dcDataColumn = New DataColumn("TreasuryDocumentId", System.Type.GetType("System.Int32"))
        dcDataColumn.ReadOnly = False
        dtDataTable.Columns.Add(dcDataColumn)



        dsPaymentMethods.Tables.Add(dtDataTable)
        dtDataTable = Nothing
        dcDataColumn = Nothing

        Return dsPaymentMethods
    End Function
End Class


