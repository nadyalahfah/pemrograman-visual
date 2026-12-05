# Pemrograman Visual

Dokumentasi ini berisi rangkuman materi untuk pertemuan mata kuliah/praktikum Pemrograman Visual

## Pertemuan 1: Pengenalan Pemrograman Visual

### 1.1 Apa itu Pemrograman Visual

Pemrograman visual adalah pendekatan dalam membangun aplikasi di mana sebagian besar proses pembuatan antarmuka (interface) dilakukan secara visual, yaitu dengan menempatkan dan mengatur objek atau komponen secara langsung pada sebuah form melalui antarmuka grafis (drag and drop), bukan dengan menuliskan kode program baris demi baris untuk mengatur tampilan.

Berbeda dengan pemrograman konvensional (tekstual) yang seluruh alur program termasuk tampilan harus ditulis dalam bentuk kode, pemrograman visual memisahkan dua hal:

- **Desain tampilan (interface)**: dibuat secara visual menggunakan komponen yang sudah disediakan oleh IDE (Integrated Development Environment), seperti tombol, label, kotak teks, dan lain-lain.
- **Logika program (behaviour)**: tetap ditulis menggunakan kode program, biasanya berupa respons terhadap suatu kejadian (event) yang terjadi pada komponen tersebut.

### 1.2 Konsep Event-Driven Programming

Pemrograman visual umumnya menganut konsep **event-driven programming** (pemrograman berbasis kejadian). Artinya, program tidak berjalan secara berurutan dari atas ke bawah seperti pemrograman prosedural biasa, melainkan menunggu suatu kejadian (event) terjadi, misalnya:

- Pengguna mengklik tombol (`Click`)
- Pengguna mengetik pada kotak teks (`TextChanged`)
- Form pertama kali ditampilkan (`Load`)

Setiap kejadian tersebut akan memicu (trigger) sebuah blok kode tertentu yang disebut **event handler**. Program akan bereaksi sesuai dengan event apa yang terjadi.

### 1.3 Komponen Utama dalam IDE Pemrograman Visual

Dalam IDE seperti Visual Studio, terdapat beberapa bagian penting yang perlu dipahami:

| Komponen | Fungsi |
|---|---|
| Form | Kanvas atau wadah utama tempat semua komponen antarmuka diletakkan |
| Toolbox | Kumpulan komponen (control) yang dapat ditambahkan ke form, misalnya Label, TextBox, Button |
| Properties Window | Tempat mengatur properti dari setiap komponen, seperti nama, warna, ukuran, teks default, dan lain-lain |
| Solution Explorer | Menampilkan struktur project, termasuk file form dan file kode |
| Code Editor | Tempat menuliskan kode program (event handler) untuk setiap komponen |

### 1.4 Komponen (Control) yang Umum Digunakan

Beberapa komponen dasar yang sering dipakai dalam pemrograman visual, khususnya di VB.NET:

- **Label**: menampilkan teks statis sebagai keterangan atau judul.
- **TextBox**: tempat pengguna memasukkan atau mengedit teks.
- **Button**: tombol yang dapat diklik untuk menjalankan suatu aksi tertentu.
- **Form**: jendela utama aplikasi tempat seluruh komponen diletakkan.

### 1.5 Bahasa dan Tools Pemrograman Visual

Beberapa bahasa dan tools yang mendukung pendekatan pemrograman visual antara lain:

- Visual Basic .NET (VB.NET)
- C# dengan Windows Forms atau WPF
- Delphi
- Java dengan NetBeans GUI Builder

Pada praktikum ini, bahasa yang digunakan adalah **Visual Basic .NET (VB.NET)** dengan platform **Windows Forms Application**.

### 1.6 Kelebihan dan Kekurangan Pemrograman Visual

**Kelebihan:**

- Lebih mudah dipelajari oleh pemula karena tampilan dapat dilihat langsung saat proses desain (WYSIWYG - What You See Is What You Get).
- Proses pembuatan antarmuka lebih cepat karena tinggal drag and drop komponen.
- Kode yang ditulis lebih fokus pada logika program, bukan pada perhitungan tata letak tampilan.

**Kekurangan:**

- Kode yang dihasilkan oleh IDE (seperti file designer) terkadang sulit dipahami jika dilihat langsung.
- Ketergantungan terhadap satu IDE tertentu, sehingga project bisa jadi kurang portable ke platform lain.
- Untuk aplikasi dengan tampilan yang sangat kompleks atau dinamis, pendekatan visual murni terkadang kurang fleksibel dibanding pendekatan berbasis kode penuh.

---

## Pertemuan 2: Studi Kasus Program Biodata Mahasiswa

Pada pertemuan kedua ini, materi diterapkan langsung melalui sebuah studi kasus program sederhana, yaitu **Form Biodata Mahasiswa**, yang dibuat menggunakan Visual Basic .NET (VB.NET). File program disimpan dalam `Form1.vb`.

### 2.1 Deskripsi Program

Program ini merupakan aplikasi Windows Forms sederhana yang berfungsi untuk menginput dan menampilkan biodata mahasiswa, yang terdiri dari:

- Nama
- NIM (Nomor Induk Mahasiswa)
- Komisi/Kelas (disingkat "Kom")

Program menyediakan tiga tombol aksi utama, yaitu untuk menampilkan data, menghapus data pada form, dan keluar dari aplikasi.

### 2.2 Daftar Komponen (Control) yang Digunakan

Berdasarkan kode program pada `Form1.vb`, dapat diketahui komponen-komponen yang digunakan pada form beserta fungsinya:

| Nama Komponen | Jenis Control | Fungsi |
|---|---|---|
| `lblNama` | Label | Menampilkan keterangan/label untuk kolom Nama |
| `lblNim` | Label | Menampilkan keterangan/label untuk kolom NIM |
| `lblKom` | Label | Menampilkan keterangan/label untuk kolom Komisi/Kelas |
| `txtNama` | TextBox | Tempat pengguna menginput nama |
| `txtNim` | TextBox | Tempat pengguna menginput NIM |
| `txtKom` | TextBox | Tempat pengguna menginput komisi/kelas |
| `btnTampilkan` | Button | Menampilkan biodata yang telah diinput melalui MessageBox |
| `btnHapus` | Button | Mengosongkan seluruh isi TextBox |
| `btnKeluar` | Button | Menutup aplikasi |
| `btnSubmit` | Button | Tombol tambahan yang tersedia pada form namun belum memiliki logika (kosong) |

### 2.3 Penjelasan Kode Program (`Form1.vb`)

Berikut adalah penjelasan setiap bagian kode program secara berurutan.

#### a. Deklarasi Class

```vb
Public Class Form1
```

Baris ini mendeklarasikan sebuah class bernama `Form1` yang merepresentasikan tampilan form yang sedang dibuat. Seluruh event handler dari komponen-komponen pada form ini akan diletakkan di dalam class ini.

#### b. Event Handler `Label1_Click` (untuk `lblNama`)

```vb
Private Sub Label1_Click(sender As Object, e As EventArgs) Handles lblNama.Click

End Sub
```

Kode ini akan dijalankan ketika label `lblNama` diklik. Pada program ini, blok kodenya masih kosong, artinya belum ada aksi yang terjadi saat label tersebut diklik. Event handler ini kemungkinan terbentuk otomatis oleh IDE saat komponen di-double click pada mode desain.

#### c. Event Handler `btnSubmit_Click`

```vb
Private Sub btnSubmit_Click(sender As Object, e As EventArgs)

End Sub
```

Method ini dimaksudkan untuk menangani event klik pada tombol `btnSubmit`. Namun perlu diperhatikan bahwa method ini **tidak memiliki klausa `Handles btnSubmit.Click`**, sehingga secara teknis method ini tidak terhubung (belum ter-binding) dengan tombol `btnSubmit` pada form, dan isinya pun masih kosong. Artinya, saat tombol ini diklik pada aplikasi, tidak ada aksi apa pun yang akan terjadi.

#### d. Event Handler `Form1_Load`

```vb
Private Sub Form1_Load(sender As Object, e As EventArgs) Handles MyBase.Load

End Sub
```

Event ini akan dipicu secara otomatis satu kali ketika form pertama kali dimuat atau ditampilkan ke layar (sebelum pengguna melakukan interaksi apa pun). Kata kunci `MyBase.Load` menunjukkan bahwa event ini berasal dari class induk (base class) dari `Form1`, yaitu class `Form` bawaan .NET Framework. Blok kode ini biasanya digunakan untuk melakukan inisialisasi awal, misalnya mengatur nilai default pada komponen, namun pada program ini isinya masih kosong.

#### e. Event Handler `TextBox1_TextChanged` (untuk `txtNama`)

```vb
Private Sub TextBox1_TextChanged(sender As Object, e As EventArgs) Handles txtNama.TextChanged

End Sub
```

