# 004 — Harder Loop: Hazard động, Fake-Win hù & Ngày 2 khó hơn     Cỡ: L     Trạng thái: Chờ review
Đang cầm: Claude        AI tham gia: Claude, Antigravity
Nhánh: `004-harder-loop` (đã tách từ nền `003-game-feel-and-polish` `23cd35b`)     Liên quan: `003-next-polish-audit.md`

## Mục tiêu phiếu 004 (người làm duyệt 19:42)
Biến bài nộp từ "đi vòng tới đích" thành một trải nghiệm có thiết kế: (1) màn chơi hiện tại có chuyển động nhẹ tạo độ khó; (2) khi Win hiện bảng thắng, bấm nút thì bị hù + có lời mời vào "Ngày 2" khó hơn (cả 2 phòng), nhờ đó người chơi không tưởng game hết; (3) thêm hiệu ứng cho các khoảnh khắc này. Toàn bộ phải dựa trên hệ thống có sẵn, không phá gameplay `001`.

## Phạm vi — Làm / Không làm
**Làm (P0 → P2):**
- **P0 · Hazard động nhẹ (trên nền hiện tại, không tăng难度 đột ngột):** 1–2 chướng ngại chuyển động chậm đặt trên tuyến Phòng 2, ví dụ: con lắc/bút chì khổng lồ đung đưa qua đường chạy (`Mathf.PingPong`/sin theo thời gian), hoặc platform `Cube_8.062..064` chuyển từ tĩnh sang **di chuyển nhẹ 0.5 m qua lại theo chu kỳ 3 s** (giữ lộ trình nhảy cũ, chỉ khó hơn vì phải canh thời điểm). Chạm = Death qua `HazardZone` có sẵn. Tốc độ & biên độ `[SerializeField]` có `[Tooltip]`, khởi điểm **chậm và dễ đọc** (dễ quan sát từ xa, đèn/âm báo trước khi quét qua nếu là vật lăn/đung đưa).
- **P0 · Fake-Win → hù → nút "Ngày 2":** Khi vào `GoalZone` lần đầu: hiện **bảng Win bình thường** (giữ nguyên logic đề PDF — Win thật, Timer dừng, không giấu). Sau khi bảng Win hiện ~1.5 s, chạy hiệu ứng hù: đèn nhấp nháy/tắt ngắn, SFX strange thắt cổ họng (dùng `sfx_death` pitch-down hoặc tự ghép nhanh, không cần asset mới), camera shake nhẹ — rồi bảng Win đổi chữ: *"…Hoặc chưa? Có gì đó ở Phòng 2…"* + **nút to nổi bật "Vào Ngày 2 →"** (bên cạnh Reset). Nếu người chơi không bấm, vẫn có thể Reset bình thường như cũ.
- **P1 · Ngày 2 (Hard Mode, cả 2 phòng):** load lại scene với 1 static `GameModeController.IsHardMode = true` (reset về `false` khi load scene thường qua Reset). Khi bật: **Phòng 1** — thêm 1–2 hazard động nhẹ trên đường leo thùng; **Phòng 2** — hazard động nhanh hơn ~1.3×, thêm 1–2 hazard mới (sàn tia nhấp nháy theo chu kỳ dựa `HazardZone` + timer, hoặc lực đẩy nhẹ từ quạt bàn); Objective Tracker đổi màu vàng + chữ "Ngày 2"; Timer vẫn chạy. Không đổi model/anim/map, không thêm input mới.
- **P2 · Hiệu ứng đi kèm:** đèn tránh nhấp nháy ngang Ngày 2 (chỉ chạy lúc hù ban đầu); vignette đẩy nhẹ khi hazard quét gần người chơi; SFX cảnh báo trước mỗi lần hazard quét; fake-win scene chỉ dùng lại đèn + post volume có sẵn.

**Không làm:** Đổi điều kiện Win thật (giữ nguyên đúng PDF), checkpoint, cơ chế mới cần input thêm, asset ngoài, đổi tên object/GUID có script tham chiếu, đụng logic chuột Hold-LMB vừa chốt ở 003.

