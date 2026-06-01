using System;

namespace System.Xml.Serialization
{
	// Token: 0x020002E5 RID: 741
	[AttributeUsage(AttributeTargets.Class | AttributeTargets.Struct | AttributeTargets.Interface)]
	public sealed class XmlSchemaProviderAttribute : Attribute
	{
		// Token: 0x06001D0F RID: 7439 RVA: 0x000A9DA9 File Offset: 0x000A7FA9
		public XmlSchemaProviderAttribute(string methodName)
		{
			this.methodName = methodName;
		}

		// Token: 0x170005BB RID: 1467
		// (get) Token: 0x06001D10 RID: 7440 RVA: 0x000A9DB8 File Offset: 0x000A7FB8
		public string MethodName
		{
			get
			{
				return this.methodName;
			}
		}

		// Token: 0x170005BC RID: 1468
		// (get) Token: 0x06001D11 RID: 7441 RVA: 0x000A9DC0 File Offset: 0x000A7FC0
		// (set) Token: 0x06001D12 RID: 7442 RVA: 0x000A9DC8 File Offset: 0x000A7FC8
		public bool IsAny
		{
			get
			{
				return this.any;
			}
			set
			{
				this.any = value;
			}
		}

		// Token: 0x04001A36 RID: 6710
		private string methodName;

		// Token: 0x04001A37 RID: 6711
		private bool any;
	}
}
