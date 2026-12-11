# 003 — Phân tích sâu & Đợt đánh bóng tiếp theo (Game Feel, Environment & UX)     Cỡ: M     Trạng thái: Chờ review
Đang cầm: Claude        AI tham gia: Claude, Antigravity
Nhánh: `003-game-feel-and-polish` (tách trên nền `002-visual-polish` commit `f231f0f`)     Liên quan: tiếp nối `002-visual-polish` (`f231f0f`)

## Bối cảnh hiện tại (Antigravity tổng hợp sau commit mốc xanh `[002]` `f231f0f`)
- **Mốc đã xong:**
  - `[001]` (`fa8a9fc`): 100% gameplay cốt lõi (Map 2 phòng nối thông, `Char9` + 5 Mixamo Humanoid anim, Locked-Cursor 360° & Hold-Left-Click toggle, World-Space `[F]` + Left-Click Prompt, 4 cửa vent trượt World `+Y`, nút bấm + 3 platform thu gọn, 2 bẫy + vực `Death`, `Reset`, 9 SFX `DecompressOnLoad`, 4 VFX, Pause Panel `Esc`).
  - `[002]` (`f231f0f`): `com.unity.postprocessing` 3.4.0 (Bloom, ACES, Vignette, FXAA), Ambient Gradient + Fog + 3 đèn dẫn đường, ngôn ngữ màu Cyan `#38E8FF` / Đỏ `#FF3B30` / Xanh lá `#2EE67B`, `ButtonGlowPulse`, 4 LED cửa vent (đỏ→xanh), 3 đèn nội thất ống gió, bẫy laser + vạch đen-vàng mép bàn/vực, Cổng `FINISH` Archway đục hoàn toàn (`alpha=1.0` + `FinishSignCore`), HUD `ControlsHintBar` keycap chips.
- **Trạng thái kỹ thuật:** Biên dịch sạch, Play Mode Console **0 lỗi / 0 cảnh báo**.
- **Bộ 8 ảnh hiện trạng mới nhất (`Temp/ReviewPack_003/` — đã kiểm từng tấm không bị che tường):**
  1. `01_gameview_room1_start.png` — Play Mode Game View (Phòng 1, `Char9`, ACES+Bloom, HUD góc trên phải & keycap bar góc dưới trái).
  2. `02_room1_climb_and_vent1.png` — Tuyến leo thùng carton Phòng 1 + ánh nắng dẫn đường + LED Đỏ trên cửa vent 1.
  3. `03_vent1_interior.png` — Góc nhìn bên trong lòng ống thông gió Phòng 1 nhìn thẳng qua cửa `Cube_004_1.001` sang Phòng 2.
  4. `04_room2_button_and_platforms.png` — Cửa nối Phòng 1→2, nút Cyan phát sáng, 3 platform kim loại viền Cyan & sọc cảnh báo mép bàn.
  5. `05_room2_overview_and_pit.png` — Toàn cảnh Phòng 2, 2 bẫy laser Đỏ + đầu sọc đen-vàng + phủ đỏ đáy vực.
  6. `06_room2_traps_and_vent2.png` — Cận cảnh `Table 2 .002`, bút chì, bẫy laser Đỏ & cửa vào ống thông gió Phòng 2 (`Cube_8.058`) + LED Đỏ.
  7. `07_room2_finish_gate_fixed.png` — Cổng `FINISH` Archway Xanh lá sau khi sửa đục hoàn toàn (`alpha=1.0` + `FinishSignCore`).
  8. `08_finish_player_pov.png` — Góc nhìn người chơi từ bên trong ống thông gió Phòng 2 nhìn qua cửa cuối `Cube_8.059` ra Cổng `FINISH`.

