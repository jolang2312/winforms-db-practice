# WinForms DB Practice

Projek latihan multi-form C# WinForms (.NET 10 Windows) untuk eksplorasi koneksi database SQL Server dan MySQL.

## Fitur Utama
- **Koneksi Database SQL:** Pengujian query dan tampilan data antar-form (Form1 & Form2).
- **Dukungan Multi-Driver:** Menggunakan library SqlClient dan MySql.Data.

## Tech Stack
- **Bahasa & Framework:** C#, .NET 10 Windows Forms
- **Database / Backend:** SQL Server (Microsoft.Data.SqlClient), MySQL (MySql.Data)
- **Autentikasi & Tools:** Visual Studio

## Struktur Projek
```text
WinFormsApp1/
├── Class1.cs                   # Kelas Koneksi database
├── Form1.cs / Form2.cs         # Form latihan operasi data
├── Program.cs
└── WinFormsApp1.csproj
```

## Cara Menjalankan / Build
1. Buka file `.sln` / `.slnx` atau `.csproj` menggunakan **Visual Studio** (dengan workload *.NET Desktop Development*).
2. Jika projek terhubung ke SQL Server, siapkan database lokal dan sesuaikan connection string di `App.config` atau kelas koneksi.
3. Jalankan **Restore NuGet Packages** jika diperlukan, lalu tekan **F5** atau klik **Start** untuk mem-build dan menjalankan aplikasi.
