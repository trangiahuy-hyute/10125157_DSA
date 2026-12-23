using System;

namespace Buoi04_CayNhiPhan
{
    class Node
    {
        public int Data;
        public Node Left;
        public Node Right;

        public Node(int x)
        {
            Data = x;
            Left = null;
            Right = null;
        }
    }

    class Program
    {
        static Node root = null;

        // Ham tao cay nhi phan
        static Node TaoCay()
        {
            Console.Write("Co tao nut khong? (y/n): ");
            string chon = Console.ReadLine();

            if (chon.ToLower() != "y")
                return null;

            Console.Write("Nhap gia tri nut: ");
            int x = int.Parse(Console.ReadLine());

            Node p = new Node(x);

            Console.WriteLine("Nhap cay con trai cua " + x);
            p.Left = TaoCay();

            Console.WriteLine("Nhap cay con phai cua " + x);
            p.Right = TaoCay();

            return p;
        }

        // Ham 1: Dem so nut tren cay
        static int DemNut(Node p)
        {
            if (p == null)
                return 0;

            return 1 + DemNut(p.Left) + DemNut(p.Right);
        }

        // Ham 2: Tinh tong gia tri cac nut
        static int TongGiaTri(Node p)
        {
            if (p == null)
                return 0;

            return p.Data + TongGiaTri(p.Left)
                         + TongGiaTri(p.Right);
        }

        // Ham 3: Hien thi gia tri cac nut
        static void HienThi(Node p)
        {
            if (p == null)
                return;

            Console.Write(p.Data + " ");

            HienThi(p.Left);
            HienThi(p.Right);
        }

        // Ham 4: Hien thi cac nut co gia tri chan
        static void HienThiSoChan(Node p)
        {
            if (p == null)
                return;

            if (p.Data % 2 == 0)
                Console.Write(p.Data + " ");

            HienThiSoChan(p.Left);
            HienThiSoChan(p.Right);
        }

        // Ham 5: Dem cac nut co gia tri chan
        static int DemSoChan(Node p)
        {
            if (p == null)
                return 0;

            int dem = 0;

            if (p.Data % 2 == 0)
                dem = 1;

            return dem + DemSoChan(p.Left)
                       + DemSoChan(p.Right);
        }

        // Ham tim nut co gia tri x
        static Node TimNut(Node p, int x)
        {
            if (p == null)
                return null;

            if (p.Data == x)
                return p;

            Node kq = TimNut(p.Left, x);

            if (kq != null)
                return kq;

            return TimNut(p.Right, x);
        }

        // Ham 6: Dem so con cua mot nut
        static int DemSoCon(Node p, int x)
        {
            Node kq = TimNut(p, x);

            if (kq == null)
                return -1;

            int dem = 0;

            if (kq.Left != null)
                dem++;

            if (kq.Right != null)
                dem++;

            return dem;
        }

        // Ham 7: Hien thi cac nut tren cay con trai
        static void HienThiCayConTrai(Node p)
        {
            if (p == null)
            {
                Console.WriteLine("Khong co cay con trai!");
                return;
            }

            if (p.Left == null)
            {
                Console.WriteLine("Khong co cay con trai!");
                return;
            }

            HienThi(p.Left);
            Console.WriteLine();
        }

        // Ham 8: Duyet cay theo thu tu truoc
        static void DuyetTruoc(Node p)
        {
            if (p == null)
                return;

            Console.Write(p.Data + " ");

            DuyetTruoc(p.Left);
            DuyetTruoc(p.Right);
        }

        // Duyet cay theo thu tu giua
        static void DuyetGiua(Node p)
        {
            if (p == null)
                return;

            DuyetGiua(p.Left);

            Console.Write(p.Data + " ");

            DuyetGiua(p.Right);
        }

        // Duyet cay theo thu tu sau
        static void DuyetSau(Node p)
        {
            if (p == null)
                return;

            DuyetSau(p.Left);
            DuyetSau(p.Right);

            Console.Write(p.Data + " ");
        }

        static void Main(string[] args)
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;

            Console.WriteLine("===== TAO CAY NHI PHAN =====");

            root = TaoCay();

            int chon;

            do
            {
                Console.WriteLine("\n===== MENU CAY NHI PHAN =====");
                Console.WriteLine("1. Dem so nut tren cay");
                Console.WriteLine("2. Tinh tong gia tri cac nut");
                Console.WriteLine("3. Hien thi gia tri cac nut");
                Console.WriteLine("4. Hien thi cac nut co gia tri chan");
                Console.WriteLine("5. Dem cac nut co gia tri chan");
                Console.WriteLine("6. Dem so con cua mot nut");
                Console.WriteLine("7. Hien thi cay con trai");
                Console.WriteLine("8. Duyet cay theo cac thu tu");
                Console.WriteLine("0. Thoat");

                Console.Write("Nhap lua chon: ");
                chon = int.Parse(Console.ReadLine());

                switch (chon)
                {
                    case 1:
                        Console.WriteLine("So nut tren cay: "
                            + DemNut(root));
                        break;

                    case 2:
                        Console.WriteLine("Tong gia tri cac nut: "
                            + TongGiaTri(root));
                        break;

                    case 3:
                        Console.Write("Cac nut tren cay: ");
                        HienThi(root);
                        Console.WriteLine();
                        break;

                    case 4:
                        Console.Write("Cac nut co gia tri chan: ");
                        HienThiSoChan(root);
                        Console.WriteLine();
                        break;

                    case 5:
                        Console.WriteLine("So nut co gia tri chan: "
                            + DemSoChan(root));
                        break;

                    case 6:
                        Console.Write("Nhap gia tri nut can dem con: ");
                        int x = int.Parse(Console.ReadLine());

                        int dem = DemSoCon(root, x);

                        if (dem == -1)
                            Console.WriteLine("Khong tim thay nut!");
                        else
                            Console.WriteLine("So con cua nut " + x
                                + " la: " + dem);
                        break;

                    case 7:
                        Console.Write("Cac nut tren cay con trai: ");
                        HienThiCayConTrai(root);
                        break;

                    case 8:
                        Console.Write("Duyet truoc (NLR): ");
                        DuyetTruoc(root);

                        Console.Write("\nDuyet giua (LNR): ");
                        DuyetGiua(root);

                        Console.Write("\nDuyet sau (LRN): ");
                        DuyetSau(root);

                        Console.WriteLine();
                        break;

                    case 0:
                        Console.WriteLine("Ket thuc chuong trinh!");
                        break;

                    default:
                        Console.WriteLine("Lua chon khong hop le!");
                        break;
                }

            } while (chon != 0);
        }
    }
}