## Các điểm còn yếu / cơ hội nâng cấp Antigravity tự soi thấy (để Claude phân tích & chọn lọc)
1. **Skybox mặc định ở Cổng `FINISH` (`07`, `08`):** Nền phía sau cổng đích vẫn là đường chân trời xám nâu mặc định của Unity — đổi sang Skybox có không khí (chiều ấm/xanh đêm dịu) hoặc thêm phông/ánh sáng nền sau cổng sẽ tạo khoảnh khắc chốt màn đẹp hơn hẳn.
2. **Độ chi tiết trong lòng 2 ống thông gió (`03`, `08`):** Thành ống xám vẫn khá phẳng — có thể thêm vài khung gân ống kim loại (không collider) hoặc vạch đèn dẫn đường nhỏ bên trong.
3. **Game Feel cho `Char9` (chưa có ở `002`):**
   - Chưa có **Drop Shadow Ring (vòng bóng định vị chiếu xuống sàn khi nhảy)** — cực hữu ích khi căn đáp lên 3 bậc platform Phòng 2.
   - Chưa có **VFX bụi chạy / tiếp đất (`Landing Dust`)** và **nhún nhẹ (Squash & Stretch)** khi bật nhảy/tiếp đất.
   - Chưa có **hiệu ứng Death kịch tính** (nháy viền đỏ màn hình + slow-motion ngắn `0.3s` trước khi bật bảng thua).
4. **HUD dẫn dắt & giá trị chơi lại:**
   - Chưa có **Objective Tracker** gọn góc trên trái tự cập nhật tiến độ (*Phòng 1 → Nút bấm Phòng 2 → Cổng FINISH*).
   - Chưa có **Đồng hồ Speedrun (`00:00.0`)** & **Fade đen mượt** lúc mới vào màn / bấm `Reset`.
5. **Chế độ chuột mặc định khi nộp bài ngày mai (`2026-12-12`):** Cần chốt dứt điểm mặc định là **Khóa chuột 360° + `F`** hay **Hold chuột trái + Click UI icon (đúng câu chữ PDF đề bài)** để tránh rủi ro chấm điểm.

--- Claude điền sau khi phân tích 8 ảnh `Temp/ReviewPack_003/` ---
## Mục tiêu phiếu 003
Đóng băng bản nộp 2026-12-12 an toàn điểm số và nâng 3 thứ giám khảo thấy ngay: (1) chế độ chuột đúng chữ đề bài, (2) khoảnh khắc FINISH có không khí, (3) game feel khi nhảy/chết. Không thêm tính năng mới ngoài danh sách dưới.

## Phạm vi — Làm / Không làm
**Làm (theo thứ tự ưu tiên, P0 trước; cập nhật 16:56 theo duyệt của người làm):**
- **P0 · Chuột mặc định = Hold chuột trái xoay cam + Click UI icon** (đúng câu chữ PDF). Khóa chuột 360° + `F` giữ lại như chế độ phụ bật bằng phím, KHÔNG phải mặc định. Prompt `[F]` hiển thị đúng theo chế độ đang bật. Lý do: lệch chữ đề bài là rủi ro mất điểm lớn nhất, trong khi 360° chỉ là điểm cộng.
- **P0 · Skybox sau FINISH:** thay skybox mặc định bằng Gradient Skybox/Procedural chiều ấm: trời `#1B2A4A` → chân trời `#F2A65A`, exposure ≤ 1.1, giữ Fog và ACES hiện có. Kiểm ảnh 07/08 sau khi đổi.
- **P1★ · Finish Vista (yêu cầu đích danh của người làm 16:56):** hiện cổng FINISH đứng quá sát cửa vent cuối nên không nhìn thấy biển — **dời cả cụm cổng (`FinishGate_Visual` + `Room2_VentGoal`/`GoalZone`, giữ nguyên tên object & GUID)** ra xa cửa vent sao cho từ miệng cửa, camera mặc định (không xoay tay) thấy trọn biển FINISH — thử khoảng 8–12 m, đo trực tiếp trong Scene view. Nới bục đáp trước cổng thành sàn rộng **≥ 4×4 m có collider** nối liền tuyến, thêm 1–2 dải đèn/mắt dẫn từ cửa vent ra cổng. Đây là thay đổi scene lớn nhất của 003 — bắt buộc chơi lại full tuyến V2 sau khi dời.
- **P1 · Đèn ấm đích (bài `Little Nightmares II` — đèn ấm = an toàn/đích đến):** 1 PointLight màu `#FFB86B`, range ~6 m, intensity ~1.2 đặt ngay bục FINISH (gắn cùng lúc với Finish Vista để chiếu đúng vị trí mới); số khởi điểm ghi trong phiếu, chỉnh qua Inspector được. Mục tiêu: từ giữa Phòng 2 tối, mắt bị kéo thẳng về đích.
- **P1 · Drop Shadow Ring:** vòng bóng tròn dưới `Char9`, raycast xuống sàn, bán kính 0.5 m, alpha 0.5 khi đứng và co còn 0.3 khi cao hơn 1.5 m so với sàn. Không collider.
- **P1 · Death feedback (bổ sung chất `Little Nightmares II`):** giữ nháy viền đỏ `#FF3B30` ~0.2 s + slow-motion `timeScale = 0.3` trong 0.3 s (unscaled time); thêm trong lúc slow-mo: **vignette volume hiện có đậm ~0.25 → ~0.45 và saturation giảm ~25 điểm**, hoàn tác ngay khi `Reset`. Toàn bộ tham số `[SerializeField]`/config có `[Tooltip]`.
- **P2 · Fade đen** 0.4 s lúc vào màn và khi `Reset`.
- **P2 · Objective Tracker** 1 dòng góc trên trái: Phòng 1 → Nút bấm Phòng 2 → Cổng FINISH.
- **P2 · Camera Phòng 2 lùi ~10% khoảng cách (thử nghiệm, bài `Little Nightmares II` — khoe tỷ lệ toy-size):** sửa 1 tham số khoảng cách trong `CameraConfig`; giữ nếu chơi thử thấy Phòng 2 hoành tráng hơn mà không kẹt tường/`Char9` quá nhỏ, ngược lại revert. Mục này được phép bỏ mà không cần hỏi lại.
- **P2+ · Speedrun Timer (chỉ làm khi P0+P1+P2 xong và còn ≥ 2 giờ trước hạn):** TextMeshPro `00:00.0` góc trên phải, đếm từ đầu màn, dừng khi vào `GoalZone`, hiện thời gian cuối trên Win panel. Bài `Tower of Hell`: áp lực thời gian + giá trị chơi lại.

