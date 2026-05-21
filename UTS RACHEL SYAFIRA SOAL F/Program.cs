using System;
abstract class PinjamBuku
{
    private string namaAnggota;
    private int idAnggota;
    private string judulBuku;
    public PinjamBuku(string namaAnggota, int idAnggota, string judulBuku)
    {
    this.namaAnggota = namaAnggota;
    this.idAnggota = idAnggota;
    this.judulBuku = judulBuku;
    }
    public string NamaAnggota
    {
    get { return namaAnggota; }
    set { namaAnggota = value; }
    }
    public int IdAnggota
    {
    get { return idAnggota; }
    set { idAnggota = value; }
    }
    public string JudulBuku
    {
    get { return judulBuku; }
    set { judulBuku = value; }
    }
    public void TampilInfo()
    {
    Console.WriteLine("Anggota: " + namaAnggota +
                      " | ID: " + idAnggota +
                      " | Buku: " + judulBuku);
    }
    public abstract double HitungBiayaPinjam(int lamaHari);
    }

public class BukuReguler(int biayaPerHari);

public class BukuReferensi(int biayaPerHari, int biayaAsuransi);
    class hitungBiayaPinjam();
        string BukuReguler(string lamaHari, int biayaPerHari);
        string BukuReferensi(string lamaHari, int biayaPerHari, int biayaAsuransi);

abstract class PinjamBuku(string namaAnggota, int idAnggota, string judulBuku);
{
    hitungBiayaPinjam();
}

public class RiwayatPinjam(string jenisBuku, string lamaHari, string tanggalPinjam);
    
Console.WriteLine("Total Biaya: Rp 50000");
Console.WriteLine("1. Referensi", "5 hari", "15-10-2025");
    