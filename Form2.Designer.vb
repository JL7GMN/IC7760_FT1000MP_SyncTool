<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class Form2
    Inherits System.Windows.Forms.Form

    'フォームがコンポーネントの一覧をクリーンアップするために dispose をオーバーライドします。
    <System.Diagnostics.DebuggerNonUserCode()> _
    Protected Overrides Sub Dispose(ByVal disposing As Boolean)
        Try
            If disposing AndAlso components IsNot Nothing Then
                components.Dispose()
            End If
        Finally
            MyBase.Dispose(disposing)
        End Try
    End Sub

    'Windows フォーム デザイナーで必要です。
    Private components As System.ComponentModel.IContainer

    'メモ: 以下のプロシージャは Windows フォーム デザイナーで必要です。
    'Windows フォーム デザイナーを使用して変更できます。  
    'コード エディターを使って変更しないでください。
    <System.Diagnostics.DebuggerStepThrough()> _
    Private Sub InitializeComponent()
        grpMode = New GroupBox()
        rdoCW_R = New RadioButton()
        rdoFM = New RadioButton()
        rdoAM = New RadioButton()
        rdoCW = New RadioButton()
        rdoUSB = New RadioButton()
        rdoLSB = New RadioButton()
        grpMenu = New GroupBox()
        btnBack = New Button()
        btnModeSet = New Button()
        grpMode.SuspendLayout()
        grpMenu.SuspendLayout()
        SuspendLayout()
        ' 
        ' grpMode
        ' 
        grpMode.Controls.Add(rdoCW_R)
        grpMode.Controls.Add(rdoFM)
        grpMode.Controls.Add(rdoAM)
        grpMode.Controls.Add(rdoCW)
        grpMode.Controls.Add(rdoUSB)
        grpMode.Controls.Add(rdoLSB)
        grpMode.Font = New Font("Yu Gothic UI", 11.25F, FontStyle.Bold, GraphicsUnit.Point, CByte(128))
        grpMode.Location = New Point(9, 11)
        grpMode.Name = "grpMode"
        grpMode.Size = New Size(118, 195)
        grpMode.TabIndex = 0
        grpMode.TabStop = False
        grpMode.Text = "Mode"
        ' 
        ' rdoCW_R
        ' 
        rdoCW_R.AutoSize = True
        rdoCW_R.Location = New Point(6, 103)
        rdoCW_R.Name = "rdoCW_R"
        rdoCW_R.Size = New Size(110, 24)
        rdoCW_R.TabIndex = 5
        rdoCW_R.TabStop = True
        rdoCW_R.Text = "CW-R  (USB)"
        rdoCW_R.UseVisualStyleBackColor = True
        ' 
        ' rdoFM
        ' 
        rdoFM.AutoSize = True
        rdoFM.Location = New Point(6, 161)
        rdoFM.Name = "rdoFM"
        rdoFM.Size = New Size(49, 24)
        rdoFM.TabIndex = 4
        rdoFM.TabStop = True
        rdoFM.Text = "FM"
        rdoFM.UseVisualStyleBackColor = True
        ' 
        ' rdoAM
        ' 
        rdoAM.AutoSize = True
        rdoAM.Location = New Point(6, 132)
        rdoAM.Name = "rdoAM"
        rdoAM.Size = New Size(51, 24)
        rdoAM.TabIndex = 3
        rdoAM.TabStop = True
        rdoAM.Text = "AM"
        rdoAM.UseVisualStyleBackColor = True
        ' 
        ' rdoCW
        ' 
        rdoCW.AutoSize = True
        rdoCW.Location = New Point(6, 74)
        rdoCW.Name = "rdoCW"
        rdoCW.Size = New Size(104, 24)
        rdoCW.TabIndex = 2
        rdoCW.TabStop = True
        rdoCW.Text = "CW     (LSB)"
        rdoCW.UseVisualStyleBackColor = True
        ' 
        ' rdoUSB
        ' 
        rdoUSB.AutoSize = True
        rdoUSB.Location = New Point(6, 45)
        rdoUSB.Name = "rdoUSB"
        rdoUSB.Size = New Size(55, 24)
        rdoUSB.TabIndex = 1
        rdoUSB.TabStop = True
        rdoUSB.Text = "USB"
        rdoUSB.UseVisualStyleBackColor = True
        ' 
        ' rdoLSB
        ' 
        rdoLSB.AutoSize = True
        rdoLSB.Location = New Point(6, 16)
        rdoLSB.Name = "rdoLSB"
        rdoLSB.Size = New Size(51, 24)
        rdoLSB.TabIndex = 0
        rdoLSB.TabStop = True
        rdoLSB.Text = "LSB"
        rdoLSB.UseVisualStyleBackColor = True
        ' 
        ' grpMenu
        ' 
        grpMenu.Controls.Add(btnBack)
        grpMenu.Controls.Add(btnModeSet)
        grpMenu.Font = New Font("Yu Gothic UI", 11.25F, FontStyle.Bold, GraphicsUnit.Point, CByte(128))
        grpMenu.Location = New Point(136, 9)
        grpMenu.Name = "grpMenu"
        grpMenu.Size = New Size(120, 198)
        grpMenu.TabIndex = 1
        grpMenu.TabStop = False
        grpMenu.Text = "Menu"
        ' 
        ' btnBack
        ' 
        btnBack.BackColor = Color.FromArgb(CByte(255), CByte(192), CByte(255))
        btnBack.Location = New Point(10, 134)
        btnBack.Name = "btnBack"
        btnBack.Size = New Size(98, 49)
        btnBack.TabIndex = 1
        btnBack.Text = "戻る"
        btnBack.UseVisualStyleBackColor = False
        ' 
        ' btnModeSet
        ' 
        btnModeSet.BackColor = Color.FromArgb(CByte(192), CByte(255), CByte(255))
        btnModeSet.Location = New Point(10, 20)
        btnModeSet.Name = "btnModeSet"
        btnModeSet.Size = New Size(98, 50)
        btnModeSet.TabIndex = 0
        btnModeSet.Text = "Mode SET"
        btnModeSet.UseVisualStyleBackColor = False
        ' 
        ' Form2
        ' 
        AutoScaleDimensions = New SizeF(8F, 19F)
        AutoScaleMode = AutoScaleMode.Font
        ClientSize = New Size(262, 212)
        Controls.Add(grpMenu)
        Controls.Add(grpMode)
        MaximizeBox = False
        MinimizeBox = False
        Name = "Form2"
        Text = "OmniRig1モード設定"
        grpMode.ResumeLayout(False)
        grpMode.PerformLayout()
        grpMenu.ResumeLayout(False)
        ResumeLayout(False)
    End Sub

    Friend WithEvents grpMode As GroupBox
    Friend WithEvents rdoFM As RadioButton
    Friend WithEvents rdoAM As RadioButton
    Friend WithEvents rdoCW As RadioButton
    Friend WithEvents rdoUSB As RadioButton
    Friend WithEvents rdoLSB As RadioButton
    Friend WithEvents grpMenu As GroupBox
    Friend WithEvents btnBack As Button
    Friend WithEvents btnModeSet As Button
    Friend WithEvents rdoCW_R As RadioButton
End Class
