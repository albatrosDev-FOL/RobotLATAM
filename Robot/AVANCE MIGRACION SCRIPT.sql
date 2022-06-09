ALTER PROCEDURE GetLastFileByPNR (				      	
				       @PNR VARCHAR(6),
				       @FILESTATE AS INT,	
			                    @FILEID INT Output
				      ) AS

SELECT     @FILEID=Id
FROM         [File]
WHERE     (PNR = @PNR) AND (FileStateId = @FILESTATE)
GROUP BY Id, CreationDate
HAVING      (CreationDate = MAX(CreationDate))
RETURN @FILEID


GO

SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

ALTER PROC [dbo].[InsertGDSFile]	 (@Filename VARCHAR(50), 
							  @PNR VARCHAR(6), 
							  @GDSID INT, 
							  @UploadDate DATETIME, 
							  @StateID INT,
							  @IsIMR BIT, 
							  @ErrorDescription VARCHAR(MAX), 
							  @FileID INT, 
							  @GDSSign VARCHAR(100))
AS
BEGIN
INSERT INTO GDSFile
           ([Filename]
           ,PNR
           ,GDSID
           ,UploadDate
           ,StateID
           ,IsIMR
           ,ErrorDescription
           ,FileID
           ,GDSSign)
     VALUES
           (@Filename
           ,@PNR
           ,@GDSID
           ,@UploadDate
           ,@StateID
           ,@IsIMR
           ,@ErrorDescription
           ,@FileID
           ,@GDSSign)
END





GO

SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
ALTER PROCEDURE InsertLogChangeRegionalConfig
(
	@strOld_NewConfig VARCHAR(200),
	@strDomainUser VARCHAR(200)
)
AS
BEGIN
	
	DECLARE @TransTypeCode INT 
	SELECT TransTypeCode=TransTypeCode FROM Aud_TransactionType WHERE [Description] = 'Modificaci n Conf. Regional Doc_Aut' AND TransTypeCode = 999
	
	IF @TransTypeCode IS NULL
	BEGIN
		INSERT INTO [dbo].[Aud_TransactionType]([TransTypeCode],[Description],[ImageIndex])
		VALUES		(999,'Modificaci n Conf. Regional Doc_Aut',2)

		SET @TransTypeCode = 999
	END

	INSERT INTO [dbo].[Aud_TransactionLog]([DocumentValue],[TransTypeCode],[TransDate],[UserName])
    VALUES		(@strOld_NewConfig,@TransTypeCode,GETDATE(),@strDomainUser)
END

GO

SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
ALTER PROC [dbo].[InsertLogRemarksDocumentador]
(
	@strRaw VARCHAR(MAX),
	@FileId Int = NULL,
	@AirFile Text = NULL
)
AS
BEGIN
	IF EXISTS (SELECT object_id FROM sys.objects WHERE name='LogRemarksDocumentador' and [type] = 'U')
	BEGIN
		DECLARE @fileIdFinal INT
		SET @fileIdFinal = (SELECT CASE WHEN @FileId IS NOT NULL THEN @FileId ELSE 0 END)
		INSERT INTO LogRemarksDocumentador
		VALUES		(@strRaw,@fileIdFinal,@AirFile)	
		
		UPDATE LogRemarksDocumentador SET  AirFileText = REPLACE(AirFileText, SUBSTRING(AirFileText,CHARINDEX('FPCC', AirFileText),   30 ),'')  where   AirFileText like '%FPCC%'
		AND GDSFileID = @fileIdFinal 	

		UPDATE LogRemarksDocumentador SET  AirFileText = REPLACE(AirFileText, SUBSTRING(AirFileText,CHARINDEX('FPCASH+CC', AirFileText),   58 ),'')  where   AirFileText like '%FPCASH+CC%'
		AND GDSFileID = @fileIdFinal 	
	END
END


SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO


ALTER PROCEDURE [ProInsertWebPurchaseFile]
	@CustomerDocumentTypeID int,
	@CustomerDocumentID varchar(50),
	@CustomerFirstName varchar(50) = '', 
	@CustomerLastName varchar(50)= '',
	@AgencyBranchId int,
	@UserCode char(10),
	@CoinIATACode varchar(3),
	@NewFileId int output
as
--Created By: duarted about Jun 15 under name sp_INS_TravelOneFiles. No Documentation Provided.

