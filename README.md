# GIẤC MƠ — Bài Test Unity 3D (Windows)

Dự án Unity 3D (`2022.3.62f2`, Built-in Render Pipeline, Windows x64) xây dựng từ bộ asset gốc `Char9`, `1.fbx` và `2.fbx`.

> **Bối cảnh:** Đang chạy deadline làm bài thì ngủ quên. Người chơi xuất phát từ khu tủ đồ Phòng 1, vượt qua 2 căn phòng và các chướng ngại vật để tìm đường tới cánh cổng sáng ở cuối ống thông gió Phòng 2 và tỉnh dậy kịp giờ nộp bài.

- **Bản build Windows (.exe):** [Tải từ Google Drive](https://drive.google.com/drive/folders/1JqkxEuuZgygG5iIFWPFIuX8_19mF6UAd?usp=sharing)
- **Scene chính:** `Assets/Scenes/SampleScene.unity`

---

## Điều khiển

| Thao tác | Phím / Chuột |
|---|---|
| Di chuyển | `W` `A` `S` `D` |
| Nhảy | `Space` |
| Xoay camera (mặc định) | **Giữ chuột trái** kéo |
| Tương tác (Cửa / Nút bấm) | **Click chuột trái** vào UI icon 3D (hoặc bấm `F`) |
| Đổi chế độ xoay chuột `360° + F` | Phím `Tab` hoặc nút gạt trong **Tạm dừng & Cài đặt (`Esc`)** |
| Chơi lại / Tạm dừng | Nút **Reset** trên HUD / Phím `Esc` |

---

## Những gì có thể mong đợi khi trải nghiệm

### 1. Đầy đủ yêu cầu cốt lõi
- **Map 2 phòng kết nối (`1.fbx` → `2.fbx`):** Xuất phát từ vị trí tủ đồ Phòng 1, leo thùng mở cửa ống thông gió sang Phòng 2, kích hoạt nút bấm mở 3 bậc platform thu gọn và đi tới cuối ống thông gió Phòng 2.
- **Nhân vật & 5 Animation:** `Idle`, `Run`, `Jump`, `Interact`, `Death`.
- **Camera góc nhìn thứ 3:** Bám theo nhân vật kèm chống xuyên tường, hỗ trợ mặc định giữ chuột trái xoay camera + click icon tương tác và tùy chọn chuyển nhanh sang xoay 360°.
- **Bẫy, Vực & Reset:** Chạm bẫy hoặc rơi xuống vực sẽ kích hoạt `Death`; nút `Reset` load lại màn chơi sạch sẽ.

### 2. Trải nghiệm mở rộng
- **Menu & Cài đặt (`Esc`):** Màn hình mở đầu **GIẤC MƠ**, chỉnh âm lượng, độ nhạy chuột và chế độ điều khiển chuột.
- **Màn 2 (Thử thách nâng cao):** Sau khi hoàn thành Màn 1, bấm **"Tiếp tục →"** để bước vào Màn 2 với nhịp bẫy động/xoay, sàn nhấp nhô, không khí hỗn loạn và **tiếng chuông báo thức lớn dần** khi tiến gần cánh cổng sáng.
- **Mạch kể chuyện ngắn & Đồng hồ tính giờ:** Chữ gợi ý dọc tuyến, phân đoạn thức giấc cuối Màn 2 và đồng hồ tính tổng thời gian hoàn thành từng màn (không reset khi chết, chỉ reset khi qua màn hoặc chơi lại từ đầu).

---

## Cách mở trong Unity Editor
1. Mở project bằng **Unity `2022.3.62f2`**.
2. Mở scene `Assets/Scenes/SampleScene.unity` và nhấn **Play**.
