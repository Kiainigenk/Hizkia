<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class Form1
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

    'Required by the Windows Form Designer
    Private components As System.ComponentModel.IContainer

    'NOTE: The following procedure is required by the Windows Form Designer
    'It can be modified using the Windows Form Designer.
    'Do not modify it using the code editor.
    <System.Diagnostics.DebuggerStepThrough()>
    Private Sub InitializeComponent()
        Me.pnlBackground = New System.Windows.Forms.Panel()
        Me.pnlLoginCard = New System.Windows.Forms.Panel()
        Me.lblTitle = New System.Windows.Forms.Label()
        Me.lblSubtitle = New System.Windows.Forms.Label()
        Me.Label1 = New System.Windows.Forms.Label()
        Me.txtUsername = New System.Windows.Forms.TextBox()
        Me.Label2 = New System.Windows.Forms.Label()
        Me.txtPassword = New System.Windows.Forms.TextBox()
        Me.btnLogin = New System.Windows.Forms.Button()
        Me.btnExit = New System.Windows.Forms.Button()
        Me.pnlBackground.SuspendLayout()
        Me.pnlLoginCard.SuspendLayout()
        Me.SuspendLayout()

        '-------------------------------------------------------------
        ' pnlBackground (Fullscreen Background)
        '-------------------------------------------------------------
        Me.pnlBackground.BackColor = System.Drawing.Color.Transparent
        Me.pnlBackground.Controls.Add(Me.pnlLoginCard)
        Me.pnlBackground.Dock = System.Windows.Forms.DockStyle.Fill
        Me.pnlBackground.Location = New System.Drawing.Point(0, 0)
        Me.pnlBackground.Name = "pnlBackground"
        Me.pnlBackground.Size = New System.Drawing.Size(1920, 1080)
        Me.pnlBackground.TabIndex = 0

        '-------------------------------------------------------------
        ' pnlLoginCard (Di Tengah - Gunakan Anchor untuk Center)
        '-------------------------------------------------------------
        Me.pnlLoginCard.Anchor = System.Windows.Forms.AnchorStyles.None
        Me.pnlLoginCard.BackColor = System.Drawing.Color.White
        Me.pnlLoginCard.Controls.Add(Me.lblTitle)
        Me.pnlLoginCard.Controls.Add(Me.lblSubtitle)
        Me.pnlLoginCard.Controls.Add(Me.Label1)
        Me.pnlLoginCard.Controls.Add(Me.txtUsername)
        Me.pnlLoginCard.Controls.Add(Me.Label2)
        Me.pnlLoginCard.Controls.Add(Me.txtPassword)
        Me.pnlLoginCard.Controls.Add(Me.btnLogin)
        Me.pnlLoginCard.Controls.Add(Me.btnExit)
        Me.pnlLoginCard.Location = New System.Drawing.Point(740, 310)
        Me.pnlLoginCard.Name = "pnlLoginCard"
        Me.pnlLoginCard.Padding = New System.Windows.Forms.Padding(40)
        Me.pnlLoginCard.Size = New System.Drawing.Size(440, 460)
        Me.pnlLoginCard.TabIndex = 0

        '-------------------------------------------------------------
        ' lblTitle
        '-------------------------------------------------------------
        Me.lblTitle.Font = New System.Drawing.Font("Segoe UI", 22.0!, System.Drawing.FontStyle.Bold)
        Me.lblTitle.ForeColor = System.Drawing.Color.FromArgb(44, 62, 80)
        Me.lblTitle.Location = New System.Drawing.Point(40, 20)
        Me.lblTitle.Name = "lblTitle"
        Me.lblTitle.Size = New System.Drawing.Size(360, 50)
        Me.lblTitle.TabIndex = 0
        Me.lblTitle.Text = "🔐 Selamat Datang"
        Me.lblTitle.TextAlign = System.Drawing.ContentAlignment.MiddleCenter

        '-------------------------------------------------------------
        ' lblSubtitle
        '-------------------------------------------------------------
        Me.lblSubtitle.Font = New System.Drawing.Font("Segoe UI", 11.0!)
        Me.lblSubtitle.ForeColor = System.Drawing.Color.FromArgb(120, 130, 150)
        Me.lblSubtitle.Location = New System.Drawing.Point(40, 70)
        Me.lblSubtitle.Name = "lblSubtitle"
        Me.lblSubtitle.Size = New System.Drawing.Size(360, 30)
        Me.lblSubtitle.TabIndex = 1
        Me.lblSubtitle.Text = "Silakan login untuk melanjutkan"
        Me.lblSubtitle.TextAlign = System.Drawing.ContentAlignment.MiddleCenter

        '-------------------------------------------------------------
        ' Label1 (Username)
        '-------------------------------------------------------------
        Me.Label1.AutoSize = True
        Me.Label1.Font = New System.Drawing.Font("Segoe UI Semibold", 10.0!, System.Drawing.FontStyle.Bold)
        Me.Label1.ForeColor = System.Drawing.Color.FromArgb(60, 70, 90)
        Me.Label1.Location = New System.Drawing.Point(40, 135)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(85, 19)
        Me.Label1.TabIndex = 2
        Me.Label1.Text = "👤 Username"

        '-------------------------------------------------------------
        ' txtUsername
        '-------------------------------------------------------------
        Me.txtUsername.BackColor = System.Drawing.Color.FromArgb(248, 249, 250)
        Me.txtUsername.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtUsername.Font = New System.Drawing.Font("Segoe UI", 10.0!)
        Me.txtUsername.Location = New System.Drawing.Point(40, 160)
        Me.txtUsername.Name = "txtUsername"
        Me.txtUsername.Size = New System.Drawing.Size(360, 27)
        Me.txtUsername.TabIndex = 4

        '-------------------------------------------------------------
        ' Label2 (Password)
        '-------------------------------------------------------------
        Me.Label2.AutoSize = True
        Me.Label2.Font = New System.Drawing.Font("Segoe UI Semibold", 10.0!, System.Drawing.FontStyle.Bold)
        Me.Label2.ForeColor = System.Drawing.Color.FromArgb(60, 70, 90)
        Me.Label2.Location = New System.Drawing.Point(40, 210)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(79, 19)
        Me.Label2.TabIndex = 3
        Me.Label2.Text = "🔑 Password"

        '-------------------------------------------------------------
        ' txtPassword
        '-------------------------------------------------------------
        Me.txtPassword.BackColor = System.Drawing.Color.FromArgb(248, 249, 250)
        Me.txtPassword.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtPassword.Font = New System.Drawing.Font("Segoe UI", 10.0!)
        Me.txtPassword.Location = New System.Drawing.Point(40, 235)
        Me.txtPassword.Name = "txtPassword"
        Me.txtPassword.Size = New System.Drawing.Size(360, 27)
        Me.txtPassword.TabIndex = 5
        Me.txtPassword.UseSystemPasswordChar = True

        '-------------------------------------------------------------
        ' btnLogin
        '-------------------------------------------------------------
        Me.btnLogin.BackColor = System.Drawing.Color.FromArgb(0, 184, 148)
        Me.btnLogin.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btnLogin.FlatAppearance.BorderSize = 0
        Me.btnLogin.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnLogin.Font = New System.Drawing.Font("Segoe UI", 11.0!, System.Drawing.FontStyle.Bold)
        Me.btnLogin.ForeColor = System.Drawing.Color.White
        Me.btnLogin.Location = New System.Drawing.Point(40, 300)
        Me.btnLogin.Name = "btnLogin"
        Me.btnLogin.Size = New System.Drawing.Size(170, 45)
        Me.btnLogin.TabIndex = 0
        Me.btnLogin.Text = "🚀 Login"
        Me.btnLogin.UseVisualStyleBackColor = False

        '-------------------------------------------------------------
        ' btnExit
        '-------------------------------------------------------------
        Me.btnExit.BackColor = System.Drawing.Color.FromArgb(225, 112, 85)
        Me.btnExit.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btnExit.FlatAppearance.BorderSize = 0
        Me.btnExit.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnExit.Font = New System.Drawing.Font("Segoe UI", 11.0!, System.Drawing.FontStyle.Bold)
        Me.btnExit.ForeColor = System.Drawing.Color.White
        Me.btnExit.Location = New System.Drawing.Point(230, 300)
        Me.btnExit.Name = "btnExit"
        Me.btnExit.Size = New System.Drawing.Size(170, 45)
        Me.btnExit.TabIndex = 1
        Me.btnExit.Text = "🚪 Keluar"
        Me.btnExit.UseVisualStyleBackColor = False

        '-------------------------------------------------------------
        ' Form1
        '-------------------------------------------------------------
        Me.AutoScaleDimensions = New System.Drawing.SizeF(96.0!, 96.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi
        Me.BackColor = System.Drawing.Color.FromArgb(240, 244, 248)
        Me.ClientSize = New System.Drawing.Size(1920, 1080)
        Me.Controls.Add(Me.pnlBackground)
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None
        Me.Name = "Form1"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "🔐 Login - Sistem Data Mahasiswa & Dosen"
        Me.WindowState = System.Windows.Forms.FormWindowState.Maximized
        Me.pnlBackground.ResumeLayout(False)
        Me.pnlLoginCard.ResumeLayout(False)
        Me.pnlLoginCard.PerformLayout()
        Me.ResumeLayout(False)
        Me.PerformLayout()
    End Sub

    '=============================================================
    ' DEKLARASI KOMPONEN
    '=============================================================
    Friend WithEvents pnlBackground As Panel
    Friend WithEvents pnlLoginCard As Panel
    Friend WithEvents lblTitle As Label
    Friend WithEvents lblSubtitle As Label
    Friend WithEvents Label1 As Label
    Friend WithEvents txtUsername As TextBox
    Friend WithEvents Label2 As Label
    Friend WithEvents txtPassword As TextBox
    Friend WithEvents btnLogin As Button
    Friend WithEvents btnExit As Button
End Class