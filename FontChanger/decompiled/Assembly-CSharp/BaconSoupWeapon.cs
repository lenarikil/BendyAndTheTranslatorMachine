using System;
using System.Collections.Generic;
using UnityEngine;

// Token: 0x02000212 RID: 530
public class BaconSoupWeapon : ThrowableObject
{
	// Token: 0x1700017E RID: 382
	// (get) Token: 0x06001635 RID: 5685 RVA: 0x00077FE1 File Offset: 0x000761E1
	public Rigidbody[] BrokenPieces
	{
		get
		{
			return this.m_BrokenPieces;
		}
	}

	// Token: 0x06001636 RID: 5686 RVA: 0x00077FEC File Offset: 0x000761EC
	public override void DoHitStuff(Vector3 hitPosition)
	{
		base.DoHitStuff(hitPosition);
		base.SendOnHit();
		GameManager.Instance.AiGlobalNetwork.SetNoiseLocation(hitPosition);
		if (this.m_BrokenPieces.Length != 0)
		{
			this.m_Active.SetActive(false);
			for (int i = 0; i < this.m_BrokenPieces.Length; i++)
			{
				Rigidbody rigidbody = this.m_BrokenPieces[i];
				if (rigidbody)
				{
					rigidbody.transform.SetParent(null);
					rigidbody.gameObject.SetActive(true);
					rigidbody.velocity = base.GetComponent<Rigidbody>().velocity;
					rigidbody.AddExplosionForce(5f, base.transform.position, 15f, 2f, ForceMode.Impulse);
				}
			}
		}
		if (this.m_Respawner)
		{
			List<MeshRenderer> list = new List<MeshRenderer>();
			for (int j = 0; j < this.m_BrokenPieces.Length; j++)
			{
				list.Add(this.m_BrokenPieces[j].GetComponent<MeshRenderer>());
			}
			this.m_Respawner.CheckMeshVisibility(list);
			this.m_Respawner.Respawn();
		}
	}

	// Token: 0x0400148C RID: 5260
	[SerializeField]
	private GameObject m_Active;

	// Token: 0x0400148D RID: 5261
	[SerializeField]
	private Rigidbody[] m_BrokenPieces;
}
