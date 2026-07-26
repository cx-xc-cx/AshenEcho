using System.Collections.Generic;
using UnityEngine;

namespace AshenEcho.Gameplay
{
    [RequireComponent(typeof(Animator))]
    public sealed class CharacterAnimationDriver : MonoBehaviour
    {
        [SerializeField] private PlayerController2D player;
        private Animator animator;
        private CharacterVisualState lastState = (CharacterVisualState)(-1);

        private static readonly IReadOnlyDictionary<CharacterVisualState, string> StateNames =
            new Dictionary<CharacterVisualState, string>
            {
                { CharacterVisualState.Idle, "Idle" },
                { CharacterVisualState.Run, "Run" },
                { CharacterVisualState.Jump, "Jump" },
                { CharacterVisualState.Fall, "Fall" },
                { CharacterVisualState.Roll, "Roll" },
                { CharacterVisualState.Attack1, "Attack1" },
                { CharacterVisualState.Attack2, "Attack2" },
                { CharacterVisualState.Skill, "Skill" },
                { CharacterVisualState.Hurt, "Hurt" },
                { CharacterVisualState.Death, "Death" }
            };

        public void Configure(PlayerController2D configuredPlayer)
        {
            player = configuredPlayer;
        }

        private void Awake()
        {
            animator = GetComponent<Animator>();
            if (player == null)
            {
                player = GetComponent<PlayerController2D>();
            }
        }

        private void LateUpdate()
        {
            if (player == null || player.VisualState == lastState)
            {
                return;
            }

            lastState = player.VisualState;
            animator.Play(StateNames[lastState], 0, 0f);
        }
    }
}
