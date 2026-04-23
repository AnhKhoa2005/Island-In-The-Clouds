# KẾ HOẠCH KIỂM THỬ GAME

## Hòn đảo trên mây

Phiên bản tài liệu: 1.0  
Ngày cập nhật: 14/04/2026  
Người phụ trách: Trần Duy Anh Khoa

## I. GIỚI THIỆU

Mục đích của kế hoạch kiểm thử là mô tả phương pháp kiểm thử cho game Hòn đảo trên mây được phát triển bằng Unity.

Tài liệu này trình bày:

- Mục tiêu kiểm thử.
- Phạm vi kiểm thử.
- Phương pháp kiểm thử.
- Môi trường kiểm thử.
- Mốc thời gian và kết quả bàn giao.

Mục tiêu chung của giai đoạn kiểm thử là đảm bảo các tính năng và cơ chế gameplay chính hoạt động đúng như mong đợi trước khi hoàn thiện sản phẩm.

## II. MỤC TIÊU VÀ NHÂN SỰ KIỂM THỬ

### a) Mục tiêu

- Đảm bảo game hoạt động đúng với thiết kế gameplay.
- Xác minh tính ổn định của các hệ thống chính trong game.
- Kiểm tra sự tương tác giữa các hệ thống Tower, Enemy và tài nguyên.
- Kiểm tra gameplay, UI, hiệu suất và độ ổn định tổng thể.

### b) Thành viên kiểm thử

| Tên thành viên    | Vai trò                   |
| ----------------- | ------------------------- |
| Trần Duy Anh Khoa | Quản lý kiểm thử / Tester |

## III. PHẠM VI KIỂM THỬ

### a) Phạm vi bao gồm

| Hệ thống                | Nội dung kiểm thử chính                                                 | Loại kiểm thử                       |
| ----------------------- | ----------------------------------------------------------------------- | ----------------------------------- |
| Tower System            | Xây tower, tấn công enemy, nâng cấp tower, bán tower                    | Tự động + Thủ công                  |
| Coin System             | Nhận coin khi kill, tiêu coin khi build/upgrade, hoàn coin khi sell     | Tự động + Thủ công                  |
| Enemy System            | Spawn enemy, di chuyển theo đường, gây damage lên base, trạng thái chết | Tự động + Thủ công                  |
| UI System               | Hiển thị coin, hiển thị máu base, menu xây tower, kết quả trận          | Tự động + Thủ công                  |
| Win/Lose & Phase        | Điều kiện thắng thua, chuyển phase, replay/next level                   | Tự động + Thủ công                  |
| Performance & Stability | Độ mượt, ổn định phiên chơi dài, smoke test đa nền tảng                 | Chủ yếu thủ công + một phần tự động |
| Sound System            | Nhạc nền, hiệu ứng âm thanh UI/gameplay, mute/unmute, volume            | Tự động + Thủ công                  |

Ghi chú: Kế hoạch này kiểm thử 7 hệ thống, vượt yêu cầu tối thiểu 5 hệ thống.

### b) Phạm vi không bao gồm

- Kiểm thử hệ thống máy chủ hoặc dịch vụ bên ngoài.
- Stress testing/load testing quy mô lớn như môi trường production MMO.

## IV. PHƯƠNG PHÁP KIỂM THỬ

### a) Kiểm thử thủ công (Manual Testing)

Thực hiện bằng cách chơi game như người chơi thực tế để đánh giá tính đúng đắn và trải nghiệm.

Phạm vi thủ công ưu tiên:

- Giao diện UI và menu xây tower.
- Hiển thị coin và máu base.
- Luồng gameplay end-to-end theo phase.
- Âm thanh, hiệu ứng và cảm nhận thực tế khi chiến đấu.

### b) Kiểm thử tự động (Automation Testing)

Sử dụng Unity Test Framework để kiểm thử các logic lặp lại và logic cốt lõi.

Công cụ:

- Unity Test Framework.
- Unity Test Runner.

Phạm vi tự động:

