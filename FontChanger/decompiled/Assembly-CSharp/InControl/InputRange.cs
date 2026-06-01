using System;
using UnityEngine;

namespace InControl
{
	// Token: 0x02000304 RID: 772
	public struct InputRange
	{
		// Token: 0x0600212A RID: 8490 RVA: 0x000B78F3 File Offset: 0x000B5AF3
		private InputRange(float value0, float value1, InputRangeType type)
		{
			this.Value0 = value0;
			this.Value1 = value1;
			this.Type = type;
		}

		// Token: 0x0600212B RID: 8491 RVA: 0x000B790A File Offset: 0x000B5B0A
		public InputRange(InputRangeType type)
		{
			this.Value0 = InputRange.TypeToRange[(int)type].Value0;
			this.Value1 = InputRange.TypeToRange[(int)type].Value1;
			this.Type = type;
		}

		// Token: 0x0600212C RID: 8492 RVA: 0x000B793F File Offset: 0x000B5B3F
		public bool Includes(float value)
		{
			return !this.Excludes(value);
		}

		// Token: 0x0600212D RID: 8493 RVA: 0x000B794B File Offset: 0x000B5B4B
		public bool Excludes(float value)
		{
			return this.Type == InputRangeType.None || value < Mathf.Min(this.Value0, this.Value1) || value > Mathf.Max(this.Value0, this.Value1);
		}

		// Token: 0x0600212E RID: 8494 RVA: 0x000B7984 File Offset: 0x000B5B84
		public static float Remap(float value, InputRange sourceRange, InputRange targetRange)
		{
			if (sourceRange.Excludes(value))
			{
				return 0f;
			}
			float num = Mathf.InverseLerp(sourceRange.Value0, sourceRange.Value1, value);
			return Mathf.Lerp(targetRange.Value0, targetRange.Value1, num);
		}

		// Token: 0x0600212F RID: 8495 RVA: 0x000B79C8 File Offset: 0x000B5BC8
		internal static float Remap(float value, InputRangeType sourceRangeType, InputRangeType targetRangeType)
		{
			InputRange inputRange = InputRange.TypeToRange[(int)sourceRangeType];
			InputRange inputRange2 = InputRange.TypeToRange[(int)targetRangeType];
			return InputRange.Remap(value, inputRange, inputRange2);
		}

		// Token: 0x04001C7D RID: 7293
		public static readonly InputRange None = new InputRange(0f, 0f, InputRangeType.None);

		// Token: 0x04001C7E RID: 7294
		public static readonly InputRange MinusOneToOne = new InputRange(-1f, 1f, InputRangeType.MinusOneToOne);

		// Token: 0x04001C7F RID: 7295
		public static readonly InputRange OneToMinusOne = new InputRange(1f, -1f, InputRangeType.OneToMinusOne);

		// Token: 0x04001C80 RID: 7296
		public static readonly InputRange ZeroToOne = new InputRange(0f, 1f, InputRangeType.ZeroToOne);

		// Token: 0x04001C81 RID: 7297
		public static readonly InputRange ZeroToMinusOne = new InputRange(0f, -1f, InputRangeType.ZeroToMinusOne);

		// Token: 0x04001C82 RID: 7298
		public static readonly InputRange OneToZero = new InputRange(1f, 0f, InputRangeType.OneToZero);

		// Token: 0x04001C83 RID: 7299
		public static readonly InputRange MinusOneToZero = new InputRange(-1f, 0f, InputRangeType.MinusOneToZero);

		// Token: 0x04001C84 RID: 7300
		public static readonly InputRange ZeroToNegativeInfinity = new InputRange(0f, float.NegativeInfinity, InputRangeType.ZeroToNegativeInfinity);

		// Token: 0x04001C85 RID: 7301
		public static readonly InputRange ZeroToPositiveInfinity = new InputRange(0f, float.PositiveInfinity, InputRangeType.ZeroToPositiveInfinity);

		// Token: 0x04001C86 RID: 7302
		public static readonly InputRange Everything = new InputRange(float.NegativeInfinity, float.PositiveInfinity, InputRangeType.Everything);

		// Token: 0x04001C87 RID: 7303
		private static readonly InputRange[] TypeToRange = new InputRange[]
		{
			InputRange.None,
			InputRange.MinusOneToOne,
			InputRange.OneToMinusOne,
			InputRange.ZeroToOne,
			InputRange.ZeroToMinusOne,
			InputRange.OneToZero,
			InputRange.MinusOneToZero,
			InputRange.ZeroToNegativeInfinity,
			InputRange.ZeroToPositiveInfinity,
			InputRange.Everything
		};

		// Token: 0x04001C88 RID: 7304
		public readonly float Value0;

		// Token: 0x04001C89 RID: 7305
		public readonly float Value1;

		// Token: 0x04001C8A RID: 7306
		public readonly InputRangeType Type;
	}
}
