using System;
using Ai;
using UnityEngine;

// Token: 0x02000134 RID: 308
public class LostOneFightAi : BaseAiController
{
	// Token: 0x06000F26 RID: 3878 RVA: 0x000599F0 File Offset: 0x00057BF0
	public override void InitOnComplete()
	{
		base.InitOnComplete();
		this.RandomWeapon = Random.Range(0, this.WeaponMeshes.Length);
		for (int i = 0; i < this.WeaponMeshes.Length; i++)
		{
			this.WeaponMeshes[i].SetActive(this.RandomWeapon == i);
		}
		this.m_InkDeathEffect[0].InkExplosion.ExplodeOnly();
	}

	// Token: 0x06000F27 RID: 3879 RVA: 0x00059A56 File Offset: 0x00057C56
	protected override void T_EnterRetreat()
	{
		base.T_EnterRetreat();
		base.SetThought(AiThought.Idle);
		base.SetTarget(null);
	}

	// Token: 0x06000F28 RID: 3880 RVA: 0x00059A6C File Offset: 0x00057C6C
	protected override void T_EnterDie()
	{
		if (this.WeaponMeshes != null && this.WeaponMeshes.Length != 0)
		{
			this.WeaponMeshes[this.RandomWeapon].SetActive(false);
		}
		base.SetTarget(null);
		base.tag = "Dead";
		base.SetMoveDirection(Vector3.zero);
		this.m_CharacterController.enabled = false;
		CapsuleCollider component = base.GetComponent<CapsuleCollider>();
		if (component)
		{
			component.enabled = false;
		}
		base.SetAnimationTrigger("Dead");
		if (this.m_InkDeathEffect != null && this.m_InkDeathEffect.Count > 0)
		{
			BaseAiController.InkDeathEffect inkDeathEffect = this.m_InkDeathEffect[0];
			if (inkDeathEffect.InkExplosion)
			{
				inkDeathEffect.InkExplosion.OnExplode += this.HandleDeathOnComplete;
			}
			for (int i = 0; i < this.m_InkDeathEffect.Count; i++)
			{
				BaseAiController.InkDeathEffect inkDeathEffect2 = this.m_InkDeathEffect[i];
				if (inkDeathEffect2.InkExplosion)
				{
					inkDeathEffect2.InkExplosion.Activate(inkDeathEffect2.Renderer, 0f, 0.3f);
				}
			}
		}
		base.SendOnDeath();
	}

	// Token: 0x06000F29 RID: 3881 RVA: 0x00059B83 File Offset: 0x00057D83
	protected override void OnDisposed()
	{
		base.OnDisposed();
	}

	// Token: 0x04000CF4 RID: 3316
	[Header("Lost One Options")]
	[SerializeField]
	private GameObject[] WeaponMeshes;

	// Token: 0x04000CF5 RID: 3317
	private int RandomWeapon;
}
