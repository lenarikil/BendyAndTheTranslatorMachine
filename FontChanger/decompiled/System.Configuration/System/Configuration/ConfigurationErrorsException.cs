using System;
using System.Collections;
using System.Configuration.Internal;
using System.Runtime.Serialization;
using System.Security.Permissions;
using System.Xml;

namespace System.Configuration
{
	// Token: 0x02000020 RID: 32
	[Serializable]
	public class ConfigurationErrorsException : ConfigurationException
	{
		// Token: 0x06000110 RID: 272 RVA: 0x0000552F File Offset: 0x0000372F
		public ConfigurationErrorsException()
		{
		}

		// Token: 0x06000111 RID: 273 RVA: 0x00005537 File Offset: 0x00003737
		public ConfigurationErrorsException(string message)
			: base(message)
		{
		}

		// Token: 0x06000112 RID: 274 RVA: 0x00005540 File Offset: 0x00003740
		protected ConfigurationErrorsException(SerializationInfo info, StreamingContext context)
			: base(info, context)
		{
			this.filename = info.GetString("ConfigurationErrors_Filename");
			this.line = info.GetInt32("ConfigurationErrors_Line");
		}

		// Token: 0x06000113 RID: 275 RVA: 0x0000556C File Offset: 0x0000376C
		public ConfigurationErrorsException(string message, Exception inner)
			: base(message, inner)
		{
		}

		// Token: 0x06000114 RID: 276 RVA: 0x00005576 File Offset: 0x00003776
		public ConfigurationErrorsException(string message, XmlNode node)
			: this(message, null, ConfigurationErrorsException.GetFilename(node), ConfigurationErrorsException.GetLineNumber(node))
		{
		}

		// Token: 0x06000115 RID: 277 RVA: 0x0000558C File Offset: 0x0000378C
		public ConfigurationErrorsException(string message, Exception inner, XmlNode node)
			: this(message, inner, ConfigurationErrorsException.GetFilename(node), ConfigurationErrorsException.GetLineNumber(node))
		{
		}

		// Token: 0x06000116 RID: 278 RVA: 0x000055A2 File Offset: 0x000037A2
		public ConfigurationErrorsException(string message, XmlReader reader)
			: this(message, null, ConfigurationErrorsException.GetFilename(reader), ConfigurationErrorsException.GetLineNumber(reader))
		{
		}

		// Token: 0x06000117 RID: 279 RVA: 0x000055B8 File Offset: 0x000037B8
		public ConfigurationErrorsException(string message, Exception inner, XmlReader reader)
			: this(message, inner, ConfigurationErrorsException.GetFilename(reader), ConfigurationErrorsException.GetLineNumber(reader))
		{
		}

		// Token: 0x06000118 RID: 280 RVA: 0x000055CE File Offset: 0x000037CE
		public ConfigurationErrorsException(string message, string filename, int line)
			: this(message, null, filename, line)
		{
		}

		// Token: 0x06000119 RID: 281 RVA: 0x000055DA File Offset: 0x000037DA
		public ConfigurationErrorsException(string message, Exception inner, string filename, int line)
			: base(message, inner)
		{
			this.filename = filename;
			this.line = line;
		}

		// Token: 0x1700004A RID: 74
		// (get) Token: 0x0600011A RID: 282 RVA: 0x000055F3 File Offset: 0x000037F3
		public override string BareMessage
		{
			get
			{
				return base.BareMessage;
			}
		}

		// Token: 0x1700004B RID: 75
		// (get) Token: 0x0600011B RID: 283 RVA: 0x0000371B File Offset: 0x0000191B
		public ICollection Errors
		{
			get
			{
				throw new NotImplementedException();
			}
		}

		// Token: 0x1700004C RID: 76
		// (get) Token: 0x0600011C RID: 284 RVA: 0x000055FB File Offset: 0x000037FB
		public override string Filename
		{
			get
			{
				return this.filename;
			}
		}

		// Token: 0x1700004D RID: 77
		// (get) Token: 0x0600011D RID: 285 RVA: 0x00005603 File Offset: 0x00003803
		public override int Line
		{
			get
			{
				return this.line;
			}
		}

		// Token: 0x1700004E RID: 78
		// (get) Token: 0x0600011E RID: 286 RVA: 0x0000560C File Offset: 0x0000380C
		public override string Message
		{
			get
			{
				string text;
				if (!string.IsNullOrEmpty(this.filename))
				{
					if (this.line != 0)
					{
						text = string.Concat(new string[]
						{
							this.BareMessage,
							" (",
							this.filename,
							" line ",
							this.line.ToString(),
							")"
						});
					}
					else
					{
						text = this.BareMessage + " (" + this.filename + ")";
					}
				}
				else if (this.line != 0)
				{
					text = this.BareMessage + " (line " + this.line.ToString() + ")";
				}
				else
				{
					text = this.BareMessage;
				}
				return text;
			}
		}

		// Token: 0x0600011F RID: 287 RVA: 0x000056C5 File Offset: 0x000038C5
		public static string GetFilename(XmlReader reader)
		{
			if (reader is IConfigErrorInfo)
			{
				return ((IConfigErrorInfo)reader).Filename;
			}
			if (reader == null)
			{
				return null;
			}
			return reader.BaseURI;
		}

		// Token: 0x06000120 RID: 288 RVA: 0x000056E8 File Offset: 0x000038E8
		public static int GetLineNumber(XmlReader reader)
		{
			if (reader is IConfigErrorInfo)
			{
				return ((IConfigErrorInfo)reader).LineNumber;
			}
			IXmlLineInfo xmlLineInfo = reader as IXmlLineInfo;
			if (xmlLineInfo == null)
			{
				return 0;
			}
			return xmlLineInfo.LineNumber;
		}

		// Token: 0x06000121 RID: 289 RVA: 0x0000571B File Offset: 0x0000391B
		public static string GetFilename(XmlNode node)
		{
			if (!(node is IConfigErrorInfo))
			{
				return null;
			}
			return ((IConfigErrorInfo)node).Filename;
		}

		// Token: 0x06000122 RID: 290 RVA: 0x00005732 File Offset: 0x00003932
		public static int GetLineNumber(XmlNode node)
		{
			if (!(node is IConfigErrorInfo))
			{
				return 0;
			}
			return ((IConfigErrorInfo)node).LineNumber;
		}

		// Token: 0x06000123 RID: 291 RVA: 0x00005749 File Offset: 0x00003949
		[SecurityPermission(SecurityAction.Demand, SerializationFormatter = true)]
		public override void GetObjectData(SerializationInfo info, StreamingContext context)
		{
			base.GetObjectData(info, context);
			info.AddValue("ConfigurationErrors_Filename", this.filename);
			info.AddValue("ConfigurationErrors_Line", this.line);
		}

		// Token: 0x04000086 RID: 134
		private readonly string filename;

		// Token: 0x04000087 RID: 135
		private readonly int line;
	}
}
