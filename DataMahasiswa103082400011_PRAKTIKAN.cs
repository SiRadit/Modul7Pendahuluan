using System.Text.Json;
using System.Text.Json.Serialization;

public class DataMahasiswa103082400011_PRAKTIKAN
{
    [JsonPropertyName("nama")]
    public string Nama { get; set; }
    [JsonPropertyName("nim")]
    public string NIM { get; set; }
    [JsonPropertyName("jurusan")]
    public string Jurusan { get; set; }
    [JsonPropertyName("fakultas")]
    public string Fakultas { get; set; }
    [JsonPropertyName("universitas")]
    public string Universitas { get; set; }
}
public class DataMahasiswa103082400011_PRAKTIKAN
{
    public void ReadJSON()
    {
        string filePath = "data_mahasiswa_103082400011_praktikan.json";
        string jsonString = File.ReadAllText(filePath);
        Mahasiswa mahasiswa = JsonSerializer.Deserialize<Mahasiswa>(jsonString);
        if(mahasiswa == !null )
        {
            Console.WriteLine("Nama: " + mahasiswa.Nama);
            Console.WriteLine("NIM: " + mahasiswa.NIM);
            Console.WriteLine("Jurusan: " + mahasiswa.Jurusan);
            Console.WriteLine("Fakultas: " + mahasiswa.Fakultas);
            Console.WriteLine("Universitas: " + mahasiswa.Universitas);
        }
    }
}