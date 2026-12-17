''' <summary>
''' One rectangular area, in mm.
''' </summary>
Public Class Area
    ''' <summary>
    ''' Width (mm).
    ''' </summary>
    Public Property W As Decimal

    ''' <summary>
    ''' Height (mm).
    ''' </summary>
    Public Property H As Decimal

    ''' <summary>
    ''' Calculate perimeter.
    ''' </summary>
    ''' <returns>Perimeter of area (m), rounded up.</returns>
    Public Function PArea() As Decimal
        Return Perimeter(W, H)
    End Function

    ''' <summary>
    ''' Calculate superficies.
    ''' </summary>
    ''' <returns>Superficies of area (m²), rounded up.</returns>
    Public Function SArea() As Decimal
        Return Superficies(W, H)
    End Function
End Class
