Imports System.Data.SqlClient

Public Class Form1

    Dim conn As New SqlConnection("Data Source=.\SQLEXPRESS;Initial Catalog=DB_Aplikasi;Integrated Security=True")
    Dim cmd As SqlCommand
    Dim dr As SqlDataReader

    Private Sub Form1_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        txtPassword.UseSystemPasswordChar = True
        txtUsername.Clear()
        txtPassword.Clear()
        txtUsername.Focus()
    End Sub

    Private Sub btnLogin_Click(sender As Object, e As EventArgs) Handles btnLogin.Click

        If txtUsername.Text = "" Or txtPassword.Text = "" Then
            MsgBox("Username dan Password tidak boleh kosong!", MsgBoxStyle.Exclamation, "Peringatan")
            txtUsername.Focus()
            Exit Sub
        End If

        Try
            If conn.State = ConnectionState.Closed Then
                conn.Open()
            End If

            Dim query As String = "SELECT * FROM tbl_users WHERE username=@username AND password=@password"

            cmd = New SqlCommand(query, conn)
            cmd.Parameters.AddWithValue("@username", txtUsername.Text)
            cmd.Parameters.AddWithValue("@password", txtPassword.Text)

            dr = cmd.ExecuteReader()

            If dr.Read() Then

                Dim namaLengkap As String = dr("nama_lengkap").ToString()
                Dim levelAkses As String = dr("level_akses").ToString()

                MsgBox("Login Berhasil! Selamat datang " & namaLengkap, MsgBoxStyle.Information, "Sukses")

                Form2.Show()
                Me.Hide()

            Else

                MsgBox("Username atau Password salah!", MsgBoxStyle.Critical, "Login Gagal")
                txtPassword.Clear()
                txtUsername.Focus()

            End If

        Catch ex As Exception

            MsgBox("Gagal terhubung ke database: " & ex.Message, MsgBoxStyle.Critical, "Koneksi Error")

        Finally

            If dr IsNot Nothing Then
                dr.Close()
            End If

            If conn.State = ConnectionState.Open Then
                conn.Close()
            End If

        End Try

    End Sub

    Private Sub btnExit_Click(sender As Object, e As EventArgs) Handles btnExit.Click

        Dim pesan As DialogResult

        pesan = MessageBox.Show("Yakin ingin keluar dari aplikasi?", "Konfirmasi", MessageBoxButtons.YesNo, MessageBoxIcon.Question)

        If pesan = DialogResult.Yes Then
            Application.Exit()
        End If

    End Sub

    Private Sub txtPassword_KeyDown(sender As Object, e As KeyEventArgs) Handles txtPassword.KeyDown

        If e.KeyCode = Keys.Enter Then
            btnLogin.PerformClick()
        End If

    End Sub

End Class