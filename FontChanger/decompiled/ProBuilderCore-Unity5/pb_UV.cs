using System;
using UnityEngine;

// Token: 0x02000040 RID: 64
[Serializable]
public class pb_UV
{
	// Token: 0x0600020C RID: 524 RVA: 0x0001CDAC File Offset: 0x0001B1AC
	public pb_UV()
	{
		this.useWorldSpace = false;
		this.flipU = false;
		this.flipV = false;
		this.swapUV = false;
		this.fill = pb_UV.Fill.Tile;
		this.scale = new Vector2(1f, 1f);
		this.offset = new Vector2(0f, 0f);
		this.rotation = 0f;
		this.anchor = pb_UV.Anchor.None;
	}

	// Token: 0x0600020D RID: 525 RVA: 0x0001CE20 File Offset: 0x0001B220
	public pb_UV(pb_UV uvs)
	{
		this.useWorldSpace = uvs.useWorldSpace;
		this.flipU = uvs.flipU;
		this.flipV = uvs.flipV;
		this.swapUV = uvs.swapUV;
		this.fill = uvs.fill;
		this.scale = uvs.scale;
		this.offset = uvs.offset;
		this.rotation = uvs.rotation;
		this.anchor = uvs.anchor;
	}

	// Token: 0x0600020E RID: 526 RVA: 0x0001CEA0 File Offset: 0x0001B2A0
	public void Reset()
	{
		this.useWorldSpace = false;
		this.flipU = false;
		this.flipV = false;
		this.swapUV = false;
		this.fill = pb_UV.Fill.Tile;
		this.scale = new Vector2(1f, 1f);
		this.offset = new Vector2(0f, 0f);
		this.rotation = 0f;
		this.anchor = pb_UV.Anchor.LowerLeft;
	}

	// Token: 0x0600020F RID: 527 RVA: 0x0001CF0C File Offset: 0x0001B30C
	public override string ToString()
	{
		return string.Concat(new object[]
		{
			"Use World Space: ", this.useWorldSpace, "\nFlip U: ", this.flipU, "\nFlip V: ", this.flipV, "\nSwap UV: ", this.swapUV, "\nFill Mode: ", this.fill,
			"\nAnchor: ", this.anchor, "\nScale: ", this.scale, "\nOffset: ", this.offset, "\nRotation: ", this.rotation, "\nPivot: ", this.localPivot,
			"\n"
		});
	}

	// Token: 0x04000171 RID: 369
	public bool useWorldSpace;

	// Token: 0x04000172 RID: 370
	public bool flipU;

	// Token: 0x04000173 RID: 371
	public bool flipV;

	// Token: 0x04000174 RID: 372
	public bool swapUV;

	// Token: 0x04000175 RID: 373
	public pb_UV.Fill fill;

	// Token: 0x04000176 RID: 374
	public Vector2 scale;

	// Token: 0x04000177 RID: 375
	public Vector2 offset;

	// Token: 0x04000178 RID: 376
	public float rotation;

	// Token: 0x04000179 RID: 377
	[Obsolete("Please use pb_UV.anchor.")]
	public pb_UV.Justify justify;

	// Token: 0x0400017A RID: 378
	public Vector2 localPivot;

	// Token: 0x0400017B RID: 379
	[Obsolete("localPivot and localSize are no longer stored.")]
	public Vector2 localSize;

	// Token: 0x0400017C RID: 380
	public pb_UV.Anchor anchor;

	// Token: 0x02000041 RID: 65
	[Obsolete("See pb_UV.Anchor")]
	public enum Justify
	{
		// Token: 0x0400017E RID: 382
		Right,
		// Token: 0x0400017F RID: 383
		Left,
		// Token: 0x04000180 RID: 384
		Top,
		// Token: 0x04000181 RID: 385
		Center,
		// Token: 0x04000182 RID: 386
		Bottom,
		// Token: 0x04000183 RID: 387
		None
	}

	// Token: 0x02000042 RID: 66
	public enum Anchor
	{
		// Token: 0x04000185 RID: 389
		UpperLeft,
		// Token: 0x04000186 RID: 390
		UpperCenter,
		// Token: 0x04000187 RID: 391
		UpperRight,
		// Token: 0x04000188 RID: 392
		MiddleLeft,
		// Token: 0x04000189 RID: 393
		MiddleCenter,
		// Token: 0x0400018A RID: 394
		MiddleRight,
		// Token: 0x0400018B RID: 395
		LowerLeft,
		// Token: 0x0400018C RID: 396
		LowerCenter,
		// Token: 0x0400018D RID: 397
		LowerRight,
		// Token: 0x0400018E RID: 398
		None
	}

	// Token: 0x02000043 RID: 67
	public enum Fill
	{
		// Token: 0x04000190 RID: 400
		Fit,
		// Token: 0x04000191 RID: 401
		Tile,
		// Token: 0x04000192 RID: 402
		Stretch
	}
}
