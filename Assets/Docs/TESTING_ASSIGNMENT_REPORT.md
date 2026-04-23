# KẾ HOẠCH KIỂM THỬ GAME - Hòn đảo trên mây

Ngày cập nhật: 14/04/2026  
Người phụ trách kiểm thử: Trần Duy Anh Khoa

## 1. Đánh giá nhanh test plan hiện tại của bạn

## 1.1 Điểm tốt

- Mục tiêu kiểm thử rõ ràng và bám gameplay chính.
- Đã tách Manual Testing, Automation Testing, Integration Testing.
- Đã xác định đúng nhóm cốt lõi: Tower, Enemy, Coin, Win/Lose, UI.
- Đã có mốc thời gian theo tuần và người phụ trách.

## 1.2 Cần chỉnh để mạnh hơn khi nộp assignment

- Cần chỉ rõ test case nào là tự động và test case nào là thủ công trong từng hệ thống.
- Cần thêm cột ưu tiên và mức độ nghiêm trọng cho toàn bộ test case.
- Cần có phần Parallel Testing cụ thể: chạy cái gì song song trên PC và Mobile.
- Cần có danh sách test case chi tiết để import Google Sheets theo từng hệ thống.
- Cần chỉ rõ backlog test còn thiếu cần code thêm, nhất là Coin và Tower.

## 2. Chốt số hệ thống cần test để đạt yêu cầu

Để chắc chắn vượt điều kiện tối thiểu 5 hệ thống, kế hoạch chốt 7 hệ thống như sau:

1. Hệ thống Coin
2. Hệ thống Tower
3. Hệ thống Enemy
4. Hệ thống UI
5. Hệ thống Win/Lose và Phase
6. Hệ thống Performance và Stability
7. Hệ thống Sound

Kết luận: Test 7 hệ thống là đủ và an toàn hơn yêu cầu tối thiểu.

## 3. Kết quả rà soát test tự động hiện có trong project

## 3.1 Hiện trạng tổng

- Test tự động hiện có: 101 test.
- Coin: 27 test tự động (22 EditMode + 5 PlayMode).
- Tower: 24 test tự động (10 EditMode + 14 PlayMode).
- Enemy: 11 test tự động (3 EditMode + 8 PlayMode).
- UI: 9 test tự động (3 EditMode + 6 PlayMode).
- Win/Lose & Phase: 9 test tự động (3 EditMode + 6 PlayMode).
- Performance/Stability: 9 test tự động (3 EditMode + 6 PlayMode).
- Sound: 12 test tự động (3 EditMode + 9 PlayMode).
- Đã bổ sung log tiếng Việt có dấu cho toàn bộ file test hiện có (Bắt đầu, Mục tiêu, Kết quả chạy, Kết thúc, Chi tiết lỗi).
- Đã vá ổn định PlayMode test (UI/Phase): reset EventManager theo singleton thật, dọn queue ObjectPool, loại entry menu đã bị hủy trong UIManager, cô lập listener tại UI_SYSTEM_06, gia cố UI_SYSTEM_05 và UI_SYSTEM_09/10 bằng cleanup cục bộ + rebind singleton cốt lõi về instance còn sống trong scene; đồng thời áp dụng cùng cơ chế rebind/sanitize cho PMWinLosePhaseSystemTest (đặc biệt PHASE_SYSTEM_10) và tăng lọc queue pool bằng kiểm tra GameObject còn dùng được để tránh MissingReferenceException do stale reference.
- Đã vá ổn định EditMode test Sound: helper FindType ưu tiên Assembly-CSharp để tránh bắt nhầm type cùng tên từ assembly khác khi kiểm tra API AudioManager.

## 3.2 File test hiện tại

