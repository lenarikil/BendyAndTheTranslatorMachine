using System;
using System.Collections.Generic;

namespace System.Net.Http.Headers
{
	// Token: 0x0200004F RID: 79
	public class MediaTypeHeaderValue : ICloneable
	{
		// Token: 0x06000308 RID: 776 RVA: 0x0000AE3F File Offset: 0x0000903F
		public MediaTypeHeaderValue(string mediaType)
		{
			this.MediaType = mediaType;
		}

		// Token: 0x06000309 RID: 777 RVA: 0x0000AE50 File Offset: 0x00009050
		protected MediaTypeHeaderValue(MediaTypeHeaderValue source)
		{
			if (source == null)
			{
				throw new ArgumentNullException("source");
			}
			this.media_type = source.media_type;
			if (source.parameters != null)
			{
				foreach (NameValueHeaderValue nameValueHeaderValue in source.parameters)
				{
					this.Parameters.Add(new NameValueHeaderValue(nameValueHeaderValue));
				}
			}
		}

		// Token: 0x0600030A RID: 778 RVA: 0x000022B8 File Offset: 0x000004B8
		internal MediaTypeHeaderValue()
		{
		}

		// Token: 0x170000D6 RID: 214
		// (get) Token: 0x0600030B RID: 779 RVA: 0x0000AED8 File Offset: 0x000090D8
		// (set) Token: 0x0600030C RID: 780 RVA: 0x0000AF25 File Offset: 0x00009125
		public string CharSet
		{
			get
			{
				if (this.parameters == null)
				{
					return null;
				}
				NameValueHeaderValue nameValueHeaderValue = this.parameters.Find((NameValueHeaderValue l) => string.Equals(l.Name, "charset", StringComparison.OrdinalIgnoreCase));
				if (nameValueHeaderValue == null)
				{
					return null;
				}
				return nameValueHeaderValue.Value;
			}
			set
			{
				if (this.parameters == null)
				{
					this.parameters = new List<NameValueHeaderValue>();
				}
				this.parameters.SetValue("charset", value);
			}
		}

		// Token: 0x170000D7 RID: 215
		// (get) Token: 0x0600030D RID: 781 RVA: 0x0000AF4B File Offset: 0x0000914B
		// (set) Token: 0x0600030E RID: 782 RVA: 0x0000AF54 File Offset: 0x00009154
		public string MediaType
		{
			get
			{
				return this.media_type;
			}
			set
			{
				if (value == null)
				{
					throw new ArgumentNullException("MediaType");
				}
				string text;
				Token? token = MediaTypeHeaderValue.TryParseMediaType(new Lexer(value), out text);
				if (token == null || token.Value.Kind != Token.Type.End)
				{
					throw new FormatException();
				}
				this.media_type = text;
			}
		}

		// Token: 0x170000D8 RID: 216
		// (get) Token: 0x0600030F RID: 783 RVA: 0x0000AFA8 File Offset: 0x000091A8
		public ICollection<NameValueHeaderValue> Parameters
		{
			get
			{
				List<NameValueHeaderValue> list;
				if ((list = this.parameters) == null)
				{
					list = (this.parameters = new List<NameValueHeaderValue>());
				}
				return list;
			}
		}

		// Token: 0x06000310 RID: 784 RVA: 0x0000AFCD File Offset: 0x000091CD
		object ICloneable.Clone()
		{
			return new MediaTypeHeaderValue(this);
		}

		// Token: 0x06000311 RID: 785 RVA: 0x0000AFD8 File Offset: 0x000091D8
		public override bool Equals(object obj)
		{
			MediaTypeHeaderValue mediaTypeHeaderValue = obj as MediaTypeHeaderValue;
			return mediaTypeHeaderValue != null && string.Equals(mediaTypeHeaderValue.media_type, this.media_type, StringComparison.OrdinalIgnoreCase) && mediaTypeHeaderValue.parameters.SequenceEqual<NameValueHeaderValue>(this.parameters);
		}

		// Token: 0x06000312 RID: 786 RVA: 0x0000B018 File Offset: 0x00009218
		public override int GetHashCode()
		{
			return this.media_type.ToLowerInvariant().GetHashCode() ^ HashCodeCalculator.Calculate<NameValueHeaderValue>(this.parameters);
		}

		// Token: 0x06000313 RID: 787 RVA: 0x0000B038 File Offset: 0x00009238
		public static MediaTypeHeaderValue Parse(string input)
		{
			MediaTypeHeaderValue mediaTypeHeaderValue;
			if (MediaTypeHeaderValue.TryParse(input, out mediaTypeHeaderValue))
			{
				return mediaTypeHeaderValue;
			}
			throw new FormatException(input);
		}

		// Token: 0x06000314 RID: 788 RVA: 0x0000B057 File Offset: 0x00009257
		public override string ToString()
		{
			if (this.parameters == null)
			{
				return this.media_type;
			}
			return this.media_type + this.parameters.ToString<NameValueHeaderValue>();
		}

		// Token: 0x06000315 RID: 789 RVA: 0x0000B080 File Offset: 0x00009280
		public static bool TryParse(string input, out MediaTypeHeaderValue parsedValue)
		{
			parsedValue = null;
			Lexer lexer = new Lexer(input);
			List<NameValueHeaderValue> list = null;
			string text;
			Token? token = MediaTypeHeaderValue.TryParseMediaType(lexer, out text);
			if (token == null)
			{
				return false;
			}
			Token.Type kind = token.Value.Kind;
			if (kind != Token.Type.End)
			{
				if (kind != Token.Type.SeparatorSemicolon)
				{
					return false;
				}
				Token token2;
				if (!NameValueHeaderValue.TryParseParameters(lexer, out list, out token2) || token2 != Token.Type.End)
				{
					return false;
				}
			}
			parsedValue = new MediaTypeHeaderValue
			{
				media_type = text,
				parameters = list
			};
			return true;
		}

		// Token: 0x06000316 RID: 790 RVA: 0x0000B0FC File Offset: 0x000092FC
		internal static Token? TryParseMediaType(Lexer lexer, out string media)
		{
			media = null;
			Token token = lexer.Scan(false);
			if (token != Token.Type.Token)
			{
				return null;
			}
			if (lexer.Scan(false) != Token.Type.SeparatorSlash)
			{
				return null;
			}
			Token token2 = lexer.Scan(false);
			if (token2 != Token.Type.Token)
			{
				return null;
			}
			media = lexer.GetStringValue(token) + "/" + lexer.GetStringValue(token2);
			return new Token?(lexer.Scan(false));
		}

		// Token: 0x04000133 RID: 307
		internal List<NameValueHeaderValue> parameters;

		// Token: 0x04000134 RID: 308
		internal string media_type;
	}
}
