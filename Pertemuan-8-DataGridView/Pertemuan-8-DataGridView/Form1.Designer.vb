<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class Form1
    Inherits System.Windows.Forms.Form

    'Form overrides dispose to clean up the component list.
    <System.Diagnostics.DebuggerNonUserCode()>
    Protected Overrides Sub Dispose(disposing As Boolean)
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
    <System.Diagnostics.DebuggerStepThrough()>
    Private Sub InitializeComponent()
        lblJudul = New Label()
        lblDeskripsi = New Label()
        gbMahasiswa = New GroupBox()
        rbPerempuan = New RadioButton()
        rbLaki = New RadioButton()
        lblGender = New Label()
        cmbSemester = New ComboBox()
        lblSemester = New Label()
        cmbProdi = New ComboBox()
        lblProdi = New Label()
        txtNama = New TextBox()
        lblNama = New Label()
        txtNIM = New TextBox()
        lblNIM = New Label()
        btnTambah = New Button()
        btnUbah = New Button()
        btnHapus = New Button()
        btnReset = New Button()
        btnKeluar = New Button()
        gbDaftar = New GroupBox()
        lblTotal = New Label()
        dgvMahasiswa = New DataGridView()
        txtCari = New TextBox()
        lblCari = New Label()
        gbMahasiswa.SuspendLayout()
        gbDaftar.SuspendLayout()
        CType(dgvMahasiswa, ComponentModel.ISupportInitialize).BeginInit()
        SuspendLayout()
        ' 
        ' lblJudul
        ' 
        lblJudul.AutoSize = True
        lblJudul.Font = New Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        lblJudul.Location = New Point(50, 36)
        lblJudul.Name = "lblJudul"
        lblJudul.Size = New Size(167, 28)
        lblJudul.TabIndex = 0
        lblJudul.Text = "Data Mahasiswa"
        ' 
        ' lblDeskripsi
        ' 
        lblDeskripsi.AutoSize = True
        lblDeskripsi.Location = New Point(50, 75)
        lblDeskripsi.Name = "lblDeskripsi"
        lblDeskripsi.Size = New Size(250, 20)
        lblDeskripsi.TabIndex = 1
        lblDeskripsi.Text = "Sistem Pengelolaan Data Mahasiswa"
        ' 
        ' gbMahasiswa
        ' 
        gbMahasiswa.Controls.Add(rbPerempuan)
        gbMahasiswa.Controls.Add(rbLaki)
        gbMahasiswa.Controls.Add(lblGender)
        gbMahasiswa.Controls.Add(cmbSemester)
        gbMahasiswa.Controls.Add(lblSemester)
        gbMahasiswa.Controls.Add(cmbProdi)
        gbMahasiswa.Controls.Add(lblProdi)
        gbMahasiswa.Controls.Add(txtNama)
        gbMahasiswa.Controls.Add(lblNama)
        gbMahasiswa.Controls.Add(txtNIM)
        gbMahasiswa.Controls.Add(lblNIM)
        gbMahasiswa.Location = New Point(50, 144)
        gbMahasiswa.Name = "gbMahasiswa"
        gbMahasiswa.Size = New Size(662, 290)
        gbMahasiswa.TabIndex = 2
        gbMahasiswa.TabStop = False
        gbMahasiswa.Text = "Informasi Mahasiswa"
        ' 
        ' rbPerempuan
        ' 
        rbPerempuan.AutoSize = True
        rbPerempuan.Location = New Point(145, 244)
        rbPerempuan.Name = "rbPerempuan"
        rbPerempuan.Size = New Size(104, 24)
        rbPerempuan.TabIndex = 10
        rbPerempuan.TabStop = True
        rbPerempuan.Text = "Perempuan"
        rbPerempuan.UseVisualStyleBackColor = True
        ' 
        ' rbLaki
        ' 
        rbLaki.AutoSize = True
        rbLaki.Location = New Point(40, 244)
        rbLaki.Name = "rbLaki"
        rbLaki.Size = New Size(88, 24)
        rbLaki.TabIndex = 9
        rbLaki.TabStop = True
        rbLaki.Text = "Laki-Laki"
        rbLaki.UseVisualStyleBackColor = True
        ' 
        ' lblGender
        ' 
        lblGender.AutoSize = True
        lblGender.Location = New Point(40, 203)
        lblGender.Name = "lblGender"
        lblGender.Size = New Size(98, 20)
        lblGender.TabIndex = 8
        lblGender.Text = "Jenis Kelamin"
        ' 
        ' cmbSemester
        ' 
        cmbSemester.DropDownStyle = ComboBoxStyle.DropDownList
        cmbSemester.FormattingEnabled = True
        cmbSemester.Location = New Point(384, 151)
        cmbSemester.Name = "cmbSemester"
        cmbSemester.Size = New Size(236, 28)
        cmbSemester.TabIndex = 7
        ' 
        ' lblSemester
        ' 
        lblSemester.AutoSize = True
        lblSemester.Location = New Point(384, 117)
        lblSemester.Name = "lblSemester"
        lblSemester.Size = New Size(70, 20)
        lblSemester.TabIndex = 6
        lblSemester.Text = "Semester"
        ' 
        ' cmbProdi
        ' 
        cmbProdi.DropDownStyle = ComboBoxStyle.DropDownList
        cmbProdi.FormattingEnabled = True
        cmbProdi.Location = New Point(40, 151)
        cmbProdi.Name = "cmbProdi"
        cmbProdi.Size = New Size(222, 28)
        cmbProdi.TabIndex = 5
        ' 
        ' lblProdi
        ' 
        lblProdi.AutoSize = True
        lblProdi.Location = New Point(40, 117)
        lblProdi.Name = "lblProdi"
        lblProdi.Size = New Size(104, 20)
        lblProdi.TabIndex = 4
        lblProdi.Text = "Program Studi"
        ' 
        ' txtNama
        ' 
        txtNama.Location = New Point(384, 74)
        txtNama.Name = "txtNama"
        txtNama.Size = New Size(236, 27)
        txtNama.TabIndex = 3
        ' 
        ' lblNama
        ' 
        lblNama.AutoSize = True
        lblNama.Location = New Point(384, 40)
        lblNama.Name = "lblNama"
        lblNama.Size = New Size(109, 20)
        lblNama.TabIndex = 2
        lblNama.Text = "Nama Lengkap"
        ' 
        ' txtNIM
        ' 
        txtNIM.Location = New Point(40, 74)
        txtNIM.MaxLength = 9
        txtNIM.Name = "txtNIM"
        txtNIM.Size = New Size(222, 27)
        txtNIM.TabIndex = 1
        ' 
        ' lblNIM
        ' 
        lblNIM.AutoSize = True
        lblNIM.Location = New Point(40, 40)
        lblNIM.Name = "lblNIM"
        lblNIM.Size = New Size(37, 20)
        lblNIM.TabIndex = 0
        lblNIM.Text = "NIM"
        ' 
        ' btnTambah
        ' 
        btnTambah.Location = New Point(50, 453)
        btnTambah.Name = "btnTambah"
        btnTambah.Size = New Size(103, 29)
        btnTambah.TabIndex = 3
        btnTambah.Text = "Tambah"
        btnTambah.UseVisualStyleBackColor = True
        ' 
        ' btnUbah
        ' 
        btnUbah.Enabled = False
        btnUbah.Location = New Point(183, 453)
        btnUbah.Name = "btnUbah"
        btnUbah.Size = New Size(116, 29)
        btnUbah.TabIndex = 4
        btnUbah.Text = "Ubah"
        btnUbah.UseVisualStyleBackColor = True
        ' 
        ' btnHapus
        ' 
        btnHapus.Enabled = False
        btnHapus.Location = New Point(329, 453)
        btnHapus.Name = "btnHapus"
        btnHapus.Size = New Size(111, 29)
        btnHapus.TabIndex = 5
        btnHapus.Text = "Hapus"
        btnHapus.UseVisualStyleBackColor = True
        ' 
        ' btnReset
        ' 
        btnReset.Location = New Point(465, 453)
        btnReset.Name = "btnReset"
        btnReset.Size = New Size(113, 29)
        btnReset.TabIndex = 6
        btnReset.Text = "Reset"
        btnReset.UseVisualStyleBackColor = True
        ' 
        ' btnKeluar
        ' 
        btnKeluar.Location = New Point(609, 453)
        btnKeluar.Name = "btnKeluar"
        btnKeluar.Size = New Size(103, 29)
        btnKeluar.TabIndex = 7
        btnKeluar.Text = "Keluar"
        btnKeluar.UseVisualStyleBackColor = True
        ' 
        ' gbDaftar
        ' 
        gbDaftar.Controls.Add(lblTotal)
        gbDaftar.Controls.Add(dgvMahasiswa)
        gbDaftar.Controls.Add(txtCari)
        gbDaftar.Controls.Add(lblCari)
        gbDaftar.Location = New Point(50, 559)
        gbDaftar.Name = "gbDaftar"
        gbDaftar.Size = New Size(662, 351)
        gbDaftar.TabIndex = 8
        gbDaftar.TabStop = False
        gbDaftar.Text = "Daftar Mahasiswa"
        ' 
        ' lblTotal
        ' 
        lblTotal.AutoSize = True
        lblTotal.Location = New Point(27, 312)
        lblTotal.Name = "lblTotal"
        lblTotal.Size = New Size(133, 20)
        lblTotal.TabIndex = 3
        lblTotal.Text = "Total Mahasiswa: 0"
        ' 
        ' dgvMahasiswa
        ' 
        dgvMahasiswa.AllowUserToAddRows = False
        dgvMahasiswa.AllowUserToDeleteRows = False
        dgvMahasiswa.AllowUserToResizeColumns = False
        dgvMahasiswa.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
        dgvMahasiswa.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize
        dgvMahasiswa.Location = New Point(27, 131)
        dgvMahasiswa.MultiSelect = False
        dgvMahasiswa.Name = "dgvMahasiswa"
        dgvMahasiswa.ReadOnly = True
        dgvMahasiswa.RowHeadersVisible = False
        dgvMahasiswa.RowHeadersWidth = 51
        dgvMahasiswa.SelectionMode = DataGridViewSelectionMode.FullRowSelect
        dgvMahasiswa.Size = New Size(606, 167)
        dgvMahasiswa.TabIndex = 2
        ' 
        ' txtCari
        ' 
        txtCari.Location = New Point(27, 79)
        txtCari.Name = "txtCari"
        txtCari.Size = New Size(606, 27)
        txtCari.TabIndex = 1
        ' 
        ' lblCari
        ' 
        lblCari.AutoSize = True
        lblCari.Location = New Point(27, 45)
        lblCari.Name = "lblCari"
        lblCari.Size = New Size(111, 20)
        lblCari.TabIndex = 0
        lblCari.Text = "Cari Mahasiswa"
        ' 
        ' Form1
        ' 
        AutoScaleDimensions = New SizeF(8F, 20F)
        AutoScaleMode = AutoScaleMode.Font
        ClientSize = New Size(764, 922)
        Controls.Add(gbDaftar)
        Controls.Add(btnKeluar)
        Controls.Add(btnReset)
        Controls.Add(btnHapus)
        Controls.Add(btnUbah)
        Controls.Add(btnTambah)
        Controls.Add(gbMahasiswa)
        Controls.Add(lblDeskripsi)
        Controls.Add(lblJudul)
        FormBorderStyle = FormBorderStyle.FixedSingle
        MaximizeBox = False
        Name = "Form1"
        StartPosition = FormStartPosition.CenterScreen
        Text = "Aplikasi Data Mahasiswa"
        gbMahasiswa.ResumeLayout(False)
        gbMahasiswa.PerformLayout()
        gbDaftar.ResumeLayout(False)
        gbDaftar.PerformLayout()
        CType(dgvMahasiswa, ComponentModel.ISupportInitialize).EndInit()
        ResumeLayout(False)
        PerformLayout()
    End Sub

    Friend WithEvents lblJudul As Label
    Friend WithEvents lblDeskripsi As Label
    Friend WithEvents gbMahasiswa As GroupBox
    Friend WithEvents lblSemester As Label
    Friend WithEvents cmbProdi As ComboBox
    Friend WithEvents lblProdi As Label
    Friend WithEvents txtNama As TextBox
    Friend WithEvents lblNama As Label
    Friend WithEvents txtNIM As TextBox
    Friend WithEvents lblNIM As Label
    Friend WithEvents rbPerempuan As RadioButton
    Friend WithEvents rbLaki As RadioButton
    Friend WithEvents lblGender As Label
    Friend WithEvents cmbSemester As ComboBox
    Friend WithEvents btnTambah As Button
    Friend WithEvents btnUbah As Button
    Friend WithEvents btnHapus As Button
    Friend WithEvents btnReset As Button
    Friend WithEvents btnKeluar As Button
    Friend WithEvents gbDaftar As GroupBox
    Friend WithEvents lblTotal As Label
    Friend WithEvents dgvMahasiswa As DataGridView
    Friend WithEvents txtCari As TextBox
    Friend WithEvents lblCari As Label

End Class
