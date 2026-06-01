using System;
using S13Audio;
using TMG.Core;
using UnityEngine;

// Token: 0x020000D5 RID: 213
public class CH4LostOneSpecial : TMGMonoBehaviour
{
	// Token: 0x06000A46 RID: 2630 RVA: 0x000412B8 File Offset: 0x0003F4B8
	public override void Init()
	{
		base.Init();
		this.m_S13Object = base.GetComponentInChildren<S13ObjectComplex>();
	}

	// Token: 0x06000A47 RID: 2631 RVA: 0x000412CC File Offset: 0x0003F4CC
	public void Splash()
	{
		this.m_SplashParticles.Emit(2);
		this.m_S13Object.Play();
		S13AudioManager.Instance.PlayAudio("sfx_headbang_echo_lfe");
	}

	// Token: 0x06000A48 RID: 2632 RVA: 0x000412F4 File Offset: 0x0003F4F4
	protected override void OnDisposed()
	{
		base.OnDisposed();
	}

	// Token: 0x04000913 RID: 2323
	[Header("Headbang")]
	[SerializeField]
	private ParticleSystem m_SplashParticles;

	// Token: 0x04000914 RID: 2324
	private S13ObjectComplex m_S13Object;
}
