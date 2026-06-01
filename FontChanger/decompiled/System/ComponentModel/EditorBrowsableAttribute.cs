using System;

namespace System.ComponentModel
{
	// Token: 0x0200035F RID: 863
	[AttributeUsage(AttributeTargets.Class | AttributeTargets.Struct | AttributeTargets.Enum | AttributeTargets.Constructor | AttributeTargets.Method | AttributeTargets.Property | AttributeTargets.Field | AttributeTargets.Event | AttributeTargets.Interface | AttributeTargets.Delegate)]
	public sealed class EditorBrowsableAttribute : Attribute
	{
		// Token: 0x06001CA8 RID: 7336 RVA: 0x0006797A File Offset: 0x00065B7A
		public EditorBrowsableAttribute(EditorBrowsableState state)
		{
			this.browsableState = state;
		}

		// Token: 0x06001CA9 RID: 7337 RVA: 0x00067989 File Offset: 0x00065B89
		public EditorBrowsableAttribute()
			: this(EditorBrowsableState.Always)
		{
		}

		// Token: 0x170005C7 RID: 1479
		// (get) Token: 0x06001CAA RID: 7338 RVA: 0x00067992 File Offset: 0x00065B92
		public EditorBrowsableState State
		{
			get
			{
				return this.browsableState;
			}
		}

		// Token: 0x06001CAB RID: 7339 RVA: 0x0006799C File Offset: 0x00065B9C
		public override bool Equals(object obj)
		{
			if (obj == this)
			{
				return true;
			}
			EditorBrowsableAttribute editorBrowsableAttribute = obj as EditorBrowsableAttribute;
			return editorBrowsableAttribute != null && editorBrowsableAttribute.browsableState == this.browsableState;
		}

		// Token: 0x06001CAC RID: 7340 RVA: 0x000678FA File Offset: 0x00065AFA
		public override int GetHashCode()
		{
			return base.GetHashCode();
		}

		// Token: 0x04000E8C RID: 3724
		private EditorBrowsableState browsableState;
	}
}
