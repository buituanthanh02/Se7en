using Se7en.Hazards;
using Se7en.Interaction;
using Se7en.Player;
using Se7en.UI;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace Se7en.EditorTools
{
    /// <summary>
    /// Công cụ Editor sửa hitbox Player_Char9, gắn toàn bộ hệ thống tương tác (4 cửa ống thông gió,
    /// nút bấm + 3 bậc platform thu gọn phòng 2), bẫy + vực Death, vùng đích cuối ống thông gió phòng 2 và HUD.
    /// </summary>
    public static class Se7enGameplaySetup
    {
        private const string PlayerPrefabPath = "Assets/_Project/Prefabs/Player_Char9.prefab";
        private const string TrapMaterialPath = "Assets/_Project/Materials/TrapHazardMat.mat";

        [MenuItem("Tools/Se7en/Setup Full Gameplay & Fix Hitbox")]
        public static void RunFullSetup()
        {
            UpdatePlayerPrefabHitboxAndComponents();
            WireMapInteractables();
            CreateHazardsAndGoal();
            CreateHudCanvas();
            EnsureSceneInBuildSettings();

            Scene scene = SceneManager.GetActiveScene();
            EditorSceneManager.MarkSceneDirty(scene);
            EditorSceneManager.SaveScene(scene);
            AssetDatabase.SaveAssets();

            Debug.Log("[Se7enGameplaySetup] Hoàn tất fix hitbox Char9, gắn 4 cửa vent, nút bấm + 3 platform thu gọn, bẫy/vực, đích và HUD.");
        }

        private static void UpdatePlayerPrefabHitboxAndComponents()
        {
            GameObject prefabContents = PrefabUtility.LoadPrefabContents(PlayerPrefabPath);
            if (prefabContents == null)
            {
                Debug.LogError("[Se7enGameplaySetup] Không tìm thấy " + PlayerPrefabPath);
                return;
            }

            // Chỉnh CharacterController bao gọn thân + chân Char9 để không bị xuyên mép bàn/ghế.
            CharacterController cc = prefabContents.GetComponent<CharacterController>();
            if (cc != null)
            {
                cc.height = 1.65f;
                cc.radius = 0.42f;
                cc.center = new Vector3(0f, 0.825f, 0f);
                cc.skinWidth = 0.05f;
                cc.stepOffset = 0.35f;
                cc.slopeLimit = 50f;
            }

            PlayerMovement movement = prefabContents.GetComponent<PlayerMovement>();
            PlayerAnimation anim = prefabContents.GetComponent<PlayerAnimation>();

            PlayerInteractor interactor = prefabContents.GetComponent<PlayerInteractor>();
            if (interactor == null)
            {
                interactor = prefabContents.AddComponent<PlayerInteractor>();
            }
            SerializedObject interactorSo = new SerializedObject(interactor);
            interactorSo.FindProperty("interactRadius").floatValue = 3.2f;
            interactorSo.FindProperty("playerAnimation").objectReferenceValue = anim;
            interactorSo.FindProperty("playerMovement").objectReferenceValue = movement;
            interactorSo.ApplyModifiedPropertiesWithoutUndo();

            PlayerHealth health = prefabContents.GetComponent<PlayerHealth>();
            if (health == null)
            {
                health = prefabContents.AddComponent<PlayerHealth>();
            }
            SerializedObject healthSo = new SerializedObject(health);
            healthSo.FindProperty("playerMovement").objectReferenceValue = movement;
            healthSo.FindProperty("playerAnimation").objectReferenceValue = anim;
            healthSo.ApplyModifiedPropertiesWithoutUndo();

            PrefabUtility.SaveAsPrefabAsset(prefabContents, PlayerPrefabPath);
            PrefabUtility.UnloadPrefabContents(prefabContents);
        }

        private static void WireMapInteractables()
        {
            // 4 cửa ống thông gió (2 cửa phòng 1, 2 cửa phòng 2)
            AttachVentDoor("Map/Room1/Cube_004", "Mở cửa ống gió", new Vector3(0f, 2.7f, 0f));
            AttachVentDoor("Map/Room1/Cube_004_1.001", "Mở cửa ống gió", new Vector3(0f, 2.7f, 0f));
            AttachVentDoor("Map/Room2/Cube_8.058", "Mở cửa ống gió", new Vector3(0f, 2.7f, 0f));
            AttachVentDoor("Map/Room2/Cube_8.059", "Mở cửa cuối", new Vector3(0f, 2.7f, 0f));

            // 3 bậc platform thu gọn phòng 2
            RetractablePlatform p1 = AttachRetractablePlatform("Map/Room2/Cube_8.062", new Vector3(0f, 0f, -1.75f), 0.0f);
            RetractablePlatform p2 = AttachRetractablePlatform("Map/Room2/Cube_8.063", new Vector3(0f, 0f, -1.75f), 0.15f);
            RetractablePlatform p3 = AttachRetractablePlatform("Map/Room2/Cube_8.064", new Vector3(0f, 0f, -1.75f), 0.30f);

            // Nút bấm mở 3 platform phòng 2
            GameObject btnObj = GameObject.Find("Map/Room2/Cube_8.060");
            if (btnObj != null)
            {
                PlatformButton btn = btnObj.GetComponent<PlatformButton>();
                if (btn == null)
                {
                    btn = btnObj.AddComponent<PlatformButton>();
                }

                SerializedObject btnSo = new SerializedObject(btn);
                btnSo.FindProperty("promptLabel").stringValue = "Bấm nút mở Platform";
                SerializedProperty arr = btnSo.FindProperty("targetPlatforms");
                arr.arraySize = 3;
                arr.GetArrayElementAtIndex(0).objectReferenceValue = p1;
                arr.GetArrayElementAtIndex(1).objectReferenceValue = p2;
                arr.GetArrayElementAtIndex(2).objectReferenceValue = p3;
                btnSo.ApplyModifiedPropertiesWithoutUndo();
            }
            else
            {
                Debug.LogWarning("[Se7enGameplaySetup] Không tìm thấy Map/Room2/Cube_8.060");
            }
        }

        private static void AttachVentDoor(string scenePath, string label, Vector3 openOffset)
        {
            GameObject obj = GameObject.Find(scenePath);
            if (obj == null)
            {
                Debug.LogWarning("[Se7enGameplaySetup] Không tìm thấy cửa: " + scenePath);
                return;
            }

            VentDoor door = obj.GetComponent<VentDoor>();
            if (door == null)
            {
                door = obj.AddComponent<VentDoor>();
            }

            SerializedObject so = new SerializedObject(door);
            so.FindProperty("promptLabel").stringValue = label;
            so.FindProperty("openWorldOffset").vector3Value = openOffset;
            so.FindProperty("blockingCollider").objectReferenceValue = obj.GetComponent<Collider>();
            so.ApplyModifiedPropertiesWithoutUndo();
        }

        private static RetractablePlatform AttachRetractablePlatform(string scenePath, Vector3 retractedOffset, float delay)
        {
            GameObject obj = GameObject.Find(scenePath);
            if (obj == null)
            {
                Debug.LogWarning("[Se7enGameplaySetup] Không tìm thấy platform: " + scenePath);
                return null;
            }

            RetractablePlatform plat = obj.GetComponent<RetractablePlatform>();
            if (plat == null)
            {
                plat = obj.AddComponent<RetractablePlatform>();
            }

            SerializedObject so = new SerializedObject(plat);
            so.FindProperty("retractedWorldOffset").vector3Value = retractedOffset;
            so.FindProperty("extendDelay").floatValue = delay;
            so.ApplyModifiedPropertiesWithoutUndo();
            return plat;
        }

        private static void CreateHazardsAndGoal()
        {
            GameObject oldGroup = GameObject.Find("Gameplay");
            if (oldGroup != null)
            {
                Object.DestroyImmediate(oldGroup);
            }

            GameObject group = new GameObject("Gameplay");

            // 1. Vùng vực (rơi xuống sàn phòng 2 -> Death)
            GameObject fallPit = new GameObject("Room2_FallPit");
            fallPit.transform.SetParent(group.transform, false);
            fallPit.transform.position = new Vector3(27.5f, 1.35f, 0.7f);
            BoxCollider pitCol = fallPit.AddComponent<BoxCollider>();
            pitCol.size = new Vector3(20f, 1.0f, 38f);
            pitCol.isTrigger = true;
            fallPit.AddComponent<HazardZone>();

            // 2. Bẫy vật lý nhìn thấy rõ trên đường vượt phòng 2 (chạm -> Death, nhảy Space để vượt qua)
            Material trapMat = CreateOrLoadTrapMaterial();
            CreateVisibleTrap("Trap_TeaTable", group.transform, new Vector3(33.0f, 9.32f, 2.08f), new Vector3(7.2f, 0.32f, 0.65f), trapMat);
            CreateVisibleTrap("Trap_Table2", group.transform, new Vector3(20.64f, 6.42f, 11.4f), new Vector3(3.5f, 0.32f, 0.65f), trapMat);

            // 3. Vùng đích ở cuối ống thông gió phòng 2 (cạnh Cube_8.059)
            GameObject goalObj = new GameObject("Room2_VentGoal");
            goalObj.transform.SetParent(group.transform, false);
            goalObj.transform.position = new Vector3(2.8f, 7.84f, 22.34f);
            BoxCollider goalCol = goalObj.AddComponent<BoxCollider>();
            goalCol.size = new Vector3(2.8f, 2.6f, 2.6f);
            goalCol.isTrigger = true;
            goalObj.AddComponent<GoalZone>();
        }

        private static Material CreateOrLoadTrapMaterial()
        {
            Material mat = AssetDatabase.LoadAssetAtPath<Material>(TrapMaterialPath);
            if (mat == null)
            {
                Shader shader = Shader.Find("Standard");
                mat = new Material(shader);
                mat.color = new Color(0.92f, 0.16f, 0.14f, 1f);
                mat.EnableKeyword("_EMISSION");
                mat.SetColor("_EmissionColor", new Color(0.65f, 0.08f, 0.05f, 1f));
                AssetDatabase.CreateAsset(mat, TrapMaterialPath);
            }
            return mat;
        }

        private static void CreateVisibleTrap(string name, Transform parent, Vector3 pos, Vector3 size, Material mat)
        {
            GameObject trap = GameObject.CreatePrimitive(PrimitiveType.Cube);
            trap.name = name;
            trap.transform.SetParent(parent, false);
            trap.transform.position = pos;
            trap.transform.localScale = size;

            BoxCollider col = trap.GetComponent<BoxCollider>();
            col.isTrigger = true;

            Renderer rend = trap.GetComponent<Renderer>();
            if (rend != null && mat != null)
            {
                rend.sharedMaterial = mat;
            }

            trap.AddComponent<HazardZone>();
        }

        private static void CreateHudCanvas()
        {
            GameObject oldCanvas = GameObject.Find("HUD_Canvas");
            if (oldCanvas != null)
            {
                Object.DestroyImmediate(oldCanvas);
            }

            // Đảm bảo có EventSystem để bấm chuột trái vào UI icon & nút Reset hoạt động.
            if (Object.FindObjectOfType<EventSystem>() == null)
            {
                GameObject es = new GameObject("EventSystem");
                es.AddComponent<EventSystem>();
                es.AddComponent<StandaloneInputModule>();
            }

            GameObject canvasObj = new GameObject("HUD_Canvas");
            Canvas canvas = canvasObj.AddComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            CanvasScaler scaler = canvasObj.AddComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1920f, 1080f);
            scaler.matchWidthOrHeight = 0.5f;
            canvasObj.AddComponent<GraphicRaycaster>();

            Font uiFont = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            if (uiFont == null)
            {
                uiFont = Resources.GetBuiltinResource<Font>("Arial.ttf");
            }

            // 1. Nút Reset (góc trên bên phải, luôn bấm được)
            Button resetBtn = CreateButton(
                "ResetButton",
                canvasObj.transform,
                "Reset",
                new Vector2(1f, 1f),
                new Vector2(1f, 1f),
                new Vector2(-110f, -55f),
                new Vector2(160f, 56f),
                new Color(0.84f, 0.24f, 0.22f, 0.95f),
                uiFont,
                out _);

            // 2. UI Icon Tương tác (giữa phía dưới, hiện khi đứng gần cửa/nút bấm, bấm chuột trái để tương tác)
            Button interactBtn = CreateButton(
                "InteractIconButton",
                canvasObj.transform,
                "Tương tác",
                new Vector2(0.5f, 0f),
                new Vector2(0.5f, 0f),
                new Vector2(0f, 110f),
                new Vector2(280f, 68f),
                new Color(0.14f, 0.56f, 0.88f, 0.96f),
                uiFont,
                out Text interactLabel);

            // 3. Bảng thông báo trạng thái (Death / Win)
            GameObject statusPanel = new GameObject("StatusPanel");
            statusPanel.transform.SetParent(canvasObj.transform, false);
            RectTransform spRect = statusPanel.AddComponent<RectTransform>();
            spRect.anchorMin = new Vector2(0.5f, 0.5f);
            spRect.anchorMax = new Vector2(0.5f, 0.5f);
            spRect.anchoredPosition = Vector2.zero;
            spRect.sizeDelta = new Vector2(560f, 180f);
            Image spImg = statusPanel.AddComponent<Image>();
            spImg.color = new Color(0.08f, 0.1f, 0.14f, 0.88f);

            GameObject titleObj = new GameObject("StatusText");
            titleObj.transform.SetParent(statusPanel.transform, false);
            RectTransform titleRect = titleObj.AddComponent<RectTransform>();
            titleRect.anchorMin = Vector2.zero;
            titleRect.anchorMax = Vector2.one;
            titleRect.offsetMin = new Vector2(20f, 20f);
            titleRect.offsetMax = new Vector2(-20f, -20f);
            Text statusText = titleObj.AddComponent<Text>();
            statusText.font = uiFont;
            statusText.fontSize = 34;
            statusText.fontStyle = FontStyle.Bold;
            statusText.alignment = TextAnchor.MiddleCenter;
            statusText.color = Color.white;
            statusText.text = "";

            HudController hud = canvasObj.AddComponent<HudController>();
            GameObject player = GameObject.Find("Player_Char9");

            SerializedObject hudSo = new SerializedObject(hud);
            if (player != null)
            {
                hudSo.FindProperty("playerInteractor").objectReferenceValue = player.GetComponent<PlayerInteractor>();
                hudSo.FindProperty("playerHealth").objectReferenceValue = player.GetComponent<PlayerHealth>();
            }
            hudSo.FindProperty("interactButton").objectReferenceValue = interactBtn;
            hudSo.FindProperty("interactButtonLabel").objectReferenceValue = interactLabel;
            hudSo.FindProperty("resetButton").objectReferenceValue = resetBtn;
            hudSo.FindProperty("statusPanel").objectReferenceValue = statusPanel;
            hudSo.FindProperty("statusTitleText").objectReferenceValue = statusText;
            hudSo.ApplyModifiedPropertiesWithoutUndo();
        }

        private static Button CreateButton(
            string name,
            Transform parent,
            string text,
            Vector2 anchorMin,
            Vector2 anchorMax,
            Vector2 anchoredPos,
            Vector2 size,
            Color bgColor,
            Font font,
            out Text labelComponent)
        {
            GameObject btnObj = new GameObject(name);
            btnObj.transform.SetParent(parent, false);
            RectTransform rect = btnObj.AddComponent<RectTransform>();
            rect.anchorMin = anchorMin;
            rect.anchorMax = anchorMax;
            rect.anchoredPosition = anchoredPos;
            rect.sizeDelta = size;

            Image img = btnObj.AddComponent<Image>();
            img.color = bgColor;

            Button btn = btnObj.AddComponent<Button>();
            ColorBlock colors = btn.colors;
            colors.highlightedColor = Color.Lerp(bgColor, Color.white, 0.2f);
            colors.pressedColor = Color.Lerp(bgColor, Color.black, 0.2f);
            btn.colors = colors;

            GameObject txtObj = new GameObject("Label");
            txtObj.transform.SetParent(btnObj.transform, false);
            RectTransform txtRect = txtObj.AddComponent<RectTransform>();
            txtRect.anchorMin = Vector2.zero;
            txtRect.anchorMax = Vector2.one;
            txtRect.offsetMin = Vector2.zero;
            txtRect.offsetMax = Vector2.zero;

            labelComponent = txtObj.AddComponent<Text>();
            labelComponent.font = font;
            labelComponent.fontSize = 26;
            labelComponent.fontStyle = FontStyle.Bold;
            labelComponent.alignment = TextAnchor.MiddleCenter;
            labelComponent.color = Color.white;
            labelComponent.text = text;

            return btn;
        }

        private static void EnsureSceneInBuildSettings()
        {
            string scenePath = SceneManager.GetActiveScene().path;
            if (string.IsNullOrEmpty(scenePath))
            {
                return;
            }

            EditorBuildSettingsScene[] existing = EditorBuildSettings.scenes;
            for (int i = 0; i < existing.Length; i++)
            {
                if (existing[i].path == scenePath)
                {
                    return;
                }
            }

            EditorBuildSettingsScene[] updated = new EditorBuildSettingsScene[existing.Length + 1];
            existing.CopyTo(updated, 0);
            updated[existing.Length] = new EditorBuildSettingsScene(scenePath, true);
            EditorBuildSettings.scenes = updated;
        }
    }
}
