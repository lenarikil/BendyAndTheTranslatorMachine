using System;
using System.Data.Common;
using System.Runtime.Serialization;
using System.Security.Permissions;

namespace System.Data.OleDb
{
	// Token: 0x02000166 RID: 358
	[MonoTODO("OleDb is not implemented.")]
	public sealed class OleDbException : DbException
	{
		// Token: 0x06001363 RID: 4963 RVA: 0x0005ADDE File Offset: 0x00058FDE
		internal OleDbException()
		{
		}

		// Token: 0x1700033B RID: 827
		// (get) Token: 0x06001364 RID: 4964 RVA: 0x0005ABF4 File Offset: 0x00058DF4
		public override int ErrorCode
		{
			get
			{
				throw ADP.OleDb();
			}
		}

		// Token: 0x1700033C RID: 828
		// (get) Token: 0x06001365 RID: 4965 RVA: 0x0005ABF4 File Offset: 0x00058DF4
		public OleDbErrorCollection Errors
		{
			get
			{
				throw ADP.OleDb();
			}
		}

		// Token: 0x06001366 RID: 4966 RVA: 0x0005ABF4 File Offset: 0x00058DF4
		[SecurityPermission(SecurityAction.LinkDemand, Flags = SecurityPermissionFlag.SerializationFormatter)]
		public override void GetObjectData(SerializationInfo si, StreamingContext context)
		{
			throw ADP.OleDb();
		}
	}
}