--Modfied By: ruizr
--Modification Date: August 14
--Description:
--Creates a File, but validate third party and customer existence; if they don't then create them.

DECLARE @ThirdPartyId int
DECLARE @CustomerId int
	
--Select Third Party whom document type and number belongs to
SELECT @ThirdPartyId = [dbo].[ThirdParties].[ID]
FROM [dbo].[ThirdParties]
WHERE [dbo].[ThirdParties].[DocumentTypeID] = @CustomerDocumentTypeID
AND [dbo].[ThirdParties].[DocumentNumber] = @CustomerDocumentID

--If there was not Third Party associated to provided identification document
IF  @ThirdPartyId IS NULL	
	BEGIN
	--Create Third Party
	INSERT INTO [dbo].[ThirdParties]([FirstName], [LastName], [DocumentTypeID], [DocumentNumber],[TaxPayerTypeId])
	VALUES (@CustomerFirstName, @CustomerLastName, @CustomerDocumentTypeID, @CustomerDocumentID,3)
	--Get Just Inserted Third Party ID
	SELECT @ThirdPartyId = SCOPE_IDENTITY()
	END
--Get Customer's ID wich is related to Third Party Id into @ThirdPartyId
SELECT @CustomerId = [dbo].[Customer].[ID]
FROM [dbo].[Customer]
WHERE [dbo].[Customer].[ThirdPartyId] = @ThirdPartyId

IF @CustomerId IS NULL
	BEGIN
	--Create Customer and associate to third party
	INSERT INTO [dbo].[Customer]([ThirdPartyId]) VALUES(@ThirdPartyId)
	SELECT @CustomerId = SCOPE_IDENTITY()				
	END

SELECT @NewFileId = MAX([dbo].[File].[Id])+1 
FROM [dbo].[File]

--INSERT FILE RECORD
INSERT INTO [dbo].[File]([ID],[CreationDate],[AgencyBranchId],[UserCode],[CustomerId],[FileStateId],[CoinIATACode])
VALUES(	@NewFileId, GETDATE(), @AgencyBranchId, @UserCode, @CustomerId, 1, @CoinIATACode)	



GO

SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
ALTER Procedure [dbo].[SpP_LoadFATraces]
(@intTipoDoc INT,@intGDS INT,@intEmpAgentID INT,@intTipoQuery int,@dteIni datetime,@dteFin datetime,@intConIssues as int,@TravelAgyID int)
AS
BEGIN
SET DATEFORMAT ymd
SET @dteIni = CAST( STR(YEAR(@dteIni), 4, 0) + '-' +
				LTRIM(STR(MONTH(@dteIni), 2, 0)) + '-' + 
				LTRIM(STR(DAY(@dteIni),2,0)) AS DATETIME)

SET @dteFin = CAST( STR(YEAR(@dteFin), 4, 0) + '-' +
				LTRIM(STR(MONTH(@dteFin), 2, 0)) + '-' + 
				LTRIM(STR(DAY(@dteFin),2,0))  AS DATETIME)


SET @dteFin =DATEADD(DAY,1,@dteFin)


