using System;
using UnityEngine;

namespace DesktopPet.Presentation
{
    public enum EarStyle { Droop, Point, Round, None }
    public enum EyeStyle { Oval, Round, Narrow }
    public enum MouthStyle { W, Smile, Dot }
    public enum TailStyle { Curl, Long, None }
    public enum MarkStyle { Star, Heart, Spot, Stripes, None }

    [Serializable]
    public sealed class AppearanceData
    {
        public const int CurrentVersion = 2;
        public const string TypeId = "momo.ghost-cat";
        public int version = CurrentVersion;
        public string roleTypeId = TypeId;
        public string hairPartId = "curl";
        public string accessoryPartId = "";
        [Range(.8f,1.25f)] public float height = 1, width = 1, depth = 1;
        [Range(.75f,1.3f)] public float fullness = 1, headRatio = 1;
        [Range(.85f,1.15f)] public float faceWidth = 1, roundness = 1, cheeks = 1;
        public EarStyle ears;
        [Range(.65f,1.25f)] public float earLength = 1, earWidth = 1;
        [Range(.9f,1.08f)] public float earSpacing = 1;
        [Range(-15,15)] public float earTilt;
        public EyeStyle eyes;
        [Range(.65f,1.35f)] public float eyeSize = 1;
        [Range(.7f,1.2f)] public float eyeSpacing = 1;
        [Range(-.05f,.05f)] public float eyeHeight;
        [Range(-18,18)] public float eyeTilt;
        public Color leftEye = new Color(.31f,.27f,.26f);
        public bool heterochromia;
        public Color rightEye = new Color(.34f,.49f,.58f);
        public MouthStyle mouth;
        [Range(.65f,1.25f)] public float mouthSize = 1;
        [Range(-.05f,.05f)] public float mouthHeight;
        public Color body = new Color(.97f,.92f,.84f);
        public Color accent = new Color(.78f,.78f,.69f);
        public TailStyle tail;
        [Range(.7f,1.4f)] public float tailLength = 1, tailThickness = 1;
        [Range(.65f,1.25f)] public float tailBend = 1;
        public MarkStyle mark;
        public Color markColor = new Color(.63f,.66f,.57f);
        [Range(.55f,1.35f)] public float markSize = 1;
        [Range(-.13f,.13f)] public float markX, markY;
        [Range(-180,180)] public float markRotation;
        [Range(0,1)] public float markOpacity = 1;

        [Range(-.24f,.24f)] public float lowerProfile, cheekProfile, crownProfile;
        [Range(-.24f,.24f)] public float lowerDepth, cheekDepth, crownDepth;
        public bool hasHands = true, independentHands, customHandColor;
        [Range(.75f,1.25f)] public float handLength = 1, handWidth = 1, handThickness = 1;
        [Range(.6f,1.4f)] public float handRoundness = 1, handTip = 1, handBend = 1;
        [Range(.84f,1f)] public float handSpacing = .94f;
        [Range(.31f,.47f)] public float handHeight = .40f;
        [Range(-10,10)] public float handAngle;
        public Color handColor = new(.91f,.85f,.76f);
        public ShapeCurve leftHand = new(), rightHand = new();

        public AppearanceData Validated()
        {
            if (version < 0 || version > CurrentVersion || (!string.IsNullOrEmpty(roleTypeId) && roleTypeId != TypeId))
                throw new ArgumentException("Unsupported appearance version or role type.");
            var result = (AppearanceData)MemberwiseClone();
            if (version < 2) result.hasHands = true;
            result.version = CurrentVersion;
            result.roleTypeId = TypeId;
            var defaults = new AppearanceData();
            foreach (var field in typeof(AppearanceData).GetFields(System.Reflection.BindingFlags.Public | System.Reflection.BindingFlags.Instance))
            {
                var range = Attribute.GetCustomAttribute(field, typeof(RangeAttribute)) as RangeAttribute;
                if (range != null)
                {
                    float value = (float)field.GetValue(result);
                    field.SetValue(result, float.IsFinite(value) ? Mathf.Clamp(value, range.min, range.max) : field.GetValue(defaults));
                }
                else if (field.FieldType.IsEnum && !Enum.IsDefined(field.FieldType, field.GetValue(result)))
                    field.SetValue(result, field.GetValue(defaults));
                else if (field.FieldType == typeof(Color))
                {
                    var c = (Color)field.GetValue(result);
                    field.SetValue(result, float.IsFinite(c.r) && float.IsFinite(c.g) && float.IsFinite(c.b)
                        ? new Color(Mathf.Clamp01(c.r), Mathf.Clamp01(c.g), Mathf.Clamp01(c.b), 1)
                        : field.GetValue(defaults));
                }
            }
            result.leftHand = (leftHand ?? new ShapeCurve()).Validated();
            result.rightHand = (rightHand ?? new ShapeCurve()).Validated();
            return result;
        }

        public static AppearanceData FromJson(string json)
        {
            var data = new AppearanceData();
            JsonUtility.FromJsonOverwrite(json, data);
            return data.Validated();
        }
    }
}