Event ini akan terpicu setiap kali isi dari `txtNama` mengalami perubahan, misalnya saat pengguna mengetik atau menghapus karakter di dalamnya. Umumnya event ini digunakan untuk melakukan validasi input secara langsung (real time), namun pada program ini belum diberikan logika apa pun.

#### f. Event Handler `Label1_Click_1` (untuk `lblNim`) dan `Label1_Click_2` (untuk `lblKom`)

```vb
Private Sub Label1_Click_1(sender As Object, e As EventArgs) Handles lblNim.Click

End Sub

Private Sub Label1_Click_2(sender As Object, e As EventArgs) Handles lblKom.Click

End Sub
```

Kedua method ini serupa dengan `Label1_Click` sebelumnya, yaitu menangani event klik pada label `lblNim` dan `lblKom`. Penamaan `_1` dan `_2` muncul karena IDE secara otomatis menambahkan akhiran angka ketika nama method dasar (`Label1_Click`) sudah digunakan sebelumnya, agar tidak terjadi duplikasi nama method. Kedua blok ini juga masih kosong.

#### g. Event Handler `btnTampilkan_Click`

```vb
Private Sub btnTampilkan_Click(sender As Object, e As EventArgs) Handles btnTampilkan.Click
    MessageBox.Show("Halo" & vbCrLf &
                    "Nama : " & txtNama.Text & vbCrLf &
                    "Nim  : " & txtNim.Text & vbCrLf &
                    "Kom  : " & txtKom.Text & vbCrLf &
                    "Selamat Datang di Visual Basic")
End Sub
```

Ini merupakan bagian inti dari program. Method ini akan dijalankan ketika tombol `btnTampilkan` diklik. Penjelasan kodenya:

- `MessageBox.Show(...)` digunakan untuk menampilkan sebuah kotak dialog (pop up) yang berisi pesan kepada pengguna.
- Tanda `&` digunakan untuk menggabungkan (concatenate) beberapa string menjadi satu kalimat utuh.
- `vbCrLf` adalah konstanta yang merepresentasikan karakter ganti baris (carriage return + line feed), sehingga teks pada kotak dialog akan tertata rapi dalam beberapa baris, bukan menjadi satu baris panjang.
- `txtNama.Text`, `txtNim.Text`, dan `txtKom.Text` digunakan untuk mengambil nilai teks yang sedang diinput pengguna pada masing-masing TextBox.

Secara keseluruhan, method ini berfungsi untuk mengambil data yang sudah diinput pengguna pada TextBox, kemudian menampilkannya dalam bentuk pesan sapaan melalui kotak dialog.

#### h. Event Handler `btnHapus_Click`

```vb
Private Sub btnHapus_Click(sender As Object, e As EventArgs) Handles btnHapus.Click
    txtNama.Clear()
    txtNim.Clear()
    txtKom.Clear()
End Sub
```

Method ini dijalankan saat tombol `btnHapus` diklik. Fungsi `Clear()` digunakan untuk mengosongkan kembali isi dari TextBox `txtNama`, `txtNim`, dan `txtKom`, sehingga form kembali kosong dan siap digunakan untuk menginput data yang baru.

#### i. Event Handler `btnKeluar_Click`

```vb
Private Sub btnKeluar_Click(sender As Object, e As EventArgs) Handles btnKeluar.Click
    Me.Close()
End Sub
```

Method ini dijalankan saat tombol `btnKeluar` diklik. `Me` merujuk pada form yang sedang aktif (dalam hal ini `Form1` itu sendiri), sedangkan `Close()` adalah method bawaan untuk menutup form tersebut, yang secara otomatis akan mengakhiri aplikasi jika `Form1` merupakan form utama dari project.

#### j. Penutup Class

```vb
End Class
```

Baris ini menandai akhir dari deklarasi class `Form1`.

### 2.4 Alur Kerja Program Secara Keseluruhan

1. Aplikasi dijalankan, event `Form1_Load` terpicu untuk pertama kali (namun belum ada aksi karena masih kosong).
2. Pengguna mengetikkan Nama, NIM, dan Kom pada masing-masing TextBox.
3. Jika pengguna menekan tombol **Tampilkan**, maka data yang telah diinput akan ditampilkan dalam sebuah kotak dialog (MessageBox) berupa pesan sapaan.
4. Jika pengguna menekan tombol **Hapus**, maka seluruh isi TextBox akan dikosongkan kembali.
5. Jika pengguna menekan tombol **Keluar**, maka aplikasi akan ditutup.

## Pertemuan 3: Operator dan Struktur Kendali

Pada pertemuan ketiga, materi yang dipelajari adalah penggunaan operator dan struktur kendali pada Visual Basic .NET (VB.NET). Materi kemudian diterapkan pada sebuah program sederhana yang menerima input nilai ujian dan menampilkan gambar berdasarkan nilai yang dimasukkan.

Selain penggunaan `If`, `ElseIf`, dan `Else`, pada pertemuan ini juga dipelajari cara melakukan validasi input menggunakan `TryParse` serta membatasi karakter yang dapat dimasukkan ke dalam `TextBox` menggunakan event `KeyPress`.

### 3.1 Deskripsi Program

Program pada pertemuan ini digunakan untuk memasukkan nilai ujian dengan rentang 0 sampai 100. Setelah tombol input ditekan, program akan mengecek apakah nilai yang dimasukkan berupa angka dan apakah nilainya berada dalam rentang yang diperbolehkan.

Setelah nilai berhasil divalidasi, program akan menampilkan gambar yang berbeda berdasarkan nilai tersebut:

| Nilai    | Gambar  |
| -------- | ------- |
| 0 - 50   | `1.jpg` |
| 51 - 75  | `2.jpg` |
| 76 - 100 | `3.jpg` |

Gambar disimpan di dalam folder `Assets` pada project.

### 3.2 Struktur Kendali `If`, `ElseIf`, dan `Else`

Struktur `If` digunakan untuk membuat percabangan berdasarkan kondisi tertentu. Pada program ini, percabangan digunakan untuk menentukan gambar yang akan ditampilkan berdasarkan nilai ujian.

```vb
If nilaiUjian <= 50 Then
    picImage.Image = Image.FromFile("Assets\1.jpg")
ElseIf nilaiUjian <= 75 Then
    picImage.Image = Image.FromFile("Assets\2.jpg")
Else
    picImage.Image = Image.FromFile("Assets\3.jpg")
End If
```

Jika nilai kurang dari atau sama dengan 50, maka gambar `1.jpg` ditampilkan. Jika nilai lebih dari 50 tetapi masih kurang dari atau sama dengan 75, maka `2.jpg` ditampilkan. Selain kondisi tersebut, berarti nilai berada di atas 75 sehingga `3.jpg` ditampilkan.

### 3.3 Validasi Input dengan `Integer.TryParse`

Input dari `TextBox` pada dasarnya berupa data bertipe teks. Karena nilai ujian akan digunakan sebagai `Integer`, maka input perlu dikonversi terlebih dahulu.

Pada program digunakan:

```vb
Dim nilaiUjian As Integer

If Not Integer.TryParse(txtNilai.Text, nilaiUjian) Then
    MessageBox.Show("Masukkan dalam bentuk angka")
    txtNilai.Focus()
    Return
End If
```

`Integer.TryParse()` digunakan untuk mencoba mengubah isi `txtNilai` menjadi tipe data `Integer`.

Jika input bukan angka, hasil `TryParse` adalah `False`. Karena menggunakan `Not`, kondisi `If` menjadi benar sehingga program menampilkan pesan **"Masukkan dalam bentuk angka"**.

`txtNilai.Focus()` digunakan agar kursor kembali ke `TextBox` nilai sehingga pengguna dapat memperbaiki input. Sedangkan `Return` digunakan untuk menghentikan proses agar program tidak melanjutkan ke bagian berikutnya.

### 3.4 Membatasi Nilai dengan Operator Logika

Setelah memastikan input berupa angka, program juga membatasi nilai agar hanya menerima angka 0 sampai 100.

```vb
If nilaiUjian < 0 OrElse nilaiUjian > 100 Then
    MessageBox.Show("Masukkan nilai 0 - 100")
    txtNilai.Focus()
    Return
End If
```

Pada kondisi tersebut digunakan operator `OrElse`. Artinya, program akan masuk ke dalam `If` jika nilai kurang dari 0 **atau** nilai lebih dari 100.

Jadi, walaupun input sudah berupa angka, nilai seperti `-10` atau `150` tetap ditolak karena tidak sesuai dengan rentang nilai yang ditentukan.

### 3.5 Event `KeyPress`

Selain melakukan validasi ketika tombol Input ditekan, input juga dibatasi sejak pengguna mengetik di `TextBox`.

Event yang digunakan adalah `KeyPress`:

```vb
Private Sub txtNilai_KeyPress(sender As Object, e As KeyPressEventArgs) Handles txtNilai.KeyPress

    If Not Char.IsControl(e.KeyChar) AndAlso Not Char.IsDigit(e.KeyChar) Then
        e.Handled = True
    End If

End Sub
```

