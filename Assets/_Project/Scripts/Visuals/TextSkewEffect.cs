using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace Se7en.Visuals
{
    /// <summary>
    /// Hiệu ứng bẻ nghiêng (skew) nhẹ các vertex của UI Text để tạo cảm giác méo mó rùng rợn cho chữ đỏ Ngày 2.
    /// Tách riêng 1 class = 1 file đúng quy chuẩn Unity serialization.
    /// </summary>
    public class TextSkewEffect : BaseMeshEffect
    {
        [Tooltip("Góc nghiêng ngang (độ) áp lên đỉnh chữ.")]
        public float skewDegrees = 8f;

        private readonly List<UIVertex> _verts = new List<UIVertex>();

        public override void ModifyMesh(VertexHelper vh)
        {
            if (!IsActive() || vh.currentVertCount == 0)
            {
                return;
            }

            _verts.Clear();
            vh.GetUIVertexStream(_verts);

            float tanSkew = Mathf.Tan(skewDegrees * Mathf.Deg2Rad);
            for (int i = 0; i < _verts.Count; i++)
            {
                UIVertex v = _verts[i];
                v.position.x += v.position.y * tanSkew;
                _verts[i] = v;
            }

            vh.Clear();
            vh.AddUIVertexTriangleStream(_verts);
        }
    }
}
