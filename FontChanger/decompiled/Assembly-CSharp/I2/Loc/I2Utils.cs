using System;
using System.Linq;
using System.Text.RegularExpressions;
using UnityEngine;
using UnityEngine.Networking;
using UnityEngine.SceneManagement;

namespace I2.Loc
{
	// Token: 0x020004BE RID: 1214
	public static class I2Utils
	{
		// Token: 0x060027E0 RID: 10208 RVA: 0x000FB3D8 File Offset: 0x000F95D8
		public static string ReverseText(string source)
		{
			int length = source.Length;
			char[] array = new char[length];
			for (int i = 0; i < length; i++)
			{
				array[length - 1 - i] = source[i];
			}
			return new string(array);
		}

		// Token: 0x060027E1 RID: 10209 RVA: 0x000FB414 File Offset: 0x000F9614
		public static string RemoveNonASCII(string text, bool allowCategory = false)
		{
			if (string.IsNullOrEmpty(text))
			{
				return text;
			}
			return new string(text.ToCharArray().Select<char, char>(delegate(char c)
			{
				if (!char.IsControl(c) && (c != '\\' || allowCategory))
				{
					return c;
				}
				return ' ';
			}).ToArray<char>());
		}

		// Token: 0x060027E2 RID: 10210 RVA: 0x000FB45C File Offset: 0x000F965C
		public static string SplitLine(string line, int maxCharacters)
		{
			if (maxCharacters <= 0 || line.Length < maxCharacters)
			{
				return line;
			}
			char[] array = line.ToCharArray();
			bool flag = true;
			bool flag2 = false;
			int i = 0;
			int num = 0;
			while (i < array.Length)
			{
				if (flag)
				{
					num++;
					if (array[i] == '\n')
					{
						num = 0;
					}
					if (num >= maxCharacters && char.IsWhiteSpace(array[i]))
					{
						array[i] = '\n';
						flag = false;
						flag2 = false;
					}
				}
				else if (!char.IsWhiteSpace(array[i]))
				{
					flag = true;
					num = 0;
				}
				else if (array[i] != '\n')
				{
					array[i] = '\0';
				}
				else
				{
					if (!flag2)
					{
						array[i] = '\0';
					}
					flag2 = true;
				}
				i++;
			}
			return new string(array.Where<char>((char c) => c > '\0').ToArray<char>());
		}

		// Token: 0x060027E3 RID: 10211 RVA: 0x000FB518 File Offset: 0x000F9718
		public static bool FindNextTag(string line, int iStart, out int tagStart, out int tagEnd)
		{
			tagStart = -1;
			tagEnd = -1;
			int length = line.Length;
			tagStart = iStart;
			while (tagStart < length && line[tagStart] != '[' && line[tagStart] != '(' && line[tagStart] != '{')
			{
				tagStart++;
			}
			if (tagStart == length)
			{
				return false;
			}
			bool flag = false;
			for (tagEnd = tagStart + 1; tagEnd < length; tagEnd++)
			{
				char c = line[tagEnd];
				if (c == ']' || c == ')' || c == '}')
				{
					return !flag || I2Utils.FindNextTag(line, tagEnd + 1, out tagStart, out tagEnd);
				}
				if (c > 'ÿ')
				{
					flag = true;
				}
			}
			return false;
		}

		// Token: 0x060027E4 RID: 10212 RVA: 0x000FB5B7 File Offset: 0x000F97B7
		public static bool IsPlaying()
		{
			return Application.isPlaying;
		}

		// Token: 0x060027E5 RID: 10213 RVA: 0x000FB5C4 File Offset: 0x000F97C4
		public static string GetPath(this Transform tr)
		{
			Transform parent = tr.parent;
			if (tr == null)
			{
				return tr.name;
			}
			return parent.GetPath() + "/" + tr.name;
		}

		// Token: 0x060027E6 RID: 10214 RVA: 0x000FB5FE File Offset: 0x000F97FE
		public static Transform FindObject(string objectPath)
		{
			return I2Utils.FindObject(SceneManager.GetActiveScene(), objectPath);
		}

		// Token: 0x060027E7 RID: 10215 RVA: 0x000FB60C File Offset: 0x000F980C
		public static Transform FindObject(Scene scene, string objectPath)
		{
			GameObject[] rootGameObjects = scene.GetRootGameObjects();
			for (int i = 0; i < rootGameObjects.Length; i++)
			{
				Transform transform = rootGameObjects[i].transform;
				if (transform.name == objectPath)
				{
					return transform;
				}
				if (objectPath.StartsWith(transform.name + "/"))
				{
					return I2Utils.FindObject(transform, objectPath.Substring(transform.name.Length + 1));
				}
			}
			return null;
		}

		// Token: 0x060027E8 RID: 10216 RVA: 0x000FB67C File Offset: 0x000F987C
		public static Transform FindObject(Transform root, string objectPath)
		{
			for (int i = 0; i < root.childCount; i++)
			{
				Transform child = root.GetChild(i);
				if (child.name == objectPath)
				{
					return child;
				}
				if (objectPath.StartsWith(child.name + "/"))
				{
					return I2Utils.FindObject(child, objectPath.Substring(child.name.Length + 1));
				}
			}
			return null;
		}

		// Token: 0x060027E9 RID: 10217 RVA: 0x000FB6E8 File Offset: 0x000F98E8
		public static H FindInParents<H>(Transform tr) where H : Component
		{
			if (!tr)
			{
				return default(H);
			}
			H h = tr.GetComponent<H>();
			while (!h && tr)
			{
				h = tr.GetComponent<H>();
				tr = tr.parent;
			}
			return h;
		}

		// Token: 0x060027EA RID: 10218 RVA: 0x000FB738 File Offset: 0x000F9938
		public static string GetCaptureMatch(Match match)
		{
			for (int i = match.Groups.Count - 1; i >= 0; i--)
			{
				if (match.Groups[i].Success)
				{
					return match.Groups[i].ToString();
				}
			}
			return match.ToString();
		}

		// Token: 0x060027EB RID: 10219 RVA: 0x000FB788 File Offset: 0x000F9988
		public static void SendWebRequest(UnityWebRequest www)
		{
			www.SendWebRequest();
		}
	}
}
