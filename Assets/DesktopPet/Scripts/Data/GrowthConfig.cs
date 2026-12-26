using DesktopPet.Core;
using UnityEngine;
namespace DesktopPet.Data
{
    [CreateAssetMenu(menuName = "Desktop Pet/Growth Config")]
    public sealed class GrowthConfig : ScriptableObject { public GrowthRules rules = new GrowthRules(); }
}
