using System;
using UnityEngine;

namespace Unity.AI.Navigation
{
	// Token: 0x02000007 RID: 7
	public enum CollectObjects
	{
		// Token: 0x0400001F RID: 31
		[InspectorName("All Game Objects")]
		All,
		// Token: 0x04000020 RID: 32
		[InspectorName("Volume")]
		Volume,
		// Token: 0x04000021 RID: 33
		[InspectorName("Current Object Hierarchy")]
		Children,
		// Token: 0x04000022 RID: 34
		[InspectorName("NavMeshModifier Component Only")]
		MarkedWithModifier
	}
}
