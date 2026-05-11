using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using Momentum.Systems.HabitEngine;

namespace Momentum.Views
{
    /// <summary>
    /// Vue d'une carte habitude dans la liste principale.
    /// Gère les 3 états visuels : idle / pressed / validated.
    /// </summary>
    public class HabitCardView : MonoBehaviour
    {
        [Header("References")]
        [SerializeField] private TextMeshProUGUI _nameLabel;
        [SerializeField] private Image _iconImage;
        [SerializeField] private Button _validateButton;
        [SerializeField] private Image _validateButtonBg;
        [SerializeField] private GameObject _checkmark;
        [SerializeField] private TextMeshProUGUI _streakLabel;
        [SerializeField] private GameObject _streakContainer;
        [SerializeField] private Animator _cardAnimator;

        [Header("Colors")]
        [SerializeField] private Color _idleColor = new Color(0.16f, 0.16f, 0.24f);
        [SerializeField] private Color _validatedColor = new Color(0.024f, 0.839f, 0.627f);

        private HabitModel _habit;
        private bool _isAnimating;

        public static event Action<string> OnValidateRequested; // habitId

        public void Bind(HabitModel habit)
        {
            _habit = habit;
            _nameLabel.text = habit.Name;
            RefreshStreak(habit.CurrentStreak);
            SetValidatedState(habit.IsValidatedToday, animate: false);

            _validateButton.onClick.RemoveAllListeners();
            _validateButton.onClick.AddListener(OnValidateClicked);
        }

        private async void OnValidateClicked()
        {
            if (_isAnimating || _habit.IsValidatedToday) return;
            _isAnimating = true;

            // Feedback visuel immédiat (optimistic update)
            SetValidatedState(true, animate: true);

            OnValidateRequested?.Invoke(_habit.Id);

            await System.Threading.Tasks.Task.Delay(1600); // durée animation
            _isAnimating = false;
        }

        private void SetValidatedState(bool validated, bool animate)
        {
            _validateButton.interactable = !validated;
            _validateButtonBg.color = validated ? _validatedColor : _idleColor;
            _checkmark.SetActive(validated);

            if (animate && _cardAnimator != null)
                _cardAnimator.SetTrigger("Validate");
        }

        private void RefreshStreak(int streak)
        {
            _streakContainer.SetActive(streak > 0);
            if (streak > 0) _streakLabel.text = streak.ToString();
        }
    }
}
