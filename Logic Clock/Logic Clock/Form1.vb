Public Class Form1

    ' ===== HORLOGE =====
    ' (aucune variable nécessaire)

    ' ===== CHRONOMETRE =====
    Private chronoStart As DateTime
    Private chronoElapsed As TimeSpan = TimeSpan.Zero
    Private chronoRunning As Boolean = False

    Private Sub Form1_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        ClockTimer.Interval = 10 ' 10 ms (horloge + chrono)
        ClockTimer.Start()

        ChronoLb.Text = "00:00:00.000"
    End Sub

    ' ===== TIMER UNIQUE =====
    Private Sub ClockTimer_Tick(sender As Object, e As EventArgs) Handles ClockTimer.Tick

        ' ---- HORLOGE ----
        Clocklb.Text = DateTime.Now.ToString("yyyy/MM/dd     HH:mm:ss:fff")

        ' ---- CHRONOMETRE ----
        If chronoRunning Then
            chronoElapsed = DateTime.Now - chronoStart
            ChronoLb.Text = chronoElapsed.ToString("hh\:mm\:ss\.fff")
        End If

    End Sub

    ' ===== BOUTONS =====
    Private Sub StartBtn_Click(sender As Object, e As EventArgs) Handles StartBtn.Click
        chronoStart = DateTime.Now - chronoElapsed ' reprise après stop
        chronoRunning = True
    End Sub

    Private Sub StopBtn_Click(sender As Object, e As EventArgs) Handles StopBtn.Click
        chronoRunning = False
    End Sub

    ' (OPTIONNEL)
    Private Sub ResetBtn_Click(sender As Object, e As EventArgs) Handles ResetBtn.Click
        chronoRunning = False
        chronoElapsed = TimeSpan.Zero
        ChronoLb.Text = "00:00:00.000"
    End Sub

End Class
