using System;
using System.Collections.Generic;
using I2.Loc;
using TMG.Core;
using UnityEngine;

// Token: 0x020001F9 RID: 505
public class OptionsControls : TMGAbstractDisposable
{
	// Token: 0x0600157B RID: 5499 RVA: 0x00074AFD File Offset: 0x00072CFD
	public void Initialize()
	{
		this.InitResolutionDropdown();
	}

	// Token: 0x0600157C RID: 5500 RVA: 0x00074B08 File Offset: 0x00072D08
	private void InitResolutionDropdown()
	{
		List<string> list = new List<string>();
		for (int i = 0; i < GameManager.Instance.PlayerSettings.Resolutions.Count; i++)
		{
			Resolution resolution = GameManager.Instance.PlayerSettings.Resolutions[i];
			list.Add(resolution.width.ToString() + "x" + resolution.height.ToString());
		}
		this.Resolutions.Clear();
		this.Resolutions = list;
	}

	// Token: 0x0600157D RID: 5501 RVA: 0x00074B90 File Offset: 0x00072D90
	public string UpdateQuality(int level)
	{
		GameManager.Instance.PlayerSettings.currentQuality = level;
		QualitySettings.SetQualityLevel(level, true);
		this.UpdateEffects(level);
		if (level == 0)
		{
			QualitySettings.shadows = ShadowQuality.Disable;
			return "MENU/QUALITY_VERY_LOW";
		}
		if (level == 1)
		{
			QualitySettings.shadows = ShadowQuality.HardOnly;
			return "MENU/QUALITY_LOW";
		}
		if (level == 2)
		{
			QualitySettings.shadows = ShadowQuality.HardOnly;
			return "MENU/QUALITY_MEDIUM";
		}
		if (level == 3)
		{
			QualitySettings.shadows = ShadowQuality.All;
			return "MENU/QUALITY_HIGH";
		}
		return "MENU/QUALITY_HIGH";
	}

	// Token: 0x0600157E RID: 5502 RVA: 0x00074C00 File Offset: 0x00072E00
	private void UpdateEffects(int level)
	{
		bool flag = level > 0;
		GameManager.Instance.PlayerSettings.Shadows = flag;
		bool flag2 = level > 1;
		GameManager.Instance.PlayerSettings.Fog = flag2;
		GameManager.Instance.PlayerSettings.VolumetricLighting = flag2;
		bool flag3 = level > 2;
		GameManager.Instance.PlayerSettings.DustParticles = flag3;
		GameManager.Instance.ParticleManager.UpdateQuality(level);
	}

	// Token: 0x0600157F RID: 5503 RVA: 0x00074C6C File Offset: 0x00072E6C
	public string HandleResolutionValeChange(int index)
	{
		Resolution resolution = GameManager.Instance.PlayerSettings.Resolutions[index];
		Screen.SetResolution(resolution.width, resolution.height, GameManager.Instance.PlayerSettings.Fullscreen);
		GameManager.Instance.PlayerSettings.CurrentResolution = index;
		GameManager.Instance.PlayerSettings.ResolutionWidth = resolution.width;
		GameManager.Instance.PlayerSettings.ResolutionHeight = resolution.height;
		return resolution.width.ToString() + "x" + resolution.height.ToString();
	}

	// Token: 0x06001580 RID: 5504 RVA: 0x00074D15 File Offset: 0x00072F15
	public void HandleFullscreenValueChange()
	{
		GameManager.Instance.PlayerSettings.Fullscreen = !GameManager.Instance.PlayerSettings.Fullscreen;
	}

	// Token: 0x06001581 RID: 5505 RVA: 0x00074D38 File Offset: 0x00072F38
	public string HandleMasterVolumeValueChange(float value)
	{
		float num = this.ClampValue(GameManager.Instance.PlayerSettings.Volume + value);
		GameManager.Instance.PlayerSettings.Volume = num;
		GameManager.Instance.AudioManager.AudioMixer.SetFloat("Master", this.LinearToDecibel(num));
		return (num * 100f).ToString("N0");
	}

	// Token: 0x06001582 RID: 5506 RVA: 0x00074DA4 File Offset: 0x00072FA4
	public string HandleMusicVolumeValueChange(float value)
	{
		float num = this.ClampValue(GameManager.Instance.PlayerSettings.MusicVolume + value);
		GameManager.Instance.PlayerSettings.MusicVolume = num;
		GameManager.Instance.AudioManager.AudioMixer.SetFloat("Music", this.LinearToDecibel(num));
		return (num * 100f).ToString("N0");
	}

	// Token: 0x06001583 RID: 5507 RVA: 0x00074E10 File Offset: 0x00073010
	public string HandleSFXVolumeValueChange(float value)
	{
		float num = this.ClampValue(GameManager.Instance.PlayerSettings.SFXVolume + value);
		GameManager.Instance.PlayerSettings.SFXVolume = num;
		GameManager.Instance.AudioManager.AudioMixer.SetFloat("Effects", this.LinearToDecibel(num));
		return (num * 100f).ToString("N0");
	}

