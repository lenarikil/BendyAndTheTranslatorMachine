using System;
using System.Collections;
using TMG.Core;
using UnityEngine;

// Token: 0x02000123 RID: 291
public class LoopAudio : TMGMonoBehaviour
{
	// Token: 0x06000DD0 RID: 3536 RVA: 0x00052BB9 File Offset: 0x00050DB9
	public override void OnEnable()
	{
		this.m_IsActive = true;
		base.StartCoroutine(this.DelayAudio());
	}

	// Token: 0x06000DD1 RID: 3537 RVA: 0x00052BCF File Offset: 0x00050DCF
	public override void OnDisable()
	{
		base.StopCoroutine(this.DelayAudio());
		this.m_IsActive = false;
	}

	// Token: 0x06000DD2 RID: 3538 RVA: 0x00052BE4 File Offset: 0x00050DE4
	private IEnumerator DelayAudio()
	{
		while (this.m_IsActive && !base.IsDisposed)
		{
			yield return new WaitForSeconds(this.delay);
			if (this.m_IsActive && !base.IsDisposed)
			{
				GameManager.Instance.AudioManager.PlayAtPosition(this.m_AudioClip, base.transform.position, AudioObjectType.SOUND_EFFECT, 0, false, null);
			}
		}
		yield break;
	}

	// Token: 0x06000DD3 RID: 3539 RVA: 0x00052BF3 File Offset: 0x00050DF3
	protected override void OnDisposed()
	{
		base.StopCoroutine(this.DelayAudio());
		base.OnDisposed();
	}

	// Token: 0x04000BE8 RID: 3048
	[SerializeField]
	private AudioClip m_AudioClip;

	// Token: 0x04000BE9 RID: 3049
	[SerializeField]
	private float delay;

	// Token: 0x04000BEA RID: 3050
	private bool m_IsActive;
}
