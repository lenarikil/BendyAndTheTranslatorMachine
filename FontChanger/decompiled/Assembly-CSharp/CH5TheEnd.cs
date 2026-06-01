using System;
using DG.Tweening;
using S13Audio;
using UnityEngine;

// Token: 0x020000F1 RID: 241
public class CH5TheEnd : BaseController
{
	// Token: 0x06000B8C RID: 2956 RVA: 0x000496D4 File Offset: 0x000478D4
	public override void InitOnComplete()
	{
		base.InitOnComplete();
		AnimationEventUtil.AddAnimationEvent(ref this.m_BendyAnimator, this.m_BendyClip.name, "BlankScreen1", 75);
		AnimationEventUtil.AddAnimationEvent(ref this.m_BendyAnimator, this.m_BendyClip.name, "BlankScreen2", 281);
		AnimationEventUtil.AddAnimationEvent(ref this.m_BendyAnimator, this.m_BendyClip.name, "TheEnd1", 231);
		AnimationEventUtil.AddAnimationEvent(ref this.m_BendyAnimator, this.m_BendyClip.name, "TheEnd2", 315);
		AnimationEventUtil.AddAnimationEvent(ref this.m_BendyAnimator, this.m_BendyClip.name, "TheEndRest", 498);
		AnimationEventUtil.AddAnimationEvent(ref this.m_BendyAnimator, this.m_BendyClip.name, "THE_END", 770);
		this.m_Bendy.SetActive(false);
		this.m_TheEnd1.SetActive(false);
		this.m_TheEnd2.SetActive(false);
		this.m_TheEnd1Blank.SetActive(false);
		this.m_TheEnd2Blank.SetActive(false);
		this.m_TheEndRest.SetActive(false);
		this.m_EndMusic = GameManager.Instance.GetAudioClip("Audio/MUS/CH5/MUS_TheEndOfAllThings");
		this.m_InkDemonMusic = GameManager.Instance.GetAudioClip("Audio/MUS/CH5/MUS_TheInkDemon_Underscore");
	}

	// Token: 0x06000B8D RID: 2957 RVA: 0x00049818 File Offset: 0x00047A18
	public override void Activate()
	{
		this.m_MusicObject = GameManager.Instance.AudioManager.Play(this.m_InkDemonMusic, AudioObjectType.MUSIC, -1, false);
		this.m_ReelStation.OnInteracted += this.HandleReelStationOnInteracted;
		this.m_ReelStation.OnComplete += this.HandleReelStationOnComplete;
		this.m_ReelStation.Activate();
	}

	// Token: 0x06000B8E RID: 2958 RVA: 0x0004987C File Offset: 0x00047A7C
	private void HandleReelStationOnInteracted(object sender, EventArgs e)
	{
		this.m_ReelStation.OnInteracted -= this.HandleReelStationOnInteracted;
		GameManager.Instance.Player.SetLock(true, false);
		if (this.m_MusicObject)
		{
			this.m_MusicObject.AudioSource.DOFade(0f, 3f).OnComplete(delegate
			{
				if (this.m_MusicObject)
				{
					this.m_MusicObject.Clear();
					this.m_MusicObject = null;
				}
			});
		}
	}

	// Token: 0x06000B8F RID: 2959 RVA: 0x000498EC File Offset: 0x00047AEC
	private void HandleReelStationOnComplete(object sender, EventArgs e)
	{
		this.m_ReelStation.OnComplete -= this.HandleReelStationOnComplete;
		GameManager.Instance.HideCrosshair();
		this.m_Cartoons.SetActive(false);
		Transform freeRoamCamera = GameManager.Instance.GameCamera.InitializeFreeRoamCam();
		this.m_Bendy.SetActive(true);
		DOTween.Sequence().InsertCallback(0.1f, delegate
		{
			freeRoamCamera.SetParent(this.m_CameraLook);
			freeRoamCamera.DOLocalMove(Vector3.zero, 0.75f, false).SetEase(Ease.InOutQuad);
			freeRoamCamera.DOLocalRotate(new Vector3(0f, 90f, 90f), 2f, RotateMode.Fast).SetEase(Ease.InOutQuad);
		});
		GameManager.Instance.AudioManager.Play(this.m_EndMusic, AudioObjectType.MUSIC, 0, false);
		S13AudioManager.Instance.PlayAudio("sfx_beast_death_anim");
	}

	// Token: 0x06000B90 RID: 2960 RVA: 0x00049998 File Offset: 0x00047B98
	public void BlankScreen1()
	{
		this.m_TheEnd1Blank.SetActive(true);
	}

