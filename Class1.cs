using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices.Marshalling;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace Modul7Pendahuluan
{
    public class DataMahasiswa103082400023
    {
        public nama nama { get; set; }
        public long nim { get; set; }
        public string fakultas { get; set; }
        public void ReadJSON()
        {
            string jsonString = File.ReadAllText("tp7_1_103082400023.json");
            DataMahasiswa103082400023 data = JsonSerializer.Deserialize<DataMahasiswa103082400023>(jsonString);
            Console.WriteLine($"Nama {data.nama.depan} {data.nama.belakang} Nim {data.nim} fakultas {data.fakultas}");
        }
    }

    public class nama
    {
        public string depan { get; set; }
        public string belakang { get; set; }
    }
 }

