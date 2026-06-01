using System;
using System.Collections.Generic;
using System.Security;
using System.Security.Permissions;
using Unity;

namespace System.Diagnostics.Eventing.Reader
{
	// Token: 0x0200039A RID: 922
	[HostProtection(SecurityAction.LinkDemand, MayLeakOnAbort = true)]
	public class EventLogConfiguration : IDisposable
	{
		// Token: 0x06001B7A RID: 7034 RVA: 0x0000235B File Offset: 0x0000055B
		public EventLogConfiguration(string logName)
		{
			global::Unity.ThrowStub.ThrowNotSupportedException();
		}

		// Token: 0x06001B7B RID: 7035 RVA: 0x0000235B File Offset: 0x0000055B
		[SecurityCritical]
		public EventLogConfiguration(string logName, EventLogSession session)
		{
			global::Unity.ThrowStub.ThrowNotSupportedException();
		}

		// Token: 0x170004DD RID: 1245
		// (get) Token: 0x06001B7C RID: 7036 RVA: 0x0005A56C File Offset: 0x0005876C
		public bool IsClassicLog
		{
			get
			{
				global::Unity.ThrowStub.ThrowNotSupportedException();
				return default(bool);
			}
		}

		// Token: 0x170004DE RID: 1246
		// (get) Token: 0x06001B7D RID: 7037 RVA: 0x0005A588 File Offset: 0x00058788
		// (set) Token: 0x06001B7E RID: 7038 RVA: 0x0000235B File Offset: 0x0000055B
		public bool IsEnabled
		{
			get
			{
				global::Unity.ThrowStub.ThrowNotSupportedException();
				return default(bool);
			}
			set
			{
				global::Unity.ThrowStub.ThrowNotSupportedException();
			}
		}

		// Token: 0x170004DF RID: 1247
		// (get) Token: 0x06001B7F RID: 7039 RVA: 0x0005A05A File Offset: 0x0005825A
		// (set) Token: 0x06001B80 RID: 7040 RVA: 0x0000235B File Offset: 0x0000055B
		public string LogFilePath
		{
			get
			{
				global::Unity.ThrowStub.ThrowNotSupportedException();
				return null;
			}
			set
			{
				global::Unity.ThrowStub.ThrowNotSupportedException();
			}
		}

		// Token: 0x170004E0 RID: 1248
		// (get) Token: 0x06001B81 RID: 7041 RVA: 0x0005A5A4 File Offset: 0x000587A4
		public EventLogIsolation LogIsolation
		{
			get
			{
				global::Unity.ThrowStub.ThrowNotSupportedException();
				return EventLogIsolation.Application;
			}
		}

		// Token: 0x170004E1 RID: 1249
		// (get) Token: 0x06001B82 RID: 7042 RVA: 0x0005A5C0 File Offset: 0x000587C0
		// (set) Token: 0x06001B83 RID: 7043 RVA: 0x0000235B File Offset: 0x0000055B
		public EventLogMode LogMode
		{
			get
			{
				global::Unity.ThrowStub.ThrowNotSupportedException();
				return EventLogMode.Circular;
			}
			set
			{
				global::Unity.ThrowStub.ThrowNotSupportedException();
			}
		}

		// Token: 0x170004E2 RID: 1250
		// (get) Token: 0x06001B84 RID: 7044 RVA: 0x0005A05A File Offset: 0x0005825A
		public string LogName
		{
			get
			{
				global::Unity.ThrowStub.ThrowNotSupportedException();
				return null;
			}
		}

		// Token: 0x170004E3 RID: 1251
		// (get) Token: 0x06001B85 RID: 7045 RVA: 0x0005A5DC File Offset: 0x000587DC
		public EventLogType LogType
		{
			get
			{
				global::Unity.ThrowStub.ThrowNotSupportedException();
				return EventLogType.Administrative;
			}
		}

		// Token: 0x170004E4 RID: 1252
		// (get) Token: 0x06001B86 RID: 7046 RVA: 0x0005A5F8 File Offset: 0x000587F8
		// (set) Token: 0x06001B87 RID: 7047 RVA: 0x0000235B File Offset: 0x0000055B
		public long MaximumSizeInBytes
		{
			get
			{
				global::Unity.ThrowStub.ThrowNotSupportedException();
				return 0L;
			}
			set
			{
				global::Unity.ThrowStub.ThrowNotSupportedException();
			}
		}

