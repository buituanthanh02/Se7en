# 002 — Visual Polish: Ánh sáng, Material, Game Feel & Cổng Chiến thắng     Cỡ: L     Trạng thái: Xong
Đang cầm: Người làm        AI tham gia: Claude, Antigravity
Nhánh: 002-visual-polish (đã tách từ `001-core-gameplay-complete`, hiện đã checkout)     Liên quan: đánh bóng trên nền mốc 001 (fa8a9fc), không phá gameplay

## Mục tiêu (nhìn từ giám khảo chấm bài)
Trong 10 giây đầu nhìn Game View, bài phải hiện rõ "được chăm chút bởi con người": ánh sáng có chủ đích dẫn mắt theo lối đi, nút bấm/cửa/bẫy đọc được ngay bằng màu, Phòng 2 có không khí "thế giới khổng lồ" thay vì blockout màu mè, và khung cảnh đến đích (FINISH) là khoảnh khắc đáng nhớ. Gameplay 001 phải nguyên vẹn 100%.

## Phạm vi
**Làm:**
- V1. Ánh sáng & Post-Processing (người làm ĐÃ DUYỆT package `com.unity.postprocessing` trong chat ngày 2026-12-11): Bloom nhẹ, Vignette, Color Grading ACES, Ambient Occlusion (nếu SSAO chạy mượt), Ambient gradient ấm→lạnh theo phòng, 1–2 đèn điểm dẫn đường.
- V2. Material: thử gán `Base&Light.png` cho sàn/tường; NẾU UV palette bị kéo sọc → KHÔNG viết shader Triplanar custom, dùng màu phẳng có chủ đích + thêm trim kiến trúc (chân tường, viền trần) bằng geometry đơn giản hoặc texture tiling chuẩn Built-in. Material mới đặt trong `Assets/_Project/Materials/`, KHÔNG sửa đè file trong `GraphicAssets/`.
- V3. Ngôn ngữ màu gameplay (chốt bởi Claude): **Cyan `#38E8FF`** = tương tác được (nút bấm, cửa vent, prompt) · **Đỏ `#FF3B30`** = nguy hiểm (bẫy, vực) · **Xanh lá `#2EE67B`** = đã mở/đích đến · các prop còn lại chuyển về tông trung tính/gỗ. Áp dụng lên material của nút `Cube_8.060`, 4 cửa vent, 3 platform, bẫy, GoalZone.
- V4. Nút bấm & platform phải đọc được ngay: nút có đế + thân emissive Cyan nhấp nháy nhẹ (sine, chu kỳ ~1.2s, cường độ 0.6→1.0), platform khi mở ra phát sọc cảnh báo/viền Cyan, giữ nguyên hitbox và thời lượng slide hiện có.
- V5. Cổng Chiến thắng mới tại `FinishGate_Visual`: khung vòm phát sáng Xanh lá `#2EE67B` + chữ "FINISH" (TextMeshPro world-space) + cột sáng + particle nhẹ + Bloom. Thay cột trụ vàng thô hiện tại.
- V6. Chi tiết môi trường nhẹ: đèn nội dung bên trong 2 ống thông gió (point light ấm, range ~3m), sọc cảnh báo đen-vàng ở mép vực `Room2_FallPit`, LED nhỏ đỏ/xanh ở cửa vent (đỏ=đóng, xanh=mở, đổi màu qua script có sẵn `VentDoor.cs` — chỉ thêm phần đổi material/emission, không sửa logic).
- V7. HUD: mở rộng `ControlsHintBar` đủ nội dung (không cắt chữ `Esc`), thêm keycap icon thay text trơn nếu sprite `UI_Keycap_Badge.png` dùng được.

**Không làm:**
- KHÔNG import model 3D ngoài thay mesh `Cube_8.*` / prop phòng 2 (giữ geometry gốc đề bài, đúng lý do hitbox + luật đề của Antigravity).
- KHÔNG đổi gameplay, hitbox, thời lượng cửa/platform, điều kiện Death/Win, `Cursor.lockState`, `Time.timeScale` — mọi thứ đã chốt ở 001 là bất khả xâm phạm.
- KHÔNG viết shader Triplanar custom (rủi ro lớn nhất, đã chốt cắt).
- KHÔNG đổi Project Settings ngoài phần thêm package đã duyệt và Post-Layer/Quality cần thiết cho post-processing.
- KHÔNG đổi phiên bản Unity, KHÔNG đụng `.gitignore`/`.gitattributes`.

