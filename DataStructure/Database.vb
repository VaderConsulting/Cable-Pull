Option Strict On

Public Class Database

    Private _Tables As New Collections.Generic.List(Of Table)


    Public Sub New()

        For Counter As Int32 = 1 To My.Settings.Tables

        Next

    End Sub

End Class
