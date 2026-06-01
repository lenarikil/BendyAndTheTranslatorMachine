using System;
using DG.Tweening;
using TMG.Core;
using UnityEngine;

// Token: 0x020000B2 RID: 178
public class CH3WeaponStation : TMGMonoBehaviour
{
	// Token: 0x14000024 RID: 36
	// (add) Token: 0x0600083E RID: 2110 RVA: 0x00034CEC File Offset: 0x00032EEC
	// (remove) Token: 0x0600083F RID: 2111 RVA: 0x00034D24 File Offset: 0x00032F24
	public event EventHandler OnOpen;

	// Token: 0x14000025 RID: 37
	// (add) Token: 0x06000840 RID: 2112 RVA: 0x00034D5C File Offset: 0x00032F5C
	// (remove) Token: 0x06000841 RID: 2113 RVA: 0x00034D94 File Offset: 0x00032F94
	public event EventHandler OnClose;

	// Token: 0x170000CB RID: 203
	// (get) Token: 0x06000842 RID: 2114 RVA: 0x00034DC9 File Offset: 0x00032FC9
	// (set) Token: 0x06000843 RID: 2115 RVA: 0x00034DD1 File Offset: 0x00032FD1
	public MeleeWeapon m_Wrench { get; private set; }

	// Token: 0x170000CC RID: 204
	// (get) Token: 0x06000844 RID: 2116 RVA: 0x00034DDA File Offset: 0x00032FDA
	// (set) Token: 0x06000845 RID: 2117 RVA: 0x00034DE2 File Offset: 0x00032FE2
	public MeleeWeapon m_InkTool { get; private set; }

	// Token: 0x170000CD RID: 205
	// (get) Token: 0x06000846 RID: 2118 RVA: 0x00034DEB File Offset: 0x00032FEB
	// (set) Token: 0x06000847 RID: 2119 RVA: 0x00034DF3 File Offset: 0x00032FF3
	public MeleeWeapon m_Plunger { get; private set; }

	// Token: 0x170000CE RID: 206
	// (get) Token: 0x06000848 RID: 2120 RVA: 0x00034DFC File Offset: 0x00032FFC
	// (set) Token: 0x06000849 RID: 2121 RVA: 0x00034E04 File Offset: 0x00033004
	public MeleeWeapon m_Axe { get; private set; }

	// Token: 0x170000CF RID: 207
	// (get) Token: 0x0600084A RID: 2122 RVA: 0x00034E0D File Offset: 0x0003300D
	// (set) Token: 0x0600084B RID: 2123 RVA: 0x00034E15 File Offset: 0x00033015
	public GunWeapon m_TommyGun { get; private set; }

	// Token: 0x170000D0 RID: 208
	// (get) Token: 0x0600084C RID: 2124 RVA: 0x00034E1E File Offset: 0x0003301E
	// (set) Token: 0x0600084D RID: 2125 RVA: 0x00034E26 File Offset: 0x00033026
	public CH3MeltingTommyGun m_TommyGunFake { get; private set; }

	// Token: 0x0600084E RID: 2126 RVA: 0x00034E30 File Offset: 0x00033030
	public override void Init()
	{
		base.Init();
		this.m_DoorClip = GameManager.Instance.GetAudioClip("Audio/SFX/CH3/SFX_CH3_weapongiver");
		this.m_Wrench = this.CreateWeapon<MeleeWeapon>(this.m_WrenchLocation, "GamePlay/Weapons/Weapon_Wrench");
		this.m_InkTool = this.CreateWeapon<MeleeWeapon>(this.m_InkToolLocation, "GamePlay/Weapons/Weapon_InkTool");
		this.m_Plunger = this.CreateWeapon<MeleeWeapon>(this.m_PlungerLocation, "GamePlay/Weapons/Weapon_Plunger");
		this.m_Axe = this.CreateWeapon<MeleeWeapon>(this.m_AxeLocation, "GamePlay/Weapons/Weapon_Axe");
		this.m_TommyGun = this.CreateWeapon<GunWeapon>(this.m_TommyGunLocation, "GamePlay/Weapons/Weapon_TommyGun");
		this.m_TommyGunFake = this.CreateWeapon<CH3MeltingTommyGun>(this.m_TommyGunLocation, "GamePlay/Weapons/Weapon_TommyGunMelt");
	}

	// Token: 0x0600084F RID: 2127 RVA: 0x00034EE4 File Offset: 0x000330E4
	private T CreateWeapon<T>(Transform location, string asset) where T : Component
	{
		T t = GameManager.Instance.AssetManager.CreateAsset<T>(asset);
		t.transform.SetParent(location);
		t.transform.localPosition = Vector3.zero;
		t.transform.localEulerAngles = Vector3.zero;
		return t.GetComponent<T>();
	}

	// Token: 0x06000850 RID: 2128 RVA: 0x00034F46 File Offset: 0x00033146
	public void Open()
	{
		this.ActualOpen();
	}

	// Token: 0x06000851 RID: 2129 RVA: 0x00034F50 File Offset: 0x00033150
	private void ActualOpen()
	{
		GameManager.Instance.AudioManager.PlayAtPosition(this.m_DoorClip, this.m_Door.position, AudioObjectType.SOUND_EFFECT, 0, false, null);
		this.m_Door.DORotate(new Vector3(0f, 0f, -180f), 2f, RotateMode.LocalAxisAdd).SetEase(Ease.OutQuad).OnComplete(new TweenCallback(this.SendOnOpen));
	}

	// Token: 0x06000852 RID: 2130 RVA: 0x00034FBF File Offset: 0x000331BF
	private void SendOnOpen()
	{
		this.OnOpen.Send(this);
	}

	// Token: 0x06000853 RID: 2131 RVA: 0x00034FD0 File Offset: 0x000331D0
	public void Close()
	{
		GameManager.Instance.AudioManager.PlayAtPosition(this.m_DoorClip, this.m_Door.position, AudioObjectType.SOUND_EFFECT, 0, false, null);
		this.m_Door.DORotate(new Vector3(0f, 0f, 180f), 2f, RotateMode.LocalAxisAdd).SetEase(Ease.OutQuad).OnComplete(new TweenCallback(this.SendOnClose));
	}

	// Token: 0x06000854 RID: 2132 RVA: 0x0003503F File Offset: 0x0003323F
	private void SendOnClose()
	{
		this.OnClose.Send(this);
	}

	// Token: 0x06000855 RID: 2133 RVA: 0x0003504D File Offset: 0x0003324D
	protected override void OnDisposed()
	{
		this.OnOpen = null;
		this.OnClose = null;
		this.m_DoorClip = null;
		base.OnDisposed();
	}

	// Token: 0x04000745 RID: 1861
	[Header("Door")]
	[SerializeField]
	private Transform m_Door;

	// Token: 0x04000746 RID: 1862
	[Header("Weapon Positions")]
	[SerializeField]
	private Transform m_WrenchLocation;

	// Token: 0x04000747 RID: 1863
	[SerializeField]
	private Transform m_InkToolLocation;

	// Token: 0x04000748 RID: 1864
	[SerializeField]
	private Transform m_PlungerLocation;

	// Token: 0x04000749 RID: 1865
	[SerializeField]
	private Transform m_AxeLocation;

	// Token: 0x0400074A RID: 1866
	[SerializeField]
	private Transform m_TommyGunLocation;

	// Token: 0x04000751 RID: 1873
	private AudioClip m_DoorClip;
}
