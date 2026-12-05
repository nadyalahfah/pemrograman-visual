Imports System.Diagnostics
Imports System.Drawing

Public Class Form1

    Private totalDetik As Integer = 600
    Private sisaDetik As Integer = 600
    Private sedangBerjalan As Boolean = False
    Private sisaSaatMulai As Double

    Private ReadOnly stopwatch As New Stopwatch()

    Private hotkeyMulai As Boolean
    Private hotkeyReset As Boolean
    Private formSiap As Boolean = False

    Private Sub Form1_Load(
        sender As Object,
        e As EventArgs
    ) Handles MyBase.Load

        tmrPresentasi.Interval = 1000

        formSiap = True
        ResetTimer()

        hotkeyMulai = RegisterHotKey(
            Me.Handle,
            HOTKEY_START,
            MOD_CONTROL Or MOD_ALT Or MOD_NOREPEAT,
            CUInt(Keys.S)
        )

        hotkeyReset = RegisterHotKey(
            Me.Handle,
            HOTKEY_RESET,
            MOD_CONTROL Or MOD_ALT Or MOD_NOREPEAT,
            CUInt(Keys.R)
        )

        If Not hotkeyMulai OrElse Not hotkeyReset Then

            MessageBox.Show(
                "Sebagian keyboard shortcut tidak tersedia.",
                "Peringatan",
                MessageBoxButtons.OK,
                MessageBoxIcon.Warning
            )

        End If

    End Sub

    ' Memperbarui tampilan waktu dan progress bar
    Private Sub UpdateTampilan()

        Dim waktu As TimeSpan =
            TimeSpan.FromSeconds(sisaDetik)

        lblWaktu1.Text =
            CInt(Math.Floor(waktu.TotalMinutes)).
            ToString("00") & ":" &
            waktu.Seconds.ToString("00")

        If totalDetik > 0 Then

            pbWaktu.Value = Math.Max(
                0,
                Math.Min(
                    100,
                    CInt((sisaDetik / totalDetik) * 100)
                )
            )

        Else

            pbWaktu.Value = 0

        End If

        If sisaDetik = 0 Then

            lblWaktu1.ForeColor = Color.DarkRed

        ElseIf sisaDetik <= 10 Then

            lblWaktu1.ForeColor = Color.Red

        ElseIf sisaDetik <= 60 Then

            lblWaktu1.ForeColor = Color.DarkOrange

        Else

            lblWaktu1.ForeColor = Color.DarkSlateGray

        End If

    End Sub

    ' Memulai atau melanjutkan timer
    Private Sub MulaiTimer()

        If sedangBerjalan Then Return

        If sisaDetik <= 0 Then
            ResetTimer()
        End If

        If sisaDetik <= 0 Then

            MessageBox.Show(
                "Durasi harus lebih dari 0 detik.",
                "Validasi",
                MessageBoxButtons.OK,
                MessageBoxIcon.Warning
            )

            Return

        End If

        sisaSaatMulai = sisaDetik

        stopwatch.Restart()
        tmrPresentasi.Start()

        sedangBerjalan = True

        btnMulai.Enabled = False
        btnJeda.Enabled = True

        nudMenit.Enabled = False
        nudDetik.Enabled = False

        lblStatus.Text = "Presentasi sedang berlangsung"

    End Sub

    ' Menjeda timer
    Private Sub JedaTimer()

        If Not sedangBerjalan Then Return

        HitungSisaWaktu()

        If sisaDetik = 0 Then
            WaktuHabis()
            Return
        End If

        stopwatch.Stop()
        tmrPresentasi.Stop()

        sedangBerjalan = False

        btnMulai.Enabled = True
        btnMulai.Text = "Lanjutkan"

        btnJeda.Enabled = False

        lblStatus.Text = "Timer dijeda"

    End Sub

    ' Mengembalikan timer ke durasi awal
    Private Sub ResetTimer()

        stopwatch.Reset()
        tmrPresentasi.Stop()

        sedangBerjalan = False

        totalDetik =
            CInt(nudMenit.Value) * 60 +
            CInt(nudDetik.Value)

        sisaDetik = totalDetik

        btnMulai.Enabled = True
        btnMulai.Text = "Mulai"

        btnJeda.Enabled = False

        nudMenit.Enabled = True
        nudDetik.Enabled = True

        lblStatus.Text = "Timer siap dijalankan"

        UpdateTampilan()

    End Sub

    ' Menghitung sisa waktu
    Private Sub HitungSisaWaktu()

        sisaDetik = Math.Max(
            0,
            CInt(Math.Ceiling(
                sisaSaatMulai -
                stopwatch.Elapsed.TotalSeconds
            ))
        )

        UpdateTampilan()

    End Sub

    ' Menangani ketika waktu habis
    Private Sub WaktuHabis()

        stopwatch.Stop()
        tmrPresentasi.Stop()

        sedangBerjalan = False

        lblStatus.Text = "Waktu presentasi habis!"

        btnMulai.Enabled = True
        btnMulai.Text = "Mulai"

        btnJeda.Enabled = False

        nudMenit.Enabled = True
        nudDetik.Enabled = True

        System.Media.SystemSounds.Exclamation.Play()

        MessageBox.Show(
            "Waktu presentasi telah habis.",
            "Presentation Timer",
            MessageBoxButtons.OK,
            MessageBoxIcon.Information
        )

    End Sub

    ' Event timer setiap satu detik
    Private Sub tmrPresentasi_Tick(
        sender As Object,
        e As EventArgs
    ) Handles tmrPresentasi.Tick

        HitungSisaWaktu()

        If sisaDetik = 0 Then
            WaktuHabis()
        End If

    End Sub

    ' Tombol mulai
    Private Sub btnMulai_Click(
        sender As Object,
        e As EventArgs
    ) Handles btnMulai.Click

        MulaiTimer()

    End Sub

    ' Tombol jeda
    Private Sub btnJeda_Click(
        sender As Object,
        e As EventArgs
    ) Handles btnJeda.Click

        JedaTimer()

    End Sub

    ' Tombol reset
    Private Sub btnReset_Click(
        sender As Object,
        e As EventArgs
    ) Handles btnReset.Click

        ResetTimer()

    End Sub

    ' Perubahan durasi menit dan detik
    Private Sub Durasi_ValueChanged(
        sender As Object,
        e As EventArgs
    ) Handles nudMenit.ValueChanged,
              nudDetik.ValueChanged

        If Not formSiap Then Return

        If Not sedangBerjalan Then
            ResetTimer()
        End If

    End Sub

    ' Always on Top
    Private Sub chkTopMost_CheckedChanged(
        sender As Object,
        e As EventArgs
    ) Handles chkTopMost.CheckedChanged

        Me.TopMost = chkTopMost.Checked

    End Sub

    ' Menangani keyboard shortcut Windows API
    Protected Overrides Sub WndProc(
        ByRef m As Message
    )

        If m.Msg = WM_HOTKEY Then

            Select Case m.WParam.ToInt32()

                Case HOTKEY_START

                    If sedangBerjalan Then
                        JedaTimer()
                    Else
                        MulaiTimer()
                    End If

                Case HOTKEY_RESET

                    ResetTimer()

            End Select

        End If

        MyBase.WndProc(m)

    End Sub

    ' Tombol keluar
    Private Sub btnKeluar_Click(
        sender As Object,
        e As EventArgs
    ) Handles btnKeluar.Click

        If MessageBox.Show(
            "Apakah Anda ingin keluar?",
            "Konfirmasi",
            MessageBoxButtons.YesNo,
            MessageBoxIcon.Question
        ) = DialogResult.Yes Then

            Me.Close()

        End If

    End Sub

    ' Membersihkan timer dan hotkey ketika form ditutup
    Private Sub Form1_FormClosing(
        sender As Object,
        e As FormClosingEventArgs
    ) Handles MyBase.FormClosing

        tmrPresentasi.Stop()
        stopwatch.Stop()

        If hotkeyMulai Then

            UnregisterHotKey(
                Me.Handle,
                HOTKEY_START
            )

        End If

        If hotkeyReset Then

            UnregisterHotKey(
                Me.Handle,
                HOTKEY_RESET
            )

        End If

    End Sub

End Class