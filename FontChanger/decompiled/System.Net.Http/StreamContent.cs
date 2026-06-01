using System;
using System.IO;
using System.Threading;
using System.Threading.Tasks;

namespace System.Net.Http
{
	// Token: 0x02000031 RID: 49
	public class StreamContent : HttpContent
	{
		// Token: 0x0600018C RID: 396 RVA: 0x00006912 File Offset: 0x00004B12
		public StreamContent(Stream content)
			: this(content, 16384)
		{
		}

		// Token: 0x0600018D RID: 397 RVA: 0x00006920 File Offset: 0x00004B20
		public StreamContent(Stream content, int bufferSize)
		{
			if (content == null)
			{
				throw new ArgumentNullException("content");
			}
			if (bufferSize <= 0)
			{
				throw new ArgumentOutOfRangeException("bufferSize");
			}
			this.content = content;
			this.bufferSize = bufferSize;
			if (content.CanSeek)
			{
				this.startPosition = content.Position;
			}
		}

		// Token: 0x0600018E RID: 398 RVA: 0x00006972 File Offset: 0x00004B72
		internal StreamContent(Stream content, CancellationToken cancellationToken)
			: this(content)
		{
			this.cancellationToken = cancellationToken;
		}

		// Token: 0x0600018F RID: 399 RVA: 0x00006982 File Offset: 0x00004B82
		protected override Task<Stream> CreateContentReadStreamAsync()
		{
			return Task.FromResult<Stream>(this.content);
		}

		// Token: 0x06000190 RID: 400 RVA: 0x0000698F File Offset: 0x00004B8F
		protected override void Dispose(bool disposing)
		{
			if (disposing)
			{
				this.content.Dispose();
			}
			base.Dispose(disposing);
		}

		// Token: 0x06000191 RID: 401 RVA: 0x000069A8 File Offset: 0x00004BA8
		protected override Task SerializeToStreamAsync(Stream stream, TransportContext context)
		{
			if (this.contentCopied)
			{
				if (!this.content.CanSeek)
				{
					throw new InvalidOperationException("The stream was already consumed. It cannot be read again.");
				}
				this.content.Seek(this.startPosition, SeekOrigin.Begin);
			}
			else
			{
				this.contentCopied = true;
			}
			return this.content.CopyToAsync(stream, this.bufferSize, this.cancellationToken);
		}

		// Token: 0x06000192 RID: 402 RVA: 0x00006A09 File Offset: 0x00004C09
		protected internal override bool TryComputeLength(out long length)
		{
			if (!this.content.CanSeek)
			{
				length = 0L;
				return false;
			}
			length = this.content.Length - this.startPosition;
			return true;
		}

		// Token: 0x040000D4 RID: 212
		private readonly Stream content;

		// Token: 0x040000D5 RID: 213
		private readonly int bufferSize;

		// Token: 0x040000D6 RID: 214
		private readonly CancellationToken cancellationToken;

		// Token: 0x040000D7 RID: 215
		private readonly long startPosition;

		// Token: 0x040000D8 RID: 216
		private bool contentCopied;
	}
}
