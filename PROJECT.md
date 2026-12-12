# PROJECT.md — Bài Test Unity (Se7en Game Studio)

> **Nguồn sự thật duy nhất của dự án.** Mọi chat mới (cả **Claude** và **Antigravity**) đọc file này đầu tiên trước khi sửa bất kỳ file nào.
> **Quy chế phối hợp `[CHỐT 2026-12-11]`:** **Claude** (`CLAUDE.md`) làm Lead lập kế hoạch, định hướng visual/feeling, mở phiếu `docs/handoff/NNN-*.md` giao vấn đề và review gác cổng; **Antigravity** (`.agents/skills/se7en-unity-workflow/SKILL.md`) trực tiếp thực thi code/scene/prefab/VFX/SFX/UI qua **Unity MCP** và commit trên nhánh việc. Luật chung nằm ở `AGENTS.md`.
> Thay đổi nào làm một câu trong file này sai thì phải cập nhật **cùng đợt thay đổi**.
> Nhãn: `[CHỐT]` đã xác nhận từ đề bài hoặc người làm · `[FILE]` đã kiểm trực tiếp từ repo · `[ĐỀ XUẤT]` · `[CẦN CHỐT]` · `[CHƯA KIỂM CHỨNG]`.

---

## 1. Thông tin chung `[CHỐT — từ đề test]`

- **Đơn vị ra đề:** Se7en Game Studio (`hcns@se7engamestudio.com`)
- **Thời gian thực hiện:** 3 ngày — **HẠN NỘP: NGÀY MAI (2026-12-12)** `[CHỐT — nhớ nhắc trước khi nộp: kiểm tra chế độ xoay chuột, build Windows & push Git]`
- **Repo đề gốc:** `https://github.com/marche1115/unitybasetest.git` (nhánh `master`)
- **Repo cá nhân nộp bài:** `https://github.com/buituanthanh02/Se7en.git` (nhánh `main`) `[FILE]`
- **Đầu ra bắt buộc:**
  1. Link Git cá nhân chứa toàn bộ project sau khi hoàn thành
  2. Bản build **Windows** (`StandaloneWindows64`)

---

## 2. Việc chặn ngay (Blocker) `[FILE]`

- ~~[CHẶN] 6 file trong `Assets/GraphicAssets/` là Git LFS pointer~~ → **Đã xử lý xong (2026-12-11):** đã kéo toàn bộ 6 file binary thật (5.08 MiB) từ `https://github.com/marche1115/unitybasetest.git` (nhánh `main`), chép vào `Assets/GraphicAssets/` và `refresh_unity` qua MCP thành công — Console không lỗi (chỉ có 8 cảnh báo geometry nhẹ ở mesh `Table 2 .001/.002` trong `2.fbx`).

---

## 3. Thông tin kỹ thuật `[FILE]`

### 3.1. Môi trường & cấu hình dự án
- **Unity Editor:** `2022.3.62f2` (`ProjectSettings/ProjectVersion.txt`)
- **Build Target:** `StandaloneWindows64` (Windows PC)
- **Render Pipeline:** Built-in Render Pipeline (`m_CustomRenderPipeline: {fileID: 0}` trong `ProjectSettings/GraphicsSettings.asset`)
- **Input System:** Legacy Input Manager (`activeInputHandler: 0` trong `ProjectSettings/ProjectSettings.asset`)
- **Product Name hiện tại:** `unitybasetest` (`ProjectSettings/ProjectSettings.asset`)
- **Packages chính (`Packages/manifest.json`):**
  - `com.coplaydev.unity-mcp` (Git URL `#main`) — **Unity MCP** đã kết nối HTTP cục bộ tại `http://127.0.0.1:8080/mcp` `[CHỐT]`
  - `com.unity.postprocessing` `3.4.0` — Bloom + ACES Color Grading + Vignette cho Built-in RP `[CHỐT 2026-12-11]`
  - `com.unity.textmeshpro` `3.0.7`
  - `com.unity.ugui` `1.0.0`
  - `com.unity.timeline` `1.7.7`
  - `com.unity.visualscripting` `1.9.4`
