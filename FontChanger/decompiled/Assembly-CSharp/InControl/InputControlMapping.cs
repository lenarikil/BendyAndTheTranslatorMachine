using System;
using UnityEngine;

namespace InControl
{
	// Token: 0x02000300 RID: 768
	public class InputControlMapping
	{
		// Token: 0x0600211C RID: 8476 RVA: 0x000B7744 File Offset: 0x000B5944
		public float MapValue(float value)
		{
			if (this.Raw)
			{
				value *= this.Scale;
				value = (this.SourceRange.Excludes(value) ? 0f : value);
			}
			else
			{
				value = Mathf.Clamp(value * this.Scale, -1f, 1f);
				value = InputRange.Remap(value, this.SourceRange, this.TargetRange);
			}
			if (this.Invert)
			{
				value = -value;
			}
			return value;
		}

		// Token: 0x1700033F RID: 831
		// (get) Token: 0x0600211D RID: 8477 RVA: 0x000B77B7 File Offset: 0x000B59B7
		// (set) Token: 0x0600211E RID: 8478 RVA: 0x000B77DE File Offset: 0x000B59DE
		public string Handle
		{
			get
			{
				if (!string.IsNullOrEmpty(this.handle))
				{
					return this.handle;
				}
				return this.Target.ToString();
			}
			set
			{
				this.handle = value;
			}
		}

		// Token: 0x04001BF3 RID: 7155
		public InputControlSource Source;

		// Token: 0x04001BF4 RID: 7156
		public InputControlType Target;

		// Token: 0x04001BF5 RID: 7157
		public bool Invert;

		// Token: 0x04001BF6 RID: 7158
		public float Scale = 1f;

		// Token: 0x04001BF7 RID: 7159
		public bool Raw;

		// Token: 0x04001BF8 RID: 7160
		public bool Passive;

		// Token: 0x04001BF9 RID: 7161
		public bool IgnoreInitialZeroValue;

		// Token: 0x04001BFA RID: 7162
		public float Sensitivity = 1f;

		// Token: 0x04001BFB RID: 7163
		public float LowerDeadZone;

		// Token: 0x04001BFC RID: 7164
		public float UpperDeadZone = 1f;

		// Token: 0x04001BFD RID: 7165
		public InputRange SourceRange = InputRange.MinusOneToOne;

		// Token: 0x04001BFE RID: 7166
		public InputRange TargetRange = InputRange.MinusOneToOne;

		// Token: 0x04001BFF RID: 7167
		private string handle;
	}
}
