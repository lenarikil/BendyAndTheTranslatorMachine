using System;
using UnityEngine;

// Token: 0x02000034 RID: 52
[Serializable]
public class PACustomParticle
{
	// Token: 0x06000194 RID: 404 RVA: 0x00008A10 File Offset: 0x00006C10
	public void SetDefaultValuesIfUninitialized()
	{
		if (this.originDirection == default(Vector3) && this.size == 0f && this.color == default(Color) && this.speed == 0f && this.spinSpeed == 0f && this.uv == default(Rect))
		{
			this.originDirection = Vector3.zero;
			this.size = 1f;
			this.color = Color.white;
			this.speed = 0f;
			this.spinSpeed = 0f;
			this.uv = new Rect(0f, 0f, 1f, 1f);
		}
	}

	// Token: 0x06000195 RID: 405 RVA: 0x00008AE8 File Offset: 0x00006CE8
	public PACustomParticle()
	{
		this.originDirection = new Vector3(0.5f, 0.5f, 0.5f);
		this.size = 1f;
		this.color = Color.white;
		this.speed = 0f;
		this.spinSpeed = 0f;
		this.uv = new Rect(0f, 0f, 1f, 1f);
	}

	// Token: 0x06000196 RID: 406 RVA: 0x00008B98 File Offset: 0x00006D98
	public PACustomParticle(Vector3 originDirection, Color color, float size, float speed, float spinSpeed, Rect uv)
	{
		this.originDirection = originDirection;
		this.size = size;
		this.speed = speed;
		this.spinSpeed = spinSpeed;
		this.color = color;
		this.uv = uv;
	}

	// Token: 0x06000197 RID: 407 RVA: 0x00008C10 File Offset: 0x00006E10
	public PACustomParticle(Vector3 originDirection, Color color, float size = 1f, float speed = 0f, float spinSpeed = 0f)
	{
		this.originDirection = originDirection;
		this.size = size;
		this.speed = speed;
		this.spinSpeed = spinSpeed;
		this.color = color;
		this.uv = new Rect(0f, 0f, 1f, 1f);
	}

	// Token: 0x06000198 RID: 408 RVA: 0x00008C9C File Offset: 0x00006E9C
	public PACustomParticle(Vector3 originDirection)
	{
		this.originDirection = originDirection;
		this.size = 1f;
		this.speed = 0f;
		this.spinSpeed = 0f;
		this.color = Color.white;
		this.uv = new Rect(0f, 0f, 1f, 1f);
	}

	// Token: 0x04000115 RID: 277
	public Vector3 originDirection;

	// Token: 0x04000116 RID: 278
	public float size = 1f;

	// Token: 0x04000117 RID: 279
	public Color color = Color.white;

	// Token: 0x04000118 RID: 280
	public float speed;

	// Token: 0x04000119 RID: 281
	public float spinSpeed;

	// Token: 0x0400011A RID: 282
	public Rect uv = new Rect(0f, 0f, 1f, 1f);
}
