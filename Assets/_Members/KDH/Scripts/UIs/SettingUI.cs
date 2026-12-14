using _TevLib.CoreLib;
using MoreMountains.Feedbacks;
using UnityEngine;
using UnityEngine.Audio;
using UnityEngine.InputSystem;
using UnityEngine.UI;

namespace _Members.KDH.Scripts.UI
{
    public class SettingUI : MonoBehaviour
    {
        [Header("AudioMixers")]
        [SerializeField] private AudioMixerGroup master;
        [SerializeField] private AudioMixerGroup bGM;
        [SerializeField] private AudioMixerGroup sFX;

        [Header("Components")]
        [SerializeField] private GameObject target;

        [SerializeField] private Slider masterSlider;
        [SerializeField] private Slider sfxSlider;
        [SerializeField] private Slider bgmSlider;

        [SerializeField] private Button restartButton;
        [SerializeField] private Button mainMenuButton;
        [SerializeField] private Button background;
        [SerializeField] private MMTimeManager timeManager;

        private static readonly NotifyValue<float> masterVolume = new NotifyValue<float>(1);
        private static readonly NotifyValue<float> bGMVolume = new NotifyValue<float>(1);
        private static readonly NotifyValue<float> sFXVolume = new NotifyValue<float>(1);

        private void Start()
        {
            Time.timeScale = 1;

            masterVolume.OnValueChanged += HandleChangeMasterVolume;
            bGMVolume.OnValueChanged += HandleChangeBGMVolume;
            sFXVolume.OnValueChanged += HandleChangeSFXVolume;
            
            masterVolume.Value = PlayerPrefs.GetFloat("MasterVolume", masterVolume.Value);
            bGMVolume.Value = PlayerPrefs.GetFloat("BGMVolume", bGMVolume.Value);
            sFXVolume.Value = PlayerPrefs.GetFloat("SFXVolume", sFXVolume.Value);
            
            masterSlider.value = masterVolume.Value;
            bgmSlider.value = bGMVolume.Value;
            sfxSlider.value = sFXVolume.Value;


            masterSlider.onValueChanged.AddListener(SetMasterVolume);
            bgmSlider.onValueChanged.AddListener(SetBGMVolume);
            sfxSlider.onValueChanged.AddListener(SetSFXVolume);

            SetMasterVolume(masterSlider.value);
            SetBGMVolume(bgmSlider.value);
            SetSFXVolume(sfxSlider.value);
        }

        private void OnDestroy()
        {
            Time.timeScale = 1;

            masterVolume.OnValueChanged -= HandleChangeMasterVolume;
            bGMVolume.OnValueChanged -= HandleChangeBGMVolume;
            sFXVolume.OnValueChanged -= HandleChangeSFXVolume;

            masterSlider.onValueChanged.RemoveListener(SetMasterVolume);
            bgmSlider.onValueChanged.RemoveListener(SetBGMVolume);
            sfxSlider.onValueChanged.RemoveListener(SetSFXVolume);
        }

        private void Update()
        {
            if (Keyboard.current.escapeKey.wasPressedThisFrame)
            {
                Active();
            }
        }

        private void OnEnable()
        {
            restartButton.onClick.AddListener(Restart);
            mainMenuButton.onClick.AddListener(ReturnMainMenu);
            background.onClick.AddListener(Active);
            restartButton.Select();
            mainMenuButton.Select();
        }
        private void OnDisable()
        {
            restartButton.onClick.RemoveListener(Restart);
            mainMenuButton.onClick.RemoveListener(ReturnMainMenu);
            background.onClick.RemoveListener(Active);

            if (timeManager != null)
                timeManager.ResetTimeScale();
        }

        public void Active()
        {
            target.SetActive(!target.activeSelf);
            ESC(!target.activeSelf);
        }

        private void ESC(bool value)
        {
            if (value)
            {
                Time.timeScale = 1;

                if (timeManager != null)
                    timeManager.enabled = true;
            }
            else
            {
                if (timeManager != null)
                    timeManager.enabled = false;

                Time.timeScale = 0;
            }
        }

        private void Restart()
        {
            if (!restartButton.interactable) return;

            restartButton.interactable = false;
            if (timeManager != null)
                timeManager.ResetTimeScale();
            SceneFader.LoadScene("KDH");
        }

        private void ReturnMainMenu()
        {
            if (!restartButton.interactable) return;

            restartButton.interactable = false; 
            if (timeManager != null)
                timeManager.ResetTimeScale();
            SceneFader.LoadScene("RushTitle");
        }
        private void SetMasterVolume(float value)
        {
            masterVolume.Value = value;
        }

        private void SetBGMVolume(float value)
        {
            bGMVolume.Value = value;
        }

        private void SetSFXVolume(float value)
        {
            sFXVolume.Value = value;
        }

        private void HandleChangeSFXVolume(float prev, float next)
        {
            float dB = Mathf.Log10(Mathf.Max(sFXVolume.Value, 0.0001f)) * 20f;
            sFX.audioMixer.SetFloat("SFXVolume", dB);
            PlayerPrefs.SetFloat("SFXVolume", sFXVolume.Value);
        }

        private void HandleChangeBGMVolume(float prev, float next)
        {
            float dB = Mathf.Log10(Mathf.Max(bGMVolume.Value, 0.0001f)) * 20f;
            bGM.audioMixer.SetFloat("BGMVolume", dB);
            PlayerPrefs.SetFloat("BGMVolume",  bGMVolume.Value);
        }

        private void HandleChangeMasterVolume(float prev, float next)
        {
            float dB = Mathf.Log10(Mathf.Max(masterVolume.Value, 0.0001f)) * 20f;
            master.audioMixer.SetFloat("MasterVolume", dB);
            PlayerPrefs.SetFloat("MasterVolume", masterVolume.Value);
        }
    }
}
