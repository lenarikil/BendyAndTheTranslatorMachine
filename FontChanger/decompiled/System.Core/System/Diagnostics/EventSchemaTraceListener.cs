using System;
using System.Security.Permissions;
using Unity;

namespace System.Diagnostics
{
	// Token: 0x0200038A RID: 906
	[HostProtection(SecurityAction.LinkDemand, Synchronization = true)]
	[HostProtection(SecurityAction.LinkDemand, MayLeakOnAbort = true)]
	public class EventSchemaTraceListener : TextWriterTraceListener
	{
		// Token: 0x06001B2E RID: 6958 RVA: 0x0000235B File Offset: 0x0000055B
		public EventSchemaTraceListener(string fileName)
		{
			global::Unity.ThrowStub.ThrowNotSupportedException();
		}

		// Token: 0x06001B2F RID: 6959 RVA: 0x0000235B File Offset: 0x0000055B
		public EventSchemaTraceListener(string fileName, string name)
		{
			global::Unity.ThrowStub.ThrowNotSupportedException();
		}

		// Token: 0x06001B30 RID: 6960 RVA: 0x0000235B File Offset: 0x0000055B
		public EventSchemaTraceListener(string fileName, string name, int bufferSize)
		{
			global::Unity.ThrowStub.ThrowNotSupportedException();
		}

		// Token: 0x06001B31 RID: 6961 RVA: 0x0000235B File Offset: 0x0000055B
		public EventSchemaTraceListener(string fileName, string name, int bufferSize, TraceLogRetentionOption logRetentionOption)
		{
			global::Unity.ThrowStub.ThrowNotSupportedException();
		}

		// Token: 0x06001B32 RID: 6962 RVA: 0x0000235B File Offset: 0x0000055B
		public EventSchemaTraceListener(string fileName, string name, int bufferSize, TraceLogRetentionOption logRetentionOption, long maximumFileSize)
		{
			global::Unity.ThrowStub.ThrowNotSupportedException();
		}

		// Token: 0x06001B33 RID: 6963 RVA: 0x0000235B File Offset: 0x0000055B
		public EventSchemaTraceListener(string fileName, string name, int bufferSize, TraceLogRetentionOption logRetentionOption, long maximumFileSize, int maximumNumberOfFiles)
		{
			global::Unity.ThrowStub.ThrowNotSupportedException();
		}

		// Token: 0x170004C6 RID: 1222
		// (get) Token: 0x06001B34 RID: 6964 RVA: 0x0005A294 File Offset: 0x00058494
		public int BufferSize
		{
			get
			{
				global::Unity.ThrowStub.ThrowNotSupportedException();
				return 0;
			}
		}

		// Token: 0x170004C7 RID: 1223
		// (get) Token: 0x06001B35 RID: 6965 RVA: 0x0005A2B0 File Offset: 0x000584B0
		public long MaximumFileSize
		{
			get
			{
				global::Unity.ThrowStub.ThrowNotSupportedException();
				return 0L;
			}
		}

		// Token: 0x170004C8 RID: 1224
		// (get) Token: 0x06001B36 RID: 6966 RVA: 0x0005A2CC File Offset: 0x000584CC
		public int MaximumNumberOfFiles
		{
			get
			{
				global::Unity.ThrowStub.ThrowNotSupportedException();
				return 0;
			}
		}

		// Token: 0x170004C9 RID: 1225
		// (get) Token: 0x06001B37 RID: 6967 RVA: 0x0005A2E8 File Offset: 0x000584E8
		public TraceLogRetentionOption TraceLogRetentionOption
		{
			get
			{
				global::Unity.ThrowStub.ThrowNotSupportedException();
				return TraceLogRetentionOption.UnlimitedSequentialFiles;
			}
		}
	}
}
