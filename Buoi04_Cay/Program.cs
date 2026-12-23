using System;

namespace BaiTapTongHop
{
    class Program
    {
        // =====================================
        // BAI 1: MANG MOT CHIEU
        // =====================================

        static int[] a;
        static int n;

        // Nhap mang
        static void NhapMang()
        {
            Console.Write("Nhap n: ");
            n = int.Parse(Console.ReadLine());

            a = new int[n];

            for (int i = 0; i < n; i++)
            {
                Console.Write("a[{0}] = ", i);
                a[i] = int.Parse(Console.ReadLine());
            }
        }

        // Hien thi mang
        static void XuatMang()
        {
            for (int i = 0; i < a.Length; i++)
            {
                Console.Write(a[i] + " ");
            }

            Console.WriteLine();
        }

        // Chen x vao vi tri k
        static void ChenMang()
        {
            Console.Write("Nhap x: ");
            int x = int.Parse(Console.ReadLine());

            Console.Write("Nhap vi tri k: ");
            int k = int.Parse(Console.ReadLine());

            if (k < 0 || k > a.Length)
            {
                Console.WriteLine("Vi tri khong hop le!");
                return;
            }

            int[] tmp = new int[a.Length + 1];

            for (int i = 0; i < k; i++)
            {
                tmp[i] = a[i];
            }

            tmp[k] = x;

            for (int i = k; i < a.Length; i++)
            {
                tmp[i + 1] = a[i];
            }

            a = tmp;

            Console.WriteLine("Mang sau khi chen:");
            XuatMang();
        }

        static void Bai1()
        {
            Console.WriteLine("\n===== BAI 1: MANG MOT CHIEU =====");

            NhapMang();

            Console.WriteLine("Danh sach mang:");
            XuatMang();

            ChenMang();
        }


        // =====================================
        // BAI 2: QUAN LY NHAN VIEN
        // =====================================

        struct NhanVien
        {
            public string MaNV;
            public string HoTen;
            public int NamSinh;
            public string PhongBan;
            public int LuongCB;
            public int Thuong;
        }

        static NhanVien[] DS;
        static int soNV;

        // Nhap danh sach nhan vien
        static void NhapNhanVien()
        {
            Console.Write("Nhap so nhan vien: ");
            soNV = int.Parse(Console.ReadLine());

            DS = new NhanVien[soNV];

            for (int i = 0; i < soNV; i++)
            {
                Console.WriteLine("\nNhan vien thu {0}", i + 1);

                Console.Write("Ma nhan vien: ");
                DS[i].MaNV = Console.ReadLine();

                Console.Write("Ho ten: ");
                DS[i].HoTen = Console.ReadLine();

                Console.Write("Nam sinh: ");
                DS[i].NamSinh = int.Parse(Console.ReadLine());

                Console.Write("Phong ban: ");
                DS[i].PhongBan = Console.ReadLine();

                Console.Write("Luong co ban: ");
                DS[i].LuongCB = int.Parse(Console.ReadLine());

                Console.Write("Thuong: ");
                DS[i].Thuong = int.Parse(Console.ReadLine());
            }
        }

        // Tinh thuc linh cua mot nhan vien
        static int ThucLinh(int x)
        {
            return DS[x].LuongCB + DS[x].Thuong;
        }

        // a. Tinh tong thuc linh
        static void TongThucLinh()
        {
            int tong = 0;

            for (int i = 0; i < soNV; i++)
            {
                tong += ThucLinh(i);
            }

            Console.WriteLine("Tong thuc linh: " + tong);
        }

        // b. Tim nhan vien co luong co ban thap nhat
        static void LuongThapNhat()
        {
            if (soNV == 0)
            {
                Console.WriteLine("Danh sach rong!");
                return;
            }

            int min = int.MaxValue;

            for (int i = 0; i < soNV; i++)
            {
                if (DS[i].LuongCB < min)
                {
                    min = DS[i].LuongCB;
                }
            }

            Console.WriteLine("Nhan vien co luong co ban thap nhat:");

            for (int i = 0; i < soNV; i++)
            {
                if (DS[i].LuongCB == min)
                {
                    XuatMotNhanVien(i);
                }
            }
        }

        // c. Dem nhan vien co thuong >= 1200000
        static void DemNhanVienThuong()
        {
            int dem = 0;

            for (int i = 0; i < soNV; i++)
            {
                if (DS[i].Thuong >= 1200000)
                {
                    dem++;
                }
            }

            Console.WriteLine("So nhan vien co thuong >= 1200000: " + dem);
        }

