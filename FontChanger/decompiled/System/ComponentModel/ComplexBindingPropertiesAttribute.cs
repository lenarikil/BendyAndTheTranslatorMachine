using System;

namespace System.ComponentModel
{
	// Token: 0x0200038D RID: 909
	[AttributeUsage(AttributeTargets.Class)]
	public sealed class ComplexBindingPropertiesAttribute : Attribute
	{
		// Token: 0x06001DE0 RID: 7648 RVA: 0x00003D9F File Offset: 0x00001F9F
		public ComplexBindingPropertiesAttribute()
		{
		}

		// Token: 0x06001DE1 RID: 7649 RVA: 0x00069A52 File Offset: 0x00067C52
		public ComplexBindingPropertiesAttribute(string dataSource)
		{
			this.DataSource = dataSource;
		}

		// Token: 0x06001DE2 RID: 7650 RVA: 0x00069A61 File Offset: 0x00067C61
		public ComplexBindingPropertiesAttribute(string dataSource, string dataMember)
		{
			this.DataSource = dataSource;
			this.DataMember = dataMember;
		}

		// Token: 0x1700060E RID: 1550
		// (get) Token: 0x06001DE3 RID: 7651 RVA: 0x00069A77 File Offset: 0x00067C77
		public string DataSource { get; }

		// Token: 0x1700060F RID: 1551
		// (get) Token: 0x06001DE4 RID: 7652 RVA: 0x00069A7F File Offset: 0x00067C7F
		public string DataMember { get; }

		// Token: 0x06001DE5 RID: 7653 RVA: 0x00069A88 File Offset: 0x00067C88
		public override bool Equals(object obj)
		{
			ComplexBindingPropertiesAttribute complexBindingPropertiesAttribute = obj as ComplexBindingPropertiesAttribute;
			return complexBindingPropertiesAttribute != null && complexBindingPropertiesAttribute.DataSource == this.DataSource && complexBindingPropertiesAttribute.DataMember == this.DataMember;
		}

		// Token: 0x06001DE6 RID: 7654 RVA: 0x000678FA File Offset: 0x00065AFA
		public override int GetHashCode()
		{
			return base.GetHashCode();
		}

		// Token: 0x04000EFE RID: 3838
		public static readonly ComplexBindingPropertiesAttribute Default = new ComplexBindingPropertiesAttribute();
	}
}
