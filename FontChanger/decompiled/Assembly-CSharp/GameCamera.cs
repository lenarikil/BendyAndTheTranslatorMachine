using System;
using TMG.Core;
using UnityEngine;
using UnityEngine.PostProcessing;

// Token: 0x02000128 RID: 296
public class GameCamera : TMGMonoBehaviour
{
	// Token: 0x170000F6 RID: 246
	// (get) Token: 0x06000DF1 RID: 3569 RVA: 0x00053494 File Offset: 0x00051694
	// (set) Token: 0x06000DF2 RID: 3570 RVA: 0x0005349C File Offset: 0x0005169C
	public Transform FreeRoamCam { get; private set; }

	// Token: 0x170000F7 RID: 247
	// (get) Token: 0x06000DF3 RID: 3571 RVA: 0x000534A5 File Offset: 0x000516A5
	public Transform HeadContainer
	{
		get
		{
			return this.m_HeadContainer;
		}
	}

	// Token: 0x170000F8 RID: 248
	// (get) Token: 0x06000DF4 RID: 3572 RVA: 0x000534AD File Offset: 0x000516AD
	public Camera WeaponCamera
	{
		get
		{
			return this.m_WeaponCamera;
		}
	}

	// Token: 0x170000F9 RID: 249
	// (get) Token: 0x06000DF5 RID: 3573 RVA: 0x000534B5 File Offset: 0x000516B5
	public Transform CameraContainer
	{
		get
		{
			return this.m_CameraContainer;
		}
	}

	// Token: 0x170000FA RID: 250
	// (get) Token: 0x06000DF6 RID: 3574 RVA: 0x000534BD File Offset: 0x000516BD
	// (set) Token: 0x06000DF7 RID: 3575 RVA: 0x000534C5 File Offset: 0x000516C5
	public Camera Camera { get; private set; }

	// Token: 0x170000FB RID: 251
	// (get) Token: 0x06000DF8 RID: 3576 RVA: 0x000534CE File Offset: 0x000516CE
	// (set) Token: 0x06000DF9 RID: 3577 RVA: 0x000534D6 File Offset: 0x000516D6
	public VisionEffectController VisionEffect { get; private set; }

	// Token: 0x170000FC RID: 252
	// (get) Token: 0x06000DFA RID: 3578 RVA: 0x000534DF File Offset: 0x000516DF
	// (set) Token: 0x06000DFB RID: 3579 RVA: 0x000534E7 File Offset: 0x000516E7
	public BrightnessImageEffect Brightness { get; private set; }

	// Token: 0x170000FD RID: 253
	// (get) Token: 0x06000DFC RID: 3580 RVA: 0x000534F0 File Offset: 0x000516F0
	// (set) Token: 0x06000DFD RID: 3581 RVA: 0x000534FD File Offset: 0x000516FD
	public bool VolumetricLighting
	{
		get
		{
			return this.m_VolumetricLighting.enabled;
		}
		set
		{
			this.m_VolumetricLighting.enabled = value;
		}
	}

	// Token: 0x170000FE RID: 254
	// (get) Token: 0x06000DFE RID: 3582 RVA: 0x0005350B File Offset: 0x0005170B
	public CameraDepthOfFieldDistanceSetter UnityDOF
	{
		get
		{
			return this.m_UnityDOF;
		}
	}

	// Token: 0x170000FF RID: 255
	// (get) Token: 0x06000DFF RID: 3583 RVA: 0x00053513 File Offset: 0x00051713
	// (set) Token: 0x06000E00 RID: 3584 RVA: 0x0005352A File Offset: 0x0005172A
	public bool DoF
	{
		get
		{
			return this.PostProcessBerhaviourDepth.profile.depthOfField.enabled;
		}
		set
		{
			this.PostProcessBerhaviourDepth.profile.depthOfField.enabled = value;
		}
	}

	// Token: 0x17000100 RID: 256
	// (get) Token: 0x06000E01 RID: 3585 RVA: 0x00053542 File Offset: 0x00051742
	// (set) Token: 0x06000E02 RID: 3586 RVA: 0x0005354F File Offset: 0x0005174F
	public bool Dust
	{
		get
		{
			return this.m_ParticleField.activeSelf;
		}
		set
		{
			this.m_ParticleField.SetActive(value);
		}
	}

	// Token: 0x17000101 RID: 257
	// (get) Token: 0x06000E03 RID: 3587 RVA: 0x0005355D File Offset: 0x0005175D
	// (set) Token: 0x06000E04 RID: 3588 RVA: 0x00053565 File Offset: 0x00051765
	public PostProcessingBehaviour PostProcessBerhaviourDepth { get; private set; }

