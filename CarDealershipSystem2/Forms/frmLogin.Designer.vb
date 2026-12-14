<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class frmLogin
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
        pnlTopAccent = New Panel()
        lblHeading = New Label()
        lblInstruction = New Label()
        lblUsername = New Label()
        lblPassword = New Label()
        lblError = New Label()
        txtUsername = New TextBox()
        txtPassword = New TextBox()
        btnLogin = New Button()
        SuspendLayout()
        ' 
        ' pnlTopAccent
        ' 
        pnlTopAccent.BackColor = Color.FromArgb(CByte(30), CByte(41), CByte(59))
        pnlTopAccent.Dock = DockStyle.Top
        pnlTopAccent.Location = New Point(0, 0)
        pnlTopAccent.Name = "pnlTopAccent"
        pnlTopAccent.Size = New Size(800, 8)
        pnlTopAccent.TabIndex = 0
        ' 
        ' lblHeading
        ' 
        lblHeading.AutoSize = True
        lblHeading.Font = New Font("Segoe UI", 18F)
        lblHeading.Location = New Point(175, 20)
        lblHeading.Name = "lblHeading"
        lblHeading.Size = New Size(188, 48)
        lblHeading.TabIndex = 1
        lblHeading.Text = "Staff Login"
        ' 
        ' lblInstruction
        ' 
        lblInstruction.AutoSize = True
        lblInstruction.Location = New Point(188, 86)
        lblInstruction.Name = "lblInstruction"
        lblInstruction.Size = New Size(277, 25)
        lblInstruction.TabIndex = 2
        lblInstruction.Text = "Enter your credentials to continue"
        ' 
        ' lblUsername
        ' 
        lblUsername.AutoSize = True
        lblUsername.Location = New Point(188, 140)
        lblUsername.Name = "lblUsername"
        lblUsername.Size = New Size(91, 25)
        lblUsername.TabIndex = 3
        lblUsername.Text = "Username"
        ' 
        ' lblPassword
        ' 
        lblPassword.AutoSize = True
        lblPassword.Location = New Point(189, 218)
        lblPassword.Name = "lblPassword"
        lblPassword.Size = New Size(87, 25)
        lblPassword.TabIndex = 4
        lblPassword.Text = "Password"
        ' 
        ' lblError
        ' 
        lblError.AutoSize = True
        lblError.ForeColor = Color.Crimson
        lblError.Location = New Point(188, 349)
        lblError.Name = "lblError"
        lblError.Size = New Size(0, 25)
        lblError.TabIndex = 5
        lblError.Visible = False
        ' 
        ' txtUsername
        ' 
        txtUsername.Location = New Point(193, 177)
        txtUsername.Name = "txtUsername"
        txtUsername.Size = New Size(150, 31)
        txtUsername.TabIndex = 6
        ' 
        ' txtPassword
        ' 
        txtPassword.Location = New Point(194, 259)
        txtPassword.Name = "txtPassword"
        txtPassword.Size = New Size(150, 31)
        txtPassword.TabIndex = 7
        txtPassword.UseSystemPasswordChar = True
        ' 
        ' btnLogin
        ' 
        btnLogin.BackColor = Color.FromArgb(CByte(30), CByte(41), CByte(59))
        btnLogin.FlatStyle = FlatStyle.Flat
        btnLogin.ForeColor = Color.White
        btnLogin.Location = New Point(195, 314)
        btnLogin.Name = "btnLogin"
        btnLogin.Size = New Size(112, 38)
        btnLogin.TabIndex = 8
        btnLogin.Text = "Log In"
        btnLogin.UseVisualStyleBackColor = False
        ' 
        ' frmLogin
        ' 
        AutoScaleDimensions = New SizeF(10F, 25F)
        AutoScaleMode = AutoScaleMode.Font
        ClientSize = New Size(800, 450)
        Controls.Add(btnLogin)
        Controls.Add(txtPassword)
        Controls.Add(txtUsername)
        Controls.Add(lblError)
        Controls.Add(lblPassword)
        Controls.Add(lblUsername)
        Controls.Add(lblInstruction)
        Controls.Add(lblHeading)
        Controls.Add(pnlTopAccent)
        FormBorderStyle = FormBorderStyle.FixedSingle
        MaximizeBox = False
        Name = "frmLogin"
        StartPosition = FormStartPosition.CenterScreen
        Text = "Apex Motors - Login"
        ResumeLayout(False)
        PerformLayout()
    End Sub

    Friend WithEvents pnlTopAccent As Panel
    Friend WithEvents lblHeading As Label
    Friend WithEvents lblInstruction As Label
    Friend WithEvents lblUsername As Label
    Friend WithEvents lblPassword As Label
    Friend WithEvents lblError As Label
    Friend WithEvents txtUsername As TextBox
    Friend WithEvents txtPassword As TextBox
    Friend WithEvents btnLogin As Button
End Class
