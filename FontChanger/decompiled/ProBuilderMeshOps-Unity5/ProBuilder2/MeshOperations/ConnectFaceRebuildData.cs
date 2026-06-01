using System;
using System.Collections.Generic;
using ProBuilder2.Common;

namespace ProBuilder2.MeshOperations
{
	// Token: 0x0200000B RID: 11
	internal class ConnectFaceRebuildData
	{
		// Token: 0x0600006D RID: 109 RVA: 0x0000A27D File Offset: 0x0000867D
		public ConnectFaceRebuildData(pb_FaceRebuildData faceRebuildData, List<int> newVertexIndices)
		{
			this.faceRebuildData = faceRebuildData;
			this.newVertexIndices = newVertexIndices;
		}

		// Token: 0x04000016 RID: 22
		public pb_FaceRebuildData faceRebuildData;

		// Token: 0x04000017 RID: 23
		public List<int> newVertexIndices;
	}
}
