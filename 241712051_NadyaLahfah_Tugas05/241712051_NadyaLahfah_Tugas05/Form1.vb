
Imports System.Globalization
Public Class Form1
    Private ReadOnly budaya As New CultureInfo("id-ID")
    Private Sub Form1_Load(
        sender As Object,
        e As EventArgs
    ) Handles MyBase.Load
        cmbLayanan.Items.AddRange(JenisLayanan)
        cmbLayanan.DropDownStyle = ComboBoxStyle.DropDownList
        cmbLayanan.SelectedIndex = 0

        rbNonMember.Checked = True
        ResetHasil()
    End Sub
    Private Sub btnHitung_Click(
        sender As Object,
        e As EventArgs
    ) Handles btnHitung.Click

        Dim berat As Decimal

        If String.IsNullOrWhiteSpace(txtNama.Text) Then

            MessageBox.Show(
                "Nama pelanggan wajib diisi.",
                "Validasi",
                MessageBoxButtons.OK,
                MessageBoxIcon.Warning
            )

            txtNama.Focus()
            Return
        End If

        If Not Decimal.TryParse(txtBerat.Text, berat) _
            OrElse berat <= 0 Then

            MessageBox.Show(
                "Masukkan berat pakaian yang valid.",
                "Validasi",
                MessageBoxButtons.OK,
                MessageBoxIcon.Warning
            )

            txtBerat.Focus()
            Return
        End If

        If cmbLayanan.SelectedIndex < 0 Then

            MessageBox.Show("Pilih jenis layanan.")
            Return
        End If

        Dim subtotal As Decimal =
            HitungSubtotal(berat, cmbLayanan.SelectedIndex)

        Dim diskon As Decimal =
            HitungDiskon(subtotal, rbMember.Checked)

        Dim total As Decimal =
            HitungTotal(subtotal, diskon)

        lblSubtotal.Text = FormatRupiah(subtotal)
        lblDiskon.Text = FormatRupiah(diskon)
        lblTotal.Text = FormatRupiah(total)
    End Sub

    Private Function FormatRupiah(
        nilai As Decimal
    ) As String

        Return "Rp" & nilai.ToString("N0", budaya)
    End Function

    Private Sub ResetHasil()

        lblSubtotal.Text = "Rp0"
        lblDiskon.Text = "Rp0"
        lblTotal.Text = "Rp0"
    End Sub

    Private Sub btnReset_Click(
        sender As Object,
        e As EventArgs
    ) Handles btnReset.Click

        txtNama.Clear()
        txtBerat.Clear()

        cmbLayanan.SelectedIndex = 0
        rbNonMember.Checked = True

        ResetHasil()
        txtNama.Focus()
    End Sub

    Private Sub btnKeluar_Click(
        sender As Object,
        e As EventArgs
    ) Handles btnKeluar.Click

        Dim konfirmasi As DialogResult =
            MessageBox.Show(
                "Apakah Anda ingin keluar?",
                "Konfirmasi",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question
            )

        If konfirmasi = DialogResult.Yes Then
            Me.Close()
        End If
    End Sub
End Class
