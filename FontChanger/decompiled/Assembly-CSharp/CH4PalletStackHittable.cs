using System;
using TMG.Core;
using UnityEngine;

// Token: 0x020000D6 RID: 214
public class CH4PalletStackHittable : TMGMonoBehaviour, IHittable
{
	// Token: 0x06000A4A RID: 2634 RVA: 0x00041304 File Offset: 0x0003F504
	public void Hit(RaycastHit hit, WeaponInfo weaponInfo)
	{
		if (weaponInfo == null)
		{
			return;
		}
		if (weaponInfo.Audio != null && weaponInfo.Audio.Count > 0)
		{
			GameManager.Instance.AudioManager.PlayAtPosition(weaponInfo.Audio[Random.Range(0, weaponInfo.Audio.Count)], hit.point, AudioObjectType.SOUND_EFFECT, 0, false, null);
		}
		this.m_Active.SetActive(false);
		this.m_Broken.SetActive(true);
		this.m_Broken.transform.SetParent(null);
		foreach (object obj in this.m_Broken.transform)
		{
			Rigidbody component = ((Transform)obj).GetComponent<Rigidbody>();
			if (component != null)
			{
				component.AddExplosionForce(20f, hit.point, 10f, 2f, ForceMode.Impulse);
			}
		}
		base.Dispose();
	}

	// Token: 0x06000A4B RID: 2635 RVA: 0x00041408 File Offset: 0x0003F608
	protected override void OnDisposed()
	{
		base.OnDisposed();
	}

	// Token: 0x04000915 RID: 2325
	[SerializeField]
	private GameObject m_Active;

	// Token: 0x04000916 RID: 2326
	[SerializeField]
	private GameObject m_Broken;
}
