using System;
using TMG.Core;
using UnityEngine;

// Token: 0x02000147 RID: 327
public class Ragdoll : TMGMonoBehaviour
{
	// Token: 0x1700013B RID: 315
	// (get) Token: 0x0600101E RID: 4126 RVA: 0x0005CEBF File Offset: 0x0005B0BF
	private bool m_HasRigidbody
	{
		get
		{
			return this.m_Rigidbody != null;
		}
	}

	// Token: 0x1700013C RID: 316
	// (get) Token: 0x0600101F RID: 4127 RVA: 0x0005CECD File Offset: 0x0005B0CD
	private bool m_HasCollider
	{
		get
		{
			return this.m_Collider != null;
		}
	}

	// Token: 0x06001020 RID: 4128 RVA: 0x0005CEDB File Offset: 0x0005B0DB
	public override void Init()
	{
		base.Init();
		this.m_Rigidbody = base.GetComponent<Rigidbody>();
		this.m_Collider = base.GetComponent<Collider>();
	}

	// Token: 0x06001021 RID: 4129 RVA: 0x0005CEFC File Offset: 0x0005B0FC
	public void Initialize()
	{
		if (!this.m_IsSleep)
		{
			return;
		}
		if (this.m_HasRigidbody)
		{
			this.m_Rigidbody.isKinematic = true;
			this.m_Rigidbody.detectCollisions = false;
			this.m_Rigidbody.Sleep();
		}
		if (this.m_HasCollider)
		{
			this.m_Collider.enabled = false;
		}
	}

	// Token: 0x06001022 RID: 4130 RVA: 0x0005CF54 File Offset: 0x0005B154
	public void Activate(float force, Vector3 position, float radius, float upwardsModifier)
	{
		if (this.m_HasCollider)
		{
			this.m_Collider.enabled = true;
		}
		if (this.m_HasRigidbody)
		{
			this.m_Rigidbody.velocity = Vector3.zero;
			this.m_Rigidbody.detectCollisions = true;
			this.m_Rigidbody.isKinematic = false;
			base.gameObject.AddComponent<GravityModifier>().TriggerKinematic();
			this.m_Rigidbody.AddExplosionForce(force, position, radius, upwardsModifier, ForceMode.Impulse);
		}
	}

	// Token: 0x06001023 RID: 4131 RVA: 0x0005CFC6 File Offset: 0x0005B1C6
	protected override void OnDisposed()
	{
		this.m_Rigidbody = null;
		this.m_Collider = null;
		base.OnDisposed();
	}

	// Token: 0x04000D96 RID: 3478
	[SerializeField]
	private bool m_IsSleep = true;

	// Token: 0x04000D97 RID: 3479
	private Rigidbody m_Rigidbody;

	// Token: 0x04000D98 RID: 3480
	private Collider m_Collider;
}
