<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class frmMain
    Inherits System.Windows.Forms.Form

    'Form overrides dispose to clean up the component list.
    <System.Diagnostics.DebuggerNonUserCode()>
    Protected Overrides Sub Dispose(disposing As Boolean)
        Try
            If disposing AndAlso components IsNot Nothing Then
                components.Dispose()
            End If
        Finally
            MyBase.Dispose(disposing)
        End Try
    End Sub

    'Required by the Windows Form Designer
    Private components As System.ComponentModel.IContainer

    'NOTE: The following procedure is required by the Windows Form Designer
    'It can be modified using the Windows Form Designer.
    'Do not modify it using the code editor.
    <System.Diagnostics.DebuggerStepThrough()>
    Private Sub InitializeComponent()
        components = New ComponentModel.Container()
        txtFileName = New TextBox()
        lblTitle = New Label()
        Label1 = New Label()
        btnStart = New Button()
        btnExit = New Button()
        lstMessage = New ListBox()
        btnOpenFile = New Button()
        Label2 = New Label()
        Label3 = New Label()
        txtQslMark = New TextBox()
        btnExplorer = New Button()
        ToolTip1 = New ToolTip(components)
        SuspendLayout()
        ' 
        ' txtFileName
        ' 
        txtFileName.Location = New Point(144, 66)
        txtFileName.Margin = New Padding(3, 2, 3, 2)
        txtFileName.Name = "txtFileName"
        txtFileName.ScrollBars = ScrollBars.Both
        txtFileName.Size = New Size(472, 23)
        txtFileName.TabIndex = 0
        ToolTip1.SetToolTip(txtFileName, "入力ファイル名を指定します。")
        ' 
        ' lblTitle
        ' 
        lblTitle.AutoSize = True
        lblTitle.Font = New Font("メイリオ", 12F, FontStyle.Regular, GraphicsUnit.Point, CByte(128))
        lblTitle.Location = New Point(21, 20)
        lblTitle.Name = "lblTitle"
        lblTitle.Size = New Size(521, 24)
        lblTitle.TabIndex = 1
        lblTitle.Text = "HamLogのCSVファイルをJARL全世界10,000局アワード用に変換する"
        ' 
        ' Label1
        ' 
        Label1.AutoSize = True
        Label1.Font = New Font("メイリオ", 9F, FontStyle.Regular, GraphicsUnit.Point, CByte(128))
        Label1.Location = New Point(33, 69)
        Label1.Name = "Label1"
        Label1.Size = New Size(96, 18)
        Label1.TabIndex = 2
        Label1.Text = "入力ファイル ："
        ' 
        ' btnStart
        ' 
        btnStart.Location = New Point(571, 121)
        btnStart.Margin = New Padding(3, 2, 3, 2)
        btnStart.Name = "btnStart"
        btnStart.Size = New Size(95, 41)
        btnStart.TabIndex = 3
        btnStart.Text = "変換開始"
        ToolTip1.SetToolTip(btnStart, "データの変換処理を開始する。")
        btnStart.UseVisualStyleBackColor = True
        ' 
        ' btnExit
        ' 
        btnExit.Location = New Point(571, 166)
        btnExit.Margin = New Padding(3, 2, 3, 2)
        btnExit.Name = "btnExit"
        btnExit.Size = New Size(95, 41)
        btnExit.TabIndex = 4
        btnExit.Text = "終了"
        ToolTip1.SetToolTip(btnExit, "プログラムを終了する。")
        btnExit.UseVisualStyleBackColor = True
        ' 
        ' lstMessage
        ' 
        lstMessage.FormattingEnabled = True
        lstMessage.IntegralHeight = False
        lstMessage.Location = New Point(21, 115)
        lstMessage.Margin = New Padding(3, 2, 3, 2)
        lstMessage.Name = "lstMessage"
        lstMessage.ScrollAlwaysVisible = True
        lstMessage.SelectionMode = SelectionMode.None
        lstMessage.Size = New Size(533, 94)
        lstMessage.TabIndex = 2
        lstMessage.TabStop = False
        ' 
        ' btnOpenFile
        ' 
        btnOpenFile.Location = New Point(627, 66)
        btnOpenFile.Margin = New Padding(3, 2, 3, 2)
        btnOpenFile.Name = "btnOpenFile"
        btnOpenFile.Size = New Size(39, 20)
        btnOpenFile.TabIndex = 1
        btnOpenFile.Text = "・・・"
        ToolTip1.SetToolTip(btnOpenFile, "ファイルを開くダイアログを表示する。")
        btnOpenFile.UseVisualStyleBackColor = True
        ' 
        ' Label2
        ' 
        Label2.AutoSize = True
        Label2.ForeColor = SystemColors.Highlight
        Label2.Location = New Point(546, -2)
        Label2.Name = "Label2"
        Label2.Size = New Size(119, 15)
        Label2.TabIndex = 6
        Label2.Text = "Studio Zaigo(JA7FKF)"
        ' 
        ' Label3
        ' 
        Label3.AutoSize = True
        Label3.Font = New Font("メイリオ", 9F, FontStyle.Regular, GraphicsUnit.Point, CByte(128))
        Label3.Location = New Point(21, 93)
        Label3.Name = "Label3"
        Label3.Size = New Size(108, 18)
        Label3.TabIndex = 0
        Label3.Text = "QSL受領マーク ："
        ' 
        ' txtQslMark
        ' 
        txtQslMark.Location = New Point(144, 90)
        txtQslMark.Margin = New Padding(3, 2, 3, 2)
        txtQslMark.Name = "txtQslMark"
        txtQslMark.Size = New Size(92, 23)
        txtQslMark.TabIndex = 2
        txtQslMark.Text = "*,L,E"
        ToolTip1.SetToolTip(txtQslMark, "QSL受領のマークをカンマ区切りで指定する。")
        ' 
        ' btnExplorer
        ' 
        btnExplorer.Image = My.Resources.Resources.icons_フォルダーを開く_48
        btnExplorer.Location = New Point(627, 90)
        btnExplorer.Margin = New Padding(3, 2, 3, 2)
        btnExplorer.Name = "btnExplorer"
        btnExplorer.Size = New Size(39, 26)
        btnExplorer.TabIndex = 7
        ToolTip1.SetToolTip(btnExplorer, "ファイルを出力したフォルダーを表示する。")
        btnExplorer.UseVisualStyleBackColor = True
        ' 
        ' frmMain
        ' 
        AutoScaleDimensions = New SizeF(7F, 15F)
        AutoScaleMode = AutoScaleMode.Font
        ClientSize = New Size(677, 218)
        Controls.Add(btnExplorer)
        Controls.Add(Label3)
        Controls.Add(txtQslMark)
        Controls.Add(Label2)
        Controls.Add(btnOpenFile)
        Controls.Add(lstMessage)
        Controls.Add(btnExit)
        Controls.Add(btnStart)
        Controls.Add(Label1)
        Controls.Add(lblTitle)
        Controls.Add(txtFileName)
        FormBorderStyle = FormBorderStyle.Fixed3D
        Margin = New Padding(3, 2, 3, 2)
        MaximizeBox = False
        MinimizeBox = False
        Name = "frmMain"
        StartPosition = FormStartPosition.CenterScreen
        Text = "HL_WW10k"
        ResumeLayout(False)
        PerformLayout()
    End Sub

    Friend WithEvents txtFileName As TextBox
    Friend WithEvents lblTitle As Label
    Friend WithEvents Label1 As Label
    Friend WithEvents btnStart As Button
    Friend WithEvents btnExit As Button
    Friend WithEvents lstMessage As ListBox
    Friend WithEvents btnOpenFile As Button
    Friend WithEvents Label2 As Label
    Friend WithEvents Label3 As Label
    Friend WithEvents txtQslMark As TextBox
    Friend WithEvents btnExplorer As Button
    Friend WithEvents ToolTip1 As ToolTip

End Class
