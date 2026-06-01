using System;

namespace System.Runtime.CompilerServices
{
	// Token: 0x020002E4 RID: 740
	public interface IRuntimeVariables
	{
		// Token: 0x170003D7 RID: 983
		// (get) Token: 0x06001673 RID: 5747
		int Count { get; }

		// Token: 0x170003D8 RID: 984
		object this[int index] { get; set; }
	}
}
