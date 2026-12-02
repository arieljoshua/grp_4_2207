
Public Class frmSplash

    Private Sub frmSplash_Load(sender As Object, e As EventArgs) Handles MyBase.Load

        progressBar1.Minimum = 0
        progressBar1.Maximum = 100
        progressBar1.Value = 0

        lblStatus.Text = "Initializing application..."

        tmrSplash.Interval = 100
        tmrSplash.Start()

    End Sub

    Private Sub tmrSplash_Tick(sender As Object, e As EventArgs) Handles tmrSplash.Tick

        If progressBar1.Value < 100 Then

            progressBar1.Value += 5
            lblStatus.Text = "Loading... " & progressBar1.Value & "%"

        Else

            tmrSplash.Stop()
            CheckDatabaseConnection()

        End If

    End Sub

    Private Sub CheckDatabaseConnection()

        Dim errorMessage As String = ""

        If DatabaseConnection.TestConnection(errorMessage) Then

            lblStatus.Text = "✓ Database Connected Successfully!"

        Else

            lblStatus.Text = "⚠ Database connection failed!"

            MessageBox.Show("Unable to connect to the database." &
                            Environment.NewLine & errorMessage,
                            "Database Warning",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Warning)

        End If

    End Sub

End Class
