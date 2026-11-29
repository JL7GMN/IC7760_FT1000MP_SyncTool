Option Strict Off
Imports OmniRig
Public Class Form1
    'V1　タイマー追加版の修正
    Private OmniRig As OmniRigX

    'マスターRig1の変化時のみ通信する方式用
    Private PrevMasterFreq As Integer = -1
    Private PrevMasterMode As Integer = -1

    'Debug用フラグ　Trueで表示　Falseで非表示
    Private Const DEBUG_SYNC As Boolean = True

    Private Sub Form1_Load(sender As Object, e As EventArgs) Handles MyBase.Load

        Timer1.Interval = CInt(NumericUpDown1.Value * 1000D)

        Try

            OmniRig = New OmniRigX()

            Dim n As Integer = 0

            Do While n < 20

                Application.DoEvents()
                '        MsgBox(OmniRig.Rig1.FreqA)

                If OmniRig.Rig1.FreqA > 0 Then Exit Do

                Threading.Thread.Sleep(200)

                n += 1

            Loop

            Application.DoEvents()

            Dim r1 As RigX = OmniRig.Rig1
            Dim r2 As RigX = OmniRig.Rig2

            Dim mode1 As String = OmniRig.Rig1.Mode.ToString
            Dim mode2 As String = OmniRig.Rig2.Mode.ToString

            Dim omniv As String
            omniv = OmniRig.SoftwareVersion
            'MsgBox(omniv)
            Select Case omniv
                Case "65556"
                    Me.Text = r1.RigType &
                            " ⇒ " &
                            r2.RigType &
                            " AUTO Sync Tool [OmniRig Lib 1.0]"
                Case "131073"
                    Me.Text = r1.RigType &
                            " ⇒ " &
                            r2.RigType &
                            " AUTO Sync Tool [OmniRig Lib 2.1]"
                Case Else
                    Me.Text &= " [OmniRig Unknown: " & omniv.ToString() & "]"
                    Me.Text = r1.RigType &
                            " ⇒ " &
                            r2.RigType &
                            " AUTO Sync Tool [OmniRig Unknown: " & omniv.ToString() & "]"
            End Select

            Dim mode1Name As String = GetModeName(mode1)
            Dim mode2Name As String = GetModeName(mode2)

            lblmastermode.Text = mode1Name
            lblclientmode.Text = mode2Name

            lblMaster.Text =
                "Master (" &
                r1.RigType.ToString &
                ")     : " &
                FormatFreq(r1.FreqA) &
                " MHz"

            lblSlave.Text =
                "Slave (" &
                r2.RigType.ToString &
                ") : " &
                FormatFreq(r2.FreqA) &
                " MHz"

            lblStatus.Text = "OmniRig接続OK" & Format(Now, "   HH:mm:ss")

            txtOffset.Text = "0"

            ' EnterキーでSYNC
            Me.AcceptButton = btnSync

        Catch ex As Exception

            lblStatus.Text = ex.Message

        End Try

    End Sub

    Private Sub chkAutoUpdate_CheckedChanged(sender As Object, e As EventArgs) Handles chkAutoUpdate.CheckedChanged

        Timer1.Enabled = chkAutoUpdate.Checked
        'checkboxのチェック状態に応じてボタンの有効/無効を切り替える
        '全自動同期ボタン
        btnRefresh.Enabled = Not chkAutoUpdate.Checked
        'SYNCボタン
        btnSync.Enabled = Not chkAutoUpdate.Checked

        If chkAutoUpdate.Checked Then

            PrevMasterFreq = -1
            PrevMasterMode = -1

            SyncRig()

            lblStatus.Text = "全自動同期中" & Format(Now, "        HH:mm:ss")

        Else

            lblStatus.Text = "手動モード"

        End If

    End Sub

    Private Sub Timer1_Tick(sender As Object, e As EventArgs) Handles Timer1.Tick

        If chkAutoUpdate.Checked Then

            SyncRig()

        Else

            UpdateDisplay()

        End If

    End Sub

    Private Sub NumericUpDown1_ValueChanged(sender As Object, e As EventArgs) Handles NumericUpDown1.ValueChanged

        Timer1.Interval = CInt(NumericUpDown1.Value * 1000D)

    End Sub

    Private Function GetModeName(modeText As String) As String

        Select Case modeText

            Case "PM_SSB_L"
                Return "LSB"

            Case "PM_SSB_U"
                Return "USB"

            Case "PM_CW_L"
                Return "CW"

            Case "PM_CW_U"
                Return "CW-R"

            Case "PM_AM"
                Return "AM"

            Case "PM_FM"
                Return "FM"

            Case "PM_DIG_L"      '7760 14MHzより下は RTTY-LSB
                Return "RTTY"

            Case "PM_DIG_U"      '7760 14MHzより上は RTTY-USB
                Return "RTTY-R"

            Case "RTTY"
                Return "RTTY"

            Case "PM_UNKNOWN"      '7760 14MHzより上は RTTY-USB
                Return "PSK LSB/FM"

            Case Else
                Return modeText

        End Select

    End Function

    Private Function FormatFreq(freq As Integer) As String

        Dim s As String

        s = freq.ToString("00000000")

        Return Mid(s, 1, 2) & "." &
           Mid(s, 3, 3) & "." &
           Mid(s, 6, 3)

    End Function

    Private Sub UpdateDisplay()
        Try
            Dim r1 As RigX = OmniRig.Rig1
            Dim r2 As RigX = OmniRig.Rig2

            lblMaster.Text =
                "Master (" &
                r1.RigType.ToString &
                ")     : " &
                FormatFreq(r1.FreqA) &
                " MHz"

            lblSlave.Text =
                "Slave (" &
                r2.RigType.ToString &
                ") : " &
                FormatFreq(r2.FreqA) &
                " MHz"


            Dim modeName1 As String = GetModeName(r1.Mode.ToString)
            Dim modeName2 As String = GetModeName(r2.Mode.ToString)

            Dim modeName As String
            modeName = ""

            modeName = GetModeName(OmniRig.Rig1.Mode.ToString)
            'Me.lblmastermode.Text = modeName1
            Me.lblmastermode.Text = modeName
            modeName = ""
            modeName = GetModeName(OmniRig.Rig2.Mode.ToString)
            'Me.lblclientmode.Text = modeName2
            Me.lblclientmode.Text = modeName

        Catch ex As Exception
            lblStatus.Text = ex.Message
        End Try
    End Sub

    Private Sub btnSync_Click(sender As Object, e As EventArgs) Handles btnSync.Click

        SyncRig()

        'SyncRig(False)

    End Sub

    Private Sub SyncRig()

        Try

            Dim offset As Integer

            Integer.TryParse(txtOffset.Text, offset)

            Dim masterFreq As Integer =
            OmniRig.Rig1.FreqA

            Dim targetFreq As Integer =
            masterFreq + offset

            Dim masterMode As Integer =
            OmniRig.Rig1.Mode

            Dim needSync As Boolean = False

            'モード変化判定
            If masterMode <> PrevMasterMode Then
                'DEBUG_SYNC True でDebug.Print部表示
                If DEBUG_SYNC Then
                    Debug.Print("MODE SEND " &
                                GetModeName(OmniRig.Rig1.Mode.ToString()) &
                                    " (" & OmniRig.Rig1.Mode & ")")
                End If

                OmniRig.Rig2.Mode = masterMode

                PrevMasterMode = masterMode

                needSync = True

                Threading.Thread.Sleep(200)

            End If

            '周波数変化判定
            If masterFreq <> PrevMasterFreq Then
                'DEBUG_SYNC True でDebug.Print部表示
                If DEBUG_SYNC Then
                    Debug.Print("FREQ SEND " &
                            FormatFreq(targetFreq) &
                            " " &
                            Format(Now, "HH:mm:ss"))
                End If


                OmniRig.Rig2.SetSimplexMode(targetFreq)

                PrevMasterFreq = masterFreq

                needSync = True

            End If

            UpdateDisplay()

            If needSync Then

                lblStatus.Text =
                "全自動同期中      " &
                Format(Now, "HH:mm:ss")

            End If

        Catch ex As Exception

            lblStatus.Text = ex.Message

        End Try

    End Sub

    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click
        If MessageBox.Show(
                    "終了しますか？",
                    "確認",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question
                                ) = DialogResult.Yes Then

            Me.Close()

        End If
        '   End'

    End Sub

    Private Sub btnRefresh_Click(
    sender As Object,
    e As EventArgs) Handles btnRefresh.Click

        Dim r1 As RigX = OmniRig.Rig1
        Dim r2 As RigX = OmniRig.Rig2

        Try

            UpdateDisplay()

            lblStatus.Text = "手動更新" & Format(Now, "                HH:mm:ss")

        Catch ex As Exception

            lblStatus.Text = ex.Message

        End Try

    End Sub

    Private Sub btnOffsetClear_Click(sender As Object, e As EventArgs) Handles btnOffsetClear.Click

        txtOffset.Text = "0"

        lblStatus.Text = "オフセットクリア" & Format(Now, " HH:mm:ss")

    End Sub

    Private Sub Button2_Click(
    sender As Object,
    e As EventArgs) Handles Button2.Click

        Using f As New Form2

            Me.Hide()

            f.ShowDialog()

            Me.Show()

        End Using

    End Sub

End Class