Public Class Table

    Private _Fields As New Collections.Generic.List(Of Field)

    Public ReadOnly Property FieldCount As Int32
        Get
            Return _Fields.Count
        End Get
    End Property

    Public Property Fields As Collections.Generic.List(Of Field)
        Get
            Return _Fields
        End Get
        Set(ByVal value As Collections.Generic.List(Of Field))
            _Fields = value
        End Set
    End Property

    Public Sub Clear()
        _Fields.Clear()
    End Sub

    Public Sub Load()

    End Sub
End Class