- **Scene hiện có:** `Assets/Scenes/SampleScene.unity` (hiện chỉ có `Main Camera` và `Directional Light`).

---

## 4. Danh sách Graphic Assets (theo đề bài)

| Asset | Đường dẫn trong repo `[FILE]` | Trạng thái |
|---|---|---|
| Nhân vật Char9 | `Assets/GraphicAssets/Char9.fbx` | Đã import thật (`260,508` B — ~254 KB) |
| Texture Char9 | `Assets/GraphicAssets/Char9_Base_color.png` | Đã import thật (`301,804` B — ~295 KB) |
| Phòng 1 | `Assets/GraphicAssets/MapSchool/1.fbx` | Đã import thật (`469,436` B — ~458 KB) |
| Phòng 2 | `Assets/GraphicAssets/MapSchool/2.fbx` | Đã import thật (`273,692` B — ~267 KB) |
| Texture map chính | `Assets/GraphicAssets/MapSchool/Texture/Base&Light.png` | Đã import thật (`101,328` B — ~99 KB) |
| Texture bảng lớp | `Assets/GraphicAssets/MapSchool/Texture/school_board_dif.png` | Đã import thật (`3,916,740` B — ~3.74 MB) |

---

## 5. Yêu cầu chức năng `[CHỐT — từ đề test]`

### 5.1. Map & Mục tiêu màn chơi
- [x] Tạo map gồm 2 phòng `1.fbx` và `2.fbx` kết nối với nhau (`SampleScene.unity`, đã bật `addCollider = true`).
- [x] Nhiệm vụ của nhân vật: xuất phát từ **vị trí tủ đồ phòng `1.fbx`**, vượt qua map đến **cuối ống thông gió phòng `2.fbx`** (`Gameplay/Room2_VentGoal` -> `GoalZone`).

### 5.2. Nhân vật `Char9` & Di chuyển
- [x] Tạo nhân vật `Char9` (`Player_Char9.prefab`) có thể di chuyển tự do trong map bằng các phím **`WASD`**.
- [x] Nhân vật có thể **Jump** bằng phím **`Space`** (có coyote time, cấu hình trong `DefaultPlayerConfig.asset`).
- [x] Chạy đầy đủ animation theo hành động: **`Run`**, **`Idle`**, **`Jump`**, **`Interact`**, **`Death`** (đã cấu hình 5 clip Mixamo Humanoid + Loop/Bake Into Pose và gắn đủ 5/5 vào `Char9Animator.controller`).

### 5.3. Camera (Góc nhìn thứ 3)
- [x] **Free Camera** (`ThirdPersonFreeCamera.cs`) luôn follow theo nhân vật theo góc nhìn thứ 3 (có chống xuyên tường, rung màn hình & lùi nhẹ ~10% ở Phòng 2 qua `CameraConfig`).
- [x] **Mặc định đúng đề PDF (`[003]`):** Giữ chuột trái kéo để xoay cam; nhả chuột con trỏ tự do để bấm World-Space UI icon / Pause / Reset. Hỗ trợ bấm phím **`Tab`** (hoặc công tắc trong Pause Panel) để đổi sang chế độ phụ **khóa chuột xoay 360° + `F`**.

### 5.4. Hệ thống Tương tác (Cửa & Nút bấm)
- [x] Khi nhân vật đứng cạnh các vật thể có thể tương tác (**Cửa**, **Nút bấm**) → hiện **World-Space ProximityPrompt** (`WorldInteractPrompt.cs`) nổi trực tiếp 3D trên vật thể kèm ô phím `[F]`, hiệu ứng bung nảy & âm thanh pop nhẹ kiểu Roblox.
- [x] Hỗ trợ cả **bấm phím `F`** lẫn **bấm chuột trái vào World-Space UI icon** để tương tác ngay lập tức (0ms delay âm thanh, khóa di chuyển trong `0.85s` đến khi animation `Interact` 3.0x xong).
- [x] Tại các **ống thông gió** có các **cửa ở trạng thái đóng** (`Room1/Cube_004`, `Room1/Cube_004_1.001`, `Room2/Cube_8.058`, `Room2/Cube_8.059` → `VentDoor.cs` trượt thẳng lên World `+Y` + bụi đất cát rơi + rung cam + SFX).
- [x] Tại phòng `2.fbx`, có **3 bậc platform được thu gọn** (`Cube_8.062..064` → `RetractablePlatform.cs`): `Char9` di chuyển đến sát **nút bấm** (`Cube_8.060` → `PlatformButton.cs`) để tương tác mở ra.
- [x] Qua các platform đã mở ra đó, `Char9` vượt qua phòng `2.fbx`, mở cửa cuối `Cube_8.059` bước lên **Bục & Cổng ánh sáng Chiến thắng (`FinishGate_Visual` + `Room2_VentGoal`)**.

