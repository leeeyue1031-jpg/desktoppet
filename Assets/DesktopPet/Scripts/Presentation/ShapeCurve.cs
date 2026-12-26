using System;
using UnityEngine;

namespace DesktopPet.Presentation
{
    [Serializable]
    public sealed class ShapeCurve
    {
        public Vector3 first = new(.045f,-.055f,-.035f);
        public Vector3 second = new(.055f,-.15f,-.075f);
        public Vector3 end = new(.006f,-.23f,-.11f);
        [Range(.65f,1.35f)] public float section = 1;

        public ShapeCurve Validated() => new()
        {
            first = Limit(first,-.085f,-.025f),
            second = Limit(second,-.18f,-.09f),
            end = Limit(end,-.31f,-.185f),
            section = float.IsFinite(section) ? Mathf.Clamp(section,.65f,1.35f) : 1
        };

        static Vector3 Limit(Vector3 point,float bottom,float top) => new(
            Clamp(point.x,-.045f,.10f),Clamp(point.y,bottom,top),Clamp(point.z,-.16f,.015f));

        static float Clamp(float value,float min,float max) =>
            Mathf.Clamp(float.IsFinite(value) ? value : 0,min,max);

        public Vector3 Evaluate(float t)
        {
            float u = 1 - t;
            return 3*u*u*t*first + 3*u*t*t*second + t*t*t*end;
        }
    }
}
