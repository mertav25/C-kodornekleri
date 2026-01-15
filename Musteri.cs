using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace D012_Enumlar.Model
{
    public enum Cinsiyet
    {
        Kadın,Erkek, Belirtilmemiş
    };//enumlar neden var ?=>Birinci sebep kodun okunabilirliği ikincisi ise özelliklere anlamlı sabit değerler vereyim ki absürt değer girilmesin
    //2.nedeni diğer enumda görelim
    //enumda değerler string karşılıkları int

    public enum Durum
    {
        Aktif = 1, Pasif = 2, MusteriAdayi=3, Silinmis = 4
    }
    //Neden varmış çünkü ben Durum dediğimde programcı sınıfı alırken  bir şey anlamayabilir.Ancak bunlara belirli değerler verirsem kodun okunabilirliği artar.
    //Enumlar arka planda int değerler tutarlar
    


    internal class Musteri
    {
        public int Id { get; init; }
        public string Ad { get; set; }
        public string Soyad { get; set; }
        public Cinsiyet Cinsiyet { get; set; }
        public Durum Durum { get; set; }
    }
}
