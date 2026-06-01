using System;

namespace UnityEngine.Rendering.PostProcessing
{
	// Token: 0x0200006C RID: 108
	public abstract class ParameterOverride
	{
		// Token: 0x060001BE RID: 446
		internal abstract void Interp(ParameterOverride from, ParameterOverride to, float t);

		// Token: 0x060001BF RID: 447
		public abstract int GetHash();

		// Token: 0x060001C0 RID: 448 RVA: 0x0000E657 File Offset: 0x0000C857
		public T GetValue<T>()
		{
			return ((ParameterOverride<T>)this).value;
		}

		// Token: 0x060001C1 RID: 449 RVA: 0x0000E664 File Offset: 0x0000C864
		protected internal virtual void OnEnable()
		{
		}

		// Token: 0x060001C2 RID: 450 RVA: 0x0000E666 File Offset: 0x0000C866
		protected internal virtual void OnDisable()
		{
		}

		// Token: 0x060001C3 RID: 451
		internal abstract void SetValue(ParameterOverride parameter);

		// Token: 0x04000177 RID: 375
		public bool overrideState;
	}
}
