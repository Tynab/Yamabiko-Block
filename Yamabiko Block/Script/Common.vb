Imports System.Console
Imports System.ConsoleColor
Imports System.Globalization
Imports System.IO
Imports System.Runtime.CompilerServices
Imports System.Threading.Thread
Imports System.Windows.Forms
Imports System.Windows.Forms.MessageBox
Imports System.Windows.Forms.MessageBoxButtons
Imports System.Windows.Forms.MessageBoxDefaultButton
Imports System.Windows.Forms.MessageBoxIcon

Friend Module Common
#Region "Texts"
    Private Const MSG_BAD_NUMBER As String = "正しい数値を入力してください（例: 1500、1,500、2.5）。"
    Private Const MSG_NOT_ZERO As String = "0 より大きい値を入力してください。"
    Private Const MSG_TOO_BIG_SUM As String = "注意: 部分面積の合計が全体 (W × H) より大きくなっています。入力を確認してください。"
    Private Const HINT_UNIT As String = "※ 30 未満の数値は 910 mm 単位（例: 2 → 1820 mm）、30 以上は mm として扱います。"
    Private Const HINT_BACK As String = "※ 0 を入力すると一つ前の項目に戻ります。"
#End Region

#Region "Helper"
    ''' <summary>
    ''' Update valid license.
    ''' </summary>
    Friend Sub UpdVldLic()
        My.Settings.Chk_Key = True
        My.Settings.Save()
    End Sub

    ''' <summary>
    ''' Fade in form.
    ''' </summary>
    <Extension()>
    Friend Sub FIFrm(frm As Form)
        While frm.Opacity < 1
            frm.Opacity += 0.05
            frm.Update()
            Sleep(10)
        End While
    End Sub

    ''' <summary>
    ''' Fade out form.
    ''' </summary>
    <Extension()>
    Friend Sub FOFrm(frm As Form)
        While frm.Opacity > 0
            frm.Opacity -= 0.05
            frm.Update()
            Sleep(10)
        End While
    End Sub

    ''' <summary>
    ''' Create directory advanced.
    ''' </summary>
    ''' <param name="path">Folder path.</param>
    Friend Sub CrtDirAdv(path As String)
        If Not Directory.Exists(path) Then
            Directory.CreateDirectory(path)
        End If
    End Sub

    ''' <summary>
    ''' Delete file advanced.
    ''' </summary>
    ''' <param name="path">File path.</param>
    Friend Sub DelFileAdv(path As String)
        If File.Exists(path) Then
            File.Delete(path)
        End If
    End Sub

    ''' <summary>
    ''' Start timer advanced.
    ''' </summary>
    <Extension()>
    Friend Sub StrtAdv(tmr As Timer)
        If Not tmr.Enabled Then
            tmr.Start()
        End If
    End Sub

    ''' <summary>
    ''' Stop timer advanced.
    ''' </summary>
    <Extension()>
    Friend Sub StopAdv(tmr As Timer)
        If tmr.Enabled Then
            tmr.Stop()
        End If
    End Sub
#End Region

#Region "Update"
    ''' <summary>
    ''' Check for a newer version and offer it. Network problems never stop the tool.
    ''' </summary>
    ''' <returns>True when the verified installer was started and the app should exit.</returns>
    Friend Function ChkUpd() As Boolean
        HdrSty("アップデートの確認..." & vbCrLf)
        Try
            ' The installer of an earlier update is no longer needed
            DelFileAdv(FILE_SETUP_ADR)
        Catch ex As Exception
            ' still locked: the next start deletes it
        End Try
        Try
            Dim upd = CheckForUpdate(My.Application.Info.Version)
            Return upd IsNot Nothing AndAlso OfferUpdate(upd)
        Catch ex As Exception
            Return False
        End Try
    End Function

    ''' <summary>
    ''' Tell the user about a new version and install it when it can be verified.
    ''' </summary>
    ''' <param name="upd">The new version.</param>
    ''' <returns>True when the installer was started.</returns>
    Private Function OfferUpdate(upd As UpdateInfo) As Boolean
        If upd.Sha256 Is Nothing Then
            ' No trusted hash: never run the installer automatically, offer the release page instead
            Dim ans = MsgBox($"「{My.Resources.app_true_name}」新しいバージョン {upd.NewVersion} があります。ダウンロードページを開きますか？",
                             MsgBoxStyle.MsgBoxSetForeground Or MsgBoxStyle.YesNo Or MsgBoxStyle.Question, Title:="更新")
            If ans = MsgBoxResult.Yes Then
                Process.Start(upd.PageUrl.AbsoluteUri)
            End If
            Return False
        End If
        MsgBox($"「{My.Resources.app_true_name}」新しいバージョンが利用可能！", MsgBoxStyle.MsgBoxSetForeground, Title:="更新")
        Using frmUpd As New FrmUpdate With {.Pending = upd}
            frmUpd.ShowDialog()
            Return frmUpd.InstallerStarted
        End Using
    End Function
