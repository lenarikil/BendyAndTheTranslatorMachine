using System;
using UnityEngine;

namespace TMPro
{
	// Token: 0x020002A1 RID: 673
	internal static class SetPropertyUtility
	{
		// Token: 0x06001CFB RID: 7419 RVA: 0x000A27A4 File Offset: 0x000A09A4
		public static bool SetColor(ref Color currentValue, Color newValue)
		{
			if (currentValue.r == newValue.r && currentValue.g == newValue.g && currentValue.b == newValue.b && currentValue.a == newValue.a)
			{
				return false;
			}
			currentValue = newValue;
			return true;
		}

		// Token: 0x06001CFC RID: 7420 RVA: 0x000A27F3 File Offset: 0x000A09F3
		public static bool SetEquatableStruct<T>(ref T currentValue, T newValue) where T : IEquatable<T>
		{
			if (currentValue.Equals(newValue))
			{
				return false;
			}
			currentValue = newValue;
			return true;
		}

		// Token: 0x06001CFD RID: 7421 RVA: 0x000A280E File Offset: 0x000A0A0E
		public static bool SetStruct<T>(ref T currentValue, T newValue) where T : struct
		{
			if (currentValue.Equals(newValue))
			{
				return false;
			}
			currentValue = newValue;
			return true;
		}

		// Token: 0x06001CFE RID: 7422 RVA: 0x000A2830 File Offset: 0x000A0A30
		public static bool SetClass<T>(ref T currentValue, T newValue) where T : class
		{
			if ((currentValue == null && newValue == null) || (currentValue != null && currentValue.Equals(newValue)))
			{
				return false;
			}
			currentValue = newValue;
			return true;
		}
	}
}
