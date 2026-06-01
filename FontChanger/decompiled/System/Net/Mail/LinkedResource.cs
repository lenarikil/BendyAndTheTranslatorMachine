using System;
using System.IO;
using System.Net.Mime;
using System.Text;

namespace System.Net.Mail
{
	// Token: 0x020007FE RID: 2046
	public class LinkedResource : AttachmentBase
	{
		// Token: 0x06004167 RID: 16743 RVA: 0x000E21A3 File Offset: 0x000E03A3
		public LinkedResource(string fileName)
			: base(fileName)
		{
			if (fileName == null)
			{
				throw new ArgumentNullException();
			}
		}

		// Token: 0x06004168 RID: 16744 RVA: 0x000E21B5 File Offset: 0x000E03B5
		public LinkedResource(string fileName, ContentType contentType)
			: base(fileName, contentType)
		{
			if (fileName == null)
			{
				throw new ArgumentNullException();
			}
		}

		// Token: 0x06004169 RID: 16745 RVA: 0x000E21C8 File Offset: 0x000E03C8
		public LinkedResource(string fileName, string mediaType)
			: base(fileName, mediaType)
		{
			if (fileName == null)
			{
				throw new ArgumentNullException();
			}
		}

		// Token: 0x0600416A RID: 16746 RVA: 0x000E21DB File Offset: 0x000E03DB
		public LinkedResource(Stream contentStream)
			: base(contentStream)
		{
			if (contentStream == null)
			{
				throw new ArgumentNullException();
			}
		}

		// Token: 0x0600416B RID: 16747 RVA: 0x000E21ED File Offset: 0x000E03ED
		public LinkedResource(Stream contentStream, ContentType contentType)
			: base(contentStream, contentType)
		{
			if (contentStream == null)
			{
				throw new ArgumentNullException();
			}
		}

		// Token: 0x0600416C RID: 16748 RVA: 0x000E2200 File Offset: 0x000E0400
		public LinkedResource(Stream contentStream, string mediaType)
			: base(contentStream, mediaType)
		{
			if (contentStream == null)
			{
				throw new ArgumentNullException();
			}
		}

		// Token: 0x17000EB0 RID: 3760
		// (get) Token: 0x0600416D RID: 16749 RVA: 0x000E2213 File Offset: 0x000E0413
		// (set) Token: 0x0600416E RID: 16750 RVA: 0x000E221B File Offset: 0x000E041B
		public Uri ContentLink
		{
			get
			{
				return this.contentLink;
			}
			set
			{
				this.contentLink = value;
			}
		}

		// Token: 0x0600416F RID: 16751 RVA: 0x000E2224 File Offset: 0x000E0424
		public static LinkedResource CreateLinkedResourceFromString(string content)
		{
			if (content == null)
			{
				throw new ArgumentNullException();
			}
			return new LinkedResource(new MemoryStream(Encoding.Default.GetBytes(content)))
			{
				TransferEncoding = TransferEncoding.QuotedPrintable
			};
		}

		// Token: 0x06004170 RID: 16752 RVA: 0x000E224B File Offset: 0x000E044B
		public static LinkedResource CreateLinkedResourceFromString(string content, ContentType contentType)
		{
			if (content == null)
			{
				throw new ArgumentNullException();
			}
			return new LinkedResource(new MemoryStream(Encoding.Default.GetBytes(content)), contentType)
			{
				TransferEncoding = TransferEncoding.QuotedPrintable
			};
		}

		// Token: 0x06004171 RID: 16753 RVA: 0x000E2273 File Offset: 0x000E0473
		public static LinkedResource CreateLinkedResourceFromString(string content, Encoding contentEncoding, string mediaType)
		{
			if (content == null)
			{
				throw new ArgumentNullException();
			}
			return new LinkedResource(new MemoryStream(contentEncoding.GetBytes(content)), mediaType)
			{
				TransferEncoding = TransferEncoding.QuotedPrintable
			};
		}

		// Token: 0x0400272B RID: 10027
		private Uri contentLink;
	}
}
