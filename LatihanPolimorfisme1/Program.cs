ImagaeProcessor imageProcessor = new ImagaeProcessor();

imageProcessor.Resize(-29);
imageProcessor.Resize(100);
imageProcessor.Resize("A3");




class ImagaeProcessor
{
    public void Resize(int persen)
    {
        if (persen <= 0)
        {
            Console.WriteLine("Error! Persentase tidak boleh negatif!!");
        }
        else if (persen < 100)
        {
            Console.WriteLine($"Gambar berhasil di Kecilkan menjadi {persen}% dari ukuran aslinya.");
        }
        else if (persen > 100)
        {
            Console.WriteLine($"Gambar berhasil di Besarkan menjadi {persen}% dari ukuran aslinya.");
        }
        else
        {
            Console.WriteLine("Gambar tidak perlu di resize karena sudah berukuran besar.");
        }
    }

    public void Resize(int panjang, int lebar)
    {
        Console.WriteLine($"Mengubah ukuran gambar menjadi {panjang}px X {lebar}px");
    }

    public void Resize(string ukuranKertas)
    {
        Console.WriteLine($"Menyesuaikan ke format kertas {ukuranKertas}");
    }

}