using System;
using System.Collections.Generic;
using UnityEngine;

// Token: 0x0200007C RID: 124
public class CH3CheckerBoardSpace
{
	// Token: 0x170000B4 RID: 180
	// (get) Token: 0x0600055B RID: 1371 RVA: 0x000221EB File Offset: 0x000203EB
	public bool isEmpty
	{
		get
		{
			return this.CheckerPiece == null;
		}
	}

	// Token: 0x040004E0 RID: 1248
	public List<CH3CheckerBoardSpace> ConnectedSpaces;

	// Token: 0x040004E1 RID: 1249
	public CH3CheckerPiece CheckerPiece;

	// Token: 0x040004E2 RID: 1250
	public Vector3 Position;

	// Token: 0x040004E3 RID: 1251
	public int Row;

	// Token: 0x040004E4 RID: 1252
	public int Column;

	// Token: 0x040004E5 RID: 1253
	public bool isJumping;
}