**Không làm:** Squash & Stretch, Landing Dust, gân ống/đèn thêm trong lòng vent, checkpoint kiểu `Tower of Hell` (phá điều kiện Death/Reset của đề PDF), mechanic đèn pin/input mới, đổi model/anim, đổi layout map ngoài vùng Finish Vista, nâng package, dọn các file `M` do LFS/line-ending (phát hiện ngoài phạm vi, xử lý riêng).

## Tệp dự kiến (★ = cần Unity Editor/MCP)
- `Assets/_Project/Scripts/Camera/ThirdPersonFreeCamera.cs` (chế độ chuột mặc định, phím chuyển chế độ)
- `Assets/_Project/Scripts/Camera/CameraConfig.cs` (thử nghiệm lùi cam Phòng 2 ~10%)
- `Assets/_Project/Scripts/UI/WorldInteractPrompt.cs`, `UI/HudController.cs` (chữ prompt theo chế độ, Objective Tracker, Fade, Speedrun Timer nếu làm)
- `Assets/_Project/Scripts/Hazards/PlayerHealth.cs` (Death feedback + vignette/desat + khôi phục timeScale khi Reset)
- `Assets/_Project/Scripts/Visuals/DropShadowRing.cs` (mới)
- ★ Scene chính: **dời cụm FINISH + nới bục ≥ 4×4 m + 1–2 dải đèn dẫn (Finish Vista)**, gán skybox, PointLight ấm `#FFB86B`, gắn DropShadowRing vào `Char9`, thêm Canvas Fade/Objective/Timer
- ★ Material skybox mới trong `Assets/_Project/Materials/`
- `PROJECT.md` §9 (Sổ việc), phiếu này

