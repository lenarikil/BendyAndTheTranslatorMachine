using System;
using System.Collections.Generic;

namespace System.Net.Http.Headers
{
	// Token: 0x0200003B RID: 59
	public class EntityTagHeaderValue : ICloneable
	{
		// Token: 0x0600020F RID: 527 RVA: 0x00008912 File Offset: 0x00006B12
		public EntityTagHeaderValue(string tag)
		{
			Parser.Token.CheckQuotedString(tag);
			this.Tag = tag;
		}

		// Token: 0x06000210 RID: 528 RVA: 0x00008927 File Offset: 0x00006B27
		public EntityTagHeaderValue(string tag, bool isWeak)
			: this(tag)
		{
			this.IsWeak = isWeak;
		}

		// Token: 0x06000211 RID: 529 RVA: 0x000022B8 File Offset: 0x000004B8
		internal EntityTagHeaderValue()
		{
		}

		// Token: 0x17000086 RID: 134
		// (get) Token: 0x06000212 RID: 530 RVA: 0x00008937 File Offset: 0x00006B37
		public static EntityTagHeaderValue Any
		{
			get
			{
				return EntityTagHeaderValue.any;
			}
		}

		// Token: 0x17000087 RID: 135
		// (get) Token: 0x06000213 RID: 531 RVA: 0x0000893E File Offset: 0x00006B3E
		// (set) Token: 0x06000214 RID: 532 RVA: 0x00008946 File Offset: 0x00006B46
		public bool IsWeak { get; internal set; }

		// Token: 0x17000088 RID: 136
		// (get) Token: 0x06000215 RID: 533 RVA: 0x0000894F File Offset: 0x00006B4F
		// (set) Token: 0x06000216 RID: 534 RVA: 0x00008957 File Offset: 0x00006B57
		public string Tag { get; internal set; }

		// Token: 0x06000217 RID: 535 RVA: 0x00006AEE File Offset: 0x00004CEE
		object ICloneable.Clone()
		{
			return base.MemberwiseClone();
		}

		// Token: 0x06000218 RID: 536 RVA: 0x00008960 File Offset: 0x00006B60
		public override bool Equals(object obj)
		{
			EntityTagHeaderValue entityTagHeaderValue = obj as EntityTagHeaderValue;
			return entityTagHeaderValue != null && entityTagHeaderValue.Tag == this.Tag && string.Equals(entityTagHeaderValue.Tag, this.Tag, StringComparison.Ordinal);
		}

		// Token: 0x06000219 RID: 537 RVA: 0x000089A0 File Offset: 0x00006BA0
		public override int GetHashCode()
		{
			return this.IsWeak.GetHashCode() ^ this.Tag.GetHashCode();
		}

		// Token: 0x0600021A RID: 538 RVA: 0x000089C8 File Offset: 0x00006BC8
		public static EntityTagHeaderValue Parse(string input)
		{
			EntityTagHeaderValue entityTagHeaderValue;
			if (EntityTagHeaderValue.TryParse(input, out entityTagHeaderValue))
			{
				return entityTagHeaderValue;
			}
			throw new FormatException(input);
		}

		// Token: 0x0600021B RID: 539 RVA: 0x000089E8 File Offset: 0x00006BE8
		public static bool TryParse(string input, out EntityTagHeaderValue parsedValue)
		{
			Token token;
			if (EntityTagHeaderValue.TryParseElement(new Lexer(input), out parsedValue, out token) && token == Token.Type.End)
			{
				return true;
			}
			parsedValue = null;
			return false;
		}

		// Token: 0x0600021C RID: 540 RVA: 0x00008A14 File Offset: 0x00006C14
		private static bool TryParseElement(Lexer lexer, out EntityTagHeaderValue parsedValue, out Token t)
		{
			parsedValue = null;
			t = lexer.Scan(false);
			bool flag = false;
			if (t == Token.Type.Token)
			{
				string stringValue = lexer.GetStringValue(t);
				if (stringValue == "*")
				{
					parsedValue = EntityTagHeaderValue.any;
					t = lexer.Scan(false);
					return true;
				}
				if (stringValue != "W" || lexer.PeekChar() != 47)
				{
					return false;
				}
				flag = true;
				lexer.EatChar();
				t = lexer.Scan(false);
			}
			if (t != Token.Type.QuotedString)
			{
				return false;
			}
			parsedValue = new EntityTagHeaderValue();
			parsedValue.Tag = lexer.GetStringValue(t);
			parsedValue.IsWeak = flag;
			t = lexer.Scan(false);
			return true;
		}

		// Token: 0x0600021D RID: 541 RVA: 0x00008ADF File Offset: 0x00006CDF
		internal static bool TryParse(string input, int minimalCount, out List<EntityTagHeaderValue> result)
		{
			return CollectionParser.TryParse<EntityTagHeaderValue>(input, minimalCount, new ElementTryParser<EntityTagHeaderValue>(EntityTagHeaderValue.TryParseElement), out result);
		}

		// Token: 0x0600021E RID: 542 RVA: 0x00008AF5 File Offset: 0x00006CF5
		public override string ToString()
		{
			if (!this.IsWeak)
			{
				return this.Tag;
			}
			return "W/" + this.Tag;
		}

		// Token: 0x040000F1 RID: 241
		private static readonly EntityTagHeaderValue any = new EntityTagHeaderValue
		{
			Tag = "*"
		};
	}
}