	// Token: 0x17000102 RID: 258
	// (get) Token: 0x06000E05 RID: 3589 RVA: 0x0005356E File Offset: 0x0005176E
	// (set) Token: 0x06000E06 RID: 3590 RVA: 0x00053576 File Offset: 0x00051776
	public PostProcessingProfile m_PostProcessingProfileDepth { get; private set; }

	// Token: 0x17000103 RID: 259
	// (get) Token: 0x06000E07 RID: 3591 RVA: 0x0005357F File Offset: 0x0005177F
	// (set) Token: 0x06000E08 RID: 3592 RVA: 0x00053591 File Offset: 0x00051791
	public bool Bloom
	{
		get
		{
			return this.m_PostProcessingProfileDepth.bloom.enabled;
		}
		set
		{
			this.m_PostProcessingProfileDepth.bloom.enabled = value;
			this.m_PostProcessingProfileColor.bloom.enabled = value;
		}
	}

	// Token: 0x17000104 RID: 260
	// (get) Token: 0x06000E09 RID: 3593 RVA: 0x000535B5 File Offset: 0x000517B5
	// (set) Token: 0x06000E0A RID: 3594 RVA: 0x000535C7 File Offset: 0x000517C7
	public bool AA
	{
		get
		{
			return this.m_PostProcessingProfileDepth.antialiasing.enabled;
		}
		set
		{
			this.m_PostProcessingProfileDepth.antialiasing.enabled = value;
		}
	}

	// Token: 0x17000105 RID: 261
	// (get) Token: 0x06000E0B RID: 3595 RVA: 0x000535DA File Offset: 0x000517DA
	// (set) Token: 0x06000E0C RID: 3596 RVA: 0x000535EC File Offset: 0x000517EC
	public bool AmbientOcclusion
	{
		get
		{
			return this.m_PostProcessingProfileDepth.ambientOcclusion.enabled;
		}
		set
		{
			this.m_PostProcessingProfileDepth.ambientOcclusion.enabled = value;
		}
	}

	// Token: 0x17000106 RID: 262
	// (get) Token: 0x06000E0D RID: 3597 RVA: 0x000535FF File Offset: 0x000517FF
	// (set) Token: 0x06000E0E RID: 3598 RVA: 0x00053611 File Offset: 0x00051811
	public bool Fog
	{
		get
		{
			return this.m_PostProcessingProfileDepth.fog.enabled;
		}
		set
		{
			this.m_PostProcessingProfileDepth.fog.enabled = value;
		}
	}

	// Token: 0x17000107 RID: 263
	// (get) Token: 0x06000E0F RID: 3599 RVA: 0x00053624 File Offset: 0x00051824
	// (set) Token: 0x06000E10 RID: 3600 RVA: 0x0005362C File Offset: 0x0005182C
	public PostProcessingBehaviour PostProcessBerhaviourColor { get; private set; }

	// Token: 0x17000108 RID: 264
	// (get) Token: 0x06000E11 RID: 3601 RVA: 0x00053635 File Offset: 0x00051835
	// (set) Token: 0x06000E12 RID: 3602 RVA: 0x0005363D File Offset: 0x0005183D
	public PostProcessingProfile m_PostProcessingProfileColor { get; private set; }

	// Token: 0x17000109 RID: 265
	// (get) Token: 0x06000E13 RID: 3603 RVA: 0x00053646 File Offset: 0x00051846
	// (set) Token: 0x06000E14 RID: 3604 RVA: 0x00053658 File Offset: 0x00051858
	public bool Grain
	{
		get
		{
			return this.m_PostProcessingProfileColor.grain.enabled;
		}
		set
		{
			this.m_PostProcessingProfileColor.grain.enabled = value;
		}
	}

	// Token: 0x1700010A RID: 266
	// (get) Token: 0x06000E15 RID: 3605 RVA: 0x0005366B File Offset: 0x0005186B
	// (set) Token: 0x06000E16 RID: 3606 RVA: 0x0005367D File Offset: 0x0005187D
	public bool MotionBlur
	{
		get
		{
			return this.m_PostProcessingProfileColor.motionBlur.enabled;
		}
		set
		{
			this.m_PostProcessingProfileColor.motionBlur.enabled = value;
		}
	}

	// Token: 0x06000E17 RID: 3607 RVA: 0x00053690 File Offset: 0x00051890
	public override void Init()
	{
		this.FreeRoamCam = new GameObject("FreeRoamCam").transform;
		this.Camera = base.GetComponent<Camera>();
		this.Camera.enabled = false;
		this.VisionEffect = base.GetComponent<VisionEffectController>();
		this.Brightness = this.WeaponCamera.GetComponent<BrightnessImageEffect>();
		GameManager.Instance.GameCamera = this;
	}

