using System;
using UnityEngine;

namespace ProBuilder2.Common
{
	// Token: 0x02000056 RID: 86
	[Serializable]
	public class pb_Type : ISerializationCallbackReceiver
	{
		// Token: 0x0600027C RID: 636 RVA: 0x0001F4C9 File Offset: 0x0001D8C9
		public pb_Type(Type t)
		{
			this.type = t;
		}

		// Token: 0x0600027D RID: 637 RVA: 0x0001F4D8 File Offset: 0x0001D8D8
		public void OnBeforeSerialize()
		{
			this.assemblyQualifiedName = this.type.AssemblyQualifiedName;
		}

		// Token: 0x0600027E RID: 638 RVA: 0x0001F4EB File Offset: 0x0001D8EB
		public void OnAfterDeserialize()
		{
			this.type = Type.GetType(this.assemblyQualifiedName);
		}

		// Token: 0x0600027F RID: 639 RVA: 0x0001F4FE File Offset: 0x0001D8FE
		public static implicit operator Type(pb_Type t)
		{
			return t.type;
		}

		// Token: 0x06000280 RID: 640 RVA: 0x0001F506 File Offset: 0x0001D906
		public static implicit operator pb_Type(Type t)
		{
			return new pb_Type(t);
		}

		// Token: 0x040001C9 RID: 457
		[SerializeField]
		private string assemblyQualifiedName;

		// Token: 0x040001CA RID: 458
		public Type type;
	}
}
