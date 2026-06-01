using System;
using System.Text;

namespace System
{
	// Token: 0x02000147 RID: 327
	public static class StringNormalizationExtensions
	{
		// Token: 0x060008C6 RID: 2246 RVA: 0x000207DB File Offset: 0x0001E9DB
		public static bool IsNormalized(this string strInput)
		{
			return strInput.IsNormalized(NormalizationForm.FormC);
		}

		// Token: 0x060008C7 RID: 2247 RVA: 0x000207E4 File Offset: 0x0001E9E4
		public static bool IsNormalized(this string strInput, NormalizationForm normalizationForm)
		{
			if (strInput == null)
			{
				throw new ArgumentNullException("strInput");
			}
			return strInput.IsNormalized(normalizationForm);
		}

		// Token: 0x060008C8 RID: 2248 RVA: 0x000207FB File Offset: 0x0001E9FB
		public static string Normalize(this string strInput)
		{
			return strInput.Normalize(NormalizationForm.FormC);
		}

		// Token: 0x060008C9 RID: 2249 RVA: 0x00020804 File Offset: 0x0001EA04
		public static string Normalize(this string strInput, NormalizationForm normalizationForm)
		{
			if (strInput == null)
			{
				throw new ArgumentNullException("strInput");
			}
			return strInput.Normalize(normalizationForm);
		}
	}
}
