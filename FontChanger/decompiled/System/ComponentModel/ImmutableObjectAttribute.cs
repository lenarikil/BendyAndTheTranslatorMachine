using System;

namespace System.ComponentModel
{
	// Token: 0x02000372 RID: 882
	[AttributeUsage(AttributeTargets.All)]
	public sealed class ImmutableObjectAttribute : Attribute
	{
		// Token: 0x06001D20 RID: 7456 RVA: 0x000684AB File Offset: 0x000666AB
		public ImmutableObjectAttribute(bool immutable)
		{
			this.Immutable = immutable;
		}

		// Token: 0x170005E1 RID: 1505
		// (get) Token: 0x06001D21 RID: 7457 RVA: 0x000684BA File Offset: 0x000666BA
		public bool Immutable { get; }

		// Token: 0x06001D22 RID: 7458 RVA: 0x000684C4 File Offset: 0x000666C4
		public override bool Equals(object obj)
		{
			if (obj == this)
			{
				return true;
			}
			ImmutableObjectAttribute immutableObjectAttribute = obj as ImmutableObjectAttribute;
			bool? flag = ((immutableObjectAttribute != null) ? new bool?(immutableObjectAttribute.Immutable) : null);
			bool immutable = this.Immutable;
			return (flag.GetValueOrDefault() == immutable) & (flag != null);
		}

		// Token: 0x06001D23 RID: 7459 RVA: 0x000678FA File Offset: 0x00065AFA
		public override int GetHashCode()
		{
			return base.GetHashCode();
		}

		// Token: 0x06001D24 RID: 7460 RVA: 0x00068510 File Offset: 0x00066710
		public override bool IsDefaultAttribute()
		{
			return this.Equals(ImmutableObjectAttribute.Default);
		}

		// Token: 0x04000EBD RID: 3773
		public static readonly ImmutableObjectAttribute Yes = new ImmutableObjectAttribute(true);

		// Token: 0x04000EBE RID: 3774
		public static readonly ImmutableObjectAttribute No = new ImmutableObjectAttribute(false);

		// Token: 0x04000EBF RID: 3775
		public static readonly ImmutableObjectAttribute Default = ImmutableObjectAttribute.No;
	}
}
