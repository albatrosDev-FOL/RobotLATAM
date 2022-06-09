using System;
using System.Collections.Generic;
using System.Text;
using System.IO;
using System.Data;
using System.Text.RegularExpressions;
using Ciloci.Flee;
using System.Threading;
using System.Globalization;

namespace AmadeusLATAM.MBO.AutomatedDocuments.Sabre.TextReader
{
  public class TReader
  {
    #region Variables
      private string _FileProcess;
      private String _FileTemplate;      
      private DataSet _dtsStructTemplate =  new DataSet("Template");
      private DataSet _dtsData = new DataSet("Data");
      private DataRow _ActiveRow;
      private string _DataText = string.Empty;
      private string _MessageCurrentRow = string.Empty;
      private static string _GenericTax = string.Empty;
      //OJO TEMPORALES      
      //string _Data = @"AIR-BLK206;IM;T;238;0600044188;1A1133989;001001";
      //string _Data = @"I-001;01GONZALE-Z/CARLOS(INFqAPBOG  571 3256464 - AMADEUS BOGOTA TRAINING ROOM - A;;";
      //string _NumberTable = "1";
      //string _TableName = "File";
      //string _FieldPosition = "5";
      //string _FieldDescription = "FileType";
    #endregion

    #region Properties public
      /// <summary>
      /// FileTemplate -> Archivo a leer
      /// </summary>
      public string FileProcess
      {
        get { return _FileProcess; }
        set { _FileProcess = value; }
      }      	

      /// <summary>
      /// FileTemplate -> Ruta y nombre del archivo de la plantilla. RECOMENDACION: Invocar desde un bloque "try".
      /// </summary>        
      public String FileTemplate
      {
        get { return _FileTemplate; }
        set 
        {
          try
          {
            if (!File.Exists(value))
              throw new Exception("No existe el archivo de la plantilla : " + value);
          }
          catch (Exception)
          {
            throw;
          }
          _FileTemplate = value; 
        }
      }      

      /// <summary>
      /// ActiveRow -> Asignar o leer la fila activa de un Dataset
      /// </summary>
      public DataRow ActiveRow
      {
        get { return _ActiveRow; }
        set { _ActiveRow = value; }
      }

      /// <summary>
      /// Property for Generic Tax
      /// </summary>
      public static string GenericTax
      {
        get { return _GenericTax; }
        set { _GenericTax = value; }
      }

    #endregion
    
    #region Methods public
      /// <summary>
      /// CreateDataSet -> Crea un Dataset a partir de una plantilla
      /// </summary>
      /// <returns> Dataset </returns>
      public DataSet CreateDataSet()
      {
        #region Variables de metodo
          DataTable tlbTable; // Tabla con tipos de datos reales
          DataTable tlbTableLoad; // Tabla con tipo de dato solo string. Para la carga de los datos sin procesar 
          DataTable tlbTableHeader; // Tabla con el encabezado de toda la estructura
          string FieldKey = string.Empty;          
        #endregion

        try
        {          
          if (_FileTemplate == null)
            throw new Exception("No ha definido el archivo de la plantilla");

          _dtsData.Dispose();

          //Carga de la plantilla en dataset
          _dtsStructTemplate.ReadXml(_FileTemplate);

          tlbTableHeader = new DataTable("Raw_FileHeader");
          tlbTableHeader.Columns.Add("G_Index", Type.GetType("System.String"));
          _dtsData.Tables.Add(tlbTableHeader);
          
          foreach (DataRow dtrFile in _dtsStructTemplate.Tables["File"].Rows)
          {
            foreach (DataRow dtrMStructure in _dtsStructTemplate.Tables["MStructure"].Select("Code_File = " + dtrFile["Code"], "Code ASC"))
            {
              string Entity = dtrMStructure["Entity"].ToString();
              if (!_dtsData.Tables.Contains(Entity))
              {
                tlbTable = new DataTable(Entity);
                tlbTableLoad = new DataTable("Raw_" + Entity);
                foreach (DataRow dtrDStructure in _dtsStructTemplate.Tables["DStructure"].Select("Code_MStructure = " + dtrMStructure["Code"], "Code ASC"))
                {
                  tlbTableLoad.Columns.Add(dtrDStructure["Field"].ToString(), Type.GetType("System.String"));

                  switch (dtrDStructure["DataType"].ToString())
                  {
                    case "N": tlbTable.Columns.Add(dtrDStructure["Field"].ToString(), Type.GetType("System.Decimal")); break;
                    case "D": tlbTable.Columns.Add(dtrDStructure["Field"].ToString(), Type.GetType("System.DateTime")); break;
                    case "C": tlbTable.Columns.Add(dtrDStructure["Field"].ToString(), Type.GetType("System.Char")); break;
                    case "S": tlbTable.Columns.Add(dtrDStructure["Field"].ToString(), Type.GetType("System.String")); break;
                    case "I": tlbTable.Columns.Add(dtrDStructure["Field"].ToString(), Type.GetType("System.Int32")); break;
                    case "B": tlbTable.Columns.Add(dtrDStructure["Field"].ToString(), Type.GetType("System.Boolean")); break;
                  }
                }

                //Crear las llaves primarias de cada tabla
                tlbTable.PrimaryKey = new DataColumn[] { tlbTable.Columns[dtrMStructure["FieldKey"].ToString()] };
                _dtsData.Tables.Add(tlbTable);

                tlbTableLoad.PrimaryKey = new DataColumn[] { tlbTableLoad.Columns[dtrMStructure["FieldKey"].ToString()] };
                _dtsData.Tables.Add(tlbTableLoad);

                //Crear la relacion entre entidades
                if (dtrMStructure["RelationTable"].ToString() != string.Empty)
                {
                  if (_dtsData.Tables.Contains(dtrMStructure["RelationTable"].ToString()))
                  {
                    string RelationTable = dtrMStructure["RelationTable"].ToString();
                    string RelationField = dtrMStructure["RelationField"].ToString();

                    if (tlbTable.PrimaryKey.Length == 0)
                      _dtsData.Relations.Add("FK" + Entity + _dtsData.Relations.Count,
                                             _dtsData.Tables[RelationTable].Columns[RelationField],
                                             _dtsData.Tables[Entity].Columns[RelationField]);
                    else
                      _dtsData.Relations.Add("FK" + Entity + _dtsData.Relations.Count,
                                             _dtsData.Tables[RelationTable].Columns[RelationField.Replace(RelationTable, string.Empty)],
                                             _dtsData.Tables[Entity].Columns[RelationField]);
                  }
                }
              }
            }
          }
        }
        catch (SystemException)
        {
          throw;
        }
        return DatasetOut();
      }

