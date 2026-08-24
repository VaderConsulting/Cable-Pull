Public Class Cable

    'Below code is VS2010 which has non visible backing fields

#Region " Properties "

    Public Property CableNumber As String = ""
    Public Property CableDescription As String = ""
    Public Property SystemIMS As String = ""
    Public Property VGPartNumber As String = ""
    Public Property FromItem As String = ""
    Public Property FromConnectorType As String = ""
    Public Property FromNode As String = ""
    Public Property FromCompartment As String = ""
    Public Property ToItem As String = ""
    Public Property ToConnectorType As String = ""
    Public Property ToNode As String = ""
    Public Property ToCompartment As String = ""
    Public Property FromDrawing As String = ""
    Public Property FromSheet As String = ""
    Public Property ToDrawing As String = ""
    Public Property ToSheet As String = ""
    Public Property CablePlan As String = ""
    Public Property CablePlanSheet As String = ""
    Public Property Lenght As Double = 0.0

#End Region

End Class
