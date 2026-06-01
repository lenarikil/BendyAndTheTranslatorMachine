using System;
using UnityEngine;

// Token: 0x02000049 RID: 73
[Serializable]
public class pb_Color
{
	// Token: 0x06000233 RID: 563 RVA: 0x0001E68C File Offset: 0x0001CA8C
	public pb_Color()
	{
		this.r = 0f;
		this.g = 0f;
		this.b = 0f;
		this.a = 0f;
	}

	// Token: 0x06000234 RID: 564 RVA: 0x0001E6C0 File Offset: 0x0001CAC0
	public pb_Color(Color c)
	{
		this.r = c.r;
		this.g = c.g;
		this.b = c.b;
		this.a = c.a;
	}

	// Token: 0x06000235 RID: 565 RVA: 0x0001E6FC File Offset: 0x0001CAFC
	public pb_Color(float r, float g, float b, float a)
	{
		this.r = r;
		this.g = g;
		this.b = b;
		this.a = a;
	}

	// Token: 0x06000236 RID: 566 RVA: 0x0001E721 File Offset: 0x0001CB21
	public static implicit operator Color(pb_Color c)
	{
		return new Color(c.r, c.g, c.b, c.a);
	}

	// Token: 0x06000237 RID: 567 RVA: 0x0001E740 File Offset: 0x0001CB40
	public static implicit operator pb_Color(Color c)
	{
		return new pb_Color(c);
	}

	// Token: 0x040001A2 RID: 418
	public float r;

	// Token: 0x040001A3 RID: 419
	public float g;

	// Token: 0x040001A4 RID: 420
	public float b;

	// Token: 0x040001A5 RID: 421
	public float a;
}