      /// <summary>
      /// LoadFile -> realiza el proceso de lectura del archivo y la carga en un dataset
      /// </summary>
      /// <returns> Retorna un dataset con los datos cargados del archivo y basado en la plantilla </returns>
      public DataSet LoadFile()
      {
        Boolean HaveNewLine = true;
        string[] arrDataFile;
        FileInfo finFile = new FileInfo(_FileProcess);
        //finFile.IsReadOnly = true;

        CultureInfo CurrentCulture;
        CultureInfo Culture = new CultureInfo("en-US");
        CurrentCulture = Thread.CurrentThread.CurrentCulture;
        Thread.CurrentThread.CurrentCulture = Culture;

        ////OJO SOLO PARA PRUEBAS
        //string tmpFieldBreak = "FA_IsLocal";

        try
        {          
          _dtsData.Locale = Thread.CurrentThread.CurrentCulture;
          //Crear el dataset
          CreateDataSet();
          
          //Lectura de datos del archivo          
          var OpenText = finFile.OpenText();
          string AllDataFile = OpenText.ReadToEnd();

          OpenText.Close();
           
           

          
          //JARD - Este cambio se hace para la implementacion de sabre.
          if (!AllDataFile.Contains("\n"))
          {
            HaveNewLine = false;
            AllDataFile = AllDataFile.Replace("\r", "\r\n");
          }

         
          string Prefix = string.Empty;
          string DataWithOutPrefix = string.Empty;
          int CountMultiRow = 0;

          //Recorrido del dataset
          foreach (DataRow dtrFile in _dtsStructTemplate.Tables["File"].Rows)
          {
            //Dividir el archivo en la cantidad de bloques a analizar
            arrDataFile = SplitData(AllDataFile, dtrFile["Delimiter"].ToString(), true);            
            for (int Count = 0; Count < arrDataFile.Length; Count++)
            {
              //if (Count == 0)
              _DataText = arrDataFile[Count];                        
              //Crear una fila para cargar los datos de la tabla FileHeader
              DataRow dtrRowFileHeader = _dtsData.Tables["Raw_FileHeader"].NewRow();
              dtrRowFileHeader["G_Index"] = Count;
              _dtsData.Tables["Raw_FileHeader"].Rows.Add(dtrRowFileHeader);

              //if (!_DataText.Contains("\n"))
              //{
              //  HaveNewLine = false;
              //  _DataText = _DataText.Replace("\r", "\r\n");
              //}



              foreach (DataRow dtrMStructure in _dtsStructTemplate.Tables["MStructure"].Select("Code_File = " + dtrFile["Code"], "Code ASC"))
              {
                //Traer el indicador de linea a leer
                string LineMain = dtrMStructure["LineMain"].ToString();

                ////Divide el prefijo del dato en la cadena de linea principal
                //DivideData_Prefix(ref LineMain, ref Prefix);

                //JARD - OJOOOOOOOOOOOOO - PENDIENTE VALIDAR, SOLO PARA PRUEBAS
                //Este cambio se hace para la implementacion de sabre.
                //if (!HaveNewLine) _DataText = _DataText.Replace("\r\n", "\r");
               
                //Valida y procesa las lineas que cumplen con el criterio de seleccion de linea (Expresion regular)
                MatchCollection colMatch = MatchDataText(LineMain);

                int IndexItemMatch = 0;

                foreach (Match ItemMatch in colMatch)
                {
                  //Crear una fila para cargar los datos de acuerdo a la tabla que se este trabajando
                  DataRow dtrRow = _dtsData.Tables["Raw_" + dtrMStructure["Entity"].ToString()].NewRow();

                  CountMultiRow = 0;
                  //IndexItemMatch++;

                  foreach (DataRow dtrDStructure in _dtsStructTemplate.Tables["DStructure"].Select("Code_MStructure = " + dtrMStructure["Code"], "Code ASC"))
                  {
                    //string DataLine = ItemMatch.ToString().Replace("\r", string.Empty);
                    //Este cambio se hace para la implemenatcion de sabre.                    
                    string DataLine = string.Empty;
                    if (int.Parse(dtrMStructure["Code"].ToString()) == 8 && ItemMatch.ToString().Contains("M101OLIVA/MARIO"))
                    {
                      int Dato = 1;
                    }

                    if (_DataText.Contains("M2") && LineMain.Contains("M2") && dtrDStructure["Code"].ToString() == "10")
                    {
                      int dato1 = 1;
                    }


                    if (dtrDStructure["ArrayDelimiter"].ToString().Contains(@"\r"))
                      DataLine = _DataText.ToString();                    
                    else
                      DataLine = ItemMatch.ToString();

                    //Traer la linea que se esta procesando actualmente, para mostrarla si se da un error
                    _MessageCurrentRow = getMessageCurrentRow(int.Parse(dtrMStructure["Code"].ToString()), dtrMStructure["Entity"].ToString(), int.Parse(dtrDStructure["Code"].ToString()), dtrDStructure["Description"].ToString(), DataLine);

                    //Validar si el indicador de linea a leer es particular o es el generico ("LineMain")
                    if (dtrDStructure["IndicatorLine"].ToString() != string.Empty)
                    {                      
                      LineMain = dtrDStructure["IndicatorLine"].ToString();
                      //Divide el prefijo del dato en la cadena de linea principal
                      DivideData_Prefix(ref LineMain, ref Prefix);
                      if (Prefix == "C")
                      {
                        DataLine = dtrDStructure["IndicatorLine"].ToString();
                        DataLine = ReplaceVariable(DataLine, 0);
                      }
                      else
                      {
                        LineMain = dtrDStructure["IndicatorLine"].ToString();
                        string tmpData = _DataText;
                        _DataText = AllDataFile;
                        MatchCollection colMatch1 = MatchDataText(LineMain);
                        _DataText = tmpData;
                        //if (colMatch1.Count >= 0) DataLine = colMatch1[0].ToString().Replace("\r", string.Empty);
                        if (colMatch1.Count == 0)
                          DataLine = string.Empty;
                        else
                        {
                          if (dtrDStructure["ArrayDelimiter"].ToString().Contains(@"\r"))
                            DataLine = AllDataFile.ToString();
                          else
                            DataLine = colMatch1[0].ToString().Replace("\r", string.Empty);
                        }
                        
                        _MessageCurrentRow = getMessageCurrentRow(int.Parse(dtrMStructure["Code"].ToString()), dtrMStructure["Entity"].ToString(), int.Parse(dtrDStructure["Code"].ToString()), dtrDStructure["Description"].ToString(), DataLine);
                      }
                    }

                    _ActiveRow = dtrRow;

                    string[] ItemData;

                    if(DataLine.Contains("M201ADT63046907024 22") && _DataText.Contains("M201ADT63046907024 22") && dtrDStructure["Field"].ToString( ).Contains("FP_AmountTotal"))
                    {
                        int x = 0;
                    }

                    //Si la linea a buscar no existe asigna como valor Empty
                    if (DataLine == string.Empty)
                      ItemData = string.Empty.Split('|');
                    else
                      ItemData = ItemArrayData(DataLine, dtrDStructure["ArrayDelimiter"].ToString(), dtrDStructure["ArrayItems"].ToString(), dtrDStructure["PositionInitial"].ToString(), dtrDStructure["Longitud"].ToString(), bool.Parse(dtrDStructure["Required"].ToString()), dtrDStructure["EntryFormat"].ToString());


                    if (_DataText.Contains("M2") && LineMain.Contains("M2") && dtrDStructure["Code"].ToString() == "10")
                    {
                      int dato1 = 1;
                    }

                    if (CountMultiRow == 0 && ItemData.Length > 1)
                    {
                      for (int CountItem = 0; CountItem < ItemData.Length; CountItem++)
                      {
                        if (ItemData[CountItem] == string.Empty)
                        {
                          CountMultiRow = CountItem;
                          break;
                        }
                      }
                    }

                    string DataToLoad = string.Empty;
                    //string DataToLoad = string.Join("|", ItemData).Replace("\r", string.Empty);

                    //Valida si es constante
                    if (dtrDStructure["Constant"].ToString() != string.Empty)
                    {
                      //if (dtrDStructure["Field"].ToString() == tmpFieldBreak)
                      //{
                      //  int x = 0;
                      //}

                      //Crea la columna para la fila
                      if (dtrDStructure["Constant"].ToString() == "AUTO")
                      {
                        //object objAuto = _dtsData.Tables[dtrMStructure["Entity"].ToString()].Compute("COUNT([Code])", "");
                        dtrRow[dtrDStructure["Field"].ToString()] = _dtsData.Tables["Raw_" + dtrMStructure["Entity"].ToString()].Compute("COUNT([Code])", "");
                      }
                      else if (dtrDStructure["Constant"].ToString().ToUpper() == "AUTOLINE")
                      {
                        //dtrRow[dtrDStructure["Field"].ToString()] = IndexItemMatch;

                        IndexItemMatch = int.Parse(_dtsData.Tables["Raw_" + dtrMStructure["Entity"].ToString()].Compute("COUNT([AutoLine])", "").ToString());

                        //if (_dtsData.Tables["Raw_" + dtrMStructure["Entity"].ToString()].Compute("MAX([AutoLine])", "").ToString() != string.Empty)
                        //{
                        //  int tmpNumber;
                        //  int.TryParse(_dtsData.Tables["Raw_" + dtrMStructure["Entity"].ToString()].Compute("MAX([AutoLine]))", "").ToString(), out tmpNumber);
                        //  IndexItemMatch = tmpNumber + 1;
                        //}                          
                        dtrRow[dtrDStructure["Field"].ToString()] = IndexItemMatch;
                        //dtrRow[dtrDStructure["Field"].ToString()] = IndexItemMatch == 0 ? 0 :_dtsData.Tables["Raw_" + dtrMStructure["Entity"].ToString()].Compute("MAX([AutoLine])", "");
                      }
                      else
                      {
                        //if (dtrDStructure["Field"].ToString() == tmpFieldBreak)
                        //{
                        //  int x = 0;
                        //}
                        
                        if (dtrDStructure["Constant"].ToString() == "C:#G_Index#")
                          dtrRow[dtrDStructure["Field"].ToString()] = Count;
                        else
                        {
                          DataWithOutPrefix = dtrDStructure["Constant"].ToString();
                          DivideData_Prefix(ref DataWithOutPrefix, ref Prefix);
                          if (Prefix == "F")
                            dtrRow[dtrDStructure["Field"].ToString()] = Formulate(ReplaceVariable(dtrDStructure["Constant"].ToString(), 0));
                          else
                            dtrRow[dtrDStructure["Field"].ToString()] = ReplaceVariable(dtrDStructure["Constant"].ToString(), 0).Replace("Empty", string.Empty);
                        }

                        if (dtrDStructure["Formulates"].ToString() != string.Empty)
                        {
                          DataToLoad = Formulate(ReplaceVariable(dtrDStructure["Formulates"].ToString(), 0));
                          dtrRow[dtrDStructure["Field"].ToString()] = DataToLoad;
                        }
                      }
                    }
                    else
                    {
                      #region JARD Temporal
                      //if (dtrDStructure["Field"].ToString() == tmpFieldBreak)
                      //{
                      //  int x = 0;
                      //}
                      #endregion

                      //Unico registro
                      if (CountMultiRow == 0)
                      {
                        //if (ItemData[0] == string.Empty)
                        if ((dtrDStructure["DataType"].ToString() == "N" ? ItemData[0].Trim() : ItemData[0]) == string.Empty)
                        {
                          if (dtrDStructure["Default"].ToString() != string.Empty)
                            dtrRow[dtrDStructure["Field"].ToString()] = DefaulValue(dtrDStructure["Default"].ToString());
                          else
                            if (dtrDStructure["DataType"].ToString() == "D")
                              dtrRow[dtrDStructure["Field"].ToString()] = DateTime.MinValue.ToString();
                            else
                              dtrRow[dtrDStructure["Field"].ToString()] = string.Empty;
                        }
                        else
                          dtrRow[dtrDStructure["Field"].ToString()] = ItemData[0];
                        //dtrRow[dtrDStructure["Field"].ToString( )] = ItemData[0].Trim( );

                        if (dtrDStructure["Formulates"].ToString() != string.Empty)
                          dtrRow[dtrDStructure["Field"].ToString()] = Formulate(ReplaceVariable(dtrDStructure["Formulates"].ToString(), 0));
                      }
                      else //Multiples registros
                      {
                        for (int CountItem = 0; CountItem < CountMultiRow; CountItem++)
                        {
                          if (ItemData.Length == 1)
                          {
                            DataToLoad = ItemData[0] + "|";
                            break;
                          }
                          else
                            DataToLoad += ItemData[CountItem] + "|";
                        }

                        if (DataToLoad != string.Empty)
                          DataToLoad = DataToLoad.Substring(0, DataToLoad.Length - 1);

                        //Valor por defecto
                        if (string.Join("", DataToLoad.Split('|')) == string.Empty)
                        {
                          if (dtrDStructure["Default"].ToString() != string.Empty)
                          {
                            DataToLoad = string.Empty;

                            for (int CountItem = 0; CountItem < CountMultiRow; CountItem++)
                            {
                              if (ItemData.Length == 1)
                              {
                                if (ItemData[0] == string.Empty)
                                  DataToLoad = DefaulValue(dtrDStructure["Default"].ToString()) + "|";
                              }
                              else
                              {
                                if (ItemData[CountItem] == string.Empty)
                                  DataToLoad += DefaulValue(dtrDStructure["Default"].ToString()) + "|";
                              }
                            }
                            if (DataToLoad != string.Empty)
                              DataToLoad = DataToLoad.Substring(0, DataToLoad.Length - 1);

                            dtrRow[dtrDStructure["Field"].ToString()] = DataToLoad;
                          }
                          else
                            dtrRow[dtrDStructure["Field"].ToString()] = DataToLoad;
                        }
                        else
                          dtrRow[dtrDStructure["Field"].ToString()] = DataToLoad;

                        //Formulas
                        if (dtrDStructure["Formulates"].ToString() != string.Empty)
                        {
                          DataToLoad = string.Empty;

                          for (int CountItem = 0; CountItem < CountMultiRow; CountItem++)
                          {
                            if (ItemData.Length == 1) break;
                            DataToLoad += Formulate(ReplaceVariable(dtrDStructure["Formulates"].ToString(), CountItem)) + "|";
                          }
                          if (DataToLoad != string.Empty)
                            DataToLoad = DataToLoad.Substring(0, DataToLoad.Length - 1);

                          dtrRow[dtrDStructure["Field"].ToString()] = DataToLoad;
                        }
                      }
                    }

                    if (dtrDStructure["ValidationRule"].ToString() != string.Empty)
                      ValidationRule(dtrDStructure["ValidationRule"].ToString(), dtrDStructure["ErrorMessage"].ToString());

                  }
                  _dtsData.Tables["Raw_" + dtrMStructure["Entity"].ToString()].Rows.Add(dtrRow);

                }
              }
            }
          }
          genMultiRow();
        

          return (DatasetOut());
        }
        catch (Exception ex)
        {                    
          throw new Exception(ex.Message + _MessageCurrentRow);
        }
        finally
        {                    
          Thread.CurrentThread.CurrentCulture = CurrentCulture;
          _dtsData.Locale = Thread.CurrentThread.CurrentCulture;
          GC.Collect();
        }
        //return (_dtsData);
        //return (DatasetOut());
      }
    #endregion

