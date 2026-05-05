using SistemSekolah;
using System.Collections.Generic;

public class Sekolah
{
    private List<Orang> daftarOrang = new List<Orang>();

    public void TambahOrang(Orang orang) => daftarOrang.Add(orang);

    public void DaftarOrang()
    {
        Console.WriteLine("Daftar Anggota Sekolah");
        foreach (var orang in daftarOrang)
        {
            orang.InfoOrang();
            orang.Aktivitas();
        }
    }
}