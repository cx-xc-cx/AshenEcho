using UnityEngine;

namespace AshenEcho.ArtCompatibility
{
    /// <summary>
    /// Runtime-only state switcher for the M1 art compatibility laboratory.
    /// It deliberately contains no gameplay logic.
    /// </summary>
    public sealed class ArtCompatibilityController : MonoBehaviour
    {
        [SerializeField] private Animator[] animators;

        public void ShowIdle()
        {
            PlayState("Idle");
        }

        public void ShowMove()
        {
            PlayState("Move");
        }

        public void ShowAttack()
        {
            PlayState("Attack");
        }

        private void PlayState(string stateName)
        {
            if (animators == null)
            {
                return;
            }

            foreach (Animator animator in animators)
            {
                if (animator == null || animator.runtimeAnimatorController == null)
                {
                    continue;
                }

                animator.Play(stateName, 0, 0f);
                animator.Update(0f);
            }
        }
    }
}

