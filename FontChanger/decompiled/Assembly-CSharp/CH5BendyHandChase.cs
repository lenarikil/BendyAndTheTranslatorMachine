using System;
using DG.Tweening;
using TMG.Core;
using UnityEngine;

// Token: 0x020000E3 RID: 227
public class CH5BendyHandChase : TMGMonoBehaviour
{
	// Token: 0x14000039 RID: 57
	// (add) Token: 0x06000ACE RID: 2766 RVA: 0x00044180 File Offset: 0x00042380
	// (remove) Token: 0x06000ACF RID: 2767 RVA: 0x000441B8 File Offset: 0x000423B8
	public event EventHandler OnHit;

	// Token: 0x06000AD0 RID: 2768 RVA: 0x000441F0 File Offset: 0x000423F0
	public override void InitOnComplete()
	{
		base.InitOnComplete();
		AnimationEventUtil.AddEventController(ref this.m_BendyHandAnimator).SetReference(this);
		AnimationEventUtil.AddAnimationEvent(ref this.m_BendyHandAnimator, this.m_SlapClip.name, "BendyHandSlap", 25);
		AnimationEventUtil.AddAnimationEvent(ref this.m_BendyHandAnimator, this.m_SlapClip.name, "BendyHandSlapOnComplete", 59);
		this.m_Renderer.enabled = false;
	}

	// Token: 0x06000AD1 RID: 2769 RVA: 0x0004425A File Offset: 0x0004245A
	public void SetHandLocation(Transform location, Transform startLocation)
	{
		this.m_BendyHandSpawnLocation = location;
		this.m_BendyHandSpawnStartLocation = startLocation;
	}

	// Token: 0x06000AD2 RID: 2770 RVA: 0x0004426C File Offset: 0x0004246C
	public void ActivateHand()
	{
		if (this.m_BendyHandSpawnLocation)
		{
			this.m_BendyHand.position = new Vector3(this.m_BendyHandSpawnStartLocation.position.x, this.m_BendyHand.position.y, this.m_BendyHandSpawnStartLocation.position.z);
			this.m_BendyHand.rotation = this.m_BendyHandSpawnStartLocation.rotation;
			this.m_BendyHand.DOKill(false);
			this.m_BendyHand.DOMove(new Vector3(this.m_BendyHandSpawnLocation.position.x, this.m_BendyHand.position.y, this.m_BendyHandSpawnLocation.position.z), 8f, false).SetEase(Ease.InQuad);
		}
		this.m_BendyHandAnimator.SetTrigger("Rise");
		GameManager.Instance.AudioManager.Play("Audio/SFX/sfx_BendyHand_Rise", AudioObjectType.SOUND_EFFECT, 0, false);
		this.m_Wave.AddWave(this.m_BendyHand.transform.position, 1.8f, 0.06f, 3f);
		this.m_Renderer.enabled = true;
		DOTween.Sequence().InsertCallback(this.m_HandIdleTime, delegate
		{
			this.DoSlap();
		});
	}

	// Token: 0x06000AD3 RID: 2771 RVA: 0x000443B4 File Offset: 0x000425B4
	public void DoSlap()
	{
		this.m_BendyHandAnimator.SetTrigger("Slap");
		GameManager.Instance.AudioManager.Play("Audio/SFX/sfx_BendyHand_Slap", AudioObjectType.SOUND_EFFECT, 0, false);
	}

	// Token: 0x06000AD4 RID: 2772 RVA: 0x000443E0 File Offset: 0x000425E0
	public void CheckForAndKillPlayer()
	{
		this.m_Wave.AddWave(this.m_BendyHand.transform.position, 1.8f, 0.06f, 3f);
		Vector3 position = GameManager.Instance.Player.transform.position;
		position.y = this.m_BendyHand.position.y;
		if (Vector3.Distance(this.m_BendyHand.position, position) < this.m_HandSlapKillDistance)
		{
			this.OnHit.Send(this);
			GameManager.Instance.AudioManager.Play("Audio/SFX/sfx_boat_destroyed", AudioObjectType.SOUND_EFFECT, 0, false);
		}
	}

	// Token: 0x06000AD5 RID: 2773 RVA: 0x00044480 File Offset: 0x00042680
	public void BendyHandSlapOnComplete()
	{
		this.m_Renderer.enabled = false;
	}

	// Token: 0x06000AD6 RID: 2774 RVA: 0x0004448E File Offset: 0x0004268E
	protected override void OnDisposed()
	{
		this.m_BendyHandSpawnLocation = null;
		this.m_BendyHand.DOKill(false);
		base.OnDisposed();
	}

	// Token: 0x04000996 RID: 2454
	[SerializeField]
	private Animator m_BendyHandAnimator;

	// Token: 0x04000997 RID: 2455
	[SerializeField]
	private Transform m_BendyHand;

	// Token: 0x04000998 RID: 2456
	[SerializeField]
	private AnimationClip m_SlapClip;

	// Token: 0x04000999 RID: 2457
	[SerializeField]
	private RiverWaves m_Wave;

	// Token: 0x0400099A RID: 2458
	[SerializeField]
	private SkinnedMeshRenderer m_Renderer;

	// Token: 0x0400099B RID: 2459
	[SerializeField]
	private float m_HandIdleTime = 10f;

	// Token: 0x0400099C RID: 2460
	[SerializeField]
	private float m_HandSlapKillDistance = 7f;

	// Token: 0x0400099D RID: 2461
	private Transform m_BendyHandSpawnLocation;

	// Token: 0x0400099E RID: 2462
	private Transform m_BendyHandSpawnStartLocation;
}