### 5.5. Bẫy, Death & Reset
- [x] `Char9` sẽ **`Death`** khi chạm vào **bẫy** (`Trap_TeaTable`, `Trap_Table2`) hoặc **rơi xuống vực** (`Room2_FallPit`) ở phòng `2.fbx` (`HazardZone.cs` + `PlayerHealth.cs`).
- [x] Tạo button **`Reset`** (`HUD_Canvas/ResetButton` → `HudController.cs`): click sẽ reset `Time.timeScale = 1f` và load lại scene.

---

## 6. Quyết định đã chốt & Điểm cần kiểm `[CHỐT]` / `[CẦN CHỐT]`

1. **Xung đột chuột trái (Camera vs UI icon):** Khi bấm chuột trái vào UI icon tương tác hoặc nút `Reset`, camera **không được xoay** (`EventSystem.current.IsPointerOverGameObject()`). `[ĐỀ XUẤT]`
2. **Hành vi khi `Death` `[CHỐT]`:** Khóa di chuyển/nhảy/tương tác, phát animation `Death`, hiện thông báo thua và cho bấm nút `Reset` để load lại scene.
3. **Hành vi khi hoàn thành nhiệm vụ (tới cuối ống thông gió phòng 2) `[CHỐT]`:** Hiện panel thông báo hoàn thành nhiệm vụ + nút `Reset`.
4. **Cấu trúc mesh & animation bên trong `1.fbx`, `2.fbx`, `Char9.fbx` `[FILE — đã soi 2026-12-11]`:**
   - **`Char9.fbx`:** **KHÔNG có sẵn animation clip (`AnimStacks: []`)**. Có bộ xương đầy đủ `metarig.001` (42 node, đủ chuẩn **Humanoid Rig**: `spine`, `upper_arm`, `forearm`, `hand`, `thigh`, `shin`, `foot`, `toe`) + 1 material `Char9`. `[CẦN CHỐT]` Chọn tải clip Humanoid (Mixamo) hay tự tạo 5 `.anim` trên `metarig.001` cho `Run/Idle/Jump/Interact/Death`.
   - **`1.fbx` (38 node):** Có sẵn `Locker.001..004` (tủ đồ xuất phát), `Vent` (ống thông gió), `Board.001`, `Desk`, `chair`, `Bookcase`, `Cardboard`, `clock`, `Cube...`. Chưa thấy mesh riêng tên cửa ống thông gió → sẽ soi trực tiếp trong Scene và dựng prefab cửa vừa khung ống thông gió.
   - **`2.fbx` (47 node):** Có `Locker.005..006`, `Table 2 .001/.002`, `Table Cover.001`, `Tea Table `, `pancil.001` và nhiều khối `Cube_8.007..064`, `Cube_006`, `Cube_384`. Cần đặt vào Scene để xác định vị trí nối với `1.fbx`, vị trí vực, các bậc platform thu gọn, nút bấm và bẫy.

---

## 7. Cấu trúc thư mục & Quy ước code `[ĐỀ XUẤT]`

Giữ gọn, sạch, dễ đọc và dễ giải thích khi phỏng vấn/nộp bài:

