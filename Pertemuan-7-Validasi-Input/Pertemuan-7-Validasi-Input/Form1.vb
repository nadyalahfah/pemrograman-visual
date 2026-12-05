
Imports System.Text.RegularExpressions
Imports System.ComponentModel
Public Class Form1

    Private Sub Form1_Load(
        sender As Object,
        e As EventArgs
    ) Handles MyBase.Load

        cmbProdi.Items.AddRange(New String() {
            "D3 Teknik Informatika",
            "D3 Statistika",
            "D3 Akuntansi",
            "D3 Perpustakaan",
            "Lainnya"
        })

        cmbProdi.SelectedIndex = -1
    End Sub

    Private Function ValidasiInput() As Boolean

        epValidasi.Clear()

        Dim valid As Boolean = True
        Dim usia As Integer

        ' Validasi NIM
        If Not Regex.IsMatch(txtNIM.Text.Trim(),
                             "^[0-9]{9}$") Then

            epValidasi.SetError(txtNIM,
                "NIM harus terdiri dari 9 angka.")

            valid = False

        End If

        ' Validasi nama
        If String.IsNullOrWhiteSpace(txtNama.Text) Then

            epValidasi.SetError(txtNama,
                "Nama lengkap wajib diisi.")

            valid = False

        End If

        ' Validasi email
        If Not Regex.IsMatch(txtEmail.Text.Trim(),
            "^[^@\s]+@[^@\s]+\.[^@\s]+$") Then

            epValidasi.SetError(txtEmail,
                "Format email tidak valid.")

            valid = False

        End If

        ' Validasi nomor telepon
        If Not Regex.IsMatch(txtTelepon.Text.Trim(),
                             "^08[0-9]{8,11}$") Then

            epValidasi.SetError(txtTelepon,
                "Nomor telepon tidak valid.")

            valid = False

        End If

        ' Validasi usia
        If Not Integer.TryParse(txtUsia.Text, usia) _
            OrElse usia < 16 OrElse usia > 65 Then

            epValidasi.SetError(txtUsia,
                "Usia harus antara 16 dan 65 tahun.")

            valid = False

        End If

        ' Validasi program studi
        If cmbProdi.SelectedIndex = -1 Then

            epValidasi.SetError(cmbProdi,
                "Program studi wajib dipilih.")

            valid = False

        End If

        ' Validasi jenis kelamin
        If Not rbLaki.Checked AndAlso
           Not rbPerempuan.Checked Then

            epValidasi.SetError(rbPerempuan,
                "Pilih jenis kelamin.")

            valid = False

        End If

        ' Validasi alamat
        If String.IsNullOrWhiteSpace(txtAlamat.Text) Then

            epValidasi.SetError(txtAlamat,
                "Alamat wajib diisi.")

            valid = False

        End If

        ' Validasi persetujuan
        If Not chkPersetujuan.Checked Then

            epValidasi.SetError(chkPersetujuan,
                "Persetujuan wajib dicentang.")

            valid = False

        End If

        Return valid
    End Function
    Private Sub txtEmail_Validating(
        sender As Object,
        e As CancelEventArgs
    ) Handles txtEmail.Validating

        If Not Regex.IsMatch(txtEmail.Text.Trim(),
            "^[^@\s]+@[^@\s]+\.[^@\s]+$") Then

            epValidasi.SetError(txtEmail,
                "Masukkan email yang valid.")

            e.Cancel = True

        Else

            epValidasi.SetError(txtEmail, "")

        End If
    End Sub
    Private Sub btnDaftar_Click(
        sender As Object,
        e As EventArgs
    ) Handles btnDaftar.Click

        Try

            If Not ValidasiInput() Then

                lblStatus.Text =
                    "Pendaftaran gagal. Periksa kembali data."

                lblStatus.ForeColor = Color.DarkRed

                MessageBox.Show(
                    "Terdapat data yang belum valid.",
                    "Validasi",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                )

                Return

            End If

            lblStatus.Text =
                "Pendaftaran berhasil atas nama " &
                txtNama.Text.Trim() & "."

            lblStatus.ForeColor = Color.DarkGreen

            MessageBox.Show(
                "Data mahasiswa berhasil divalidasi.",
                "Berhasil",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information
            )

        Catch ex As Exception

            lblStatus.Text = "Terjadi kesalahan."

            lblStatus.ForeColor = Color.DarkRed

            MessageBox.Show(
                ex.Message,
                "Kesalahan",
                MessageBoxButtons.OK,
                MessageBoxIcon.Error
            )

        Finally

            btnDaftar.Enabled = True

        End Try
    End Sub
    Private Sub btnReset_Click(
        sender As Object,
        e As EventArgs
    ) Handles btnReset.Click

        txtNIM.Clear()
        txtNama.Clear()
        txtEmail.Clear()
        txtTelepon.Clear()
        txtUsia.Clear()
        txtAlamat.Clear()

        cmbProdi.SelectedIndex = -1

        rbLaki.Checked = False
        rbPerempuan.Checked = False
        chkPersetujuan.Checked = False

        epValidasi.Clear()

        lblStatus.Text =
            "Belum ada data yang diproses."

        lblStatus.ForeColor = Color.Gray
        txtNIM.Focus()
    End Sub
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
End Class
