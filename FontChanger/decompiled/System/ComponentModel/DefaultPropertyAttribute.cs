using System;

namespace System.ComponentModel
{
	// Token: 0x0200039C RID: 924
	[AttributeUsage(AttributeTargets.Class)]
	public sealed class DefaultPropertyAttribute : Attribute
	{
		// Token: 0x06001E3D RID: 7741 RVA: 0x0006BA43 File Offset: 0x00069C43
		public DefaultPropertyAttribute(string name)
		{
			this.Name = name;
		}

		// Token: 0x1700061D RID: 1565
		// (get) Token: 0x06001E3E RID: 7742 RVA: 0x0006BA52 File Offset: 0x00069C52
		public string Name { get; }

		// Token: 0x06001E3F RID: 7743 RVA: 0x0006BA5C File Offset: 0x00069C5C
		public override bool Equals(object obj)
		{
			DefaultPropertyAttribute defaultPropertyAttribute = obj as DefaultPropertyAttribute;
			return defaultPropertyAttribute != null && defaultPropertyAttribute.Name == this.Name;
		}

		// Token: 0x06001E40 RID: 7744 RVA: 0x000678FA File Offset: 0x00065AFA
		public override int GetHashCode()
		{
			return base.GetHashCode();
		}

		// Token: 0x04000F1B RID: 3867
		public static readonly DefaultPropertyAttribute Default = new DefaultPropertyAttribute(null);
	}
}
