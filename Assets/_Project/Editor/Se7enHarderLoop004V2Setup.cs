using System.Collections.Generic;
using Se7en.Hazards;
using Se7en.UI;
using Se7en.Visuals;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace Se7en.EditorTools
{
    /// <summary>
    /// Công cụ Editor triển khai đợt nâng cấp V2 sau playtest của người làm:
    /// 1. Vỏ tường ngoại thất kín cho Room1/Room2/Vent2 + fix Camera nearClip/collision không nhìn xuyên phòng.
    /// 2. Đa dạng chướng ngại vật: Trục xoay laser 360° (RotatingHazard) + Bậc đi rồi sập (CrumblingPlatform).
    /// 3. Main Menu overlay + nút Menu chính trong Pause + màn hình hù đa nhịp bấm từ nút "Tiếp tục →".
    /// 4. Chế độ Hỗn Mang Tâm Lý Ngày 2 (đồ trang trí bay xoay giật + khí quyển Dutch-angle/méo màu/ảo thanh).
    /// </summary>
    public static class Se7enHarderLoop004V2Setup
    {
        private const string MatFolder = "Assets/_Project/Materials";
        private const string UiSpriteFolder = "Assets/_Project/UI/Sprites";
        private const string PrefabHazardFolder = "Assets/_Project/Prefabs/Hazards";
        private const string RotorPrefabPath = PrefabHazardFolder + "/RotatingHazard_DualRotor.prefab";

        private static readonly Color RedDanger = new Color(1.0f, 0.23f, 0.19f, 1f);

        [MenuItem("Tools/Se7en/004 V2 - Apply Full Playtest Upgrade")]
        public static void ApplyAllV2Upgrades()
        {
            BuildSchoolExteriorShell();
            SetupRotatingAndCrumblingObstacles();
            SetupMainMenuAndHorrorOverlay();
            SetupDay2MadnessPropsAndAtmosphere();

            Scene scene = SceneManager.GetActiveScene();
            EditorSceneManager.MarkSceneDirty(scene);
            EditorSceneManager.SaveScene(scene);
            AssetDatabase.SaveAssets();
            Debug.Log("[Se7en004-V2] Hoàn tất toàn bộ nâng cấp V2: Vỏ tường ngoại thất + Trục xoay & Bậc sập + Main Menu & Cảnh hù đa nhịp + Hỗn mang Ngày 2!");
        }

        // ============================================================
        // 1. VỎ TƯỜNG NGOẠI THẤT KÍN CHO ROOM 1, ROOM 2 & VENT 2
        // ============================================================
        private static void BuildSchoolExteriorShell()
        {
            if (Camera.main != null)
            {
                Camera.main.nearClipPlane = 0.06f;
            }

            GameObject polishRoot = GameObject.Find("VisualPolish_002");
            if (polishRoot == null) polishRoot = new GameObject("VisualPolish_002");

            Transform oldShell = polishRoot.transform.Find("SchoolExteriorShell");
            if (oldShell != null) Object.DestroyImmediate(oldShell.gameObject);

            GameObject shell = new GameObject("SchoolExteriorShell");
            shell.transform.SetParent(polishRoot.transform, false);

            Material matExtWall = CreateOrLoadStandardMat(MatFolder + "/Mat_SchoolExterior.mat", new Color(0.18f, 0.24f, 0.32f, 1f), 0.12f, 0.28f);
            Material matExtRoof = CreateOrLoadStandardMat(MatFolder + "/Mat_SchoolRoof.mat", new Color(0.13f, 0.16f, 0.21f, 1f), 0.20f, 0.35f);

            // --- ROOM 1 (Cube: x -4.59..13.88, y 0.57..9.74, z -8.53..9.77) ---
            // Tường Bắc (nhìn từ cầu FINISH sẽ thấy mặt tường kín thay vì xuyên lớp học)
            CreateShellSlab(shell.transform, "R1_Ext_North", new Vector3(4.65f, 5.20f, 10.02f), new Vector3(19.30f, 9.80f, 0.44f), matExtWall);
            // Tường Tây
            CreateShellSlab(shell.transform, "R1_Ext_West", new Vector3(-4.82f, 5.20f, 0.62f), new Vector3(0.44f, 9.80f, 19.20f), matExtWall);
            // Tường Đông (chặn góc cam sau tủ sách nhìn xuyên sang Phòng 2)
            CreateShellSlab(shell.transform, "R1_Ext_East", new Vector3(14.12f, 5.20f, 0.62f), new Vector3(0.44f, 9.80f, 19.20f), matExtWall);
            // Mái Phòng 1
            CreateShellSlab(shell.transform, "R1_Ext_Roof", new Vector3(4.65f, 9.98f, 0.62f), new Vector3(19.40f, 0.44f, 19.20f), matExtRoof);
            // Tường Nam Phòng 1 (chừa đúng cửa Vent 1: x 10.5..13.6, y 5.3..8.4)
            CreateShellSlab(shell.transform, "R1_Ext_South_Left", new Vector3(2.85f, 5.20f, -8.78f), new Vector3(15.30f, 9.80f, 0.44f), matExtWall);
            CreateShellSlab(shell.transform, "R1_Ext_South_BelowVent", new Vector3(12.20f, 2.85f, -8.78f), new Vector3(3.80f, 4.90f, 0.44f), matExtWall);
            CreateShellSlab(shell.transform, "R1_Ext_South_AboveVent", new Vector3(12.20f, 9.25f, -8.78f), new Vector3(3.80f, 1.55f, 0.44f), matExtWall);

            // --- ROOM 2 (Cube_006: x 17.30..36.90, y 0.85..20.32, z -17.96..19.42) ---
            // Tường Bắc (chặn toàn bộ mặt hậu Phòng 2 khi nhìn ngược từ Finish Vista)
            CreateShellSlab(shell.transform, "R2_Ext_North", new Vector3(27.10f, 10.60f, 19.68f), new Vector3(20.40f, 20.20f, 0.46f), matExtWall);
            // Tường Đông
            CreateShellSlab(shell.transform, "R2_Ext_East", new Vector3(37.16f, 10.60f, 0.73f), new Vector3(0.46f, 20.20f, 38.30f), matExtWall);
            // Tường Nam
            CreateShellSlab(shell.transform, "R2_Ext_South", new Vector3(27.10f, 10.60f, -18.22f), new Vector3(20.40f, 20.20f, 0.46f), matExtWall);
            // Mái Phòng 2
            CreateShellSlab(shell.transform, "R2_Ext_Roof", new Vector3(27.10f, 20.58f, 0.73f), new Vector3(20.50f, 0.46f, 38.40f), matExtRoof);

            // Tường Tây Phòng 2 (x = 17.04) — chia mảng sạch chừa 2 cửa Vent (Vent 1: z -14.5..-11.3, y 5.3..8.5; Vent 2: z 12.6..15.9, y 6.2..9.4)
            CreateShellSlab(shell.transform, "R2_Ext_West_SouthEdge", new Vector3(17.04f, 10.60f, -16.40f), new Vector3(0.44f, 20.20f, 3.80f), matExtWall);
            CreateShellSlab(shell.transform, "R2_Ext_West_Middle", new Vector3(17.04f, 10.60f, 0.65f), new Vector3(0.44f, 20.20f, 23.90f), matExtWall);
            CreateShellSlab(shell.transform, "R2_Ext_West_NorthEdge", new Vector3(17.04f, 10.60f, 17.85f), new Vector3(0.44f, 20.20f, 3.90f), matExtWall);
            // Lấp trên & dưới 2 lỗ Vent ở tường Tây Phòng 2
            CreateShellSlab(shell.transform, "R2_Ext_West_V1_Low", new Vector3(17.04f, 2.90f, -12.90f), new Vector3(0.44f, 4.70f, 3.40f), matExtWall);
            CreateShellSlab(shell.transform, "R2_Ext_West_V1_High", new Vector3(17.04f, 14.60f, -12.90f), new Vector3(0.44f, 12.10f, 3.40f), matExtWall);
            CreateShellSlab(shell.transform, "R2_Ext_West_V2_Low", new Vector3(17.04f, 3.35f, 14.26f), new Vector3(0.44f, 5.70f, 3.40f), matExtWall);
            CreateShellSlab(shell.transform, "R2_Ext_West_V2_High", new Vector3(17.04f, 15.05f, 14.26f), new Vector3(0.44f, 11.20f, 3.40f), matExtWall);

            // Bọc mái và mặt ngoài ống gió Vent 2 (Cube_8.029: x 1.56..18.58, y 6.50..9.17, z 12.93..23.67) để nhìn từ cầu FINISH chắc chắn
            CreateShellSlab(shell.transform, "Vent2_Ext_Roof", new Vector3(10.05f, 9.38f, 18.30f), new Vector3(17.20f, 0.36f, 11.20f), matExtRoof);
            CreateShellSlab(shell.transform, "Vent2_Ext_NorthWall", new Vector3(10.05f, 7.86f, 23.88f), new Vector3(17.20f, 3.10f, 0.36f), matExtWall);
            CreateShellSlab(shell.transform, "Vent2_Ext_SouthWall", new Vector3(10.05f, 7.86f, 12.72f), new Vector3(17.20f, 3.10f, 0.36f), matExtWall);
            CreateShellSlab(shell.transform, "Vent2_Ext_FloorUnderside", new Vector3(10.05f, 6.26f, 18.30f), new Vector3(17.20f, 0.36f, 11.20f), matExtRoof);
            // Bịt kín phần mặt Tây ống gió nằm ngay bên cạnh cửa ra Cube_8.059 (chừa đúng khung cửa z: 20.9..23.8)
            CreateShellSlab(shell.transform, "Vent2_Ext_WestBesideDoor", new Vector3(1.42f, 7.86f, 16.72f), new Vector3(0.38f, 3.10f, 8.32f), matExtWall);
        }

        private static void CreateShellSlab(Transform parent, string name, Vector3 pos, Vector3 scale, Material mat)
        {
            GameObject go = GameObject.CreatePrimitive(PrimitiveType.Cube);
            go.name = name;
            go.transform.SetParent(parent, false);
            go.transform.position = pos;
            go.transform.localScale = scale;
            Renderer r = go.GetComponent<Renderer>();
            if (r != null && mat != null) r.sharedMaterial = mat;
        }

        // ============================================================
        // 2. TRỤC XOAY LASER 360° & BẬC SẬP (CRUMBLING PLATFORM)
        // ============================================================
        private static void SetupRotatingAndCrumblingObstacles()
        {
            GameObject gameplay = GameObject.Find("Gameplay");
            if (gameplay == null) return;

            GameObject rotorPrefab = CreateOrUpdateDualRotorPrefab();

            // Thay thanh trượt trước mặt bàn Tea Table bằng Trục Xoay 360° nổi bật (để Ngày 1 đã có đa dạng cơ chế!)
            DestroyChildIfExists(gameplay.transform, "MovingHazard_Room2_TeaTable");
            DestroyChildIfExists(gameplay.transform, "MovingHazard_Room2_TeaTable_Rails");

            SpawnOrUpdateRotor(
                gameplay.transform,
                rotorPrefab,
                "RotatingHazard_Room2_TeaTable",
                new Vector3(33.00f, 9.38f, 0.05f),
                armLength: 4.30f,
                degreesPerSec: 60f,
                onlyInHardMode: false,
                hardSpeedMult: 1.40f);

            // Thêm Trục Xoay 360° ở giữa sàn Phòng 1 cho Ngày 2 (cạnh FloorSweeper, không chặn điểm spawn)
            SpawnOrUpdateRotor(
                gameplay.transform,
                rotorPrefab,
                "Day2_Room1_CenterRotor",
                new Vector3(4.20f, 0.85f, 0.80f),
                armLength: 3.60f,
                degreesPerSec: -72f,
                onlyInHardMode: true,
                hardSpeedMult: 1.25f);

            // Gắn CrumblingPlatform lên 3 bậc platform Phòng 2:
            // - Bậc giữa Cube_8.063: sập ở CẢ Ngày 1 (1.15s rất công bằng) & Ngày 2 (0.72s)
            // - Bậc 1 & 3 (Cube_8.062, Cube_8.064): chỉ sập trong Ngày 2 (để Ngày 1 giữ đúng nhịp học)
            AttachCrumble("Map/Room2/Cube_8.062", onlyInHardMode: true, delayNormal: 1.20f, delayHard: 0.78f);
            AttachCrumble("Map/Room2/Cube_8.063", onlyInHardMode: false, delayNormal: 1.15f, delayHard: 0.72f);
            AttachCrumble("Map/Room2/Cube_8.064", onlyInHardMode: true, delayNormal: 1.20f, delayHard: 0.78f);
        }

        private static GameObject CreateOrUpdateDualRotorPrefab()
        {
            if (!AssetDatabase.IsValidFolder(PrefabHazardFolder))
            {
                AssetDatabase.CreateFolder("Assets/_Project/Prefabs", "Hazards");
            }

            Material matRedGlow = AssetDatabase.LoadAssetAtPath<Material>(MatFolder + "/Mat_DangerRedGlow.mat");
            Material matDarkMetal = AssetDatabase.LoadAssetAtPath<Material>(MatFolder + "/Mat_DarkMetal.mat");
            Material matStripe = AssetDatabase.LoadAssetAtPath<Material>(MatFolder + "/Mat_HazardStripe.mat");

            GameObject root = new GameObject("RotatingHazard_DualRotor");
            Rigidbody rb = root.AddComponent<Rigidbody>();
            rb.isKinematic = true;
            rb.useGravity = false;
            rb.interpolation = RigidbodyInterpolation.Interpolate;
            root.AddComponent<RotatingHazard>();

            // Trụ tâm kim loại tối + mũ sọc cảnh báo (visual-only)
            GameObject hub = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
            hub.name = "RotorHub";
            hub.transform.SetParent(root.transform, false);
            hub.transform.localPosition = new Vector3(0f, 0.10f, 0f);
            hub.transform.localScale = new Vector3(0.55f, 0.32f, 0.55f);
            Object.DestroyImmediate(hub.GetComponent<Collider>());
            if (matDarkMetal != null) hub.GetComponent<Renderer>().sharedMaterial = matDarkMetal;

            GameObject cap = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
            cap.name = "RotorCap";
            cap.transform.SetParent(root.transform, false);
            cap.transform.localPosition = new Vector3(0f, 0.44f, 0f);
            cap.transform.localScale = new Vector3(0.46f, 0.08f, 0.46f);
            Object.DestroyImmediate(cap.GetComponent<Collider>());
            if (matStripe != null) cap.GetComponent<Renderer>().sharedMaterial = matStripe;

            // Thanh cánh quạt laser đỏ quét 2 phía (BoxCollider isTrigger + HazardZone + ButtonGlowPulse)
            GameObject blade = GameObject.CreatePrimitive(PrimitiveType.Cube);
            blade.name = "RotorBlade";
            blade.transform.SetParent(root.transform, false);
            blade.transform.localPosition = Vector3.zero;
            blade.transform.localScale = new Vector3(4.0f, 0.24f, 0.26f);
            BoxCollider col = blade.GetComponent<BoxCollider>();
            col.isTrigger = true;
            if (matRedGlow != null) blade.GetComponent<Renderer>().sharedMaterial = matRedGlow;
            blade.AddComponent<HazardZone>();

            ButtonGlowPulse pulse = blade.AddComponent<ButtonGlowPulse>();
            SerializedObject pSo = new SerializedObject(pulse);
            pSo.FindProperty("glowColor").colorValue = RedDanger;
            pSo.FindProperty("cyclePeriod").floatValue = 0.70f;
            pSo.FindProperty("minIntensity").floatValue = 0.80f;
            pSo.FindProperty("maxIntensity").floatValue = 1.35f;
            pSo.FindProperty("hdrMultiplier").floatValue = 2.0f;
            pSo.ApplyModifiedPropertiesWithoutUndo();

            GameObject saved = PrefabUtility.SaveAsPrefabAsset(root, RotorPrefabPath);
            Object.DestroyImmediate(root);
            return saved;
        }

        private static void SpawnOrUpdateRotor(Transform parent, GameObject prefab, string name, Vector3 pos, float armLength, float degreesPerSec, bool onlyInHardMode, float hardSpeedMult)
        {
            DestroyChildIfExists(parent, name);
            GameObject go = (GameObject)PrefabUtility.InstantiatePrefab(prefab, parent);
            go.name = name;
            go.transform.position = pos;
            go.transform.rotation = Quaternion.identity;

            Transform blade = go.transform.Find("RotorBlade");
            if (blade != null)
            {
                blade.localScale = new Vector3(armLength, 0.24f, 0.26f);
            }

            RotatingHazard rh = go.GetComponent<RotatingHazard>();
            SerializedObject so = new SerializedObject(rh);
            so.FindProperty("rotationAxis").vector3Value = Vector3.up;
            so.FindProperty("degreesPerSecond").floatValue = degreesPerSec;
            so.FindProperty("onlyInHardMode").boolValue = onlyInHardMode;
            so.FindProperty("hardModeSpeedMultiplier").floatValue = hardSpeedMult;
            so.ApplyModifiedPropertiesWithoutUndo();
        }

        private static void AttachCrumble(string path, bool onlyInHardMode, float delayNormal, float delayHard)
        {
            GameObject obj = GameObject.Find(path);
            if (obj == null) return;
            CrumblingPlatform cp = obj.GetComponent<CrumblingPlatform>();
            if (cp == null) cp = obj.AddComponent<CrumblingPlatform>();
            SerializedObject so = new SerializedObject(cp);
            so.FindProperty("onlyInHardMode").boolValue = onlyInHardMode;
            so.FindProperty("crumbleDelayNormal").floatValue = delayNormal;
            so.FindProperty("crumbleDelayHard").floatValue = delayHard;
            so.FindProperty("respawnDelay").floatValue = 2.25f;
            so.ApplyModifiedPropertiesWithoutUndo();
        }

        // ============================================================
        // 3. MAIN MENU OVERLAY + PAUSE MENU BUTTON + HORROR OVERLAY
        // ============================================================
        private static void SetupMainMenuAndHorrorOverlay()
        {
            GameObject hudCanvas = GameObject.Find("HUD_Canvas");
            HudController hud = Object.FindObjectOfType<HudController>();
            if (hudCanvas == null || hud == null) return;

            Sprite panelSprite = AssetDatabase.LoadAssetAtPath<Sprite>(UiSpriteFolder + "/UI_Panel_Chalkboard.png");
            Sprite btnPrimarySprite = AssetDatabase.LoadAssetAtPath<Sprite>(UiSpriteFolder + "/UI_Btn_Primary.png");
            Sprite btnDangerSprite = AssetDatabase.LoadAssetAtPath<Sprite>(UiSpriteFolder + "/UI_Btn_Danger.png");
            Font uiFont = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            if (uiFont == null) uiFont = Resources.GetBuiltinResource<Font>("Arial.ttf");

            // A. MainMenuPanel
            DestroyChildIfExists(hudCanvas.transform, "MainMenuPanel");
            GameObject menuBg = new GameObject("MainMenuPanel");
            menuBg.transform.SetParent(hudCanvas.transform, false);
            RectTransform mRect = menuBg.AddComponent<RectTransform>();
            mRect.anchorMin = Vector2.zero;
            mRect.anchorMax = Vector2.one;
            mRect.offsetMin = Vector2.zero;
            mRect.offsetMax = Vector2.zero;
            Image mBgImg = menuBg.AddComponent<Image>();
            mBgImg.color = new Color(0.03f, 0.05f, 0.09f, 0.72f);

            GameObject card = new GameObject("MenuCard");
            card.transform.SetParent(menuBg.transform, false);
            RectTransform cRect = card.AddComponent<RectTransform>();
            cRect.anchorMin = new Vector2(0.5f, 0.5f);
            cRect.anchorMax = new Vector2(0.5f, 0.5f);
            cRect.sizeDelta = new Vector2(560f, 470f);
            Image cImg = card.AddComponent<Image>();
            cImg.sprite = panelSprite;
            cImg.type = panelSprite != null ? Image.Type.Sliced : Image.Type.Simple;

            CreateText("Title", card.transform, "SE7EN: LỚP HỌC KỲ BÍ", uiFont, 38, FontStyle.Bold,
                new Color(1.0f, 0.86f, 0.42f, 1f), new Vector2(0f, 155f), new Vector2(510f, 64f));
            CreateText("Subtitle", card.transform, "Vượt 2 căn phòng · Né bẫy · Thoát khỏi ống thông gió", uiFont, 19, FontStyle.Normal,
                new Color(0.86f, 0.93f, 1.0f, 0.92f), new Vector2(0f, 102f), new Vector2(500f, 38f));

            Button playBtn = CreateMenuButton("PlayButton", card.transform, "Bắt đầu chơi", btnPrimarySprite,
                new Color(0.20f, 0.84f, 0.52f, 1f), new Vector2(0f, 15f), new Vector2(320f, 68f), uiFont, 26);
            Button settingsBtn = CreateMenuButton("SettingsButton", card.transform, "Cài đặt", btnPrimarySprite,
                new Color(0.24f, 0.62f, 0.92f, 1f), new Vector2(0f, -72f), new Vector2(320f, 62f), uiFont, 24);
            Button quitBtn = CreateMenuButton("QuitButton", card.transform, "Thoát game", btnDangerSprite,
                Color.white, new Vector2(0f, -154f), new Vector2(320f, 60f), uiFont, 23);

            // B. Thêm nút "Menu chính" vào PausePanel (mở nhẹ chiều cao để không đè nhau)
            Button pauseMenuBtn = null;
            Transform pausePanelTf = hudCanvas.transform.Find("PausePanel");
            if (pausePanelTf != null)
            {
                RectTransform ppRect = pausePanelTf.GetComponent<RectTransform>();
                if (ppRect != null) ppRect.sizeDelta = new Vector2(640f, 560f);

                DestroyChildIfExists(pausePanelTf, "PauseMainMenuButton");
                Transform resumeTf = pausePanelTf.Find("ResumeButton");
                Transform pauseResetTf = pausePanelTf.Find("PauseResetButton");
                if (resumeTf != null) resumeTf.GetComponent<RectTransform>().anchoredPosition = new Vector2(-125f, 118f);
                if (pauseResetTf != null) pauseResetTf.GetComponent<RectTransform>().anchoredPosition = new Vector2(125f, 118f);

                pauseMenuBtn = CreateMenuButton("PauseMainMenuButton", pausePanelTf, "Quay về Menu chính", btnPrimarySprite,
                    new Color(0.32f, 0.42f, 0.56f, 1f), new Vector2(0f, 44f), new Vector2(470f, 56f), uiFont, 22);
                RectTransform pmRect = pauseMenuBtn.GetComponent<RectTransform>();
                pmRect.anchorMin = new Vector2(0.5f, 0f);
                pmRect.anchorMax = new Vector2(0.5f, 0f);
                pmRect.anchoredPosition = new Vector2(0f, 46f);
            }

            // C. HorrorScareOverlay (toàn màn hình, nằm ngay dưới ScreenFadeOverlay)
            DestroyChildIfExists(hudCanvas.transform, "HorrorScareOverlay");
            GameObject horrorGo = new GameObject("HorrorScareOverlay");
            horrorGo.transform.SetParent(hudCanvas.transform, false);
            RectTransform hRect = horrorGo.AddComponent<RectTransform>();
            hRect.anchorMin = Vector2.zero;
            hRect.anchorMax = Vector2.one;
            hRect.offsetMin = Vector2.zero;
            hRect.offsetMax = Vector2.zero;
            Image horrorImg = horrorGo.AddComponent<Image>();
            horrorImg.color = new Color(0.02f, 0f, 0.02f, 0.92f);
            horrorImg.raycastTarget = true;

            Text horrorTxt = CreateText("HorrorScareText", horrorGo.transform, "ĐỪNG QUAY LẠI...", uiFont, 48, FontStyle.Bold,
                new Color(1.0f, 0.24f, 0.20f, 1f), Vector2.zero, new Vector2(1400f, 200f));
            Shadow hShadow = horrorTxt.gameObject.AddComponent<Shadow>();
            hShadow.effectColor = new Color(0f, 0f, 0f, 0.95f);
            hShadow.effectDistance = new Vector2(3f, -3f);
            horrorGo.SetActive(false);

            // Sắp xếp thứ tự tầng UI chuẩn: Gameplay HUD < StatusPanel < MainMenuPanel < PausePanel < HorrorScareOverlay < ScreenFadeOverlay
            Transform fadeTf = hudCanvas.transform.Find("ScreenFadeOverlay");
            int topIndex = fadeTf != null ? fadeTf.GetSiblingIndex() : hudCanvas.transform.childCount - 1;
            menuBg.transform.SetSiblingIndex(Mathf.Max(0, topIndex - 2));
            if (pausePanelTf != null) pausePanelTf.SetSiblingIndex(Mathf.Max(0, topIndex - 1));
            horrorGo.transform.SetSiblingIndex(Mathf.Max(0, topIndex));
            if (fadeTf != null) fadeTf.SetAsLastSibling();

            // Thu thập các cụm HUD gameplay để ẩn lúc ở Main Menu
            var hudGroups = new List<GameObject>();
            string[] hudNames = { "ResetButton", "PauseButton", "ControlsHintBar", "ObjectiveTrackerPanel", "SpeedrunTimerPanel" };
            foreach (string n in hudNames)
            {
                Transform t = hudCanvas.transform.Find(n);
                if (t != null) hudGroups.Add(t.gameObject);
            }

            // Nối toàn bộ vào HudController
            SerializedObject hudSo = new SerializedObject(hud);
            hudSo.FindProperty("mainMenuPanel").objectReferenceValue = menuBg;
            hudSo.FindProperty("mainMenuPlayButton").objectReferenceValue = playBtn;
            hudSo.FindProperty("mainMenuSettingsButton").objectReferenceValue = settingsBtn;
            hudSo.FindProperty("mainMenuQuitButton").objectReferenceValue = quitBtn;
            hudSo.FindProperty("pauseMainMenuButton").objectReferenceValue = pauseMenuBtn;
            hudSo.FindProperty("horrorScareOverlay").objectReferenceValue = horrorImg;
            hudSo.FindProperty("horrorScareText").objectReferenceValue = horrorTxt;
            hudSo.FindProperty("horrorSequenceDuration").floatValue = 2.35f;

            SerializedProperty grpProp = hudSo.FindProperty("gameplayHudGroups");
            grpProp.arraySize = hudGroups.Count;
            for (int i = 0; i < hudGroups.Count; i++)
            {
                grpProp.GetArrayElementAtIndex(i).objectReferenceValue = hudGroups[i];
            }
            hudSo.ApplyModifiedPropertiesWithoutUndo();

            menuBg.SetActive(false);
            if (pausePanelTf != null) pausePanelTf.gameObject.SetActive(false);
        }

        // ============================================================
        // 4. HỖN MANG TÂM LÝ NGÀY 2 (PROPS BAY LOẠN + KHÍ QUYỂN MÉO)
        // ============================================================
        private static void SetupDay2MadnessPropsAndAtmosphere()
        {
            GameObject gameplay = GameObject.Find("Gameplay");
            if (gameplay != null && gameplay.GetComponent<Day2MadnessAtmosphere>() == null)
            {
                gameplay.AddComponent<Day2MadnessAtmosphere>();
            }

            // Chỉ gắn lên các đồ TRANG TRÍ không thuộc tuyến leo chính (bảo đảm Ngày 2 vẫn phá đảo được 100%)
            // Phòng 1: 4 bàn học giữa phòng + 4 ghế + thùng rác + đồng hồ tường quay ngược + bảng đen lắc nhẹ
            AttachMadnessProp("Map/Room1/Desk.004", 1.15f, new Vector3(0.45f, 0.55f, 0.45f), 0.95f, new Vector3(16f, 24f, -14f), true);
            AttachMadnessProp("Map/Room1/Desk.005", 1.55f, new Vector3(0.50f, 0.60f, 0.45f), 1.05f, new Vector3(-18f, 20f, 15f), true);
            AttachMadnessProp("Map/Room1/Desk.006", 0.95f, new Vector3(0.40f, 0.50f, 0.50f), 0.90f, new Vector3(12f, -26f, 18f), true);
            AttachMadnessProp("Map/Room1/Desk.007", 1.35f, new Vector3(0.48f, 0.55f, 0.42f), 1.10f, new Vector3(-14f, -22f, -16f), true);
            AttachMadnessProp("Map/Room1/chair.002", 1.85f, new Vector3(0.65f, 0.70f, 0.65f), 1.20f, new Vector3(32f, -45f, 26f), true);
            AttachMadnessProp("Map/Room1/chair.003", 2.10f, new Vector3(0.65f, 0.75f, 0.60f), 1.15f, new Vector3(-28f, 42f, -30f), true);
            AttachMadnessProp("Map/Room1/chair.004", 1.65f, new Vector3(0.55f, 0.65f, 0.60f), 1.25f, new Vector3(26f, 38f, -22f), true);
            AttachMadnessProp("Map/Room1/chair.005", 1.95f, new Vector3(0.60f, 0.70f, 0.55f), 1.05f, new Vector3(-34f, -36f, 24f), true);
            AttachMadnessProp("Map/Room1/square_bin.001", 1.40f, new Vector3(0.45f, 0.65f, 0.45f), 1.30f, new Vector3(40f, 55f, -30f), true);
            AttachMadnessProp("Map/Room1/clock", 0.0f, new Vector3(0.08f, 0.12f, 0.02f), 1.50f, new Vector3(0f, 0f, -95f), false);
            AttachMadnessProp("Map/Room1/Board.001", 0.08f, new Vector3(0.06f, 0.14f, 0.03f), 0.75f, new Vector3(1.5f, 0f, 2.2f), false);

            // Phòng 2: Bút chì khổng lồ, tấm che bàn trên cao và 3 khối hộp nền cạnh Tea Table
            AttachMadnessProp("Map/Room2/pancil.001", 1.20f, new Vector3(0.55f, 0.85f, 0.55f), 0.85f, new Vector3(10f, 28f, -12f), true);
            AttachMadnessProp("Map/Room2/Table Cover.001", 0.90f, new Vector3(0.45f, 0.65f, 0.45f), 0.75f, new Vector3(6f, 10f, -8f), true);
            AttachMadnessProp("Map/Room2/Cube_8.012", 0.75f, new Vector3(0.30f, 0.60f, 0.30f), 0.90f, new Vector3(12f, -18f, 10f), true);
            AttachMadnessProp("Map/Room2/Cube_8.013", 1.15f, new Vector3(0.35f, 0.70f, 0.35f), 1.05f, new Vector3(-14f, 22f, -12f), true);
            AttachMadnessProp("Map/Room2/Cube_8.014", 0.95f, new Vector3(0.32f, 0.65f, 0.32f), 0.95f, new Vector3(16f, 15f, -14f), true);
        }

        private static void AttachMadnessProp(string path, float lift, Vector3 driftAmp, float speed, Vector3 spin, bool disableCol)
        {
            GameObject go = GameObject.Find(path);
            if (go == null) return;

            Day2MadnessProp prop = go.GetComponent<Day2MadnessProp>();
            if (prop == null) prop = go.AddComponent<Day2MadnessProp>();

            SerializedObject so = new SerializedObject(prop);
            so.FindProperty("floatLiftHeight").floatValue = lift;
            so.FindProperty("driftAmplitude").vector3Value = driftAmp;
            so.FindProperty("driftSpeed").floatValue = speed;
            so.FindProperty("spinDegreesPerSecond").vector3Value = spin;
            so.FindProperty("enableHallucinationTwitch").boolValue = true;
            so.FindProperty("disableColliderInHardMode").boolValue = disableCol;
            so.ApplyModifiedPropertiesWithoutUndo();
        }

        // --- Helpers ---
        private static void DestroyChildIfExists(Transform parent, string name)
        {
            Transform t = parent.Find(name);
            if (t != null) Object.DestroyImmediate(t.gameObject);
        }

        private static Material CreateOrLoadStandardMat(string path, Color color, float metallic, float glossiness)
        {
            Material mat = AssetDatabase.LoadAssetAtPath<Material>(path);
            if (mat == null)
            {
                mat = new Material(Shader.Find("Standard"));
                AssetDatabase.CreateAsset(mat, path);
            }
            mat.color = color;
            mat.SetFloat("_Metallic", metallic);
            mat.SetFloat("_Glossiness", glossiness);
            EditorUtility.SetDirty(mat);
            return mat;
        }

        private static Text CreateText(string name, Transform parent, string content, Font font, int size, FontStyle style, Color color, Vector2 pos, Vector2 sizeDelta)
        {
            GameObject go = new GameObject(name);
            go.transform.SetParent(parent, false);
            RectTransform rt = go.AddComponent<RectTransform>();
            rt.anchorMin = new Vector2(0.5f, 0.5f);
            rt.anchorMax = new Vector2(0.5f, 0.5f);
            rt.anchoredPosition = pos;
            rt.sizeDelta = sizeDelta;
            Text txt = go.AddComponent<Text>();
            txt.font = font;
            txt.fontSize = size;
            txt.fontStyle = style;
            txt.alignment = TextAnchor.MiddleCenter;
            txt.color = color;
            txt.text = content;
            txt.raycastTarget = false;
            return txt;
        }

        private static Button CreateMenuButton(string name, Transform parent, string labelText, Sprite sprite, Color tint, Vector2 pos, Vector2 size, Font font, int fontSize)
        {
            GameObject btnGo = new GameObject(name);
            btnGo.transform.SetParent(parent, false);
            RectTransform rt = btnGo.AddComponent<RectTransform>();
            rt.anchorMin = new Vector2(0.5f, 0.5f);
            rt.anchorMax = new Vector2(0.5f, 0.5f);
            rt.anchoredPosition = pos;
            rt.sizeDelta = size;

            Image img = btnGo.AddComponent<Image>();
            img.sprite = sprite;
            img.type = sprite != null ? Image.Type.Sliced : Image.Type.Simple;
            img.color = tint;

            Button btn = btnGo.AddComponent<Button>();
            ColorBlock cb = btn.colors;
            cb.highlightedColor = new Color(1.10f, 1.10f, 1.10f, 1f);
            cb.pressedColor = new Color(0.82f, 0.82f, 0.82f, 1f);
            btn.colors = cb;

            GameObject lblGo = new GameObject("Label");
            lblGo.transform.SetParent(btnGo.transform, false);
            RectTransform lRect = lblGo.AddComponent<RectTransform>();
            lRect.anchorMin = Vector2.zero;
            lRect.anchorMax = Vector2.one;
            lRect.offsetMin = Vector2.zero;
            lRect.offsetMax = Vector2.zero;

            Text lbl = lblGo.AddComponent<Text>();
            lbl.font = font;
            lbl.fontSize = fontSize;
            lbl.fontStyle = FontStyle.Bold;
            lbl.alignment = TextAnchor.MiddleCenter;
            lbl.color = Color.white;
            lbl.text = labelText;
            Shadow sh = lblGo.AddComponent<Shadow>();
            sh.effectColor = new Color(0f, 0f, 0f, 0.72f);
            sh.effectDistance = new Vector2(1.5f, -1.5f);

            return btn;
        }
    }
}