    #region Methods private
      /// <summary>
      /// SplitData -> Devuelve un arreglo a partir de una cadena
      /// </summary>
      /// <param name="pData"> Cadena de texto </param>
      /// <param name="pDelimiter"> Delimitador de item de arreglo </param>
      /// <returns> Arreglo que devuelve </returns>
      private string[] SplitData(string pData, string pDelimiter, Boolean pRegularexpression)
      {
        string[] arrData = {};

        if (pRegularexpression)
        {
          Regex regExperssion = new Regex(pDelimiter, RegexOptions.Multiline);
          arrData = regExperssion.Split(pData);

          int CountItem = 1;
          Boolean GetOnlyExpression = false;
          foreach (Match iMatch in regExperssion.Matches(pData))
          {
            if (arrData[CountItem].Trim() == string.Empty && !GetOnlyExpression) GetOnlyExpression = true;

            if (GetOnlyExpression)
              arrData[CountItem] = iMatch.ToString();
            else
              arrData[CountItem] = iMatch.ToString() + arrData[CountItem];

            CountItem++;
          }
          if(CountItem == 1 && arrData.Length == 1 && arrData[0] == pData)
              arrData[0] = string.Empty;

          if(GetOnlyExpression)
          {
              for(int Count = 0; Count < arrData.Length; Count++)
                  if(!regExperssion.IsMatch(arrData[Count]))
                      arrData[Count] = " ";
          }
        }
        else
        {
          string[] StringSeparator = new string[] { pDelimiter };
          arrData = pData.Split(StringSeparator, StringSplitOptions.None);
        }

        return(arrData);
      }

