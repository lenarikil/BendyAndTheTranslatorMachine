using System;
using System.Collections.Generic;
using System.IO;
using System.Security;
using System.Security.Permissions;
using Unity;

namespace System.Diagnostics.Eventing.Reader
{
	// Token: 0x020003A9 RID: 937
	[HostProtection(SecurityAction.LinkDemand, MayLeakOnAbort = true)]
	[HostProtection(SecurityAction.LinkDemand, MayLeakOnAbort = true)]
	public class EventLogReader : IDisposable
	{
		// Token: 0x06001BD1 RID: 7121 RVA: 0x0000235B File Offset: 0x0000055B
		public EventLogReader(EventLogQuery eventQuery)
		{
			global::Unity.ThrowStub.ThrowNotSupportedException();
		}

		// Token: 0x06001BD2 RID: 7122 RVA: 0x0000235B File Offset: 0x0000055B
		[SecurityCritical]
		public EventLogReader(EventLogQuery eventQuery, EventBookmark bookmark)
		{
			global::Unity.ThrowStub.ThrowNotSupportedException();
		}

		// Token: 0x06001BD3 RID: 7123 RVA: 0x0000235B File Offset: 0x0000055B
		public EventLogReader(string path)
		{
			global::Unity.ThrowStub.ThrowNotSupportedException();
		}

		// Token: 0x06001BD4 RID: 7124 RVA: 0x0000235B File Offset: 0x0000055B
		public EventLogReader(string path, PathType pathType)
		{
			global::Unity.ThrowStub.ThrowNotSupportedException();
		}

		// Token: 0x170004FE RID: 1278
		// (get) Token: 0x06001BD5 RID: 7125 RVA: 0x0005A814 File Offset: 0x00058A14
		// (set) Token: 0x06001BD6 RID: 7126 RVA: 0x0000235B File Offset: 0x0000055B
		public int BatchSize
		{
			get
			{
				global::Unity.ThrowStub.ThrowNotSupportedException();
				return 0;
			}
			set
			{
				global::Unity.ThrowStub.ThrowNotSupportedException();
			}
		}

		// Token: 0x170004FF RID: 1279
		// (get) Token: 0x06001BD7 RID: 7127 RVA: 0x0005A6D7 File Offset: 0x000588D7
		public IList<EventLogStatus> LogStatus
		{
			[SecurityCritical]
			get
			{
				global::Unity.ThrowStub.ThrowNotSupportedException();
				return 0;
			}
		}

		// Token: 0x06001BD8 RID: 7128 RVA: 0x0000235B File Offset: 0x0000055B
		public void CancelReading()
		{
			global::Unity.ThrowStub.ThrowNotSupportedException();
		}

		// Token: 0x06001BD9 RID: 7129 RVA: 0x0000235B File Offset: 0x0000055B
		public void Dispose()
		{
			global::Unity.ThrowStub.ThrowNotSupportedException();
		}

		// Token: 0x06001BDA RID: 7130 RVA: 0x0000235B File Offset: 0x0000055B
		[SecuritySafeCritical]
		protected virtual void Dispose(bool disposing)
		{
			global::Unity.ThrowStub.ThrowNotSupportedException();
		}

		// Token: 0x06001BDB RID: 7131 RVA: 0x0005A05A File Offset: 0x0005825A
		public EventRecord ReadEvent()
		{
			global::Unity.ThrowStub.ThrowNotSupportedException();
			return null;
		}

		// Token: 0x06001BDC RID: 7132 RVA: 0x0005A05A File Offset: 0x0005825A
		[SecurityCritical]
		public EventRecord ReadEvent(TimeSpan timeout)
		{
			global::Unity.ThrowStub.ThrowNotSupportedException();
			return null;
		}

		// Token: 0x06001BDD RID: 7133 RVA: 0x0000235B File Offset: 0x0000055B
		public void Seek(EventBookmark bookmark)
		{
			global::Unity.ThrowStub.ThrowNotSupportedException();
		}

		// Token: 0x06001BDE RID: 7134 RVA: 0x0000235B File Offset: 0x0000055B
		[SecurityCritical]
		public void Seek(EventBookmark bookmark, long offset)
		{
			global::Unity.ThrowStub.ThrowNotSupportedException();
		}

		// Token: 0x06001BDF RID: 7135 RVA: 0x0000235B File Offset: 0x0000055B
		[SecurityCritical]
		public void Seek(SeekOrigin origin, long offset)
		{
			global::Unity.ThrowStub.ThrowNotSupportedException();
		}
	}
}