```text
Assets/
├── GraphicAssets/              # Asset gốc từ đề bài (không sửa đè file gốc)
├── Scenes/
│   └── SampleScene.unity       # Hoặc MainScene.unity (đảm bảo đã thêm vào Build Settings)
└── _Project/
    ├── Config/                 # ScriptableObject chứa số cảm giác (PlayerConfig, CameraConfig...)
    ├── Prefabs/                # Player, Interactables (Door, Button, Platform), Trap, UI
    ├── Animations/             # AnimatorController cho Char9 (và Door/Platform nếu cần)
    ├── Materials/              # Material gắn texture chuẩn từ GraphicAssets
    └── Scripts/
        ├── Player/             # PlayerMovement, PlayerAnimation, PlayerHealth
        ├── Camera/             # ThirdPersonFreeCamera
        ├── Interaction/        # IInteractable, PlayerInteractor, VentDoor, PlatformButton, RetractablePlatform
        ├── Hazards/            # TrapHazard, FallZone, GoalZone
        └── UI/                 # InteractPromptUI, HudController (Reset button, Win/Lose panel)
```

**Quy ước kỹ thuật:**
- Số cảm giác (tốc độ chạy, lực nhảy, độ nhạy xoay chuột, khoảng cách camera, bán kính tương tác, tốc độ mở cửa/platform) đặt trong **ScriptableObject config** hoặc `[SerializeField]` rõ ràng có `[Tooltip]`, không nhúng số cứng rải rác trong code.
- Một class một file, tên file = tên class, comment tiếng Việt ngắn giải thích **"vì sao"**.
- Dùng `CharacterController` (hoặc `Rigidbody` có kiểm soát ground check) cho `Char9` để di chuyển mượt, không kẹt mép platform và không xoay lật khi va chạm. `[ĐỀ XUẤT]`

---

## 8. Lộ trình 3 ngày `[ĐỀ XUẤT]`

- **Ngày 1:** Kéo LFS thật → kiểm tra `Char9.fbx`, `1.fbx`, `2.fbx` → dựng map nối 2 phòng + collider + material → làm `Char9` di chuyển `WASD` + `Space` + `ThirdPersonFreeCamera` + Animator (`Idle/Run/Jump`).
- **Ngày 2:** Hệ thống tương tác (`IInteractable`, UI icon bấm chuột trái, animation `Interact`) → Cửa ống thông gió → Nút bấm + Platform thu gọn/mở ra phòng 2 → Bẫy + Vực (`Death`) + Nút `Reset` + Vùng đích cuối ống thông gió phòng 2.
- **Ngày 3:** Playtest toàn tuyến từ tủ đồ phòng 1 đến cuối ống thông gió phòng 2 → sửa lỗi mép nhảy/camera/va chạm/UI → build bản **Windows** chạy thử ngoài Editor → dọn repo & push Git cá nhân.

**Thứ tự ưu tiên nếu thiếu thời gian:**
1. Bắt buộc hoàn chỉnh 100% toàn bộ yêu cầu §5 + build Windows chạy mượt không lỗi Console.
2. Cắt giảm trước các phần trang trí phụ (hiệu ứng hạt, âm thanh phụ, menu mở đầu cầu kỳ) nếu chưa xong phần lõi.

---

## 9. Sổ việc (theo thứ tự mở)

