using System;
using System.Collections.Generic;
using UnityEngine;

namespace DesktopPet.Presentation
{
    [Serializable]
    [Flags]
    public enum AvatarParts { None = 0, Ears = 1, Paws = 2, Tail = 4, Hands = 8 }

    [Serializable]
    public struct AvatarPose
    {
        [Range(-.2f,.25f)] public float stretch;
        [Range(-.2f,.2f)] public float lean;

        public Vector3 leftHandOffset, rightHandOffset;

        public Vector3 Transform(Vector3 rest, float height)
        {
            float weight = Mathf.Clamp01(rest.y / height);
            float scale = Mathf.Clamp(stretch, -.2f, .25f);
            return new Vector3(rest.x * (1 - scale * .48f) + Mathf.Clamp(lean, -.2f, .2f) * weight * weight,
                rest.y * (1 + scale), rest.z * (1 - scale * .48f));
        }
    }

    public sealed class GhostCatGeometry
    {
        readonly AppearanceData look;
        readonly List<Vector3> points = new();
        readonly List<Color> colors = new();
        readonly List<int> indices = new();

        public float Height => look.height;
        public AvatarParts Parts => AvatarParts.Paws | (look.hasHands ? AvatarParts.Hands : AvatarParts.None)
            | (look.ears == EarStyle.None ? AvatarParts.None : AvatarParts.Ears)
            | (look.tail == TailStyle.None ? AvatarParts.None : AvatarParts.Tail);
        public Vector3 Paw(int side) => Front(side * .215f * look.width, .19f, -.038f);
        public Vector3 Ear(int side) => Front(side * .71f * Radius(.83f) * look.earSpacing, .83f, .12f);
        public Vector3 Eye(int side) => Front(side * .145f * look.eyeSpacing * look.width, .69f + look.eyeHeight, -.007f);
        public Vector3 Tail => new Vector3(Radius(.23f) * .77f, .23f * Height, .06f);
        public Vector3 Ground => Vector3.zero;
        public Vector3 Keyboard => new Vector3(0, .08f * Height,
            Mathf.Min(Paw(1).z, look.hasHands ? Mathf.Min(HandPoint(-1,1).z,HandPoint(1,1).z) : 0) - .14f * look.depth);
        public Vector3 HandRoot(int side) =>
            Front(side * Radius(look.handHeight) * look.handSpacing,look.handHeight,.026f);

        public Vector3 HandPoint(int side,float t)
        {
            ShapeCurve curve = side == 1 && look.independentHands ? look.rightHand : look.leftHand;
            return HandRoot(side) + HandFrame(side,curve.Evaluate(t));
        }

        public Vector3 HandFrame(int side,Vector3 local)
        {
            local.Scale(new Vector3(look.handBend,look.handLength,look.handBend));
            local = Quaternion.Euler(0,0,look.handAngle) * local;
            local.x *= side;
            return local;
        }

        public Vector3 InverseHandFrame(int side,Vector3 local)
        {
            local.x *= side;
            local = Quaternion.Euler(0,0,-look.handAngle) * local;
            return new Vector3(local.x / look.handBend,local.y / look.handLength,local.z / look.handBend);
        }

        public static float ProfileWeight(float t,float center)
        {
            float weight = 1 - Mathf.Clamp01(Mathf.Abs(t - center) / .24f);
            return weight * weight * (3 - 2 * weight);
        }

        public Vector3 ProfilePoint(float t,bool depth) =>
            new(depth ? 0 : Radius(t),t * Height,depth ? -Depth(t) : 0);

        float Depth(float t) => Radius(t) * .71f * look.depth * (1
            + look.lowerDepth * ProfileWeight(t,.25f) + look.cheekDepth * ProfileWeight(t,.65f)
            + look.crownDepth * ProfileWeight(t,.85f));
        public Vector3 Crown => new Vector3(0, Height, 0);
        public Vector3 Collar => Front(0, .45f, -.01f);

        public GhostCatGeometry(AppearanceData appearance) => look = appearance.Validated();

        float Radius(float t)
        {
            float head = Mathf.SmoothStep(0, 1, Mathf.InverseLerp(.38f / look.headRatio, .66f / look.headRatio, t));
            float silhouette = Mathf.Pow(Mathf.Max(0, Mathf.Sin(Mathf.PI * t)), .52f * look.roundness);
            float belly = .31f * look.fullness;
            float cheeks = .354f * look.faceWidth * (1 + (look.cheeks - 1) * Mathf.Exp(-80 * (t - .64f) * (t - .64f)));
            float neck = 1 - .18f * Mathf.Exp(-90 * Mathf.Pow(t - .48f / look.headRatio, 2));
            return silhouette * Mathf.Lerp(belly, cheeks, head) * neck * look.width * (1 + look.lowerProfile * ProfileWeight(t,.25f)
                + look.cheekProfile * ProfileWeight(t,.65f) + look.crownProfile * ProfileWeight(t,.85f));
        }

