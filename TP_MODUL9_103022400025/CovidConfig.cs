using System;
using System.Collections.Generic;
using System.Text;
using System.Text.Json;

namespace TP_MODUL9_103022400025
{
    internal class CovidConfig
    {
        // Properti untuk menyimpan data dari file JSON
        public string satuan_suhu { get; set; }
        public int batas_hari_demam { get; set; }
        public string pesan_ditolak { get; set; }
        public string pesan_diterima { get; set; }

       // Baca file covid_config.json
        public void ReadJSON()
        {
            string path = Path.Combine(AppContext.BaseDirectory, "covid_config.json");
            string json = File.ReadAllText(path);

            CovidConfig covidConfig = JsonSerializer.Deserialize<CovidConfig>(json);

            // Simpan data dari file JSON ke properti kelas
            satuan_suhu = covidConfig.satuan_suhu;
            batas_hari_demam = covidConfig.batas_hari_demam;
            pesan_ditolak = covidConfig.pesan_ditolak;
            pesan_diterima = covidConfig.pesan_diterima;

        }

        // Ubah satuan suhu antara celcius dan fahrenheit
        public void UbahSatuan()
        {
            if (satuan_suhu.Equals("celcius"))
            {
                satuan_suhu = "fahrenheit";
            }
            else if (satuan_suhu.Equals("fahrenheit"))
            {
                satuan_suhu = "celcius";
            }
        }
    }
}