#End Region

#Region "Master"
    ''' <summary>
    ''' Run calculations until the user says no.
    ''' </summary>
    Friend Sub RunLoop()
        Do
            RunApp()
            CreditSty(vbCrLf & "続行するには、任意のキーを押してください...")
            ReadKey()
        Loop While Show("続けたいですか？", "質問", YesNo, Question, Button2) = DialogResult.Yes
    End Sub

    ''' <summary>
    ''' One calculation: read the areas, then print perimeter, area and boxes.
    ''' </summary>
    Private Sub RunApp()
        Intro()
        Dim n = ReadCount(vbTab & "面積の数量: ")
        Dim subs As New List(Of Area)
        If n > 1 Then
            ReadSubAreas(n, subs)
        End If
        Dim total = ReadTotal(subs)
        If n = 1 Then
            subs.Add(New Area With {.W = total.W, .H = total.H})
        End If
        ' Process
        Dim sigP = total.PArea()
        Dim sigS = 0D
        Dim exact = 0D
        For Each item In subs
            sigS += item.SArea()
            exact += item.W * item.H
        Next
        Dim box = Boxes(sigP, sigS)
        ' Output
        Dim rows = {
            (vbTab & "Ｗ (mm)" & vbTab & vbTab & ": ", Fmt(total.W), False),
            (vbTab & "Ｈ (mm)" & vbTab & vbTab & ": ", Fmt(total.H), False),
            (vbTab & "Ｐ (m)" & vbTab & vbTab & ": ", Fmt(sigP), True),
            (vbTab & "Ｓ (m²)" & vbTab & vbTab & ": ", Fmt(sigS), True),
            (vbTab & "ブロック (箱)" & vbTab & ": ", Fmt(box), True),
            (vbTab & "ブロック (個)" & vbTab & ": ", Fmt(box * PCS_PER_BOX), True)
        }
        Dim width = rows.Max(Function(r) r.Item2.Length)
        Intro(False)
        If n > 1 Then
            HxSty(History(subs, Nothing) & vbCrLf)
        End If
        For Each r In rows
            Dim line = r.Item1 & r.Item2.PadLeft(width) & vbCrLf
            If r.Item3 Then
                RsltSty(line)
            Else
                HxSty(line)
            End If
        Next
        If n > 1 AndAlso exact > total.W * total.H Then
            ErrSty(vbCrLf & MSG_TOO_BIG_SUM & vbCrLf)
        End If
    End Sub

    ''' <summary>
    ''' Read each partial area. Typing 0 goes back one step.
    ''' </summary>
    ''' <param name="n">Number of areas.</param>
    ''' <param name="subs">Filled with the areas.</param>
    Private Sub ReadSubAreas(n As Integer, subs As List(Of Area))
        Dim w As Decimal? = Nothing
        Do While subs.Count < n
            Intro()
            HxSty(History(subs, w))
            If w Is Nothing Then
                Dim v = ReadLength($"{subs.Count + 1}) w = ", True)
                If v = 0D Then
                    ' back to the previous area's h
                    If subs.Count > 0 Then
                        w = subs(subs.Count - 1).W
                        subs.RemoveAt(subs.Count - 1)
                    End If
                    Continue Do
                End If
                w = v
            Else
                Dim v = ReadLength(vbTab & "h = ", True)
                If v = 0D Then
                    ' back to this area's w
                    w = Nothing
                    Continue Do
                End If
                subs.Add(New Area With {.W = w.Value, .H = v})
                w = Nothing
            End If
        Loop
    End Sub

    ''' <summary>
    ''' Read the whole wall W and H. Typing 0 for H goes back to W.
    ''' </summary>
    ''' <param name="subs">Partial areas, shown as history.</param>
    ''' <returns>The whole area.</returns>
    Private Function ReadTotal(subs As List(Of Area)) As Area
        Dim prefix = If(subs.Count > 0, History(subs, Nothing) & vbCrLf, "") & "Σ) "
        Do
            Intro()
            HxSty(prefix)
            Dim w = ReadLength("W = ", False)
            Intro()
            HxSty(prefix & $"W = {Fmt(w)}")
            Dim h = ReadLength(vbTab & "H = ", True)
            If h > 0D Then
                Return New Area With {.W = w, .H = h}
            End If
        Loop
    End Function

    ''' <summary>
    ''' History of the areas typed so far.
    ''' </summary>
    ''' <param name="subs">Finished areas.</param>
    ''' <param name="w">Width of the area being typed, if any.</param>
    Private Function History(subs As List(Of Area), w As Decimal?) As String
        Dim sHx = ""
        For i = 0 To subs.Count - 1
            sHx += $"{i + 1}) w = {Fmt(subs(i).W)}" & vbTab & $"h = {Fmt(subs(i).H)}" & vbCrLf
        Next
        If w IsNot Nothing Then
            sHx += $"{subs.Count + 1}) w = {Fmt(w.Value)}"
        End If
        Return sHx
    End Function

    ''' <summary>
    ''' Format a number with at most one decimal.
    ''' </summary>
    Private Function Fmt(value As Decimal) As String
        Return value.ToString("0.#", CultureInfo.InvariantCulture)
    End Function
