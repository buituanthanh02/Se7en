using Se7en.Audio;
using Se7en.CameraSystem;
using Se7en.Hazards;
using Se7en.Interaction;
using Se7en.Player;
using Se7en.UI;
using UnityEditor;
using UnityEditor.Animations;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace Se7en.EditorTools
{
    /// <summary>
    /// Công cụ Editor hoàn thiện phong cách Roblox:
    /// - Bục & cổng ánh sáng Chiến thắng ở cuối ống thông gió Phòng 2 (ngoài cửa Cube_8.059)
    /// - World-Space ProximityPrompt ([F] + click chuột trái) nổi trực tiếp trên cửa/nút bấm
    /// - AudioClip DecompressOnLoad (0ms delay) + 9 SFX + AudioManager
    /// - HUD tối giản kiểu Roblox + Pause/Settings Panel (Esc) + Khóa chuột xoay 360°
    /// </summary>
    public static class Se7enPolishSetup
    {
        private const string PlayerPrefabPath = "Assets/_Project/Prefabs/Player_Char9.prefab";
        private const string AnimatorPath = "Assets/_Project/Animations/Char9Animator.controller";
        private const string VfxFolder = "Assets/_Project/Prefabs/VFX";
        private const string UiSpriteFolder = "Assets/_Project/UI/Sprites";
        private const string AudioFolder = "Assets/_Project/Audio";
        private const string MatFolder = "Assets/_Project/Materials";

        [MenuItem("Tools/Se7en/Setup Polish, VFX, SFX & UI")]
        public static void RunPolishSetup()
        {
            EnsureFolders();
            ConfigureUiSprites();
            ConfigureZeroLatencyAudio();
            SpeedUpAnimatorStates();

            GameObject dustVfx = CreateDustFallVfx();
            GameObject sparkVfx = CreateButtonSparkVfx();
            GameObject deathVfx = CreateDeathBurstVfx();
            GameObject winVfx = CreateWinConfettiVfx();

            FixPlayerPrefabAndVfx(deathVfx, winVfx);
            WireSceneVfxAndFinishGate(dustVfx, sparkVfx);
            CreateAudioManagerInScene();
            WorldInteractPrompt worldPrompt = BuildWorldSpacePrompt();
            BuildStyledHudAndPausePanel(worldPrompt);

            Scene scene = SceneManager.GetActiveScene();
            EditorSceneManager.MarkSceneDirty(scene);
            EditorSceneManager.SaveScene(scene);
            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();

            Debug.Log("[Se7enPolishSetup] Hoàn tất: Bục Chiến Thắng cuối Vent 2, World-Space Prompt [F], 9 SFX 0ms delay, Locked-Cursor 360 Camera và Roblox HUD.");
        }

        private static void EnsureFolders()
        {
            if (!AssetDatabase.IsValidFolder(VfxFolder))
            {
                AssetDatabase.CreateFolder("Assets/_Project/Prefabs", "VFX");
            }
        }

        private static void ConfigureUiSprites()
        {
            string[] sprites =
            {
                "UI_Panel_Chalkboard.png",
                "UI_Prompt_Pill.png",
                "UI_Keycap_Badge.png",
                "UI_Btn_Primary.png",
                "UI_Btn_Danger.png",
                "UI_Hint_Bar.png",
                "UI_Icon_Pause.png",
                "UI_Icon_Reset.png"
            };

            foreach (string file in sprites)
            {
                string path = UiSpriteFolder + "/" + file;
                TextureImporter importer = AssetImporter.GetAtPath(path) as TextureImporter;
                if (importer == null) continue;

                bool changed = false;
                if (importer.textureType != TextureImporterType.Sprite)
                {
                    importer.textureType = TextureImporterType.Sprite;
                    changed = true;
                }

                if (!file.StartsWith("UI_Icon_"))
                {
                    Vector4 border = file == "UI_Keycap_Badge.png"
                        ? new Vector4(22f, 22f, 22f, 22f)
                        : new Vector4(28f, 28f, 28f, 28f);
                    if (importer.spriteBorder != border)
                    {
                        importer.spriteBorder = border;
                        changed = true;
                    }
                }

                if (changed)
                {
                    importer.SaveAndReimport();
                }
            }
        }

        private static void ConfigureZeroLatencyAudio()
        {
            string[] wavs =
            {
                "sfx_prompt_pop.wav",
                "sfx_footstep.wav",
                "sfx_jump.wav",
                "sfx_interact_click.wav",
                "sfx_door_open.wav",
                "sfx_platform_slide.wav",
                "sfx_death.wav",
                "sfx_win.wav",
                "sfx_ui_click.wav"
            };

            foreach (string wav in wavs)
            {
                string path = AudioFolder + "/" + wav;
                AudioImporter importer = AssetImporter.GetAtPath(path) as AudioImporter;
                if (importer == null) continue;

                AudioImporterSampleSettings settings = importer.defaultSampleSettings;
                if (settings.loadType != AudioClipLoadType.DecompressOnLoad || !settings.preloadAudioData)
                {
                    settings.loadType = AudioClipLoadType.DecompressOnLoad;
                    settings.preloadAudioData = true;
                    importer.defaultSampleSettings = settings;
                    importer.SaveAndReimport();
                }
            }
        }

        private static void SpeedUpAnimatorStates()
        {
            AnimatorController controller = AssetDatabase.LoadAssetAtPath<AnimatorController>(AnimatorPath);
            if (controller == null) return;

            foreach (ChildAnimatorState child in controller.layers[0].stateMachine.states)
            {
                switch (child.state.name)
                {
                    case "Interact":
                        child.state.speed = 3.0f; // Nhanh gọn ~0.85s
                        break;
                    case "Run":
                        child.state.speed = 1.2f;
                        break;
                    case "Jump":
                        child.state.speed = 1.25f;
                        break;
                    case "Death":
                        child.state.speed = 1.35f;
                        break;
                }
            }

            EditorUtility.SetDirty(controller);
        }

        private static void FixPlayerPrefabAndVfx(GameObject deathVfx, GameObject winVfx)
        {
            GameObject prefabContents = PrefabUtility.LoadPrefabContents(PlayerPrefabPath);
            if (prefabContents == null) return;

            CharacterController cc = prefabContents.GetComponent<CharacterController>();
            if (cc != null)
            {
                cc.height = 1.65f;
                cc.radius = 0.38f;
                cc.center = new Vector3(0f, 0.825f, 0f);
                cc.skinWidth = 0.02f;
                cc.stepOffset = 0.35f;
            }

            Transform visual = prefabContents.transform.Find("Char9_Model");
            if (visual != null)
            {
                Vector3 lp = visual.localPosition;
                lp.y = -0.02f;
                visual.localPosition = lp;
            }

            PlayerInteractor interactor = prefabContents.GetComponent<PlayerInteractor>();
            if (interactor != null)
            {
                SerializedObject so = new SerializedObject(interactor);
                so.FindProperty("interactRadius").floatValue = 3.4f;
                so.FindProperty("interactLockDuration").floatValue = 0.85f;
                so.FindProperty("playerHealth").objectReferenceValue = prefabContents.GetComponent<PlayerHealth>();
                so.ApplyModifiedPropertiesWithoutUndo();
            }

            PlayerHealth health = prefabContents.GetComponent<PlayerHealth>();
            if (health != null)
            {
                SerializedObject so = new SerializedObject(health);
                so.FindProperty("deathVfxPrefab").objectReferenceValue = deathVfx;
                so.FindProperty("winVfxPrefab").objectReferenceValue = winVfx;
                so.ApplyModifiedPropertiesWithoutUndo();
            }

            PrefabUtility.SaveAsPrefabAsset(prefabContents, PlayerPrefabPath);
            PrefabUtility.UnloadPrefabContents(prefabContents);
        }

        private static void WireSceneVfxAndFinishGate(GameObject dustVfx, GameObject sparkVfx)
        {
            string[] doorPaths =
            {
                "Map/Room1/Cube_004",
                "Map/Room1/Cube_004_1.001",
                "Map/Room2/Cube_8.058",
                "Map/Room2/Cube_8.059"
            };
            foreach (string path in doorPaths)
            {
                GameObject obj = GameObject.Find(path);
                if (obj == null) continue;
                VentDoor door = obj.GetComponent<VentDoor>();
                if (door != null)
                {
                    SerializedObject so = new SerializedObject(door);
                    so.FindProperty("openWorldOffset").vector3Value = new Vector3(0f, 2.7f, 0f);
                    so.FindProperty("dustFallVfxPrefab").objectReferenceValue = dustVfx;
                    so.ApplyModifiedPropertiesWithoutUndo();
                }
            }

            string[] platPaths =
            {
                "Map/Room2/Cube_8.062",
                "Map/Room2/Cube_8.063",
                "Map/Room2/Cube_8.064"
            };
            foreach (string path in platPaths)
            {
                GameObject obj = GameObject.Find(path);
                if (obj == null) continue;
                RetractablePlatform plat = obj.GetComponent<RetractablePlatform>();
                if (plat != null)
                {
                    SerializedObject so = new SerializedObject(plat);
                    so.FindProperty("dustFallVfxPrefab").objectReferenceValue = dustVfx;
                    so.ApplyModifiedPropertiesWithoutUndo();
                }
            }

            GameObject btnObj = GameObject.Find("Map/Room2/Cube_8.060");
            if (btnObj != null)
            {
                PlatformButton btn = btnObj.GetComponent<PlatformButton>();
                if (btn != null)
                {
                    SerializedObject so = new SerializedObject(btn);
                    so.FindProperty("sparkVfxPrefab").objectReferenceValue = sparkVfx;
                    so.ApplyModifiedPropertiesWithoutUndo();
                }
            }

            // Xây dựng Bục đích + Cổng ánh sáng Chiến thắng ngay ngoài cửa cuối ống thông gió Phòng 2 (Cube_8.059 ở x=1.42)
            GameObject gameplayGroup = GameObject.Find("Gameplay");
            if (gameplayGroup != null)
            {
                Transform oldFinish = gameplayGroup.transform.Find("FinishGate_Visual");
                if (oldFinish != null)
                {
                    Object.DestroyImmediate(oldFinish.gameObject);
                }

                GameObject finishRoot = new GameObject("FinishGate_Visual");
                finishRoot.transform.SetParent(gameplayGroup.transform, false);
                finishRoot.transform.position = new Vector3(-0.45f, 6.38f, 22.34f);

                Material padMat = CreateOrLoadEmissiveMaterial(
                    MatFolder + "/FinishPadMat.mat",
                    new Color(0.14f, 0.78f, 0.46f, 1f),
                    new Color(0.08f, 0.45f, 0.25f, 1f),
                    transparent: false);

                Material beamMat = CreateOrLoadEmissiveMaterial(
                    MatFolder + "/FinishBeamMat.mat",
                    new Color(1.0f, 0.85f, 0.28f, 0.28f),
                    new Color(0.95f, 0.78f, 0.22f, 1f),
                    transparent: true);

                // Tấm sàn đích ngang bằng sàn ống thông gió Phòng 2 (y = 6.50)
                GameObject pad = GameObject.CreatePrimitive(PrimitiveType.Cube);
                pad.name = "FinishPad";
                pad.transform.SetParent(finishRoot.transform, false);
                pad.transform.localPosition = Vector3.zero;
                pad.transform.localScale = new Vector3(3.6f, 0.24f, 3.4f);
                pad.GetComponent<Renderer>().sharedMaterial = padMat;

                // Cột ánh sáng phát sáng mờ ở tâm bục đích
                GameObject beam = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
                beam.name = "FinishLightBeam";
                beam.transform.SetParent(finishRoot.transform, false);
                beam.transform.localPosition = new Vector3(-0.3f, 2.2f, 0f);
                beam.transform.localScale = new Vector3(1.5f, 2.1f, 1.5f);
                Object.DestroyImmediate(beam.GetComponent<Collider>());
                beam.GetComponent<Renderer>().sharedMaterial = beamMat;

                // Đèn chiếu sáng khu vực đích
                GameObject lightObj = new GameObject("FinishLight");
                lightObj.transform.SetParent(finishRoot.transform, false);
                lightObj.transform.localPosition = new Vector3(-0.3f, 2.5f, 0f);
                Light pt = lightObj.AddComponent<Light>();
                pt.type = LightType.Point;
                pt.color = new Color(0.45f, 1f, 0.65f);
                pt.intensity = 2.6f;
                pt.range = 8f;

                // Đặt GoalZone Trigger phủ gọn lên bục đích (bắt buộc mở cửa Cube_8.059 bước ra mới thắng)
                GameObject goalObj = GameObject.Find("Gameplay/Room2_VentGoal");
                if (goalObj != null)
                {
                    goalObj.transform.position = new Vector3(-0.45f, 7.85f, 22.34f);
                    BoxCollider col = goalObj.GetComponent<BoxCollider>();
                    if (col != null)
                    {
                        col.size = new Vector3(3.0f, 2.8f, 3.0f);
                    }
                }
            }
        }

        private static Material CreateOrLoadEmissiveMaterial(string path, Color baseColor, Color emissionColor, bool transparent)
        {
            Material mat = AssetDatabase.LoadAssetAtPath<Material>(path);
            if (mat == null)
            {
                mat = new Material(Shader.Find("Standard"));
                AssetDatabase.CreateAsset(mat, path);
            }

            mat.color = baseColor;
            mat.EnableKeyword("_EMISSION");
            mat.SetColor("_EmissionColor", emissionColor);

            if (transparent)
            {
                mat.SetFloat("_Mode", 3f); // Transparent
                mat.SetInt("_SrcBlend", (int)UnityEngine.Rendering.BlendMode.SrcAlpha);
                mat.SetInt("_DstBlend", (int)UnityEngine.Rendering.BlendMode.OneMinusSrcAlpha);
                mat.SetInt("_ZWrite", 0);
                mat.DisableKeyword("_ALPHATEST_ON");
                mat.EnableKeyword("_ALPHABLEND_ON");
                mat.DisableKeyword("_ALPHAPREMULTIPLY_ON");
                mat.renderQueue = 3000;
            }

            EditorUtility.SetDirty(mat);
            return mat;
        }

        private static void CreateAudioManagerInScene()
        {
            GameObject existing = GameObject.Find("AudioManager");
            if (existing != null) Object.DestroyImmediate(existing);

            GameObject obj = new GameObject("AudioManager");
            obj.AddComponent<AudioSource>();
            AudioManager mgr = obj.AddComponent<AudioManager>();

            SerializedObject so = new SerializedObject(mgr);
            so.FindProperty("promptPopClip").objectReferenceValue = AssetDatabase.LoadAssetAtPath<AudioClip>(AudioFolder + "/sfx_prompt_pop.wav");
            so.FindProperty("footstepClip").objectReferenceValue = AssetDatabase.LoadAssetAtPath<AudioClip>(AudioFolder + "/sfx_footstep.wav");
            so.FindProperty("jumpClip").objectReferenceValue = AssetDatabase.LoadAssetAtPath<AudioClip>(AudioFolder + "/sfx_jump.wav");
            so.FindProperty("interactClickClip").objectReferenceValue = AssetDatabase.LoadAssetAtPath<AudioClip>(AudioFolder + "/sfx_interact_click.wav");
            so.FindProperty("doorOpenClip").objectReferenceValue = AssetDatabase.LoadAssetAtPath<AudioClip>(AudioFolder + "/sfx_door_open.wav");
            so.FindProperty("platformSlideClip").objectReferenceValue = AssetDatabase.LoadAssetAtPath<AudioClip>(AudioFolder + "/sfx_platform_slide.wav");
            so.FindProperty("deathClip").objectReferenceValue = AssetDatabase.LoadAssetAtPath<AudioClip>(AudioFolder + "/sfx_death.wav");
            so.FindProperty("winClip").objectReferenceValue = AssetDatabase.LoadAssetAtPath<AudioClip>(AudioFolder + "/sfx_win.wav");
            so.FindProperty("uiClickClip").objectReferenceValue = AssetDatabase.LoadAssetAtPath<AudioClip>(AudioFolder + "/sfx_ui_click.wav");
            so.ApplyModifiedPropertiesWithoutUndo();
        }

        private static WorldInteractPrompt BuildWorldSpacePrompt()
        {
            GameObject old = GameObject.Find("WorldInteractPrompt");
            if (old != null) Object.DestroyImmediate(old);

            Sprite pillSprite = AssetDatabase.LoadAssetAtPath<Sprite>(UiSpriteFolder + "/UI_Prompt_Pill.png");
            Sprite keycapSprite = AssetDatabase.LoadAssetAtPath<Sprite>(UiSpriteFolder + "/UI_Keycap_Badge.png");
            Font uiFont = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            if (uiFont == null) uiFont = Resources.GetBuiltinResource<Font>("Arial.ttf");

            GameObject root = new GameObject("WorldInteractPrompt");
            Canvas canvas = root.AddComponent<Canvas>();
            canvas.renderMode = RenderMode.WorldSpace;
            canvas.sortingOrder = 50;
            root.AddComponent<GraphicRaycaster>();

            RectTransform rootRect = root.GetComponent<RectTransform>();
            rootRect.sizeDelta = new Vector2(280f, 84f);
            rootRect.localScale = Vector3.one * 0.0075f;

            // VisualRoot để chạy animation pop-in bung nảy kiểu Roblox
            GameObject visual = new GameObject("VisualRoot");
            visual.transform.SetParent(root.transform, false);
            RectTransform vRect = visual.AddComponent<RectTransform>();
            vRect.anchorMin = Vector2.zero;
            vRect.anchorMax = Vector2.one;
            vRect.offsetMin = Vector2.zero;
            vRect.offsetMax = Vector2.zero;

            Image bgImg = visual.AddComponent<Image>();
            bgImg.sprite = pillSprite;
            bgImg.type = pillSprite != null ? Image.Type.Sliced : Image.Type.Simple;
            bgImg.color = Color.white;

            Button btn = visual.AddComponent<Button>();
            ColorBlock cb = btn.colors;
            cb.highlightedColor = new Color(1.1f, 1.1f, 1.1f, 1f);
            cb.pressedColor = new Color(0.85f, 0.85f, 0.85f, 1f);
            btn.colors = cb;

            // Ô phím [F] vuông nổi bật bên trái (Roblox keycap badge)
            GameObject keyBadge = new GameObject("KeycapBadge");
            keyBadge.transform.SetParent(visual.transform, false);
            RectTransform kRect = keyBadge.AddComponent<RectTransform>();
            kRect.anchorMin = new Vector2(0f, 0.5f);
            kRect.anchorMax = new Vector2(0f, 0.5f);
            kRect.anchoredPosition = new Vector2(44f, 0f);
            kRect.sizeDelta = new Vector2(56f, 56f);
            Image kImg = keyBadge.AddComponent<Image>();
            kImg.sprite = keycapSprite;
            kImg.type = keycapSprite != null ? Image.Type.Sliced : Image.Type.Simple;
            kImg.raycastTarget = false;

            Text keyTxt = CreateLabel("KeyText", keyBadge.transform, "F", uiFont, 32, FontStyle.Bold, new Color(0.12f, 0.16f, 0.24f),
                Vector2.zero, new Vector2(56f, 56f));
            keyTxt.raycastTarget = false;

            // Nhãn hành động bên phải ("Mở cửa ống gió", "Bấm nút mở Platform")
            Text actionTxt = CreateLabel("ActionLabel", visual.transform, "Mở cửa", uiFont, 24, FontStyle.Bold, Color.white,
                new Vector2(34f, 0f), new Vector2(185f, 60f));
            actionTxt.alignment = TextAnchor.MiddleLeft;
            actionTxt.raycastTarget = false;

            WorldInteractPrompt prompt = root.AddComponent<WorldInteractPrompt>();
            SerializedObject so = new SerializedObject(prompt);
            so.FindProperty("worldCanvas").objectReferenceValue = canvas;
            so.FindProperty("visualRoot").objectReferenceValue = vRect;
            so.FindProperty("clickButton").objectReferenceValue = btn;
            so.FindProperty("actionLabel").objectReferenceValue = actionTxt;
            so.ApplyModifiedPropertiesWithoutUndo();

            return prompt;
        }

        private static GameObject CreateDustFallVfx()
        {
            string path = VfxFolder + "/VFX_DustFall.prefab";
            GameObject go = new GameObject("VFX_DustFall");
            ParticleSystem ps = go.AddComponent<ParticleSystem>();
            var main = ps.main;
            main.duration = 0.9f;
            main.loop = false;
            main.startLifetime = new ParticleSystem.MinMaxCurve(0.8f, 1.6f);
            main.startSpeed = new ParticleSystem.MinMaxCurve(0.4f, 1.5f);
            main.startSize = new ParticleSystem.MinMaxCurve(0.12f, 0.35f);
            main.startColor = new ParticleSystem.MinMaxGradient(new Color(0.68f, 0.60f, 0.48f, 0.85f), new Color(0.45f, 0.40f, 0.34f, 0.75f));
            main.gravityModifier = 1.35f;

            var emission = ps.emission;
            emission.rateOverTime = 0f;
            emission.SetBursts(new[] { new ParticleSystem.Burst(0f, 45), new ParticleSystem.Burst(0.25f, 25) });

            var shape = ps.shape;
            shape.shapeType = ParticleSystemShapeType.Box;
            shape.scale = new Vector3(2.2f, 0.3f, 0.8f);

            var col = ps.colorOverLifetime;
            col.enabled = true;
            Gradient g = new Gradient();
            g.SetKeys(
                new[] { new GradientColorKey(Color.white, 0f), new GradientColorKey(new Color(0.6f, 0.55f, 0.48f), 1f) },
                new[] { new GradientAlphaKey(0.9f, 0f), new GradientAlphaKey(0f, 1f) });
            col.color = g;

            ApplyDefaultParticleMaterial(go);
            GameObject prefab = PrefabUtility.SaveAsPrefabAsset(go, path);
            Object.DestroyImmediate(go);
            return prefab;
        }

        private static GameObject CreateButtonSparkVfx()
        {
            string path = VfxFolder + "/VFX_ButtonSpark.prefab";
            GameObject go = new GameObject("VFX_ButtonSpark");
            ParticleSystem ps = go.AddComponent<ParticleSystem>();
            var main = ps.main;
            main.duration = 0.5f;
            main.loop = false;
            main.startLifetime = new ParticleSystem.MinMaxCurve(0.3f, 0.65f);
            main.startSpeed = new ParticleSystem.MinMaxCurve(2.0f, 4.5f);
            main.startSize = new ParticleSystem.MinMaxCurve(0.08f, 0.18f);
            main.startColor = new ParticleSystem.MinMaxGradient(new Color(1f, 0.82f, 0.2f), new Color(0.3f, 0.9f, 1f));
            main.gravityModifier = 0.5f;

            var emission = ps.emission;
            emission.rateOverTime = 0f;
            emission.SetBursts(new[] { new ParticleSystem.Burst(0f, 28) });

            var shape = ps.shape;
            shape.shapeType = ParticleSystemShapeType.Sphere;
            shape.radius = 0.25f;

            ApplyDefaultParticleMaterial(go);
            GameObject prefab = PrefabUtility.SaveAsPrefabAsset(go, path);
            Object.DestroyImmediate(go);
            return prefab;
        }

        private static GameObject CreateDeathBurstVfx()
        {
            string path = VfxFolder + "/VFX_DeathBurst.prefab";
            GameObject go = new GameObject("VFX_DeathBurst");
            ParticleSystem ps = go.AddComponent<ParticleSystem>();
            var main = ps.main;
            main.duration = 0.6f;
            main.loop = false;
            main.startLifetime = new ParticleSystem.MinMaxCurve(0.5f, 1.1f);
            main.startSpeed = new ParticleSystem.MinMaxCurve(2.5f, 6.0f);
            main.startSize = new ParticleSystem.MinMaxCurve(0.15f, 0.35f);
            main.startColor = new ParticleSystem.MinMaxGradient(new Color(0.95f, 0.2f, 0.18f), new Color(0.25f, 0.08f, 0.08f));
            main.gravityModifier = 0.8f;

            var emission = ps.emission;
            emission.rateOverTime = 0f;
            emission.SetBursts(new[] { new ParticleSystem.Burst(0f, 40) });

            var shape = ps.shape;
            shape.shapeType = ParticleSystemShapeType.Sphere;
            shape.radius = 0.4f;

            ApplyDefaultParticleMaterial(go);
            GameObject prefab = PrefabUtility.SaveAsPrefabAsset(go, path);
            Object.DestroyImmediate(go);
            return prefab;
        }

        private static GameObject CreateWinConfettiVfx()
        {
            string path = VfxFolder + "/VFX_WinConfetti.prefab";
            GameObject go = new GameObject("VFX_WinConfetti");
            ParticleSystem ps = go.AddComponent<ParticleSystem>();
            var main = ps.main;
            main.duration = 1.5f;
            main.loop = false;
            main.startLifetime = new ParticleSystem.MinMaxCurve(1.4f, 2.6f);
            main.startSpeed = new ParticleSystem.MinMaxCurve(3.5f, 7.5f);
            main.startSize = new ParticleSystem.MinMaxCurve(0.14f, 0.26f);
            main.startColor = new ParticleSystem.MinMaxGradient(new Color(1f, 0.82f, 0.2f), new Color(0.28f, 0.88f, 0.55f));
            main.gravityModifier = 0.7f;

            var emission = ps.emission;
            emission.rateOverTime = 0f;
            emission.SetBursts(new[] { new ParticleSystem.Burst(0f, 65) });

            var shape = ps.shape;
            shape.shapeType = ParticleSystemShapeType.Cone;
            shape.angle = 35f;
            shape.radius = 0.5f;

            ApplyDefaultParticleMaterial(go);
            GameObject prefab = PrefabUtility.SaveAsPrefabAsset(go, path);
            Object.DestroyImmediate(go);
            return prefab;
        }

        private static void ApplyDefaultParticleMaterial(GameObject go)
        {
            ParticleSystemRenderer rend = go.GetComponent<ParticleSystemRenderer>();
            if (rend != null)
            {
                Material mat = AssetDatabase.GetBuiltinExtraResource<Material>("Default-Particle.mat");
                if (mat != null) rend.sharedMaterial = mat;
            }
        }

        private static void BuildStyledHudAndPausePanel(WorldInteractPrompt worldPrompt)
        {
            GameObject oldCanvas = GameObject.Find("HUD_Canvas");
            if (oldCanvas != null) Object.DestroyImmediate(oldCanvas);

            if (Object.FindObjectOfType<EventSystem>() == null)
            {
                GameObject es = new GameObject("EventSystem");
                es.AddComponent<EventSystem>();
                es.AddComponent<StandaloneInputModule>();
            }

            Sprite panelSprite = AssetDatabase.LoadAssetAtPath<Sprite>(UiSpriteFolder + "/UI_Panel_Chalkboard.png");
            Sprite btnPrimarySprite = AssetDatabase.LoadAssetAtPath<Sprite>(UiSpriteFolder + "/UI_Btn_Primary.png");
            Sprite btnDangerSprite = AssetDatabase.LoadAssetAtPath<Sprite>(UiSpriteFolder + "/UI_Btn_Danger.png");
            Sprite hintBarSprite = AssetDatabase.LoadAssetAtPath<Sprite>(UiSpriteFolder + "/UI_Hint_Bar.png");
            Sprite iconPauseSprite = AssetDatabase.LoadAssetAtPath<Sprite>(UiSpriteFolder + "/UI_Icon_Pause.png");
            Sprite iconResetSprite = AssetDatabase.LoadAssetAtPath<Sprite>(UiSpriteFolder + "/UI_Icon_Reset.png");

            Font uiFont = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            if (uiFont == null) uiFont = Resources.GetBuiltinResource<Font>("Arial.ttf");

            GameObject canvasObj = new GameObject("HUD_Canvas");
            Canvas canvas = canvasObj.AddComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            CanvasScaler scaler = canvasObj.AddComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1920f, 1080f);
            scaler.matchWidthOrHeight = 0.5f;
            canvasObj.AddComponent<GraphicRaycaster>();

            // 1. Góc trên phải tối giản kiểu Roblox: nút Pause & nút Reset
            Button resetBtn = CreateStyledButton("ResetButton", canvasObj.transform, "Reset", btnDangerSprite,
                new Vector2(1f, 1f), new Vector2(1f, 1f), new Vector2(-105f, -48f), new Vector2(150f, 56f), uiFont, out Text resetLbl);
            AddSmallIconToButton(resetBtn.transform, iconResetSprite, new Vector2(-46f, 0f), 34f);
            resetLbl.GetComponent<RectTransform>().offsetMin = new Vector2(26f, 0f);

            Button pauseBtn = CreateIconOnlyButton("PauseButton", canvasObj.transform, iconPauseSprite,
                new Vector2(1f, 1f), new Vector2(1f, 1f), new Vector2(-220f, -48f), 56f);

            // 2. Thanh gợi ý phím nhỏ tinh tế góc dưới trái kiểu Roblox
            GameObject hintBar = new GameObject("ControlsHintBar");
            hintBar.transform.SetParent(canvasObj.transform, false);
            RectTransform hRect = hintBar.AddComponent<RectTransform>();
            hRect.anchorMin = new Vector2(0f, 0f);
            hRect.anchorMax = new Vector2(0f, 0f);
            hRect.anchoredPosition = new Vector2(380f, 36f);
            hRect.sizeDelta = new Vector2(710f, 44f);
            Image hImg = hintBar.AddComponent<Image>();
            hImg.sprite = hintBarSprite;
            hImg.type = hintBarSprite != null ? Image.Type.Sliced : Image.Type.Simple;
            hImg.raycastTarget = false;

            Text hintTxt = CreateLabel("HintText", hintBar.transform,
                "WASD: Di chuyển   |   Space: Nhảy   |   F: Tương tác   |   Alt: Hiện chuột   |   Esc: Cài đặt",
                uiFont, 18, FontStyle.Bold, new Color(0.92f, 0.95f, 1f, 0.92f), Vector2.zero, new Vector2(685f, 36f));
            hintTxt.raycastTarget = false;

            // 3. Bảng trạng thái Death / Win
            GameObject statusPanel = CreateStyledPanel("StatusPanel", canvasObj.transform, panelSprite, new Vector2(600f, 260f));
            Text statusText = CreateLabel("StatusText", statusPanel.transform, "", uiFont, 34, FontStyle.Bold, Color.white,
                new Vector2(0f, 36f), new Vector2(520f, 120f));
            Button statusResetBtn = CreateStyledButton("StatusResetButton", statusPanel.transform, "Chơi lại (Reset)", btnPrimarySprite,
                new Vector2(0.5f, 0f), new Vector2(0.5f, 0f), new Vector2(0f, 52f), new Vector2(260f, 62f), uiFont, out _);

            // 4. Pause & Settings Panel (Esc)
            GameObject pausePanel = CreateStyledPanel("PausePanel", canvasObj.transform, panelSprite, new Vector2(640f, 520f));
            CreateLabel("PauseTitle", pausePanel.transform, "TẠM DỪNG & CÀI ĐẶT", uiFont, 34, FontStyle.Bold, new Color(1f, 0.85f, 0.42f),
                new Vector2(0f, 200f), new Vector2(540f, 56f));

            Slider volumeSlider = CreateSettingSlider("VolumeRow", pausePanel.transform, "Âm lượng", 0f, 1f, 0.85f, 105f, uiFont, out Text volValueText);
            Slider sensSlider = CreateSettingSlider("SensitivityRow", pausePanel.transform, "Độ nhạy chuột", 0.25f, 2.5f, 1.0f, 20f, uiFont, out Text sensValueText);
            Toggle holdToggle = CreateSettingToggle("CameraModeToggle", pausePanel.transform, "Giữ chuột trái để xoay cam (Đề gốc)", -60f, uiFont);

            Button resumeBtn = CreateStyledButton("ResumeButton", pausePanel.transform, "Tiếp tục", btnPrimarySprite,
                new Vector2(0.5f, 0f), new Vector2(0.5f, 0f), new Vector2(-125f, 62f), new Vector2(220f, 64f), uiFont, out _);
            Button pauseResetBtn = CreateStyledButton("PauseResetButton", pausePanel.transform, "Chơi lại", btnDangerSprite,
                new Vector2(0.5f, 0f), new Vector2(0.5f, 0f), new Vector2(125f, 62f), new Vector2(220f, 64f), uiFont, out _);

            // Gắn toàn bộ tham chiếu vào HudController
            HudController hud = canvasObj.AddComponent<HudController>();
            GameObject player = GameObject.Find("Player_Char9");
            ThirdPersonFreeCamera cam = Object.FindObjectOfType<ThirdPersonFreeCamera>();

            SerializedObject hudSo = new SerializedObject(hud);
            if (player != null)
            {
                hudSo.FindProperty("playerInteractor").objectReferenceValue = player.GetComponent<PlayerInteractor>();
                hudSo.FindProperty("playerHealth").objectReferenceValue = player.GetComponent<PlayerHealth>();
            }
            hudSo.FindProperty("freeCamera").objectReferenceValue = cam;
            hudSo.FindProperty("worldInteractPrompt").objectReferenceValue = worldPrompt;
            hudSo.FindProperty("resetButton").objectReferenceValue = resetBtn;
            hudSo.FindProperty("pauseButton").objectReferenceValue = pauseBtn;
            hudSo.FindProperty("statusPanel").objectReferenceValue = statusPanel;
            hudSo.FindProperty("statusTitleText").objectReferenceValue = statusText;
            hudSo.FindProperty("statusResetButton").objectReferenceValue = statusResetBtn;
            hudSo.FindProperty("pausePanel").objectReferenceValue = pausePanel;
            hudSo.FindProperty("volumeSlider").objectReferenceValue = volumeSlider;
            hudSo.FindProperty("volumeValueText").objectReferenceValue = volValueText;
            hudSo.FindProperty("sensitivitySlider").objectReferenceValue = sensSlider;
            hudSo.FindProperty("sensitivityValueText").objectReferenceValue = sensValueText;
            hudSo.FindProperty("holdLeftMouseToggle").objectReferenceValue = holdToggle;
            hudSo.FindProperty("resumeButton").objectReferenceValue = resumeBtn;
            hudSo.FindProperty("pauseResetButton").objectReferenceValue = pauseResetBtn;
            hudSo.ApplyModifiedPropertiesWithoutUndo();
        }

        private static GameObject CreateStyledPanel(string name, Transform parent, Sprite sprite, Vector2 size)
        {
            GameObject panel = new GameObject(name);
            panel.transform.SetParent(parent, false);
            RectTransform rect = panel.AddComponent<RectTransform>();
            rect.anchorMin = new Vector2(0.5f, 0.5f);
            rect.anchorMax = new Vector2(0.5f, 0.5f);
            rect.anchoredPosition = Vector2.zero;
            rect.sizeDelta = size;

            Image img = panel.AddComponent<Image>();
            img.sprite = sprite;
            img.type = sprite != null ? Image.Type.Sliced : Image.Type.Simple;
            img.color = Color.white;
            return panel;
        }

        private static Button CreateStyledButton(string name, Transform parent, string text, Sprite sprite,
            Vector2 anchorMin, Vector2 anchorMax, Vector2 pos, Vector2 size, Font font, out Text label)
        {
            GameObject btnObj = new GameObject(name);
            btnObj.transform.SetParent(parent, false);
            RectTransform rect = btnObj.AddComponent<RectTransform>();
            rect.anchorMin = anchorMin;
            rect.anchorMax = anchorMax;
            rect.anchoredPosition = pos;
            rect.sizeDelta = size;

            Image img = btnObj.AddComponent<Image>();
            img.sprite = sprite;
            img.type = sprite != null ? Image.Type.Sliced : Image.Type.Simple;
            img.color = Color.white;

            Button btn = btnObj.AddComponent<Button>();
            ColorBlock cb = btn.colors;
            cb.highlightedColor = new Color(1.08f, 1.08f, 1.08f, 1f);
            cb.pressedColor = new Color(0.82f, 0.82f, 0.82f, 1f);
            btn.colors = cb;

            GameObject txtObj = new GameObject("Label");
            txtObj.transform.SetParent(btnObj.transform, false);
            RectTransform tRect = txtObj.AddComponent<RectTransform>();
            tRect.anchorMin = Vector2.zero;
            tRect.anchorMax = Vector2.one;
            tRect.offsetMin = Vector2.zero;
            tRect.offsetMax = Vector2.zero;

            label = txtObj.AddComponent<Text>();
            label.font = font;
            label.fontSize = 23;
            label.fontStyle = FontStyle.Bold;
            label.alignment = TextAnchor.MiddleCenter;
            label.color = Color.white;
            label.text = text;
            return btn;
        }

        private static Button CreateIconOnlyButton(string name, Transform parent, Sprite icon,
            Vector2 anchorMin, Vector2 anchorMax, Vector2 pos, float size)
        {
            GameObject btnObj = new GameObject(name);
            btnObj.transform.SetParent(parent, false);
            RectTransform rect = btnObj.AddComponent<RectTransform>();
            rect.anchorMin = anchorMin;
            rect.anchorMax = anchorMax;
            rect.anchoredPosition = pos;
            rect.sizeDelta = new Vector2(size, size);

            Image img = btnObj.AddComponent<Image>();
            img.sprite = icon;
            img.color = Color.white;
            return btnObj.AddComponent<Button>();
        }

        private static void AddSmallIconToButton(Transform buttonTransform, Sprite icon, Vector2 pos, float size)
        {
            if (icon == null) return;
            GameObject obj = new GameObject("Icon");
            obj.transform.SetParent(buttonTransform, false);
            RectTransform rect = obj.AddComponent<RectTransform>();
            rect.anchorMin = new Vector2(0.5f, 0.5f);
            rect.anchorMax = new Vector2(0.5f, 0.5f);
            rect.anchoredPosition = pos;
            rect.sizeDelta = new Vector2(size, size);
            Image img = obj.AddComponent<Image>();
            img.sprite = icon;
            img.raycastTarget = false;
        }

        private static Text CreateLabel(string name, Transform parent, string text, Font font, int size, FontStyle style, Color color, Vector2 pos, Vector2 boxSize)
        {
            GameObject obj = new GameObject(name);
            obj.transform.SetParent(parent, false);
            RectTransform rect = obj.AddComponent<RectTransform>();
            rect.anchorMin = new Vector2(0.5f, 0.5f);
            rect.anchorMax = new Vector2(0.5f, 0.5f);
            rect.anchoredPosition = pos;
            rect.sizeDelta = boxSize;

            Text t = obj.AddComponent<Text>();
            t.font = font;
            t.fontSize = size;
            t.fontStyle = style;
            t.alignment = TextAnchor.MiddleCenter;
            t.color = color;
            t.text = text;
            return t;
        }

        private static Slider CreateSettingSlider(string name, Transform parent, string labelText, float min, float max, float defaultVal, float posY, Font font, out Text valueLabel)
        {
            GameObject row = new GameObject(name);
            row.transform.SetParent(parent, false);
            RectTransform rRect = row.AddComponent<RectTransform>();
            rRect.anchorMin = new Vector2(0.5f, 0.5f);
            rRect.anchorMax = new Vector2(0.5f, 0.5f);
            rRect.anchoredPosition = new Vector2(0f, posY);
            rRect.sizeDelta = new Vector2(540f, 64f);

            Text title = CreateLabel("Label", row.transform, labelText, font, 24, FontStyle.Bold, Color.white, new Vector2(-175f, 0f), new Vector2(190f, 44f));
            title.alignment = TextAnchor.MiddleLeft;

            valueLabel = CreateLabel("Value", row.transform, "", font, 22, FontStyle.Bold, new Color(1f, 0.85f, 0.42f), new Vector2(225f, 0f), new Vector2(85f, 44f));
            valueLabel.alignment = TextAnchor.MiddleRight;

            GameObject sliderObj = new GameObject("Slider");
            sliderObj.transform.SetParent(row.transform, false);
            RectTransform sRect = sliderObj.AddComponent<RectTransform>();
            sRect.anchorMin = new Vector2(0.5f, 0.5f);
            sRect.anchorMax = new Vector2(0.5f, 0.5f);
            sRect.anchoredPosition = new Vector2(30f, 0f);
            sRect.sizeDelta = new Vector2(260f, 28f);

            GameObject bg = new GameObject("Background");
            bg.transform.SetParent(sliderObj.transform, false);
            RectTransform bgRect = bg.AddComponent<RectTransform>();
            bgRect.anchorMin = new Vector2(0f, 0.25f);
            bgRect.anchorMax = new Vector2(1f, 0.75f);
            bgRect.offsetMin = Vector2.zero;
            bgRect.offsetMax = Vector2.zero;
            bg.AddComponent<Image>().color = new Color(0.12f, 0.16f, 0.22f, 1f);

            GameObject fillArea = new GameObject("Fill Area");
            fillArea.transform.SetParent(sliderObj.transform, false);
            RectTransform faRect = fillArea.AddComponent<RectTransform>();
            faRect.anchorMin = new Vector2(0f, 0.25f);
            faRect.anchorMax = new Vector2(1f, 0.75f);
            faRect.offsetMin = Vector2.zero;
            faRect.offsetMax = Vector2.zero;

            GameObject fill = new GameObject("Fill");
            fill.transform.SetParent(fillArea.transform, false);
            RectTransform fRect = fill.AddComponent<RectTransform>();
            fRect.anchorMin = Vector2.zero;
            fRect.anchorMax = Vector2.one;
            fRect.offsetMin = Vector2.zero;
            fRect.offsetMax = Vector2.zero;
            fill.AddComponent<Image>().color = new Color(0.95f, 0.68f, 0.20f, 1f);

            GameObject handleArea = new GameObject("Handle Slide Area");
            handleArea.transform.SetParent(sliderObj.transform, false);
            RectTransform haRect = handleArea.AddComponent<RectTransform>();
            haRect.anchorMin = Vector2.zero;
            haRect.anchorMax = Vector2.one;
            haRect.offsetMin = Vector2.zero;
            haRect.offsetMax = Vector2.zero;

            GameObject handle = new GameObject("Handle");
            handle.transform.SetParent(handleArea.transform, false);
            RectTransform hRect = handle.AddComponent<RectTransform>();
            hRect.sizeDelta = new Vector2(28f, 28f);
            Image handleImg = handle.AddComponent<Image>();
            handleImg.color = Color.white;

            Slider slider = sliderObj.AddComponent<Slider>();
            slider.fillRect = fRect;
            slider.handleRect = hRect;
            slider.targetGraphic = handleImg;
            slider.minValue = min;
            slider.maxValue = max;
            slider.value = defaultVal;
            return slider;
        }

        private static Toggle CreateSettingToggle(string name, Transform parent, string labelText, float posY, Font font)
        {
            GameObject obj = new GameObject(name);
            obj.transform.SetParent(parent, false);
            RectTransform rect = obj.AddComponent<RectTransform>();
            rect.anchorMin = new Vector2(0.5f, 0.5f);
            rect.anchorMax = new Vector2(0.5f, 0.5f);
            rect.anchoredPosition = new Vector2(0f, posY);
            rect.sizeDelta = new Vector2(540f, 48f);

            GameObject bg = new GameObject("Background");
            bg.transform.SetParent(obj.transform, false);
            RectTransform bgRect = bg.AddComponent<RectTransform>();
            bgRect.anchorMin = new Vector2(0f, 0.5f);
            bgRect.anchorMax = new Vector2(0f, 0.5f);
            bgRect.anchoredPosition = new Vector2(22f, 0f);
            bgRect.sizeDelta = new Vector2(34f, 34f);
            Image bgImg = bg.AddComponent<Image>();
            bgImg.color = new Color(0.14f, 0.19f, 0.26f, 1f);

            GameObject check = new GameObject("Checkmark");
            check.transform.SetParent(bg.transform, false);
            RectTransform cRect = check.AddComponent<RectTransform>();
            cRect.anchorMin = new Vector2(0.18f, 0.18f);
            cRect.anchorMax = new Vector2(0.82f, 0.82f);
            cRect.offsetMin = Vector2.zero;
            cRect.offsetMax = Vector2.zero;
            Image checkImg = check.AddComponent<Image>();
            checkImg.color = new Color(0.95f, 0.68f, 0.20f, 1f);

            Text lbl = CreateLabel("Label", obj.transform, labelText, font, 22, FontStyle.Normal, Color.white, new Vector2(30f, 0f), new Vector2(465f, 44f));
            lbl.alignment = TextAnchor.MiddleLeft;

            Toggle toggle = obj.AddComponent<Toggle>();
            toggle.targetGraphic = bgImg;
            toggle.graphic = checkImg;
            toggle.isOn = false;
            return toggle;
        }
    }
}
