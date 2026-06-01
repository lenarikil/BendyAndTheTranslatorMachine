using System;
using UnityEngine;

// Token: 0x02000010 RID: 16
public class PoolItem
{
	// Token: 0x17000034 RID: 52
	// (get) Token: 0x0600009D RID: 157 RVA: 0x000053AF File Offset: 0x000035AF
	public ProjectionPool Pool
	{
		get
		{
			return this.pool;
		}
	}

	// Token: 0x17000035 RID: 53
	// (get) Token: 0x0600009E RID: 158 RVA: 0x000053B7 File Offset: 0x000035B7
	public GameObject GameObject
	{
		get
		{
			return this.gameObject;
		}
	}

	// Token: 0x17000036 RID: 54
	// (get) Token: 0x0600009F RID: 159 RVA: 0x000053BF File Offset: 0x000035BF
	public Projection Projection
	{
		get
		{
			return this.projection;
		}
	}

	// Token: 0x060000A0 RID: 160 RVA: 0x000053C7 File Offset: 0x000035C7
	public PoolItem(ProjectionPool Pool)
	{
		this.pool = Pool;
	}

	// Token: 0x060000A1 RID: 161 RVA: 0x000053D8 File Offset: 0x000035D8
	public void Reset(ProjectionType Type)
	{
		if (this.gameObject == null)
		{
			this.gameObject = new GameObject("Projection");
		}
		this.gameObject.transform.SetParent(this.pool.Parent);
		this.gameObject.SetActive(true);
		this.timeElapsed = 0f;
		this.fadeMethod = FadeMethod.None;
		this.inDuration = 0f;
		this.delay = 0f;
		this.outDuration = 0f;
		this.cullMethod = CullMethod.None;
		this.timeSinceSeen = 0f;
		this.cullDuration = 0f;
		Eraser eraser = this.gameObject.GetComponent<Eraser>();
		OmniDecal omniDecal = this.gameObject.GetComponent<OmniDecal>();
		Decal decal = this.gameObject.GetComponent<Decal>();
		if (eraser != null)
		{
			eraser.enabled = false;
		}
		if (omniDecal != null)
		{
			omniDecal.enabled = false;
		}
		if (decal != null)
		{
			decal.enabled = false;
		}
		switch (Type)
		{
		case ProjectionType.Decal:
			if (decal == null)
			{
				decal = this.gameObject.AddComponent<Decal>();
			}
			this.projection = decal;
			break;
		case ProjectionType.Eraser:
			if (eraser == null)
			{
				eraser = this.gameObject.AddComponent<Eraser>();
			}
			this.projection = eraser;
			break;
		case ProjectionType.OmniDecal:
			if (omniDecal == null)
			{
				omniDecal = this.gameObject.AddComponent<OmniDecal>();
			}
			this.projection = omniDecal;
			break;
		}
		this.projection.PoolItem = this;
		this.projection.enabled = true;
		this.projection.AlphaModifier = 1f;
		this.projection.ScaleModifier = 1f;
	}

	// Token: 0x060000A2 RID: 162 RVA: 0x00005574 File Offset: 0x00003774
	public void Update(float deltaTime)
	{
		if (this.fadeMethod != FadeMethod.None)
		{
			float num = 1f;
			this.timeElapsed += deltaTime;
			if (this.timeElapsed < this.inDuration)
			{
				num = 1f - (this.inDuration - this.timeElapsed) / this.inDuration;
			}
			if (this.timeElapsed > this.inDuration + this.delay)
			{
				num = (this.inDuration + this.delay + this.outDuration - this.timeElapsed) / this.outDuration;
			}
			if (this.fadeMethod == FadeMethod.Alpha || this.fadeMethod == FadeMethod.Both)
			{
				this.projection.AlphaModifier = num;
			}
			if (this.fadeMethod == FadeMethod.Scale || this.fadeMethod == FadeMethod.Both)
			{
				this.projection.ScaleModifier = num;
			}
			if (this.timeElapsed >= this.inDuration + this.delay + this.outDuration)
			{
				this.pool.Return(this);
			}
		}
		else
		{
			this.projection.AlphaModifier = 1f;
			this.projection.ScaleModifier = 1f;
		}
		if (this.cullMethod != CullMethod.None)
		{
			if (this.projection.Visible)
			{
				this.timeSinceSeen = 0f;
			}
			else
			{
				this.timeSinceSeen += deltaTime;
			}
			if (this.timeSinceSeen > this.cullDuration)
			{
				this.pool.Return(this);
			}
		}
	}

	// Token: 0x060000A3 RID: 163 RVA: 0x000056D1 File Offset: 0x000038D1
	public void Fade(FadeMethod Method, float InDuration, float Delay, float OutDuration)
	{
		this.fadeMethod = Method;
		this.delay = Delay;
		this.inDuration = InDuration;
		this.outDuration = OutDuration;
	}

	// Token: 0x060000A4 RID: 164 RVA: 0x000056F0 File Offset: 0x000038F0
	public void Culled(CullMethod Method, float Duration)
	{
		this.cullMethod = Method;
		this.cullDuration = Duration;
	}

	// Token: 0x060000A5 RID: 165 RVA: 0x00005700 File Offset: 0x00003900
	public void Return()
	{
		this.pool.Return(this);
	}

	// Token: 0x04000077 RID: 119
	private ProjectionPool pool;

	// Token: 0x04000078 RID: 120
	private GameObject gameObject;

	// Token: 0x04000079 RID: 121
	private Projection projection;

	// Token: 0x0400007A RID: 122
	private FadeMethod fadeMethod;

	// Token: 0x0400007B RID: 123
	private float delay;

	// Token: 0x0400007C RID: 124
	private float inDuration;

	// Token: 0x0400007D RID: 125
	private float outDuration;

	// Token: 0x0400007E RID: 126
	private CullMethod cullMethod;

	// Token: 0x0400007F RID: 127
	private float cullDuration;

	// Token: 0x04000080 RID: 128
	private float timeElapsed;

	// Token: 0x04000081 RID: 129
	private float timeSinceSeen;
}
