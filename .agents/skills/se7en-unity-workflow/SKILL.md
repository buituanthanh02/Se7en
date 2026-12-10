---
name: se7en-unity-workflow
description: >-
  Use this skill for all planning, coding, Unity Editor MCP operations, scene/prefab
  editing, verification, and Git workflow in the Se7en Unity 3D test project.
  Load this skill at the start of every task or new conversation in this repository.
---

# Se7en Unity Workflow (Antigravity + Unity MCP)

> Sổ tay làm việc cho bài test Unity 3 ngày (Se7en Game Studio), kế thừa quy trình cũ (Squeaky Lane) và tinh gọn cho mô hình **1 AI duy nhất (Antigravity) kết nối Unity qua MCP**.
> Sự thật duy nhất về dự án nằm ở `PROJECT.md`. Hai file mâu thuẫn nhau → **dừng, hỏi người làm**.
> Nhãn: `[CHỐT]` người làm hoặc đề bài đã quyết · `[FILE]` đã đọc từ repo · `[ĐỀ XUẤT]` · `[CẦN CHỐT]` · `[CHƯA KIỂM CHỨNG]`.

---

## 0. Người làm & Giao tiếp `[CHỐT]`

- **Người làm:** Thực tập sinh Unity làm bài test nộp công ty — **người làm phải hiểu và giải thích được toàn bộ code nộp**.
- **Ngôn ngữ:** Nói **tiếng Việt**, giải thích ngắn gọn thuật ngữ khi cần; giữ nguyên tên code, API, đường dẫn, lệnh.
- **Dạy & Phản biện (không chiều theo):**
  - Mỗi báo cáo xong việc phải có mục **"Bạn cần hiểu"** (2–4 gạch ngắn giúp người làm giải thích được cơ chế Unity/code vừa làm).
  - Với đề xuất thiết kế/kiến trúc của người làm, nêu ít nhất **1 rủi ro hoặc phương án thay thế cụ thể** kèm hậu quả (trải nghiệm chơi, hạn 3 ngày, bảo trì). Khi người làm đã quyết rõ (`[CHỐT]`) thì làm theo và cập nhật `PROJECT.md`.
  - Không khen cho có; phản biện theo mức tác động, không bới lặt vặt.

---

## 1. Mở chat mới (Bắt buộc)

Chat mới không nhớ ngữ cảnh cũ. Trước khi đề xuất hay sửa bất kỳ gì:
1. Đọc `PROJECT.md` (không đọc lại nếu chưa đổi trong cùng phiên).
2. Chạy `git status --short` và `git log --oneline -n 10` để biết đang ở nhánh nào và vừa đổi gì.
3. Kiểm tra kết nối **Unity MCP** (`mcpforunity://instances` và `mcpforunity://editor/state` nếu có tool MCP).
4. Nếu người làm chưa nêu rõ việc muốn làm tiếp → hỏi ngắn gọn "đang muốn làm phần nào trong `PROJECT.md`?", không tự đoán.

---

## 2. Quy tắc nền & Hàng rào an toàn

### BẠN PHẢI:
- **Giữ `PROJECT.md` luôn đúng:** thay đổi nào làm thông tin/checklist/sổ việc trong `PROJECT.md` cũ đi thì cập nhật **cùng đợt thay đổi**.
- **Đọc code/scene/prefab hiện có trước khi viết**; tuân theo pattern sẵn có trong repo.
- **Ưu tiên thao tác qua Unity Editor (MCP)** hơn sửa file YAML thô.
- **Giữ `.meta` đi kèm** mọi asset; đổi tên/di chuyển asset trong Unity Editor hoặc qua MCP.
- **Dựng thứ tái sử dụng thành Prefab**; sửa scene tối thiểu và **liệt kê mọi thay đổi scene** (`đường dẫn object · component · field · cũ → mới`).
- **Tách số cảm giác ra Config / `[SerializeField]`** có `[Tooltip]` (+ `[Range]`/`[Min]`), không hard-code rải rác.
- Trước khi báo xong: biên dịch sạch, **Console không lỗi/cảnh báo mới**, chạy đúng bậc kiểm chứng V0–V3, `git status` chỉ chứa file định sửa.

### BẠN KHÔNG ĐƯỢC (phải hỏi trước khi làm):
- `git push`, mở PR, merge vào `main`, xóa nhánh, rebase nhánh dùng chung, `git reset --hard`, `git clean`, force-push.
- Đổi phiên bản Unity (`2022.3.62f2`); thêm/xóa/nâng package trong `manifest.json` (ngoài `com.coplaydev.unity-mcp` đã duyệt).
- Đổi Project Settings (Player, Quality, Graphics, Input, Tags & Layers, Physics, Time, Script Execution Order, Build Profiles) khi chưa trao đổi.
- Sửa tay `guid`/`fileID`, xóa hoặc tự tạo `.meta`, xóa asset/script có thể đang được tham chiếu.
- Đổi tên/đảo thứ tự enum serialize; đổi tên field serialize mà thiếu `[FormerlySerializedAs]`.
- Lưu scene kèm thay đổi ngẫu nhiên (object bị dời tay, dấu vết Play mode).
- Tắt/làm yếu test hoặc `OnValidate` để cho qua lỗi.
- Đụng `.gitignore`, `.gitattributes`; commit `Library/`, `Temp/`, `Logs/`, `UserSettings/`, `Build*/`, `*.csproj`, `*.sln`.
- Thêm asset bên ngoài ngoài bộ `GraphicAssets` của đề bài hoặc thêm thư viện/pattern nặng không cần thiết cho bài test 3 ngày.

