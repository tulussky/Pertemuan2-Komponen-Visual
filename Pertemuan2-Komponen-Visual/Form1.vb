Public Class Form1
    Private Sub Label1_Click(sender As Object, e As EventArgs) Handles lblNama.Click

    End Sub

    Private Sub btnTampilkan_Click(sender As Object, e As EventArgs) Handles btnTampilkan.Click
        MessageBox.Show("Halo Selamat Datang " & vbCrLf &
                        "Nama   : " & txtNama.Text & vbCrLf &
                        "NIM   : " & txtNIM.Text & vbCrLf &
                        "KOM   : " & txtKOM.Text
        )
    End Sub

    Private Sub TextBox1_TextChanged(sender As Object, e As EventArgs) Handles txtNama.TextChanged

    End Sub

    Private Sub btnKeluar_Click(sender As Object, e As EventArgs) Handles btnKeluar.Click
        Me.Close()
    End Sub

    Private Sub btnHapus_Click(sender As Object, e As EventArgs) Handles btnHapus.Click
        txtNama.Clear()
        txtNIM.Clear()
        txtKOM.Clear()
    End Sub
End Class
