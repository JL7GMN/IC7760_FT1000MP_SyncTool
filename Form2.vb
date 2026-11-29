Imports System.Threading
Imports OmniRig

Public Class Form2
    Private Sub btnBack_Click(sender As Object, e As EventArgs) Handles btnBack.Click

        Me.Close()

    End Sub

    Private Sub btnModeSet_Click(sender As Object, e As EventArgs) Handles btnModeSet.Click

        Try

            Dim omni As New OmniRigX

            If rdoLSB.Checked Then
                'omni.Rig1.Mode = RigParamX.pmSSB_L
                omni.Rig1.Mode = RigParamX.PM_SSB_L
                MessageBox.Show("LSB に設定しました。")
            ElseIf rdoUSB.Checked Then
                omni.Rig1.Mode = RigParamX.PM_SSB_U
                MessageBox.Show("USB に設定しました。")
            ElseIf rdoCW.Checked Then
                omni.Rig1.Mode = RigParamX.PM_CW_L
                MessageBox.Show("CW　  LSB に設定しました。")
            ElseIf rdoCW_R.Checked Then
                omni.Rig1.Mode = RigParamX.PM_CW_U
                MessageBox.Show("CW(R) USB に設定しました。")
            ElseIf rdoAM.Checked Then
                omni.Rig1.Mode = RigParamX.PM_AM
                MessageBox.Show("AM に設定しました。")
            ElseIf rdoFM.Checked Then
                omni.Rig1.Mode = RigParamX.PM_FM
                MessageBox.Show("FM に設定しました。")
            End If

            Threading.Thread.Sleep(500)

            UpdateTitle()

        Catch ex As Exception

            MessageBox.Show(ex.Message)

        End Try
    End Sub

    Private Sub Form2_Load(sender As Object, e As EventArgs) Handles MyBase.Load

        Try

            Omni = New OmniRigX

            Threading.Thread.Sleep(1000)

            Application.DoEvents()

            Select Case Omni.Rig1.Mode

                Case RigParamX.PM_SSB_L
                    rdoLSB.Checked = True

                Case RigParamX.PM_SSB_U
                    rdoUSB.Checked = True

                Case RigParamX.PM_CW_L
                    rdoCW.Checked = True

                Case RigParamX.PM_CW_U
                    rdoCW_R.Checked = True

                Case RigParamX.PM_AM
                    rdoAM.Checked = True

                Case RigParamX.PM_FM
                    rdoFM.Checked = True

            End Select

            UpdateTitle()

        Catch ex As Exception

            MessageBox.Show(ex.Message)

        End Try

    End Sub

    Private Omni As OmniRigX

    Private Sub UpdateTitle()

        Dim modeName As String = ""

        Select Case Omni.Rig1.Mode

            Case RigParamX.PM_SSB_L
                modeName = "LSB"

            Case RigParamX.PM_SSB_U
                modeName = "USB"

            Case RigParamX.PM_CW_L
                modeName = "CW   LSB"

            Case RigParamX.PM_CW_U
                modeName = "CW-R USB"

            Case RigParamX.PM_AM
                modeName = "AM"

            Case RigParamX.PM_FM
                modeName = "FM"

            Case Else
                modeName = Omni.Rig1.Mode.ToString

        End Select

        Me.Text = Omni.Rig1.RigType & "  Mode設定 [" & modeName & "]"

    End Sub

    Private Sub rdoLSB_CheckedChanged(sender As Object, e As EventArgs) Handles rdoLSB.CheckedChanged
        If rdoLSB.Checked Then
            Me.Text = Omni.Rig1.RigType & " Mode設定 [LSB]"
        End If
    End Sub

    Private Sub rdoUSB_CheckedChanged(sender As Object, e As EventArgs) Handles rdoUSB.CheckedChanged
        If rdoUSB.Checked Then
            Me.Text = Omni.Rig1.RigType & " Mode設定 [USB]"
        End If
    End Sub

    Private Sub rdoCW_CheckedChanged(sender As Object, e As EventArgs) Handles rdoCW.CheckedChanged
        If rdoCW.Checked Then
            Me.Text = Omni.Rig1.RigType & " Mode設定 [CW   LSB]"
        End If
    End Sub

    Private Sub rdoCW_R_CheckedChanged(sender As Object, e As EventArgs) Handles rdoCW_R.CheckedChanged
        If rdoCW_R.Checked Then
            Me.Text = Omni.Rig1.RigType & " Mode設定 [CW-R USB]"
        End If
    End Sub

    Private Sub rdoAM_CheckedChanged(sender As Object, e As EventArgs) Handles rdoAM.CheckedChanged
        If rdoAM.Checked Then
            Me.Text = Omni.Rig1.RigType & " Mode設定 [AM]"
        End If
    End Sub

    Private Sub rdoFM_CheckedChanged(sender As Object, e As EventArgs) Handles rdoFM.CheckedChanged
        If rdoFM.Checked Then
            Me.Text = Omni.Rig1.RigType & " Mode設定 [FM]"
        End If
    End Sub
End Class