	// Token: 0x06000B91 RID: 2961 RVA: 0x000499A6 File Offset: 0x00047BA6
	public void BlankScreen2()
	{
		this.m_TheEnd2Blank.SetActive(true);
	}

	// Token: 0x06000B92 RID: 2962 RVA: 0x000499B4 File Offset: 0x00047BB4
	public void TheEnd1()
	{
		this.m_TheEnd1Blank.SetActive(false);
		this.m_TheEnd1.SetActive(true);
	}

	// Token: 0x06000B93 RID: 2963 RVA: 0x000499CE File Offset: 0x00047BCE
	public void TheEnd2()
	{
		this.m_TheEnd2Blank.SetActive(false);
		this.m_TheEnd2.SetActive(true);
	}

	// Token: 0x06000B94 RID: 2964 RVA: 0x000499E8 File Offset: 0x00047BE8
	public void TheEndRest()
	{
		GameManager.Instance.GameCamera.VisionEffect.BeginEffect(false);
		this.m_TheEndRest.SetActive(true);
		this.m_EndLight.DOIntensity(10f, 20f).SetDelay(2f);
	}

	// Token: 0x06000B95 RID: 2965 RVA: 0x00049A38 File Offset: 0x00047C38
	public void THE_END()
	{
		this.m_BendyParticles.Stop();
		Sequence sequence = DOTween.Sequence();
		float num = 0f;
		sequence.Insert(num, this.m_BendyBody.materials[0].DOFloat(1f, "_Dissolve", 4f).SetEase(Ease.Linear));
		sequence.InsertCallback(1f, delegate
		{
			GameManager.Instance.ShowWhiteScreenBlocker(4f, 0f, null);
		});
		sequence.InsertCallback(3f, delegate
		{
			this.m_BendyParticles.gameObject.SetActive(false);
		});
		sequence.InsertCallback(4f, delegate
		{
			GameManager.Instance.GameCamera.VisionEffect.EndEffect(false);
		});
		sequence.InsertCallback(4.1f, new TweenCallback(base.SendOnComplete));
	}

	// Token: 0x06000B96 RID: 2966 RVA: 0x00049B0F File Offset: 0x00047D0F
	protected override void OnDisposed()
	{
		base.OnDisposed();
	}

	// Token: 0x04000A4D RID: 2637
	private const string MELT_PERCENTAGE = "_MeltPercentage";

	// Token: 0x04000A4E RID: 2638
	private const string DISSOLVE = "_Dissolve";

	// Token: 0x04000A4F RID: 2639
	[Header("The End")]
	[SerializeField]
	private CH5ReelStation m_ReelStation;

	// Token: 0x04000A50 RID: 2640
	[SerializeField]
	private Transform m_CameraLook;

	// Token: 0x04000A51 RID: 2641
	[SerializeField]
	private GameObject m_Cartoons;

	// Token: 0x04000A52 RID: 2642
	[SerializeField]
	private GameObject m_TheEnd1Blank;

	// Token: 0x04000A53 RID: 2643
	[SerializeField]
	private GameObject m_TheEnd1;

	// Token: 0x04000A54 RID: 2644
	[SerializeField]
	private GameObject m_TheEnd2Blank;

	// Token: 0x04000A55 RID: 2645
	[SerializeField]
	private GameObject m_TheEnd2;

	// Token: 0x04000A56 RID: 2646
	[SerializeField]
	private GameObject m_TheEndRest;

	// Token: 0x04000A57 RID: 2647
	[SerializeField]
	private Light m_EndLight;

	// Token: 0x04000A58 RID: 2648
	[Header("Bendy")]
	[SerializeField]
	private GameObject m_Bendy;

	// Token: 0x04000A59 RID: 2649
	[SerializeField]
	private Animator m_BendyAnimator;

	// Token: 0x04000A5A RID: 2650
	[SerializeField]
	private AnimationClip m_BendyClip;

	// Token: 0x04000A5B RID: 2651
	[SerializeField]
	private ParticleSystem m_BendyParticles;

	// Token: 0x04000A5C RID: 2652
	[SerializeField]
	private Renderer m_BendyBody;

	// Token: 0x04000A5D RID: 2653
	private AudioClip m_EndMusic;

	// Token: 0x04000A5E RID: 2654
	private AudioClip m_InkDemonMusic;

	// Token: 0x04000A5F RID: 2655
	private AudioObject m_MusicObject;
}
