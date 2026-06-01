using System;

namespace System.Runtime.Serialization
{
	// Token: 0x020000EC RID: 236
	[AttributeUsage(AttributeTargets.Class | AttributeTargets.Struct, Inherited = true, AllowMultiple = true)]
	public sealed class KnownTypeAttribute : Attribute
	{
		// Token: 0x06000D7A RID: 3450 RVA: 0x000254FF File Offset: 0x000236FF
		private KnownTypeAttribute()
		{
		}

		// Token: 0x06000D7B RID: 3451 RVA: 0x00035C5F File Offset: 0x00033E5F
		public KnownTypeAttribute(Type type)
		{
			this.type = type;
		}

		// Token: 0x06000D7C RID: 3452 RVA: 0x00035C6E File Offset: 0x00033E6E
		public KnownTypeAttribute(string methodName)
		{
			this.methodName = methodName;
		}

		// Token: 0x170002EB RID: 747
		// (get) Token: 0x06000D7D RID: 3453 RVA: 0x00035C7D File Offset: 0x00033E7D
		public string MethodName
		{
			get
			{
				return this.methodName;
			}
		}

		// Token: 0x170002EC RID: 748
		// (get) Token: 0x06000D7E RID: 3454 RVA: 0x00035C85 File Offset: 0x00033E85
		public Type Type
		{
			get
			{
				return this.type;
			}
		}

		// Token: 0x04000642 RID: 1602
		private string methodName;

		// Token: 0x04000643 RID: 1603
		private Type type;
	}
}
