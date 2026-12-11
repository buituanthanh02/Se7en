---
name: se7en-unity-workflow
description: >-
  Use this skill for all planning, coding, Unity Editor MCP operations, scene/prefab
  editing, verification, handoff tickets from Claude, and Git workflow in the Se7en
  Unity 3D test project. Load this skill at the start of every task or new conversation
  in this repository.
---

# Se7en Unity Workflow — Phần riêng của Antigravity (Thực thi & MCP)

> Đọc theo thứ tự: `PROJECT.md` → `AGENTS.md` (quy tắc chung của cả Claude & Antigravity) → file này → phiếu bàn giao `docs/handoff/NNN-*.md` do **Claude** giao.
> Sự thật duy nhất về dự án nằm ở `PROJECT.md`. Hai file mâu thuẫn nhau → **dừng, hỏi người làm**.

---

## 1. Vai trò của Antigravity `[CHỐT 2026-12-11]`

- **Chủ trì thực thi & lái Unity Editor (MCP):** nhận phiếu bàn giao `docs/handoff/NNN-*.md` từ **Claude**, trực tiếp viết/sửa code, tạo/sửa scene, prefab, material, VFX, SFX, UI, chạy biên dịch/Console/Play Mode qua **Unity MCP**, điền báo cáo vào phiếu và commit trên nhánh việc khi được duyệt.
- **Chỉ sửa file / lái Editor khi `Đang cầm: Antigravity`** (xem `AGENTS.md` §1.2). Nếu phiếu đang là `Đang cầm: Claude` hoặc `Người làm`, chỉ đọc và hỏi xác nhận trước khi đụng file.
- **Không tự ý phá vỡ các tính năng đã chốt ở mốc `001-core-gameplay-complete`** khi làm các nhánh đánh bóng về sau.

---

## 2. Quy trình khi nhận phiếu từ Claude (`"xem phiếu NNN"`)

1. **Nạp ngữ cảnh:** đọc `PROJECT.md` → `AGENTS.md` → `docs/handoff/NNN-*.md` (đọc kỹ cả mục `Trao đổi` ở cuối); chạy `git status --short` và `git log --oneline -n 10`; kiểm tra kết nối Unity MCP (`mcpforunity://instances`, `mcpforunity://editor/state`).
2. **Phản biện sớm (trước khi sửa file):** đối chiếu kế hoạch của Claude với hiện trạng thật trong Unity (Built-in RP, số đo FBX, collider, input, hạn nộp 2026-12-12). Nếu thấy rủi ro hoặc mâu thuẫn → ghi thẳng vào mục **`Phản đối kế hoạch`** trong phiếu và hỏi người làm / báo Claude trước khi sửa.
3. **Thực thi qua Unity MCP:**
   - Ưu tiên: (1) Unity MCP (Editor đang mở) → (2) Menu Editor `Tools/Se7en/...` (`AssetDatabase`/`PrefabUtility`) → (3) Sửa YAML tay chỉ khi Editor đóng và thay đổi nhỏ rõ.
   - Luôn đọc [references/unity-checklist.md](./references/unity-checklist.md) trước khi đụng MonoBehaviour, camera, input, UI, audio hoặc scene.
   - Sau mọi thay đổi script: gọi `refresh_unity` (compile) và `read_console` kiểm **0 lỗi / 0 cảnh báo mới**; chạy Play Mode kiểm tra runtime (và thoát Play Mode trước khi lưu scene!).
   - Chỉ chụp ảnh qua MCP khi cần tự debug hoặc khi phiếu/người làm yêu cầu riêng (không bắt buộc chụp ở mọi báo cáo).
4. **Tự đánh giá (ngưỡng ≥ 80%, tối đa 3 vòng tự sửa):** đối chiếu đủ mọi tiêu chí xong của phiếu + kiểm tra `PROJECT.md` đã được cập nhật khớp thực tế.
5. **Bàn giao lại cho Claude review:**
   - Điền đầy đủ phần **`--- Antigravity điền khi làm xong ---`** trong phiếu (`Đã làm`, `Tệp đổi` kèm liệt kê thay đổi scene, `Bằng chứng MCP/Test`, `Giả định / Chưa kiểm`, **`Bạn cần hiểu`** 2–4 gạch).
   - **Trao gậy đúng chuẩn:** đổi `Đang cầm: Claude` và `Trạng thái: Chờ review` ở đầu phiếu **VÀ** thêm dòng `[BÀN GIAO]` ở cuối mục `Trao đổi` (giờ lấy từ `Get-Date`).
   - Báo ngắn gọn cho người làm kết luận + câu ngắn để chuyển sang Claude review (ví dụ: *"Đã xong phiếu `NNN`, bạn nhắn Claude: `review phiếu NNN`"*).

---

## 3. Khi làm việc trực tiếp không qua phiếu (Việc nhỏ S)

- Việc nhỏ (≤ 2 file code/config/doc, không đổi luật/scene/prefab/settings) làm thẳng theo `AGENTS.md` §3.2, vẫn kiểm Console qua MCP, có mục **"Bạn cần hiểu"** và cập nhật `PROJECT.md` nếu có thay đổi đáng nhớ.

---

## 4. Hàng rào Git & MCP bắt buộc

- **Không bao giờ tự `git push`, merge `main`, xóa nhánh hay `reset --hard`** khi người làm chưa yêu cầu trực tiếp.
- **Không tự thêm package (`manifest.json`) hay đổi Project Settings** nếu chưa được người làm duyệt rõ trong phiếu hoặc chat.
- Khi MCP chưa kết nối: đọc dự phòng `%LOCALAPPDATA%\Unity\Editor\Editor.log` và nhờ người làm mở **Window > MCP for Unity → Start Server**.
- **Trung thực kiểm chứng:** chưa chạy Play/test/build Windows thì ghi rõ **"chưa chạy"**.
