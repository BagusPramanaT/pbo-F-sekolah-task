class Program
{
    static void Main(string[] args)
    {
        Sekolah sekolah = new Sekolah();

        SiswaSD siswa1 = new SiswaSD("Zaky", 10, "5A");
        SiswaSMA siswa2 = new SiswaSMA("Mario", 17, "12IPA");
        GuruMatematika guru1 = new GuruMatematika("Pak Zarkasi", 40);
        GuruBahasa guru2 = new GuruBahasa("Bu Tina", 35);

        sekolah.TambahOrang(siswa1);
        sekolah.TambahOrang(siswa2);
        sekolah.TambahOrang(guru1);
        sekolah.TambahOrang(guru2);

        sekolah.DaftarOrang();

        Console.WriteLine("\n=== Demonstrasi Khusus ===");
        guru1.MengajarHitung();
        siswa2.UjianNasional();
    }
}