using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.IO;
using System.Threading.Tasks;

namespace Modul7Pendahuluan
{
    public class MataKuliah
    {
        public string kode { get; set; }
        public string nama { get; set; }
    }
    public class KuliahMahasiswa103082400023
    {
        public List<MataKuliah> courses { get; set; }

        public void ReadJSON()
        {
            string jsonString = File.ReadAllText("tp7_2_103082400023.json");
            KuliahMahasiswa103082400023 data = JsonSerializer.Deserialize<KuliahMahasiswa103082400023>(jsonString);
            Console.WriteLine("Daftar Mata Kuliah yang diambil:");

            int i = 1;
            foreach (MataKuliah matkul in data.courses)
            {
                Console.WriteLine($"Matkul {i} {matkul.kode} - {matkul.nama}");
                i++;
            }
        }
    }
}
