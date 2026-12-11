using Se7en.Interaction;
using Se7en.Visuals;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.PostProcessing;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace Se7en.EditorTools
{
    /// <summary>
    /// Công cụ Editor triển khai đầy đủ phiếu 002-visual-polish (V1–V7):
    /// V1: Lighting + Post-Processing (Bloom, ACES Color Grading, Vignette, Ambient Gradient, Fog)
    /// V2: Architectural trim gọn sạch (không sửa đè GraphicAssets)
    /// V3 & V4: Ngôn ngữ màu Cyan #38E8FF (tương tác), Đỏ #FF3B30 (nguy hiểm), Xanh lá #2EE67B (đã mở/đích)
    /// V5: Cổng Chiến thắng Archway phát sáng + FINISH world-space + ambient sparkles
    /// V6: Đèn nội thất ống thông gió, vạch cảnh báo đen-vàng mép vực, LED đỏ/xanh 4 cửa vent
    /// V7: Sửa ControlsHintBar không cắt chữ + thêm keycap badge kiểu Roblox
    /// </summary>
    public static class Se7enVisualPolish002
    {
        private const string SettingsFolder = "Assets/_Project/Settings";
        private const string MatFolder = "Assets/_Project/Materials";
        private const string UiSpriteFolder = "Assets/_Project/UI/Sprites";
        private const string PostProfilePath = SettingsFolder + "/Se7enPostProfile.asset";

        private static readonly Color CyanInteract = new Color(0.22f, 0.91f, 1.0f, 1f);    // #38E8FF
        private static readonly Color RedDanger = new Color(1.0f, 0.23f, 0.19f, 1f);       // #FF3B30
        private static readonly Color GreenSuccess = new Color(0.18f, 0.90f, 0.48f, 1f);   // #2EE67B

        [MenuItem("Tools/Se7en/Apply 002 - Visual Polish")]
        public static void RunVisualPolish()
        {
            EnsureFolders();
            ConfigureHazardTexture();

            GameObject oldRoot = GameObject.Find("VisualPolish_002");
            if (oldRoot != null) Object.DestroyImmediate(oldRoot);
            GameObject polishRoot = new GameObject("VisualPolish_002");

            // Tạo bộ Material chuẩn Built-in RP (Standard)
            Material matDarkMetal = CreateOrLoadStandardMat(MatFolder + "/Mat_DarkMetal.mat", new Color(0.16f, 0.19f, 0.24f), 0.7f, 0.55f, Color.black);
            Material matTrimSlate = CreateOrLoadStandardMat(MatFolder + "/Mat_TrimSlate.mat", new Color(0.20f, 0.27f, 0.36f), 0.15f, 0.35f, Color.black);
            Material matCyanGlow = CreateOrLoadStandardMat(MatFolder + "/Mat_InteractCyan.mat", CyanInteract, 0.1f, 0.6f, CyanInteract * 1.8f);
            Material matRedGlow = CreateOrLoadStandardMat(MatFolder + "/Mat_DangerRedGlow.mat", RedDanger, 0.1f, 0.7f, RedDanger * 2.1f);
            Material matGreenGlow = CreateOrLoadStandardMat(MatFolder + "/Mat_SuccessGreenGlow.mat", GreenSuccess, 0.1f, 0.65f, GreenSuccess * 2.0f);
            Material matPlatformBody = CreateOrLoadStandardMat(MatFolder + "/Mat_PlatformBody.mat", new Color(0.26f, 0.33f, 0.42f), 0.45f, 0.5f, Color.black);
            Material matHazardStripe = CreateOrLoadHazardStripeMat(MatFolder + "/Mat_HazardStripe.mat");
            Material matPitDangerFloor = CreateOrLoadTransparentGlowMat(MatFolder + "/Mat_PitDangerGlow.mat", new Color(0.75f, 0.08f, 0.08f, 0.32f), new Color(0.85f, 0.12f, 0.10f) * 0.9f);
            Material matFinishVeil = CreateOrLoadTransparentGlowMat(MatFolder + "/Mat_FinishVeil.mat", new Color(0.18f, 0.90f, 0.48f, 0.18f), GreenSuccess * 1.1f);

            SetupV1LightingAndPostProcessing(polishRoot.transform);
            SetupV2Room1Trim(polishRoot.transform, matTrimSlate);
            SetupV3V4ButtonPlatformsAndTraps(polishRoot.transform, matDarkMetal, matCyanGlow, matRedGlow, matPlatformBody, matHazardStripe, matPitDangerFloor);
            SetupV5FinishArchway(matDarkMetal, matGreenGlow, matFinishVeil);
            SetupV6VentLightsAndDoorLeds(polishRoot.transform, matDarkMetal, matRedGlow);
            SetupV7HudControlsHintBar();

            Scene scene = SceneManager.GetActiveScene();
            EditorSceneManager.MarkSceneDirty(scene);
            EditorSceneManager.SaveScene(scene);
            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();

            Debug.Log("[Se7enVisualPolish002] Hoàn tất toàn bộ V1–V7 (Lighting, Post-Processing ACES/Bloom, Màu Cyan/Đỏ/Xanh lá, Cổng FINISH Archway, LED 4 cửa, Đèn ống gió & HUD).");
        }

        private static void EnsureFolders()
        {
            if (!AssetDatabase.IsValidFolder(SettingsFolder))
            {
                AssetDatabase.CreateFolder("Assets/_Project", "Settings");
            }
        }

        private static void ConfigureHazardTexture()
        {
            string texPath = MatFolder + "/Tex_HazardStripe.png";
            TextureImporter ti = AssetImporter.GetAtPath(texPath) as TextureImporter;
            if (ti != null && ti.wrapMode != TextureWrapMode.Repeat)
            {
                ti.wrapMode = TextureWrapMode.Repeat;
                ti.SaveAndReimport();
            }
        }

        // ============================================================
        // V1: Lighting, Ambient Gradient, Fog & Post-Processing
        // ============================================================
        private static void SetupV1LightingAndPostProcessing(Transform root)
        {
            // 1. Directional Light ấm, góc nghiêng rõ khối bóng đổ
            GameObject dirLightObj = GameObject.Find("Directional Light");
            if (dirLightObj != null)
            {
                dirLightObj.transform.rotation = Quaternion.Euler(46f, -34f, 0f);
                Light light = dirLightObj.GetComponent<Light>();
                if (light != null)
                {
                    light.color = new Color(1.0f, 0.95f, 0.85f);
                    light.intensity = 1.18f;
                    light.shadows = LightShadows.Soft;
                    light.shadowStrength = 0.72f;
                }
            }

            // 2. Ambient Trilight Gradient + sương mù chiều sâu nhẹ cho Phòng 2
            RenderSettings.ambientMode = AmbientMode.Trilight;
            RenderSettings.ambientSkyColor = new Color(0.54f, 0.68f, 0.86f);
            RenderSettings.ambientEquatorColor = new Color(0.36f, 0.43f, 0.54f);
            RenderSettings.ambientGroundColor = new Color(0.16f, 0.19f, 0.25f);
            RenderSettings.fog = true;
            RenderSettings.fogColor = new Color(0.22f, 0.30f, 0.42f);
            RenderSettings.fogMode = FogMode.ExponentialSquared;
            RenderSettings.fogDensity = 0.0042f;

            // 3. Đèn điểm dẫn đường có chủ đích (Phòng 1 tuyến leo & Phòng 2 khu nút bấm + platform)
            CreatePointLight("Light_Room1_ClimbGuide", root, new Vector3(11.6f, 5.4f, -6.4f), new Color(1.0f, 0.86f, 0.62f), 1.85f, 11f);
            CreatePointLight("Light_Room2_ButtonGuide", root, new Vector3(23.5f, 9.2f, -15.5f), new Color(0.62f, 0.94f, 1.0f), 1.75f, 13f);
            CreatePointLight("Light_Room2_MidPath", root, new Vector3(31.5f, 13.5f, 2.5f), new Color(0.95f, 0.88f, 0.78f), 1.6f, 16f);

            // 4. Post-Processing Profile (Bloom nhẹ + ACES Color Grading + Vignette; tắt AO mặc định)
            PostProcessProfile profile = AssetDatabase.LoadAssetAtPath<PostProcessProfile>(PostProfilePath);
            if (profile != null)
            {
                AssetDatabase.DeleteAsset(PostProfilePath);
            }

            profile = ScriptableObject.CreateInstance<PostProcessProfile>();
            AssetDatabase.CreateAsset(profile, PostProfilePath);

            Bloom bloom = profile.AddSettings<Bloom>();
            bloom.enabled.Override(true);
            bloom.intensity.Override(0.55f);
            bloom.threshold.Override(1.02f);
            bloom.softKnee.Override(0.5f);
            bloom.diffusion.Override(6.5f);

            ColorGrading grading = profile.AddSettings<ColorGrading>();
            grading.enabled.Override(true);
            grading.tonemapper.Override(Tonemapper.ACES);
            grading.temperature.Override(4f);
            grading.saturation.Override(10f);
            grading.contrast.Override(12f);
            grading.postExposure.Override(0.08f);

            Vignette vignette = profile.AddSettings<Vignette>();
            vignette.enabled.Override(true);
            vignette.intensity.Override(0.24f);
            vignette.smoothness.Override(0.42f);

            EditorUtility.SetDirty(profile);

            // Gắn PostProcessLayer lên Main Camera (dùng Everything để không phải sửa TagManager)
            Camera mainCam = Camera.main;
            if (mainCam != null)
            {
                mainCam.allowHDR = true;
                PostProcessLayer ppLayer = mainCam.GetComponent<PostProcessLayer>();
                if (ppLayer == null)
                {
                    ppLayer = mainCam.gameObject.AddComponent<PostProcessLayer>();
                }
                ppLayer.volumeTrigger = mainCam.transform;
                ppLayer.volumeLayer = ~0;
                ppLayer.antialiasingMode = PostProcessLayer.Antialiasing.FastApproximateAntialiasing;
            }

            // Global PostProcessVolume
            GameObject volObj = new GameObject("GlobalPostProcessVolume");
            volObj.transform.SetParent(root, false);
            PostProcessVolume vol = volObj.AddComponent<PostProcessVolume>();
            vol.isGlobal = true;
            vol.priority = 1f;
            vol.sharedProfile = profile;
        }

        // ============================================================
        // V2: Architectural Trim gọn cho Phòng 1 (không méo UV FBX)
        // ============================================================
        private static void SetupV2Room1Trim(Transform root, Material trimMat)
        {
            GameObject trimGroup = new GameObject("Room1_ArchitecturalTrim");
            trimGroup.transform.SetParent(root, false);

            // Chân tường sát sàn (y = 0.65) tạo chiều sâu kiến trúc lớp học, không có Collider
            CreateVisualCube("Baseboard_South", trimGroup.transform, new Vector3(4.6f, 0.67f, -8.42f), new Vector3(18.2f, 0.22f, 0.14f), trimMat);
            CreateVisualCube("Baseboard_West", trimGroup.transform, new Vector3(-4.52f, 0.67f, 0.62f), new Vector3(0.14f, 0.22f, 18.0f), trimMat);
            CreateVisualCube("Baseboard_East", trimGroup.transform, new Vector3(13.78f, 0.67f, -3.5f), new Vector3(0.14f, 0.22f, 10.0f), trimMat);
        }

        // ============================================================
        // V3 & V4: Ngôn ngữ màu Cyan (tương tác), Đỏ (nguy hiểm), Platform & Bẫy
        // ============================================================
        private static void SetupV3V4ButtonPlatformsAndTraps(
            Transform root,
            Material matDarkMetal,
            Material matCyanGlow,
            Material matRedGlow,
            Material matPlatformBody,
            Material matHazardStripe,
            Material matPitDangerFloor)
        {
            // 1. Nút bấm Cube_8.060 + Đế Cube_8.061: thân emissive Cyan nhấp nháy sine 1.2s (0.6 -> 1.0)
            GameObject btnBase = GameObject.Find("Map/Room2/Cube_8.061");
            if (btnBase != null)
            {
                Renderer r = btnBase.GetComponent<Renderer>();
                if (r != null) r.sharedMaterial = matDarkMetal;
            }

            GameObject btnObj = GameObject.Find("Map/Room2/Cube_8.060");
            if (btnObj != null)
            {
                Renderer r = btnObj.GetComponent<Renderer>();
                if (r != null) r.sharedMaterial = matCyanGlow;

                ButtonGlowPulse pulse = btnObj.GetComponent<ButtonGlowPulse>();
                if (pulse == null) pulse = btnObj.AddComponent<ButtonGlowPulse>();
                SerializedObject pSo = new SerializedObject(pulse);
                pSo.FindProperty("glowColor").colorValue = CyanInteract;
                pSo.FindProperty("cyclePeriod").floatValue = 1.2f;
                pSo.FindProperty("minIntensity").floatValue = 0.6f;
                pSo.FindProperty("maxIntensity").floatValue = 1.0f;
                pSo.FindProperty("hdrMultiplier").floatValue = 1.8f;
                pSo.ApplyModifiedPropertiesWithoutUndo();

                PlatformButton pb = btnObj.GetComponent<PlatformButton>();
                if (pb != null)
                {
                    SerializedObject pbSo = new SerializedObject(pb);
                    pbSo.FindProperty("glowPulse").objectReferenceValue = pulse;
                    pbSo.FindProperty("activatedGlowColor").colorValue = GreenSuccess;
                    pbSo.ApplyModifiedPropertiesWithoutUndo();
                }

                // Đèn nhấn Cyan nhỏ ngay trước mặt nút để đọc được từ xa ngay khi vừa ra khỏi Vent 1
                CreatePointLight("Light_ButtonCyanAccent", root, new Vector3(21.06f, 6.45f, -17.1f), CyanInteract, 1.4f, 4.2f);
            }

            // 2. 3 Bậc Platform thu gọn Phòng 2: thân kim loại tối + viền Cyan phát sáng khi mở ra
            string[] platPaths =
            {
                "Map/Room2/Cube_8.062",
                "Map/Room2/Cube_8.063",
                "Map/Room2/Cube_8.064"
            };
            Vector3[] platWorldCenters =
            {
                new Vector3(23.74f, 5.03f, -17.17f),
                new Vector3(26.82f, 6.16f, -17.17f),
                new Vector3(29.61f, 7.48f, -17.17f)
            };

            for (int i = 0; i < platPaths.Length; i++)
            {
                GameObject platObj = GameObject.Find(platPaths[i]);
                if (platObj == null) continue;

                Renderer pr = platObj.GetComponent<Renderer>();
                if (pr != null) pr.sharedMaterial = matPlatformBody;

                // Xóa trim cũ nếu chạy lại setup
                Transform oldTrim = platObj.transform.Find("CyanGlowTrim");
                if (oldTrim != null) Object.DestroyImmediate(oldTrim.gameObject);

                GameObject trimObj = CreateVisualCube("CyanGlowTrim", platObj.transform, Vector3.zero, Vector3.one, matCyanGlow);
                trimObj.transform.position = platWorldCenters[i] + new Vector3(0f, 0.04f, 0.82f);
                trimObj.transform.rotation = Quaternion.identity;
                SetWorldScale(trimObj.transform, new Vector3(2.42f, 0.07f, 0.10f));

                RetractablePlatform rp = platObj.GetComponent<RetractablePlatform>();
                if (rp != null)
                {
                    SerializedObject rpSo = new SerializedObject(rp);
                    rpSo.FindProperty("cyanGlowTrim").objectReferenceValue = trimObj;
                    rpSo.ApplyModifiedPropertiesWithoutUndo();
                }
            }

            // 3. Nâng cấp 2 bẫy đỏ (Trap_TeaTable & Trap_Table2): lõi laser đỏ nhấp nháy + 2 đầu trụ sọc cảnh báo đen-vàng
            UpgradeTrapVisual("Gameplay/Trap_TeaTable", root, matRedGlow, matHazardStripe, matDarkMetal, new Vector3(33.0f, 9.32f, 2.08f), 7.2f);
            UpgradeTrapVisual("Gameplay/Trap_Table2", root, matRedGlow, matHazardStripe, matDarkMetal, new Vector3(20.64f, 6.42f, 11.4f), 3.5f);

            // 4. Vạch cảnh báo đen-vàng quanh mép vực Phòng 2 + lớp sàn phát sáng đỏ cảnh báo dưới đáy vực
            GameObject pitVisuals = new GameObject("Room2_PitWarningVisuals");
            pitVisuals.transform.SetParent(root, false);

            // Lớp phủ đỏ mờ ngay sát đáy vực (y=0.92, không collider) báo hiệu rõ vùng chết
            CreateVisualCube("PitDangerSurface", pitVisuals.transform, new Vector3(27.5f, 0.92f, 0.7f), new Vector3(19.2f, 0.04f, 36.5f), matPitDangerFloor);

            // Vạch sọc đen-vàng cảnh báo ở mép rơi bàn Table 2 .001 (phía bắc & đông) và Table 2 .002
            CreateVisualCube("WarnStrip_Table1_East", pitVisuals.transform, new Vector3(22.52f, 5.49f, -12.88f), new Vector3(0.22f, 0.04f, 10.15f), matHazardStripe);
            CreateVisualCube("WarnStrip_Table1_North", pitVisuals.transform, new Vector3(20.04f, 5.49f, -7.85f), new Vector3(5.05f, 0.04f, 0.22f), matHazardStripe);
            CreateVisualCube("WarnStrip_Table2_South", pitVisuals.transform, new Vector3(20.64f, 6.28f, 9.48f), new Vector3(3.78f, 0.04f, 0.22f), matHazardStripe);
            CreateVisualCube("WarnStrip_TeaTable_South", pitVisuals.transform, new Vector3(33.03f, 9.17f, -1.42f), new Vector3(7.70f, 0.04f, 0.22f), matHazardStripe);
        }

        private static void UpgradeTrapVisual(string path, Transform root, Material redGlowMat, Material stripeMat, Material metalMat, Vector3 pos, float widthX)
        {
            GameObject trap = GameObject.Find(path);
            if (trap == null) return;

            Renderer rend = trap.GetComponent<Renderer>();
            if (rend != null) rend.sharedMaterial = redGlowMat;

            ButtonGlowPulse pulse = trap.GetComponent<ButtonGlowPulse>();
            if (pulse == null) pulse = trap.AddComponent<ButtonGlowPulse>();
            SerializedObject pSo = new SerializedObject(pulse);
            pSo.FindProperty("glowColor").colorValue = RedDanger;
            pSo.FindProperty("cyclePeriod").floatValue = 0.85f;
            pSo.FindProperty("minIntensity").floatValue = 0.65f;
            pSo.FindProperty("maxIntensity").floatValue = 1.15f;
            pSo.FindProperty("hdrMultiplier").floatValue = 2.0f;
            pSo.ApplyModifiedPropertiesWithoutUndo();

            // 2 đế sọc đen-vàng ở 2 đầu thanh bẫy (không collider, đặt ở polishRoot để không đổi hitbox bẫy)
            float half = widthX * 0.5f;
            CreateVisualCube(trap.name + "_CapLeft", root, pos + new Vector3(-half, 0.04f, 0f), new Vector3(0.42f, 0.48f, 0.84f), stripeMat);
            CreateVisualCube(trap.name + "_CapRight", root, pos + new Vector3(half, 0.04f, 0f), new Vector3(0.42f, 0.48f, 0.84f), stripeMat);
            CreateVisualCube(trap.name + "_BaseRail", root, pos + new Vector3(0f, -0.14f, 0f), new Vector3(widthX, 0.08f, 0.78f), metalMat);
            CreatePointLight("Light_" + trap.name, root, pos + Vector3.up * 0.65f, RedDanger, 1.35f, 4.8f);
        }

        // ============================================================
        // V5: Cổng Chiến thắng Archway phát sáng Xanh lá #2EE67B + FINISH
        // ============================================================
        private static void SetupV5FinishArchway(Material matDarkMetal, Material matGreenGlow, Material matFinishVeil)
        {
            GameObject gameplay = GameObject.Find("Gameplay");
            if (gameplay == null) return;

            Transform oldFinish = gameplay.transform.Find("FinishGate_Visual");
            if (oldFinish != null) Object.DestroyImmediate(oldFinish.gameObject);

            GameObject finishRoot = new GameObject("FinishGate_Visual");
            finishRoot.transform.SetParent(gameplay.transform, false);
            finishRoot.transform.position = new Vector3(-0.45f, 6.38f, 22.34f);

            // 1. Sàn đích chắc chắn (giữ BoxCollider để Char9 đứng lên được) + viền Neon Xanh lá #2EE67B
            GameObject pad = GameObject.CreatePrimitive(PrimitiveType.Cube);
            pad.name = "FinishPad";
            pad.transform.SetParent(finishRoot.transform, false);
            pad.transform.localPosition = Vector3.zero;
            pad.transform.localScale = new Vector3(3.8f, 0.24f, 3.6f);
            pad.GetComponent<Renderer>().sharedMaterial = matDarkMetal;

            CreateVisualCube("PadGlowCenter", finishRoot.transform, finishRoot.transform.position + new Vector3(-0.15f, 0.13f, 0f), new Vector3(2.8f, 0.03f, 2.6f), matGreenGlow);
            CreateVisualCube("PadTrimNorth", finishRoot.transform, finishRoot.transform.position + new Vector3(0f, 0.13f, 1.72f), new Vector3(3.8f, 0.06f, 0.12f), matGreenGlow);
            CreateVisualCube("PadTrimSouth", finishRoot.transform, finishRoot.transform.position + new Vector3(0f, 0.13f, -1.72f), new Vector3(3.8f, 0.06f, 0.12f), matGreenGlow);
            CreateVisualCube("PadTrimWest", finishRoot.transform, finishRoot.transform.position + new Vector3(-1.82f, 0.13f, 0f), new Vector3(0.12f, 0.06f, 3.6f), matGreenGlow);

            // 2. Khung vòm Archway (2 trụ tối + thanh ngang trên + viền phát sáng Xanh lá)
            Vector3 basePos = finishRoot.transform.position;
            CreateVisualCube("ArchPillar_North", finishRoot.transform, basePos + new Vector3(-0.45f, 1.85f, 1.48f), new Vector3(0.38f, 3.45f, 0.38f), matDarkMetal);
            CreateVisualCube("ArchPillar_South", finishRoot.transform, basePos + new Vector3(-0.45f, 1.85f, -1.48f), new Vector3(0.38f, 3.45f, 0.38f), matDarkMetal);
            CreateVisualCube("ArchTopBeam", finishRoot.transform, basePos + new Vector3(-0.45f, 3.55f, 0f), new Vector3(0.46f, 0.42f, 3.45f), matDarkMetal);

            // Dải đèn Neon Xanh lá mặt trong khung vòm
            CreateVisualCube("ArchGlow_North", finishRoot.transform, basePos + new Vector3(-0.45f, 1.85f, 1.24f), new Vector3(0.14f, 3.20f, 0.10f), matGreenGlow);
            CreateVisualCube("ArchGlow_South", finishRoot.transform, basePos + new Vector3(-0.45f, 1.85f, -1.24f), new Vector3(0.14f, 3.20f, 0.10f), matGreenGlow);
            CreateVisualCube("ArchGlow_Top", finishRoot.transform, basePos + new Vector3(-0.45f, 3.30f, 0f), new Vector3(0.14f, 0.12f, 2.58f), matGreenGlow);

            // Màn sáng mỏng bên trong vòm (không collider)
            CreateVisualCube("ArchLightVeil", finishRoot.transform, basePos + new Vector3(-0.45f, 1.72f, 0f), new Vector3(0.06f, 3.10f, 2.42f), matFinishVeil);

            // 3. Chữ "FINISH" World-Space 2 mặt đục hoàn toàn (alpha = 1.0 + lõi kim loại ở giữa, không xuyên chữ)
            Font uiFont = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            if (uiFont == null) uiFont = Resources.GetBuiltinResource<Font>("Arial.ttf");
            CreateVisualCube("FinishSignCore", finishRoot.transform, basePos + new Vector3(-0.45f, 4.18f, 0f), new Vector3(0.42f, 0.96f, 3.20f), matDarkMetal);
            CreateFinishSign("FinishSign_Inside", finishRoot.transform, basePos + new Vector3(-0.22f, 4.18f, 0f), Quaternion.Euler(0f, -90f, 0f), uiFont);
            CreateFinishSign("FinishSign_Outside", finishRoot.transform, basePos + new Vector3(-0.68f, 4.18f, 0f), Quaternion.Euler(0f, 90f, 0f), uiFont);

            // 4. Hạt ánh sáng xanh-vàng bay nhẹ lên quanh cổng đích + Point Light xanh lá
            GameObject sparkObj = new GameObject("FinishAmbientParticles");
            sparkObj.transform.SetParent(finishRoot.transform, false);
            sparkObj.transform.position = basePos + new Vector3(-0.35f, 0.35f, 0f);
            ParticleSystem ps = sparkObj.AddComponent<ParticleSystem>();
            var main = ps.main;
            main.loop = true;
            main.startLifetime = new ParticleSystem.MinMaxCurve(1.6f, 2.8f);
            main.startSpeed = new ParticleSystem.MinMaxCurve(0.6f, 1.4f);
            main.startSize = new ParticleSystem.MinMaxCurve(0.08f, 0.18f);
            main.startColor = new ParticleSystem.MinMaxGradient(GreenSuccess, new Color(1f, 0.90f, 0.38f));
            main.gravityModifier = -0.15f;
            var emission = ps.emission;
            emission.rateOverTime = 16f;
            var shape = ps.shape;
            shape.shapeType = ParticleSystemShapeType.Box;
            shape.scale = new Vector3(2.4f, 0.2f, 2.4f);
            ParticleSystemRenderer psr = sparkObj.GetComponent<ParticleSystemRenderer>();
            if (psr != null)
            {
                Material pMat = AssetDatabase.GetBuiltinExtraResource<Material>("Default-Particle.mat");
                if (pMat != null) psr.sharedMaterial = pMat;
            }

            CreatePointLight("Light_FinishArchGlow", finishRoot.transform, basePos + new Vector3(-0.2f, 2.4f, 0f), GreenSuccess, 2.6f, 9.5f);
        }

        // ============================================================
        // V6: Đèn nội thất ống thông gió & LED Đỏ/Xanh cho 4 cửa Vent
        // ============================================================
        private static void SetupV6VentLightsAndDoorLeds(Transform root, Material matDarkMetal, Material matRedGlow)
        {
            // Đèn ấm bên trong 2 ống thông gió (range ~4.5m để lòng ống sáng ấm, dẫn mắt)
            CreatePointLight("Light_Vent1_Interior", root, new Vector3(12.8f, 7.65f, -12.3f), new Color(1.0f, 0.85f, 0.62f), 1.45f, 5.2f);
            CreatePointLight("Light_Vent2_Bend1", root, new Vector3(13.8f, 8.6f, 14.5f), new Color(1.0f, 0.85f, 0.62f), 1.45f, 5.5f);
            CreatePointLight("Light_Vent2_Bend2", root, new Vector3(6.8f, 8.6f, 21.8f), new Color(0.65f, 1.0f, 0.80f), 1.55f, 6.0f);

            // LED trạng thái (Đỏ = đóng, Xanh lá = đã mở) nhô nổi rõ phía trước hộp đèn trên khung từng cửa vent
            AttachDoorLed("Map/Room1/Cube_004", root, new Vector3(12.05f, 8.58f, -8.12f), new Vector3(0.90f, 0.22f, 0.16f), new Vector3(0f, 0f, 0.09f), matDarkMetal, matRedGlow);
            AttachDoorLed("Map/Room1/Cube_004_1.001", root, new Vector3(17.78f, 8.58f, -12.92f), new Vector3(0.16f, 0.22f, 0.90f), new Vector3(0.09f, 0f, 0f), matDarkMetal, matRedGlow);
            AttachDoorLed("Map/Room2/Cube_8.058", root, new Vector3(19.02f, 9.54f, 14.26f), new Vector3(0.16f, 0.22f, 0.90f), new Vector3(0.09f, 0f, 0f), matDarkMetal, matRedGlow);
            AttachDoorLed("Map/Room2/Cube_8.059", root, new Vector3(1.74f, 9.54f, 22.34f), new Vector3(0.16f, 0.22f, 0.90f), new Vector3(0.09f, 0f, 0f), matDarkMetal, matRedGlow);
        }

        private static void CreateFinishSign(string name, Transform parent, Vector3 pos, Quaternion rot, Font uiFont)
        {
            GameObject signCanvasObj = new GameObject(name);
            signCanvasObj.transform.SetParent(parent, false);
            signCanvasObj.transform.position = pos;
            signCanvasObj.transform.rotation = rot;
            Canvas signCanvas = signCanvasObj.AddComponent<Canvas>();
            signCanvas.renderMode = RenderMode.WorldSpace;
            RectTransform scRect = signCanvasObj.GetComponent<RectTransform>();
            scRect.sizeDelta = new Vector2(320f, 96f);
            scRect.localScale = Vector3.one * 0.01f;

            GameObject signBg = new GameObject("SignBacking");
            signBg.transform.SetParent(signCanvasObj.transform, false);
            RectTransform sbRect = signBg.AddComponent<RectTransform>();
            sbRect.anchorMin = Vector2.zero;
            sbRect.anchorMax = Vector2.one;
            sbRect.offsetMin = Vector2.zero;
            sbRect.offsetMax = Vector2.zero;
            signBg.AddComponent<Image>().color = new Color(0.08f, 0.12f, 0.16f, 1.0f);

            GameObject txtObj = new GameObject("FinishText");
            txtObj.transform.SetParent(signCanvasObj.transform, false);
            RectTransform tRect = txtObj.AddComponent<RectTransform>();
            tRect.anchorMin = Vector2.zero;
            tRect.anchorMax = Vector2.one;
            tRect.offsetMin = Vector2.zero;
            tRect.offsetMax = Vector2.zero;
            Text finishTxt = txtObj.AddComponent<Text>();
            finishTxt.font = uiFont;
            finishTxt.fontSize = 62;
            finishTxt.fontStyle = FontStyle.Bold;
            finishTxt.alignment = TextAnchor.MiddleCenter;
            finishTxt.color = GreenSuccess;
            finishTxt.text = "FINISH";
            Outline outline = txtObj.AddComponent<Outline>();
            outline.effectColor = new Color(0.02f, 0.15f, 0.08f, 1f);
            outline.effectDistance = new Vector2(3f, -3f);
        }

        private static void AttachDoorLed(string doorPath, Transform root, Vector3 worldPos, Vector3 size, Vector3 bulbFrontOffset, Material housingMat, Material ledMat)
        {
            GameObject doorObj = GameObject.Find(doorPath);
            if (doorObj == null) return;

            VentDoor door = doorObj.GetComponent<VentDoor>();
            if (door == null) return;

            CreateVisualCube("DoorLedHousing_" + doorObj.name, root, worldPos, size + new Vector3(0.10f, 0.10f, 0.10f), housingMat);
            // Đẩy bóng LED nhô ra phía trước hộp đèn để ánh sáng đỏ/xanh nhìn rõ từ xa
            GameObject ledObj = CreateVisualCube("DoorLedBulb_" + doorObj.name, root, worldPos + bulbFrontOffset, size * 0.88f, ledMat);

            SerializedObject so = new SerializedObject(door);
            so.FindProperty("ledIndicatorRenderer").objectReferenceValue = ledObj.GetComponent<Renderer>();
            so.FindProperty("closedLedColor").colorValue = RedDanger;
            so.FindProperty("openedLedColor").colorValue = GreenSuccess;
            so.ApplyModifiedPropertiesWithoutUndo();
        }

        // ============================================================
        // V7: Sửa ControlsHintBar đủ chỗ + thêm keycap chips kiểu Roblox
        // ============================================================
        private static void SetupV7HudControlsHintBar()
        {
            GameObject canvasObj = GameObject.Find("HUD_Canvas");
            if (canvasObj == null) return;

            Transform oldBar = canvasObj.transform.Find("ControlsHintBar");
            if (oldBar != null) Object.DestroyImmediate(oldBar.gameObject);

            Sprite hintBarSprite = AssetDatabase.LoadAssetAtPath<Sprite>(UiSpriteFolder + "/UI_Hint_Bar.png");
            Sprite keycapSprite = AssetDatabase.LoadAssetAtPath<Sprite>(UiSpriteFolder + "/UI_Keycap_Badge.png");
            Font uiFont = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            if (uiFont == null) uiFont = Resources.GetBuiltinResource<Font>("Arial.ttf");

            GameObject bar = new GameObject("ControlsHintBar");
            bar.transform.SetParent(canvasObj.transform, false);
            RectTransform barRect = bar.AddComponent<RectTransform>();
            barRect.anchorMin = new Vector2(0f, 0f);
            barRect.anchorMax = new Vector2(0f, 0f);
            barRect.pivot = new Vector2(0f, 0f);
            barRect.anchoredPosition = new Vector2(20f, 18f);
            barRect.sizeDelta = new Vector2(880f, 52f);

            Image barImg = bar.AddComponent<Image>();
            barImg.sprite = hintBarSprite;
            barImg.type = hintBarSprite != null ? Image.Type.Sliced : Image.Type.Simple;
            barImg.raycastTarget = false;

            HorizontalLayoutGroup hlg = bar.AddComponent<HorizontalLayoutGroup>();
            hlg.padding = new RectOffset(14, 14, 7, 7);
            hlg.spacing = 14f;
            hlg.childAlignment = TextAnchor.MiddleLeft;
            hlg.childControlWidth = false;
            hlg.childControlHeight = false;
            hlg.childForceExpandWidth = false;
            hlg.childForceExpandHeight = false;

            AddHintItem(bar.transform, "WASD", "Di chuyển", 64f, 92f, keycapSprite, uiFont);
            AddHintItem(bar.transform, "Space", "Nhảy", 70f, 56f, keycapSprite, uiFont);
            AddHintItem(bar.transform, "F", "Tương tác", 36f, 94f, keycapSprite, uiFont);
            AddHintItem(bar.transform, "Alt", "Hiện chuột", 48f, 98f, keycapSprite, uiFont);
            AddHintItem(bar.transform, "Esc", "Cài đặt", 50f, 74f, keycapSprite, uiFont);

            // Chỉnh điểm nhấn viền Cyan cho WorldInteractPrompt khớp bảng màu V3
            GameObject worldPrompt = GameObject.Find("WorldInteractPrompt");
            if (worldPrompt != null)
            {
                Transform keyBadge = worldPrompt.transform.Find("VisualRoot/KeycapBadge");
                if (keyBadge != null)
                {
                    Image kbImg = keyBadge.GetComponent<Image>();
                    if (kbImg != null) kbImg.color = new Color(0.85f, 0.98f, 1.0f, 1f);
                }
            }
        }

        private static void AddHintItem(Transform parent, string keyText, string descText, float keyWidth, float descWidth, Sprite keySprite, Font font)
        {
            GameObject item = new GameObject("Hint_" + keyText);
            item.transform.SetParent(parent, false);
            RectTransform iRect = item.AddComponent<RectTransform>();
            iRect.sizeDelta = new Vector2(keyWidth + descWidth + 8f, 36f);

            // Keycap badge
            GameObject keyObj = new GameObject("Key");
            keyObj.transform.SetParent(item.transform, false);
            RectTransform kRect = keyObj.AddComponent<RectTransform>();
            kRect.anchorMin = new Vector2(0f, 0.5f);
            kRect.anchorMax = new Vector2(0f, 0.5f);
            kRect.pivot = new Vector2(0f, 0.5f);
            kRect.anchoredPosition = Vector2.zero;
            kRect.sizeDelta = new Vector2(keyWidth, 34f);

            Image kImg = keyObj.AddComponent<Image>();
            kImg.sprite = keySprite;
            kImg.type = keySprite != null ? Image.Type.Sliced : Image.Type.Simple;
            kImg.color = new Color(0.86f, 0.98f, 1f, 1f);
            kImg.raycastTarget = false;

            GameObject kTxtObj = new GameObject("KeyText");
            kTxtObj.transform.SetParent(keyObj.transform, false);
            RectTransform ktRect = kTxtObj.AddComponent<RectTransform>();
            ktRect.anchorMin = Vector2.zero;
            ktRect.anchorMax = Vector2.one;
            ktRect.offsetMin = Vector2.zero;
            ktRect.offsetMax = Vector2.zero;
            Text kTxt = kTxtObj.AddComponent<Text>();
            kTxt.font = font;
            kTxt.fontSize = 17;
            kTxt.fontStyle = FontStyle.Bold;
            kTxt.alignment = TextAnchor.MiddleCenter;
            kTxt.color = new Color(0.08f, 0.12f, 0.18f);
            kTxt.text = keyText;
            kTxt.raycastTarget = false;

            // Description label
            GameObject dObj = new GameObject("Desc");
            dObj.transform.SetParent(item.transform, false);
            RectTransform dRect = dObj.AddComponent<RectTransform>();
            dRect.anchorMin = new Vector2(0f, 0.5f);
            dRect.anchorMax = new Vector2(0f, 0.5f);
            dRect.pivot = new Vector2(0f, 0.5f);
            dRect.anchoredPosition = new Vector2(keyWidth + 7f, 0f);
            dRect.sizeDelta = new Vector2(descWidth, 34f);
            Text dTxt = dObj.AddComponent<Text>();
            dTxt.font = font;
            dTxt.fontSize = 18;
            dTxt.fontStyle = FontStyle.Bold;
            dTxt.alignment = TextAnchor.MiddleLeft;
            dTxt.color = new Color(0.95f, 0.97f, 1f, 0.96f);
            dTxt.text = descText;
            dTxt.raycastTarget = false;
        }

        // ============================================================
        // Helpers
        // ============================================================
        private static GameObject CreateVisualCube(string name, Transform parent, Vector3 worldPos, Vector3 worldScale, Material mat)
        {
            GameObject go = GameObject.CreatePrimitive(PrimitiveType.Cube);
            go.name = name;
            go.transform.SetParent(parent, true);
            go.transform.position = worldPos;
            go.transform.rotation = Quaternion.identity;
            go.transform.localScale = worldScale;

            Collider col = go.GetComponent<Collider>();
            if (col != null) Object.DestroyImmediate(col);

            Renderer rend = go.GetComponent<Renderer>();
            if (rend != null && mat != null) rend.sharedMaterial = mat;
            return go;
        }

        private static void SetWorldScale(Transform t, Vector3 worldScale)
        {
            if (t.parent == null)
            {
                t.localScale = worldScale;
                return;
            }

            Vector3 p = t.parent.lossyScale;
            t.localScale = new Vector3(
                p.x != 0f ? worldScale.x / p.x : worldScale.x,
                p.y != 0f ? worldScale.y / p.y : worldScale.y,
                p.z != 0f ? worldScale.z / p.z : worldScale.z);
        }

        private static void CreatePointLight(string name, Transform parent, Vector3 pos, Color color, float intensity, float range)
        {
            GameObject go = new GameObject(name);
            go.transform.SetParent(parent, false);
            go.transform.position = pos;
            Light l = go.AddComponent<Light>();
            l.type = LightType.Point;
            l.color = color;
            l.intensity = intensity;
            l.range = range;
            l.shadows = LightShadows.None;
        }

        private static Material CreateOrLoadStandardMat(string path, Color color, float metallic, float smoothness, Color emission)
        {
            Material mat = AssetDatabase.LoadAssetAtPath<Material>(path);
            if (mat == null)
            {
                mat = new Material(Shader.Find("Standard"));
                AssetDatabase.CreateAsset(mat, path);
            }

            mat.color = color;
            mat.SetFloat("_Metallic", metallic);
            mat.SetFloat("_Glossiness", smoothness);
            if (emission.maxColorComponent > 0.001f)
            {
                mat.EnableKeyword("_EMISSION");
                mat.SetColor("_EmissionColor", emission);
            }
            else
            {
                mat.DisableKeyword("_EMISSION");
            }

            EditorUtility.SetDirty(mat);
            return mat;
        }

        private static Material CreateOrLoadHazardStripeMat(string path)
        {
            Material mat = AssetDatabase.LoadAssetAtPath<Material>(path);
            if (mat == null)
            {
                mat = new Material(Shader.Find("Standard"));
                AssetDatabase.CreateAsset(mat, path);
            }

            Texture2D tex = AssetDatabase.LoadAssetAtPath<Texture2D>(MatFolder + "/Tex_HazardStripe.png");
            mat.mainTexture = tex;
            mat.mainTextureScale = new Vector2(4f, 1f);
            mat.color = Color.white;
            mat.SetFloat("_Glossiness", 0.35f);
            EditorUtility.SetDirty(mat);
            return mat;
        }

        private static Material CreateOrLoadTransparentGlowMat(string path, Color baseColor, Color emission)
        {
            Material mat = AssetDatabase.LoadAssetAtPath<Material>(path);
            if (mat == null)
            {
                mat = new Material(Shader.Find("Standard"));
                AssetDatabase.CreateAsset(mat, path);
            }

            mat.color = baseColor;
            mat.EnableKeyword("_EMISSION");
            mat.SetColor("_EmissionColor", emission);
            mat.SetFloat("_Mode", 3f);
            mat.SetInt("_SrcBlend", (int)BlendMode.SrcAlpha);
            mat.SetInt("_DstBlend", (int)BlendMode.OneMinusSrcAlpha);
            mat.SetInt("_ZWrite", 0);
            mat.DisableKeyword("_ALPHATEST_ON");
            mat.EnableKeyword("_ALPHABLEND_ON");
            mat.DisableKeyword("_ALPHAPREMULTIPLY_ON");
            mat.renderQueue = 3000;
            EditorUtility.SetDirty(mat);
            return mat;
        }
    }
}