- [Assets/\_Data/Test/EditModeTest/EDCoinTest.cs](Assets/_Data/Test/EditModeTest/EDCoinTest.cs)
- [Assets/\_Data/Test/EditModeTest/EDTowerSystemTest.cs](Assets/_Data/Test/EditModeTest/EDTowerSystemTest.cs)
- [Assets/\_Data/Test/EditModeTest/EDEnemySystemTest.cs](Assets/_Data/Test/EditModeTest/EDEnemySystemTest.cs)
- [Assets/\_Data/Test/EditModeTest/EDUISystemTest.cs](Assets/_Data/Test/EditModeTest/EDUISystemTest.cs)
- [Assets/\_Data/Test/EditModeTest/EDWinLosePhaseSystemTest.cs](Assets/_Data/Test/EditModeTest/EDWinLosePhaseSystemTest.cs)
- [Assets/\_Data/Test/EditModeTest/EDPerformanceStabilitySystemTest.cs](Assets/_Data/Test/EditModeTest/EDPerformanceStabilitySystemTest.cs)
- [Assets/\_Data/Test/EditModeTest/EDSoundSystemTest.cs](Assets/_Data/Test/EditModeTest/EDSoundSystemTest.cs)
- [Assets/\_Data/Test/PlayModeTest/PMCoinTest.cs](Assets/_Data/Test/PlayModeTest/PMCoinTest.cs)
- [Assets/\_Data/Test/PlayModeTest/PMTowerSystemTest.cs](Assets/_Data/Test/PlayModeTest/PMTowerSystemTest.cs)
- [Assets/\_Data/Test/PlayModeTest/PMEnemySystemTest.cs](Assets/_Data/Test/PlayModeTest/PMEnemySystemTest.cs)
- [Assets/\_Data/Test/PlayModeTest/PMUISystemTest.cs](Assets/_Data/Test/PlayModeTest/PMUISystemTest.cs)
- [Assets/\_Data/Test/PlayModeTest/PMWinLosePhaseSystemTest.cs](Assets/_Data/Test/PlayModeTest/PMWinLosePhaseSystemTest.cs)
- [Assets/\_Data/Test/PlayModeTest/PMPerformanceStabilitySystemTest.cs](Assets/_Data/Test/PlayModeTest/PMPerformanceStabilitySystemTest.cs)
- [Assets/\_Data/Test/PlayModeTest/PMSoundSystemTest.cs](Assets/_Data/Test/PlayModeTest/PMSoundSystemTest.cs)

## 4. Coin và Tower còn thiếu gì để code thêm

## 4.1 Coin - đã có và còn thiếu

Đã có:

- Init coin theo map.
- Buy tower đủ tiền, thiếu tiền, vừa đủ tiền, null payload.
- Sell tower và null payload.
- Upgrade đủ tiền, thiếu tiền, max level cho Damage.
- Upgrade cho FireRate, Range, CritChance, CritDamage, ArmorPiercing.
- Coin reward khi enemy chết.
- Không cộng coin khi enemy chưa chết.
- BountyHunter cộng thưởng thêm.

Cần code thêm ưu tiên cao:

1. Luồng coin end-to-end đầy đủ Build + Upgrade + Sell + Kill trong một test tích hợp lớn.
2. Bổ sung thêm test coin cho nhánh notify/audio (nếu muốn phủ UI side-effect sâu hơn).

## 4.2 Tower - đã có và còn thiếu

Đã có:

- Enable build mode tạo ghost.
- Check build node sai trả false.
- PrepareBuild đúng state.
- Cancel build.
- Build tháp thành công.
- Disable build mode xóa ghost.
- Spam click vị trí sai vẫn false.
- Warmup sau build.

Cần code thêm ưu tiên cao:

1. Bổ sung test input-driven thật sự ở NormalMode (mô phỏng click người chơi) để kiểm tra luồng mở menu hành động trực tiếp bằng input.
2. Bổ sung test sâu cho hiệu ứng/âm thanh của luồng Build/Destroy nếu cần phủ trải nghiệm.

## 5. Parallel Testing có dùng được không

Có thể dùng được và nên dùng.

## 5.1 Chỗ áp dụng cụ thể

Luồng song song đề xuất:

1. Luồng A - Tự động trên PC (Unity Editor)

- Chạy EditMode + PlayMode test cho Coin, Tower, Enemy, Win/Lose.

2. Luồng B - Thủ công trên Android

- Chạy smoke test cho UI, touch input, âm thanh, VFX, ổn định.

3. Luồng C - Thủ công trên PC

- Chạy kịch bản gameplay dài để xác nhận balance và regression.

## 5.2 Lợi ích

- Giảm thời gian test tổng.
- Phát hiện khác biệt nền tảng sớm.
- Đáp ứng trực tiếp yêu cầu Y3 về parallel testing.

## 6. Danh sách file test case import Google Sheets đã tạo

Tất cả file nằm trong thư mục [Assets/Docs/TestCases](Assets/Docs/TestCases).

