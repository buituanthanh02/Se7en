using Se7en.CameraSystem;
using Se7en.Hazards;
using Se7en.UI;
using Se7en.Visuals;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering.PostProcessing;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace Se7en.EditorTools
{
    /// <summary>
    /// Công cụ Editor triển khai phiếu 003 theo từng mốc P0 / P1 / P2 độc lập để commit nhỏ gọn.
    /// </summary>
    public static class Se7enPolish003Setup
    {
        private const string MatFolder = "Assets/_Project/Materials";
        private const string SkyboxMatPath = MatFolder + "/Mat_GradientSkybox.mat";
        private const string WarmBeaconMatPath = MatFolder + "/Mat_WarmBeaconGlow.mat";

        private static readonly Color WarmFinishColor = new Color(1.0f, 0.722f, 0.420f, 1f); // #FFB86B
        private static readonly Color GreenSuccess = new Color(0.180f, 0.902f, 0.482f, 1f);    // #2EE67B

        [MenuItem("Tools/Se7en/003 Step 1 - P0 Mouse Skybox")]
        public static void ApplyP0MouseAndSkybox()
        {
            // 1. P0: Đặt mặc định chuột = Hold chuột trái xoay cam (đúng PDF đề gốc)
            ThirdPersonFreeCamera freeCam = Object.FindObjectOfType<ThirdPersonFreeCamera>();
            if (freeCam != null)
            {
                SerializedObject so = new SerializedObject(freeCam);
                so.FindProperty("requireHoldLeftMouse").boolValue = true;
                so.ApplyModifiedPropertiesWithoutUndo();
            }

            // 2. P0: Gradient Skybox chiều ấm (#1B2A4A -> #F2A65A, exposure <= 1.1)
            Shader skyShader = Shader.Find("Se7en/GradientSkybox");
            if (skyShader != null)
            {
                Material skyMat = AssetDatabase.LoadAssetAtPath<Material>(SkyboxMatPath);
                if (skyMat == null)
                {
                    skyMat = new Material(skyShader);
                    AssetDatabase.CreateAsset(skyMat, SkyboxMatPath);
                }
                else
                {
                    skyMat.shader = skyShader;
                }

                skyMat.SetColor("_TopColor", new Color(0.106f, 0.165f, 0.290f, 1f));     // #1B2A4A
                skyMat.SetColor("_HorizonColor", new Color(0.949f, 0.651f, 0.353f, 1f)); // #F2A65A
                skyMat.SetColor("_BottomColor", new Color(0.075f, 0.098f, 0.145f, 1f));
                skyMat.SetFloat("_HorizonPower", 2.2f);
                skyMat.SetFloat("_Exposure", 1.02f);
                EditorUtility.SetDirty(skyMat);

                RenderSettings.skybox = skyMat;
                DynamicGI.UpdateEnvironment();
            }
            else
            {
                Debug.LogError("[Se7en003-P0] Không tìm thấy shader Se7en/GradientSkybox!");
            }

            Scene scene = SceneManager.GetActiveScene();
            EditorSceneManager.MarkSceneDirty(scene);
            EditorSceneManager.SaveScene(scene);
            AssetDatabase.SaveAssets();
            Debug.Log("[Se7en003-P0] Hoàn tất P0: Chuột mặc định Hold chuột trái (Tab đổi 360°) + Gradient Skybox chiều ấm.");
        }

        [MenuItem("Tools/Se7en/003 Step 2 - P1 Finish Vista")]
        public static void ApplyP1FinishVista()
        {
            GameObject gameplay = GameObject.Find("Gameplay");
            if (gameplay == null)
            {
                Debug.LogError("[Se7en003-P1Vista] Không tìm thấy Gameplay root!");
                return;
            }

            Transform finishRoot = gameplay.transform.Find("FinishGate_Visual");
            Transform goalZone = gameplay.transform.Find("Room2_VentGoal");
            if (finishRoot == null || goalZone == null)
            {
                Debug.LogError("[Se7en003-P1Vista] Không tìm thấy FinishGate_Visual hoặc Room2_VentGoal!");
                return;
            }

            Transform pad = finishRoot.Find("FinishPad");
            Material matDarkMetal = pad != null && pad.GetComponent<Renderer>() != null
                ? pad.GetComponent<Renderer>().sharedMaterial
                : AssetDatabase.LoadAssetAtPath<Material>(MatFolder + "/Mat_DarkMetal.mat");
            Material matGreenGlow = AssetDatabase.LoadAssetAtPath<Material>(MatFolder + "/Mat_SuccessGreenGlow.mat");
            Material matWarmGlow = CreateOrUpdateWarmGlowMaterial();

            // 1. Dời toàn bộ cụm FINISH + GoalZone (giữ nguyên tên object & fileID) ra xa miệng ống gió Cube_8.059 (x = 1.42) ~10.9m
            Vector3 newFinishPos = new Vector3(-9.50f, 6.38f, 22.34f);
            finishRoot.position = newFinishPos;
            goalZone.position = newFinishPos + new Vector3(-0.45f, 1.52f, 0f);

            BoxCollider goalCol = goalZone.GetComponent<BoxCollider>();
            if (goalCol != null)
            {
                goalCol.isTrigger = true;
                goalCol.size = new Vector3(2.4f, 3.2f, 3.2f);
                goalCol.center = Vector3.zero;
            }

            // 2. Mở rộng sàn đích thành quảng trường >= 4x4m (5.4 x 5.4m, mặt trên y = 6.50 khớp mặt sàn Vent 2)
            if (pad != null)
            {
                pad.localPosition = Vector3.zero;
                pad.localScale = new Vector3(5.4f, 0.24f, 5.4f);
                BoxCollider padCol = pad.GetComponent<BoxCollider>();
                if (padCol == null) pad.gameObject.AddComponent<BoxCollider>();
            }

            SetChildTransform(finishRoot, "PadGlowCenter", new Vector3(-0.10f, 0.13f, 0f), new Vector3(4.2f, 0.03f, 4.2f));
            SetChildTransform(finishRoot, "PadTrimNorth", new Vector3(0f, 0.13f, 2.62f), new Vector3(5.4f, 0.06f, 0.14f));
            SetChildTransform(finishRoot, "PadTrimSouth", new Vector3(0f, 0.13f, -2.62f), new Vector3(5.4f, 0.06f, 0.14f));
            SetChildTransform(finishRoot, "PadTrimWest", new Vector3(-2.62f, 0.13f, 0f), new Vector3(0.14f, 0.06f, 5.4f));

            // 3. Dựng cầu nối liền mạch từ miệng ống Cube_8.059 (x = +1.55) tới mép quảng trường (x = -6.85) — có BoxCollider vững chắc
            GameObject walkway = FindOrCreateCube(finishRoot, "FinishWalkway", true, matDarkMetal);
            walkway.transform.localPosition = new Vector3(6.85f, 0f, 0f);
            walkway.transform.localScale = new Vector3(8.45f, 0.24f, 2.80f);

            // 2 thanh viền sàn + 2 dải đèn dẫn đường (KHÔNG collider) chạy từ miệng ống vào quảng trường FINISH
            GameObject curbN = FindOrCreateCube(finishRoot, "FinishWalkway_CurbNorth", false, matDarkMetal);
            curbN.transform.localPosition = new Vector3(6.85f, 0.16f, 1.38f);
            curbN.transform.localScale = new Vector3(8.45f, 0.14f, 0.14f);

            GameObject curbS = FindOrCreateCube(finishRoot, "FinishWalkway_CurbSouth", false, matDarkMetal);
            curbS.transform.localPosition = new Vector3(6.85f, 0.16f, -1.38f);
            curbS.transform.localScale = new Vector3(8.45f, 0.14f, 0.14f);

            GameObject guideN = FindOrCreateCube(finishRoot, "FinishWalkway_GuideNorth", false, matWarmGlow);
            guideN.transform.localPosition = new Vector3(6.85f, 0.145f, 1.12f);
            guideN.transform.localScale = new Vector3(8.20f, 0.03f, 0.10f);

            GameObject guideS = FindOrCreateCube(finishRoot, "FinishWalkway_GuideSouth", false, matWarmGlow);
            guideS.transform.localPosition = new Vector3(6.85f, 0.145f, -1.12f);
            guideS.transform.localScale = new Vector3(8.20f, 0.03f, 0.10f);

            // Viền nối phía Đông của quảng trường hai bên lối vào (không chặn đường đi)
            GameObject trimEN = FindOrCreateCube(finishRoot, "PadTrimEastNorth", false, matGreenGlow);
            trimEN.transform.localPosition = new Vector3(2.62f, 0.13f, 2.02f);
            trimEN.transform.localScale = new Vector3(0.14f, 0.06f, 1.32f);

            GameObject trimES = FindOrCreateCube(finishRoot, "PadTrimEastSouth", false, matGreenGlow);
            trimES.transform.localPosition = new Vector3(2.62f, 0.13f, -2.02f);
            trimES.transform.localScale = new Vector3(0.14f, 0.06f, 1.32f);

            // 4. Đèn ấm #FFB86B phong cách Little Nightmares II chiếu quảng trường đích (range ~6.5m, intensity ~1.3)
            Transform warmLightTf = finishRoot.Find("Light_FinishWarmBeacon");
            GameObject warmLightObj = warmLightTf != null ? warmLightTf.gameObject : new GameObject("Light_FinishWarmBeacon");
            warmLightObj.transform.SetParent(finishRoot, false);
            warmLightObj.transform.localPosition = new Vector3(1.15f, 2.45f, 0f);
            Light warmLight = warmLightObj.GetComponent<Light>();
            if (warmLight == null) warmLight = warmLightObj.AddComponent<Light>();
            warmLight.type = LightType.Point;
            warmLight.color = WarmFinishColor;
            warmLight.intensity = 1.30f;
            warmLight.range = 6.50f;
            warmLight.shadows = LightShadows.None;

            // Điều chỉnh nhẹ đèn xanh vòm cổng để hài hòa với đèn ấm #FFB86B
            Transform archLightTf = finishRoot.Find("Light_FinishArchGlow");
            if (archLightTf != null)
            {
                Light archLight = archLightTf.GetComponent<Light>();
                if (archLight != null)
                {
                    archLight.color = GreenSuccess;
                    archLight.intensity = 2.1f;
                    archLight.range = 8.5f;
                }
            }

            Scene scene = SceneManager.GetActiveScene();
            EditorSceneManager.MarkSceneDirty(scene);
            EditorSceneManager.SaveScene(scene);
            AssetDatabase.SaveAssets();
            Debug.Log("[Se7en003-P1Vista] Hoàn tất Finish Vista: dời FINISH ra x=-9.50, cầu nối 8.45m + quảng trường 5.4x5.4m + 2 dải dẫn đường + đèn ấm #FFB86B.");
        }

        [MenuItem("Tools/Se7en/003 Step 3 - P1 DropShadow DeathFX")]
        public static void ApplyP1DropShadowAndDeathFeedback()
        {
            // 1. Gắn DropShadowRing vào Prefab Player_Char9 để scene & prefab đồng bộ
            const string playerPrefabPath = "Assets/_Project/Prefabs/Player_Char9.prefab";
            GameObject prefabAsset = AssetDatabase.LoadAssetAtPath<GameObject>(playerPrefabPath);
            if (prefabAsset != null)
            {
                GameObject contents = PrefabUtility.LoadPrefabContents(playerPrefabPath);
                if (contents.GetComponent<DropShadowRing>() == null)
                {
                    contents.AddComponent<DropShadowRing>();
                }
                PrefabUtility.SaveAsPrefabAsset(contents, playerPrefabPath);
                PrefabUtility.UnloadPrefabContents(contents);
            }

            // Đảm bảo instance trên scene có DropShadowRing & nối PostProcessVolume cho PlayerHealth
            PlayerHealth health = Object.FindObjectOfType<PlayerHealth>();
            PostProcessVolume ppv = Object.FindObjectOfType<PostProcessVolume>();
            if (health != null)
            {
                if (health.GetComponent<DropShadowRing>() == null)
                {
                    health.gameObject.AddComponent<DropShadowRing>();
                }

                if (ppv != null)
                {
                    SerializedObject hSo = new SerializedObject(health);
                    hSo.FindProperty("postProcessVolume").objectReferenceValue = ppv;
                    hSo.ApplyModifiedPropertiesWithoutUndo();
                }
            }

            // 2. Tạo DeathFlashOverlay trên HUD_Canvas (raycastTarget = false, nằm dưới các panel/nút)
            GameObject hudCanvas = GameObject.Find("HUD_Canvas");
            HudController hud = Object.FindObjectOfType<HudController>();
            if (hudCanvas != null && hud != null)
            {
                Transform existing = hudCanvas.transform.Find("DeathFlashOverlay");
                GameObject overlayObj = existing != null ? existing.gameObject : new GameObject("DeathFlashOverlay");
                overlayObj.transform.SetParent(hudCanvas.transform, false);
                overlayObj.transform.SetSiblingIndex(0);

                RectTransform rect = overlayObj.GetComponent<RectTransform>();
                if (rect == null) rect = overlayObj.AddComponent<RectTransform>();
                rect.anchorMin = Vector2.zero;
                rect.anchorMax = Vector2.one;
                rect.offsetMin = Vector2.zero;
                rect.offsetMax = Vector2.zero;

                Image img = overlayObj.GetComponent<Image>();
                if (img == null) img = overlayObj.AddComponent<Image>();
                img.color = new Color(1.0f, 0.231f, 0.188f, 0f);
                img.raycastTarget = false;
                img.enabled = false;

                SerializedObject hudSo = new SerializedObject(hud);
                hudSo.FindProperty("deathFlashOverlay").objectReferenceValue = img;
                hudSo.ApplyModifiedPropertiesWithoutUndo();
            }

            Scene scene = SceneManager.GetActiveScene();
            EditorSceneManager.MarkSceneDirty(scene);
            EditorSceneManager.SaveScene(scene);
            AssetDatabase.SaveAssets();
            Debug.Log("[Se7en003-P1Feel] Hoàn tất DropShadowRing (Player_Char9) & Death Feedback (Flash đỏ + Slow-mo + Vignette/Desaturation).");
        }

        private static Material CreateOrUpdateWarmGlowMaterial()
        {
            Material mat = AssetDatabase.LoadAssetAtPath<Material>(WarmBeaconMatPath);
            if (mat == null)
            {
                mat = new Material(Shader.Find("Standard"));
                AssetDatabase.CreateAsset(mat, WarmBeaconMatPath);
            }
            mat.color = WarmFinishColor;
            mat.SetFloat("_Metallic", 0.05f);
            mat.SetFloat("_Glossiness", 0.72f);
            mat.EnableKeyword("_EMISSION");
            mat.SetColor("_EmissionColor", WarmFinishColor * 2.0f);
            EditorUtility.SetDirty(mat);
            return mat;
        }

        private static GameObject FindOrCreateCube(Transform parent, string name, bool keepCollider, Material mat)
        {
            Transform existing = parent.Find(name);
            GameObject go;
            if (existing != null)
            {
                go = existing.gameObject;
            }
            else
            {
                go = GameObject.CreatePrimitive(PrimitiveType.Cube);
                go.name = name;
                go.transform.SetParent(parent, false);
            }

            Collider col = go.GetComponent<Collider>();
            if (!keepCollider && col != null)
            {
                Object.DestroyImmediate(col);
            }
            else if (keepCollider && col == null)
            {
                go.AddComponent<BoxCollider>();
            }

            Renderer r = go.GetComponent<Renderer>();
            if (r != null && mat != null) r.sharedMaterial = mat;
            return go;
        }

        private static void SetChildTransform(Transform parent, string childName, Vector3 localPos, Vector3 localScale)
        {
            Transform child = parent.Find(childName);
            if (child == null) return;
            child.localPosition = localPos;
            child.localScale = localScale;
        }
    }
}
