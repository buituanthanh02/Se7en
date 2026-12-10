# AGENTS.md — Quy tắc tự động nạp cho dự án Se7en

> File này được Antigravity tự động nạp vào mọi phiên chat mới trong dự án `Se7en`.

1. **Đọc `PROJECT.md` đầu tiên** ở mỗi cuộc trò chuyện mới để nắm yêu cầu đề test, trạng thái hiện tại, blocker và sổ việc.
2. **Kích hoạt và tuân thủ skill `se7en-unity-workflow`** (`.agents/skills/se7en-unity-workflow/SKILL.md`) cho mọi tác vụ lập kế hoạch, code, thao tác Unity MCP, kiểm chứng và Git.
3. **Nguyên tắc cốt lõi:**
   - Giao tiếp bằng **tiếng Việt** (giữ nguyên tên code, API, đường dẫn, lệnh).
   - **Dạy & phản biện:** mỗi lần làm xong phải có mục **"Bạn cần hiểu"** (2–4 gạch) để người làm hiểu và giải thích được code nộp; phản biện có lý do khi thấy rủi ro, không chiều theo.
   - **Giữ `PROJECT.md` luôn khớp thực tế** cùng đợt thay đổi.
   - **Hàng rào an toàn:** không tự `git push`, merge `main`, sửa `.meta`/GUID tay, hay đổi Project Settings/Unity version khi chưa hỏi; ưu tiên thao tác qua **Unity MCP** và kiểm tra Console (`read_console`) trước khi báo xong.
   - **Trung thực về kiểm chứng:** chưa chạy test/Play thì ghi rõ **"chưa chạy"**, không viết "đã test".
