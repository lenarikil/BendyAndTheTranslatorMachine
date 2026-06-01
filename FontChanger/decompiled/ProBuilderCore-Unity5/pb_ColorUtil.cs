using System;
using System.Collections.Generic;
using UnityEngine;

namespace ProBuilder2.Common
{
	// Token: 0x0200000B RID: 11
	public static class pb_ColorUtil
	{
		// Token: 0x06000048 RID: 72 RVA: 0x000030E3 File Offset: 0x000014E3
		private static bool approx(float lhs, float rhs)
		{
			return Mathf.Abs(lhs - rhs) < Mathf.Epsilon;
		}

		// Token: 0x06000049 RID: 73 RVA: 0x000030F4 File Offset: 0x000014F4
		public static pb_XYZ_Color RGBToXYZ(Color col)
		{
			return pb_ColorUtil.RGBToXYZ(col.r, col.g, col.b);
		}

		// Token: 0x0600004A RID: 74 RVA: 0x00003110 File Offset: 0x00001510
		public static pb_XYZ_Color RGBToXYZ(float r, float g, float b)
		{
			if (r > 0.04045f)
			{
				r = Mathf.Pow((r + 0.055f) / 1.055f, 2.4f);
			}
			else
			{
				r /= 12.92f;
			}
			if (g > 0.04045f)
			{
				g = Mathf.Pow((g + 0.055f) / 1.055f, 2.4f);
			}
			else
			{
				g /= 12.92f;
			}
			if (b > 0.04045f)
			{
				b = Mathf.Pow((b + 0.055f) / 1.055f, 2.4f);
			}
			else
			{
				b /= 12.92f;
			}
			r *= 100f;
			g *= 100f;
			b *= 100f;
			float num = r * 0.4124f + g * 0.3576f + b * 0.1805f;
			float num2 = r * 0.2126f + g * 0.7152f + b * 0.0722f;
			float num3 = r * 0.0193f + g * 0.1192f + b * 0.9505f;
			return new pb_XYZ_Color(num, num2, num3);
		}

		// Token: 0x0600004B RID: 75 RVA: 0x00003220 File Offset: 0x00001620
		public static pb_CIE_Lab_Color XYZToCIE_Lab(pb_XYZ_Color xyz)
		{
			float num = xyz.x / 95.047f;
			float num2 = xyz.y / 100f;
			float num3 = xyz.z / 108.883f;
			if (num > 0.008856f)
			{
				num = Mathf.Pow(num, 0.33333334f);
			}
			else
			{
				num = 7.787f * num + 0.13793103f;
			}
			if (num2 > 0.008856f)
			{
				num2 = Mathf.Pow(num2, 0.33333334f);
			}
			else
			{
				num2 = 7.787f * num2 + 0.13793103f;
			}
			if (num3 > 0.008856f)
			{
				num3 = Mathf.Pow(num3, 0.33333334f);
			}
			else
			{
				num3 = 7.787f * num3 + 0.13793103f;
			}
			float num4 = 116f * num2 - 16f;
			float num5 = 500f * (num - num2);
			float num6 = 200f * (num2 - num3);
			return new pb_CIE_Lab_Color(num4, num5, num6);
		}

		// Token: 0x0600004C RID: 76 RVA: 0x00003300 File Offset: 0x00001700
		public static float DeltaE(pb_CIE_Lab_Color lhs, pb_CIE_Lab_Color rhs)
		{
			return Mathf.Sqrt(Mathf.Pow(lhs.L - rhs.L, 2f) + Mathf.Pow(lhs.a - rhs.a, 2f) + Mathf.Pow(lhs.b - rhs.b, 2f));
		}

		// Token: 0x0600004D RID: 77 RVA: 0x00003359 File Offset: 0x00001759
		public static Color HSVtoRGB(pb_HsvColor hsv)
		{
			return pb_ColorUtil.HSVtoRGB(hsv.h, hsv.s, hsv.v);
		}

		// Token: 0x0600004E RID: 78 RVA: 0x00003374 File Offset: 0x00001774
		public static Color HSVtoRGB(float h, float s, float v)
		{
			if (s == 0f)
			{
				return new Color(v, v, v, 1f);
			}
			h /= 60f;
			int num = (int)Mathf.Floor(h);
			float num2 = h - (float)num;
			float num3 = v * (1f - s);
			float num4 = v * (1f - s * num2);
			float num5 = v * (1f - s * (1f - num2));
			float num6;
			float num7;
			float num8;
			switch (num)
			{
			case 0:
				num6 = v;
				num7 = num5;
				num8 = num3;
				break;
			case 1:
				num6 = num4;
				num7 = v;
				num8 = num3;
				break;
			case 2:
				num6 = num3;
				num7 = v;
				num8 = num5;
				break;
			case 3:
				num6 = num3;
				num7 = num4;
				num8 = v;
				break;
			case 4:
				num6 = num5;
				num7 = num3;
				num8 = v;
				break;
			default:
				num6 = v;
				num7 = num3;
				num8 = num4;
				break;
			}
			return new Color(num6, num7, num8, 1f);
		}

		// Token: 0x0600004F RID: 79 RVA: 0x00003458 File Offset: 0x00001858
		public static pb_HsvColor RGBtoHSV(Color color)
		{
			float r = color.r;
			float b = color.b;
			float g = color.g;
			float num = Mathf.Min(Mathf.Min(r, g), b);
			float num2 = Mathf.Max(Mathf.Max(r, g), b);
			float num3 = num2;
			float num4 = num2 - num;
			float num5;
			float num6;
			if (num2 != 0f)
			{
				num5 = num4 / num2;
				if (pb_ColorUtil.approx(r, num2))
				{
					num6 = (g - b) / num4;
					if (float.IsNaN(num6))
					{
						num6 = 0f;
					}
				}
				else if (pb_ColorUtil.approx(g, num2))
				{
					num6 = 2f + (b - r) / num4;
				}
				else
				{
					num6 = 4f + (r - g) / num4;
				}
				num6 *= 60f;
				if (num6 < 0f)
				{
					num6 += 360f;
				}
				return new pb_HsvColor(num6, num5, num3);
			}
			num5 = 0f;
			num6 = 0f;
			return new pb_HsvColor(num6, num5, num3);
		}

		// Token: 0x06000050 RID: 80 RVA: 0x00003558 File Offset: 0x00001958
		public static string GetColorName(Color InColor)
		{
			pb_CIE_Lab_Color pb_CIE_Lab_Color = pb_CIE_Lab_Color.FromRGB(InColor);
			string text = "Unknown";
			float num = float.PositiveInfinity;
			foreach (KeyValuePair<string, pb_CIE_Lab_Color> keyValuePair in pb_ColorUtil.ColorNameLookup)
			{
				float num2 = Mathf.Abs(pb_ColorUtil.DeltaE(pb_CIE_Lab_Color, keyValuePair.Value));
				if (num2 < num)
				{
					num = num2;
					text = keyValuePair.Key;
				}
			}
			return text;
		}

		// Token: 0x06000051 RID: 81 RVA: 0x000035E8 File Offset: 0x000019E8
		private static pb_CIE_Lab_Color CIELabFromRGB(float R, float G, float B, float Scale)
		{
			float num = 1f / Scale;
			pb_XYZ_Color pb_XYZ_Color = pb_XYZ_Color.FromRGB(R * num, G * num, B * num);
			return pb_CIE_Lab_Color.FromXYZ(pb_XYZ_Color);
		}