        // d. Sap xep tang dan theo phong ban
        // Neu phong ban trung nhau thi giam dan theo ma nhan vien
        static void SapXepNhanVien()
        {
            for (int i = 0; i < soNV - 1; i++)
            {
                for (int j = i + 1; j < soNV; j++)
                {
                    if (string.Compare(DS[i].PhongBan, DS[j].PhongBan) > 0
                        || (DS[i].PhongBan == DS[j].PhongBan
                        && string.Compare(DS[i].MaNV, DS[j].MaNV) < 0))
                    {
                        NhanVien temp = DS[i];
                        DS[i] = DS[j];
                        DS[j] = temp;
                    }
                }
            }

            Console.WriteLine("Danh sach sau khi sap xep:");

            for (int i = 0; i < soNV; i++)
            {
                XuatMotNhanVien(i);
            }
        }

        // e. Tang luong co ban len 5%
        static void TangLuong()
        {
            for (int i = 0; i < soNV; i++)
            {
                DS[i].LuongCB = (int)(DS[i].LuongCB * 1.05);
            }

            Console.WriteLine("Da tang luong co ban len 5%!");

            for (int i = 0; i < soNV; i++)
            {
                XuatMotNhanVien(i);
            }
        }

        // Xuat thong tin mot nhan vien
        static void XuatMotNhanVien(int i)
        {
            Console.WriteLine("--------------------------");
            Console.WriteLine("Ma NV: " + DS[i].MaNV);
            Console.WriteLine("Ho ten: " + DS[i].HoTen);
            Console.WriteLine("Nam sinh: " + DS[i].NamSinh);
            Console.WriteLine("Phong ban: " + DS[i].PhongBan);
            Console.WriteLine("Luong co ban: " + DS[i].LuongCB);
            Console.WriteLine("Thuong: " + DS[i].Thuong);
            Console.WriteLine("Thuc linh: " + ThucLinh(i));
        }

        static void Bai2()
        {
            Console.WriteLine("\n===== BAI 2: QUAN LY NHAN VIEN =====");

            NhapNhanVien();

            Console.WriteLine("\n--- Cau a ---");
            TongThucLinh();

            Console.WriteLine("\n--- Cau b ---");
            LuongThapNhat();

            Console.WriteLine("\n--- Cau c ---");
            DemNhanVienThuong();

            Console.WriteLine("\n--- Cau d ---");
            SapXepNhanVien();

            Console.WriteLine("\n--- Cau e ---");
            TangLuong();
        }


        // =====================================
        // BAI 3: MA TRAN VUONG
        // =====================================

        static int[,] matran;
        static int n3;

        // Nhap ma tran
        static void NhapMaTran()
        {
            Console.Write("Nhap cap ma tran n: ");
            n3 = int.Parse(Console.ReadLine());

            matran = new int[n3, n3];

            for (int i = 0; i < n3; i++)
            {
                for (int j = 0; j < n3; j++)
                {
                    Console.Write("a[{0},{1}] = ", i, j);
                    matran[i, j] = int.Parse(Console.ReadLine());
                }
            }
        }

        // Xuat ma tran
        static void XuatMaTran()
        {
            for (int i = 0; i < n3; i++)
            {
                for (int j = 0; j < n3; j++)
                {
                    Console.Write(matran[i, j] + "\t");
                }

                Console.WriteLine();
            }
        }

        // a. Tinh tong cac phan tu ma tran
        static void TongMaTran()
        {
            int tong = 0;

            for (int i = 0; i < n3; i++)
            {
                for (int j = 0; j < n3; j++)
                {
                    tong += matran[i, j];
                }
            }

            Console.WriteLine("Tong cac phan tu ma tran: " + tong);
        }

        // b. Tim so duong nho nhat
        static void SoDuongNhoNhat()
        {
            int min = int.MaxValue;
            bool timThay = false;

            for (int i = 0; i < n3; i++)
            {
                for (int j = 0; j < n3; j++)
                {
                    if (matran[i, j] > 0 && matran[i, j] < min)
                    {
                        min = matran[i, j];
                        timThay = true;
                    }
                }
            }

            if (timThay)
                Console.WriteLine("So duong nho nhat: " + min);
            else
                Console.WriteLine("Khong co so duong!");
        }

        // c. Tinh tong duong cheo phu
        static void TongCheoPhu()
        {
            int tong = 0;

            for (int i = 0; i < n3; i++)
            {
                tong += matran[i, n3 - 1 - i];
            }

            Console.WriteLine("Tong duong cheo phu: " + tong);
        }

        // d. Kiem tra duong cheo chinh co tang dan khong
        static void KiemTraTangDan()
        {
            bool tangDan = true;

            for (int i = 0; i < n3 - 1; i++)
            {
                if (matran[i, i] >= matran[i + 1, i + 1])
                {
                    tangDan = false;
                    break;
                }
            }

            if (tangDan)
                Console.WriteLine("Duong cheo chinh tang dan!");
            else
                Console.WriteLine("Duong cheo chinh khong tang dan!");
        }

