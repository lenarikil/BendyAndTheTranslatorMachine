using System;
using System.Collections.Generic;
using DG.Tweening;
using S13Audio;
using TMG.Core;
using UnityEngine;

// Token: 0x02000154 RID: 340
public class InkMachineLoopController : TMGMonoBehaviour
{
	// Token: 0x06001073 RID: 4211 RVA: 0x0005E188 File Offset: 0x0005C388
	public override void InitOnComplete()
	{
		base.InitOnComplete();
		if (this.m_Chains.Count > 0)
		{
			this.m_LowestChain = this.m_Chains[0];
		}
		if (this.m_SideChains.Count > 0)
		{
			this.m_HighestChain = this.m_SideChains[0];
		}
	}

	// Token: 0x06001074 RID: 4212 RVA: 0x0005E1DC File Offset: 0x0005C3DC
	public void Activate()
	{
		this.ResetSequence();
		S13AudioManager.Instance.InvokeEvent("evt_ink_machine_passby_start", 0f);
		for (int i = 0; i < this.m_Chains.Count; i++)
		{
			Transform transform = this.m_Chains[i];
			Vector3 vector = transform.localPosition - new Vector3(0f, 75f, 0f);
			this.m_Sequence.Insert(0f, transform.DOLocalMove(vector, this.m_MoveSpeed, false).SetEase(Ease.Linear));
		}
		for (int j = 0; j < this.m_SideChains.Count; j++)
		{
			Transform transform2 = this.m_SideChains[j];
			Vector3 vector2 = transform2.localPosition + new Vector3(0f, 75f, 0f);
			this.m_Sequence.Insert(0f, transform2.DOLocalMove(vector2, this.m_MoveSpeed, false).SetEase(Ease.Linear));
		}
		Vector3 vector3 = this.m_InkMachine.localPosition - new Vector3(0f, 75f, 0f);
		this.m_InkMachine.DOLocalMove(vector3, this.m_MoveSpeed, false).SetEase(Ease.Linear).OnComplete(delegate
		{
			this.m_InkMachine.DOKill(false);
			this.m_InkMachine.gameObject.SetActive(false);
		});
		this.m_Sequence.OnComplete(new TweenCallback(this.InitialTweenOnComplete));
	}

	// Token: 0x06001075 RID: 4213 RVA: 0x0005E348 File Offset: 0x0005C548
	private void InitialTweenOnComplete()
	{
		this.m_TopPosition = this.m_Chains[this.m_Chains.Count - 1].localPosition;
		this.m_BottomPosition = this.m_SideChains[0].localPosition;
		this.RunChainSequence();
	}

	// Token: 0x06001076 RID: 4214 RVA: 0x0005E395 File Offset: 0x0005C595
	private void RunChainSequence()
	{
		this.DOChains().OnComplete(new TweenCallback(this.RunChainSequence));
	}

	// Token: 0x06001077 RID: 4215 RVA: 0x0005E3B0 File Offset: 0x0005C5B0
	private Sequence DOChains()
	{
		this.ResetSequence();
		int num = this.m_SideChains.Count - 1;
		this.m_HighestChain = this.m_SideChains[num];
		this.m_SideChains.RemoveAt(num);
		this.m_SideChains.Insert(0, this.m_HighestChain);
		this.m_LowestChain = this.m_Chains[0];
		this.m_Chains.RemoveAt(0);
		this.m_Chains.Add(this.m_LowestChain);
		for (int i = 0; i < this.m_Chains.Count; i++)
		{
			Transform transform = this.m_Chains[i];
			Vector3 vector = transform.localPosition - new Vector3(0f, 75f, 0f);
			this.m_Sequence.Insert(0f, transform.DOLocalMove(vector, this.m_MoveSpeed, false).SetEase(Ease.Linear));
		}
		for (int j = 0; j < this.m_SideChains.Count; j++)
		{
			Transform transform2 = this.m_SideChains[j];
			Vector3 vector2 = transform2.localPosition + new Vector3(0f, 75f, 0f);
			this.m_Sequence.Insert(0f, transform2.DOLocalMove(vector2, this.m_MoveSpeed, false).SetEase(Ease.Linear));
		}
		this.m_Sequence.InsertCallback(this.m_MoveSpeed, delegate
		{
			this.m_LowestChain.localPosition = this.m_TopPosition;
			this.m_HighestChain.localPosition = this.m_BottomPosition;
		});
		return this.m_Sequence;
	}

	// Token: 0x06001078 RID: 4216 RVA: 0x0005E52E File Offset: 0x0005C72E
	private void KillSequence()
	{
		if (this.m_Sequence != null)
		{
			this.m_Sequence.Kill(false);
			this.m_Sequence = null;
		}
	}

	// Token: 0x06001079 RID: 4217 RVA: 0x0005E54B File Offset: 0x0005C74B
	private void ResetSequence()
	{
		this.KillSequence();
		this.m_Sequence = DOTween.Sequence();
	}

	// Token: 0x0600107A RID: 4218 RVA: 0x0005E55E File Offset: 0x0005C75E
	protected override void OnDisposed()
	{
		this.KillSequence();
		base.OnDisposed();
	}

	// Token: 0x04000DC3 RID: 3523
	private const float CHAIN_HEIGHT = 75f;

	// Token: 0x04000DC4 RID: 3524
	[SerializeField]
	private Transform m_InkMachine;

	// Token: 0x04000DC5 RID: 3525
	[SerializeField]
	private List<Transform> m_Chains;

	// Token: 0x04000DC6 RID: 3526
	[SerializeField]
	private List<Transform> m_SideChains;

	// Token: 0x04000DC7 RID: 3527
	private Vector3 m_TopPosition;

	// Token: 0x04000DC8 RID: 3528
	private Vector3 m_BottomPosition;

	// Token: 0x04000DC9 RID: 3529
	private Sequence m_Sequence;

	// Token: 0x04000DCA RID: 3530
	private Transform m_LowestChain;

	// Token: 0x04000DCB RID: 3531
	private Transform m_HighestChain;

	// Token: 0x04000DCC RID: 3532
	private float m_MoveSpeed = 10f;
}
