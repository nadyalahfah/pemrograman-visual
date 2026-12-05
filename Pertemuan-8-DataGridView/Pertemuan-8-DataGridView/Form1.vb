Imports System.ComponentModel
Imports System.Linq
Imports System.Text.RegularExpressions
Public Class Form1

    Private daftarMahasiswa As New List(Of Mahasiswa)
    Private mahasiswaTerpilih As Mahasiswa = Nothing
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

        For i As Integer = 1 To 6
            cmbSemester.Items.Add(i)
        Next

        cmbProdi.SelectedIndex = -1
        cmbSemester.SelectedIndex = -1

        dgvMahasiswa.AutoGenerateColumns = True

        TampilkanData()
        ResetForm()

    End Sub

    ' Menampilkan data dan pencarian
    Private Sub TampilkanData()

        Dim keyword As String =
            txtCari.Text.Trim().ToLower()

        Dim hasil As List(Of Mahasiswa) =
            daftarMahasiswa.Where(
                Function(m) m.NIM.Contains(keyword) OrElse
                m.Nama.ToLower().Contains(keyword)
            ).ToList()

        dgvMahasiswa.DataSource =
            New BindingList(Of Mahasiswa)(hasil)

        dgvMahasiswa.Columns("NIM").HeaderText = "NIM"
        dgvMahasiswa.Columns("Nama").HeaderText = "Nama Lengkap"

        dgvMahasiswa.Columns("ProgramStudi").HeaderText =
            "Program Studi"

        dgvMahasiswa.Columns("Semester").HeaderText =
            "Semester"

        dgvMahasiswa.Columns("JenisKelamin").HeaderText =
            "Jenis Kelamin"

        dgvMahasiswa.ClearSelection()

        lblTotal.Text =
            "Total Mahasiswa: " &
            daftarMahasiswa.Count.ToString()

    End Sub

    ' Validasi input
    Private Function ValidasiInput() As Boolean

        If Not Regex.IsMatch(
            txtNIM.Text.Trim(), "^[0-9]{9}$") Then

            MessageBox.Show("NIM harus terdiri dari 9 angka.")
            txtNIM.Focus()
            Return False

        End If

        If String.IsNullOrWhiteSpace(txtNama.Text) Then

            MessageBox.Show("Nama mahasiswa wajib diisi.")
            txtNama.Focus()
            Return False

        End If

        If cmbProdi.SelectedIndex = -1 Then

            MessageBox.Show("Pilih program studi.")
            Return False

        End If

        If cmbSemester.SelectedIndex = -1 Then

            MessageBox.Show("Pilih semester.")
            Return False

        End If

        If Not rbLaki.Checked AndAlso
           Not rbPerempuan.Checked Then

            MessageBox.Show("Pilih jenis kelamin.")
            Return False

        End If

        Return True

    End Function

    ' Menambahkan mahasiswa
    Private Sub btnTambah_Click(
        sender As Object,
        e As EventArgs
    ) Handles btnTambah.Click

        If Not ValidasiInput() Then Return

        Dim nim As String = txtNIM.Text.Trim()

        If daftarMahasiswa.Any(
            Function(m) m.NIM = nim) Then

            MessageBox.Show("NIM sudah terdaftar.")
            Return

        End If

        Dim data As New Mahasiswa With {
            .nim = nim,
            .Nama = txtNama.Text.Trim(),
            .ProgramStudi = cmbProdi.Text,
            .Semester = CInt(cmbSemester.SelectedItem),
            .JenisKelamin = If(rbLaki.Checked,
                              "Laki-laki", "Perempuan")
        }

        daftarMahasiswa.Add(data)

        TampilkanData()
        ResetForm()

        MessageBox.Show("Data berhasil ditambahkan.")
    End Sub
    ' Memilih data dari DataGridView
    Private Sub dgvMahasiswa_CellClick(
        sender As Object,
        e As DataGridViewCellEventArgs
    ) Handles dgvMahasiswa.CellClick

        If e.RowIndex < 0 Then Return

        mahasiswaTerpilih = TryCast(
            dgvMahasiswa.Rows(e.RowIndex).DataBoundItem,
            Mahasiswa
        )

        If mahasiswaTerpilih Is Nothing Then Return

        txtNIM.Text = mahasiswaTerpilih.NIM
        txtNama.Text = mahasiswaTerpilih.Nama

        cmbProdi.SelectedItem =
            mahasiswaTerpilih.ProgramStudi

        cmbSemester.SelectedItem =
            mahasiswaTerpilih.Semester

        rbLaki.Checked =
            mahasiswaTerpilih.JenisKelamin = "Laki-laki"

        rbPerempuan.Checked =
            mahasiswaTerpilih.JenisKelamin = "Perempuan"

        btnTambah.Enabled = False
        btnUbah.Enabled = True
        btnHapus.Enabled = True
    End Sub
    ' Mengubah data mahasiswa
    Private Sub btnUbah_Click(
        sender As Object,
        e As EventArgs
    ) Handles btnUbah.Click

        If mahasiswaTerpilih Is Nothing Then Return
        If Not ValidasiInput() Then Return

        Dim nim As String = txtNIM.Text.Trim()

        If daftarMahasiswa.Any(
            Function(m) m IsNot mahasiswaTerpilih AndAlso
                        m.NIM = nim) Then

            MessageBox.Show("NIM sudah digunakan.")
            Return

        End If

        With mahasiswaTerpilih

            .NIM = nim
            .Nama = txtNama.Text.Trim()
            .ProgramStudi = cmbProdi.Text
            .Semester = CInt(cmbSemester.SelectedItem)

            .JenisKelamin =
                If(rbLaki.Checked,
                   "Laki-laki", "Perempuan")

        End With

        TampilkanData()
        ResetForm()

        MessageBox.Show("Data berhasil diubah.")
    End Sub
    ' Menghapus data mahasiswa
    Private Sub btnHapus_Click(
        sender As Object,
        e As EventArgs
    ) Handles btnHapus.Click

        If mahasiswaTerpilih Is Nothing Then Return

        Dim konfirmasi As DialogResult =
            MessageBox.Show(
                "Apakah data mahasiswa ingin dihapus?",
                "Konfirmasi",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question
            )

        If konfirmasi = DialogResult.Yes Then

            daftarMahasiswa.Remove(mahasiswaTerpilih)

            TampilkanData()
            ResetForm()

            MessageBox.Show("Data berhasil dihapus.")

        End If
    End Sub
    ' Pencarian secara langsung
    Private Sub txtCari_TextChanged(
        sender As Object,
        e As EventArgs
    ) Handles txtCari.TextChanged

        TampilkanData()
        ResetForm()
    End Sub
    ' Mengosongkan input
    Private Sub ResetForm()
        txtNIM.Clear()
        txtNama.Clear()

        cmbProdi.SelectedIndex = -1
        cmbSemester.SelectedIndex = -1

        rbLaki.Checked = False
        rbPerempuan.Checked = False

        mahasiswaTerpilih = Nothing

        btnTambah.Enabled = True
        btnUbah.Enabled = False
        btnHapus.Enabled = False

        dgvMahasiswa.ClearSelection()
    End Sub

    Private Sub btnReset_Click(
        sender As Object,
        e As EventArgs
    ) Handles btnReset.Click

        ResetForm()
        txtCari.Clear()
        txtNIM.Focus()
    End Sub
    Private Sub btnKeluar_Click(
        sender As Object,
        e As EventArgs
    ) Handles btnKeluar.Click

        If MessageBox.Show(
            "Data tidak disimpan secara permanen." &
            vbCrLf & "Apakah Anda ingin keluar?",
            "Konfirmasi",
            MessageBoxButtons.YesNo,
            MessageBoxIcon.Question
        ) = DialogResult.Yes Then

            Me.Close()

        End If
    End Sub
End Class