IF @intTipoDoc=1 OR @intTipoDoc=4
BEGIN
If @intTipoQuery =0
BEGIN
	If @intEmpAgentID =0
	BEGIN
	
		Select distinct
		identity(int,1,1) as Numero,
		[FileName] as AIRFile,
		F.PNR,
		FD.AmadeusValidationValue as TKT,
		CASE WHEN F.EmpAgentID =0 THEN GF.GDSSign ELSE ISNULL(T.firstname,' ') + ' '+ ISNULL(T.Lastname,'')END  as Tiqueteador,
				FD.PaxLastName + ' ' + FD.PaxFirstName as Pasajero,
		F.CreationDate as Fecha,
		FDT.Descripcion as TipoDocumento,
		F.ID as NumeroDocumento, ISNULL(F.OID, '') as OID,
		CASE FA.TipoDocumentoID WHEN 1 THEN GF.ErrorDescription
		WHEN 4 THEN T1.firstname + ' '+ T1.Lastname WHEN 2 THEN T1.firstname + ' '+ T1.Lastname WHEN 3  THEN T.firstname + ' '+ T.Lastname END   as Observaciones
		,isnull( ( SELECT Distinct CAST(FAIssueXDocumentID as varchar(2)) + ','  FROM File__FAIssueXDocument t2 
		WHERE FA.DocumentID = t2.FileID
		--ORDER BY FA.DocumentID 
		FOR XML PATH('') ),0)  as IDs,
			CONVERT(VARCHAR(MAX), LR.AirFileText) as AirFileText,'Ver AIR' as Ver
		into #temp_A
		from FADocumentTrace FA WITH (NOLOCK) 
		Inner join [File] F On F.ID =DocumentID
		Inner Join FileDetails FD ON FD.FileId =F.ID
		Left Join File__FAIssueXDocument FFA ON FFA.FileID=FA.DocumentID
		Inner join GDSFile GF ON GF.FileID =F.Id
		Left  Join Employee E ON E.ID=F.EmpAgentID
		Left join ThirdParties T on T.ID=E.thirdpartyID
		Inner Join AutomaticDocumentStates A ON A.ID=GF.StateID
		Inner Join FADocumentType FDT ON FDT.ID=FA.TipoDocumentoID
		Inner join Customer C on C.ID=F.CustomerID
		Left Join ThirdParties T1 on T1.ID=C.thirdpartyID
		left outer Join LogRemarksDocumentador LR on LR.GDSFileID= GF.ID AND LR.AirFileText is not null
		where --FD.SubProductId IN(3,12) And 
		FA.TipoDocumentoID=@intTipoDoc
		And GF.GDSID=@intGDS
		And F.AgencyBranchId=@TravelAgyID And F.FileStateId=1
		
		order by F.ID;

		Select Distinct * from #temp_A
		where IDs <>'/0'
		order by Fecha Desc;
			Drop table #temp_A;
	END
	ELSE
	BEGIN 	
		Select distinct
		identity(int,1,1) as Numero,
		[FileName] as AIRFile,
		F.PNR,
		FD.AmadeusValidationValue as TKT,
		CASE WHEN F.EmpAgentID =0 THEN GF.GDSSign ELSE ISNULL(T.firstname,' ') + ' '+ ISNULL(T.Lastname,'')END  as Tiqueteador,
		FD.PaxLastName + ' ' + FD.PaxFirstName as Pasajero,
		F.CreationDate as Fecha,
		FDT.Descripcion as TipoDocumento,
		F.ID as NumeroDocumento, ISNULL(F.OID, '') as OID,
		CASE FA.TipoDocumentoID WHEN 1 THEN GF.ErrorDescription
		WHEN 4 THEN T1.firstname + ' '+ T1.Lastname WHEN 2 THEN T1.firstname + ' '+ T1.Lastname WHEN 3  THEN T.firstname + ' '+ T.Lastname END   as Observaciones,
		isnull( ( SELECT Distinct CAST(FAIssueXDocumentID as varchar(2)) + ','  FROM File__FAIssueXDocument t2 
		WHERE FA.DocumentID = t2.FileID
		--ORDER BY FA.DocumentID 
		FOR XML PATH('') ),0)  as IDs,
			CONVERT(VARCHAR(MAX), LR.AirFileText) as AirFileText,'Ver AIR' as Ver
		into #temp_A1
		from FADocumentTrace FA WITH (NOLOCK) 
		Inner join [File] F On F.ID =DocumentID
		Inner Join FileDetails FD ON FD.FileId =F.ID
		Left Join File__FAIssueXDocument FFA ON FFA.FileID=FA.DocumentID
		Inner join GDSFile GF ON GF.FileID =F.Id
		Left  Join Employee E ON E.ID=F.EmpAgentID
		Left join ThirdParties T on T.ID=E.thirdpartyID
		--Inner Join AutomaticDocumentStates A ON A.ID=GF.StateID
		Inner Join FADocumentType FDT ON FDT.ID=FA.TipoDocumentoID
		Inner join Customer C on C.ID=F.CustomerID
		Inner Join ThirdParties T1 on T1.ID=C.thirdpartyID
		left outer Join LogRemarksDocumentador LR on LR.GDSFileID= GF.ID AND LR.AirFileText is not null
		where --FD.SubProductId IN(3,12) And
		 FA.TipoDocumentoID=@intTipoDoc
		And F.EmpAgentId=@intEmpAgentID
		And GF.GDSID=@intGDS
		And F.AgencyBranchId=@TravelAgyID And F.FileStateId=1
		order by F.ID;

		Select distinct * from #temp_A1
		where IDs <>'/0'order by Fecha Desc;
		Drop table #temp_A1;
	END
