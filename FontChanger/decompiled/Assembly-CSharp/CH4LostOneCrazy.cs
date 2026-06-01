using System;
using DG.Tweening;
using S13Audio;
using TMG.Core;
using UnityEngine;

// Token: 0x020000D3 RID: 211
public class CH4LostOneCrazy : TMGMonoBehaviour
{
	// Token: 0x06000A37 RID: 2615 RVA: 0x00040F38 File Offset: 0x0003F138
	public override void InitOnComplete()
	{
		base.InitOnComplete();
		AnimationEventUtil.AddAnimationEvent(ref this.m_Animator, this.m_WalkClip.name, "Footstep", 0);
		AnimationEventUtil.AddAnimationEvent(ref this.m_Animator, this.m_WalkClip.name, "Footstep", 25);
		this.m_LostOneModel.gameObject.SetActive(false);
		this.m_AudioSwitch = this.m_AudioProxy.GetComponentInChildren<S13Switch>();
	}

	// Token: 0x06000A38 RID: 2616 RVA: 0x00040FA8 File Offset: 0x0003F1A8
	public void Activate()
	{
		this.ResetSequence();
		this.m_LostOneModel.gameObject.SetActive(true);
		this.m_AudioSwitch.Play("open");
		float num = 0f;
		float num2 = 7f;
		this.m_Sequence.InsertCallback(num, new TweenCallback(this.SetWalkAnimation));
		this.m_Sequence.Insert(num, this.m_LostOneModel.DOMove(this.m_InitialWaypoints[0].position, num2, false).SetEase(Ease.Linear));
		num += num2;
		num2 = 1.5f;
		this.m_Sequence.InsertCallback(num - 3f, new TweenCallback(this.PlayAudio));
		this.m_Sequence.Insert(num, this.m_LostOneModel.DOMove(this.m_InitialWaypoints[1].position, num2, false).SetEase(Ease.Linear));
		this.m_Sequence.Insert(num, this.m_LostOneModel.DORotate(this.m_InitialWaypoints[1].eulerAngles, num2, RotateMode.Fast).SetEase(Ease.Linear));
		num += num2;
		this.m_Sequence.InsertCallback(num, new TweenCallback(this.SetIdleAnimation));
		num += 6f;
		num2 = 2f;
		this.m_Sequence.InsertCallback(num, new TweenCallback(this.SetWalkAnimation));
		this.m_Sequence.Insert(num, this.m_LostOneModel.DOMove(this.m_FinalWaypoints[0].position, num2, false).SetEase(Ease.Linear));
		this.m_Sequence.Insert(num, this.m_LostOneModel.DORotate(this.m_FinalWaypoints[0].eulerAngles, num2, RotateMode.Fast).SetEase(Ease.InOutQuad));
		num += num2;
		this.m_Sequence.Insert(num, this.m_LostOneModel.DOMove(this.m_FinalWaypoints[1].position, 11f, false).SetEase(Ease.Linear));
		this.m_Sequence.Insert(num, this.m_LostOneModel.DORotate(this.m_FinalWaypoints[1].eulerAngles, 1f, RotateMode.Fast).SetEase(Ease.InOutQuad));
		this.m_Sequence.InsertCallback(num + 8f, delegate
		{
			this.m_AudioSwitch.Play("close");
		});
		this.m_Sequence.OnComplete(new TweenCallback(this.OnComplete));
	}

	// Token: 0x06000A39 RID: 2617 RVA: 0x000411EC File Offset: 0x0003F3EC
	private void SetIdleAnimation()
	{
		this.m_Animator.SetTrigger("Idle");
	}

	// Token: 0x06000A3A RID: 2618 RVA: 0x000411FE File Offset: 0x0003F3FE
	private void SetWalkAnimation()
	{
		this.m_Animator.SetTrigger("Walk");
	}

	// Token: 0x06000A3B RID: 2619 RVA: 0x00041210 File Offset: 0x0003F410
	private void PlayAudio()
	{
		this.m_AudioSwitch.Play("dialogue");
	}

	// Token: 0x06000A3C RID: 2620 RVA: 0x00041222 File Offset: 0x0003F422
	public void PlayFootsteps()
	{
		this.m_AudioSwitch.Play("footsteps");
	}

	// Token: 0x06000A3D RID: 2621 RVA: 0x00041234 File Offset: 0x0003F434
	private void OnComplete()
	{
		base.Dispose();
	}

	// Token: 0x06000A3E RID: 2622 RVA: 0x0004123C File Offset: 0x0003F43C
	private void ResetSequence()
	{
		this.KillSequence();
		this.m_Sequence = DOTween.Sequence();
	}

	// Token: 0x06000A3F RID: 2623 RVA: 0x0004124F File Offset: 0x0003F44F
	private void KillSequence()
	{
		if (this.m_Sequence != null)
		{
			this.m_Sequence.Kill(false);
			this.m_Sequence = null;
		}
	}

	// Token: 0x06000A40 RID: 2624 RVA: 0x0004126C File Offset: 0x0003F46C
	protected override void OnDisposed()
	{
		this.KillSequence();
		this.m_AudioSwitch = null;
		base.OnDisposed();
	}

	// Token: 0x0400090A RID: 2314
	[SerializeField]
	private GameObject m_AudioProxy;

	// Token: 0x0400090B RID: 2315
	[SerializeField]
	private Transform m_LostOneModel;

	// Token: 0x0400090C RID: 2316
	[SerializeField]
	private Animator m_Animator;

	// Token: 0x0400090D RID: 2317
	[SerializeField]
	private Transform[] m_InitialWaypoints;

	// Token: 0x0400090E RID: 2318
	[SerializeField]
	private Transform[] m_FinalWaypoints;

	// Token: 0x0400090F RID: 2319
	[SerializeField]
	private AnimationClip m_WalkClip;

	// Token: 0x04000910 RID: 2320
	private Sequence m_Sequence;

	// Token: 0x04000911 RID: 2321
	private S13Switch m_AudioSwitch;
}
