using System;
using System.Collections.Generic;
using DG.Tweening;
using TMG.Core;
using TMG.UI.Controls;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

// Token: 0x020001FA RID: 506
public class OptionsControlsOld : TMGMonoBehaviour
{
	// Token: 0x0600159B RID: 5531 RVA: 0x000754E0 File Offset: 0x000736E0
	public void Initialize()
	{
		this.m_Visuals.alpha = 0f;
		this.m_OptionsPrompt.SetActive(false);
		this.m_KeyBindingsPrompt.SetActive(false);
		this.m_Visuals.gameObject.SetActive(false);
		this.m_SensitivitySlider.value = GameManager.Instance.PlayerSettings.Sensitivity;
		this.m_InvertedToggle.isOn = GameManager.Instance.PlayerSettings.Inverted;
		this.m_CrosshairToggle.isOn = GameManager.Instance.PlayerSettings.Crosshair;
		this.m_MasterVolumeSlider.value = GameManager.Instance.PlayerSettings.Volume;
		this.m_MusicVolumeSlider.value = GameManager.Instance.PlayerSettings.MusicVolume;
		this.m_SFXVolumeSlider.value = GameManager.Instance.PlayerSettings.SFXVolume;
		this.m_DialogueVolumeSlider.value = GameManager.Instance.PlayerSettings.DialogueVolume;
		this.m_SubtitlesToggle.isOn = GameManager.Instance.PlayerSettings.Subtitles;
		this.m_BrightnessSlider.value = GameManager.Instance.PlayerSettings.Brightness;
		this.m_FullscreenToggle.isOn = GameManager.Instance.PlayerSettings.Fullscreen;
		this.m_AAToggle.isOn = GameManager.Instance.PlayerSettings.AA;
		this.m_VSyncToggle.isOn = GameManager.Instance.PlayerSettings.VSync;
		this.m_DepthBlurToggle.isOn = GameManager.Instance.PlayerSettings.DoF;
		this.m_BloomToggle.isOn = GameManager.Instance.PlayerSettings.Bloom;
		this.m_VolumetricLightToggle.isOn = GameManager.Instance.PlayerSettings.VolumetricLighting;
		this.m_AmbientOcclusionToggle.isOn = GameManager.Instance.PlayerSettings.AmbientOcclusion;
		this.m_GrainToggle.isOn = GameManager.Instance.PlayerSettings.Grain;
		this.m_MotionBlurToggle.isOn = GameManager.Instance.PlayerSettings.MotionBlur;
		this.m_FogToggle.isOn = GameManager.Instance.PlayerSettings.Fog;
		this.m_ShadowsToggle.isOn = GameManager.Instance.PlayerSettings.Shadows;
		this.m_ViewBobbingToggle.isOn = GameManager.Instance.PlayerSettings.ViewBobbing;
		this.m_ViewSwayingToggle.isOn = GameManager.Instance.PlayerSettings.ViewSwaying;
		this.m_DustParticlesToggle.isOn = GameManager.Instance.PlayerSettings.DustParticles;
		AudioListener.volume = GameManager.Instance.PlayerSettings.Volume;
		this.InitQualityToggles();
		this.InitResolutionDropdown();
		this.AddListeners();
		if (!(this.m_PreviousButton != null))
		{
			this.m_OptionsButton.InitBasic();
		}
	}

	// Token: 0x0600159C RID: 5532 RVA: 0x000757BC File Offset: 0x000739BC
	public void Show()
	{
		this.m_OptionsPrompt.SetActive(true);
		this.m_Visuals.gameObject.SetActive(true);
		this.m_Visuals.alpha = 0f;
		this.m_Visuals.DOKill(false);
		this.m_Visuals.DOFade(1f, 0.25f).SetUpdate(UpdateType.Normal);
	}

	// Token: 0x0600159D RID: 5533 RVA: 0x0007581F File Offset: 0x00073A1F
	public void Hide()
	{
		this.m_Visuals.DOKill(false);
		this.m_Visuals.DOFade(0f, 0.25f).SetUpdate(UpdateType.Normal).OnComplete(new TweenCallback(this.HideOnComplete));
	}

	// Token: 0x0600159E RID: 5534 RVA: 0x0007585B File Offset: 0x00073A5B
	private void HideOnComplete()
	{
		this.m_Visuals.gameObject.SetActive(false);
		this.m_OptionsPrompt.SetActive(false);
		this.m_Visuals.alpha = 0f;
	}

