using System;
using DG.Tweening;
using UnityEngine;

// Token: 0x02000224 RID: 548
public class TestScene_InkMachineShore : MonoBehaviour
{
	// Token: 0x060016BD RID: 5821 RVA: 0x0007A19C File Offset: 0x0007839C
	public void Start()
	{
		this.m_AliceClip = GameManager.Instance.GetAudioClips("Audio/DIA/CH5/AliceA/GiantInkMachine");
		DOTween.Sequence().InsertCallback(2f, new TweenCallback(this.Go));
	}

	// Token: 0x060016BE RID: 5822 RVA: 0x0007A1D0 File Offset: 0x000783D0
	private void Go()
	{
		this.m_Animator.SetTrigger("Go");
		for (int i = 0; i < this.m_AliceClip.Length; i++)
		{
			GameManager.Instance.ShowDialogue(DialogueDataVO.Create(this.m_AliceClip[i], SubtitleConstants.DIA_CH5_ALISONA_GIANT_INK_MACHINE[i], true));
		}
	}

	// Token: 0x040014EF RID: 5359
	[SerializeField]
	private Animator m_Animator;

	// Token: 0x040014F0 RID: 5360
	private AudioClip[] m_AliceClip;
}