      /// <summary>
      /// DatasetOut -> Elimina las tablas temporales del dataset y devuelve el dataset final
      /// </summary>
      /// <returns> Dataset final </returns>
      private DataSet DatasetOut()
      {
        #region Definicion de variables de modulo
        DataSet dtsTmp = _dtsData.Clone();
        dtsTmp = _dtsData.Copy();
        int CountTable = 0;
        string strTable = string.Empty;
        #endregion

        try
        {          
          #region Eliminar de tablas temporales
          foreach (DataTable dttTable in _dtsData.Tables)
          {
              if (dttTable.TableName.Contains("Raw_"))
              {
                  if (dttTable.Rows.Count > 0 && dttTable.TableName != "Raw_FileHeader" && dttTable.TableName != "Raw_Itinerary" && dttTable.TableName != "Raw_TaxM6")
                  {
                      CountTable++;
                      strTable = "Tabla: " + CountTable.ToString() + " " + dttTable.TableName.Replace("Raw_", string.Empty);
                      dtsTmp.Tables[dttTable.TableName.Replace("Raw_", string.Empty)].Load(dttTable.CreateDataReader());
                  }
                  dtsTmp.Tables.Remove(dttTable.TableName);
              }
          }
          #endregion

          #region Eliminar columnas temporales
          foreach (DataRow dtrMStructure in _dtsStructTemplate.Tables["MStructure"].Rows)
          {
            foreach (DataRow dtrDStructure in _dtsStructTemplate.Tables["DStructure"].Select("Code_MStructure = " + dtrMStructure["Code"]))
            {
              if (!bool.Parse(dtrDStructure["FieldDataSet"].ToString()) && dtsTmp.Tables[dtrMStructure["Entity"].ToString()].Columns.Contains(dtrDStructure["Field"].ToString()))
                dtsTmp.Tables[dtrMStructure["Entity"].ToString()].Columns.Remove(dtrDStructure["Field"].ToString());
            }
          }
          #endregion

          return dtsTmp;
        }
        catch (Exception exDatasetOut)
        {
          _MessageCurrentRow = "(Proceso: DataSet de Salida) -> " + strTable + "\n";
          throw new Exception(exDatasetOut.Message);
        }
      }

