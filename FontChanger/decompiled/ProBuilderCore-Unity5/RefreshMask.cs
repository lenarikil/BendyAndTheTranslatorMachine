using System;

namespace ProBuilder2.Common
{
	// Token: 0x02000023 RID: 35
	[Flags]
	public enum RefreshMask : ushort
	{
		// Token: 0x040000FA RID: 250
		All = 255,
		// Token: 0x040000FB RID: 251
		UV = 1,
		// Token: 0x040000FC RID: 252
		Colors = 2,
		// Token: 0x040000FD RID: 253
		Normals = 4,
		// Token: 0x040000FE RID: 254
		Tangents = 8,
		// Token: 0x040000FF RID: 255
		Collisions = 16
	}
}
