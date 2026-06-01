using System;
using System.Collections.Generic;
using TMG.Core;
using UnityEngine;

// Token: 0x02000193 RID: 403
public class BreakableCutout : TMGMonoBehaviour, IHittable
{
	// Token: 0x06001166 RID: 4454 RVA: 0x00062FCC File Offset: 0x000611CC
	public override void Init()
	{
		this.m_Collider = base.GetComponent<Collider>();
		this.m_RendererCollider = this.m_StaticRenderer.GetComponent<Collider>();
		this.m_BrokenCutout.SetActive(false);
		foreach (object obj in this.m_BrokenCutout.transform)
		{
			Transform transform = (Transform)obj;
			Rigidbody component = transform.GetComponent<Rigidbody>();
			if (component != null)
			{
				this.m_BrokenCutouts.Add(new BreakableCutout.BrokenCutout
				{
					Rigidbody = component,
					Renderer = transform.GetComponent<MeshRenderer>(),
					Origin = transform.position
				});
			}
		}
		this.m_BrokenCuroutsCount = this.m_BrokenCutouts.Count;
	}

	// Token: 0x06001167 RID: 4455 RVA: 0x0006309C File Offset: 0x0006129C
	public void Update()
	{
		if (!this.m_IsBroken)
		{
			return;
		}
		this.m_IsVisible = false;
		for (int i = 0; i < this.m_BrokenCuroutsCount; i++)
		{
			if (this.m_BrokenCutouts[i].Renderer.isVisible)
			{
				this.m_IsVisible = true;
				break;
			}
		}
		if (!this.m_IsVisible && !this.m_StaticRenderer.isVisible)
		{
			this.m_BrokenCutout.SetActive(false);
			for (int j = 0; j < this.m_BrokenCuroutsCount; j++)
			{
				BreakableCutout.BrokenCutout brokenCutout = this.m_BrokenCutouts[j];
				brokenCutout.Rigidbody.velocity = Vector3.zero;
				brokenCutout.Rigidbody.transform.position = brokenCutout.Origin;
			}
			this.m_StaticRenderer.gameObject.layer = LayerMask.NameToLayer("Default");
			this.m_IsBroken = false;
			this.m_Collider.enabled = true;
			this.m_RendererCollider.enabled = true;
		}
	}

	// Token: 0x06001168 RID: 4456 RVA: 0x0006318F File Offset: 0x0006138F
	public void Hit(RaycastHit hit, WeaponInfo weaponInfo = null)
	{
		if (weaponInfo == null || weaponInfo.ImpactType != ImpactType.AXE)
		{
			return;
		}
		this.Break(hit.point);
	}

	// Token: 0x06001169 RID: 4457 RVA: 0x000631AC File Offset: 0x000613AC
	public void Break(Vector3 fromPosition)
	{
		this.m_Collider.enabled = false;
		this.m_RendererCollider.enabled = false;
		this.m_StaticRenderer.gameObject.layer = LayerMask.NameToLayer("Invisible");
		GameManager.Instance.AudioManager.PlayAtPosition("Audio/SFX/SFX_Bendy_Cutout_Impact_01", base.transform.position, AudioObjectType.SOUND_EFFECT, 0, false, null);
		this.m_BrokenCutout.SetActive(true);
		for (int i = 0; i < this.m_BrokenCuroutsCount; i++)
		{
			this.m_BrokenCutouts[i].Rigidbody.AddExplosionForce(1500f, fromPosition, 10f, 0.25f);
		}
		this.m_IsBroken = true;
	}

	// Token: 0x0600116A RID: 4458 RVA: 0x00063259 File Offset: 0x00061459
	protected override void OnDisposed()
	{
		base.OnDisposed();
	}

	// Token: 0x0400111C RID: 4380
	[Header("GameObjects")]
	[SerializeField]
	private GameObject m_StaticCutout;

	// Token: 0x0400111D RID: 4381
	[SerializeField]
	private GameObject m_BrokenCutout;

	// Token: 0x0400111E RID: 4382
	[Header("MeshRenderer")]
	[SerializeField]
	private MeshRenderer m_StaticRenderer;

	// Token: 0x0400111F RID: 4383
	private List<BreakableCutout.BrokenCutout> m_BrokenCutouts = new List<BreakableCutout.BrokenCutout>();

	// Token: 0x04001120 RID: 4384
	private Collider m_Collider;

	// Token: 0x04001121 RID: 4385
	private Collider m_RendererCollider;

	// Token: 0x04001122 RID: 4386
	private int m_BrokenCuroutsCount;

	// Token: 0x04001123 RID: 4387
	private bool m_IsVisible;

	// Token: 0x04001124 RID: 4388
	private bool m_IsBroken;

	// Token: 0x0200057E RID: 1406
	private class BrokenCutout
	{
		// Token: 0x04002204 RID: 8708
		public Rigidbody Rigidbody;

		// Token: 0x04002205 RID: 8709
		public MeshRenderer Renderer;

		// Token: 0x04002206 RID: 8710
		public Vector3 Origin;
	}
}