`KeyPress` merupakan event yang terjadi ketika pengguna menekan sebuah tombol keyboard pada `TextBox`.

Pada program ini, event tersebut digunakan agar `txtNilai` hanya dapat menerima karakter yang sesuai dengan kebutuhan input nilai.

### 3.6 Penggunaan `KeyChar`

Pada event `KeyPress` terdapat `e.KeyChar`.

`KeyChar` digunakan untuk mendapatkan karakter yang sedang ditekan oleh pengguna. Karakter tersebut kemudian dapat diperiksa menggunakan fungsi dari `Char`.

Contohnya:

```vb
Char.IsDigit(e.KeyChar)
```

Kode tersebut digunakan untuk mengecek apakah karakter yang ditekan merupakan angka.

Pada program digunakan:

```vb
If Not Char.IsControl(e.KeyChar) AndAlso Not Char.IsDigit(e.KeyChar) Then
    e.Handled = True
End If
```

Artinya, jika karakter yang ditekan bukan karakter kontrol dan bukan angka, maka input tersebut akan ditolak.

`e.Handled = True` digunakan untuk memberitahu program bahwa input tersebut sudah ditangani sehingga karakter tidak dimasukkan ke dalam `TextBox`.

Karakter kontrol tetap diperbolehkan karena pengguna masih perlu melakukan hal seperti menghapus karakter menggunakan Backspace.

### 3.7 `IsDigit` dan `IsLetter`

Pada validasi menggunakan `KeyPress`, fungsi `Char` dapat digunakan untuk memeriksa jenis karakter.

Beberapa fungsi yang dipelajari antara lain:

* `Char.IsDigit()` → mengecek apakah karakter merupakan angka.
* `Char.IsLetter()` → mengecek apakah karakter merupakan huruf.
* `Char.IsControl()` → mengecek apakah karakter merupakan karakter kontrol seperti Backspace.

Contoh jika sebuah `TextBox` hanya ingin menerima huruf:

```vb
If Not Char.IsControl(e.KeyChar) AndAlso Not Char.IsLetter(e.KeyChar) Then
    e.Handled = True
End If
```

Dengan cara tersebut, karakter angka dapat ditolak dan `TextBox` hanya menerima huruf serta karakter kontrol.

Jadi, penggunaan `IsDigit` atau `IsLetter` disesuaikan dengan jenis data yang ingin dimasukkan ke dalam `TextBox`.

### 3.8 Pengaturan Gambar pada `PictureBox`

Program juga menggunakan `PictureBox` dengan nama `picImage` untuk menampilkan gambar berdasarkan nilai yang dimasukkan.

Gambar yang digunakan berada di folder:

```text
Assets
├── 1.jpg
├── 2.jpg
└── 3.jpg
```

Pada pengaturan `PictureBox`, gambar dapat dibuat menyesuaikan ukuran area menggunakan properti `SizeMode`.

Salah satu pengaturan yang digunakan adalah:

```text
SizeMode = Zoom
```

`Zoom` membuat gambar menyesuaikan ukuran `PictureBox` dengan tetap mempertahankan perbandingan ukuran gambar, sehingga gambar tidak terlihat terlalu melebar atau gepeng.

### 3.9 Pengaturan `Copy to Output Directory`

File gambar yang digunakan program perlu tersedia ketika aplikasi dijalankan. Oleh karena itu, file gambar pada folder `Assets` dapat diatur agar ikut disalin ke folder output project.

Pada Properties file gambar dapat digunakan:

```text
Copy to Output Directory = Copy if newer
```

`Copy if newer` berarti file akan disalin ke folder output jika file tersebut belum ada atau versi file di project lebih baru daripada file yang sudah ada di folder output.

Pengaturan ini membantu memastikan file gambar seperti `1.jpg`, `2.jpg`, dan `3.jpg` tetap tersedia ketika program dijalankan.

### 3.10 Alur Kerja Program

Alur program pada pertemuan ketiga adalah:

1. Pengguna memasukkan nilai pada `txtNilai`.
2. Event `KeyPress` memeriksa karakter yang diketik.
3. Karakter selain angka dan karakter kontrol akan ditolak.
4. Ketika tombol Input ditekan, `Integer.TryParse()` memeriksa apakah input dapat diubah menjadi angka.
5. Jika bukan angka, program menampilkan pesan kesalahan.
6. Jika berupa angka, program mengecek apakah nilai berada pada rentang 0 sampai 100.
7. Jika nilai tidak sesuai, program menampilkan pesan kesalahan.
8. Jika nilai valid, struktur `If`, `ElseIf`, dan `Else` menentukan gambar yang akan ditampilkan.
9. Gambar ditampilkan melalui `PictureBox`.

### 3.11 Kesimpulan

Pada pertemuan ketiga, selain mempelajari operator dan struktur kendali, dipelajari juga cara membuat input menjadi lebih terkontrol. `TryParse` digunakan untuk memastikan data dapat diproses sebagai angka, sedangkan `KeyPress`, `KeyChar`, `IsDigit`, dan `IsLetter` dapat digunakan untuk membatasi karakter yang boleh dimasukkan pengguna.

Penggunaan `If`, `ElseIf`, dan `Else` kemudian digunakan untuk menentukan hasil berdasarkan nilai yang dimasukkan. Pada bagian gambar, `PictureBox` digunakan untuk menampilkan hasil dan pengaturan `Zoom` digunakan agar gambar menyesuaikan area tampilannya.

## Tugas 1 - Aplikasi Login dan Perhitungan Pajak

Project ini merupakan tugas Pemrograman Visual menggunakan **VB.NET Windows Forms** yang terdiri dari dua form, yaitu `FrmLogin` dan `FrmPajak`.

### Materi yang Digunakan

- Windows Forms dan komponen visual: `Label`, `TextBox`, `ComboBox`, `PictureBox`, dan `Button`
- Event `Click`, `KeyPress`, dan `SelectedIndexChanged`
- Validasi input menggunakan `Char.IsLetter`, `Char.IsDigit`, `Decimal.TryParse`
- Percabangan `If...Then...ElseIf...Else`
- Perpindahan antar form menggunakan `Show()`, `Hide()`, dan `Close()`
- Mengosongkan input menggunakan `Clear()`
- Mengembalikan fokus menggunakan `Focus()`
- Menampilkan pesan menggunakan `MessageBox.Show()`

### Form Login

`FrmLogin` digunakan untuk login berdasarkan **role, nama, dan NIM**. Role yang tersedia adalah `Staff` dan `Manager`. Gambar pada `PictureBox` berubah sesuai role yang dipilih.

Data login:
- Staff: `Nadya` - `241712051`
- Manager: `Mingyu` - `241712000`

Input nama dibatasi menggunakan `KeyPress`, sedangkan proses login memeriksa kesesuaian role, nama, dan NIM.

### Form Pajak

`FrmPajak` digunakan untuk menghitung pajak berdasarkan pendapatan.

| Pendapatan | Pajak |
|---|---:|
| ≤ Rp5.000.000 | 0% |
| ≤ Rp30.000.000 | 10% |
| ≤ Rp100.000.000 | 20% |
| > Rp100.000.000 | 30% |

Rumus:

```text
Pajak = Pendapatan × Persentase Pajak
```

## Pertemuan 4: Struktur Perulangan

### Tujuan
Mempelajari penggunaan struktur perulangan `For` pada VB.NET untuk menampilkan data berdasarkan nilai awal dan nilai akhir

### Materi
- Perulangan `For`
- `Step -1` untuk perulangan menurun
- `Integer.TryParse()` untuk validasi input angka
- Event `KeyPress` untuk membatasi input
- `ListBox` untuk menampilkan hasil
- `If...Else` untuk menentukan arah perulangan

### Komponen
- `txtNilaiAwal` → input nilai awal
- `txtNilaiAkhir` → input nilai akhir
- `btnInput` → menjalankan perulangan
- `lstHasil` → menampilkan hasil

### Validasi Input
Input diperiksa menggunakan `Integer.TryParse()` agar hanya data berupa angka yang dapat diproses

```vb
If Not Integer.TryParse(txtNilaiAwal.Text, nilaiAwal) Then
    MessageBox.Show("Masukkan angka yang valid!")
    txtNilaiAwal.Focus()
    Return
End If
```

Event `KeyPress` juga digunakan agar TextBox hanya menerima angka.

```vb
If Not Char.IsControl(e.KeyChar) AndAlso Not Char.IsDigit(e.KeyChar) Then
    e.Handled = True
End If
```

### Perulangan

Jika nilai awal lebih kecil dari nilai akhir, program menggunakan perulangan biasa:

```vb
For i As Integer = nilaiAwal To nilaiAkhir
    lstHasil.Items.Add(i)
Next
```

Jika nilai awal lebih besar, digunakan `Step -1`:

```vb
For i As Integer = nilaiAwal To nilaiAkhir Step -1
    lstHasil.Items.Add(i)
Next
```

