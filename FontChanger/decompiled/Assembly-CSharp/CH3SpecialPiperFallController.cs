using System;
using TMG.Core;
using UnityEngine;

// Token: 0x0200008F RID: 143
public class CH3SpecialPiperFallController : TMGMonoBehaviour
{
	// Token: 0x06000679 RID: 1657 RVA: 0x0002A118 File Offset: 0x00028318
	public override void InitOnComplete()
	{
		base.InitOnComplete();
		this.m_PiperFall = GameManager.Instance.GetAudioClip("Audio/SFX/CH3/SFX_CH3_piperfalloutofposter");
		this.Activate();
	}

	// Token: 0x0600067A RID: 1658 RVA: 0x0002A13C File Offset: 0x0002833C
	public void Activate()
	{
		AnimationClip animationClip = null;
		for (int i = 0; i < this.m_AnimationController.runtimeAnimatorController.animationClips.Length; i++)
		{
			if (this.m_AnimationController.runtimeAnimatorController.animationClips[i].name.Contains("jumpscare"))
			{
				animationClip = this.m_AnimationController.runtimeAnimatorController.animationClips[i];
			}
		}
		if (animationClip != null)
		{
			animationClip.AddEvent(this.AddEvent("Fall", 2.8333333f));
		}
	}

	// Token: 0x0600067B RID: 1659 RVA: 0x0002A1BD File Offset: 0x000283BD
	public void Fall()
	{
		GameManager.Instance.AudioManager.Play(this.m_PiperFall, AudioObjectType.SOUND_EFFECT, 0, false);
	}

	// Token: 0x0600067C RID: 1660 RVA: 0x0002A1D8 File Offset: 0x000283D8
	private AnimationEvent AddEvent(string functionName, float time)
	{
		return new AnimationEvent
		{
			functionName = functionName,
			time = time,
			objectReferenceParameter = this
		};
	}

	// Token: 0x0600067D RID: 1661 RVA: 0x0002A1F4 File Offset: 0x000283F4
	protected override void OnDisposed()
	{
		this.m_PiperFall = null;
		base.OnDisposed();
	}

	// Token: 0x040005F4 RID: 1524
	[SerializeField]
	private Animator m_AnimationController;

	// Token: 0x040005F5 RID: 1525
	private AudioClip m_PiperFall;
}
