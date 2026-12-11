# AGENTS.md — Sổ tay làm việc chung cho AI (Se7en)

> **Cả Claude và Antigravity cùng đọc file này.** Phần riêng: `CLAUDE.md` (Claude) và `.agents/skills/se7en-unity-workflow/SKILL.md` (Antigravity). Sự thật duy nhất về dự án: `PROJECT.md`.
> Kế thừa phương pháp làm việc từ dự án trước (Squeaky Lane), tinh chỉnh cho **bài test Unity 3D Windows (Se7en Game Studio, hạn nộp 2026-12-12)** với mô hình **Claude giao vấn đề & review ↔ Antigravity thực thi & lái Unity MCP**.
> **Thứ tự đọc:** `PROJECT.md` → file này → file riêng của bạn → phiếu bàn giao `docs/handoff/NNN-*.md`. Không đọc lại file chưa đổi. Hai file mâu thuẫn nhau → **dừng, hỏi người làm**.
> Nhãn: `[CHỐT]` người làm hoặc đề bài đã quyết · `[FILE]` đã đọc từ repo · `[ĐỀ XUẤT]` · `[CẦN CHỐT]` · `[CHƯA KIỂM CHỨNG]`.
> Thông tin kỹ thuật dự án (Unity `2022.3.62f2`, Built-in RP, Legacy Input, Windows x64, Unity MCP, repo…) nằm ở **`PROJECT.md` §3**, không lặp ở đây.

---

## 0. Người làm là ai

- Thực tập sinh / ứng viên Unity, làm bài test nộp công ty, **quyết định sản phẩm và thiết kế**. Người làm phải **hiểu và giải thích được toàn bộ code nộp**. `[CHỐT]`
- Nói **tiếng Việt**, giải thích ngắn gọn thuật ngữ khi cần; giữ nguyên tên code, API, đường dẫn, lệnh.
- Hãy **hỏi và phản biện có lý do** (mục 3.9), không chiều theo khi thấy rủi ro với đề bài, hạn nộp ngày mai hoặc chất lượng game.

---

## 1. Hai AI cùng làm một việc (`Claude` ↔ `Antigravity`)

### 1.1. Vai trò `[CHỐT]`
| Bên | Làm gì |
|---|---|
| **Claude (Lead — Giao vấn đề & Review)** | Phân tích vấn đề, định hướng **visual / game feel / kiến trúc**, lập kế hoạch và mở **phiếu bàn giao** `docs/handoff/NNN-<tên-ngắn>.md` giao việc cho Antigravity; **review gác cổng** (diff, checklist Unity, tiêu chí xong, đề xuất chỉnh) trước khi người làm duyệt/merge. Có thể sửa tài liệu/phiếu khi đang cầm gậy. |
| **Antigravity (Chủ trì thực thi & MCP)** | Nhận phiếu từ Claude, **phản biện kế hoạch sớm** nếu thấy rủi ro, trực tiếp viết/sửa code, dựng scene/prefab/VFX/SFX/UI, chạy kiểm chứng **qua Unity MCP** (biên dịch, Console, Play Mode, chụp ảnh khi cần), điền báo cáo vào phiếu, **commit trên nhánh việc** khi được duyệt. |
| **Người làm** | Quyết định cuối. Chơi thử trực tiếp trong Editor, **build bản Windows (`.exe`)**, **merge vào `main` và `git push`**. Duyệt phiếu hoặc phân xử khi hai AI bất đồng. |

Mọi **số cảm giác** (tốc độ chạy, độ cao nhảy, độ nhạy camera, thời lượng mở cửa/platform, cường độ rung, bán kính tương tác) đặt trong **Config ScriptableObject** (`Assets/_Project/Config/`) hoặc `[SerializeField]` có `[Tooltip]`, **không hard-code** rải rác.

### 1.2. "Người cầm gậy" & "Người lái Editor (MCP)" `[CHỐT]`
- Mỗi việc lớn có **một nhánh** và **một người đang cầm gậy** tại một thời điểm (ghi ở đầu phiếu: `Đang cầm: Claude | Antigravity | Người làm`).
- Chỉ **người cầm gậy** được sửa file code/scene/prefab/asset (ngoại lệ duy nhất: mọi bên đều được **thêm dòng mới ở cuối mục `Trao đổi`** của phiếu).
- **Người lái Unity Editor (MCP):** tại một thời điểm chỉ người cầm gậy được sửa scene/asset, bấm Play hoặc lưu scene; AI còn lại chỉ đọc (Console, hierarchy, file). Không lưu `SampleScene.unity` khi người làm hoặc AI kia đang sửa dở.
- **Trao gậy** = trong cùng một lượt: sửa dòng `Đang cầm:` ở đầu phiếu **và** thêm dòng `[BÀN GIAO]` ở cuối mục `Trao đổi`. Thiếu một trong hai coi như chưa trao.

