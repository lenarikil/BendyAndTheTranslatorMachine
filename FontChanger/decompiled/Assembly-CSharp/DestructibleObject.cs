using System;
using System.Collections.Generic;
using TMG.Core;
using UnityEngine;

// Token: 0x020001C0 RID: 448
public class DestructibleObject : TMGMonoBehaviour
{
	// Token: 0x060013A9 RID: 5033 RVA: 0x0006C408 File Offset: 0x0006A608
	public override void Init()
	{
		base.Init();
		foreach (object obj in this.m_Broken.transform)
		{
			Rigidbody component = ((Transform)obj).GetComponent<Rigidbody>();
			if (component && !this.m_BrokenPieces.Contains(component))
			{
				this.m_BrokenPieces.Add(component);
			}
		}
		this.m_Broken.SetActive(false);
	}

	// Token: 0x060013AA RID: 5034 RVA: 0x0006C498 File Offset: 0x0006A698
	public void Destroy(Vector3 explosionPosition, float force = 20f, float radius = 10f, float upwardModifier = 1f)
	{
		this.m_Active.SetActive(false);
		this.m_Broken.SetActive(true);
		this.m_Broken.transform.SetParent(null);
		for (int i = 0; i < this.m_BrokenPieces.Count; i++)
		{
			this.m_BrokenPieces[i].AddExplosionForce(force, explosionPosition, radius, upwardModifier, ForceMode.Impulse);
		}
		base.Dispose();
	}

	// Token: 0x060013AB RID: 5035 RVA: 0x0006C501 File Offset: 0x0006A701
	protected override void OnDisposed()
	{
		base.OnDisposed();
	}

	// Token: 0x04001286 RID: 4742
	[Header("Objects")]
	[SerializeField]
	private GameObject m_Active;

	// Token: 0x04001287 RID: 4743
	[SerializeField]
	private GameObject m_Broken;

	// Token: 0x04001288 RID: 4744
	private List<Rigidbody> m_BrokenPieces = new List<Rigidbody>();
}