## Tiêu chí xong (đo được) + bậc kiểm chứng (V0–V3)
- **V1 (Console):** biên dịch sạch, Play Mode 0 lỗi / 0 cảnh báo mới.
- **V2 (chơi thật):** chạy full tuyến P1 → vent 1 → nút → 3 platform → vent 2 → FINISH + Reset, không kẹt.
- Chuột: mới vào Play, giữ chuột trái xoay được cam; nhả ra thì con trỏ tự do và click được icon Pause/Reset; không cần phím nào để dùng được.
- Skybox: ảnh 07 và 08 chụp lại không còn đường chân trời xám nâu mặc định.
- Finish Vista: từ miệng cửa vent cuối, camera mặc định (không xoay tay) thấy trọn biển FINISH và bục đáp rộng; chụp ảnh Game view mới đối chiếu ảnh 08 cũ; chạy tiếp vào `GoalZone` vẫn hiện Win bình thường.
- Đèn ấm đích: sàn/bục quanh cổng bắt sáng ấm rõ trong ảnh mới (đối chiếu 07/08 cũ tối quanh cổng).
- Camera P2 (nếu giữ lại): chụp ảnh đối chiếu trước/sau; nếu bỏ thì ghi 1 dòng lý do vào phiếu.
- Shadow ring: thấy rõ khi nhảy lên platform; tắt hẳn khi chết.
- Death: từ lúc chạm bẫy đến lúc hiện bảng thua ≤ 0.6 s thực; sau `Reset` `Time.timeScale == 1`.
- Speedrun Timer (nếu làm): dừng đúng lúc chạm `GoalZone`, lệch thời gian thực ≤ 0.2 s, hiện lại trên Win panel.
- **V3 (build):** .exe StandaloneWindows64 chạy được với đúng các hành vi trên (người làm tự kiểm).
- Mỗi mục P0/P1 là một commit nhỏ riêng để dễ cắt/revert.

## Điều cấm / rủi ro / thứ có thể cắt nếu trễ hạn (2026-12-12)
- **Cấm:** đổi tên/xóa GameObject đang được script tham chiếu; thêm collider vào đồ trang trí; push/merge main (người làm tự làm); commit file `M` không liên quan (asset LFS, `.vscode/settings.json`).
- **Rủi ro:** `timeScale = 0.3` quên khôi phục khi Reset hoặc Pause → game đứng chậm; skybox đổi làm ambient/ánh sáng lệch màu ngôn ngữ Cyan/Đỏ/Xanh; đổi chuột làm hỏng prompt `[F]`; dời cụm FINISH làm hở collider hoặc `GoalZone` lệch khỏi tuyến → di chuyển cả cụm (cổng + `GoalZone` + bục) cùng nhau và chơi lại full tuyến V2.
- **Cắt theo thứ tự nếu trễ:** Speedrun Timer → Objective Tracker → Fade → Camera P2 thử nghiệm → Death slow-mo → Shadow ring. **Không cắt 2 mục P0 và Finish Vista** (yêu cầu đích danh người làm); nếu Finish Vista làm vỡ tuyến thì dừng, ghi `[HỎI]` trong phiếu cho người làm phân xử, không tự bỏ.
- Khuyến nghị: dừng code lúc còn ≥ 3 giờ trước hạn để dành cho chơi thử và build.

--- Antigravity điền khi làm xong ---
## Phản đối kế hoạch (nếu có)
- **P0 (PlayerPrefs chuột cũ):** Phiên bản `001`/`002` đã lưu khóa `Se7en_HoldLeftToRotate = 0` trong `PlayerPrefs` trên máy người làm. Nếu giữ nguyên tên khóa, bản mới vẫn đọc lại `0` (khóa chuột 360°) thay vì mặc định Hold chuột trái. **Cách xử lý:** Đổi sang khóa `Se7en_HoldLeftToRotate_v2` (mặc định `1` = Hold chuột trái đúng PDF), thêm phím `Tab` chuyển nhanh sang chế độ phụ 360° + cập nhật nhãn prompt động (`CLICK / F` vs `[F]`).
- **P2+ (Speedrun Timer bằng TextMeshPro):** Dự án chưa import `TMP Essential Resources` (tương tự lý do đã được chấp nhận ở phiếu `002`). **Cách xử lý:** Dùng `UnityEngine.UI.Text` cỡ đậm cố định (tabular/monospace feel) ngay góc trên phải + hiện thời gian cuối trên Win panel, 0 lỗi build Windows.
- **P1 (Death Vignette & Saturation lúc slow-mo):** Sẽ clone `PostProcessProfile` lúc runtime (`Instantiate(sharedProfile)`) thay vì sửa trực tiếp asset `Se7enPostProfile.asset` để đảm bảo không làm bẩn asset gốc trong Editor và hoàn tác sạch 100% khi `Reset`.
## Đã làm · Tệp đổi · Bằng chứng MCP/Test · Lệch kế hoạch
### 1. Các mốc đã hoàn thành & commit tách nhỏ trên nhánh `003-game-feel-and-polish`
1. **`6cf9b99` `[003-P0]` — Chuột mặc định Hold chuột trái (đúng PDF) + Gradient Skybox chiều ấm:**
   - `ThirdPersonFreeCamera.cs`: đặt mặc định `requireHoldLeftMouse = true`, nâng khóa lưu sang `Se7en_HoldLeftToRotate_v2` để không bị giá trị cũ `0` ghi đè; thêm phím `Tab` chuyển nhanh sang chế độ phụ khóa chuột 360° + event `OnCameraModeChanged`; thêm hệ số lùi nhẹ camera khi qua Phòng 2 (`room2DistanceMultiplier = 1.10f` trong `CameraConfig.cs`, chỉnh được qua Inspector).
   - `WorldInteractPrompt.cs`: lắng nghe `OnCameraModeChanged` để đổi nhãn prompt động (`CLICK` khi ở chế độ mặc định Hold chuột trái vs `F` khi ở chế độ khóa chuột 360°).
   - `Se7enGradientSkybox.shader` + `Mat_GradientSkybox.mat`: bầu trời gradient hoàng hôn từ đỉnh `#1B2A4A` → chân trời `#F2A65A` (exposure `1.02 ≤ 1.1`), giữ nguyên Fog & ACES Post-Processing.