Sebelum menampilkan hasil baru, data pada `ListBox` dikosongkan menggunakan:

```vb
lstHasil.Items.Clear()
```

### Alur Program

1. Masukkan nilai awal dan nilai akhir
2. Program melakukan validasi input
3. Program menentukan apakah perulangan naik atau turun
4. Perulangan `For` dijalankan
5. Hasil ditampilkan pada `ListBox`.

### Contoh

Input `1` sampai `5` menghasilkan:

```text
1
2
3
4
5
```

Input `5` sampai `1` menghasilkan:

```text
5
4
3
2
1
```

## Pertemuan 5: Fungsi dan Array

### Tujuan
Mempelajari penggunaan Function, Sub, array 1 dimensi, array 2 dimensi, dan `KeyPress` pada VB.NET.

### Materi
Pada pertemuan ini dipelajari:
- Function dan Sub
- Parameter dan `Return`
- Array 1 dimensi
- Array 2 dimensi
- `MessageBox.Show()`
- `KeyPress`
- `Char.IsControl()`
- `Char.IsDigit()`
- `e.Handled`

### 1. Module `ModArray`

`ModArray` digunakan untuk menyimpan Sub, Function, dan array yang dapat dipanggil dari Form.

```vb
Module ModArray

    Public Sub TampilkanPesan(nama As Integer)
        MessageBox.Show("halo " & nama)
    End Sub

    Function Hitung(panjang As Integer, lebar As Integer) As Integer
        If panjang <= 50 Then
            Return (2 * panjang) + (2 * lebar)
        Else
            Return panjang * lebar
        End If
    End Function

    Public nilai() As Integer = {50, 60, 70, 80, 90}

    Public nilai2D(,) As Integer = {
        {55, 58, 65},
        {10, 20, 82},
        {84, 86, 90}
    }

End Module
```

`TampilkanPesan()` merupakan Sub yang digunakan untuk menampilkan pesan menggunakan `MessageBox.Show()`. Parameter `nama` digunakan untuk menerima nilai yang akan ditampilkan.

`Function Hitung()` mempunyai dua parameter yaitu `panjang` dan `lebar`, kemudian mengembalikan nilai menggunakan `Return`. Jika `panjang <= 50`, maka perhitungannya menggunakan `(2 * panjang) + (2 * lebar)`. Jika kondisi tidak terpenuhi, maka menggunakan `panjang * lebar`.

### 2. Array 1 Dimensi

```vb
Public nilai() As Integer = {50, 60, 70, 80, 90}
```

Array `nilai` digunakan untuk menyimpan beberapa angka dalam satu variabel. Karena indeks dimulai dari 0, maka `nilai(0)` berisi 50 sampai `nilai(4)` berisi 90.

Contoh:
- `nilai(0) = 50`
- `nilai(1) = 60`
- `nilai(2) = 70`
- `nilai(3) = 80`
- `nilai(4) = 90`

### 3. Array 2 Dimensi

```vb
Public nilai2D(,) As Integer = {
    {55, 58, 65},
    {10, 20, 82},
    {84, 86, 90}
}
```

Array 2 dimensi memiliki baris dan kolom sehingga bentuknya seperti tabel.

|   |   |   |
|---|---|---|
| 55| 58| 65|
| 10| 20| 82|
| 84| 86| 90|

Pengambilan datanya menggunakan indeks baris dan kolom. Contohnya `nilai2D(1, 2)` berarti mengambil data pada baris indeks 1 dan kolom indeks 2, yaitu 82.

### 4. Form FrmArray

Form menggunakan beberapa komponen yaitu:
- `txtPanjang` untuk input panjang
- `txtLebar` untuk input lebar
- `btnTampil` untuk menjalankan proses
- `lstNilai` untuk menampilkan data
- `lblPanjang` dan `lblLebar` sebagai label

Komponen tersebut dibuat pada `FrmArray.Designer.vb`.

### 5. Event btnTampil_Click

```vb
Private Sub btnTampil_Click(sender As Object, e As EventArgs) Handles btnTampil.Click
    'MessageBox.Show(Hitung(txtPanjang.Text, txtLebar.Text))
    'MessageBox.Show(nilai(50))
    'lstNilai.Items.Add(nilai(5))
    'For i As Integer = 0 To nilai.Length - 1
    '    lstNilai.Items.Add(nilai(i))
    MessageBox.Show(nilai2D(1, 2))
End Sub
```

Kode ini dijalankan ketika tombol `btnTampil` diklik. Beberapa baris diberi tanda `'` yang berarti komentar, sehingga tidak dijalankan. Baris tersebut merupakan contoh percobaan untuk memanggil Function, mengambil nilai array, dan menampilkan isi array menggunakan `For` ke dalam `ListBox`.

Kode yang aktif adalah:
```vb
MessageBox.Show(nilai2D(1, 2))
```

Kode tersebut mengambil nilai dari array 2 dimensi pada indeks (1, 2) dan menampilkannya menggunakan `MessageBox`. Hasilnya adalah 82.

### 6. KeyPress pada txtPanjang

```vb
Private Sub txtPanjang_KeyPress(sender As Object, e As KeyPressEventArgs) Handles txtPanjang.KeyPress
    If Not Char.IsControl(e.KeyChar) AndAlso Not Char.IsDigit(e.KeyChar) Then
        e.Handled = True
    End If
End Sub
```

Kode ini digunakan untuk membatasi input pada `txtPanjang`. `Char.IsControl()` digunakan untuk mengecek karakter kontrol seperti Backspace, sedangkan `Char.IsDigit()` digunakan untuk mengecek apakah karakter yang dimasukkan berupa angka. Jika bukan karakter kontrol dan bukan angka, maka `e.Handled = True` akan menolak input tersebut.

### 7. KeyPress pada txtLebar

```vb
Private Sub txtLebar_KeyPress(sender As Object, e As KeyPressEventArgs) Handles txtLebar.KeyPress
    If Not Char.IsControl(e.KeyChar) AndAlso Not Char.IsDigit(e.KeyChar) Then
        e.Handled = True
    End If
End Sub
```

Kode ini mempunyai fungsi yang sama seperti pada `txtPanjang`, yaitu membatasi input agar hanya menerima angka dan karakter kontrol.

### Kesimpulan

Pada pertemuan ini dipelajari cara menggunakan Sub dan Function, termasuk penggunaan parameter dan Return. Selain itu, dipelajari array 1 dimensi dan array 2 dimensi untuk menyimpan beberapa data serta cara mengambil data berdasarkan indeks. Pada Form juga digunakan KeyPress untuk membatasi input agar hanya menerima angka

## Pertemuan 6 - Database

### Deskripsi
Project ini merupakan implementasi database menggunakan VB.NET Windows Forms yang terhubung dengan PostgreSQL melalui Supabase. Project ini digunakan untuk menampilkan dan menambahkan data mahasiswa.

### Fitur
- Tes koneksi database
- Menampilkan data mahasiswa
- Menambahkan data mahasiswa

### Struktur File
- `Form1.vb` → mengatur tampilan dan proses pada form.
- `ModDatabase.vb` → mengatur koneksi ke database.
- `ModFunction.vb` → berisi fungsi untuk mengambil dan menjalankan data.
- `ModQuery.vb` → berisi query untuk menambah dan menampilkan data.
- `appsettings.json` → menyimpan konfigurasi koneksi database.

## Tugas 7: Aplikasi Peminjaman Buku (Perpustakaan)

Project ini merupakan tugas Pemrograman Visual menggunakan **VB.NET Windows Forms** untuk mencatat transaksi peminjaman buku di perpustakaan. Aplikasi ini dibuat untuk menggantikan pencatatan manual agar terhindar dari kesalahan ketik kode buku, lupa menghitung tanggal kembali, dan mencegah buku yang sama dipinjam dua kali secara bersamaan.

### Materi yang Digunakan
- **Komponen Windows Forms:** `TextBox`, `ComboBox`, `Button`, `ListBox`, dan `ErrorProvider`.
- **Validasi Input:** `Integer.TryParse`, fungsi `Char.IsDigit`, dan pemotongan string (`Substring`).
- **Struktur Data:** `List(Of String)` untuk menyimpan daftar kode buku yang sedang dipinjam.
- **Penanganan File & Error:** `StreamWriter`, `System.IO.Path`, serta `Try...Catch...Finally` dengan dua tipe exception (`IOException` dan `UnauthorizedAccessException`).

