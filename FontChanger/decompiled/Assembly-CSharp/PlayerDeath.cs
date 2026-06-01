using System;
using DG.Tweening;
using UnityEngine;

// Token: 0x02000145 RID: 325
[Serializable]
public class PlayerDeath
{
	// Token: 0x06001019 RID: 4121 RVA: 0x0005CE3B File Offset: 0x0005B03B
	public void Play()
	{
		DOTween.Sequence().InsertCallback(0.15f, delegate
		{
			this.Explosion.Emit(this.ExplosionEmitCount);
			this.Drops.Emit(this.DropEmitCount);
		});
	}

	// Token: 0x04000D92 RID: 3474
	[Header("Explosion")]
	[SerializeField]
	public ParticleSystem Explosion;

	// Token: 0x04000D93 RID: 3475
	[SerializeField]
	public int ExplosionEmitCount;

	// Token: 0x04000D94 RID: 3476
	[Header("Drops")]
	[SerializeField]
	public ParticleSystem Drops;

	// Token: 0x04000D95 RID: 3477
	[SerializeField]
	public int DropEmitCount;
}
