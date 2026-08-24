Public Class Equipment

    'Below code is pre VS2010 version, which has visible private variables and public properties

#Region " Private Variables "

    Private _Item As String = ""
    Private _CMC As String = ""
    Private _Description As String = ""
    Private _Location As String = ""
    Private _FedFrom As String() = {}

#End Region

#Region " Properties "

    Public Property Item As String
        Get
            Return _Item
        End Get
        Set(ByVal value As String)
            _Item = value
        End Set
    End Property

    Public Property CMC As String
        Get
            Return _CMC
        End Get
        Set(ByVal value As String)
            _CMC = value
        End Set
    End Property

    Public Property Description As String
        Get
            Return _Description
        End Get
        Set(ByVal value As String)
            _Description = value
        End Set
    End Property

    Public Property Location As String
        Get
            Return _Location
        End Get
        Set(ByVal value As String)
            _Location = value
        End Set
    End Property

    Public Property FedFrom As String()
        Get
            Return _FedFrom
        End Get
        Set(ByVal value As String())
            _FedFrom = value
        End Set
    End Property

#End Region

End Class
