using D012_Enumlar.Model;

namespace D012_Enumlar
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Hello, World!");
            Musteri m1 = new Musteri()
            {
                Id = 1,
                Ad = "Mert",
                Soyad = "Avcı",
                Cinsiyet = Cinsiyet.Erkek

            };
            m1.Durum = Durum.Aktif;
            Console.WriteLine((int)(m1.Durum));//enumın arka planda tuttuğu int değeri verir

        }
    }
}