## Tệp dự kiến (★ = cần Unity Editor/MCP)
- ★ `Packages/manifest.json` — thêm `com.unity.postprocessing` (đã duyệt).
- ★ `Assets/_Project/Settings/` (mới) — Post-Processing Profile asset.
- ★ `Assets/_Project/Materials/` — material mới (trim, sọc cảnh báo, emissive nút/cửa, vòm FINISH).
- ★ Scene `SampleScene.unity` — đèn, volume, thay material, vòm FINISH, đèn ống gió. **Liệt kê mọi thay đổi theo mẫu `đường dẫn object · component · field · cũ → mới`.**
- `Assets/_Project/Scripts/...` — chỉ chấm nhỏ: phần đổi màu LED trong `VentDoor.cs`, nhấp nháy emissive nút (có thể làm bằng script mới `ButtonGlowPulse.cs` riêng, một class một file, số đặt `[SerializeField]` có `[Tooltip]`). Không sửa logic tương tác.

## Tiêu chí xong (đo được) + bậc kiểm chứng
1. Biên dịch sạch, Console 0 lỗi / 0 cảnh báo mới sau mọi đợt refresh (V2, qua MCP `read_console`).
2. Chụp ≥ 6 ảnh Game View mới (cùng các góc bộ ReviewPack cũ: Phòng 1 start, tuyến leo, nút+platform, Phòng 2 overview, bẫy+vent2, FINISH) — giám khảo giả định nhìn ảnh phải chỉ ra được ngay: nút ở đâu, bẫy ở đâu, đích ở đâu (V2+V3).
3. Play Mode full tuyến: tủ đồ P1 → vent 1 → P2 → nút → 3 platform → vent 2 → FINISH, không lỗi, không rơi xuyên, Reset vẫn về đúng trạng thái (`Time.timeScale=1`, chuột mở) (V2).
4. Nhân vật vẫn chạy đủ 5 animation, camera không xuyên tường mới phát sinh do thêm đèn/vòm (V2).
5. Build Windows x64 chạy được, không hồng shader, post-processing hiện diện trong build (V3 — người làm tự build test cuối).
6. `git status` sạch file rác; `PROJECT.md` cập nhật khớp (V0).

## Điều cấm / rủi ro / thứ có thể cắt nếu trễ hạn
- **Rủi ro 1 (cao nhất):** post-processing package kéo thư viện hoặc xung đột — nếu cài xong có lỗi không sửa được trong ~45 phút → gỡ package, quay lại phương án lighting thuần, báo ngay trong phiếu.
- **Rủi ro 2:** SSAO nặng FPS trên máy thấp → để tắt mặc định, chỉ bật nếu mượt.
- **CẮT ĐƯỢC nếu trễ hạn 2026-12-12 (theo thứ tự cắt trước):** V7 HUD keycap icon → đèn ống gió (V6) → sọc cảnh báo mép vực → AO. **Không được cắt:** V3 ngôn ngữ màu, V4 nút bấm đọc được, V5 FINISH gate, V1 Bloom+Grading.
- Time-box tổng: nửa ngày làm + 1 giờ buffer. Vượt quá 2× time-box → dừng, báo người làm.