## Tệp dự kiến (★ = cần Unity Editor/MCP)
- `Assets/_Project/Scripts/Hazards/MovingHazard.cs` (mới, `PingPong` theo thời gian + `[SerializeField]` tốc độ/biên độ)
- `Assets/_Project/Scripts/Hazards/PlayerHealth.cs` hoặc `GoalZone.cs` (hook sau Win để trigger hù + nút Ngày 2)
- `Assets/_Project/Scripts/UI/HudController.cs` (bảng Win mới + nút "Vào Ngày 2 →" + Objective màu vàng)
- `Assets/_Project/Scripts/GameModeController.cs` (mới, static state, tự reset khi load scene)
- `Assets/_Project/Scripts/Player/PlayerMovement.cs` (chỉ nếu cần chỉnh tốc độ Nhẹ/Ngay 2 qua config)
- ★ Scene: đặt 1–2 MovingHazard vào Phòng 1 và Phòng 2, gắn flag hazard của Ngày 2; đặt `FinishGate_Visual` không đổi
- ★ Prefab hazard mới `Assets/_Project/Prefabs/`

## Tiêu chí xong (đo được) + bậc kiểm chứng (V0–V3)
- **V1:** biên dịch sạch, Console 0 lỗi/cảnh báo mới.
- **V2 (chơi thật):** chạy full tuyến thường — bảng Win vẫn hiện đúng như 003, không bị cắt; sau 1.5 s hiệu ứng hù chạy + nút "Vào Ngày 2" hiện; bấm nút thì load Ngày 2 và hazard cả 2 phòng chuyển động chậm có thể đọc được; Reset về màn thường như cũ; Timer/Objective hoạt động cả 2 chế độ.
- Hazard động: quét qua đúng chu kỳ (đo được, ví dụ 3 s/lần), chạm chết, không xuyên tường/kẹt player, số tốc độ/biên độ chỉnh được qua Inspector.
- Fake-win: không làm mất bảng Win đầu tiên, không giấu Timer, không auto-load lại scene khi không bấm nút.
- **V3:** build `.exe` chạy đúng cả 2 chế độ (người làm kiểm).
- Commit tách nhỏ: `[004-P0]` hazard động, `[004-P0]` fake-win + nút Ngày 2, `[004-P1]` hard mode, `[004-P2]` hiệu ứng.

## Điều cấm / rủi ro / thứ có thể cắt nếu trễ hạn (2026-12-12)
- **Cấm:** đụng điều kiện Win/Death của đề, đổi input, thêm asset ngoài, sửa `.meta` lung tung, đụng logic chuột Hold-LMB.
- **Rủi ro:** static `IsHardMode` sót qua Reset load scene → sửa bằng cách reset trong `Awake` theo `SceneManager.GetActiveScene().name` hoặc static có tag phien; hazard kẹt player khi di chuyển vào người chơi đứng yên → collider hazard là `isTrigger` + chỉ death, không đẩy thân; hiệu ứng hù đè bảng Win làm người chấm tưởng bug → bảng Win luôn hiển thị trên cùng, hù chỉ thêm layer.
- **Cắt nếu trễ:** P2 hiệu ứng → hazard Ngày 2 phòng 1 → chỉ giữ 1 hazard động trong Phòng 2 + fake-win + nút Ngày 2. **Bắt buộc giữ:** bảng Win đúng PDF + nút Ngày 2 + ít nhất 1 hazard động.
- Thứ tự làm ưu tiên giữ nền chắc: P0 hazard → P0 fake-win → P1 hard → P2 hiệu ứng, mỗi mốc 1 commit để cắt/revert nhanh.

