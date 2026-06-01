using System;
using TMG.Core;
using UnityEngine;

// Token: 0x02000131 RID: 305
public class BruteBorisAnimationEvents : TMGMonoBehaviour
{
	// Token: 0x06000EFE RID: 3838 RVA: 0x000592D4 File Offset: 0x000574D4
	public override void InitOnComplete()
	{
		base.InitOnComplete();
		this.m_MusicBadDog = GameManager.Instance.GetAudioClip("Audio/MUS/CH4/MUS_BadDog");
		this.m_HenryDialogue = GameManager.Instance.GetAudioClip("Audio/DIA/CH4/Henry/DIA_CH4_HENRY_08");
	}

	// Token: 0x06000EFF RID: 3839 RVA: 0x00059306 File Offset: 0x00057506
	public void Attack1()
	{
		this.m_Controller.ApplyAttack(0);
	}

	// Token: 0x06000F00 RID: 3840 RVA: 0x00059314 File Offset: 0x00057514
	public void Attack2()
	{
		this.m_Controller.ApplyAttack(1);
	}

	// Token: 0x06000F01 RID: 3841 RVA: 0x00059322 File Offset: 0x00057522
	public void DoAttack()
	{
		this.m_Controller.AttackTarget(Vector3.zero, 4f, false);
	}

	// Token: 0x06000F02 RID: 3842 RVA: 0x0005933A File Offset: 0x0005753A
	public void DoJump()
	{
		this.m_Controller.DoJump();
	}

	// Token: 0x06000F03 RID: 3843 RVA: 0x00059347 File Offset: 0x00057547
	public void Stomp()
	{
		this.m_Controller.ApplyStomp();
	}

	// Token: 0x06000F04 RID: 3844 RVA: 0x00059354 File Offset: 0x00057554
	public void DoSmash()
	{
		this.m_Controller.DoSmash();
	}

	// Token: 0x06000F05 RID: 3845 RVA: 0x00059361 File Offset: 0x00057561
	public void ShakeCamera()
	{
		this.m_Controller.ApplyShake(0.5f);
	}

	// Token: 0x06000F06 RID: 3846 RVA: 0x00059373 File Offset: 0x00057573
	public void RevealGrabCart()
	{
		GameManager.Instance.AudioManager.Play(this.m_MusicBadDog, AudioObjectType.MUSIC, 0, false);
		this.m_Controller.ApplyShake(1.5f);
	}

	// Token: 0x06000F07 RID: 3847 RVA: 0x0005939E File Offset: 0x0005759E
	public void PickupCart()
	{
		this.m_Controller.PickupCart();
	}

	// Token: 0x06000F08 RID: 3848 RVA: 0x000593AB File Offset: 0x000575AB
	public void ThrowCart()
	{
		this.m_Controller.ThrowCart();
	}

	// Token: 0x06000F09 RID: 3849 RVA: 0x000593B8 File Offset: 0x000575B8
	public void PlaySmashAudio()
	{
		this.m_Controller.PlaySmashAudio();
	}

	// Token: 0x06000F0A RID: 3850 RVA: 0x000593C5 File Offset: 0x000575C5
	public void Reveal()
	{
		this.m_Controller.Reveal();
	}

	// Token: 0x06000F0B RID: 3851 RVA: 0x000593D2 File Offset: 0x000575D2
	public void HenryDialogue()
	{
		GameManager.Instance.ShowDialogue(DialogueDataVO.Create(this.m_HenryDialogue, SubtitleConstants.DIA_CH4_HENRY_08, false));
	}

	// Token: 0x06000F0C RID: 3852 RVA: 0x000593F0 File Offset: 0x000575F0
	public void ParentCart()
	{
		this.m_Controller.SetCartParent(false);
	}

	// Token: 0x06000F0D RID: 3853 RVA: 0x000593FE File Offset: 0x000575FE
	public void UnlockPlayer()
	{
		this.m_Controller.UnlockPlayer();
	}

	// Token: 0x06000F0E RID: 3854 RVA: 0x0005940B File Offset: 0x0005760B
	protected override void OnDisposed()
	{
		base.OnDisposed();
	}

	// Token: 0x04000CE2 RID: 3298
	[SerializeField]
	private BruteBorisAi m_Controller;

	// Token: 0x04000CE3 RID: 3299
	private AudioClip m_MusicBadDog;

	// Token: 0x04000CE4 RID: 3300
	private AudioClip m_HenryDialogue;
}
