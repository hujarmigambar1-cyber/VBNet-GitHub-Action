Imports System
Imports System.Drawing
Imports System.Windows.Forms

Public Class MainForm
    Inherits Form

    Private ReadOnly btnHello As New Button()
    Private ReadOnly btnTime As New Button()

    Public Sub New()
        Me.Text = "Demo VB.NET - Dua Button"
        Me.StartPosition = FormStartPosition.CenterScreen
        Me.ClientSize = New Size(420, 180)
        Me.FormBorderStyle = FormBorderStyle.FixedDialog
        Me.MaximizeBox = False

        btnHello.Text = "Button 1 - Halo"
        btnHello.Size = New Size(160, 48)
        btnHello.Location = New Point(35, 55)
        AddHandler btnHello.Click, AddressOf ShowHello

        btnTime.Text = "Button 2 - Waktu"
        btnTime.Size = New Size(160, 48)
        btnTime.Location = New Point(225, 55)
        AddHandler btnTime.Click, AddressOf ShowCurrentTime

        Me.Controls.Add(btnHello)
        Me.Controls.Add(btnTime)
    End Sub

    Private Sub ShowHello(sender As Object, e As EventArgs)
        MessageBox.Show("Hello dari VB.NET!", "Tombol 1",
                        MessageBoxButtons.OK, MessageBoxIcon.Information)
    End Sub

    Private Sub ShowCurrentTime(sender As Object, e As EventArgs)
        Dim currentTime As String = DateTime.Now.ToString("dd-MM-yyyy HH:mm:ss")
        MessageBox.Show(currentTime, "Tanggal dan Waktu",
                        MessageBoxButtons.OK, MessageBoxIcon.Information)
    End Sub
End Class