END
ELSE
BEGIN
	If @intEmpAgentID =0
	BEGIN
		Select distinct
		identity(int,1,1) as Numero,
		[FileName] as AIRFile,
		F.PNR,
		FD.AmadeusValidationValue as TKT,
		CASE WHEN F.EmpAgentID =0 THEN GF.GDSSign ELSE ISNULL(T.firstname,' ') + ' '+ ISNULL(T.Lastname,'')END  as Tiqueteador,
		FD.PaxLastName + ' ' + FD.PaxFirstName as Pasajero,
		F.CreationDate as Fecha,
		FDT.Descripcion as TipoDocumento,
		F.ID as NumeroDocumento, ISNULL(F.OID, '') as OID,
		CASE FA.TipoDocumentoID WHEN 1 THEN GF.ErrorDescription
		WHEN 4 THEN T1.firstname + ' '+ T1.Lastname WHEN 2 THEN T1.firstname + ' '+ T1.Lastname WHEN 3  THEN T.firstname + ' '+ T.Lastname END   as Observaciones
		,isnull( ( SELECT distinct CAST(FAIssueXDocumentID as varchar(2)) + ','  FROM File__FAIssueXDocument t2 
		WHERE FA.DocumentID = t2.FileID
		--ORDER BY FA.DocumentID 
		FOR XML PATH('') ),0)  as IDs,
			CONVERT(VARCHAR(MAX), LR.AirFileText) as AirFileText,'Ver AIR' as Ver
		into #temp_A2
		from FADocumentTrace FA WITH (NOLOCK) 
		Inner join [File] F On F.ID =DocumentID
		Inner Join FileDetails FD ON FD.FileId =F.ID
		Left Join File__FAIssueXDocument FFA ON FFA.FileID=FA.DocumentID
		Inner join GDSFile GF ON GF.FileID =F.Id
		Left  Join Employee E ON E.ID=F.EmpAgentID
		Left join ThirdParties T on T.ID=E.thirdpartyID
		Inner Join AutomaticDocumentStates A ON A.ID=GF.StateID
		Inner Join FADocumentType FDT ON FDT.ID=FA.TipoDocumentoID
		Inner join Customer C on C.ID=F.CustomerID
		Left Join ThirdParties T1 on T1.ID=C.thirdpartyID
		left outer Join LogRemarksDocumentador LR on LR.GDSFileID= GF.ID AND LR.AirFileText is not null
		where --FD.SubProductId IN(3,12) 	And 
		FA.TipoDocumentoID=@intTipoDoc
		And GF.GDSID=@intGDS
		And F.CreationDate>=@dteIni and F.CreationDate<=@dteFin
		And F.AgencyBranchId=@TravelAgyID And F.FileStateId=1
		order by F.ID;
		
		Select Distinct * from #temp_A2
		where IDs <>'/0'order by Fecha Desc;
			Drop table #temp_A2;
	END
	ELSE
	BEGIN 
	Select 	distinct identity(int,1,1) as Numero,
	[FileName] as AIRFile,
		F.PNR,
		FD.AmadeusValidationValue as TKT,
		CASE WHEN F.EmpAgentID =0 THEN GF.GDSSign ELSE ISNULL(T.firstname,' ') + ' '+ ISNULL(T.Lastname,'')END  as Tiqueteador,
		FD.PaxLastName + ' ' + FD.PaxFirstName as Pasajero,
		F.CreationDate as Fecha,
		FDT.Descripcion as TipoDocumento,
		F.ID as NumeroDocumento, ISNULL(F.OID, '') as OID,
		CASE FA.TipoDocumentoID WHEN 1 THEN GF.ErrorDescription
		WHEN 4 THEN T1.firstname + ' '+ T1.Lastname WHEN 2 THEN T1.firstname + ' '+ T1.Lastname WHEN 3  THEN T.firstname + ' '+ T.Lastname END   as Observaciones
		,isnull( ( SELECT distinct CAST(FAIssueXDocumentID as varchar(2)) + ','  FROM File__FAIssueXDocument t2 
		WHERE FA.DocumentID = t2.FileID
		--ORDER BY FA.DocumentID 
		FOR XML PATH('') ),0)  as IDs,
			CONVERT(VARCHAR(MAX), LR.AirFileText) as AirFileText,'Ver AIR' as Ver
		into #temp_A3
		from FADocumentTrace FA WITH (NOLOCK) 
		Inner join [File] F On F.ID =DocumentID
		Inner Join FileDetails FD ON FD.FileId =F.ID
		Left Join File__FAIssueXDocument FFA ON FFA.FileID=FA.DocumentID
		Inner join GDSFile GF ON GF.FileID =F.Id
		Left  Join Employee E ON E.ID=F.EmpAgentID
		Left join ThirdParties T on T.ID=E.thirdpartyID
		Inner Join AutomaticDocumentStates A ON A.ID=GF.StateID
		Inner Join FADocumentType FDT ON FDT.ID=FA.TipoDocumentoID
		Inner join Customer C on C.ID=F.CustomerID
		Left Join ThirdParties T1 on T1.ID=C.thirdpartyID
		left outer Join LogRemarksDocumentador LR on LR.GDSFileID= GF.ID AND LR.AirFileText is not null
		where -- FD.SubProductId IN(3,12)		And 
		FA.TipoDocumentoID=@intTipoDoc
		And GF.GDSID=@intGDS
		And F.EmpAgentId=@intEmpAgentID
		And F.CreationDate>=@dteIni and F.CreationDate<=@dteFin
		And F.AgencyBranchId=@TravelAgyID And F.FileStateId=1
		order by F.ID;

		Select Distinct * from #temp_A3
		where IDs <>'/0'order by Fecha Desc;
		Drop table #temp_A3;

	END
