using Assets.Service.Enum;
using Assets.State.Interface;
using System;
using UnityEngine;

namespace Assets.State
{
    public class SettingState : ISettingState
    {
        #region Attributes
        // Visual
        public float AnimationSpeedMultiplier { get; private set; }

        // Input / Networking
        public float MoveSendRate { get; private set; }

        // Screen
        public ScreenPreset ScreenPreset { get; private set; }

        // Events
        public event Action<ISettingState> OnChanged;

        public string CurrentLocale { get; private set; }
        #endregion

        #region Properites
        #endregion

        public SettingState()
        {
            AnimationSpeedMultiplier = 5 / 5f;
            MoveSendRate = 0.01f;
        }

        #region Methods
        public void SetAnimationSpeedMultiplier(
            float value)
        {
            AnimationSpeedMultiplier = Mathf.Max(0.1f, value);
            OnChanged?.Invoke(this);
        }

        public void SetMoveSendRate(
            float value)
        {
            MoveSendRate = Mathf.Clamp(value, 0.005f, 0.1f);
            OnChanged?.Invoke(this);
        }

        public void SetScreenPreset(
            ScreenPreset preset)
        {
            // Apply resolution
            switch (preset)
            {
                case ScreenPreset.Small:
                    Screen.SetResolution(1280, 720, false);
                    break;

                case ScreenPreset.Medium:
                    Screen.SetResolution(1600, 900, false);
                    break;

                case ScreenPreset.Full:
                    Screen.SetResolution(Screen.currentResolution.width, Screen.currentResolution.height, true);
                    break;
            }

            // Update UI reference resolution
            Canvas.ForceUpdateCanvases();

            ScreenPreset = preset;
            OnChanged?.Invoke(this);
        }

        public void SetCurrentLocale(
            string locale)
        {
            CurrentLocale = locale;
        }
        #endregion
    }
}