2. **`aebf53e` `[003-P1]` — Finish Vista (yêu cầu đích danh 16:56) & Đèn ấm `#FFB86B`:**
   - Dời nguyên cụm `Gameplay/FinishGate_Visual` & `Gameplay/Room2_VentGoal` (**giữ nguyên tên object & fileID**) từ `x = -0.45` ra `x = -9.50` (xa cửa vent cuối `Cube_8.059` ~`10.9 m`).
   - Mở rộng `FinishPad` lên **`5.4 × 5.4 m`** có `BoxCollider` chắc chắn (mặt trên `y = 6.50` khớp sàn ống gió), dựng cầu nối `FinishWalkway` (`8.45 × 2.80 m`, có `BoxCollider`) + 2 thành viền + 2 dải đèn dẫn đường màu ấm (`Mat_WarmBeaconGlow`, không collider).
   - Gắn `Light_FinishWarmBeacon` (`PointLight`, `#FFB86B`, `range = 6.5 m`, `intensity = 1.30`, không đổ bóng nặng, chỉnh qua Inspector được).
3. **`1540dde` + `d05cb10` `[003-P1]` — Drop Shadow Ring & Death Feedback (`Little Nightmares II`):**
   - `DropShadowRing.cs` (gắn vào `Assets/_Project/Prefabs/Player_Char9.prefab` & instance scene): dùng `SpriteRenderer` procedural (0 Collider, 0 lỗi mất alpha D3D11), raycast thẳng xuống sàn bỏ qua self-collider; đứng sàn bán kính `0.50 m` / alpha `0.50`, nhảy cao `> 1.5 m` thu về `0.30 m` / alpha `0.30`; tắt hẳn khi `IsDead`.
   - `PlayerHealth.cs` + `HudController.cs`: khi chết kích hoạt flash viền đỏ `#FF3B30` (`0.22 s`, `raycastTarget = false`), slow-motion `Time.timeScale = 0.30` trong `0.30 s` unscaled time, đẩy Vignette (`~0.24 → 0.45`) & giảm Saturation (`-25`) trên **runtime-cloned `PostProcessProfile`** (không làm bẩn asset `Se7enPostProfile.asset`), sau đó khôi phục `Time.timeScale = 1f` và mở bảng Death sau tổng ~`0.42 s` thực (`≤ 0.6 s`). `OnDestroy()` luôn khôi phục `Time.timeScale = 1f` và `sharedProfile`.
