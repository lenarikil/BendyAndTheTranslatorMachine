using System;

namespace UnityEngine.Rendering.PostProcessing
{
	// Token: 0x0200006D RID: 109
	[Serializable]
	public class ParameterOverride<T> : ParameterOverride
	{
		// Token: 0x060001C5 RID: 453 RVA: 0x0000E670 File Offset: 0x0000C870
		public ParameterOverride()
			: this(default(T), false)
		{
		}

		// Token: 0x060001C6 RID: 454 RVA: 0x0000E68D File Offset: 0x0000C88D
		public ParameterOverride(T value)
			: this(value, false)
		{
		}

		// Token: 0x060001C7 RID: 455 RVA: 0x0000E697 File Offset: 0x0000C897
		public ParameterOverride(T value, bool overrideState)
		{
			this.value = value;
			this.overrideState = overrideState;
		}

		// Token: 0x060001C8 RID: 456 RVA: 0x0000E6AD File Offset: 0x0000C8AD
		internal override void Interp(ParameterOverride from, ParameterOverride to, float t)
		{
			this.Interp(from.GetValue<T>(), to.GetValue<T>(), t);
		}

		// Token: 0x060001C9 RID: 457 RVA: 0x0000E6C2 File Offset: 0x0000C8C2
		public virtual void Interp(T from, T to, float t)
		{
			this.value = ((t > 0f) ? to : from);
		}

		// Token: 0x060001CA RID: 458 RVA: 0x0000E6D6 File Offset: 0x0000C8D6
		public void Override(T x)
		{
			this.overrideState = true;
			this.value = x;
		}

		// Token: 0x060001CB RID: 459 RVA: 0x0000E6E6 File Offset: 0x0000C8E6
		internal override void SetValue(ParameterOverride parameter)
		{
			this.value = parameter.GetValue<T>();
		}

		// Token: 0x060001CC RID: 460 RVA: 0x0000E6F4 File Offset: 0x0000C8F4
		public override int GetHash()
		{
			return (17 * 23 + this.overrideState.GetHashCode()) * 23 + this.value.GetHashCode();
		}

		// Token: 0x060001CD RID: 461 RVA: 0x0000E71C File Offset: 0x0000C91C
		public static implicit operator T(ParameterOverride<T> prop)
		{
			return prop.value;
		}

		// Token: 0x04000178 RID: 376
		public T value;
	}
}
