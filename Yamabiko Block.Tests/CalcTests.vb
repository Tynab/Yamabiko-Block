Imports Microsoft.VisualStudio.TestTools.UnitTesting

<TestClass>
Public Class CalcTests
    <TestMethod>
    Public Sub Grid_Inputs_Become_Mm()
        Assert.AreEqual(1820D, ToMm(2D))
        Assert.AreEqual(455D, ToMm(0.5D))
        Assert.AreEqual(26390D, ToMm(29D))
        Assert.AreEqual(30D, ToMm(30D))
        Assert.AreEqual(1500D, ToMm(1500D))
    End Sub

    <TestMethod>
    Public Sub Thousands_Separator_Is_Read_As_One_Number()
        ' "1,500" used to be read as 1 and then 1 × 910 = 910 mm
        Dim mm As Decimal
        Assert.IsTrue(TryParseLength("1,500", mm))
        Assert.AreEqual(1500D, mm)
        Assert.IsTrue(TryParseLength("12,345.5", mm))
        Assert.AreEqual(12345.5D, mm)
    End Sub

    <TestMethod>
    Public Sub Full_Width_Digits_Are_Accepted()
        Dim v As Decimal
        Assert.IsTrue(TryParseNumber("１５００", v))
        Assert.AreEqual(1500D, v)
        Assert.IsTrue(TryParseNumber("２．５", v))
        Assert.AreEqual(2.5D, v)
        Assert.IsTrue(TryParseNumber("１，５００", v))
        Assert.AreEqual(1500D, v)
    End Sub

    <TestMethod>
    Public Sub Bad_Numbers_Are_Refused()
        Dim v As Decimal
        For Each s In {"", "   ", "abc", "1,5", "1,50", "12a", "-5", "1.2.3", ",500", "1 500", Nothing}
            Assert.IsFalse(TryParseNumber(s, v), $"'{s}' should be refused")
        Next
        Dim mm As Decimal
        Assert.IsFalse(TryParseLength("2000000", mm), "longer than LENGTH_MAX_MM")
    End Sub

    <TestMethod>
    Public Sub Zero_Is_A_Valid_Length()
        ' 0 means "go back" in the console, so it must parse
        Dim mm As Decimal
        Assert.IsTrue(TryParseLength("0", mm))
        Assert.AreEqual(0D, mm)
    End Sub

    <TestMethod>
    Public Sub Area_Count_Must_Be_A_Whole_Number_From_1()
        Dim n As Integer
        Assert.IsTrue(TryParseCount("3", n))
        Assert.AreEqual(3, n)
        Assert.IsTrue(TryParseCount("１０", n))
        Assert.AreEqual(10, n)
        For Each s In {"", "0", "-1", "2.5", "abc", (AREA_COUNT_MAX + 1).ToString()}
            Assert.IsFalse(TryParseCount(s, n), $"'{s}' should be refused")
        Next
    End Sub

    <TestMethod>
    Public Sub Perimeter_Has_No_Rounding_Noise()
        ' These used to give 1 m too much with Double: 8.3 × 910 = 7553.000000000001
        Dim cases = {(8.3D, 447D, 16D), (16.1D, 349D, 30D), (16.1D, 849D, 31D), (16.1D, 1349D, 32D),
                     (16.6D, 394D, 31D), (16.6D, 894D, 32D), (17.1D, 439D, 32D)}
        For Each c In cases
            Assert.AreEqual(c.Item3, Perimeter(ToMm(c.Item1), ToMm(c.Item2)), $"{c.Item1} / {c.Item2}")
        Next
    End Sub

    <TestMethod>
    Public Sub Every_Grid_And_Mm_Pair_Matches_Integer_Math()
        ' Grids in tenths (0.1 to 29.9) give whole mm (a × 91), so the exact answer can be built with integers
        For a = 1 To 299
            Dim w = a * 91L
            For hmm = 30 To 3000
                Dim p = (2L * (w + hmm) + 999L) \ 1000L
                Dim s = (w * hmm + 999999L) \ 1000000L
                Dim gw = ToMm(a / 10D)
                Assert.AreEqual(CDec(p), Perimeter(gw, hmm))
                Assert.AreEqual(CDec(s), Superficies(gw, hmm))
            Next
        Next
    End Sub

    <TestMethod>
    Public Sub Boxes_Round_Up_To_Whole_Boxes()
        Assert.AreEqual(1D, Boxes(16D, 1D))
        Assert.AreEqual(1D, Boxes(50D, 0D))
        Assert.AreEqual(2D, Boxes(50D, 1D))
    End Sub

    <TestMethod>
    Public Sub Area_Uses_The_Same_Rules()
        Dim a As New Area With {.W = 1820D, .H = 1000D}
        Assert.AreEqual(6D, a.PArea())   ' 5.64 m -> 6
        Assert.AreEqual(2D, a.SArea())   ' 1.82 m² -> 2
    End Sub
End Class