END
END
ELSE IF @intTipoDoc=2
BEGIN
--Inicio remision
If @intTipoQuery =0
BEGIN
	If @intEmpAgentID =0
	BEGIN
		Select distinct
		identity(int,1,1) as Numero,
		[FileName] as AIRFile,
		F.PNR,
		FD.AmadeusValidationValue as TKT,
		CASE WHEN F.EmpAgentID =0 THEN GF.GDSSign ELSE ISNULL(T.firstname,' ') + ' '+ ISNULL(T.Lastname,'')END  as Tiqueteador,
		FD.PaxLastName + ' ' + FD.PaxFirstName as Pasajero,
		F.CreationDate as Fecha,
		FDT.Descripcion as TipoDocumento,
		R.ReferenceNumber as NumeroDocumento, ISNULL(F.OID, '') as OID,
		--F.ID as NumeroDocumento, ISNULL(F.OID, '') as OID,
		CASE FA.TipoDocumentoID WHEN 1 THEN GF.ErrorDescription
		WHEN 4 THEN T1.firstname + ' '+ T1.Lastname WHEN 2 THEN T1.firstname + ' '+ T1.Lastname WHEN 3  THEN T.firstname + ' '+ T.Lastname END   as Observaciones
		,isnull( ( SELECT distinct  CAST(FAIssueXDocumentID as varchar(2)) + ','  FROM File__FAIssueXDocument t2 
		WHERE FA.DocumentID = t2.FileID
		--ORDER BY FA.DocumentID 
		FOR XML PATH('') ),0)  as IDs,
			CONVERT(VARCHAR(MAX), LR.AirFileText) as AirFileText,'Ver AIR' as Ver
		into #temp_AR
		from FADocumentTrace FA WITH (NOLOCK) 
		Inner join [File] F On F.ID =FA.DocumentID
		Inner Join FileDetails FD ON FD.FileId =F.ID
		Left Join File__FAIssueXDocument FFA ON FFA.FileID=FA.DocumentID
		Inner join GDSFile GF ON GF.FileID =F.Id
		Left  Join Employee E ON E.ID=F.EmpAgentID
		Left join ThirdParties T on T.ID=E.thirdpartyID
		Inner Join AutomaticDocumentStates A ON A.ID=GF.StateID
		Inner Join FADocumentType FDT ON FDT.ID=FA.TipoDocumentoID
		Inner join Customer C on C.ID=F.CustomerID
		Left Join ThirdParties T1 on T1.ID=C.thirdpartyID
		Inner Join ReferenceDetail RD on RD.FileDetailId=FD.ID
		Inner Join Reference R ON R.ID=RD.ReferenceId
		left outer Join LogRemarksDocumentador LR on LR.GDSFileID= GF.ID AND LR.AirFileText is not null
		where --FD.SubProductId IN(3,12)		And 
		FA.TipoDocumentoID=@intTipoDoc
		And GF.GDSID=@intGDS
		And F.AgencyBranchId=@TravelAgyID And F.FileStateId=3
		order by R.ReferenceNumber;

		Select Distinct * from #temp_AR
		where IDs <>'/0'order by Fecha Desc;
			Drop table #temp_AR;
	END
	ELSE
	BEGIN 
		Select distinct
		identity(int,1,1) as Numero,
		[FileName] as AIRFile,
		F.PNR,
		FD.AmadeusValidationValue as TKT,
		CASE WHEN F.EmpAgentID =0 THEN GF.GDSSign ELSE ISNULL(T.firstname,' ') + ' '+ ISNULL(T.Lastname,'')END  as Tiqueteador,
		FD.PaxLastName + ' ' + FD.PaxFirstName as Pasajero,
		F.CreationDate as Fecha,
		FDT.Descripcion as TipoDocumento,
		R.ReferenceNumber as NumeroDocumento, ISNULL(F.OID, '') as OID,
		--F.ID as NumeroDocumento, ISNULL(F.OID, '') as OID,
		CASE FA.TipoDocumentoID WHEN 1 THEN GF.ErrorDescription
		WHEN 4 THEN T1.firstname + ' '+ T1.Lastname WHEN 2 THEN T1.firstname + ' '+ T1.Lastname WHEN 3  THEN T.firstname + ' '+ T.Lastname END   as Observaciones,
		isnull( ( SELECT distinct CAST(FAIssueXDocumentID as varchar(2)) + ','  FROM File__FAIssueXDocument t2 
		WHERE FA.DocumentID = t2.FileID
		--ORDER BY FA.DocumentID 
		FOR XML PATH('') ),0)  as IDs,
			CONVERT(VARCHAR(MAX), LR.AirFileText) as AirFileText,'Ver AIR' as Ver
		into #temp_A1R
		from FADocumentTrace FA WITH (NOLOCK) 
		Inner join [File] F On F.ID =FA.DocumentID
		Inner Join FileDetails FD ON FD.FileId =F.ID
		Left Join File__FAIssueXDocument FFA ON FFA.FileID=FA.DocumentID
		Inner join GDSFile GF ON GF.FileID =F.Id
		Left  Join Employee E ON E.ID=F.EmpAgentID
		Left join ThirdParties T on T.ID=E.thirdpartyID
		--Inner Join AutomaticDocumentStates A ON A.ID=GF.StateID
		Inner Join FADocumentType FDT ON FDT.ID=FA.TipoDocumentoID
		Inner join Customer C on C.ID=F.CustomerID
		Inner Join ThirdParties T1 on T1.ID=C.thirdpartyID
		Inner Join ReferenceDetail RD on RD.FileDetailId=FD.ID
		Inner Join Reference R ON R.ID=RD.ReferenceId
		left outer Join LogRemarksDocumentador LR on LR.GDSFileID= GF.ID AND LR.AirFileText is not null
		where --FD.SubProductId IN(3,12) And 
		FA.TipoDocumentoID=@intTipoDoc
		And F.EmpAgentId=@intEmpAgentID
		And GF.GDSID=@intGDS
		And F.AgencyBranchId=@TravelAgyID And F.FileStateId=3
		order by R.ReferenceNumber;

		Select Distinct * from #temp_A1R
		where IDs <>'/0'order by Fecha Desc;
		Drop table #temp_A1R;
	END