        static void Bai3()
        {
            Console.WriteLine("\n===== BAI 3: MA TRAN VUONG =====");

            NhapMaTran();

            Console.WriteLine("Ma tran vua nhap:");
            XuatMaTran();

            Console.WriteLine("\n--- Cau a ---");
            TongMaTran();

            Console.WriteLine("\n--- Cau b ---");
            SoDuongNhoNhat();

            Console.WriteLine("\n--- Cau c ---");
            TongCheoPhu();

            Console.WriteLine("\n--- Cau d ---");
            KiemTraTangDan();
        }


        // =====================================
        // BAI 4: DANH SACH LIEN KET DON
        // =====================================

        class Node
        {
            public int Data;
            public Node Next;
        }

        static Node pHead;

        // Tao danh sach
        static void NhapDanhSach()
        {
            pHead = null;

            Console.Write("Nhap so phan tu: ");
            int n4 = int.Parse(Console.ReadLine());

            for (int i = 0; i < n4; i++)
            {
                Console.Write("Nhap gia tri: ");
                int x = int.Parse(Console.ReadLine());

                Node p = new Node();
                p.Data = x;
                p.Next = null;

                if (pHead == null)
                {
                    pHead = p;
                }
                else
                {
                    Node q = pHead;

                    while (q.Next != null)
                    {
                        q = q.Next;
                    }

                    q.Next = p;
                }
            }
        }

        // Xuat danh sach
        static void XuatDanhSach()
        {
            Node p = pHead;

            while (p != null)
            {
                Console.Write(p.Data + " ");
                p = p.Next;
            }

            Console.WriteLine();
        }

        // a. Dem so lan xuat hien cua x
        static void DemX(int x)
        {
            int dem = 0;

            Node p = pHead;

            while (p != null)
            {
                if (p.Data == x)
                {
                    dem++;
                }

                p = p.Next;
            }

            Console.WriteLine("So lan xuat hien cua " + x + ": " + dem);
        }

        // b. Tim phan tu duong nho nhat
        static void TimDuongNhoNhat()
        {
            int min = int.MaxValue;
            bool timThay = false;

            Node p = pHead;

            while (p != null)
            {
                if (p.Data > 0 && p.Data < min)
                {
                    min = p.Data;
                    timThay = true;
                }

                p = p.Next;
            }

            if (timThay)
                Console.WriteLine("Phan tu duong nho nhat: " + min);
            else
                Console.WriteLine("Khong co phan tu duong!");
        }

        // c. Xoa phan tu x xuat hien dau tien
        static void XoaX(int x)
        {
            Node p = pHead;
            Node t = null;

            while (p != null && p.Data != x)
            {
                t = p;
                p = p.Next;
            }

            if (p == null)
            {
                Console.WriteLine("Khong tim thay x!");
                return;
            }

            if (p == pHead)
            {
                pHead = p.Next;
            }
            else
            {
                t.Next = p.Next;
            }

            p = null;

            Console.WriteLine("Danh sach sau khi xoa:");
            XuatDanhSach();
        }

        static void Bai4()
        {
            Console.WriteLine("\n===== BAI 4: DANH SACH LIEN KET DON =====");

            NhapDanhSach();

            Console.WriteLine("Danh sach vua nhap:");
            XuatDanhSach();

            Console.Write("Nhap x can dem: ");
            int x = int.Parse(Console.ReadLine());

            Console.WriteLine("\n--- Cau a ---");
            DemX(x);

            Console.WriteLine("\n--- Cau b ---");
            TimDuongNhoNhat();

            Console.WriteLine("\n--- Cau c ---");
            XoaX(x);
        }


        // =====================================
        // MAIN: CHUONG TRINH CHINH
        // =====================================

        static void Main(string[] args)
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;
            Console.InputEncoding = System.Text.Encoding.UTF8;

            int chon;

            do
            {
                Console.WriteLine("\n========== MENU ==========");
                Console.WriteLine("1. Bai 1 - Mang mot chieu");
                Console.WriteLine("2. Bai 2 - Quan ly nhan vien");
                Console.WriteLine("3. Bai 3 - Ma tran vuong");
                Console.WriteLine("4. Bai 4 - Danh sach lien ket don");
                Console.WriteLine("0. Thoat");
                Console.WriteLine("==========================");

                Console.Write("Nhap lua chon: ");
                chon = int.Parse(Console.ReadLine());

                switch (chon)
                {
                    case 1:
                        Bai1();
                        break;

                    case 2:
                        Bai2();
                        break;

                    case 3:
                        Bai3();
                        break;

                    case 4:
                        Bai4();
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
