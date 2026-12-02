
using System;

// ================= BAI 2: STRUCT NHAN VIEN =================
struct NhanVien
{
    public string MaNV;
    public string Hoten;
    public int Namsinh;
    public string Phongban;
    public int LuongCB;
    public int Thuong;
}

// ================= BAI 4 VA BAI 5: LINKED LIST =================
class Node
{
    public int Data;
    public Node Next;

    public Node(int x)
    {
        Data = x;
        Next = null;
    }
}

class Program
{
    static Node Head = null;

    // ================= MENU CHINH =================
    static void Main()
    {
        int chon;

        do
        {
            Console.WriteLine("\n========== MENU CHINH ==========");
            Console.WriteLine("1. Bai 1 - Mang mot chieu");
            Console.WriteLine("2. Bai 2 - Quan ly nhan vien");
            Console.WriteLine("3. Bai 3 - Ma tran vuong");
            Console.WriteLine("4. Bai 4 - Danh sach lien ket");
            Console.WriteLine("5. Bai 5 - Danh sach lien ket");
            Console.WriteLine("0. Thoat");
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

                case 5:
                    Bai5();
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

    // ==================================================
    // BAI 1: MANG MOT CHIEU
    // ==================================================

    static void Bai1()
    {
        Console.WriteLine("\n========== BAI 1 ==========");

        int[] a = NhapMang();

        XuatMang(a);

        Console.Write("Nhap x: ");
        int x = int.Parse(Console.ReadLine());

        Console.Write("Nhap vi tri k: ");
        int k = int.Parse(Console.ReadLine());

        ChenMang(ref a, x, k);

        Console.WriteLine("Mang sau khi chen:");
        XuatMang(a);
    }

    static int[] NhapMang()
    {
        Console.Write("Nhap n: ");
        int n = int.Parse(Console.ReadLine());

        int[] a = new int[n];

        for (int i = 0; i < n; i++)
        {
            Console.Write("a[{0}] = ", i);
            a[i] = int.Parse(Console.ReadLine());
        }

        return a;
    }

    static void XuatMang(int[] a)
    {
        for (int i = 0; i < a.Length; i++)
        {
            Console.Write(a[i] + " ");
        }

        Console.WriteLine();
    }

    static void ChenMang(ref int[] a, int x, int k)
    {
        int n = a.Length;

        if (k < 0 || k > n)
        {
            Console.WriteLine("Vi tri khong hop le!");
            return;
        }

        int[] tmp = new int[n + 1];

        for (int i = 0; i < k; i++)
        {
            tmp[i] = a[i];
        }

        tmp[k] = x;

        for (int i = k; i < n; i++)
        {
            tmp[i + 1] = a[i];
        }

        a = tmp;
    }

    // ==================================================
    // BAI 2: QUAN LY NHAN VIEN
    // ==================================================

    static void Bai2()
    {
        Console.WriteLine("\n========== BAI 2 ==========");

        Console.Write("Nhap so nhan vien: ");
        int n = int.Parse(Console.ReadLine());

        NhanVien[] DS = new NhanVien[n];

        NhapNhanVien(DS);

        Console.WriteLine("\nDanh sach nhan vien:");
        XuatNhanVien(DS);

        Console.WriteLine("\nTong thuc linh: " + TongThucLinh(DS));

        Console.WriteLine("\nNhan vien co luong co ban thap nhat:");
        TimLuongMin(DS);

        Console.WriteLine("\nSo nhan vien co thuong >= 1200000: "
            + DemThuong(DS));

        SapXepNhanVien(DS);

        Console.WriteLine("\nDanh sach sau khi sap xep:");
        XuatNhanVien(DS);

        TangLuong(DS);

        Console.WriteLine("\nDanh sach sau khi tang luong 5%:");
        XuatNhanVien(DS);
    }

    static void NhapNhanVien(NhanVien[] DS)
    {
        for (int i = 0; i < DS.Length; i++)
        {
            Console.WriteLine("\nNhan vien thu " + (i + 1));

            Console.Write("Ma NV: ");
            DS[i].MaNV = Console.ReadLine();

            Console.Write("Ho ten: ");
            DS[i].Hoten = Console.ReadLine();

            Console.Write("Nam sinh: ");
            DS[i].Namsinh = int.Parse(Console.ReadLine());

            Console.Write("Phong ban: ");
            DS[i].Phongban = Console.ReadLine();

            Console.Write("Luong co ban: ");
            DS[i].LuongCB = int.Parse(Console.ReadLine());

            Console.Write("Thuong: ");
            DS[i].Thuong = int.Parse(Console.ReadLine());
        }
    }

    static void XuatNhanVien(NhanVien[] DS)
    {
        for (int i = 0; i < DS.Length; i++)
        {
            Console.WriteLine(
                DS[i].MaNV + " | " +
                DS[i].Hoten + " | " +
                DS[i].Namsinh + " | " +
                DS[i].Phongban + " | " +
                DS[i].LuongCB + " | " +
                DS[i].Thuong);
        }
    }

    static long TongThucLinh(NhanVien[] DS)
    {
        long tong = 0;

        for (int i = 0; i < DS.Length; i++)
        {
            tong += DS[i].LuongCB + DS[i].Thuong;
        }

        return tong;
    }

    static void TimLuongMin(NhanVien[] DS)
    {
        if (DS.Length == 0)
            return;

        int min = DS[0].LuongCB;

        for (int i = 1; i < DS.Length; i++)
        {
            if (DS[i].LuongCB < min)
                min = DS[i].LuongCB;
        }

        for (int i = 0; i < DS.Length; i++)
        {
            if (DS[i].LuongCB == min)
            {
                Console.WriteLine(DS[i].MaNV + " - "
                    + DS[i].Hoten + " - " + min);
            }
        }
    }

    static int DemThuong(NhanVien[] DS)
    {
        int dem = 0;

        for (int i = 0; i < DS.Length; i++)
        {
            if (DS[i].Thuong >= 1200000)
                dem++;
        }

        return dem;
    }

    static void SapXepNhanVien(NhanVien[] DS)
    {
        for (int i = 0; i < DS.Length - 1; i++)
        {
            for (int j = i + 1; j < DS.Length; j++)
            {
                int kq = string.Compare(
                    DS[i].Phongban,
                    DS[j].Phongban,
                    StringComparison.OrdinalIgnoreCase);

                bool doiCho = false;

                if (kq > 0)
                    doiCho = true;

                else if (kq == 0 &&
                    string.Compare(DS[i].MaNV, DS[j].MaNV,
                    StringComparison.OrdinalIgnoreCase) < 0)
                    doiCho = true;

                if (doiCho)
                {
                    NhanVien temp = DS[i];
                    DS[i] = DS[j];
                    DS[j] = temp;
                }
            }
        }
    }

    static void TangLuong(NhanVien[] DS)
    {
        for (int i = 0; i < DS.Length; i++)
        {
            DS[i].LuongCB = (int)(DS[i].LuongCB * 1.05);
        }
    }

    // ==================================================
    // BAI 3: MA TRAN VUONG
    // ==================================================

    static void Bai3()
    {
        Console.WriteLine("\n========== BAI 3 ==========");

        Console.Write("Nhap n: ");
        int n = int.Parse(Console.ReadLine());

        int[,] a = new int[n, n];

        NhapMaTran(a);

        Console.WriteLine("\nMa tran:");
        XuatMaTran(a);

        Console.WriteLine("Tong ma tran: " + TongMaTran(a));

        TimSoDuongMin(a);

        Console.WriteLine("Tong duong cheo phu: "
            + TongCheoPhu(a));

        if (KiemTraTangDan(a))
            Console.WriteLine("Duong cheo chinh tang dan");
        else
            Console.WriteLine("Duong cheo chinh khong tang dan");
    }

    static void NhapMaTran(int[,] a)
    {
        int n = a.GetLength(0);

        for (int i = 0; i < n; i++)
        {
            for (int j = 0; j < n; j++)
            {
                Console.Write("a[{0},{1}] = ", i, j);
                a[i, j] = int.Parse(Console.ReadLine());
            }
        }
    }

    static void XuatMaTran(int[,] a)
    {
        int n = a.GetLength(0);

        for (int i = 0; i < n; i++)
        {
            for (int j = 0; j < n; j++)
            {
                Console.Write(a[i, j] + "\t");
            }

            Console.WriteLine();
        }
    }

    static int TongMaTran(int[,] a)
    {
        int tong = 0;
        int n = a.GetLength(0);

        for (int i = 0; i < n; i++)
        {
            for (int j = 0; j < n; j++)
            {
                tong += a[i, j];
            }
        }

        return tong;
    }

    static void TimSoDuongMin(int[,] a)
    {
        int min = int.MaxValue;
        bool timThay = false;
        int n = a.GetLength(0);

        for (int i = 0; i < n; i++)
        {
            for (int j = 0; j < n; j++)
            {
                if (a[i, j] > 0 && a[i, j] < min)
                {
                    min = a[i, j];
                    timThay = true;
                }
            }
        }

        if (timThay)
            Console.WriteLine("So duong nho nhat: " + min);
        else
            Console.WriteLine("Khong co so duong!");
    }

    static int TongCheoPhu(int[,] a)
    {
        int tong = 0;
        int n = a.GetLength(0);

        for (int i = 0; i < n; i++)
        {
            tong += a[i, n - 1 - i];
        }

        return tong;
    }

    static bool KiemTraTangDan(int[,] a)
    {
        int n = a.GetLength(0);

        for (int i = 0; i < n - 1; i++)
        {
            if (a[i, i] >= a[i + 1, i + 1])
                return false;
        }

        return true;
    }

    // ==================================================
    // CAC HAM DUNG CHUNG CHO BAI 4 VA BAI 5
    // ==================================================

    static void ThemCuoi(int x)
    {
        Node p = new Node(x);

        if (Head == null)
        {
            Head = p;
        }
        else
        {
            Node t = Head;

            while (t.Next != null)
            {
                t = t.Next;
            }

            t.Next = p;
        }
    }

    static void NhapDanhSach()
    {
        Head = null;

        Console.Write("Nhap so phan tu: ");
        int n = int.Parse(Console.ReadLine());

        for (int i = 0; i < n; i++)
        {
            Console.Write("Nhap phan tu: ");
            int x = int.Parse(Console.ReadLine());

            ThemCuoi(x);
        }
    }

    static void XuatDanhSach()
    {
        Node p = Head;

        while (p != null)
        {
            Console.Write(p.Data + " ");
            p = p.Next;
        }

        Console.WriteLine();
    }

    // ==================================================
    // BAI 4: DANH SACH LIEN KET DON
    // ==================================================

    static void Bai4()
    {
        Console.WriteLine("\n========== BAI 4 ==========");

        NhapDanhSach();

        Console.WriteLine("Danh sach:");
        XuatDanhSach();

        Console.Write("Nhap x can dem: ");
        int x = int.Parse(Console.ReadLine());

        Console.WriteLine("So lan xuat hien: " + DemX(x));

        TimDuongMin();

        Console.Write("Nhap x can xoa: ");
        int k = int.Parse(Console.ReadLine());

        XoaDauTien(k);

        Console.WriteLine("Danh sach sau khi xoa:");
        XuatDanhSach();
    }

    static int DemX(int x)
    {
        int dem = 0;
        Node p = Head;

        while (p != null)
        {
            if (p.Data == x)
                dem++;

            p = p.Next;
        }

        return dem;
    }

    static void TimDuongMin()
    {
        int min = int.MaxValue;
        bool timThay = false;
        Node p = Head;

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
            Console.WriteLine("So duong nho nhat: " + min);
        else
            Console.WriteLine("Khong co so duong!");
    }

    static void XoaDauTien(int x)
    {
        if (Head == null)
            return;

        if (Head.Data == x)
        {
            Head = Head.Next;
            return;
        }

        Node p = Head;

        while (p.Next != null && p.Next.Data != x)
        {
            p = p.Next;
        }

        if (p.Next != null)
        {
            p.Next = p.Next.Next;
        }
    }

    // ==================================================
    // BAI 5: DANH SACH LIEN KET DON
    // ==================================================

    static void Bai5()
    {
        Console.WriteLine("\n========== BAI 5 ==========");

        NhapDanhSach();

        Console.WriteLine("Danh sach:");
        XuatDanhSach();

        Console.WriteLine("Phan tu lon nhat: " + TimMax());

        Console.WriteLine("Tong danh sach: " + TongDanhSach());

        Console.WriteLine("So luong so nguyen to: " + DemNguyenTo());

        DemAmDuong0();

        Console.Write("Nhap x: ");
        int x = int.Parse(Console.ReadLine());

        Console.WriteLine("So lan xuat hien cua x: " + DemX(x));

        TimDuongMin();
    }

    static int TimMax()
    {
        if (Head == null)
            return 0;

        int max = Head.Data;
        Node p = Head;

        while (p != null)
        {
            if (p.Data > max)
                max = p.Data;

            p = p.Next;
        }

        return max;
    }

    static int TongDanhSach()
    {
        int tong = 0;
        Node p = Head;

        while (p != null)
        {
            tong += p.Data;
            p = p.Next;
        }

        return tong;
    }

    static bool KiemTraNT(int x)
    {
        if (x < 2)
            return false;

        for (int i = 2; i <= x / i; i++)
        {
            if (x % i == 0)
                return false;
        }

        return true;
    }

    static int DemNguyenTo()
    {
        int dem = 0;
        Node p = Head;

        while (p != null)
        {
            if (KiemTraNT(p.Data))
                dem++;

            p = p.Next;
        }

        return dem;
    }

    static void DemAmDuong0()
    {
        int am = 0;
        int duong = 0;
        int so0 = 0;

        Node p = Head;

        while (p != null)
        {
            if (p.Data < 0)
                am++;
            else if (p.Data > 0)
                duong++;
            else
                so0++;

            p = p.Next;
        }

        Console.WriteLine("So am: " + am);
        Console.WriteLine("So duong: " + duong);
        Console.WriteLine("So 0: " + so0);
    }
}

