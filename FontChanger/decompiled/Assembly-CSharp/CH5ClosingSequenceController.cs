using System;
using DG.Tweening;

// Token: 0x020000E7 RID: 231
public class CH5ClosingSequenceController : BaseController
{
	// Token: 0x06000AE7 RID: 2791 RVA: 0x00044706 File Offset: 0x00042906
	public override void Activate()
	{
		this.DOSequence().OnComplete(new TweenCallback(base.SendOnComplete));
	}

	// Token: 0x06000AE8 RID: 2792 RVA: 0x00044720 File Offset: 0x00042920
	private Sequence DOSequence()
	{
		this.ResetSequence();
		this.m_Sequence.Insert(0f, DOTweenUtil.DOAudioListenerVolume(0f, 2f, null));
		return this.m_Sequence;
	}

	// Token: 0x06000AE9 RID: 2793 RVA: 0x0004474F File Offset: 0x0004294F
	private void ResetSequence()
	{
		this.KillSequence();
		this.m_Sequence = DOTween.Sequence();
	}

	// Token: 0x06000AEA RID: 2794 RVA: 0x00044762 File Offset: 0x00042962
	private void KillSequence()
	{
		if (this.m_Sequence != null)
		{
			this.m_Sequence.Kill(false);
			this.m_Sequence = null;
		}
	}

	// Token: 0x06000AEB RID: 2795 RVA: 0x0004477F File Offset: 0x0004297F
	protected override void OnDisposed()
	{
		this.KillSequence();
		base.OnDisposed();
	}

	// Token: 0x040009A4 RID: 2468
	private Sequence m_Sequence;
}
