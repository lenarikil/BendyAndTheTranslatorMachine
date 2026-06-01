using System;
using System.Collections.Generic;
using I2.Loc;
using TMG.Core;
using UnityEngine;

namespace TMG.Data
{
	// Token: 0x020002CF RID: 719
	public class PlayerSettings : TMGAbstractDisposable
	{
		// Token: 0x170002AA RID: 682
		// (get) Token: 0x06001F0D RID: 7949 RVA: 0x000B15A2 File Offset: 0x000AF7A2
		public bool isVolumetricLightSupported
		{
			get
			{
				return Shader.Find("Sandbox/VolumetricLight").isSupported && Shader.Find("Hidden/BilateralBlur").isSupported && Shader.Find("Hidden/BlitAdd").isSupported;
			}
		}

		// Token: 0x170002AB RID: 683
		// (get) Token: 0x06001F0E RID: 7950 RVA: 0x000B15DE File Offset: 0x000AF7DE
		public bool isPostProcessSupported
		{
			get
			{
				return SystemInfo.supportsImageEffects && Shader.Find("Hidden/ScionBloom").isSupported && Shader.Find("Hidden/ScionDepthOfField").isSupported;
			}
		}

		// Token: 0x170002AC RID: 684
		// (get) Token: 0x06001F0F RID: 7951 RVA: 0x000B1610 File Offset: 0x000AF810
		public bool isSSAOSupported
		{
			get
			{
				return Shader.Find("Hidden/Amplify Occlusion/Occlusion").isSupported && Shader.Find("Hidden/Amplify Occlusion/Blur").isSupported && Shader.Find("Hidden/Amplify Occlusion/Copy").isSupported;
			}
		}

		// Token: 0x170002AD RID: 685
		// (get) Token: 0x06001F10 RID: 7952 RVA: 0x000B164C File Offset: 0x000AF84C
		// (set) Token: 0x06001F11 RID: 7953 RVA: 0x000B1658 File Offset: 0x000AF858
		public float Sensitivity
		{
			get
			{
				return PlayerPrefsManager.GetFloat("SENSITIVITY");
			}
			set
			{
				PlayerPrefsManager.Save("SENSITIVITY", value);
			}
		}

		// Token: 0x170002AE RID: 686
		// (get) Token: 0x06001F12 RID: 7954 RVA: 0x000B1665 File Offset: 0x000AF865
		// (set) Token: 0x06001F13 RID: 7955 RVA: 0x000B1674 File Offset: 0x000AF874
		public bool Inverted
		{
			get
			{
				return PlayerPrefsManager.GetBool("INVERTED");
			}
			set
			{
				int num = (value ? 1 : 0);
				PlayerPrefsManager.Save("INVERTED", num);
			}
		}

		// Token: 0x170002AF RID: 687
		// (get) Token: 0x06001F14 RID: 7956 RVA: 0x000B1694 File Offset: 0x000AF894
		// (set) Token: 0x06001F15 RID: 7957 RVA: 0x000B16A0 File Offset: 0x000AF8A0
		public bool ToggleRun
		{
			get
			{
				return PlayerPrefsManager.GetBool("TOGGLE_RUN");
			}
			set
			{
				int num = (value ? 1 : 0);
				PlayerPrefsManager.Save("TOGGLE_RUN", num);
			}
		}

		// Token: 0x170002B0 RID: 688
		// (get) Token: 0x06001F16 RID: 7958 RVA: 0x000B16C0 File Offset: 0x000AF8C0
		// (set) Token: 0x06001F17 RID: 7959 RVA: 0x000B16CC File Offset: 0x000AF8CC
		public bool Tips
		{
			get
			{
				return PlayerPrefsManager.GetBool("TIPS");
			}
			set
			{
				int num = (value ? 1 : 0);
				PlayerPrefsManager.Save("TIPS", num);
			}
		}

