using System;
using System.Text;

namespace I2.Loc
{
	// Token: 0x020004CE RID: 1230
	public class StringObfucator
	{
		// Token: 0x0600281E RID: 10270 RVA: 0x000FD384 File Offset: 0x000FB584
		public static string Encode(string NormalString)
		{
			string text;
			try
			{
				text = StringObfucator.ToBase64(StringObfucator.XoREncode(NormalString));
			}
			catch (Exception)
			{
				text = null;
			}
			return text;
		}

		// Token: 0x0600281F RID: 10271 RVA: 0x000FD3B8 File Offset: 0x000FB5B8
		public static string Decode(string ObfucatedString)
		{
			string text;
			try
			{
				text = StringObfucator.XoREncode(StringObfucator.FromBase64(ObfucatedString));
			}
			catch (Exception)
			{
				text = null;
			}
			return text;
		}

		// Token: 0x06002820 RID: 10272 RVA: 0x000FD3EC File Offset: 0x000FB5EC
		private static string ToBase64(string regularString)
		{
			return Convert.ToBase64String(Encoding.UTF8.GetBytes(regularString));
		}

		// Token: 0x06002821 RID: 10273 RVA: 0x000FD400 File Offset: 0x000FB600
		private static string FromBase64(string base64string)
		{
			byte[] array = Convert.FromBase64String(base64string);
			return Encoding.UTF8.GetString(array, 0, array.Length);
		}

		// Token: 0x06002822 RID: 10274 RVA: 0x000FD424 File Offset: 0x000FB624
		private static string XoREncode(string NormalString)
		{
			string text;
			try
			{
				char[] stringObfuscatorPassword = StringObfucator.StringObfuscatorPassword;
				char[] array = NormalString.ToCharArray();
				int num = stringObfuscatorPassword.Length;
				int i = 0;
				int num2 = array.Length;
				while (i < num2)
				{
					array[i] = array[i] ^ stringObfuscatorPassword[i % num] ^ (char)((byte)((i % 2 == 0) ? (i * 23) : (-i * 51)));
					i++;
				}
				text = new string(array);
			}
			catch (Exception)
			{
				text = null;
			}
			return text;
		}

		// Token: 0x04001FEF RID: 8175
		public static char[] StringObfuscatorPassword = "ÝúbUu\u0010\u008b\u00b8CÁÂ§*4\u0013PÚ©-á©¾@T6D\u0089l\u000f±\u0091ÒWâuzÅm4GÐó\u0019Ø$=Í g,¥Q\u0083\të®iKEß r¡\u0019\u009f×6\u00160Ít \u00904öÃ\u0093~^«\u001cy\u0003:\u0090\u0096Èd\u0010\u008f1\u001a<Q\u008f\u0099ÛÝúbUu\u0010\u008b\u00b8CÁÂ§*4\u0013PÚ©-á©¾@T6D\u0089l\u000f±\u0091ÒWâuzÅm4GÐó\u0019Ø$=Í g,¥Q\u0083\të®iKEß r¡\u0019\u009f×6\u00160Ít \u00904öÃ\u0093~^«\u001cy\u0003:\u0090\u0096Èd".ToCharArray();
	}
}
