using System;
using System.IO;

namespace Microsoft.SqlServer.Server
{
	// Token: 0x02000055 RID: 85
	public interface IBinarySerialize
	{
		// Token: 0x06000456 RID: 1110
		void Read(BinaryReader r);

		// Token: 0x06000457 RID: 1111
		void Write(BinaryWriter w);
	}
}
