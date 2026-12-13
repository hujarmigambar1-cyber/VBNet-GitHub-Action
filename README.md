# VB.NET GitHub Actions — Two Button Demo

Contoh aplikasi **VB.NET Windows Forms** dengan dua tombol, dibangun otomatis oleh GitHub Actions pada Windows runner.

## Fitur
- **Button 1 — Halo:** menampilkan pesan "Hello dari VB.NET!"
- **Button 2 — Waktu:** menampilkan tanggal dan waktu komputer.

## Build
Workflow berjalan otomatis saat ada push ke branch `main`, atau dapat dijalankan manual melalui tab **Actions**.

Hasil build berupa aplikasi Windows x64 single-file dan self-contained. .NET Desktop Runtime tidak perlu dipasang pada komputer tujuan.

## Unduh hasil
Buka tab **Actions**, pilih workflow **Build VB.NET Windows Forms**, buka run yang berhasil, lalu unduh artifact `VBNetTwoButtons-win-x64`.

> Aplikasi Windows Forms dapat dikompilasi di GitHub Actions. Runner CI tidak digunakan untuk menguji klik UI secara interaktif.
