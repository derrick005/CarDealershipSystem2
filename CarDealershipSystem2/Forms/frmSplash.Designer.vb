<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class frmSplash
    Inherits System.Windows.Forms.Form

    'Form overrides dispose to clean up the component list.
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

    'Required by the Windows Form Designer
    Private components As System.ComponentModel.IContainer

    'NOTE: The following procedure is required by the Windows Form Designer
    'It can be modified using the Windows Form Designer.  
    'Do not modify it using the code editor.
    <System.Diagnostics.DebuggerStepThrough()> _
    Private Sub InitializeComponent()
        components = New ComponentModel.Container()
        pnlTopAccent = New Panel()
        pnlBottomAccent = New Panel()
        lblTitle = New Label()
        lblSubtitle = New Label()
        picSpinner = New PictureBox()
        lblStatus = New Label()
        lblDots = New Label()
        lblCheck = New Label()
        lblWelcome = New Label()
        lblVersion = New Label()
        lblCopyright = New Label()
        tmrAnimation = New Timer(components)
        CType(picSpinner, ComponentModel.ISupportInitialize).BeginInit()
        SuspendLayout()
        ' 
        ' pnlTopAccent
        ' 
        pnlTopAccent.BackColor = Color.FromArgb(CByte(30), CByte(41), CByte(59))
        pnlTopAccent.Dock = DockStyle.Top
        pnlTopAccent.Location = New Point(0, 0)
        pnlTopAccent.Name = "pnlTopAccent"
        pnlTopAccent.Size = New Size(878, 10)
        pnlTopAccent.TabIndex = 0
        ' 
        ' pnlBottomAccent
        ' 
        pnlBottomAccent.BackColor = Color.FromArgb(CByte(217), CByte(119), CByte(6))
        pnlBottomAccent.Dock = DockStyle.Bottom
        pnlBottomAccent.Location = New Point(0, 414)
        pnlBottomAccent.Name = "pnlBottomAccent"
        pnlBottomAccent.Size = New Size(878, 10)
        pnlBottomAccent.TabIndex = 1
        ' 
        ' lblTitle
        ' 
        lblTitle.AutoSize = True
        lblTitle.Font = New Font("Segoe UI", 26F)
        lblTitle.Location = New Point(207, 38)
        lblTitle.Name = "lblTitle"
        lblTitle.Size = New Size(371, 70)
        lblTitle.TabIndex = 2
        lblTitle.Text = "APEX MOTORS"
        ' 
        ' lblSubtitle
        ' 
        lblSubtitle.AutoSize = True
        lblSubtitle.Font = New Font("Segoe UI", 11F)
        lblSubtitle.Location = New Point(207, 108)
        lblSubtitle.Name = "lblSubtitle"
        lblSubtitle.Size = New Size(412, 30)
        lblSubtitle.TabIndex = 3
        lblSubtitle.Text = "Dealership & Showroom Sales Mangement"
        ' 
        ' picSpinner
        ' 
        picSpinner.Location = New Point(207, 141)
        picSpinner.Name = "picSpinner"
        picSpinner.Size = New Size(64, 64)
        picSpinner.TabIndex = 4
        picSpinner.TabStop = False
        ' 
        ' lblStatus
        ' 
        lblStatus.AutoSize = True
        lblStatus.Font = New Font("Segoe UI", 10F)
        lblStatus.Location = New Point(208, 222)
        lblStatus.Name = "lblStatus"
        lblStatus.Size = New Size(169, 28)
        lblStatus.TabIndex = 5
        lblStatus.Text = "Initializing System"
        ' 
        ' lblDots
        ' 
        lblDots.AutoSize = True
        lblDots.Font = New Font("Segoe UI", 10F)
        lblDots.Location = New Point(208, 250)
        lblDots.Name = "lblDots"
        lblDots.Size = New Size(24, 28)
        lblDots.TabIndex = 6
        lblDots.Text = "..."
        ' 
        ' lblCheck
        ' 
        lblCheck.AutoSize = True
        lblCheck.Font = New Font("Segoe UI", 28F)
        lblCheck.ForeColor = Color.SeaGreen
        lblCheck.Location = New Point(181, 138)
        lblCheck.Name = "lblCheck"
        lblCheck.Size = New Size(109, 74)
        lblCheck.TabIndex = 7
        lblCheck.Text = "✔️"
        lblCheck.Visible = False
        ' 
        ' lblWelcome
        ' 
        lblWelcome.AutoSize = True
        lblWelcome.Font = New Font("Segoe UI", 11F)
        lblWelcome.Location = New Point(207, 270)
        lblWelcome.Name = "lblWelcome"
        lblWelcome.Size = New Size(281, 30)
        lblWelcome.TabIndex = 8
        lblWelcome.Text = "Connected! Loading Login..."
        lblWelcome.Visible = False
        ' 
        ' lblVersion
        ' 
        lblVersion.AutoSize = True
        lblVersion.Font = New Font("Segoe UI", 8F)
        lblVersion.Location = New Point(12, 381)
        lblVersion.Name = "lblVersion"
        lblVersion.Size = New Size(39, 21)
        lblVersion.TabIndex = 9
        lblVersion.Text = "v1.0"
        ' 
        ' lblCopyright
        ' 
        lblCopyright.AutoSize = True
        lblCopyright.Font = New Font("Segoe UI", 8F)
        lblCopyright.Location = New Point(714, 381)
        lblCopyright.Name = "lblCopyright"
        lblCopyright.Size = New Size(152, 21)
        lblCopyright.TabIndex = 10
        lblCopyright.Text = "○2026 Apex Motors"
        ' 
        ' tmrAnimation
        ' 
        tmrAnimation.Interval = 60
        ' 
        ' frmSplash
        ' 
        AutoScaleDimensions = New SizeF(10F, 25F)
        AutoScaleMode = AutoScaleMode.Font
        ClientSize = New Size(878, 424)
        Controls.Add(lblCopyright)
        Controls.Add(lblVersion)
        Controls.Add(lblWelcome)
        Controls.Add(lblCheck)
        Controls.Add(lblDots)
        Controls.Add(lblStatus)
        Controls.Add(picSpinner)
        Controls.Add(lblSubtitle)
        Controls.Add(lblTitle)
        Controls.Add(pnlBottomAccent)
        Controls.Add(pnlTopAccent)
        FormBorderStyle = FormBorderStyle.None
        Name = "frmSplash"
        StartPosition = FormStartPosition.CenterScreen
        Text = "frmSplash"
        CType(picSpinner, ComponentModel.ISupportInitialize).EndInit()
        ResumeLayout(False)
        PerformLayout()
    End Sub

    Friend WithEvents pnlTopAccent As Panel
    Friend WithEvents pnlBottomAccent As Panel
    Friend WithEvents lblTitle As Label
    Friend WithEvents lblSubtitle As Label
    Friend WithEvents picSpinner As PictureBox
    Friend WithEvents lblStatus As Label
    Friend WithEvents lblDots As Label
    Friend WithEvents lblCheck As Label
    Friend WithEvents lblWelcome As Label
    Friend WithEvents lblVersion As Label
    Friend WithEvents lblCopyright As Label
    Friend WithEvents tmrAnimation As Timer
End Class
