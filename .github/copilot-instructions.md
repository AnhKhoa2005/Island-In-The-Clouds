# Quy chuẩn AI viết test cho GAM301_Assignment

Áp dụng cho mọi test mới trong thư mục `Assets/_Data/Test/**`.
Mục tiêu là AI phải viết test giống phong cách đã dùng ở `EDCoinTest`, `EDTowerSystemTest`, `PMCoinTest`, `PMTowerSystemTest`.

## 1) Quy tắc đặt tên file và class

- EditMode: `ED<SystemName>Test.cs`, class `ED<SystemName>Test`.
- PlayMode: `PM<SystemName>Test.cs`, class `PM<SystemName>Test`.
- Tên test method phải có mã và ý nghĩa rõ:
  - `COIN_03_BuyTower_WithEnoughCoin_DecreasesCoin`
  - `TOWER_SYSTEM_05_BuildTower_SpawnsTower`

## 2) Bắt buộc logging tiếng Việt có dấu

Mỗi test phải có đủ các mốc sau:

- `[Bắt đầu][<SYSTEM>][<TestName>] <ý nghĩa test tiếng Việt>`
- `[Mục tiêu][<SYSTEM>][<TestName>] <mục tiêu nghiệp vụ>`
- `[Kết quả chạy][<SYSTEM>][<TestName>] <dữ liệu thực thi trong test>`
- `[Kết thúc][<SYSTEM>][<TestName>] PASS|FAIL | Thời gian: <ms>`
- Khi fail: `[Chi tiết lỗi][<SYSTEM>][<TestName>] <message>`

Log phải ghi ra cả:

- `TestContext.Progress.WriteLine(...)`
- `Debug.Log(...)` (hoặc `Debug.LogError(...)` khi lỗi)

## 3) Bắt buộc có ý nghĩa test tiếng Việt

Mỗi class test phải có hàm map tên test -> ý nghĩa tiếng Việt, ví dụ:

- `GetVietnameseMeaning(string testName)`

Nếu không có mapping cụ thể, trả về câu mặc định tiếng Việt.

## 4) Bắt buộc log kết quả nghiệp vụ (không chỉ PASS/FAIL)

Trong từng test, phải log dữ liệu trước/sau để đọc được hành vi thực tế.

Ví dụ:

- Coin: `coin trước`, `coin sau`, `chênh lệch`, `cộng/trừ/không đổi`.
- Tower: `state trước/sau`, `isBuilt`, `ghostObject`, `selectedTower`, `poolType`.
- Enemy/UI/WinLose: log các biến nghiệp vụ chính trước/sau action.

## 5) Ngôn ngữ thông báo Assert

Toàn bộ message Assert/Fail/NotNull phải dùng tiếng Việt có dấu.
Không để lẫn chuỗi tiếng Anh như `not found`, `Cannot find`, `failed`, `empty`.

## 6) Mẫu SetUp/TearDown chuẩn

```csharp
private DateTime testStartTime;
private readonly List<string> executionDetails = new List<string>();

[SetUp]
public void SetUp()
{
    testStartTime = DateTime.UtcNow;
    executionDetails.Clear();
    string testName = TestContext.CurrentContext.Test.Name;
    EmitInfo($"[Bắt đầu][SYSTEM][{testName}] {GetVietnameseMeaning(testName)}");
    EmitInfo($"[Mục tiêu][SYSTEM][{testName}] Kiểm tra nghiệp vụ ...");
}

[TearDown]
public void TearDown()
{
    TimeSpan duration = DateTime.UtcNow - testStartTime;
    var result = TestContext.CurrentContext.Result;
    bool isPass = result.Outcome.Status == TestStatus.Passed;

    if (executionDetails.Count == 0)
        EmitInfo($"[Kết quả chạy][SYSTEM][{TestContext.CurrentContext.Test.Name}] Không có dữ liệu trung gian, đối chiếu theo assert.");

    EmitInfo($"[Kết thúc][SYSTEM][{TestContext.CurrentContext.Test.Name}] {(isPass ? "PASS" : "FAIL")} | Thời gian: {duration.TotalMilliseconds:F0} ms");

    if (!isPass)
        EmitError($"[Chi tiết lỗi][SYSTEM][{TestContext.CurrentContext.Test.Name}] {result.Message}");
}

private static void EmitInfo(string message)
{
    TestContext.Progress.WriteLine(message);
    Debug.Log(message);
}

private static void EmitError(string message)
{
    TestContext.Progress.WriteLine(message);
    Debug.LogError(message);
}

private void LogExecution(string message)
{
    executionDetails.Add(message);
    EmitInfo($"[Kết quả chạy][SYSTEM][{TestContext.CurrentContext.Test.Name}] {message}");
}
```