      /// <summary>
      /// ReplaceVariable -> Recibe una cadena y reemplaza los nombres de variables de campo por el valor correspondiente.
      /// </summary>
      /// <param name="pData"> Cadena donde se realiza el reemplazo de las variables de campo </param>
      public string ReplaceVariable(string pData, int pItem)
      {        
        bool ExistField = false;
        string Prefix = string.Empty;
        Regex regExpression = new Regex(@"#(\w+_\w+)#");

        if (pData == string.Empty) return (string.Empty);

        try
        {
          DivideData_Prefix(ref pData, ref Prefix);

          //if(pData.Contains("Empty")) pData = pData.Replace("Empty", string.Empty);

          MatchCollection mcoExpression = regExpression.Matches(pData);

          foreach (object mcolExp in mcoExpression)
          {
            if (_ActiveRow == null)
              throw new Exception("(Proceso-> ReplaceVariable), Archivo no valido.");

            // Valida si la variable a reemplazar corresponde a una variable de campo del registro activo
            foreach (DataColumn dtcColumn in _ActiveRow.Table.Columns)
            {
              if (dtcColumn.ColumnName == mcolExp.ToString().Replace("#", string.Empty))
              {
                string[] arrData = _ActiveRow[dtcColumn].ToString().Split('|');
                if (pItem > (arrData.Length - 1))
                  pData = pData.Replace(mcolExp.ToString(), arrData[0]);
                else
                  pData = pData.Replace(mcolExp.ToString(), arrData[pItem]);

                //pData = pData.Replace(mcolExp.ToString(), _ActiveRow[dtcColumn].ToString());
                ExistField = true;
                break;
              }
            }

            // Si la variable de campo no esta en el registro activo 
            if (!ExistField)
            {
              foreach (DataTable dttTable in _dtsData.Tables)
              {
                if (dttTable.TableName != _ActiveRow.Table.TableName)
                {
                  if (dttTable.Rows.Count > 0)
                  {
                    foreach (DataColumn dtcColumn in dttTable.Columns)
                    {
                      if (dtcColumn.ColumnName == mcolExp.ToString().Replace("#", string.Empty))
                      {
                        pData = pData.Replace(mcolExp.ToString(), _dtsData.Tables[dttTable.TableName].Rows[0][dtcColumn].ToString());
                        ExistField = true;
                        break;
                      }
                    }
                  }
                }
                if (ExistField) break;
              }
            }
            if (!ExistField)
              throw new Exception("No existe el campo " + mcolExp.ToString() + " en la estructura de la plantilla.");
          }
          return (pData);
        }
        catch (Exception)
        {          
          throw;
        }        
      }

      /// <summary>
      /// DivideDataPrefix -> Verifica si la cadena cumple con el formato ej: C:XXXXXX, y divide el dato a procesar del perfijo.
      /// </summary>
      private void DivideData_Prefix(ref string pData, ref string pPrefix)
      {
        Regex regExpression = new Regex("^[A-Z]:");

        try
        {
          if (!regExpression.IsMatch(pData))
            throw new Exception("La cadena (" + pData + ") no es una cadena valida, verifique el formato ej: (C:???????).");

          pPrefix = regExpression.Match(pData).ToString().Replace(":", string.Empty);
          pData = regExpression.Replace(pData, string.Empty);
        }
        catch (Exception)
        {
          throw;
        }        
      }

      /// <summary>
      /// IsMatchDataText -> Valida que la cadena cumpla con el patron especificado.
      /// </summary>   
      /// <param name="pPatron"> Patron de comparación </param>
      /// <returns> Devuelve un valor "Verdadero" o "Falso", segun la cadena cumpla con el patron o no.</returns>
      private Boolean IsMatchDataText(string pPatron)
      {          
        Regex regExpression = new Regex(pPatron);
        return (regExpression.IsMatch(_DataText));
      }

      /// <summary>
      /// MatchDataText -> Retorna la coleccion de incidencias encontradas en la cadena actual (propiedad privada _DateText)
      /// </summary>
      /// <param name="pPatron"> La expresión regular a evaluar, para buscar las incidencias </param>
      /// <returns> Colección de incidencias encontradas en la cadena actual (Ptopiedad privada _Datatext) </returns>
      private MatchCollection MatchDataText(string pPatron)
      {
        pPatron = ReplaceVariable(pPatron, 0);

        string[] arrPatron = pPatron.Split('|');

        for (int Count = 0; Count < arrPatron.Length; Count++)        
          arrPatron[Count] = "(" + arrPatron[Count] + ".*)";

        pPatron = string.Join("|", arrPatron);
        //pPatron = "(" +  pPatron + ".*)";
        Regex regExpression = new Regex(pPatron,RegexOptions.Multiline);
        //Regex regExpression = new Regex(pPatron);
        
        return (regExpression.Matches(_DataText));
      }

