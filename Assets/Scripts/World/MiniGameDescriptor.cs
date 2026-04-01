using UnityEngine;

namespace HouseOfGains.World
{
    public enum MiniGameCategory
    {
        Luck,
        Skill
    }

    [DisallowMultipleComponent]
    public class MiniGameDescriptor : MonoBehaviour
    {
        public MiniGameCategory category = MiniGameCategory.Skill;
        public string gameName;

        [TextArea(2, 4)]
        public string description;

        [HideInInspector]
        public bool isSelected;
    }
}