- Coin System: khởi tạo coin, buy/upgrade/sell, thưởng coin theo kill.
- Tower System: BuildMode, ghost, build/cancel, kiểm tra dữ liệu map.
- Enemy System: spawn, damage/death, hiệu ứng kỹ năng (slow/burn).
- UI System: đổi menu, popup, cập nhật event UI theo state gameplay.
- Win/Lose & Phase: chuyển phase, điều kiện thắng/thua, luồng Lose từ MainBase.
- Performance & Stability: kiểm tra ổn định pool/state với thao tác lặp.
- Sound System: phát nhạc nền/SFX, mute/unmute, volume và trigger theo sự kiện.

Tổ chức chạy tự động:

- Ưu tiên tách luồng EditMode và PlayMode khi chạy batch để dễ khoanh vùng lỗi.
- Khuyến nghị Batch Mode Unity: `-batchmode -runTests -testPlatform editmode` và `-batchmode -runTests -testPlatform playmode`.

### c) Kiểm thử tích hợp (Integration Testing)

Kiểm tra tương tác giữa các hệ thống:

- Tower ↔ Enemy.
- Enemy ↔ Base.
- Coin System ↔ Tower System.
- Gameplay ↔ UI.

### d) Parallel Testing (Kiểm thử song song)

Áp dụng được cho dự án hiện tại.

Cách áp dụng:

- Luồng 1 (PC - Unity Editor): chạy test tự động EditMode + PlayMode.
- Luồng 2 (Android Device): chạy manual smoke test UI, touch input, âm thanh, hiệu ứng.
- Luồng 3 (PC Manual): chạy kịch bản gameplay dài để bắt lỗi hồi quy.

Lợi ích:

- Rút ngắn thời gian kiểm thử tổng.
- Phát hiện sớm khác biệt giữa PC và Mobile.
- Dễ mở rộng chạy song song theo nhóm test độc lập dữ liệu.

## V. MÔI TRƯỜNG KIỂM THỬ

### a) Môi trường phần mềm

| Thành phần     | Phiên bản/Công cụ    |
| -------------- | -------------------- |
| Unity          | 2022.3.62f2          |
| IDE            | Visual Studio Code   |
| Test Framework | Unity Test Framework |

### b) Môi trường phần cứng

| Thành phần         | Cấu hình                                             |
| ------------------ | ---------------------------------------------------- |
| Máy kiểm thử chính | Laptop Lenovo                                        |
| CPU                | Ryzen 5 hoặc tương đương                             |
| GPU                | GTX 4060 hoặc tương đương                            |
| RAM                | Từ 16 GB trở lên                                     |
| Thiết bị bổ sung   | 1 điện thoại Android tầm trung để kiểm thử song song |

## VI. MỐC THỜI GIAN VÀ KẾT QUẢ BÀN GIAO

| Mốc thời gian | Tên công việc                          | Đặc tả đầu ra                                                                        |
| ------------- | -------------------------------------- | ------------------------------------------------------------------------------------ |
| Tuần 1        | Kiểm thử Tower System, Coin System     | Hoàn tất test case tự động và thủ công cho Tower/Coin, cập nhật kết quả vào file CSV |
| Tuần 2        | Kiểm thử UI                            | Hoàn tất test case UI và smoke test luồng menu chính                                 |
| Tuần 3        | Kiểm thử Enemy System                  | Hoàn tất test case spawn/move/damage/state của enemy                                 |
| Tuần 4        | Kiểm thử Win/Lose và Phase             | Hoàn tất test case điều kiện thắng-thua và chuyển phase                              |
| Tuần 5        | Performance, Parallel testing, Báo cáo | Chạy song song PC/Mobile, cập nhật báo cáo tổng hợp và danh sách lỗi                 |

## VII. QUẢN LÝ TEST CASE VÀ CẬP NHẬT LIÊN TỤC

Các file test case chuẩn import Google Sheets đang đặt tại thư mục:

- Assets/Docs/TestCases

