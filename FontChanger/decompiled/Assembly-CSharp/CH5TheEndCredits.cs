using System;
using TMG.Core;
using UnityEngine;
using UnityEngine.Video;

// Token: 0x0200010C RID: 268
public class CH5TheEndCredits : TMGMonoBehaviour
{
	// Token: 0x1400005B RID: 91
	// (add) Token: 0x06000CF0 RID: 3312 RVA: 0x0005088C File Offset: 0x0004EA8C
	// (remove) Token: 0x06000CF1 RID: 3313 RVA: 0x000508C4 File Offset: 0x0004EAC4
	public event EventHandler OnComplete;

	// Token: 0x06000CF2 RID: 3314 RVA: 0x000508F9 File Offset: 0x0004EAF9
	public override void InitOnComplete()
	{
		base.InitOnComplete();
		GameManager.Instance.LockPause();
		this.m_VideoPlayer.loopPointReached += this.HandleVideoPlayerOnComplete;
	}

	// Token: 0x06000CF3 RID: 3315 RVA: 0x00050922 File Offset: 0x0004EB22
	private void HandleVideoPlayerOnComplete(VideoPlayer source)
	{
		this.m_VideoPlayer.loopPointReached -= this.HandleVideoPlayerOnComplete;
		GameManager.Instance.ShowScreenBlocker(0.5f, 0f, null);
		this.OnComplete.Send(this);
		base.Dispose();
	}

	// Token: 0x06000CF4 RID: 3316 RVA: 0x00050962 File Offset: 0x0004EB62
	protected override void OnDisposed()
	{
		base.OnDisposed();
	}

	// Token: 0x04000B62 RID: 2914
	[SerializeField]
	private VideoPlayer m_VideoPlayer;
}