      /// <summary>
      /// ItemArrayData -> Devuelve un arreglo con los datos encontrados en el archivo.
      /// de acuerdo a los parametros de posicion inicial y cantidad de caracteres.
      /// </summary>
      /// <param name="pData"> Cadena a evaluar </param>
      /// <param name="pDelimiter"> Delimitador de arreglo, para traer una o mas de una incidencia encontrada en la cadena </param>
      /// <param name="pItem"> El numero de iten a traer del arreglo </param>
      /// <param name="pPositionInitial"> Posición inicial </param>
      /// <param name="pLongitud"> Cantidad de caracteres a traer </param>
      /// <param name="pRequired"> Indicador de campo obligatorio </param>
      /// <returns> Retorna un arreglo con los datos encontrados </returns>
      private string[] ItemArrayData(string pData, string pDelimiter, string pItem, string pPositionInitial, string pLongitud, Boolean pRequired, string pFormat)
      {
        try
        {
          if (pItem == string.Empty) pItem = "1"; //Si no trae item, se asume que es una sola cadena la que se debe analizar

          #region Variables del modulo

          string[] arrItems = pItem.Split(',');
          pDelimiter = pDelimiter.Replace("\\r\\n", "\r\n");          
          string[] ArrayData;
          if (pDelimiter.Length >= 2 && pDelimiter.Substring(0,2) == "E:")
            ArrayData = SplitData(pData, pDelimiter == string.Empty ? pDelimiter : ReplaceVariable(pDelimiter, 0), true);
          else
            ArrayData = SplitData(pData, pDelimiter == string.Empty ? pDelimiter : ReplaceVariable(pDelimiter, 0), false);
                    
          int Count;
          int mLongitud = -1;
          int mPosition = -1;          
          int tmpValue = 0;          
          string[] arrTmp;
          string strMessage = string.Empty;
          int CountChar = 0;
          string tmpPositionInitial = string.Empty;
          string tmpLongitud = string.Empty;
          string PrefixPositionInitial = string.Empty;
          string PrefixLongitud = string.Empty;
          string strTmp = string.Empty;

          #endregion

          if (pPositionInitial == "getGenericTax()")
          {
            int parar = 0;
          }

          if (pPositionInitial != string.Empty)
          {
            strTmp = pPositionInitial;
            DivideData_Prefix(ref strTmp, ref PrefixPositionInitial);
            pPositionInitial = ReplaceVariable(pPositionInitial, 0);
            tmpPositionInitial = pPositionInitial;
          }

          if (pLongitud != string.Empty)
          {
            strTmp = pLongitud;
            DivideData_Prefix(ref strTmp, ref PrefixLongitud);
          }

          
          pLongitud = ReplaceVariable(pLongitud, 0);
          tmpLongitud = pLongitud;
          
          for (Count = 0; Count < arrItems.Length; Count++)
          {
            #region Posicion inicial y cantidad de caracteres
            
            //Validar si existe el item en el arreglo
            if (int.Parse(arrItems[Count]) <= ArrayData.Length)
            {
              pLongitud = tmpLongitud;
              mPosition = -1;
              mLongitud = -1;

              if (tmpPositionInitial.Contains("ARRAYITEM"))
                pPositionInitial = tmpPositionInitial.Replace("#ARRAYITEM#", ArrayData[Count]);
              else
              {
                pPositionInitial = tmpPositionInitial;
                //pLongitud = tmpLongitud;
                //mPosition = -1;
                //mLongitud = -1;
              }

              //Traer la posision inicial
              if (PrefixPositionInitial == "F")
              {                
                pPositionInitial = Formulate(pPositionInitial);
                if (int.TryParse(pPositionInitial, out tmpValue))
                {
                  if (int.Parse(pPositionInitial) > -1) pPositionInitial = (int.Parse(pPositionInitial) + 1).ToString();
                }
                else
                {
                  if (pPositionInitial != string.Empty)
                  {
                    strTmp = pPositionInitial;
                    DivideData_Prefix(ref strTmp, ref PrefixPositionInitial);
                    pPositionInitial = ReplaceVariable(pPositionInitial, 0);
                    tmpPositionInitial = pPositionInitial;

                    arrTmp = pPositionInitial.Split('|');
                    for (int Count1 = 0; Count1 < arrTmp.Length; Count1++)
                    {
                      if (int.TryParse(arrTmp[Count1], out tmpValue))
                        mPosition = tmpValue - 1;
                      else
                      {
                          if(mPosition == -1 || (mPosition > ArrayData[int.Parse(arrItems[Count]) - 1].IndexOf(arrTmp[Count1]) + arrTmp[Count1].Length))
                              if(ArrayData[int.Parse(arrItems[Count]) - 1].IndexOf(arrTmp[Count1]) > -1)
                                  mPosition = ArrayData[int.Parse(arrItems[Count]) - 1].IndexOf(arrTmp[Count1]) + arrTmp[Count1].Length;

                        //if (mPosition == -1 || (mPosition > ArrayData[Count].IndexOf(arrTmp[Count1]) + arrTmp[Count1].Length))
                        //  if (ArrayData[Count].IndexOf(arrTmp[Count1]) > -1)
                        //    mPosition = ArrayData[Count].IndexOf(arrTmp[Count1]) + arrTmp[Count1].Length;
                      }
                    }
                    pPositionInitial = mPosition.ToString();


                  }
                }                
              }
              else
              {
                arrTmp = pPositionInitial.Split('|');
                for (int Count1 = 0; Count1 < arrTmp.Length; Count1++)
                {
                  if (int.TryParse(arrTmp[Count1], out tmpValue))
                    mPosition = tmpValue - 1;
                  else
                  {
                    if (mPosition == -1 || (mPosition > ArrayData[int.Parse(arrItems[Count]) - 1].IndexOf(arrTmp[Count1]) + arrTmp[Count1].Length))
                        if(ArrayData[int.Parse(arrItems[Count]) - 1].IndexOf(arrTmp[Count1]) > -1)
                          mPosition = ArrayData[int.Parse(arrItems[Count]) - 1].IndexOf(arrTmp[Count1]) + arrTmp[Count1].Length;

                    //if(mPosition == -1 || (mPosition > ArrayData[Count].IndexOf(arrTmp[Count1]) + arrTmp[Count1].Length))
                    //    if(ArrayData[Count].IndexOf(arrTmp[Count1]) > -1)
                    //        mPosition = ArrayData[Count].IndexOf(arrTmp[Count1]) + arrTmp[Count1].Length;

                  }
                }
                pPositionInitial = mPosition.ToString();
              }

              //Traer la cantidad de caracteres (Longitud)
              if (int.Parse(pPositionInitial) >= 0)
              {
                if (PrefixLongitud == "F")
                {
                  pLongitud = Formulate(pLongitud);
                }
                else
                {
                  arrTmp = pLongitud.Split('|');
                  for (int Count1 = 0; Count1 < arrTmp.Length; Count1++)
                  {
                    if (int.TryParse(arrTmp[Count1], out tmpValue))
                      mLongitud = tmpValue;
                    else
                    {
                      //if (mLongitud == -1 || mLongitud > ArrayData[Count].IndexOf(arrTmp[Count1], int.Parse(pPositionInitial)))
                        if(mLongitud == -1 || mLongitud > ArrayData[int.Parse(arrItems[Count]) - 1].IndexOf(arrTmp[Count1], int.Parse(pPositionInitial)) - int.Parse(pPositionInitial))
                      {
                        if (ArrayData[int.Parse(arrItems[Count]) - 1] == string.Empty || int.Parse(pPositionInitial) > ArrayData[int.Parse(arrItems[Count]) - 1].Length)
                          mLongitud = -1;
                        else
                          if (arrTmp[Count1].ToString() == string.Empty)
                            mLongitud = ArrayData[int.Parse(arrItems[Count]) - 1].Length - int.Parse(pPositionInitial);
                          else
                          {
                            if (mLongitud == -1 || mLongitud > (ArrayData[int.Parse(arrItems[Count]) - 1].IndexOf(arrTmp[Count1], int.Parse(pPositionInitial))) - int.Parse(pPositionInitial))
                            {
                              if (ArrayData[int.Parse(arrItems[Count]) - 1].IndexOf(arrTmp[Count1], int.Parse(pPositionInitial)) > -1)
                                mLongitud = ArrayData[int.Parse(arrItems[Count]) - 1].IndexOf(arrTmp[Count1], int.Parse(pPositionInitial)) - (int.Parse(pPositionInitial));
                              //if (mLongitud > -1) break;
                            }
                          }
                      }
                    }
                  }
                  pLongitud = mLongitud.ToString();

                  if (int.Parse(pLongitud) == 0)
                    strMessage = "La cantidad de caracteres debe ser mayor a cero: ";
                  else
                  {
                    if (pLongitud == string.Empty || (int.Parse(pLongitud) < 1 && !pRequired))
                      pLongitud = (ArrayData[int.Parse(arrItems[Count]) - 1].Length - Int32.Parse(pPositionInitial)).ToString();
                  }
                }
              }
              else
                strMessage = "La posision inicial debe ser mayor a cero: ";
            }
            else
              strMessage = "No existe el item en el arreglo: ";

            #endregion

            #region Asignar datos o devolver excepción

            if (strMessage == string.Empty)
            {
              CountChar = Int32.Parse(pPositionInitial) + Int32.Parse(pLongitud);
              if (CountChar > ArrayData[int.Parse(arrItems[Count]) - 1].Length)
              {
                strMessage = "La cadena a recuperar es mayor a la cadena que se esta leyendo. ";
                if (pRequired)
                  throw new Exception(strMessage);
                else
                  arrItems[Count] = string.Empty;
              }
              else
              {
                string tmpData = string.Empty;
                tmpData = ArrayData[int.Parse(arrItems[Count]) - 1].Substring(Int32.Parse(pPositionInitial), Int32.Parse(pLongitud));
                                       
                //if (DataFormat(tmpData, pFormat).Trim() == string.Empty)
                  arrItems[Count] = DataFormat(tmpData, pFormat);
                //else
                //  arrItems[Count] = DataFormat(tmpData, pFormat).Trim();
              }
            }
            else
            {
              if (pRequired)
                throw new Exception(strMessage);
              else
              {
                strMessage = string.Empty;
                arrItems[Count] = string.Empty;
              }
            }

            #endregion
          }
          return (arrItems);
        }
        catch (Exception)
        {
          throw;
        }
      }            