| Mã | Việc | Nhánh | Trạng thái | Bậc kiểm | Ghi chú |
|---|---|---|---|---|---|
| 000 | Setup Unity MCP, `PROJECT.md`, skill & kéo 6 asset thật (LFS) | `main` | Xong | V2 | Nền móng sạch, Console 0 lỗi |
| 001 | Toàn bộ phần cơ bản (Map 2 phòng, `Char9` + 5 Anim, Camera 360°/Hold, World-Space `[F]`, 4 Cửa, Nút + 3 Platform, Bẫy/Vực, Reset, 9 SFX, 4 VFX, Pause HUD) | `001-core-gameplay-complete` | Xong | V2 | Chốt mốc cơ bản trước khi đánh bóng visual |
| 002 | Nâng cấp Visual, Ánh sáng, Post-Processing, Môi trường & Game Feel | `002-visual-polish` | Xong | V2+V3 | Claude `APPROVE`; đã sửa alpha biển FINISH `1.0`, Console 0 lỗi, đã commit mốc xanh `[002]` trên `002-visual-polish` (`f231f0f`) |
| 003 | Đợt đánh bóng cuối: P0 chuột Hold-LMB đúng PDF + Skybox FINISH; P1 Finish Vista (dời cụm cổng ra xa vent + bục 5.4×5.4 m) + đèn ấm `#FFB86B` + Shadow Ring + Death Feedback (vignette/desat/slow-mo/flash đỏ); P2 Fade 0.4s + Objective Tracker + Speedrun Timer `00:00.0` + lùi cam P2 1.10x | `003-game-feel-and-polish` | **Chờ người làm chơi thử + build** | V2+V3 | Claude `APPROVE` (17:31, đã soi diff 7 commit + 5 ảnh After + checklist 9 mục, không có `[CHẶN]`, 2 `[NÊN]` nếu còn giờ: fog vista, chữ keycap); người làm chơi full tuyến + test `.exe` rồi merge/push |
| 004 | Harder Loop + V2 Playtest Upgrade: vỏ tường ngoại thất + fix cam xuyên tường; trục xoay 360° + bậc sập + hazard động/nhấp nháy; Main Menu + Pause về Menu; bảng Win Ngày 1 kích hoạt hù tâm lý 3 nhịp từ nút "Tiếp tục →"; Ngày 2 Hỗn Mang Tâm Lý (props bay xoay giật + Dutch-angle/méo màu/ảo thanh) | `004-harder-loop` | **Chờ người làm chơi thử + build** | V2+V3 | Claude `APPROVE` bản 004 gốc (22:29); Claude `APPROVE` bổ sung đợt `[004-V2]` (04:07, soi video 90s + diff `6fd1f41`) với 1 `[CHẶN]` nhỏ: sửa câu Win Ngày 2 "com hòn island" bị lỗi chữ trước khi build; chơi thử + build `.exe` trên nhánh này rồi merge vào `main` |
| 005 | VFX trọn khoảnh khắc (vệt quét rotor, gợn sàn sweeper, bụi crumble, bụi tím Madness, confetti FINISH); overhaul icon/HUD chữ ký Se7en (logo glow Cyan, nút viền màu ngôn ngữ, keycap phẳng); hazard nhịp thứ 3: RisingSpikeRow + Rotor 2 lệch pha 90°; P2 BobbingColumnBlock (31 block Ngày 2) + RollingBeamHazard đẩy trượt | `005-vfx-hazard-polish` | **Chờ người làm chơi thử + build** | V2+V3 | Claude `APPROVE` (05:28, soi diff 7 commit `715a2aa`..`fb7a380` + 6/11 ảnh; `[005-Fix]` moving-platform carry giải đúng bài CharacterController; `[CHẶN]` câu Win đã sạch; 3 `[NÊN]`: lực trượt beam, FPS Ngày 2, màu trên build); nhánh 005 chứa đủ 003+004+005 → build `.exe` + merge một lần vào `main` |
| 006 | Narrative "GIẤC MƠ": ngủ quên giữa deadline → Màn 2 gọi tỉnh dậy + tiếng chuông báo thức lớn dần theo tiến độ tới Cổng sáng; white-out 5 dòng báo thức; đồng hồ cộng dồn theo màn (không reset khi chết); mặc định chuột trái xoay & tương tác + nút gạt Settings | `006-narrative-dream` | **Sẵn sàng V3 (chơi thử + build `.exe`)** | V2+V3 | Đã hoàn tất đợt tinh chỉnh theo chốt trực tiếp của người làm (11:03): đổi tên Menu thành `GIẤC MƠ` (bỏ tên công ty), viết lại toàn bộ lời thoại có ý nghĩa (bỏ `Char9`/khai trường/mũ cao bồi), thêm `Day2AlarmBellProximity` (chuông báo thức procedural lớn dần `0.09 → 0.87` dọc tuyến Màn 2), đồng hồ tích lũy tổng thời gian hoàn thành từng màn (không reset khi chết), khóa mặc định Hold-LMB + Click tương tác (kèm nút gạt trong Pause); Console 0 lỗi/0 cảnh báo. Chờ người làm chơi tay + build Windows `.exe` rồi merge vào `main`. |
