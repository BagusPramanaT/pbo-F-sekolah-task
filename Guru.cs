using SistemSekolah;

public class Guru : Orang
{
    public string MataPelajaran { get; set; }
    public Guru(string nama, int umur, string mapel) : base(nama, umur) { MataPelajaran = mapel; }
    public void Mengajar() => Console.WriteLine($"{Nama} sedang mengajar {MataPelajaran}.");
    public override void Aktivitas() => Console.WriteLine($"{Nama} sedang memberikan materi di kelas.");
}

public class GuruMatematika : Guru
{
    public GuruMatematika(string nama, int umur) : base(nama, umur, "Matematika") { }
    public void MengajarHitung() => Console.WriteLine($"{Nama} sedang mengajarkan rumus kalkulus.");
}

public class GuruBahasa : Guru
{
    public GuruBahasa(string nama, int umur) : base(nama, umur, "Bahasa") { }
    public void MengajarBahasa() => Console.WriteLine($"{Nama} sedang mengajarkan tata bahasa.");
}
