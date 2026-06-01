using System;
using UnityEngine;

// Token: 0x02000174 RID: 372
[Serializable]
public class GameObjectDataVO
{
	// Token: 0x17000146 RID: 326
	// (get) Token: 0x06001114 RID: 4372 RVA: 0x00062156 File Offset: 0x00060356
	public Vector3 Position
	{
		get
		{
			return new Vector3(this.PositionX, this.PositionY, this.PositionZ);
		}
	}

	// Token: 0x17000147 RID: 327
	// (get) Token: 0x06001115 RID: 4373 RVA: 0x0006216F File Offset: 0x0006036F
	public Vector3 Rotation
	{
		get
		{
			return new Vector3(this.RotationX, this.RotationY, this.RotationZ);
		}
	}

	// Token: 0x17000148 RID: 328
	// (get) Token: 0x06001116 RID: 4374 RVA: 0x00062188 File Offset: 0x00060388
	public Vector3 Scale
	{
		get
		{
			return new Vector3(this.ScaleX, this.ScaleY, this.ScaleZ);
		}
	}

	// Token: 0x06001117 RID: 4375 RVA: 0x000621A4 File Offset: 0x000603A4
	public void UpdateData(bool _isEnabled, Transform transform)
	{
		this.isEnabled = _isEnabled;
		this.PositionX = transform.position.x;
		this.PositionY = transform.position.y;
		this.PositionZ = transform.position.z;
		this.RotationX = transform.eulerAngles.x;
		this.RotationY = transform.eulerAngles.y;
		this.RotationZ = transform.eulerAngles.z;
		this.ScaleX = transform.localScale.x;
		this.ScaleY = transform.localScale.y;
		this.ScaleZ = transform.localScale.z;
	}

	// Token: 0x04001068 RID: 4200
	public bool isEnabled;

	// Token: 0x04001069 RID: 4201
	public float PositionX;

	// Token: 0x0400106A RID: 4202
	public float PositionY;

	// Token: 0x0400106B RID: 4203
	public float PositionZ;

	// Token: 0x0400106C RID: 4204
	public float RotationX;

	// Token: 0x0400106D RID: 4205
	public float RotationY;

	// Token: 0x0400106E RID: 4206
	public float RotationZ;

	// Token: 0x0400106F RID: 4207
	public float ScaleX;

	// Token: 0x04001070 RID: 4208
	public float ScaleY;

	// Token: 0x04001071 RID: 4209
	public float ScaleZ;
}
