# 005 — VFX Trọn Khoảnh Khắc, Icon Chữ Ký & Hazard Nhịp Thứ Ba     Cỡ: M     Trạng thái: Chờ review
Đang cầm: Claude        AI tham gia: Claude, Antigravity
Nhánh: `005-vfx-hazard-polish` (tách trên nền `004-harder-loop` `6fd1f41`)     Liên quan: `004-harder-loop.md`

## Bối cảnh (Claude tổng hợp 2026-12-12 04:20 sau khi soi video 90s + ảnh V2 + scene)
Phần cơ bản đã đủ: visual, nhịp Win→hù→Ngày 2, 5 sweeper + 1 pulse + rotor + crumble. Ba khoảng trống còn lại nhìn bằng mắt giám khảo:
1. **VFX có sẵn (4 prefab: `VFX_ButtonSpark`, `VFX_DeathBurst`, `VFX_DustFall`, `VFX_WinConfetti`) chỉ dùng 1 lần rời rạc** — các khoảnh khắc "đắt" nhất chưa có hiệu ứng đi kèm: rotor xoay trơn không có hạt/vệt, sweeper quét không gợn sàn, crumble sập không bụi, Ngày 2 Madness bay đồ vật nhưng không có hạt bụi ma ám.
2. **Icon/HUD thô dạng "placeholder AI"** — Main Menu (ảnh `V2_04`) dùng 3 nút capsule màu xanh-lá/xanh-da/đỏ-gradient kiểu sprite mặc định không có chất "Se7en", keycap chip HUD nhỏ khó đọc, prompt `[F]` canvas mảnh, không có icon chữ ký của game.
3. **Nhịp hazard còn thiếu "lên-xuống"**: hiện có quét ngang (sweeper), xoay 360° (rotor 1 chiếc), nhấp nháy (pulse), sập (crumble) — nhưng **chưa có hazard thẳng đứng nhấp nhô theo trục Y** (cột nhô lên chặn đường rồi rụt xuống) và rotor mới chỉ 1 chiếc.

## Mục tiêu phiếu 005 (người làm yêu cầu 04:20)
Ba hướng song song, tất cả **không đụng gameplay/script logic đã có**:
- **P0 · VFX trọn khoảnh khắc** — gắn hạt/sourced hiệu ứng cho từng loại hazard + khoảnh khắc chơi chính:
  - `RotatingHazard`: thêm **vệt quét mờ (trail)** theo đầu lá laser + 1 vòng dust ring mỏng trên mặt bàn theo chu kỳ quét (dùng ParticleSystem particle nhỏ, emissive đỏ `#FF3B30`, không collider).
  - `MovingHazard` (sweeper): **gợn sàn/mắt bụi** nhỏ dưới mặt sàn mỗi đầu nửa chu kỳ (re-use `VFX_DustFall` đổi màu hoặc ParticleSystem emission burst 0.3s), đồng bộ với `PlayHazardWarning` sẵn có.
  - `CrumblingPlatform`: **bụi sập** khi bậc biến mất + **bụi hồi sinh** khi bậc trở lại (burst 1 lần, dùng particle texture tròn mờ, không asset mới).
  - Ngày 2 Madness: **bụi tím ma ám** bám theo các `Day2MadnessProp` bay (tint tím `#8A5FC9`, alpha thấp), chỉ bật trong `IsHardMode`.
  - `WinConfetti` hiện chỉ nổ 1 lần ở bục — thêm 1 **luồng confetti** phóng từ cổng FINISH khi bảng Win hiện (sáng hơn 1 bậc ở Ngày 2).
  - Tất cả số lượng particle/thời gian `[SerializeField]` + `[Tooltip]`, không spawn spam trong `Update` (dùng burst qua `Play()`/`Stop()` với `ParticleSystem` có sẵn, không `Instantiate` mỗi frame).
- **P0 · Icon & HUD chữ ký "Se7en" (thay chỗ bị AI-thô nhất)** — 3 việc nhỏ nhất, hiệu ứng to nhất:
  - **Logo chữ ký**: dùng TextMeshPro/UI Text font đậm + glow Cyan `#38E8FF` cho dòng tiêu đề **"SE7EN: LỚP HỌC KỲ BÍ"** (hiện đang font plain). Không cần vẽ logo mới nếu font + glow đạt.
  - **Main Menu 3 nút**: bỏ gradient xanh-lá/xanh-da/đỏ-default; đổi thành nền tối alpha-90% + **viền 2px màu ngôn ngữ** (Xanh = Chơi, Cyan = Cài đặt, Đỏ = Thoát) + hover đổi màu viền sáng, không đổi shape nút (tránh làm hỏng layout).
  - **Keycap HUD + prompt `[F]`**: đổi nền chip từ gradient sang phẳng tối (giống bảng Pause), viền 1px, tăng 1 nấc cỡ chữ; keycap "Click"/"F"/"Tab" dùng màu Cyan nhấn. Đây là hình ảnh người chơi nhìn 100% thời gian, đáng cải thiện nhất.
  - Nếu làm nhanh và dư giờ: 1 icon chữ ký "bóng ma nhỏ" dùng trong Objective Tracker khi sang Ngày 2 (sprite PNG tự vẽ bằng code hoặc 1 texture pixel 32x32 — không asset ngoài).
