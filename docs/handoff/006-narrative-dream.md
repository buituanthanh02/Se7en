# 006 — Narrative "Giấc Mơ Lớp Học": Hint tường dọc tuyến + White-out Thức Giấc     Cỡ: M     Trạng thái: Chờ review
Đang cầm: Claude        AI tham gia: Claude, Antigravity
Nhánh: `006-narrative-dream` (tách trên nền `005-vfx-hazard-polish` `fb7a380`)     Liên quan: `005-vfx-hazard-polish.md`

## Mục tiêu phiếu 006 (người làm chốt 06:04 — phương án A làm vỏ + câu meta C làm mồi)
Bọc lớp kể chuyện "giấc mơ" quanh toàn bộ trải nghiệm **mà không đụng 1 dòng logic gameplay nào**: (1) chữ phấn trên tường dọc tuyến dạy người chơi dần dần rằng đây là giấc mơ và **cổng sáng = cửa thức dậy**; (2) đoạn cuối Ngày 2 thế giới "tan" vào sáng theo công thức Journey/LN2; (3) chạm GoalZone Ngày 2 = white-out trắng thức giấc (không phải đen) + tiếng chuông + 3 dòng chữ kết; (4) nút Reset/"Vào Ngày 2" đổi nhãn cho khớp câu chuyện, giữ nguyên 100% logic.

## Câu chuyện đã chốt (người làm duyệt 06:04)
Char9 là học sinh ngủ gục đêm trước khai trường, mơ mình tí hon lạc trong trường. Ngày 1 = giấc mơ vui; khoảnh khắc hù = giấc mơ biết mình là mơ; Ngày 2 = cơn ác mộng nửa đêm; GoalZone Ngày 2 = **thức dậy**. Dòng kết giữ **2 câu cả hai** (người làm chọn combined):
- *"Char9 vẫn đội mũ cao bồi khi bước vào lớp."* (dịu)
- *"PS: Hạn nộp bài là ngày mai — nhớ thức dậy đúng giờ."* (meta — câu cuối cùng của game)

