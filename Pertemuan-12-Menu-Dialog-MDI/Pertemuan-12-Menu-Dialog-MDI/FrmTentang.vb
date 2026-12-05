Imports System.Windows.Forms

Public Class FrmTentang
    Public Sub New()
        InitializeComponent()
    End Sub
    Private Sub btnOK_Click(sender As Object, e As EventArgs) Handles btnOK.Click
        Me.DialogResult = DialogResult.OK
        Close()
    End Sub
End Class
