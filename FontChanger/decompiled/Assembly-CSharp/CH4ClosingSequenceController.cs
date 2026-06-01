using System;
using DG.Tweening;
using S13Audio;
using UnityEngine;

// Token: 0x020000CF RID: 207
public class CH4ClosingSequenceController : BaseController
{
	// Token: 0x06000A03 RID: 2563 RVA: 0x0004025C File Offset: 0x0003E45C
	public override void InitOnComplete()
	{
		base.InitOnComplete();
		this.m_BorisMusicClip = GameManager.Instance.GetAudioClip("Audio/MUS/CH4/MUS_OldEndings");
		this.m_EndingMusicClip = GameManager.Instance.GetAudioClip("Audio/MUS/CH4/MUS_NewBeginnings");
		this.m_AliceDeathClip = GameManager.Instance.GetAudioClip("Audio/DIA/CH4/Alice/DIA_CH4_ALICE_DEATH");
		AnimationEventUtil.AddAnimationEvent(ref this.m_AliceAnimator, this.m_AliceAnimationClip.name, "AliceHit", 55);
		AnimationEventUtil.AddAnimationEvent(ref this.m_AliceAnimator, this.m_AliceAnimationClip.name, "LookAtAlice", 190);
		AnimationEventUtil.AddAnimationEvent(ref this.m_AliceAnimator, this.m_AliceAnimationClip.name, "AliceFall", 230);
		AnimationEventUtil.AddAnimationEvent(ref this.m_TomAnimator, this.m_TomAnimationClip.name, "TomTap", 45);
		AnimationEventUtil.AddAnimationEvent(ref this.m_TomAnimator, this.m_TomAnimationClip.name, "TomTap", 60);
		this.m_InkSplat.SetActive(false);
		this.m_Tom.SetActive(false);
		this.m_Allison.SetActive(false);
		this.m_Alice.SetActive(false);
		this.m_AudioSwitch = this.m_AliceAudioProxy.GetComponentInChildren<S13Switch>();
		this.m_TomAudioComplex = this.m_TomAudioProxy.GetComponentInChildren<S13ObjectComplex>();
	}

	// Token: 0x06000A04 RID: 2564 RVA: 0x00040398 File Offset: 0x0003E598
	public override void Activate()
	{
		GameManager.Instance.AudioManager.Play(this.m_BorisMusicClip, AudioObjectType.MUSIC, 0, false).OnComplete += this.HandleBorisMusicOnComplete;
		this.m_FreeRoamCamera = GameManager.Instance.GameCamera.InitializeFreeRoamCam();
		GameManager.Instance.LockPause();
		GameManager.Instance.HideCrosshair();
		GameManager.Instance.Player.SetCameraSway(true);
		this.m_FreeRoamCamera.DOMove(this.m_BorisLookLocation.position, 12f, false).SetEase(Ease.InOutQuad);
		this.m_FreeRoamCamera.DORotate(this.m_BorisLookLocation.eulerAngles, 12f, RotateMode.Fast).SetEase(Ease.InOutQuad);
		Sequence sequence = DOTween.Sequence();
		float num = 2f;
		float num2 = 11f;
		sequence.InsertCallback(num, delegate
		{
			S13AudioManager.Instance.InvokeEvent("evt_boris_death_melt", 0f);
		});
		sequence.Insert(num, this.m_BorisBody.materials[0].DOFloat(1f, "_MeltPercentage", num2).SetEase(Ease.Linear));
		sequence.Insert(num, this.m_BorisBody.materials[1].DOFloat(1f, "_MeltPercentage", num2).SetEase(Ease.Linear));
		num += num2;
		sequence.Insert(num, this.m_BorisBody.materials[0].DOFloat(1f, "_Dissolve", 4f).SetEase(Ease.Linear));
		sequence.Insert(num, this.m_BorisBody.materials[1].DOFloat(1f, "_Dissolve", 4f).SetEase(Ease.Linear));
	}

	// Token: 0x06000A05 RID: 2565 RVA: 0x0004053C File Offset: 0x0003E73C
	private void HandleBorisMusicOnComplete(object sender, EventArgs e)
	{
		(sender as AudioObject).OnComplete -= this.HandleBorisMusicOnComplete;
		GameManager.Instance.AudioManager.Play(this.m_AliceDeathClip, AudioObjectType.DIALOGUE, 0, false);
		GameManager.Instance.AudioManager.Play(this.m_EndingMusicClip, AudioObjectType.MUSIC, 0, false).OnComplete += this.HandleMusicOnComplete;
		this.DOAliceDeath();
	}

	// Token: 0x06000A06 RID: 2566 RVA: 0x000405AC File Offset: 0x0003E7AC
	private Sequence DOAliceDeath()
	{
		Sequence sequence = DOTween.Sequence();
		float num = 0f;
		sequence.InsertCallback(1f, new TweenCallback(this.ActualActivate));
		num += 17.1f;
		sequence.InsertCallback(num, delegate
		{
			GameManager.Instance.ShowScreenBlocker(0f, 0f, null);
		});
		sequence.InsertCallback(num + 0.1f, delegate
		{
			this.m_Tom.SetActive(false);
			this.m_Alice.SetActive(false);
			this.m_Allison.SetActive(false);
		});
		return sequence;
	}