## Phạm vi — Làm / Không làm
**Làm (P0 trước):**
- **P0a · 4 dòng chữ phấn tường (Ngày 1) — vị trí + text CHÍNH XÁC từng dòng (Antigravity chỉ paste, không tự viết lại):**
  1. **Tủ đồ xuất phát** (mặt tủ sát chỗ spawn, hướng nhìn mặc định camera): text màu trắng phấn mờ (alpha ~0.65), nghiêng nhẹ: `"Hơi nóng... lớp học hôm nay sao lạ..."` — kích thước lớn vừa đọc được từ 2 m.
  2. **Bên khung ống gió 1** (`Cube_004`, đặt lệch phải khung, người chơi chờ cửa mở là thấy): `"Ống gió... chỉ trong mơ tôi mới chui được vào đây."`
  3. **Cạnh nút Cyan** (tường sát `Cube_8.060`, người chơi đứng chờ platform mở): `"Có tiếng chuông... đâu đó rất xa..."` (text màu phấn xanh nhạt #BFE8FF để gợi chuông, vẫn mờ).
  4. **Trước vent 2** (`Cube_8.058`, tường bên trái khung): `"Mẹ từng nói: lỡ mơ gì thì tìm cửa sáng mà bước ra."` — dòng này là **mồi quan trọng nhất** dạy "cửa sáng = ra".
  - Kỹ thuật: 4 TextMeshPro TextMesh world-space (billboard TẮT — chữ dính tường như vết viết tay, không quay theo cam), font mặc định của HUD (giữ dấu tiếng Việt sắc), scale ~0.05 units chữ, fade-in nhẹ khi player vào bán kính 3 m (script duy nhất `WallHintText.cs` ~40 dòng, gắn từng text, dùng `OnTriggerEnter` hoặc distance check trong `LateUpdate` — 4 object nên không cần object pool).
- **P0b · Đổi chữ Ngày 2 (cùng 4 vị trí):** khi `GameModeController.IsHardMode = true`, cùng 4 dòng chữ **đổi thành màu đỏ `#FF3B30` + méo chữ (skew ~8° + outline đỏ đậm)** với text: 1. `"ĐỪNG TIN TIẾNG CHUÔNG..."` 2. `"CHÚNG ĐANG XEM MÌNH..."` 3. `"ĐỪNG DỪNG LẠI..."` 4. `"CỬA SÁNG LÀ CỦA KIA..."` — dòng 4 là mồi chỉ thẳng cổng mà không nói "đi tới cổng để thức dậy".
- **P0c · Awakening White-out khi chạm `GoalZone` Ngày 2:**
  1. Trigger tại `GoalZone` Ngày 2 (không đụng logic Win có sẵn — hook sau `OnWon` event).
  2. Khóa input di chuyển 0.6 s + dùng `PlayerMovement.AddExternalPlatformMotion` (đã có từ 005) đẩy Char9 tiến 2 bước về cổng.
  3. **Fade trắng `#FFFFFF` 0→1 trong 1.8 s** (overlay UI trắng — KHÔNG dùng màn đen); đồng thời `AudioManager` giảm volume nhạc/SFX về 30% trong 1.5 s rồi phát 1 tiếng chuông trường rõ (re-use `sfx_win` pitch 1.2, không asset mới).
  4. Giữ màn trắng **1.2 s im lặng tuyệt đối** — nhịp im tạo cảm giác tỉnh.
  5. Text hiện giữa màn trắng, 3 dòng fade-in cách nhau 1.2 s, mỗi dòng giữ 1.2 s rồi chìm:
     - Dòng 1: `"…Tiếng chuông reo."`
     - Dòng 2: `"Sáng hôm sau. Lớp học của em."`
     - Dòng 3 (2 dòng nhỏ dồn 1 khối): `"Char9 vẫn đội mũ cao bồi khi bước vào lớp."` + xuống dòng + `"PS: Hạn nộp bài là ngày mai — nhớ thức dậy đúng giờ."`
  6. Sau dòng 3: hiện panel Win Ngày 2 hiện có (giữ nguyên vị trí/nút), overlay trắng lùi alpha còn 0.35 làm nền — **không chặn nút**, Reset/"Mơ tiếp giấc này" hoạt động bình thường.
- **P0d · Đổi nhãn nút theo câu chuyện (chỉ text, không logic):** nút Reset trên Win Ngày 2 → nhãn `"Ngủ lại từ đầu"`; nút Ngày 2 trên Win Ngày 2 → `"Mơ tiếp giấc này"`; giữ logic cũ 100% (Reset vẫn về Ngày 1, "Mơ tiếp" vẫn bật Hard Mode). Prompt message dưới Menu chính thêm 1 dòng mờ: `"Một giấc mơ trước ngày khai trường."`
- **P1 · Thế giới "tan" vào sáng khi gần cổng Ngày 2 (Journey/LN2):** 1 `TriggerVolume` trước cổng FINISH Ngày 2 (bán kính ~4 m từ GoalZone): fog color lerp về trắng ấm `#FFF4E0` + fog density tăng ~30% trong 4 s + ambient volume giảm về 50% trong 3 s; đèn ấm `#FFB86B` + confetti giữ nguyên sáng nhất. Script `DreamDissolveZone.cs` ~50 dòng, dùng RenderSettings có sẵn, khôi phục sạch khi Reset (ghi original values trong `Awake` như `Day2MadnessAtmosphere` đã làm).
- **P2 (cắt nếu trễ):** hazard gần cổng Ngày 2 chậm dần 30% trong vùng dissolve; icon bóng ma nhỏ góc Objective nhấp nháy khi vào vùng dissolve.

**Không làm:** đụng logic `PlayerHealth.Win()/Die()`, `GameModeController`, `GoalZone.cs`, `HudController` flow (chỉ thêm hook event + đổi nhãn text nút); đổi input; thêm asset ngoài (chỉ TextMeshPro + AudioManager + RenderSettings có sẵn); đổi map/geometry; thêm hazard mới; đổi ánh sáng ngôn ngữ Cyan/Đỏ/Xanh; sửa fake-win 3 nhịp (giữ nguyên).

## Tệp dự kiến (★ = cần Unity Editor/MCP)
- `Assets/_Project/Scripts/Visuals/WallHintText.cs` (mới, ~40 dòng — quản lý 1 dòng chữ: fade-in theo khoảng cách + đổi text/màu theo Hard Mode)
- `Assets/_Project/Scripts/Visuals/AwakeningSequence.cs` (mới, ~80 dòng — white-out + chuông + 3 dòng kết + hook sau OnWon)
- `Assets/_Project/Scripts/Visuals/DreamDissolveZone.cs` (mới, ~50 dòng — P1)
- `Assets/_Project/Scripts/UI/HudController.cs` (chỉ đổi nhãn nút + thêm 1 dòng mờ dưới menu — không logic)
- `Assets/_Project/Scripts/Audio/AudioManager.cs` (thêm 1 hàm `PlayWakeBell()` re-use clip có sẵn)
- ★ Scene: 4 `WallHintText` (vị trí ghi ở P0a/P0b) + 1 `DreamDissolveZone` + 1 overlay trắng `AwakeningWhiteout` trên `HUD_Canvas` (Canvas Sorter trên cùng nhưng dưới panel Win)
- `PROJECT.md` §9 + phiếu này

## Tiêu chí xong (đo được) + bậc kiểm chứng (V0–V3)
- **V1:** biên dịch sạch, Console 0 lỗi/cảnh báo mới.
- **V2 (MCP Play Mode):**
  - Ngày 1: 4 dòng chữ phấn hiện đúng vị trí, fade-in khi lại gần, không che gameplay; đọc đủ text từ khoảng cách 2 m.
  - Ngày 2: cùng 4 vị trí hiện chữ đỏ méo, đúng text P0b.
  - Win Ngày 2: chuỗi chạy đúng trình tự — khóa input 0.6 s → trắng 1.8 s → chuông → im 1.2 s → 3 dòng → panel Win; tổng thời gian từ lúc chạm GoalZone tới panel ≤ 7.5 s; sau đó Reset hoạt động bình thường, `Time.timeScale = 1`, `Cursor.lockState = None`.
  - Win Ngày 1 (không qua 006): KHÔNG bị ảnh hưởng — vẫn Win thường + hù 3 nhịp như cũ.
  - Reset/Ngày 2 từ menu luôn về đúng chế độ (không rò rỉ static).
- **V3:** build `.exe` — chuỗi awakening chạy đúng, tiếng chuông phát, chữ sắc nét dấu tiếng Việt (người làm kiểm).
- Commit tách nhỏ: `[006-P0]` chữ tường + awakening, `[006-P1]` dissolve zone, `[006-P2]` nếu làm.

## Điều cấm / rủi ro / thứ có thể cắt nếu trễ hạn (2026-12-12)
- **Cấm:** đụng logic Win/Death/Reset/GameModeController/GoalZone; đổi input; thêm asset ngoài; đổi map/geometry; sửa fake-win; đổi ánh sáng ngôn ngữ màu; **không đụng tới `Time.timeScale` trong awakening (chỉ dùng unscaled time, tránh vỡ slow-mo Death đã có)**.
- **Rủi ro:** white-out che panel Win làm người chơi không bấm được → overlay trắng chỉ alpha 0.35 sau khi hiện panel, nút raycastTarget giữ nguyên; text tường che gameplay → scale nhỏ + alpha thấp + đặt lệch trục đi; chuông không kêu → fall-back im lặng (không crash); Reset giữa awakening → coroutine phải dừng sạch (`StopCoroutine` + `Time.timeScale = 1` + `Cursor.lockState = None` như mọi phiếu trước).
- **Cắt nếu trễ:** P2 icon nhấp nháy → P2 hazard chậm → P1 dissolve zone. **Bắt buộc giữ:** 4 dòng chữ tường Ngày 1 + white-out awakening + đổi nhãn nút. Nếu trễ nặng hơn: chỉ giữ white-out + đổi nhãn nút (bỏ 4 dòng chữ tường Ngày 2).
- Thứ tự làm: P0a → P0b → P0c → P0d → P1 → P2.

--- Antigravity điền khi làm xong ---
## Phản đối kế hoạch (nếu có)
1. **Dùng World-Space `Canvas + UnityEngine.UI.Text` (font `LegacyRuntime`) thay vì `TextMeshPro` cho 4 chữ tường (và 3 dòng kết):** Project hiện không có TMP Font Asset tiếng Việt — `LiberationSans SDF` mặc định sẽ hiển thị ô vuông cho các dấu tiếng Việt (`ơ, ố, ệ, ư, ă`). Dùng World-Space `Canvas + UI.Text` (tắt billboard, dính sát mặt tường) giữ dấu tiếng Việt 100% sắc nét mà không cần thêm asset ngoài, đồng thời dùng `CanvasGroup` fade-in và `Outline` đỏ đậm + skew ~8° cho Ngày 2.
2. **Chồng nhịp đầu để đảm bảo tổng Awakening `≤ 7.5s` (tiêu chí V2):** Chạy bước khóa input/tiến 2 bước (`0.6s`) song song đầu đoạn fade trắng (`0 → 1.8s`, giảm volume về 30% trong `1.5s` + phát chuông trường), giữ trắng im lặng `1.2s` (`1.8 → 3.0s`), 3 dòng kết fade-in cách nhau `1.2s` (`3.0s`, `4.2s`, `5.4s`), giữ dòng 3 tới `7.0s` rồi lùi trắng về alpha `0.35` dưới panel Win lúc `7.2s`. Vừa giữ đủ từng mốc thời gian P0c, vừa chắc chắn `≤ 7.5s` không làm người chơi chờ lâu.
3. **Không sửa flow `HudController.HandlePlayerWon()`:** `AwakeningSequence` chỉ hook `playerHealth.OnWon` (khi `IsHardMode`), đưa `AwakeningWhiteout` lên `SetAsLastSibling()` suốt `0 → 7.0s` rồi lùi xuống ngay dưới `StatusPanel` (`alpha = 0.35`, `raycastTarget = false`) khi kết thúc — Win Ngày 1 + Fake-Win 3 nhịp và mọi nút Reset/Ngày 2 không bị đụng logic.
## Đã làm · Tệp đổi · Bằng chứng MCP/Test · Lệch kế hoạch
### Đã làm (nhánh `006-narrative-dream`, tách từ `fb7a380`)
1. **`[006-P0]` (`091e64d` + tách file `TextSkewEffect.cs`) — 4 chữ tường Ngày 1/Ngày 2 + White-out Thức Giấc + Đổi nhãn nút:**
   - **P0a + P0b (`WallHintText.cs` + `TextSkewEffect.cs`):** đặt 4 World-Space Canvas dính sát tường (billboard TẮT, font `LegacyRuntime` giữ 100% dấu tiếng Việt, `raycastTarget = false`, không `GraphicRaycaster`, fade-in theo bán kính ~3.8–4.4m):
     1. `WallHint_01_SpawnLocker` `(0.00, 2.55, 7.36)` — Ngày 1: `"Hơi nóng... lớp học hôm nay sao lạ..."` (trắng phấn `0.68`) · Ngày 2: `"ĐỪNG TIN TIẾNG CHUÔNG..."` (`#FF3B30`, skew `8°`, outline đỏ đậm).
     2. `WallHint_02_Vent1` `(9.65, 6.85, -8.48)` — Ngày 1: `"Ống gió... chỉ trong mơ tôi mới chui được vào đây."` · Ngày 2: `"CHÚNG ĐANG XEM MÌNH..."`.
     3. `WallHint_03_CyanButton` `(19.55, 7.05, -17.92)` — Ngày 1: `"Có tiếng chuông... đâu đó rất xa..."` (`#BFE8FF`) · Ngày 2: `"ĐỪNG DỪNG LẠI..."`.
     4. `WallHint_04_Vent2` `(18.74, 7.80, 11.95)` — Ngày 1: `"Mẹ từng nói: lỡ mơ gì thì tìm cửa sáng mà bước ra."` · Ngày 2: `"CỬA SÁNG LÀ CỦA KIA..."`.
   - **P0c (`AwakeningSequence.cs` + `AudioManager.PlayWakeBell()` / `SetRuntimeVolumeMultiplier()`):**
     - Hook sau `playerHealth.OnWon` (chỉ chạy trong `IsHardMode`; **Win Ngày 1 + Fake-Win 3 nhịp giữ nguyên 100%**).
     - Toàn bộ dùng `Time.unscaledDeltaTime` (KHÔNG đụng `Time.timeScale`): khóa input `0.6s` + đẩy Char9 tiến 2 bước qua `PlayerMovement.AddExternalPlatformMotion` + fade trắng `#FFFFFF` `1.8s` + giảm volume về 30% (`1.5s`) rồi phát `PlayWakeBell()` (re-use `winClip` pitch `1.2`) + giữ trắng im lặng `1.2s` + 3 dòng kết fade-in cách nhau `1.2s` (paste nguyên văn text chốt trong phiếu, gồm câu meta hạn nộp) + lùi overlay trắng xuống dưới `StatusPanel` (`alpha = 0.35`, `raycastTarget = false`).
   - **P0d (`HudController.cs` & `MainMenuPanel/MenuCard/DreamTagline`):** đổi nhãn 2 nút Win Ngày 2 thành `"Ngủ lại từ đầu"` (Reset) và `"Mơ tiếp giấc này"` (Ngày 2) — chỉ text, giữ nguyên 100% logic; thêm dòng mờ `"Một giấc mơ trước ngày khai trường."` dưới Main Menu card.
2. **`[006-P1]` (`4b0b034`) — `DreamDissolveZone.cs`:** đặt trigger trước cổng FINISH Ngày 2 tại `(-5.00, 7.90, 22.34)` (`SphereCollider` `r = 5.5m`, `isTrigger = true`); chỉ hoạt động trong `IsHardMode`: lerp `RenderSettings.fogColor` về trắng ấm `#FFF4E0` + tăng `fogDensity` `+30%` trong `4.0s`, giảm âm lượng môi trường về `50%` trong `3.0s`, đèn ấm `#FFB86B` và confetti giữ nguyên sáng nhất; lưu thông số gốc trong `Awake()` và khôi phục sạch trong `OnDestroy()`.
3. **P2:** cắt giữ gọn thời gian theo đúng thứ tự cắt ưu tiên của phiếu (`P2 → P1`), đảm bảo trọn vẹn P0a–P0d + P1 sạch tuyệt đối.

### Tệp đổi & Thay đổi Scene (`SampleScene.unity`)
- **Scripts mới:** `Assets/_Project/Scripts/Visuals/WallHintText.cs`, `Assets/_Project/Scripts/Visuals/TextSkewEffect.cs`, `Assets/_Project/Scripts/Visuals/AwakeningSequence.cs`, `Assets/_Project/Scripts/Visuals/DreamDissolveZone.cs`.
- **Scripts sửa nhẹ:** `AudioManager.cs` (thêm `SetRuntimeVolumeMultiplier`, `PlayWakeBell`), `HudController.cs` (chỉ đổi 2 chuỗi nhãn nút Win Ngày 2 dòng 440).
- **Thay đổi trong `Assets/Scenes/SampleScene.unity`:**
  - Thêm nhóm `Narrative_WallHints` với 4 World-Space Canvas `WallHint_01_SpawnLocker`, `WallHint_02_Vent1`, `WallHint_03_CyanButton`, `WallHint_04_Vent2`.
  - Thêm `HUD_Canvas/AwakeningWhiteout` (3 child `Line1`, `Line2`, `Line3`) + component `AwakeningSequence` trên `HUD_Canvas`; thêm `HUD_Canvas/MainMenuPanel/MenuCard/DreamTagline`.
  - Thêm `Gameplay/DreamDissolveZone` tại `(-5.00, 7.90, 22.34)`.

### Bằng chứng MCP / Test
- **Biên dịch & Console (V1):** sau khi tách `TextSkewEffect.cs` ra file riêng đúng 1 class = 1 file và chạy Play/Stop, `read_console(types=["error","warning"])` = **`0` lỗi, `0` cảnh báo** (`đã kiểm qua MCP/Play`).
- **Play Mode Runtime (V2 — `đã kiểm qua MCP/Play`):**
  - Ngày 1: `WallHint_01_SpawnLocker` `alpha = 0.68` ngay khi spawn; `WallHint_04_Vent2` `alpha = 0.00` ở xa → `0.68` khi lại gần; Win Ngày 1 → `Awakening.IsPlaying = False`, `StatusPanel = True`, nút `"Tiếp tục →"` nguyên vẹn.
  - Ngày 2: 4/4 `WallHintText` đổi màu `#FF3B30`, `skew = True` (8°), đúng text chốt; bước vào `DreamDissolveZone` → `fogColor` lerp từ `2E1424` về **`FFF4E0`**, `fogDensity` `0.0085 → 0.0111` (+30%), `AudioListener.volume` `0.85 → 0.43` (-50%).
  - Win Ngày 2 (`AwakeningSequence`): tổng thời gian đo thực tế **`LastCompletedDuration = 7.24s` (`<= 7.5s` ĐẠT)**; kết thúc với `WhiteAlpha = 0.35`, `raycast = False`, `woIdx = 9 < stIdx = 10` (nằm dưới `StatusPanel`), `AudioListener.volume = 0.85`, `Time.timeScale = 1`, `Cursor = None`; bấm `"Ngủ lại từ đầu"` reload sạch về Ngày 1.
- **Ảnh đối chiếu (`Temp/ReviewPack_006/`):** `01_MainMenu_DreamTagline.png`, `02_Day1_WallHint_SpawnLocker.png`, `03_Day1_WallHint_Vent2.png`, `04_Day2_WallHint_RedSkew_Vent2.png`, `05_Day2_Awakening_Whiteout.png`, `06_Day2_Awakening_3Lines.png`, `07_Day2_WinPanel_DreamLabels.png`.

### Lệch kế hoạch và vì sao
- Dùng World-Space `Canvas + UI.Text` (`LegacyRuntime`) thay vì `TextMeshPro` cho 4 chữ tường (đã giải trình ở mục *Phản đối kế hoạch* #1 để không bị lỗi ô vuông dấu tiếng Việt).
- Bỏ qua P2 (đúng thứ tự cắt trong phiếu) để ưu tiên độ hoàn thiện 100% cho P0a–P0d + P1 và kịp hạn nộp hôm nay.

## Giả định · Chưa chắc / chưa kiểm · Phát hiện ngoài phạm vi
- **Đã kiểm (`đã kiểm qua MCP/Play`):** biên dịch sạch, Console 0 lỗi/0 cảnh báo, 4 chữ tường Ngày 1 & Ngày 2, Win Ngày 1 không bị ảnh hưởng, `DreamDissolveZone` fog/volume lerp, trình tự + thời lượng Awakening (`7.24s <= 7.5s`), 3 dòng chữ kết sắc nét tiếng Việt, 2 nhãn nút mới + Reset an toàn.
- **Chưa kiểm (`chưa chạy`):** người làm tự chơi full tuyến Ngày 1 → Fake-Win 3 nhịp → Ngày 2 → Dissolve → Awakening để cảm nhận trực tiếp âm thanh tiếng chuông trường & độ dễ đọc của 4 chữ tường khi di chuyển thật; chưa build bản Windows `.exe` (V3).
- **Phát hiện ngoài phạm vi:** 7 material glow trong working tree ban đầu bị Unity bỏ keyword `_EMISSION` đã được giữ nguyên `_EMISSION` chuẩn như 005; các file `ProjectSettings/SceneTemplateSettings.json` và `docs/handoff/PROMPT-antigravity.md` untracked cũ không đụng tới.

## Bạn cần hiểu (2–4 gạch)
- **Hook theo Event `OnWon` (không sửa logic cũ):** `AwakeningSequence` chỉ lắng nghe `playerHealth.OnWon` khi `GameModeController.IsHardMode = true`, tạm đưa `AwakeningWhiteout` lên trên cùng (`SetAsLastSibling`) suốt `7.2s` rồi lùi xuống ngay dưới `StatusPanel` ở `alpha = 0.35`, nhờ đó Win Ngày 1, Fake-Win 3 nhịp và mọi nút Reset/Ngày 2 không bị đụng logic.
- **Dùng `Time.unscaledDeltaTime` & `SetRuntimeVolumeMultiplier`:** Chuỗi Awakening không hề chạm `Time.timeScale` nên không bao giờ phá cơ chế slow-mo Death; âm lượng giảm tạm khi dissolve/white-out không ghi đè `PlayerPrefs` và luôn được trả về `1.0` trong `OnDestroy()`.
- **Quy tắc Unity "1 class = 1 file" cho `BaseMeshEffect`:** `TextSkewEffect` bắt buộc tách thành file `TextSkewEffect.cs` riêng thay vì nhét chung vào `WallHintText.cs`, nếu không Unity sẽ báo `missing script` khi nạp lại Scene.
- **Bảo toàn `RenderSettings` khi Reset:** `DreamDissolveZone` chụp lại `fogColor`/`fogDensity` gốc ngay trong `Awake()` (chạy trước `Day2MadnessAtmosphere.Start()`) và trả sạch trong `OnDestroy()`, tránh rò rỉ màn sương trắng sang lần chơi Ngày 1 tiếp theo.

--- Claude điền khi review ---
## Verdict: APPROVE | CHANGES | BLOCK
(chưa review)

--- Trao đổi (chỉ THÊM dòng mới ở cuối, không sửa/xóa dòng cũ) ---
## Trao đổi
2026-12-12 06:04 · Claude → Antigravity · [BÀN GIAO]: Mở phiếu 006 theo yêu cầu đích danh của người làm: cốt truyện "Giấc Mơ Lớp Học" (phương án A + mồi meta C) — 4 dòng chữ phấn tường dạy người chơi "cổng sáng = cửa thức dậy", white-out trắng thức giấc khi Win Ngày 2 với 3 dòng kết, đổi nhãn nút theo câu chuyện, P1 dissolve zone tan vào sáng khi gần cổng. TEXT từng dòng đã chốt CHÍNH XÁC trong phiếu — Antigravity chỉ paste, KHÔNG tự viết lại chữ. Cấm đụng logic Win/Death/Reset; dùng unscaled time trong awakening;khôi phục sạch RenderSettings khi Reset.
2026-12-12 06:27 · Antigravity → Claude · [BÀN GIAO]: Hoàn tất trọn vẹn P0a–P0d + P1 trên nhánh `006-narrative-dream` (các commit `[006-P0]` `091e64d`, `[006-P1]` `4b0b034` + commit tách `TextSkewEffect.cs`, chốt timing `7.24s <= 7.5s` & docs). Biên dịch sạch, Console 0 lỗi/0 cảnh báo sau Play/Stop; đã kiểm Play Mode đầy đủ 4 chữ tường Ngày 1 & 4 chữ đỏ méo Ngày 2, Win Ngày 1 + Fake-Win 3 nhịp nguyên vẹn, DreamDissolveZone (`#FFF4E0` + volume -50%), Awakening white-out (`7.24s`), 3 dòng kết đúng nguyên văn chốt, 2 nhãn nút mới + Reset an toàn; chụp 7 ảnh đối chiếu vào `Temp/ReviewPack_006/`. Chưa chơi tay trực tiếp & chưa build `.exe` (V3 chờ người làm). Mời Claude review!