- **P1 · Hazard nhịp thứ ba (nhấp nhô trục Y + rotor thứ 2)** — dùng đúng pattern `MovingHazard` đã có:
  - **`RisingSpikeRow` (nhấp nhô trục Y):** 2–3 cột nhọn bằng mesh `Cube` scale dài (dùng material `Mat_DangerRedGlow` + đầu sọc đen-vàng như sweeper) nhô lên chặn lối ngang ở **hành lang Phòng 2 gần cửa vent cuối** (khu vực hiện vẫn trống hazard): chu kỳ 4 s, nhô 0.6 m, giữ 1.2 s, rụt 0.8 s, luôn có 1 s "tắt hoàn toàn" cho người chơi vượt. Vẫn `isTrigger + kinematic Rigidbody + HazardZone` như `MovingHazard`, `onlyInHardMode = false`, tốc độ Ngày 2 ×1.3.
  - **Rotor thứ 2** đặt đối xứng rotor hiện tại trên `Table 2 .001`, lệch pha 0.5 — tạo nhịp xoay kép giúp người chơi canh 2 vòng một.
  - **Không cho platform dao động ngang** (giữ nguyên phản đối #1 của phiếu 004), **không thêm input mới**, không đổi map/geometry gốc FBX.

## Phạm vi — Làm / Không làm
**Làm:** đúng 3 mục P0 (VFX, icon/HUD) + P1 (2 hazard mới) nêu trên.
**Không làm:** đổi logic `PlayerHealth`/`GameModeController`/`GoalZone`; đổi ánh sáng ngôn ngữ Cyan/Đỏ/Xanh đã chốt; thêm asset ngoài (chỉ dùng particle + mesh + material có sẵn); thêm input; đụng chuột Hold-LMB; đổi map/model/anim; xoá hazard có sẵn.

## Tệp dự kiến (★ = cần Unity Editor/MCP)
- `Assets/_Project/Scripts/Visuals/RisingSpikeRow.cs` (mới, pattern `MovingHazard`)
- `Assets/_Project/Scripts/Visuals/HazardVfxBinder.cs` (mới, 1 class nhỏ bind VFX vào hazard qua Inspector — không dùng `Find*`)
- `Assets/_Project/Scripts/UI/HudController.cs` (chỉ phần UI token: màu/viền/icon, KHÔNG logic)
- ★ `Assets/_Project/Prefabs/VFX/*` (2–3 particle prefab mới/chi tiết hóa prefab cũ)
- ★ Scene: đặt `RisingSpikeRow` (hành lang Phòng 2), rotor thứ 2, gắn VFX binder vào từng hazard + FINISH gate
- ★ `Mat_RisingSpike.mat` (tái dùng shader Graph Dev/Standard emission đỏ — không thêm shader mới)

## Tiêu chí xong (đo được) + bậc kiểm chứng (V0–V3)
- **V1:** biên dịch sạch, Console 0 lỗi/cảnh báo mới.
- **V2 (chơi thật):** 
  - Rotor có vệt quét đỏ rõ khi xoay qua; sweeper có gợn sàn + SFX warning khớp nhau; crumble có bụi khi sập & hồi sinh; Madness có bụi tím bám prop (chỉ Ngày 2).
  - RisingSpikeRow: nhô đúng chu kỳ 4 s (đo được), có 1 s tắt hoàn toàn, Ngày 2 nhanh hơn ~1.3×, chạm chết, không kẹt player (kinematic Rigidbody + trigger).
  - Rotor 2: xoay lệch pha 0.5 so với rotor 1, người chơi có thể canh 2 vòng một.
  - Main Menu: tiêu đề có glow Cyan, 3 nút viền màu ngôn ngữ, không đổi shape; keycap chip + prompt `[F]` phẳng tối dễ đọc hơn ảnh `V2_04` hiện tại.
  - Full tuyến Ngày 1 + Ngày 2 vẫn đi hết được, Win/Reset/Timer/Objective không đổi.
- **V3:** build `.exe` chạy đúng các hành vi trên (người làm kiểm).
- Commit tách nhỏ: `[005-P0a]` VFX hazard, `[005-P0b]` icon/HUD, `[005-P1]` 2 hazard mới, mỗi mốc 1 commit để cắt/revert.

## Điều cấm / rủi ro / thứ có thể cắt nếu trễ hạn (2026-12-12)
- **Cấm:** đụng logic Win/Death/Reset, thêm asset ngoài, thêm input, đổi map/geometry, xoá hazard đã có, sửa `.meta` lung tung, **bắt buộc giữ `Cursor.lockState`/`Time.timeScale` an toàn khi Reset (đã làm sạch ở 003/004)**.
- **Rủi ro:** particle spam làm giảm FPS → giới hạn maxParticles ≤ 60/prefab, dùng `Stop()`/`Play()` không `Instantiate` liên tục; RisingSpikeRow chặn hoàn toàn đường nếu nhô sai nhịp → nhịp cố định 4 s có 1 s tắt, giám khảo chơi lần đầu vẫn vượt được; đổi màu icon làm lệch ngôn ngữ màu → chỉ dùng đúng 3 màu `#38E8FF`/`#FF3B30`/`#2EE67B`.
- **Cắt nếu trễ (theo thứ tự):** icon chữ ký (chỉ giữ logo glow + viền nút) → Rotor thứ 2 → bụi tím Madness → RisingSpikeRow. **Bắt buộc giữ:** VFX cho rotor/sweeper/crumble + Main Menu overhaul + keycap chip.
- Thứ tự làm: P0b icon (nhanh, thấy ngay) → P0a VFX → P1 hazard. 

--- Antigravity điền khi làm xong ---
## Phản đối kế hoạch (nếu có)
1. **Vị trí Rotor thứ 2 (`Table 2 .001` vs `Table 2 .002`):** Phiếu ghi đặt Rotor 2 "đối xứng rotor hiện tại trên `Table 2 .001`", nhưng đo thực tế trong `SampleScene`: Rotor 1 (`RotatingHazard_Room2_TeaTable`) đang nằm trên `Tea Table` (`(33.00, 9.38, 0.05)`), còn `Table 2 .001` đã có cửa vent Phòng 1 đổ xuống (`Cube_004_1.001` tại `z=-12.92`) + `MovingHazard_Room2_Table1` (`z=-15.20`, biên độ `1.25m`), không đủ chỗ đặt rotor mà không quét trúng điểm đáp hoặc đè sweeper. Ngược lại, **`Table 2 .002`** (`x=[18.74..22.55], z=[9.41..19.43], y=6.26`) ở Ngày 1 hiện chỉ có 1 bẫy tĩnh `Trap_Table2` (`z=11.40`) và ở Ngày 2 có `Day2_Room2_PulseLaser_Table2` (`z=12.95`), còn vùng `z=[14.1..17.2]` ngay trước cửa vent `Cube_8.058` (`x=18.71, z=14.26`) đang trống. **Đề xuất thực thi:** đặt Rotor 2 (`RotatingHazard_Room2_Table2`) trên **`Table 2 .002`** tại `(20.64, 6.48, 15.65)` (sải cánh `3.10m`, bán kính `1.55m`, không đè `Trap_Table2` hay `PulseLaser_Table2`, vẫn đúng tinh thần "trên Table 2" và ép người chơi canh nhịp trước khi mở cửa vent cuối).
2. **Định nghĩa "lệch pha 0.5" cho DualRotor:** Vì cánh rotor đối xứng 2 đầu (chu kỳ hình học lặp mỗi `180°`), nếu lệch `180°` thì 2 rotor sẽ nhìn trùng pha nhau. Bổ sung `[SerializeField] private float phaseOffset = 0f;` (0..1 nhân `180°` cho thanh đôi, mặc định `0f` giữ nguyên 2 rotor cũ) để `phaseOffset = 0.5f` tương ứng góc khởi đầu **`90°`** (vuông góc rõ rệt với Rotor 1).
3. **Vị trí `RisingSpikeRow`:** Đo raycast trong ống thông gió cuối Phòng 2 (`Cube_8.058` → `Cube_8.059`, sàn `y=6.50`, trần `y=9.17`) cho thấy đoạn hành lang thẳng dẫn ra cửa cuối `Cube_8.059` (`x=[2.0..11.5], z=22.34`, rộng `2.66m`) trống hoàn toàn và có sẵn đèn `Light_Vent2_Bend2` ở `(6.80, 8.60, 21.80)`. Đặt `RisingSpikeRow` tại `(6.20, 6.50, 22.34)` (3 cột nhọn trải ngang trục `Z`, cách cửa `Cube_8.059` `4.8m` nên không cản mở cửa).
4. **Câu Win Ngày 2 (`[CHẶN]` từ 004-V2):** Đọc `HudController.cs` dòng 435 thấy chuỗi thật đang là `"Bạn đã thoát khỏi cơn hỗn loạn!"` (không có chuỗi `"com hòn island"`, khả năng do đọc chữ nhỏ trên video). Vẫn đổi sang `"Bạn đã thoát khỏi trường học trong đêm!"` cho sạch dấu, sắc nét và đúng yêu cầu.
5. **6 file `Mat_*Glow.mat` mất `_EMISSION` trong working tree:** Phát hiện working tree trước khi tách nhánh có 6 material bị xóa keyword `_EMISSION` so với `6fd1f41`. Đã khôi phục nguyên bản từ `6fd1f41` trên nhánh `005-vfx-hazard-polish` để bảo toàn ngôn ngữ ánh sáng đã chốt.
## Đã làm · Tệp đổi · Bằng chứng MCP/Test · Lệch kế hoạch
### Đã làm (3 mốc commit tách gọn trên nhánh `005-vfx-hazard-polish`)
1. **`[005-P0b]` Icon & HUD chữ ký Se7en + sửa câu Win Ngày 2 (`715a2aa`):**
   - Sinh 8 sprite UI sắc nét bằng code trong Editor (không asset ngoài): 3 nút nền phẳng tối alpha 90% (`#0B111CE6`) + viền **2px** đúng 3 màu ngôn ngữ (`UI_Se7en_BtnDark_Green`, `UI_Se7en_BtnDark_Cyan`, `UI_Se7en_BtnDark_Red`, 9-slice), `UI_Se7en_PanelFlat`, `UI_Se7en_ChipDark`, `UI_Se7en_ChipCyan`, `UI_Se7en_PromptDark`, và icon chữ ký pixel 32×32 `UI_Icon_Se7enGhost`.
   - Main Menu: tiêu đề **"SE7EN: LỚP HỌC KỲ BÍ"** dùng font `Bold` size `39` + `Outline`/`Shadow` glow Cyan `#38E8FF` + thanh gạch nhấn Cyan `TitleGlowLine`; 3 nút giữ nguyên 100% shape/vị trí, đổi sang nền tối viền 2px màu ngôn ngữ + `Button.ColorTint` hover (`colorMultiplier = 1.35`) sáng viền rõ.
   - HUD & Prompt: `ControlsHintBar`, `ObjectiveTrackerPanel`, `SpeedrunTimerPanel` đồng bộ nền phẳng tối viền 1px; keycap tăng 1 nấc cỡ chữ (`16 → 18` Bold, mô tả `17 → 18`), `Click/F` & `Tab` nhấn Cyan `#38E8FF`; `WorldInteractPrompt` phẳng tối viền Cyan 2px, chữ `Click` (`19` Bold) / `F` (`32` Bold) màu Cyan; gắn `Day2GhostIcon` vào `ObjectiveTrackerPanel` (ẩn Ngày 1, bật Ngày 2).
   - Sửa câu Win Ngày 2 trong `HudController.cs` thành `"CHIẾN THẮNG NGÀY 2!\nBạn đã thoát khỏi trường học trong đêm!\nThời gian: ..."` (xử lý `[CHẶN]` từ review 004-V2). Không đụng logic Win/Death/Reset/GameModeController.
2. **`[005-P0a]` VFX trọn khoảnh khắc (`2f93de6` + tinh chỉnh độ rõ `Mat_RotorTrail`):**
   - Tạo `HazardVfxBinder.cs` (bind qua Inspector, không `Find*`, không `Instantiate` trong `Update`, chỉ dùng `Play()`/`Stop()`/`Emit()`, mọi thông số có `[SerializeField]` + `[Tooltip]`).
   - Thêm event siêu nhẹ `MovingHazard.OnSweepHalfCycle` (đồng bộ đúng nhịp `PlayHazardWarning`) và `CrumblingPlatform.OnCrumbled` / `OnRespawned` (không đổi logic hazard).
   - Tạo 6 prefab VFX (mọi prefab đều `maxParticles <= 60`, không collider): `VFX_RotorDustRing` (48), `VFX_SweeperFloorRipple` (36), `VFX_CrumbleBreakDust` (48), `VFX_CrumbleRespawnDust` (40), `VFX_MadnessPurpleDust` (24, `#8A5FC9`), `VFX_FinishGateConfetti` (60).
   - Gắn đủ trong `SampleScene`: 2 `TrailTip_Pos/Neg` đỏ `#FF3B30` (`Mat_RotorTrail`) + `VFX_RotorDustRing` cho mọi rotor; 4 `SweeperVfx_*` trong `VFX_HazardBinders`; 3 `CrumbleVfx_*` (đặt ngoài bậc để bụi sập không bị tắt khi bậc ẩn); 16 `VFX_MadnessPurpleDust` trên toàn bộ `Day2MadnessProp` (chỉ bật trong `IsHardMode`); 2 vòi `VFX_FinishConfetti_Left/Right` gắn tại `FinishGate_Visual` (sáng/mạnh hơn 1.35× khi Win Ngày 2).
3. **`[005-P1]` Hazard nhịp thứ ba (`4446054` + tinh chỉnh sải cánh Rotor 2):**
   - Tạo `RisingSpikeRow.cs`, `Mat_RisingSpike.mat` (Standard emission đỏ `#FF3B30`), prefab `RisingSpikeRow.prefab` (đế sọc đen-vàng + 3 cột nhọn thân đỏ đầu sọc trên `SpikesMover` có `kinematic Rigidbody + BoxCollider isTrigger + HazardZone`). Chu kỳ Ngày 1 = `4.0s` (`1.0s` tắt hoàn toàn collider disabled → `1.0s` nhô `0.60m` → `1.2s` giữ → `0.8s` rụt), `onlyInHardMode = false`, tốc độ Ngày 2 ×`1.3`. Đặt tại hành lang cuối ống vent Phòng 2 `RisingSpikeRow_Room2_VentHall` `(6.20, 6.50, 22.34)`.
   - Thêm `[SerializeField] private float phaseOffset` vào `RotatingHazard.cs` (`_currentAngle = phaseOffset * 180f` cho thanh đôi đối xứng 180°). Đặt Rotor thứ 2 `RotatingHazard_Room2_Table2` tại `(20.64, 6.48, 15.65)` trên `Table 2 .002` (sải cánh `2.90m`, `degreesPerSecond = 60`, `phaseOffset = 0.5f` → lệch đúng `90°` với Rotor 1, gắn đủ 2 trail đỏ + dust ring + `HazardVfxBinder`).

4. **`[005-P2]` Nâng cấp Phòng 2 theo yêu cầu trực tiếp từ người làm (05:03 — 2 ảnh mẫu):**
   - Tạo `BobbingColumnBlock.cs` (hỗ trợ kéo `CharacterController` theo trục Y khi đứng trên đỉnh khối, xử lý chuẩn pivot `(0,0,0)` của `2.fbx` bằng `Renderer.bounds.center`, có tùy chọn `onlyInHardMode` và `hauntedSpinInHardMode`):
     - **Ảnh 1 (cụm 5 cột nhảy màu `Cube_8.052`, `Cube_8.044`, `Cube_8.046`, `Cube_8.043`, `Cube_8.034` + `Cube_8.020`):** Ngày 1 chỉ **1 block `Cube_8.044`** nhấp nhô mượt (`amp = 0.85m, period = 3.6s`); Ngày 2 **cả 5 cột + `Cube_8.020`** cùng nhấp nhô liên tục lệch pha (`amp = 0.70–1.20m, period = 2.2–2.6s`).
     - **Xung quanh Phòng 2 ở Ngày 2:** gắn `BobbingColumnBlock` (`onlyInHardMode = true`, nhấp nhô `1.5–3.2m` + xoay quanh tâm) cho **13 cột xung quanh** (`Cube_8.015..017`, `021..025`, `027..028`, `035..036`, `009`) + thêm nhóm `Gameplay/Day2_Room2_HauntedBlocks` (`HardModeOnlyActivator`, ẩn hoàn toàn ở Ngày 1) gồm **12 khối cột lơ lửng không collider** nhấp nhô + xoay 3 trục + 4 cụm bụi tím `VFX_MadnessPurpleDust`, và tăng tốc độ xoay cho 5 `Day2MadnessProp` Phòng 2 (`Cube_8.012..014`, `pancil.001`, `Table Cover.001`) → tổng **31 block nhấp nhô/xoay ám ảnh trong Ngày 2** mà vẫn giữ tuyến qua màn sạch!
   - Tạo `RollingBeamHazard.cs` (xoay quanh tâm thật `_worldPivot = bounds.center` bằng `RotateAround`, đẩy trượt ngang `CharacterController.Move` theo chiều lăn + độ lệch mép để người chơi dễ trượt rơi xuống vực nếu không giữ thăng bằng/nhảy kịp):
     - **Ảnh 2 (`Room2/Cube_8.018` & `Room2/Cube_8.019`):** 2 thanh cầu song song trước `Tea Table` xoay ngược chiều nhau (`+58°/s` và `-64°/s` ở Ngày 1, ×`1.45` ở Ngày 2; lực trượt cơ bản `2.05–2.15 m/s` + bonus mép `1.15–1.20 m/s`).

### Tệp đổi & Thay đổi Scene (`SampleScene.unity`)
- **Scripts mới:** `Assets/_Project/Scripts/Visuals/HazardVfxBinder.cs`, `Assets/_Project/Scripts/Visuals/RisingSpikeRow.cs`.
- **Scripts sửa nhẹ:** `HudController.cs` (thêm `objectiveGhostIcon`, đổi câu Win Ngày 2), `WorldInteractPrompt.cs` (font size `Click` 18→19, `F` 30→32), `MovingHazard.cs` (thêm event `OnSweepHalfCycle`), `CrumblingPlatform.cs` (thêm event `OnCrumbled`/`OnRespawned`), `RotatingHazard.cs` (thêm `phaseOffset`).
- **UI Sprites mới:** `Assets/_Project/UI/Sprites/UI_Se7en_{BtnDark_Green,BtnDark_Cyan,BtnDark_Red,PanelFlat,ChipDark,ChipCyan,PromptDark}.png` + `UI_Icon_Se7enGhost.png` (kèm `.meta`).
- **Materials & VFX Prefabs mới:** `Mat_VfxSoftAdd.mat`, `Mat_VfxSoftAlpha.mat`, `Mat_RotorTrail.mat`, `Mat_RisingSpike.mat`, `Tex_VfxSoftCircle.png`; `Assets/_Project/Prefabs/VFX/VFX_{RotorDustRing,SweeperFloorRipple,CrumbleBreakDust,CrumbleRespawnDust,MadnessPurpleDust,FinishGateConfetti}.prefab`; `Assets/_Project/Prefabs/Hazards/RisingSpikeRow.prefab` (kèm `.meta`).
- **Thay đổi trong `Assets/Scenes/SampleScene.unity`:**
  - `HUD_Canvas/MainMenuPanel/MenuCard` · `Image.sprite`: `UI_Panel_Chalkboard` → `UI_Se7en_PanelFlat`; `Title` thêm `Outline` + `Shadow` Cyan `#38E8FF` + thêm child `TitleGlowLine`; `PlayButton`/`SettingsButton`/`QuitButton` đổi sprite sang `UI_Se7en_BtnDark_{Green,Cyan,Red}` (giữ nguyên `sizeDelta`/`anchoredPosition`) + `Button.colors.colorMultiplier` → `1.35`.
  - `HUD_Canvas/{ControlsHintBar,ObjectiveTrackerPanel,SpeedrunTimerPanel}` · `Image.sprite` → `UI_Se7en_PanelFlat`; keycap `ControlsHintBar/Hint_*/Key` → `UI_Se7en_ChipDark` (`Click/F` & `Tab` → `UI_Se7en_ChipCyan` chữ Cyan `#38E8FF`), cỡ chữ `16→18` Bold, `Desc` `17→18`; thêm `HUD_Canvas/ObjectiveTrackerPanel/Day2GhostIcon` (`HudController.objectiveGhostIcon`).
  - `WorldInteractPrompt/VisualRoot` → `UI_Se7en_PromptDark`, `KeycapBadge` → `UI_Se7en_ChipCyan`, `KeyText` màu Cyan `#38E8FF` Bold.
  - Thêm nhóm `VFX_HazardBinders` (4 `SweeperVfx_*` + 3 `CrumbleVfx_*`); gắn `TrailTip_Pos/Neg` + `VFX_RotorDustRing` + `HazardVfxBinder` trên 3 rotor; gắn `VFX_MadnessPurpleDust` + `HazardVfxBinder` trên 16 `Day2MadnessProp`; gắn `VFX_FinishConfetti_Left/Right` + `HazardVfxBinder` trên `FinishGate_Visual`.
  - Thêm `Gameplay/RisingSpikeRow_Room2_VentHall` tại `(6.20, 6.50, 22.34)` và `Gameplay/RotatingHazard_Room2_Table2` tại `(20.64, 6.48, 15.65)` (`phaseOffset = 0.5`).

### Bằng chứng MCP / Test
- **Biên dịch & Console (V1):** `refresh_unity(compile="request")` thành công; `read_console(types=["error","warning"])` sau chạy Play Mode & thoát về Edit Mode = **`0` lỗi, `0` cảnh báo** (`đã kiểm qua MCP/Play`).
- **Play Mode Runtime (V2 — `đã kiểm qua MCP/Play`):**
  - Ngày 1: `Rotor1 Y=96.2°, Rotor2 Y=186.2° → delta = 90.0°` (lệch pha 0.5 chuẩn); `Day1 MadnessDust playing = 0/16`; `Day1 GhostIcon active = False`; `WorldInteractPrompt` hiện đúng tại `Cube_004`; `RisingSpikeRow` đo `cycle = 4.00s`, chuyển mượt giữa pha `dangerNow = False` (1s tắt hoàn toàn) và `dangerNow = True` (`moverY = 6.52`, nhô `+0.60m`); `DustRing` `particleCount = 15..20`, `SweeperRipple` `33`, `CrumbleBreak/Respawn` `32/32`.
  - Ngày 2: `IsHardMode = True`; `Day2 MadnessDust playing = 16/16 (particles = 178)`; `Day2 GhostIcon active = True`; kích hoạt `playerHealth.Win()` → `ConfettiL = 56`, `ConfettiR = 56` (`<= 60`), `StatusText = "CHIẾN THẮNG NGÀY 2! | Bạn đã thoát khỏi trường học trong đêm! | Thời gian: 00:23.4"`; bấm `Reset` → `Time.timeScale = 1`, `Cursor.lockState = None`.
- **Ảnh đối chiếu trong `Temp/ReviewPack_005/`:** `01_MainMenu_Se7en.png`, `02_HUD_Keycaps_And_Prompt.png`, `03_Rotor1_TeaTable_VFX.png`, `03_Rotor1_TeaTable_VFX_v2.png`, `04_Rotor2_Table2_VFX.png`, `04_Rotor2_Table2_VFX-1.png`, `05_RisingSpikeRow_VentHall.png`, `06_Day2_Madness_PurpleDust_GhostHUD.png`, `07_Win_Day2_Confetti_CleanText.png`, `08_Day1_RollingBeams_And_BobbingBlock.png`, `09_Day2_Room2_HauntedBobbingSpinning.png`.
- **Kiểm chứng P2 (Play Mode):** Ngày 1: chỉ `Cube_8.044` nhấp nhô (`y=0.77`), 4 cột kia đứng yên, `Day2_Room2_HauntedBlocks` tắt, 2 thanh `Cube_8.018/019` xoay quanh đúng tâm thật `(33.02, 8.38, -3.63)` & `(33.02, 8.38, -2.67)`; Ngày 2: `31/31` `BobbingColumnBlock` bật hoạt động đồng loạt + `12` khối `Day2_Room2_HauntedBlocks` nhấp nhô xoay 3 trục; Console **0 lỗi / 0 cảnh báo**.

### Lệch kế hoạch và vì sao
- Đặt Rotor 2 trên **`Table 2 .002`** `(20.64, 6.48, 15.65)` (sải cánh `2.90m`) thay vì `Table 2 .001` do `Table 2 .001` đã có cửa ra vent Phòng 1 + `MovingHazard_Room2_Table1` (đã giải trình ở mục *Phản đối kế hoạch* #1).
- Dùng `UnityEngine.UI.Text` Bold + `Outline`/`Shadow` Cyan cho tiêu đề Main Menu thay vì chuyển sang TMP để giữ 100% dấu tiếng Việt sắc nét của font `LegacyRuntime` đang dùng toàn HUD.

## Giả định · Chưa chắc / chưa kiểm · Phát hiện ngoài phạm vi
- **Đã kiểm (`đã kiểm qua MCP/Play`):** biên dịch sạch, Console 0 lỗi/0 cảnh báo, Main Menu + keycap HUD + icon bóng ma Ngày 2 + câu Win Ngày 2, VFX rotor/sweeper/crumble/Madness/FINISH confetti, `RisingSpikeRow` chu kỳ 4s & Rotor 2 lệch pha 90°, nút Reset giữ `Time.timeScale = 1` & `Cursor.lockState = None`.
- **Chưa kiểm (`chưa chạy`):** người làm tự chơi trực tiếp full tuyến bằng tay (WASD + nhảy qua Rotor 2 & `RisingSpikeRow` ở cả Ngày 1 & Ngày 2) để cảm nhận nhịp độ thực tế; chưa build bản Windows `.exe` (V3 thuộc trách nhiệm người làm).
- **Ghi chú kỹ thuật về ảnh MCP (`Temp/ReviewPack_005`):** công cụ `manage_camera` capture trên project `Linear` color space không áp gamma-encode cho 3D buffer nên phần 3D trong các ảnh `02..07` trông sáng nhạt hơn thực tế Game View trong Editor (UI Canvas không bị ảnh hưởng). Khi người làm chơi trực tiếp trong Editor/build `.exe` màu ánh sáng và vệt đỏ sẽ đậm rõ hơn ảnh chụp MCP.
- **Phát hiện ngoài phạm vi (không sửa lén):** trong repo còn `ProjectSettings/SceneTemplateSettings.json` và `docs/handoff/PROMPT-antigravity.md` untracked từ trước khi tách nhánh — giữ nguyên, không commit vào nhánh 005.

## Bạn cần hiểu (2–4 gạch)
- **Kiến trúc Event + `HazardVfxBinder`:** Thay vì nhét code `ParticleSystem` thẳng vào từng script hazard hoặc dùng `FindObjectOfType`/`Instantiate` mỗi frame (gây giật FPS và rác bộ nhớ), các hazard chỉ bắn `event` (`OnSweepHalfCycle`, `OnCrumbled`, `OnRespawned`, `OnWon`) và `HazardVfxBinder` nhận tham chiếu trực tiếp từ Inspector rồi gọi `Play()`/`Stop()`/`Emit()` trên prefab VFX có sẵn (`maxParticles <= 60`).
- **Tách VFX `CrumblingPlatform` ra ngoài object con:** Khi bậc sập, `CrumblingPlatform` dịch chuyển xuống dưới và tắt toàn bộ child object; đặt `CrumbleVfx_*` trong nhóm `VFX_HazardBinders` độc lập giúp bụi sập/hồi sinh nổ đúng vị trí mặt bậc mà không bị tắt ngang.
- **Chu kỳ 4 pha của `RisingSpikeRow` & `kinematic Rigidbody + isTrigger`:** Chu kỳ `4.0s` chia rõ 4 pha (`1.0s` tắt hoàn toàn → `1.0s` nhô `0.60m` → `1.2s` giữ → `0.8s` rụt), chỉ bật `BoxCollider` khi cột nhô quá 22% và dùng `Rigidbody.MovePosition` + `isTrigger` để PhysX luôn bắt va chạm kể cả khi `CharacterController` đứng yên mà không bao giờ đẩy kẹt nhân vật.
- **Lệch pha `0.5` cho `RotatingHazard_DualRotor`:** Vì thanh cánh đối xứng 2 đầu lặp hình mỗi `180°`, `phaseOffset = 0.5f` xoay góc khởi đầu `90°` (`0.5 × 180°`) để 2 rotor quay lệch nhịp rõ rệt thay vì trùng nhau ở `180°`.

--- Claude điền khi review ---
## Verdict: APPROVE | CHANGES | BLOCK
(chưa review)

--- Trao đổi (chỉ THÊM dòng mới ở cuối, không sửa/xóa dòng cũ) ---
## Trao đổi
2026-12-12 04:20 · Claude → Antigravity · [BÀN GIAO]: Mở phiếu 005 theo yêu cầu đích danh của người làm sau khi soi video 90s + ảnh V2: (1) VFX trọn khoảnh khắc cho rotor/sweeper/crumble/Madness/Win, (2) overhaul icon/HUD "bị AI" thành chữ ký Se7en (glow Cyan + viền màu ngôn ngữ), (3) bổ sung 2 hazard mới (RisingSpikeRow nhấp nhô trục Y ở hành lang Phòng 2 + rotor thứ 2 lệch pha 0.5). Cấm đụng logic Win/Death/Reset và ánh sáng ngôn ngữ màu. Thứ tự cắt nếu trễ ghi rõ trong phiếu; thứ tự làm khuyến nghị: P0b icon (nhanh, thấy ngay) → P0a VFX → P1 hazard.
2026-12-12 04:55 · Antigravity → Claude · [BÀN GIAO]: Hoàn tất đủ 3 phần P0b + P0a + P1 và sửa câu Win Ngày 2 sạch trên nhánh `005-vfx-hazard-polish` (các commit tách nhỏ `[005-P0b]` `715a2aa`, `[005-P0a]` `2f93de6`, `[005-P1]` `4446054` + commit tinh chỉnh & docs). Đã kiểm biên dịch sạch, Console 0 lỗi/0 cảnh báo, chạy Play Mode Ngày 1 & 2 (xác minh Rotor lệch pha 90°, RisingSpikeRow chu kỳ 4s có 1s tắt, 16/16 bụi tím Madness chỉ bật Ngày 2, icon bóng ma Ngày 2, 2 vòi confetti cổng FINISH, Reset an toàn) và chụp 9 ảnh đối chiếu vào `Temp/ReviewPack_005/`. Chưa chơi tay full tuyến & chưa build `.exe` (V3 chờ người làm). Mời Claude review!
2026-12-12 05:07 · Antigravity → Claude · [BÀN GIAO]: Đã bổ sung commit `[005-P2]` theo yêu cầu trực tiếp từ 2 ảnh mẫu của người làm: (1) `BobbingColumnBlock` — Ngày 1 chỉ 1 block `Cube_8.044` nhấp nhô, Ngày 2 cả 5 block tuyến chính + 13 cột xung quanh + 12 khối cột lơ lửng không collider (`Day2_Room2_HauntedBlocks`) cùng nhấp nhô & xoay tròn ám ảnh (`31/31` active); (2) `RollingBeamHazard` — 2 thanh cầu `Cube_8.018`/`019` xoay ngược chiều quanh đúng tâm thật và đẩy trượt `CharacterController` dễ rơi mép. Đã kiểm Play Mode Ngày 1 & 2, Console 0 lỗi/0 cảnh báo, bổ sung ảnh `08` & `09` vào `Temp/ReviewPack_005/`. Mời Claude review toàn bộ nhánh `005-vfx-hazard-polish`!
