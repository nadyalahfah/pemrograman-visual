Imports System.Text.RegularExpressions
Imports System.Windows.Forms

Public Class FrmMahasiswa
    Public Sub New()
        InitializeComponent()
    End Sub

    Private Sub FrmMahasiswa_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        cmbProdi.Items.AddRange(New String() {"D3 Teknik Informatika", "D3 Statistika", "D3 Akuntansi", "D3 Perpustakaan", "Lainnya"})
        cmbProdi.SelectedIndex = -1
        dgvMahasiswa.Columns.Clear()
        dgvMahasiswa.Columns.Add("NIM", "NIM")
        dgvMahasiswa.Columns.Add("Nama", "Nama Mahasiswa")
        dgvMahasiswa.Columns.Add("Prodi", "Program Studi")
        UpdateTotal()
    End Sub

    Private Sub btnTambah_Click(sender As Object, e As EventArgs) Handles btnTambah.Click
        If Not Regex.IsMatch(txtNIM.Text.Trim(), "^[0-9]{9}$") Then
            MessageBox.Show("NIM harus terdiri dari 9 angka.")
            txtNIM.Focus()
            Return
        End If
        If String.IsNullOrWhiteSpace(txtNama.Text) Then
            MessageBox.Show("Nama mahasiswa wajib diisi.")
            txtNama.Focus()
            Return
        End If
        If cmbProdi.SelectedIndex = -1 Then
            MessageBox.Show("Pilih program studi.")
            Return
        End If
        For Each baris As DataGridViewRow In dgvMahasiswa.Rows
            If Convert.ToString(baris.Cells("NIM").Value) = txtNIM.Text.Trim() Then
                MessageBox.Show("NIM sudah terdaftar.")
                Return
            End If
        Next
        dgvMahasiswa.Rows.Add(txtNIM.Text.Trim(), txtNama.Text.Trim(), cmbProdi.Text)
        UpdateTotal()
        ResetForm()
        MessageBox.Show("Data berhasil ditambahkan.")
    End Sub

    Private Sub HapusData()
        If dgvMahasiswa.SelectedRows.Count = 0 Then
            MessageBox.Show("Pilih data yang ingin dihapus.")
            Return
        End If
        If MessageBox.Show("Apakah data ingin dihapus?", "Konfirmasi", MessageBoxButtons.YesNo, MessageBoxIcon.Question) = DialogResult.Yes Then
            dgvMahasiswa.Rows.Remove(dgvMahasiswa.SelectedRows(0))
            UpdateTotal()
        End If
    End Sub

    Private Sub btnHapus_Click(sender As Object, e As EventArgs) Handles btnHapus.Click, ctxHapus.Click
        HapusData()
    End Sub

    Private Sub ctxSalin_Click(sender As Object, e As EventArgs) Handles ctxSalin.Click
        If dgvMahasiswa.SelectedRows.Count = 0 Then Return
        Dim nim As String = Convert.ToString(dgvMahasiswa.SelectedRows(0).Cells("NIM").Value)
        If nim <> "" Then
            Try
                Clipboard.SetText(nim)
                MessageBox.Show("NIM berhasil disalin.")
            Catch ex As System.Runtime.InteropServices.ExternalException
                MessageBox.Show("Clipboard sedang digunakan. Coba kembali.")
            End Try
        End If
    End Sub

    Private Sub dgvMahasiswa_CellMouseDown(sender As Object, e As DataGridViewCellMouseEventArgs) Handles dgvMahasiswa.CellMouseDown
        If e.Button = MouseButtons.Right Then
            dgvMahasiswa.ClearSelection()
            If e.RowIndex >= 0 Then dgvMahasiswa.Rows(e.RowIndex).Selected = True
        End If
    End Sub

    Private Sub cmsMahasiswa_Opening(sender As Object, e As System.ComponentModel.CancelEventArgs) Handles cmsMahasiswa.Opening
        e.Cancel = dgvMahasiswa.SelectedRows.Count = 0
    End Sub

    Private Sub UpdateTotal()
        lblTotal.Text = "Total Mahasiswa: " & dgvMahasiswa.Rows.Count.ToString()
    End Sub

    Private Sub ResetForm()
        txtNIM.Clear()
        txtNama.Clear()
        cmbProdi.SelectedIndex = -1
        dgvMahasiswa.ClearSelection()
        txtNIM.Focus()
    End Sub

    Private Sub btnReset_Click(sender As Object, e As EventArgs) Handles btnReset.Click
        ResetForm()
    End Sub

    Private Sub btnTutup_Click(sender As Object, e As EventArgs) Handles btnTutup.Click
        Close()
    End Sub
End Class