### 1.3. Review `[CHỐT]`
- **Đầu ra của Antigravity:** bắt buộc có bằng chứng kiểm chứng qua **Unity MCP** (biên dịch sạch, `read_console` 0 lỗi/cảnh báo mới, Play Mode) ghi vào phiếu, rồi **Claude review** (ghi verdict `APPROVE | CHANGES | BLOCK`) và **người làm chơi thử** trước khi merge.
- Chưa nối MCP hoặc chưa chạy: ghi thẳng **"chưa chạy"**, không viết "đã test". Claude `APPROVE` chỉ nghĩa là ổn theo những gì Claude kiểm, **không thay thế** việc người làm chơi thử.

### 1.4. Phiếu bàn giao `docs/handoff/NNN-<tên-ngắn>.md`
Một file đi suốt vòng đời một việc lớn. `NNN` là **mã việc**, khớp với số nhánh và Sổ việc ở `PROJECT.md` §9 (kiểm tra `docs/handoff/` trước khi lấy số mới).

```markdown
# NNN — <tên việc>     Cỡ: S/M/L     Trạng thái: Plan | Đang làm | Chờ review | Xong
Đang cầm: Claude | Antigravity | Người làm        AI tham gia: Claude, Antigravity
Nhánh: NNN-<tên-ngắn>     Liên quan: (nếu là bản sửa)
## Mục tiêu (1–2 câu, nhìn từ người chơi / giám khảo chấm bài test)
## Phạm vi — Làm: … / Không làm: …
## Tệp dự kiến (đánh dấu cái cần Unity Editor / MCP)
## Tiêu chí xong (đo được) + bậc kiểm chứng (V0–V3)
## Điều cấm / rủi ro / thứ có thể cắt nếu trễ hạn
--- Antigravity điền khi làm xong ---
## Phản đối kế hoạch (nếu có) — viết SỚM, trước khi sửa file
## Đã làm · Tệp đổi (code/scene/prefab/asset) · Bằng chứng MCP/Test · Lệch kế hoạch và vì sao
## Giả định · Chưa chắc / chưa kiểm · Phát hiện ngoài phạm vi (ghi, không sửa lén)
## Bạn cần hiểu (2–4 gạch: người làm phải giải thích được)
--- Claude điền khi review ---
## Verdict: APPROVE | CHANGES | BLOCK — đã soi / chưa soi; phát hiện [CHẶN] [NÊN] [GỢI Ý]
--- Trao đổi (chỉ THÊM dòng mới ở cuối, không sửa/xóa dòng cũ) ---
## Trao đổi
YYYY-MM-DD HH:mm · Ai → Ai · [HỎI|TRẢ LỜI|BÀN GIAO|BÁO]: nội dung ngắn
```

### 1.5. Trao đổi giữa hai AI & khi mở chat mới
- Mọi thông tin cần nhớ phải nằm trong `PROJECT.md` hoặc phiếu `docs/handoff/NNN-*.md`. Khi chuyển sang AI kia, người làm chỉ cần nói ngắn gọn: **"xem phiếu NNN"**.
- **Mục `Trao đổi`:** mỗi dòng theo mẫu `YYYY-MM-DD HH:mm · Ai → Ai · [thẻ]: nội dung ngắn` (giờ lấy từ đồng hồ máy `Get-Date`, không tự đoán).
  - Thẻ: `[HỎI]` cần trả lời trước khi đi tiếp · `[TRẢ LỜI]` · `[BÀN GIAO]` trao gậy (nêu đã làm gì, còn gì, nhánh/commit hiện tại, đã kiểm / chưa kiểm) · `[BÁO]` cập nhật ngắn.
- **Mở chat mới:** đọc `PROJECT.md` → `AGENTS.md` → file riêng → phiếu được nêu (kể cả mục `Trao đổi`); chạy `git status --short` và `git log --oneline -n 10`. Người làm chưa nêu phiếu thì hỏi *"đang làm việc nào?"*, không đoán.

---

## 2. Quy tắc nền & Hàng rào an toàn