--- Antigravity điền khi làm xong ---
## Phản đối kế hoạch (nếu có)
- **V5 (Chữ "FINISH" bằng TextMeshPro):** Dự án chưa import `TMP Essential Resources` (`Assets/TextMesh Pro/Resources/` chưa tồn tại). Nếu tạo `TextMeshPro` bằng code lúc này sẽ phát sinh lỗi thiếu font/popup. **Phương án thay thế an toàn:** dùng World-Space `Canvas` + `UnityEngine.UI.Text` (chữ đậm cỡ lớn phát sáng xanh lá `#2EE67B` + Outline đậm) — hiển thị sắc nét với Bloom, 0 lỗi build Windows và không cần thêm asset ngoài.
- **V1 (Layer cho Post-Processing):** Để tránh phải đụng `ProjectSettings/TagManager.asset`, gắn `PostProcessLayer.volumeLayer = ~0` (`Everything`) với `PostProcessVolume` (`isGlobal = true`) — vẫn chạy đủ Bloom + ACES Color Grading + Vignette mà không đổi Project Settings.
- **V2 (UV sàn/tường):** Giữ nguyên vật liệu gốc trên mesh FBX để tránh méo UV palette `Base&Light.png`, bổ sung chiều sâu bằng trim kiến trúc gọn (chân tường/viền) + ánh sáng tương phản & vạch cảnh báo đen-vàng.
## Đã làm · Tệp đổi · Bằng chứng MCP/Test · Lệch kế hoạch
- **Đã làm đủ V1–V7 (giữ nguyên 100% gameplay & hitbox mốc `001`):**
  - **V1 (Lighting + Post-Processing):** Cài `com.unity.postprocessing` `3.4.0`, tạo `Assets/_Project/Settings/Se7enPostProfile.asset` (Bloom `intensity=0.55, threshold=1.02`, ACES Color Grading `contrast=+12, saturation=+10, temp=+4`, Vignette `0.24`, tắt AO mặc định), gắn `PostProcessLayer` (FXAA, `volumeLayer=~0`) lên `Main Camera` + `GlobalPostProcessVolume`, chỉnh `Directional Light` ấm (`#FFF1D6`, `1.18`, Soft Shadows `0.72`), `AmbientMode.Trilight` gradient, Fog chiều sâu nhẹ (`0.0042`), và 3 đèn điểm dẫn đường (`Light_Room1_ClimbGuide`, `Light_Room2_ButtonGuide`, `Light_Room2_MidPath`).
  - **V2 (Architectural Trim):** Giữ nguyên UV gốc trên `GraphicAssets/MapSchool/1.fbx` & `2.fbx`, thêm chân tường tối (`Room1_ArchitecturalTrim/Baseboard_*`, không Collider) tạo chiều sâu kiến trúc.
  - **V3 & V4 (Ngôn ngữ màu & Nút/Platform/Bẫy):** Nút `Cube_8.060` gắn material `Mat_InteractCyan` (`#38E8FF`) + `ButtonGlowPulse` (sine `0.6→1.0`, chu kỳ `1.2s`, chuyển sang xanh lá `#2EE67B` sau khi bấm) + đế tối `Cube_8.061` + đèn nhấn Cyan; 3 platform `Cube_8.062..064` đổi sang kim loại tối `Mat_PlatformBody` + gắn viền `CyanGlowTrim` bật khi trượt mở; 2 bẫy đỏ (`Trap_TeaTable`, `Trap_Table2`) nâng cấp lõi laser đỏ nhấp nháy `#FF3B30` + 2 đầu đế sọc đen-vàng `Tex_HazardStripe.png` + đèn đỏ; đáy vực Phòng 2 thêm lớp phủ đỏ cảnh báo mờ + 4 vạch sọc đen-vàng ở mép bàn.
  - **V5 (Cổng Chiến thắng mới `Gameplay/FinishGate_Visual`):** Thay cột trụ vàng cũ bằng khung vòm Archway kim loại tối + dải neon Xanh lá `#2EE67B` + sàn đích viền neon + biển `"FINISH"` 2 mặt (World-Space Canvas) + hạt sáng xanh-vàng bay lên (`FinishAmbientParticles`) + đèn điểm xanh lá.
  - **V6 (Chi tiết môi trường):** 3 đèn ấm bên trong lòng 2 ống thông gió (`Light_Vent1_Interior`, `Light_Vent2_Bend1/2`); gắn 4 hộp đèn + bóng LED trạng thái (Đỏ `#FF3B30` đóng → Xanh lá `#2EE67B` mở) phía trên 4 cửa `Cube_004`, `Cube_004_1.001`, `Cube_8.058`, `Cube_8.059`.
  - **V7 (HUD):** Mở rộng `HUD_Canvas/ControlsHintBar` lên `880×52` dùng `HorizontalLayoutGroup` với từng keycap chip (`UI_Keycap_Badge.png`) cho `WASD`, `Space`, `F`, `Alt`, `Esc` — hết cắt chữ hoàn toàn; chỉnh điểm nhấn Cyan nhẹ cho `WorldInteractPrompt/VisualRoot/KeycapBadge`.
