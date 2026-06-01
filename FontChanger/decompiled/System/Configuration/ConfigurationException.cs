using System;
using System.Runtime.Serialization;
using System.Security.Permissions;
using System.Xml;

namespace System.Configuration
{
	// Token: 0x020001A5 RID: 421
	[Serializable]
	public class ConfigurationException : SystemException
	{
		// Token: 0x06000B02 RID: 2818 RVA: 0x0002F145 File Offset: 0x0002D345
		[Obsolete("This class is obsolete.  Use System.Configuration.ConfigurationErrorsException")]
		public ConfigurationException()
			: this(null)
		{
			this.filename = null;
			this.line = 0;
		}

		// Token: 0x06000B03 RID: 2819 RVA: 0x0002F15C File Offset: 0x0002D35C
		[Obsolete("This class is obsolete.  Use System.Configuration.ConfigurationErrorsException")]
		public ConfigurationException(string message)
			: base(message)
		{
		}

		// Token: 0x06000B04 RID: 2820 RVA: 0x0002F165 File Offset: 0x0002D365
		protected ConfigurationException(SerializationInfo info, StreamingContext context)
			: base(info, context)
		{
			this.filename = info.GetString("filename");
			this.line = info.GetInt32("line");
		}

		// Token: 0x06000B05 RID: 2821 RVA: 0x0002F191 File Offset: 0x0002D391
		[Obsolete("This class is obsolete.  Use System.Configuration.ConfigurationErrorsException")]
		public ConfigurationException(string message, Exception inner)
			: base(message, inner)
		{
		}

		// Token: 0x06000B06 RID: 2822 RVA: 0x0002F19B File Offset: 0x0002D39B
		[Obsolete("This class is obsolete.  Use System.Configuration.ConfigurationErrorsException")]
		public ConfigurationException(string message, XmlNode node)
			: base(message)
		{
			this.filename = ConfigurationException.GetXmlNodeFilename(node);
			this.line = ConfigurationException.GetXmlNodeLineNumber(node);
		}

		// Token: 0x06000B07 RID: 2823 RVA: 0x0002F1BC File Offset: 0x0002D3BC
		[Obsolete("This class is obsolete.  Use System.Configuration.ConfigurationErrorsException")]
		public ConfigurationException(string message, Exception inner, XmlNode node)
			: base(message, inner)
		{
			this.filename = ConfigurationException.GetXmlNodeFilename(node);
			this.line = ConfigurationException.GetXmlNodeLineNumber(node);
		}

		// Token: 0x06000B08 RID: 2824 RVA: 0x0002F1DE File Offset: 0x0002D3DE
		[Obsolete("This class is obsolete.  Use System.Configuration.ConfigurationErrorsException")]
		public ConfigurationException(string message, string filename, int line)
			: base(message)
		{
			this.filename = filename;
			this.line = line;
		}

		// Token: 0x06000B09 RID: 2825 RVA: 0x0002F1F5 File Offset: 0x0002D3F5
		[Obsolete("This class is obsolete.  Use System.Configuration.ConfigurationErrorsException")]
		public ConfigurationException(string message, Exception inner, string filename, int line)
			: base(message, inner)
		{
			this.filename = filename;
			this.line = line;
		}

		// Token: 0x170001C8 RID: 456
		// (get) Token: 0x06000B0A RID: 2826 RVA: 0x0002F20E File Offset: 0x0002D40E
		public virtual string BareMessage
		{
			get
			{
				return base.Message;
			}
		}

		// Token: 0x170001C9 RID: 457
		// (get) Token: 0x06000B0B RID: 2827 RVA: 0x0002F216 File Offset: 0x0002D416
		public virtual string Filename
		{
			get
			{
				return this.filename;
			}
		}

		// Token: 0x170001CA RID: 458
		// (get) Token: 0x06000B0C RID: 2828 RVA: 0x0002F21E File Offset: 0x0002D41E
		public virtual int Line
		{
			get
			{
				return this.line;
			}
		}

		// Token: 0x170001CB RID: 459
		// (get) Token: 0x06000B0D RID: 2829 RVA: 0x0002F228 File Offset: 0x0002D428
		public override string Message
		{
			get
			{
				string text;
				if (this.filename != null && this.filename.Length != 0)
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

		// Token: 0x06000B0E RID: 2830 RVA: 0x0002F2E9 File Offset: 0x0002D4E9
		[Obsolete("This class is obsolete.  Use System.Configuration.ConfigurationErrorsException")]
		public static string GetXmlNodeFilename(XmlNode node)
		{
			if (!(node is IConfigXmlNode))
			{
				return string.Empty;
			}
			return ((IConfigXmlNode)node).Filename;
		}

		// Token: 0x06000B0F RID: 2831 RVA: 0x0002F304 File Offset: 0x0002D504
		[Obsolete("This class is obsolete.  Use System.Configuration.ConfigurationErrorsException")]
		public static int GetXmlNodeLineNumber(XmlNode node)
		{
			if (!(node is IConfigXmlNode))
			{
				return 0;
			}
			return ((IConfigXmlNode)node).LineNumber;
		}

		// Token: 0x06000B10 RID: 2832 RVA: 0x0002F31B File Offset: 0x0002D51B
		[SecurityPermission(SecurityAction.Demand, SerializationFormatter = true)]
		public override void GetObjectData(SerializationInfo info, StreamingContext context)
		{
			base.GetObjectData(info, context);
			info.AddValue("filename", this.filename);
			info.AddValue("line", this.line);
		}

		// Token: 0x04000740 RID: 1856
		private readonly string filename;

		// Token: 0x04000741 RID: 1857
		private readonly int line;
	}
}
