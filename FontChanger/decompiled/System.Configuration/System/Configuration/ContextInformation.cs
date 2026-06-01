using System;
using Unity;

namespace System.Configuration
{
	// Token: 0x0200003B RID: 59
	public sealed class ContextInformation
	{
		// Token: 0x06000212 RID: 530 RVA: 0x000076AE File Offset: 0x000058AE
		internal ContextInformation(Configuration config, object ctx)
		{
			this.ctx = ctx;
			this.config = config;
		}

		// Token: 0x06000213 RID: 531 RVA: 0x000076C4 File Offset: 0x000058C4
		public object GetSection(string sectionName)
		{
			return this.config.GetSection(sectionName);
		}

		// Token: 0x1700009D RID: 157
		// (get) Token: 0x06000214 RID: 532 RVA: 0x000076D2 File Offset: 0x000058D2
		public object HostingContext
		{
			get
			{
				return this.ctx;
			}
		}

		// Token: 0x1700009E RID: 158
		// (get) Token: 0x06000215 RID: 533 RVA: 0x000076DA File Offset: 0x000058DA
		[MonoInternalNote("should this use HostingContext instead?")]
		public bool IsMachineLevel
		{
			get
			{
				return this.config.ConfigPath == "machine";
			}
		}

		// Token: 0x06000216 RID: 534 RVA: 0x00003518 File Offset: 0x00001718
		internal ContextInformation()
		{
			ThrowStub.ThrowNotSupportedException();
		}

		// Token: 0x040000DD RID: 221
		private object ctx;

		// Token: 0x040000DE RID: 222
		private Configuration config;
	}
}