	// Token: 0x06000E18 RID: 3608 RVA: 0x000536F4 File Offset: 0x000518F4
	public override void InitOnComplete()
	{
		base.InitOnComplete();
		this.m_ParticleField = GameManager.Instance.Player.HeadContainer.GetComponentInChildren<PAParticleField>().gameObject;
		this.Dust = GameManager.Instance.PlayerSettings.DustParticles;
		this.m_VolumetricLighting = base.GetComponent<VolumetricLightRenderer>();
		this.VolumetricLighting = GameManager.Instance.PlayerSettings.VolumetricLighting;
		this.m_UnityDOF = base.GetComponent<CameraDepthOfFieldDistanceSetter>();
		this.PostProcessBerhaviourDepth = base.GetComponent<PostProcessingBehaviour>();
		this.m_PostProcessingProfileDepth = this.PostProcessBerhaviourDepth.profile;
		this.PostProcessBerhaviourColor = this.WeaponCamera.GetComponent<PostProcessingBehaviour>();
		this.m_PostProcessingProfileColor = this.PostProcessBerhaviourColor.profile;
		this.Bloom = GameManager.Instance.PlayerSettings.Bloom;
		this.AmbientOcclusion = GameManager.Instance.PlayerSettings.AmbientOcclusion;
		this.MotionBlur = GameManager.Instance.PlayerSettings.MotionBlur;
		this.Grain = GameManager.Instance.PlayerSettings.Grain;
		this.Fog = GameManager.Instance.PlayerSettings.Fog;
		this.AA = GameManager.Instance.PlayerSettings.AA;
		this.DoF = GameManager.Instance.PlayerSettings.DoF;
		this.Camera.enabled = true;
	}

	// Token: 0x06000E19 RID: 3609 RVA: 0x00053848 File Offset: 0x00051A48
	public Transform InitializeFreeRoamCam()
	{
		GameManager.Instance.Player.EnableSeeingTool(false);
		GameManager.Instance.Player.SetLockedMovement(true);
		Transform freeRoamCam = GameManager.Instance.GameCamera.FreeRoamCam;
		freeRoamCam.position = GameManager.Instance.GameCamera.CameraContainer.position;
		freeRoamCam.rotation = GameManager.Instance.GameCamera.CameraContainer.rotation;
		GameManager.Instance.GameCamera.CameraContainer.SetParent(freeRoamCam);
		GameManager.Instance.GameCamera.CameraContainer.localScale = Vector3.one;
		return freeRoamCam;
	}

	// Token: 0x06000E1A RID: 3610 RVA: 0x000538E8 File Offset: 0x00051AE8
	public void ExitFreeRoamCam()
	{
		Vector3 zero = Vector3.zero;
		zero.x = this.FreeRoamCam.eulerAngles.x;
		Vector3 zero2 = Vector3.zero;
		zero2.y = this.FreeRoamCam.localEulerAngles.y;
		GameManager.Instance.GameCamera.CameraContainer.SetParent(GameManager.Instance.GameCamera.HeadContainer);
		GameManager.Instance.GameCamera.CameraContainer.localPosition = Vector3.zero;
		GameManager.Instance.GameCamera.CameraContainer.localEulerAngles = Vector3.zero;
		GameManager.Instance.GameCamera.CameraContainer.localScale = Vector3.one;
		GameManager.Instance.Player.LookRotation(Quaternion.Euler(zero2), Quaternion.Euler(zero));
		GameManager.Instance.Player.SetLockedMovement(false);
		GameManager.Instance.GameCamera.FreeRoamCam.SetParent(null);
		GameManager.Instance.Player.EnableSeeingTool(true);
	}

	// Token: 0x06000E1B RID: 3611 RVA: 0x000539ED File Offset: 0x00051BED
	protected override void OnDisposed()
	{
		this.Camera = null;
		this.m_WeaponCamera = null;
		this.m_UnityDOF = null;
		this.m_VolumetricLighting = null;
		this.PostProcessBerhaviourDepth = null;
		this.PostProcessBerhaviourColor = null;
		base.OnDisposed();
	}

	// Token: 0x04000C10 RID: 3088
	[SerializeField]
	private Camera m_WeaponCamera;

	// Token: 0x04000C11 RID: 3089
	[SerializeField]
	private Transform m_HeadContainer;

	// Token: 0x04000C12 RID: 3090
	[SerializeField]
	private Transform m_CameraContainer;

	// Token: 0x04000C17 RID: 3095
	private VolumetricLightRenderer m_VolumetricLighting;

	// Token: 0x04000C18 RID: 3096
	private CameraDepthOfFieldDistanceSetter m_UnityDOF;

	// Token: 0x04000C19 RID: 3097
	private GameObject m_ParticleField;
}
