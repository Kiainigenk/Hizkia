<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class Form3
    Inherits System.Windows.Forms.Form

    Private components As System.ComponentModel.IContainer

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

    <System.Diagnostics.DebuggerStepThrough()>
    Private Sub InitializeComponent()
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(Form3))
        lblJudul = New Label()
        picFoto = New PictureBox()
        lblNama = New Label()
        lblIdentitas = New Label()
        btnKembali = New Button()
        btnKeluar = New Button()
        CType(picFoto, ComponentModel.ISupportInitialize).BeginInit()
        SuspendLayout()
        ' 
        ' lblJudul
        ' 
        lblJudul.BackColor = Color.FromArgb(CByte(33), CByte(97), CByte(140))
        lblJudul.Font = New Font("Segoe UI", 16.0F, FontStyle.Bold)
        lblJudul.ForeColor = Color.White
        lblJudul.Location = New Point(0, 0)
        lblJudul.Name = "lblJudul"
        lblJudul.Size = New Size(619, 65)
        lblJudul.TabIndex = 0
        lblJudul.Text = "TENTANG APLIKASI"
        lblJudul.TextAlign = ContentAlignment.MiddleCenter
        ' 
        ' picFoto
        ' 
        picFoto.BackColor = Color.White
        picFoto.BorderStyle = BorderStyle.FixedSingle
        picFoto.Image = CType(resources.GetObject("picFoto.Image"), Image)
        picFoto.Location = New Point(40, 100)
        picFoto.Name = "picFoto"
        picFoto.Size = New Size(170, 247)
        picFoto.SizeMode = PictureBoxSizeMode.StretchImage
        picFoto.TabIndex = 1
        picFoto.TabStop = False
        ' 
        ' lblNama
        ' 
        lblNama.Font = New Font("Segoe UI", 14.0F, FontStyle.Bold)
        lblNama.Location = New Point(240, 100)
        lblNama.Name = "lblNama"
        lblNama.Size = New Size(330, 35)
        lblNama.TabIndex = 2
        lblNama.Text = "Hizkia Panggabean "
        ' 
        ' lblIdentitas
        ' 
        lblIdentitas.Font = New Font("Segoe UI", 10.0F)
        lblIdentitas.Location = New Point(242, 145)
        lblIdentitas.Name = "lblIdentitas"
        lblIdentitas.Size = New Size(330, 149)
        lblIdentitas.TabIndex = 3
        lblIdentitas.Text = "NIM: 231001" & vbCrLf & "Program Studi: Manajemen" & vbCrLf & "Mata Kuliah: Pemrograman Visual" & vbCrLf & "Aplikasi: Sistem Data Mahasiswa dan Dosen" & vbCrLf & vbCrLf & "Silakan edit teks dan foto ini melalui View Designer."
        ' 
        ' btnKembali
        ' 
        btnKembali.BackColor = Color.FromArgb(CByte(41), CByte(128), CByte(185))
        btnKembali.FlatAppearance.BorderSize = 0
        btnKembali.FlatStyle = FlatStyle.Flat
        btnKembali.Font = New Font("Segoe UI", 10.0F, FontStyle.Bold)
        btnKembali.ForeColor = Color.White
        btnKembali.Location = New Point(240, 320)
        btnKembali.Name = "btnKembali"
        btnKembali.Size = New Size(120, 40)
        btnKembali.TabIndex = 4
        btnKembali.Text = "Kembali"
        btnKembali.UseVisualStyleBackColor = False
        ' 
        ' btnKeluar
        ' 
        btnKeluar.BackColor = Color.FromArgb(CByte(192), CByte(57), CByte(43))
        btnKeluar.FlatAppearance.BorderSize = 0
        btnKeluar.FlatStyle = FlatStyle.Flat
        btnKeluar.Font = New Font("Segoe UI", 10.0F, FontStyle.Bold)
        btnKeluar.ForeColor = Color.White
        btnKeluar.Location = New Point(379, 320)
        btnKeluar.Name = "btnKeluar"
        btnKeluar.Size = New Size(120, 40)
        btnKeluar.TabIndex = 5
        btnKeluar.Text = "Keluar"
        btnKeluar.UseVisualStyleBackColor = False
        ' 
        ' Form3
        ' 
        AutoScaleDimensions = New SizeF(8.0F, 20.0F)
        AutoScaleMode = AutoScaleMode.Font
        BackColor = Color.FromArgb(CByte(235), CByte(240), CByte(245))
        ClientSize = New Size(619, 400)
        Controls.Add(btnKeluar)
        Controls.Add(btnKembali)
        Controls.Add(lblIdentitas)
        Controls.Add(lblNama)
        Controls.Add(picFoto)
        Controls.Add(lblJudul)
        FormBorderStyle = FormBorderStyle.FixedSingle
        MaximizeBox = False
        Name = "Form3"
        StartPosition = FormStartPosition.CenterScreen
        Text = "Tentang"
        CType(picFoto, ComponentModel.ISupportInitialize).EndInit()
        ResumeLayout(False)
    End Sub

    Friend WithEvents lblJudul As Label
    Friend WithEvents picFoto As PictureBox
    Friend WithEvents lblNama As Label
    Friend WithEvents lblIdentitas As Label
    Friend WithEvents btnKembali As Button
    Friend WithEvents btnKeluar As Button
End Class