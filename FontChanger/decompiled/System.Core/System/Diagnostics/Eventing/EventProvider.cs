using System;
using System.Security;
using System.Security.Permissions;
using Unity;

namespace System.Diagnostics.Eventing
{
	// Token: 0x02000394 RID: 916
	[HostProtection(SecurityAction.LinkDemand, MayLeakOnAbort = true)]
	public class EventProvider : IDisposable
	{
		// Token: 0x06001B58 RID: 7000 RVA: 0x0000235B File Offset: 0x0000055B
		[SecuritySafeCritical]
		[PermissionSet(SecurityAction.Demand, Unrestricted = true)]
		public EventProvider(Guid providerGuid)
		{
			global::Unity.ThrowStub.ThrowNotSupportedException();
		}

		// Token: 0x06001B59 RID: 7001 RVA: 0x0000235B File Offset: 0x0000055B
		public virtual void Close()
		{
			global::Unity.ThrowStub.ThrowNotSupportedException();
		}

		// Token: 0x06001B5A RID: 7002 RVA: 0x0005A400 File Offset: 0x00058600
		[SecurityCritical]
		public static Guid CreateActivityId()
		{
			global::Unity.ThrowStub.ThrowNotSupportedException();
			return default(Guid);
		}

		// Token: 0x06001B5B RID: 7003 RVA: 0x0000235B File Offset: 0x0000055B
		public void Dispose()
		{
			global::Unity.ThrowStub.ThrowNotSupportedException();
		}

		// Token: 0x06001B5C RID: 7004 RVA: 0x0000235B File Offset: 0x0000055B
		[SecuritySafeCritical]
		protected virtual void Dispose(bool disposing)
		{
			global::Unity.ThrowStub.ThrowNotSupportedException();
		}

		// Token: 0x06001B5D RID: 7005 RVA: 0x0005A41C File Offset: 0x0005861C
		public static EventProvider.WriteEventErrorCode GetLastWriteEventError()
		{
			global::Unity.ThrowStub.ThrowNotSupportedException();
			return EventProvider.WriteEventErrorCode.NoError;
		}

		// Token: 0x06001B5E RID: 7006 RVA: 0x0005A438 File Offset: 0x00058638
		public bool IsEnabled()
		{
			global::Unity.ThrowStub.ThrowNotSupportedException();
			return default(bool);
		}

		// Token: 0x06001B5F RID: 7007 RVA: 0x0005A454 File Offset: 0x00058654
		public bool IsEnabled(byte level, long keywords)
		{
			global::Unity.ThrowStub.ThrowNotSupportedException();
			return default(bool);
		}

		// Token: 0x06001B60 RID: 7008 RVA: 0x0000235B File Offset: 0x0000055B
		[SecurityCritical]
		public static void SetActivityId(ref Guid id)
		{
			global::Unity.ThrowStub.ThrowNotSupportedException();
		}

		// Token: 0x06001B61 RID: 7009 RVA: 0x0005A470 File Offset: 0x00058670
		[SecurityCritical]
		protected bool WriteEvent(ref EventDescriptor eventDescriptor, int dataCount, IntPtr data)
		{
			global::Unity.ThrowStub.ThrowNotSupportedException();
			return default(bool);
		}

		// Token: 0x06001B62 RID: 7010 RVA: 0x0005A48C File Offset: 0x0005868C
		public bool WriteEvent(ref EventDescriptor eventDescriptor, object[] eventPayload)
		{
			global::Unity.ThrowStub.ThrowNotSupportedException();
			return default(bool);
		}

		// Token: 0x06001B63 RID: 7011 RVA: 0x0005A4A8 File Offset: 0x000586A8
		[SecurityCritical]
		public bool WriteEvent(ref EventDescriptor eventDescriptor, string data)
		{
			global::Unity.ThrowStub.ThrowNotSupportedException();
			return default(bool);
		}

		// Token: 0x06001B64 RID: 7012 RVA: 0x0005A4C4 File Offset: 0x000586C4
		public bool WriteMessageEvent(string eventMessage)
		{
			global::Unity.ThrowStub.ThrowNotSupportedException();
			return default(bool);
		}

		// Token: 0x06001B65 RID: 7013 RVA: 0x0005A4E0 File Offset: 0x000586E0
		[SecurityCritical]
		public bool WriteMessageEvent(string eventMessage, byte eventLevel, long eventKeywords)
		{
			global::Unity.ThrowStub.ThrowNotSupportedException();
			return default(bool);
		}

		// Token: 0x06001B66 RID: 7014 RVA: 0x0005A4FC File Offset: 0x000586FC
		[SecurityCritical]
		protected bool WriteTransferEvent(ref EventDescriptor eventDescriptor, Guid relatedActivityId, int dataCount, IntPtr data)
		{
			global::Unity.ThrowStub.ThrowNotSupportedException();
			return default(bool);
		}

		// Token: 0x06001B67 RID: 7015 RVA: 0x0005A518 File Offset: 0x00058718
		[SecurityCritical]
		public bool WriteTransferEvent(ref EventDescriptor eventDescriptor, Guid relatedActivityId, object[] eventPayload)
		{
			global::Unity.ThrowStub.ThrowNotSupportedException();
			return default(bool);
		}

		// Token: 0x02000395 RID: 917
		public enum WriteEventErrorCode
		{
			// Token: 0x04000D3F RID: 3391
			EventTooBig = 2,
			// Token: 0x04000D40 RID: 3392
			NoError = 0,
			// Token: 0x04000D41 RID: 3393
			NoFreeBuffers
		}
	}
}
