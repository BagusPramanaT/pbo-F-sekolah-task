using SistemSekolah;

public class Siswa : Orang
{
    public string Kelas { get; set; }
    public Siswa(string nama, int umur, string kelas) : base(nama, umur) { Kelas = kelas; }
    public void Belajar() => Console.WriteLine($"{Nama} sedang belajar.");
    public override void Aktivitas() => Console.WriteLine($"{Nama} sedang belajar di kelas {Kelas}.");
}

public class SiswaSD : Siswa
{
    public SiswaSD(string nama, int umur, string kelas) : base(nama, umur, kelas) { }
    public void Main() => Console.WriteLine($"{Nama} sedang bermain di halaman SD.");
    public override void Aktivitas() => Console.WriteLine($"{Nama} (Siswa SD) sedang bermain dan belajar.");
}

public class SiswaSMA : Siswa
{
    public SiswaSMA(string nama, int umur, string kelas) : base(nama, umur, kelas) { }
    public void UjianNasional() => Console.WriteLine($"{Nama} sedang mengikuti Ujian Nasional SMA.");
    public override void Aktivitas() => Console.WriteLine($"{Nama} (Siswa SMA) sedang fokus persiapan ujian.");
}