### Daftar Komponen (Control) yang Digunakan
| Nama Komponen | Jenis Control | Fungsi |
|---|---|---|
| `lblJudulForm` | Label | Menampilkan judul form "Peminjaman Buku" |
| `txtKodeBuku` | TextBox | Tempat input kode buku (format: BK + 4 digit) |
| `txtJudul` | TextBox | Tempat input judul buku |
| `cboKategori` | ComboBox | Memilih kategori buku (Fiksi, Nonfiksi, Referensi, Majalah) |
| `txtNamaPeminjam` | TextBox | Tempat input nama peminjam |
| `txtLamaPinjam` | TextBox | Tempat input durasi pinjam (dalam hari) |
| `btnPinjam` | Button | Mencatat peminjaman ke dalam ListBox |
| `btnBersihkan` | Button | Mengosongkan form |
| `lstPeminjaman` | ListBox | Menampilkan daftar buku yang sedang dipinjam |
| `btnEkspor` | Button | Menyimpan daftar peminjaman ke file CSV |
| `lblStatus` | Label | Menampilkan jumlah peminjaman saat ini |
| `errPinjam` | ErrorProvider | Menampilkan ikon error merah jika input salah |

### Penjelasan Kode Program (`FormPeminjaman.vb`)

#### a. Validasi Terpusat (`Function ValidasiInput()`)
Berbeda dengan pendekatan yang menghentikan program di error pertama, fungsi ini memeriksa **semua** isian sekaligus. Jika ada yang salah, fungsi akan memberikan pesan pada `errPinjam` dan mengembalikan nilai `False`.
- **Kode Buku:** Menggunakan fungsi `KodeBukuValid` dari Module. Lalu dicek menggunakan `List.Contains(kode)` untuk memastikan buku tidak sedang dipinjam (`ElseIf kodeTerpinjam.Contains(kode) Then`).
- **Lama Pinjam:** Menggunakan `Integer.TryParse`. Jika bukan angka, atau angkanya kurang dari 1 / lebih dari 14, maka akan muncul error.
- **Tanpa MessageBox:** Sesuai aturan, error validasi hanya ditampilkan lewat ikon merah `ErrorProvider` di samping kotak input yang salah.

#### b. Tombol Pinjam (`btnPinjam_Click`)
Saat tombol diklik, program memanggil `ValidasiInput()`. Jika lolos, program mengambil data, menghitung tanggal kembali dengan `Date.Today.AddDays(lama).ToString("dd/MM/yyyy")`, lalu memasukkannya ke `lstPeminjaman` dengan format:
`BK0012 | Laskar Pelangi | Fiksi | Rina Lubis | 7 hari | kembali 28/10/2026`
Setelah itu, kode buku dimasukkan ke `kodeTerpinjam.Add(kode)` agar tidak bisa dipinjam dua kali, dan `lblStatus` diperbarui.

#### c. Tombol Ekspor (`btnEkspor_Click`)
Fitur ini menyimpan isi `lstPeminjaman` ke file `peminjaman.csv` di folder Documents. 
- Jika list kosong, program akan menampilkan pesan dan tidak membuat file.
- Proses penulisan file dibungkus dengan `Try...Catch...Finally`.
- `Catch ex As IOException` menangani error jika file sedang dibuka oleh program lain (misalnya Excel).
- `Catch ex As UnauthorizedAccessException` menangani error jika sistem menolak akses penulisan file.
- `Finally` memastikan `writer.Close()` selalu dieksekusi, apapun yang terjadi.

#### d. Tantangan Tambahan (Validating & Module)
- **Module `ModValidasi`:** Fungsi `KodeBukuValid` dipindahkan ke Module agar bisa dipanggil dari mana saja. Fungsi ini mengecek panjang string harus 6, diawali "BK", dan 4 karakter sisanya adalah angka.
- **Event `Validating`:** Pada `txtKodeBuku`, jika user mengetik format yang salah lalu pindah ke kotak lain, error akan langsung muncul tanpa harus menekan tombol Pinjam. Tidak menggunakan `e.Cancel = True` agar user tetap bisa pindah kotak.

### Alur Kerja Program
1. Pengguna mengisi form peminjaman.
2. Saat tombol **Pinjam** diklik, `ValidasiInput()` dijalankan.
3. Jika ada kesalahan, ikon merah muncul di samping input yang salah.
4. Jika valid, data dimasukkan ke ListBox, tanggal kembali dihitung otomatis, dan form dikosongkan.
5. Pengguna bisa menekan **Ekspor CSV** untuk menyimpan data ke file teks. Jika file sedang dibuka di Excel, program akan menampilkan pesan error yang ramah dan tidak *crash*.


## Tugas 8: Aplikasi Inventaris Buku Perpustakaan

Project ini merupakan tugas lanjutan untuk mengelola inventaris buku menggunakan **DataTable di memori** (tanpa database eksternal). Aplikasi ini memungkinkan penambahan buku baru, pencarian gabungan (teks & kategori), dan melihat ringkasan stok secara *real-time*.

### Materi yang Digunakan
- **Struktur Data:** `DataTable`, `DataColumn`, `DataRow`, `BindingSource`.
- **Komponen Windows Forms:** `DataGridView`, `ComboBox`, `CheckBox`, `TextBox`, `Label`, dan `ErrorProvider`.
- **Filter & Pencarian:** Ekspresi `Filter` pada `BindingSource` dengan logika `AND` dan `LIKE`.
- **Perulangan:** `For Each` untuk membaca baris DataTable dan DataGridView.

### Daftar Komponen (
2. Pengguna mengisi form input dan klik **Tambah**. Data langsung masuk ke tabel tanpa me-refresh form.
3. Jika kode buku digandakan, ErrorProvider muncul.
4. Pengguna mengetik kata kunci pencarian, atau mengganti filter kategori, atau mencentang "Hanya stok habis".
5. Grid langsung menyaring data sesuai kriteria (menggabungkan teks dan kategori).
6. Label `lblJumlah` dan `lblTotalStok` otomatis berubah menyesuaikan data yang sedang tampil.

## Responsi Praktik Pemrograman Visual - Kasir Fotokopi

### Deskripsi Aplikasi
Aplikasi ini adalah program kasir sederhana untuk usaha fotokopi yang dibuat menggunakan VB.NET (Windows Forms App .NET Framework). Aplikasi ini mencatat pesanan pelanggan, memberikan diskon 10% untuk pembelian 100 lembar ke atas, menghitung subtotal, dan menghitung total bayar secara otomatis.

### Fitur Aplikasi
1. Memilih layanan (Fotokopi, Print Hitam Putih, Print Warna, Jilid) beserta harga per lembarnya.
2. Validasi input (layanan harus dipilih, jumlah harus berupa angka 1-1000).
3. Menghitung diskon dan subtotal secara otomatis.
4. Menggabungkan pesanan dengan layanan yang sama (tidak membuat baris baru, melainkan menambah jumlahnya).
5. Fitur "Transaksi Baru" dengan konfirmasi untuk mengosongkan tabel dan mereset total.

## Tugas 5: Aplikasi Perhitungan Biaya Laundry

Project ini merupakan tugas Pemrograman Visual menggunakan **VB.NET Windows Forms** untuk menghitung biaya laundry berdasarkan berat pakaian, jenis layanan, dan status pelanggan.

### Materi yang Digunakan

- Module, Function, dan Sub.
- Array 1 dimensi untuk menyimpan jenis layanan dan harga.
- Parameter dan `Return` pada Function.
- Percabangan `If...Then...Else`.
- `Decimal.TryParse()` untuk validasi input.
- `CultureInfo` untuk format mata uang Rupiah.

### Daftar Komponen (Control) yang Digunakan

| Nama Komponen | Jenis Control | Fungsi |
|---|---|---|
| `txtNama` | TextBox | Tempat input nama pelanggan |
| `txtBerat` | TextBox | Tempat input berat pakaian |
| `cmbLayanan` | ComboBox | Memilih jenis layanan laundry |
| `rbMember` | RadioButton | Memilih status member |
| `rbNonMember` | RadioButton | Memilih status non-member |
| `btnHitung` | Button | Menghitung biaya laundry |
| `btnReset` | Button | Mengosongkan input dan hasil |
| `btnKeluar` | Button | Menutup aplikasi |
| `lblSubtotal` | Label | Menampilkan subtotal biaya |
| `lblDiskon` | Label | Menampilkan jumlah diskon |
| `lblTotal` | Label | Menampilkan total pembayaran |

### Ketentuan Tarif Laundry

| Jenis Layanan | Harga/kg |
|---|---:|
| Reguler | Rp7.000 |
| Express | Rp12.000 |
| Premium | Rp15.000 |

Pelanggan dengan status member mendapatkan diskon sebesar 10%, sedangkan pelanggan non-member tidak mendapatkan diskon.

### Penjelasan Kode Program

#### a. Module `LaundryModule`

Module digunakan untuk menyimpan array jenis layanan, harga, serta fungsi perhitungan biaya laundry.

```vb
Public ReadOnly JenisLayanan As String() = {
    "Reguler", "Express", "Premium"
}

Public ReadOnly HargaLayanan As Decimal() = {
    7000D, 12000D, 15000D
}
```

Kedua array memiliki indeks yang saling berhubungan. Indeks jenis layanan digunakan untuk mengambil harga yang sesuai.

#### b. Function `HitungSubtotal`