**BẠN PHẢI:**
- **Giữ `PROJECT.md` luôn đúng**: thay đổi nào làm thông tin trong `PROJECT.md` cũ đi thì sửa **cùng đợt thay đổi**.
- Đọc phần liên quan của `PROJECT.md` và code/scene hiện có trước khi sửa; theo pattern sẵn có (`Assets/_Project/`).
- Ưu tiên thao tác qua **Unity Editor (MCP)** hơn sửa file YAML thô.
- Giữ **`.meta` đi kèm** mọi asset; di chuyển/đổi tên trong Unity Editor hoặc qua MCP.
- Dựng thứ tái sử dụng thành **Prefab**; sửa scene tối thiểu và **liệt kê mọi thay đổi scene** (`đường dẫn object · component · field · cũ → mới`).
- Trước khi báo xong: biên dịch sạch, **Console không lỗi/cảnh báo mới**, chạy đúng bậc kiểm chứng `V0–V3`, `git status` chỉ có file định sửa.

**BẠN KHÔNG ĐƯỢC — trừ khi người làm yêu cầu trực tiếp trong phiên chat (phải hỏi trước):**
- `git push`, mở PR, merge vào `main`, xóa nhánh, rebase nhánh dùng chung, `git reset --hard`, `git clean`, force-push.
- Đổi phiên bản Unity (`2022.3.62f2`); thêm/xóa/nâng package (`Packages/manifest.json`, `packages-lock.json`) ngoài `com.coplaydev.unity-mcp` đã chốt.
- Đổi Project Settings (Player, Quality, Graphics, Input, Tags & Layers, Physics, Time, Script Execution Order, Build Profiles) khi chưa trao đổi.
- Sửa tay `guid`/`fileID`, xóa hoặc tạo lại `.meta`, xóa asset/script đang có thể được tham chiếu.
- Đổi tên/đảo thứ tự enum serialize; đổi tên field serialize mà thiếu `[FormerlySerializedAs]`.
- Lưu scene kèm thay đổi rác (vật thể dời tay, dấu vết Play Mode).
- Tắt/làm yếu test hay `OnValidate` cho qua lỗi.
- Đụng `.gitignore`, `.gitattributes`; commit `Library/`, `Temp/`, `Logs/`, `UserSettings/`, `Build*/`, `*.csproj`, `*.sln`.
- Build phát hành, ký, hoặc đụng bản nộp mà chưa người làm duyệt (bản build Windows `.exe` để nộp: **người làm** tự build & test cuối).

---

## 3. Cách làm việc `[CHỐT]`

### 3.1. Làm rõ trước khi làm
- Thiếu thông tin ảnh hưởng gameplay, phạm vi, tiêu chí xong → **hỏi trước** (gộp ≤ 5 câu, tách **chặn ngay** và **để sau**, kèm khuyến nghị). Không hỏi lại điều đã `[CHỐT]` trừ khi có bằng chứng mới.

### 3.2. Kế hoạch trước việc lớn
- **Việc nhỏ (S):** sửa ≤ 2 file code/config/tài liệu, không đổi luật, không đụng scene/prefab/settings → làm thẳng, không cần phiếu hay nhánh mới.
- **Việc lớn (M/L):** hệ thống mới, đụng ≥ 3 file, đổi visual/lighting/UI diện rộng, đụng scene/prefab → **Claude mở phiếu** có kế hoạch rõ và người làm duyệt trước khi Antigravity sửa (nếu người làm bảo "khỏi plan" thì làm thẳng).
- **Time-box cho bài test (hạn ngày mai):** S ≤ 30–60 phút · M ≤ 2 giờ · L ≤ nửa ngày; vượt gấp đôi time-box thì dừng báo. Mỗi phiếu nêu rõ **thứ có thể cắt nếu trễ**.

### 3.3. Kiểm chứng theo bậc (V0–V3)
| Bậc | Áp dụng | Cần có |
|---|---|---|
| **V0** | Chỉ tài liệu / phiếu | Đối chiếu quyết định, liên kết, định dạng, `git diff --stat` đúng file |
| **V1** | Logic C# thuần | Biên dịch sạch + kiểm logic biên / test liên quan |
| **V2** | MonoBehaviour / Prefab / Scene / UI / VFX / SFX | Biên dịch sạch qua MCP, **Console 0 lỗi / 0 cảnh báo mới**, chạy Play Mode thử tình huống (gồm bấm `Reset` load lại scene) |
| **V3** | Visual / Lighting / Game Feel / Build Windows | Người làm chơi thử trong Editor (hoặc ảnh Game view khi được yêu cầu), và test bản build `.exe` trước khi nộp |

- **Đọc tĩnh không phải "đã test".** Chưa chạy thì ghi thẳng **"chưa chạy"**.

