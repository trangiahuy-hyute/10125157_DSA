
# BÀI TẬP: SẮP XẾP MẢNG BẰNG THUẬT TOÁN NỔI BỌT (BUBBLE SORT)
## 1. Input / Output

**Input:**

Một mảng số nguyên.

Ví dụ:
```text
nums = [5, 3, 8, 1, 2]
```

**Output:**

Mảng sau khi được sắp xếp tăng dần.

```text
[1, 2, 3, 5, 8]
```

## 2. Ý tưởng thuật toán

Bubble Sort (sắp xếp nổi bọt) là thuật toán sắp xếp dựa trên việc so sánh các cặp phần tử liền kề.

Các bước thực hiện:

1. Duyệt mảng từ đầu đến cuối.
2. So sánh hai phần tử đứng cạnh nhau.
3. Nếu phần tử phía trước lớn hơn phần tử phía sau thì đổi chỗ hai phần tử.
4. Sau mỗi lượt duyệt, phần tử lớn nhất trong phần chưa sắp xếp sẽ được đưa về cuối mảng.
5. Tiếp tục thực hiện cho đến khi mảng được sắp xếp hoàn toàn.

## 3. Mã giả (Pseudocode)

```text
BUBBLE_SORT(nums):

    n = độ dài mảng

    Tu i = 0 den n - 2:

        Tu j = 0 den n - i - 2:

            Neu nums[j] > nums[j + 1]:

                temp = nums[j]
                nums[j] = nums[j + 1]
                nums[j + 1] = temp

    Tro ve nums
```

## 4. Demo thuật toán

Cho mảng ban đầu:

```text
[5, 3, 8, 1, 2]
```

**Lượt 1:**

- So sánh 5 và 3: đổi chỗ.
- So sánh 5 và 8: giữ nguyên.
- So sánh 8 và 1: đổi chỗ.
- So sánh 8 và 2: đổi chỗ.

Kết quả:

```text
[3, 5, 1, 2, 8]
```

**Lượt 2:**

- So sánh 3 và 5: giữ nguyên.
- So sánh 5 và 1: đổi chỗ.
- So sánh 5 và 2: đổi chỗ.

Kết quả:

```text
[3, 1, 2, 5, 8]
```

**Lượt 3:**

- So sánh 3 và 1: đổi chỗ.
- So sánh 3 và 2: đổi chỗ.

Kết quả:

```text
[1, 2, 3, 5, 8]
```

**Lượt 4:**

- So sánh 1 và 2: giữ nguyên.

Kết quả cuối cùng:

```text
[1, 2, 3, 5, 8]
```

## 5. Code C#

```csharp
using System;

class Program
{
    static int[] BubbleSort(int[] nums)
    {
        int n = nums.Length;

        for (int i = 0; i < n - 1; i++)
        {
            for (int j = 0; j < n - i - 1; j++)
            {
                if (nums[j] > nums[j + 1])
                {
                    int temp = nums[j];
                    nums[j] = nums[j + 1];
                    nums[j + 1] = temp;
                }
            }
        }

        return nums;
    }

    static void Main()
    {
        int[] nums = { 5, 3, 8, 1, 2 };

        BubbleSort(nums);

        Console.WriteLine("Mang sau khi sap xep:");

        for (int i = 0; i < nums.Length; i++)
        {
            Console.Write(nums[i] + " ");
        }
    }
}
```

**Kết quả chạy chương trình:**

```text
Mang sau khi sap xep:
1 2 3 5 8
```