```vb
Public Function HitungSubtotal(berat As Decimal,
                              indexLayanan As Integer) As Decimal
    Return berat * HargaLayanan(indexLayanan)
End Function
```

Function ini digunakan untuk menghitung subtotal berdasarkan berat pakaian dan harga layanan yang dipilih.

#### c. Function `HitungDiskon`

```vb
Public Function HitungDiskon(subtotal As Decimal,
                            isMember As Boolean) As Decimal
    If isMember Then
        Return subtotal * 0.1D
    End If

    Return 0D
End Function
```

Percabangan digunakan untuk menentukan apakah pelanggan mendapatkan diskon berdasarkan status member.

#### d. Function `HitungTotal`

Total pembayaran diperoleh dari subtotal dikurangi diskon.

```vb
Public Function HitungTotal(subtotal As Decimal,
                           diskon As Decimal) As Decimal
    Return subtotal - diskon
End Function
```

#### e. Validasi Input

Nama pelanggan diperiksa menggunakan `String.IsNullOrWhiteSpace()`, sedangkan berat pakaian diperiksa menggunakan `Decimal.TryParse()` agar hanya angka yang lebih besar dari nol dapat diproses.

### Alur Kerja Program

1. Pengguna memasukkan nama dan berat pakaian.
2. Pengguna memilih jenis layanan dan status pelanggan.
3. Program melakukan validasi input.
4. Subtotal, diskon, dan total pembayaran dihitung melalui Function pada Module.
5. Hasil perhitungan ditampilkan pada Label dengan format Rupiah.
6. Tombol Reset digunakan untuk mengosongkan form.

### Kesimpulan

Pada tugas ini dipelajari penggunaan Module, Function, array, dan percabangan dalam perhitungan biaya laundry. Pemisahan logika perhitungan ke dalam Module membuat kode program lebih terstruktur dan dapat digunakan kembali.

---

## Pertemuan 7: Validasi Input dan Penanganan Kesalahan

### Tujuan

Mempelajari cara melakukan validasi input pengguna dan menangani kesalahan pada aplikasi Windows Forms agar program dapat berjalan dengan baik ketika menerima data yang tidak sesuai.

### Materi

- `String.IsNullOrWhiteSpace()`
- `Integer.TryParse()`
- Regular Expression (`Regex`)
- `ErrorProvider`
- Event `Validating`
- `CancelEventArgs`
- `Try...Catch...Finally`
- `MessageBox.Show()`

### Deskripsi Program

Pada pertemuan ini dibuat aplikasi Form Pendaftaran Mahasiswa yang digunakan untuk memvalidasi data mahasiswa sebelum diproses oleh sistem.

### Daftar Komponen (Control) yang Digunakan

| Nama Komponen | Jenis Control | Fungsi |
|---|---|---|
| `txtNIM` | TextBox | Tempat input NIM mahasiswa |
| `txtNama` | TextBox | Tempat input nama lengkap |
| `txtEmail` | TextBox | Tempat input alamat email |
| `txtTelepon` | TextBox | Tempat input nomor telepon |
| `txtUsia` | TextBox | Tempat input usia |
| `cmbProdi` | ComboBox | Memilih program studi |
| `rbLaki` | RadioButton | Memilih jenis kelamin laki-laki |
| `rbPerempuan` | RadioButton | Memilih jenis kelamin perempuan |
| `txtAlamat` | TextBox | Tempat input alamat mahasiswa |
| `chkPersetujuan` | CheckBox | Menyetujui kebenaran data |
| `btnDaftar` | Button | Memproses pendaftaran |
| `btnReset` | Button | Mengosongkan seluruh input |
| `btnKeluar` | Button | Menutup aplikasi |
| `lblStatus` | Label | Menampilkan status pendaftaran |
| `epValidasi` | ErrorProvider | Menampilkan indikator kesalahan input |

### Penjelasan Kode Program (`Form1.vb`)

#### a. Validasi Input

Function `ValidasiInput()` digunakan untuk memeriksa seluruh data yang dimasukkan pengguna.

| Input | Ketentuan Validasi |
|---|---|
| NIM | Terdiri dari 9 angka |
| Nama | Tidak boleh kosong |
| Email | Menggunakan format email yang valid |
| Nomor telepon | 10–13 angka dan diawali 08 |
| Usia | Berada pada rentang 16–65 tahun |
| Program studi | Wajib dipilih |
| Jenis kelamin | Wajib dipilih |
| Alamat | Tidak boleh kosong |
| Persetujuan | Wajib dicentang |

#### b. Penggunaan Regular Expression

Regular Expression digunakan untuk memeriksa pola atau format data tertentu.

```vb
If Not Regex.IsMatch(txtNIM.Text.Trim(), "^[0-9]{9}$") Then
    epValidasi.SetError(txtNIM, "NIM harus terdiri dari 9 angka.")
    valid = False
End If
```

Pola `^[0-9]{9}$` memastikan bahwa NIM hanya terdiri dari sembilan karakter angka.

#### c. Penggunaan ErrorProvider

`ErrorProvider` digunakan untuk menampilkan ikon kesalahan di samping komponen yang memiliki input tidak valid.

```vb
epValidasi.SetError(txtNama, "Nama lengkap wajib diisi.")
```

Untuk menghapus seluruh indikator kesalahan digunakan:

```vb
epValidasi.Clear()
```

#### d. Event `Validating`

Event `Validating` pada `txtEmail` digunakan untuk memeriksa format email ketika pengguna berpindah dari TextBox tersebut.

`CancelEventArgs` digunakan untuk menandai bahwa proses validasi belum berhasil.

#### e. Penanganan Kesalahan

Proses pendaftaran menggunakan struktur `Try...Catch...Finally`.

- `Try` digunakan untuk menjalankan proses validasi dan pendaftaran.
- `Catch` digunakan untuk menangani exception yang terjadi.
- `Finally` merupakan blok yang tetap dijalankan setelah proses Try atau Catch selesai.

### Alur Kerja Program

1. Pengguna mengisi form pendaftaran mahasiswa.
2. Program memeriksa format email melalui event `Validating`.
3. Ketika tombol Daftar ditekan, Function `ValidasiInput()` dijalankan.
4. Jika terdapat kesalahan, ErrorProvider menampilkan ikon pada input yang tidak sesuai.
5. Jika seluruh data valid, program menampilkan pesan pendaftaran berhasil.
6. Tombol Reset digunakan untuk mengosongkan form dan indikator kesalahan.

### Kesimpulan

Pada pertemuan ini dipelajari penggunaan ErrorProvider, Regular Expression, TryParse, dan penanganan exception untuk meningkatkan keamanan serta ketepatan pengolahan input pengguna. Aplikasi berfokus pada validasi data tanpa menggunakan database.

---

## Pertemuan 8: DataGridView dan Koleksi Data

### Tujuan

Mempelajari penggunaan DataGridView dan koleksi data untuk menyimpan, menampilkan, mengubah, menghapus, serta melakukan pencarian data tanpa menggunakan database eksternal.

### Materi

- Class dan Property.
- `List(Of T)`
- `BindingList(Of T)`
- `DataGridView`
- `DataSource`
- LINQ (`Where`, `Any`, dan `ToList`)
- Event `CellClick` dan `TextChanged`
- Operasi CRUD (Create, Read, Update, Delete).

### Deskripsi Program

Project ini merupakan aplikasi pengelolaan data mahasiswa yang memungkinkan pengguna menambahkan, mengubah, menghapus, dan mencari data mahasiswa. Seluruh data disimpan sementara dalam koleksi objek di memori.

### Daftar Komponen (Control) yang Digunakan

| Nama Komponen | Jenis Control | Fungsi |
|---|---|---|
| `txtNIM` | TextBox | Tempat input NIM |
| `txtNama` | TextBox | Tempat input nama mahasiswa |
| `cmbProdi` | ComboBox | Memilih program studi |
| `cmbSemester` | ComboBox | Memilih semester |
| `rbLaki` | RadioButton | Memilih jenis kelamin laki-laki |
| `rbPerempuan` | RadioButton | Memilih jenis kelamin perempuan |
| `btnTambah` | Button | Menambahkan data mahasiswa |
| `btnUbah` | Button | Mengubah data mahasiswa |
| `btnHapus` | Button | Menghapus data mahasiswa |
| `btnReset` | Button | Mengosongkan form |
| `btnKeluar` | Button | Menutup aplikasi |
| `txtCari` | TextBox | Melakukan pencarian data |
| `dgvMahasiswa` | DataGridView | Menampilkan daftar mahasiswa |
| `lblTotal` | Label | Menampilkan jumlah mahasiswa |

### Penjelasan Kode Program

#### a. Class `Mahasiswa`

Class Mahasiswa digunakan untuk mendefinisikan struktur data setiap objek mahasiswa.

```vb
Public Class Mahasiswa
    Public Property NIM As String
    Public Property Nama As String
    Public Property ProgramStudi As String
    Public Property Semester As Integer
    Public Property JenisKelamin As String
End Class
```

