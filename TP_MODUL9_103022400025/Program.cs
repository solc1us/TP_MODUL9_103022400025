using TP_MODUL9_103022400025;

// Inisialisasi kelas CovidConfig
CovidConfig covidConfig = new CovidConfig();

// Baca data dari file JSON
covidConfig.ReadJSON();

Console.WriteLine("Berapa suhu badan anda saat ini? Dalam nilai " + covidConfig.satuan_suhu);
double suhu = double.Parse(Console.ReadLine());

Console.WriteLine("Berapa hari yang lalu (perkiraan) anda terakhir memiliki gejala demam? ");
int hari = int.Parse(Console.ReadLine());

// Validasi suhu dan hari berdasarkan data dari file JSON
if (covidConfig.satuan_suhu.Equals("celcius"))
{
    if ((suhu >= 36.5 && suhu <= 37.5) && hari < covidConfig.batas_hari_demam)
    {
        Console.WriteLine(covidConfig.pesan_diterima);
    }
    else
    {
        Console.WriteLine(covidConfig.pesan_ditolak);
    }
}

// Validasi kalau suhu dalam satuan fahrenheit
else if (covidConfig.satuan_suhu.Equals("fahrenheit"))
{
    if (suhu >= 97.7 && suhu <= 99.5 && hari < covidConfig.batas_hari_demam)
    {
        Console.WriteLine(covidConfig.pesan_diterima);
    }
    else
    {
        Console.WriteLine(covidConfig.pesan_ditolak);
    }

}

// Ubah satuan suhu
covidConfig.UbahSatuan();
Console.WriteLine("Satuan suhu telah diubah menjadi " + covidConfig.satuan_suhu);