        Vector3 Front(float x, float t, float offset)
        {
            float radius = Mathf.Max(.001f, Radius(t));
            float z = -Depth(t) * Mathf.Sqrt(Mathf.Max(0, 1 - x * x / (radius * radius)));
            return new Vector3(x, t * Height, z + offset);
        }

        void Vertex(Vector3 p, Color c) { points.Add(p); colors.Add(QualitySettings.activeColorSpace == ColorSpace.Linear ? c.linear : c); }

        void Rings(int rows, int sides, Func<float,float,Vector3> point, Color color)
        {
            int start = points.Count;
            for (int row = 0; row <= rows; row++)
            for (int side = 0; side < sides; side++)
            {
                Vertex(point((float)row / rows, side * (2 * Mathf.PI / sides)), color);
                if (row == 0) continue;
                int a = start + (row - 1) * sides + side;
                int b = start + (row - 1) * sides + (side + 1) % sides;
                indices.Add(a); indices.Add(a + sides); indices.Add(b);
                indices.Add(b); indices.Add(a + sides); indices.Add(b + sides);
            }
        }

        void Tube(Func<float,Vector3> curve, Func<float,float> radius, Color color, float width = 1)
        {
            Rings(24, 16, (t, angle) =>
            {
                Vector3 tangent = (curve(Mathf.Min(1,t+.002f)) - curve(Mathf.Max(0,t-.002f))).normalized;
                Vector3 side = Vector3.Cross(tangent, Vector3.forward).normalized;
                Vector3 depth = Vector3.Cross(side, tangent);
                return curve(t) + radius(t) * (side * (width * Mathf.Cos(angle)) + depth * Mathf.Sin(angle));
            }, color);
        }

        void Patch(Vector2 center, Vector2 size, float angle, Color color, Func<float,Vector2> outline, float offset = -.004f)
        {
            float sin = Mathf.Sin(angle * Mathf.Deg2Rad);
            float cos = Mathf.Cos(angle * Mathf.Deg2Rad);
            Rings(7, 60, (radius, theta) =>
            {
                Vector2 p = Vector2.Scale(outline(theta),size) * radius;
                return Front(center.x + p.x * cos - p.y * sin, center.y + (p.x * sin + p.y * cos) / Height, offset);
            }, color);
        }

        static Vector2 Circle(float a) => new Vector2(Mathf.Cos(a), Mathf.Sin(a));

        static Vector2 Star(float a)
        {
            float index = a * (5 / Mathf.PI);
            int vertex = Mathf.FloorToInt(index);
            Vector2 Point(int i) => Circle(i * Mathf.PI / 5) * (i % 2 == 0 ? 1 : .48f);
            return Vector2.Lerp(Point(vertex), Point(vertex + 1), index - vertex);
        }