	// Token: 0x06000A07 RID: 2567 RVA: 0x00040628 File Offset: 0x0003E828
	private void ActualActivate()
	{
		this.m_Alice.SetActive(true);
		this.m_Allison.SetActive(true);
		this.m_FreeRoamCamera.DOMove(this.m_PlayerCamLocation.position, 1f, false).SetEase(Ease.Linear);
		this.m_FreeRoamCamera.DORotate(this.m_PlayerCamLocation.eulerAngles, 1f, RotateMode.Fast).SetEase(Ease.Linear);
		GameManager.Instance.Player.SetFOVValue(45f, 2.5f);
	}

	// Token: 0x06000A08 RID: 2568 RVA: 0x000406AC File Offset: 0x0003E8AC
	public void AliceHit()
	{
		this.m_GushParticles.Emit(10);
		this.m_SpurtParticles.Emit(10);
		this.m_InkSplat.SetActive(true);
		this.m_AudioSwitch.Play("thrust");
	}

	// Token: 0x06000A09 RID: 2569 RVA: 0x000406E4 File Offset: 0x0003E8E4
	public void AliceFall()
	{
		this.m_Tom.transform.position = this.m_BorisLocation.position;
		this.m_Tom.transform.eulerAngles = this.m_BorisLocation.eulerAngles;
		this.m_Tom.SetActive(true);
		this.m_FreeRoamCamera.DOLookAt(this.m_FinalLookLocation.position, 4f, AxisConstraint.None, null).SetDelay(1f).SetEase(Ease.InOutQuad);
	}

	// Token: 0x06000A0A RID: 2570 RVA: 0x0004076C File Offset: 0x0003E96C
	public void LookAtAlice()
	{
		this.m_FreeRoamCamera.DOLookAt(this.m_LookAtLocation.position, 1f, AxisConstraint.None, null).SetEase(Ease.InOutQuad);
		this.m_AudioSwitch.Play("fall");
	}

	// Token: 0x06000A0B RID: 2571 RVA: 0x000407B5 File Offset: 0x0003E9B5
	public void TomTap()
	{
		this.m_TomAudioComplex.Play();
	}

	// Token: 0x06000A0C RID: 2572 RVA: 0x000407C2 File Offset: 0x0003E9C2
	private void HandleMusicOnComplete(object sender, EventArgs e)
	{
		(sender as AudioObject).OnComplete -= this.HandleMusicOnComplete;
		base.SendOnComplete();
	}

	// Token: 0x06000A0D RID: 2573 RVA: 0x000407E1 File Offset: 0x0003E9E1
	protected override void OnDisposed()
	{
		this.m_FreeRoamCamera = null;
		this.m_EndingMusicClip = null;
		this.m_AliceDeathClip = null;
		this.m_AudioSwitch = null;
		this.m_TomAudioComplex = null;
		base.OnDisposed();
	}

	// Token: 0x040008DE RID: 2270
	private const string MELT_PERCENTAGE = "_MeltPercentage";

	// Token: 0x040008DF RID: 2271
	private const string DISSOLVE = "_Dissolve";

	// Token: 0x040008E0 RID: 2272
	[Header("Locations")]
	[SerializeField]
	private Transform m_BorisLookLocation;

	// Token: 0x040008E1 RID: 2273
	[SerializeField]
	private Transform m_PlayerCamLocation;

	// Token: 0x040008E2 RID: 2274
	[SerializeField]
	private Transform m_LookAtLocation;

	// Token: 0x040008E3 RID: 2275
	[SerializeField]
	private Transform m_BorisLocation;

	// Token: 0x040008E4 RID: 2276
	[SerializeField]
	private Transform m_FinalLookLocation;

	// Token: 0x040008E5 RID: 2277
	[Header("Characters")]
	[SerializeField]
	private GameObject m_Tom;

	// Token: 0x040008E6 RID: 2278
	[SerializeField]
	private GameObject m_Allison;

	// Token: 0x040008E7 RID: 2279
	[SerializeField]
	private GameObject m_Alice;

	// Token: 0x040008E8 RID: 2280
	[Header("Effects")]
	[SerializeField]
	private ParticleSystem m_GushParticles;

	// Token: 0x040008E9 RID: 2281
	[SerializeField]
	private ParticleSystem m_SpurtParticles;

	// Token: 0x040008EA RID: 2282
	[SerializeField]
	private GameObject m_InkSplat;

	// Token: 0x040008EB RID: 2283
	[SerializeField]
	private Renderer m_BorisBody;

	// Token: 0x040008EC RID: 2284
	[Header("Alice Animators")]
	[SerializeField]
	private Animator m_AliceAnimator;

	// Token: 0x040008ED RID: 2285
	[SerializeField]
	private AnimationClip m_AliceAnimationClip;

	// Token: 0x040008EE RID: 2286
	[SerializeField]
	private Transform m_AliceAudioProxy;

	// Token: 0x040008EF RID: 2287
	[Header("Tom Animators")]
	[SerializeField]
	private Animator m_TomAnimator;

	// Token: 0x040008F0 RID: 2288
	[SerializeField]
	private AnimationClip m_TomAnimationClip;

	// Token: 0x040008F1 RID: 2289
	[SerializeField]
	private Transform m_TomAudioProxy;

	// Token: 0x040008F2 RID: 2290
	private Transform m_FreeRoamCamera;

	// Token: 0x040008F3 RID: 2291
	private AudioClip m_BorisMusicClip;

	// Token: 0x040008F4 RID: 2292
	private AudioClip m_EndingMusicClip;

	// Token: 0x040008F5 RID: 2293
	private AudioClip m_AliceDeathClip;

	// Token: 0x040008F6 RID: 2294
	private S13Switch m_AudioSwitch;

	// Token: 0x040008F7 RID: 2295
	private S13ObjectComplex m_TomAudioComplex;
}
