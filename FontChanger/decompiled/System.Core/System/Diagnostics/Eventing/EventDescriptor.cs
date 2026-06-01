using System;
using System.Runtime.InteropServices;
using System.Security.Permissions;
using Unity;

namespace System.Diagnostics.Eventing
{
	// Token: 0x02000393 RID: 915
	[HostProtection(SecurityAction.LinkDemand, MayLeakOnAbort = true)]
	[StructLayout(LayoutKind.Explicit, Size = 16)]
	public struct EventDescriptor
	{
		// Token: 0x06001B50 RID: 6992 RVA: 0x0000235B File Offset: 0x0000055B
		public EventDescriptor(int id, byte version, byte channel, byte level, byte opcode, int task, long keywords)
		{
			global::Unity.ThrowStub.ThrowNotSupportedException();
		}

		// Token: 0x170004CF RID: 1231
		// (get) Token: 0x06001B51 RID: 6993 RVA: 0x0005A33C File Offset: 0x0005853C
		public byte Channel
		{
			get
			{
				global::Unity.ThrowStub.ThrowNotSupportedException();
				return 0;
			}
		}

		// Token: 0x170004D0 RID: 1232
		// (get) Token: 0x06001B52 RID: 6994 RVA: 0x0005A358 File Offset: 0x00058558
		public int EventId
		{
			get
			{
				global::Unity.ThrowStub.ThrowNotSupportedException();
				return 0;
			}
		}

		// Token: 0x170004D1 RID: 1233
		// (get) Token: 0x06001B53 RID: 6995 RVA: 0x0005A374 File Offset: 0x00058574
		public long Keywords
		{
			get
			{
				global::Unity.ThrowStub.ThrowNotSupportedException();
				return 0L;
			}
		}

		// Token: 0x170004D2 RID: 1234
		// (get) Token: 0x06001B54 RID: 6996 RVA: 0x0005A390 File Offset: 0x00058590
		public byte Level
		{
			get
			{
				global::Unity.ThrowStub.ThrowNotSupportedException();
				return 0;
			}
		}

		// Token: 0x170004D3 RID: 1235
		// (get) Token: 0x06001B55 RID: 6997 RVA: 0x0005A3AC File Offset: 0x000585AC
		public byte Opcode
		{
			get
			{
				global::Unity.ThrowStub.ThrowNotSupportedException();
				return 0;
			}
		}

		// Token: 0x170004D4 RID: 1236
		// (get) Token: 0x06001B56 RID: 6998 RVA: 0x0005A3C8 File Offset: 0x000585C8
		public int Task
		{
			get
			{
				global::Unity.ThrowStub.ThrowNotSupportedException();
				return 0;
			}
		}

		// Token: 0x170004D5 RID: 1237
		// (get) Token: 0x06001B57 RID: 6999 RVA: 0x0005A3E4 File Offset: 0x000585E4
		public byte Version
		{
			get
			{
				global::Unity.ThrowStub.ThrowNotSupportedException();
				return 0;
			}
		}
	}
}
