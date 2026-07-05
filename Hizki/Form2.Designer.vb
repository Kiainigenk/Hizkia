<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class Form2
    Inherits System.Windows.Forms.Form

    'Form overrides dispose to clean up the component list.
    <System.Diagnostics.DebuggerNonUserCode()>
    Protected Overrides Sub Dispose(ByVal disposing As Boolean)
        Try
            If disposing AndAlso components IsNot Nothing Then
                components.Dispose()
            End If
        Finally
            MyBase.Dispose(disposing)
        End Try
    End Sub

    Private components As System.ComponentModel.IContainer

    <System.Diagnostics.DebuggerStepThrough()>
    Private Sub InitializeComponent()
        Dim DataGridViewCellStyle3 As DataGridViewCellStyle = New DataGridViewCellStyle()
        Dim DataGridViewCellStyle4 As DataGridViewCellStyle = New DataGridViewCellStyle()
        pnlHeader = New Panel()
        lblTitle = New Label()
        btnFullscreen = New Button()
        lblPilihData = New Label()
        cmbPilihData = New ComboBox()
        lblSearch = New Label()
        txtSearch = New TextBox()
        pnlDataEntry = New Panel()
        lblNim = New Label()
        txtNim = New TextBox()
        lblNama = New Label()
        txtNama = New TextBox()
        lblJurusan = New Label()
        txtJurusan = New TextBox()
        lblJenisKelamin = New Label()
        cmbJenisKelamin = New ComboBox()
        lblTanggalLahir = New Label()
        dtpTanggalLahir = New DateTimePicker()
        lblStatus = New Label()
        cmbStatus = New ComboBox()
        pnlAksi = New Panel()
        btnTambah = New Button()
        btnEdit = New Button()
        btnHapus = New Button()
        btnBersihkan = New Button()
        btnKeluar = New Button()
        btnPrint = New Button()
        lblKeterangan = New Label()
        dgvData = New DataGridView()
        pnlHeader.SuspendLayout()
        pnlDataEntry.SuspendLayout()
        pnlAksi.SuspendLayout()
        CType(dgvData, ComponentModel.ISupportInitialize).BeginInit()
        SuspendLayout()
        ' 
        ' pnlHeader
        ' 
        pnlHeader.BackColor = Color.FromArgb(CByte(44), CByte(62), CByte(80))
        pnlHeader.Controls.Add(lblTitle)
        pnlHeader.Controls.Add(btnFullscreen)
        pnlHeader.Dock = DockStyle.Top
        pnlHeader.Location = New Point(0, 0)
        pnlHeader.Margin = New Padding(4)
        pnlHeader.Name = "pnlHeader"
        pnlHeader.Size = New Size(1708, 125)
        pnlHeader.TabIndex = 0
        ' 
        ' lblTitle
        ' 
        lblTitle.Dock = DockStyle.Fill
        lblTitle.Font = New Font("Segoe UI", 24.0F, FontStyle.Bold)
        lblTitle.ForeColor = Color.White
        lblTitle.Location = New Point(0, 0)
        lblTitle.Margin = New Padding(4, 0, 4, 0)
        lblTitle.Name = "lblTitle"
        lblTitle.Size = New Size(1708, 125)
        lblTitle.TabIndex = 0
        lblTitle.Text = "✨ SISTEM DATA MAHASISWA DAN DOSEN"
        lblTitle.TextAlign = ContentAlignment.MiddleCenter
        ' 
        ' btnFullscreen
        ' 
        btnFullscreen.Anchor = AnchorStyles.Top Or AnchorStyles.Right
        btnFullscreen.BackColor = Color.Transparent
        btnFullscreen.FlatAppearance.BorderSize = 0
        btnFullscreen.FlatStyle = FlatStyle.Flat
        btnFullscreen.Font = New Font("Segoe UI", 14.0F, FontStyle.Bold)
        btnFullscreen.ForeColor = Color.White
        btnFullscreen.Location = New Point(3032, 12)
        btnFullscreen.Margin = New Padding(4)
        btnFullscreen.Name = "btnFullscreen"
        btnFullscreen.Size = New Size(112, 50)
        btnFullscreen.TabIndex = 1
        btnFullscreen.Text = "⛶"
        btnFullscreen.UseVisualStyleBackColor = False
        ' 
        ' lblPilihData
        ' 
        lblPilihData.AutoSize = True
        lblPilihData.Font = New Font("Segoe UI Semibold", 11.0F, FontStyle.Bold)
        lblPilihData.ForeColor = Color.FromArgb(CByte(60), CByte(70), CByte(90))
        lblPilihData.Location = New Point(50, 156)
        lblPilihData.Margin = New Padding(4, 0, 4, 0)
        lblPilihData.Name = "lblPilihData"
        lblPilihData.Size = New Size(112, 25)
        lblPilihData.TabIndex = 1
        lblPilihData.Text = "📂 Kategori"
        ' 
        ' cmbPilihData
        ' 
        cmbPilihData.BackColor = Color.White
        cmbPilihData.DropDownStyle = ComboBoxStyle.DropDownList
        cmbPilihData.FlatStyle = FlatStyle.Flat
        cmbPilihData.Font = New Font("Segoe UI", 11.0F)
        cmbPilihData.Location = New Point(175, 152)
        cmbPilihData.Margin = New Padding(4)
        cmbPilihData.Name = "cmbPilihData"
        cmbPilihData.Size = New Size(324, 33)
        cmbPilihData.TabIndex = 2
        ' 
        ' lblSearch
        ' 
        lblSearch.AutoSize = True
        lblSearch.Font = New Font("Segoe UI Semibold", 11.0F, FontStyle.Bold)
        lblSearch.ForeColor = Color.FromArgb(CByte(60), CByte(70), CByte(90))
        lblSearch.Location = New Point(725, 156)
        lblSearch.Margin = New Padding(4, 0, 4, 0)
        lblSearch.Name = "lblSearch"
        lblSearch.Size = New Size(73, 25)
        lblSearch.TabIndex = 3
        lblSearch.Text = "🔍 Cari"
        ' 
        ' txtSearch
        ' 
        txtSearch.BackColor = Color.White
        txtSearch.BorderStyle = BorderStyle.FixedSingle
        txtSearch.Font = New Font("Segoe UI", 11.0F)
        txtSearch.Location = New Point(825, 152)
        txtSearch.Margin = New Padding(4)
        txtSearch.Name = "txtSearch"
        txtSearch.Size = New Size(812, 32)
        txtSearch.TabIndex = 4
        ' 
        ' pnlDataEntry
        ' 
        pnlDataEntry.BackColor = Color.White
        pnlDataEntry.Controls.Add(lblNim)
        pnlDataEntry.Controls.Add(txtNim)
        pnlDataEntry.Controls.Add(lblNama)
        pnlDataEntry.Controls.Add(txtNama)
        pnlDataEntry.Controls.Add(lblJurusan)
        pnlDataEntry.Controls.Add(txtJurusan)
        pnlDataEntry.Controls.Add(lblJenisKelamin)
        pnlDataEntry.Controls.Add(cmbJenisKelamin)
        pnlDataEntry.Controls.Add(lblTanggalLahir)
        pnlDataEntry.Controls.Add(dtpTanggalLahir)
        pnlDataEntry.Controls.Add(lblStatus)
        pnlDataEntry.Controls.Add(cmbStatus)
        pnlDataEntry.Location = New Point(50, 212)
        pnlDataEntry.Margin = New Padding(4)
        pnlDataEntry.Name = "pnlDataEntry"
        pnlDataEntry.Padding = New Padding(31, 25, 31, 25)
        pnlDataEntry.Size = New Size(650, 361)
        pnlDataEntry.TabIndex = 5
        ' 
        ' lblNim
        ' 
        lblNim.AutoSize = True
        lblNim.Font = New Font("Segoe UI Semibold", 10.0F, FontStyle.Bold)
        lblNim.ForeColor = Color.FromArgb(CByte(50), CByte(60), CByte(80))
        lblNim.Location = New Point(37, 36)
        lblNim.Margin = New Padding(4, 0, 4, 0)
        lblNim.Name = "lblNim"
        lblNim.Size = New Size(123, 23)
        lblNim.TabIndex = 0
        lblNim.Text = "🆔 NIM/NIDN"
        ' 
        ' txtNim
        ' 
        txtNim.BackColor = Color.FromArgb(CByte(248), CByte(249), CByte(250))
        txtNim.BorderStyle = BorderStyle.FixedSingle
        txtNim.Font = New Font("Segoe UI", 10.0F)
        txtNim.Location = New Point(200, 31)
        txtNim.Margin = New Padding(4)
        txtNim.Name = "txtNim"
        txtNim.Size = New Size(412, 30)
        txtNim.TabIndex = 1
        ' 
        ' lblNama
        ' 
        lblNama.AutoSize = True
        lblNama.Font = New Font("Segoe UI Semibold", 10.0F, FontStyle.Bold)
        lblNama.ForeColor = Color.FromArgb(CByte(50), CByte(60), CByte(80))
        lblNama.Location = New Point(37, 83)
        lblNama.Margin = New Padding(4, 0, 4, 0)
        lblNama.Name = "lblNama"
        lblNama.Size = New Size(85, 23)
        lblNama.TabIndex = 2
        lblNama.Text = "👤 Nama"
        ' 
        ' txtNama
        ' 
        txtNama.BackColor = Color.FromArgb(CByte(248), CByte(249), CByte(250))
        txtNama.BorderStyle = BorderStyle.FixedSingle
        txtNama.Font = New Font("Segoe UI", 10.0F)
        txtNama.Location = New Point(200, 83)
        txtNama.Margin = New Padding(4)
        txtNama.Name = "txtNama"
        txtNama.Size = New Size(412, 30)
        txtNama.TabIndex = 3
        ' 
        ' lblJurusan
        ' 
        lblJurusan.AutoSize = True
        lblJurusan.Font = New Font("Segoe UI Semibold", 10.0F, FontStyle.Bold)
        lblJurusan.ForeColor = Color.FromArgb(CByte(50), CByte(60), CByte(80))
        lblJurusan.Location = New Point(37, 133)
        lblJurusan.Margin = New Padding(4, 0, 4, 0)
        lblJurusan.Name = "lblJurusan"
        lblJurusan.Size = New Size(98, 23)
        lblJurusan.TabIndex = 4
        lblJurusan.Text = "🏫 Jurusan"
        ' 
        ' txtJurusan
        ' 
        txtJurusan.BackColor = Color.FromArgb(CByte(248), CByte(249), CByte(250))
        txtJurusan.BorderStyle = BorderStyle.FixedSingle
        txtJurusan.Font = New Font("Segoe UI", 10.0F)
        txtJurusan.Location = New Point(200, 133)
        txtJurusan.Margin = New Padding(4)
        txtJurusan.Name = "txtJurusan"
        txtJurusan.Size = New Size(412, 30)
        txtJurusan.TabIndex = 5
        ' 
        ' lblJenisKelamin
        ' 
        lblJenisKelamin.AutoSize = True
        lblJenisKelamin.Font = New Font("Segoe UI Semibold", 10.0F, FontStyle.Bold)
        lblJenisKelamin.ForeColor = Color.FromArgb(CByte(50), CByte(60), CByte(80))
        lblJenisKelamin.Location = New Point(37, 231)
        lblJenisKelamin.Margin = New Padding(4, 0, 4, 0)
        lblJenisKelamin.Name = "lblJenisKelamin"
        lblJenisKelamin.Size = New Size(131, 23)
        lblJenisKelamin.TabIndex = 6
        lblJenisKelamin.Text = "⚥ Jenis Kelamin"
        ' 
        ' cmbJenisKelamin
        ' 
        cmbJenisKelamin.BackColor = Color.FromArgb(CByte(248), CByte(249), CByte(250))
        cmbJenisKelamin.DropDownStyle = ComboBoxStyle.DropDownList
        cmbJenisKelamin.FlatStyle = FlatStyle.Flat
        cmbJenisKelamin.Font = New Font("Segoe UI", 10.0F)
        cmbJenisKelamin.Location = New Point(200, 231)
        cmbJenisKelamin.Margin = New Padding(4)
        cmbJenisKelamin.Name = "cmbJenisKelamin"
        cmbJenisKelamin.Size = New Size(412, 31)
        cmbJenisKelamin.TabIndex = 7
        ' 
        ' lblTanggalLahir
        ' 
        lblTanggalLahir.AutoSize = True
        lblTanggalLahir.Font = New Font("Segoe UI Semibold", 10.0F, FontStyle.Bold)
        lblTanggalLahir.ForeColor = Color.FromArgb(CByte(50), CByte(60), CByte(80))
        lblTanggalLahir.Location = New Point(37, 186)
        lblTanggalLahir.Margin = New Padding(4, 0, 4, 0)
        lblTanggalLahir.Name = "lblTanggalLahir"
        lblTanggalLahir.Size = New Size(140, 23)
        lblTanggalLahir.TabIndex = 8
        lblTanggalLahir.Text = "📅 Tanggal Lahir"
        ' 
        ' dtpTanggalLahir
        ' 
        dtpTanggalLahir.Font = New Font("Segoe UI", 10.0F)
        dtpTanggalLahir.Format = DateTimePickerFormat.Short
        dtpTanggalLahir.Location = New Point(203, 186)
        dtpTanggalLahir.Margin = New Padding(4)
        dtpTanggalLahir.Name = "dtpTanggalLahir"
        dtpTanggalLahir.Size = New Size(412, 30)
        dtpTanggalLahir.TabIndex = 9
        ' 
        ' lblStatus
        ' 
        lblStatus.AutoSize = True
        lblStatus.Font = New Font("Segoe UI Semibold", 10.0F, FontStyle.Bold)
        lblStatus.ForeColor = Color.FromArgb(CByte(50), CByte(60), CByte(80))
        lblStatus.Location = New Point(37, 276)
        lblStatus.Margin = New Padding(4, 0, 4, 0)
        lblStatus.Name = "lblStatus"
        lblStatus.Size = New Size(86, 23)
        lblStatus.TabIndex = 10
        lblStatus.Text = "📌 Status"
        ' 
        ' cmbStatus
        ' 
        cmbStatus.BackColor = Color.FromArgb(CByte(248), CByte(249), CByte(250))
        cmbStatus.DropDownStyle = ComboBoxStyle.DropDownList
        cmbStatus.FlatStyle = FlatStyle.Flat
        cmbStatus.Font = New Font("Segoe UI", 10.0F)
        cmbStatus.Location = New Point(200, 276)
        cmbStatus.Margin = New Padding(4)
        cmbStatus.Name = "cmbStatus"
        cmbStatus.Size = New Size(412, 31)
        cmbStatus.TabIndex = 11
        ' 
        ' pnlAksi
        ' 
        pnlAksi.BackColor = Color.White
        pnlAksi.Controls.Add(btnTambah)
        pnlAksi.Controls.Add(btnEdit)
        pnlAksi.Controls.Add(btnHapus)
        pnlAksi.Controls.Add(btnBersihkan)
        pnlAksi.Controls.Add(btnKeluar)
        pnlAksi.Controls.Add(btnPrint)
        pnlAksi.Controls.Add(lblKeterangan)
        pnlAksi.Location = New Point(738, 212)
        pnlAksi.Margin = New Padding(4)
        pnlAksi.Name = "pnlAksi"
        pnlAksi.Padding = New Padding(31)
        pnlAksi.Size = New Size(900, 425)
        pnlAksi.TabIndex = 6
        ' 
        ' btnTambah
        ' 
        btnTambah.BackColor = Color.FromArgb(CByte(0), CByte(184), CByte(148))
        btnTambah.FlatAppearance.BorderSize = 0
        btnTambah.FlatStyle = FlatStyle.Flat
        btnTambah.Font = New Font("Segoe UI", 11.0F, FontStyle.Bold)
        btnTambah.ForeColor = Color.White
        btnTambah.Location = New Point(31, 31)
        btnTambah.Margin = New Padding(4)
        btnTambah.Name = "btnTambah"
        btnTambah.Size = New Size(188, 62)
        btnTambah.TabIndex = 0
        btnTambah.Text = "➕ Tambah"
        btnTambah.UseVisualStyleBackColor = False
        ' 
        ' btnEdit
        ' 
        btnEdit.BackColor = Color.FromArgb(CByte(9), CByte(132), CByte(227))
        btnEdit.FlatAppearance.BorderSize = 0
        btnEdit.FlatStyle = FlatStyle.Flat
        btnEdit.Font = New Font("Segoe UI", 11.0F, FontStyle.Bold)
        btnEdit.ForeColor = Color.White
        btnEdit.Location = New Point(244, 31)
        btnEdit.Margin = New Padding(4)
        btnEdit.Name = "btnEdit"
        btnEdit.Size = New Size(188, 62)
        btnEdit.TabIndex = 1
        btnEdit.Text = "✏️ Edit"
        btnEdit.UseVisualStyleBackColor = False
        ' 
        ' btnHapus
        ' 
        btnHapus.BackColor = Color.FromArgb(CByte(225), CByte(112), CByte(85))
        btnHapus.FlatAppearance.BorderSize = 0
        btnHapus.FlatStyle = FlatStyle.Flat
        btnHapus.Font = New Font("Segoe UI", 11.0F, FontStyle.Bold)
        btnHapus.ForeColor = Color.White
        btnHapus.Location = New Point(456, 31)
        btnHapus.Margin = New Padding(4)
        btnHapus.Name = "btnHapus"
        btnHapus.Size = New Size(188, 62)
        btnHapus.TabIndex = 2
        btnHapus.Text = "🗑️ Hapus"
        btnHapus.UseVisualStyleBackColor = False
        ' 
        ' btnBersihkan
        ' 
        btnBersihkan.BackColor = Color.FromArgb(CByte(253), CByte(203), CByte(110))
        btnBersihkan.FlatAppearance.BorderSize = 0
        btnBersihkan.FlatStyle = FlatStyle.Flat
        btnBersihkan.Font = New Font("Segoe UI", 11.0F, FontStyle.Bold)
        btnBersihkan.ForeColor = Color.White
        btnBersihkan.Location = New Point(669, 31)
        btnBersihkan.Margin = New Padding(4)
        btnBersihkan.Name = "btnBersihkan"
        btnBersihkan.Size = New Size(188, 62)
        btnBersihkan.TabIndex = 3
        btnBersihkan.Text = ChrW(55358) & ChrW(56825) & " Bersihkan"
        btnBersihkan.UseVisualStyleBackColor = False
        ' 
        ' btnKeluar
        ' 
        btnKeluar.BackColor = Color.FromArgb(CByte(116), CByte(125), CByte(140))
        btnKeluar.FlatAppearance.BorderSize = 0
        btnKeluar.FlatStyle = FlatStyle.Flat
        btnKeluar.Font = New Font("Segoe UI", 11.0F, FontStyle.Bold)
        btnKeluar.ForeColor = Color.White
        btnKeluar.Location = New Point(31, 119)
        btnKeluar.Margin = New Padding(4)
        btnKeluar.Name = "btnKeluar"
        btnKeluar.Size = New Size(188, 62)
        btnKeluar.TabIndex = 4
        btnKeluar.Text = "🚪 Keluar"
        btnKeluar.UseVisualStyleBackColor = False
        ' 
        ' btnPrint
        ' 
        btnPrint.BackColor = Color.FromArgb(CByte(155), CByte(89), CByte(182))
        btnPrint.FlatAppearance.BorderSize = 0
        btnPrint.FlatStyle = FlatStyle.Flat
        btnPrint.Font = New Font("Segoe UI", 11.0F, FontStyle.Bold)
        btnPrint.ForeColor = Color.White
        btnPrint.Location = New Point(244, 119)
        btnPrint.Margin = New Padding(4)
        btnPrint.Name = "btnPrint"
        btnPrint.Size = New Size(188, 62)
        btnPrint.TabIndex = 5
        btnPrint.Text = "🖨️ Cetak"
        btnPrint.UseVisualStyleBackColor = False
        ' 
        ' lblKeterangan
        ' 
        lblKeterangan.BackColor = Color.FromArgb(CByte(245), CByte(247), CByte(250))
        lblKeterangan.Font = New Font("Segoe UI", 9.5F)
        lblKeterangan.ForeColor = Color.FromArgb(CByte(80), CByte(90), CByte(110))
        lblKeterangan.Location = New Point(31, 206)
        lblKeterangan.Margin = New Padding(4, 0, 4, 0)
        lblKeterangan.Name = "lblKeterangan"
        lblKeterangan.Padding = New Padding(19)
        lblKeterangan.Size = New Size(825, 181)
        lblKeterangan.TabIndex = 6
        lblKeterangan.Text = "📘 Petunjuk Penggunaan:" & vbCrLf & "1. Pilih kategori Mahasiswa/Dosen" & vbCrLf & "2. Isi seluruh kolom isian dengan benar" & vbCrLf & "3. Pilih baris pada tabel untuk Edit/Hapus" & vbCrLf & "4. Gunakan tombol Fullscreen ⛶ untuk mode layar penuh"
        ' 
        ' dgvData
        ' 
        dgvData.AllowUserToAddRows = False
        dgvData.AllowUserToDeleteRows = False
        dgvData.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
        dgvData.BackgroundColor = Color.White
        dgvData.BorderStyle = BorderStyle.None
        dgvData.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal
        dgvData.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None
        DataGridViewCellStyle3.Alignment = DataGridViewContentAlignment.MiddleLeft
        DataGridViewCellStyle3.BackColor = Color.FromArgb(CByte(44), CByte(62), CByte(80))
        DataGridViewCellStyle3.Font = New Font("Segoe UI Semibold", 10.0F, FontStyle.Bold)
        DataGridViewCellStyle3.ForeColor = Color.White
        DataGridViewCellStyle3.SelectionBackColor = Color.FromArgb(CByte(44), CByte(62), CByte(80))
        DataGridViewCellStyle3.SelectionForeColor = Color.White
        DataGridViewCellStyle3.WrapMode = DataGridViewTriState.True
        dgvData.ColumnHeadersDefaultCellStyle = DataGridViewCellStyle3
        dgvData.ColumnHeadersHeight = 45
        dgvData.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing
        DataGridViewCellStyle4.Alignment = DataGridViewContentAlignment.MiddleLeft
        DataGridViewCellStyle4.BackColor = Color.White
        DataGridViewCellStyle4.Font = New Font("Segoe UI", 10.0F)
        DataGridViewCellStyle4.ForeColor = Color.FromArgb(CByte(50), CByte(60), CByte(80))
        DataGridViewCellStyle4.SelectionBackColor = Color.FromArgb(CByte(200), CByte(220), CByte(240))
        DataGridViewCellStyle4.SelectionForeColor = Color.Black
        DataGridViewCellStyle4.WrapMode = DataGridViewTriState.False
        dgvData.DefaultCellStyle = DataGridViewCellStyle4
        dgvData.EnableHeadersVisualStyles = False
        dgvData.GridColor = Color.FromArgb(CByte(230), CByte(235), CByte(240))
        dgvData.Location = New Point(50, 662)
        dgvData.Margin = New Padding(4)
        dgvData.Name = "dgvData"
        dgvData.ReadOnly = True
        dgvData.RowHeadersVisible = False
        dgvData.RowHeadersWidth = 51
        dgvData.RowTemplate.Height = 40
        dgvData.SelectionMode = DataGridViewSelectionMode.FullRowSelect
        dgvData.Size = New Size(1588, 285)
        dgvData.TabIndex = 7
        ' 
        ' Form2
        ' 
        AutoScaleDimensions = New SizeF(120.0F, 120.0F)
        AutoScaleMode = AutoScaleMode.Dpi
        BackColor = Color.FromArgb(CByte(240), CByte(244), CByte(248))
        ClientSize = New Size(1708, 960)
        Controls.Add(dgvData)
        Controls.Add(pnlAksi)
        Controls.Add(pnlDataEntry)
        Controls.Add(txtSearch)
        Controls.Add(lblSearch)
        Controls.Add(cmbPilihData)
        Controls.Add(lblPilihData)
        Controls.Add(pnlHeader)
        FormBorderStyle = FormBorderStyle.None
        Margin = New Padding(4)
        MaximizeBox = False
        Name = "Form2"
        StartPosition = FormStartPosition.CenterScreen
        Text = "✨ Manajemen Data Mahasiswa & Dosen"
        WindowState = FormWindowState.Maximized
        pnlHeader.ResumeLayout(False)
        pnlDataEntry.ResumeLayout(False)
        pnlDataEntry.PerformLayout()
        pnlAksi.ResumeLayout(False)
        CType(dgvData, ComponentModel.ISupportInitialize).EndInit()
        ResumeLayout(False)
        PerformLayout()
    End Sub

    '=============================================================
    ' FUNGSI FULLSCREEN
    '=============================================================
    Private Sub btnFullscreen_Click(sender As Object, e As EventArgs)
        If Me.WindowState = FormWindowState.Normal Then
            Me.WindowState = FormWindowState.Maximized
            Me.FormBorderStyle = FormBorderStyle.None
            btnFullscreen.Text = "⛶"
        Else
            Me.WindowState = FormWindowState.Normal
            Me.FormBorderStyle = FormBorderStyle.Sizable
            btnFullscreen.Text = "⛶"
        End If
    End Sub

    '=============================================================
    ' DEKLARASI KOMPONEN
    '=============================================================
    Friend WithEvents pnlHeader As Panel
    Friend WithEvents lblTitle As Label
    Friend WithEvents btnFullscreen As Button
    Friend WithEvents lblPilihData As Label
    Friend WithEvents cmbPilihData As ComboBox
    Friend WithEvents lblSearch As Label
    Friend WithEvents txtSearch As TextBox
    Friend WithEvents pnlDataEntry As Panel
    Friend WithEvents lblNim As Label
    Friend WithEvents txtNim As TextBox
    Friend WithEvents lblNama As Label
    Friend WithEvents txtNama As TextBox
    Friend WithEvents lblJurusan As Label
    Friend WithEvents txtJurusan As TextBox
    Friend WithEvents lblJenisKelamin As Label
    Friend WithEvents cmbJenisKelamin As ComboBox
    Friend WithEvents lblTanggalLahir As Label
    Friend WithEvents dtpTanggalLahir As DateTimePicker
    Friend WithEvents lblStatus As Label
    Friend WithEvents cmbStatus As ComboBox
    Friend WithEvents pnlAksi As Panel
    Friend WithEvents btnTambah As Button
    Friend WithEvents btnEdit As Button
    Friend WithEvents btnHapus As Button
    Friend WithEvents btnBersihkan As Button
    Friend WithEvents btnKeluar As Button
    Friend WithEvents btnPrint As Button
    Friend WithEvents lblKeterangan As Label
    Friend WithEvents dgvData As DataGridView
End Class