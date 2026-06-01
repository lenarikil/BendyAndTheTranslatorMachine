using System;
using System.Security.Principal;

namespace Microsoft.SqlServer.Server
{
	// Token: 0x02000064 RID: 100
	public sealed class SqlContext
	{
		// Token: 0x170000E3 RID: 227
		// (get) Token: 0x060004A4 RID: 1188 RVA: 0x00006D64 File Offset: 0x00004F64
		public static bool IsAvailable
		{
			get
			{
				return false;
			}
		}

		// Token: 0x170000E4 RID: 228
		// (get) Token: 0x060004A5 RID: 1189 RVA: 0x00003E32 File Offset: 0x00002032
		public static SqlPipe Pipe
		{
			get
			{
				return null;
			}
		}

		// Token: 0x170000E5 RID: 229
		// (get) Token: 0x060004A6 RID: 1190 RVA: 0x00003E32 File Offset: 0x00002032
		public static SqlTriggerContext TriggerContext
		{
			get
			{
				return null;
			}
		}

		// Token: 0x170000E6 RID: 230
		// (get) Token: 0x060004A7 RID: 1191 RVA: 0x00003E32 File Offset: 0x00002032
		public static WindowsIdentity WindowsIdentity
		{
			get
			{
				return null;
			}
		}
	}
}
