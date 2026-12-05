Imports System.Windows.Forms

Public Class Form1
    Public Sub New()
        InitializeComponent()
    End Sub

    Private Sub BukaForm(Of T As {Form, New})()
        For Each child As Form In Me.MdiChildren
            If child.GetType() Is GetType(T) Then
                If child.WindowState = FormWindowState.Minimized Then child.WindowState = FormWindowState.Normal
                child.Activate()
                Return
            End If
        Next
        Dim baru As New T()
        baru.MdiParent = Me
        baru.Show()
    End Sub

    Private Sub mnuMahasiswa_Click(sender As Object, e As EventArgs) Handles mnuMahasiswa.Click
        BukaForm(Of FrmMahasiswa)()
    End Sub

    Private Sub mnuProdi_Click(sender As Object, e As EventArgs) Handles mnuProdi.Click
        BukaForm(Of FrmProdi)()
    End Sub

    Private Sub mnuCascade_Click(sender As Object, e As EventArgs) Handles mnuCascade.Click
        Me.LayoutMdi(MdiLayout.Cascade)
        lblStatus.Text = "Tampilan Cascade"
    End Sub

    Private Sub mnuHorizontal_Click(sender As Object, e As EventArgs) Handles mnuHorizontal.Click
        Me.LayoutMdi(MdiLayout.TileHorizontal)
        lblStatus.Text = "Tampilan Tile Horizontal"
    End Sub

    Private Sub mnuVertical_Click(sender As Object, e As EventArgs) Handles mnuVertical.Click
        Me.LayoutMdi(MdiLayout.TileVertical)
        lblStatus.Text = "Tampilan Tile Vertical"
    End Sub

    Private Sub mnuTutupSemua_Click(sender As Object, e As EventArgs) Handles mnuTutupSemua.Click
        For Each child As Form In Me.MdiChildren
            child.Close()
        Next
        lblStatus.Text = "Semua jendela ditutup"
    End Sub

    Private Sub mnuTentang_Click(sender As Object, e As EventArgs) Handles mnuTentang.Click
        Using dialog As New FrmTentang()
            dialog.ShowDialog(Me)
        End Using
    End Sub

    Private Sub Form1_MdiChildActivate(sender As Object, e As EventArgs) Handles MyBase.MdiChildActivate
        If lblStatus Is Nothing Then Return
        lblStatus.Text = If(ActiveMdiChild Is Nothing, "Aplikasi siap digunakan", "Jendela aktif: " & ActiveMdiChild.Text)
    End Sub

    Private Sub mnuKeluar_Click(sender As Object, e As EventArgs) Handles mnuKeluar.Click
        Close()
    End Sub

    Private Sub Form1_FormClosing(sender As Object, e As FormClosingEventArgs) Handles MyBase.FormClosing
        If e.CloseReason = CloseReason.UserClosing Then
            e.Cancel = MessageBox.Show(Me, "Apakah Anda ingin keluar dari aplikasi?", "Konfirmasi", MessageBoxButtons.YesNo, MessageBoxIcon.Question) = DialogResult.No
        End If
    End Sub
End Class
