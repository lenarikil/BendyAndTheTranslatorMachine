using System;
using TMG.Core;
using UnityEngine;

// Token: 0x02000217 RID: 535
public class PhysicsObjectToWeapon : TMGMonoBehaviour
{
	// Token: 0x06001669 RID: 5737 RVA: 0x00078C34 File Offset: 0x00076E34
	private void Update()
	{
		if (this.enableTimer <= 0f)
		{
			if (this.m_Rigidbody.velocity.magnitude < 10f)
			{
				BaseWeapon baseWeapon = Object.Instantiate<BaseWeapon>(this.m_WeaponToSpawn, base.transform.position, base.transform.rotation);
				baseWeapon.gameObject.SetActive(true);
				baseWeapon.Interaction.SetActive(true);
				base.Dispose();
				return;
			}
		}
		else
		{
			this.enableTimer -= Time.deltaTime;
		}
	}

	// Token: 0x040014AF RID: 5295
	[SerializeField]
	private BaseWeapon m_WeaponToSpawn;

	// Token: 0x040014B0 RID: 5296
	[SerializeField]
	private Rigidbody m_Rigidbody;

	// Token: 0x040014B1 RID: 5297
	private float enableTimer = 1.5f;
}
