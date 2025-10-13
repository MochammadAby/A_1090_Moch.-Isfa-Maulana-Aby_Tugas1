abstract class Kendaraan
{
    private string NomorPlat;
    private string Merk;
    private string Warna;
    private double HargaSewa;
    private int DurasiSewa;

    public Kendaraan(string nomorPlat, string merk, string warna, double hargaSewa, int durasiSewa)
    {
        NomorPlat = nomorPlat;
        Merk = merk;
        Warna = warna;
        HargaSewa = hargaSewa;
        DurasiSewa = durasiSewa;
    }

    public string GetNomorPlat() => NomorPlat;
    public string GetMerk() => Merk;
    public string GetWarna() => Warna;
    public double GetHargaSewa() => HargaSewa;
    public int GetDurasiSewa() => DurasiSewa;

    public abstract double HitungBiayaSewa(int telat);

    public double HitungBiayaSewa() => HitungBiayaSewa(0);
}

class Mobil : Kendaraan
{
    public Mobil(string nomorPlat, string merk, string warna, int durasiSewa)
        : base(nomorPlat, merk, warna, 300000, durasiSewa) { }

    public override double HitungBiayaSewa(int telat)
    {
        double biaya = (GetHargaSewa() * GetDurasiSewa()) + 100000;
        biaya += telat * 50000;
        return biaya;
    }
}

class Motor : Kendaraan
{
    public Motor(string nomorPlat, string merk, string warna, int durasiSewa)
        : base(nomorPlat, merk, warna, 100000, durasiSewa) { }

    public override double HitungBiayaSewa(int telat)
    {
        double biaya = (GetHargaSewa() * GetDurasiSewa()) - 50000;
        biaya += telat * 50000;
        return biaya;
    }
}

class Bus : Kendaraan
{
    public Bus(string nomorPlat, string merk, string warna, int durasiSewa)
        : base(nomorPlat, merk, warna, 500000, durasiSewa) { }

    public override double HitungBiayaSewa(int telat)
    {
        double biaya = (GetHargaSewa() * GetDurasiSewa()) + 200000;
        biaya += telat * 50000;
        return biaya;
    }
}

class Program
{
    static void Main()
    {
        List<Kendaraan> daftarKendaraan = new List<Kendaraan>();

        Console.Write("Masukkan jumlah kendaraan yang ingin disewa: ");
        int jumlah = int.Parse(Console.ReadLine());

        for (int i = 0; i < jumlah; i++)
        {
            Console.WriteLine($"\nData Kendaraan ke-{i + 1}");
            Console.Write("Jenis Kendaraan (Mobil/Motor/Bus): ");
            string jenis = Console.ReadLine().Trim().ToLower();

            Console.Write("Nomor Plat: ");
            string plat = Console.ReadLine();

            Console.Write("Merk: ");
            string merk = Console.ReadLine();

            Console.Write("Warna: ");
            string warna = Console.ReadLine();

            Console.Write("Durasi Sewa (hari): ");
            int durasi = int.Parse(Console.ReadLine());

            Kendaraan kendaraan = jenis switch
            {
                "mobil" => new Mobil(plat, merk, warna, durasi),
                "motor" => new Motor(plat, merk, warna, durasi),
                "bus" => new Bus(plat, merk, warna, durasi),
                _ => null
            };

            if (kendaraan == null)
            {
                Console.WriteLine("Jenis kendaraan tidak valid. Silakan ulangi.");
                i--;
                continue;
            }

            Console.WriteLine("\nHASIL PERHITUNGAN BIAYA SEWA");

            Console.Write($"Masukkan jumlah hari telat untuk {merk} ({plat}), tekan Enter jika tidak telat: ");
            string inputTelat = Console.ReadLine();
            int telat = 0;
            if (!string.IsNullOrWhiteSpace(inputTelat))
            {
                int.TryParse(inputTelat, out telat);
            }

            Console.WriteLine($"Kendaraan: {merk} - {plat}");
            Console.WriteLine($"Biaya sewa (tanpa telat): Rp{kendaraan.HitungBiayaSewa():N0}");
            Console.WriteLine($"Biaya sewa (telat {telat} hari): Rp{kendaraan.HitungBiayaSewa(telat):N0}");

            daftarKendaraan.Add(kendaraan);
        }
    }
}