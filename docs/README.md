# Tích hợp 7SystemHelper Native vào backend C#

Chọn bộ thư viện theo hệ điều hành và kiến trúc của **máy chạy backend**. Với Docker, dùng nền tảng của container.

| Nền tảng | Thư mục | File native |
| --- | --- | --- |
| Windows x64 | [`native/win-x64`](native/win-x64/) | `7SystemHelper.Native.dll` |
| Linux x64, glibc 2.34 trở lên | [`native/linux-x64`](native/linux-x64/) | `7SystemHelper.Native.so` |

Bản Linux dùng glibc. Docker image Alpine cần bản `linux-musl-x64` riêng.

## Thêm vào project backend

1. Chép **cả hai file** từ thư mục của nền tảng đã chọn vào project. Giữ nguyên tên file.
2. Thêm reference đến `7SystemHelper.dll` của bộ đã chọn.
3. Cấu hình để file native được chép cạnh `7SystemHelper.dll` trong thư mục output và publish.

Ví dụ, nếu chép bộ Linux vào `lib/7SystemHelper/linux-x64/` bên cạnh file `.csproj`, thêm khối sau vào `.csproj`.

```xml
<ItemGroup>
  <Reference Include="7SystemHelper">
    <HintPath>lib/7SystemHelper/linux-x64/7SystemHelper.dll</HintPath>
    <Private>true</Private>
  </Reference>
  <Content Include="lib/7SystemHelper/linux-x64/7SystemHelper.Native.so"
           Link="7SystemHelper.Native.so"
           CopyToOutputDirectory="PreserveNewest"
           CopyToPublishDirectory="PreserveNewest" />
</ItemGroup>
```

Với Windows, thay `linux-x64` thành `win-x64` và `7SystemHelper.Native.so` thành `7SystemHelper.Native.dll` trong ví dụ.

Sau khi chạy `dotnet publish`, kiểm tra `7SystemHelper.dll` và file native có mặt cùng cấp trong thư mục publish. Khi deploy bằng Docker, chép toàn bộ thư mục publish vào image chạy backend để cả hai file đi cùng nhau.

Khi nâng cấp để dùng `CheckPassword`, thay cả `7SystemHelper.dll` và file native bằng hai file trong cùng một bộ.

## Tạo giá trị `SecondaryPassword`

```csharp
using SevenSystemHelper;

string encodedPassword = PasswordHelper.EncryptPass(password);
```

Hàm trả về chuỗi 64 ký tự theo định dạng `SecondaryPassword` của 7System. Đầu vào tối đa 21 đơn vị UTF-16, tính theo `password.Length` trong C#.

## Kiểm tra mật khẩu khi đăng nhập

Đọc `SecondaryPassword` của tài khoản từ cơ sở dữ liệu rồi truyền vào tham số thứ hai.

```csharp
using SevenSystemHelper;

bool passwordMatches = PasswordHelper.CheckPassword(inputPassword, storedSecondaryPassword);
```

Hàm trả về `true` nếu mật khẩu khớp. Mật khẩu sai, bỏ trống, vượt giới hạn hoặc giá trị lưu sai định dạng trả về `false`. Dùng `CheckPassword` cho cả giá trị 7System đã lưu và giá trị mới tạo bằng `EncryptPass`.

## Lỗi khi nạp thư viện

Nếu gặp `DllNotFoundException`, kiểm tra thư mục publish có đủ hai file của cùng một bộ và file native khớp với hệ điều hành, kiến trúc của môi trường chạy.