	// Token: 0x06001584 RID: 5508 RVA: 0x00074E7C File Offset: 0x0007307C
	public string HandleDialogueVolumeValueChange(float value)
	{
		float num = this.ClampValue(GameManager.Instance.PlayerSettings.DialogueVolume + value);
		GameManager.Instance.PlayerSettings.DialogueVolume = num;
		GameManager.Instance.AudioManager.AudioMixer.SetFloat("Dialogue", this.LinearToDecibel(num));
		return (num * 100f).ToString("N0");
	}

	// Token: 0x06001585 RID: 5509 RVA: 0x00074EE6 File Offset: 0x000730E6
	public void HandleSubtitleValueChange()
	{
		GameManager.Instance.PlayerSettings.Subtitles = !GameManager.Instance.PlayerSettings.Subtitles;
	}

	// Token: 0x06001586 RID: 5510 RVA: 0x00074F0C File Offset: 0x0007310C
	public string HandleLanguageValueChange(bool isRight)
	{
		List<string> allLanguagesCode = LocalizationManager.GetAllLanguagesCode(true, true);
		string text = LocalizationManager.CurrentLanguageCode;
		for (int i = 0; i < allLanguagesCode.Count; i++)
		{
			if (text == allLanguagesCode[i])
			{
				if (i <= 0)
				{
					text = allLanguagesCode[isRight ? (i + 1) : (allLanguagesCode.Count - 1)];
					break;
				}
				if (i != allLanguagesCode.Count - 1)
				{
					text = allLanguagesCode[isRight ? (i + 1) : (i - 1)];
					break;
				}
				text = (isRight ? allLanguagesCode[0] : allLanguagesCode[allLanguagesCode.Count - 2]);
			}
		}
		return text;
	}

	// Token: 0x06001587 RID: 5511 RVA: 0x00074FA4 File Offset: 0x000731A4
	public string HandleSensitivityValueChange(float value)
	{
		float num = this.ClampValue(GameManager.Instance.PlayerSettings.Sensitivity + value);
		GameManager.Instance.PlayerSettings.Sensitivity = num;
		if (GameManager.Instance.Player)
		{
			GameManager.Instance.Player.SetSensitivity(num);
		}
		return (num * 100f).ToString("N0");
	}

	// Token: 0x06001588 RID: 5512 RVA: 0x0007500E File Offset: 0x0007320E
	public void HandleInvertedValueChange()
	{
		GameManager.Instance.PlayerSettings.Inverted = !GameManager.Instance.PlayerSettings.Inverted;
	}

	// Token: 0x06001589 RID: 5513 RVA: 0x00075031 File Offset: 0x00073231
	public void HandleToggleRunValueChange()
	{
		GameManager.Instance.PlayerSettings.ToggleRun = !GameManager.Instance.PlayerSettings.ToggleRun;
	}

	// Token: 0x0600158A RID: 5514 RVA: 0x00075054 File Offset: 0x00073254
	public void HandleTipsValueChange()
	{
		GameManager.Instance.PlayerSettings.Tips = !GameManager.Instance.PlayerSettings.Tips;
	}

	// Token: 0x0600158B RID: 5515 RVA: 0x00075078 File Offset: 0x00073278
	public string HandleBrightnessValueChange(float value)
	{
		float num = this.ClampValue(GameManager.Instance.PlayerSettings.Brightness + value);
		GameManager.Instance.PlayerSettings.Brightness = num;
		float num2 = Mathf.Clamp(num, 0.35f, 0.65f);
		if (GameManager.Instance.GameCamera)
		{
			GameManager.Instance.GameCamera.Brightness.SetBrightness(num2);
		}
		return (num * 100f).ToString("N0");
	}

	// Token: 0x0600158C RID: 5516 RVA: 0x000750F8 File Offset: 0x000732F8
	public void HandleMotionBlurValueChange()
	{
		GameManager.Instance.PlayerSettings.MotionBlur = !GameManager.Instance.PlayerSettings.MotionBlur;
		if (!GameManager.Instance.GameCamera)
		{
			return;
		}
		GameManager.Instance.GameCamera.MotionBlur = GameManager.Instance.PlayerSettings.MotionBlur;
	}

	// Token: 0x0600158D RID: 5517 RVA: 0x00075156 File Offset: 0x00073356
	public void HandleCrosshairValueChange()
	{
		GameManager.Instance.PlayerSettings.Crosshair = !GameManager.Instance.PlayerSettings.Crosshair;
	}

	// Token: 0x0600158E RID: 5518 RVA: 0x0007517C File Offset: 0x0007337C
	public void HandleDOFValueChange()
	{
		GameManager.Instance.PlayerSettings.DoF = !GameManager.Instance.PlayerSettings.DoF;
		if (!GameManager.Instance.GameCamera)
		{
			return;
		}
		GameManager.Instance.GameCamera.DoF = GameManager.Instance.PlayerSettings.DoF;
		GameManager.Instance.GameCamera.UnityDOF.enabled = GameManager.Instance.PlayerSettings.DoF;
	}

