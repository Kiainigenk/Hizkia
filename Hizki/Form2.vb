Imports System.Data
Imports System.Data.SqlClient
Imports System.Drawing.Printing

Public Class Form2

    Dim connStr As String = "Data Source=.\SQLEXPRESS;Initial Catalog=DB_Aplikasi;Integrated Security=True"
    Dim dtData As New DataTable()
    Dim selectedId As String = ""

    ' Komponen untuk cetak/print data
    Dim WithEvents printDoc As New Printing.PrintDocument()
    Dim printPreview As New PrintPreviewDialog()
    Dim printRowIndex As Integer = 0

    Private Sub Form2_Load(sender As Object, e As EventArgs) Handles MyBase.Load

        cmbPilihData.Items.Clear()
        cmbPilihData.Items.AddRange({"Mahasiswa", "Dosen"})
        cmbPilihData.SelectedIndex = 0

        cmbJenisKelamin.Items.Clear()
        cmbJenisKelamin.Items.AddRange({"Laki-laki", "Perempuan"})

        cmbStatus.Items.Clear()
        cmbStatus.Items.AddRange({"Aktif", "Non-Aktif"})

        TampilkanData()

    End Sub

    ' Mengembalikan nama tabel yang aktif sesuai pilihan combobox
    Private Function TabelAktif() As String
        If cmbPilihData.Text = "Mahasiswa" Then
            Return "tbl_mahasiswa"
        Else
            Return "tbl_dosen"
        End If
    End Function

    ' Mengembalikan nama kolom ID (NIM untuk mahasiswa, NIDN untuk dosen)
    Private Function KolomId() As String
        If cmbPilihData.Text = "Mahasiswa" Then
            Return "NIM"
        Else
            Return "NIDN"
        End If
    End Function

    ' Menampilkan data ke DataGridView, bisa dengan filter pencarian
    Private Sub TampilkanData(Optional keyword As String = "")
        Try
            Using conn As New SqlConnection(connStr)
                Dim query As String

                If keyword = "" Then
                    query = "SELECT * FROM " & TabelAktif()
                Else
                    query = "SELECT * FROM " & TabelAktif() & " WHERE " & KolomId() & " LIKE @kw OR Nama LIKE @kw"
                End If

                Dim da As New SqlDataAdapter(query, conn)

                If keyword <> "" Then
                    da.SelectCommand.Parameters.AddWithValue("@kw", "%" & keyword & "%")
                End If

                dtData = New DataTable()
                da.Fill(dtData)
                dgvData.DataSource = dtData

            End Using
        Catch ex As Exception
            MsgBox("Gagal memuat data: " & ex.Message, MsgBoxStyle.Critical, "Error")
        End Try
    End Sub

    Private Sub cmbPilihData_SelectedIndexChanged(sender As Object, e As EventArgs) Handles cmbPilihData.SelectedIndexChanged

        BersihkanForm()

        If cmbPilihData.Text = "Mahasiswa" Then
            lblNim.Text = "NIM"
        Else
            lblNim.Text = "NIDN"
        End If

        TampilkanData()

    End Sub

    Private Sub txtSearch_TextChanged(sender As Object, e As EventArgs) Handles txtSearch.TextChanged
        TampilkanData(txtSearch.Text.Trim())
    End Sub

    Private Sub btnTambah_Click(sender As Object, e As EventArgs) Handles btnTambah.Click

        If Not ValidasiInput() Then Exit Sub

        Try
            Using conn As New SqlConnection(connStr)
                conn.Open()

                Dim query As String = "INSERT INTO " & TabelAktif() &
                    " (" & KolomId() & ", Nama, Jurusan, JenisKelamin, TanggalLahir, Status) " &
                    " VALUES (@id, @nama, @jurusan, @jk, @tgl, @status)"

                Dim cmd As New SqlCommand(query, conn)
                cmd.Parameters.AddWithValue("@id", txtNim.Text.Trim())
                cmd.Parameters.AddWithValue("@nama", txtNama.Text.Trim())
                cmd.Parameters.AddWithValue("@jurusan", txtJurusan.Text.Trim())
                cmd.Parameters.AddWithValue("@jk", If(cmbJenisKelamin.Text = "", DBNull.Value, cmbJenisKelamin.Text))
                cmd.Parameters.AddWithValue("@tgl", dtpTanggalLahir.Value.Date)
                cmd.Parameters.AddWithValue("@status", If(cmbStatus.Text = "", DBNull.Value, cmbStatus.Text))

                cmd.ExecuteNonQuery()
            End Using

            MsgBox("Data berhasil ditambahkan.", MsgBoxStyle.Information, "Sukses")
            BersihkanForm()
            TampilkanData()

        Catch ex As Exception
            MsgBox("Gagal menambah data: " & ex.Message, MsgBoxStyle.Critical, "Error")
        End Try

    End Sub

    Private Sub btnEdit_Click(sender As Object, e As EventArgs) Handles btnEdit.Click

        If selectedId = "" Then
            MsgBox("Pilih data pada tabel terlebih dahulu.", MsgBoxStyle.Exclamation, "Peringatan")
            Exit Sub
        End If

        If Not ValidasiInput() Then Exit Sub

        Try
            Using conn As New SqlConnection(connStr)
                conn.Open()

                Dim query As String = "UPDATE " & TabelAktif() &
                    " SET Nama=@nama, Jurusan=@jurusan, JenisKelamin=@jk, TanggalLahir=@tgl, Status=@status " &
                    " WHERE " & KolomId() & "=@id"

                Dim cmd As New SqlCommand(query, conn)
                cmd.Parameters.AddWithValue("@nama", txtNama.Text.Trim())
                cmd.Parameters.AddWithValue("@jurusan", txtJurusan.Text.Trim())
                cmd.Parameters.AddWithValue("@jk", If(cmbJenisKelamin.Text = "", DBNull.Value, cmbJenisKelamin.Text))
                cmd.Parameters.AddWithValue("@tgl", dtpTanggalLahir.Value.Date)
                cmd.Parameters.AddWithValue("@status", If(cmbStatus.Text = "", DBNull.Value, cmbStatus.Text))
                cmd.Parameters.AddWithValue("@id", selectedId)

                cmd.ExecuteNonQuery()
            End Using

            MsgBox("Data berhasil diperbarui.", MsgBoxStyle.Information, "Sukses")
            BersihkanForm()
            TampilkanData()

        Catch ex As Exception
            MsgBox("Gagal mengubah data: " & ex.Message, MsgBoxStyle.Critical, "Error")
        End Try

    End Sub

    Private Sub btnHapus_Click(sender As Object, e As EventArgs) Handles btnHapus.Click

        If selectedId = "" Then
            MsgBox("Pilih data pada tabel terlebih dahulu.", MsgBoxStyle.Exclamation, "Peringatan")
            Exit Sub
        End If

        Dim konfirmasi As DialogResult = MessageBox.Show("Yakin ingin menghapus data ini?", "Konfirmasi", MessageBoxButtons.YesNo, MessageBoxIcon.Question)
        If konfirmasi <> DialogResult.Yes Then Exit Sub

        Try
            Using conn As New SqlConnection(connStr)
                conn.Open()

                Dim query As String = "DELETE FROM " & TabelAktif() & " WHERE " & KolomId() & "=@id"
                Dim cmd As New SqlCommand(query, conn)
                cmd.Parameters.AddWithValue("@id", selectedId)

                cmd.ExecuteNonQuery()
            End Using

            MsgBox("Data berhasil dihapus.", MsgBoxStyle.Information, "Sukses")
            BersihkanForm()
            TampilkanData()

        Catch ex As Exception
            MsgBox("Gagal menghapus data: " & ex.Message, MsgBoxStyle.Critical, "Error")
        End Try

    End Sub

    Private Sub btnBersihkan_Click(sender As Object, e As EventArgs) Handles btnBersihkan.Click
        BersihkanForm()
    End Sub

    Private Sub BersihkanForm()
        txtNim.Clear()
        txtNama.Clear()
        txtJurusan.Clear()
        cmbJenisKelamin.SelectedIndex = -1
        cmbStatus.SelectedIndex = -1
        dtpTanggalLahir.Value = DateTime.Now
        txtNim.Enabled = True
        selectedId = ""
        dgvData.ClearSelection()
    End Sub

    Private Function ValidasiInput() As Boolean
        If txtNim.Text.Trim() = "" Or txtNama.Text.Trim() = "" Then
            MsgBox("NIM/NIDN dan Nama wajib diisi!", MsgBoxStyle.Exclamation, "Peringatan")
            Return False
        End If
        Return True
    End Function

    ' Saat baris di tabel diklik, isi otomatis form di kiri untuk Edit/Hapus
    Private Sub dgvData_CellClick(sender As Object, e As DataGridViewCellEventArgs) Handles dgvData.CellClick

        If e.RowIndex < 0 Then Exit Sub

        Dim row As DataGridViewRow = dgvData.Rows(e.RowIndex)

        Try
            txtNim.Text = row.Cells(KolomId()).Value.ToString()
            txtNama.Text = row.Cells("Nama").Value.ToString()
            txtJurusan.Text = row.Cells("Jurusan").Value.ToString()
            cmbJenisKelamin.Text = row.Cells("JenisKelamin").Value.ToString()
            cmbStatus.Text = row.Cells("Status").Value.ToString()

            Dim tglVal As Object = row.Cells("TanggalLahir").Value
            If Not IsDBNull(tglVal) Then
                dtpTanggalLahir.Value = Convert.ToDateTime(tglVal)
            End If

            selectedId = row.Cells(KolomId()).Value.ToString()
            txtNim.Enabled = False ' ID tidak boleh diubah saat mode edit

        Catch ex As Exception
            ' Abaikan jika kolom tidak ditemukan (misal saat grid kosong)
        End Try

    End Sub

    ' ==================== FITUR PRINT / CETAK DATA ====================

    Private Sub btnPrint_Click(sender As Object, e As EventArgs) Handles btnPrint.Click

        If dtData Is Nothing OrElse dtData.Rows.Count = 0 Then
            MsgBox("Tidak ada data untuk dicetak.", MsgBoxStyle.Exclamation, "Peringatan")
            Exit Sub
        End If

        Try
            printRowIndex = 0
            printDoc.DefaultPageSettings.Landscape = True ' agar tabel lebih lebar

            printPreview.Document = printDoc
            printPreview.Width = 900
            printPreview.Height = 700
            printPreview.ShowDialog()

        Catch ex As Exception
            MsgBox("Gagal membuka preview cetak: " & ex.Message, MsgBoxStyle.Critical, "Error")
        End Try

    End Sub

    Private Sub printDoc_PrintPage(sender As Object, e As Printing.PrintPageEventArgs) Handles printDoc.PrintPage

        Dim g As Graphics = e.Graphics
        Dim leftMargin As Single = e.MarginBounds.Left
        Dim topMargin As Single = e.MarginBounds.Top
        Dim yPos As Single = topMargin

        Dim titleFont As New Font("Segoe UI", 14, FontStyle.Bold)
        Dim infoFont As New Font("Segoe UI", 9, FontStyle.Regular)
        Dim headerFont As New Font("Segoe UI", 10, FontStyle.Bold)
        Dim cellFont As New Font("Segoe UI", 9, FontStyle.Regular)
        Dim rowHeight As Single = 28

        ' Judul & info tanggal cetak (hanya tampil di halaman pertama)
        If printRowIndex = 0 Then
            Dim judul As String = "DATA " & cmbPilihData.Text.ToUpper()
            g.DrawString(judul, titleFont, Brushes.Black, leftMargin, yPos)
            yPos += 32

            g.DrawString("Tanggal Cetak: " & DateTime.Now.ToString("dd/MM/yyyy HH:mm"), infoFont, Brushes.Black, leftMargin, yPos)
            yPos += 22
        End If

        Dim jumlahKolom As Integer = dtData.Columns.Count
        Dim lebarTabel As Single = e.MarginBounds.Width
        Dim lebarKolom As Single = lebarTabel / jumlahKolom

        ' Header kolom tabel
        Dim xPos As Single = leftMargin
        For Each kolom As DataColumn In dtData.Columns
            g.DrawRectangle(Pens.Black, xPos, yPos, lebarKolom, rowHeight)
            g.DrawString(kolom.ColumnName, headerFont, Brushes.Black, New RectangleF(xPos + 3, yPos + 6, lebarKolom - 6, rowHeight))
            xPos += lebarKolom
        Next
        yPos += rowHeight

        ' Baris data, dengan pagination otomatis jika data banyak
        While printRowIndex < dtData.Rows.Count

            If yPos + rowHeight > e.MarginBounds.Bottom Then
                e.HasMorePages = True
                Return
            End If

            xPos = leftMargin
            Dim baris As DataRow = dtData.Rows(printRowIndex)

            For Each kolom As DataColumn In dtData.Columns
                Dim teks As String = ""
                If Not IsDBNull(baris(kolom)) Then
                    If kolom.DataType = GetType(DateTime) Then
                        teks = Convert.ToDateTime(baris(kolom)).ToString("dd/MM/yyyy")
                    Else
                        teks = baris(kolom).ToString()
                    End If
                End If

                g.DrawRectangle(Pens.Gray, xPos, yPos, lebarKolom, rowHeight)
                g.DrawString(teks, cellFont, Brushes.Black, New RectangleF(xPos + 3, yPos + 6, lebarKolom - 6, rowHeight))
                xPos += lebarKolom
            Next

            yPos += rowHeight
            printRowIndex += 1
        End While

        e.HasMorePages = False
        printRowIndex = 0 ' reset untuk pencetakan berikutnya

    End Sub

    ' =====================================================================

    Private Sub btnKeluar_Click(sender As Object, e As EventArgs) Handles btnKeluar.Click

        Dim konfirmasi As DialogResult = MessageBox.Show("Yakin ingin keluar dan kembali ke Login?", "Konfirmasi", MessageBoxButtons.YesNo, MessageBoxIcon.Question)

        If konfirmasi = DialogResult.Yes Then
            Me.Hide()
            Form1.Show()
        End If

    End Sub

    Private Sub txtNim_TextChanged(sender As Object, e As EventArgs) Handles txtNim.TextChanged

    End Sub
End Class