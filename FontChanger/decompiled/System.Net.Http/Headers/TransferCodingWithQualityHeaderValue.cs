using System;
using System.Collections.Generic;

namespace System.Net.Http.Headers
{
	// Token: 0x0200006A RID: 106
	public sealed class TransferCodingWithQualityHeaderValue : TransferCodingHeaderValue
	{
		// Token: 0x060003C6 RID: 966 RVA: 0x0000D02F File Offset: 0x0000B22F
		public TransferCodingWithQualityHeaderValue(string value)
			: base(value)
		{
		}

		// Token: 0x060003C7 RID: 967 RVA: 0x0000D038 File Offset: 0x0000B238
		public TransferCodingWithQualityHeaderValue(string value, double quality)
			: this(value)
		{
			this.Quality = new double?(quality);
		}

		// Token: 0x060003C8 RID: 968 RVA: 0x0000D04D File Offset: 0x0000B24D
		private TransferCodingWithQualityHeaderValue()
		{
		}

		// Token: 0x170000ED RID: 237
		// (get) Token: 0x060003C9 RID: 969 RVA: 0x0000D055 File Offset: 0x0000B255
		// (set) Token: 0x060003CA RID: 970 RVA: 0x0000D062 File Offset: 0x0000B262
		public double? Quality
		{
			get
			{
				return QualityValue.GetValue(this.parameters);
			}
			set
			{
				QualityValue.SetValue(ref this.parameters, value);
			}
		}

		// Token: 0x060003CB RID: 971 RVA: 0x0000D070 File Offset: 0x0000B270
		public new static TransferCodingWithQualityHeaderValue Parse(string input)
		{
			TransferCodingWithQualityHeaderValue transferCodingWithQualityHeaderValue;
			if (TransferCodingWithQualityHeaderValue.TryParse(input, out transferCodingWithQualityHeaderValue))
			{
				return transferCodingWithQualityHeaderValue;
			}
			throw new FormatException();
		}

		// Token: 0x060003CC RID: 972 RVA: 0x0000D090 File Offset: 0x0000B290
		public static bool TryParse(string input, out TransferCodingWithQualityHeaderValue parsedValue)
		{
			Token token;
			if (TransferCodingWithQualityHeaderValue.TryParseElement(new Lexer(input), out parsedValue, out token) && token == Token.Type.End)
			{
				return true;
			}
			parsedValue = null;
			return false;
		}

		// Token: 0x060003CD RID: 973 RVA: 0x0000D0BC File Offset: 0x0000B2BC
		internal static bool TryParse(string input, int minimalCount, out List<TransferCodingWithQualityHeaderValue> result)
		{
			return CollectionParser.TryParse<TransferCodingWithQualityHeaderValue>(input, minimalCount, new ElementTryParser<TransferCodingWithQualityHeaderValue>(TransferCodingWithQualityHeaderValue.TryParseElement), out result);
		}

		// Token: 0x060003CE RID: 974 RVA: 0x0000D0D4 File Offset: 0x0000B2D4
		private static bool TryParseElement(Lexer lexer, out TransferCodingWithQualityHeaderValue parsedValue, out Token t)
		{
			parsedValue = null;
			t = lexer.Scan(false);
			if (t != Token.Type.Token)
			{
				return false;
			}
			TransferCodingWithQualityHeaderValue transferCodingWithQualityHeaderValue = new TransferCodingWithQualityHeaderValue();
			transferCodingWithQualityHeaderValue.value = lexer.GetStringValue(t);
			t = lexer.Scan(false);
			if (t == Token.Type.SeparatorSemicolon && (!NameValueHeaderValue.TryParseParameters(lexer, out transferCodingWithQualityHeaderValue.parameters, out t) || t != Token.Type.End))
			{
				return false;
			}
			parsedValue = transferCodingWithQualityHeaderValue;
			return true;
		}
	}
}
