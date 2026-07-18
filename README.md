# BeauLearning

Project belajar bikin website dari awal pakai C# (ASP.NET Core). Kamu bisa upload gambar atau video, lalu file itu akan tampil besar di tengah halaman.

## Teknologi yang dipakai

- **HTML** — struktur halaman (`wwwroot/index.html`)
- **CSS** — tampilan/style (`wwwroot/style.css`)
- **JavaScript** — interaksi di browser (`wwwroot/script.js`)
- **C# + ASP.NET Core (Minimal API)** — server yang menyajikan halaman dan menerima upload (`Program.cs`)

## Cara menjalankan

1. Pastikan [.NET SDK](https://dotnet.microsoft.com/download) sudah terinstall.
2. Jalankan server:
   ```
   dotnet run
   ```
3. Buka browser ke alamat yang muncul di terminal (biasanya `http://localhost:5000` atau sejenisnya)

## Struktur folder

```
BeauLearning/
├── Program.cs          # server C# (backend)
├── BeauLearning.csproj # konfigurasi project .NET
├── wwwroot/
│   ├── index.html       # halaman utama
│   ├── style.css        # tampilan halaman
│   ├── script.js        # logika di browser
│   └── uploads/         # tempat file yang di-upload disimpan
└── README.md
```

## Ide belajar lanjutan

- Ganti warna dan font di `style.css`
- Tambahkan judul/caption untuk setiap gambar/video (tambah field baru di `Program.cs`)
- Simpan riwayat semua upload, bukan cuma yang terakhir
- Tambahkan tombol hapus gambar/video
- Coba pelajari konsep C# lain seperti `class`, `record`, atau menyimpan data ke database