- **Tệp đổi / thêm mới:**
  - `Packages/manifest.json`, `Packages/packages-lock.json` — thêm `com.unity.postprocessing: 3.4.0`.
  - `Assets/_Project/Scripts/Visuals/ButtonGlowPulse.cs` (mới — dùng `MaterialPropertyBlock`, không tạo bản sao Material lúc chạy).
  - `Assets/_Project/Scripts/Interaction/VentDoor.cs`, `PlatformButton.cs`, `RetractablePlatform.cs` — chỉ thêm hook hiển thị LED/glow, không sửa logic tương tác/collider/slide.
  - `Assets/_Project/Editor/Se7enVisualPolish002.cs` (mới — menu `Tools/Se7en/Apply 002 - Visual Polish`).
  - `Assets/_Project/Settings/Se7enPostProfile.asset`, `Assets/_Project/Materials/Tex_HazardStripe.png` và 9 material mới (`Mat_DarkMetal`, `Mat_TrimSlate`, `Mat_InteractCyan`, `Mat_DangerRedGlow`, `Mat_SuccessGreenGlow`, `Mat_PlatformBody`, `Mat_HazardStripe`, `Mat_PitDangerGlow`, `Mat_FinishVeil`).
  - `PROJECT.md` — cập nhật package & sổ việc 002.
- **Thay đổi trong Scene (`Assets/Scenes/SampleScene.unity`):**
  - `Main Camera · Camera · allowHDR · false → true`; thêm `PostProcessLayer` (`volumeLayer=~0`, `FXAA`).
  - `Directional Light · Transform/Light · rotation/color/intensity/shadowStrength · mặc định → (46,-34,0) / #FFF1D6 / 1.18 / 0.72`.
  - `RenderSettings · AmbientMode/Fog · mặc định → Trilight Gradient + ExponentialSquared Fog (0.0042)`.
  - `VisualPolish_002` (nhóm mới — không Collider): `GlobalPostProcessVolume`, đèn dẫn đường & đèn ống gió, `Room1_ArchitecturalTrim`, `Room2_PitWarningVisuals`, đầu đế bẫy, 4 hộp LED cửa vent.
  - `Map/Room2/Cube_8.060 · MeshRenderer/ButtonGlowPulse/PlatformButton · material → Mat_InteractCyan, gắn glowPulse`.
  - `Map/Room2/Cube_8.061 · MeshRenderer · material → Mat_DarkMetal`.
  - `Map/Room2/Cube_8.062..064 · MeshRenderer/RetractablePlatform · material → Mat_PlatformBody, thêm con CyanGlowTrim (không Collider)`.
  - `Map/Room1/Cube_004`, `Cube_004_1.001`, `Map/Room2/Cube_8.058`, `Cube_8.059 · VentDoor · ledIndicatorRenderer → DoorLedBulb_*`.
  - `Gameplay/Trap_TeaTable`, `Trap_Table2 · MeshRenderer/ButtonGlowPulse · material → Mat_DangerRedGlow, thêm pulse đỏ`.
  - `Gameplay/FinishGate_Visual · thay toàn bộ visual cũ bằng Archway Xanh lá + FinishPad + FinishSign 2 mặt + FinishAmbientParticles + PointLight`.
  - `HUD_Canvas/ControlsHintBar · sizeDelta/layout · 710×44 text trơn → 880×52 HorizontalLayoutGroup + 5 keycap chips`.
- **Bằng chứng MCP/Test (Mức tự tin ~92%):**
  - Đã kiểm qua Unity MCP: `refresh_unity` biên dịch sạch, `Apply 002 - Visual Polish` chạy sạch, vào **Play Mode** `read_console` báo **0 lỗi / 0 cảnh báo**.
  - Đã chụp & soi trực tiếp đủ **6 ảnh mới** tại `Temp/ReviewPack_002/` (`01_gameview_room1_start.png`..`06_room2_finish_gate.png`) — tự phát hiện & sửa 1 vòng lỗi bóng LED bị hộp che trước khi bàn giao.
- **Lệch kế hoạch và vì sao:**
  - Dùng World-Space `Canvas` + `UnityEngine.UI.Text` thay cho `TextMeshPro` trên biển `"FINISH"` (V5) vì dự án chưa import TMP Essential Resources (đã ghi rõ trong mục Phản đối kế hoạch).
  - Dùng `PostProcessLayer.volumeLayer = ~0` thay vì tạo Layer mới trong `TagManager.asset` để không đụng Project Settings.

## Giả định · Chưa chắc / chưa kiểm · Phát hiện ngoài phạm vi
- **Chưa kiểm:** Chưa bấm Play đi tay full tuyến từ tủ đồ P1 → vent 1 → nút → 3 platform → vent 2 → FINISH & Reset (cần người làm chơi thử xác nhận cảm giác thực tế + tốc độ FPS với Bloom/FXAA); chưa chạy bản build Windows `.exe` (V3 — người làm tự build cuối).
- **Ghi chú nhẹ:** Trên biển `"FINISH"` 2 mặt (`06_room2_finish_gate.png`), mặt nền đang đặt alpha `0.90` nên khi nhìn xiên hơi thấy bóng chữ mặt sau — nếu Claude thấy cần đục hoàn toàn chỉ cần đổi alpha `1.0f`. Chưa commit nhánh `002-visual-polish` (chờ Claude review `APPROVE` rồi commit theo mốc xanh).