Setiap objek Mahasiswa memiliki lima Property yang digunakan untuk menyimpan informasi mahasiswa.

#### b. Penggunaan List

```vb
Private daftarMahasiswa As New List(Of Mahasiswa)
```

`List(Of Mahasiswa)` digunakan untuk menyimpan kumpulan objek mahasiswa secara dinamis.

Berbeda dengan array yang memiliki ukuran tertentu, List memungkinkan data ditambahkan dan dihapus sesuai kebutuhan.

#### c. Data Binding

```vb
dgvMahasiswa.DataSource =
    New BindingList(Of Mahasiswa)(hasil)
```

`BindingList` digunakan untuk menghubungkan koleksi hasil pencarian dengan DataGridView. Kolom pada DataGridView dibuat berdasarkan Property dari Class Mahasiswa.

#### d. Penambahan Data

Data mahasiswa yang telah lolos validasi dimasukkan ke dalam List menggunakan method `Add()`.

```vb
daftarMahasiswa.Add(data)
```

Untuk mencegah NIM yang sama, digunakan fungsi `Any()`.

```vb
If daftarMahasiswa.Any(Function(m) m.NIM = nim) Then
    MessageBox.Show("NIM sudah terdaftar.")
    Return
End If
```

#### e. Perubahan dan Penghapusan Data

Event `CellClick` digunakan untuk mengambil objek mahasiswa dari baris DataGridView yang dipilih melalui `DataBoundItem`.

Data yang dipilih dapat diubah melalui Property objek atau dihapus menggunakan:

```vb
daftarMahasiswa.Remove(mahasiswaTerpilih)
```

Setelah proses tersebut, tampilan DataGridView diperbarui.

#### f. Pencarian Data

Pencarian dilakukan menggunakan LINQ dengan mencocokkan kata kunci terhadap NIM atau nama mahasiswa.

```vb
Dim hasil As List(Of Mahasiswa) =
    daftarMahasiswa.Where(
        Function(m) m.NIM.Contains(keyword) OrElse
        m.Nama.ToLower().Contains(keyword)
    ).ToList()
```

Event `TextChanged` digunakan agar pencarian dilakukan secara langsung ketika pengguna mengetik.

### Alur Kerja Program

1. Pengguna memasukkan data mahasiswa.
2. Program melakukan validasi input dan memeriksa NIM duplikat.
3. Data yang valid dimasukkan ke dalam List.
4. DataGridView menampilkan daftar mahasiswa.
5. Pengguna dapat memilih data untuk diubah atau dihapus.
6. Pengguna dapat mencari mahasiswa berdasarkan NIM atau nama.
7. Label total diperbarui berdasarkan jumlah seluruh mahasiswa.

### Kesimpulan

Pada pertemuan ini dipelajari penggunaan Class, List, BindingList, dan DataGridView untuk mengelola data secara dinamis. Data disimpan sementara di memori sehingga akan hilang ketika aplikasi ditutup.

---

## Pertemuan 11: Windows API dan Timer Presentasi

### Tujuan

Mempelajari penggunaan Timer dan Windows API dalam pembuatan aplikasi countdown timer yang dapat dikontrol melalui keyboard shortcut meskipun aplikasi tidak sedang aktif.

### Materi

- `Timer`
- `NumericUpDown`
- `ProgressBar`
- `TimeSpan`
- `Stopwatch`
- Windows API (`user32.dll`)
- `DllImport`
- `RegisterHotKey()` dan `UnregisterHotKey()`
- `WndProc`
- Property `TopMost`

### Deskripsi Program

Project ini merupakan aplikasi Presentation Timer yang digunakan untuk mengatur durasi presentasi. Aplikasi menyediakan fitur countdown, jeda, reset, indikator warna, notifikasi suara, global keyboard shortcut, dan Always on Top.

### Daftar Komponen (Control) yang Digunakan

| Nama Komponen | Jenis Control | Fungsi |
|---|---|---|
| `nudMenit` | NumericUpDown | Mengatur durasi menit |
| `nudDetik` | NumericUpDown | Mengatur durasi detik |
| `lblWaktu1` | Label | Menampilkan sisa waktu |
| `pbWaktu` | ProgressBar | Menampilkan persentase waktu tersisa |
| `lblStatus` | Label | Menampilkan status timer |
| `btnMulai` | Button | Memulai atau melanjutkan timer |
| `btnJeda` | Button | Menjeda timer |
| `btnReset` | Button | Mengembalikan durasi awal |
| `btnKeluar` | Button | Menutup aplikasi |
| `chkTopMost` | CheckBox | Menampilkan form di atas aplikasi lain |
| `tmrPresentasi` | Timer | Memperbarui tampilan waktu |

### Penjelasan Kode Program

#### a. Module `WindowsAPI`

Module WindowsAPI digunakan untuk mengakses fungsi dari library `user32.dll` melalui `DllImport`.

Fungsi yang digunakan:

- `RegisterHotKey()` untuk mendaftarkan keyboard shortcut.
- `UnregisterHotKey()` untuk menghapus pendaftaran keyboard shortcut.
- `WM_HOTKEY` sebagai identifikasi pesan Windows ketika shortcut ditekan.

#### b. Perhitungan Durasi

Durasi menit dan detik dikonversi menjadi satuan detik.

```vb
totalDetik =
    CInt(nudMenit.Value) * 60 +
    CInt(nudDetik.Value)
```

Nilai tersebut digunakan sebagai durasi awal countdown.

#### c. Penggunaan Timer dan Stopwatch

Timer memiliki interval sebesar 1000 milidetik atau satu detik.

```vb
tmrPresentasi.Interval = 1000
```

`Stopwatch` digunakan untuk mengukur waktu yang telah berjalan, sedangkan Timer digunakan untuk memperbarui tampilan secara berkala.

#### d. Format Tampilan Waktu

```vb
Dim waktu As TimeSpan =
    TimeSpan.FromSeconds(sisaDetik)

lblWaktu1.Text =
    CInt(Math.Floor(waktu.TotalMinutes)).
    ToString("00") & ":" &
    waktu.Seconds.ToString("00")
```

`TimeSpan` digunakan untuk mengubah jumlah detik menjadi tampilan menit dan detik dengan format `MM:SS`.

#### e. Indikator Warna

| Sisa Waktu | Warna |
|---|---|
| Lebih dari 60 detik | DarkSlateGray |
| 11–60 detik | DarkOrange |
| 1–10 detik | Red |
| 0 detik | DarkRed |

Ketika waktu habis, program menghentikan Timer dan menampilkan notifikasi suara serta MessageBox.

#### f. Global Keyboard Shortcut

| Shortcut | Fungsi |
|---|---|
| `Ctrl + Alt + S` | Memulai atau menjeda timer |
| `Ctrl + Alt + R` | Melakukan reset timer |

Method `WndProc` digunakan untuk menerima pesan `WM_HOTKEY` dan menentukan aksi berdasarkan ID shortcut.

#### g. Always on Top

```vb
Me.TopMost = chkTopMost.Checked
```

Property `TopMost` digunakan agar aplikasi tetap berada di atas jendela aplikasi biasa lainnya ketika CheckBox dicentang.

### Alur Kerja Program

1. Pengguna menentukan durasi menit dan detik.
2. Tombol Mulai digunakan untuk menjalankan countdown.
3. Timer memperbarui tampilan waktu dan ProgressBar.
4. Pengguna dapat menjeda, melanjutkan, atau melakukan reset timer.
5. Warna tampilan berubah berdasarkan waktu yang tersisa.
6. Ketika waktu habis, program menampilkan notifikasi.
7. Keyboard shortcut dapat digunakan selama berhasil didaftarkan pada sistem Windows.

### Kesimpulan

Pada pertemuan ini dipelajari penggunaan Timer, Stopwatch, dan Windows API untuk membuat aplikasi yang dapat memperbarui tampilan secara berkala serta menerima keyboard shortcut di luar jendela aktif.

---

## Pertemuan 12: Menu, Dialog, dan MDI

### Tujuan

Mempelajari penggunaan menu navigasi, dialog, serta Multiple Document Interface (MDI) untuk mengelola beberapa form dalam satu aplikasi Windows Forms.

### Materi

- `MenuStrip`
- `ToolStripMenuItem`
- `ContextMenuStrip`
- `StatusStrip`
- `ToolStripStatusLabel`
- MDI Parent dan MDI Child.
- Property `IsMdiContainer` dan `MdiParent`.
- `Show()` dan `ShowDialog()`
- `LayoutMdi()`
- `MdiChildren` dan `ActiveMdiChild`
- Keyboard Shortcut.

### Deskripsi Program

Project ini merupakan aplikasi Sistem Administrasi Mahasiswa menggunakan VB.NET Windows Forms. Aplikasi terdiri dari beberapa form yang dapat dibuka dan dikelola melalui satu jendela utama.

### Struktur Form