Danh sách file:

- Assets/Docs/TestCases/COIN_SYSTEM_TESTCASES.csv
- Assets/Docs/TestCases/TOWER_SYSTEM_TESTCASES.csv
- Assets/Docs/TestCases/ENEMY_SYSTEM_TESTCASES.csv
- Assets/Docs/TestCases/UI_SYSTEM_TESTCASES.csv
- Assets/Docs/TestCases/WINLOSE_PHASE_SYSTEM_TESTCASES.csv
- Assets/Docs/TestCases/PERFORMANCE_STABILITY_SYSTEM_TESTCASES.csv
- Assets/Docs/TestCases/SOUND_SYSTEM_TESTCASES.csv

Chuẩn cột dùng chung:

- Mã Test Case
- Điều kiện tiên quyết
- Các bước thực hiện
- Dữ liệu đầu vào
- Kết quả mong đợi
- Kết quả thực tế
- Môi trường kiểm thử
- Trạng thái thực thi
- Mức độ nghiêm trọng
- Độ ưu tiên của lỗi
- Tệp đính kèm
- Ghi chú

Quy tắc cập nhật:

- Khi code gameplay thay đổi, cập nhật test case liên quan trong file CSV hệ thống tương ứng.
- Không xóa test case cũ; chỉ cập nhật trạng thái, kết quả thực tế và ghi chú.
- Mọi bug phát hiện phải liên kết lại bằng mã bug trong cột Ghi chú hoặc Tệp đính kèm.
- Với test tự động, log phải dùng tiếng Việt có dấu rõ ràng và có định dạng tối thiểu: "BẮT ĐẦU", "KẾT QUẢ" (PASS/FAIL), thời gian chạy.
- Khi test FAIL, bắt buộc log dữ liệu kỳ vọng/thực tế và thông tin lỗi để truy vết nhanh.

## VIII. TIÊU CHÍ HOÀN THÀNH KIỂM THỬ

Dự án được coi là hoàn thành kiểm thử vòng hiện tại khi:

- Tất cả hệ thống trọng yếu có test case và đã được thực thi.
- Không còn lỗi mức nghiêm trọng Cao/Critical chưa xử lý.
- Các luồng gameplay chính chạy ổn định trên PC.
- Đã có kết quả kiểm thử song song tối thiểu 1 vòng trên Android.
- Báo cáo và file test case CSV được cập nhật đầy đủ.

## IX. KẾT LUẬN

Tài liệu này mô tả kế hoạch kiểm thử cho game Hòn đảo trên mây với định hướng kiểm thử rõ ràng theo 7 hệ thống cốt lõi.

Việc kết hợp kiểm thử thủ công, tự động, tích hợp và song song giúp đảm bảo game hoạt động đúng theo thiết kế và giữ được trải nghiệm ổn định cho người chơi.

## X. TRẠNG THÁI ĐỒNG BỘ TÀI LIỆU (14/04/2026)

Snapshot hiện tại để đồng bộ với báo cáo tổng hợp và các file CSV TestCases:

- Tổng test tự động đã có trong project: 101 test.
- Coin: 27 test (22 EditMode + 5 PlayMode).
- Tower: 24 test (10 EditMode + 14 PlayMode).
- Enemy: 11 test (3 EditMode + 8 PlayMode).
- UI: 9 test (3 EditMode + 6 PlayMode).
- Win/Lose & Phase: 9 test (3 EditMode + 6 PlayMode).
- Performance/Stability: 9 test (3 EditMode + 6 PlayMode).
- Sound: 12 test (3 EditMode + 9 PlayMode).

Ghi chú thực thi:

- Trạng thái trong các file CSV TestCases hiện đã cập nhật `Pass` và cột kết quả thực tế đã được điền đầy đủ.
- Đợt ổn định gần nhất tập trung vào nhóm PlayMode UI/Phase (`UI_SYSTEM_05`, `PHASE_SYSTEM_10`) để giảm lỗi `MissingReferenceException` do stale reference.
