using System;
using TMG.Core;
using UnityEngine;

// Token: 0x020000E5 RID: 229
public class CH5ButcherGangSpotter : TMGMonoBehaviour
{
	// Token: 0x06000ADC RID: 2780 RVA: 0x00044568 File Offset: 0x00042768
	public override void InitOnComplete()
	{
		base.InitOnComplete();
		this.m_SpottedClip = GameManager.Instance.GetAudioClip("Audio/MUS/CH5/MUS_ThereYouAre");
		for (int i = 0; i < this.m_ButcherGang.Length; i++)
		{
			this.m_ButcherGang[i].OnSpotted += this.HandleButcherGangOnSpotted;
		}
	}

	// Token: 0x06000ADD RID: 2781 RVA: 0x000445BC File Offset: 0x000427BC
	private void HandleButcherGangOnSpotted(object sender, EventArgs e)
	{
		GameManager.Instance.AudioManager.Play(this.m_SpottedClip, AudioObjectType.SOUND_EFFECT, 0, false);
	}

	// Token: 0x06000ADE RID: 2782 RVA: 0x000445D7 File Offset: 0x000427D7
	protected override void OnDisposed()
	{
		this.m_SpottedClip = null;
		base.OnDisposed();
	}

	// Token: 0x040009A0 RID: 2464
	[SerializeField]
	private ButcherGangAi[] m_ButcherGang;

	// Token: 0x040009A1 RID: 2465
	private AudioClip m_SpottedClip;
}
