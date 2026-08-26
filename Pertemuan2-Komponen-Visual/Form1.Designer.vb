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
        lblNama = New Label()
        lblNIM = New Label()
        lblKOM = New Label()
        txtNIM = New TextBox()
        txtKOM = New TextBox()
        btnTampilkan = New Button()
        txtNama = New TextBox()
        btnHapus = New Button()
        btnKeluar = New Button()
        SuspendLayout()
        ' 
        ' lblNama
        ' 
        lblNama.AutoSize = True
        lblNama.Location = New Point(129, 89)
        lblNama.Name = "lblNama"
        lblNama.Size = New Size(45, 15)
        lblNama.TabIndex = 0
        lblNama.Text = "Nama :"
        ' 
        ' lblNIM
        ' 
        lblNIM.AutoSize = True
        lblNIM.Location = New Point(129, 129)
        lblNIM.Name = "lblNIM"
        lblNIM.Size = New Size(36, 15)
        lblNIM.TabIndex = 2
        lblNIM.Text = "NIM :"
        ' 
        ' lblKOM
        ' 
        lblKOM.AutoSize = True
        lblKOM.Location = New Point(129, 164)
        lblKOM.Name = "lblKOM"
        lblKOM.Size = New Size(39, 15)
        lblKOM.TabIndex = 3
        lblKOM.Text = "KOM :"
        ' 
        ' txtNIM
        ' 
        txtNIM.Location = New Point(185, 126)
        txtNIM.Name = "txtNIM"
        txtNIM.Size = New Size(100, 23)
        txtNIM.TabIndex = 4
        ' 
        ' txtKOM
        ' 
        txtKOM.Location = New Point(185, 164)
        txtKOM.Name = "txtKOM"
        txtKOM.Size = New Size(100, 23)
        txtKOM.TabIndex = 5
        ' 
        ' btnTampilkan
        ' 
        btnTampilkan.Location = New Point(195, 217)
        btnTampilkan.Name = "btnTampilkan"
        btnTampilkan.Size = New Size(75, 23)
        btnTampilkan.TabIndex = 6
        btnTampilkan.Text = "Tampilkan"
        btnTampilkan.UseVisualStyleBackColor = True
        ' 
        ' txtNama
        ' 
        txtNama.Location = New Point(185, 86)
        txtNama.Name = "txtNama"
        txtNama.Size = New Size(100, 23)
        txtNama.TabIndex = 1
        ' 
        ' btnHapus
        ' 
        btnHapus.Location = New Point(291, 217)
        btnHapus.Name = "btnHapus"
        btnHapus.Size = New Size(75, 23)
        btnHapus.TabIndex = 7
        btnHapus.Text = "Hapus"
        btnHapus.UseVisualStyleBackColor = True
        ' 
        ' btnKeluar
        ' 
        btnKeluar.Location = New Point(242, 255)
        btnKeluar.Name = "btnKeluar"
        btnKeluar.Size = New Size(75, 23)
        btnKeluar.TabIndex = 8
        btnKeluar.Text = "Keluar"
        btnKeluar.UseVisualStyleBackColor = True
        ' 
        ' Form1
        ' 
        AutoScaleDimensions = New SizeF(7F, 15F)
        AutoScaleMode = AutoScaleMode.Font
        ClientSize = New Size(800, 450)
        Controls.Add(btnKeluar)
        Controls.Add(btnHapus)
        Controls.Add(btnTampilkan)
        Controls.Add(txtKOM)
        Controls.Add(txtNIM)
        Controls.Add(lblKOM)
        Controls.Add(lblNIM)
        Controls.Add(txtNama)
        Controls.Add(lblNama)
        Name = "Form1"
        Text = "Profile Mahasiswa"
        ResumeLayout(False)
        PerformLayout()
    End Sub

    Friend WithEvents lblNama As Label
    Friend WithEvents lblNIM As Label
    Friend WithEvents lblKOM As Label
    Friend WithEvents txtNIM As TextBox
    Friend WithEvents txtKOM As TextBox
    Friend WithEvents btnTampilkan As Button
    Friend WithEvents txtNama As TextBox
    Friend WithEvents btnHapus As Button
    Friend WithEvents btnKeluar As Button

End Class
