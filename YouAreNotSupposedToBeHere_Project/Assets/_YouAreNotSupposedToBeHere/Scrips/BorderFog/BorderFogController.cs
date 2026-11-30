using System.Collections;
using UnityEngine;

namespace BorderFog
{
    [ExecuteAlways]
    [DisallowMultipleComponent]
    [AddComponentMenu("Rendering/Border Fog Controller")]
    public class BorderFogController : MonoBehaviour
    {
        public enum AreaShape { Circle, RoundedRectangle }

        [Header("Area")]
        public AreaShape shape = AreaShape.RoundedRectangle;

        [Min(0f)] public float radius = 8f;

        public Vector2 areaSize = new Vector2(13f, 11f);

        [Min(0f)] public float cornerRadius = 2f;

        public BoxCollider fitToCollider;

        [Header("Size")]
        [Min(0f)] public float size = 1f;

        static readonly int CenterId = Shader.PropertyToID("_BorderFogCenter");
        static readonly int ShapeId  = Shader.PropertyToID("_BorderFogShape");

        Coroutine _sizeRoutine;

        void OnEnable()   => Push();
        void LateUpdate() => Push();
        void OnValidate() => Push();

        void OnDisable()
        {
            Shader.SetGlobalVector(ShapeId, Vector4.zero);
        }

        public void SetSize(float newSize)
        {
            size = Mathf.Max(0f, newSize);
            Push();
        }

        public void AnimateSize(float targetSize, float duration)
        {
            if (!Application.isPlaying) { SetSize(targetSize); return; }
            if (_sizeRoutine != null) StopCoroutine(_sizeRoutine);
            _sizeRoutine = StartCoroutine(AnimateSizeRoutine(Mathf.Max(0f, targetSize), Mathf.Max(0f, duration)));
        }

        IEnumerator AnimateSizeRoutine(float target, float duration)
        {
            float start = size;
            float t = 0f;
            while (t < duration)
            {
                t += Time.deltaTime;
                float k = Mathf.SmoothStep(0f, 1f, t / duration);
                size = Mathf.Lerp(start, target, k);
                yield return null;
            }
            size = target;
            _sizeRoutine = null;
        }

        void GetArea(out Vector3 center, out float yawDeg, out Vector2 half, out float corner)
        {
            if (fitToCollider != null)
            {
                Transform boxTransform = fitToCollider.transform;
                center = boxTransform.TransformPoint(fitToCollider.center);
                yawDeg = boxTransform.eulerAngles.y;
                Vector3 scale = boxTransform.lossyScale;
                half = new Vector2(Mathf.Abs(fitToCollider.size.x * scale.x), Mathf.Abs(fitToCollider.size.z * scale.z)) * 0.5f;
                corner = cornerRadius;
            }
            else
            {
                center = transform.position;
                yawDeg = transform.eulerAngles.y;
                if (shape == AreaShape.Circle)
                {
                    half = new Vector2(radius, radius);
                    corner = radius;
                }
                else
                {
                    half = areaSize * 0.5f;
                    corner = cornerRadius;
                }
            }

            float multiplier = Mathf.Max(0f, size);
            half *= multiplier;
            corner = (shape == AreaShape.Circle && fitToCollider == null) ? half.x : corner * Mathf.Min(multiplier, 1f);
        }

        void Push()
        {
            if (!isActiveAndEnabled) return;

            GetArea(out Vector3 center, out float yawDeg, out Vector2 half, out float corner);
            float yaw = yawDeg * Mathf.Deg2Rad;
            Shader.SetGlobalVector(CenterId, new Vector4(center.x, center.z, Mathf.Cos(yaw), Mathf.Sin(yaw)));
            Shader.SetGlobalVector(ShapeId, new Vector4(half.x, half.y, corner, 1f));
        }

        void OnDrawGizmos()
        {
            GetArea(out Vector3 center, out float yawDeg, out Vector2 half, out float corner);
            Gizmos.color = new Color(0.4f, 0.9f, 1f, 0.9f);
            Gizmos.matrix = Matrix4x4.TRS(new Vector3(center.x, transform.position.y, center.z),
                                          Quaternion.Euler(0f, yawDeg, 0f), Vector3.one);

            corner = Mathf.Clamp(corner, 0f, Mathf.Min(half.x, half.y));
            Vector2 inner = half - Vector2.one * corner;
            const int segments = 12;
            Vector3 previous = Vector3.zero;
            bool first = true;
            for (int quadrant = 0; quadrant < 4; quadrant++)
            {
                float signX = (quadrant == 0 || quadrant == 3) ? 1f : -1f;
                float signZ = (quadrant < 2) ? 1f : -1f;
                for (int i = 0; i <= segments; i++)
                {
                    float angle = (quadrant * 90f + i * 90f / segments) * Mathf.Deg2Rad;
                    Vector3 point = new Vector3(signX * inner.x + Mathf.Cos(angle) * corner, 0f, signZ * inner.y + Mathf.Sin(angle) * corner);
                    if (!first) Gizmos.DrawLine(previous, point);
                    previous = point;
                    first = false;
                }
            }
            Gizmos.DrawLine(previous, new Vector3(inner.x + corner, 0f, inner.y));
        }
    }
}
