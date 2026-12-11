using Se7en.CameraSystem;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace Se7en.EditorTools
{
    /// <summary>
    /// Công cụ Editor triển khai phiếu 003 theo từng mốc P0 / P1 / P2 độc lập để commit nhỏ gọn.
    /// </summary>
    public static class Se7enPolish003Setup
    {
        private const string MatFolder = "Assets/_Project/Materials";
        private const string SkyboxMatPath = MatFolder + "/Mat_GradientSkybox.mat";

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
    }
}