	// Token: 0x0600159F RID: 5535 RVA: 0x0007588A File Offset: 0x00073A8A
	private void HandleKeyBindingBtnOnSelected(object sender, EventArgs e)
	{
		if (this.m_PreviousButton != null)
		{
			this.m_PreviousButton.SetActive(false);
		}
		this.m_KeyBindingsPrompt.SetActive(true);
		this.m_OptionsPrompt.SetActive(false);
	}

	// Token: 0x060015A0 RID: 5536 RVA: 0x000758BE File Offset: 0x00073ABE
	private void HandleOptionsBtnOnSelected(object sender, EventArgs e)
	{
		if (this.m_PreviousButton != null)
		{
			this.m_PreviousButton.SetActive(true);
			this.m_OptionsButton.Deselect();
		}
		this.m_KeyBindingsPrompt.SetActive(false);
		this.m_OptionsPrompt.SetActive(true);
	}

	// Token: 0x060015A1 RID: 5537 RVA: 0x00075900 File Offset: 0x00073B00
	private void InitQualityToggles()
	{
		this.m_CurrentQuality = (OptionsControlsOld.QualityLevel)GameManager.Instance.PlayerSettings.currentQuality;
		this.m_QualityLowToggle.isOn = this.m_CurrentQuality == OptionsControlsOld.QualityLevel.LOW;
		this.m_QualityMediumToggle.isOn = this.m_CurrentQuality == OptionsControlsOld.QualityLevel.MEDIUM;
		this.m_QualityHighToggle.isOn = this.m_CurrentQuality == OptionsControlsOld.QualityLevel.HIGH;
		this.m_QualityLowToggle.onValueChanged.AddListener(new UnityAction<bool>(this.HandleQualityLowValueChange));
		this.m_QualityMediumToggle.onValueChanged.AddListener(new UnityAction<bool>(this.HandleQualityMediumValueChange));
		this.m_QualityHighToggle.onValueChanged.AddListener(new UnityAction<bool>(this.HandleQualityHighValueChange));
	}

	// Token: 0x060015A2 RID: 5538 RVA: 0x000759B4 File Offset: 0x00073BB4
	private void HandleQualityLowValueChange(bool active)
	{
		this.RemoveQualityToggleListeners();
		this.UpdateQuality(0);
		this.m_QualityLowToggle.interactable = false;
		this.m_QualityMediumToggle.interactable = true;
		this.m_QualityMediumToggle.isOn = false;
		this.m_QualityHighToggle.interactable = true;
		this.m_QualityHighToggle.isOn = false;
		this.m_QualityMediumToggle.onValueChanged.AddListener(new UnityAction<bool>(this.HandleQualityMediumValueChange));
		this.m_QualityHighToggle.onValueChanged.AddListener(new UnityAction<bool>(this.HandleQualityHighValueChange));
	}

	// Token: 0x060015A3 RID: 5539 RVA: 0x00075A44 File Offset: 0x00073C44
	private void HandleQualityMediumValueChange(bool active)
	{
		this.RemoveQualityToggleListeners();
		this.UpdateQuality(1);
		this.m_QualityMediumToggle.interactable = false;
		this.m_QualityLowToggle.isOn = false;
		this.m_QualityHighToggle.isOn = false;
		this.m_QualityLowToggle.onValueChanged.AddListener(new UnityAction<bool>(this.HandleQualityLowValueChange));
		this.m_QualityHighToggle.onValueChanged.AddListener(new UnityAction<bool>(this.HandleQualityHighValueChange));
	}

	// Token: 0x060015A4 RID: 5540 RVA: 0x00075ABC File Offset: 0x00073CBC
	private void HandleQualityHighValueChange(bool active)
	{
		this.RemoveQualityToggleListeners();
		this.UpdateQuality(2);
		this.m_QualityHighToggle.interactable = false;
		this.m_QualityLowToggle.interactable = true;
		this.m_QualityLowToggle.isOn = false;
		this.m_QualityMediumToggle.interactable = true;
		this.m_QualityMediumToggle.isOn = false;
		this.m_QualityLowToggle.onValueChanged.AddListener(new UnityAction<bool>(this.HandleQualityLowValueChange));
		this.m_QualityMediumToggle.onValueChanged.AddListener(new UnityAction<bool>(this.HandleQualityMediumValueChange));
	}

