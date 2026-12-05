Imports System.Drawing
Imports System.Windows.Forms

<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class FrmTentang
    Inherits Form

    Private components As System.ComponentModel.IContainer

    Protected Overrides Sub Dispose(disposing As Boolean)
        Try
            If disposing AndAlso components IsNot Nothing Then components.Dispose()
        Finally
            MyBase.Dispose(disposing)
        End Try
    End Sub

    <Global.System.Diagnostics.DebuggerStepThrough()>
    Private Sub InitializeComponent()
        Me.components = New System.ComponentModel.Container()
        Me.lblJudul = New Label()
        Me.lblVersi = New Label()
        Me.lblNama = New Label()
        Me.lblNIM = New Label()
        Me.lblProdi = New Label()
        Me.lblUniversitas = New Label()
        Me.lblMatkul = New Label()
        Me.btnOK = New Button()
        Me.SuspendLayout()
        Me.lblJudul.Name = "lblJudul"
        Me.lblJudul.Location = New Point(15, 25)
        Me.lblJudul.Size = New Size(430, 45)
        Me.lblJudul.TabIndex = 0
        Me.lblJudul.Text = "Sistem Administrasi Mahasiswa"
        Me.lblJudul.TextAlign = ContentAlignment.MiddleCenter
        Me.lblJudul.Font = New Font("Segoe UI", 16.0F, FontStyle.Bold)
        Me.lblJudul.ForeColor = Color.FromArgb(36, 75, 102)
        Me.lblVersi.Name = "lblVersi"
        Me.lblVersi.Location = New Point(15, 75)
        Me.lblVersi.Size = New Size(430, 25)
        Me.lblVersi.TabIndex = 1
        Me.lblVersi.Text = "Version 1.0.0"
        Me.lblVersi.TextAlign = ContentAlignment.MiddleCenter
        Me.lblNama.Name = "lblNama"
        Me.lblNama.Location = New Point(15, 116)
        Me.lblNama.Size = New Size(430, 25)
        Me.lblNama.TabIndex = 2
        Me.lblNama.Text = "Nadya Lahfah"
        Me.lblNama.TextAlign = ContentAlignment.MiddleCenter
        Me.lblNIM.Name = "lblNIM"
        Me.lblNIM.Location = New Point(15, 144)
        Me.lblNIM.Size = New Size(430, 25)
        Me.lblNIM.TabIndex = 3
        Me.lblNIM.Text = "241712051"
        Me.lblNIM.TextAlign = ContentAlignment.MiddleCenter
        Me.lblProdi.Name = "lblProdi"
        Me.lblProdi.Location = New Point(15, 172)
        Me.lblProdi.Size = New Size(430, 25)
        Me.lblProdi.TabIndex = 4
        Me.lblProdi.Text = "D3 Teknik Informatika"
        Me.lblProdi.TextAlign = ContentAlignment.MiddleCenter
        Me.lblUniversitas.Name = "lblUniversitas"
        Me.lblUniversitas.Location = New Point(15, 200)
        Me.lblUniversitas.Size = New Size(430, 25)
        Me.lblUniversitas.TabIndex = 5
        Me.lblUniversitas.Text = "Universitas Sumatera Utara"
        Me.lblUniversitas.TextAlign = ContentAlignment.MiddleCenter
        Me.lblMatkul.Name = "lblMatkul"
        Me.lblMatkul.Location = New Point(15, 228)
        Me.lblMatkul.Size = New Size(430, 25)
        Me.lblMatkul.TabIndex = 6
        Me.lblMatkul.Text = "Praktikum Pemrograman Visual"
        Me.lblMatkul.TextAlign = ContentAlignment.MiddleCenter
        Me.btnOK.Name = "btnOK"
        Me.btnOK.Location = New Point(175, 270)
        Me.btnOK.Size = New Size(110, 32)
        Me.btnOK.TabIndex = 7
        Me.btnOK.Text = "OK"
        Me.btnOK.BackColor = Color.FromArgb(36, 75, 102)
        Me.btnOK.ForeColor = Color.White
        Me.btnOK.FlatStyle = FlatStyle.Flat
        Me.btnOK.UseVisualStyleBackColor = False

        Me.AutoScaleDimensions = New SizeF(7.0F, 17.0F)
        Me.AutoScaleMode = AutoScaleMode.Font
        Me.ClientSize = New Size(460, 320)
        Me.Font = New Font("Segoe UI", 10.0F)
        Me.BackColor = Color.FromArgb(245, 247, 249)
        Me.Name = "FrmTentang"
        Me.Text = "Tentang Aplikasi"
        Me.StartPosition = FormStartPosition.CenterParent
        Me.FormBorderStyle = FormBorderStyle.FixedDialog
        Me.MaximizeBox = False
        Me.MinimizeBox = False
        Me.ShowInTaskbar = False
        Me.AcceptButton = Me.btnOK
        Me.Controls.Add(Me.lblJudul)
        Me.Controls.Add(Me.lblVersi)
        Me.Controls.Add(Me.lblNama)
        Me.Controls.Add(Me.lblNIM)
        Me.Controls.Add(Me.lblProdi)
        Me.Controls.Add(Me.lblUniversitas)
        Me.Controls.Add(Me.lblMatkul)
        Me.Controls.Add(Me.btnOK)
        Me.ResumeLayout(False)
        Me.PerformLayout()
    End Sub

    Friend WithEvents lblJudul As Label
    Friend WithEvents lblVersi As Label
    Friend WithEvents lblNama As Label
    Friend WithEvents lblNIM As Label
    Friend WithEvents lblProdi As Label
    Friend WithEvents lblUniversitas As Label
    Friend WithEvents lblMatkul As Label
    Friend WithEvents btnOK As Button
End Class