	// Token: 0x0600158F RID: 5519 RVA: 0x00075200 File Offset: 0x00073400
	public void HandleBloomValueChange()
	{
		GameManager.Instance.PlayerSettings.Bloom = !GameManager.Instance.PlayerSettings.Bloom;
		if (!GameManager.Instance.GameCamera)
		{
			return;
		}
		GameManager.Instance.GameCamera.Bloom = GameManager.Instance.PlayerSettings.Bloom;
	}

	// Token: 0x06001590 RID: 5520 RVA: 0x0007525E File Offset: 0x0007345E
	public void HandleVolumetricLightingValueChange(bool active)
	{
		GameManager.Instance.PlayerSettings.VolumetricLighting = active;
		if (!GameManager.Instance.GameCamera)
		{
			return;
		}
		GameManager.Instance.GameCamera.VolumetricLighting = active;
	}

	// Token: 0x06001591 RID: 5521 RVA: 0x00075294 File Offset: 0x00073494
	public void HandleAmbientOcclusionValueChange()
	{
		GameManager.Instance.PlayerSettings.AmbientOcclusion = !GameManager.Instance.PlayerSettings.AmbientOcclusion;
		if (GameManager.Instance.GameCamera)
		{
			GameManager.Instance.GameCamera.AmbientOcclusion = GameManager.Instance.PlayerSettings.AmbientOcclusion;
		}
	}

	// Token: 0x06001592 RID: 5522 RVA: 0x000752F4 File Offset: 0x000734F4
	public void HandleGrainValueChange()
	{
		GameManager.Instance.PlayerSettings.Grain = !GameManager.Instance.PlayerSettings.Grain;
		if (GameManager.Instance.GameCamera)
		{
			GameManager.Instance.GameCamera.Grain = GameManager.Instance.PlayerSettings.Grain;
		}
	}

	// Token: 0x06001593 RID: 5523 RVA: 0x00075351 File Offset: 0x00073551
	public void HandleViewBobbingValueChange()
	{
		GameManager.Instance.PlayerSettings.ViewBobbing = !GameManager.Instance.PlayerSettings.ViewBobbing;
	}

	// Token: 0x06001594 RID: 5524 RVA: 0x00075374 File Offset: 0x00073574
	public void HandleViewSwayingValueChange(bool active)
	{
		GameManager.Instance.PlayerSettings.ViewSwaying = active;
	}

	// Token: 0x06001595 RID: 5525 RVA: 0x00075388 File Offset: 0x00073588
	public void HandleAAValueChange()
	{
		GameManager.Instance.PlayerSettings.AA = !GameManager.Instance.PlayerSettings.AA;
		if (!GameManager.Instance.GameCamera)
		{
			return;
		}
		GameManager.Instance.GameCamera.AA = GameManager.Instance.PlayerSettings.AA;
	}

	// Token: 0x06001596 RID: 5526 RVA: 0x000753E8 File Offset: 0x000735E8
	public void HandleVSyncValueChange()
	{
		GameManager.Instance.PlayerSettings.VSync = !GameManager.Instance.PlayerSettings.VSync;
		if (!GameManager.Instance.GameCamera)
		{
			return;
		}
		QualitySettings.vSyncCount = (GameManager.Instance.PlayerSettings.VSync ? 1 : 0);
		if (QualitySettings.vSyncCount == 0)
		{
			Application.targetFrameRate = -1;
			return;
		}
		Application.targetFrameRate = 60;
	}

	// Token: 0x06001597 RID: 5527 RVA: 0x00075457 File Offset: 0x00073657
	public void HandleFogValueChange(bool active)
	{
		GameManager.Instance.PlayerSettings.Fog = active;
		if (!GameManager.Instance.GameCamera)
		{
			return;
		}
		GameManager.Instance.GameCamera.Fog = active;
	}

	// Token: 0x06001598 RID: 5528 RVA: 0x0007548B File Offset: 0x0007368B
	private float ClampValue(float value)
	{
		if (value > 1f)
		{
			value = 1f;
		}
		else if (value < 0f)
		{
			value = 0f;
		}
		return value;
	}

	// Token: 0x06001599 RID: 5529 RVA: 0x000754AE File Offset: 0x000736AE
	private float LinearToDecibel(float linearVal)
	{
		if (linearVal == 0f)
		{
			return -80f;
		}
		return 20f * Mathf.Log10(linearVal);
	}

	// Token: 0x04001409 RID: 5129
	private const string MASTER_VOLUME = "Master";

	// Token: 0x0400140A RID: 5130
	private const string SFX_VOLUME = "Effects";

	// Token: 0x0400140B RID: 5131
	private const string MUSIC_VOLUME = "Music";

	// Token: 0x0400140C RID: 5132
	private const string DIALOGUE_VOLUME = "Dialogue";

	// Token: 0x0400140D RID: 5133
	public List<string> Resolutions = new List<string>();

	// Token: 0x020005A9 RID: 1449
	private enum QualityLevel
	{
		// Token: 0x04002292 RID: 8850
		LOW,
		// Token: 0x04002293 RID: 8851
		MEDIUM,
		// Token: 0x04002294 RID: 8852
		HIGH
	}
}
