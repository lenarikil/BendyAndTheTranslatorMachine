using System;
using TMG.Core;
using UnityEngine;

// Token: 0x020001C3 RID: 451
public class HittableObject : TMGMonoBehaviour, IHittable
{
	// Token: 0x060013B5 RID: 5045 RVA: 0x0006C7B2 File Offset: 0x0006A9B2
	public override void Init()
	{
		base.Init();
	}

	// Token: 0x060013B6 RID: 5046 RVA: 0x0006C7BC File Offset: 0x0006A9BC
	public void Hit(RaycastHit hit, WeaponInfo weaponInfo)
	{
		if (weaponInfo == null)
		{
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
			fromPool.transform.localScale = Vector3.one;
			fromPool.transform.position = hit.point;
			fromPool.transform.rotation = Quaternion.FromToRotation(Vector3.forward, hit.normal);
			if (num > 0f)
			{
				foreach (object obj in fromPool.transform)
				{
					Transform transform = (Transform)obj;
					Vector3 localEulerAngles = transform.transform.localEulerAngles;
					localEulerAngles.z = num;
					transform.transform.localEulerAngles = localEulerAngles;
				}
			}
			fromPool.transform.SetParent(hit.transform);
		}
		if (weaponInfo.Audio != null && weaponInfo.Audio.Count > 0)
		{
			GameManager.Instance.AudioManager.PlayAtPosition(weaponInfo.Audio[Random.Range(0, weaponInfo.Audio.Count)], hit.point, AudioObjectType.SOUND_EFFECT, 0, false, null);
		}
	}

	// Token: 0x060013B7 RID: 5047 RVA: 0x0006C934 File Offset: 0x0006AB34
	protected override void OnDisposed()
	{
		base.OnDisposed();
	}
}
