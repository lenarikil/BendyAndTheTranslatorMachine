using System;
using TMG.Core;
using UnityEngine;

// Token: 0x02000059 RID: 89
public class CH1ChairHittable : TMGMonoBehaviour, IHittable
{
	// Token: 0x06000371 RID: 881 RVA: 0x000147E6 File Offset: 0x000129E6
	public override void Init()
	{
		base.Init();
		if (this.m_Rigidbody == null)
		{
			this.m_Rigidbody = base.GetComponent<Rigidbody>();
		}
	}

	// Token: 0x06000372 RID: 882 RVA: 0x00014808 File Offset: 0x00012A08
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
		if (weaponInfo.ImpactType == ImpactType.AXE)
		{
			this.m_HitCount++;
		}
		else if (weaponInfo.ImpactType == ImpactType.INSTANT_DESTROY)
		{
			this.m_HitCount = this.m_HitMax;
		}
		if (this.m_Rigidbody != null && this.m_HitCount >= this.m_HitMax)
		{
			this.m_ActiveChair.SetActive(false);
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
			return;
		}
		string text = "";
		float num = 0f;
		if (weaponInfo.ImpactType == ImpactType.AXE)
		{
			text = "GamePlay/Decals/Axe_Hit_Effect";
		}
		else if (weaponInfo.ImpactType == ImpactType.BLUNT)
		{
			text = "GamePlay/Decals/Blunt_Hit_Effect";
			num = Random.Range(0f, 360f);
		}
		if (!string.IsNullOrEmpty(text))
		{
			GameObject fromPool = GameManager.Instance.PoolingManager.GetFromPool(text);
			fromPool.transform.position = hit.point;
			fromPool.transform.rotation = Quaternion.FromToRotation(Vector3.forward, hit.normal);
			Vector3 localEulerAngles = fromPool.transform.localEulerAngles;
			localEulerAngles.z = num;
			fromPool.transform.localEulerAngles = localEulerAngles;
			fromPool.transform.SetParent(base.transform);
		}
		if (this.m_Rigidbody != null)
		{
			this.m_Rigidbody.AddExplosionForce(10f, hit.point, 10f, 1f, ForceMode.Impulse);
		}
	}

	// Token: 0x06000373 RID: 883 RVA: 0x00014A44 File Offset: 0x00012C44
	protected override void OnDisposed()
	{
		base.OnDisposed();
	}

	// Token: 0x040002D7 RID: 727
	[SerializeField]
	private Rigidbody m_Rigidbody;

	// Token: 0x040002D8 RID: 728
	[SerializeField]
	private GameObject m_ActiveChair;

	// Token: 0x040002D9 RID: 729
	[SerializeField]
	private GameObject m_Broken;

	// Token: 0x040002DA RID: 730
	private int m_HitCount;

	// Token: 0x040002DB RID: 731
	private int m_HitMax = 3;
}
