# Unity Pitfalls & Troubleshooting Checklist (Se7en — 3D PC Windows)

> Đọc tham khảo trước khi viết code gameplay, camera, input, UI hoặc debug lỗi Unity.

## 1. Bẫy Unity thường gặp (Checklist trước khi giao)

| Chủ đề | Cần biết | Nên làm |
|---|---|---|
| **GUID và `.meta`** | Asset được tham chiếu bằng GUID trong `.meta`, không phải đường dẫn | Di chuyển/đổi tên trong Unity Editor hoặc qua MCP; không sửa/tạo tay `.meta` |
| **Dữ liệu serialize thắng** | Giá trị khởi tạo trong C# chỉ áp dụng cho thể hiện *mới*; giá trị đã lưu trong scene/prefab ghi đè | Muốn đổi số đang chạy thì đổi ở Prefab/Asset/Scene, không chỉ đổi mặc định trong C# |
| **Đổi tên field** | Đổi tên field serialize làm mất giá trị đã gắn trong Inspector | Thêm `[FormerlySerializedAs("tenCu")]` |
| **Enum** | Lưu dạng số nguyên | Chỉ thêm cuối; không đảo thứ tự hay xóa giữa |
| **Vòng đời** | `Awake` → `OnEnable` → `Start` (thứ tự `Awake` giữa các script không đảm bảo) | Tự khởi tạo/cache `GetComponent` trong `Awake`; đọc object khác trong `Start` |
| **Object đang tắt** | GameObject tắt không chạy `Awake`/`OnEnable` đến khi bật | Không giả định singleton/UI panel đang tắt đã chạy `Awake` |
| **Fake null** | `UnityEngine.Object` đã Destroy trả `== null` nhưng khác null C# | Dùng `!= null`, không dùng `?.`/`??` cho object Unity |
| **Static & Reset scene** | Static sống qua `SceneManager.LoadScene` (nút `Reset`!) | Không giữ trạng thái màn chơi ở `static`; nếu bắt buộc thì reset trong `[RuntimeInitializeOnLoadMethod]` hoặc `OnDestroy` |
| **ScriptableObject lúc Play** | Sửa SO lúc Play **lưu luôn** trong Editor | Không sửa dữ liệu trong SO lúc chạy; sao chép sang biến runtime |
| **Sửa lúc Play** | Sửa object scene trong Play mode sẽ mất khi thoát Play | Luôn thoát Play mode trước khi chỉnh scene |
| **Prefab & Override** | Instance trong scene chỉ lưu override | Sửa gốc trên Prefab, giữ scene sạch |
| **Thời gian (`timeScale`)** | `timeScale = 0` dừng `deltaTime`/`FixedUpdate` nhưng không dừng UI/Input | Chọn `deltaTime` hay `unscaledDeltaTime` có chủ đích; nhớ đặt lại `Time.timeScale = 1f` trước khi `LoadScene` (nút `Reset`) |
| **Camera chuột trái vs UI** | Đề bài dùng **chuột trái** cho cả **Hold xoay camera** lẫn **Click UI icon tương tác / Reset** | Kiểm tra `EventSystem.current != null && EventSystem.current.IsPointerOverGameObject()` khi bắt đầu nhấn chuột trái để không xoay camera khi bấm UI |
| **Di chuyển 3D & Platform** | Nhân vật phải đi WASD, Jump Space, đứng trên platform mở ra ở phòng 2 | Dùng `CharacterController` hoặc `Rigidbody` (freeze rotation X/Z); di chuyển tương đối theo hướng nhìn Camera trên mặt phẳng XZ; đảm bảo platform có Collider sạch |
| **Build Windows** | Code chứa `UnityEditor` không bọc `#if UNITY_EDITOR` sẽ lỗi khi build Windows | Bọc `#if UNITY_EDITOR` hoặc đặt trong thư mục `Editor/`; kiểm tra Scene đã được thêm vào **Build Settings** |
| **Git LFS** | File `.fbx`/`.png` chỉ nặng ~130 bytes là LFS pointer, Unity sẽ không đọc được mesh/texture | Chạy `git lfs install && git lfs pull` từ repo nguồn có object LFS |

## 2. Xử lỗi nhanh

| Triệu chứng | Nguyên nhân & Cách xử lý |
|---|---|
| `NullReferenceException` lúc vừa vào Play | Đọc tham chiếu object khác trong `Awake`/`OnEnable` hoặc chưa gán field trong Inspector |
| `MissingReferenceException` sau khi bấm `Reset` | Event/static còn giữ tham chiếu object của scene cũ → hủy đăng ký trong `OnDisable`/`OnDestroy` |
| "The referenced script (Unknown) is missing" | Đổi tên script sai tên class, mất `.meta`, hoặc đang có lỗi biên dịch |
| Bấm nút `Reset` xong game bị đứng/đơ | Quên reset `Time.timeScale = 1f` hoặc `Cursor.lockState` trước khi `SceneManager.LoadScene` |
| Click UI icon tương tác không ăn | Thiếu `EventSystem`, GraphicRaycaster, hoặc có UI khác bật `Raycast Target` che đè |
| Click UI icon làm camera giật xoay | Chưa chặn input xoay camera khi `EventSystem.current.IsPointerOverGameObject()` |
| Asset `.fbx` / `.png` trắng hoặc không có mesh | File đang là Git LFS pointer (131 bytes) chưa kéo binary thật |
| MCP không kết nối | Mở Unity → **Window > MCP for Unity** → bấm **Start Server** (HTTP `127.0.0.1:8080`) |
