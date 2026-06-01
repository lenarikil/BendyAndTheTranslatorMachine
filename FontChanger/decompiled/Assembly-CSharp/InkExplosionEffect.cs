using System;
using DG.Tweening;
using TMG.Core;
using UnityEngine;

// Token: 0x02000182 RID: 386
public class InkExplosionEffect : TMGMonoBehaviour
{
	// Token: 0x14000083 RID: 131
	// (add) Token: 0x06001148 RID: 4424 RVA: 0x000626B0 File Offset: 0x000608B0
	// (remove) Token: 0x06001149 RID: 4425 RVA: 0x000626E8 File Offset: 0x000608E8
	public event EventHandler OnExplode;

	// Token: 0x0600114A RID: 4426 RVA: 0x00062720 File Offset: 0x00060920
	public override void Init()
	{
		base.Init();
		ParticleSystem.CollisionModule collision = this.m_Drops.collision;
		collision.quality = ParticleSystemCollisionQuality.High;
		collision.radiusScale = 0.001f;
	}

	// Token: 0x0600114B RID: 4427 RVA: 0x00062753 File Offset: 0x00060953
	public void Birth(Renderer _renderer)
	{
		if (this.m_Renderer == null)
		{
			this.m_Renderer = _renderer;
		}
		this.Explode(10, 10);
	}

	// Token: 0x0600114C RID: 4428 RVA: 0x00062774 File Offset: 0x00060974
	public void ExplodeOnly()
	{
		this.Explode(10, 10);
	}

	// Token: 0x0600114D RID: 4429 RVA: 0x00062780 File Offset: 0x00060980
	public void Activate(Renderer _renderer, float meltStart = 2f, float meltDuration = 2f)
	{
		if (this.m_Renderer == null)
		{
			this.m_Renderer = _renderer;
		}
		Sequence sequence = DOTween.Sequence();
		if (this.m_Renderer.material.HasProperty("_MeltPercentage"))
		{
			sequence.Insert(meltStart, this.m_Renderer.material.DOFloat(1f, "_MeltPercentage", meltDuration).SetEase(Ease.Linear));
		}
		float num = meltStart + meltDuration;
		sequence.InsertCallback(num, new TweenCallback(this.DeathExplode));
		num += 2f;
		sequence.InsertCallback(num, new TweenCallback(this.SendOnExplode));
	}

	// Token: 0x0600114E RID: 4430 RVA: 0x00062820 File Offset: 0x00060A20
	private void DeathExplode()
	{
		this.Explode(20, 10);
		this.m_Renderer.enabled = false;
	}

	// Token: 0x0600114F RID: 4431 RVA: 0x00062838 File Offset: 0x00060A38
	private void Explode(int explosionCount, int dropCount)
	{
		base.transform.SetParent(null);
		this.m_Explosion.shape.skinnedMeshRenderer = this.m_Renderer as SkinnedMeshRenderer;
		this.m_Explosion.Emit(explosionCount);
		this.m_Drops.shape.skinnedMeshRenderer = this.m_Renderer as SkinnedMeshRenderer;
		this.m_Drops.Emit(dropCount);
	}

	// Token: 0x06001150 RID: 4432 RVA: 0x000628A5 File Offset: 0x00060AA5
	private void SendOnExplode()
	{
		this.OnExplode.Send(this);
		base.Dispose();
	}

	// Token: 0x06001151 RID: 4433 RVA: 0x000628B9 File Offset: 0x00060AB9
	public void Reset()
	{
		this.OnExplode = null;
		this.m_Renderer.material.SetFloat("_MeltPercentage", 0f);
		this.m_Renderer.enabled = true;
	}

	// Token: 0x06001152 RID: 4434 RVA: 0x000628E8 File Offset: 0x00060AE8
	protected override void OnDisposed()
	{
		this.m_Renderer = null;
		this.OnExplode = null;
		base.OnDisposed();
	}

	// Token: 0x0400109D RID: 4253
	private const string MELT_PERCENTAGE = "_MeltPercentage";

	// Token: 0x0400109E RID: 4254
	[SerializeField]
	private ParticleSystem m_Explosion;

	// Token: 0x0400109F RID: 4255
	[SerializeField]
	private ParticleSystem m_Drops;

	// Token: 0x040010A0 RID: 4256
	private Renderer m_Renderer;
}