		// Token: 0x0400001C RID: 28
		private static readonly Dictionary<string, pb_CIE_Lab_Color> ColorNameLookup = new Dictionary<string, pb_CIE_Lab_Color>
		{
			{
				"Acid Green",
				pb_ColorUtil.CIELabFromRGB(69f, 75f, 10f, 100f)
			},
			{
				"Aero",
				pb_ColorUtil.CIELabFromRGB(49f, 73f, 91f, 100f)
			},
			{
				"Aero Blue",
				pb_ColorUtil.CIELabFromRGB(79f, 100f, 90f, 100f)
			},
			{
				"African Violet",
				pb_ColorUtil.CIELabFromRGB(70f, 52f, 75f, 100f)
			},
			{
				"Air Force Blue (RAF)",
				pb_ColorUtil.CIELabFromRGB(36f, 54f, 66f, 100f)
			},
			{
				"Air Force Blue (USAF)",
				pb_ColorUtil.CIELabFromRGB(0f, 19f, 56f, 100f)
			},
			{
				"Air Superiority Blue",
				pb_ColorUtil.CIELabFromRGB(45f, 63f, 76f, 100f)
			},
			{
				"Alabama Crimson",
				pb_ColorUtil.CIELabFromRGB(69f, 0f, 16f, 100f)
			},
			{
				"Alice Blue",
				pb_ColorUtil.CIELabFromRGB(94f, 97f, 100f, 100f)
			},
			{
				"Alizarin Crimson",
				pb_ColorUtil.CIELabFromRGB(89f, 15f, 21f, 100f)
			},
			{
				"Alloy Orange",
				pb_ColorUtil.CIELabFromRGB(77f, 38f, 6f, 100f)
			},
			{
				"Almond",
				pb_ColorUtil.CIELabFromRGB(94f, 87f, 80f, 100f)
			},
			{
				"Amaranth",
				pb_ColorUtil.CIELabFromRGB(90f, 17f, 31f, 100f)
			},
			{
				"Amaranth Deep Purple",
				pb_ColorUtil.CIELabFromRGB(67f, 15f, 31f, 100f)
			},
			{
				"Amaranth Pink",
				pb_ColorUtil.CIELabFromRGB(95f, 61f, 73f, 100f)
			},
			{
				"Amaranth Purple",
				pb_ColorUtil.CIELabFromRGB(67f, 15f, 31f, 100f)
			},
			{
				"Amaranth Red",
				pb_ColorUtil.CIELabFromRGB(83f, 13f, 18f, 100f)
			},
			{
				"Amazon",
				pb_ColorUtil.CIELabFromRGB(23f, 48f, 34f, 100f)
			},
			{
				"Amber",
				pb_ColorUtil.CIELabFromRGB(100f, 75f, 0f, 100f)
			},
			{
				"Amber (SAE/ECE)",
				pb_ColorUtil.CIELabFromRGB(100f, 49f, 0f, 100f)
			},
			{
				"American Rose",
				pb_ColorUtil.CIELabFromRGB(100f, 1f, 24f, 100f)
			},
			{
				"Amethyst",
				pb_ColorUtil.CIELabFromRGB(60f, 40f, 80f, 100f)
			},
			{
				"Android Green",
				pb_ColorUtil.CIELabFromRGB(64f, 78f, 22f, 100f)
			},
			{
				"Anti-Flash White",
				pb_ColorUtil.CIELabFromRGB(95f, 95f, 96f, 100f)
			},
			{
				"Antique Brass",
				pb_ColorUtil.CIELabFromRGB(80f, 58f, 46f, 100f)
			},
			{
				"Antique Bronze",
				pb_ColorUtil.CIELabFromRGB(40f, 36f, 12f, 100f)
			},
			{
				"Antique Fuchsia",
				pb_ColorUtil.CIELabFromRGB(57f, 36f, 51f, 100f)
			},
			{
				"Antique Ruby",
				pb_ColorUtil.CIELabFromRGB(52f, 11f, 18f, 100f)
			},
			{
				"Antique White",
				pb_ColorUtil.CIELabFromRGB(98f, 92f, 84f, 100f)
			},
			{
				"Ao (English)",
				pb_ColorUtil.CIELabFromRGB(0f, 50f, 0f, 100f)
			},
			{
				"Apple Green",
				pb_ColorUtil.CIELabFromRGB(55f, 71f, 0f, 100f)
			},
			{
				"Apricot",
				pb_ColorUtil.CIELabFromRGB(98f, 81f, 69f, 100f)
			},
			{
				"Aqua",
				pb_ColorUtil.CIELabFromRGB(0f, 100f, 100f, 100f)
			},
			{
				"Aquamarine",
				pb_ColorUtil.CIELabFromRGB(50f, 100f, 83f, 100f)
			},
			{
				"Army Green",
				pb_ColorUtil.CIELabFromRGB(29f, 33f, 13f, 100f)
			},
			{
				"Arsenic",
				pb_ColorUtil.CIELabFromRGB(23f, 27f, 29f, 100f)
			},
			{
				"Artichoke",
				pb_ColorUtil.CIELabFromRGB(56f, 59f, 47f, 100f)
			},
			{
				"Arylide Yellow",
				pb_ColorUtil.CIELabFromRGB(91f, 84f, 42f, 100f)
			},
			{
				"Ash Grey",
				pb_ColorUtil.CIELabFromRGB(70f, 75f, 71f, 100f)
			},
			{
				"Asparagus",
				pb_ColorUtil.CIELabFromRGB(53f, 66f, 42f, 100f)
			},
			{
				"Atomic Tangerine",
				pb_ColorUtil.CIELabFromRGB(100f, 60f, 40f, 100f)
			},
			{
				"Auburn",
				pb_ColorUtil.CIELabFromRGB(65f, 16f, 16f, 100f)
			},
			{
				"Aureolin",
				pb_ColorUtil.CIELabFromRGB(99f, 93f, 0f, 100f)
			},
			{
				"AuroMetalSaurus",
				pb_ColorUtil.CIELabFromRGB(43f, 50f, 50f, 100f)
			},
			{
				"Avocado",
				pb_ColorUtil.CIELabFromRGB(34f, 51f, 1f, 100f)
			},
			{
				"Azure",
				pb_ColorUtil.CIELabFromRGB(0f, 50f, 100f, 100f)
			},
			{
				"Azure (Web Color)",
				pb_ColorUtil.CIELabFromRGB(94f, 100f, 100f, 100f)
			},
			{
				"Azure Mist",
				pb_ColorUtil.CIELabFromRGB(94f, 100f, 100f, 100f)
			},
			{
				"Azureish White",
				pb_ColorUtil.CIELabFromRGB(86f, 91f, 96f, 100f)
			},
			{
				"Baby Blue",
				pb_ColorUtil.CIELabFromRGB(54f, 81f, 94f, 100f)
			},
			{
				"Baby Blue Eyes",
				pb_ColorUtil.CIELabFromRGB(63f, 79f, 95f, 100f)
			},
			{
				"Baby Pink",
				pb_ColorUtil.CIELabFromRGB(96f, 76f, 76f, 100f)
			},
			{
				"Baby Powder",
				pb_ColorUtil.CIELabFromRGB(100f, 100f, 98f, 100f)
			},
			{
				"Baker-Miller Pink",
				pb_ColorUtil.CIELabFromRGB(100f, 57f, 69f, 100f)
			},
			{
				"Ball Blue",
				pb_ColorUtil.CIELabFromRGB(13f, 67f, 80f, 100f)
			},
			{
				"Banana Mania",
				pb_ColorUtil.CIELabFromRGB(98f, 91f, 71f, 100f)
			},
			{
				"Banana Yellow",
				pb_ColorUtil.CIELabFromRGB(100f, 88f, 21f, 100f)
			},
			{
				"Bangladesh Green",
				pb_ColorUtil.CIELabFromRGB(0f, 42f, 31f, 100f)
			},
			{
				"Barbie Pink",
				pb_ColorUtil.CIELabFromRGB(88f, 13f, 54f, 100f)
			},
			{
				"Barn Red",
				pb_ColorUtil.CIELabFromRGB(49f, 4f, 1f, 100f)
			},
			{
				"Battleship Grey",
				pb_ColorUtil.CIELabFromRGB(52f, 52f, 51f, 100f)
			},
			{
				"Bazaar",
				pb_ColorUtil.CIELabFromRGB(60f, 47f, 48f, 100f)
			},
			{
				"Beau Blue",
				pb_ColorUtil.CIELabFromRGB(74f, 83f, 90f, 100f)
			},
			{
				"Beaver",
				pb_ColorUtil.CIELabFromRGB(62f, 51f, 44f, 100f)
			},
			{
				"Beige",
				pb_ColorUtil.CIELabFromRGB(96f, 96f, 86f, 100f)
			},
			{
				"B'dazzled Blue",
				pb_ColorUtil.CIELabFromRGB(18f, 35f, 58f, 100f)
			},
			{
				"Big Dip O’ruby",
				pb_ColorUtil.CIELabFromRGB(61f, 15f, 26f, 100f)
			},
			{
				"Bisque",
				pb_ColorUtil.CIELabFromRGB(100f, 89f, 77f, 100f)
			},
			{
				"Bistre",
				pb_ColorUtil.CIELabFromRGB(24f, 17f, 12f, 100f)
			},
			{
				"Bistre Brown",
				pb_ColorUtil.CIELabFromRGB(59f, 44f, 9f, 100f)
			},
			{
				"Bitter Lemon",
				pb_ColorUtil.CIELabFromRGB(79f, 88f, 5f, 100f)
			},
			{
				"Bitter Lime",
				pb_ColorUtil.CIELabFromRGB(75f, 100f, 0f, 100f)
			},
			{
				"Bittersweet",
				pb_ColorUtil.CIELabFromRGB(100f, 44f, 37f, 100f)
			},
			{
				"Bittersweet Shimmer",
				pb_ColorUtil.CIELabFromRGB(75f, 31f, 32f, 100f)
			},
			{
				"Black",
				pb_ColorUtil.CIELabFromRGB(0f, 0f, 0f, 100f)
			},
			{
				"Black Bean",
				pb_ColorUtil.CIELabFromRGB(24f, 5f, 1f, 100f)
			},
			{
				"Black Leather Jacket",
				pb_ColorUtil.CIELabFromRGB(15f, 21f, 16f, 100f)
			},
			{
				"Black Olive",
				pb_ColorUtil.CIELabFromRGB(23f, 24f, 21f, 100f)
			},
			{
				"Blanched Almond",
				pb_ColorUtil.CIELabFromRGB(100f, 92f, 80f, 100f)
			},
			{
				"Blast-Off Bronze",
				pb_ColorUtil.CIELabFromRGB(65f, 44f, 39f, 100f)
			},
			{
				"Bleu De France",
				pb_ColorUtil.CIELabFromRGB(19f, 55f, 91f, 100f)
			},
			{
				"Blizzard Blue",
				pb_ColorUtil.CIELabFromRGB(67f, 90f, 93f, 100f)
			},
			{
				"Blond",
				pb_ColorUtil.CIELabFromRGB(98f, 94f, 75f, 100f)
			},
			{
				"Blue",
				pb_ColorUtil.CIELabFromRGB(0f, 0f, 100f, 100f)
			},
			{
				"Blue (Crayola)",
				pb_ColorUtil.CIELabFromRGB(12f, 46f, 100f, 100f)
			},
			{
				"Blue (Munsell)",
				pb_ColorUtil.CIELabFromRGB(0f, 58f, 69f, 100f)
			},
			{
				"Blue (NCS)",
				pb_ColorUtil.CIELabFromRGB(0f, 53f, 74f, 100f)
			},
			{
				"Blue (Pantone)",
				pb_ColorUtil.CIELabFromRGB(0f, 9f, 66f, 100f)
			},
			{
				"Blue (Pigment)",
				pb_ColorUtil.CIELabFromRGB(20f, 20f, 60f, 100f)
			},
			{
				"Blue (RYB)",
				pb_ColorUtil.CIELabFromRGB(1f, 28f, 100f, 100f)
			},
			{
				"Blue Bell",
				pb_ColorUtil.CIELabFromRGB(64f, 64f, 82f, 100f)
			},
			{
				"Blue-Gray",
				pb_ColorUtil.CIELabFromRGB(40f, 60f, 80f, 100f)
			},
			{
				"Blue-Green",
				pb_ColorUtil.CIELabFromRGB(5f, 60f, 73f, 100f)
			},
			{
				"Blue Lagoon",
				pb_ColorUtil.CIELabFromRGB(37f, 58f, 63f, 100f)
			},
			{
				"Blue-Magenta Violet",
				pb_ColorUtil.CIELabFromRGB(33f, 21f, 57f, 100f)
			},
			{
				"Blue Sapphire",
				pb_ColorUtil.CIELabFromRGB(7f, 38f, 50f, 100f)
			},
			{
				"Blue-Violet",
				pb_ColorUtil.CIELabFromRGB(54f, 17f, 89f, 100f)
			},
			{
				"Blue Yonder",
				pb_ColorUtil.CIELabFromRGB(31f, 45f, 65f, 100f)
			},
			{
				"Blueberry",
				pb_ColorUtil.CIELabFromRGB(31f, 53f, 97f, 100f)
			},
			{
				"Bluebonnet",
				pb_ColorUtil.CIELabFromRGB(11f, 11f, 94f, 100f)
			},
			{
				"Blush",
				pb_ColorUtil.CIELabFromRGB(87f, 36f, 51f, 100f)
			},
			{
				"Bole",
				pb_ColorUtil.CIELabFromRGB(47f, 27f, 23f, 100f)
			},
			{
				"Bondi Blue",
				pb_ColorUtil.CIELabFromRGB(0f, 58f, 71f, 100f)
			},
			{
				"Bone",
				pb_ColorUtil.CIELabFromRGB(89f, 85f, 79f, 100f)
			},
			{
				"Boston University Red",
				pb_ColorUtil.CIELabFromRGB(80f, 0f, 0f, 100f)
			},
			{
				"Bottle Green",
				pb_ColorUtil.CIELabFromRGB(0f, 42f, 31f, 100f)
			},
			{
				"Boysenberry",
				pb_ColorUtil.CIELabFromRGB(53f, 20f, 38f, 100f)
			},
			{
				"Brandeis Blue",
				pb_ColorUtil.CIELabFromRGB(0f, 44f, 100f, 100f)
			},
			{
				"Brass",
				pb_ColorUtil.CIELabFromRGB(71f, 65f, 26f, 100f)
			},
			{
				"Brick Red",
				pb_ColorUtil.CIELabFromRGB(80f, 25f, 33f, 100f)
			},
			{
				"Bright Cerulean",
				pb_ColorUtil.CIELabFromRGB(11f, 67f, 84f, 100f)
			},
			{
				"Bright Green",
				pb_ColorUtil.CIELabFromRGB(40f, 100f, 0f, 100f)
			},
			{
				"Bright Lavender",
				pb_ColorUtil.CIELabFromRGB(75f, 58f, 89f, 100f)
			},
			{
				"Bright Lilac",
				pb_ColorUtil.CIELabFromRGB(85f, 57f, 94f, 100f)
			},
			{
				"Bright Maroon",
				pb_ColorUtil.CIELabFromRGB(76f, 13f, 28f, 100f)
			},
			{
				"Bright Navy Blue",
				pb_ColorUtil.CIELabFromRGB(10f, 45f, 82f, 100f)
			},
			{
				"Bright Pink",
				pb_ColorUtil.CIELabFromRGB(100f, 0f, 50f, 100f)
			},
			{
				"Bright Turquoise",
				pb_ColorUtil.CIELabFromRGB(3f, 91f, 87f, 100f)
			},
			{
				"Bright Ube",
				pb_ColorUtil.CIELabFromRGB(82f, 62f, 91f, 100f)
			},
			{
				"Brilliant Azure",
				pb_ColorUtil.CIELabFromRGB(20f, 60f, 100f, 100f)
			},
			{
				"Brilliant Lavender",
				pb_ColorUtil.CIELabFromRGB(96f, 73f, 100f, 100f)
			},
			{
				"Brilliant Rose",
				pb_ColorUtil.CIELabFromRGB(100f, 33f, 64f, 100f)
			},
			{
				"Brink Pink",
				pb_ColorUtil.CIELabFromRGB(98f, 38f, 50f, 100f)
			},
			{
				"British Racing Green",
				pb_ColorUtil.CIELabFromRGB(0f, 26f, 15f, 100f)
			},
			{
				"Bronze",
				pb_ColorUtil.CIELabFromRGB(80f, 50f, 20f, 100f)
			},
			{
				"Bronze Yellow",
				pb_ColorUtil.CIELabFromRGB(45f, 44f, 0f, 100f)
			},
			{
				"Brown (Traditional)",
				pb_ColorUtil.CIELabFromRGB(59f, 29f, 0f, 100f)
			},
			{
				"Brown (Web)",
				pb_ColorUtil.CIELabFromRGB(65f, 16f, 16f, 100f)
			},
			{
				"Brown-Nose",
				pb_ColorUtil.CIELabFromRGB(42f, 27f, 14f, 100f)
			},
			{
				"Brown Yellow",
				pb_ColorUtil.CIELabFromRGB(80f, 60f, 40f, 100f)
			},
			{
				"Brunswick Green",
				pb_ColorUtil.CIELabFromRGB(11f, 30f, 24f, 100f)
			},
			{
				"Bubble Gum",
				pb_ColorUtil.CIELabFromRGB(100f, 76f, 80f, 100f)
			},
			{
				"Bubbles",
				pb_ColorUtil.CIELabFromRGB(91f, 100f, 100f, 100f)
			},
			{
				"Buff",
				pb_ColorUtil.CIELabFromRGB(94f, 86f, 51f, 100f)
			},
			{
				"Bud Green",
				pb_ColorUtil.CIELabFromRGB(48f, 71f, 38f, 100f)
			},
			{
				"Bulgarian Rose",
				pb_ColorUtil.CIELabFromRGB(28f, 2f, 3f, 100f)
			},
			{
				"Burgundy",
				pb_ColorUtil.CIELabFromRGB(50f, 0f, 13f, 100f)
			},
			{
				"Burlywood",
				pb_ColorUtil.CIELabFromRGB(87f, 72f, 53f, 100f)
			},
			{
				"Burnt Orange",
				pb_ColorUtil.CIELabFromRGB(80f, 33f, 0f, 100f)
			},
			{
				"Burnt Sienna",
				pb_ColorUtil.CIELabFromRGB(91f, 45f, 32f, 100f)
			},
			{
				"Burnt Umber",
				pb_ColorUtil.CIELabFromRGB(54f, 20f, 14f, 100f)
			},
			{
				"Byzantine",
				pb_ColorUtil.CIELabFromRGB(74f, 20f, 64f, 100f)
			},
			{
				"Byzantium",
				pb_ColorUtil.CIELabFromRGB(44f, 16f, 39f, 100f)
			},
			{
				"Cadet",
				pb_ColorUtil.CIELabFromRGB(33f, 41f, 45f, 100f)
			},
			{
				"Cadet Blue",
				pb_ColorUtil.CIELabFromRGB(37f, 62f, 63f, 100f)
			},
			{
				"Cadet Grey",
				pb_ColorUtil.CIELabFromRGB(57f, 64f, 69f, 100f)
			},
			{
				"Cadmium Green",
				pb_ColorUtil.CIELabFromRGB(0f, 42f, 24f, 100f)
			},
			{
				"Cadmium Orange",
				pb_ColorUtil.CIELabFromRGB(93f, 53f, 18f, 100f)
			},
			{
				"Cadmium Red",
				pb_ColorUtil.CIELabFromRGB(89f, 0f, 13f, 100f)
			},
			{
				"Cadmium Yellow",
				pb_ColorUtil.CIELabFromRGB(100f, 96f, 0f, 100f)
			},
			{
				"Cafe Au Lait",
				pb_ColorUtil.CIELabFromRGB(65f, 48f, 36f, 100f)
			},
			{
				"Cafe Noir",
				pb_ColorUtil.CIELabFromRGB(29f, 21f, 13f, 100f)
			},
			{
				"Cal Poly Green",
				pb_ColorUtil.CIELabFromRGB(12f, 30f, 17f, 100f)
			},
			{
				"Cambridge Blue",
				pb_ColorUtil.CIELabFromRGB(64f, 76f, 68f, 100f)
			},
			{
				"Camel",
				pb_ColorUtil.CIELabFromRGB(76f, 60f, 42f, 100f)
			},
			{
				"Cameo Pink",
				pb_ColorUtil.CIELabFromRGB(94f, 73f, 80f, 100f)
			},
			{
				"Camouflage Green",
				pb_ColorUtil.CIELabFromRGB(47f, 53f, 42f, 100f)
			},
			{
				"Canary Yellow",
				pb_ColorUtil.CIELabFromRGB(100f, 94f, 0f, 100f)
			},
			{
				"Candy Apple Red",
				pb_ColorUtil.CIELabFromRGB(100f, 3f, 0f, 100f)
			},
			{
				"Candy Pink",
				pb_ColorUtil.CIELabFromRGB(89f, 44f, 48f, 100f)
			},
			{
				"Capri",
				pb_ColorUtil.CIELabFromRGB(0f, 75f, 100f, 100f)
			},
			{
				"Caput Mortuum",
				pb_ColorUtil.CIELabFromRGB(35f, 15f, 13f, 100f)
			},
			{
				"Cardinal",
				pb_ColorUtil.CIELabFromRGB(77f, 12f, 23f, 100f)
			},
			{
				"Caribbean Green",
				pb_ColorUtil.CIELabFromRGB(0f, 80f, 60f, 100f)
			},
			{
				"Carmine",
				pb_ColorUtil.CIELabFromRGB(59f, 0f, 9f, 100f)
			},
			{
				"Carmine (M&P)",
				pb_ColorUtil.CIELabFromRGB(84f, 0f, 25f, 100f)
			},
			{
				"Carmine Pink",
				pb_ColorUtil.CIELabFromRGB(92f, 30f, 26f, 100f)
			},
			{
				"Carmine Red",
				pb_ColorUtil.CIELabFromRGB(100f, 0f, 22f, 100f)
			},
			{
				"Carnation Pink",
				pb_ColorUtil.CIELabFromRGB(100f, 65f, 79f, 100f)
			},
			{
				"Carnelian",
				pb_ColorUtil.CIELabFromRGB(70f, 11f, 11f, 100f)
			},
			{
				"Carolina Blue",
				pb_ColorUtil.CIELabFromRGB(34f, 63f, 83f, 100f)
			},
			{
				"Carrot Orange",
				pb_ColorUtil.CIELabFromRGB(93f, 57f, 13f, 100f)
			},
			{
				"Castleton Green",
				pb_ColorUtil.CIELabFromRGB(0f, 34f, 25f, 100f)
			},
			{
				"Catalina Blue",
				pb_ColorUtil.CIELabFromRGB(2f, 16f, 47f, 100f)
			},
			{
				"Catawba",
				pb_ColorUtil.CIELabFromRGB(44f, 21f, 26f, 100f)
			},
			{
				"Cedar Chest",
				pb_ColorUtil.CIELabFromRGB(79f, 35f, 29f, 100f)
			},
			{
				"Ceil",
				pb_ColorUtil.CIELabFromRGB(57f, 63f, 81f, 100f)
			},
			{
				"Celadon",
				pb_ColorUtil.CIELabFromRGB(67f, 88f, 69f, 100f)
			},
			{
				"Celadon Blue",
				pb_ColorUtil.CIELabFromRGB(0f, 48f, 65f, 100f)
			},
			{
				"Celadon Green",
				pb_ColorUtil.CIELabFromRGB(18f, 52f, 49f, 100f)
			},
			{
				"Celeste",
				pb_ColorUtil.CIELabFromRGB(70f, 100f, 100f, 100f)
			},
			{
				"Celestial Blue",
				pb_ColorUtil.CIELabFromRGB(29f, 59f, 82f, 100f)
			},
			{
				"Cerise",
				pb_ColorUtil.CIELabFromRGB(87f, 19f, 39f, 100f)
			},
			{
				"Cerise Pink",
				pb_ColorUtil.CIELabFromRGB(93f, 23f, 51f, 100f)
			},
			{
				"Cerulean",
				pb_ColorUtil.CIELabFromRGB(0f, 48f, 65f, 100f)
			},
			{
				"Cerulean Blue",
				pb_ColorUtil.CIELabFromRGB(16f, 32f, 75f, 100f)
			},
			{
				"Cerulean Frost",
				pb_ColorUtil.CIELabFromRGB(43f, 61f, 76f, 100f)
			},
			{
				"CG Blue",
				pb_ColorUtil.CIELabFromRGB(0f, 48f, 65f, 100f)
			},
			{
				"CG Red",
				pb_ColorUtil.CIELabFromRGB(88f, 24f, 19f, 100f)
			},
			{
				"Chamoisee",
				pb_ColorUtil.CIELabFromRGB(63f, 47f, 35f, 100f)
			},
			{
				"Champagne",
				pb_ColorUtil.CIELabFromRGB(97f, 91f, 81f, 100f)
			},
			{
				"Charcoal",
				pb_ColorUtil.CIELabFromRGB(21f, 27f, 31f, 100f)
			},
			{
				"Charleston Green",
				pb_ColorUtil.CIELabFromRGB(14f, 17f, 17f, 100f)
			},
			{
				"Charm Pink",
				pb_ColorUtil.CIELabFromRGB(90f, 56f, 67f, 100f)
			},
			{
				"Chartreuse (Traditional)",
				pb_ColorUtil.CIELabFromRGB(87f, 100f, 0f, 100f)
			},
			{
				"Chartreuse (Web)",
				pb_ColorUtil.CIELabFromRGB(50f, 100f, 0f, 100f)
			},
			{
				"Cherry",
				pb_ColorUtil.CIELabFromRGB(87f, 19f, 39f, 100f)
			},
			{
				"Cherry Blossom Pink",
				pb_ColorUtil.CIELabFromRGB(100f, 72f, 77f, 100f)
			},
			{
				"Chestnut",
				pb_ColorUtil.CIELabFromRGB(58f, 27f, 21f, 100f)
			},
			{
				"China Pink",
				pb_ColorUtil.CIELabFromRGB(87f, 44f, 63f, 100f)
			},
			{
				"China Rose",
				pb_ColorUtil.CIELabFromRGB(66f, 32f, 43f, 100f)
			},
			{
				"Chinese Red",
				pb_ColorUtil.CIELabFromRGB(67f, 22f, 12f, 100f)
			},
			{
				"Chinese Violet",
				pb_ColorUtil.CIELabFromRGB(52f, 38f, 53f, 100f)
			},
			{
				"Chocolate (Traditional)",
				pb_ColorUtil.CIELabFromRGB(48f, 25f, 0f, 100f)
			},
			{
				"Chocolate (Web)",
				pb_ColorUtil.CIELabFromRGB(82f, 41f, 12f, 100f)
			},
			{
				"Chrome Yellow",
				pb_ColorUtil.CIELabFromRGB(100f, 65f, 0f, 100f)
			},
			{
				"Cinereous",
				pb_ColorUtil.CIELabFromRGB(60f, 51f, 48f, 100f)
			},
			{
				"Cinnabar",
				pb_ColorUtil.CIELabFromRGB(89f, 26f, 20f, 100f)
			},
			{
				"Cinnamon",
				pb_ColorUtil.CIELabFromRGB(82f, 41f, 12f, 100f)
			},
			{
				"Citrine",
				pb_ColorUtil.CIELabFromRGB(89f, 82f, 4f, 100f)
			},
			{
				"Citron",
				pb_ColorUtil.CIELabFromRGB(62f, 66f, 12f, 100f)
			},
			{
				"Claret",
				pb_ColorUtil.CIELabFromRGB(50f, 9f, 20f, 100f)
			},
			{
				"Classic Rose",
				pb_ColorUtil.CIELabFromRGB(98f, 80f, 91f, 100f)
			},
			{
				"Cobalt Blue",
				pb_ColorUtil.CIELabFromRGB(0f, 28f, 67f, 100f)
			},
			{
				"Cocoa Brown",
				pb_ColorUtil.CIELabFromRGB(82f, 41f, 12f, 100f)
			},
			{
				"Coconut",
				pb_ColorUtil.CIELabFromRGB(59f, 35f, 24f, 100f)
			},
			{
				"Coffee",
				pb_ColorUtil.CIELabFromRGB(44f, 31f, 22f, 100f)
			},
			{
				"Columbia Blue",
				pb_ColorUtil.CIELabFromRGB(77f, 85f, 89f, 100f)
			},
			{
				"Congo Pink",
				pb_ColorUtil.CIELabFromRGB(97f, 51f, 47f, 100f)
			},
			{
				"Cool Black",
				pb_ColorUtil.CIELabFromRGB(0f, 18f, 39f, 100f)
			},
			{
				"Cool Grey",
				pb_ColorUtil.CIELabFromRGB(55f, 57f, 67f, 100f)
			},
			{
				"Copper",
				pb_ColorUtil.CIELabFromRGB(72f, 45f, 20f, 100f)
			},
			{
				"Copper (Crayola)",
				pb_ColorUtil.CIELabFromRGB(85f, 54f, 40f, 100f)
			},
			{
				"Copper Penny",
				pb_ColorUtil.CIELabFromRGB(68f, 44f, 41f, 100f)
			},
			{
				"Copper Red",
				pb_ColorUtil.CIELabFromRGB(80f, 43f, 32f, 100f)
			},
			{
				"Copper Rose",
				pb_ColorUtil.CIELabFromRGB(60f, 40f, 40f, 100f)
			},
			{
				"Coquelicot",
				pb_ColorUtil.CIELabFromRGB(100f, 22f, 0f, 100f)
			},
			{
				"Coral",
				pb_ColorUtil.CIELabFromRGB(100f, 50f, 31f, 100f)
			},
			{
				"Coral Pink",
				pb_ColorUtil.CIELabFromRGB(97f, 51f, 47f, 100f)
			},
			{
				"Coral Red",
				pb_ColorUtil.CIELabFromRGB(100f, 25f, 25f, 100f)
			},
			{
				"Cordovan",
				pb_ColorUtil.CIELabFromRGB(54f, 25f, 27f, 100f)
			},
			{
				"Corn",
				pb_ColorUtil.CIELabFromRGB(98f, 93f, 36f, 100f)
			},
			{
				"Cornell Red",
				pb_ColorUtil.CIELabFromRGB(70f, 11f, 11f, 100f)
			},
			{
				"Cornflower Blue",
				pb_ColorUtil.CIELabFromRGB(39f, 58f, 93f, 100f)
			},
			{
				"Cornsilk",
				pb_ColorUtil.CIELabFromRGB(100f, 97f, 86f, 100f)
			},
			{
				"Cosmic Latte",
				pb_ColorUtil.CIELabFromRGB(100f, 97f, 91f, 100f)
			},
			{
				"Coyote Brown",
				pb_ColorUtil.CIELabFromRGB(51f, 38f, 24f, 100f)
			},
			{
				"Cotton Candy",
				pb_ColorUtil.CIELabFromRGB(100f, 74f, 85f, 100f)
			},
			{
				"Cream",
				pb_ColorUtil.CIELabFromRGB(100f, 99f, 82f, 100f)
			},
			{
				"Crimson",
				pb_ColorUtil.CIELabFromRGB(86f, 8f, 24f, 100f)
			},
			{
				"Crimson Glory",
				pb_ColorUtil.CIELabFromRGB(75f, 0f, 20f, 100f)
			},
			{
				"Crimson Red",
				pb_ColorUtil.CIELabFromRGB(60f, 0f, 0f, 100f)
			},
			{
				"Cyan",
				pb_ColorUtil.CIELabFromRGB(0f, 100f, 100f, 100f)
			},
			{
				"Cyan Azure",
				pb_ColorUtil.CIELabFromRGB(31f, 51f, 71f, 100f)
			},
			{
				"Cyan-Blue Azure",
				pb_ColorUtil.CIELabFromRGB(27f, 51f, 75f, 100f)
			},
			{
				"Cyan Cobalt Blue",
				pb_ColorUtil.CIELabFromRGB(16f, 35f, 61f, 100f)
			},
			{
				"Cyan Cornflower Blue",
				pb_ColorUtil.CIELabFromRGB(9f, 55f, 76f, 100f)
			},
			{
				"Cyan (Process)",
				pb_ColorUtil.CIELabFromRGB(0f, 72f, 92f, 100f)
			},
			{
				"Cyber Grape",
				pb_ColorUtil.CIELabFromRGB(35f, 26f, 49f, 100f)
			},
			{
				"Cyber Yellow",
				pb_ColorUtil.CIELabFromRGB(100f, 83f, 0f, 100f)
			},
			{
				"Daffodil",
				pb_ColorUtil.CIELabFromRGB(100f, 100f, 19f, 100f)
			},
			{
				"Dandelion",
				pb_ColorUtil.CIELabFromRGB(94f, 88f, 19f, 100f)
			},
			{
				"Dark Blue",
				pb_ColorUtil.CIELabFromRGB(0f, 0f, 55f, 100f)
			},
			{
				"Dark Blue-Gray",
				pb_ColorUtil.CIELabFromRGB(40f, 40f, 60f, 100f)
			},
			{
				"Dark Brown",
				pb_ColorUtil.CIELabFromRGB(40f, 26f, 13f, 100f)
			},
			{
				"Dark Brown-Tangelo",
				pb_ColorUtil.CIELabFromRGB(53f, 40f, 31f, 100f)
			},
			{
				"Dark Byzantium",
				pb_ColorUtil.CIELabFromRGB(36f, 22f, 33f, 100f)
			},
			{
				"Dark Candy Apple Red",
				pb_ColorUtil.CIELabFromRGB(64f, 0f, 0f, 100f)
			},
			{
				"Dark Cerulean",
				pb_ColorUtil.CIELabFromRGB(3f, 27f, 49f, 100f)
			},
			{
				"Dark Chestnut",
				pb_ColorUtil.CIELabFromRGB(60f, 41f, 38f, 100f)
			},
			{
				"Dark Coral",
				pb_ColorUtil.CIELabFromRGB(80f, 36f, 27f, 100f)
			},
			{
				"Dark Cyan",
				pb_ColorUtil.CIELabFromRGB(0f, 55f, 55f, 100f)
			},
			{
				"Dark Electric Blue",
				pb_ColorUtil.CIELabFromRGB(33f, 41f, 47f, 100f)
			},
			{
				"Dark Goldenrod",
				pb_ColorUtil.CIELabFromRGB(72f, 53f, 4f, 100f)
			},
			{
				"Dark Gray (X11)",
				pb_ColorUtil.CIELabFromRGB(66f, 66f, 66f, 100f)
			},
			{
				"Dark Green",
				pb_ColorUtil.CIELabFromRGB(0f, 20f, 13f, 100f)
			},
			{
				"Dark Green (X11)",
				pb_ColorUtil.CIELabFromRGB(0f, 39f, 0f, 100f)
			},
			{
				"Dark Imperial Blue",
				pb_ColorUtil.CIELabFromRGB(0f, 25f, 42f, 100f)
			},
			{
				"Dark Imperial-er Blue",
				pb_ColorUtil.CIELabFromRGB(0f, 8f, 49f, 100f)
			},
			{
				"Dark Jungle Green",
				pb_ColorUtil.CIELabFromRGB(10f, 14f, 13f, 100f)
			},
			{
				"Dark Khaki",
				pb_ColorUtil.CIELabFromRGB(74f, 72f, 42f, 100f)
			},
			{
				"Dark Lava",
				pb_ColorUtil.CIELabFromRGB(28f, 24f, 20f, 100f)
			},
			{
				"Dark Lavender",
				pb_ColorUtil.CIELabFromRGB(45f, 31f, 59f, 100f)
			},
			{
				"Dark Liver",
				pb_ColorUtil.CIELabFromRGB(33f, 29f, 31f, 100f)
			},
			{
				"Dark Liver (Horses)",
				pb_ColorUtil.CIELabFromRGB(33f, 24f, 22f, 100f)
			},
			{
				"Dark Magenta",
				pb_ColorUtil.CIELabFromRGB(55f, 0f, 55f, 100f)
			},
			{
				"Dark Medium Gray",
				pb_ColorUtil.CIELabFromRGB(66f, 66f, 66f, 100f)
			},
			{
				"Dark Midnight Blue",
				pb_ColorUtil.CIELabFromRGB(0f, 20f, 40f, 100f)
			},
			{
				"Dark Moss Green",
				pb_ColorUtil.CIELabFromRGB(29f, 36f, 14f, 100f)
			},
			{
				"Dark Olive Green",
				pb_ColorUtil.CIELabFromRGB(33f, 42f, 18f, 100f)
			},
			{
				"Dark Orange",
				pb_ColorUtil.CIELabFromRGB(100f, 55f, 0f, 100f)
			},
			{
				"Dark Orchid",
				pb_ColorUtil.CIELabFromRGB(60f, 20f, 80f, 100f)
			},
			{
				"Dark Pastel Blue",
				pb_ColorUtil.CIELabFromRGB(47f, 62f, 80f, 100f)
			},
			{
				"Dark Pastel Green",
				pb_ColorUtil.CIELabFromRGB(1f, 75f, 24f, 100f)
			},
			{
				"Dark Pastel Purple",
				pb_ColorUtil.CIELabFromRGB(59f, 44f, 84f, 100f)
			},
			{
				"Dark Pastel Red",
				pb_ColorUtil.CIELabFromRGB(76f, 23f, 13f, 100f)
			},
			{
				"Dark Pink",
				pb_ColorUtil.CIELabFromRGB(91f, 33f, 50f, 100f)
			},
			{
				"Dark Powder Blue",
				pb_ColorUtil.CIELabFromRGB(0f, 20f, 60f, 100f)
			},
			{
				"Dark Puce",
				pb_ColorUtil.CIELabFromRGB(31f, 23f, 24f, 100f)
			},
			{
				"Dark Purple",
				pb_ColorUtil.CIELabFromRGB(19f, 10f, 20f, 100f)
			},
			{
				"Dark Raspberry",
				pb_ColorUtil.CIELabFromRGB(53f, 15f, 34f, 100f)
			},
			{
				"Dark Red",
				pb_ColorUtil.CIELabFromRGB(55f, 0f, 0f, 100f)
			},
			{
				"Dark Salmon",
				pb_ColorUtil.CIELabFromRGB(91f, 59f, 48f, 100f)
			},
			{
				"Dark Scarlet",
				pb_ColorUtil.CIELabFromRGB(34f, 1f, 10f, 100f)
			},
			{
				"Dark Sea Green",
				pb_ColorUtil.CIELabFromRGB(56f, 74f, 56f, 100f)
			},
			{
				"Dark Sienna",
				pb_ColorUtil.CIELabFromRGB(24f, 8f, 8f, 100f)
			},
			{
				"Dark Sky Blue",
				pb_ColorUtil.CIELabFromRGB(55f, 75f, 84f, 100f)
			},
			{
				"Dark Slate Blue",
				pb_ColorUtil.CIELabFromRGB(28f, 24f, 55f, 100f)
			},
			{
				"Dark Slate Gray",
				pb_ColorUtil.CIELabFromRGB(18f, 31f, 31f, 100f)
			},
			{
				"Dark Spring Green",
				pb_ColorUtil.CIELabFromRGB(9f, 45f, 27f, 100f)
			},
			{
				"Dark Tan",
				pb_ColorUtil.CIELabFromRGB(57f, 51f, 32f, 100f)
			},
			{
				"Dark Tangerine",
				pb_ColorUtil.CIELabFromRGB(100f, 66f, 7f, 100f)
			},
			{
				"Dark Taupe",
				pb_ColorUtil.CIELabFromRGB(28f, 24f, 20f, 100f)
			},
			{
				"Dark Terra Cotta",
				pb_ColorUtil.CIELabFromRGB(80f, 31f, 36f, 100f)
			},
			{
				"Dark Turquoise",
				pb_ColorUtil.CIELabFromRGB(0f, 81f, 82f, 100f)
			},
			{
				"Dark Vanilla",
				pb_ColorUtil.CIELabFromRGB(82f, 75f, 66f, 100f)
			},
			{
				"Dark Violet",
				pb_ColorUtil.CIELabFromRGB(58f, 0f, 83f, 100f)
			},
			{
				"Dark Yellow",
				pb_ColorUtil.CIELabFromRGB(61f, 53f, 5f, 100f)
			},
			{
				"Dartmouth Green",
				pb_ColorUtil.CIELabFromRGB(0f, 44f, 24f, 100f)
			},
			{
				"Davy's Grey",
				pb_ColorUtil.CIELabFromRGB(33f, 33f, 33f, 100f)
			},
			{
				"Debian Red",
				pb_ColorUtil.CIELabFromRGB(84f, 4f, 33f, 100f)
			},
			{
				"Deep Aquamarine",
				pb_ColorUtil.CIELabFromRGB(25f, 51f, 43f, 100f)
			},
			{
				"Deep Carmine",
				pb_ColorUtil.CIELabFromRGB(66f, 13f, 24f, 100f)
			},
			{
				"Deep Carmine Pink",
				pb_ColorUtil.CIELabFromRGB(94f, 19f, 22f, 100f)
			},
			{
				"Deep Carrot Orange",
				pb_ColorUtil.CIELabFromRGB(91f, 41f, 17f, 100f)
			},
			{
				"Deep Cerise",
				pb_ColorUtil.CIELabFromRGB(85f, 20f, 53f, 100f)
			},
			{
				"Deep Champagne",
				pb_ColorUtil.CIELabFromRGB(98f, 84f, 65f, 100f)
			},
			{
				"Deep Chestnut",
				pb_ColorUtil.CIELabFromRGB(73f, 31f, 28f, 100f)
			},
			{
				"Deep Coffee",
				pb_ColorUtil.CIELabFromRGB(44f, 26f, 25f, 100f)
			},
			{
				"Deep Fuchsia",
				pb_ColorUtil.CIELabFromRGB(76f, 33f, 76f, 100f)
			},
			{
				"Deep Green",
				pb_ColorUtil.CIELabFromRGB(2f, 40f, 3f, 100f)
			},
			{
				"Deep Green-Cyan Turquoise",
				pb_ColorUtil.CIELabFromRGB(5f, 49f, 38f, 100f)
			},
			{
				"Deep Jungle Green",
				pb_ColorUtil.CIELabFromRGB(0f, 29f, 29f, 100f)
			},
			{
				"Deep Koamaru",
				pb_ColorUtil.CIELabFromRGB(20f, 20f, 40f, 100f)
			},
			{
				"Deep Lemon",
				pb_ColorUtil.CIELabFromRGB(96f, 78f, 10f, 100f)
			},
			{
				"Deep Lilac",
				pb_ColorUtil.CIELabFromRGB(60f, 33f, 73f, 100f)
			},
			{
				"Deep Magenta",
				pb_ColorUtil.CIELabFromRGB(80f, 0f, 80f, 100f)
			},
			{
				"Deep Maroon",
				pb_ColorUtil.CIELabFromRGB(51f, 0f, 0f, 100f)
			},
			{
				"Deep Mauve",
				pb_ColorUtil.CIELabFromRGB(83f, 45f, 83f, 100f)
			},
			{
				"Deep Moss Green",
				pb_ColorUtil.CIELabFromRGB(21f, 37f, 23f, 100f)
			},
			{
				"Deep Peach",
				pb_ColorUtil.CIELabFromRGB(100f, 80f, 64f, 100f)
			},
			{
				"Deep Pink",
				pb_ColorUtil.CIELabFromRGB(100f, 8f, 58f, 100f)
			},
			{
				"Deep Puce",
				pb_ColorUtil.CIELabFromRGB(66f, 36f, 41f, 100f)
			},
			{
				"Deep Red",
				pb_ColorUtil.CIELabFromRGB(52f, 0f, 0f, 100f)
			},
			{
				"Deep Ruby",
				pb_ColorUtil.CIELabFromRGB(52f, 25f, 36f, 100f)
			},
			{
				"Deep Saffron",
				pb_ColorUtil.CIELabFromRGB(100f, 60f, 20f, 100f)
			},
			{
				"Deep Sky Blue",
				pb_ColorUtil.CIELabFromRGB(0f, 75f, 100f, 100f)
			},
			{
				"Deep Space Sparkle",
				pb_ColorUtil.CIELabFromRGB(29f, 39f, 42f, 100f)
			},
			{
				"Deep Spring Bud",
				pb_ColorUtil.CIELabFromRGB(33f, 42f, 18f, 100f)
			},
			{
				"Deep Taupe",
				pb_ColorUtil.CIELabFromRGB(49f, 37f, 38f, 100f)
			},
			{
				"Deep Tuscan Red",
				pb_ColorUtil.CIELabFromRGB(40f, 26f, 30f, 100f)
			},
			{
				"Deep Violet",
				pb_ColorUtil.CIELabFromRGB(20f, 0f, 40f, 100f)
			},
			{
				"Deer",
				pb_ColorUtil.CIELabFromRGB(73f, 53f, 35f, 100f)
			},
			{
				"Denim",
				pb_ColorUtil.CIELabFromRGB(8f, 38f, 74f, 100f)
			},
			{
				"Desaturated Cyan",
				pb_ColorUtil.CIELabFromRGB(40f, 60f, 60f, 100f)
			},
			{
				"Desert",
				pb_ColorUtil.CIELabFromRGB(76f, 60f, 42f, 100f)
			},
			{
				"Desert Sand",
				pb_ColorUtil.CIELabFromRGB(93f, 79f, 69f, 100f)
			},
			{
				"Desire",
				pb_ColorUtil.CIELabFromRGB(92f, 24f, 33f, 100f)
			},
			{
				"Diamond",
				pb_ColorUtil.CIELabFromRGB(73f, 95f, 100f, 100f)
			},
			{
				"Dim Gray",
				pb_ColorUtil.CIELabFromRGB(41f, 41f, 41f, 100f)
			},
			{
				"Dirt",
				pb_ColorUtil.CIELabFromRGB(61f, 46f, 33f, 100f)
			},
			{
				"Dodger Blue",
				pb_ColorUtil.CIELabFromRGB(12f, 56f, 100f, 100f)
			},
			{
				"Dogwood Rose",
				pb_ColorUtil.CIELabFromRGB(84f, 9f, 41f, 100f)
			},
			{
				"Dollar Bill",
				pb_ColorUtil.CIELabFromRGB(52f, 73f, 40f, 100f)
			},
			{
				"Donkey Brown",
				pb_ColorUtil.CIELabFromRGB(40f, 30f, 16f, 100f)
			},
			{
				"Drab",
				pb_ColorUtil.CIELabFromRGB(59f, 44f, 9f, 100f)
			},
			{
				"Duke Blue",
				pb_ColorUtil.CIELabFromRGB(0f, 0f, 61f, 100f)
			},
			{
				"Dust Storm",
				pb_ColorUtil.CIELabFromRGB(90f, 80f, 79f, 100f)
			},
			{
				"Dutch White",
				pb_ColorUtil.CIELabFromRGB(94f, 87f, 73f, 100f)
			},
			{
				"Earth Yellow",
				pb_ColorUtil.CIELabFromRGB(88f, 66f, 37f, 100f)
			},
			{
				"Ebony",
				pb_ColorUtil.CIELabFromRGB(33f, 36f, 31f, 100f)
			},
			{
				"Ecru",
				pb_ColorUtil.CIELabFromRGB(76f, 70f, 50f, 100f)
			},
			{
				"Eerie Black",
				pb_ColorUtil.CIELabFromRGB(11f, 11f, 11f, 100f)
			},
			{
				"Eggplant",
				pb_ColorUtil.CIELabFromRGB(38f, 25f, 32f, 100f)
			},
			{
				"Eggshell",
				pb_ColorUtil.CIELabFromRGB(94f, 92f, 84f, 100f)
			},
			{
				"Egyptian Blue",
				pb_ColorUtil.CIELabFromRGB(6f, 20f, 65f, 100f)
			},
			{
				"Electric Blue",
				pb_ColorUtil.CIELabFromRGB(49f, 98f, 100f, 100f)
			},
			{
				"Electric Crimson",
				pb_ColorUtil.CIELabFromRGB(100f, 0f, 25f, 100f)
			},
			{
				"Electric Cyan",
				pb_ColorUtil.CIELabFromRGB(0f, 100f, 100f, 100f)
			},
			{
				"Electric Green",
				pb_ColorUtil.CIELabFromRGB(0f, 100f, 0f, 100f)
			},
			{
				"Electric Indigo",
				pb_ColorUtil.CIELabFromRGB(44f, 0f, 100f, 100f)
			},
			{
				"Electric Lavender",
				pb_ColorUtil.CIELabFromRGB(96f, 73f, 100f, 100f)
			},
			{
				"Electric Lime",
				pb_ColorUtil.CIELabFromRGB(80f, 100f, 0f, 100f)
			},
			{
				"Electric Purple",
				pb_ColorUtil.CIELabFromRGB(75f, 0f, 100f, 100f)
			},
			{
				"Electric Ultramarine",
				pb_ColorUtil.CIELabFromRGB(25f, 0f, 100f, 100f)
			},
			{
				"Electric Violet",
				pb_ColorUtil.CIELabFromRGB(56f, 0f, 100f, 100f)
			},
			{
				"Electric Yellow",
				pb_ColorUtil.CIELabFromRGB(100f, 100f, 20f, 100f)
			},
			{
				"Emerald",
				pb_ColorUtil.CIELabFromRGB(31f, 78f, 47f, 100f)
			},
			{
				"Eminence",
				pb_ColorUtil.CIELabFromRGB(42f, 19f, 51f, 100f)
			},
			{
				"English Green",
				pb_ColorUtil.CIELabFromRGB(11f, 30f, 24f, 100f)
			},
			{
				"English Lavender",
				pb_ColorUtil.CIELabFromRGB(71f, 51f, 58f, 100f)
			},
			{
				"English Red",
				pb_ColorUtil.CIELabFromRGB(67f, 29f, 32f, 100f)
			},
			{
				"English Violet",
				pb_ColorUtil.CIELabFromRGB(34f, 24f, 36f, 100f)
			},
			{
				"Eton Blue",
				pb_ColorUtil.CIELabFromRGB(59f, 78f, 64f, 100f)
			},
			{
				"Eucalyptus",
				pb_ColorUtil.CIELabFromRGB(27f, 84f, 66f, 100f)
			},
			{
				"Fallow",
				pb_ColorUtil.CIELabFromRGB(76f, 60f, 42f, 100f)
			},
			{
				"Falu Red",
				pb_ColorUtil.CIELabFromRGB(50f, 9f, 9f, 100f)
			},
			{
				"Fandango",
				pb_ColorUtil.CIELabFromRGB(71f, 20f, 54f, 100f)
			},
			{
				"Fandango Pink",
				pb_ColorUtil.CIELabFromRGB(87f, 32f, 52f, 100f)
			},
			{
				"Fashion Fuchsia",
				pb_ColorUtil.CIELabFromRGB(96f, 0f, 63f, 100f)
			},
			{
				"Fawn",
				pb_ColorUtil.CIELabFromRGB(90f, 67f, 44f, 100f)
			},
			{
				"Feldgrau",
				pb_ColorUtil.CIELabFromRGB(30f, 36f, 33f, 100f)
			},
			{
				"Feldspar",
				pb_ColorUtil.CIELabFromRGB(99f, 84f, 69f, 100f)
			},
			{
				"Fern Green",
				pb_ColorUtil.CIELabFromRGB(31f, 47f, 26f, 100f)
			},
			{
				"Ferrari Red",
				pb_ColorUtil.CIELabFromRGB(100f, 16f, 0f, 100f)
			},
			{
				"Field Drab",
				pb_ColorUtil.CIELabFromRGB(42f, 33f, 12f, 100f)
			},
			{
				"Firebrick",
				pb_ColorUtil.CIELabFromRGB(70f, 13f, 13f, 100f)
			},
			{
				"Fire Engine Red",
				pb_ColorUtil.CIELabFromRGB(81f, 13f, 16f, 100f)
			},
			{
				"Flame",
				pb_ColorUtil.CIELabFromRGB(89f, 35f, 13f, 100f)
			},
			{
				"Flamingo Pink",
				pb_ColorUtil.CIELabFromRGB(99f, 56f, 67f, 100f)
			},
			{
				"Flattery",
				pb_ColorUtil.CIELabFromRGB(42f, 27f, 14f, 100f)
			},
			{
				"Flavescent",
				pb_ColorUtil.CIELabFromRGB(97f, 91f, 56f, 100f)
			},
			{
				"Flax",
				pb_ColorUtil.CIELabFromRGB(93f, 86f, 51f, 100f)
			},
			{
				"Flirt",
				pb_ColorUtil.CIELabFromRGB(64f, 0f, 43f, 100f)
			},
			{
				"Floral White",
				pb_ColorUtil.CIELabFromRGB(100f, 98f, 94f, 100f)
			},
			{
				"Fluorescent Orange",
				pb_ColorUtil.CIELabFromRGB(100f, 75f, 0f, 100f)
			},
			{
				"Fluorescent Pink",
				pb_ColorUtil.CIELabFromRGB(100f, 8f, 58f, 100f)
			},
			{
				"Fluorescent Yellow",
				pb_ColorUtil.CIELabFromRGB(80f, 100f, 0f, 100f)
			},
			{
				"Folly",
				pb_ColorUtil.CIELabFromRGB(100f, 0f, 31f, 100f)
			},
			{
				"Forest Green (Traditional)",
				pb_ColorUtil.CIELabFromRGB(0f, 27f, 13f, 100f)
			},
			{
				"Forest Green (Web)",
				pb_ColorUtil.CIELabFromRGB(13f, 55f, 13f, 100f)
			},
			{
				"French Beige",
				pb_ColorUtil.CIELabFromRGB(65f, 48f, 36f, 100f)
			},
			{
				"French Bistre",
				pb_ColorUtil.CIELabFromRGB(52f, 43f, 30f, 100f)
			},
			{
				"French Blue",
				pb_ColorUtil.CIELabFromRGB(0f, 45f, 73f, 100f)
			},
			{
				"French Fuchsia",
				pb_ColorUtil.CIELabFromRGB(99f, 25f, 57f, 100f)
			},
			{
				"French Lilac",
				pb_ColorUtil.CIELabFromRGB(53f, 38f, 56f, 100f)
			},
			{
				"French Lime",
				pb_ColorUtil.CIELabFromRGB(62f, 99f, 22f, 100f)
			},
			{
				"French Mauve",
				pb_ColorUtil.CIELabFromRGB(83f, 45f, 83f, 100f)
			},
			{
				"French Pink",
				pb_ColorUtil.CIELabFromRGB(99f, 42f, 62f, 100f)
			},
			{
				"French Plum",
				pb_ColorUtil.CIELabFromRGB(51f, 8f, 33f, 100f)
			},
			{
				"French Puce",
				pb_ColorUtil.CIELabFromRGB(31f, 9f, 4f, 100f)
			},
			{
				"French Raspberry",
				pb_ColorUtil.CIELabFromRGB(78f, 17f, 28f, 100f)
			},
			{
				"French Rose",
				pb_ColorUtil.CIELabFromRGB(96f, 29f, 54f, 100f)
			},
			{
				"French Sky Blue",
				pb_ColorUtil.CIELabFromRGB(47f, 71f, 100f, 100f)
			},
			{
				"French Violet",
				pb_ColorUtil.CIELabFromRGB(53f, 2f, 81f, 100f)
			},
			{
				"French Wine",
				pb_ColorUtil.CIELabFromRGB(67f, 12f, 27f, 100f)
			},
			{
				"Fresh Air",
				pb_ColorUtil.CIELabFromRGB(65f, 91f, 100f, 100f)
			},
			{
				"Fuchsia",
				pb_ColorUtil.CIELabFromRGB(100f, 0f, 100f, 100f)
			},
			{
				"Fuchsia (Crayola)",
				pb_ColorUtil.CIELabFromRGB(76f, 33f, 76f, 100f)
			},
			{
				"Fuchsia Pink",
				pb_ColorUtil.CIELabFromRGB(100f, 47f, 100f, 100f)
			},
			{
				"Fuchsia Purple",
				pb_ColorUtil.CIELabFromRGB(80f, 22f, 48f, 100f)
			},
			{
				"Fuchsia Rose",
				pb_ColorUtil.CIELabFromRGB(78f, 26f, 46f, 100f)
			},
			{
				"Fulvous",
				pb_ColorUtil.CIELabFromRGB(89f, 52f, 0f, 100f)
			},
			{
				"Fuzzy Wuzzy",
				pb_ColorUtil.CIELabFromRGB(80f, 40f, 40f, 100f)
			},
			{
				"Gainsboro",
				pb_ColorUtil.CIELabFromRGB(86f, 86f, 86f, 100f)
			},
			{
				"Gamboge",
				pb_ColorUtil.CIELabFromRGB(89f, 61f, 6f, 100f)
			},
			{
				"Gamboge Orange (Brown)",
				pb_ColorUtil.CIELabFromRGB(60f, 40f, 0f, 100f)
			},
			{
				"Generic Viridian",
				pb_ColorUtil.CIELabFromRGB(0f, 50f, 40f, 100f)
			},
			{
				"Ghost White",
				pb_ColorUtil.CIELabFromRGB(97f, 97f, 100f, 100f)
			},
			{
				"Giants Orange",
				pb_ColorUtil.CIELabFromRGB(100f, 35f, 11f, 100f)
			},
			{
				"Grussrel",
				pb_ColorUtil.CIELabFromRGB(69f, 40f, 0f, 100f)
			},
			{
				"Glaucous",
				pb_ColorUtil.CIELabFromRGB(38f, 51f, 71f, 100f)
			},
			{
				"Glitter",
				pb_ColorUtil.CIELabFromRGB(90f, 91f, 98f, 100f)
			},
			{
				"GO Green",
				pb_ColorUtil.CIELabFromRGB(0f, 67f, 40f, 100f)
			},
			{
				"Gold (Metallic)",
				pb_ColorUtil.CIELabFromRGB(83f, 69f, 22f, 100f)
			},
			{
				"Gold (Web) (Golden)",
				pb_ColorUtil.CIELabFromRGB(100f, 84f, 0f, 100f)
			},
			{
				"Gold Fusion",
				pb_ColorUtil.CIELabFromRGB(52f, 46f, 31f, 100f)
			},
			{
				"Golden Brown",
				pb_ColorUtil.CIELabFromRGB(60f, 40f, 8f, 100f)
			},
			{
				"Golden Poppy",
				pb_ColorUtil.CIELabFromRGB(99f, 76f, 0f, 100f)
			},
			{
				"Golden Yellow",
				pb_ColorUtil.CIELabFromRGB(100f, 87f, 0f, 100f)
			},
			{
				"Goldenrod",
				pb_ColorUtil.CIELabFromRGB(85f, 65f, 13f, 100f)
			},
			{
				"Granny Smith Apple",
				pb_ColorUtil.CIELabFromRGB(66f, 89f, 63f, 100f)
			},
			{
				"Grape",
				pb_ColorUtil.CIELabFromRGB(44f, 18f, 66f, 100f)
			},
			{
				"Gray",
				pb_ColorUtil.CIELabFromRGB(50f, 50f, 50f, 100f)
			},
			{
				"Gray (HTML/CSS Gray)",
				pb_ColorUtil.CIELabFromRGB(50f, 50f, 50f, 100f)
			},
			{
				"Gray (X11 Gray)",
				pb_ColorUtil.CIELabFromRGB(75f, 75f, 75f, 100f)
			},
			{
				"Gray-Asparagus",
				pb_ColorUtil.CIELabFromRGB(27f, 35f, 27f, 100f)
			},
			{
				"Gray-Blue",
				pb_ColorUtil.CIELabFromRGB(55f, 57f, 67f, 100f)
			},
			{
				"Green (Color Wheel) (X11 Green)",
				pb_ColorUtil.CIELabFromRGB(0f, 100f, 0f, 100f)
			},
			{
				"Green (Crayola)",
				pb_ColorUtil.CIELabFromRGB(11f, 67f, 47f, 100f)
			},
			{
				"Green (HTML/CSS Color)",
				pb_ColorUtil.CIELabFromRGB(0f, 50f, 0f, 100f)
			},
			{
				"Green (Munsell)",
				pb_ColorUtil.CIELabFromRGB(0f, 66f, 47f, 100f)
			},
			{
				"Green (NCS)",
				pb_ColorUtil.CIELabFromRGB(0f, 62f, 42f, 100f)
			},
			{
				"Green (Pantone)",
				pb_ColorUtil.CIELabFromRGB(0f, 68f, 26f, 100f)
			},
			{
				"Green (Pigment)",
				pb_ColorUtil.CIELabFromRGB(0f, 65f, 31f, 100f)
			},
			{
				"Green (RYB)",
				pb_ColorUtil.CIELabFromRGB(40f, 69f, 20f, 100f)
			},
			{
				"Green-Blue",
				pb_ColorUtil.CIELabFromRGB(7f, 39f, 71f, 100f)
			},
			{
				"Green-Cyan",
				pb_ColorUtil.CIELabFromRGB(0f, 60f, 40f, 100f)
			},
			{
				"Green-Yellow",
				pb_ColorUtil.CIELabFromRGB(68f, 100f, 18f, 100f)
			},
			{
				"Grizzly",
				pb_ColorUtil.CIELabFromRGB(53f, 35f, 9f, 100f)
			},
			{
				"Grullo",
				pb_ColorUtil.CIELabFromRGB(66f, 60f, 53f, 100f)
			},
			{
				"Guppie Green",
				pb_ColorUtil.CIELabFromRGB(0f, 100f, 50f, 100f)
			},
			{
				"Halayà Úbe",
				pb_ColorUtil.CIELabFromRGB(40f, 22f, 33f, 100f)
			},
			{
				"Han Blue",
				pb_ColorUtil.CIELabFromRGB(27f, 42f, 81f, 100f)
			},
			{
				"Han Purple",
				pb_ColorUtil.CIELabFromRGB(32f, 9f, 98f, 100f)
			},
			{
				"Hansa Yellow",
				pb_ColorUtil.CIELabFromRGB(91f, 84f, 42f, 100f)
			},
			{
				"Harlequin",
				pb_ColorUtil.CIELabFromRGB(25f, 100f, 0f, 100f)
			},
			{
				"Harlequin Green",
				pb_ColorUtil.CIELabFromRGB(27f, 80f, 9f, 100f)
			},
			{
				"Harvard Crimson",
				pb_ColorUtil.CIELabFromRGB(79f, 0f, 9f, 100f)
			},
			{
				"Harvest Gold",
				pb_ColorUtil.CIELabFromRGB(85f, 57f, 0f, 100f)
			},
			{
				"Heart Gold",
				pb_ColorUtil.CIELabFromRGB(50f, 50f, 0f, 100f)
			},
			{
				"Heliotrope",
				pb_ColorUtil.CIELabFromRGB(87f, 45f, 100f, 100f)
			},
			{
				"Heliotrope Gray",
				pb_ColorUtil.CIELabFromRGB(67f, 60f, 66f, 100f)
			},
			{
				"Heliotrope Magenta",
				pb_ColorUtil.CIELabFromRGB(67f, 0f, 73f, 100f)
			},
			{
				"Hollywood Cerise",
				pb_ColorUtil.CIELabFromRGB(96f, 0f, 63f, 100f)
			},
			{
				"Honeydew",
				pb_ColorUtil.CIELabFromRGB(94f, 100f, 94f, 100f)
			},
			{
				"Honolulu Blue",
				pb_ColorUtil.CIELabFromRGB(0f, 43f, 69f, 100f)
			},
			{
				"Hooker's Green",
				pb_ColorUtil.CIELabFromRGB(29f, 47f, 42f, 100f)
			},
			{
				"Hot Magenta",
				pb_ColorUtil.CIELabFromRGB(100f, 11f, 81f, 100f)
			},
			{
				"Hot Pink",
				pb_ColorUtil.CIELabFromRGB(100f, 41f, 71f, 100f)
			},
			{
				"Hunter Green",
				pb_ColorUtil.CIELabFromRGB(21f, 37f, 23f, 100f)
			},
			{
				"Iceberg",
				pb_ColorUtil.CIELabFromRGB(44f, 65f, 82f, 100f)
			},
			{
				"Icterine",
				pb_ColorUtil.CIELabFromRGB(99f, 97f, 37f, 100f)
			},
			{
				"Illuminating Emerald",
				pb_ColorUtil.CIELabFromRGB(19f, 57f, 47f, 100f)
			},
			{
				"Imperial",
				pb_ColorUtil.CIELabFromRGB(38f, 18f, 42f, 100f)
			},
			{
				"Imperial Blue",
				pb_ColorUtil.CIELabFromRGB(0f, 14f, 58f, 100f)
			},
			{
				"Imperial Purple",
				pb_ColorUtil.CIELabFromRGB(40f, 1f, 24f, 100f)
			},
			{
				"Imperial Red",
				pb_ColorUtil.CIELabFromRGB(93f, 16f, 22f, 100f)
			},
			{
				"Inchworm",
				pb_ColorUtil.CIELabFromRGB(70f, 93f, 36f, 100f)
			},
			{
				"Independence",
				pb_ColorUtil.CIELabFromRGB(30f, 32f, 43f, 100f)
			},
			{
				"India Green",
				pb_ColorUtil.CIELabFromRGB(7f, 53f, 3f, 100f)
			},
			{
				"Indian Red",
				pb_ColorUtil.CIELabFromRGB(80f, 36f, 36f, 100f)
			},
			{
				"Indian Yellow",
				pb_ColorUtil.CIELabFromRGB(89f, 66f, 34f, 100f)
			},
			{
				"Indigo",
				pb_ColorUtil.CIELabFromRGB(44f, 0f, 100f, 100f)
			},
			{
				"Indigo Dye",
				pb_ColorUtil.CIELabFromRGB(4f, 12f, 57f, 100f)
			},
			{
				"Indigo (Web)",
				pb_ColorUtil.CIELabFromRGB(29f, 0f, 51f, 100f)
			},
			{
				"International Klein Blue",
				pb_ColorUtil.CIELabFromRGB(0f, 18f, 65f, 100f)
			},
			{
				"International Orange (Aerospace)",
				pb_ColorUtil.CIELabFromRGB(100f, 31f, 0f, 100f)
			},
			{
				"International Orange (Engineering)",
				pb_ColorUtil.CIELabFromRGB(73f, 9f, 5f, 100f)
			},
			{
				"International Orange (Golden Gate Bridge)",
				pb_ColorUtil.CIELabFromRGB(75f, 21f, 17f, 100f)
			},
			{
				"Iris",
				pb_ColorUtil.CIELabFromRGB(35f, 31f, 81f, 100f)
			},
			{
				"Irresistible",
				pb_ColorUtil.CIELabFromRGB(70f, 27f, 42f, 100f)
			},
			{
				"Isabelline",
				pb_ColorUtil.CIELabFromRGB(96f, 94f, 93f, 100f)
			},
			{
				"Islamic Green",
				pb_ColorUtil.CIELabFromRGB(0f, 56f, 0f, 100f)
			},
			{
				"Italian Sky Blue",
				pb_ColorUtil.CIELabFromRGB(70f, 100f, 100f, 100f)
			},
			{
				"Ivory",
				pb_ColorUtil.CIELabFromRGB(100f, 100f, 94f, 100f)
			},
			{
				"Jade",
				pb_ColorUtil.CIELabFromRGB(0f, 66f, 42f, 100f)
			},
			{
				"Japanese Carmine",
				pb_ColorUtil.CIELabFromRGB(62f, 16f, 20f, 100f)
			},
			{
				"Japanese Indigo",
				pb_ColorUtil.CIELabFromRGB(15f, 26f, 28f, 100f)
			},
			{
				"Japanese Violet",
				pb_ColorUtil.CIELabFromRGB(36f, 20f, 34f, 100f)
			},
			{
				"Jasmine",
				pb_ColorUtil.CIELabFromRGB(97f, 87f, 49f, 100f)
			},
			{
				"Jasper",
				pb_ColorUtil.CIELabFromRGB(84f, 23f, 24f, 100f)
			},
			{
				"Jazzberry Jam",
				pb_ColorUtil.CIELabFromRGB(65f, 4f, 37f, 100f)
			},
			{
				"Jelly Bean",
				pb_ColorUtil.CIELabFromRGB(85f, 38f, 31f, 100f)
			},
			{
				"Jet",
				pb_ColorUtil.CIELabFromRGB(20f, 20f, 20f, 100f)
			},
			{
				"Jonquil",
				pb_ColorUtil.CIELabFromRGB(96f, 79f, 9f, 100f)
			},
			{
				"Jordy Blue",
				pb_ColorUtil.CIELabFromRGB(54f, 73f, 95f, 100f)
			},
			{
				"June Bud",
				pb_ColorUtil.CIELabFromRGB(74f, 85f, 34f, 100f)
			},
			{
				"Jungle Green",
				pb_ColorUtil.CIELabFromRGB(16f, 67f, 53f, 100f)
			},
			{
				"Kelly Green",
				pb_ColorUtil.CIELabFromRGB(30f, 73f, 9f, 100f)
			},
			{
				"Kenyan Copper",
				pb_ColorUtil.CIELabFromRGB(49f, 11f, 2f, 100f)
			},
			{
				"Keppel",
				pb_ColorUtil.CIELabFromRGB(23f, 69f, 62f, 100f)
			},
			{
				"Jawad/Chicken Color (HTML/CSS) (Khaki)",
				pb_ColorUtil.CIELabFromRGB(76f, 69f, 57f, 100f)
			},
			{
				"Khaki (X11) (Light Khaki)",
				pb_ColorUtil.CIELabFromRGB(94f, 90f, 55f, 100f)
			},
			{
				"Kobe",
				pb_ColorUtil.CIELabFromRGB(53f, 18f, 9f, 100f)
			},
			{
				"Kobi",
				pb_ColorUtil.CIELabFromRGB(91f, 62f, 77f, 100f)
			},
			{
				"Kombu Green",
				pb_ColorUtil.CIELabFromRGB(21f, 26f, 19f, 100f)
			},
			{
				"KU Crimson",
				pb_ColorUtil.CIELabFromRGB(91f, 0f, 5f, 100f)
			},
			{
				"La Salle Green",
				pb_ColorUtil.CIELabFromRGB(3f, 47f, 19f, 100f)
			},
			{
				"Languid Lavender",
				pb_ColorUtil.CIELabFromRGB(84f, 79f, 87f, 100f)
			},
			{
				"Lapis Lazuli",
				pb_ColorUtil.CIELabFromRGB(15f, 38f, 61f, 100f)
			},
			{
				"Laser Lemon",
				pb_ColorUtil.CIELabFromRGB(100f, 100f, 40f, 100f)
			},
			{
				"Laurel Green",
				pb_ColorUtil.CIELabFromRGB(66f, 73f, 62f, 100f)
			},
			{
				"Lava",
				pb_ColorUtil.CIELabFromRGB(81f, 6f, 13f, 100f)
			},
			{
				"Lavender (Floral)",
				pb_ColorUtil.CIELabFromRGB(71f, 49f, 86f, 100f)
			},
			{
				"Lavender (Web)",
				pb_ColorUtil.CIELabFromRGB(90f, 90f, 98f, 100f)
			},
			{
				"Lavender Blue",
				pb_ColorUtil.CIELabFromRGB(80f, 80f, 100f, 100f)
			},
			{
				"Lavender Blush",
				pb_ColorUtil.CIELabFromRGB(100f, 94f, 96f, 100f)
			},
			{
				"Lavender Gray",
				pb_ColorUtil.CIELabFromRGB(77f, 76f, 82f, 100f)
			},
			{
				"Lavender Indigo",
				pb_ColorUtil.CIELabFromRGB(58f, 34f, 92f, 100f)
			},
			{
				"Lavender Magenta",
				pb_ColorUtil.CIELabFromRGB(93f, 51f, 93f, 100f)
			},
			{
				"Lavender Mist",
				pb_ColorUtil.CIELabFromRGB(90f, 90f, 98f, 100f)
			},
			{
				"Lavender Pink",
				pb_ColorUtil.CIELabFromRGB(98f, 68f, 82f, 100f)
			},
			{
				"Lavender Purple",
				pb_ColorUtil.CIELabFromRGB(59f, 48f, 71f, 100f)
			},
			{
				"Lavender Rose",
				pb_ColorUtil.CIELabFromRGB(98f, 63f, 89f, 100f)
			},
			{
				"Lawn Green",
				pb_ColorUtil.CIELabFromRGB(49f, 99f, 0f, 100f)
			},
			{
				"Lemon",
				pb_ColorUtil.CIELabFromRGB(100f, 97f, 0f, 100f)
			},
			{
				"Lemon Chiffon",
				pb_ColorUtil.CIELabFromRGB(100f, 98f, 80f, 100f)
			},
			{
				"Lemon Curry",
				pb_ColorUtil.CIELabFromRGB(80f, 63f, 11f, 100f)
			},
			{
				"Lemon Glacier",
				pb_ColorUtil.CIELabFromRGB(99f, 100f, 0f, 100f)
			},
			{
				"Lemon Lime",
				pb_ColorUtil.CIELabFromRGB(89f, 100f, 0f, 100f)
			},
			{
				"Lemon Meringue",
				pb_ColorUtil.CIELabFromRGB(96f, 92f, 75f, 100f)
			},
			{
				"Lemon Yellow",
				pb_ColorUtil.CIELabFromRGB(100f, 96f, 31f, 100f)
			},
			{
				"Lenurple",
				pb_ColorUtil.CIELabFromRGB(73f, 58f, 85f, 100f)
			},
			{
				"Licorice",
				pb_ColorUtil.CIELabFromRGB(10f, 7f, 6f, 100f)
			},
			{
				"Liberty",
				pb_ColorUtil.CIELabFromRGB(33f, 35f, 65f, 100f)
			},
			{
				"Light Apricot",
				pb_ColorUtil.CIELabFromRGB(99f, 84f, 69f, 100f)
			},
			{
				"Light Blue",
				pb_ColorUtil.CIELabFromRGB(68f, 85f, 90f, 100f)
			},
			{
				"Light Brilliant Red",
				pb_ColorUtil.CIELabFromRGB(100f, 18f, 18f, 100f)
			},
			{
				"Light Brown",
				pb_ColorUtil.CIELabFromRGB(71f, 40f, 11f, 100f)
			},
			{
				"Light Carmine Pink",
				pb_ColorUtil.CIELabFromRGB(90f, 40f, 44f, 100f)
			},
			{
				"Light Cobalt Blue",
				pb_ColorUtil.CIELabFromRGB(53f, 67f, 88f, 100f)
			},
			{
				"Light Coral",
				pb_ColorUtil.CIELabFromRGB(94f, 50f, 50f, 100f)
			},
			{
				"Light Cornflower Blue",
				pb_ColorUtil.CIELabFromRGB(58f, 80f, 92f, 100f)
			},
			{
				"Light Crimson",
				pb_ColorUtil.CIELabFromRGB(96f, 41f, 57f, 100f)
			},
			{
				"Light Cyan",
				pb_ColorUtil.CIELabFromRGB(88f, 100f, 100f, 100f)
			},
			{
				"Light Deep Pink",
				pb_ColorUtil.CIELabFromRGB(100f, 36f, 80f, 100f)
			},
			{
				"Light French Beige",
				pb_ColorUtil.CIELabFromRGB(78f, 68f, 50f, 100f)
			},
			{
				"Light Fuchsia Pink",
				pb_ColorUtil.CIELabFromRGB(98f, 52f, 94f, 100f)
			},
			{
				"Light Goldenrod Yellow",
				pb_ColorUtil.CIELabFromRGB(98f, 98f, 82f, 100f)
			},
			{
				"Light Gray",
				pb_ColorUtil.CIELabFromRGB(83f, 83f, 83f, 100f)
			},
			{
				"Light Grayish Magenta",
				pb_ColorUtil.CIELabFromRGB(80f, 60f, 80f, 100f)
			},
			{
				"Light Green",
				pb_ColorUtil.CIELabFromRGB(56f, 93f, 56f, 100f)
			},
			{
				"Light Hot Pink",
				pb_ColorUtil.CIELabFromRGB(100f, 70f, 87f, 100f)
			},
			{
				"Light Khaki",
				pb_ColorUtil.CIELabFromRGB(94f, 90f, 55f, 100f)
			},
			{
				"Light Medium Orchid",
				pb_ColorUtil.CIELabFromRGB(83f, 61f, 80f, 100f)
			},
			{
				"Light Moss Green",
				pb_ColorUtil.CIELabFromRGB(68f, 87f, 68f, 100f)
			},
			{
				"Light Orchid",
				pb_ColorUtil.CIELabFromRGB(90f, 66f, 84f, 100f)
			},
			{
				"Light Pastel Purple",
				pb_ColorUtil.CIELabFromRGB(69f, 61f, 85f, 100f)
			},
			{
				"Light Pink",
				pb_ColorUtil.CIELabFromRGB(100f, 71f, 76f, 100f)
			},
			{
				"Light Red Ochre",
				pb_ColorUtil.CIELabFromRGB(91f, 45f, 32f, 100f)
			},
			{
				"Light Salmon",
				pb_ColorUtil.CIELabFromRGB(100f, 63f, 48f, 100f)
			},
			{
				"Light Salmon Pink",
				pb_ColorUtil.CIELabFromRGB(100f, 60f, 60f, 100f)
			},
			{
				"Light Sea Green",
				pb_ColorUtil.CIELabFromRGB(13f, 70f, 67f, 100f)
			},
			{
				"Light Sky Blue",
				pb_ColorUtil.CIELabFromRGB(53f, 81f, 98f, 100f)
			},
			{
				"Light Slate Gray",
				pb_ColorUtil.CIELabFromRGB(47f, 53f, 60f, 100f)
			},
			{
				"Light Steel Blue",
				pb_ColorUtil.CIELabFromRGB(69f, 77f, 87f, 100f)
			},
			{
				"Light Taupe",
				pb_ColorUtil.CIELabFromRGB(70f, 55f, 43f, 100f)
			},
			{
				"Light Thulian Pink",
				pb_ColorUtil.CIELabFromRGB(90f, 56f, 67f, 100f)
			},
			{
				"Light Yellow",
				pb_ColorUtil.CIELabFromRGB(100f, 100f, 88f, 100f)
			},
			{
				"Lilac",
				pb_ColorUtil.CIELabFromRGB(78f, 64f, 78f, 100f)
			},
			{
				"Lime (Color Wheel)",
				pb_ColorUtil.CIELabFromRGB(75f, 100f, 0f, 100f)
			},
			{
				"Lime (Web) (X11 Green)",
				pb_ColorUtil.CIELabFromRGB(0f, 100f, 0f, 100f)
			},
			{
				"Lime Green",
				pb_ColorUtil.CIELabFromRGB(20f, 80f, 20f, 100f)
			},
			{
				"Limerick",
				pb_ColorUtil.CIELabFromRGB(62f, 76f, 4f, 100f)
			},
			{
				"Lincoln Green",
				pb_ColorUtil.CIELabFromRGB(10f, 35f, 2f, 100f)
			},
			{
				"Linen",
				pb_ColorUtil.CIELabFromRGB(98f, 94f, 90f, 100f)
			},
			{
				"Lion",
				pb_ColorUtil.CIELabFromRGB(76f, 60f, 42f, 100f)
			},
			{
				"Liseran Purple",
				pb_ColorUtil.CIELabFromRGB(87f, 44f, 63f, 100f)
			},
			{
				"Little Boy Blue",
				pb_ColorUtil.CIELabFromRGB(42f, 63f, 86f, 100f)
			},
			{
				"Liver",
				pb_ColorUtil.CIELabFromRGB(40f, 30f, 28f, 100f)
			},
			{
				"Liver (Dogs)",
				pb_ColorUtil.CIELabFromRGB(72f, 43f, 16f, 100f)
			},
			{
				"Liver (Organ)",
				pb_ColorUtil.CIELabFromRGB(42f, 18f, 12f, 100f)
			},
			{
				"Liver Chestnut",
				pb_ColorUtil.CIELabFromRGB(60f, 45f, 34f, 100f)
			},
			{
				"Livid",
				pb_ColorUtil.CIELabFromRGB(40f, 60f, 80f, 100f)
			},
			{
				"Lumber",
				pb_ColorUtil.CIELabFromRGB(100f, 89f, 80f, 100f)
			},
			{
				"Lust",
				pb_ColorUtil.CIELabFromRGB(90f, 13f, 13f, 100f)
			},
			{
				"Magenta",
				pb_ColorUtil.CIELabFromRGB(100f, 0f, 100f, 100f)
			},
			{
				"Magenta (Crayola)",
				pb_ColorUtil.CIELabFromRGB(100f, 33f, 64f, 100f)
			},
			{
				"Magenta (Dye)",
				pb_ColorUtil.CIELabFromRGB(79f, 12f, 48f, 100f)
			},
			{
				"Magenta (Pantone)",
				pb_ColorUtil.CIELabFromRGB(82f, 25f, 49f, 100f)
			},
			{
				"Magenta (Process)",
				pb_ColorUtil.CIELabFromRGB(100f, 0f, 56f, 100f)
			},
			{
				"Magenta Haze",
				pb_ColorUtil.CIELabFromRGB(62f, 27f, 46f, 100f)
			},
			{
				"Magenta-Pink",
				pb_ColorUtil.CIELabFromRGB(80f, 20f, 55f, 100f)
			},
			{
				"Magic Mint",
				pb_ColorUtil.CIELabFromRGB(67f, 94f, 82f, 100f)
			},
			{
				"Magnolia",
				pb_ColorUtil.CIELabFromRGB(97f, 96f, 100f, 100f)
			},
			{
				"Mahogany",
				pb_ColorUtil.CIELabFromRGB(75f, 25f, 0f, 100f)
			},
			{
				"Maize",
				pb_ColorUtil.CIELabFromRGB(98f, 93f, 36f, 100f)
			},
			{
				"Majorelle Blue",
				pb_ColorUtil.CIELabFromRGB(38f, 31f, 86f, 100f)
			},
			{
				"Malachite",
				pb_ColorUtil.CIELabFromRGB(4f, 85f, 32f, 100f)
			},
			{
				"Manatee",
				pb_ColorUtil.CIELabFromRGB(59f, 60f, 67f, 100f)
			},
			{
				"Mango Tango",
				pb_ColorUtil.CIELabFromRGB(100f, 51f, 26f, 100f)
			},
			{
				"Mantis",
				pb_ColorUtil.CIELabFromRGB(45f, 76f, 40f, 100f)
			},
			{
				"Mardi Gras",
				pb_ColorUtil.CIELabFromRGB(53f, 0f, 52f, 100f)
			},
			{
				"Marigold",
				pb_ColorUtil.CIELabFromRGB(92f, 64f, 13f, 100f)
			},
			{
				"Maroon (Crayola)",
				pb_ColorUtil.CIELabFromRGB(76f, 13f, 28f, 100f)
			},
			{
				"Maroon (HTML/CSS)",
				pb_ColorUtil.CIELabFromRGB(50f, 0f, 0f, 100f)
			},
			{
				"Maroon (X11)",
				pb_ColorUtil.CIELabFromRGB(69f, 19f, 38f, 100f)
			},
			{
				"Mauve",
				pb_ColorUtil.CIELabFromRGB(88f, 69f, 100f, 100f)
			},
			{
				"Mauve Taupe",
				pb_ColorUtil.CIELabFromRGB(57f, 37f, 43f, 100f)
			},
			{
				"Mauvelous",
				pb_ColorUtil.CIELabFromRGB(94f, 60f, 67f, 100f)
			},
			{
				"May Green",
				pb_ColorUtil.CIELabFromRGB(30f, 57f, 25f, 100f)
			},
			{
				"Maya Blue",
				pb_ColorUtil.CIELabFromRGB(45f, 76f, 98f, 100f)
			},
			{
				"Meat Brown",
				pb_ColorUtil.CIELabFromRGB(90f, 72f, 23f, 100f)
			},
			{
				"Medium Aquamarine",
				pb_ColorUtil.CIELabFromRGB(40f, 87f, 67f, 100f)
			},
			{
				"Medium Blue",
				pb_ColorUtil.CIELabFromRGB(0f, 0f, 80f, 100f)
			},
			{
				"Medium Candy Apple Red",
				pb_ColorUtil.CIELabFromRGB(89f, 2f, 17f, 100f)
			},
			{
				"Medium Carmine",
				pb_ColorUtil.CIELabFromRGB(69f, 25f, 21f, 100f)
			},
			{
				"Medium Champagne",
				pb_ColorUtil.CIELabFromRGB(95f, 90f, 67f, 100f)
			},
			{
				"Medium Electric Blue",
				pb_ColorUtil.CIELabFromRGB(1f, 31f, 59f, 100f)
			},
			{
				"Medium Jungle Green",
				pb_ColorUtil.CIELabFromRGB(11f, 21f, 18f, 100f)
			},
			{
				"Medium Lavender Magenta",
				pb_ColorUtil.CIELabFromRGB(87f, 63f, 87f, 100f)
			},
			{
				"Medium Orchid",
				pb_ColorUtil.CIELabFromRGB(73f, 33f, 83f, 100f)
			},
			{
				"Medium Persian Blue",
				pb_ColorUtil.CIELabFromRGB(0f, 40f, 65f, 100f)
			},
			{
				"Medium Purple",
				pb_ColorUtil.CIELabFromRGB(58f, 44f, 86f, 100f)
			},
			{
				"Medium Red-Violet",
				pb_ColorUtil.CIELabFromRGB(73f, 20f, 52f, 100f)
			},
			{
				"Medium Ruby",
				pb_ColorUtil.CIELabFromRGB(67f, 25f, 41f, 100f)
			},
			{
				"Medium Sea Green",
				pb_ColorUtil.CIELabFromRGB(24f, 70f, 44f, 100f)
			},
			{
				"Medium Sky Blue",
				pb_ColorUtil.CIELabFromRGB(50f, 85f, 92f, 100f)
			},
			{
				"Medium Slate Blue",
				pb_ColorUtil.CIELabFromRGB(48f, 41f, 93f, 100f)
			},
			{
				"Medium Spring Bud",
				pb_ColorUtil.CIELabFromRGB(79f, 86f, 53f, 100f)
			},
			{
				"Medium Spring Green",
				pb_ColorUtil.CIELabFromRGB(0f, 98f, 60f, 100f)
			},
			{
				"Medium Taupe",
				pb_ColorUtil.CIELabFromRGB(40f, 30f, 28f, 100f)
			},
			{
				"Medium Turquoise",
				pb_ColorUtil.CIELabFromRGB(28f, 82f, 80f, 100f)
			},
			{
				"Medium Tuscan Red",
				pb_ColorUtil.CIELabFromRGB(47f, 27f, 23f, 100f)
			},
			{
				"Medium Vermilion",
				pb_ColorUtil.CIELabFromRGB(85f, 38f, 23f, 100f)
			},
			{
				"Medium Violet-Red",
				pb_ColorUtil.CIELabFromRGB(78f, 8f, 52f, 100f)
			},
			{
				"Mellow Apricot",
				pb_ColorUtil.CIELabFromRGB(97f, 72f, 47f, 100f)
			},
			{
				"Mellow Yellow",
				pb_ColorUtil.CIELabFromRGB(97f, 87f, 49f, 100f)
			},
			{
				"Melon",
				pb_ColorUtil.CIELabFromRGB(99f, 74f, 71f, 100f)
			},
			{
				"Metallic Seaweed",
				pb_ColorUtil.CIELabFromRGB(4f, 49f, 55f, 100f)
			},
			{
				"Metallic Sunburst",
				pb_ColorUtil.CIELabFromRGB(61f, 49f, 22f, 100f)
			},
			{
				"Mexican Pink",
				pb_ColorUtil.CIELabFromRGB(89f, 0f, 49f, 100f)
			},
			{
				"Midnight Blue",
				pb_ColorUtil.CIELabFromRGB(10f, 10f, 44f, 100f)
			},
			{
				"Midnight Green (Eagle Green)",
				pb_ColorUtil.CIELabFromRGB(0f, 29f, 33f, 100f)
			},
			{
				"Mikado Yellow",
				pb_ColorUtil.CIELabFromRGB(100f, 77f, 5f, 100f)
			},
			{
				"Mindaro",
				pb_ColorUtil.CIELabFromRGB(89f, 98f, 53f, 100f)
			},
			{
				"Ming",
				pb_ColorUtil.CIELabFromRGB(21f, 45f, 49f, 100f)
			},
			{
				"Mint",
				pb_ColorUtil.CIELabFromRGB(24f, 71f, 54f, 100f)
			},
			{
				"Mint Cream",
				pb_ColorUtil.CIELabFromRGB(96f, 100f, 98f, 100f)
			},
			{
				"Mint Green",
				pb_ColorUtil.CIELabFromRGB(60f, 100f, 60f, 100f)
			},
			{
				"Misty Rose",
				pb_ColorUtil.CIELabFromRGB(100f, 89f, 88f, 100f)
			},
			{
				"Moccasin",
				pb_ColorUtil.CIELabFromRGB(98f, 92f, 84f, 100f)
			},
			{
				"Mode Beige",
				pb_ColorUtil.CIELabFromRGB(59f, 44f, 9f, 100f)
			},
			{
				"Moonstone Blue",
				pb_ColorUtil.CIELabFromRGB(45f, 66f, 76f, 100f)
			},
			{
				"Mordant Red 19",
				pb_ColorUtil.CIELabFromRGB(68f, 5f, 0f, 100f)
			},
			{
				"Moss Green",
				pb_ColorUtil.CIELabFromRGB(54f, 60f, 36f, 100f)
			},
			{
				"Mountain Meadow",
				pb_ColorUtil.CIELabFromRGB(19f, 73f, 56f, 100f)
			},
			{
				"Mountbatten Pink",
				pb_ColorUtil.CIELabFromRGB(60f, 48f, 55f, 100f)
			},
			{
				"MSU Green",
				pb_ColorUtil.CIELabFromRGB(9f, 27f, 23f, 100f)
			},
			{
				"Mughal Green",
				pb_ColorUtil.CIELabFromRGB(19f, 38f, 19f, 100f)
			},
			{
				"Mulberry",
				pb_ColorUtil.CIELabFromRGB(77f, 29f, 55f, 100f)
			},
			{
				"Mustard",
				pb_ColorUtil.CIELabFromRGB(100f, 86f, 35f, 100f)
			},
			{
				"Myrtle Green",
				pb_ColorUtil.CIELabFromRGB(19f, 47f, 45f, 100f)
			},
			{
				"Nadeshiko Pink",
				pb_ColorUtil.CIELabFromRGB(96f, 68f, 78f, 100f)
			},
			{
				"Napier Green",
				pb_ColorUtil.CIELabFromRGB(16f, 50f, 0f, 100f)
			},
			{
				"Naples Yellow",
				pb_ColorUtil.CIELabFromRGB(98f, 85f, 37f, 100f)
			},
			{
				"Navajo White",
				pb_ColorUtil.CIELabFromRGB(100f, 87f, 68f, 100f)
			},
			{
				"Navy",
				pb_ColorUtil.CIELabFromRGB(0f, 0f, 50f, 100f)
			},
			{
				"Navy Purple",
				pb_ColorUtil.CIELabFromRGB(58f, 34f, 92f, 100f)
			},
			{
				"Neon Carrot",
				pb_ColorUtil.CIELabFromRGB(100f, 64f, 26f, 100f)
			},
			{
				"Neon Fuchsia",
				pb_ColorUtil.CIELabFromRGB(100f, 25f, 39f, 100f)
			},
			{
				"Neon Green",
				pb_ColorUtil.CIELabFromRGB(22f, 100f, 8f, 100f)
			},
			{
				"New Car",
				pb_ColorUtil.CIELabFromRGB(13f, 31f, 78f, 100f)
			},
			{
				"New York Pink",
				pb_ColorUtil.CIELabFromRGB(84f, 51f, 50f, 100f)
			},
			{
				"Non-Photo Blue",
				pb_ColorUtil.CIELabFromRGB(64f, 87f, 93f, 100f)
			},
			{
				"North Texas Green",
				pb_ColorUtil.CIELabFromRGB(2f, 56f, 20f, 100f)
			},
			{
				"Nyanza",
				pb_ColorUtil.CIELabFromRGB(91f, 100f, 86f, 100f)
			},
			{
				"Ocean Boat Blue",
				pb_ColorUtil.CIELabFromRGB(0f, 47f, 75f, 100f)
			},
			{
				"Ochre",
				pb_ColorUtil.CIELabFromRGB(80f, 47f, 13f, 100f)
			},
			{
				"Office Green",
				pb_ColorUtil.CIELabFromRGB(0f, 50f, 0f, 100f)
			},
			{
				"Old Burgundy",
				pb_ColorUtil.CIELabFromRGB(26f, 19f, 18f, 100f)
			},
			{
				"Old Gold",
				pb_ColorUtil.CIELabFromRGB(81f, 71f, 23f, 100f)
			},
			{
				"Old Heliotrope",
				pb_ColorUtil.CIELabFromRGB(34f, 24f, 36f, 100f)
			},
			{
				"Old Lace",
				pb_ColorUtil.CIELabFromRGB(99f, 96f, 90f, 100f)
			},
			{
				"Old Lavender",
				pb_ColorUtil.CIELabFromRGB(47f, 41f, 47f, 100f)
			},
			{
				"Old Mauve",
				pb_ColorUtil.CIELabFromRGB(40f, 19f, 28f, 100f)
			},
			{
				"Old Moss Green",
				pb_ColorUtil.CIELabFromRGB(53f, 49f, 21f, 100f)
			},
			{
				"Old Rose",
				pb_ColorUtil.CIELabFromRGB(75f, 50f, 51f, 100f)
			},
			{
				"Old Silver",
				pb_ColorUtil.CIELabFromRGB(52f, 52f, 51f, 100f)
			},
			{
				"Olive",
				pb_ColorUtil.CIELabFromRGB(50f, 50f, 0f, 100f)
			},
			{
				"Olive Drab",
				pb_ColorUtil.CIELabFromRGB(24f, 20f, 12f, 100f)
			},
			{
				"Olivine",
				pb_ColorUtil.CIELabFromRGB(60f, 73f, 45f, 100f)
			},
			{
				"Onyx",
				pb_ColorUtil.CIELabFromRGB(21f, 22f, 22f, 100f)
			},
			{
				"Opera Mauve",
				pb_ColorUtil.CIELabFromRGB(72f, 52f, 65f, 100f)
			},
			{
				"Orange (Color Wheel)",
				pb_ColorUtil.CIELabFromRGB(100f, 50f, 0f, 100f)
			},
			{
				"Orange (Crayola)",
				pb_ColorUtil.CIELabFromRGB(100f, 46f, 22f, 100f)
			},
			{
				"Orange (Pantone)",
				pb_ColorUtil.CIELabFromRGB(100f, 35f, 0f, 100f)
			},
			{
				"Orange (RYB)",
				pb_ColorUtil.CIELabFromRGB(98f, 60f, 1f, 100f)
			},
			{
				"Orange (Web)",
				pb_ColorUtil.CIELabFromRGB(100f, 65f, 0f, 100f)
			},
			{
				"Orange Peel",
				pb_ColorUtil.CIELabFromRGB(100f, 62f, 0f, 100f)
			},
			{
				"Orange-Red",
				pb_ColorUtil.CIELabFromRGB(100f, 27f, 0f, 100f)
			},
			{
				"Orange-Yellow",
				pb_ColorUtil.CIELabFromRGB(97f, 84f, 41f, 100f)
			},
			{
				"Orchid",
				pb_ColorUtil.CIELabFromRGB(85f, 44f, 84f, 100f)
			},
			{
				"Orchid Pink",
				pb_ColorUtil.CIELabFromRGB(95f, 74f, 80f, 100f)
			},
			{
				"Orioles Orange",
				pb_ColorUtil.CIELabFromRGB(98f, 31f, 8f, 100f)
			},
			{
				"Otter Brown",
				pb_ColorUtil.CIELabFromRGB(40f, 26f, 13f, 100f)
			},
			{
				"Outer Space",
				pb_ColorUtil.CIELabFromRGB(25f, 29f, 30f, 100f)
			},
			{
				"Outrageous Orange",
				pb_ColorUtil.CIELabFromRGB(100f, 43f, 29f, 100f)
			},
			{
				"Oxford Blue",
				pb_ColorUtil.CIELabFromRGB(0f, 13f, 28f, 100f)
			},
			{
				"OU Crimson Red",
				pb_ColorUtil.CIELabFromRGB(60f, 0f, 0f, 100f)
			},
			{
				"Pakistan Green",
				pb_ColorUtil.CIELabFromRGB(0f, 40f, 0f, 100f)
			},
			{
				"Palatinate Blue",
				pb_ColorUtil.CIELabFromRGB(15f, 23f, 89f, 100f)
			},
			{
				"Palatinate Purple",
				pb_ColorUtil.CIELabFromRGB(41f, 16f, 38f, 100f)
			},
			{
				"Pale Aqua",
				pb_ColorUtil.CIELabFromRGB(74f, 83f, 90f, 100f)
			},
			{
				"Pale Blue",
				pb_ColorUtil.CIELabFromRGB(69f, 93f, 93f, 100f)
			},
			{
				"Pale Brown",
				pb_ColorUtil.CIELabFromRGB(60f, 46f, 33f, 100f)
			},
			{
				"Pale Carmine",
				pb_ColorUtil.CIELabFromRGB(69f, 25f, 21f, 100f)
			},
			{
				"Pale Cerulean",
				pb_ColorUtil.CIELabFromRGB(61f, 77f, 89f, 100f)
			},
			{
				"Pale Chestnut",
				pb_ColorUtil.CIELabFromRGB(87f, 68f, 69f, 100f)
			},
			{
				"Pale Copper",
				pb_ColorUtil.CIELabFromRGB(85f, 54f, 40f, 100f)
			},
			{
				"Pale Cornflower Blue",
				pb_ColorUtil.CIELabFromRGB(67f, 80f, 94f, 100f)
			},
			{
				"Pale Cyan",
				pb_ColorUtil.CIELabFromRGB(53f, 83f, 97f, 100f)
			},
			{
				"Pale Gold",
				pb_ColorUtil.CIELabFromRGB(90f, 75f, 54f, 100f)
			},
			{
				"Pale Goldenrod",
				pb_ColorUtil.CIELabFromRGB(93f, 91f, 67f, 100f)
			},
			{
				"Pale Green",
				pb_ColorUtil.CIELabFromRGB(60f, 98f, 60f, 100f)
			},
			{
				"Pale Lavender",
				pb_ColorUtil.CIELabFromRGB(86f, 82f, 100f, 100f)
			},
			{
				"Pale Magenta",
				pb_ColorUtil.CIELabFromRGB(98f, 52f, 90f, 100f)
			},
			{
				"Pale Magenta-Pink",
				pb_ColorUtil.CIELabFromRGB(100f, 60f, 80f, 100f)
			},
			{
				"Pale Pink",
				pb_ColorUtil.CIELabFromRGB(98f, 85f, 87f, 100f)
			},
			{
				"Pale Plum",
				pb_ColorUtil.CIELabFromRGB(87f, 63f, 87f, 100f)
			},
			{
				"Pale Red-Violet",
				pb_ColorUtil.CIELabFromRGB(86f, 44f, 58f, 100f)
			},
			{
				"Pale Robin Egg Blue",
				pb_ColorUtil.CIELabFromRGB(59f, 87f, 82f, 100f)
			},
			{
				"Pale Silver",
				pb_ColorUtil.CIELabFromRGB(79f, 75f, 73f, 100f)
			},
			{
				"Pale Spring Bud",
				pb_ColorUtil.CIELabFromRGB(93f, 92f, 74f, 100f)
			},
			{
				"Pale Taupe",
				pb_ColorUtil.CIELabFromRGB(74f, 60f, 49f, 100f)
			},
			{
				"Pale Turquoise",
				pb_ColorUtil.CIELabFromRGB(69f, 93f, 93f, 100f)
			},
			{
				"Pale Violet",
				pb_ColorUtil.CIELabFromRGB(80f, 60f, 100f, 100f)
			},
			{
				"Pale Violet-Red",
				pb_ColorUtil.CIELabFromRGB(86f, 44f, 58f, 100f)
			},
			{
				"Pansy Purple",
				pb_ColorUtil.CIELabFromRGB(47f, 9f, 29f, 100f)
			},
			{
				"Paolo Veronese Green",
				pb_ColorUtil.CIELabFromRGB(0f, 61f, 49f, 100f)
			},
			{
				"Papaya Whip",
				pb_ColorUtil.CIELabFromRGB(100f, 94f, 84f, 100f)
			},
			{
				"Paradise Pink",
				pb_ColorUtil.CIELabFromRGB(90f, 24f, 38f, 100f)
			},
			{
				"Paris Green",
				pb_ColorUtil.CIELabFromRGB(31f, 78f, 47f, 100f)
			},
			{
				"Pastel Blue",
				pb_ColorUtil.CIELabFromRGB(68f, 78f, 81f, 100f)
			},
			{
				"Pastel Brown",
				pb_ColorUtil.CIELabFromRGB(51f, 41f, 33f, 100f)
			},
			{
				"Pastel Gray",
				pb_ColorUtil.CIELabFromRGB(81f, 81f, 77f, 100f)
			},
			{
				"Pastel Green",
				pb_ColorUtil.CIELabFromRGB(47f, 87f, 47f, 100f)
			},
			{
				"Pastel Magenta",
				pb_ColorUtil.CIELabFromRGB(96f, 60f, 76f, 100f)
			},
			{
				"Pastel Orange",
				pb_ColorUtil.CIELabFromRGB(100f, 70f, 28f, 100f)
			},
			{
				"Pastel Pink",
				pb_ColorUtil.CIELabFromRGB(87f, 65f, 64f, 100f)
			},
			{
				"Pastel Purple",
				pb_ColorUtil.CIELabFromRGB(70f, 62f, 71f, 100f)
			},
			{
				"Pastel Red",
				pb_ColorUtil.CIELabFromRGB(100f, 41f, 38f, 100f)
			},
			{
				"Pastel Violet",
				pb_ColorUtil.CIELabFromRGB(80f, 60f, 79f, 100f)
			},
			{
				"Pastel Yellow",
				pb_ColorUtil.CIELabFromRGB(99f, 99f, 59f, 100f)
			},
			{
				"Patriarch",
				pb_ColorUtil.CIELabFromRGB(50f, 0f, 50f, 100f)
			},
			{
				"Payne's Grey",
				pb_ColorUtil.CIELabFromRGB(33f, 41f, 47f, 100f)
			},
			{
				"Peachier",
				pb_ColorUtil.CIELabFromRGB(100f, 90f, 71f, 100f)
			},
			{
				"Peach",
				pb_ColorUtil.CIELabFromRGB(100f, 80f, 64f, 100f)
			},
			{
				"Peach-Orange",
				pb_ColorUtil.CIELabFromRGB(100f, 80f, 60f, 100f)
			},
			{
				"Peach Puff",
				pb_ColorUtil.CIELabFromRGB(100f, 85f, 73f, 100f)
			},
			{
				"Peach-Yellow",
				pb_ColorUtil.CIELabFromRGB(98f, 87f, 68f, 100f)
			},
			{
				"Pear",
				pb_ColorUtil.CIELabFromRGB(82f, 89f, 19f, 100f)
			},
			{
				"Pearl",
				pb_ColorUtil.CIELabFromRGB(92f, 88f, 78f, 100f)
			},
			{
				"Pearl Aqua",
				pb_ColorUtil.CIELabFromRGB(53f, 85f, 75f, 100f)
			},
			{
				"Pearly Purple",
				pb_ColorUtil.CIELabFromRGB(72f, 41f, 64f, 100f)
			},
			{
				"Peridot",
				pb_ColorUtil.CIELabFromRGB(90f, 89f, 0f, 100f)
			},
			{
				"Periwinkle",
				pb_ColorUtil.CIELabFromRGB(80f, 80f, 100f, 100f)
			},
			{
				"Persian Blue",
				pb_ColorUtil.CIELabFromRGB(11f, 22f, 73f, 100f)
			},
			{
				"Persian Green",
				pb_ColorUtil.CIELabFromRGB(0f, 65f, 58f, 100f)
			},
			{
				"Persian Indigo",
				pb_ColorUtil.CIELabFromRGB(20f, 7f, 48f, 100f)
			},
			{
				"Persian Orange",
				pb_ColorUtil.CIELabFromRGB(85f, 56f, 35f, 100f)
			},
			{
				"Persian Pink",
				pb_ColorUtil.CIELabFromRGB(97f, 50f, 75f, 100f)
			},
			{
				"Persian Plum",
				pb_ColorUtil.CIELabFromRGB(44f, 11f, 11f, 100f)
			},
			{
				"Persian Red",
				pb_ColorUtil.CIELabFromRGB(80f, 20f, 20f, 100f)
			},
			{
				"Persian Rose",
				pb_ColorUtil.CIELabFromRGB(100f, 16f, 64f, 100f)
			},
			{
				"Persimmon",
				pb_ColorUtil.CIELabFromRGB(93f, 35f, 0f, 100f)
			},
			{
				"Peru",
				pb_ColorUtil.CIELabFromRGB(80f, 52f, 25f, 100f)
			},
			{
				"Phlox",
				pb_ColorUtil.CIELabFromRGB(87f, 0f, 100f, 100f)
			},
			{
				"Phthalo Blue",
				pb_ColorUtil.CIELabFromRGB(0f, 6f, 54f, 100f)
			},
			{
				"Phthalo Green",
				pb_ColorUtil.CIELabFromRGB(7f, 21f, 14f, 100f)
			},
			{
				"Picton Blue",
				pb_ColorUtil.CIELabFromRGB(27f, 69f, 91f, 100f)
			},
			{
				"Pictorial Carmine",
				pb_ColorUtil.CIELabFromRGB(76f, 4f, 31f, 100f)
			},
			{
				"Piggy Pink",
				pb_ColorUtil.CIELabFromRGB(99f, 87f, 90f, 100f)
			},
			{
				"Pine Green",
				pb_ColorUtil.CIELabFromRGB(0f, 47f, 44f, 100f)
			},
			{
				"Pineapple",
				pb_ColorUtil.CIELabFromRGB(34f, 24f, 5f, 100f)
			},
			{
				"Pink",
				pb_ColorUtil.CIELabFromRGB(100f, 75f, 80f, 100f)
			},
			{
				"Pink (Pantone)",
				pb_ColorUtil.CIELabFromRGB(84f, 28f, 58f, 100f)
			},
			{
				"Pink Lace",
				pb_ColorUtil.CIELabFromRGB(100f, 87f, 96f, 100f)
			},
			{
				"Pink Lavender",
				pb_ColorUtil.CIELabFromRGB(85f, 70f, 82f, 100f)
			},
			{
				"Pink-Orange",
				pb_ColorUtil.CIELabFromRGB(100f, 60f, 40f, 100f)
			},
			{
				"Pink Pearl",
				pb_ColorUtil.CIELabFromRGB(91f, 67f, 81f, 100f)
			},
			{
				"Pink Raspberry",
				pb_ColorUtil.CIELabFromRGB(60f, 0f, 21f, 100f)
			},
			{
				"Pink Sherbet",
				pb_ColorUtil.CIELabFromRGB(97f, 56f, 65f, 100f)
			},
			{
				"Pistachio",
				pb_ColorUtil.CIELabFromRGB(58f, 77f, 45f, 100f)
			},
			{
				"Platinum",
				pb_ColorUtil.CIELabFromRGB(90f, 89f, 89f, 100f)
			},
			{
				"Plum",
				pb_ColorUtil.CIELabFromRGB(56f, 27f, 52f, 100f)
			},
			{
				"Plum (Web)",
				pb_ColorUtil.CIELabFromRGB(87f, 63f, 87f, 100f)
			},
			{
				"Pomp And Power",
				pb_ColorUtil.CIELabFromRGB(53f, 38f, 56f, 100f)
			},
			{
				"Popstar",
				pb_ColorUtil.CIELabFromRGB(75f, 31f, 38f, 100f)
			},
			{
				"Portland Orange",
				pb_ColorUtil.CIELabFromRGB(100f, 35f, 21f, 100f)
			},
			{
				"Powder Blue",
				pb_ColorUtil.CIELabFromRGB(69f, 88f, 90f, 100f)
			},
			{
				"Princeton Orange",
				pb_ColorUtil.CIELabFromRGB(96f, 50f, 15f, 100f)
			},
			{
				"Prune",
				pb_ColorUtil.CIELabFromRGB(44f, 11f, 11f, 100f)
			},
			{
				"Prussian Blue",
				pb_ColorUtil.CIELabFromRGB(0f, 19f, 33f, 100f)
			},
			{
				"Psychedelic Purple",
				pb_ColorUtil.CIELabFromRGB(87f, 0f, 100f, 100f)
			},
			{
				"Puce",
				pb_ColorUtil.CIELabFromRGB(80f, 53f, 60f, 100f)
			},
			{
				"Puce Red",
				pb_ColorUtil.CIELabFromRGB(45f, 18f, 22f, 100f)
			},
			{
				"Pullman Brown (UPS Brown)",
				pb_ColorUtil.CIELabFromRGB(39f, 25f, 9f, 100f)
			},
			{
				"Pullman Green",
				pb_ColorUtil.CIELabFromRGB(23f, 20f, 11f, 100f)
			},
			{
				"Pumpkin",
				pb_ColorUtil.CIELabFromRGB(100f, 46f, 9f, 100f)
			},
			{
				"Purple (HTML)",
				pb_ColorUtil.CIELabFromRGB(50f, 0f, 50f, 100f)
			},
			{
				"Purple (Munsell)",
				pb_ColorUtil.CIELabFromRGB(62f, 0f, 77f, 100f)
			},
			{
				"Purple (X11)",
				pb_ColorUtil.CIELabFromRGB(63f, 13f, 94f, 100f)
			},
			{
				"Purple Heart",
				pb_ColorUtil.CIELabFromRGB(41f, 21f, 61f, 100f)
			},
			{
				"Purple Mountain Majesty",
				pb_ColorUtil.CIELabFromRGB(59f, 47f, 71f, 100f)
			},
			{
				"Purple Navy",
				pb_ColorUtil.CIELabFromRGB(31f, 32f, 50f, 100f)
			},
			{
				"Purple Pizzazz",
				pb_ColorUtil.CIELabFromRGB(100f, 31f, 85f, 100f)
			},
			{
				"Purple Taupe",
				pb_ColorUtil.CIELabFromRGB(31f, 25f, 30f, 100f)
			},
			{
				"Purpureus",
				pb_ColorUtil.CIELabFromRGB(60f, 31f, 68f, 100f)
			},
			{
				"Quartz",
				pb_ColorUtil.CIELabFromRGB(32f, 28f, 31f, 100f)
			},
			{
				"Queen Blue",
				pb_ColorUtil.CIELabFromRGB(26f, 42f, 58f, 100f)
			},
			{
				"Queen Pink",
				pb_ColorUtil.CIELabFromRGB(91f, 80f, 84f, 100f)
			},
			{
				"Quinacridone Magenta",
				pb_ColorUtil.CIELabFromRGB(56f, 23f, 35f, 100f)
			},
			{
				"Rackley",
				pb_ColorUtil.CIELabFromRGB(36f, 54f, 66f, 100f)
			},
			{
				"Radical Red",
				pb_ColorUtil.CIELabFromRGB(100f, 21f, 37f, 100f)
			},
			{
				"Rajah",
				pb_ColorUtil.CIELabFromRGB(98f, 67f, 38f, 100f)
			},
			{
				"Raspberry",
				pb_ColorUtil.CIELabFromRGB(89f, 4f, 36f, 100f)
			},
			{
				"Raspberry Glace",
				pb_ColorUtil.CIELabFromRGB(57f, 37f, 43f, 100f)
			},
			{
				"Raspberry Pink",
				pb_ColorUtil.CIELabFromRGB(89f, 31f, 60f, 100f)
			},
			{
				"Raspberry Rose",
				pb_ColorUtil.CIELabFromRGB(70f, 27f, 42f, 100f)
			},
			{
				"Raw Umber",
				pb_ColorUtil.CIELabFromRGB(51f, 40f, 27f, 100f)
			},
			{
				"Razzle Dazzle Rose",
				pb_ColorUtil.CIELabFromRGB(100f, 20f, 80f, 100f)
			},
			{
				"Razzmatazz",
				pb_ColorUtil.CIELabFromRGB(89f, 15f, 42f, 100f)
			},
			{
				"Razzmic Berry",
				pb_ColorUtil.CIELabFromRGB(55f, 31f, 52f, 100f)
			},
			{
				"Rebecca Purple",
				pb_ColorUtil.CIELabFromRGB(40f, 20f, 60f, 100f)
			},
			{
				"Red",
				pb_ColorUtil.CIELabFromRGB(100f, 0f, 0f, 100f)
			},
			{
				"Red (Crayola)",
				pb_ColorUtil.CIELabFromRGB(93f, 13f, 30f, 100f)
			},
			{
				"Red (Munsell)",
				pb_ColorUtil.CIELabFromRGB(95f, 0f, 24f, 100f)
			},
			{
				"Red (NCS)",
				pb_ColorUtil.CIELabFromRGB(77f, 1f, 20f, 100f)
			},
			{
				"Red (Pantone)",
				pb_ColorUtil.CIELabFromRGB(93f, 16f, 22f, 100f)
			},
			{
				"Red (Pigment)",
				pb_ColorUtil.CIELabFromRGB(93f, 11f, 14f, 100f)
			},
			{
				"Red (RYB)",
				pb_ColorUtil.CIELabFromRGB(100f, 15f, 7f, 100f)
			},
			{
				"Red-Brown",
				pb_ColorUtil.CIELabFromRGB(65f, 16f, 16f, 100f)
			},
			{
				"Red Devil",
				pb_ColorUtil.CIELabFromRGB(53f, 0f, 7f, 100f)
			},
			{
				"Red-Orange",
				pb_ColorUtil.CIELabFromRGB(100f, 33f, 29f, 100f)
			},
			{
				"Red-Purple",
				pb_ColorUtil.CIELabFromRGB(89f, 0f, 47f, 100f)
			},
			{
				"Red-Violet",
				pb_ColorUtil.CIELabFromRGB(78f, 8f, 52f, 100f)
			},
			{
				"Redwood",
				pb_ColorUtil.CIELabFromRGB(64f, 35f, 32f, 100f)
			},
			{
				"Regalia",
				pb_ColorUtil.CIELabFromRGB(32f, 18f, 50f, 100f)
			},
			{
				"Registration Black",
				pb_ColorUtil.CIELabFromRGB(0f, 0f, 0f, 100f)
			},
			{
				"Resolution Blue",
				pb_ColorUtil.CIELabFromRGB(0f, 14f, 53f, 100f)
			},
			{
				"Rhythm",
				pb_ColorUtil.CIELabFromRGB(47f, 46f, 59f, 100f)
			},
			{
				"Rich Black",
				pb_ColorUtil.CIELabFromRGB(0f, 25f, 25f, 100f)
			},
			{
				"Rich Black (FOGRA29)",
				pb_ColorUtil.CIELabFromRGB(0f, 4f, 7f, 100f)
			},
			{
				"Rich Black (FOGRA39)",
				pb_ColorUtil.CIELabFromRGB(0f, 1f, 1f, 100f)
			},
			{
				"Rich Brilliant Lavender",
				pb_ColorUtil.CIELabFromRGB(95f, 65f, 100f, 100f)
			},
			{
				"Rich Carmine",
				pb_ColorUtil.CIELabFromRGB(84f, 0f, 25f, 100f)
			},
			{
				"Rich Electric Blue",
				pb_ColorUtil.CIELabFromRGB(3f, 57f, 82f, 100f)
			},
			{
				"Rich Lavender",
				pb_ColorUtil.CIELabFromRGB(65f, 42f, 81f, 100f)
			},
			{
				"Rich Lilac",
				pb_ColorUtil.CIELabFromRGB(71f, 40f, 82f, 100f)
			},
			{
				"Rich Maroon",
				pb_ColorUtil.CIELabFromRGB(69f, 19f, 38f, 100f)
			},
			{
				"Rifle Green",
				pb_ColorUtil.CIELabFromRGB(27f, 30f, 22f, 100f)
			},
			{
				"Roast Coffee",
				pb_ColorUtil.CIELabFromRGB(44f, 26f, 25f, 100f)
			},
			{
				"Robin Egg Blue",
				pb_ColorUtil.CIELabFromRGB(0f, 80f, 80f, 100f)
			},
			{
				"Rocket Metallic",
				pb_ColorUtil.CIELabFromRGB(54f, 50f, 50f, 100f)
			},
			{
				"Roman Silver",
				pb_ColorUtil.CIELabFromRGB(51f, 54f, 59f, 100f)
			},
			{
				"Rose",
				pb_ColorUtil.CIELabFromRGB(100f, 0f, 50f, 100f)
			},
			{
				"Rose Bonbon",
				pb_ColorUtil.CIELabFromRGB(98f, 26f, 62f, 100f)
			},
			{
				"Rose Ebony",
				pb_ColorUtil.CIELabFromRGB(40f, 28f, 27f, 100f)
			},
			{
				"Rose Gold",
				pb_ColorUtil.CIELabFromRGB(72f, 43f, 47f, 100f)
			},
			{
				"Rose Madder",
				pb_ColorUtil.CIELabFromRGB(89f, 15f, 21f, 100f)
			},
			{
				"Rose Pink",
				pb_ColorUtil.CIELabFromRGB(100f, 40f, 80f, 100f)
			},
			{
				"Rose Quartz",
				pb_ColorUtil.CIELabFromRGB(67f, 60f, 66f, 100f)
			},
			{
				"Rose Red",
				pb_ColorUtil.CIELabFromRGB(76f, 12f, 34f, 100f)
			},
			{
				"Rose Taupe",
				pb_ColorUtil.CIELabFromRGB(56f, 36f, 36f, 100f)
			},
			{
				"Rose Vale",
				pb_ColorUtil.CIELabFromRGB(67f, 31f, 32f, 100f)
			},
			{
				"Rosewood",
				pb_ColorUtil.CIELabFromRGB(40f, 0f, 4f, 100f)
			},
			{
				"Rosso Corsa",
				pb_ColorUtil.CIELabFromRGB(83f, 0f, 0f, 100f)
			},
			{
				"Rosy Brown",
				pb_ColorUtil.CIELabFromRGB(74f, 56f, 56f, 100f)
			},
			{
				"Royal Azure",
				pb_ColorUtil.CIELabFromRGB(0f, 22f, 66f, 100f)
			},
			{
				"Royal Blue",
				pb_ColorUtil.CIELabFromRGB(0f, 14f, 40f, 100f)
			},
			{
				"Royal Blue 2",
				pb_ColorUtil.CIELabFromRGB(25f, 41f, 88f, 100f)
			},
			{
				"Royal Fuchsia",
				pb_ColorUtil.CIELabFromRGB(79f, 17f, 57f, 100f)
			},
			{
				"Royal Purple",
				pb_ColorUtil.CIELabFromRGB(47f, 32f, 66f, 100f)
			},
			{
				"Royal Yellow",
				pb_ColorUtil.CIELabFromRGB(98f, 85f, 37f, 100f)
			},
			{
				"Ruber",
				pb_ColorUtil.CIELabFromRGB(81f, 27f, 46f, 100f)
			},
			{
				"Rubine Red",
				pb_ColorUtil.CIELabFromRGB(82f, 0f, 34f, 100f)
			},
			{
				"Ruby",
				pb_ColorUtil.CIELabFromRGB(88f, 7f, 37f, 100f)
			},
			{
				"Ruby Red",
				pb_ColorUtil.CIELabFromRGB(61f, 7f, 12f, 100f)
			},
			{
				"Ruddy",
				pb_ColorUtil.CIELabFromRGB(100f, 0f, 16f, 100f)
			},
			{
				"Ruddy Brown",
				pb_ColorUtil.CIELabFromRGB(73f, 40f, 16f, 100f)
			},
			{
				"Ruddy Pink",
				pb_ColorUtil.CIELabFromRGB(88f, 56f, 59f, 100f)
			},
			{
				"Rufous",
				pb_ColorUtil.CIELabFromRGB(66f, 11f, 3f, 100f)
			},
			{
				"Russet",
				pb_ColorUtil.CIELabFromRGB(50f, 27f, 11f, 100f)
			},
			{
				"Russian Green",
				pb_ColorUtil.CIELabFromRGB(40f, 57f, 40f, 100f)
			},
			{
				"Russian Violet",
				pb_ColorUtil.CIELabFromRGB(20f, 9f, 30f, 100f)
			},
			{
				"Rust",
				pb_ColorUtil.CIELabFromRGB(72f, 25f, 5f, 100f)
			},
			{
				"Rusty Red",
				pb_ColorUtil.CIELabFromRGB(85f, 17f, 26f, 100f)
			},
			{
				"Sacramento State Green",
				pb_ColorUtil.CIELabFromRGB(0f, 34f, 25f, 100f)
			},
			{
				"Saddle Brown",
				pb_ColorUtil.CIELabFromRGB(55f, 27f, 7f, 100f)
			},
			{
				"Safety Orange",
				pb_ColorUtil.CIELabFromRGB(100f, 47f, 0f, 100f)
			},
			{
				"Safety Orange (Blaze Orange)",
				pb_ColorUtil.CIELabFromRGB(100f, 40f, 0f, 100f)
			},
			{
				"Safety Yellow",
				pb_ColorUtil.CIELabFromRGB(93f, 82f, 1f, 100f)
			},
			{
				"Saffron",
				pb_ColorUtil.CIELabFromRGB(96f, 77f, 19f, 100f)
			},
			{
				"Sage",
				pb_ColorUtil.CIELabFromRGB(74f, 72f, 54f, 100f)
			},
			{
				"St. Patrick's Blue",
				pb_ColorUtil.CIELabFromRGB(14f, 16f, 48f, 100f)
			},
			{
				"Salmon",
				pb_ColorUtil.CIELabFromRGB(98f, 50f, 45f, 100f)
			},
			{
				"Salmon Pink",
				pb_ColorUtil.CIELabFromRGB(100f, 57f, 64f, 100f)
			},
			{
				"Sand",
				pb_ColorUtil.CIELabFromRGB(76f, 70f, 50f, 100f)
			},
			{
				"Sand Dune",
				pb_ColorUtil.CIELabFromRGB(59f, 44f, 9f, 100f)
			},
			{
				"Sandstorm",
				pb_ColorUtil.CIELabFromRGB(93f, 84f, 25f, 100f)
			},
			{
				"Sandy Brown",
				pb_ColorUtil.CIELabFromRGB(96f, 64f, 38f, 100f)
			},
			{
				"Sandy Taupe",
				pb_ColorUtil.CIELabFromRGB(59f, 44f, 9f, 100f)
			},
			{
				"Sangria",
				pb_ColorUtil.CIELabFromRGB(57f, 0f, 4f, 100f)
			},
			{
				"Sap Green",
				pb_ColorUtil.CIELabFromRGB(31f, 49f, 16f, 100f)
			},
			{
				"Sapphire",
				pb_ColorUtil.CIELabFromRGB(6f, 32f, 73f, 100f)
			},
			{
				"Sapphire Blue",
				pb_ColorUtil.CIELabFromRGB(0f, 40f, 65f, 100f)
			},
			{
				"Satin Sheen Gold",
				pb_ColorUtil.CIELabFromRGB(80f, 63f, 21f, 100f)
			},
			{
				"Scarlet",
				pb_ColorUtil.CIELabFromRGB(100f, 14f, 0f, 100f)
			},
			{
				"Scarlet-ier",
				pb_ColorUtil.CIELabFromRGB(99f, 5f, 21f, 100f)
			},
			{
				"Schauss Pink",
				pb_ColorUtil.CIELabFromRGB(100f, 57f, 69f, 100f)
			},
			{
				"School Bus Yellow",
				pb_ColorUtil.CIELabFromRGB(100f, 85f, 0f, 100f)
			},
			{
				"Screamin' Green",
				pb_ColorUtil.CIELabFromRGB(46f, 100f, 48f, 100f)
			},
			{
				"Sea Blue",
				pb_ColorUtil.CIELabFromRGB(0f, 41f, 58f, 100f)
			},
			{
				"Sea Green",
				pb_ColorUtil.CIELabFromRGB(18f, 55f, 34f, 100f)
			},
			{
				"Seal Brown",
				pb_ColorUtil.CIELabFromRGB(20f, 8f, 8f, 100f)
			},
			{
				"Seashell",
				pb_ColorUtil.CIELabFromRGB(100f, 96f, 93f, 100f)
			},
			{
				"Selective Yellow",
				pb_ColorUtil.CIELabFromRGB(100f, 73f, 0f, 100f)
			},
			{
				"Sepia",
				pb_ColorUtil.CIELabFromRGB(44f, 26f, 8f, 100f)
			},
			{
				"Shadow",
				pb_ColorUtil.CIELabFromRGB(54f, 47f, 36f, 100f)
			},
			{
				"Shadow Blue",
				pb_ColorUtil.CIELabFromRGB(47f, 55f, 65f, 100f)
			},
			{
				"Shampoo",
				pb_ColorUtil.CIELabFromRGB(100f, 81f, 95f, 100f)
			},
			{
				"Shamrock Green",
				pb_ColorUtil.CIELabFromRGB(0f, 62f, 38f, 100f)
			},
			{
				"Sheen Green",
				pb_ColorUtil.CIELabFromRGB(56f, 83f, 0f, 100f)
			},
			{
				"Shimmering Blush",
				pb_ColorUtil.CIELabFromRGB(85f, 53f, 58f, 100f)
			},
			{
				"Shocking Pink",
				pb_ColorUtil.CIELabFromRGB(99f, 6f, 75f, 100f)
			},
			{
				"Shocking Pink (Crayola)",
				pb_ColorUtil.CIELabFromRGB(100f, 44f, 100f, 100f)
			},
			{
				"Sienna",
				pb_ColorUtil.CIELabFromRGB(53f, 18f, 9f, 100f)
			},
			{
				"Silver",
				pb_ColorUtil.CIELabFromRGB(75f, 75f, 75f, 100f)
			},
			{
				"Silver Chalice",
				pb_ColorUtil.CIELabFromRGB(67f, 67f, 67f, 100f)
			},
			{
				"Silver Lake Blue",
				pb_ColorUtil.CIELabFromRGB(36f, 54f, 73f, 100f)
			},
			{
				"Silver Pink",
				pb_ColorUtil.CIELabFromRGB(77f, 68f, 68f, 100f)
			},
			{
				"Silver Sand",
				pb_ColorUtil.CIELabFromRGB(75f, 76f, 76f, 100f)
			},
			{
				"Sinopia",
				pb_ColorUtil.CIELabFromRGB(80f, 25f, 4f, 100f)
			},
			{
				"Skobeloff",
				pb_ColorUtil.CIELabFromRGB(0f, 45f, 45f, 100f)
			},
			{
				"Sky Blue",
				pb_ColorUtil.CIELabFromRGB(53f, 81f, 92f, 100f)
			},
			{
				"Sky Magenta",
				pb_ColorUtil.CIELabFromRGB(81f, 44f, 69f, 100f)
			},
			{
				"Slate Blue",
				pb_ColorUtil.CIELabFromRGB(42f, 35f, 80f, 100f)
			},
			{
				"Slate Gray",
				pb_ColorUtil.CIELabFromRGB(44f, 50f, 56f, 100f)
			},
			{
				"Smalt (Dark Powder Blue)",
				pb_ColorUtil.CIELabFromRGB(0f, 20f, 60f, 100f)
			},
			{
				"Smitten",
				pb_ColorUtil.CIELabFromRGB(78f, 25f, 53f, 100f)
			},
			{
				"Smoke",
				pb_ColorUtil.CIELabFromRGB(45f, 51f, 46f, 100f)
			},
			{
				"Smoky Black",
				pb_ColorUtil.CIELabFromRGB(6f, 5f, 3f, 100f)
			},
			{
				"Smoky Topaz",
				pb_ColorUtil.CIELabFromRGB(58f, 24f, 25f, 100f)
			},
			{
				"Snow",
				pb_ColorUtil.CIELabFromRGB(100f, 98f, 98f, 100f)
			},
			{
				"Soap",
				pb_ColorUtil.CIELabFromRGB(81f, 78f, 94f, 100f)
			},
			{
				"Solid Pink",
				pb_ColorUtil.CIELabFromRGB(54f, 22f, 26f, 100f)
			},
			{
				"Sonic Silver",
				pb_ColorUtil.CIELabFromRGB(46f, 46f, 46f, 100f)
			},
			{
				"Spartan Crimson",
				pb_ColorUtil.CIELabFromRGB(62f, 7f, 9f, 100f)
			},
			{
				"Space Cadet",
				pb_ColorUtil.CIELabFromRGB(11f, 16f, 32f, 100f)
			},
			{
				"Spanish Bistre",
				pb_ColorUtil.CIELabFromRGB(50f, 46f, 20f, 100f)
			},
			{
				"Spanish Blue",
				pb_ColorUtil.CIELabFromRGB(0f, 44f, 72f, 100f)
			},
			{
				"Spanish Carmine",
				pb_ColorUtil.CIELabFromRGB(82f, 0f, 28f, 100f)
			},
			{
				"Spanish Crimson",
				pb_ColorUtil.CIELabFromRGB(90f, 10f, 30f, 100f)
			},
			{
				"Spanish Gray",
				pb_ColorUtil.CIELabFromRGB(60f, 60f, 60f, 100f)
			},
			{
				"Spanish Green",
				pb_ColorUtil.CIELabFromRGB(0f, 57f, 31f, 100f)
			},
			{
				"Spanish Orange",
				pb_ColorUtil.CIELabFromRGB(91f, 38f, 0f, 100f)
			},
			{
				"Spanish Pink",
				pb_ColorUtil.CIELabFromRGB(97f, 75f, 75f, 100f)
			},
			{
				"Spanish Red",
				pb_ColorUtil.CIELabFromRGB(90f, 0f, 15f, 100f)
			},
			{
				"Spanish Sky Blue",
				pb_ColorUtil.CIELabFromRGB(0f, 100f, 100f, 100f)
			},
			{
				"Spanish Violet",
				pb_ColorUtil.CIELabFromRGB(30f, 16f, 51f, 100f)
			},
			{
				"Spanish Viridian",
				pb_ColorUtil.CIELabFromRGB(0f, 50f, 36f, 100f)
			},
			{
				"Spicy Mix",
				pb_ColorUtil.CIELabFromRGB(55f, 37f, 30f, 100f)
			},
			{
				"Spiro Disco Ball",
				pb_ColorUtil.CIELabFromRGB(6f, 75f, 99f, 100f)
			},
			{
				"Spring Bud",
				pb_ColorUtil.CIELabFromRGB(65f, 99f, 0f, 100f)
			},
			{
				"Spring Green",
				pb_ColorUtil.CIELabFromRGB(0f, 100f, 50f, 100f)
			},
			{
				"Star Command Blue",
				pb_ColorUtil.CIELabFromRGB(0f, 48f, 72f, 100f)
			},
			{
				"Steel Blue",
				pb_ColorUtil.CIELabFromRGB(27f, 51f, 71f, 100f)
			},
			{
				"Steel Pink",
				pb_ColorUtil.CIELabFromRGB(80f, 20f, 80f, 100f)
			},
			{
				"Stil De Grain Yellow",
				pb_ColorUtil.CIELabFromRGB(98f, 85f, 37f, 100f)
			},
			{
				"Stizza",
				pb_ColorUtil.CIELabFromRGB(60f, 0f, 0f, 100f)
			},
			{
				"Stormcloud",
				pb_ColorUtil.CIELabFromRGB(31f, 40f, 42f, 100f)
			},
			{
				"Thistle",
				pb_ColorUtil.CIELabFromRGB(85f, 75f, 85f, 100f)
			},
			{
				"Straw",
				pb_ColorUtil.CIELabFromRGB(89f, 85f, 44f, 100f)
			},
			{
				"Strawberry",
				pb_ColorUtil.CIELabFromRGB(99f, 35f, 55f, 100f)
			},
			{
				"Sunglow",
				pb_ColorUtil.CIELabFromRGB(100f, 80f, 20f, 100f)
			},
			{
				"Sunray",
				pb_ColorUtil.CIELabFromRGB(89f, 67f, 34f, 100f)
			},
			{
				"Sunset",
				pb_ColorUtil.CIELabFromRGB(98f, 84f, 65f, 100f)
			},
			{
				"Sunset Orange",
				pb_ColorUtil.CIELabFromRGB(99f, 37f, 33f, 100f)
			},
			{
				"Super Pink",
				pb_ColorUtil.CIELabFromRGB(81f, 42f, 66f, 100f)
			},
			{
				"Tan",
				pb_ColorUtil.CIELabFromRGB(82f, 71f, 55f, 100f)
			},
			{
				"Tangelo",
				pb_ColorUtil.CIELabFromRGB(98f, 30f, 0f, 100f)
			},
			{
				"Tangerine",
				pb_ColorUtil.CIELabFromRGB(95f, 52f, 0f, 100f)
			},
			{
				"Tangerine Yellow",
				pb_ColorUtil.CIELabFromRGB(100f, 80f, 0f, 100f)
			},
			{
				"Tango Pink",
				pb_ColorUtil.CIELabFromRGB(89f, 44f, 48f, 100f)
			},
			{
				"Taupe",
				pb_ColorUtil.CIELabFromRGB(28f, 24f, 20f, 100f)
			},
			{
				"Taupe Gray",
				pb_ColorUtil.CIELabFromRGB(55f, 52f, 54f, 100f)
			},
			{
				"Tea Green",
				pb_ColorUtil.CIELabFromRGB(82f, 94f, 75f, 100f)
			},
			{
				"Tea Rose",
				pb_ColorUtil.CIELabFromRGB(97f, 51f, 47f, 100f)
			},
			{
				"Tea Rosier",
				pb_ColorUtil.CIELabFromRGB(96f, 76f, 76f, 100f)
			},
			{
				"Teal",
				pb_ColorUtil.CIELabFromRGB(0f, 50f, 50f, 100f)
			},
			{
				"Teal Blue",
				pb_ColorUtil.CIELabFromRGB(21f, 46f, 53f, 100f)
			},
			{
				"Teal Deer",
				pb_ColorUtil.CIELabFromRGB(60f, 90f, 70f, 100f)
			},
			{
				"Teal Green",
				pb_ColorUtil.CIELabFromRGB(0f, 51f, 50f, 100f)
			},
			{
				"Telemagenta",
				pb_ColorUtil.CIELabFromRGB(81f, 20f, 46f, 100f)
			},
			{
				"Tenné",
				pb_ColorUtil.CIELabFromRGB(80f, 34f, 0f, 100f)
			},
			{
				"Terra Cotta",
				pb_ColorUtil.CIELabFromRGB(89f, 45f, 36f, 100f)
			},
			{
				"Thulian Pink",
				pb_ColorUtil.CIELabFromRGB(87f, 44f, 63f, 100f)
			},
			{
				"Tickle Me Pink",
				pb_ColorUtil.CIELabFromRGB(99f, 54f, 67f, 100f)
			},
			{
				"Tiffany Blue",
				pb_ColorUtil.CIELabFromRGB(4f, 73f, 71f, 100f)
			},
			{
				"Tiger's Eye",
				pb_ColorUtil.CIELabFromRGB(88f, 55f, 24f, 100f)
			},
			{
				"Timberwolf",
				pb_ColorUtil.CIELabFromRGB(86f, 84f, 82f, 100f)
			},
			{
				"Titanium Yellow",
				pb_ColorUtil.CIELabFromRGB(93f, 90f, 0f, 100f)
			},
			{
				"Tomato",
				pb_ColorUtil.CIELabFromRGB(100f, 39f, 28f, 100f)
			},
			{
				"Toolbox",
				pb_ColorUtil.CIELabFromRGB(45f, 42f, 75f, 100f)
			},
			{
				"Topaz",
				pb_ColorUtil.CIELabFromRGB(100f, 78f, 49f, 100f)
			},
			{
				"Tractor Red",
				pb_ColorUtil.CIELabFromRGB(99f, 5f, 21f, 100f)
			},
			{
				"Trolley Grey",
				pb_ColorUtil.CIELabFromRGB(50f, 50f, 50f, 100f)
			},
			{
				"Tropical Rain Forest",
				pb_ColorUtil.CIELabFromRGB(0f, 46f, 37f, 100f)
			},
			{
				"True Blue",
				pb_ColorUtil.CIELabFromRGB(0f, 45f, 81f, 100f)
			},
			{
				"Tufts Blue",
				pb_ColorUtil.CIELabFromRGB(25f, 49f, 76f, 100f)
			},
			{
				"Tulip",
				pb_ColorUtil.CIELabFromRGB(100f, 53f, 55f, 100f)
			},
			{
				"Tumbleweed",
				pb_ColorUtil.CIELabFromRGB(87f, 67f, 53f, 100f)
			},
			{
				"Turkish Rose",
				pb_ColorUtil.CIELabFromRGB(71f, 45f, 51f, 100f)
			},
			{
				"Turquoise",
				pb_ColorUtil.CIELabFromRGB(25f, 88f, 82f, 100f)
			},
			{
				"Turquoise Blue",
				pb_ColorUtil.CIELabFromRGB(0f, 100f, 94f, 100f)
			},
			{
				"Turquoise Green",
				pb_ColorUtil.CIELabFromRGB(63f, 84f, 71f, 100f)
			},
			{
				"Tuscan",
				pb_ColorUtil.CIELabFromRGB(98f, 84f, 65f, 100f)
			},
			{
				"Tuscan Brown",
				pb_ColorUtil.CIELabFromRGB(44f, 31f, 22f, 100f)
			},
			{
				"Tuscan Red",
				pb_ColorUtil.CIELabFromRGB(49f, 28f, 28f, 100f)
			},
			{
				"Tuscan Tan",
				pb_ColorUtil.CIELabFromRGB(65f, 48f, 36f, 100f)
			},
			{
				"Tuscany",
				pb_ColorUtil.CIELabFromRGB(75f, 60f, 60f, 100f)
			},
			{
				"Twilight Lavender",
				pb_ColorUtil.CIELabFromRGB(54f, 29f, 42f, 100f)
			},
			{
				"Tyrian Purple",
				pb_ColorUtil.CIELabFromRGB(40f, 1f, 24f, 100f)
			},
			{
				"UA Blue",
				pb_ColorUtil.CIELabFromRGB(0f, 20f, 67f, 100f)
			},
			{
				"UA Red",
				pb_ColorUtil.CIELabFromRGB(85f, 0f, 30f, 100f)
			},
			{
				"Ube",
				pb_ColorUtil.CIELabFromRGB(53f, 47f, 76f, 100f)
			},
			{
				"UCLA Blue",
				pb_ColorUtil.CIELabFromRGB(33f, 41f, 58f, 100f)
			},
			{
				"UCLA Gold",
				pb_ColorUtil.CIELabFromRGB(100f, 70f, 0f, 100f)
			},
			{
				"UFO Green",
				pb_ColorUtil.CIELabFromRGB(24f, 82f, 44f, 100f)
			},
			{
				"Ultramarine",
				pb_ColorUtil.CIELabFromRGB(7f, 4f, 56f, 100f)
			},
			{
				"Ultramarine Blue",
				pb_ColorUtil.CIELabFromRGB(25f, 40f, 96f, 100f)
			},
			{
				"Ultra Pink",
				pb_ColorUtil.CIELabFromRGB(100f, 44f, 100f, 100f)
			},
			{
				"Ultra Red",
				pb_ColorUtil.CIELabFromRGB(99f, 42f, 52f, 100f)
			},
			{
				"Umber",
				pb_ColorUtil.CIELabFromRGB(39f, 32f, 28f, 100f)
			},
			{
				"Unbleached Silk",
				pb_ColorUtil.CIELabFromRGB(100f, 87f, 79f, 100f)
			},
			{
				"United Nations Blue",
				pb_ColorUtil.CIELabFromRGB(36f, 57f, 90f, 100f)
			},
			{
				"University Of California Gold",
				pb_ColorUtil.CIELabFromRGB(72f, 53f, 15f, 100f)
			},
			{
				"Unmellow Yellow",
				pb_ColorUtil.CIELabFromRGB(100f, 100f, 40f, 100f)
			},
			{
				"UP Forest Green",
				pb_ColorUtil.CIELabFromRGB(0f, 27f, 13f, 100f)
			},
			{
				"UP Maroon",
				pb_ColorUtil.CIELabFromRGB(48f, 7f, 7f, 100f)
			},
			{
				"Upsdell Red",
				pb_ColorUtil.CIELabFromRGB(68f, 13f, 16f, 100f)
			},
			{
				"Urobilin",
				pb_ColorUtil.CIELabFromRGB(88f, 68f, 13f, 100f)
			},
			{
				"USAFA Blue",
				pb_ColorUtil.CIELabFromRGB(0f, 31f, 60f, 100f)
			},
			{
				"USC Cardinal",
				pb_ColorUtil.CIELabFromRGB(60f, 0f, 0f, 100f)
			},
			{
				"USC Gold",
				pb_ColorUtil.CIELabFromRGB(100f, 80f, 0f, 100f)
			},
			{
				"University Of Tennessee Orange",
				pb_ColorUtil.CIELabFromRGB(97f, 50f, 0f, 100f)
			},
			{
				"Utah Crimson",
				pb_ColorUtil.CIELabFromRGB(83f, 0f, 25f, 100f)
			},
			{
				"Vanilla",
				pb_ColorUtil.CIELabFromRGB(95f, 90f, 67f, 100f)
			},
			{
				"Vanilla Ice",
				pb_ColorUtil.CIELabFromRGB(95f, 56f, 66f, 100f)
			},
			{
				"Vegas Gold",
				pb_ColorUtil.CIELabFromRGB(77f, 70f, 35f, 100f)
			},
			{
				"Venetian Red",
				pb_ColorUtil.CIELabFromRGB(78f, 3f, 8f, 100f)
			},
			{
				"Verdigris",
				pb_ColorUtil.CIELabFromRGB(26f, 70f, 68f, 100f)
			},
			{
				"Vermilion",
				pb_ColorUtil.CIELabFromRGB(89f, 26f, 20f, 100f)
			},
			{
				"Vermilion 2",
				pb_ColorUtil.CIELabFromRGB(85f, 22f, 12f, 100f)
			},
			{
				"Veronica",
				pb_ColorUtil.CIELabFromRGB(63f, 13f, 94f, 100f)
			},
			{
				"Very Light Azure",
				pb_ColorUtil.CIELabFromRGB(45f, 73f, 98f, 100f)
			},
			{
				"Very Light Blue",
				pb_ColorUtil.CIELabFromRGB(40f, 40f, 100f, 100f)
			},
			{
				"Very Light Malachite Green",
				pb_ColorUtil.CIELabFromRGB(39f, 91f, 53f, 100f)
			},
			{
				"Very Light Tangelo",
				pb_ColorUtil.CIELabFromRGB(100f, 69f, 47f, 100f)
			},
			{
				"Very Pale Orange",
				pb_ColorUtil.CIELabFromRGB(100f, 87f, 75f, 100f)
			},
			{
				"Very Pale Yellow",
				pb_ColorUtil.CIELabFromRGB(100f, 100f, 75f, 100f)
			},
			{
				"Violet",
				pb_ColorUtil.CIELabFromRGB(56f, 0f, 100f, 100f)
			},
			{
				"Violet (Color Wheel)",
				pb_ColorUtil.CIELabFromRGB(50f, 0f, 100f, 100f)
			},
			{
				"Violet (RYB)",
				pb_ColorUtil.CIELabFromRGB(53f, 0f, 69f, 100f)
			},
			{
				"Violet (Web)",
				pb_ColorUtil.CIELabFromRGB(93f, 51f, 93f, 100f)
			},
			{
				"Violet-Blue",
				pb_ColorUtil.CIELabFromRGB(20f, 29f, 70f, 100f)
			},
			{
				"Violet-Red",
				pb_ColorUtil.CIELabFromRGB(97f, 33f, 58f, 100f)
			},
			{
				"Viridian",
				pb_ColorUtil.CIELabFromRGB(25f, 51f, 43f, 100f)
			},
			{
				"Viridian Green",
				pb_ColorUtil.CIELabFromRGB(0f, 59f, 60f, 100f)
			},
			{
				"Vista Blue",
				pb_ColorUtil.CIELabFromRGB(49f, 62f, 85f, 100f)
			},
			{
				"Vivid Amber",
				pb_ColorUtil.CIELabFromRGB(80f, 60f, 0f, 100f)
			},
			{
				"Vivid Auburn",
				pb_ColorUtil.CIELabFromRGB(57f, 15f, 14f, 100f)
			},
			{
				"Vivid Burgundy",
				pb_ColorUtil.CIELabFromRGB(62f, 11f, 21f, 100f)
			},
			{
				"Vivid Cerise",
				pb_ColorUtil.CIELabFromRGB(85f, 11f, 51f, 100f)
			},
			{
				"Vivid Cerulean",
				pb_ColorUtil.CIELabFromRGB(0f, 67f, 93f, 100f)
			},
			{
				"Vivid Crimson",
				pb_ColorUtil.CIELabFromRGB(80f, 0f, 20f, 100f)
			},
			{
				"Vivid Gamboge",
				pb_ColorUtil.CIELabFromRGB(100f, 60f, 0f, 100f)
			},
			{
				"Vivid Lime Green",
				pb_ColorUtil.CIELabFromRGB(65f, 84f, 3f, 100f)
			},
			{
				"Vivid Malachite",
				pb_ColorUtil.CIELabFromRGB(0f, 80f, 20f, 100f)
			},
			{
				"Vivid Mulberry",
				pb_ColorUtil.CIELabFromRGB(72f, 5f, 89f, 100f)
			},
			{
				"Vivid Orange",
				pb_ColorUtil.CIELabFromRGB(100f, 37f, 0f, 100f)
			},
			{
				"Vivid Orange Peel",
				pb_ColorUtil.CIELabFromRGB(100f, 63f, 0f, 100f)
			},
			{
				"Vivid Orchid",
				pb_ColorUtil.CIELabFromRGB(80f, 0f, 100f, 100f)
			},
			{
				"Vivid Raspberry",
				pb_ColorUtil.CIELabFromRGB(100f, 0f, 42f, 100f)
			},
			{
				"Vivid Red",
				pb_ColorUtil.CIELabFromRGB(97f, 5f, 10f, 100f)
			},
			{
				"Vivid Red-Tangelo",
				pb_ColorUtil.CIELabFromRGB(87f, 38f, 14f, 100f)
			},
			{
				"Vivid Sky Blue",
				pb_ColorUtil.CIELabFromRGB(0f, 80f, 100f, 100f)
			},
			{
				"Vivid Tangelo",
				pb_ColorUtil.CIELabFromRGB(94f, 45f, 15f, 100f)
			},
			{
				"Vivid Tangerine",
				pb_ColorUtil.CIELabFromRGB(100f, 63f, 54f, 100f)
			},
			{
				"Vivid Vermilion",
				pb_ColorUtil.CIELabFromRGB(90f, 38f, 14f, 100f)
			},
			{
				"Vivid Violet",
				pb_ColorUtil.CIELabFromRGB(62f, 0f, 100f, 100f)
			},
			{
				"Vivid Yellow",
				pb_ColorUtil.CIELabFromRGB(100f, 89f, 1f, 100f)
			},
			{
				"Warm Black",
				pb_ColorUtil.CIELabFromRGB(0f, 26f, 26f, 100f)
			},
			{
				"Waterspout",
				pb_ColorUtil.CIELabFromRGB(64f, 96f, 98f, 100f)
			},
			{
				"Wenge",
				pb_ColorUtil.CIELabFromRGB(39f, 33f, 32f, 100f)
			},
			{
				"Wheat",
				pb_ColorUtil.CIELabFromRGB(96f, 87f, 70f, 100f)
			},
			{
				"White",
				pb_ColorUtil.CIELabFromRGB(100f, 100f, 100f, 100f)
			},
			{
				"White Smoke",
				pb_ColorUtil.CIELabFromRGB(96f, 96f, 96f, 100f)
			},
			{
				"Wild Blue Yonder",
				pb_ColorUtil.CIELabFromRGB(64f, 68f, 82f, 100f)
			},
			{
				"Wild Orchid",
				pb_ColorUtil.CIELabFromRGB(83f, 44f, 64f, 100f)
			},
			{
				"Wild Strawberry",
				pb_ColorUtil.CIELabFromRGB(100f, 26f, 64f, 100f)
			},
			{
				"Wild Watermelon",
				pb_ColorUtil.CIELabFromRGB(99f, 42f, 52f, 100f)
			},
			{
				"Willpower Orange",
				pb_ColorUtil.CIELabFromRGB(99f, 35f, 0f, 100f)
			},
			{
				"Windsor Tan",
				pb_ColorUtil.CIELabFromRGB(65f, 33f, 1f, 100f)
			},
			{
				"Wine",
				pb_ColorUtil.CIELabFromRGB(45f, 18f, 22f, 100f)
			},
			{
				"Wine Dregs",
				pb_ColorUtil.CIELabFromRGB(40f, 19f, 28f, 100f)
			},
			{
				"Wisteria",
				pb_ColorUtil.CIELabFromRGB(79f, 63f, 86f, 100f)
			},
			{
				"Wood Brown",
				pb_ColorUtil.CIELabFromRGB(76f, 60f, 42f, 100f)
			},
			{
				"Xanadu",
				pb_ColorUtil.CIELabFromRGB(45f, 53f, 47f, 100f)
			},
			{
				"Yale Blue",
				pb_ColorUtil.CIELabFromRGB(6f, 30f, 57f, 100f)
			},
			{
				"Yankees Blue",
				pb_ColorUtil.CIELabFromRGB(11f, 16f, 25f, 100f)
			},
			{
				"Yellow",
				pb_ColorUtil.CIELabFromRGB(100f, 100f, 0f, 100f)
			},
			{
				"Yellow (Crayola)",
				pb_ColorUtil.CIELabFromRGB(99f, 91f, 51f, 100f)
			},
			{
				"Yellow (Munsell)",
				pb_ColorUtil.CIELabFromRGB(94f, 80f, 0f, 100f)
			},
			{
				"Yellow (NCS)",
				pb_ColorUtil.CIELabFromRGB(100f, 83f, 0f, 100f)
			},
			{
				"Yellow (Pantone)",
				pb_ColorUtil.CIELabFromRGB(100f, 87f, 0f, 100f)
			},
			{
				"Yellow (Process)",
				pb_ColorUtil.CIELabFromRGB(100f, 94f, 0f, 100f)
			},
			{
				"Yellow (RYB)",
				pb_ColorUtil.CIELabFromRGB(100f, 100f, 20f, 100f)
			},
			{
				"Yellow-Green",
				pb_ColorUtil.CIELabFromRGB(60f, 80f, 20f, 100f)
			},
			{
				"Yellow Orange",
				pb_ColorUtil.CIELabFromRGB(100f, 68f, 26f, 100f)
			},
			{
				"Yellow Rose",
				pb_ColorUtil.CIELabFromRGB(100f, 94f, 0f, 100f)
			},
			{
				"Zaffre",
				pb_ColorUtil.CIELabFromRGB(0f, 8f, 66f, 100f)
			},
			{
				"Zinnwaldite Brown",
				pb_ColorUtil.CIELabFromRGB(17f, 9f, 3f, 100f)
			},
			{
				"Zomp",
				pb_ColorUtil.CIELabFromRGB(22f, 65f, 56f, 100f)
			}
		};
	}
}