---

## 3. Quy trình làm việc

### 3.1. Làm rõ trước khi làm
- Thiếu thông tin ảnh hưởng gameplay, phạm vi, hoặc tiêu chí xong → **hỏi trước** (gộp tối đa ≤ 5 câu, tách rõ **chặn ngay** và **để sau**, kèm khuyến nghị).
- Không hỏi vặt các chi tiết kỹ thuật đảo ngược được — tự chọn hợp lý theo repo và ghi rõ giả định.

### 3.2. Kế hoạch trước việc lớn
- **Việc nhỏ (S):** sửa ≤ 2 file code/config/tài liệu, không đổi luật, không đụng scene/prefab/settings → **làm thẳng**, không cần phiếu hay nhánh riêng.
- **Việc lớn (M/L):** hệ thống mới, đụng ≥ 3 file, đổi luật, hoặc đụng scene/prefab → trình bày kế hoạch ngắn (**phạm vi làm/không làm · các bước · tệp ảnh hưởng · rủi ro · tiêu chí xong & bậc V**) để người làm duyệt (nếu người làm bảo "khỏi plan" thì làm thẳng).
- Với việc lớn cần theo dõi dài qua nhiều phiên chat, ghi phiếu ngắn vào `docs/handoff/NNN-<tên-ngắn>.md` (mục tiêu, phạm vi, tiêu chí xong, đã làm/chưa kiểm, mục "Bạn cần hiểu").

### 3.3. Kiểm chứng theo bậc (V0–V3)
| Bậc | Áp dụng | Bắt buộc có |
|---|---|---|
| **V0** | Tài liệu / quy tắc | Đối chiếu quyết định, định dạng, `git diff --stat` đúng file |
| **V1** | Logic C# thuần | Biên dịch sạch + test/kiểm logic biên |
| **V2** | MonoBehaviour / Prefab / Scene / UI | Biên dịch sạch qua MCP, **Console không lỗi/cảnh báo mới**, chạy Play thử tình huống (gồm cả bấm nút `Reset` / load lại scene) |
| **V3** | Cảm giác / Visual / Bản build Windows | Chụp ảnh Game view qua MCP hoặc người làm chơi thử / test bản build Windows |

- Chưa nối MCP hoặc chưa chạy → ghi thẳng **"chưa chạy"**. Đọc tĩnh không bao giờ được ghi là "đã test".

### 3.4. Tự đánh giá & Xử lý lỗi
- Trước khi giao: đối chiếu **(1) yêu cầu đề bài & người làm** và **(2) quy tắc trong skill này + `PROJECT.md`**.
- Mục tiêu **tự tin ≥ 80%**, tối đa **3 vòng tự sửa**. Nếu vẫn kẹt hoặc gặp **2 lần lỗi biên dịch liên tiếp chưa rõ nguyên nhân** → **dừng lại**, báo rõ đã thử gì, kẹt đâu, đề xuất phương án. Không thử lại y nguyên.
- Khi báo xong: nêu ngắn gọn **đã làm · tệp đổi · mức tự tin · danh sách đã kiểm / chưa kiểm · mục "Bạn cần hiểu" · việc tiếp theo**.
- **Không bắt buộc quay/chụp ảnh (`[CHỐT]`):** chỉ chụp ảnh qua MCP khi cần tự debug hoặc khi người làm yêu cầu riêng.

---

## 4. Làm việc với Unity Editor & MCP

- **Thứ tự ưu tiên sửa scene/prefab/asset:**
  1. Qua **Unity MCP** (Editor đang mở).
  2. Viết menu Editor (`Tools/...`) dùng `AssetDatabase`/`PrefabUtility` khi cần tạo/sửa hàng loạt.
  3. Sửa YAML tay **chỉ khi** không có Editor nối, thay đổi nhỏ rõ ràng, `git status` sạch, và **Editor không mở file đó**.
- Sau khi tạo/sửa C# script: gọi `refresh_unity` / kiểm tra biên dịch và `read_console` qua MCP trước khi gắn component hoặc báo xong.
- Khi MCP mất kết nối: đọc dự phòng `%LOCALAPPDATA%\Unity\Editor\Editor.log` (chỉ đọc) và báo người làm bấm **Start Server** ở **Window > MCP for Unity**.
- Trước khi viết MonoBehaviour, camera, input, UI, hoặc xử lý lỗi Unity, đọc bảng checklist chi tiết tại [references/unity-checklist.md](./references/unity-checklist.md).

---

## 5. Git gọn cho bài test 3 ngày

- **Việc nhỏ:** sửa thẳng trên nhánh hiện tại, đưa nội dung commit gọn (`[nhỏ] ...`) hoặc commit khi người làm duyệt.
- **Việc lớn:** ưu tiên tách nhánh `NNN-<mô-tả-ngắn>` từ `main` (chỉ khi `git status` sạch) để dễ quay lui nếu hỏng scene/prefab. Nếu người làm muốn làm thẳng trên `main` cho nhanh vì bài test 3 ngày thì tôn trọng quyết định đó.
- **Không bao giờ tự `git push`, merge `main`, hay xóa nhánh** khi người làm chưa yêu cầu trực tiếp.
- Cập nhật **Sổ việc** ở `PROJECT.md` §9 khi mở và khi xong việc lớn.
