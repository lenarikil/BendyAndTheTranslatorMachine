using System;
using System.Globalization;

namespace System.Net.Http.Headers
{
	// Token: 0x02000064 RID: 100
	public class RangeConditionHeaderValue : ICloneable
	{
		// Token: 0x0600037C RID: 892 RVA: 0x0000C09B File Offset: 0x0000A29B
		public RangeConditionHeaderValue(DateTimeOffset date)
		{
			this.Date = new DateTimeOffset?(date);
		}

		// Token: 0x0600037D RID: 893 RVA: 0x0000C0AF File Offset: 0x0000A2AF
		public RangeConditionHeaderValue(EntityTagHeaderValue entityTag)
		{
			if (entityTag == null)
			{
				throw new ArgumentNullException("entityTag");
			}
			this.EntityTag = entityTag;
		}

		// Token: 0x0600037E RID: 894 RVA: 0x0000C0CC File Offset: 0x0000A2CC
		public RangeConditionHeaderValue(string entityTag)
			: this(new EntityTagHeaderValue(entityTag))
		{
		}

		// Token: 0x170000E1 RID: 225
		// (get) Token: 0x0600037F RID: 895 RVA: 0x0000C0DA File Offset: 0x0000A2DA
		// (set) Token: 0x06000380 RID: 896 RVA: 0x0000C0E2 File Offset: 0x0000A2E2
		public DateTimeOffset? Date { get; private set; }

		// Token: 0x170000E2 RID: 226
		// (get) Token: 0x06000381 RID: 897 RVA: 0x0000C0EB File Offset: 0x0000A2EB
		// (set) Token: 0x06000382 RID: 898 RVA: 0x0000C0F3 File Offset: 0x0000A2F3
		public EntityTagHeaderValue EntityTag { get; private set; }

		// Token: 0x06000383 RID: 899 RVA: 0x00006AEE File Offset: 0x00004CEE
		object ICloneable.Clone()
		{
			return base.MemberwiseClone();
		}

		// Token: 0x06000384 RID: 900 RVA: 0x0000C0FC File Offset: 0x0000A2FC
		public override bool Equals(object obj)
		{
			RangeConditionHeaderValue rangeConditionHeaderValue = obj as RangeConditionHeaderValue;
			if (rangeConditionHeaderValue == null)
			{
				return false;
			}
			if (this.EntityTag == null)
			{
				return this.Date == rangeConditionHeaderValue.Date;
			}
			return this.EntityTag.Equals(rangeConditionHeaderValue.EntityTag);
		}

		// Token: 0x06000385 RID: 901 RVA: 0x0000C170 File Offset: 0x0000A370
		public override int GetHashCode()
		{
			if (this.EntityTag == null)
			{
				return this.Date.GetHashCode();
			}
			return this.EntityTag.GetHashCode();
		}

		// Token: 0x06000386 RID: 902 RVA: 0x0000C1A8 File Offset: 0x0000A3A8
		public static RangeConditionHeaderValue Parse(string input)
		{
			RangeConditionHeaderValue rangeConditionHeaderValue;
			if (RangeConditionHeaderValue.TryParse(input, out rangeConditionHeaderValue))
			{
				return rangeConditionHeaderValue;
			}
			throw new FormatException(input);
		}

		// Token: 0x06000387 RID: 903 RVA: 0x0000C1C8 File Offset: 0x0000A3C8
		public static bool TryParse(string input, out RangeConditionHeaderValue parsedValue)
		{
			parsedValue = null;
			Lexer lexer = new Lexer(input);
			Token token = lexer.Scan(false);
			bool flag;
			if (token == Token.Type.Token)
			{
				if (lexer.GetStringValue(token) != "W")
				{
					DateTimeOffset dateTimeOffset;
					if (!Lexer.TryGetDateValue(input, out dateTimeOffset))
					{
						return false;
					}
					parsedValue = new RangeConditionHeaderValue(dateTimeOffset);
					return true;
				}
				else
				{
					if (lexer.PeekChar() != 47)
					{
						return false;
					}
					flag = true;
					lexer.EatChar();
					token = lexer.Scan(false);
				}
			}
			else
			{
				flag = false;
			}
			if (token != Token.Type.QuotedString)
			{
				return false;
			}
			if (lexer.Scan(false) != Token.Type.End)
			{
				return false;
			}
			parsedValue = new RangeConditionHeaderValue(new EntityTagHeaderValue
			{
				Tag = lexer.GetStringValue(token),
				IsWeak = flag
			});
			return true;
		}

		// Token: 0x06000388 RID: 904 RVA: 0x0000C278 File Offset: 0x0000A478
		public override string ToString()
		{
			if (this.EntityTag != null)
			{
				return this.EntityTag.ToString();
			}
			return this.Date.Value.ToString("r", CultureInfo.InvariantCulture);
		}
	}
}