		// Token: 0x170002B1 RID: 689
		// (get) Token: 0x06001F18 RID: 7960 RVA: 0x000B16EC File Offset: 0x000AF8EC
		// (set) Token: 0x06001F19 RID: 7961 RVA: 0x000B16F8 File Offset: 0x000AF8F8
		public bool Crosshair
		{
			get
			{
				return PlayerPrefsManager.GetBool("CROSSHAIR");
			}
			set
			{
				int num = (value ? 1 : 0);
				PlayerPrefsManager.Save("CROSSHAIR", num);
				if (GameManager.Instance.GameCamera != null)
				{
					if (num == 1)
					{
						GameManager.Instance.ShowCrosshair();
						return;
					}
					GameManager.Instance.HideCrosshair();
				}
			}
		}

		// Token: 0x170002B2 RID: 690
		// (get) Token: 0x06001F1A RID: 7962 RVA: 0x000B1743 File Offset: 0x000AF943
		// (set) Token: 0x06001F1B RID: 7963 RVA: 0x000B174F File Offset: 0x000AF94F
		public float Volume
		{
			get
			{
				return PlayerPrefsManager.GetFloat("VOLUME");
			}
			set
			{
				PlayerPrefsManager.Save("VOLUME", value);
			}
		}

		// Token: 0x170002B3 RID: 691
		// (get) Token: 0x06001F1C RID: 7964 RVA: 0x000B175C File Offset: 0x000AF95C
		// (set) Token: 0x06001F1D RID: 7965 RVA: 0x000B1768 File Offset: 0x000AF968
		public float MusicVolume
		{
			get
			{
				return PlayerPrefsManager.GetFloat("MUSIC_VOLUME");
			}
			set
			{
				PlayerPrefsManager.Save("MUSIC_VOLUME", value);
			}
		}

		// Token: 0x170002B4 RID: 692
		// (get) Token: 0x06001F1E RID: 7966 RVA: 0x000B1775 File Offset: 0x000AF975
		// (set) Token: 0x06001F1F RID: 7967 RVA: 0x000B1781 File Offset: 0x000AF981
		public float SFXVolume
		{
			get
			{
				return PlayerPrefsManager.GetFloat("SFX_VOLUME");
			}
			set
			{
				PlayerPrefsManager.Save("SFX_VOLUME", value);
			}
		}

		// Token: 0x170002B5 RID: 693
		// (get) Token: 0x06001F20 RID: 7968 RVA: 0x000B178E File Offset: 0x000AF98E
		// (set) Token: 0x06001F21 RID: 7969 RVA: 0x000B179A File Offset: 0x000AF99A
		public float DialogueVolume
		{
			get
			{
				return PlayerPrefsManager.GetFloat("DIALOGUE_VOLUME");
			}
			set
			{
				PlayerPrefsManager.Save("DIALOGUE_VOLUME", value);
			}
		}

		// Token: 0x170002B6 RID: 694
		// (get) Token: 0x06001F22 RID: 7970 RVA: 0x000B17A7 File Offset: 0x000AF9A7
		// (set) Token: 0x06001F23 RID: 7971 RVA: 0x000B17B4 File Offset: 0x000AF9B4
		public bool Subtitles
		{
			get
			{
				return PlayerPrefsManager.GetBool("SUBTITLES");
			}
			set
			{
				int num = (value ? 1 : 0);
				PlayerPrefsManager.Save("SUBTITLES", num);
			}
		}

		// Token: 0x170002B7 RID: 695
		// (get) Token: 0x06001F24 RID: 7972 RVA: 0x000B17D4 File Offset: 0x000AF9D4
		// (set) Token: 0x06001F25 RID: 7973 RVA: 0x000B17E0 File Offset: 0x000AF9E0
		public string Language
		{
			get
			{
				return PlayerPrefsManager.GetString("LANGUAGE");
			}
			set
			{
				PlayerPrefsManager.Save("LANGUAGE", value);
			}
		}

		// Token: 0x170002B8 RID: 696
		// (get) Token: 0x06001F26 RID: 7974 RVA: 0x000B17ED File Offset: 0x000AF9ED
		// (set) Token: 0x06001F27 RID: 7975 RVA: 0x000B17F9 File Offset: 0x000AF9F9
		public float Brightness
		{
			get
			{
				return PlayerPrefsManager.GetFloat("BRIGHTNESS");
			}
			set
			{
				PlayerPrefsManager.Save("BRIGHTNESS", value);
				if (GameManager.Instance.GameCamera)
				{
					GameManager.Instance.GameCamera.Brightness.SetBrightness(value);
				}
			}
		}

