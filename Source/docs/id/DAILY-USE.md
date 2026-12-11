[English](../en/DAILY-USE.md) · [Dansk](../da/DAILY-USE.md) · [Deutsch](../de/DAILY-USE.md) · [ASemua bahasa panduan](USER-GUIDES.md)

# Penggunaan sehari-hari

[Ringkasan produk](https://camera-control-studio.briankristensen.dk/?lang=id)

**[Lihat kamera tanpa memulai rapat](#pratinjau-kamera)**

![Panduan cepat untuk menggerakkan kamera, mengatur zoom, mengaktifkan posisi tersimpan, menyeret dengan tombol tengah, dan membuka panduan lengkap. Penanda kuning menunjuk ke ikon mata di bagian bawah yang membuka pratinjau kamera.](../images/quick-guide/id.png)

*Ditulis untuk Camera Control Studio 1.1.5.*

![Camera Control Studio menunjukkan tombol tengah sebagai joystick dan cara posisi tersimpan mengubah bingkai saat rapat video](../images/app-zoom-banner.png)

[Pemecahan Masalah](TROUBLESHOOTING.md)

Gunakan Camera Control Studio untuk menggerakkan kamera dan mengatur zoom. Gunakan aplikasi video untuk melihat atau merekam gambar. **Preset** menyimpan satu bingkai. **Profil** menyimpan pilihan kamera dan pengaturan untuk satu susunan.

**Preset untuk siaran langsung**

Simpan tampilan yang akan dipakai sebelum siaran dimulai. Mulailah dengan tampilan lebar panggung, tampilan dekat pembicara, dan tampilan meja kafe. Beri nama preset yang mudah ditemukan.

Saat percakapan berpindah tempat, klik **▶** di samping tampilan berikutnya. Kamera bergerak ke posisi yang tersimpan. Pantau gambar di aplikasi siaran saat kamera bergerak.

![Panah menghubungkan enam preset ke tampilan kamera, termasuk seluruh panggung, pembicara, dan meja kafe.](../images/preset-app-example-4k/preset-app-example-id.png)

Buka aplikasi video dan pilih kamera. Buka Camera Control Studio dan pilih profil di bagian bawah. Klik dua kali tombol kamera di roda kontrol dan pilih kamera yang sama. Periksa gambar di aplikasi video saat menggerakkan kamera.

![Roda arah dan penggeser zoom di samping daftar preset · Pratinjau kamera](../images/screenshots/1.1.5/id/main.png)

## Daftar isi

- [Umum](#umum)
- [Pratinjau kamera](#pratinjau-kamera)
- [1. Aktifkan preset](#1-aktifkan-preset)
- [2. Sempurnakan pembingkaiannya](#2-sempurnakan-pembingkaiannya)
- [3. Simpan preset sementara](#3-simpan-preset-sementara)
- [4. Keluar](#4-keluar)
- [5. Laporkan masalah](#5-laporkan-masalah)
- [Dialog kesalahan](#dialog-kesalahan)

## Umum

Klik **?** untuk bantuan. Arahkan kursor ke tombol untuk melihat nama dan tindakannya. Arah terkunci pada batas terakhir yang dapat dijangkau kamera. [Cara kerja FOV otomatis](SETUP.md#atur-bidang-pandang)

## Pratinjau kamera

Klik ikon mata di bagian bawah jendela utama dan pilih **Ya**. Video langsung terbuka di jendela terpisah. Tutup jendela itu sebelum memakai kamera untuk rapat atau streaming. Pratinjau dapat mengganggu aplikasi rapat atau streaming yang memakai kamera ini.

[Koneksi dan kompatibilitas](TROUBLESHOOTING.md#pratinjau-kamera) · [Uji kamera Anda](HARDWARE-TEST.md)

## 1. Aktifkan preset

Klik ▶ pada baris dalam daftar preset atau klik dua kali namanya.
Anda juga dapat memilih baris dan tekan Enter.

| Warna | Artinya |
| --- | --- |
| Kuning | Aplikasi ini menggerakkan kamera ke arah preset. |
| Hijau | Pengemudi kamera melaporkan bahwa koordinat yang disimpan telah tercapai. |
| Biru | Prasetel tidak ditandai sebagai aktif. |

Hijau berarti driver melaporkan posisi yang disimpan dan FOV, jika disimpan. Periksa gambar di aliran Anda. Jika driver tidak dapat mengkonfirmasi tembakan tepat waktu, baris akan berubah menjadi biru. Baca pesan status untuk melihat apa yang terjadi.

### Pintasan untuk posisi tersimpan

Di **Pengaturan → Preset**, pilih **Tambah preset permanen** atau **Edit preset**. Atur **Pintasan keyboard**, seperti Ctrl+Shift+1, lalu simpan. Pintasan mengembalikan posisi selama Camera Control Studio berjalan, meski aplikasi lain sedang aktif. Pintasan berlaku untuk kamera dan profil aktif.

Editor memberi peringatan jika pintasan sudah ditetapkan atau Windows tidak bisa mendaftarkannya. Pilih kombinasi lain. Untuk menghapus pintasan, pilih **Tanpa pintasan**, lalu simpan.

![Editor posisi dengan Ctrl, Shift, dan tombol 1 dipilih](../images/screenshots/1.1.5/id/preset-editor.png)

## 2. Sempurnakan pembingkaiannya

### Pan

Gunakan panah dalam untuk gerakan normal dan panah luar untuk gerakan yang lebih besar. Panah diagonal menggerakkan kamera ke samping sekaligus ke atas atau ke bawah. Tahan panah agar kamera terus bergerak. Lepaskan untuk berhenti.

![Roda pengarah dengan dua cincin panah dan tombol kamera di tengah](../images/screenshots/1.1.5/id/main.png)

### Tombol kamera di tengah kemudi

- **Klik dua kali untuk memilih kamera.** Daftar kamera terbuka.
- **Tahan dan seret.** Mulai pada ikon kamera. Seret ke samping untuk menggeser atau ke atas dan ke bawah untuk memiringkan. Tarik sedikit untuk gerakan lambat atau lebih jauh untuk gerakan lebih cepat, hingga dua kali kecepatan cepat. Lepaskan tombol atau pindahkan penunjuk kembali ke tempat Anda mulai berhenti.

Di bawah **Pengaturan → Geser kamera**, Anda dapat menonaktifkan menyeret atau beralih ke satu klik untuk pemilihan kamera. Kedua opsi disimpan di profil aktif.

### Perbesar

Gunakan tombol kaca pembesar untuk memperbesar. Tahan tombol untuk mengulangi tindakan tersebut.
Seret penggeser untuk menyesuaikan zoom saat Anda memindahkannya.

### Kembalikan bingkai penuh

Klik tombol persegi dengan ikon bingkai di bawah tombol perkecil. Kamera memperkecil sejauh mungkin dan memilih bidang pandang terluasnya jika mendukung pengaturan tersebut. Ini mengubah gambar kamera. Jendela aplikasi mempertahankan ukurannya.

### Berhenti menggeser

Tekan Esc untuk menghentikan proses menggeser.

> Geser, miringkan, atau zoom secara manual membatalkan perpindahan ke preset dan menghapus warna aktif.

### Tombol panah dan roda mouse

Aktifkan **Kontrol kamera dengan tombol panah dan roda mouse** di **Pengaturan → Geser kamera**. Opsi ini nonaktif secara bawaan. Kontrol hanya berfungsi saat jendela utama aktif.

Gunakan tombol panah untuk memutar atau memiringkan kamera dengan langkah normal. Tahan Shift untuk langkah cepat atau Ctrl untuk langkah kecil. Gulir di atas kontrol kamera untuk mengatur zoom. Lepaskan tombol panah atau tekan Esc untuk berhenti.

![Opsi kontrol dengan tombol panah dan roda mouse dinonaktifkan](../images/screenshots/1.1.5/id/settings.png)

## 3. Simpan preset sementara

Klik **+** di atas daftar preset, masukkan nama dan simpan. Posisi saat ini muncul di bawah preset permanen.
Preset sementara tidak memiliki ikon. Mereka bertahan hingga Anda menutup aplikasi dan disimpan secara terpisah untuk setiap profil dan kamera.

Pilih baris sementara dan klik **×** di atas daftar preset untuk menghapusnya. Semua preset sementara dihapus saat aplikasi ditutup.
Untuk menggunakan posisi nanti, buatlah di bawah **Pengaturan → Preset**. Anda tidak dapat mengedit atau menghapus preset permanen di daftar utama.

## 4. Keluar

Jika kontrol gagal, baca pesan di area status di bagian bawah. Kamera mungkin tidak mendukung fitur tersebut atau mungkin tidak tersedia.

Tutup aplikasi secara normal. Aplikasi ini mengingat profil aktif dan tata letak jendela.

## 5. Laporkan masalah

Laporkan masalah atau usulkan fitur melalui **Kontak dan Tentang → Kontak**.

Lihat [Setup](SETUP.md) untuk arah kamera, preset permanen, pengaturan gambar, profil dan langkah pergerakan.

## Dialog kesalahan

Jika kesalahan tak terduga menghentikan tindakan, tutup dialog dan coba lagi. Jika dialog menyatakan aplikasi akan ditutup, buka kembali aplikasi.

![Dialog kesalahan dengan tombol untuk melaporkan masalah, menemukan log, dan menutup dialog](../images/screenshots/1.1.5/id/error-dialog.png)

**Tampilkan file log** memilih log diagnostik di File Explorer jika tersedia. **Laporkan di GitHub** menawarkan untuk menyimpan ZIP dukungan, lalu membuka templat laporan bug di GitHub. ZIP dapat berisi tangkapan layar dialog, log, pengaturan profil dan jendela, serta laporan sistem. Periksa ZIP lalu lampirkan sendiri ke draf.