      /// <summary>
      /// getMessageCurrentRow -> Devuelve un mensaje con los datos actuales del registro que se esta procesando de la plantilla.
      /// </summary>
      /// <returns> Datos de la tabla y el campo que se esta procesando. </returns>
      private string getMessageCurrentRow(int pNumberTable, string pTableName, int pFieldPosition, string pFieldDescription, string LineToEvaluate)
      {
        if (LineToEvaluate == string.Empty)
          return ("\n * Tabla: " + pTableName + "\n * Campo: " + pFieldDescription);
        else
          return ("\n Linea a evaluar (" + LineToEvaluate + ") \n * Tabla: " + pNumberTable + " " + pTableName + "\n * Campo: " + pFieldPosition + " " + pFieldDescription);
      }

      /// <summary>
      /// Formulate -> Realiza un calculo basado en una formula y retorna el valor en una cadena
      /// </summary>
      /// <param name="pFormula"> Formula a calcular </param>
      /// <returns> Valor devuelto por el calculo de la formula </returns>
      private string Formulate(string pFormula)
      {
        try
        {
          string tmpReturn = string.Empty;
          ExpressionContext excContext = new ExpressionContext();
          excContext.Imports.AddType(typeof(Math));
          excContext.Imports.AddType(typeof(String));
          excContext.Imports.AddType(typeof(CustomTextFuntion));
          excContext.Imports.AddType(typeof(Char));
          
          pFormula = pFormula.Replace("Empty", "\"" + string.Empty + "\"");
          pFormula = pFormula.Replace("\r", string.Empty);
          IDynamicExpression eDynamic = excContext.CompileDynamic(pFormula);
          tmpReturn = eDynamic.Evaluate().ToString();
          
          return (tmpReturn);
        }
        catch (Exception exFormulate)
        {
          throw new Exception("\nError en la formula: " + pFormula + "\n" + exFormulate.Message);
        }
      }      

      /// <summary>
      /// DefaulValue -> Devuelve el valor por defecto de un campo
      /// </summary>
      /// <param name="pData"> Dato a evaluar </param>
      /// <returns> Retorna el valor por defecto correspondiente a la cadena de entrada </returns>
      private string DefaulValue(string pData)
      {
        string mPrefix = string.Empty;
        string Value;

        DivideData_Prefix(ref pData, ref mPrefix);

        switch (pData.ToUpper())
        {
          case "EMPTY": Value = ""; break;
          default: Value = pData; break;
        }

        return(Value);

      }

      /// <summary>
      /// DataFormat -> Devuelve un dato con formato
      /// </summary>
      /// <param name="pData"> Cadena a dar formato </param>
      /// <param name="pFormat"> Cadena que trae el formato de entrada del dato </param>
      /// <returns></returns>
      private string DataFormat(string pData, string pFormat)
      {
        int InitialPosition = 0;
        int FinalPosition = 0;
        int intDay;
        int intMonth;
        int intYear;

        try
        {
          if (pFormat.ToUpper().Contains("D") && pFormat.ToUpper().Contains("M") & pFormat.ToUpper().Contains("Y"))
          {
            InitialPosition = pFormat.ToUpper().IndexOf("Y");
            FinalPosition = pFormat.ToUpper().LastIndexOf("Y");
            intYear = int.Parse(pData.Substring(InitialPosition, FinalPosition - InitialPosition + 1));

            InitialPosition = pFormat.ToUpper().IndexOf("M");
            FinalPosition = pFormat.ToUpper().LastIndexOf("M");
            intMonth = int.Parse(pData.Substring(InitialPosition, FinalPosition - InitialPosition + 1));

            InitialPosition = pFormat.ToUpper().IndexOf("D");
            FinalPosition = pFormat.ToUpper().LastIndexOf("D");
            intDay = int.Parse(pData.Substring(InitialPosition, FinalPosition - InitialPosition + 1));

            DateTime dtTmp = new DateTime(intYear < 2000 ? 2000 + intYear : intYear, intMonth, intDay);
            dtTmp = dtTmp.ToUniversalTime();
            return (dtTmp.ToString("d"));
          }
          else
            return (pData);
        }
        catch (Exception)
        {
          throw;
        }

        //return (pData);          
      }

