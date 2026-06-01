using System;

namespace I2.Loc
{
	// Token: 0x020004C5 RID: 1221
	public class RTLFixer
	{
		// Token: 0x06002806 RID: 10246 RVA: 0x000FBD8F File Offset: 0x000F9F8F
		public static string Fix(string str)
		{
			return RTLFixer.Fix(str, false, true);
		}

		// Token: 0x06002807 RID: 10247 RVA: 0x000FBD9C File Offset: 0x000F9F9C
		public static string Fix(string str, bool rtl)
		{
			if (rtl)
			{
				return RTLFixer.Fix(str);
			}
			string[] array = str.Split(' ', StringSplitOptions.None);
			string text = "";
			string text2 = "";
			foreach (string text3 in array)
			{
				if (char.IsLower(text3.ToLower()[text3.Length / 2]))
				{
					text = text + RTLFixer.Fix(text2) + text3 + " ";
					text2 = "";
				}
				else
				{
					text2 = text2 + text3 + " ";
				}
			}
			if (text2 != "")
			{
				text += RTLFixer.Fix(text2);
			}
			return text;
		}

		// Token: 0x06002808 RID: 10248 RVA: 0x000FBE40 File Offset: 0x000FA040
		public static string Fix(string str, bool showTashkeel, bool useHinduNumbers)
		{
			string text = HindiFixer.Fix(str);
			if (text != str)
			{
				return text;
			}
			RTLFixerTool.showTashkeel = showTashkeel;
			RTLFixerTool.useHinduNumbers = useHinduNumbers;
			if (str.Contains("\n"))
			{
				str = str.Replace("\n", Environment.NewLine);
			}
			if (!str.Contains(Environment.NewLine))
			{
				return RTLFixerTool.FixLine(str);
			}
			string[] array = new string[] { Environment.NewLine };
			string[] array2 = str.Split(array, StringSplitOptions.None);
			if (array2.Length == 0)
			{
				return RTLFixerTool.FixLine(str);
			}
			if (array2.Length == 1)
			{
				return RTLFixerTool.FixLine(str);
			}
			string text2 = RTLFixerTool.FixLine(array2[0]);
			int i = 1;
			if (array2.Length > 1)
			{
				while (i < array2.Length)
				{
					text2 = text2 + Environment.NewLine + RTLFixerTool.FixLine(array2[i]);
					i++;
				}
			}
			return text2;
		}
	}
}
