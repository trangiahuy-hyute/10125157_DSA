using System;
using System.Collections.Generic;

namespace Buoi05_SapXep
{
    class Program
    {
        static Queue<string> DS = new Queue<string>();

        // Ham 1: Gui goi tin
        static void GuiGoiTin()
        {
            Console.Write("Nhap ma goi tin: ");
            string ma = Console.ReadLine();

            Console.Write("Nhap noi dung goi tin: ");
            string nd = Console.ReadLine();

            string goiTin = ma + " - " + nd;

            DS.Enqueue(goiTin);

            Console.WriteLine("Da gui goi tin!");
        }

        // Ham 2: Xu ly goi tin
        static void XuLyGoiTin()
        {
            if (DS.Count == 0)
            {
                Console.WriteLine("Khong co goi tin!");
                return;
            }

            string goiTin = DS.Dequeue();

            Console.WriteLine("Dang xu ly: " + goiTin);
            Console.WriteLine("Xu ly thanh cong!");
        }

        // Ham 3: Hien thi danh sach goi tin
        static void HienThiGoiTin()
        {
            if (DS.Count == 0)
            {
                Console.WriteLine("Danh sach rong!");
                return;
            }

            Console.WriteLine("Danh sach goi tin:");

            foreach (string x in DS)
            {
                Console.WriteLine(x);
            }
        }

        // Ham 4: Dem so goi tin
        static void DemGoiTin()
        {
            Console.WriteLine("So goi tin dang cho: " + DS.Count);
        }

        // Ham 5: Chuong trinh chinh
        static void Main(string[] args)
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;

            int chon;

            do
            {
                Console.WriteLine("\n===== MO PHONG DUONG TRUYEN DU LIEU =====");
                Console.WriteLine("1. Gui goi tin");
                Console.WriteLine("2. Xu ly goi tin");
                Console.WriteLine("3. Hien thi goi tin");
                Console.WriteLine("4. Dem so goi tin");
                Console.WriteLine("0. Thoat");

                Console.Write("Nhap lua chon: ");
                chon = int.Parse(Console.ReadLine());

                switch (chon)
                {
                    case 1:
                        GuiGoiTin();
                        break;

                    case 2:
                        XuLyGoiTin();
                        break;

                    case 3:
                        HienThiGoiTin();
                        break;

                    case 4:
                        DemGoiTin();
                        break;

                    case 0:
                        Console.WriteLine("Ket thuc!");
                        break;

                    default:
                        Console.WriteLine("Lua chon khong hop le!");
                        break;
                }

            } while (chon != 0);
        }
    }
}