      /// <summary>
      /// genMultiRow -> Crea nuevas filas en el dataset, apartir de las columnas de multiples filas
      /// </summary>
      private void genMultiRow()
      {
        string strField = string.Empty;
        string strTable = string.Empty;
        int CountTable = 0;

        try
        {          
          foreach (DataTable dttTable in _dtsData.Tables)
          {
            int pCountMultiRow = 1;
            CountTable++;

            if (dttTable.TableName.Contains("Raw"))
            {             
              DataTable dttTemp = _dtsData.Tables[dttTable.TableName].Clone();

              #region JARD Temporal
              if (dttTemp.TableName.Contains("FormOfPayment"))
              {
                int y = 0;
              }
              #endregion

              //foreach (DataRow dtrRow in dttTable.Rows)
              //{
              //  foreach (DataColumn dtcColumn in dttTemp.Columns)
              //  {
              //    if (dtrRow[dtcColumn.Caption].ToString().Contains("|"))
              //    {
              //      strTable = "Tabla: " + CountTable.ToString() + " " + dttTable.TableName.Replace("Raw_", string.Empty);
              //      strField = " Campo: " + dtcColumn.Caption;
              //      string[] arrMultiRow = dtrRow[dtcColumn.Caption].ToString().Split('|');
              //      pCountMultiRow = arrMultiRow.Length;
              //      break;
              //    }
              //  }
              //  if (pCountMultiRow > 1) break;
              //}

              if (dttTemp.TableName != "Raw_FileHeader")
              {
                foreach (DataRow dtrRow in dttTable.Rows)
                {



                  foreach (DataColumn dtcColumn in dttTemp.Columns)
                  {
                    if (dtrRow[dtcColumn.Caption].ToString().Contains("|"))
                    {
                      strTable = "Tabla: " + CountTable.ToString() + " " + dttTable.TableName.Replace("Raw_", string.Empty);
                      strField = " Campo: " + dtcColumn.Caption;
                      string[] arrMultiRow = dtrRow[dtcColumn.Caption].ToString().Split('|');
                      pCountMultiRow = arrMultiRow.Length;
                      break;
                    }
                  }                  




                  #region Creacion de los nuevos registros
                  if (pCountMultiRow > 0)
                  {
                    for (int CountNewRow = 0; CountNewRow < pCountMultiRow - 1; CountNewRow++)
                    {
                      DataRow dtrNew = dttTemp.NewRow();
                      dtrNew.ItemArray = dtrRow.ItemArray;
                      dtrNew["Code"] = int.Parse(dttTemp.Compute("COUNT([Code])", "").ToString());
                      dttTemp.Rows.Add(dtrNew);

                      //Actualizar los datos de los registros adicionales de multiples filas
                      foreach (DataColumn dtcColumn in dttTemp.Columns)
                      {
                        if (dtrNew[dtcColumn].ToString().Contains("|"))
                        {
                          strTable = "Tabla: " + CountTable.ToString() + " " + dttTable.TableName.Replace("Raw_", string.Empty);
                          strField = " Campo: " + dtcColumn.Caption;
                          string[] Separator = { "|" };
                          string[] arrItem1 = dtrNew[dtcColumn].ToString().Split(Separator, StringSplitOptions.None);
                          if (arrItem1[CountNewRow + 1].Trim() == string.Empty)
                            dtrNew[dtcColumn] = arrItem1[CountNewRow + 1];
                          else
                            dtrNew[dtcColumn] = arrItem1[CountNewRow + 1].Trim();
                        }
                      }
                    }
                    //Actualizar el dato del primer registro de multiples filas
                    foreach (DataColumn dtcColumn in dttTable.Columns)
                      if (dtrRow[dtcColumn].ToString().Contains("|"))
                        dtrRow[dtcColumn] = dtrRow[dtcColumn].ToString().Substring(0, dtrRow[dtcColumn].ToString().IndexOf('|'));
                  }                  
                  #endregion
                }
              }
              #region Adicionar registros al dataset
              if (dttTemp != null)
              {
                foreach (DataRow dtrTmp in dttTemp.Rows)
                {
                  DataRow dtrNew = dttTable.NewRow();
                  dtrNew.ItemArray = dtrTmp.ItemArray;
                  dtrNew["Code"] = dttTable.Compute("COUNT([Code])", "").ToString();
                  dttTable.Rows.Add(dtrNew);
                }
              }
              #endregion              
            }
          }          
        }
        catch (Exception exgenMultiRow)
        {
          _MessageCurrentRow = "(Proceso: Generar multiples filas) -> " + strTable + " ; " + strField; 
          throw new Exception(exgenMultiRow.Message);
        }
        
      }

      private void ValidationRule(string pValidationRule, string pErrorMessage)
      {
        string Data = pValidationRule;
        string Prefix = string.Empty;

        try 
	      {	        
		      DivideData_Prefix(ref Data, ref Prefix);
          switch (Prefix)
          {
            case "F":
              if (!bool.Parse(Formulate(ReplaceVariable(pValidationRule, 0))))
                throw new Exception(pErrorMessage);

              break;
            default:
              break;
          }
	      }
	      catch (Exception)
	      {      		
		      throw;
	      }        
      }

    #endregion
  }
  public static class CustomTextFuntion
  {
    /// <summary>
    /// Position -> Metodo que retorna la posicion de la incidencia requerida
    /// </summary>
    /// <param name="pData"> Cadena a evaluar </param>
    /// <param name="pDataFind"> Caracter a buscar </param>
    /// <param name="pCount"> El numero de incidencia a buscar </param>
    /// <returns> Retorna la posicion donde se encontro el caracter o devuelve -1 si no encontro el caracter </returns>
    public static int Position(string pData, char pDataFind, int pCount)
    {
      int intPosition = 0;

      string[] arrIncidence = pData.Split(pDataFind);

      if (arrIncidence.Length >= (pCount + 1))
      {
        for (int intCount = 0; intCount < arrIncidence.Length; intCount++)
        {
          intPosition += arrIncidence[intCount].Length;
          if (intCount == (pCount - 1)) break;
        }
        return (intPosition + pCount - 1);
      }
      else
        return (-1);
    }
    public static string RemoveChar(string pData)
    {
      Regex Patron = new Regex("[A-Za-z]");
      return(Patron.Replace(pData,string.Empty));
    }
    public static Boolean IsNumericValue(string pValue)
    {
        Decimal lValue;
        return decimal.TryParse(pValue, out lValue);
    }
    public static string getGenericTax()
    {      
      return TReader.GenericTax;
    }
  }
}