END
ELSE
BEGIN
	If @intEmpAgentID =0
	BEGIN
		Select distinct
		identity(int,1,1) as Numero,
		[FileName] as AIRFile,
		F.PNR,
		FD.AmadeusValidationValue as TKT,
		CASE WHEN F.EmpAgentID =0 THEN GF.GDSSign ELSE ISNULL(T.firstname,' ') + ' '+ ISNULL(T.Lastname,'')END  as Tiqueteador,
		FD.PaxLastName + ' ' + FD.PaxFirstName as Pasajero,
		F.CreationDate as Fecha,
		FDT.Descripcion as TipoDocumento,
		--F.ID as NumeroDocumento, ISNULL(F.OID, '') as OID,
		R.ReferenceNumber as NumeroDocumento, ISNULL(F.OID, '') as OID,
		CASE FA.TipoDocumentoID WHEN 1 THEN GF.ErrorDescription
		WHEN 4 THEN T1.firstname + ' '+ T1.Lastname WHEN 2 THEN T1.firstname + ' '+ T1.Lastname WHEN 3  THEN T.firstname + ' '+ T.Lastname END   as Observaciones
		,isnull( ( SELECT distinct CAST(FAIssueXDocumentID as varchar(2)) + ','  FROM File__FAIssueXDocument t2 
		WHERE FA.DocumentID = t2.FileID
		--ORDER BY FA.DocumentID 
		FOR XML PATH('') ),0)  as IDs,
			CONVERT(VARCHAR(MAX), LR.AirFileText) as AirFileText,'Ver AIR' as Ver
		into #temp_A2R
		from FADocumentTrace FA WITH (NOLOCK) 
		Inner join [File] F On F.ID =FA.DocumentID
		Inner Join FileDetails FD ON FD.FileId =F.ID
		Left Join File__FAIssueXDocument FFA ON FFA.FileID=FA.DocumentID
		Inner join GDSFile GF ON GF.FileID =F.Id
		Left  Join Employee E ON E.ID=F.EmpAgentID
		Left join ThirdParties T on T.ID=E.thirdpartyID
		Inner Join AutomaticDocumentStates A ON A.ID=GF.StateID
		Inner Join FADocumentType FDT ON FDT.ID=FA.TipoDocumentoID
		Inner join Customer C on C.ID=F.CustomerID
		Left Join ThirdParties T1 on T1.ID=C.thirdpartyID
		Inner Join ReferenceDetail RD on RD.FileDetailId=FD.ID
		Inner Join Reference R ON R.ID=RD.ReferenceId
		left outer Join LogRemarksDocumentador LR on LR.GDSFileID= GF.ID AND LR.AirFileText is not null
		where --FD.SubProductId IN(3,12) And 
		FA.TipoDocumentoID=@intTipoDoc
		And GF.GDSID=@intGDS
		And F.CreationDate>=@dteIni and F.CreationDate<=@dteFin
		And F.AgencyBranchId=@TravelAgyID And F.FileStateId=3
		order by R.ReferenceNumber;
		
		Select Distinct * from #temp_A2R
		where IDs <>'/0'order by Fecha Desc;
			Drop table #temp_A2R;
	END
	ELSE
	BEGIN 
	Select distinct	identity(int,1,1) as Numero,
	[FileName] as AIRFile,
		F.PNR,
		FD.AmadeusValidationValue as TKT,
		GF.GDSSign  as Tiqueteador,
		FD.PaxLastName + ' ' + FD.PaxFirstName as Pasajero,
		F.CreationDate as Fecha,
		FDT.Descripcion as TipoDocumento,
		--F.ID as NumeroDocumento, ISNULL(F.OID, '') as OID,
		R.ReferenceNumber as NumeroDocumento, ISNULL(F.OID, '') as OID,
		CASE FA.TipoDocumentoID WHEN 1 THEN GF.ErrorDescription
		WHEN 4 THEN T1.firstname + ' '+ T1.Lastname WHEN 2 THEN T1.firstname + ' '+ T1.Lastname WHEN 3  THEN T.firstname + ' '+ T.Lastname END   as Observaciones
		,isnull( ( SELECT distinct CAST(FAIssueXDocumentID as varchar(2)) + ','  FROM File__FAIssueXDocument t2 
		WHERE FA.DocumentID = t2.FileID
		--ORDER BY FA.DocumentID 
		FOR XML PATH('') ),0)  as IDs,
			CONVERT(VARCHAR(MAX), LR.AirFileText) as AirFileText,'Ver AIR' as Ver
		into #temp_A3R
		from FADocumentTrace FA WITH (NOLOCK) 
		Inner join [File] F On F.ID =FA.DocumentID
		Inner Join FileDetails FD ON FD.FileId =F.ID
		Left Join File__FAIssueXDocument FFA ON FFA.FileID=FA.DocumentID
		Inner join GDSFile GF ON GF.FileID =F.Id
		Left  Join Employee E ON E.ID=F.EmpAgentID
		Left join ThirdParties T on T.ID=E.thirdpartyID
		Inner Join AutomaticDocumentStates A ON A.ID=GF.StateID
		Inner Join FADocumentType FDT ON FDT.ID=FA.TipoDocumentoID
		Inner join Customer C on C.ID=F.CustomerID
		Left Join ThirdParties T1 on T1.ID=C.thirdpartyID
		Inner Join ReferenceDetail RD on RD.FileDetailId=FD.ID
		Inner Join Reference R ON R.ID=RD.ReferenceId
		left outer Join LogRemarksDocumentador LR on LR.GDSFileID= GF.ID AND LR.AirFileText is not null
		where --FD.SubProductId IN(3,12) And 
		FA.TipoDocumentoID=@intTipoDoc
		And GF.GDSID=@intGDS
		And F.EmpAgentId=@intEmpAgentID
		And F.CreationDate>=@dteIni and F.CreationDate<=@dteFin
		And F.AgencyBranchId=@TravelAgyID And F.FileStateId=3
		order by R.ReferenceNumber;

		Select Distinct * from #temp_A3R
		where IDs <>'/0'order by Fecha Desc;
		Drop table #temp_A3R;

	END