	// Token: 0x060015A5 RID: 5541 RVA: 0x00075B4C File Offset: 0x00073D4C
	private void RemoveQualityToggleListeners()
	{
		this.m_QualityLowToggle.onValueChanged.RemoveListener(new UnityAction<bool>(this.HandleQualityLowValueChange));
		this.m_QualityMediumToggle.onValueChanged.RemoveListener(new UnityAction<bool>(this.HandleQualityMediumValueChange));
		this.m_QualityHighToggle.onValueChanged.RemoveListener(new UnityAction<bool>(this.HandleQualityHighValueChange));
	}

	// Token: 0x060015A6 RID: 5542 RVA: 0x00075BB0 File Offset: 0x00073DB0
	private void UpdateQuality(int level)
	{
		GameManager.Instance.PlayerSettings.currentQuality = level;
		QualitySettings.SetQualityLevel(level, true);
		QualitySettings.shadows = (GameManager.Instance.PlayerSettings.Shadows ? ShadowQuality.All : ShadowQuality.Disable);
		QualitySettings.vSyncCount = (GameManager.Instance.PlayerSettings.VSync ? 1 : 0);
		if (QualitySettings.vSyncCount == 0)
		{
			Application.targetFrameRate = -1;
		}
		else
		{
			Application.targetFrameRate = 60;
		}
		this.UpdateEffects(level);
	}

	// Token: 0x060015A7 RID: 5543 RVA: 0x00075C28 File Offset: 0x00073E28
	private void UpdateEffects(int level)
	{
		bool flag = level > 0;
		GameManager.Instance.PlayerSettings.Bloom = flag;
		this.m_BloomToggle.isOn = GameManager.Instance.PlayerSettings.Bloom;
		GameManager.Instance.PlayerSettings.AmbientOcclusion = flag;
		this.m_AmbientOcclusionToggle.isOn = GameManager.Instance.PlayerSettings.AmbientOcclusion;
		GameManager.Instance.PlayerSettings.Shadows = flag;
		this.m_ShadowsToggle.isOn = GameManager.Instance.PlayerSettings.Shadows;
		GameManager.Instance.PlayerSettings.Fog = flag;
		this.m_FogToggle.isOn = GameManager.Instance.PlayerSettings.Fog;
		GameManager.Instance.PlayerSettings.VSync = flag;
		this.m_VSyncToggle.isOn = GameManager.Instance.PlayerSettings.VSync;
		bool flag2 = level > 1;
		GameManager.Instance.PlayerSettings.AA = flag2;
		this.m_AAToggle.isOn = GameManager.Instance.PlayerSettings.AA;
		GameManager.Instance.PlayerSettings.DoF = flag2;
		this.m_DepthBlurToggle.isOn = GameManager.Instance.PlayerSettings.DoF;
		GameManager.Instance.PlayerSettings.VolumetricLighting = flag2;
		this.m_VolumetricLightToggle.isOn = GameManager.Instance.PlayerSettings.VolumetricLighting;
		GameManager.Instance.PlayerSettings.Grain = flag2;
		this.m_GrainToggle.isOn = GameManager.Instance.PlayerSettings.Grain;
		GameManager.Instance.PlayerSettings.MotionBlur = flag2;
		this.m_MotionBlurToggle.isOn = GameManager.Instance.PlayerSettings.MotionBlur;
		GameManager.Instance.PlayerSettings.DustParticles = flag2;
		this.m_DustParticlesToggle.isOn = GameManager.Instance.PlayerSettings.DustParticles;
		this.UpdateScionPostProcess();
	}

	// Token: 0x060015A8 RID: 5544 RVA: 0x00075E14 File Offset: 0x00074014
	private void UpdateScionPostProcess()
	{
		if (!GameManager.Instance.PlayerSettings.Grain && !GameManager.Instance.PlayerSettings.DoF)
		{
			GameManager.Instance.GameCamera.UnityDOF.enabled = false;
			GameManager.Instance.GameCamera.DoF = false;
		}
	}

