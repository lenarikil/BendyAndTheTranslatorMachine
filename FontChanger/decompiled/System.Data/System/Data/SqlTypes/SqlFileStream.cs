using System;
using System.IO;
using System.Runtime.InteropServices;
using Unity;

namespace System.Data.SqlTypes
{
	// Token: 0x020003EB RID: 1003
	public sealed class SqlFileStream : Stream
	{
		// Token: 0x06002F70 RID: 12144 RVA: 0x000108A6 File Offset: 0x0000EAA6
		public SqlFileStream(string path, byte[] transactionContext, FileAccess access)
		{
			global::Unity.ThrowStub.ThrowNotSupportedException();
		}

		// Token: 0x06002F71 RID: 12145 RVA: 0x000108A6 File Offset: 0x0000EAA6
		public SqlFileStream(string path, byte[] transactionContext, FileAccess access, FileOptions options, long allocationSize)
		{
			global::Unity.ThrowStub.ThrowNotSupportedException();
		}

		// Token: 0x170007D8 RID: 2008
		// (get) Token: 0x06002F72 RID: 12146 RVA: 0x000CB9B4 File Offset: 0x000C9BB4
		public override bool CanRead
		{
			get
			{
				global::Unity.ThrowStub.ThrowNotSupportedException();
				return default(bool);
			}
		}

		// Token: 0x170007D9 RID: 2009
		// (get) Token: 0x06002F73 RID: 12147 RVA: 0x000CB9D0 File Offset: 0x000C9BD0
		public override bool CanSeek
		{
			get
			{
				global::Unity.ThrowStub.ThrowNotSupportedException();
				return default(bool);
			}
		}

		// Token: 0x170007DA RID: 2010
		// (get) Token: 0x06002F74 RID: 12148 RVA: 0x000CB9EC File Offset: 0x000C9BEC
		public override bool CanWrite
		{
			get
			{
				global::Unity.ThrowStub.ThrowNotSupportedException();
				return default(bool);
			}
		}

		// Token: 0x170007DB RID: 2011
		// (get) Token: 0x06002F75 RID: 12149 RVA: 0x000CBA08 File Offset: 0x000C9C08
		public override long Length
		{
			get
			{
				global::Unity.ThrowStub.ThrowNotSupportedException();
				return 0L;
			}
		}

		// Token: 0x170007DC RID: 2012
		// (get) Token: 0x06002F76 RID: 12150 RVA: 0x00060C51 File Offset: 0x0005EE51
		public string Name
		{
			get
			{
				global::Unity.ThrowStub.ThrowNotSupportedException();
				return null;
			}
		}

		// Token: 0x170007DD RID: 2013
		// (get) Token: 0x06002F77 RID: 12151 RVA: 0x000CBA24 File Offset: 0x000C9C24
		// (set) Token: 0x06002F78 RID: 12152 RVA: 0x000108A6 File Offset: 0x0000EAA6
		public override long Position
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

		// Token: 0x170007DE RID: 2014
		// (get) Token: 0x06002F79 RID: 12153 RVA: 0x00060C51 File Offset: 0x0005EE51
		public byte[] TransactionContext
		{
			get
			{
				global::Unity.ThrowStub.ThrowNotSupportedException();
				return null;
			}
		}

		// Token: 0x06002F7A RID: 12154 RVA: 0x000108A6 File Offset: 0x0000EAA6
		public override void Flush()
		{
			global::Unity.ThrowStub.ThrowNotSupportedException();
		}

		// Token: 0x06002F7B RID: 12155 RVA: 0x000CBA40 File Offset: 0x000C9C40
		public override int Read([In] [Out] byte[] buffer, int offset, int count)
		{
			global::Unity.ThrowStub.ThrowNotSupportedException();
			return 0;
		}

		// Token: 0x06002F7C RID: 12156 RVA: 0x000CBA5C File Offset: 0x000C9C5C
		public override long Seek(long offset, SeekOrigin origin)
		{
			global::Unity.ThrowStub.ThrowNotSupportedException();
			return 0L;
		}

		// Token: 0x06002F7D RID: 12157 RVA: 0x000108A6 File Offset: 0x0000EAA6
		public override void SetLength(long value)
		{
			global::Unity.ThrowStub.ThrowNotSupportedException();
		}

		// Token: 0x06002F7E RID: 12158 RVA: 0x000108A6 File Offset: 0x0000EAA6
		public override void Write(byte[] buffer, int offset, int count)
		{
			global::Unity.ThrowStub.ThrowNotSupportedException();
		}
	}
}
