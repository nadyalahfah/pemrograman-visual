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
        lblNama = New Label()
        txtNama = New TextBox()
        lblBerat = New Label()
        txtBerat = New TextBox()
        lblLayanan = New Label()
        cmbLayanan = New ComboBox()
        rbMember = New RadioButton()
        rbNonMember = New RadioButton()
        btnHitung = New Button()
        btnReset = New Button()
        btnKeluar = New Button()
        lblSubtotal = New Label()
        lblDiskon = New Label()
        lblTotal = New Label()
        gbPelanggan = New GroupBox()
        lblStatus = New Label()
        gbPembayaran = New GroupBox()
        lblKetTotal = New Label()
        lblKetDiskon = New Label()
        lblKetSubtotal = New Label()
        gbPelanggan.SuspendLayout()
        gbPembayaran.SuspendLayout()
        SuspendLayout()
        ' 
        ' lblJudul
        ' 
        lblJudul.AutoSize = True
        lblJudul.Font = New Font("Segoe UI", 13.8F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        lblJudul.Location = New Point(44, 21)
        lblJudul.Name = "lblJudul"
        lblJudul.Size = New Size(188, 31)
        lblJudul.TabIndex = 0
        lblJudul.Text = "Laundry Express"
        ' 
        ' lblNama
        ' 
        lblNama.AutoSize = True
        lblNama.Location = New Point(30, 48)
        lblNama.Name = "lblNama"
        lblNama.Size = New Size(122, 20)
        lblNama.TabIndex = 1
        lblNama.Text = "Nama Pelanggan"
        ' 
        ' txtNama
        ' 
        txtNama.Location = New Point(30, 82)
        txtNama.Name = "txtNama"
        txtNama.Size = New Size(243, 27)
        txtNama.TabIndex = 2
        ' 
        ' lblBerat
        ' 
        lblBerat.AutoSize = True
        lblBerat.Location = New Point(407, 48)
        lblBerat.Name = "lblBerat"
        lblBerat.Size = New Size(128, 20)
        lblBerat.TabIndex = 3
        lblBerat.Text = "Berat Pakaian (kg)"
        ' 
        ' txtBerat
        ' 
        txtBerat.Location = New Point(407, 82)
        txtBerat.Name = "txtBerat"
        txtBerat.Size = New Size(243, 27)
        txtBerat.TabIndex = 4
        ' 
        ' lblLayanan
        ' 
        lblLayanan.AutoSize = True
        lblLayanan.Location = New Point(30, 122)
        lblLayanan.Name = "lblLayanan"
        lblLayanan.Size = New Size(98, 20)
        lblLayanan.TabIndex = 5
        lblLayanan.Text = "Jenis Layanan"
        ' 
        ' cmbLayanan
        ' 
        cmbLayanan.DropDownStyle = ComboBoxStyle.DropDownList
        cmbLayanan.FormattingEnabled = True
        cmbLayanan.Location = New Point(30, 156)
        cmbLayanan.Name = "cmbLayanan"
        cmbLayanan.Size = New Size(243, 28)
        cmbLayanan.TabIndex = 6
        ' 
        ' rbMember
        ' 
        rbMember.AutoSize = True
        rbMember.Location = New Point(407, 160)
        rbMember.Name = "rbMember"
        rbMember.Size = New Size(86, 24)
        rbMember.TabIndex = 7
        rbMember.Text = "Member"
        rbMember.UseVisualStyleBackColor = True
        ' 
        ' rbNonMember
        ' 
        rbNonMember.AutoSize = True
        rbNonMember.Checked = True
        rbNonMember.Location = New Point(515, 160)
        rbNonMember.Name = "rbNonMember"
        rbNonMember.Size = New Size(120, 24)
        rbNonMember.TabIndex = 8
        rbNonMember.TabStop = True
        rbNonMember.Text = "Non-member"
        rbNonMember.UseVisualStyleBackColor = True
        ' 
        ' btnHitung
        ' 
        btnHitung.Location = New Point(30, 227)
        btnHitung.Name = "btnHitung"
        btnHitung.Size = New Size(188, 37)
        btnHitung.TabIndex = 9
        btnHitung.Text = "Hitung"
        btnHitung.UseVisualStyleBackColor = True
        ' 
        ' btnReset
        ' 
        btnReset.Location = New Point(459, 227)
        btnReset.Name = "btnReset"
        btnReset.Size = New Size(188, 37)
        btnReset.TabIndex = 10
        btnReset.Text = "Reset"
        btnReset.UseVisualStyleBackColor = True
        ' 
        ' btnKeluar
        ' 
        btnKeluar.Location = New Point(248, 227)
        btnKeluar.Name = "btnKeluar"
        btnKeluar.Size = New Size(188, 37)
        btnKeluar.TabIndex = 11
        btnKeluar.Text = "Keluar"
        btnKeluar.UseVisualStyleBackColor = True
        ' 
        ' lblSubtotal
        ' 
        lblSubtotal.AutoSize = True
        lblSubtotal.Location = New Point(579, 45)
        lblSubtotal.Name = "lblSubtotal"
        lblSubtotal.Size = New Size(35, 20)
        lblSubtotal.TabIndex = 12
        lblSubtotal.Text = "Rp0"
        ' 
        ' lblDiskon
        ' 
        lblDiskon.AutoSize = True
        lblDiskon.Location = New Point(579, 93)
        lblDiskon.Name = "lblDiskon"
        lblDiskon.Size = New Size(35, 20)
        lblDiskon.TabIndex = 13
        lblDiskon.Text = "Rp0"
        ' 
        ' lblTotal
        ' 
        lblTotal.AutoSize = True
        lblTotal.Font = New Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        lblTotal.Location = New Point(572, 147)
        lblTotal.Name = "lblTotal"
        lblTotal.Size = New Size(42, 23)
        lblTotal.TabIndex = 14
        lblTotal.Text = "Rp0"
        ' 
        ' gbPelanggan
        ' 
        gbPelanggan.Controls.Add(lblStatus)
        gbPelanggan.Controls.Add(lblNama)
        gbPelanggan.Controls.Add(txtNama)
        gbPelanggan.Controls.Add(lblLayanan)
        gbPelanggan.Controls.Add(cmbLayanan)
        gbPelanggan.Controls.Add(btnReset)
        gbPelanggan.Controls.Add(btnKeluar)
        gbPelanggan.Controls.Add(txtBerat)
        gbPelanggan.Controls.Add(lblBerat)
        gbPelanggan.Controls.Add(btnHitung)
        gbPelanggan.Controls.Add(rbMember)
        gbPelanggan.Controls.Add(rbNonMember)
        gbPelanggan.Location = New Point(44, 85)
        gbPelanggan.Name = "gbPelanggan"
        gbPelanggan.Size = New Size(685, 280)
        gbPelanggan.TabIndex = 15
        gbPelanggan.TabStop = False
        gbPelanggan.Text = "Informasi Pelanggan"
        ' 
        ' lblStatus
        ' 
        lblStatus.AutoSize = True
        lblStatus.Location = New Point(407, 122)
        lblStatus.Name = "lblStatus"
        lblStatus.Size = New Size(122, 20)
        lblStatus.TabIndex = 12
        lblStatus.Text = "Status Pelanggan"
        ' 
        ' gbPembayaran
        ' 
        gbPembayaran.Controls.Add(lblKetTotal)
        gbPembayaran.Controls.Add(lblKetDiskon)
        gbPembayaran.Controls.Add(lblKetSubtotal)
        gbPembayaran.Controls.Add(lblSubtotal)
        gbPembayaran.Controls.Add(lblTotal)
        gbPembayaran.Controls.Add(lblDiskon)
        gbPembayaran.Location = New Point(44, 415)
        gbPembayaran.Name = "gbPembayaran"
        gbPembayaran.Size = New Size(685, 200)
        gbPembayaran.TabIndex = 16
        gbPembayaran.TabStop = False
        gbPembayaran.Text = "Rincian Pembayaran"
        ' 
        ' lblKetTotal
        ' 
        lblKetTotal.AutoSize = True
        lblKetTotal.Font = New Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        lblKetTotal.Location = New Point(20, 147)
        lblKetTotal.Name = "lblKetTotal"
        lblKetTotal.Size = New Size(152, 23)
        lblKetTotal.TabIndex = 17
        lblKetTotal.Text = "Total Pembayaran"
        ' 
        ' lblKetDiskon
        ' 
        lblKetDiskon.AutoSize = True
        lblKetDiskon.Location = New Point(20, 93)
        lblKetDiskon.Name = "lblKetDiskon"
        lblKetDiskon.Size = New Size(54, 20)
        lblKetDiskon.TabIndex = 16
        lblKetDiskon.Text = "Diskon"
        ' 
        ' lblKetSubtotal
        ' 
        lblKetSubtotal.AutoSize = True
        lblKetSubtotal.Location = New Point(20, 45)
        lblKetSubtotal.Name = "lblKetSubtotal"
        lblKetSubtotal.Size = New Size(65, 20)
        lblKetSubtotal.TabIndex = 15
        lblKetSubtotal.Text = "Subtotal"
        ' 
        ' Form1
        ' 
        AutoScaleDimensions = New SizeF(8F, 20F)
        AutoScaleMode = AutoScaleMode.Font
        BackColor = Color.FloralWhite
        ClientSize = New Size(775, 658)
        Controls.Add(gbPembayaran)
        Controls.Add(lblJudul)
        Controls.Add(gbPelanggan)
        FormBorderStyle = FormBorderStyle.FixedSingle
        MaximizeBox = False
        Name = "Form1"
        StartPosition = FormStartPosition.CenterScreen
        Text = "Laundry Express"
        gbPelanggan.ResumeLayout(False)
        gbPelanggan.PerformLayout()
        gbPembayaran.ResumeLayout(False)
        gbPembayaran.PerformLayout()
        ResumeLayout(False)
        PerformLayout()
    End Sub

    Friend WithEvents lblJudul As Label
    Friend WithEvents lblNama As Label
    Friend WithEvents txtNama As TextBox
    Friend WithEvents lblBerat As Label
    Friend WithEvents txtBerat As TextBox
    Friend WithEvents lblLayanan As Label
    Friend WithEvents cmbLayanan As ComboBox
    Friend WithEvents rbMember As RadioButton
    Friend WithEvents rbNonMember As RadioButton
    Friend WithEvents btnHitung As Button
    Friend WithEvents btnReset As Button
    Friend WithEvents btnKeluar As Button
    Friend WithEvents lblSubtotal As Label
    Friend WithEvents lblDiskon As Label
    Friend WithEvents lblTotal As Label
    Friend WithEvents gbPelanggan As GroupBox
    Friend WithEvents gbPembayaran As GroupBox
    Friend WithEvents lblStatus As Label
    Friend WithEvents lblKetTotal As Label
    Friend WithEvents lblKetDiskon As Label
    Friend WithEvents lblKetSubtotal As Label

End Class