	// Token: 0x060015A9 RID: 5545 RVA: 0x00075E68 File Offset: 0x00074068
	private void InitResolutionDropdown()
	{
		List<string> list = new List<string>();
		for (int i = 0; i < GameManager.Instance.PlayerSettings.Resolutions.Count; i++)
		{
			Resolution resolution = GameManager.Instance.PlayerSettings.Resolutions[i];
			list.Add(resolution.width.ToString() + "x" + resolution.height.ToString());
			if (resolution.height == Screen.currentResolution.height && resolution.width == Screen.currentResolution.width)
			{
				this.m_ResolutionDropdown.CaptionText.text = resolution.width.ToString() + "x" + resolution.height.ToString();
			}
		}
		this.m_ResolutionDropdown.Dropdown.AddOptions(list);
		this.m_ResolutionDropdown.Dropdown.value = GameManager.Instance.PlayerSettings.CurrentResolution;
		this.m_ResolutionDropdown.Dropdown.onValueChanged.AddListener(new UnityAction<int>(this.HandleResolutionValeChange));
	}

	// Token: 0x060015AA RID: 5546 RVA: 0x00075F9C File Offset: 0x0007419C
	private void HandleResolutionValeChange(int index)
	{
		Resolution resolution = GameManager.Instance.PlayerSettings.Resolutions[index];
		this.m_ResolutionDropdown.Dropdown.value = index;
		this.m_ResolutionDropdown.CaptionText.text = resolution.width.ToString() + "x" + resolution.height.ToString();
		Screen.SetResolution(resolution.width, resolution.height, GameManager.Instance.PlayerSettings.Fullscreen);
		GameManager.Instance.PlayerSettings.CurrentResolution = index;
		GameManager.Instance.PlayerSettings.ResolutionWidth = resolution.width;
		GameManager.Instance.PlayerSettings.ResolutionHeight = resolution.height;
	}

	// Token: 0x060015AB RID: 5547 RVA: 0x00076066 File Offset: 0x00074266
	private void HandleInvertedValueChange(bool isClaptrap)
	{
		GameManager.Instance.PlayerSettings.Inverted = isClaptrap;
	}

	// Token: 0x060015AC RID: 5548 RVA: 0x00076078 File Offset: 0x00074278
	private void HandleSubtitleValueChange(bool active)
	{
		GameManager.Instance.PlayerSettings.Subtitles = active;
	}

	// Token: 0x060015AD RID: 5549 RVA: 0x0007608A File Offset: 0x0007428A
	private void HandleFullscreenValueChange(bool active)
	{
		GameManager.Instance.PlayerSettings.Fullscreen = active;
	}

	// Token: 0x060015AE RID: 5550 RVA: 0x0007609C File Offset: 0x0007429C
	private void HandleSensitivityValueChange(float value)
	{
		GameManager.Instance.PlayerSettings.Sensitivity = value;
		if (GameManager.Instance.Player == null)
		{
			return;
		}
		GameManager.Instance.Player.SetSensitivity(value);
	}

	// Token: 0x060015AF RID: 5551 RVA: 0x000760D1 File Offset: 0x000742D1
	private void HandleMasterVolumeValueChange(float value)
	{
		GameManager.Instance.PlayerSettings.Volume = value;
		GameManager.Instance.AudioManager.AudioMixer.SetFloat("Master", value);
		AudioListener.volume = value;
	}

	// Token: 0x060015B0 RID: 5552 RVA: 0x00076104 File Offset: 0x00074304
	private void HandleMusicVolumeValueChange(float value)
	{
		GameManager.Instance.PlayerSettings.MusicVolume = value;
		GameManager.Instance.AudioManager.AudioMixer.SetFloat("Music", value);
	}

	// Token: 0x060015B1 RID: 5553 RVA: 0x00076131 File Offset: 0x00074331
	private void HandleSFXVolumeValueChange(float value)
	{
		GameManager.Instance.PlayerSettings.SFXVolume = value;
		GameManager.Instance.AudioManager.AudioMixer.SetFloat("Effects", value);
	}

	// Token: 0x060015B2 RID: 5554 RVA: 0x0007615E File Offset: 0x0007435E
	private void HandleDialogueVolumeValueChange(float value)
	{
		GameManager.Instance.PlayerSettings.DialogueVolume = value;
		GameManager.Instance.AudioManager.AudioMixer.SetFloat("Dialogue", value);
	}

