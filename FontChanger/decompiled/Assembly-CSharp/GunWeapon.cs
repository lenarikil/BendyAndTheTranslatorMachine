using System;
using System.Collections.Generic;
using DG.Tweening;
using UnityEngine;

// Token: 0x02000215 RID: 533
public class GunWeapon : BaseWeapon
{
	// Token: 0x0600165A RID: 5722 RVA: 0x00078758 File Offset: 0x00076958
	protected override void OnInteracted()
	{
		base.OnInteracted();
		for (int i = 0; i < this.m_Lights.Count; i++)
		{
			this.m_Lights[i].enabled = false;
		}
		this.m_ClipCount = this.m_ClipMax;
		this.m_FireRateNext = Time.time + this.m_FireRate + 0.1f;
	}

	// Token: 0x0600165B RID: 5723 RVA: 0x000787B7 File Offset: 0x000769B7
	protected override void OnEquip()
	{
		base.SendOnEquipped();
	}

	// Token: 0x0600165C RID: 5724 RVA: 0x000787C0 File Offset: 0x000769C0
	public override void OnAttack()
	{
		this.m_CanAttack = true;
		if (this.m_IsReloading)
		{
			return;
		}
		if (Time.time > this.m_FireRateNext)
		{
			this.m_FireRateNext = Time.time + this.m_FireRate;
			if (this.m_ClipCount <= 0)
			{
				this.m_ReloadCount++;
				if (this.m_ReloadCount > this.m_ReloadMax)
				{
					this.Reload();
				}
				else
				{
					GameManager.Instance.AudioManager.Play("Audio/SFX/Gun/SFX_Ink_Gun_Empty", AudioObjectType.SOUND_EFFECT, 0, false);
				}
			}
			else
			{
				this.m_Bullets.Emit(1);
				this.m_Sparks.Emit(5);
				for (int i = 0; i < this.m_Lights.Count; i++)
				{
					this.m_Lights[i].enabled = true;
				}
				GameManager.Instance.AudioManager.Play("Audio/SFX/Gun/SFX_Ink_Shoot", AudioObjectType.SOUND_EFFECT, 0, false);
				GameManager.Instance.GameCamera.transform.localPosition = Vector3.zero;
				GameManager.Instance.GameCamera.transform.DOShakePosition(0.15f, 0.15f, 5, 90f, false, false).OnComplete(delegate
				{
					for (int j = 0; j < this.m_Lights.Count; j++)
					{
						this.m_Lights[j].enabled = false;
					}
					GameManager.Instance.GameCamera.transform.localPosition = Vector3.zero;
				});
			}
			this.m_ClipCount--;
		}
	}

	// Token: 0x0600165D RID: 5725 RVA: 0x00078904 File Offset: 0x00076B04
	private void Reload()
	{
		this.m_IsReloading = true;
		GameManager.Instance.AudioManager.Play("Audio/SFX/Gun/SFX_Ink_Gun_Reload", AudioObjectType.SOUND_EFFECT, 0, false);
		Sequence sequence = DOTween.Sequence();
		sequence.Insert(0f, base.transform.DOLocalMoveY(-0.25f, 0.4f, false));
		sequence.Insert(0f, base.transform.DOLocalMoveZ(-0.25f, 0.4f, false));
		sequence.Insert(0f, base.transform.DOLocalRotate(new Vector3(25f, 0f, 0f), 0.4f, RotateMode.Fast));
		sequence.Insert(0.4f, base.transform.DOLocalMoveY(0f, 0.4f, false));
		sequence.Insert(0f, base.transform.DOLocalMoveZ(0f, 0.4f, false));
		sequence.Insert(0.4f, base.transform.DOLocalRotate(Vector3.zero, 0.4f, RotateMode.Fast));
		sequence.OnComplete(new TweenCallback(this.ReloadOnComplete));
	}

	// Token: 0x0600165E RID: 5726 RVA: 0x00078A22 File Offset: 0x00076C22
	private void ReloadOnComplete()
	{
		this.m_IsReloading = false;
		this.m_ReloadCount = 0;
		this.m_ClipCount = this.m_ClipMax;
	}

	// Token: 0x0600165F RID: 5727 RVA: 0x00078A3E File Offset: 0x00076C3E
	protected override void OnDisposed()
	{
		base.OnDisposed();
	}

	// Token: 0x0400149E RID: 5278
	[Header("Gun Options")]
	[SerializeField]
	private ParticleSystem m_Bullets;

	// Token: 0x0400149F RID: 5279
	[SerializeField]
	private ParticleSystem m_Sparks;

	// Token: 0x040014A0 RID: 5280
	[SerializeField]
	private List<Light> m_Lights;

	// Token: 0x040014A1 RID: 5281
	[SerializeField]
	private float m_FireRate = 0.12f;

	// Token: 0x040014A2 RID: 5282
	[SerializeField]
	private int m_ClipMax = 18;

	// Token: 0x040014A3 RID: 5283
	[SerializeField]
	private int m_ReloadMax = 3;

	// Token: 0x040014A4 RID: 5284
	private float m_FireRateNext;

	// Token: 0x040014A5 RID: 5285
	private int m_ReloadCount;

	// Token: 0x040014A6 RID: 5286
	private int m_ClipCount;

	// Token: 0x040014A7 RID: 5287
	private bool m_IsReloading;
}
