using System;
using System.Collections.Generic;
using System.Globalization;
using System.Security;
using System.Security.Permissions;
using Unity;

namespace System.Diagnostics.Eventing.Reader
{
	// Token: 0x020003B4 RID: 948
	[HostProtection(SecurityAction.LinkDemand, MayLeakOnAbort = true)]
	public class ProviderMetadata : IDisposable
	{
		// Token: 0x06001C47 RID: 7239 RVA: 0x0000235B File Offset: 0x0000055B
		public ProviderMetadata(string providerName)
		{
			global::Unity.ThrowStub.ThrowNotSupportedException();
		}

		// Token: 0x06001C48 RID: 7240 RVA: 0x0000235B File Offset: 0x0000055B
		public ProviderMetadata(string providerName, EventLogSession session, CultureInfo targetCultureInfo)
		{
			global::Unity.ThrowStub.ThrowNotSupportedException();
		}

		// Token: 0x17000548 RID: 1352
		// (get) Token: 0x06001C49 RID: 7241 RVA: 0x0005A05A File Offset: 0x0005825A
		public string DisplayName
		{
			[SecurityCritical]
			get
			{
				global::Unity.ThrowStub.ThrowNotSupportedException();
				return null;
			}
		}

		// Token: 0x17000549 RID: 1353
		// (get) Token: 0x06001C4A RID: 7242 RVA: 0x0005A6D7 File Offset: 0x000588D7
		public IEnumerable<EventMetadata> Events
		{
			[SecurityCritical]
			get
			{
				global::Unity.ThrowStub.ThrowNotSupportedException();
				return 0;
			}
		}

		// Token: 0x1700054A RID: 1354
		// (get) Token: 0x06001C4B RID: 7243 RVA: 0x0005A05A File Offset: 0x0005825A
		public Uri HelpLink
		{
			get
			{
				global::Unity.ThrowStub.ThrowNotSupportedException();
				return null;
			}
		}

		// Token: 0x1700054B RID: 1355
		// (get) Token: 0x06001C4C RID: 7244 RVA: 0x0005AA7C File Offset: 0x00058C7C
		public Guid Id
		{
			get
			{
				global::Unity.ThrowStub.ThrowNotSupportedException();
				return default(Guid);
			}
		}

		// Token: 0x1700054C RID: 1356
		// (get) Token: 0x06001C4D RID: 7245 RVA: 0x0005A6D7 File Offset: 0x000588D7
		public IList<EventKeyword> Keywords
		{
			get
			{
				global::Unity.ThrowStub.ThrowNotSupportedException();
				return 0;
			}
		}

		// Token: 0x1700054D RID: 1357
		// (get) Token: 0x06001C4E RID: 7246 RVA: 0x0005A6D7 File Offset: 0x000588D7
		public IList<EventLevel> Levels
		{
			get
			{
				global::Unity.ThrowStub.ThrowNotSupportedException();
				return 0;
			}
		}

		// Token: 0x1700054E RID: 1358
		// (get) Token: 0x06001C4F RID: 7247 RVA: 0x0005A6D7 File Offset: 0x000588D7
		public IList<EventLogLink> LogLinks
		{
			[SecurityCritical]
			get
			{
				global::Unity.ThrowStub.ThrowNotSupportedException();
				return 0;
			}
		}

		// Token: 0x1700054F RID: 1359
		// (get) Token: 0x06001C50 RID: 7248 RVA: 0x0005A05A File Offset: 0x0005825A
		public string MessageFilePath
		{
			get
			{
				global::Unity.ThrowStub.ThrowNotSupportedException();
				return null;
			}
		}

		// Token: 0x17000550 RID: 1360
		// (get) Token: 0x06001C51 RID: 7249 RVA: 0x0005A05A File Offset: 0x0005825A
		public string Name
		{
			get
			{
				global::Unity.ThrowStub.ThrowNotSupportedException();
				return null;
			}
		}

		// Token: 0x17000551 RID: 1361
		// (get) Token: 0x06001C52 RID: 7250 RVA: 0x0005A6D7 File Offset: 0x000588D7
		public IList<EventOpcode> Opcodes
		{
			get
			{
				global::Unity.ThrowStub.ThrowNotSupportedException();
				return 0;
			}
		}

		// Token: 0x17000552 RID: 1362
		// (get) Token: 0x06001C53 RID: 7251 RVA: 0x0005A05A File Offset: 0x0005825A
		public string ParameterFilePath
		{
			get
			{
				global::Unity.ThrowStub.ThrowNotSupportedException();
				return null;
			}
		}

		// Token: 0x17000553 RID: 1363
		// (get) Token: 0x06001C54 RID: 7252 RVA: 0x0005A05A File Offset: 0x0005825A
		public string ResourceFilePath
		{
			get
			{
				global::Unity.ThrowStub.ThrowNotSupportedException();
				return null;
			}
		}

		// Token: 0x17000554 RID: 1364
		// (get) Token: 0x06001C55 RID: 7253 RVA: 0x0005A6D7 File Offset: 0x000588D7
		public IList<EventTask> Tasks
		{
			get
			{
				global::Unity.ThrowStub.ThrowNotSupportedException();
				return 0;
			}
		}

		// Token: 0x06001C56 RID: 7254 RVA: 0x0000235B File Offset: 0x0000055B
		public void Dispose()
		{
			global::Unity.ThrowStub.ThrowNotSupportedException();
		}

		// Token: 0x06001C57 RID: 7255 RVA: 0x0000235B File Offset: 0x0000055B
		[SecuritySafeCritical]
		protected virtual void Dispose(bool disposing)
		{
			global::Unity.ThrowStub.ThrowNotSupportedException();
		}
	}
}
