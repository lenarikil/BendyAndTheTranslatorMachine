using System;
using System.Collections.Generic;

namespace System.Net.Http.Headers
{
	// Token: 0x02000053 RID: 83
	public class NameValueWithParametersHeaderValue : NameValueHeaderValue, ICloneable
	{
		// Token: 0x06000335 RID: 821 RVA: 0x0000B633 File Offset: 0x00009833
		public NameValueWithParametersHeaderValue(string name)
			: base(name)
		{
		}

		// Token: 0x06000336 RID: 822 RVA: 0x0000B63C File Offset: 0x0000983C
		public NameValueWithParametersHeaderValue(string name, string value)
			: base(name, value)
		{
		}

		// Token: 0x06000337 RID: 823 RVA: 0x0000B648 File Offset: 0x00009848
		protected NameValueWithParametersHeaderValue(NameValueWithParametersHeaderValue source)
			: base(source)
		{
			if (source.parameters != null)
			{
				foreach (NameValueHeaderValue nameValueHeaderValue in source.parameters)
				{
					this.Parameters.Add(nameValueHeaderValue);
				}
			}
		}

		// Token: 0x06000338 RID: 824 RVA: 0x0000B6B0 File Offset: 0x000098B0
		private NameValueWithParametersHeaderValue()
		{
		}

		// Token: 0x170000DC RID: 220
		// (get) Token: 0x06000339 RID: 825 RVA: 0x0000B6B8 File Offset: 0x000098B8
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

		// Token: 0x0600033A RID: 826 RVA: 0x0000B6DD File Offset: 0x000098DD
		object ICloneable.Clone()
		{
			return new NameValueWithParametersHeaderValue(this);
		}

		// Token: 0x0600033B RID: 827 RVA: 0x0000B6E8 File Offset: 0x000098E8
		public override bool Equals(object obj)
		{
			NameValueWithParametersHeaderValue nameValueWithParametersHeaderValue = obj as NameValueWithParametersHeaderValue;
			return nameValueWithParametersHeaderValue != null && base.Equals(obj) && nameValueWithParametersHeaderValue.parameters.SequenceEqual<NameValueHeaderValue>(this.parameters);
		}

		// Token: 0x0600033C RID: 828 RVA: 0x0000B71D File Offset: 0x0000991D
		public override int GetHashCode()
		{
			return base.GetHashCode() ^ HashCodeCalculator.Calculate<NameValueHeaderValue>(this.parameters);
		}

		// Token: 0x0600033D RID: 829 RVA: 0x0000B734 File Offset: 0x00009934
		public new static NameValueWithParametersHeaderValue Parse(string input)
		{
			NameValueWithParametersHeaderValue nameValueWithParametersHeaderValue;
			if (NameValueWithParametersHeaderValue.TryParse(input, out nameValueWithParametersHeaderValue))
			{
				return nameValueWithParametersHeaderValue;
			}
			throw new FormatException(input);
		}

		// Token: 0x0600033E RID: 830 RVA: 0x0000B753 File Offset: 0x00009953
		public override string ToString()
		{
			if (this.parameters == null || this.parameters.Count == 0)
			{
				return base.ToString();
			}
			return base.ToString() + this.parameters.ToString<NameValueHeaderValue>();
		}

		// Token: 0x0600033F RID: 831 RVA: 0x0000B788 File Offset: 0x00009988
		public static bool TryParse(string input, out NameValueWithParametersHeaderValue parsedValue)
		{
			Token token;
			if (NameValueWithParametersHeaderValue.TryParseElement(new Lexer(input), out parsedValue, out token) && token == Token.Type.End)
			{
				return true;
			}
			parsedValue = null;
			return false;
		}

		// Token: 0x06000340 RID: 832 RVA: 0x0000B7B4 File Offset: 0x000099B4
		internal static bool TryParse(string input, int minimalCount, out List<NameValueWithParametersHeaderValue> result)
		{
			return CollectionParser.TryParse<NameValueWithParametersHeaderValue>(input, minimalCount, new ElementTryParser<NameValueWithParametersHeaderValue>(NameValueWithParametersHeaderValue.TryParseElement), out result);
		}

		// Token: 0x06000341 RID: 833 RVA: 0x0000B7CC File Offset: 0x000099CC
		private static bool TryParseElement(Lexer lexer, out NameValueWithParametersHeaderValue parsedValue, out Token t)
		{
			parsedValue = null;
			t = lexer.Scan(false);
			if (t != Token.Type.Token)
			{
				return false;
			}
			parsedValue = new NameValueWithParametersHeaderValue
			{
				Name = lexer.GetStringValue(t)
			};
			t = lexer.Scan(false);
			if (t == Token.Type.SeparatorEqual)
			{
				t = lexer.Scan(false);
				if (t != Token.Type.Token && t != Token.Type.QuotedString)
				{
					return false;
				}
				parsedValue.value = lexer.GetStringValue(t);
				t = lexer.Scan(false);
			}
			if (t == Token.Type.SeparatorSemicolon)
			{
				List<NameValueHeaderValue> list;
				if (!NameValueHeaderValue.TryParseParameters(lexer, out list, out t))
				{
					return false;
				}
				parsedValue.parameters = list;
			}
			return true;
		}

		// Token: 0x04000139 RID: 313
		private List<NameValueHeaderValue> parameters;
	}
}
