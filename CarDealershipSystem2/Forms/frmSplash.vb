Imports System.Diagnostics
Imports System.Drawing
Imports System.Drawing.Drawing2D
Imports System.Threading.Tasks
Imports CarDealershipSystem2.Data
Imports Microsoft.Data.SqlClient

Public Class frmSplash
    Private dots As Integer = 0
    Private spinnerAngle As Single = 0

    Private Sub frmSplash_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Me.DoubleBuffered = True
        Me.KeyPreview = True
        tmrAnimation.Start()
    End Sub

    Private Async Sub frmSplash_Shown(sender As Object, e As EventArgs) Handles Me.Shown
        Await TestDatabaseConnectionAsync()
    End Sub

    Private Sub tmrAnimation_Tick(sender As Object, e As EventArgs) Handles tmrAnimation.Tick
        dots = (dots + 1) Mod 4
        lblDots.Text = New String("."c, dots)
        spinnerAngle = (spinnerAngle + 6) Mod 360
        picSpinner.Invalidate()
    End Sub

    Private Sub picSpinner_Paint(sender As Object, e As PaintEventArgs) Handles picSpinner.Paint
        Dim g As Graphics = e.Graphics
        g.SmoothingMode = SmoothingMode.AntiAlias
        Dim rect As New Rectangle(10, 10, picSpinner.Width - 20, picSpinner.Height - 20)
        Using trackPen As New Pen(Color.FromArgb(40, 0, 0, 0), 6)
            trackPen.StartCap = LineCap.Round
            trackPen.EndCap = LineCap.Round
            g.DrawEllipse(trackPen, rect)
        End Using
        Using navyPen As New Pen(ColorTranslator.FromHtml("#1E293B"), 6)
            navyPen.StartCap = LineCap.Round
            navyPen.EndCap = LineCap.Round
            g.DrawArc(navyPen, rect, spinnerAngle, 100)
        End Using
        Using goldPen As New Pen(ColorTranslator.FromHtml("#D97706"), 6)
            goldPen.StartCap = LineCap.Round
            goldPen.EndCap = LineCap.Round
            g.DrawArc(goldPen, rect, spinnerAngle + 180, 45)
        End Using
    End Sub

    Private Async Function TestDatabaseConnectionAsync() As Task
        Dim sw As Stopwatch = Stopwatch.StartNew()
        Try
            lblStatus.Text = "Initializing System"
            lblStatus.Visible = True
            lblDots.Visible = True
            lblCheck.Visible = False
            lblWelcome.Visible = False
            picSpinner.Visible = True
            Await Task.Delay(600)
            lblStatus.Text = "Connecting to Database"
            Await Task.Delay(400)
            Using connection As SqlConnection = DatabaseHelper.GetConnection()
                Await connection.OpenAsync()
            End Using
            Dim minimumTime As Integer = 2500
            Dim remainingTime As Integer = minimumTime - CInt(sw.ElapsedMilliseconds)
            If remainingTime > 0 Then
                Await Task.Delay(remainingTime)
            End If
            tmrAnimation.Stop()
            lblDots.Visible = False
            lblStatus.Visible = False
            picSpinner.Visible = False
            lblCheck.Visible = True
            lblWelcome.Visible = True
            Await Task.Delay(1200)
            Me.Hide()
            Dim loginForm As New frmLogin()
            AddHandler loginForm.FormClosed, Sub(s, args) Me.Close()
            loginForm.Show()
        Catch ex As Exception
            tmrAnimation.Stop()
            picSpinner.Visible = False
            lblCheck.Visible = False
            lblWelcome.Visible = False
            lblDots.Visible = False
            lblStatus.Visible = True
            lblStatus.Text = "Connection Failed"
            MessageBox.Show(
              $"Failed to connect to the database.{Environment.NewLine}{Environment.NewLine}" &
              $"Error: {ex.Message}",
              "Connection Error",
              MessageBoxButtons.OK,
              MessageBoxIcon.Error)
            Application.Exit()
        End Try
    End Function

    Private Sub frmSplash_KeyDown(sender As Object, e As KeyEventArgs) Handles Me.KeyDown
        If e.KeyCode = Keys.Escape Then
            Application.Exit()
        End If
    End Sub
End Class