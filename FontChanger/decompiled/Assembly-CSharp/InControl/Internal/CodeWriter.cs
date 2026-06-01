using System;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;

namespace InControl.Internal
{
	// Token: 0x020003D7 RID: 983
	internal class CodeWriter
	{
		// Token: 0x06002540 RID: 9536 RVA: 0x000DE4CF File Offset: 0x000DC6CF
		public CodeWriter()
		{
			this.indent = 0;
			this.stringBuilder = new StringBuilder(4096);
		}

		// Token: 0x06002541 RID: 9537 RVA: 0x000DE4EE File Offset: 0x000DC6EE
		public void IncreaseIndent()
		{
			this.indent++;
		}

		// Token: 0x06002542 RID: 9538 RVA: 0x000DE4FE File Offset: 0x000DC6FE
		public void DecreaseIndent()
		{
			this.indent--;
		}

		// Token: 0x06002543 RID: 9539 RVA: 0x000DE50E File Offset: 0x000DC70E
		public void Append(string code)
		{
			this.Append(false, code);
		}

		// Token: 0x06002544 RID: 9540 RVA: 0x000DE518 File Offset: 0x000DC718
		public void Append(bool trim, string code)
		{
			if (trim)
			{
				code = code.Trim();
			}
			string[] array = Regex.Split(code, "\\r?\\n|\\n");
			int num = array.Length;
			for (int i = 0; i < num; i++)
			{
				string text = array[i];
				if (!text.All<char>(new Func<char, bool>(char.IsWhiteSpace)))
				{
					this.stringBuilder.Append('\t', this.indent);
					this.stringBuilder.Append(text);
				}
				if (i < num - 1)
				{
					this.stringBuilder.Append('\n');
				}
			}
		}

		// Token: 0x06002545 RID: 9541 RVA: 0x000DE599 File Offset: 0x000DC799
		public void AppendLine(string code)
		{
			this.Append(code);
			this.stringBuilder.Append('\n');
		}

		// Token: 0x06002546 RID: 9542 RVA: 0x000DE5B0 File Offset: 0x000DC7B0
		public void AppendLine(int count)
		{
			this.stringBuilder.Append('\n', count);
		}

		// Token: 0x06002547 RID: 9543 RVA: 0x000DE5C1 File Offset: 0x000DC7C1
		public void AppendFormat(string format, params object[] args)
		{
			this.Append(string.Format(format, args));
		}

		// Token: 0x06002548 RID: 9544 RVA: 0x000DE5D0 File Offset: 0x000DC7D0
		public void AppendLineFormat(string format, params object[] args)
		{
			this.AppendLine(string.Format(format, args));
		}

		// Token: 0x06002549 RID: 9545 RVA: 0x000DE5DF File Offset: 0x000DC7DF
		public override string ToString()
		{
			return this.stringBuilder.ToString();
		}

		// Token: 0x04001EBE RID: 7870
		private const char NewLine = '\n';

		// Token: 0x04001EBF RID: 7871
		private int indent;

		// Token: 0x04001EC0 RID: 7872
		private StringBuilder stringBuilder;
	}
}