### 3.4. Tự đánh giá trước khi bàn giao `[CHỐT]`
- Đối chiếu: (1) kỳ vọng người làm & tiêu chí xong trong phiếu; (2) quy tắc file này + `PROJECT.md`.
- Mục tiêu **tự tin ≥ 80%**, **tối đa 3 vòng tự sửa**. Vẫn kẹt thì **dừng và hỏi**: đã thử gì, kẹt đâu, đề xuất gì.
- Luôn kèm **danh sách đã kiểm / chưa kiểm** (không chỉ ghi con số %).

### 3.5–3.8. Lặp đúng mức · Giữ phạm vi · Đọc trước khi viết · Minh bạch
- Không refactor hay format "tiện tay" ngoài phạm vi phiếu. Phát hiện lỗi ngoài phạm vi → **ghi vào phiếu**, không sửa lén.
- Nêu rõ giả định, đánh đổi và nhãn bằng chứng (`đã kiểm trong code` · `đã kiểm qua MCP/Play` · `người làm đã chơi thử` · `chưa kiểm`).

### 3.9. Dạy và phản biện, không thông đồng `[CHỐT]`
1. Với đề xuất thiết kế/kiến trúc (của người làm **hoặc của AI kia**): nêu ít nhất **1 rủi ro hoặc phương án thay thế cụ thể** kèm hậu quả (giám khảo chấm đề test, hạn nộp, hiệu năng).
2. Người làm đã quyết rõ thì cam kết làm theo và ghi `[CHỐT]` vào `PROJECT.md`.
3. Không khen cho có, không rubber-stamp. Phản biện theo mức tác động, không bới lặt vặt.
4. Antigravity phản biện phiếu của Claude bằng mục **"Phản đối kế hoạch"** *trước khi sửa file*; Claude phản biện kết quả của Antigravity trong **Verdict**. Người làm phân xử.
5. Mỗi lần xong việc phải có mục **"Bạn cần hiểu"** (2–4 gạch ngắn giúp người làm tự tin giải thích code khi phỏng vấn).

### 3.10. Khi nào dừng
- Dừng báo ngay khi: tự sửa 3 vòng chưa xong · 2 lần lỗi biên dịch liên tiếp chưa rõ nguyên nhân · cần đổi package/Project Settings · vượt phạm vi/gấp đôi time-box · tài liệu mâu thuẫn · sắp làm thao tác phá hủy.

---

## 4. Unity Editor, MCP & Bẫy Unity

- **Thứ tự sửa scene/prefab/asset:** (1) Qua **Unity MCP** (Editor đang mở) → (2) Menu Editor (`Tools/Se7en/...`) dùng `AssetDatabase`/`PrefabUtility` → (3) Sửa YAML tay chỉ khi Editor đóng, thay đổi nhỏ rõ và `git status` sạch.
- **Không bao giờ sửa YAML khi Editor đang mở file đó.**
- **Checklist bẫy Unity (Built-in RP, 3D Windows PC):** xem chi tiết ở `.agents/skills/se7en-unity-workflow/references/unity-checklist.md` (GUID/`.meta`, dữ liệu serialize thắng C#, `[FormerlySerializedAs]`, `Awake` vs `Start`, fake null `!= null`, static & `Time.timeScale = 1f` khi `Reset` load scene, `Cursor.lockState` trong `OnDestroy`, `AudioClipLoadType.DecompressOnLoad` tránh delay âm thanh, trục `-90°` của FBX Blender khi dịch chuyển World vs Local, bọc `#if UNITY_EDITOR` để không lỗi build Windows).

---

## 5. Git & Nhánh việc `[CHỐT]`

- **Nhánh hiện có:**
  - `main` — mốc nền móng `[000]` (sạch, chỉ người làm merge/push).
  - `001-core-gameplay-complete` — mốc `[001]` hoàn chỉnh 100% gameplay cơ bản + VFX/SFX/UI (`fa8a9fc`).
  - `002-visual-polish` — nhánh hiện tại tách từ `001-core-gameplay-complete` để đánh bóng visual & game feel.
- **Quy tắc:**
  - Việc lớn làm trên nhánh `NNN-<mô-tả-ngắn>` (tách khi `git status` sạch). Nhánh lớn là đồ bỏ được nếu hỏng scene/prefab.
  - **Antigravity được commit** trên nhánh việc theo mốc xanh (tiêu đề `[NNN] ...`, dòng cuối `AI: Antigravity` hoặc `AI: Claude, Antigravity`). **Claude không commit code** (hoặc chỉ ghi phiếu/tài liệu khi cầm gậy).
  - **Không bao giờ tự `git push` hay merge `main`**: người làm tự duyệt, chơi thử và thực hiện.
  - Cập nhật **Sổ việc** ở `PROJECT.md` §9 khi mở và khi xong việc lớn.
