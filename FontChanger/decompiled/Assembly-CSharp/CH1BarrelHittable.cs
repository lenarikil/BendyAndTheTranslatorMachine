using System;
using TMG.Core;
using UnityEngine;

// Token: 0x02000057 RID: 87
public class CH1BarrelHittable : TMGMonoBehaviour, IHittable
{
	// Token: 0x0600036A RID: 874 RVA: 0x000144EB File Offset: 0x000126EB
	public override void Init()
	{
		base.Init();
		if (this.m_Rigidbody == null)
		{
			this.m_Rigidbody = base.GetComponent<Rigidbody>();
		}
	}

	// Token: 0x0600036B RID: 875 RVA: 0x00014510 File Offset: 0x00012710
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
			this.m_ActiveBarrel.SetActive(false);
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
		if (this.m_InkPrefab)
		{
			CH1BarrelInk ch1BarrelInk = Object.Instantiate<CH1BarrelInk>(this.m_InkPrefab);
			ch1BarrelInk.transform.position = hit.point;
			Quaternion quaternion = Quaternion.LookRotation(hit.point - base.transform.position);
			ch1BarrelInk.transform.rotation = quaternion;
			if (weaponInfo.ImpactType != ImpactType.AXE)
			{
				Vector3 localEulerAngles = ch1BarrelInk.transform.localEulerAngles;
				localEulerAngles.z = Random.Range(0f, 360f);
				ch1BarrelInk.transform.localEulerAngles = localEulerAngles;
			}
			ch1BarrelInk.transform.SetParent(base.transform);
			ch1BarrelInk.Activate(weaponInfo.ImpactType);
		}
		if (this.m_Rigidbody != null)
		{
			this.m_Rigidbody.AddExplosionForce(10f, hit.point, 10f, 1f, ForceMode.Impulse);
		}
	}

	// Token: 0x0600036C RID: 876 RVA: 0x00014744 File Offset: 0x00012944
	protected override void OnDisposed()
	{
		base.OnDisposed();
	}

	// Token: 0x040002CE RID: 718
	[SerializeField]
	private Rigidbody m_Rigidbody;

	// Token: 0x040002CF RID: 719
	[SerializeField]
	private CH1BarrelInk m_InkPrefab;

	// Token: 0x040002D0 RID: 720
	[SerializeField]
	private GameObject m_ActiveBarrel;

	// Token: 0x040002D1 RID: 721
	[SerializeField]
	private GameObject m_Broken;

	// Token: 0x040002D2 RID: 722
	private int m_HitCount;

	// Token: 0x040002D3 RID: 723
	private int m_HitMax = 5;
}
