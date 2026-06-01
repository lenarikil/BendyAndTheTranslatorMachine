using System;
using System.IO;
using System.Net.Mime;
using System.Text;

namespace System.Net.Mail
{
	// Token: 0x020007F9 RID: 2041
	public class Attachment : AttachmentBase
	{
		// Token: 0x06004140 RID: 16704 RVA: 0x000DFB6D File Offset: 0x000DDD6D
		public Attachment(string fileName)
			: base(fileName)
		{
			this.InitName(fileName);
		}

		// Token: 0x06004141 RID: 16705 RVA: 0x000DFB88 File Offset: 0x000DDD88
		public Attachment(string fileName, string mediaType)
			: base(fileName, mediaType)
		{
			this.InitName(fileName);
		}

		// Token: 0x06004142 RID: 16706 RVA: 0x000DFBA4 File Offset: 0x000DDDA4
		public Attachment(string fileName, ContentType contentType)
			: base(fileName, contentType)
		{
			this.InitName(fileName);
		}

		// Token: 0x06004143 RID: 16707 RVA: 0x000DFBC0 File Offset: 0x000DDDC0
		public Attachment(Stream contentStream, ContentType contentType)
			: base(contentStream, contentType)
		{
		}

		// Token: 0x06004144 RID: 16708 RVA: 0x000DFBD5 File Offset: 0x000DDDD5
		public Attachment(Stream contentStream, string name)
			: base(contentStream)
		{
			this.Name = name;
		}

		// Token: 0x06004145 RID: 16709 RVA: 0x000DFBF0 File Offset: 0x000DDDF0
		public Attachment(Stream contentStream, string name, string mediaType)
			: base(contentStream, mediaType)
		{
			this.Name = name;
		}

		// Token: 0x17000EA9 RID: 3753
		// (get) Token: 0x06004146 RID: 16710 RVA: 0x000DFC0C File Offset: 0x000DDE0C
		public ContentDisposition ContentDisposition
		{
			get
			{
				return this.contentDisposition;
			}
		}

		// Token: 0x17000EAA RID: 3754
		// (get) Token: 0x06004147 RID: 16711 RVA: 0x000DFC14 File Offset: 0x000DDE14
		// (set) Token: 0x06004148 RID: 16712 RVA: 0x000DFC21 File Offset: 0x000DDE21
		public string Name
		{
			get
			{
				return base.ContentType.Name;
			}
			set
			{
				base.ContentType.Name = value;
			}
		}

		// Token: 0x17000EAB RID: 3755
		// (get) Token: 0x06004149 RID: 16713 RVA: 0x000DFC2F File Offset: 0x000DDE2F
		// (set) Token: 0x0600414A RID: 16714 RVA: 0x000DFC37 File Offset: 0x000DDE37
		public Encoding NameEncoding
		{
			get
			{
				return this.nameEncoding;
			}
			set
			{
				this.nameEncoding = value;
			}
		}

		// Token: 0x0600414B RID: 16715 RVA: 0x000DFC40 File Offset: 0x000DDE40
		public static Attachment CreateAttachmentFromString(string content, ContentType contentType)
		{
			if (content == null)
			{
				throw new ArgumentNullException("content");
			}
			MemoryStream memoryStream = new MemoryStream();
			StreamWriter streamWriter = new StreamWriter(memoryStream);
			streamWriter.Write(content);
			streamWriter.Flush();
			memoryStream.Position = 0L;
			return new Attachment(memoryStream, contentType)
			{
				TransferEncoding = TransferEncoding.QuotedPrintable
			};
		}

		// Token: 0x0600414C RID: 16716 RVA: 0x000DFC7C File Offset: 0x000DDE7C
		public static Attachment CreateAttachmentFromString(string content, string name)
		{
			if (content == null)
			{
				throw new ArgumentNullException("content");
			}
			MemoryStream memoryStream = new MemoryStream();
			StreamWriter streamWriter = new StreamWriter(memoryStream);
			streamWriter.Write(content);
			streamWriter.Flush();
			memoryStream.Position = 0L;
			return new Attachment(memoryStream, new ContentType("text/plain"))
			{
				TransferEncoding = TransferEncoding.QuotedPrintable,
				Name = name
			};
		}

		// Token: 0x0600414D RID: 16717 RVA: 0x000DFCD4 File Offset: 0x000DDED4
		public static Attachment CreateAttachmentFromString(string content, string name, Encoding contentEncoding, string mediaType)
		{
			if (content == null)
			{
				throw new ArgumentNullException("content");
			}
			MemoryStream memoryStream = new MemoryStream();
			StreamWriter streamWriter = new StreamWriter(memoryStream, contentEncoding);
			streamWriter.Write(content);
			streamWriter.Flush();
			memoryStream.Position = 0L;
			return new Attachment(memoryStream, name, mediaType)
			{
				TransferEncoding = MailMessage.GuessTransferEncoding(contentEncoding),
				ContentType = 
				{
					CharSet = streamWriter.Encoding.BodyName
				}
			};
		}

		// Token: 0x0600414E RID: 16718 RVA: 0x000DFD3A File Offset: 0x000DDF3A
		private void InitName(string fileName)
		{
			if (fileName == null)
			{
				throw new ArgumentNullException("fileName");
			}
			this.Name = Path.GetFileName(fileName);
		}

		// Token: 0x0400271E RID: 10014
		private ContentDisposition contentDisposition = new ContentDisposition();

		// Token: 0x0400271F RID: 10015
		private Encoding nameEncoding;
	}
}
