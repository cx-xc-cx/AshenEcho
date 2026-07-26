using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace AshenEcho.Config
{
    [CreateAssetMenu(menuName = "Ashen Echo/Config/Attacks")]
    public sealed class AttackConfig : StableConfig
    {
        [SerializeField] private List<AttackDefinition> attacks = new List<AttackDefinition>();
        [SerializeField, Min(0f)] private float comboResetWindow = 0.62f;

        public IReadOnlyList<AttackDefinition> Attacks => attacks;
        public float ComboResetWindow => comboResetWindow;

        public AttackDefinition GetStep(int step)
        {
            return attacks == null || attacks.Count == 0
                ? null
                : attacks[Mathf.Abs(step) % attacks.Count];
        }

        public void Configure(IEnumerable<AttackDefinition> definitions, float resetWindow)
        {
            attacks = definitions == null ? new List<AttackDefinition>() : definitions.ToList();
            comboResetWindow = resetWindow;
        }
    }
}
