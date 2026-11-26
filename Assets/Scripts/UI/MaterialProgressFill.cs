using UnityEngine;
using UnityEngine.UI;

namespace SurvivalGame.UI
{
    public sealed class MaterialProgressFill : Image
    {
        protected override void OnPopulateMesh(VertexHelper mesh)
        {
            mesh.Clear();
            float progress = fillAmount;
            if (progress <= 0f) return;

            Rect rect = GetPixelAdjustedRect();
            float endX = rect.xMin + rect.width * progress;
            Color32 tint = color;
            mesh.AddVert(new Vector3(rect.xMin, rect.yMin), tint, new Vector2(0f, 0f));
            mesh.AddVert(new Vector3(rect.xMin, rect.yMax), tint, new Vector2(0f, 1f));
            mesh.AddVert(new Vector3(endX, rect.yMax), tint, new Vector2(1f, 1f));
            mesh.AddVert(new Vector3(endX, rect.yMin), tint, new Vector2(1f, 0f));
            mesh.AddTriangle(0, 1, 2);
            mesh.AddTriangle(2, 3, 0);
        }
    }
}