		// Token: 0x170002B9 RID: 697
		// (get) Token: 0x06001F28 RID: 7976 RVA: 0x000B182C File Offset: 0x000AFA2C
		// (set) Token: 0x06001F29 RID: 7977 RVA: 0x000B1838 File Offset: 0x000AFA38
		public bool Fullscreen
		{
			get
			{
				return PlayerPrefsManager.GetBool("FULLSCREEN");
			}
			set
			{
				int num = (value ? 1 : 0);
				PlayerPrefsManager.Save("FULLSCREEN", num);
				Screen.fullScreen = value;
			}
		}

		// Token: 0x170002BA RID: 698
		// (get) Token: 0x06001F2A RID: 7978 RVA: 0x000B185E File Offset: 0x000AFA5E
		// (set) Token: 0x06001F2B RID: 7979 RVA: 0x000B186C File Offset: 0x000AFA6C
		public bool DoF
		{
			get
			{
				return PlayerPrefsManager.GetBool("DOF");
			}
			set
			{
				int num = (value ? 1 : 0);
				PlayerPrefsManager.Save("DOF", num);
			}
		}

		// Token: 0x170002BB RID: 699
		// (get) Token: 0x06001F2C RID: 7980 RVA: 0x000B188C File Offset: 0x000AFA8C
		// (set) Token: 0x06001F2D RID: 7981 RVA: 0x000B1898 File Offset: 0x000AFA98
		public bool Bloom
		{
			get
			{
				return PlayerPrefsManager.GetBool("BLOOM");
			}
			set
			{
				int num = (value ? 1 : 0);
				PlayerPrefsManager.Save("BLOOM", num);
			}
		}

		// Token: 0x170002BC RID: 700
		// (get) Token: 0x06001F2E RID: 7982 RVA: 0x000B18B8 File Offset: 0x000AFAB8
		// (set) Token: 0x06001F2F RID: 7983 RVA: 0x000B18C4 File Offset: 0x000AFAC4
		public bool VolumetricLighting
		{
			get
			{
				return PlayerPrefsManager.GetBool("VOLUMETRIC_LIGHT");
			}
			set
			{
				int num = (value ? 1 : 0);
				PlayerPrefsManager.Save("VOLUMETRIC_LIGHT", num);
			}
		}

		// Token: 0x170002BD RID: 701
		// (get) Token: 0x06001F30 RID: 7984 RVA: 0x000B18E4 File Offset: 0x000AFAE4
		// (set) Token: 0x06001F31 RID: 7985 RVA: 0x000B18F0 File Offset: 0x000AFAF0
		public bool AmbientOcclusion
		{
			get
			{
				return PlayerPrefsManager.GetBool("AMBIENT_OCCLUSION");
			}
			set
			{
				int num = (value ? 1 : 0);
				PlayerPrefsManager.Save("AMBIENT_OCCLUSION", num);
			}
		}

		// Token: 0x170002BE RID: 702
		// (get) Token: 0x06001F32 RID: 7986 RVA: 0x000B1910 File Offset: 0x000AFB10
		// (set) Token: 0x06001F33 RID: 7987 RVA: 0x000B191C File Offset: 0x000AFB1C
		public bool Grain
		{
			get
			{
				return PlayerPrefsManager.GetBool("GRAIN");
			}
			set
			{
				int num = (value ? 1 : 0);
				PlayerPrefsManager.Save("GRAIN", num);
			}
		}

		// Token: 0x170002BF RID: 703
		// (get) Token: 0x06001F34 RID: 7988 RVA: 0x000B193C File Offset: 0x000AFB3C
		// (set) Token: 0x06001F35 RID: 7989 RVA: 0x000B1948 File Offset: 0x000AFB48
		public bool MotionBlur
		{
			get
			{
				return PlayerPrefsManager.GetBool("MOTION_BLUR");
			}
			set
			{
				int num = (value ? 1 : 0);
				PlayerPrefsManager.Save("MOTION_BLUR", num);
			}
		}