	// Token: 0x060015B3 RID: 5555 RVA: 0x0007618B File Offset: 0x0007438B
	private void HandleDOFValueChange(bool active)
	{
		GameManager.Instance.PlayerSettings.DoF = active;
		if (GameManager.Instance.GameCamera == null)
		{
			return;
		}
		GameManager.Instance.GameCamera.DoF = active;
		this.UpdateScionPostProcess();
	}

	// Token: 0x060015B4 RID: 5556 RVA: 0x000761C6 File Offset: 0x000743C6
	private void HandleBloomValueChange(bool active)
	{
		GameManager.Instance.PlayerSettings.Bloom = active;
		if (GameManager.Instance.GameCamera == null)
		{
			return;
		}
		GameManager.Instance.GameCamera.Bloom = active;
	}

	// Token: 0x060015B5 RID: 5557 RVA: 0x000761FB File Offset: 0x000743FB
	private void HandleVolumetricLightingValueChange(bool active)
	{
		GameManager.Instance.PlayerSettings.VolumetricLighting = active;
		if (GameManager.Instance.GameCamera == null)
		{
			return;
		}
		GameManager.Instance.GameCamera.VolumetricLighting = active;
	}

	// Token: 0x060015B6 RID: 5558 RVA: 0x00076230 File Offset: 0x00074430
	private void HandleAmbientOcclusionValueChange(bool active)
	{
		GameManager.Instance.PlayerSettings.AmbientOcclusion = active;
		if (GameManager.Instance.GameCamera == null)
		{
			return;
		}
		GameManager.Instance.GameCamera.AmbientOcclusion = active;
	}

	// Token: 0x060015B7 RID: 5559 RVA: 0x00076265 File Offset: 0x00074465
	private void HandleGrainValueChange(bool active)
	{
		GameManager.Instance.PlayerSettings.Grain = active;
		if (GameManager.Instance.GameCamera == null)
		{
			return;
		}
		GameManager.Instance.GameCamera.Grain = active;
		this.UpdateScionPostProcess();
	}

	// Token: 0x060015B8 RID: 5560 RVA: 0x000762A0 File Offset: 0x000744A0
	private void HandleMotionBlurValueChange(bool active)
	{
		GameManager.Instance.PlayerSettings.MotionBlur = active;
		if (GameManager.Instance.GameCamera == null)
		{
			return;
		}
		GameManager.Instance.GameCamera.MotionBlur = active;
	}

	// Token: 0x060015B9 RID: 5561 RVA: 0x000762D5 File Offset: 0x000744D5
	private void HandleViewBobbingValueChange(bool active)
	{
		GameManager.Instance.PlayerSettings.ViewBobbing = active;
	}

	// Token: 0x060015BA RID: 5562 RVA: 0x000762E7 File Offset: 0x000744E7
	private void HandleViewSwayingValueChange(bool active)
	{
		GameManager.Instance.PlayerSettings.ViewSwaying = active;
	}

	// Token: 0x060015BB RID: 5563 RVA: 0x000762F9 File Offset: 0x000744F9
	private void HandleAAValueChange(bool active)
	{
		GameManager.Instance.PlayerSettings.AA = active;
		if (GameManager.Instance.GameCamera == null)
		{
			return;
		}
		GameManager.Instance.GameCamera.AA = active;
	}

	// Token: 0x060015BC RID: 5564 RVA: 0x00076330 File Offset: 0x00074530
	private void HandleVSyncValueChange(bool active)
	{
		GameManager.Instance.PlayerSettings.VSync = active;
		if (GameManager.Instance.GameCamera == null)
		{
			return;
		}
		QualitySettings.vSyncCount = (active ? 1 : 0);
		if (QualitySettings.vSyncCount == 0)
		{
			Application.targetFrameRate = -1;
			return;
		}
		Application.targetFrameRate = 60;
	}

	// Token: 0x060015BD RID: 5565 RVA: 0x00076381 File Offset: 0x00074581
	private void HandleFogValueChange(bool active)
	{
		GameManager.Instance.PlayerSettings.Fog = active;
		if (GameManager.Instance.GameCamera == null)
		{
			return;
		}
		GameManager.Instance.GameCamera.Fog = active;
	}

	// Token: 0x060015BE RID: 5566 RVA: 0x000763B6 File Offset: 0x000745B6
	private void HandleShadowValueChange(bool active)
	{
		GameManager.Instance.PlayerSettings.Shadows = active;
		if (GameManager.Instance.GameCamera == null)
		{
			return;
		}
		QualitySettings.shadows = (active ? ShadowQuality.All : ShadowQuality.Disable);
	}