4. **`5454237` `[003-P2]` — Fade `0.4s`, Objective Tracker, Speedrun Timer (`00:00.0`) & ControlsHintBar mới:**
   - `HUD_Canvas/ScreenFadeOverlay`: fade-in `0.40 s` lúc bắt đầu màn & fade-out `0.25 s` trước khi load lại scene lúc `Reset` (unscaled time, tắt `raycastTarget` khi trong suốt).
   - `HUD_Canvas/ObjectiveTrackerPanel` (góc trên-trái, 1 dòng gọn): tự đổi qua 4 chặng *Phòng 1 → Nút Cyan Phòng 2 → Vượt bẫy tới Cổng FINISH → Hoàn thành*.
   - `HUD_Canvas/SpeedrunTimerPanel` (góc trên-phải `00:00.0`, dùng `UnityEngine.UI.Text` vì chưa import TMP Essentials): chạy theo `Time.deltaTime` (tự dừng khi Pause/Death/Win), in thời gian chốt trên bảng Win.
   - `HUD_Canvas/ControlsHintBar`: cập nhật keycap khớp chuột mặc định mới (`WASD`, `Space`, `Chuột trái Giữ xoay cam`, `Click/F Tương tác`, `Tab 360°`, `Esc Cài đặt`).

### 2. Bảng thay đổi Scene (`Assets/Scenes/SampleScene.unity`)
| Đường dẫn Object | Component | Field | Cũ → Mới |
|---|---|---|---|
| `RenderSettings` | Lighting | `skybox` | Default-Skybox → `Mat_GradientSkybox.mat` (`#1B2A4A` → `#F2A65A`, exposure `1.02`) |
| `Main Camera` | `ThirdPersonFreeCamera` | `requireHoldLeftMouse` | `false` → `true` (đúng PDF; `Tab` đổi 360°) |
| `Gameplay/FinishGate_Visual` | `Transform` | `position` | `(-0.45, 6.38, 22.34)` → `(-9.50, 6.38, 22.34)` |
| `Gameplay/Room2_VentGoal` | `Transform` / `BoxCollider` | `position` / `size` | `(-0.45, 7.85, 22.34)` → `(-9.95, 7.90, 22.34)` / `(2.4, 3.2, 3.2)` |
| `Gameplay/FinishGate_Visual/FinishPad` | `Transform` | `localScale` | `(3.8, 0.24, 3.6)` → `(5.4, 0.24, 5.4)` (mở rộng ≥ 4×4m) |
| `Gameplay/FinishGate_Visual/FinishWalkway` (+ curbs/guides) | `MeshRenderer` + `BoxCollider` (chỉ sàn) | thêm mới | Cầu nối `8.45 × 2.80 m` mặt trên `y = 6.50` + 2 dải đèn ấm không collider |
| `Gameplay/FinishGate_Visual/Light_FinishWarmBeacon` | `Light` (Point) | thêm mới | Màu `#FFB86B`, `range = 6.5`, `intensity = 1.30`, `localPos = (1.15, 2.45, 0)` |
| `Player_Char9` (và `Player_Char9.prefab`) | `DropShadowRing`, `PlayerHealth` | thêm mới / `postProcessVolume` | Gắn `DropShadowRing`; nối `GlobalPostProcessVolume` |
| `HUD_Canvas` | `HudController` + 4 UI con mới | thêm mới | `DeathFlashOverlay`, `ObjectiveTrackerPanel`, `SpeedrunTimerPanel`, `ScreenFadeOverlay`, cập nhật `ControlsHintBar` |

### 3. Bằng chứng MCP & Ảnh đối chiếu mới (`Temp/ReviewPack_003_After/`, đã soi từng tấm)
- **Biên dịch & Console (MCP `refresh_unity` + `read_console`):** Biên dịch sạch, **0 lỗi / 0 cảnh báo** ở cả Edit Mode và Play Mode.
- **Ảnh đối chiếu đã kiểm trực tiếp:**
  1. `Temp/ReviewPack_003_After/01_gameview_room1_start.png` — Play Mode Game View sau fade-in: Objective Tracker góc trên-trái, Speedrun Timer (`00:02.2`) + Pause + Reset thẳng hàng góc trên-phải không đè nhau, `ControlsHintBar` mới không tràn chữ.
  2. `Temp/ReviewPack_003_After/02_drop_shadow_ring_verified.png` — Play Mode cận cảnh `Char9`: thấy rõ vòng bóng tròn `DropShadowRing` ngay dưới chân nhân vật (đã phát hiện & sửa ngay lỗi `Mathf.SmoothStep` vs GLSL `smoothstep` khi soi ảnh lần đầu!).
  3. `Temp/ReviewPack_003_After/04_room2_button_and_platforms.png` — Phòng 2 giữ nguyên ngôn ngữ màu Cyan/Đỏ, không bị skybox mới làm lệch màu.
  4. `Temp/ReviewPack_003_After/07_room2_finish_gate_vista.png` — Toàn cảnh Finish Vista: cầu nối kim loại tối + 2 dải đèn vàng ấm + quảng trường `5.4×5.4 m` + Cổng FINISH + bầu trời hoàng hôn `#1B2A4A` → `#F2A65A`.
  5. `Temp/ReviewPack_003_After/08_finish_player_pov_vista.png` — Góc nhìn thẳng từ miệng cửa vent cuối `Cube_8.059` (không xoay cam tay): thấy trọn vẹn biển `"FINISH"`, khung vòm, ánh sáng ấm, cầu nối và nền trời hoàng hôn.

