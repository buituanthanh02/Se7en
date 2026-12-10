using System.IO;
using Se7en.CameraSystem;
using Se7en.Player;
using UnityEditor;
using UnityEditor.Animations;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace Se7en.EditorTools
{
    /// <summary>
    /// Công cụ Editor tự động cấu hình import FBX, tạo Config, AnimatorController, Prefab Player_Char9
    /// và dựng bố cục nền trong SampleScene cho nhánh 001-map-and-player.
    /// </summary>
    public static class Se7enBranch001Setup
    {
        private const string Room1Path = "Assets/GraphicAssets/MapSchool/1.fbx";
        private const string Room2Path = "Assets/GraphicAssets/MapSchool/2.fbx";
        private const string Char9Path = "Assets/GraphicAssets/Char9.fbx";

        private const string ConfigFolder = "Assets/_Project/Config";
        private const string AnimFolder = "Assets/_Project/Animations";
        private const string PrefabFolder = "Assets/_Project/Prefabs";

        private const string PlayerConfigPath = ConfigFolder + "/DefaultPlayerConfig.asset";
        private const string CameraConfigPath = ConfigFolder + "/DefaultCameraConfig.asset";
        private const string AnimatorPath = AnimFolder + "/Char9Animator.controller";
        private const string PlayerPrefabPath = PrefabFolder + "/Player_Char9.prefab";

        [MenuItem("Tools/Se7en/Setup 001 - Map, Player & Camera")]
        public static void RunSetup()
        {
            EnsureFolders();
            ConfigureModelImporters();

            PlayerConfig playerConfig = CreateOrLoadAsset<PlayerConfig>(PlayerConfigPath);
            CameraConfig cameraConfig = CreateOrLoadAsset<CameraConfig>(CameraConfigPath);
            AnimatorController animatorController = CreateOrUpdateAnimatorController();

            GameObject playerPrefab = CreatePlayerPrefab(playerConfig, animatorController);
            SetupSampleScene(playerPrefab, cameraConfig);

            if (AssetDatabase.IsValidFolder("Assets/Screenshots"))
            {
                AssetDatabase.DeleteAsset("Assets/Screenshots");
            }

            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();
            Debug.Log("[Se7enSetup001] Hoàn tất dựng Map 2 phòng, Prefab Player_Char9, Animator và ThirdPersonFreeCamera.");
        }

        [MenuItem("Tools/Se7en/Inspect Map Bounds")]
        public static void InspectMapBounds()
        {
            var sb = new System.Text.StringBuilder();
            sb.AppendLine("=== SPHERECAST (r=0.38) THROUGH ALL 4 VENT DOORS (BOTH DIRS) ===");
            SphereLog(sb, "Door1 Room1->Vent (-Z)", new Vector3(12.05f, 6.45f, -6.5f), Vector3.back, 4f);
            SphereLog(sb, "Door1 Vent->Room1 (+Z)", new Vector3(12.05f, 6.45f, -10.5f), Vector3.forward, 4f);
            SphereLog(sb, "Door2 Vent1->Room2 (+X)", new Vector3(15.5f, 6.45f, -12.92f), Vector3.right, 5f);
            SphereLog(sb, "Door2 Room2->Vent1 (-X)", new Vector3(20.5f, 6.45f, -12.92f), Vector3.left, 5f);
            SphereLog(sb, "Door3 Room2->Vent2 (-X)", new Vector3(20.5f, 7.45f, 14.26f), Vector3.left, 4f);
            SphereLog(sb, "Door3 Vent2->Room2 (+X)", new Vector3(16.5f, 7.45f, 14.26f), Vector3.right, 4f);
            SphereLog(sb, "Door4 Vent2->End (-X)", new Vector3(3.2f, 7.45f, 22.34f), Vector3.left, 4f);
            SphereLog(sb, "Door4 End->Vent2 (+X)", new Vector3(-0.8f, 7.45f, 22.34f), Vector3.right, 4f);

            sb.AppendLine("=== VENT FLOOR HEIGHTS ===");
            FloorLog(sb, "Room1 Vent entrance", new Vector3(12.05f, 7.2f, -10.0f));
            FloorLog(sb, "Room1 Vent corner", new Vector3(12.05f, 7.2f, -12.92f));
            FloorLog(sb, "Room1 Vent exit", new Vector3(16.0f, 7.2f, -12.92f));
            FloorLog(sb, "Room2 Table 2.001", new Vector3(19.5f, 7.2f, -12.92f));
            FloorLog(sb, "Room2 Table 2.002", new Vector3(20.0f, 8.2f, 14.26f));
            FloorLog(sb, "Room2 Vent2 start", new Vector3(16.0f, 8.2f, 14.26f));
            FloorLog(sb, "Room2 Vent2 mid", new Vector3(10.0f, 8.2f, 18.30f));
            FloorLog(sb, "Room2 Vent2 end", new Vector3(3.0f, 8.2f, 22.34f));

            File.WriteAllText("Temp/vent_check.txt", sb.ToString());
            Debug.Log("[InspectMapBounds] Wrote Temp/vent_check.txt");
        }

        private static void SphereLog(System.Text.StringBuilder sb, string label, Vector3 origin, Vector3 dir, float dist)
        {
            RaycastHit[] hits = Physics.SphereCastAll(origin, 0.35f, dir, dist);
            System.Array.Sort(hits, (a, b) => a.distance.CompareTo(b.distance));
            sb.Append(label + ": ");
            foreach (var h in hits)
            {
                sb.Append($"{h.collider.name}(trig={h.collider.isTrigger})@{h.distance:F2}m | ");
            }
            sb.AppendLine();
        }

        private static void FloorLog(System.Text.StringBuilder sb, string label, Vector3 origin)
        {
            if (Physics.Raycast(origin, Vector3.down, out RaycastHit hit, 10f))
                sb.AppendLine($"{label,-22}: hit {hit.collider.name} at y={hit.point.y:F2}");
            else
                sb.AppendLine($"{label,-22}: NO FLOOR HIT!");
        }

        private static void DumpRoom(System.Text.StringBuilder sb, string label, GameObject room)
        {
            if (room == null) return;
            sb.AppendLine("=== " + label + " ===");
            foreach (Transform child in room.transform)
            {
                Bounds b = CalculateCombinedBounds(child.gameObject);
                sb.AppendLine($"{child.name,-22} center=({b.center.x,6:F2},{b.center.y,6:F2},{b.center.z,6:F2}) size=({b.size.x,6:F2},{b.size.y,6:F2},{b.size.z,6:F2})");
            }
        }

        private static void EnsureFolders()
        {
            CreateFolderIfMissing("Assets", "_Project");
            CreateFolderIfMissing("Assets/_Project", "Config");
            CreateFolderIfMissing("Assets/_Project", "Animations");
            CreateFolderIfMissing("Assets/_Project", "Prefabs");
            CreateFolderIfMissing("Assets/_Project", "Materials");
        }

        private static void CreateFolderIfMissing(string parent, string folderName)
        {
            string full = parent + "/" + folderName;
            if (!AssetDatabase.IsValidFolder(full))
            {
                AssetDatabase.CreateFolder(parent, folderName);
            }
        }

        private static void ConfigureModelImporters()
        {
            EnableMeshColliders(Room1Path);
            EnableMeshColliders(Room2Path);

            ModelImporter charImporter = AssetImporter.GetAtPath(Char9Path) as ModelImporter;
            if (charImporter != null)
            {
                bool changed = false;
                if (charImporter.animationType != ModelImporterAnimationType.Human)
                {
                    charImporter.animationType = ModelImporterAnimationType.Human;
                    changed = true;
                }

                if (charImporter.avatarSetup != ModelImporterAvatarSetup.CreateFromThisModel)
                {
                    charImporter.avatarSetup = ModelImporterAvatarSetup.CreateFromThisModel;
                    changed = true;
                }

                if (changed)
                {
                    charImporter.SaveAndReimport();
                }

                Avatar avatar = AssetDatabase.LoadAssetAtPath<Avatar>(Char9Path);
                Debug.Log("[Se7enSetup001] Char9 Humanoid Avatar valid=" + (avatar != null && avatar.isValid && avatar.isHuman));
            }
        }

        private static void EnableMeshColliders(string assetPath)
        {
            ModelImporter importer = AssetImporter.GetAtPath(assetPath) as ModelImporter;
            if (importer != null && !importer.addCollider)
            {
                importer.addCollider = true;
                importer.SaveAndReimport();
            }
        }

        private static T CreateOrLoadAsset<T>(string path) where T : ScriptableObject
        {
            T asset = AssetDatabase.LoadAssetAtPath<T>(path);
            if (asset == null)
            {
                asset = ScriptableObject.CreateInstance<T>();
                AssetDatabase.CreateAsset(asset, path);
            }

            return asset;
        }

        private static AnimatorController CreateOrUpdateAnimatorController()
        {
            if (File.Exists(AnimatorPath))
            {
                AssetDatabase.DeleteAsset(AnimatorPath);
            }

            AnimatorController controller = AnimatorController.CreateAnimatorControllerAtPath(AnimatorPath);
            controller.AddParameter("Speed", AnimatorControllerParameterType.Float);
            controller.AddParameter("IsGrounded", AnimatorControllerParameterType.Bool);
            controller.AddParameter("Jump", AnimatorControllerParameterType.Trigger);
            controller.AddParameter("Interact", AnimatorControllerParameterType.Trigger);
            controller.AddParameter("Death", AnimatorControllerParameterType.Trigger);

            AnimatorStateMachine sm = controller.layers[0].stateMachine;
            AnimatorState idleState = sm.AddState("Idle", new Vector3(260f, 40f, 0f));
            AnimatorState runState = sm.AddState("Run", new Vector3(520f, 40f, 0f));
            AnimatorState jumpState = sm.AddState("Jump", new Vector3(390f, -80f, 0f));
            AnimatorState interactState = sm.AddState("Interact", new Vector3(260f, 160f, 0f));
            AnimatorState deathState = sm.AddState("Death", new Vector3(520f, 160f, 0f));
            sm.defaultState = idleState;

            AnimatorStateTransition idleToRun = idleState.AddTransition(runState);
            idleToRun.hasExitTime = false;
            idleToRun.duration = 0.1f;
            idleToRun.AddCondition(AnimatorConditionMode.Greater, 0.05f, "Speed");

            AnimatorStateTransition runToIdle = runState.AddTransition(idleState);
            runToIdle.hasExitTime = false;
            runToIdle.duration = 0.1f;
            runToIdle.AddCondition(AnimatorConditionMode.Less, 0.05f, "Speed");

            AnimatorStateTransition anyToJump = sm.AddAnyStateTransition(jumpState);
            anyToJump.hasExitTime = false;
            anyToJump.duration = 0.05f;
            anyToJump.AddCondition(AnimatorConditionMode.If, 0f, "Jump");

            AnimatorStateTransition jumpToIdle = jumpState.AddTransition(idleState);
            jumpToIdle.hasExitTime = false;
            jumpToIdle.duration = 0.1f;
            jumpToIdle.AddCondition(AnimatorConditionMode.If, 0f, "IsGrounded");
            jumpToIdle.AddCondition(AnimatorConditionMode.Less, 0.05f, "Speed");

            AnimatorStateTransition jumpToRun = jumpState.AddTransition(runState);
            jumpToRun.hasExitTime = false;
            jumpToRun.duration = 0.1f;
            jumpToRun.AddCondition(AnimatorConditionMode.If, 0f, "IsGrounded");
            jumpToRun.AddCondition(AnimatorConditionMode.Greater, 0.05f, "Speed");

            AnimatorStateTransition anyToInteract = sm.AddAnyStateTransition(interactState);
            anyToInteract.hasExitTime = false;
            anyToInteract.duration = 0.08f;
            anyToInteract.AddCondition(AnimatorConditionMode.If, 0f, "Interact");

            AnimatorStateTransition interactToIdle = interactState.AddTransition(idleState);
            interactToIdle.hasExitTime = true;
            interactToIdle.exitTime = 0.9f;
            interactToIdle.duration = 0.1f;

            AnimatorStateTransition anyToDeath = sm.AddAnyStateTransition(deathState);
            anyToDeath.hasExitTime = false;
            anyToDeath.duration = 0.1f;
            anyToDeath.canTransitionToSelf = false;
            anyToDeath.AddCondition(AnimatorConditionMode.If, 0f, "Death");

            EditorUtility.SetDirty(controller);
            return controller;
        }

        private static GameObject CreatePlayerPrefab(PlayerConfig playerConfig, AnimatorController animatorController)
        {
            GameObject charAsset = AssetDatabase.LoadAssetAtPath<GameObject>(Char9Path);
            if (charAsset == null)
            {
                Debug.LogError("[Se7enSetup001] Không tìm thấy " + Char9Path);
                return null;
            }

            GameObject root = new GameObject("Player_Char9");
            root.tag = "Player";

            CharacterController cc = root.AddComponent<CharacterController>();
            cc.height = 1.75f;
            cc.radius = 0.35f;
            cc.center = new Vector3(0f, 0.875f, 0f);
            cc.stepOffset = 0.45f;
            cc.slopeLimit = 50f;

            PlayerMovement movement = root.AddComponent<PlayerMovement>();
            PlayerAnimation playerAnim = root.AddComponent<PlayerAnimation>();

            GameObject visual = (GameObject)PrefabUtility.InstantiatePrefab(charAsset, root.transform);
            visual.name = "Char9_Model";
            visual.transform.localPosition = Vector3.zero;
            visual.transform.localRotation = Quaternion.identity;

            // Đo chiều cao thực tế của mesh Char9 để tự động quy đổi về đúng 1.75m.
            Bounds rawBounds = CalculateCombinedBounds(visual);
            float rawHeight = rawBounds.size.y > 0.001f ? rawBounds.size.y : 15f;
            float uniformScale = 1.75f / rawHeight;
            visual.transform.localScale = Vector3.one * uniformScale;

            Bounds scaledBounds = CalculateCombinedBounds(visual);
            visual.transform.localPosition = new Vector3(0f, -scaledBounds.min.y, 0f);
            Debug.Log($"[Se7enSetup001] Char9 rawHeight={rawHeight:F2} -> scale={uniformScale:F4}, scaledSize={scaledBounds.size}");

            Animator anim = visual.GetComponent<Animator>();
            if (anim == null)
            {
                anim = visual.AddComponent<Animator>();
            }
            anim.runtimeAnimatorController = animatorController;
            anim.applyRootMotion = false;

            GameObject camTarget = new GameObject("CameraTarget");
            camTarget.transform.SetParent(root.transform, false);
            camTarget.transform.localPosition = new Vector3(0f, 1.45f, 0f);

            SerializedObject movSo = new SerializedObject(movement);
            movSo.FindProperty("config").objectReferenceValue = playerConfig;
            movSo.ApplyModifiedPropertiesWithoutUndo();

            SerializedObject animSo = new SerializedObject(playerAnim);
            animSo.FindProperty("animator").objectReferenceValue = anim;
            animSo.FindProperty("playerMovement").objectReferenceValue = movement;
            animSo.ApplyModifiedPropertiesWithoutUndo();

            GameObject savedPrefab = PrefabUtility.SaveAsPrefabAsset(root, PlayerPrefabPath);
            Object.DestroyImmediate(root);
            return savedPrefab;
        }

        private static void SetupSampleScene(GameObject playerPrefab, CameraConfig cameraConfig)
        {
            Scene scene = SceneManager.GetActiveScene();

            DestroyIfExists("Char9_Preview");
            DestroyIfExists("Room1");
            DestroyIfExists("Room2");
            DestroyIfExists("Map");
            DestroyIfExists("Player_Char9");

            GameObject mapRoot = new GameObject("Map");
            GameObject room1Asset = AssetDatabase.LoadAssetAtPath<GameObject>(Room1Path);
            GameObject room2Asset = AssetDatabase.LoadAssetAtPath<GameObject>(Room2Path);

            GameObject room1 = (GameObject)PrefabUtility.InstantiatePrefab(room1Asset, mapRoot.transform);
            room1.name = "Room1";
            room1.transform.localPosition = Vector3.zero;
            room1.transform.localRotation = Quaternion.identity;

            GameObject room2 = (GameObject)PrefabUtility.InstantiatePrefab(room2Asset, mapRoot.transform);
            room2.name = "Room2";
            room2.transform.localPosition = Vector3.zero;
            room2.transform.localRotation = Quaternion.identity;

            // Đo mặt sàn phòng 1 tại khu vực tủ đồ (Locker.001..004) bằng Raycast để đặt chân Char9 khớp sàn.
            Vector3 spawnPos = new Vector3(0f, 0.05f, 5.2f);
            if (Physics.Raycast(new Vector3(0f, 5f, 5.2f), Vector3.down, out RaycastHit floorHit, 10f))
            {
                spawnPos = floorHit.point + Vector3.up * 0.05f;
                Debug.Log($"[Se7enSetup001] Floor raycast hit '{floorHit.collider.name}' at y={floorHit.point.y:F3}");
            }

            // Đo chiều cao ống thông gió Vent để kiểm tra tỷ lệ Char9 (1.75m).
            Transform vent = room1.transform.Find("Vent");
            if (vent != null)
            {
                Bounds ventBounds = CalculateCombinedBounds(vent.gameObject);
                Debug.Log($"[Se7enSetup001] Room1/Vent bounds center={ventBounds.center}, size={ventBounds.size}");
            }

            GameObject playerInstance = (GameObject)PrefabUtility.InstantiatePrefab(playerPrefab);
            playerInstance.name = "Player_Char9";
            playerInstance.transform.position = spawnPos;
            playerInstance.transform.rotation = Quaternion.Euler(0f, 180f, 0f);

            Camera mainCam = Camera.main;
            if (mainCam != null)
            {
                ThirdPersonFreeCamera freeCam = mainCam.GetComponent<ThirdPersonFreeCamera>();
                if (freeCam == null)
                {
                    freeCam = mainCam.gameObject.AddComponent<ThirdPersonFreeCamera>();
                }

                Transform camTarget = playerInstance.transform.Find("CameraTarget");
                SerializedObject camSo = new SerializedObject(freeCam);
                camSo.FindProperty("target").objectReferenceValue = camTarget;
                camSo.FindProperty("config").objectReferenceValue = cameraConfig;
                camSo.ApplyModifiedPropertiesWithoutUndo();

                // Đặt vị trí camera ban đầu phía sau lưng Char9 cho đẹp ngay cả khi chưa bấm Play.
                Vector3 pivot = camTarget != null ? camTarget.position : spawnPos + Vector3.up * 1.45f;
                Quaternion initRot = Quaternion.Euler(cameraConfig.initialPitch, 180f, 0f);
                mainCam.transform.position = pivot + (initRot * Vector3.back) * cameraConfig.distance;
                mainCam.transform.rotation = initRot;
            }

            EditorSceneManager.MarkSceneDirty(scene);
            EditorSceneManager.SaveScene(scene);
        }

        private static void DestroyIfExists(string objectName)
        {
            GameObject existing = GameObject.Find(objectName);
            if (existing != null)
            {
                Object.DestroyImmediate(existing);
            }
        }

        private static Bounds CalculateCombinedBounds(GameObject target)
        {
            Renderer[] renderers = target.GetComponentsInChildren<Renderer>(true);
            if (renderers.Length == 0)
            {
                return new Bounds(target.transform.position, Vector3.one);
            }

            Bounds bounds = renderers[0].bounds;
            for (int i = 1; i < renderers.Length; i++)
            {
                bounds.Encapsulate(renderers[i].bounds);
            }

            return bounds;
        }
    }
}
