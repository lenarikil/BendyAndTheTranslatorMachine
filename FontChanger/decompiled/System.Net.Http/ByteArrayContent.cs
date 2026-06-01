using System;
using System.IO;
using System.Threading.Tasks;

namespace System.Net.Http
{
	// Token: 0x02000012 RID: 18
	public class ByteArrayContent : HttpContent
	{
		// Token: 0x060000C1 RID: 193 RVA: 0x00003B03 File Offset: 0x00001D03
		public ByteArrayContent(byte[] content)
		{
			if (content == null)
			{
				throw new ArgumentNullException("content");
			}
			this.content = content;
			this.count = content.Length;
		}

		// Token: 0x060000C2 RID: 194 RVA: 0x00003B2C File Offset: 0x00001D2C
		public ByteArrayContent(byte[] content, int offset, int count)
			: this(content)
		{
			if (offset < 0 || offset > this.count)
			{
				throw new ArgumentOutOfRangeException("offset");
			}
			if (count < 0 || count > this.count - offset)
			{
				throw new ArgumentOutOfRangeException("count");
			}
			this.offset = offset;
			this.count = count;
		}

		// Token: 0x060000C3 RID: 195 RVA: 0x00003B80 File Offset: 0x00001D80
		protected override Task<Stream> CreateContentReadStreamAsync()
		{
			return Task.FromResult<Stream>(new MemoryStream(this.content, this.offset, this.count));
		}

		// Token: 0x060000C4 RID: 196 RVA: 0x00003B9E File Offset: 0x00001D9E
		protected override Task SerializeToStreamAsync(Stream stream, TransportContext context)
		{
			return stream.WriteAsync(this.content, this.offset, this.count);
		}

		// Token: 0x060000C5 RID: 197 RVA: 0x00003BB8 File Offset: 0x00001DB8
		protected internal override bool TryComputeLength(out long length)
		{
			length = (long)this.count;
			return true;
		}

		// Token: 0x0400004B RID: 75
		private readonly byte[] content;

		// Token: 0x0400004C RID: 76
		private readonly int offset;

		// Token: 0x0400004D RID: 77
		private readonly int count;
	}
}