	// Token: 0x060015BF RID: 5567 RVA: 0x000763E7 File Offset: 0x000745E7
	private void HandleDustParticlesValueChange(bool active)
	{
		GameManager.Instance.PlayerSettings.DustParticles = active;
		if (GameManager.Instance.GameCamera == null)
		{
			return;
		}
		GameManager.Instance.GameCamera.Dust = active;
	}

	// Token: 0x060015C0 RID: 5568 RVA: 0x0007641C File Offset: 0x0007461C
	private void HandleCrosshairValueChange(bool active)
	{
		GameManager.Instance.PlayerSettings.Crosshair = active;
	}

	// Token: 0x060015C1 RID: 5569 RVA: 0x0007642E File Offset: 0x0007462E
	private void HandleBrightnessValueChange(float value)
	{
		GameManager.Instance.PlayerSettings.Brightness = value;
	}

	// Token: 0x060015C2 RID: 5570 RVA: 0x00076440 File Offset: 0x00074640
	private void AddListeners()
	{
		this.m_KeyBindingsButton.OnSelected += this.HandleKeyBindingBtnOnSelected;
		this.m_OptionsButton.OnSelected += this.HandleOptionsBtnOnSelected;
		this.m_BrightnessSlider.onValueChanged.AddListener(new UnityAction<float>(this.HandleBrightnessValueChange));
		this.m_SensitivitySlider.onValueChanged.AddListener(new UnityAction<float>(this.HandleSensitivityValueChange));
		this.m_InvertedToggle.onValueChanged.AddListener(new UnityAction<bool>(this.HandleInvertedValueChange));
		this.m_CrosshairToggle.onValueChanged.AddListener(new UnityAction<bool>(this.HandleCrosshairValueChange));
		this.m_SubtitlesToggle.onValueChanged.AddListener(new UnityAction<bool>(this.HandleSubtitleValueChange));
		this.m_MasterVolumeSlider.onValueChanged.AddListener(new UnityAction<float>(this.HandleMasterVolumeValueChange));
		this.m_MusicVolumeSlider.onValueChanged.AddListener(new UnityAction<float>(this.HandleMusicVolumeValueChange));
		this.m_SFXVolumeSlider.onValueChanged.AddListener(new UnityAction<float>(this.HandleSFXVolumeValueChange));
		this.m_DialogueVolumeSlider.onValueChanged.AddListener(new UnityAction<float>(this.HandleDialogueVolumeValueChange));
		this.m_FullscreenToggle.onValueChanged.AddListener(new UnityAction<bool>(this.HandleFullscreenValueChange));
		this.m_AAToggle.onValueChanged.AddListener(new UnityAction<bool>(this.HandleAAValueChange));
		this.m_VSyncToggle.onValueChanged.AddListener(new UnityAction<bool>(this.HandleVSyncValueChange));
		this.m_DepthBlurToggle.onValueChanged.AddListener(new UnityAction<bool>(this.HandleDOFValueChange));
		this.m_BloomToggle.onValueChanged.AddListener(new UnityAction<bool>(this.HandleBloomValueChange));
		this.m_VolumetricLightToggle.onValueChanged.AddListener(new UnityAction<bool>(this.HandleVolumetricLightingValueChange));
		this.m_AmbientOcclusionToggle.onValueChanged.AddListener(new UnityAction<bool>(this.HandleAmbientOcclusionValueChange));
		this.m_GrainToggle.onValueChanged.AddListener(new UnityAction<bool>(this.HandleGrainValueChange));
		this.m_MotionBlurToggle.onValueChanged.AddListener(new UnityAction<bool>(this.HandleMotionBlurValueChange));
		this.m_ShadowsToggle.onValueChanged.AddListener(new UnityAction<bool>(this.HandleShadowValueChange));
		this.m_FogToggle.onValueChanged.AddListener(new UnityAction<bool>(this.HandleFogValueChange));
		this.m_ViewBobbingToggle.onValueChanged.AddListener(new UnityAction<bool>(this.HandleViewBobbingValueChange));
		this.m_ViewSwayingToggle.onValueChanged.AddListener(new UnityAction<bool>(this.HandleViewSwayingValueChange));
		this.m_DustParticlesToggle.onValueChanged.AddListener(new UnityAction<bool>(this.HandleDustParticlesValueChange));
	}