| Nama File | Fungsi |
|---|---|
| `Form1.vb` | MDI Parent dan navigasi utama |
| `FrmMahasiswa.vb` | Pengelolaan data mahasiswa |
| `FrmProdi.vb` | Menampilkan daftar program studi |
| `FrmTentang.vb` | Menampilkan informasi aplikasi melalui modal dialog |

### Daftar Komponen (Control) yang Digunakan

| Nama Komponen | Jenis Control | Fungsi |
|---|---|---|
| `msUtama` | MenuStrip | Menampilkan menu navigasi |
| `ssUtama` | StatusStrip | Menampilkan informasi status aplikasi |
| `lblStatus` | ToolStripStatusLabel | Menampilkan status jendela aktif |
| `dgvMahasiswa` | DataGridView | Menampilkan daftar mahasiswa |
| `dgvProdi` | DataGridView | Menampilkan daftar program studi |
| `cmsMahasiswa` | ContextMenuStrip | Menampilkan menu klik kanan |
| `btnTambah` | Button | Menambahkan data mahasiswa |
| `btnHapus` | Button | Menghapus data mahasiswa |
| `btnReset` | Button | Mengosongkan form |
| `btnTutup` | Button | Menutup form |
| `btnOK` | Button | Menutup dialog informasi |

### Penjelasan Kode Program

#### a. MDI Parent

MDI Parent merupakan form utama yang digunakan sebagai wadah untuk menampilkan form lainnya.

Property yang digunakan:

```vb
Me.IsMdiContainer = True
Me.WindowState = FormWindowState.Maximized
```

#### b. MDI Child

MDI Child merupakan form yang ditampilkan di dalam MDI Parent.

```vb
Dim formMahasiswa As New FrmMahasiswa()

formMahasiswa.MdiParent = Me
formMahasiswa.Show()
```

Property `MdiParent` menentukan form induk, sedangkan method `Show()` digunakan untuk menampilkan form.

Program juga memeriksa `Me.MdiChildren` untuk mencegah form yang sama dibuka lebih dari satu kali.

#### c. Pengaturan Layout MDI

| Method | Fungsi |
|---|---|
| `LayoutMdi(MdiLayout.Cascade)` | Menyusun jendela secara bertumpuk |
| `LayoutMdi(MdiLayout.TileHorizontal)` | Menyusun jendela secara horizontal |
| `LayoutMdi(MdiLayout.TileVertical)` | Menyusun jendela secara vertikal |

Seluruh MDI Child dapat ditutup menggunakan perulangan `For Each`.

```vb
For Each frm As Form In Me.MdiChildren
    frm.Close()
Next
```

#### d. Modal Dialog

Form Tentang Aplikasi ditampilkan menggunakan `ShowDialog()`.

```vb
Using dialog As New FrmTentang()
    dialog.ShowDialog(Me)
End Using
```

Berbeda dengan `Show()`, method `ShowDialog()` membuat pengguna harus menutup dialog terlebih dahulu sebelum kembali berinteraksi dengan form utama.

#### e. ContextMenuStrip

ContextMenuStrip digunakan pada DataGridView mahasiswa untuk menyediakan menu tambahan ketika pengguna melakukan klik kanan.

Menu yang tersedia:

- Hapus Data.
- Salin NIM.

Method `Clipboard.SetText()` digunakan untuk menyalin NIM mahasiswa ke clipboard.

#### f. StatusStrip

StatusStrip digunakan untuk menampilkan informasi mengenai jendela yang sedang aktif.

Event `MdiChildActivate` digunakan untuk memperbarui status berdasarkan `ActiveMdiChild`.

#### g. Keyboard Shortcut

| Shortcut | Fungsi |
|---|---|
| `Ctrl + M` | Membuka Data Mahasiswa |
| `Ctrl + P` | Membuka Data Program Studi |
| `Ctrl + Q` | Keluar dari aplikasi |
| `F1` | Membuka Tentang Aplikasi |

### Alur Kerja Program

1. Form utama ditampilkan sebagai MDI Parent.
2. Pengguna memilih menu Data Master.
3. Form Data Mahasiswa atau Data Program Studi ditampilkan sebagai MDI Child.
4. Pengguna dapat membuka dan mengatur beberapa jendela secara bersamaan.
5. ContextMenuStrip digunakan untuk mengakses aksi tambahan pada DataGridView.
6. Menu Bantuan digunakan untuk membuka modal dialog informasi aplikasi.
7. Pengguna dapat menutup seluruh jendela melalui menu Jendela.

### Kesimpulan

Pada pertemuan ini dipelajari cara mengelola beberapa form dalam satu aplikasi menggunakan konsep MDI. MenuStrip, ContextMenuStrip, StatusStrip, dan modal dialog digunakan untuk mempermudah navigasi serta interaksi pengguna.

---

## Pertemuan 13: Proyek Akhir dan Packaging

### Tujuan

Mempelajari proses build, publish, deployment, dan packaging aplikasi Windows Forms agar aplikasi dapat didistribusikan dan dijalankan tanpa menggunakan Visual Studio.

### Materi

- Build Configuration (`Debug` dan `Release`).
- Publish aplikasi.
- Deployment.
- Self-contained Deployment.
- Single-file Deployment.
- .NET Runtime.
- PowerShell.

### Deskripsi

Pada pertemuan ini dilakukan proses packaging terhadap aplikasi Sistem Administrasi Mahasiswa yang telah dibuat pada Pertemuan 12.

Proses packaging dilakukan untuk menghasilkan aplikasi yang dapat dijalankan secara mandiri pada sistem operasi Windows.

### Konfigurasi Publish

| Konfigurasi | Nilai |
|---|---|
| Framework | .NET 10 |
| Configuration | Release |
| Target Runtime | win-x64 |
| Deployment Mode | Self-contained |
| Publish Single File | True |
| Publish Trimmed | False |

### Penjelasan Materi

#### a. Build Configuration

Build Configuration digunakan untuk menentukan konfigurasi ketika program dikompilasi.

- `Debug` digunakan selama proses pengembangan dan pengujian aplikasi.
- `Release` digunakan untuk menghasilkan aplikasi yang siap didistribusikan.

#### b. Self-contained Deployment

Self-contained Deployment merupakan metode distribusi aplikasi yang menyertakan .NET Runtime yang dibutuhkan, sehingga pengguna tidak perlu menginstal .NET Runtime secara terpisah.

#### c. Single-file Deployment

Single-file Deployment digunakan untuk menggabungkan komponen aplikasi ke dalam satu file executable. Beberapa file pendukung tetap dapat dihasilkan sesuai dengan konfigurasi publish.

### Proses Publish

Proses publish dilakukan menggunakan perintah `dotnet publish` melalui PowerShell.

```powershell
dotnet publish ".\Pertemuan-12-Menu-Dialog-MDI\Pertemuan-12-Menu-Dialog-MDI\Pertemuan-12-Menu-Dialog-MDI.vbproj" -c Release -r win-x64 --self-contained true -p:PublishSingleFile=true -p:PublishTrimmed=false -o ".\Pertemuan-13-Proyek-Akhir-Packaging\publish"
```

### Parameter Publish

| Parameter | Fungsi |
|---|---|
| `-c Release` | Menggunakan konfigurasi Release |
| `-r win-x64` | Menentukan target Windows 64-bit |
| `--self-contained true` | Menyertakan .NET Runtime |
| `PublishSingleFile=true` | Menggabungkan komponen aplikasi |
| `PublishTrimmed=false` | Menonaktifkan proses trimming |
| `-o` | Menentukan lokasi hasil publish |

### Struktur File

- `README.md` → dokumentasi proses packaging.
- `Publish.ps1` → script untuk menjalankan proses publish.
- `Screenshots/` → folder dokumentasi pengerjaan.
- `publish/` → folder hasil publish aplikasi.
- `.gitignore` → mengatur file yang tidak dimasukkan ke repository.

### Hasil Build

Proses build dan publish berhasil dilakukan menggunakan .NET 10 dengan target Windows 64-bit.

```text
Restore complete (27,9s)
Pertemuan-12-Menu-Dialog-MDI net10.0-windows win-x64 succeeded (2,6s)

Build succeeded in 31,0s
```

Hasil publish disimpan pada folder `publish/` dan tidak dimasukkan ke repository untuk menghindari ukuran file yang terlalu besar.

### Alur Pengerjaan

1. Menyiapkan project Windows Forms.
2. Menentukan konfigurasi Release.
3. Menentukan target runtime Windows 64-bit.
4. Menjalankan proses publish.
5. Memeriksa file hasil publish.
6. Menguji aplikasi melalui file executable.
7. Membuat dokumentasi proses packaging.

### Kesimpulan

Pada pertemuan ini dipelajari proses build dan publish aplikasi Windows Forms menggunakan konfigurasi Release dan Self-contained Deployment. Proses packaging menghasilkan aplikasi yang dapat didistribusikan tanpa mengharuskan pengguna membuka Visual Studio.