		// Token: 0x170002C0 RID: 704
		// (get) Token: 0x06001F36 RID: 7990 RVA: 0x000B1968 File Offset: 0x000AFB68
		// (set) Token: 0x06001F37 RID: 7991 RVA: 0x000B1974 File Offset: 0x000AFB74
		public bool ViewBobbing
		{
			get
			{
				return PlayerPrefsManager.GetBool("VIEW_BOBBING");
			}
			set
			{
				int num = (value ? 1 : 0);
				PlayerPrefsManager.Save("VIEW_BOBBING", num);
			}
		}

		// Token: 0x170002C1 RID: 705
		// (get) Token: 0x06001F38 RID: 7992 RVA: 0x000B1994 File Offset: 0x000AFB94
		// (set) Token: 0x06001F39 RID: 7993 RVA: 0x000B19A0 File Offset: 0x000AFBA0
		public bool ViewSwaying
		{
			get
			{
				return PlayerPrefsManager.GetBool("VIEW_SWAYING");
			}
			set
			{
				int num = (value ? 1 : 0);
				PlayerPrefsManager.Save("VIEW_SWAYING", num);
			}
		}

		// Token: 0x170002C2 RID: 706
		// (get) Token: 0x06001F3A RID: 7994 RVA: 0x000B19C0 File Offset: 0x000AFBC0
		// (set) Token: 0x06001F3B RID: 7995 RVA: 0x000B19CC File Offset: 0x000AFBCC
		public bool AA
		{
			get
			{
				return PlayerPrefsManager.GetBool("ANTI_ALIASING");
			}
			set
			{
				int num = (value ? 1 : 0);
				PlayerPrefsManager.Save("ANTI_ALIASING", num);
			}
		}

		// Token: 0x170002C3 RID: 707
		// (get) Token: 0x06001F3C RID: 7996 RVA: 0x000B19EC File Offset: 0x000AFBEC
		// (set) Token: 0x06001F3D RID: 7997 RVA: 0x000B19F8 File Offset: 0x000AFBF8
		public bool VSync
		{
			get
			{
				return PlayerPrefsManager.GetBool("V_SYNC");
			}
			set
			{
				int num = (value ? 1 : 0);
				PlayerPrefsManager.Save("V_SYNC", num);
			}
		}

		// Token: 0x170002C4 RID: 708
		// (get) Token: 0x06001F3E RID: 7998 RVA: 0x000B1A18 File Offset: 0x000AFC18
		// (set) Token: 0x06001F3F RID: 7999 RVA: 0x000B1A24 File Offset: 0x000AFC24
		public bool Fog
		{
			get
			{
				return PlayerPrefsManager.GetBool("FOG");
			}
			set
			{
				int num = (value ? 1 : 0);
				PlayerPrefsManager.Save("FOG", num);
			}
		}

		// Token: 0x170002C5 RID: 709
		// (get) Token: 0x06001F40 RID: 8000 RVA: 0x000B1A44 File Offset: 0x000AFC44
		// (set) Token: 0x06001F41 RID: 8001 RVA: 0x000B1A50 File Offset: 0x000AFC50
		public bool Shadows
		{
			get
			{
				return PlayerPrefsManager.GetBool("SHADOWS");
			}
			set
			{
				int num = (value ? 1 : 0);
				PlayerPrefsManager.Save("SHADOWS", num);
			}
		}

		// Token: 0x170002C6 RID: 710
		// (get) Token: 0x06001F42 RID: 8002 RVA: 0x000B1A70 File Offset: 0x000AFC70
		// (set) Token: 0x06001F43 RID: 8003 RVA: 0x000B1A7C File Offset: 0x000AFC7C
		public bool DustParticles
		{
			get
			{
				return PlayerPrefsManager.GetBool("DUST_PARTICLES");
			}
			set
			{
				int num = (value ? 1 : 0);
				PlayerPrefsManager.Save("DUST_PARTICLES", num);
				if (GameManager.Instance.GameCamera)
				{
					GameManager.Instance.GameCamera.Dust = value;
				}
			}
		}

		// Token: 0x170002C7 RID: 711
		// (get) Token: 0x06001F44 RID: 8004 RVA: 0x000B1ABD File Offset: 0x000AFCBD
		// (set) Token: 0x06001F45 RID: 8005 RVA: 0x000B1AC9 File Offset: 0x000AFCC9
		public int currentQuality
		{
			get
			{
				return PlayerPrefsManager.GetInt("QUALITY");
			}
			set
			{
				PlayerPrefsManager.Save("QUALITY", value);
			}
		}

