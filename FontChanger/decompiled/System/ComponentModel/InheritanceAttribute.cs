using System;

namespace System.ComponentModel
{
	// Token: 0x0200039E RID: 926
	[AttributeUsage(AttributeTargets.Property | AttributeTargets.Field | AttributeTargets.Event)]
	public sealed class InheritanceAttribute : Attribute
	{
		// Token: 0x06001E4D RID: 7757 RVA: 0x0006BB33 File Offset: 0x00069D33
		public InheritanceAttribute()
		{
			this.InheritanceLevel = InheritanceAttribute.Default.InheritanceLevel;
		}

		// Token: 0x06001E4E RID: 7758 RVA: 0x0006BB4B File Offset: 0x00069D4B
		public InheritanceAttribute(InheritanceLevel inheritanceLevel)
		{
			this.InheritanceLevel = inheritanceLevel;
		}

		// Token: 0x1700061F RID: 1567
		// (get) Token: 0x06001E4F RID: 7759 RVA: 0x0006BB5A File Offset: 0x00069D5A
		public InheritanceLevel InheritanceLevel { get; }

		// Token: 0x06001E50 RID: 7760 RVA: 0x0006BB62 File Offset: 0x00069D62
		public override bool Equals(object value)
		{
			return value == this || (value is InheritanceAttribute && ((InheritanceAttribute)value).InheritanceLevel == this.InheritanceLevel);
		}

		// Token: 0x06001E51 RID: 7761 RVA: 0x000678FA File Offset: 0x00065AFA
		public override int GetHashCode()
		{
			return base.GetHashCode();
		}

		// Token: 0x06001E52 RID: 7762 RVA: 0x0006BB87 File Offset: 0x00069D87
		public override bool IsDefaultAttribute()
		{
			return this.Equals(InheritanceAttribute.Default);
		}

		// Token: 0x06001E53 RID: 7763 RVA: 0x0006BB94 File Offset: 0x00069D94
		public override string ToString()
		{
			return TypeDescriptor.GetConverter(typeof(InheritanceLevel)).ConvertToString(this.InheritanceLevel);
		}

		// Token: 0x04000F1D RID: 3869
		public static readonly InheritanceAttribute Inherited = new InheritanceAttribute(InheritanceLevel.Inherited);

		// Token: 0x04000F1E RID: 3870
		public static readonly InheritanceAttribute InheritedReadOnly = new InheritanceAttribute(InheritanceLevel.InheritedReadOnly);

		// Token: 0x04000F1F RID: 3871
		public static readonly InheritanceAttribute NotInherited = new InheritanceAttribute(InheritanceLevel.NotInherited);

		// Token: 0x04000F20 RID: 3872
		public static readonly InheritanceAttribute Default = InheritanceAttribute.NotInherited;
	}
}
