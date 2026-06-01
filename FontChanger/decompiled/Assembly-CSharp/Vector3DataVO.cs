using System;
using UnityEngine;

// Token: 0x02000180 RID: 384
[Serializable]
public class Vector3DataVO
{
	// Token: 0x06001141 RID: 4417 RVA: 0x0006259C File Offset: 0x0006079C
	public Vector3DataVO(Vector3 vector)
	{
		this.SetVector(vector);
	}

	// Token: 0x06001142 RID: 4418 RVA: 0x000625AB File Offset: 0x000607AB
	public void SetVector(Vector3 vector)
	{
		this.X = vector.x;
		this.Y = vector.y;
		this.Z = vector.z;
	}

	// Token: 0x06001143 RID: 4419 RVA: 0x000625D1 File Offset: 0x000607D1
	public Vector3 GetVector()
	{
		return new Vector3(this.X, this.Y, this.Z);
	}

	// Token: 0x04001096 RID: 4246
	public float X;

	// Token: 0x04001097 RID: 4247
	public float Y;

	// Token: 0x04001098 RID: 4248
	public float Z;
}
