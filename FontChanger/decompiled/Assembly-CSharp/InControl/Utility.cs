using System;
using System.IO;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace InControl
{
	// Token: 0x020003D0 RID: 976
	public static class Utility
	{
		// Token: 0x060024D7 RID: 9431 RVA: 0x000DBD00 File Offset: 0x000D9F00
		public static void DrawCircleGizmo(Vector2 center, float radius)
		{
			Vector2 vector = Utility.circleVertexList[0] * radius + center;
			int num = Utility.circleVertexList.Length;
			for (int i = 1; i < num; i++)
			{
				Gizmos.DrawLine(vector, vector = Utility.circleVertexList[i] * radius + center);
			}
		}

		// Token: 0x060024D8 RID: 9432 RVA: 0x000DBD62 File Offset: 0x000D9F62
		public static void DrawCircleGizmo(Vector2 center, float radius, Color color)
		{
			Gizmos.color = color;
			Utility.DrawCircleGizmo(center, radius);
		}

		// Token: 0x060024D9 RID: 9433 RVA: 0x000DBD74 File Offset: 0x000D9F74
		public static void DrawOvalGizmo(Vector2 center, Vector2 size)
		{
			Vector2 vector = size / 2f;
			Vector2 vector2 = Vector2.Scale(Utility.circleVertexList[0], vector) + center;
			int num = Utility.circleVertexList.Length;
			for (int i = 1; i < num; i++)
			{
				Gizmos.DrawLine(vector2, vector2 = Vector2.Scale(Utility.circleVertexList[i], vector) + center);
			}
		}

		// Token: 0x060024DA RID: 9434 RVA: 0x000DBDE2 File Offset: 0x000D9FE2
		public static void DrawOvalGizmo(Vector2 center, Vector2 size, Color color)
		{
			Gizmos.color = color;
			Utility.DrawOvalGizmo(center, size);
		}

		// Token: 0x060024DB RID: 9435 RVA: 0x000DBDF4 File Offset: 0x000D9FF4
		public static void DrawRectGizmo(Rect rect)
		{
			Vector3 vector = new Vector3(rect.xMin, rect.yMin);
			Vector3 vector2 = new Vector3(rect.xMax, rect.yMin);
			Vector3 vector3 = new Vector3(rect.xMax, rect.yMax);
			Vector3 vector4 = new Vector3(rect.xMin, rect.yMax);
			Gizmos.DrawLine(vector, vector2);
			Gizmos.DrawLine(vector2, vector3);
			Gizmos.DrawLine(vector3, vector4);
			Gizmos.DrawLine(vector4, vector);
		}

		// Token: 0x060024DC RID: 9436 RVA: 0x000DBE71 File Offset: 0x000DA071
		public static void DrawRectGizmo(Rect rect, Color color)
		{
			Gizmos.color = color;
			Utility.DrawRectGizmo(rect);
		}

		// Token: 0x060024DD RID: 9437 RVA: 0x000DBE80 File Offset: 0x000DA080
		public static void DrawRectGizmo(Vector2 center, Vector2 size)
		{
			float num = size.x / 2f;
			float num2 = size.y / 2f;
			Vector3 vector = new Vector3(center.x - num, center.y - num2);
			Vector3 vector2 = new Vector3(center.x + num, center.y - num2);
			Vector3 vector3 = new Vector3(center.x + num, center.y + num2);
			Vector3 vector4 = new Vector3(center.x - num, center.y + num2);
			Gizmos.DrawLine(vector, vector2);
			Gizmos.DrawLine(vector2, vector3);
			Gizmos.DrawLine(vector3, vector4);
			Gizmos.DrawLine(vector4, vector);
		}

		// Token: 0x060024DE RID: 9438 RVA: 0x000DBF23 File Offset: 0x000DA123
		public static void DrawRectGizmo(Vector2 center, Vector2 size, Color color)
		{
			Gizmos.color = color;
			Utility.DrawRectGizmo(center, size);
		}

		// Token: 0x060024DF RID: 9439 RVA: 0x000DBF32 File Offset: 0x000DA132
		public static bool GameObjectIsCulledOnCurrentCamera(GameObject gameObject)
		{
			return (Camera.current.cullingMask & (1 << gameObject.layer)) == 0;
		}

		// Token: 0x060024E0 RID: 9440 RVA: 0x000DBF50 File Offset: 0x000DA150
		public static Color MoveColorTowards(Color color0, Color color1, float maxDelta)
		{
			float num = Mathf.MoveTowards(color0.r, color1.r, maxDelta);
			float num2 = Mathf.MoveTowards(color0.g, color1.g, maxDelta);
			float num3 = Mathf.MoveTowards(color0.b, color1.b, maxDelta);
			float num4 = Mathf.MoveTowards(color0.a, color1.a, maxDelta);
			return new Color(num, num2, num3, num4);
		}

		// Token: 0x060024E1 RID: 9441 RVA: 0x000DBFB0 File Offset: 0x000DA1B0
		public static float ApplyDeadZone(float value, float lowerDeadZone, float upperDeadZone)
		{
			float num = upperDeadZone - lowerDeadZone;
			if (value < 0f)
			{
				if (value > -lowerDeadZone)
				{
					return 0f;
				}
				if (value < -upperDeadZone)
				{
					return -1f;
				}
				return (value + lowerDeadZone) / num;
			}
			else
			{
				if (value < lowerDeadZone)
				{
					return 0f;
				}
				if (value > upperDeadZone)
				{
					return 1f;
				}
				return (value - lowerDeadZone) / num;
			}
		}

		// Token: 0x060024E2 RID: 9442 RVA: 0x000DC000 File Offset: 0x000DA200
		public static float ApplySmoothing(float thisValue, float lastValue, float deltaTime, float sensitivity)
		{
			if (Utility.Approximately(sensitivity, 1f))
			{
				return thisValue;
			}
			float num = deltaTime * sensitivity * 100f;
			if (Utility.IsNotZero(thisValue) && Mathf.Sign(lastValue) != Mathf.Sign(thisValue))
			{
				lastValue = 0f;
			}
			return Mathf.MoveTowards(lastValue, thisValue, num);
		}

		// Token: 0x060024E3 RID: 9443 RVA: 0x000DC04B File Offset: 0x000DA24B
		public static float ApplySnapping(float value, float threshold)
		{
			if (value < -threshold)
			{
				return -1f;
			}
			if (value > threshold)
			{
				return 1f;
			}
			return 0f;
		}

		// Token: 0x060024E4 RID: 9444 RVA: 0x000DC067 File Offset: 0x000DA267
		internal static bool TargetIsButton(InputControlType target)
		{
			return (target >= InputControlType.Action1 && target <= InputControlType.Action12) || (target >= InputControlType.Button0 && target <= InputControlType.Button19);
		}

		// Token: 0x060024E5 RID: 9445 RVA: 0x000DC08A File Offset: 0x000DA28A
		internal static bool TargetIsStandard(InputControlType target)
		{
			return (target >= InputControlType.LeftStickUp && target <= InputControlType.Action12) || (target >= InputControlType.Command && target <= InputControlType.DPadY);
		}

		// Token: 0x060024E6 RID: 9446 RVA: 0x000DC0AC File Offset: 0x000DA2AC
		internal static bool TargetIsAlias(InputControlType target)
		{
			return target >= InputControlType.Command && target <= InputControlType.DPadY;
		}

		// Token: 0x060024E7 RID: 9447 RVA: 0x000DC0C4 File Offset: 0x000DA2C4
		public static string ReadFromFile(string path)
		{
			StreamReader streamReader = new StreamReader(path);
			string text = streamReader.ReadToEnd();
			streamReader.Close();
			return text;
		}

		// Token: 0x060024E8 RID: 9448 RVA: 0x000DC0E4 File Offset: 0x000DA2E4
		public static void WriteToFile(string path, string data)
		{
			StreamWriter streamWriter = new StreamWriter(path);
			streamWriter.Write(data);
			streamWriter.Flush();
			streamWriter.Close();
		}

		// Token: 0x060024E9 RID: 9449 RVA: 0x000DC0FE File Offset: 0x000DA2FE
		public static float Abs(float value)
		{
			if (value >= 0f)
			{
				return value;
			}
			return -value;
		}

		// Token: 0x060024EA RID: 9450 RVA: 0x000DC10C File Offset: 0x000DA30C
		public static bool Approximately(float v1, float v2)
		{
			float num = v1 - v2;
			return num >= -1E-07f && num <= 1E-07f;
		}

		// Token: 0x060024EB RID: 9451 RVA: 0x000DC132 File Offset: 0x000DA332
		public static bool Approximately(Vector2 v1, Vector2 v2)
		{
			return Utility.Approximately(v1.x, v2.x) && Utility.Approximately(v1.y, v2.y);
		}

		// Token: 0x060024EC RID: 9452 RVA: 0x000DC15A File Offset: 0x000DA35A
		public static bool IsNotZero(float value)
		{
			return value < -1E-07f || value > 1E-07f;
		}

		// Token: 0x060024ED RID: 9453 RVA: 0x000DC16E File Offset: 0x000DA36E
		public static bool IsZero(float value)
		{
			return value >= -1E-07f && value <= 1E-07f;
		}

		// Token: 0x060024EE RID: 9454 RVA: 0x000DC185 File Offset: 0x000DA385
		public static bool AbsoluteIsOverThreshold(float value, float threshold)
		{
			return value < -threshold || value > threshold;
		}

		// Token: 0x060024EF RID: 9455 RVA: 0x000DC192 File Offset: 0x000DA392
		public static float NormalizeAngle(float angle)
		{
			while (angle < 0f)
			{
				angle += 360f;
			}
			while (angle > 360f)
			{
				angle -= 360f;
			}
			return angle;
		}

		// Token: 0x060024F0 RID: 9456 RVA: 0x000DC1BB File Offset: 0x000DA3BB
		public static float VectorToAngle(Vector2 vector)
		{
			if (Utility.IsZero(vector.x) && Utility.IsZero(vector.y))
			{
				return 0f;
			}
			return Utility.NormalizeAngle(Mathf.Atan2(vector.x, vector.y) * 57.29578f);
		}

		// Token: 0x060024F1 RID: 9457 RVA: 0x000DC1F9 File Offset: 0x000DA3F9
		public static float Min(float v0, float v1)
		{
			if (v0 < v1)
			{
				return v0;
			}
			return v1;
		}

		// Token: 0x060024F2 RID: 9458 RVA: 0x000DC202 File Offset: 0x000DA402
		public static float Max(float v0, float v1)
		{
			if (v0 > v1)
			{
				return v0;
			}
			return v1;
		}

		// Token: 0x060024F3 RID: 9459 RVA: 0x000DC20C File Offset: 0x000DA40C
		public static float Min(float v0, float v1, float v2, float v3)
		{
			float num = ((v0 >= v1) ? v1 : v0);
			float num2 = ((v2 >= v3) ? v3 : v2);
			if (num < num2)
			{
				return num;
			}
			return num2;
		}

		// Token: 0x060024F4 RID: 9460 RVA: 0x000DC234 File Offset: 0x000DA434
		public static float Max(float v0, float v1, float v2, float v3)
		{
			float num = ((v0 <= v1) ? v1 : v0);
			float num2 = ((v2 <= v3) ? v3 : v2);
			if (num > num2)
			{
				return num;
			}
			return num2;
		}

		// Token: 0x060024F5 RID: 9461 RVA: 0x000DC25C File Offset: 0x000DA45C
		internal static float ValueFromSides(float negativeSide, float positiveSide)
		{
			float num = Utility.Abs(negativeSide);
			float num2 = Utility.Abs(positiveSide);
			if (Utility.Approximately(num, num2))
			{
				return 0f;
			}
			if (num <= num2)
			{
				return num2;
			}
			return -num;
		}

		// Token: 0x060024F6 RID: 9462 RVA: 0x000DC28E File Offset: 0x000DA48E
		internal static float ValueFromSides(float negativeSide, float positiveSide, bool invertSides)
		{
			if (invertSides)
			{
				return Utility.ValueFromSides(positiveSide, negativeSide);
			}
			return Utility.ValueFromSides(negativeSide, positiveSide);
		}

		// Token: 0x060024F7 RID: 9463 RVA: 0x000DC2A2 File Offset: 0x000DA4A2
		public static void ArrayResize<T>(ref T[] array, int capacity)
		{
			if (array == null || capacity > array.Length)
			{
				Array.Resize<T>(ref array, Utility.NextPowerOfTwo(capacity));
			}
		}

		// Token: 0x060024F8 RID: 9464 RVA: 0x000DC2BB File Offset: 0x000DA4BB
		public static void ArrayExpand<T>(ref T[] array, int capacity)
		{
			if (array == null || capacity > array.Length)
			{
				array = new T[Utility.NextPowerOfTwo(capacity)];
			}
		}

		// Token: 0x060024F9 RID: 9465 RVA: 0x000DC2D5 File Offset: 0x000DA4D5
		public static int NextPowerOfTwo(int value)
		{
			if (value > 0)
			{
				value--;
				value |= value >> 1;
				value |= value >> 2;
				value |= value >> 4;
				value |= value >> 8;
				value |= value >> 16;
				value++;
				return value;
			}
			return 0;
		}

		// Token: 0x1700041F RID: 1055
		// (get) Token: 0x060024FA RID: 9466 RVA: 0x000DC30C File Offset: 0x000DA50C
		internal static bool Is32Bit
		{
			get
			{
				return IntPtr.Size == 4;
			}
		}

		// Token: 0x17000420 RID: 1056
		// (get) Token: 0x060024FB RID: 9467 RVA: 0x000DC316 File Offset: 0x000DA516
		internal static bool Is64Bit
		{
			get
			{
				return IntPtr.Size == 8;
			}
		}

		// Token: 0x060024FC RID: 9468 RVA: 0x000DC320 File Offset: 0x000DA520
		private static string GetHumanUnderstandableWindowsVersion()
		{
			Version version = Environment.OSVersion.Version;
			if (version.Major == 6)
			{
				switch (version.Minor)
				{
				case 1:
					return "7";
				case 2:
					return "8";
				case 3:
					return "8.1";
				default:
					return "Vista";
				}
			}
			else
			{
				if (version.Major != 5)
				{
					return version.Major.ToString();
				}
				int minor = version.Minor;
				if (minor - 1 <= 1)
				{
					return "XP";
				}
				return "2000";
			}
		}

		// Token: 0x060024FD RID: 9469 RVA: 0x000DC3A8 File Offset: 0x000DA5A8
		public static string GetWindowsVersion()
		{
			string humanUnderstandableWindowsVersion = Utility.GetHumanUnderstandableWindowsVersion();
			string text = (Utility.Is32Bit ? "32Bit" : "64Bit");
			return string.Concat(new string[]
			{
				"Windows ",
				humanUnderstandableWindowsVersion,
				" ",
				text,
				" Build ",
				Utility.GetSystemBuildNumber().ToString()
			});
		}

		// Token: 0x060024FE RID: 9470 RVA: 0x000DC40A File Offset: 0x000DA60A
		public static int GetSystemBuildNumber()
		{
			return Environment.OSVersion.Version.Build;
		}

		// Token: 0x060024FF RID: 9471 RVA: 0x000DC41B File Offset: 0x000DA61B
		internal static void LoadScene(string sceneName)
		{
			SceneManager.LoadScene(sceneName);
		}

		// Token: 0x06002500 RID: 9472 RVA: 0x000DC423 File Offset: 0x000DA623
		internal static string PluginFileExtension()
		{
			return ".dll";
		}

		// Token: 0x04001E9C RID: 7836
		public const float Epsilon = 1E-07f;

		// Token: 0x04001E9D RID: 7837
		private static Vector2[] circleVertexList = new Vector2[]
		{
			new Vector2(0f, 1f),
			new Vector2(0.2588f, 0.9659f),
			new Vector2(0.5f, 0.866f),
			new Vector2(0.7071f, 0.7071f),
			new Vector2(0.866f, 0.5f),
			new Vector2(0.9659f, 0.2588f),
			new Vector2(1f, 0f),
			new Vector2(0.9659f, -0.2588f),
			new Vector2(0.866f, -0.5f),
			new Vector2(0.7071f, -0.7071f),
			new Vector2(0.5f, -0.866f),
			new Vector2(0.2588f, -0.9659f),
			new Vector2(0f, -1f),
			new Vector2(-0.2588f, -0.9659f),
			new Vector2(-0.5f, -0.866f),
			new Vector2(-0.7071f, -0.7071f),
			new Vector2(-0.866f, -0.5f),
			new Vector2(-0.9659f, -0.2588f),
			new Vector2(-1f, -0f),
			new Vector2(-0.9659f, 0.2588f),
			new Vector2(-0.866f, 0.5f),
			new Vector2(-0.7071f, 0.7071f),
			new Vector2(-0.5f, 0.866f),
			new Vector2(-0.2588f, 0.9659f),
			new Vector2(0f, 1f)
		};
	}
}
