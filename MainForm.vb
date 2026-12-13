Imports System
Imports System.Drawing
Imports System.Windows.Forms

Public Class MainForm
    Inherits Form

    Private ReadOnly btnHello As New Button()
    Private ReadOnly btnTime As New Button()
    Private ReadOnly btnSystemInfo As New Button()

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

        btnSystemInfo.Text = "Informasi Sistem"
        btnSystemInfo.Size = New Size(160, 48)
        btnSystemInfo.Location = New Point(130, 115)
        AddHandler btnSystemInfo.Click, AddressOf ShowSystemInfo

        Me.Controls.Add(btnHello)
        Me.Controls.Add(btnTime)
        Me.Controls.Add(btnSystemInfo)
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

    Private Sub ShowSystemInfo(sender As Object, e As EventArgs)
        Dim systemInfo As String =
            "Nama komputer: " & Environment.MachineName & Environment.NewLine &
            "Nama pengguna: " & Environment.UserName & Environment.NewLine &
            "Versi sistem operasi: " & Environment.OSVersion.ToString() & Environment.NewLine &
            "Versi .NET runtime: " & Environment.Version.ToString()
        MessageBox.Show(systemInfo, "Informasi Sistem",
                        MessageBoxButtons.OK, MessageBoxIcon.Information)
    End Sub
End Class