#End Region

#Region "Actor"
    ''' <summary>
    ''' Header style.
    ''' </summary>
    ''' <param name="caption">Caption.</param>
    Private Sub HdrSty(caption As String)
        ForegroundColor = DarkYellow
        Write(caption)
    End Sub

    ''' <summary>
    ''' Intro style.
    ''' </summary>
    ''' <param name="caption">Caption.</param>
    Private Sub IntroSty(caption As String)
        ForegroundColor = Blue
        Write(caption)
    End Sub

    ''' <summary>
    ''' Credit style.
    ''' </summary>
    ''' <param name="caption">Caption.</param>
    Private Sub CreditSty(caption As String)
        ForegroundColor = DarkGray
        Write(caption)
    End Sub

    ''' <summary>
    ''' Title style.
    ''' </summary>
    ''' <param name="caption">Caption.</param>
    Private Sub TitSty(caption As String)
        ForegroundColor = Green
        Write(caption)
    End Sub

    ''' <summary>
    ''' Input style.
    ''' </summary>
    ''' <param name="caption">Caption.</param>
    Private Sub InpSty(caption As String)
        ForegroundColor = Cyan
        Write(caption)
    End Sub

    ''' <summary>
    ''' History style.
    ''' </summary>
    ''' <param name="caption">Caption.</param>
    Private Sub HxSty(caption As String)
        ForegroundColor = Gray
        Write(caption)
    End Sub

    ''' <summary>
    ''' Result style.
    ''' </summary>
    ''' <param name="caption">Caption.</param>
    Private Sub RsltSty(caption As String)
        ForegroundColor = DarkCyan
        Write(caption)
    End Sub

    ''' <summary>
    ''' Error style.
    ''' </summary>
    ''' <param name="caption">Caption.</param>
    Friend Sub ErrSty(caption As String)
        ForegroundColor = Red
        Write(caption)
    End Sub

    ''' <summary>
    ''' Prefix input.
    ''' </summary>
    ''' <param name="caption">Caption.</param>
    Private Sub PrefInp(caption As String)
        InpSty(caption)
        ForegroundColor = White
    End Sub

    ''' <summary>
    ''' Intro.
    ''' </summary>
    ''' <param name="showHint">Show how lengths are read.</param>
    Private Sub Intro(Optional showHint As Boolean = True)
        Clear()
        IntroSty(My.Resources.gr_name & vbCrLf)
        IntroSty(My.Resources.cc_text & vbCrLf)
        TitSty(vbCrLf & My.Resources.app_true_name & vbCrLf & vbCrLf)
        If showHint Then
            CreditSty(HINT_UNIT & vbCrLf & HINT_BACK & vbCrLf & vbCrLf)
        End If
    End Sub

    ''' <summary>
    ''' Read one line; the end of input closes the tool.
    ''' </summary>
    Private Function ReadInput() As String
        Dim text = ReadLine()
        If text Is Nothing Then
            Environment.Exit(0)
        End If
        Return text
    End Function

    ''' <summary>
    ''' Input the number of areas, asking again until it is valid.
    ''' </summary>
    ''' <param name="caption">Caption.</param>
    ''' <returns>A whole number from 1 to AREA_COUNT_MAX.</returns>
    Private Function ReadCount(caption As String) As Integer
        Do
            PrefInp(caption)
            Dim n As Integer
            If TryParseCount(ReadInput(), n) Then
                Return n
            End If
            ErrSty($"1 から {AREA_COUNT_MAX} までの整数を入力してください。" & vbCrLf)
        Loop
    End Function

    ''' <summary>
    ''' Input a length in mm (or grids), asking again until it is valid.
    ''' </summary>
    ''' <param name="caption">Caption.</param>
    ''' <param name="allowZero">True when 0 means "go back".</param>
    ''' <returns>Length in mm, or 0 when allowed and typed.</returns>
    Private Function ReadLength(caption As String, allowZero As Boolean) As Decimal
        Do
            PrefInp(caption)
            Dim mm As Decimal
            If Not TryParseLength(ReadInput(), mm) Then
                ErrSty(MSG_BAD_NUMBER & vbCrLf)
            ElseIf mm = 0D AndAlso Not allowZero Then
                ErrSty(MSG_NOT_ZERO & vbCrLf)
            Else
                Return mm
            End If
        Loop
    End Function
#End Region
End Module