        void BuildParts()
        {
            foreach (int side in new[] { -1, 1 })
            {
                if (look.ears != EarStyle.None)
                {
                    Vector3 root = Ear(side);
                    float angle = (side * look.earTilt) * Mathf.Deg2Rad;
                    Vector3 Tip(float t)
                    {
                        float x = side * (.04f * t + .12f * Mathf.Sin(t * 1.5f));
                        float y = (look.ears == EarStyle.Droop ? -.27f : look.ears == EarStyle.Point ? .25f : .13f) * t;
                        return root + look.earLength * new Vector3(x * Mathf.Cos(angle) - y * Mathf.Sin(angle),
                            x * Mathf.Sin(angle) + y * Mathf.Cos(angle), -.08f * t);
                    }
                    Tube(Tip, t => .107f * look.earWidth * Mathf.SmoothStep(0, 1, t * 5) * (look.ears == EarStyle.Point ? 1 - t : Mathf.Sqrt(1 - t * t)), look.accent, 1.24f);
                }
                Vector3 paw = Paw(side);
                Tube(t => paw + new Vector3(side * .015f * t, -.165f * Height * t, -.026f * t),
                    t => .081f * Mathf.Sqrt(Mathf.Max(0, Mathf.Sin(Mathf.PI * t))), look.body, 1.15f);
                Vector3 eye = Eye(side);
                float eyeHeight = look.eyes == EyeStyle.Round ? .035f : look.eyes == EyeStyle.Narrow ? .020f : .049f;
                Patch(new Vector2(eye.x,eye.y / Height), look.eyeSize * new Vector2(.032f,eyeHeight),
                    side * look.eyeTilt, side == 1 && look.heterochromia ? look.rightEye : look.leftEye, Circle, -.006f);
                Patch(new Vector2(side * .204f * look.width,.585f),new Vector2(.032f,.012f),side * 8,
                    Color.Lerp(look.body,new Color(.92f,.59f,.55f),.5f),Circle);
            }

            Color ink = look.leftEye;
            Patch(new Vector2(0,.575f),new Vector2(.019f,.010f),0,Color.Lerp(ink,new Color(.91f,.56f,.52f),.64f),Circle);
            if (look.mouth == MouthStyle.Dot)
                Patch(new Vector2(0,.535f + look.mouthHeight),Vector2.one * (.015f * look.mouthSize),0,ink,Circle);
            else
                Tube(t =>
                {
                    float x = (t - .5f) * .092f * look.mouthSize;
                    float wave = look.mouth == MouthStyle.W ? Mathf.Sin(t * 2 * Mathf.PI) * Mathf.Sin(t * 2 * Mathf.PI) : Mathf.Sin(t * Mathf.PI);
                    return Front(x,.545f + look.mouthHeight - .017f * look.mouthSize * wave,-.008f);
                }, t => .004f * Mathf.Pow(Mathf.Max(0,Mathf.Sin(Mathf.PI * t)),.25f),ink);

            if (look.tail != TailStyle.None)
                Tube(t =>
                {
                    float angle = t * (look.tail == TailStyle.Curl ? 4.1f : 1.55f);
                    float radius = .24f * look.tailLength * (1 - .68f * t);
                    return Tail + new Vector3(Mathf.Sin(angle) * radius + .20f * t * look.tailLength,
                        (1 - Mathf.Cos(angle)) * radius * look.tailBend, .035f * t);
                }, t => .07f * look.tailThickness * Mathf.Pow(1 - t,.64f),look.accent);

            if (look.hairPartId == "curl" || look.hairPartId == "tuft")
                Tube(t =>
                {
                    float angle = t * (look.hairPartId == "curl" ? 5.2f : 2.5f);
                    float radius = .080f * (1 - .73f * t);
                    return Crown + new Vector3(-Mathf.Sin(angle) * radius, -.018f + (1 - Mathf.Cos(angle)) * radius + .030f * t, -.012f);
                }, t => .026f * Mathf.Sqrt(1 - t),look.body);
        }

        public Mesh BuildHand(int side)
        {
            points.Clear(); colors.Clear(); indices.Clear();
            ShapeCurve curve = side == 1 && look.independentHands ? look.rightHand : look.leftHand;
            Color color = look.customHandColor ? look.handColor : Color.Lerp(look.body,look.accent,.24f);
            Tube(t => HandPoint(side,t),t =>
            {
                float cap = Mathf.Pow(Mathf.Max(0,Mathf.Sin(Mathf.PI * t)),.48f / look.handRoundness);
                return .065f * cap * look.handThickness * curve.section * Mathf.Lerp(1,look.handTip,t);
            }, color,look.handWidth / look.handThickness);
            return CreateMesh(side < 0 ? "Left Hand" : "Right Hand");
        }

        public Mesh Build()
        {
            points.Clear(); colors.Clear(); indices.Clear();
            Rings(64,96,(t,angle) =>
            {
                float r = Radius(t);
                return new Vector3(r * Mathf.Cos(angle), t * Height, Depth(t) * Mathf.Sin(angle));
            },look.body);
            BuildParts();
            if (look.mark != MarkStyle.None && look.markOpacity > 0)
            {
                Color color = Color.Lerp(look.body,look.markColor,look.markOpacity);
                var center = new Vector2(look.markX,.34f + look.markY);
                var size = new Vector2(.069f,.070f) * look.markSize;
                if (look.mark == MarkStyle.Stripes)
                {
                    for (int i = -1; i <= 1; i++)
                        Patch(center + Vector2.up * (.035f * i),new Vector2(size.x,size.y * .16f),look.markRotation,color,Circle);
                }
                else
                {
                    Vector2 Heart(float a) => new Vector2(Mathf.Pow(Mathf.Sin(a),3),
                        (13*Mathf.Cos(a)-5*Mathf.Cos(2*a)-2*Mathf.Cos(3*a)-Mathf.Cos(4*a))/17);
                    Patch(center,size,look.markRotation + (look.mark == MarkStyle.Star ? 90 : 0),color,
                        look.mark == MarkStyle.Star ? Star : look.mark == MarkStyle.Heart ? Heart : Circle);
                }
            }
            return CreateMesh("Ghost Cat");
        }

        Mesh CreateMesh(string name)
        {
            var mesh = new Mesh { name = name };
            mesh.SetVertices(points); mesh.SetColors(colors); mesh.SetTriangles(indices,0);
            mesh.RecalculateNormals();
            return mesh;
        }
    }
}




