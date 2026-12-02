<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class frmSplash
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
        lblTitle = New Label()
        lblSubtitle = New Label()
        picLogo = New PictureBox()
        lblStatus = New Label()
        progressBar1 = New ProgressBar()
        tmrSplash = New Timer(components)
        CType(picLogo, ComponentModel.ISupportInitialize).BeginInit()
        SuspendLayout()
        ' 
        ' lblTitle
        ' 
        lblTitle.AutoSize = True
        lblTitle.Location = New Point(103, 16)
        lblTitle.Name = "lblTitle"
        lblTitle.Size = New Size(154, 15)
        lblTitle.TabIndex = 0
        lblTitle.Text = "GROUP 4 BANKING SYSTEM"
        ' 
        ' lblSubtitle
        ' 
        lblSubtitle.AutoSize = True
        lblSubtitle.Location = New Point(101, 58)
        lblSubtitle.Name = "lblSubtitle"
        lblSubtitle.Size = New Size(227, 15)
        lblSubtitle.TabIndex = 1
        lblSubtitle.Text = "Banking and Mobile Money Management"
        ' 
        ' picLogo
        ' 
        picLogo.Location = New Point(252, 116)
        picLogo.Name = "picLogo"
        picLogo.Size = New Size(100, 50)
        picLogo.TabIndex = 2
        picLogo.TabStop = False
        ' 
        ' lblStatus
        ' 
        lblStatus.AutoSize = True
        lblStatus.Location = New Point(260, 184)
        lblStatus.Name = "lblStatus"
        lblStatus.Size = New Size(132, 15)
        lblStatus.TabIndex = 3
        lblStatus.Text = "Initializing application..."
        ' 
        ' progressBar1
        ' 
        progressBar1.Location = New Point(260, 212)
        progressBar1.Name = "progressBar1"
        progressBar1.Size = New Size(100, 23)
        progressBar1.TabIndex = 4
        ' 
        ' tmrSplash
        ' 
        tmrSplash.Enabled = True
        ' 
        ' frmSplash
        ' 
        AutoScaleDimensions = New SizeF(7F, 15F)
        AutoScaleMode = AutoScaleMode.Font
        ClientSize = New Size(784, 411)
        Controls.Add(progressBar1)
        Controls.Add(lblStatus)
        Controls.Add(picLogo)
        Controls.Add(lblSubtitle)
        Controls.Add(lblTitle)
        FormBorderStyle = FormBorderStyle.FixedSingle
        MaximizeBox = False
        MinimizeBox = False
        Name = "frmSplash"
        StartPosition = FormStartPosition.CenterScreen
        Text = "Group 4 Banking System"
        CType(picLogo, ComponentModel.ISupportInitialize).EndInit()
        ResumeLayout(False)
        PerformLayout()
    End Sub

    Friend WithEvents lblTitle As Label
    Friend WithEvents lblSubtitle As Label
    Friend WithEvents picLogo As PictureBox
    Friend WithEvents lblStatus As Label
    Friend WithEvents progressBar1 As ProgressBar
    Friend WithEvents tmrSplash As Timer

End Class