		// Token: 0x170002C8 RID: 712
		// (get) Token: 0x06001F46 RID: 8006 RVA: 0x000B1AD6 File Offset: 0x000AFCD6
		// (set) Token: 0x06001F47 RID: 8007 RVA: 0x000B1AE2 File Offset: 0x000AFCE2
		public int CurrentResolution
		{
			get
			{
				return PlayerPrefsManager.GetInt("RESOLUTION_CURRENT");
			}
			set
			{
				PlayerPrefsManager.Save("RESOLUTION_CURRENT", value);
			}
		}

		// Token: 0x170002C9 RID: 713
		// (get) Token: 0x06001F48 RID: 8008 RVA: 0x000B1AEF File Offset: 0x000AFCEF
		// (set) Token: 0x06001F49 RID: 8009 RVA: 0x000B1AFB File Offset: 0x000AFCFB
		public int ResolutionWidth
		{
			get
			{
				return PlayerPrefsManager.GetInt("RESOLUTION_WIDTH");
			}
			set
			{
				PlayerPrefsManager.Save("RESOLUTION_WIDTH", value);
			}
		}

		// Token: 0x170002CA RID: 714
		// (get) Token: 0x06001F4A RID: 8010 RVA: 0x000B1B08 File Offset: 0x000AFD08
		// (set) Token: 0x06001F4B RID: 8011 RVA: 0x000B1B14 File Offset: 0x000AFD14
		public int ResolutionHeight
		{
			get
			{
				return PlayerPrefsManager.GetInt("RESOLUTION_HEIGHT");
			}
			set
			{
				PlayerPrefsManager.Save("RESOLUTION_HEIGHT", value);
			}
		}

		// Token: 0x170002CB RID: 715
		// (get) Token: 0x06001F4C RID: 8012 RVA: 0x000B1B24 File Offset: 0x000AFD24
		public List<Resolution> Resolutions
		{
			get
			{
				if (this.m_Resolutions == null || this.m_Resolutions.Count <= 0)
				{
					this.m_Resolutions = new List<Resolution>();
					Resolution[] resolutions = Screen.resolutions;
					float num = 1f;
					float num2 = 1f;
					foreach (Resolution resolution in resolutions)
					{
						float num3 = (float)(resolution.width / resolution.height);
						if ((num3 == num || num3 == num2) && !this.m_Resolutions.Contains(resolution))
						{
							this.m_Resolutions.Add(resolution);
						}
					}
				}
				return this.m_Resolutions;
			}
		}

		// Token: 0x170002CC RID: 716
		// (get) Token: 0x06001F4D RID: 8013 RVA: 0x000B1BBC File Offset: 0x000AFDBC
		public Dictionary<int, string> Quality
		{
			get
			{
				if (this.m_Quality == null || this.m_Quality.Count <= 0)
				{
					this.m_Quality = new Dictionary<int, string>();
					string[] array = new string[] { "Very Low", "Low", "Medium", "High" };
					for (int i = 0; i < 4; i++)
					{
						this.m_Quality.Add(i, array[i]);
					}
				}
				return this.m_Quality;
			}
		}

