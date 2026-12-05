using System;
using System.Diagnostics.SymbolStore;
class Buku
{
    public string Judul {  get; set; }
    public string Penerbit { get; set; }
    public int Stok {  get; set; }
    
    public Buku (string judul, string penerbit, int stok)
    {
        Judul = judul;
        Penerbit = penerbit;
        Stok = stok;
    }
    public void Tampilkandata()
    {
        Console.WriteLine("Judul Buku : " + Judul);
        Console.WriteLine("Penerbit Buku :" + Penerbit);
        Console.WriteLine("Stok tersedia :" + Stok);
    }
    public void pinjam ()
    {
        if (Stok > 0)
        {
            Stok--;
            Console.WriteLine("Buku berhasil dipinjam ");
        }
        else
        {
            Console.WriteLine("Stok buku habis");
        }
    }
    public void Kembalikan()
    {
        Stok++;
        Console.WriteLine("buku berhasil ditambahkan");
    }
}
class Program
{
    static void Main()
    {
        Buku buku1 = new Buku(
            "Laskar pelangi",
            "Andrea Hirata",
            5);
        Buku buku2 = new Buku(
            "Ayah",
            "Anderea Hirata",
            3);
        string lanjut = "y";
        while (lanjut == "y")
        {
            Console.Clear();
            Console.WriteLine("=============================================");
            Console.WriteLine("=========Sistem Perpustakaan Kanesa==========");
            Console.WriteLine("=============================================");
            Console.WriteLine("1. Tampilkan Buku");
            Console.WriteLine("2. Pinjam Buku");
            Console.WriteLine("3. Kembalikan Buku");
            Console.WriteLine("4. Keluar");

            Console.WriteLine("silahkan pilih kegiatan yang anda inginkan");
            int pilihan = Convert.ToInt32(Console.ReadLine());

            if (pilihan == 1)
            {
                Console.WriteLine();
                Console.WriteLine("Data Buku");
                Console.WriteLine("----------");

                buku1.Tampilkandata();
                Console.WriteLine();
                buku2.Tampilkandata();

            }
            else if (pilihan == 2)
            {
                Console.WriteLine();
                Console.WriteLine("pilih buku");
                Console.WriteLine("===================");
                Console.WriteLine("Data Buku");
                Console.WriteLine("===================");
                Console.WriteLine();
                Console.WriteLine("1. Laskar Pelangi");
                Console.WriteLine("2. Ayah");

                Console.Write("Pilih buku : ");
                int pilihBuku = Convert.ToInt32(Console.ReadLine());

                if (pilihBuku == 1)
                {
                    buku1.pinjam();
                }
                else if (pilihBuku == 2)
                {
                    buku2.pinjam();
                }
                else
                {
                    Console.WriteLine("Buku tidak ada");
                }

            }
            else if (pilihan == 3)
            {
                Console.WriteLine();
                Console.WriteLine("pilih buku");
                Console.WriteLine("===================");
                Console.WriteLine("Data Buku");
                Console.WriteLine("===================");
                Console.WriteLine();
                Console.WriteLine("1. Laskar Pelangi");
                Console.WriteLine("2. Ayah");

                Console.Write("Pilih buku : ");
                int pilihBuku = Convert.ToInt32(Console.ReadLine());

                if (pilihBuku == 1)
                {
                    buku1.Kembalikan();
                }
                else if (pilihBuku == 2)
                {
                    buku2.Kembalikan();
                }
                else
                {
                    Console.WriteLine("Buku tidak ada");
                }

            }
            else if (pilihan == 4)
            {
                break;
            }
            else
            {
                Console.WriteLine("menu tidak tersedia");
                
            }
            Console.WriteLine();
            Console.WriteLine("Kembali ke menu y/n");
            lanjut = Console.ReadLine().ToLower();

        }
        Console.WriteLine("");
        Console.WriteLine("Program selesai");
        Console.ReadLine();
    }
}