using System;
using S13Audio;
using TMG.Core;
using UnityEngine;

// Token: 0x020000CB RID: 203
public class CH4BertrumNut : TMGMonoBehaviour
{
	// Token: 0x14000029 RID: 41
	// (add) Token: 0x060009AB RID: 2475 RVA: 0x0003E790 File Offset: 0x0003C990
	// (remove) Token: 0x060009AC RID: 2476 RVA: 0x0003E7C8 File Offset: 0x0003C9C8
	public event EventHandler OnHit;

	// Token: 0x170000D2 RID: 210
	// (get) Token: 0x060009AD RID: 2477 RVA: 0x0003E7FD File Offset: 0x0003C9FD
	// (set) Token: 0x060009AE RID: 2478 RVA: 0x0003E805 File Offset: 0x0003CA05
	public Collider Collider { get; private set; }

	// Token: 0x060009AF RID: 2479 RVA: 0x0003E810 File Offset: 0x0003CA10
	public override void Init()
	{
		base.Init();
		this.m_Bolt.isKinematic = true;
		this.m_GravityModifier = this.m_Bolt.GetComponent<GravityModifier>();
		this.m_GravityModifier.enabled = false;
		this.m_InkParticles.gameObject.SetActive(false);
		this.m_Bolt.GetComponent<Collider>().enabled = false;
		this.Collider = base.GetComponent<Collider>();
		this.Collider.enabled = false;
	}

	// Token: 0x060009B0 RID: 2480 RVA: 0x0003E886 File Offset: 0x0003CA86
	public override void InitOnComplete()
	{
		base.InitOnComplete();
		this.m_InkSplat.SetActive(false);
		this.m_Highlight.material.SetFloat("_Highlight", 0f);
	}

	// Token: 0x060009B1 RID: 2481 RVA: 0x0003E8B4 File Offset: 0x0003CAB4
	public void Enable()
	{
		this.Collider.enabled = true;
		this.m_Highlight.material.SetFloat("_Highlight", 1f);
		this.m_Highlight.material.SetFloat("_Shimmer", 1f);
	}

	// Token: 0x060009B2 RID: 2482 RVA: 0x0003E904 File Offset: 0x0003CB04
	public void Disable()
	{
		this.Collider.enabled = false;
		this.m_Highlight.material.SetFloat("_Highlight", 0f);
		this.m_Highlight.material.SetFloat("_Shimmer", 0f);
	}

	// Token: 0x060009B3 RID: 2483 RVA: 0x0003E954 File Offset: 0x0003CB54
	public void Hit(RaycastHit hit, WeaponInfo weaponInfo = null)
	{
		this.Collider.enabled = false;
		this.m_Highlight.material.SetFloat("_Highlight", 0f);
		this.m_Highlight.material.SetFloat("_Shimmer", 0f);
		this.m_InkParticles.gameObject.SetActive(true);
		this.m_InkParticles.Emit(10);
		this.m_InkSplat.SetActive(true);
		this.m_Bolt.GetComponent<Collider>().enabled = true;
		this.m_Bolt.transform.SetParent(null);
		this.m_Bolt.isKinematic = false;
		this.m_Bolt.velocity = -this.m_Bolt.transform.right * 25f + Vector3.up;
		this.m_Bolt.angularVelocity = Random.insideUnitSphere * 25f;
		this.m_GravityModifier.enabled = true;
		S13AudioManager.Instance.PlayAudio("sfx_axe_hit_metal");
		this.OnHit.Send(this);
	}

	// Token: 0x060009B4 RID: 2484 RVA: 0x0003EA6E File Offset: 0x0003CC6E
	protected override void OnDisposed()
	{
		DynamicDecals.System.RemoveProjection(this.m_InkSplat.GetComponent<Decal>());
		this.m_GravityModifier = null;
		base.OnDisposed();
	}

	// Token: 0x040008A9 RID: 2217
	[SerializeField]
	private Rigidbody m_Bolt;

	// Token: 0x040008AA RID: 2218
	[SerializeField]
	private MeshRenderer m_Highlight;

	// Token: 0x040008AB RID: 2219
	[SerializeField]
	private GameObject m_InkSplat;

	// Token: 0x040008AC RID: 2220
	[SerializeField]
	private ParticleSystem m_InkParticles;

	// Token: 0x040008AD RID: 2221
	private GravityModifier m_GravityModifier;
}