		// Token: 0x06001F4E RID: 8014 RVA: 0x000B1C34 File Offset: 0x000AFE34
		public void Initialize()
		{
			if (!PlayerPrefs.HasKey("v1.5.1.0"))
			{
				Debug.Log("Resetting Player Prefs");
				PlayerPrefs.DeleteAll();
				PlayerPrefsManager.Save("v1.5.1.0", 1);
			}
			if (!PlayerPrefs.HasKey("BRIGHTNESS"))
			{
				Debug.Log("Initializing Brightness");
				PlayerPrefsManager.Save("BRIGHTNESS", 0.5f);
			}
			if (!PlayerPrefs.HasKey("QUALITY"))
			{
				Debug.Log("Initializing Quality");
				PlayerPrefsManager.Save("QUALITY", 3);
			}
			if (!PlayerPrefs.HasKey("VOLUME"))
			{
				Debug.Log("Initializing Volume");
				PlayerPrefsManager.Save("VOLUME", 1f);
			}
			if (!PlayerPrefs.HasKey("MUSIC_VOLUME"))
			{
				Debug.Log("Initializing Music Volume");
				PlayerPrefsManager.Save("MUSIC_VOLUME", 0.95f);
			}
			if (!PlayerPrefs.HasKey("SFX_VOLUME"))
			{
				Debug.Log("Initializing SFX Volume");
				PlayerPrefsManager.Save("SFX_VOLUME", 0.95f);
			}
			if (!PlayerPrefs.HasKey("DIALOGUE_VOLUME"))
			{
				Debug.Log("Initializing Dialogue Volume");
				PlayerPrefsManager.Save("DIALOGUE_VOLUME", 0.95f);
			}
			if (!PlayerPrefs.HasKey("SUBTITLES"))
			{
				Debug.Log("Initializing Subtitles");
				PlayerPrefsManager.Save("SUBTITLES", 1);
			}
			if (!PlayerPrefs.HasKey("LANGUAGE"))
			{
				Debug.Log("Initializing Language");
				string languageCode = LocalizationManager.GetLanguageCode(LocalizationManager.GetCurrentDeviceLanguage());
				LocalizationManager.CurrentLanguageCode = languageCode;
				PlayerPrefsManager.Save("LANGUAGE", languageCode);
			}
			if (!PlayerPrefs.HasKey("INVERTED"))
			{
				Debug.Log("Initializing Inverted");
				PlayerPrefsManager.Save("INVERTED", 0);
			}
			if (!PlayerPrefs.HasKey("TOGGLE_RUN"))
			{
				Debug.Log("Initializing Toggle Run");
				PlayerPrefsManager.Save("TOGGLE_RUN", 0);
			}
			if (!PlayerPrefs.HasKey("CROSSHAIR"))
			{
				Debug.Log("Initializing Crosshair");
				PlayerPrefsManager.Save("CROSSHAIR", 1);
			}
			if (!PlayerPrefs.HasKey("SENSITIVITY"))
			{
				Debug.Log("Initializing Look Sensitivity");
				PlayerPrefsManager.Save("SENSITIVITY", 0.35f);
			}
			if (!PlayerPrefs.HasKey("BLOOM"))
			{
				Debug.Log("Initializing Bloom Lighting");
				PlayerPrefsManager.Save("BLOOM", 1);
			}
			if (!PlayerPrefs.HasKey("DOF"))
			{
				Debug.Log("Initializing Depth of Field");
				PlayerPrefsManager.Save("DOF", 1);
			}
			if (!PlayerPrefs.HasKey("VOLUMETRIC_LIGHT"))
			{
				Debug.Log("Initializing Volumetric Lighting");
				PlayerPrefsManager.Save("VOLUMETRIC_LIGHT", 1);
			}
			if (!PlayerPrefs.HasKey("AMBIENT_OCCLUSION"))
			{
				Debug.Log("Initializing Ambient Occlusion");
				PlayerPrefsManager.Save("AMBIENT_OCCLUSION", 1);
			}
			if (!PlayerPrefs.HasKey("GRAIN"))
			{
				Debug.Log("Initializing Grain");
				PlayerPrefsManager.Save("GRAIN", 1);
			}
			if (!PlayerPrefs.HasKey("MOTION_BLUR"))
			{
				Debug.Log("Initializing Motion Blur");
				PlayerPrefsManager.Save("MOTION_BLUR", 1);
			}
			if (!PlayerPrefs.HasKey("ANTI_ALIASING"))
			{
				Debug.Log("Initializing Anti Aliasing");
				PlayerPrefsManager.Save("ANTI_ALIASING", 1);
			}
			if (!PlayerPrefs.HasKey("V_SYNC"))
			{
				Debug.Log("Initializing V-Sync");
				PlayerPrefsManager.Save("V_SYNC", 1);
			}
			if (!PlayerPrefs.HasKey("VIEW_BOBBING"))
			{
				Debug.Log("Initializing View Bobbing");
				PlayerPrefsManager.Save("VIEW_BOBBING", 1);
			}
			if (!PlayerPrefs.HasKey("VIEW_SWAYING"))
			{
				Debug.Log("Initializing View Swaying");
				PlayerPrefsManager.Save("VIEW_SWAYING", 1);
			}
			if (!PlayerPrefs.HasKey("SHADOWS"))
			{
				Debug.Log("Initializing Shadow");
				PlayerPrefsManager.Save("SHADOWS", 1);
			}
			if (!PlayerPrefs.HasKey("FOG"))
			{
				Debug.Log("Initializing Fog");
				PlayerPrefsManager.Save("FOG", 1);
			}
			if (!PlayerPrefs.HasKey("DUST_PARTICLES"))
			{
				Debug.Log("Initializing Dust Particles");
				PlayerPrefsManager.Save("DUST_PARTICLES", 1);
			}
			if (!PlayerPrefs.HasKey("TIPS"))
			{
				Debug.Log("Initializing TIPS");
				PlayerPrefsManager.Save("TIPS", 1);
			}
			LocalizationManager.CurrentLanguageCode = GameManager.Instance.PlayerSettings.Language;
			QualitySettings.vSyncCount = (GameManager.Instance.PlayerSettings.VSync ? 1 : 0);
			if (QualitySettings.vSyncCount == 0)
			{
				Application.targetFrameRate = -1;
			}
			else
			{
				Application.targetFrameRate = 60;
			}
			this.InitializeQuality();
			this.InitializeResolution();
		}