	// Token: 0x060015C3 RID: 5571 RVA: 0x00076700 File Offset: 0x00074900
	private void RemoveListeners()
	{
		this.m_KeyBindingsButton.OnSelected -= this.HandleKeyBindingBtnOnSelected;
		this.m_OptionsButton.OnSelected -= this.HandleOptionsBtnOnSelected;
		this.m_BrightnessSlider.onValueChanged.RemoveListener(new UnityAction<float>(this.HandleBrightnessValueChange));
		this.m_SensitivitySlider.onValueChanged.RemoveListener(new UnityAction<float>(this.HandleSensitivityValueChange));
		this.m_InvertedToggle.onValueChanged.RemoveListener(new UnityAction<bool>(this.HandleInvertedValueChange));
		this.m_CrosshairToggle.onValueChanged.RemoveListener(new UnityAction<bool>(this.HandleCrosshairValueChange));
		this.m_SubtitlesToggle.onValueChanged.RemoveListener(new UnityAction<bool>(this.HandleSubtitleValueChange));
		this.m_MasterVolumeSlider.onValueChanged.RemoveListener(new UnityAction<float>(this.HandleMasterVolumeValueChange));
		this.m_MusicVolumeSlider.onValueChanged.RemoveListener(new UnityAction<float>(this.HandleMusicVolumeValueChange));
		this.m_SFXVolumeSlider.onValueChanged.RemoveListener(new UnityAction<float>(this.HandleSFXVolumeValueChange));
		this.m_DialogueVolumeSlider.onValueChanged.RemoveListener(new UnityAction<float>(this.HandleDialogueVolumeValueChange));
		this.m_FullscreenToggle.onValueChanged.RemoveListener(new UnityAction<bool>(this.HandleFullscreenValueChange));
		this.m_AAToggle.onValueChanged.RemoveListener(new UnityAction<bool>(this.HandleAAValueChange));
		this.m_VSyncToggle.onValueChanged.RemoveListener(new UnityAction<bool>(this.HandleVSyncValueChange));
		this.m_DepthBlurToggle.onValueChanged.RemoveListener(new UnityAction<bool>(this.HandleDOFValueChange));
		this.m_BloomToggle.onValueChanged.RemoveListener(new UnityAction<bool>(this.HandleBloomValueChange));
		this.m_VolumetricLightToggle.onValueChanged.RemoveListener(new UnityAction<bool>(this.HandleVolumetricLightingValueChange));
		this.m_AmbientOcclusionToggle.onValueChanged.RemoveListener(new UnityAction<bool>(this.HandleAmbientOcclusionValueChange));
		this.m_GrainToggle.onValueChanged.RemoveListener(new UnityAction<bool>(this.HandleGrainValueChange));
		this.m_MotionBlurToggle.onValueChanged.RemoveListener(new UnityAction<bool>(this.HandleMotionBlurValueChange));
		this.m_ViewBobbingToggle.onValueChanged.RemoveListener(new UnityAction<bool>(this.HandleViewBobbingValueChange));
		this.m_ViewSwayingToggle.onValueChanged.RemoveListener(new UnityAction<bool>(this.HandleViewSwayingValueChange));
		this.m_ShadowsToggle.onValueChanged.RemoveListener(new UnityAction<bool>(this.HandleShadowValueChange));
		this.m_DustParticlesToggle.onValueChanged.RemoveListener(new UnityAction<bool>(this.HandleDustParticlesValueChange));
	}

	// Token: 0x060015C4 RID: 5572 RVA: 0x000769A3 File Offset: 0x00074BA3
	protected override void OnDisposed()
	{
		this.RemoveListeners();
		base.OnDisposed();
	}

	// Token: 0x0400140E RID: 5134
	[Header("Canvas")]
	[SerializeField]
	private CanvasGroup m_Visuals;

	// Token: 0x0400140F RID: 5135
	[Header("Controls")]
	[SerializeField]
	private Slider m_SensitivitySlider;

	// Token: 0x04001410 RID: 5136
	[SerializeField]
	private Toggle m_InvertedToggle;

	// Token: 0x04001411 RID: 5137
	[SerializeField]
	private Toggle m_CrosshairToggle;

