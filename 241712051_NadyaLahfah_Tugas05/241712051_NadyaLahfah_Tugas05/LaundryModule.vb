Module LaundryModule
    Public ReadOnly JenisLayanan As String() = {
        "Reguler",
        "Express",
        "Premium"
    }
    Public ReadOnly HargaLayanan As Decimal() = {
        7000D,
        12000D,
        15000D
    }
    Public Function HitungSubtotal(
        berat As Decimal,
        indexLayanan As Integer
    ) As Decimal

        Return berat * HargaLayanan(indexLayanan)

    End Function

    Public Function HitungDiskon(
        subtotal As Decimal,
        isMember As Boolean
    ) As Decimal

        If isMember Then
            Return subtotal * 0.1D
        End If

        Return 0D

    End Function
    Public Function HitungTotal(
        subtotal As Decimal,
        diskon As Decimal
    ) As Decimal

        Return subtotal - diskon
    End Function
End Module