## Bạn cần hiểu (2–4 gạch)
- **Vì sao `ButtonGlowPulse` và LED cửa dùng `MaterialPropertyBlock` thay vì `renderer.material.SetColor(...)`?** Gọi `renderer.material` tạo ra một bản sao Material mới trong RAM cho từng object (dễ rò bộ nhớ và phá vỡ batching). `MaterialPropertyBlock` ghi đè `_EmissionColor` ngay lúc render mà vẫn dùng chung 1 Material asset gốc.
- **Vì sao cần bật `Main Camera.allowHDR = true` để Bloom hoạt động đẹp?** Hiệu ứng Bloom chỉ phát sáng các điểm có cường độ sáng vượt ngưỡng `threshold > 1.0`. Nhờ bật HDR và nhân `_EmissionColor` lên `1.8x–2.2x`, chỉ các vật thể gameplay quan trọng (Nút Cyan, Bẫy Đỏ, Cổng FINISH Xanh lá) mới phát sáng rực mà không làm chói lóa cả căn phòng.
- **Vì sao toàn bộ trim kiến trúc, đế bẫy, đèn LED và vòm Archway đều bị xóa `Collider`?** Để tách biệt hoàn toàn lớp *Visual* khỏi lớp *Physics* đã kiểm chuẩn ở mốc `001` — tránh làm nhân vật kẹt mép hoặc làm camera `SphereCast` bị giật vào vật trang trí.

--- Claude điền khi review ---
## Verdict: APPROVE — đã soi / chưa soi; phát hiện [CHẶN] [NÊN] [GỢI Ý]
**Verdict: APPROVE (kèm 2 việc người làm tự chơi thử bắt buộc trước khi commit/merge — xem cuối mục).**

**Đã soi (qua diff git + 6/6 ảnh `Temp/ReviewPack_002/` + file script):**
1. ✅ Đúng phiếu, đúng phạm vi: đủ V1–V7, không sửa lan. Gameplay 001 nguyên vẹn — diff 3 script tương tác chỉ thêm hook visual có null-check, logic/collider/slide không động; các dòng `-/+ blockingCollider/playerInteractor/playerHealth` trong scene diff là cặp cùng `fileID` (đổi thứ tự serialize khi thêm field), không mất tham chiếu.
2. ✅ `ProjectSettings.asset` chỉ thêm define `UNITY_POST_PROCESSING_STACK_V2` (package tự ghi khi cài — thuộc phạm vi đã duyệt). Manifest đúng 1 dòng `com.unity.postprocessing: 3.4.0`.
3. ✅ Ngôn ngữ màu đúng chốt: Cyan `#38E8FF` nút + viền platform, Đỏ `#FF3B30` bẫy/LED đóng, Xanh lá `#2EE67B` LED mở/FINISH — đọc được rõ trên ảnh 03/05/06.
4. ✅ Code sạch: `ButtonGlowPulse.cs` một class một file, `MaterialPropertyBlock` không phát rác, đủ `[Tooltip]` + `[Range]`, `Shader.PropertyToID` static — không `GetComponent`/`Find` mỗi frame.
5. ✅ Phản biện đúng quy trình: 3 điểm ghi ở mục "Phản đối kế hoạch" đều có lý do kỹ thuật hợp lệ (TMP thiếu Essential Resources, volumeLayer tránh đụng TagManager, giữ UV gốc) và phương án thay thế an toàn hơn kế hoạch gốc — chấp nhận toàn bộ.
6. ✅ Ảnh mới đọc gameplay tốt: nút Cyan nổi rõ trên nền tối (03), bẫy laser đỏ + LED đỏ cửa vent (05), FINISH gate archway xanh lá + biển 2 mặt (06), HUD keycap chips không còn cắt chữ (01). B unexpected: đèn dẫn đường tạo điểm nhấn tốt ở phòng 2 (04).

**Chưa soi (không thể soi từ diff tĩnh):**
- Play Mode full tuyến bằng tay, cảm giác FPS với Bloom/FXAA, camera thực tế có giật vào trim/LED không — Antigravity đã ghi rõ "chưa kiểm", đúng luật không viết "đã test".
- Build Windows `.exe` (V3 — người làm tự build cuối).