END
--Fin remision
END
ELSE 
IF @intTipoDoc=3
BEGIN
--Inicio Factura
	If @intTipoQuery =0
	BEGIN
		If @intEmpAgentID =0
		BEGIN
			Select distinct
			identity(int,1,1) as Numero,
			[FileName] as AIRFile,
			F.PNR,
			FD.AmadeusValidationValue as TKT,
			CASE WHEN F.EmpAgentID =0 THEN GF.GDSSign ELSE ISNULL(T.firstname,' ') + ' '+ ISNULL(T.Lastname,'')END  as Tiqueteador,
			FD.PaxLastName + ' ' + FD.PaxFirstName as Pasajero,
			F.CreationDate as Fecha,
			FDT.Descripcion as TipoDocumento,
			I.InvoiceNumber as NumeroDocumento, ISNULL(F.OID, '') as OID,
			CASE FA.TipoDocumentoID WHEN 1 THEN GF.ErrorDescription
			WHEN 4 THEN T1.firstname + ' '+ T1.Lastname WHEN 2 THEN T1.firstname + ' '+ T1.Lastname WHEN 3  THEN T.firstname + ' '+ T.Lastname END   as Observaciones
			,'' as IDs,
			CONVERT(VARCHAR(MAX), LR.AirFileText) as AirFileText,'Ver AIR' as Ver
			into #temp_AF
			from FADocumentTrace FA WITH (NOLOCK) 
			Inner Join Invoice I ON I.ID=FA.DocumentID
			Inner Join InvoiceDetails ID ON ID.InvoiceId=I.ID
			Inner Join FileDetails FD ON FD.ID =ID.FileDetailId
			Inner join [File] F On F.ID =FD.FileId
			Inner join GDSFile GF ON GF.FileID =F.Id
			Left  Join Employee E ON E.ID=F.EmpAgentID
			Left join ThirdParties T on T.ID=E.thirdpartyID
			Inner Join AutomaticDocumentStates A ON A.ID=GF.StateID
			Inner Join FADocumentType FDT ON FDT.ID=FA.TipoDocumentoID
			Inner join Customer C on C.ID=F.CustomerID
			Left Join ThirdParties T1 on T1.ID=C.thirdpartyID
			left outer Join LogRemarksDocumentador LR on LR.GDSFileID= GF.ID AND LR.AirFileText is not null
			where --FD.SubProductId IN(3,12)		And 
			FA.TipoDocumentoID=@intTipoDoc
			And GF.GDSID=@intGDS
			And F.AgencyBranchId=@TravelAgyID And F.FileStateId=2
			order by I.InvoiceNumber;

			Select * from #temp_AF
			where IDs <>'/0'order by Fecha Desc;
				Drop table #temp_AF;
		END
		ELSE
		BEGIN 
			Select distinct
			identity(int,1,1) as Numero,
			[FileName] as AIRFile,
			F.PNR,
			FD.AmadeusValidationValue