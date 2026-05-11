using System.Collections;
using TMPro;
using UnityEngine;
using Momentum.Systems.HabitEngine;

namespace Momentum.Views
{
    /// <summary>
    /// Animation de célébration déclenchée après la validation d'une habitude.
    /// Durée totale : 1,5 secondes. Non bloquante (coroutine).
    /// Palette : #FF6B9D (rose) + #FFD166 (or) — DA Sprint 0.
    /// </summary>
    public class CelebrationView : MonoBehaviour
    {
        [Header("References")]
        [SerializeField] private ParticleSystem _particlesRose;
        [SerializeField] private ParticleSystem _particlesGold;
        [SerializeField] private TextMeshProUGUI _xpLabel;
        [SerializeField] private Animator _xpAnimator;
        [SerializeField] private AudioSource _sfxSource;
        [SerializeField] private AudioClip _celebrationClip;

        private void OnEnable()
        {
            HabitEngine.HabitEngine.OnHabitValidated += HandleValidated;
        }

        private void OnDisable()
        {
            HabitEngine.HabitEngine.OnHabitValidated -= HandleValidated;
        }

        private void HandleValidated(HabitModel habit, HabitValidation validation)
        {
            StartCoroutine(PlayCelebration(validation.EnergyEarned));
        }

        private IEnumerator PlayCelebration(float energyEarned)
        {
            // 1. SFX (immédiat)
            if (_sfxSource != null && _celebrationClip != null)
                _sfxSource.PlayOneShot(_celebrationClip);

            // 2. Particules roses (burst)
            if (_particlesRose != null) _particlesRose.Play();

            // 3. Label XP (+10 ⚡)
            if (_xpLabel != null)
            {
                _xpLabel.text = $"+{energyEarned:0} ⚡";
                _xpLabel.gameObject.SetActive(true);
                if (_xpAnimator != null) _xpAnimator.SetTrigger("Show");
            }

            yield return new WaitForSeconds(0.3f);

            // 4. Particules dorées
            if (_particlesGold != null) _particlesGold.Play();

            yield return new WaitForSeconds(0.8f);

            // 5. Fade out label XP
            if (_xpLabel != null) _xpLabel.gameObject.SetActive(false);

            // Particules se dissipent naturellement (durée définie dans le Particle System)
        }
    }
}