	// Token: 0x04001412 RID: 5138
	[SerializeField]
	private BaseUIButton m_KeyBindingsButton;

	// Token: 0x04001413 RID: 5139
	[SerializeField]
	private MenuItemButton m_OptionsButton;

	// Token: 0x04001414 RID: 5140
	[SerializeField]
	private GameObject m_OptionsPrompt;

	// Token: 0x04001415 RID: 5141
	[SerializeField]
	private GameObject m_KeyBindingsPrompt;

	// Token: 0x04001416 RID: 5142
	[Header("Audio")]
	[SerializeField]
	private Slider m_MasterVolumeSlider;

	// Token: 0x04001417 RID: 5143
	[SerializeField]
	private Slider m_MusicVolumeSlider;

	// Token: 0x04001418 RID: 5144
	[SerializeField]
	private Slider m_SFXVolumeSlider;

	// Token: 0x04001419 RID: 5145
	[SerializeField]
	private Slider m_DialogueVolumeSlider;

	// Token: 0x0400141A RID: 5146
	[SerializeField]
	private Toggle m_SubtitlesToggle;

	// Token: 0x0400141B RID: 5147
	[Header("Graphics")]
	[SerializeField]
	private Toggle m_QualityLowToggle;

	// Token: 0x0400141C RID: 5148
	[SerializeField]
	private Toggle m_QualityMediumToggle;

	// Token: 0x0400141D RID: 5149
	[SerializeField]
	private Toggle m_QualityHighToggle;

	// Token: 0x0400141E RID: 5150
	[SerializeField]
	private BaseUGUIDropdown m_ResolutionDropdown;

	// Token: 0x0400141F RID: 5151
	[SerializeField]
	private Slider m_BrightnessSlider;

	// Token: 0x04001420 RID: 5152
	[SerializeField]
	private Toggle m_FullscreenToggle;

	// Token: 0x04001421 RID: 5153
	[SerializeField]
	private Toggle m_AAToggle;

	// Token: 0x04001422 RID: 5154
	[SerializeField]
	private Toggle m_VSyncToggle;

	// Token: 0x04001423 RID: 5155
	[SerializeField]
	private Toggle m_DepthBlurToggle;

	// Token: 0x04001424 RID: 5156
	[SerializeField]
	private Toggle m_BloomToggle;

	// Token: 0x04001425 RID: 5157
	[SerializeField]
	private Toggle m_VolumetricLightToggle;

	// Token: 0x04001426 RID: 5158
	[SerializeField]
	private Toggle m_AmbientOcclusionToggle;

	// Token: 0x04001427 RID: 5159
	[SerializeField]
	private Toggle m_GrainToggle;

	// Token: 0x04001428 RID: 5160
	[SerializeField]
	private Toggle m_MotionBlurToggle;

	// Token: 0x04001429 RID: 5161
	[SerializeField]
	private Toggle m_FogToggle;

	// Token: 0x0400142A RID: 5162
	[SerializeField]
	private Toggle m_ShadowsToggle;

	// Token: 0x0400142B RID: 5163
	[SerializeField]
	private Toggle m_ViewBobbingToggle;

	// Token: 0x0400142C RID: 5164
	[SerializeField]
	private Toggle m_ViewSwayingToggle;

	// Token: 0x0400142D RID: 5165
	[SerializeField]
	private Toggle m_DustParticlesToggle;

	// Token: 0x0400142E RID: 5166
	[Header("Custom Options")]
	[SerializeField]
	private GameObject m_PreviousButton;

	// Token: 0x0400142F RID: 5167
	private OptionsControlsOld.QualityLevel m_CurrentQuality;

	// Token: 0x04001430 RID: 5168
	private const string MASTER_VOLUME = "Master";

	// Token: 0x04001431 RID: 5169
	private const string SFX_VOLUME = "Effects";

	// Token: 0x04001432 RID: 5170
	private const string MUSIC_VOLUME = "Music";

	// Token: 0x04001433 RID: 5171
	private const string DIALOGUE_VOLUME = "Dialogue";

	// Token: 0x020005AA RID: 1450
	private enum QualityLevel
	{
		// Token: 0x04002296 RID: 8854
		LOW,
		// Token: 0x04002297 RID: 8855
		MEDIUM,
		// Token: 0x04002298 RID: 8856
		HIGH
	}
}
