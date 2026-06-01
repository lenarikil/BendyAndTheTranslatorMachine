using System;

namespace System.Net.Sockets
{
	// Token: 0x020007B0 RID: 1968
	public class SendPacketsElement
	{
		// Token: 0x06003EBA RID: 16058 RVA: 0x0000219B File Offset: 0x0000039B
		private SendPacketsElement()
		{
		}

		// Token: 0x06003EBB RID: 16059 RVA: 0x000D69A0 File Offset: 0x000D4BA0
		public SendPacketsElement(string filepath)
			: this(filepath, 0, 0, false)
		{
		}

		// Token: 0x06003EBC RID: 16060 RVA: 0x000D69AC File Offset: 0x000D4BAC
		public SendPacketsElement(string filepath, int offset, int count)
			: this(filepath, offset, count, false)
		{
		}

		// Token: 0x06003EBD RID: 16061 RVA: 0x000D69B8 File Offset: 0x000D4BB8
		public SendPacketsElement(string filepath, int offset, int count, bool endOfPacket)
		{
			if (filepath == null)
			{
				throw new ArgumentNullException("filepath");
			}
			if (offset < 0)
			{
				throw new ArgumentOutOfRangeException("offset");
			}
			if (count < 0)
			{
				throw new ArgumentOutOfRangeException("count");
			}
			this.Initialize(filepath, null, offset, count, endOfPacket);
		}

		// Token: 0x06003EBE RID: 16062 RVA: 0x000D69F8 File Offset: 0x000D4BF8
		public SendPacketsElement(byte[] buffer)
			: this(buffer, 0, (buffer != null) ? buffer.Length : 0, false)
		{
		}

		// Token: 0x06003EBF RID: 16063 RVA: 0x000D6A0C File Offset: 0x000D4C0C
		public SendPacketsElement(byte[] buffer, int offset, int count)
			: this(buffer, offset, count, false)
		{
		}

		// Token: 0x06003EC0 RID: 16064 RVA: 0x000D6A18 File Offset: 0x000D4C18
		public SendPacketsElement(byte[] buffer, int offset, int count, bool endOfPacket)
		{
			if (buffer == null)
			{
				throw new ArgumentNullException("buffer");
			}
			if (offset < 0 || offset > buffer.Length)
			{
				throw new ArgumentOutOfRangeException("offset");
			}
			if (count < 0 || count > buffer.Length - offset)
			{
				throw new ArgumentOutOfRangeException("count");
			}
			this.Initialize(null, buffer, offset, count, endOfPacket);
		}

		// Token: 0x06003EC1 RID: 16065 RVA: 0x000D6A71 File Offset: 0x000D4C71
		private void Initialize(string filePath, byte[] buffer, int offset, int count, bool endOfPacket)
		{
			this.m_FilePath = filePath;
			this.m_Buffer = buffer;
			this.m_Offset = offset;
			this.m_Count = count;
			this.m_endOfPacket = endOfPacket;
		}

		// Token: 0x17000E38 RID: 3640
		// (get) Token: 0x06003EC2 RID: 16066 RVA: 0x000D6A98 File Offset: 0x000D4C98
		public string FilePath
		{
			get
			{
				return this.m_FilePath;
			}
		}

		// Token: 0x17000E39 RID: 3641
		// (get) Token: 0x06003EC3 RID: 16067 RVA: 0x000D6AA0 File Offset: 0x000D4CA0
		public byte[] Buffer
		{
			get
			{
				return this.m_Buffer;
			}
		}

		// Token: 0x17000E3A RID: 3642
		// (get) Token: 0x06003EC4 RID: 16068 RVA: 0x000D6AA8 File Offset: 0x000D4CA8
		public int Count
		{
			get
			{
				return this.m_Count;
			}
		}

		// Token: 0x17000E3B RID: 3643
		// (get) Token: 0x06003EC5 RID: 16069 RVA: 0x000D6AB0 File Offset: 0x000D4CB0
		public int Offset
		{
			get
			{
				return this.m_Offset;
			}
		}

		// Token: 0x17000E3C RID: 3644
		// (get) Token: 0x06003EC6 RID: 16070 RVA: 0x000D6AB8 File Offset: 0x000D4CB8
		public bool EndOfPacket
		{
			get
			{
				return this.m_endOfPacket;
			}
		}

		// Token: 0x0400252B RID: 9515
		internal string m_FilePath;

		// Token: 0x0400252C RID: 9516
		internal byte[] m_Buffer;

		// Token: 0x0400252D RID: 9517
		internal int m_Offset;

		// Token: 0x0400252E RID: 9518
		internal int m_Count;

		// Token: 0x0400252F RID: 9519
		private bool m_endOfPacket;
	}
}
