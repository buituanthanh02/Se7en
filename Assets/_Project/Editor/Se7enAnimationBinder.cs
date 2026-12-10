using System.Collections.Generic;
using UnityEditor;
using UnityEditor.Animations;
using UnityEngine;

namespace Se7en.EditorTools
{
    /// <summary>
    /// Tự động chuyển 5 file FBX Mixamo sang Humanoid Rig (dùng Avatar của Char9),
    /// cấu hình Loop + Bake Into Pose, và gắn vào 5 state trong Char9Animator.controller.
    /// </summary>
    public static class Se7enAnimationBinder
    {
        private const string Char9Path = "Assets/GraphicAssets/Char9.fbx";
        private const string AnimatorPath = "Assets/_Project/Animations/Char9Animator.controller";

        private static readonly (string stateName, string fbxPath, bool loop)[] ClipBindings =
        {
            ("Idle", "Assets/_Project/Animations/Breathing Idle.fbx", true),
            ("Run", "Assets/_Project/Animations/Standard Run.fbx", true),
            ("Jump", "Assets/_Project/Animations/Jumping Up.fbx", false),
            ("Interact", "Assets/_Project/Animations/Button Pushing.fbx", false),
            ("Death", "Assets/_Project/Animations/Dying.fbx", false),
        };

        [MenuItem("Tools/Se7en/Bind Mixamo Animations")]
        public static void BindAll()
        {
            Avatar char9Avatar = AssetDatabase.LoadAssetAtPath<Avatar>(Char9Path);
            if (char9Avatar == null || !char9Avatar.isValid || !char9Avatar.isHuman)
            {
                Debug.LogError("[Se7enAnimationBinder] Char9 Avatar chưa hợp lệ. Hãy chạy Setup 001 trước.");
                return;
            }

            AnimatorController controller = AssetDatabase.LoadAssetAtPath<AnimatorController>(AnimatorPath);
            if (controller == null)
            {
                Debug.LogError("[Se7enAnimationBinder] Không tìm thấy " + AnimatorPath);
                return;
            }

            var resolvedClips = new Dictionary<string, AnimationClip>();

            foreach (var entry in ClipBindings)
            {
                ConfigureMixamoFbx(entry.fbxPath, char9Avatar, entry.stateName, entry.loop);
                AnimationClip clip = FindMainAnimationClip(entry.fbxPath);
                if (clip != null)
                {
                    resolvedClips[entry.stateName] = clip;
                    Debug.Log($"[Se7enAnimationBinder] Bound {entry.stateName} <- {entry.fbxPath} (clip='{clip.name}', len={clip.length:F2}s, loop={clip.isLooping})");
                }
                else
                {
                    Debug.LogError($"[Se7enAnimationBinder] Không tìm thấy AnimationClip trong {entry.fbxPath}");
                }
            }

            AnimatorStateMachine sm = controller.layers[0].stateMachine;
            int boundCount = 0;
            foreach (ChildAnimatorState child in sm.states)
            {
                if (resolvedClips.TryGetValue(child.state.name, out AnimationClip clip))
                {
                    child.state.motion = clip;
                    boundCount++;
                }
            }

            EditorUtility.SetDirty(controller);
            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();
            Debug.Log($"[Se7enAnimationBinder] Đã gắn {boundCount}/5 clip animation vào Char9Animator.controller.");
        }

        private static void ConfigureMixamoFbx(string assetPath, Avatar sourceAvatar, string clipName, bool loop)
        {
            ModelImporter importer = AssetImporter.GetAtPath(assetPath) as ModelImporter;
            if (importer == null)
            {
                Debug.LogError("[Se7enAnimationBinder] Không đọc được ModelImporter tại " + assetPath);
                return;
            }

            // Phải dùng CreateFromThisModel cho từng file Mixamo vì tên bone Mixamo (mixamorig:Hips)
            // khác tên bone của Char9 (spine). Unity sẽ tự retarget qua Humanoid Muscle Space!
            importer.animationType = ModelImporterAnimationType.Human;
            importer.avatarSetup = ModelImporterAvatarSetup.CreateFromThisModel;
            importer.sourceAvatar = null;
            importer.importAnimation = true;
            importer.SaveAndReimport();

            // Sau khi reimport Humanoid, cập nhật clipAnimations (Loop + Bake Into Pose để chân bám sàn, không trôi).
            ModelImporterClipAnimation[] clips = importer.clipAnimations;
            if (clips == null || clips.Length == 0)
            {
                clips = importer.defaultClipAnimations;
            }

            if (clips != null && clips.Length > 0)
            {
                for (int i = 0; i < clips.Length; i++)
                {
                    clips[i].name = clipName;
                    clips[i].loopTime = loop;
                    clips[i].loopPose = loop;
                    clips[i].lockRootRotation = true;
                    clips[i].lockRootHeightY = true;
                    clips[i].lockRootPositionXZ = true;
                    clips[i].keepOriginalOrientation = true;
                    clips[i].keepOriginalPositionY = true;
                    clips[i].keepOriginalPositionXZ = true;
                }

                importer.clipAnimations = clips;
                importer.SaveAndReimport();
            }
        }

        private static AnimationClip FindMainAnimationClip(string assetPath)
        {
            Object[] all = AssetDatabase.LoadAllAssetsAtPath(assetPath);
            for (int i = 0; i < all.Length; i++)
            {
                if (all[i] is AnimationClip clip && !clip.name.StartsWith("__preview__"))
                {
                    return clip;
                }
            }

            return null;
        }
    }
}
