' Static Model


Public Interface IDatabase

  Property DBError() As String
  Property DBErrorId() As Integer
  Property UdlFileName() As String
  Sub AddParameter(ByVal Name As String, _
     ByVal Type As DbType, _
     ByVal Value As Object, ByVal Direction As Data.ParameterDirection)
End Interface ' END INTERFACE DEFINITION IDatabase