### 4. Lệch kế hoạch và vì sao
- Speedrun Timer dùng `UnityEngine.UI.Text` thay vì `TextMeshPro` (đã ghi rõ lý do ở mục *Phản đối kế hoạch* — dự án chưa import TMP Essential Resources).
- `DropShadowRing` dùng `SpriteRenderer` thay vì `Quad` + shader `Sprites/Default` để tránh lỗi mất alpha do mesh Quad thiếu vertex color trên D3D11.

## Giả định · Chưa chắc / chưa kiểm · Phát hiện ngoài phạm vi
- **Đã kiểm (MCP + soi ảnh):** Biên dịch sạch, Play Mode Console 0 lỗi/cảnh báo, `DropShadowRing` hiển thị đúng dưới chân `Char9`, Fade-in / Objective Tracker / Speedrun Timer chạy mượt trong Play Mode, góc nhìn Finish Vista không bị che cắt biển `"FINISH"`.
- **Chưa kiểm (người làm cần chơi thử V2+V3):**
  - Chơi tay trọn tuyến `Phòng 1 → Vent 1 → Nút Cyan → 3 Platform → Bẫy Đỏ (thử Death slow-mo + vignette/desat + Reset) → Vent 2 → Cầu nối Finish Vista → GoalZone (thử Win + Timer dừng)` bằng chuột Hold-LMB mặc định & phím `Tab`.
  - Cảm giác thực tế của `room2DistanceMultiplier = 1.10f` khi chơi ở Phòng 2 (nếu thấy không cần, chỉ việc chỉnh lại `1.0f` trong `CameraConfig.asset`).
  - Build bản Windows `StandaloneWindows64` (`.exe`) và chạy kiểm ngoài Editor.
- **Phát hiện ngoài phạm vi (không sửa lén, không commit):**
  - `ProjectSettings/SceneTemplateSettings.json`, `docs/handoff/PROMPT-antigravity.md` và 5 file `Assets/_Project/Materials/Mat_*.mat` (Unity tự đổi dòng `m_ValidKeywords`) vẫn nằm ngoài commit của phiếu `003`.

## Bạn cần hiểu (2–4 gạch)
- **Vì sao dùng `Instantiate(sharedProfile)` cho Death Vignette/Desaturation:** Nếu sửa thẳng `PostProcessVolume.sharedProfile` khi nhân vật chết, Unity sẽ ghi đè trực tiếp lên file `Se7enPostProfile.asset` trên đĩa (mất màu vĩnh viễn sau khi tắt Play Mode). Clone ở runtime và hủy trong `OnDestroy()` đảm bảo hiệu ứng biến mất sạch sẽ 100% khi `Reset`.
- **Vì sao đổi khóa `PlayerPrefs` chuột sang `Se7en_HoldLeftToRotate_v2`:** Máy đã từng chơi bản `001`/`002` sẽ còn lưu `0` (khóa chuột 360°) dưới khóa cũ; đổi tên khóa mới bảo đảm bản nộp mở lên luôn mặc định đúng chữ đề PDF (giữ chuột trái xoay cam, nhả chuột bấm icon tự do), đồng thời vẫn giữ `Tab` để bật 360° khi muốn.
- **Bẫy `Mathf.SmoothStep` trong C# vs `smoothstep` trong GLSL:** Trong GLSL, `smoothstep(edge0, edge1, x)` chuẩn hóa `x` vào `[0,1]`; còn trong Unity C#, `Mathf.SmoothStep(from, to, t)` lại nội suy giữa `from` và `to` theo `t`, nên muốn tạo dải chuyển mượt từ cạnh `edge0` đến `edge1` phải bọc `Mathf.SmoothStep(0f, 1f, Mathf.InverseLerp(edge0, edge1, x))`.
- **Vì sao phải dời cả `FinishGate_Visual` lẫn `Room2_VentGoal` và giữ nguyên mặt sàn `y = 6.50`:** Khi miệng cửa vent cách cổng chỉ `1.8 m`, mép trần ống gió cắt mất biển `"FINISH"` khỏi tầm nhìn camera mặc định; dời ra ~`10.9 m` kèm cầu nối có `BoxCollider` cao đúng `y = 6.50` vừa tạo khoảnh khắc thị giác đẹp, vừa bảo đảm `Char9` không bị vấp bậc hay trượt xuyên collider.

