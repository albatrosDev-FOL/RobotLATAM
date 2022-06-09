Imports System.IO
Imports System.Drawing
Imports System.Windows.Forms
Imports System.Drawing.Imaging
Imports QRCoder
Imports System.Runtime.Serialization


Public Class CUFE

        Private _numFactura As String = String.Empty
        Private _fechFactura As String = String.Empty
        Private _valFactura As String = String.Empty
        Private _codImpuesto1 As String = "01"
        Private _valImpuesto1 As String = String.Empty
        Private _codImpuesto2 As String = "02"
        Private _valImpuesto2 As String = String.Empty
        Private _codImpuesto3 As String = "03"
        Private _valImpuesto3 As String = "0.00"
        Private _valImpuesto As String = String.Empty
        Private _tipAquiriente As String = String.Empty
        Private _numAdquiriente As String = String.Empty
        Private _claTecnica As String = String.Empty


        Public Property numFactura As String
            Get
                Return _numFactura
            End Get

            Set(ByVal value As String)
                _numFactura = value
            End Set
        End Property

        Public Property fechFactura As String
            Get
                Return _fechFactura
            End Get

            Set(ByVal value As String)
                _fechFactura = value
            End Set
        End Property




        Public Property valFactura As String
            Get
                Return _valFactura
            End Get

            Set(ByVal value As String)
                _valFactura = value
            End Set
        End Property

        Public Property codImpuesto1 As String
            Get
                Return _codImpuesto1
            End Get

            Set(ByVal value As String)
                _codImpuesto1 = value
            End Set
        End Property

        Public Property valImpuesto1 As String
            Get
                Return _valImpuesto1
            End Get

            Set(ByVal value As String)
                _valImpuesto1 = value
            End Set
        End Property

        Public Property codImpuesto2 As String
            Get
                Return _codImpuesto2
            End Get

            Set(ByVal value As String)
                _codImpuesto2 = value
            End Set
        End Property


        Public Property valImpuesto2 As String
            Get
                Return _valImpuesto2
            End Get

            Set(ByVal value As String)
                _valImpuesto2 = value
            End Set
        End Property

        Public Property valImpuesto3 As String
            Get
                Return _valImpuesto3
            End Get

            Set(ByVal value As String)
                _valImpuesto3 = value
            End Set
        End Property

        Public Property codImpuesto3 As String
            Get
                Return _codImpuesto3
            End Get

            Set(ByVal value As String)
                _codImpuesto3 = value
            End Set
        End Property


        Public Property valImpuesto As String
            Get
                Return _valImpuesto
            End Get

            Set(ByVal value As String)
                _valImpuesto = value
            End Set
        End Property

        Public Property tipAquiriente As String
            Get
                Return _tipAquiriente
            End Get

            Set(ByVal value As String)
                _tipAquiriente = value
            End Set
        End Property

        Public Property numAdquiriente As String
            Get
                Return _numAdquiriente
            End Get

            Set(ByVal value As String)
                _numAdquiriente = value
            End Set
        End Property


        Public Property claTecnica As String
            Get
                Return _claTecnica
            End Get

            Set(ByVal value As String)
                _claTecnica = value
            End Set
        End Property


    End Class

