# PROJECT.md — Bài Test Unity (Se7en Game Studio)

> **Nguồn sự thật duy nhất của dự án.** Mọi chat mới đọc file này đầu tiên (trước khi sửa bất kỳ file nào).
> Thay đổi nào làm một câu trong file này sai thì phải cập nhật **cùng đợt thay đổi**.
> Nhãn: `[CHỐT]` đã xác nhận từ đề bài hoặc người làm · `[FILE]` đã kiểm trực tiếp từ repo · `[ĐỀ XUẤT]` · `[CẦN CHỐT]` · `[CHƯA KIỂM CHỨNG]`.

---

## 1. Thông tin chung `[CHỐT — từ đề test]`

- **Đơn vị ra đề:** Se7en Game Studio (`hcns@se7engamestudio.com`)
- **Thời gian thực hiện:** 3 ngày kể từ ngày nhận đề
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
- [ ] Tạo map gồm 2 phòng `1.fbx` và `2.fbx` kết nối với nhau.
- [ ] Nhiệm vụ của nhân vật: xuất phát từ **vị trí tủ đồ phòng `1.fbx`**, vượt qua map đến **cuối ống thông gió phòng `2.fbx`**.

### 5.2. Nhân vật `Char9` & Di chuyển
- [ ] Tạo nhân vật `Char9` có thể di chuyển tự do trong map bằng các phím **`WASD`**.
- [ ] Nhân vật có thể **Jump** bằng phím **`Space`**.
- [ ] Chạy đầy đủ animation theo hành động: **`Run`**, **`Idle`**, **`Jump`**, **`Interact`**, **`Death`**.

### 5.3. Camera (Góc nhìn thứ 3)
- [ ] **Free Camera** luôn follow theo nhân vật theo góc nhìn thứ 3.
- [ ] **Hold và di chuyển chuột trái** để xoay (rotate) camera.

### 5.4. Hệ thống Tương tác (Cửa & Nút bấm)
- [ ] Khi nhân vật đứng cạnh các vật thể có thể tương tác (**Cửa**, **Nút bấm**) → xuất hiện **UI icon tương tác**.
- [ ] **Bấm chuột trái vào UI icon** để tương tác với vật thể đó (nhân vật chạy animation `Interact`).
- [ ] Tại các **ống thông gió** có các **cửa ở trạng thái đóng**: `Char9` phải di chuyển đến sát cửa để tương tác mở cửa.
- [ ] Tại phòng `2.fbx`, có các **bậc platform được thu gọn**: `Char9` phải di chuyển đến sát **nút bấm** để tương tác mở các bậc platform ra.
- [ ] Qua các platform đã mở ra đó, `Char9` có thể vượt qua phòng `2.fbx`.

### 5.5. Bẫy, Death & Reset
- [ ] `Char9` sẽ **`Death`** khi chạm vào **bẫy** hoặc **rơi xuống vực** ở phòng `2.fbx`.
- [ ] Tạo button **`Reset`**: khi click button **`Reset`** sẽ **load lại scene**.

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
