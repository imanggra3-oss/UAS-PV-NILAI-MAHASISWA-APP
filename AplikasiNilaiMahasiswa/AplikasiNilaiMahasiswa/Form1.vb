Public Class Form1
    'Untuk membuat program utama yaitu daftar nilai
    Dim daftarNilai As New List(Of Integer)
    'Fungsi menghitung nilai
    Sub HitungNilai()
        Dim total As Integer = 0
        Dim jumlah As Integer = daftarNilai.Count
        Dim rata As Double
        'Percabangan dalam fungsi yaitu jika belum mengisi kolom maka akan ditampilkan peringatan
        If jumlah = 0 Then
            MessageBox.Show("Belum ada nilai!", "Peringatan")
            Exit Sub
        End If

        For Each n As Integer In daftarNilai
            total += n
        Next
        'Fungsi percabangan untuk menentukan Grade dari nilai Lulus atau tidak lulus
        rata = total / jumlah
        lblRata.Text = rata.ToString("0.00")

        If rata >= 75 Then
            lblStatus.Text = "LULUS"
            lblStatus.ForeColor = Color.Green
        Else
            lblStatus.Text = "TIDAK LULUS"
            lblStatus.ForeColor = Color.Red
        End If
        lblJumlah.Text = daftarNilai.Count.ToString()

    End Sub
    'fungsi untuk tombol tambahkan nilai
    Private Sub btnTambah_Click(sender As Object, e As EventArgs) Handles btnTambah.Click
        Dim nilai As Integer

        If Integer.TryParse(txtNilai.Text, nilai) Then

            ' BATASI NILAI 0–100
            If nilai < 0 Or nilai > 100 Then
                MessageBox.Show("Nilai harus antara 0 sampai 100!")
                Exit Sub
            End If

            ' SIMPAN NILAI
            daftarNilai.Add(nilai)
            ListBoxNilai.Items.Add(nilai)

            ' AUTO HITUNG
            HitungNilai()

            ' RESET INPUT
            txtNilai.Clear()
            txtNilai.Focus()

        Else
            MessageBox.Show("Masukkan angka yang valid!")
        End If
    End Sub


    'Baca Text File
    Private Sub btnBacaFile_Click(sender As Object, e As EventArgs) Handles btnBacaFile.Click
        OpenFileDialog1.Filter = "Text File (*.txt)|*.txt"

        If OpenFileDialog1.ShowDialog() = DialogResult.OK Then
            daftarNilai.Clear()
            ListBoxNilai.Items.Clear()


            Dim lines() As String = IO.File.ReadAllLines(OpenFileDialog1.FileName)

            For Each line As String In lines
                Dim nilai As Integer
                If Integer.TryParse(line.Trim(), nilai) Then
                    daftarNilai.Add(nilai)
                    ListBoxNilai.Items.Add(nilai)
                End If
            Next
        End If
    End Sub

    'Tombol Hitung Rata-rata
    Private Sub btnHitung_Click(sender As Object, e As EventArgs) Handles btnHitung.Click
        HitungNilai()
    End Sub

    Private Sub btnHapus_Click(sender As Object, e As EventArgs) Handles btnHapus.Click
        If ListBoxNilai.SelectedIndex = -1 Then
            MessageBox.Show("Pilih nilai yang ingin dihapus!")
            Exit Sub
        End If

        Dim index As Integer = ListBoxNilai.SelectedIndex
        daftarNilai.RemoveAt(index)
        ListBoxNilai.Items.RemoveAt(index)
    End Sub

    Private Sub btnReset_Click(sender As Object, e As EventArgs) Handles btnReset.Click
        Dim jawab = MessageBox.Show(
            "Yakin mau reset semua data?",
            "Konfirmasi",
            MessageBoxButtons.YesNo,
            MessageBoxIcon.Question
        )

        If jawab = DialogResult.Yes Then
            daftarNilai.Clear()
            ListBoxNilai.Items.Clear()
            txtNama.Clear()


            lblRata.Text = "-"
            lblStatus.Text = "-"
            lblStatus.ForeColor = Color.Black

            txtNilai.Clear()
            txtNilai.Focus()
        End If
    End Sub

    Private Sub lblJumlah_Click(sender As Object, e As EventArgs) Handles lblJumlah.Click

    End Sub
    Private Sub txtNilai_TextChanged(sender As Object, e As EventArgs) Handles txtNilai.TextChanged

    End Sub

    Private Sub txtNama_TextChanged(sender As Object, e As EventArgs) Handles txtNama.TextChanged

    End Sub
End Class