--- Antigravity điền khi làm xong ---
## Phản đối kế hoạch (nếu có)
1. **Không làm 3 platform `Cube_8.062..064` dao động ngang — thay bằng Hazard động (`MovingHazard`) quét chậm trên tuyến Phòng 2:** `PlayerMovement.cs` dùng `CharacterController.Move` chưa có cơ chế kế thừa vận tốc sàn chuyển động (*moving-platform carry*). Nếu làm 3 bậc platform trượt qua lại 0.5m, sàn sẽ trượt khỏi chân `Char9` hoặc buộc sửa `PlayerMovement.cs` ngay sát hạn nộp ngày mai (`2026-12-12`). Phương án an toàn hơn: giữ 3 bậc `Cube_8.062..064` đứng vững đúng mốc `001`, đặt **2 thanh bẫy đỏ chuyển động chậm (`MovingHazard`)** quét qua mặt bàn rộng ở Phòng 2 (`Tea Table` và `Table 2 .002`) kèm ray dẫn hướng & SFX cảnh báo dễ đọc từ xa.
2. **Bắt buộc gắn `Rigidbody (isKinematic = true, useGravity = false)` cho mọi `MovingHazard`:** Trong Unity PhysX, một `BoxCollider (isTrigger = true)` dịch chuyển bằng `Transform` mà không có `Rigidbody` có thể **không bắn `OnTriggerEnter`** khi quét trúng `CharacterController` đang đứng yên. Gắn kinematic `Rigidbody` đảm bảo chạm = Death 100% dù người chơi đứng im.
3. **Nút phụ "Thử lại Ngày 2" trên bảng Death/Win khi đang ở Ngày 2 (còn mọi nút `Reset` vẫn về Ngày 1 đúng PDF):** `GameModeController` dùng cờ 1-lần `_nextLoadHardMode` (tự reset về `false` ngay khi scene nạp + `[RuntimeInitializeOnLoadMethod(SubsystemRegistration)]` xóa sạch khi vào Play Mode) để tránh rò rỉ static. Mọi nút `Reset` (góc trên phải, Pause, bảng Death/Win) luôn về Ngày 1; riêng khi đang ở Ngày 2, thêm nút **"Thử lại Ngày 2"** cạnh nút `Reset` để người chơi/giám khảo thử lại Ngày 2 ngay mà không phải chơi lại toàn bộ Ngày 1.
4. **Hiệu ứng Fake-Win & Proximity Vignette dùng chung `RuntimeClone` profile:** Không đụng `Se7enPostProfile.asset` gốc; đèn chỉ nhấp nháy cục bộ lúc hù (~0.6s) sau khi bảng Win đúng PDF đã hiện đủ `1.5s`, rồi mới thêm chữ twist + bật nút **"Vào Ngày 2 →"** trên cùng `StatusPanel`.
## Đã làm · Tệp đổi · Bằng chứng MCP/Test · Lệch kế hoạch
### Đã làm (5 commit tách nhỏ trên nhánh `004-harder-loop`: `7a482f1`..`218ec31`)
- **`7a482f1` `[004-P0]` Hazard động Phòng 2:**
  - Tạo [GameModeController.cs](file:///c:/Unity%20Project/Se7en/Assets/_Project/Scripts/GameModeController.cs) (`[DefaultExecutionOrder(-500)]`, cờ 1-lần `_nextLoadHardMode` + `[RuntimeInitializeOnLoadMethod(SubsystemRegistration)]` bảo đảm không bao giờ rò rỉ `IsHardMode` qua nút `Reset` hoặc khi bắt đầu Play Mode mới).
  - Tạo [MovingHazard.cs](file:///c:/Unity%20Project/Se7en/Assets/_Project/Scripts/Hazards/MovingHazard.cs) (kinematic `Rigidbody` + `isTrigger` + tái dùng `HazardZone`, chuyển động `Mathf.Sin` / `Mathf.PingPong` có `[SerializeField]` + `[Tooltip]` cho `moveAxis`, `amplitude`, `cyclePeriod`, `phaseOffset`, `hardModeSpeedMultiplier = 1.3f`, `onlyInHardMode`, `warningHearRange`).
  - Tạo prefab tái sử dụng `Assets/_Project/Prefabs/Hazards/MovingHazard_LaserBar.prefab` (lõi `Mat_DangerRedGlow.mat` + `ButtonGlowPulse` + 2 đầu chụp sọc đen-vàng không collider).
  - Đặt 2 hazard động Ngày 1 ở Phòng 2 kèm ray dẫn hướng (visual-only, không collider): `MovingHazard_Room2_Table1` (trên `Table 2 .001` giữa cửa Vent 1 và nút Cyan, chu kỳ `3.6s`) và `MovingHazard_Room2_TeaTable` (trước khung nâu `Tea Table`, chu kỳ `3.4s`).
  - Nâng cấp [AudioManager.cs](file:///c:/Unity%20Project/Se7en/Assets/_Project/Scripts/Audio/AudioManager.cs): thêm `PlayFakeWinScare()` (tái dùng `deathClip` + `doorOpenClip` hạ pitch `0.54f`, không thêm asset ngoài) và `PlayHazardWarning()` (tái dùng `interactClickClip` pitch `1.38f`).
- **`72f5dbf` `[004-P0]` Fake-Win hù + nút `"Vào Ngày 2 →"`:**
  - Nâng cấp [HudController.cs](file:///c:/Unity%20Project/Se7en/Assets/_Project/Scripts/UI/HudController.cs) & `HUD_Canvas/StatusPanel`: khi vào `GoalZone` Ngày 1 luôn hiện **bảng Win thật đúng đề PDF** (`"CHIẾN THẮNG! / Đã vượt qua toàn bộ 2 phòng / Thời gian: 00:XX.X"`) + Timer dừng + nút `Reset` sẵn sàng trong đủ `1.5s`.
  - Sau `1.5s` (nếu chưa bấm Reset): phát `PlayFakeWinScare()` + `ThirdPersonFreeCamera.RequestShake(0.65f, 0.26f)` + flash viền tối đỏ (nằm **dưới** `StatusPanel` nên không che bảng Win) + nhấp nháy ngắn `0.65s` trên 3 đèn (`Light_FinishWarmBeacon`, `Light_FinishArchGlow`, `Directional Light`) → đổi chữ sang `"…Hoặc chưa? Có gì đó ở Phòng 2… / Thời gian Ngày 1: ..."` và hiện nút to **`"Vào Ngày 2 →"`** bên cạnh `Reset`. Tuyệt đối không auto-reload khi người chơi không bấm.
  - Mọi nút `Reset` luôn gọi `GameModeController.RequestNormalModeForNextLoad()` về Ngày 1. Khi đang ở Ngày 2 (Death hoặc Win) có thêm nút `"Thử lại Ngày 2"` / `"Chơi lại Ngày 2"` bên cạnh `"Về Ngày 1 (Reset)"`.
- **`7f5d0fb` `[004-P1]` Ngày 2 (Hard Mode cả 2 phòng):**
  - Tạo [HardModeOnlyActivator.cs](file:///c:/Unity%20Project/Se7en/Assets/_Project/Scripts/Hazards/HardModeOnlyActivator.cs) (ẩn ray/đế Ngày 2 khi đang chơi Ngày 1) và [PulsingHazard.cs](file:///c:/Unity%20Project/Se7en/Assets/_Project/Scripts/Hazards/PulsingHazard.cs) (sàn tia nhấp nháy 3 pha: Tắt `1.6s` → Chớp vàng cảnh báo `0.65s` + SFX → Bật đỏ gây chết `1.6s`, tái dùng `HazardZone` + `MaterialPropertyBlock`).
  - Tạo prefab `Assets/_Project/Prefabs/Hazards/PulsingHazard_LaserStrip.prefab`.
  - Đặt 4 hazard bổ sung chỉ bật ở Ngày 2: `Day2_Room1_FloorSweeper` (sàn trước khu leo Phòng 1), `Day2_Room1_DeskSweeper` (trên phần trống `Desk.002` Phòng 1), `Day2_Room2_TeaTable_RearSweeper` (nửa sau `Tea Table` Phòng 2), `Day2_Room2_PulseLaser_Table2` (sàn tia nhấp nháy trên `Table 2 .002` giữa `Trap_Table2` và cửa `Cube_8.058`); 2 hazard động P0 tự tăng tốc `1.3×`.
  - Objective Tracker ở Ngày 2 đổi sang màu vàng (`#FFD947`, thanh nhấn vàng) kèm tiền tố `[Ngày 2]`.
- **`106db87` + `218ec31` `[004-P2]` Hiệu ứng cận kề & căn chỉnh thị giác:**
  - Mở rộng [PlayerHealth.cs](file:///c:/Unity%20Project/Se7en/Assets/_Project/Scripts/Hazards/PlayerHealth.cs) (`SetProximityVignetteBoost`) tái sử dụng chung `RuntimeClone` profile của `PostProcessVolume` (không sửa asset gốc `Se7enPostProfile.asset`).
  - Tạo [HazardProximityEffect.cs](file:///c:/Unity%20Project/Se7en/Assets/_Project/Scripts/Hazards/HazardProximityEffect.cs) gắn vào `Player_Char9.prefab` & scene instance: đẩy nhẹ Vignette (`+0..0.14`) khi hazard động/nhấp nháy đang bật ở trong bán kính `4.5m` (đọc từ danh sách `static` `ActiveHazards`, không gọi `Find*` mỗi frame).
  - Đèn không nhấp nháy trong lúc chơi Ngày 2 (chỉ nhấp nháy `0.65s` lúc Fake-Win).
  - Căn chỉnh lại `Day2_Room1_DeskSweeper` (rộng `1.90m` tại `x=11.02`, tránh chạm `Cardboard 3.005`), thu gọn `MovingHazard_Room2_Table1` (`4.15m` lọt trong vạch vàng mép bàn) và đổi chữ nút `"Vào Ngày 2 →"` sang trắng + bóng đổ đậm để tương phản cao hơn.

### Tệp đổi & Thay đổi trên Scene (`Assets/Scenes/SampleScene.unity`)
- **Code mới/sửa:** `GameModeController.cs`, `MovingHazard.cs`, `PulsingHazard.cs`, `HardModeOnlyActivator.cs`, `HazardProximityEffect.cs`, `PlayerHealth.cs`, `HudController.cs`, `AudioManager.cs`, `Assets/_Project/Editor/Se7enHarderLoop004Setup.cs` (+ đủ `.meta`).
- **Prefab mới/sửa:** `Assets/_Project/Prefabs/Hazards/MovingHazard_LaserBar.prefab`, `Assets/_Project/Prefabs/Hazards/PulsingHazard_LaserStrip.prefab`, `Assets/_Project/Prefabs/Player_Char9.prefab` (thêm `HazardProximityEffect`).
- **Thay đổi trong `SampleScene.unity`:**

| Đường dẫn object | Component | Field / Thiết lập | Cũ → Mới |
|---|---|---|---|
| `Gameplay` | `GameModeController` | (component mới) | Chưa có → thêm (`ExecutionOrder -500`) |
| `Gameplay/MovingHazard_Room2_Table1` (+ `_Rails`) | `MovingHazard` / `HazardZone` | `pos=(20.04, 5.66, -15.20)`, `amp=1.25`, `period=3.6s` | Chưa có → mới (Ngày 1 & 2, `1.3x` ở Ngày 2) |
| `Gameplay/MovingHazard_Room2_TeaTable` (+ `_Rails`) | `MovingHazard` / `HazardZone` | `pos=(33.00, 9.34, 0.05)`, `amp=1.15`, `period=3.4s` | Chưa có → mới (Ngày 1 & 2, `1.3x` ở Ngày 2) |
| `Gameplay/Day2_Room1_FloorSweeper` (+ `_Rails`) | `MovingHazard` / `HardModeOnlyActivator` | `pos=(7.20, 0.85, -3.50)`, `amp=2.0`, `onlyInHardMode=true` | Chưa có → mới (chỉ Ngày 2) |
| `Gameplay/Day2_Room1_DeskSweeper` (+ `_Rails`) | `MovingHazard` / `HardModeOnlyActivator` | `pos=(11.02, 3.14, -5.28)`, `amp=0.82`, `onlyInHardMode=true` | Chưa có → mới (chỉ Ngày 2) |
| `Gameplay/Day2_Room2_TeaTable_RearSweeper` (+ `_Rails`) | `MovingHazard` / `HardModeOnlyActivator` | `pos=(33.00, 9.34, 4.15)`, `amp=1.05`, `onlyInHardMode=true` | Chưa có → mới (chỉ Ngày 2) |
| `Gameplay/Day2_Room2_PulseLaser_Table2` (+ `_Base`) | `PulsingHazard` / `HardModeOnlyActivator` | `pos=(20.64, 6.44, 12.95)`, `1.6s/0.65s/1.6s`, `onlyInHardMode=true` | Chưa có → mới (chỉ Ngày 2) |
| `HUD_Canvas/StatusPanel` | `RectTransform`, `StatusDay2Button` | Mở rộng `680×300`, thêm nút `"Vào Ngày 2 →"` | `600×260` 1 nút → `680×300` 2 nút |
| `HUD_Canvas` | `HudController` | `statusDay2Button`, `objectiveAccentBar`, `scareFlickerLights[3]` | Chưa nối → đã nối đầy đủ |
| `Player_Char9` | `HazardProximityEffect` | `detectRadius=4.5`, `maxExtraVignette=0.14` | Chưa có → đồng bộ từ Prefab |

### Bằng chứng MCP/Test
- **Biên dịch & Console (`refresh_unity` + `read_console`):** Biên dịch sạch, **0 lỗi / 0 cảnh báo code dự án** cả Edit Mode lẫn xuyên suốt Play Mode (`read_console` sau vòng Play trả về `0 log entries`).
- **Kiểm chứng runtime qua Unity MCP Play Mode (`execute_code`):**
  1. Vào Play Mode Ngày 1: `IsHardMode = False`, `MovingHazard.ActiveHazards.Count = 2`, `PulsingHazard.ActiveHazards.Count = 0`; cả 2 hazard động dịch chuyển mượt qua `FixedUpdate`.
  2. Kích hoạt `PlayerHealth.Win()`: ngay lập tức hiện `CHIẾN THẮNG! | Đã vượt qua toàn bộ 2 phòng | Thời gian: 00:05.5`, `StatusDay2Button.activeSelf = False` (đúng Win thật trước!).
  3. Sau `> 2.2s`: scene **không auto-reload** (`IsHardMode = False`), bảng đổi sang `…Hoặc chưa? Có gì đó ở Phòng 2… | Thời gian Ngày 1: 00:05.5`, cả `StatusDay2Button` lẫn `StatusResetButton` cùng hiện rõ.
  4. Bấm `StatusDay2Button.onClick.Invoke()`: fade-out → load Ngày 2 → `IsHardMode = True`, `MovingHazard.ActiveHazards.Count = 5`, `PulsingHazard.ActiveHazards.Count = 1`, Objective đổi màu vàng `RGBA(1.00, 0.85, 0.28, 1.00)` với chữ `[Ngày 2] Mục tiêu: Leo thùng & né bẫy mở ống gió P1`.
  5. Bấm `ResetButton.onClick.Invoke()`: fade-out → load lại Ngày 1 → `IsHardMode = False`, `ActiveHazards.Count = 2`, `PulsingHazard = 0`, `Time.timeScale = 1`, Objective về lại Ngày 1.
- **Bộ ảnh đối chiếu Before/After (`Temp/ReviewPack_004/`, đã soi toàn bộ 10/10 ảnh trực tiếp qua `read_file`):**
  - Before: `Before_01_Room1_Climb.png`, `Before_02_Room2_TeaTable.png`, `Before_03_Room2_Table2.png`.
  - After Scene: `After_01_Room1_Day2_Hazards.png`, `After_02_Room2_TeaTable_Sweepers.png`, `After_03_Room2_Table2_PulseLaser.png`, `After_04_Room2_Table1_Sweeper.png`.
  - After Play Mode: `After_05_PlayMode_TrueWin_First.png`, `After_06_PlayMode_FakeWin_Day2Button.png`, `After_07_PlayMode_Day2_HUD.png`.
- **Lệch kế hoạch & vì sao:** Đã ghi rõ trong `Phản đối kế hoạch`: (1) chọn `MovingHazard` trên 2 mặt bàn Phòng 2 thay vì cho 3 platform `Cube_8.062..064` dao động ngang để không vỡ `CharacterController` và không đụng `PlayerMovement.cs`; (2) thêm nút phụ `"Thử lại Ngày 2"` khi chết/thắng trong Ngày 2 (còn mọi nút `Reset` vẫn về Ngày 1 đúng PDF).

## Giả định · Chưa chắc / chưa kiểm · Phát hiện ngoài phạm vi
- **Đã kiểm:** Biên dịch sạch, Console 0 lỗi/cảnh báo, Play Mode kiểm chứng tự động chuỗi Ngày 1 → True Win → Fake-Win 1.5s → Vào Ngày 2 → Reset về Ngày 1, soi toàn bộ ảnh Before/After (`Temp/ReviewPack_004/`).
- **Chưa kiểm (thuộc người làm):**
  - Chơi tay trọn tuyến Ngày 1 + Ngày 2 (V2) để cảm nhận nhịp nhảy qua 5 `MovingHazard` + 1 `PulsingHazard` và độ êm của `HazardProximityEffect` + SFX cảnh báo.
  - Build bản Windows `.exe` (`StandaloneWindows64`) và chạy thử ngoài Editor (V3).
- **Phát hiện ngoài phạm vi (ghi, không sửa lén / không commit):**
  - 6 file `Assets/_Project/Materials/Mat_*.mat`, `ProjectSettings/SceneTemplateSettings.json`, `docs/handoff/PROMPT-antigravity.md` và `.mcp.json` (do Unity MCP sinh ra ở root) đang `M`/`??` ngoài phạm vi phiếu — giữ nguyên không stage/commit.

## Bạn cần hiểu (2–4 gạch)
- **Vì sao `MovingHazard` cần `Rigidbody (isKinematic = true)` dù chỉ dùng `isTrigger`:** Trong PhysX của Unity, một trigger collider không có `Rigidbody` di chuyển bằng `Transform` xuyên qua `CharacterController` đang đứng yên có thể không bắn `OnTriggerEnter`; gắn kinematic `Rigidbody` + `MovePosition` trong `FixedUpdate` giúp chạm bẫy luôn kích hoạt `Death` 100% mà không đẩy hay làm kẹt nhân vật.
- **Cách `GameModeController` chống rò rỉ biến `static IsHardMode` qua nút `Reset`:** Dùng cờ 1-lần `_nextLoadHardMode` được tiêu thụ ở `[DefaultExecutionOrder(-500)] Awake()` rồi xóa ngay về `false`, kết hợp `[RuntimeInitializeOnLoadMethod(SubsystemRegistration)]` xóa sạch khi mở Play Mode mới — nên mọi đường `Reset` hay load scene khác luôn tự động quay về Ngày 1 đúng đề PDF.
- **Tái sử dụng `RuntimeClone` Post-Processing cho cả Death lẫn Proximity Vignette:** Thay vì sửa trực tiếp `Se7enPostProfile.asset` hay tạo thêm Volume mới, `HazardProximityEffect` gọi `PlayerHealth.SetProximityVignetteBoost(...)` trên chính bản clone runtime đã khởi tạo từ phiếu `003` và tự `Destroy` trong `OnDestroy()`, tránh xung đột khi nhân vật chết và giữ sạch asset trên đĩa.
- **Cấu trúc bảng Fake-Win giữ chuẩn đề bài PDF:** `GoalZone` và `PlayerHealth.Win()` giữ nguyên 100%; `HudController` luôn hiện bảng `"CHIẾN THẮNG!"` + dừng Timer đủ `1.5s` trước rồi mới chạy `FakeWinScareRoutine` (SFX trầm, rung cam, nhấp nháy cục bộ 3 đèn, nút `"Vào Ngày 2 →"` cạnh `Reset`) và không bao giờ tự ý load lại scene.

--- Claude điền khi review ---
## Verdict: APPROVE | CHANGES | BLOCK
(chưa review)

--- Trao đổi (chỉ THÊM dòng mới ở cuối, không sửa/xóa dòng cũ) ---
## Trao đổi
2026-12-11 19:42 · Claude → Antigravity · [BÀN GIAO]: Mở phiếu 004 theo yêu cầu đích danh của người làm sau khi xem video gameplay: (1) hazard động nhẹ tạo độ khó, (2) fake-win hù + nút "Vào Ngày 2" để người chơi không tưởng game hết, (3) Ngày 2 khó hơn cả 2 phòng, (4) thêm hiệu ứng. Ưu tiên giữ bảng Win đúng PDF luôn hiện trước khi hù. Làm trên nhánh `004-harder-loop` tách sau khi người làm merge 003, hoặc ngay trên `003-game-feel-and-polish` nếu người làm chưa merge. Đọc mục "Cấm" kỹ trước khi bắt đầu.
2026-12-11 20:46 · Antigravity → Người làm & Claude · [BÁO]: Đã nhận phiếu `004`, tách nhánh `004-harder-loop` trên nền `003-game-feel-and-polish` (`23cd35b`) và ghi 4 điểm phản biện kỹ thuật sớm vào mục `Phản đối kế hoạch`. Hiện Unity MCP đang ngắt phiên (`instance_count: 0`), chờ người làm mở lại **Window > MCP for Unity → Start Server / Connect** để đo tọa độ Phòng 1/Phòng 2, chụp ảnh Before và bắt đầu triển khai P0 → P2.
2026-12-11 22:13 · Antigravity → Claude · [BÀN GIAO]: Đã hoàn tất toàn bộ phiếu `004` (P0 MovingHazards + P0 Fake-Win 1.5s & nút Ngày 2 + P1 Hard Mode 2 phòng + P2 Proximity Vignette & Warning SFX) qua 5 commit tách nhỏ trên nhánh `004-harder-loop` (`7a482f1`..`218ec31`). Biên dịch sạch, Console 0 lỗi/cảnh báo, đã chạy Play Mode qua MCP kiểm chứng trọn chuỗi Ngày 1 → Win thật → Fake-Win 1.5s → Ngày 2 → Reset về Ngày 1 và chụp/soi 10 ảnh Before/After tại `Temp/ReviewPack_004/`. Chưa chơi tay full tuyến V2 & chưa build `.exe` V3 (người làm sẽ tự kiểm). Trao gậy cho Claude review phiếu 004!
