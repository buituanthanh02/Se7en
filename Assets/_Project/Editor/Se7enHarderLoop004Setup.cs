using Se7en.Gameplay;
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
    /// Công cụ Editor triển khai phiếu 004 (Harder Loop) theo từng mốc commit nhỏ [004-P0] / [004-P1] / [004-P2].
    /// </summary>
    public static class Se7enHarderLoop004Setup
    {
        private const string PrefabHazardFolder = "Assets/_Project/Prefabs/Hazards";
        private const string MovingHazardPrefabPath = PrefabHazardFolder + "/MovingHazard_LaserBar.prefab";
        private const string PulsingHazardPrefabPath = PrefabHazardFolder + "/PulsingHazard_LaserStrip.prefab";
        private const string MatFolder = "Assets/_Project/Materials";

        private static readonly Color RedDanger = new Color(1.0f, 0.23f, 0.19f, 1f);

        [MenuItem("Tools/Se7en/004 Step 1 - P0 Moving Hazards")]
        public static void ApplyP0MovingHazards()
        {
            EnsureFolders();

            GameObject gameplay = GameObject.Find("Gameplay");
            if (gameplay == null)
            {
                Debug.LogError("[Se7en004-P0] Không tìm thấy Gameplay root!");
                return;
            }

            // Gắn GameModeController ngay trên Gameplay root để luôn chạy ở ExecutionOrder -500
            if (gameplay.GetComponent<GameModeController>() == null)
            {
                gameplay.AddComponent<GameModeController>();
            }

            GameObject prefab = CreateOrUpdateMovingHazardPrefab();
            Material matDarkMetal = AssetDatabase.LoadAssetAtPath<Material>(MatFolder + "/Mat_DarkMetal.mat");
            Material matStripe = AssetDatabase.LoadAssetAtPath<Material>(MatFolder + "/Mat_HazardStripe.mat");

            // 1. P0 Hazard động #1: Quét chậm trên Table 2 .001 (giữa cửa Vent 1 và nút Cyan — đọc rõ ngay khi sang Phòng 2)
            SpawnOrUpdateMovingHazard(
                gameplay.transform,
                prefab,
                "MovingHazard_Room2_Table1",
                new Vector3(20.04f, 5.66f, -15.20f),
                new Vector3(4.15f, 0.24f, 0.28f),
                Vector3.forward,
                amplitude: 1.25f,
                cyclePeriod: 3.60f,
                phaseOffset: 0.0f,
                onlyInHardMode: false,
                hardSpeedMult: 1.30f);
            BuildTrackRails(gameplay.transform, "MovingHazard_Room2_Table1_Rails", new Vector3(20.04f, 5.49f, -15.20f), 4.15f, 2.75f, matDarkMetal, matStripe, false);

            // 2. P0 Hazard động #2: Quét chậm trên mặt bàn rộng Tea Table (trước khung nâu, dễ canh nhảy từ xa)
            SpawnOrUpdateMovingHazard(
                gameplay.transform,
                prefab,
                "MovingHazard_Room2_TeaTable",
                new Vector3(33.00f, 9.34f, 0.05f),
                new Vector3(6.80f, 0.26f, 0.30f),
                Vector3.forward,
                amplitude: 1.15f,
                cyclePeriod: 3.40f,
                phaseOffset: 0.35f,
                onlyInHardMode: false,
                hardSpeedMult: 1.30f);
            BuildTrackRails(gameplay.transform, "MovingHazard_Room2_TeaTable_Rails", new Vector3(33.00f, 9.17f, 0.05f), 6.80f, 2.55f, matDarkMetal, matStripe, false);

            SaveSceneAndAssets();
            Debug.Log("[Se7en004-P0] Hoàn tất Step 1: Prefab MovingHazard_LaserBar + 2 hazard động Phòng 2 (Table 2 .001 & Tea Table) kèm ray dẫn hướng.");
        }

        [MenuItem("Tools/Se7en/004 Step 2 - P0 FakeWin UI")]
        public static void ApplyP0FakeWinUi()
        {
            GameObject hudCanvas = GameObject.Find("HUD_Canvas");
            HudController hud = Object.FindObjectOfType<HudController>();
            if (hudCanvas == null || hud == null)
            {
                Debug.LogError("[Se7en004-P0FakeWin] Không tìm thấy HUD_Canvas hoặc HudController!");
                return;
            }

            Transform statusPanelTf = hudCanvas.transform.Find("StatusPanel");
            if (statusPanelTf == null)
            {
                Debug.LogError("[Se7en004-P0FakeWin] Không tìm thấy StatusPanel!");
                return;
            }

            // Mở rộng nhẹ StatusPanel để chứa thoải mái 2 nút song song (Reset + nút to "Vào Ngày 2 →")
            RectTransform spRect = statusPanelTf.GetComponent<RectTransform>();
            if (spRect != null)
            {
                spRect.sizeDelta = new Vector2(680f, 300f);
            }

            Transform statusTextTf = statusPanelTf.Find("StatusText");
            if (statusTextTf != null)
            {
                RectTransform stRect = statusTextTf.GetComponent<RectTransform>();
                stRect.anchoredPosition = new Vector2(0f, 44f);
                stRect.sizeDelta = new Vector2(620f, 150f);
                Text st = statusTextTf.GetComponent<Text>();
                if (st != null)
                {
                    st.fontSize = 31;
                    st.lineSpacing = 1.15f;
                }
            }

            Transform resetBtnTf = statusPanelTf.Find("StatusResetButton");
            Text resetBtnLabel = null;
            if (resetBtnTf != null)
            {
                RectTransform rbRect = resetBtnTf.GetComponent<RectTransform>();
                rbRect.anchoredPosition = new Vector2(0f, 54f);
                rbRect.sizeDelta = new Vector2(250f, 62f);
                resetBtnLabel = resetBtnTf.GetComponentInChildren<Text>(true);
            }

            // Tạo nút nổi bật "Vào Ngày 2 →" màu vàng-cam rực rỡ nằm bên phải Reset
            Transform oldDay2 = statusPanelTf.Find("StatusDay2Button");
            if (oldDay2 != null) Object.DestroyImmediate(oldDay2.gameObject);

            Sprite btnSprite = AssetDatabase.LoadAssetAtPath<Sprite>("Assets/_Project/UI/Sprites/UI_Btn_Primary.png");
            Font uiFont = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            if (uiFont == null) uiFont = Resources.GetBuiltinResource<Font>("Arial.ttf");

            GameObject day2Obj = new GameObject("StatusDay2Button");
            day2Obj.transform.SetParent(statusPanelTf, false);
            RectTransform dRect = day2Obj.AddComponent<RectTransform>();
            dRect.anchorMin = new Vector2(0.5f, 0f);
            dRect.anchorMax = new Vector2(0.5f, 0f);
            dRect.pivot = new Vector2(0.5f, 0.5f);
            dRect.anchoredPosition = new Vector2(150f, 54f);
            dRect.sizeDelta = new Vector2(290f, 68f);

            Image dImg = day2Obj.AddComponent<Image>();
            dImg.sprite = btnSprite;
            dImg.type = btnSprite != null ? Image.Type.Sliced : Image.Type.Simple;
            dImg.color = new Color(1.0f, 0.68f, 0.14f, 1f);

            Button day2Btn = day2Obj.AddComponent<Button>();
            ColorBlock cb = day2Btn.colors;
            cb.normalColor = Color.white;
            cb.highlightedColor = new Color(1.12f, 1.08f, 0.95f, 1f);
            cb.pressedColor = new Color(0.84f, 0.78f, 0.68f, 1f);
            day2Btn.colors = cb;

            GameObject dLblObj = new GameObject("Label");
            dLblObj.transform.SetParent(day2Obj.transform, false);
            RectTransform dlRect = dLblObj.AddComponent<RectTransform>();
            dlRect.anchorMin = Vector2.zero;
            dlRect.anchorMax = Vector2.one;
            dlRect.offsetMin = Vector2.zero;
            dlRect.offsetMax = Vector2.zero;

            Text day2Label = dLblObj.AddComponent<Text>();
            day2Label.font = uiFont;
            day2Label.fontSize = 25;
            day2Label.fontStyle = FontStyle.Bold;
            day2Label.alignment = TextAnchor.MiddleCenter;
            day2Label.color = Color.white;
            day2Label.text = "Vào Ngày 2 →";

            Shadow dShadow = dLblObj.AddComponent<Shadow>();
            dShadow.effectColor = new Color(0.15f, 0.05f, 0.0f, 0.85f);
            dShadow.effectDistance = new Vector2(1.5f, -1.5f);

            day2Obj.SetActive(false);

            // Đảm bảo ObjectiveTrackerPanel đủ rộng cho prefix "[Ngày 2]" và lấy AccentBar
            Image accentImg = null;
            Transform objPanel = hudCanvas.transform.Find("ObjectiveTrackerPanel");
            if (objPanel != null)
            {
                RectTransform opRect = objPanel.GetComponent<RectTransform>();
                if (opRect != null) opRect.sizeDelta = new Vector2(565f, 48f);
                Transform accentTf = objPanel.Find("AccentBar");
                if (accentTf != null) accentImg = accentTf.GetComponent<Image>();
            }

            // Thu thập 3 đèn cục bộ dùng cho nhấp nháy hù (chỉ chạy 0.65s lúc Fake-Win, không chạy trong gameplay Ngày 2)
            var flickerLights = new System.Collections.Generic.List<Light>();
            GameObject warmBeacon = GameObject.Find("Gameplay/FinishGate_Visual/Light_FinishWarmBeacon");
            if (warmBeacon != null && warmBeacon.GetComponent<Light>() != null) flickerLights.Add(warmBeacon.GetComponent<Light>());
            GameObject archGlow = GameObject.Find("Gameplay/FinishGate_Visual/Light_FinishArchGlow");
            if (archGlow != null && archGlow.GetComponent<Light>() != null) flickerLights.Add(archGlow.GetComponent<Light>());
            GameObject dirLight = GameObject.Find("Directional Light");
            if (dirLight != null && dirLight.GetComponent<Light>() != null) flickerLights.Add(dirLight.GetComponent<Light>());

            SerializedObject hudSo = new SerializedObject(hud);
            hudSo.FindProperty("statusDay2Button").objectReferenceValue = day2Btn;
            hudSo.FindProperty("statusDay2ButtonLabel").objectReferenceValue = day2Label;
            hudSo.FindProperty("statusResetButtonLabel").objectReferenceValue = resetBtnLabel;
            hudSo.FindProperty("objectiveAccentBar").objectReferenceValue = accentImg;
            hudSo.FindProperty("fakeWinScareDelay").floatValue = 1.5f;
            hudSo.FindProperty("scareFlickerDuration").floatValue = 0.65f;
            hudSo.FindProperty("scareShakeDuration").floatValue = 0.65f;
            hudSo.FindProperty("scareShakeMagnitude").floatValue = 0.26f;

            SerializedProperty lightsProp = hudSo.FindProperty("scareFlickerLights");
            lightsProp.arraySize = flickerLights.Count;
            for (int i = 0; i < flickerLights.Count; i++)
            {
                lightsProp.GetArrayElementAtIndex(i).objectReferenceValue = flickerLights[i];
            }
            hudSo.ApplyModifiedPropertiesWithoutUndo();

            // Giữ StatusPanel & PausePanel ẩn gọn trong Edit Mode
            statusPanelTf.gameObject.SetActive(false);
            Transform pausePanelTf = hudCanvas.transform.Find("PausePanel");
            if (pausePanelTf != null) pausePanelTf.gameObject.SetActive(false);

            SaveSceneAndAssets();
            Debug.Log("[Se7en004-P0FakeWin] Hoàn tất Step 2: StatusPanel + nút to 'Vào Ngày 2 →' + " + flickerLights.Count + " đèn hù + Objective AccentBar.");
        }

        [MenuItem("Tools/Se7en/004 Step 3 - P1 Hard Mode")]
        public static void ApplyP1HardModeHazards()
        {
            EnsureFolders();

            GameObject gameplay = GameObject.Find("Gameplay");
            if (gameplay == null)
            {
                Debug.LogError("[Se7en004-P1] Không tìm thấy Gameplay root!");
                return;
            }

            GameObject movingPrefab = AssetDatabase.LoadAssetAtPath<GameObject>(MovingHazardPrefabPath);
            if (movingPrefab == null) movingPrefab = CreateOrUpdateMovingHazardPrefab();
            GameObject pulsingPrefab = CreateOrUpdatePulsingHazardPrefab();

            Material matDarkMetal = AssetDatabase.LoadAssetAtPath<Material>(MatFolder + "/Mat_DarkMetal.mat");
            Material matStripe = AssetDatabase.LoadAssetAtPath<Material>(MatFolder + "/Mat_HazardStripe.mat");

            // 1. Phòng 1 (Ngày 2): Hazard động #1 quét trên sàn trước khu vực leo thùng
            SpawnOrUpdateMovingHazard(
                gameplay.transform,
                movingPrefab,
                "Day2_Room1_FloorSweeper",
                new Vector3(7.20f, 0.85f, -3.50f),
                new Vector3(4.60f, 0.24f, 0.28f),
                Vector3.forward,
                amplitude: 2.00f,
                cyclePeriod: 3.60f,
                phaseOffset: 0.10f,
                onlyInHardMode: true,
                hardSpeedMult: 1.30f);
            BuildTrackRails(gameplay.transform, "Day2_Room1_FloorSweeper_Rails", new Vector3(7.20f, 0.59f, -3.50f), 4.60f, 4.25f, matDarkMetal, matStripe, true);

            // 2. Phòng 1 (Ngày 2): Hazard động #2 quét gọn trên phần trống của Desk.002 (x: 10.05..12.00, tránh Cardboard 3.005 ở x>=12.15)
            SpawnOrUpdateMovingHazard(
                gameplay.transform,
                movingPrefab,
                "Day2_Room1_DeskSweeper",
                new Vector3(11.02f, 3.14f, -5.28f),
                new Vector3(1.90f, 0.22f, 0.24f),
                Vector3.forward,
                amplitude: 0.82f,
                cyclePeriod: 3.50f,
                phaseOffset: 0.55f,
                onlyInHardMode: true,
                hardSpeedMult: 1.30f);
            BuildTrackRails(gameplay.transform, "Day2_Room1_DeskSweeper_Rails", new Vector3(11.02f, 2.94f, -5.28f), 1.90f, 1.88f, matDarkMetal, matStripe, true);

            // 3. Phòng 2 (Ngày 2): Hazard động bổ sung phía sau khung nâu trên Tea Table
            SpawnOrUpdateMovingHazard(
                gameplay.transform,
                movingPrefab,
                "Day2_Room2_TeaTable_RearSweeper",
                new Vector3(33.00f, 9.34f, 4.15f),
                new Vector3(6.80f, 0.26f, 0.30f),
                Vector3.forward,
                amplitude: 1.05f,
                cyclePeriod: 3.50f,
                phaseOffset: 0.70f,
                onlyInHardMode: true,
                hardSpeedMult: 1.30f);
            BuildTrackRails(gameplay.transform, "Day2_Room2_TeaTable_RearSweeper_Rails", new Vector3(33.00f, 9.17f, 4.15f), 6.80f, 2.35f, matDarkMetal, matStripe, true);

            // 4. Phòng 2 (Ngày 2): Sàn tia laser nhấp nháy theo chu kỳ trên Table 2 .002 (giữa Trap_Table2 và cửa Vent 2)
            Transform oldPulse = gameplay.transform.Find("Day2_Room2_PulseLaser_Table2");
            if (oldPulse != null) Object.DestroyImmediate(oldPulse.gameObject);

            GameObject pulseGo = (GameObject)PrefabUtility.InstantiatePrefab(pulsingPrefab, gameplay.transform);
            pulseGo.name = "Day2_Room2_PulseLaser_Table2";
            pulseGo.transform.position = new Vector3(20.64f, 6.44f, 12.95f);
            pulseGo.transform.rotation = Quaternion.identity;
            pulseGo.transform.localScale = new Vector3(3.50f, 0.24f, 0.42f);

            PulsingHazard ph = pulseGo.GetComponent<PulsingHazard>();
            SerializedObject phSo = new SerializedObject(ph);
            phSo.FindProperty("activeDuration").floatValue = 1.60f;
            phSo.FindProperty("inactiveDuration").floatValue = 1.60f;
            phSo.FindProperty("warningDuration").floatValue = 0.65f;
            phSo.FindProperty("phaseOffset").floatValue = 0.20f;
            phSo.FindProperty("onlyInHardMode").boolValue = true;
            phSo.ApplyModifiedPropertiesWithoutUndo();

            // Đế sọc cảnh báo hai đầu cho sàn tia nhấp nháy (ẩn ở Ngày 1 qua HardModeOnlyActivator)
            Transform oldPulseBase = gameplay.transform.Find("Day2_Room2_PulseLaser_Base");
            if (oldPulseBase != null) Object.DestroyImmediate(oldPulseBase.gameObject);
            GameObject pulseBase = new GameObject("Day2_Room2_PulseLaser_Base");
            pulseBase.transform.SetParent(gameplay.transform, false);
            pulseBase.transform.position = new Vector3(20.64f, 6.28f, 12.95f);
            pulseBase.AddComponent<HardModeOnlyActivator>();
            CreateVisualBox(pulseBase.transform, "BaseRail", new Vector3(0f, 0.02f, 0f), new Vector3(3.60f, 0.05f, 0.56f), matDarkMetal);
            CreateVisualBox(pulseBase.transform, "Post_Left", new Vector3(-1.80f, 0.18f, 0f), new Vector3(0.32f, 0.36f, 0.58f), matStripe);
            CreateVisualBox(pulseBase.transform, "Post_Right", new Vector3(1.80f, 0.18f, 0f), new Vector3(0.32f, 0.36f, 0.58f), matStripe);

            SaveSceneAndAssets();
            Debug.Log("[Se7en004-P1] Hoàn tất Step 3: 2 hazard động Ngày 2 Phòng 1 + 1 hazard động & 1 sàn tia nhấp nháy (PulsingHazard) Ngày 2 Phòng 2.");
        }

        [MenuItem("Tools/Se7en/004 Step 4 - P2 Proximity FX")]
        public static void ApplyP2ProximityEffects()
        {
            const string playerPrefabPath = "Assets/_Project/Prefabs/Player_Char9.prefab";
            GameObject prefabAsset = AssetDatabase.LoadAssetAtPath<GameObject>(playerPrefabPath);
            if (prefabAsset != null)
            {
                GameObject contents = PrefabUtility.LoadPrefabContents(playerPrefabPath);
                if (contents.GetComponent<HazardProximityEffect>() == null)
                {
                    contents.AddComponent<HazardProximityEffect>();
                }
                PrefabUtility.SaveAsPrefabAsset(contents, playerPrefabPath);
                PrefabUtility.UnloadPrefabContents(contents);
            }

            PlayerHealth health = Object.FindObjectOfType<PlayerHealth>();
            if (health != null && health.GetComponent<HazardProximityEffect>() == null)
            {
                health.gameObject.AddComponent<HazardProximityEffect>();
            }

            SaveSceneAndAssets();
            Debug.Log("[Se7en004-P2] Hoàn tất Step 4: Gắn HazardProximityEffect lên Player_Char9 prefab & scene instance.");
        }

        private static GameObject CreateOrUpdatePulsingHazardPrefab()
        {
            EnsureFolders();
            Material matRedGlow = AssetDatabase.LoadAssetAtPath<Material>(MatFolder + "/Mat_DangerRedGlow.mat");

            GameObject temp = GameObject.CreatePrimitive(PrimitiveType.Cube);
            temp.name = "PulsingHazard_LaserStrip";
            temp.transform.localScale = Vector3.one;

            BoxCollider col = temp.GetComponent<BoxCollider>();
            col.isTrigger = true;

            Rigidbody rb = temp.AddComponent<Rigidbody>();
            rb.isKinematic = true;
            rb.useGravity = false;

            Renderer rend = temp.GetComponent<Renderer>();
            if (rend != null && matRedGlow != null)
            {
                rend.sharedMaterial = matRedGlow;
            }

            temp.AddComponent<HazardZone>();
            temp.AddComponent<PulsingHazard>();

            GameObject saved = PrefabUtility.SaveAsPrefabAsset(temp, PulsingHazardPrefabPath);
            Object.DestroyImmediate(temp);
            return saved;
        }

        private static void EnsureFolders()
        {
            if (!AssetDatabase.IsValidFolder(PrefabHazardFolder))
            {
                AssetDatabase.CreateFolder("Assets/_Project/Prefabs", "Hazards");
            }
        }

        public static GameObject CreateOrUpdateMovingHazardPrefab()
        {
            EnsureFolders();

            Material matRedGlow = AssetDatabase.LoadAssetAtPath<Material>(MatFolder + "/Mat_DangerRedGlow.mat");
            Material matStripe = AssetDatabase.LoadAssetAtPath<Material>(MatFolder + "/Mat_HazardStripe.mat");

            GameObject temp = GameObject.CreatePrimitive(PrimitiveType.Cube);
            temp.name = "MovingHazard_LaserBar";
            temp.transform.localScale = Vector3.one;

            BoxCollider col = temp.GetComponent<BoxCollider>();
            col.isTrigger = true;

            Rigidbody rb = temp.AddComponent<Rigidbody>();
            rb.isKinematic = true;
            rb.useGravity = false;
            rb.interpolation = RigidbodyInterpolation.Interpolate;

            Renderer rend = temp.GetComponent<Renderer>();
            if (rend != null && matRedGlow != null)
            {
                rend.sharedMaterial = matRedGlow;
            }

            ButtonGlowPulse pulse = temp.AddComponent<ButtonGlowPulse>();
            SerializedObject pSo = new SerializedObject(pulse);
            pSo.FindProperty("glowColor").colorValue = RedDanger;
            pSo.FindProperty("cyclePeriod").floatValue = 0.75f;
            pSo.FindProperty("minIntensity").floatValue = 0.75f;
            pSo.FindProperty("maxIntensity").floatValue = 1.30f;
            pSo.FindProperty("hdrMultiplier").floatValue = 2.0f;
            pSo.ApplyModifiedPropertiesWithoutUndo();

            temp.AddComponent<HazardZone>();
            temp.AddComponent<MovingHazard>();

            // 2 đầu chụp sọc đen-vàng (visual-only, KHÔNG collider) giúp nhìn rõ vật thể chuyển động
            CreateChildCap(temp.transform, "EndCap_Left", new Vector3(-0.5f, 0f, 0f), new Vector3(0.06f, 1.35f, 1.35f), matStripe);
            CreateChildCap(temp.transform, "EndCap_Right", new Vector3(0.5f, 0f, 0f), new Vector3(0.06f, 1.35f, 1.35f), matStripe);

            GameObject saved = PrefabUtility.SaveAsPrefabAsset(temp, MovingHazardPrefabPath);
            Object.DestroyImmediate(temp);
            return saved;
        }

        private static void CreateChildCap(Transform parent, string name, Vector3 localPos, Vector3 localScale, Material mat)
        {
            GameObject cap = GameObject.CreatePrimitive(PrimitiveType.Cube);
            cap.name = name;
            cap.transform.SetParent(parent, false);
            cap.transform.localPosition = localPos;
            cap.transform.localScale = localScale;
            Collider c = cap.GetComponent<Collider>();
            if (c != null) Object.DestroyImmediate(c);
            Renderer r = cap.GetComponent<Renderer>();
            if (r != null && mat != null) r.sharedMaterial = mat;
        }

        public static GameObject SpawnOrUpdateMovingHazard(
            Transform parent,
            GameObject prefab,
            string objName,
            Vector3 worldPos,
            Vector3 worldScale,
            Vector3 moveAxis,
            float amplitude,
            float cyclePeriod,
            float phaseOffset,
            bool onlyInHardMode,
            float hardSpeedMult)
        {
            Transform existing = parent.Find(objName);
            if (existing != null)
            {
                Object.DestroyImmediate(existing.gameObject);
            }

            GameObject go = (GameObject)PrefabUtility.InstantiatePrefab(prefab, parent);
            go.name = objName;
            go.transform.position = worldPos;
            go.transform.rotation = Quaternion.identity;
            go.transform.localScale = worldScale;

            MovingHazard mh = go.GetComponent<MovingHazard>();
            SerializedObject so = new SerializedObject(mh);
            so.FindProperty("moveAxis").vector3Value = moveAxis;
            so.FindProperty("amplitude").floatValue = amplitude;
            so.FindProperty("cyclePeriod").floatValue = cyclePeriod;
            so.FindProperty("phaseOffset").floatValue = phaseOffset;
            so.FindProperty("useSmoothSine").boolValue = true;
            so.FindProperty("onlyInHardMode").boolValue = onlyInHardMode;
            so.FindProperty("hardModeSpeedMultiplier").floatValue = hardSpeedMult;
            so.ApplyModifiedPropertiesWithoutUndo();

            return go;
        }

        public static GameObject BuildTrackRails(
            Transform parent,
            string groupName,
            Vector3 centerOnSurface,
            float barWidthX,
            float travelLengthZ,
            Material railMat,
            Material endCapMat,
            bool onlyInHardMode)
        {
            Transform existing = parent.Find(groupName);
            if (existing != null)
            {
                Object.DestroyImmediate(existing.gameObject);
            }

            GameObject group = new GameObject(groupName);
            group.transform.SetParent(parent, false);
            group.transform.position = centerOnSurface;

            float halfX = barWidthX * 0.5f;
            CreateVisualBox(group.transform, "Rail_Left", new Vector3(-halfX, 0.02f, 0f), new Vector3(0.14f, 0.04f, travelLengthZ), railMat);
            CreateVisualBox(group.transform, "Rail_Right", new Vector3(halfX, 0.02f, 0f), new Vector3(0.14f, 0.04f, travelLengthZ), railMat);

            float halfZ = travelLengthZ * 0.5f;
            CreateVisualBox(group.transform, "Stop_FrontLeft", new Vector3(-halfX, 0.08f, -halfZ), new Vector3(0.22f, 0.14f, 0.16f), endCapMat);
            CreateVisualBox(group.transform, "Stop_FrontRight", new Vector3(halfX, 0.08f, -halfZ), new Vector3(0.22f, 0.14f, 0.16f), endCapMat);
            CreateVisualBox(group.transform, "Stop_BackLeft", new Vector3(-halfX, 0.08f, halfZ), new Vector3(0.22f, 0.14f, 0.16f), endCapMat);
            CreateVisualBox(group.transform, "Stop_BackRight", new Vector3(halfX, 0.08f, halfZ), new Vector3(0.22f, 0.14f, 0.16f), endCapMat);

            if (onlyInHardMode)
            {
                group.AddComponent<HardModeOnlyActivator>();
            }

            return group;
        }

        public static void CreateVisualBox(Transform parent, string name, Vector3 localPos, Vector3 localScale, Material mat)
        {
            GameObject box = GameObject.CreatePrimitive(PrimitiveType.Cube);
            box.name = name;
            box.transform.SetParent(parent, false);
            box.transform.localPosition = localPos;
            box.transform.localScale = localScale;
            Collider col = box.GetComponent<Collider>();
            if (col != null) Object.DestroyImmediate(col);
            Renderer r = box.GetComponent<Renderer>();
            if (r != null && mat != null) r.sharedMaterial = mat;
        }

        public static void SaveSceneAndAssets()
        {
            Scene scene = SceneManager.GetActiveScene();
            EditorSceneManager.MarkSceneDirty(scene);
            EditorSceneManager.SaveScene(scene);
            AssetDatabase.SaveAssets();
        }
    }
}