		// Token: 0x170004E5 RID: 1253
		// (get) Token: 0x06001B88 RID: 7048 RVA: 0x0005A05A File Offset: 0x0005825A
		public string OwningProviderName
		{
			get
			{
				global::Unity.ThrowStub.ThrowNotSupportedException();
				return null;
			}
		}

		// Token: 0x170004E6 RID: 1254
		// (get) Token: 0x06001B89 RID: 7049 RVA: 0x0005A614 File Offset: 0x00058814
		public int? ProviderBufferSize
		{
			get
			{
				global::Unity.ThrowStub.ThrowNotSupportedException();
				return null;
			}
		}

		// Token: 0x170004E7 RID: 1255
		// (get) Token: 0x06001B8A RID: 7050 RVA: 0x0005A630 File Offset: 0x00058830
		public Guid? ProviderControlGuid
		{
			get
			{
				global::Unity.ThrowStub.ThrowNotSupportedException();
				return null;
			}
		}

		// Token: 0x170004E8 RID: 1256
		// (get) Token: 0x06001B8B RID: 7051 RVA: 0x0005A64C File Offset: 0x0005884C
		// (set) Token: 0x06001B8C RID: 7052 RVA: 0x0000235B File Offset: 0x0000055B
		public long? ProviderKeywords
		{
			get
			{
				global::Unity.ThrowStub.ThrowNotSupportedException();
				return null;
			}
			set
			{
				global::Unity.ThrowStub.ThrowNotSupportedException();
			}
		}

		// Token: 0x170004E9 RID: 1257
		// (get) Token: 0x06001B8D RID: 7053 RVA: 0x0005A668 File Offset: 0x00058868
		public int? ProviderLatency
		{
			get
			{
				global::Unity.ThrowStub.ThrowNotSupportedException();
				return null;
			}
		}

		// Token: 0x170004EA RID: 1258
		// (get) Token: 0x06001B8E RID: 7054 RVA: 0x0005A684 File Offset: 0x00058884
		// (set) Token: 0x06001B8F RID: 7055 RVA: 0x0000235B File Offset: 0x0000055B
		public int? ProviderLevel
		{
			get
			{
				global::Unity.ThrowStub.ThrowNotSupportedException();
				return null;
			}
			set
			{
				global::Unity.ThrowStub.ThrowNotSupportedException();
			}
		}

		// Token: 0x170004EB RID: 1259
		// (get) Token: 0x06001B90 RID: 7056 RVA: 0x0005A6A0 File Offset: 0x000588A0
		public int? ProviderMaximumNumberOfBuffers
		{
			get
			{
				global::Unity.ThrowStub.ThrowNotSupportedException();
				return null;
			}
		}

		// Token: 0x170004EC RID: 1260
		// (get) Token: 0x06001B91 RID: 7057 RVA: 0x0005A6BC File Offset: 0x000588BC
		public int? ProviderMinimumNumberOfBuffers
		{
			get
			{
				global::Unity.ThrowStub.ThrowNotSupportedException();
				return null;
			}
		}

		// Token: 0x170004ED RID: 1261
		// (get) Token: 0x06001B92 RID: 7058 RVA: 0x0005A6D7 File Offset: 0x000588D7
		public IEnumerable<string> ProviderNames
		{
			get
			{
				global::Unity.ThrowStub.ThrowNotSupportedException();
				return 0;
			}
		}

		// Token: 0x170004EE RID: 1262
		// (get) Token: 0x06001B93 RID: 7059 RVA: 0x0005A05A File Offset: 0x0005825A
		// (set) Token: 0x06001B94 RID: 7060 RVA: 0x0000235B File Offset: 0x0000055B
		public string SecurityDescriptor
		{
			get
			{
				global::Unity.ThrowStub.ThrowNotSupportedException();
				return null;
			}
			set
			{
				global::Unity.ThrowStub.ThrowNotSupportedException();
			}
		}

		// Token: 0x06001B95 RID: 7061 RVA: 0x0000235B File Offset: 0x0000055B
		public void Dispose()
		{
			global::Unity.ThrowStub.ThrowNotSupportedException();
		}

		// Token: 0x06001B96 RID: 7062 RVA: 0x0000235B File Offset: 0x0000055B
		[SecuritySafeCritical]
		protected virtual void Dispose(bool disposing)
		{
			global::Unity.ThrowStub.ThrowNotSupportedException();
		}

		// Token: 0x06001B97 RID: 7063 RVA: 0x0000235B File Offset: 0x0000055B
		public void SaveChanges()
		{
			global::Unity.ThrowStub.ThrowNotSupportedException();
		}
	}
}
