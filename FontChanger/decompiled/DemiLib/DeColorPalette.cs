using System;
using System.Globalization;
using UnityEngine;

namespace DG.DemiLib
{
	// Token: 0x02000002 RID: 2
	[Serializable]
	public class DeColorPalette
	{
		// Token: 0x06000001 RID: 1 RVA: 0x00002050 File Offset: 0x00000250
		public static Color HexToColor(string hex)
		{
			if (hex[0] == '#')
			{
				hex = hex.Substring(1);
			}
			int length = hex.Length;
			if (length < 6)
			{
				float num = ((float)DeColorPalette.HexToInt(hex[0]) + (float)DeColorPalette.HexToInt(hex[0]) * 16f) / 255f;
				float num2 = ((float)DeColorPalette.HexToInt(hex[1]) + (float)DeColorPalette.HexToInt(hex[1]) * 16f) / 255f;
				float num3 = ((float)DeColorPalette.HexToInt(hex[2]) + (float)DeColorPalette.HexToInt(hex[2]) * 16f) / 255f;
				float num4 = ((length == 4) ? (((float)DeColorPalette.HexToInt(hex[3]) + (float)DeColorPalette.HexToInt(hex[3]) * 16f) / 255f) : 1f);
				return new Color(num, num2, num3, num4);
			}
			float num5 = ((float)DeColorPalette.HexToInt(hex[1]) + (float)DeColorPalette.HexToInt(hex[0]) * 16f) / 255f;
			float num6 = ((float)DeColorPalette.HexToInt(hex[3]) + (float)DeColorPalette.HexToInt(hex[2]) * 16f) / 255f;
			float num7 = ((float)DeColorPalette.HexToInt(hex[5]) + (float)DeColorPalette.HexToInt(hex[4]) * 16f) / 255f;
			float num8 = ((length == 8) ? (((float)DeColorPalette.HexToInt(hex[7]) + (float)DeColorPalette.HexToInt(hex[6]) * 16f) / 255f) : 1f);
			return new Color(num5, num6, num7, num8);
		}

		// Token: 0x06000002 RID: 2 RVA: 0x000021EC File Offset: 0x000003EC
		private static int HexToInt(char hexVal)
		{
			return int.Parse(hexVal.ToString(), NumberStyles.HexNumber);
		}

		// Token: 0x04000001 RID: 1
		public DeColorGlobal global = new DeColorGlobal();

		// Token: 0x04000002 RID: 2
		public DeColorBG bg = new DeColorBG();

		// Token: 0x04000003 RID: 3
		public DeColorContent content = new DeColorContent();
	}
}