## 7) Quy tắc EditMode với asmdef

Nếu gặp lỗi kiểu không resolve được type gameplay (ví dụ `CS0246` với `TowerStats`), ưu tiên dùng reflection để truy cập type/field/method thay vì tham chiếu compile-time trực tiếp.

## 8) Quy tắc an toàn khi viết test

- Không sửa gameplay code để ép test pass.
- Chỉ tạo/chỉnh test và helper liên quan.
- Dọn tài nguyên tạo tạm trong `TearDown`.
- Test phải độc lập, không phụ thuộc thứ tự chạy.
- Không được xóa file code hiện tại nếu không có yêu cầu rõ ràng từ người dùng.
- Không được thay đổi logic gameplay hiện có khi mục tiêu là cập nhật test hoặc tài liệu.
- Mọi chỉnh sửa phải theo nguyên tắc tối thiểu, tránh tác động ngoài phạm vi yêu cầu.

## 9) Khi thêm test cho hệ thống mới (Enemy/UI/WinLose/Performance)

AI phải làm đủ:

- Viết test theo format ở trên.
- Có log ý nghĩa + kết quả chạy chi tiết.
- Việt hóa toàn bộ log/assert messages.
- Cập nhật file test case CSV tương ứng trong `Assets/Docs/TestCases/`.
- Cập nhật báo cáo nếu số lượng test hoặc trạng thái thực thi thay đổi.

## 10) Bắt buộc đồng bộ tài liệu mỗi lần thay đổi test

- Mỗi lần có thay đổi ở code test hoặc test case (thêm/sửa/xóa), AI phải cập nhật ngay các file liên quan trong thư mục `Assets/Docs/` trong cùng lần làm việc.
- Tối thiểu phải kiểm tra và cập nhật: file test case CSV theo hệ thống trong `Assets/Docs/TestCases/` và báo cáo tổng hợp trong `Assets/Docs/TESTING_ASSIGNMENT_REPORT.md` nếu có thay đổi số lượng, trạng thái hoặc phạm vi test.
- Nếu thay đổi ảnh hưởng kế hoạch kiểm thử, cập nhật thêm `Assets/Docs/TEST_PLAN_HON_DAO_TREN_MAY.md` để giữ đồng bộ giữa code test và tài liệu.
- Không được để tình trạng code test đã đổi nhưng tài liệu Docs chưa phản ánh.

## 11) Khi file trong Docs thay đổi, phải đồng bộ phần liên quan

- Nếu bất kỳ file nào trong `Assets/Docs/` được thêm/sửa/xóa, AI phải rà soát các tài liệu liên quan và cập nhật chéo khi cần.
- Tối thiểu cần kiểm tra tính nhất quán giữa: `Assets/Docs/TestCases/*.csv`, `Assets/Docs/TESTING_ASSIGNMENT_REPORT.md`, `Assets/Docs/TEST_PLAN_HON_DAO_TREN_MAY.md`.
- Không được để tình trạng báo cáo tổng, kế hoạch kiểm thử và test case CSV mâu thuẫn nhau về số lượng test, phạm vi hệ thống hoặc trạng thái thực thi.

## 12) Bắt buộc reset trạng thái trước/sau mỗi test

- Mọi test case phải có `[SetUp]` và `[TearDown]` hoặc cơ chế tương đương để reset trạng thái, tránh ảnh hưởng chéo giữa các test.
- Khi test liên quan gameplay state, bắt buộc reset/tái tạo các giá trị trọng yếu: HP, đạn/ammo, vị trí/transform, cooldown, target, danh sách runtime và singleton tạm.
- Với object tạo trong test, phải dọn dẹp triệt để trong `TearDown` (DestroyImmediate/clear list/reset singleton).
- Không được phụ thuộc thứ tự chạy test; mỗi test phải tự khởi tạo đủ context cần thiết.

## 13) Quy tắc Parallel Testing và Batch Mode

- Nếu chưa có cấu hình chạy test tự động song song hoặc CI, AI phải đề xuất/chuẩn bị cấu hình khi người dùng yêu cầu tối ưu thời gian test.
- Khi cần chạy test tự động hàng loạt, ưu tiên Batch Mode của Unity (`-batchmode -runTests`) để chạy ổn định, ít phụ thuộc UI Editor.
- Tách rõ EditMode và PlayMode khi chạy batch để dễ khoanh vùng lỗi và cho phép phân luồng song song nếu hạ tầng cho phép.
- Chỉ bật chạy song song cho nhóm test độc lập dữ liệu; test dùng chung state scene/singleton phải đảm bảo đã cô lập trước khi parallel.