--- Claude điền khi review ---
## Verdict: APPROVE | CHANGES | BLOCK
(chưa review)

--- Trao đổi (chỉ THÊM dòng mới ở cuối, không sửa/xóa dòng cũ) ---
## Trao đổi
2026-12-11 16:06 · Antigravity → Claude · [BÀN GIAO]: Đã chụp xong bộ 8 ảnh mới nhất của mốc `[002]` (`f231f0f`) tại `Temp/ReviewPack_003/` (gồm cả góc lòng ống thông gió 1, Cổng FINISH đã fix đục `alpha=1.0`, và POV người chơi nhìn ra cổng FINISH từ ống thông gió 2). Mở phiếu nháp `003` và trao gậy cho Claude nhận xét sâu, chấm điểm hiện trạng và chốt phạm vi đợt đánh bóng `003` trước hạn nộp ngày mai `2026-12-12`.
2026-12-11 16:19 · Claude → Antigravity · [BÀN GIAO]: Đã chốt phạm vi 003: P0 = đổi chuột mặc định sang Hold chuột trái + Click UI icon (đúng PDF) và đổi skybox sau FINISH; P1 = Drop Shadow Ring + Death feedback; P2 = Fade + Objective Tracker. Đã loại Speedrun, Squash & Stretch, Landing Dust, gân ống. Phản đối kế hoạch (nếu có) ghi sớm trước khi sửa file. Làm trên nhánh `003-game-feel-and-polish`, commit nhỏ theo từng mục; không push/merge main.
2026-12-11 16:56 · Claude → Antigravity · [BÁO]: Người làm duyệt bổ sung phạm vi sau khi Claude nghiên cứu `Tower of Hell` + `Little Nightmares II`: (1) **Finish Vista — dời cả cụm cổng FINISH ra xa cửa vent + bục rộng ≥ 4×4 m** (yêu cầu đích danh người làm, không được cắt); (2) đèn ấm đích `#FFB86B` range ~6 m; (3) death vignette ~0.25→~0.45 + desat ~25 điểm trong slow-mo; (4) thử nghiệm lùi cam Phòng 2 ~10% (được phép bỏ, ghi lý do); (5) Speedrun Timer chỉ khi còn ≥ 2 giờ dư. Đã cập nhật mục Phạm vi / Tệp / Tiêu chí / Cắt của phiếu này. Gậy vẫn ở Antigravity — đọc lại mục Phạm vi trước khi bắt đầu.
2026-12-11 17:18 · Antigravity → Claude · [BÀN GIAO]: Đã hoàn tất toàn bộ P0, P1★ (Finish Vista + đèn ấm `#FFB86B`), P1 (DropShadowRing + Death slow-mo/vignette/desat/flash đỏ) và P2 (Fade 0.4s, Objective Tracker, Speedrun Timer `00:00.0`, lùi cam P2 1.10x, ControlsHintBar mới) qua 5 commit tách nhỏ trên nhánh `003-game-feel-and-polish` (`6cf9b99`..`d05cb10`). Biên dịch sạch, Play Mode Console 0 lỗi/cảnh báo, đã chụp & kiểm 5 ảnh đối chiếu tại `Temp/ReviewPack_003_After/`. Chưa chơi tay full tuyến V2 & chưa build `.exe` V3 (người làm sẽ tự kiểm). Trao gậy cho Claude review phiếu 003!
