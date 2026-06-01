using System;
using TMG.Core;
using UnityEngine;
using UnityEngine.Video;

// Token: 0x020000AF RID: 175
public class CH3Television : TMGMonoBehaviour
{
	// Token: 0x0600081E RID: 2078 RVA: 0x00033ACB File Offset: 0x00031CCB
	public override void Init()
	{
		base.Init();
		this.TurnOff();
		this.m_VideoClip.Prepare();
		this.m_VideoClip.frame = 1L;
	}

	// Token: 0x0600081F RID: 2079 RVA: 0x00033AF1 File Offset: 0x00031CF1
	public void Play()
	{
		this.m_VideoClip.started += this.HandleVideoClipStarted;
		this.m_VideoClip.loopPointReached += this.HandleVideoClipLoopPointReached;
		this.m_VideoClip.Play();
	}

	// Token: 0x06000820 RID: 2080 RVA: 0x00033B2C File Offset: 0x00031D2C
	public void Stop()
	{
		this.m_VideoClip.started -= this.HandleVideoClipStarted;
		this.m_VideoClip.loopPointReached -= this.HandleVideoClipLoopPointReached;
		this.TurnOff();
		this.m_VideoClip.Pause();
		this.m_VideoClip.frame = 1L;
	}

	// Token: 0x06000821 RID: 2081 RVA: 0x00033B85 File Offset: 0x00031D85
	private void TurnOn()
	{
		this.m_Light.enabled = true;
		this.m_Screen.SetActive(true);
	}

	// Token: 0x06000822 RID: 2082 RVA: 0x00033B9F File Offset: 0x00031D9F
	private void TurnOff()
	{
		this.m_Light.enabled = false;
		this.m_Screen.SetActive(false);
	}

	// Token: 0x06000823 RID: 2083 RVA: 0x00033BB9 File Offset: 0x00031DB9
	private void HandleVideoClipStarted(VideoPlayer source)
	{
		this.m_VideoClip.started -= this.HandleVideoClipStarted;
		this.TurnOn();
	}

	// Token: 0x06000824 RID: 2084 RVA: 0x00033BD8 File Offset: 0x00031DD8
	private void HandleVideoClipLoopPointReached(VideoPlayer source)
	{
		this.m_VideoClip.loopPointReached -= this.HandleVideoClipLoopPointReached;
		if (this.m_IsLooping)
		{
			this.m_VideoClip.loopPointReached += this.HandleVideoClipLoopPointReached;
			this.m_VideoClip.frame = 1L;
			this.m_VideoClip.Play();
			return;
		}
		this.TurnOff();
	}

	// Token: 0x06000825 RID: 2085 RVA: 0x00033C3A File Offset: 0x00031E3A
	public override void OnDisable()
	{
		this.m_VideoClip.started -= this.HandleVideoClipStarted;
		this.m_VideoClip.loopPointReached -= this.HandleVideoClipLoopPointReached;
		base.OnDisable();
	}

	// Token: 0x04000729 RID: 1833
	[Header("TV Screen")]
	[SerializeField]
	private GameObject m_Screen;

	// Token: 0x0400072A RID: 1834
	[SerializeField]
	private VideoPlayer m_VideoClip;

	// Token: 0x0400072B RID: 1835
	[SerializeField]
	private Light m_Light;

	// Token: 0x0400072C RID: 1836
	[SerializeField]
	private bool m_IsLooping = true;
}
