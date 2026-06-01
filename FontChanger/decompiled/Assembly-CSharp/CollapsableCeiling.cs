using System;
using TMG.Core;
using UnityEngine;

// Token: 0x020001BF RID: 447
public class CollapsableCeiling : TMGMonoBehaviour
{
	// Token: 0x060013A5 RID: 5029 RVA: 0x0006C365 File Offset: 0x0006A565
	public override void Init()
	{
		base.Init();
		this.m_Broken.SetActive(false);
		this.m_Rigidbodies = this.m_RigidbodyParent.GetComponentsInChildren<Rigidbody>();
	}

	// Token: 0x060013A6 RID: 5030 RVA: 0x0006C38C File Offset: 0x0006A58C
	public void Activate()
	{
		this.m_Active.SetActive(false);
		this.m_Broken.SetActive(true);
		for (int i = 0; i < this.m_Rigidbodies.Length; i++)
		{
			this.m_Rigidbodies[i].AddExplosionForce(35f, base.transform.position + Vector3.up, 20f, 0f, ForceMode.Impulse);
		}
	}

	// Token: 0x060013A7 RID: 5031 RVA: 0x0006C3F6 File Offset: 0x0006A5F6
	protected override void OnDisposed()
	{
		base.OnDisposed();
	}

	// Token: 0x04001282 RID: 4738
	[SerializeField]
	private GameObject m_Active;

	// Token: 0x04001283 RID: 4739
	[SerializeField]
	private GameObject m_Broken;

	// Token: 0x04001284 RID: 4740
	[SerializeField]
	private Transform m_RigidbodyParent;

	// Token: 0x04001285 RID: 4741
	private Rigidbody[] m_Rigidbodies;
}
