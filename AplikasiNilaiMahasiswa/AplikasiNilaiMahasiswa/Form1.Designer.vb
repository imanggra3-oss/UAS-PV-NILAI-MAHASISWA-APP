<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class Form1
    Inherits System.Windows.Forms.Form

    'Form overrides dispose to clean up the component list.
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

    'Required by the Windows Form Designer
    Private components As System.ComponentModel.IContainer

    'NOTE: The following procedure is required by the Windows Form Designer
    'It can be modified using the Windows Form Designer.  
    'Do not modify it using the code editor.
    <System.Diagnostics.DebuggerStepThrough()>
    Private Sub InitializeComponent()
        lblJudul = New Label()
        LabelNama = New Label()
        txtNama = New TextBox()
        LabelNilai = New Label()
        txtNilai = New TextBox()
        btnTambah = New Button()
        Label1 = New Label()
        ListBoxNilai = New ListBox()
        Label2 = New Label()
        btnBacaFile = New Button()
        btnHitung = New Button()
        lblGaris = New Label()
        Label3 = New Label()
        lblRata = New Label()
        Label4 = New Label()
        lblStatus = New Label()
        OpenFileDialog1 = New OpenFileDialog()
        btnReset = New Button()
        btnHapus = New Button()
        Label5 = New Label()
        lblJumlah = New Label()
        SuspendLayout()
        ' 
        ' lblJudul
        ' 
        lblJudul.AutoSize = True
        lblJudul.Font = New Font("Segoe UI", 13.875F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        lblJudul.Location = New Point(136, 20)
        lblJudul.Name = "lblJudul"
        lblJudul.Size = New Size(535, 50)
        lblJudul.TabIndex = 0
        lblJudul.Text = "APLIKASI NILAI MAHASISWA"
        lblJudul.TextAlign = ContentAlignment.MiddleCenter
        ' 
        ' LabelNama
        ' 
        LabelNama.AutoSize = True
        LabelNama.Location = New Point(34, 135)
        LabelNama.Name = "LabelNama"
        LabelNama.Size = New Size(211, 32)
        LabelNama.TabIndex = 1
        LabelNama.Text = "Nama Mahasiswa :"
        ' 
        ' txtNama
        ' 
        txtNama.Location = New Point(300, 135)
        txtNama.Name = "txtNama"
        txtNama.Size = New Size(400, 39)
        txtNama.TabIndex = 2
        ' 
        ' LabelNilai
        ' 
        LabelNilai.AutoSize = True
        LabelNilai.Location = New Point(34, 196)
        LabelNilai.Name = "LabelNilai"
        LabelNilai.Size = New Size(196, 32)
        LabelNilai.TabIndex = 3
        LabelNilai.Text = "Masukkan Nilai : "
        ' 
        ' txtNilai
        ' 
        txtNilai.Location = New Point(304, 204)
        txtNilai.MaxLength = 3
        txtNilai.Name = "txtNilai"
        txtNilai.Size = New Size(200, 39)
        txtNilai.TabIndex = 4
        ' 
        ' btnTambah
        ' 
        btnTambah.Location = New Point(555, 204)
        btnTambah.Name = "btnTambah"
        btnTambah.Size = New Size(181, 41)
        btnTambah.TabIndex = 5
        btnTambah.Text = "Tambah Nilai"
        btnTambah.UseVisualStyleBackColor = True
        ' 
        ' Label1
        ' 
        Label1.AutoSize = True
        Label1.Location = New Point(43, 267)
        Label1.Name = "Label1"
        Label1.Size = New Size(153, 32)
        Label1.TabIndex = 6
        Label1.Text = "Daftar Nilai : "
        ' 
        ' ListBoxNilai
        ' 
        ListBoxNilai.FormattingEnabled = True
        ListBoxNilai.Location = New Point(300, 304)
        ListBoxNilai.Name = "ListBoxNilai"
        ListBoxNilai.Size = New Size(246, 132)
        ListBoxNilai.TabIndex = 7
        ' 
        ' Label2
        ' 
        Label2.BackColor = SystemColors.ActiveCaptionText
        Label2.Location = New Point(202, 286)
        Label2.Name = "Label2"
        Label2.Size = New Size(559, 2)
        Label2.TabIndex = 8
        ' 
        ' btnBacaFile
        ' 
        btnBacaFile.Location = New Point(202, 457)
        btnBacaFile.Name = "btnBacaFile"
        btnBacaFile.Size = New Size(240, 43)
        btnBacaFile.TabIndex = 9
        btnBacaFile.Text = "Baca File (.txt)"
        btnBacaFile.UseVisualStyleBackColor = True
        ' 
        ' btnHitung
        ' 
        btnHitung.Location = New Point(460, 457)
        btnHitung.Name = "btnHitung"
        btnHitung.Size = New Size(240, 43)
        btnHitung.TabIndex = 10
        btnHitung.Text = "Hitung Rata-rata"
        btnHitung.UseVisualStyleBackColor = True
        ' 
        ' lblGaris
        ' 
        lblGaris.BackColor = SystemColors.ActiveCaptionText
        lblGaris.Location = New Point(47, 512)
        lblGaris.Name = "lblGaris"
        lblGaris.Size = New Size(689, 2)
        lblGaris.TabIndex = 11
        ' 
        ' Label3
        ' 
        Label3.AutoSize = True
        Label3.Location = New Point(136, 541)
        Label3.Name = "Label3"
        Label3.Size = New Size(129, 32)
        Label3.TabIndex = 12
        Label3.Text = "Rata-rata : "
        ' 
        ' lblRata
        ' 
        lblRata.BorderStyle = BorderStyle.FixedSingle
        lblRata.Location = New Point(297, 536)
        lblRata.Name = "lblRata"
        lblRata.Size = New Size(145, 42)
        lblRata.TabIndex = 13
        lblRata.TextAlign = ContentAlignment.MiddleCenter
        ' 
        ' Label4
        ' 
        Label4.AutoSize = True
        Label4.Location = New Point(168, 599)
        Label4.Name = "Label4"
        Label4.Size = New Size(97, 32)
        Label4.TabIndex = 14
        Label4.Text = "Status : "
        ' 
        ' lblStatus
        ' 
        lblStatus.BorderStyle = BorderStyle.FixedSingle
        lblStatus.Location = New Point(297, 594)
        lblStatus.Name = "lblStatus"
        lblStatus.Size = New Size(145, 42)
        lblStatus.TabIndex = 15
        lblStatus.TextAlign = ContentAlignment.MiddleCenter
        ' 
        ' OpenFileDialog1
        ' 
        OpenFileDialog1.FileName = "OpenFileDialog1"
        ' 
        ' btnReset
        ' 
        btnReset.Location = New Point(550, 679)
        btnReset.Name = "btnReset"
        btnReset.Size = New Size(150, 46)
        btnReset.TabIndex = 16
        btnReset.Text = "Reset"
        btnReset.UseVisualStyleBackColor = True
        ' 
        ' btnHapus
        ' 
        btnHapus.Location = New Point(586, 304)
        btnHapus.Name = "btnHapus"
        btnHapus.Size = New Size(150, 46)
        btnHapus.TabIndex = 17
        btnHapus.Text = "Hapus Nilai"
        btnHapus.UseVisualStyleBackColor = True
        ' 
        ' Label5
        ' 
        Label5.AutoSize = True
        Label5.Location = New Point(98, 650)
        Label5.Name = "Label5"
        Label5.Size = New Size(158, 32)
        Label5.TabIndex = 18
        Label5.Text = "Jumlah Data :"
        ' 
        ' lblJumlah
        ' 
        lblJumlah.BorderStyle = BorderStyle.FixedSingle
        lblJumlah.Location = New Point(297, 650)
        lblJumlah.Name = "lblJumlah"
        lblJumlah.Size = New Size(145, 42)
        lblJumlah.TabIndex = 19
        lblJumlah.Text = "0"
        ' 
        ' Form1
        ' 
        AutoScaleDimensions = New SizeF(13F, 32F)
        AutoScaleMode = AutoScaleMode.Font
        ClientSize = New Size(774, 746)
        Controls.Add(lblJumlah)
        Controls.Add(Label5)
        Controls.Add(btnHapus)
        Controls.Add(btnReset)
        Controls.Add(lblStatus)
        Controls.Add(Label4)
        Controls.Add(lblRata)
        Controls.Add(Label3)
        Controls.Add(lblGaris)
        Controls.Add(btnHitung)
        Controls.Add(btnBacaFile)
        Controls.Add(Label2)
        Controls.Add(ListBoxNilai)
        Controls.Add(Label1)
        Controls.Add(btnTambah)
        Controls.Add(txtNilai)
        Controls.Add(LabelNilai)
        Controls.Add(txtNama)
        Controls.Add(LabelNama)
        Controls.Add(lblJudul)
        FormBorderStyle = FormBorderStyle.FixedSingle
        MaximizeBox = False
        Name = "Form1"
        StartPosition = FormStartPosition.CenterScreen
        Text = "Aplikasi Nilai Mahasiswa"
        ResumeLayout(False)
        PerformLayout()
    End Sub

    Friend WithEvents lblJudul As Label
    Friend WithEvents LabelNama As Label
    Friend WithEvents txtNama As TextBox
    Friend WithEvents LabelNilai As Label
    Friend WithEvents txtNilai As TextBox
    Friend WithEvents btnTambah As Button
    Friend WithEvents Label1 As Label
    Friend WithEvents ListBoxNilai As ListBox
    Friend WithEvents Label2 As Label
    Friend WithEvents btnBacaFile As Button
    Friend WithEvents btnHitung As Button
    Friend WithEvents lblGaris As Label
    Friend WithEvents Label3 As Label
    Friend WithEvents lblRata As Label
    Friend WithEvents Label4 As Label
    Friend WithEvents lblStatus As Label
    Friend WithEvents OpenFileDialog1 As OpenFileDialog
    Friend WithEvents btnReset As Button
    Friend WithEvents btnHapus As Button
    Friend WithEvents Label5 As Label
    Friend WithEvents lblJumlah As Label

End Class
