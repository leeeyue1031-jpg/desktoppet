using UnityEngine;

namespace DesktopPet.Presentation
{
    [ExecuteAlways]
    public sealed class GhostCatPreview : MonoBehaviour
    {
        public PetAppearance template;
        public bool useCustomAppearance;
        public AppearanceData customAppearance = new();
        public Material flatMaterial;
        public AvatarPose pose;

        GhostCatGeometry geometry;
        GameObject visual;
        Mesh mesh;
        MeshCollider hit;
        Vector3[] rest, posed;
        sealed class HandVisual
        {
            public GameObject node;
            public Mesh mesh;
            public MeshCollider collider;
            public Vector3[] rest, posed;
        }

        readonly HandVisual[] hands = new HandVisual[2];
        AvatarPose appliedPose;
        public AppearanceData ActiveAppearance => useCustomAppearance ? customAppearance.Validated()
            : template ? template.CreateAppearance() : new AppearanceData();
        public Vector3 HandRootWorld(int side) => World(geometry.HandRoot(side));
        public Vector3 HandTipWorld(int side) => World(geometry.HandPoint(side,1) + HandOffset(side));
        Vector3 HandOffset(int side) => Vector3.ClampMagnitude(side < 0 ? appliedPose.leftHandOffset : appliedPose.rightHandOffset,.13f);
        bool dirty = true;
        int templateRevision;

        public AvatarParts Parts => geometry?.Parts ?? AvatarParts.None;
        public Vector3 PawWorld(int side) => World(geometry.Paw(side));
        public Vector3 EyeWorld(int side) => World(geometry.Eye(side));
        public Vector3 EarWorld(int side) => World(geometry.Ear(side));
        public Vector3 TailWorld => World(geometry.Tail);
        public Vector3 KeyboardWorld => World(geometry.Keyboard);
        public Vector3 GroundWorld => World(geometry.Ground);
        public Vector3 CrownWorld => World(geometry.Crown);
        public Vector3 CollarWorld => World(geometry.Collar);
        public bool Hit(Ray ray, out RaycastHit result)
        {
            result = default;
            bool found = hit && hit.Raycast(ray, out result, Mathf.Infinity);
            foreach (var hand in hands)
            {
                if (hand != null && hand.collider.Raycast(ray,out var candidate,found ? result.distance : Mathf.Infinity))
                { result = candidate; found = true; }
            }
            return found;
        }

        Vector3 World(Vector3 anchor) => transform.TransformPoint(appliedPose.Transform(anchor, geometry.Height));

        void OnEnable() => dirty = true;
        void OnValidate() => dirty = true;

        void Update()
        {
            if (dirty || (!useCustomAppearance && template && templateRevision != template.Revision)) Rebuild();
            else if (mesh && (pose.lean != appliedPose.lean || pose.stretch != appliedPose.stretch || pose.leftHandOffset != appliedPose.leftHandOffset || pose.rightHandOffset != appliedPose.rightHandOffset)) ApplyPose();
        }

        public void SetAppearance(AppearanceData appearance)
        {
            customAppearance = appearance.Validated();
            useCustomAppearance = true;
            dirty = true;
        }

        [ContextMenu("Copy template to custom appearance")]
        public void CopyTemplate() => SetAppearance(template ? template.CreateAppearance() : new AppearanceData());

        public void Rebuild()
        {
            dirty = false;
            templateRevision = template ? template.Revision : 0;
            if (!flatMaterial) { Release(); return; }
            var next = new GhostCatGeometry(ActiveAppearance);
            Release();
            geometry = next;
            mesh = geometry.Build();
            mesh.hideFlags = HideFlags.HideAndDontSave;
            mesh.MarkDynamic();
            rest = mesh.vertices;
            posed = new Vector3[rest.Length];
            visual = new GameObject("Generated Ghost Cat",typeof(MeshFilter),typeof(MeshRenderer),typeof(MeshCollider));
            visual.hideFlags = HideFlags.HideAndDontSave;
            visual.transform.SetParent(transform,false);
            visual.GetComponent<MeshFilter>().sharedMesh = mesh;
            var renderer = visual.GetComponent<MeshRenderer>();
            renderer.sharedMaterial = flatMaterial;
            renderer.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
            renderer.receiveShadows = false;
            hit = visual.GetComponent<MeshCollider>();
            if (Parts.HasFlag(AvatarParts.Hands))
                for (int i = 0; i < hands.Length; i++) hands[i] = CreateHand(i == 0 ? -1 : 1);
            ApplyPose();
        }

        HandVisual CreateHand(int side)
        {
            Mesh part = geometry.BuildHand(side);
            part.hideFlags = HideFlags.HideAndDontSave;
            part.MarkDynamic();
            var node = new GameObject(part.name,typeof(MeshFilter),typeof(MeshRenderer),typeof(MeshCollider));
            node.hideFlags = HideFlags.HideAndDontSave;
            node.transform.SetParent(visual.transform,false);
            node.GetComponent<MeshFilter>().sharedMesh = part;
            node.GetComponent<MeshRenderer>().sharedMaterial = flatMaterial;
            var vertices = part.vertices;
            return new HandVisual { node = node, mesh = part, collider = node.GetComponent<MeshCollider>(),
                rest = vertices, posed = new Vector3[vertices.Length] };
        }

        void ApplyPose()
        {
            appliedPose = pose;
            for (int i = 0; i < rest.Length; i++) posed[i] = pose.Transform(rest[i],geometry.Height);
            mesh.SetVertices(posed);
            mesh.RecalculateBounds();
            mesh.RecalculateNormals();
            hit.sharedMesh = null;
            hit.sharedMesh = mesh;
            for (int h = 0; h < hands.Length; h++)
            {
                var hand = hands[h];
                if (hand == null) continue;
                int side = h == 0 ? -1 : 1;
                Vector3 origin = pose.Transform(geometry.HandRoot(side),geometry.Height);
                hand.node.transform.localPosition = origin;
                for (int i = 0; i < hand.rest.Length; i++)
                {
                    float t = (i / 16) / 24f;
                    Vector3 point = hand.rest[i] + HandOffset(side) * (t * t);
                    hand.posed[i] = pose.Transform(point,geometry.Height) - origin;
                }
                hand.mesh.SetVertices(hand.posed);
                hand.mesh.RecalculateBounds();
                hand.mesh.RecalculateNormals();
                hand.collider.sharedMesh = null;
                hand.collider.sharedMesh = hand.mesh;
            }
        }

        void OnDisable() => Release();

        void Release()
        {
            if (visual) { visual.SetActive(false); Dispose(visual); }
            if (mesh) Dispose(mesh);
            for (int i = 0; i < hands.Length; i++)
            {
                if (hands[i] != null) Dispose(hands[i].mesh);
                hands[i] = null;
            }
            mesh = null; visual = null; hit = null;
            geometry = null; rest = null; posed = null;
        }

        static void Dispose(Object owned)
        {
            if (Application.isPlaying) Destroy(owned);
            else DestroyImmediate(owned);
        }
    }
}


