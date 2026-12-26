using UnityEngine;

namespace DesktopPet.Presentation
{
    [CreateAssetMenu(menuName = "Desktop Pet/Appearance Template")]
    public sealed class PetAppearance : ScriptableObject
    {
        [SerializeField] AppearanceData appearance = new AppearanceData();

        public int Revision { get; private set; }
        void OnValidate() => Revision++;

        public AppearanceData CreateAppearance() => appearance.Validated();

        /// <summary>Sets the authored template from a detached copy.</summary>
        public void SetAppearance(AppearanceData value)
        {
            appearance = value.Validated();
            Revision++;
        }
    }
}

