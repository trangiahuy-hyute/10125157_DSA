# Buổi 03 – Cây - Ngăn xếp

- **Họ tên:** Trần Gia Huy
- **MSV:** 10125157
- **Lớp:** 10125O.1

## 1. Bài đã làm
- Bài 1
- Bài 2
- Bài 3
- Bài 4

## 2. Cách chạy
Sử dụng lệnh:
dotnet run --project Buoi03_Stack_Queue

## 3. Kết quả chạy

### Bài 1 – Mảng một chiều
```bash
=== Bai 1 ===
Nhap n: 5
a[0] = 1
a[1] = 2
a[2] = 3
a[3] = 4
a[4] = 5

Danh sach mang:
1 2 3 4 5

Nhap x: 10
Nhap vi tri k: 2

Mang sau khi chen:
1 2 10 3 4 5
```

### Bài 2 – Quản lý nhân viên
```bash
=== Bai 2 ===
Nhap so nhan vien: 3

Nhan vien thu 1
Ma nhan vien: NV01
Ho ten: Nguyen Van An
Nam sinh: 2003
Phong ban: IT
Luong co ban: 5000000
Thuong: 1000000

Nhan vien thu 2
Ma nhan vien: NV02
Ho ten: Tran Van Binh
Nam sinh: 2002
Phong ban: HR
Luong co ban: 4500000
Thuong: 1500000

Nhan vien thu 3
Ma nhan vien: NV03
Ho ten: Le Thi Chi
Nam sinh: 2004
Phong ban: IT
Luong co ban: 6000000
Thuong: 1200000

--- Cau a ---
Tong thuc linh: 19200000

--- Cau b ---
Nhan vien co luong co ban thap nhat:
Ma NV: NV02
Ho ten: Tran Van Binh
Luong co ban: 4500000

--- Cau c ---
So nhan vien co thuong >= 1200000: 2

--- Cau d ---
Danh sach sau khi sap xep:
NV02 - Tran Van Binh - HR
NV03 - Le Thi Chi - IT
NV01 - Nguyen Van An - IT

--- Cau e ---
Da tang luong co ban len 5%!

NV01 - Luong co ban: 5250000
NV02 - Luong co ban: 4725000
NV03 - Luong co ban: 6300000
```

### Bài 3 – Ma trận vuông
```bash
=== Bai 3 ===
Nhap cap ma tran n: 3

a[0,0] = 1
a[0,1] = 2
a[0,2] = 3
a[1,0] = 4
a[1,1] = 5
a[1,2] = 6
a[2,0] = 7
a[2,1] = 8
a[2,2] = 9

Ma tran vua nhap:
1   2   3
4   5   6
7   8   9

--- Cau a ---
Tong cac phan tu ma tran: 45

--- Cau b ---
So duong nho nhat: 1

--- Cau c ---
Tong duong cheo phu: 15

--- Cau d ---
Duong cheo chinh tang dan!
```

### Bài 4 – Danh sách liên kết đơn
```bash
=== Bai 4 ===
Nhap so phan tu: 6

Nhap gia tri: 5
Nhap gia tri: 2
Nhap gia tri: 7
Nhap gia tri: 2
Nhap gia tri: 9
Nhap gia tri: 1

Danh sach vua nhap:
5 2 7 2 9 1

Nhap x can dem: 2

--- Cau a ---
So lan xuat hien cua 2: 2

--- Cau b ---
Phan tu duong nho nhat: 1

--- Cau c ---
Danh sach sau khi xoa:
5 7 2 9 1
```
