using System;
using System.IO;
using System.Net.Mime;
using System.Text;

namespace System.Net.Mail
{
	// Token: 0x020007F7 RID: 2039
	public class AlternateView : AttachmentBase
	{
		// Token: 0x0600412D RID: 16685 RVA: 0x000DF96D File Offset: 0x000DDB6D
		public AlternateView(string fileName)
			: base(fileName)
		{
			if (fileName == null)
			{
				throw new ArgumentNullException();
			}
		}

		// Token: 0x0600412E RID: 16686 RVA: 0x000DF98A File Offset: 0x000DDB8A
		public AlternateView(string fileName, ContentType contentType)
			: base(fileName, contentType)
		{
			if (fileName == null)
			{
				throw new ArgumentNullException();
			}
		}

		// Token: 0x0600412F RID: 16687 RVA: 0x000DF9A8 File Offset: 0x000DDBA8
		public AlternateView(string fileName, string mediaType)
			: base(fileName, mediaType)
		{
			if (fileName == null)
			{
				throw new ArgumentNullException();
			}
		}

		// Token: 0x06004130 RID: 16688 RVA: 0x000DF9C6 File Offset: 0x000DDBC6
		public AlternateView(Stream contentStream)
			: base(contentStream)
		{
		}

		// Token: 0x06004131 RID: 16689 RVA: 0x000DF9DA File Offset: 0x000DDBDA
		public AlternateView(Stream contentStream, string mediaType)
			: base(contentStream, mediaType)
		{
		}

		// Token: 0x06004132 RID: 16690 RVA: 0x000DF9EF File Offset: 0x000DDBEF
		public AlternateView(Stream contentStream, ContentType contentType)
			: base(contentStream, contentType)
		{
		}

		// Token: 0x17000EA7 RID: 3751
		// (get) Token: 0x06004133 RID: 16691 RVA: 0x000DFA04 File Offset: 0x000DDC04
		// (set) Token: 0x06004134 RID: 16692 RVA: 0x000DFA0C File Offset: 0x000DDC0C
		public Uri BaseUri
		{
			get
			{
				return this.baseUri;
			}
			set
			{
				this.baseUri = value;
			}
		}

		// Token: 0x17000EA8 RID: 3752
		// (get) Token: 0x06004135 RID: 16693 RVA: 0x000DFA15 File Offset: 0x000DDC15
		public LinkedResourceCollection LinkedResources
		{
			get
			{
				return this.linkedResources;
			}
		}

		// Token: 0x06004136 RID: 16694 RVA: 0x000DFA1D File Offset: 0x000DDC1D
		public static AlternateView CreateAlternateViewFromString(string content)
		{
			if (content == null)
			{
				throw new ArgumentNullException();
			}
			return new AlternateView(new MemoryStream(Encoding.UTF8.GetBytes(content)))
			{
				TransferEncoding = TransferEncoding.QuotedPrintable
			};
		}

		// Token: 0x06004137 RID: 16695 RVA: 0x000DFA44 File Offset: 0x000DDC44
		public static AlternateView CreateAlternateViewFromString(string content, ContentType contentType)
		{
			if (content == null)
			{
				throw new ArgumentNullException("content");
			}
			return new AlternateView(new MemoryStream(((contentType.CharSet != null) ? Encoding.GetEncoding(contentType.CharSet) : Encoding.UTF8).GetBytes(content)), contentType)
			{
				TransferEncoding = TransferEncoding.QuotedPrintable
			};
		}

		// Token: 0x06004138 RID: 16696 RVA: 0x000DFA94 File Offset: 0x000DDC94
		public static AlternateView CreateAlternateViewFromString(string content, Encoding contentEncoding, string mediaType)
		{
			if (content == null)
			{
				throw new ArgumentNullException("content");
			}
			if (contentEncoding == null)
			{
				contentEncoding = Encoding.UTF8;
			}
			return new AlternateView(new MemoryStream(contentEncoding.GetBytes(content)), new ContentType
			{
				MediaType = mediaType,
				CharSet = contentEncoding.HeaderName
			})
			{
				TransferEncoding = TransferEncoding.QuotedPrintable
			};
		}

		// Token: 0x06004139 RID: 16697 RVA: 0x000DFAEC File Offset: 0x000DDCEC
		protected override void Dispose(bool disposing)
		{
			if (disposing)
			{
				foreach (LinkedResource linkedResource in this.linkedResources)
				{
					linkedResource.Dispose();
				}
			}
			base.Dispose(disposing);
		}

		// Token: 0x0400271C RID: 10012
		private Uri baseUri;

		// Token: 0x0400271D RID: 10013
		private LinkedResourceCollection linkedResources = new LinkedResourceCollection();
	}
}
