Imports DataStructure

Public Class Node

    'Below code is VS2010 which has non visible backing fields

#Region " Properties "

    Public Property Field1 As Field
    Public Property Field2 As Field
    Public Property Field3 As Field

#End Region

    Public Sub New()
        ' CableNumber
        _Field1.Length = 18
        _Field1.[Type] = SqlDbType.VarChar
        _Field1.Name = "CableNumber"
        _Field1.OrdinalPosition = 1
        _Field1.Value = ""

    End Sub

    Public Function Find(ByVal CableNumber As Field) As Node
        Dim N As New Node

        ' Do code here to find the Node

        Dim Fields() As Field



        Return N
    End Function

    Public Function Find(ByVal NodeNumber As String) As Node
        Dim N As New Node

        ' Do code here to find the Node

        Return N
    End Function

End Class
