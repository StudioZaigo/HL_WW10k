Imports System.Configuration
Imports System.Diagnostics
Imports System.IO
Imports System.Reflection
Imports System.Text
Imports System.Text.RegularExpressions
Imports System.Xml
Imports Microsoft.VisualBasic.FileIO


Public Class frmMain

    Dim inpFileNameKey As String = "InFileName"
    Dim qslMarkKey As String = "QslMark"
    '  Dim outfileName As String
    Dim outFolder As String

    'Dim config As Configuration = ConfigurationManager.OpenExeConfiguration(ConfigurationUserLevel.None)

    Private Sub frmMain_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Dim appSettings = ConfigurationManager.AppSettings

        ' InFileName の読み込み
        If appSettings(inpFileNameKey) IsNot Nothing Then
            txtFileName.Text = appSettings(inpFileNameKey)
        End If

        ' QslMark の読み込み
        If appSettings(qslMarkKey) IsNot Nothing Then
            txtQslMark.Text = appSettings(qslMarkKey)
        End If

        If txtQslMark.Text = "" Then
            txtQslMark.Text = "*,E,L"
        End If
    End Sub

    Private Sub txtFileName_Leave(sender As Object, e As EventArgs) Handles txtFileName.Leave, txtFileName.Leave
        Dim fileStream As FileStream = Nothing

        'If Trim(txtFileName.Text) = "" Then Return
        'Try
        '    ' FileShare.Noneで排他的に開こうと試みる
        '    fileStream = New FileStream(txtFileName.Text, FileMode.Open, FileAccess.Read, FileShare.None)
        '    ' 開けたら、すぐに閉じる
        '    fileStream.Close()
        '    ' 正常に開けた場合（使用中でない）
        '    Return
        'Catch ex As IOException
        '    ' IOException（特に共有違反エラー）が発生したら、ファイルが使用中とみなす
        '    '        lstMessage.Items.Add("ファイルが他アプリで使用中です。")
        '    MessageBox.Show("ファイルが他アプリで使用中です。", "エラー発生")
        '    Return
        'Catch ex As Exception
        '    '       lstMessage.Items.Add("ファイルがその他エラーです。")
        '    MessageBox.Show("ファイルがその他エラーです。", "エラー発生")
        '    ' その他のエラー（アクセス権限がない場合など）
        '    Return  ' 権限不足などで開けない場合も、ここでは「使用中ではない（操作不能）」と判断
        'Finally
        '    ' ストリームが生成されていればクローズする
        '    If fileStream IsNot Nothing Then
        '        fileStream.Dispose()
        '    End If
        'End Try

    End Sub

    Private Sub btnOpenFile_Click(sender As Object, e As EventArgs) Handles btnOpenFile.Click
        Dim dlg As New OpenFileDialog

        With dlg
            .ReadOnlyChecked = True
            .Title = "HamLogのCSVファイルを指定"
            .Filter = "csvファイル|*.csv"
            If dlg.ShowDialog = DialogResult.OK Then
                txtFileName.Text = dlg.FileName
            End If
        End With
    End Sub

    Private Sub btnExplorer_Click(sender As Object, e As EventArgs) Handles btnExplorer.Click

        Dim result As Boolean = False
        Dim procs = Process.GetProcessesByName("explorer")

        For Each p In procs
            Try
                If Not String.IsNullOrEmpty(p.MainWindowTitle) Then
                    ' ウィンドウタイトルにフォルダ名が含まれているかチェック
                    If p.MainWindowTitle.Contains(IO.Path.GetFileName(outFolder)) Then
                        result = True
                        Exit For
                    End If
                End If
            Catch
                ' アクセスできないプロセスは無視
            End Try
        Next

        If Not result Then
            If IO.Directory.Exists(outFolder) Then
                Process.Start("explorer.exe", outFolder)

            End If
        End If

        ' 自分のフォームを最前面に戻す
        Me.TopMost = True
        'Me.TopMost = False

    End Sub

    Private Sub btnExit_Click(sender As Object, e As EventArgs) Handles btnExit.Click
        Application.Exit()
    End Sub

    Private Sub AddMessage(msg As String)
        lstMessage.Items.Add(msg)
        lstMessage.TopIndex = lstMessage.Items.Count - 1
    End Sub

    Private Sub btnStart_Click(sender As Object, e As EventArgs) Handles btnStart.Click

        '        Dim config As Configuration = ConfigurationManager.OpenExeConfiguration(ConfigurationUserLevel.None)

        If txtQslMark.Text = "" Then
            MessageBox.Show("QSL受領マークが空白です。", "エラー発生")
            Exit Sub
        End If

        'MessageBox.Show(Environment.Is64BitProcess.ToString())
        'MessageBox.Show(Environment.GetFolderPath(Environment.SpecialFolder.System))

        Dim p = txtFileName.Text
        'MessageBox.Show("[" & p & "]" & vbCrLf &
        '        "Length=" & p.Length & vbCrLf &
        '        "FullPath=" & Path.GetFullPath(p))

        Dim s = txtFileName.Text
        Dim dump As String = ""
        For i = 0 To s.Length - 1
            dump &= i & ": " & s(i) & " (U+" & AscW(s(i)).ToString("X4") & ")" & vbCrLf
        Next
        'MessageBox.Show(dump)

        'Dim files = Directory.GetFiles("C:\Hamlog")
        'MessageBox.Show(String.Join(vbCrLf, files))


        If Not File.Exists(txtFileName.Text) Then
            Dim files = Directory.GetFiles("C:\Hamlog")
            'MessageBox.Show(String.Join(vbCrLf, files))
            MessageBox.Show("入力ファイルが見つかりません。", "エラー発生")
            Exit Sub
        End If

        Dim inpFileName = txtFileName.Text
        ' フォルダ部分を取得
        outFolder = Path.GetDirectoryName(inpFileName)
        ' 出力ファイル名を自動生成
        Dim outfileName = Path.Combine(outFolder, "HL_WW10k.csv")

        Dim exePath = Process.GetCurrentProcess.MainModule.FileName
        Dim exeDir = Path.GetDirectoryName(exePath)

        Dim appFileName = Path.Combine(exeDir, "CodeToZone.csv")
        If Not File.Exists(appFileName) Then
            MessageBox.Show("CodeToZone.csvファイルが見つかりません。")
            Exit Sub
        End If

        Dim lookup = LoadLookupTable(appFileName)          ' CodeからEntity、Zoneへの変換のテーブルを作成

        ' 正規表現（高速化のため事前に作成）
        Dim reBase As New Regex("^[A-Z0-9]{1,3}([0-9]{1,2})", RegexOptions.IgnoreCase)
        Dim reSplit As New Regex("^([A-Z0-9]{1,3})([0-9]{1,2})$", RegexOptions.IgnoreCase)
        Dim reDX As New Regex("^[A-Z0-9]{1,3}[0-9]{1,2}$", RegexOptions.IgnoreCase)

        Dim ignoreList = {"P", "M", "MM", "AM", "QRP", "QRPP"}
        Dim QSLRList = txtQslMark.Text.Split(","c)


        If IsFileLocked(outFileName) Then
            MessageBox.Show("出力ファイルが他のアプリで使われています。")
            Exit Sub
        End If

        AddMessage("")
        AddMessage("処理を開始しました。")

        Dim InpCnt = 0
        Dim outCnt = 0
        Dim condMessage = "=IF(INDIRECT(ADDRESS(ROW(),3))=INDIRECT(ADDRESS(ROW()-1,3)),TRUE,FALSE)"

        Using sw As New StreamWriter(outFileName)

            Dim outcols(8) As String

            Dim outline = "Entity,Zone,Callsign,Date,Band,Mode,QSL,EntityName,Condtion"
            sw.WriteLine(outline)

            ' FileMode.Open: ファイルを開く
            ' FileAccess.Read: 読み取り専用
            ' FileShare.ReadWrite: 他のプロセスが読み書き中でも共有して開く
            Using sf As New FileStream(inpFileName, FileMode.Open, FileAccess.Read, FileShare.ReadWrite)
                Using sr As New StreamReader(sf)
                    '      Using sr As New StreamReader(inpFileName)
                    While Not sr.EndOfStream

                        Dim line = sr.ReadLine
                        InpCnt += 1
                        Dim incols = line.Split(","c)

                        'If incols(0) = "RW9QU" Then Stop
                        'If incols(0) = "EA6VD" Then Stop
                        ''If incols(0) = "PJ7A" Then Stop

                        ' 列数チェック
                        If incols.Length < 10 Then Continue While

                        ' Codeがで国内局を判断
                        If incols(7) <> "" And incols(7) < "5000" Then Continue While

                        '        If incols(0) = "3Y5X" Then Stop

                        ' QSLカード未受領チェック（9列目の3文字目が "*"）
                        Dim Qsl = incols(9)
                        Qsl = Qsl.Replace("""", "")
                        If Qsl.Length <> 3 Then Continue While
                        If Not QSLRList.Contains(Qsl.Substring(2, 1)) Then Continue While

                        ' Prefix 抽出
                        Dim prefix = GetPrefix(incols(0), reBase, reSplit, reDX, ignoreList)

                        ' 国内局除外 
                        If prefix >= "JA" AndAlso prefix <= "JS9" Then Continue While
                        If prefix >= "7J" AndAlso prefix <= "7N9" Then Continue While
                        If prefix >= "8J" AndAlso prefix <= "8N9" Then Continue While

                        If Strings.Right(incols(0), 3) = "/MM" Then Continue While
                        If Strings.Right(incols(0), 3) = "/AM" Then Continue While

                        'If incols(0) = "PJ2T" Then Stop
                        'If incols(0) = "PJ7A" Then Stop

                        If lookup.ContainsKey(incols(7)) Then
                            Dim val = lookup(incols(7))
                            Dim entity = val.Split(","c)
                            outcols(0) = entity(0)                      ' Entity
                            outcols(1) = """" & entity(1) & """"        ' Zone
                            If entity(1).Length >= 3 Then       ' Zoneが複数になるときは空白にする
                                outcols(1) = ""
                            End If
                            outcols(7) = """" & entity(2) & """"
                        Else
                            outcols(0) = ""
                            outcols(1) = ""
                            outcols(7) = ""
                        End If

                        outcols(2) = incols(0)          ' Callsign
                        outcols(3) = incols(1)          ' Date

                        Dim num As Single               ' Band
                        num = Single.Parse(incols(5))
                        Select Case num
                            Case Is <= 1.99                     ' 1.8MHz or 1.9Mhzの場合
                                outcols(4) = 1.8
                            Case Is <= 3.99                     ' 3.5の場合
                                outcols(4) = 3.5
                            Case Else
                                outcols(4) = Int(incols(5))     ' その他の場合
                        End Select

                        outcols(5) = incols(6)                  'Mode

                        outcols(6) = Qsl.Substring(2, 1)        'QSL

                        'If outCnt = 0 Then
                        '    outcols(8) = """=IF(C2 = C1, True, False)"""
                        'Else
                        '    outcols(8) = ""
                        'End If
                        outcols(8) = """" & condMessage & """"
                        'Dim preRow = outCnt + 1
                        'Dim curRow = preRow + 1
                        'outcols(8) = $"""=IF(C{preRow} = C{Currow}, True, False)"""

                        outline = Join(outcols, ",")

                        ' 条件を通過した行だけ書き出し

                        outCnt += 1
                        sw.WriteLine(outline)
                    End While

                End Using
            End Using

        End Using

        Dim config = ConfigurationManager.OpenExeConfiguration(ConfigurationUserLevel.None)
        Dim settings = config.AppSettings.Settings

        ' InFileName
        If settings(inpFileNameKey) Is Nothing Then
            settings.Add(inpFileNameKey, txtFileName.Text)
        Else
            settings(inpFileNameKey).Value = txtFileName.Text
        End If

        ' QslMark
        If settings(qslMarkKey) Is Nothing Then
            settings.Add(qslMarkKey, txtQslMark.Text)
        Else
            settings(qslMarkKey).Value = txtQslMark.Text
        End If

        ' 保存5
        config.Save(ConfigurationSaveMode.Modified)

        ' 再読み込み（必要なら）
        ConfigurationManager.RefreshSection("appSettings")

        AddMessage("入力件数 ＝ " & InpCnt)
        AddMessage("出力件数 ＝ " & outCnt)

        AddMessage("出力ファイル ＝ " & outfileName)

        AddMessage("処理を完了しました。")

    End Sub


    ' Prefix 抽出ロジック（VBA版と同じ動作）
    Function GetPrefix(callsign As String,
                       reBase As Regex,
                       reSplit As Regex,
                       reDX As Regex,
                       ignoreList As String()) As String

        Dim s = callsign.Trim().ToUpper()

        ' --- 元の Prefix 抽出 ---
        Dim m = reBase.Match(s)
        Dim basePrefix As String = If(m.Success, m.Value.ToUpper(), s)

        ' --- 文字部と数字部に分割 ---
        Dim m2 = reSplit.Match(basePrefix)
        Dim baseLetters = If(m2.Success, m2.Groups(1).Value, "")
        Dim baseNumber = If(m2.Success, m2.Groups(2).Value, "")

        ' --- スラッシュ処理 ---
        If s.Contains("/") Then
            Dim parts = s.Split("/"c)
            Dim suf = parts.Last().Trim().ToUpper()

            ' 無視すべき記号
            If ignoreList.Contains(suf) Then Return basePrefix

            ' /1〜/0 → 数字置換
            If suf.Length = 1 AndAlso Char.IsDigit(suf(0)) Then
                Return baseLetters & suf
            End If

            ' 英字のみ（国コード） → 国コード + 元の数字
            If suf.Length >= 2 AndAlso suf.All(Function(c) Char.IsLetter(c)) Then
                Return suf & baseNumber
            End If

            ' DX Prefix 形式
            If reDX.IsMatch(suf) Then
                Return suf
            End If
        End If

        Return basePrefix
    End Function

    Function LoadLookupTable(csvPath As String) As Dictionary(Of String, String)

        Dim dict As New Dictionary(Of String, String)(StringComparer.OrdinalIgnoreCase)

        Using parser As New TextFieldParser(csvPath, Encoding.UTF8)
            parser.TextFieldType = FieldType.Delimited
            parser.SetDelimiters(",")


            '            Using sr As New StreamReader(csvPath, Encoding.UTF8)
            While Not parser.EndOfData

                '      While Not sr.EndOfStream
                '        Dim line = sr.ReadLine()
                'Dim cols = line.Split(","c)
                Dim cols As String() = parser.ReadFields()



                If cols.Length >= 2 Then
                    Dim key = cols(2).Trim()

                    'If key = "691A" Then Stop

                    If (key) <> "" Then
                        Dim value = """" & cols(0).Trim() & """," & Trim(cols(3)) & "," & Trim(cols(4))
                        If Not dict.ContainsKey(key) Then
                            dict.Add(key, value)
                        End If
                    End If
                End If
            End While
            dict("JD1/M") = "45"        ' 南鳥島をZone45にする
        End Using

        Return dict
    End Function

    Function IsFileLocked(path As String) As Boolean
        Try
            Using fs As New FileStream(path,
                                       FileMode.Open,
                                       FileAccess.ReadWrite,
                                       FileShare.None)
                ' 開けた → ロックされていない
                Return False
            End Using
        Catch ex As IOException
            ' 開けない → 他プロセスが使用中
            Return True
        End Try
    End Function

End Class