		// Token: 0x06001F4F RID: 8015 RVA: 0x000B203A File Offset: 0x000B023A
		private void InitializeQuality()
		{
			QualitySettings.SetQualityLevel(this.currentQuality, true);
		}

		// Token: 0x06001F50 RID: 8016 RVA: 0x000B2048 File Offset: 0x000B0248
		private void InitializeResolution()
		{
			if (!PlayerPrefs.HasKey("FULLSCREEN"))
			{
				Debug.Log("Initializing Fullscreen");
				PlayerPrefsManager.Save("FULLSCREEN", 1);
			}
			if (!PlayerPrefs.HasKey("RESOLUTION_WIDTH"))
			{
				Debug.Log("Initializing Resolution Width");
				PlayerPrefsManager.Save("RESOLUTION_WIDTH", GameManager.Instance.PlayerSettings.Resolutions[GameManager.Instance.PlayerSettings.Resolutions.Count - 1].width);
			}
			if (!PlayerPrefs.HasKey("RESOLUTION_HEIGHT"))
			{
				Debug.Log("Initializing Resolution Height");
				PlayerPrefsManager.Save("RESOLUTION_HEIGHT", GameManager.Instance.PlayerSettings.Resolutions[GameManager.Instance.PlayerSettings.Resolutions.Count - 1].height);
			}
			if (!PlayerPrefs.HasKey("RESOLUTION_CURRENT"))
			{
				Debug.Log("Initializing Resolution Current");
				PlayerPrefsManager.Save("RESOLUTION_CURRENT", GameManager.Instance.PlayerSettings.Resolutions.Count - 1);
			}
			this.Fullscreen = PlayerPrefsManager.GetBool("FULLSCREEN");
			int @int = PlayerPrefsManager.GetInt("RESOLUTION_WIDTH");
			int int2 = PlayerPrefsManager.GetInt("RESOLUTION_HEIGHT");
			Screen.SetResolution(@int, int2, this.Fullscreen);
			Debug.Log(string.Concat(new string[]
			{
				"Fullscreen: ",
				this.Fullscreen.ToString(),
				"\nResolution :",
				@int.ToString(),
				" x ",
				int2.ToString(),
				"\nResolution Index: ",
				this.CurrentResolution.ToString()
			}));
		}

		// Token: 0x06001F51 RID: 8017 RVA: 0x000B21EA File Offset: 0x000B03EA
		protected override void OnDisposed()
		{
			if (this.m_Resolutions != null)
			{
				this.m_Resolutions.Clear();
				this.m_Resolutions = null;
			}
			base.OnDisposed();
		}

		// Token: 0x04001AA8 RID: 6824
		public const float SENSITIVITY_MULTIPLIER = 5f;

		// Token: 0x04001AA9 RID: 6825
		private bool m_Shadows;

		// Token: 0x04001AAA RID: 6826
		private List<Resolution> m_Resolutions;

		// Token: 0x04001AAB RID: 6827
		private Dictionary<int, string> m_Quality;
	}
}
