Imports System.Windows.Forms

Public Class FrmProdi
    Public Sub New()
        InitializeComponent()
    End Sub
    Private Sub FrmProdi_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        dgvProdi.Columns.Clear()
        dgvProdi.Columns.Add("Kode", "Kode")
        dgvProdi.Columns.Add("Nama", "Program Studi")
        dgvProdi.Columns.Add("Jenjang", "Jenjang")
        dgvProdi.Rows.Add("TI", "Teknik Informatika", "D3")
        dgvProdi.Rows.Add("ST", "Statistika", "D3")
        dgvProdi.Rows.Add("AK", "Akuntansi", "D3")
        dgvProdi.Rows.Add("PS", "Perpustakaan", "D3")
        lblTotal.Text = "Total Program Studi: " & dgvProdi.Rows.Count.ToString()
        dgvProdi.ClearSelection()
    End Sub
    Private Sub btnTutup_Click(sender As Object, e As EventArgs) Handles btnTutup.Click
        Close()
    End Sub
End Class
