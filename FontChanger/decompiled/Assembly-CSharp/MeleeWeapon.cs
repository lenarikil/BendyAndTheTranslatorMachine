using System;
using System.Collections.Generic;
using DG.Tweening;
using UnityEngine;

// Token: 0x02000216 RID: 534
public class MeleeWeapon : BaseWeapon
{
	// Token: 0x06001662 RID: 5730 RVA: 0x00078AB6 File Offset: 0x00076CB6
	protected override void OnInteracted()
	{
	}

	// Token: 0x06001663 RID: 5731 RVA: 0x00078AB8 File Offset: 0x00076CB8
	protected override void OnEquip()
	{
		base.SendOnEquipped();
	}

	// Token: 0x06001664 RID: 5732 RVA: 0x00078AC0 File Offset: 0x00076CC0
	public override void OnAttack()
	{
		this.DOAttack().OnComplete(new TweenCallback(this.HandleSwingComplete));
	}

	// Token: 0x06001665 RID: 5733 RVA: 0x00078ADC File Offset: 0x00076CDC
	private Sequence DOAttack()
	{
		base.ResetAttackSequence();
		this.GetAnimationIndex();
		GameManager.Instance.Player.WeaponParent.GetComponentInParent<Animator>().Play(this.m_AnimationClips[this.m_AnimationIndex].name);
		this.m_AttackSequence.InsertCallback(0f, new TweenCallback(this.HandleSwingBegin));
		this.m_AttackSequence.InsertCallback(this.m_AttackTimecode, new TweenCallback(this.HandleSwingHit));
		this.m_AttackSequence.InsertCallback((this.m_AnimationClips[this.m_AnimationIndex].length + this.m_Padding) / 30f, new TweenCallback(this.HandleSwingEnd));
		return this.m_AttackSequence;
	}

	// Token: 0x06001666 RID: 5734 RVA: 0x00078BA4 File Offset: 0x00076DA4
	private void GetAnimationIndex()
	{
		this.m_AnimationIndex = Random.Range(0, 2);
		if (this.m_AnimationIndex == this.m_PreviousAnimationIndex)
		{
			this.m_AnimationCount++;
			if (this.m_AnimationCount > 1)
			{
				this.m_AnimationCount = 0;
				if (this.m_AnimationIndex == 0)
				{
					this.m_AnimationIndex = 1;
				}
				else
				{
					this.m_AnimationIndex = 0;
				}
			}
		}
		else
		{
			this.m_AnimationCount = 0;
		}
		this.m_PreviousAnimationIndex = this.m_AnimationIndex;
	}

	// Token: 0x06001667 RID: 5735 RVA: 0x00078C17 File Offset: 0x00076E17
	protected override void OnDisposed()
	{
		base.OnDisposed();
	}

	// Token: 0x040014A8 RID: 5288
	[Header("Weapon Animations")]
	[SerializeField]
	private List<MeleeWeapon.WeaponAnimation> m_WeaponAnimations;

	// Token: 0x040014A9 RID: 5289
	[Header("New Swing Properties")]
	[SerializeField]
	private float m_AttackTimecode;

	// Token: 0x040014AA RID: 5290
	[SerializeField]
	private List<AnimationClip> m_AnimationClips;

	// Token: 0x040014AB RID: 5291
	[SerializeField]
	private float m_Padding = 16f;

	// Token: 0x040014AC RID: 5292
	private int m_PreviousAnimationIndex;

	// Token: 0x040014AD RID: 5293
	private int m_AnimationIndex;

	// Token: 0x040014AE RID: 5294
	private int m_AnimationCount;

	// Token: 0x020005AF RID: 1455
	[Serializable]
	public class WeaponAnimation
	{
		// Token: 0x040022A3 RID: 8867
		public Vector3 StartRotation;

		// Token: 0x040022A4 RID: 8868
		public Vector3 EndRotation;

		// Token: 0x040022A5 RID: 8869
		public Vector3 StartPosition;

		// Token: 0x040022A6 RID: 8870
		public Vector3 EndPosition;
	}
}