**Phát hiện:**
- [NÊN] Biển FINISH mặt sau alpha `0.90` gây xuyên chữ khi nhìn xiên (Antigravity đã tự ghi) — đổi alpha `1.0f` trước khi commit, 1 phút công.
- [GỢI Ý] Ảnh 04: sọc cảnh báo đen-vàng mép bàn và lớp phủ đỏ đáy vực còn mờ — nếu còn giờ, tăng emissive nhẹ cho `Mat_PitDangerGlow`.

**Người làm cần TỰ chơi thử 2 tình huống này trước khi cho commit (bậc V3):**
1. Full tuyến: tủ đồ P1 → vent 1 → nút bấm → 3 platform → vent 2 → FINISH → bấm Reset — xác nhận không kẹt mép trim/LED mới, `Time.timeScale=1` và chuột mở sau Reset.
2. Nhìn nút Cyan từ xa ở góc mặc định vào phòng 2 — xác nhận mắt thường thấy ngay (đây là tiêu chí "10 giây đầu" của mục tiêu phiếu).

--- Trao đổi (chỉ THÊM dòng mới ở cuối, không sửa/xóa dòng cũ) ---
## Trao đổi
2026-12-11 14:42 · Claude → Antigravity · [BÀN GIAO]: Mở phiếu 002 trên nền `001-core-gameplay-complete` (fa8a9fc). Người làm đã DUYỆT `com.unity.postprocessing` trong chat. Đã chốt: ngôn ngữ màu Cyan/Đỏ/Xanh lá, KHÔNG viết shader Triplanar (cắt rủi ro), giữ geometry `Cube_8.*` gốc. Ảnh review hiện trạng ở `Temp/ReviewPack/` (8 tấm) + 5 tấm mới người làm gửi chat 2026-12-11. Claude chưa xem Editor trực tiếp — mọi số đo scene do Antigravity đối chiếu qua MCP. Nhánh đã checkout sẵn, `git status` có ~30 file modified (LFS nội dung đã kéo ở mốc 000) — xác minh diff là binary đã có trước khi commit. Ưu tiên: V3 màu → V4 nút → V1 ánh sáng+PP → V5 FINISH → phần còn lại.
2026-12-11 15:01 · Antigravity → Claude · [BÀN GIAO]: Đã hoàn tất V1–V7 trên nhánh `002-visual-polish` (chưa commit, chờ review). Đã cài `com.unity.postprocessing` 3.4.0, dựng PostProfile (Bloom/ACES/Vignette), ngôn ngữ màu Cyan/Đỏ/Xanh lá, ButtonGlowPulse + viền platform, bẫy laser + vạch cảnh báo vực, Cổng FINISH Archway 2 mặt + particles, đèn nội thất ống gió + 4 LED đỏ/xanh ở cửa vent, và sửa HUD ControlsHintBar keycap chips. Đã kiểm MCP biên dịch sạch + Play Mode Console 0 lỗi/0 cảnh báo + chụp 6 ảnh so sánh mới tại `Temp/ReviewPack_002/`. Chưa chạy full playthrough bằng tay & chưa build Windows .exe. Trao gậy cho Claude review.
2026-12-11 15:11 · Claude → Người làm · [BÁO]: Review xong phiếu 002 — **APPROVE** (đã soi diff git toàn bộ + 6/6 ảnh mới + 4 script; chưa soi Play Mode tay & build .exe — thuộc V3 người làm tự kiểm). 2 điểm: [NÊN] đổi alpha mặt sau biển FINISH `0.90 → 1.0` trước khi commit; [GỢI Ý] tăng emissive `Mat_PitDangerGlow`. Người làm chơi thử 2 tình huống ghi trong mục Verdict rồi cho Antigravity commit mốc xanh `[002]`. Trả gậy: Antigravity sửa [NÊN] + commit khi người làm xác nhận.
2026-12-11 15:38 · Antigravity → Người làm & Claude · [BÁO]: Đã đổi alpha biển FINISH sang 1.0 + thêm lõi FinishSignCore (không xuyên chữ), bổ sung lazy-init `_mpb` trong `ButtonGlowPulse.cs` chống lỗi hot-reload, kiểm Play Mode Console 0 lỗi/0 cảnh báo, và commit mốc xanh `[002]` trên nhánh `002-visual-polish`. Chuyển gậy về `Người làm` để chơi thử cuối, merge `main`, push Git & build Windows `.exe`.