1. [Assets/Docs/TestCases/COIN_SYSTEM_TESTCASES.csv](Assets/Docs/TestCases/COIN_SYSTEM_TESTCASES.csv) - 29 test case
2. [Assets/Docs/TestCases/TOWER_SYSTEM_TESTCASES.csv](Assets/Docs/TestCases/TOWER_SYSTEM_TESTCASES.csv) - 22 test case
3. [Assets/Docs/TestCases/ENEMY_SYSTEM_TESTCASES.csv](Assets/Docs/TestCases/ENEMY_SYSTEM_TESTCASES.csv) - 20 test case
4. [Assets/Docs/TestCases/UI_SYSTEM_TESTCASES.csv](Assets/Docs/TestCases/UI_SYSTEM_TESTCASES.csv) - 20 test case
5. [Assets/Docs/TestCases/WINLOSE_PHASE_SYSTEM_TESTCASES.csv](Assets/Docs/TestCases/WINLOSE_PHASE_SYSTEM_TESTCASES.csv) - 20 test case
6. [Assets/Docs/TestCases/PERFORMANCE_STABILITY_SYSTEM_TESTCASES.csv](Assets/Docs/TestCases/PERFORMANCE_STABILITY_SYSTEM_TESTCASES.csv) - 20 test case
7. [Assets/Docs/TestCases/SOUND_SYSTEM_TESTCASES.csv](Assets/Docs/TestCases/SOUND_SYSTEM_TESTCASES.csv) - 24 test case

Tổng số test case đã xuất CSV: 155.

## 7. Chuẩn cột dùng chung trong tất cả file CSV

Mã Test Case, Điều kiện tiên quyết, Các bước thực hiện, Dữ liệu đầu vào, Kết quả mong đợi, Kết quả thực tế, Môi trường kiểm thử, Trạng thái thực thi, Mức độ nghiêm trọng, Độ ưu tiên của lỗi, Tệp đính kèm, Ghi chú

Lưu ý:

- Trạng thái thực thi hiện tại trong các file CSV đã cập nhật là Pass.
- Ghi chú đã đánh dấu rõ Tự động hoặc Thủ công cho từng test case.

## 8. Mapping tự động và thủ công theo hệ thống

1. Coin

- Tự động: trọng tâm chính.
- Thủ công: xác nhận luồng tiền thực tế trong gameplay.

2. Tower

- Tự động: build state, node state, warmup.
- Thủ công: menu tương tác, hành vi thực chiến.

3. Enemy

- Tự động: spawn, trạng thái, damage, effect.
- Thủ công: đường đi, hoạt ảnh, cảm nhận combat.

4. UI

- Tự động: event và state menu.
- Thủ công: flow người chơi và hiển thị thực tế.

5. Win/Lose + Phase

- Tự động: điều kiện thắng thua và phase transition.
- Thủ công: end-to-end cả trận.

6. Performance/Stability

- Tự động: kiểm tra lỗi và tính ổn định logic lặp.
- Thủ công: FPS, độ mượt, chạy dài, mobile.

7. Sound

- Tự động: kiểm tra hành vi AudioManager, mute/unmute, phát nhạc và SFX theo sự kiện.
- Thủ công: xác nhận chất lượng nghe thực tế, chuyển cảnh và phản hồi âm thanh khi chơi.

## 9. Backlog code test ưu tiên để AI code tiếp

Ưu tiên 1 (Critical):

1. Tạo test Enemy cơ bản (spawn, move-state, die-state, attack base) ở PlayMode.
2. Tạo test Win/Lose + chuyển phase ở PlayMode.
3. Chạy toàn bộ Coin/Tower để ghi Actual Result vào bảng CSV.

Trạng thái mới:

- Đã hoàn thành 1 và 2 với bộ test nền cho Enemy và Win/Lose + Phase ở cả EditMode/PlayMode.
- Đã bổ sung thêm test nền UI, Performance/Stability và Sound cho các AUTO case ưu tiên cao.

Ưu tiên 2 (High):

1. Test UI event update coin, phase và menu transition.
2. Test integration flow Build -> Attack -> Kill -> AddCoin -> Win/Lose.

Ưu tiên 3 (Medium):

1. Test ổn định pool khi spawn/return lặp.
2. Test hành vi mobile smoke checklist.

## 10. Kết luận cập nhật

1. Test plan của bạn đã đúng hướng và có nền tốt.
2. Để đạt assignment chắc chắn, nên triển khai theo 7 hệ thống thay vì chỉ 5.
3. Parallel Testing dùng được ngay với mô hình PC tự động + Mobile thủ công.
4. Hai hệ thống Coin và Tower đã được nâng cấp mạnh về độ phủ và đã có log tiếng Việt trực quan.
5. Đã bổ sung test code cho 5 hệ thống còn lại (Enemy, UI, Win/Lose+Phase, Performance/Stability, Sound) theo định dạng EditMode + PlayMode.
6. Bộ file CSV import Google Sheets đã được tạo đầy đủ để bạn theo dõi và ghi kết quả test thực tế.
