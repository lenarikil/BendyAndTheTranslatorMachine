using System;
using System.Security;
using System.Security.Permissions;
using Unity;

namespace System.Diagnostics.Eventing.Reader
{
	// Token: 0x020003AF RID: 943
	[HostProtection(SecurityAction.LinkDemand, MayLeakOnAbort = true)]
	public class EventLogWatcher : IDisposable
	{
		// Token: 0x06001C27 RID: 7207 RVA: 0x0000235B File Offset: 0x0000055B
		public EventLogWatcher(EventLogQuery eventQuery)
		{
			global::Unity.ThrowStub.ThrowNotSupportedException();
		}

		// Token: 0x06001C28 RID: 7208 RVA: 0x0000235B File Offset: 0x0000055B
		public EventLogWatcher(EventLogQuery eventQuery, EventBookmark bookmark)
		{
			global::Unity.ThrowStub.ThrowNotSupportedException();
		}

		// Token: 0x06001C29 RID: 7209 RVA: 0x0000235B File Offset: 0x0000055B
		public EventLogWatcher(EventLogQuery eventQuery, EventBookmark bookmark, bool readExistingEvents)
		{
			global::Unity.ThrowStub.ThrowNotSupportedException();
		}

		// Token: 0x06001C2A RID: 7210 RVA: 0x0000235B File Offset: 0x0000055B
		public EventLogWatcher(string path)
		{
			global::Unity.ThrowStub.ThrowNotSupportedException();
		}

		// Token: 0x17000535 RID: 1333
		// (get) Token: 0x06001C2B RID: 7211 RVA: 0x0005A9D4 File Offset: 0x00058BD4
		// (set) Token: 0x06001C2C RID: 7212 RVA: 0x0000235B File Offset: 0x0000055B
		public bool Enabled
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

		// Token: 0x14000002 RID: 2
		// (add) Token: 0x06001C2D RID: 7213 RVA: 0x0000235B File Offset: 0x0000055B
		// (remove) Token: 0x06001C2E RID: 7214 RVA: 0x0000235B File Offset: 0x0000055B
		public event EventHandler<EventRecordWrittenEventArgs> EventRecordWritten
		{
			add
			{
				global::Unity.ThrowStub.ThrowNotSupportedException();
			}
			remove
			{
				global::Unity.ThrowStub.ThrowNotSupportedException();
			}
		}

		// Token: 0x06001C2F RID: 7215 RVA: 0x0000235B File Offset: 0x0000055B
		public void Dispose()
		{
			global::Unity.ThrowStub.ThrowNotSupportedException();
		}

		// Token: 0x06001C30 RID: 7216 RVA: 0x0000235B File Offset: 0x0000055B
		[SecuritySafeCritical]
		protected virtual void Dispose(bool disposing)
		{
			global::Unity.ThrowStub.ThrowNotSupportedException();
		}
	}
}
