using System;

namespace System.ComponentModel
{
	// Token: 0x0200039B RID: 923
	[AttributeUsage(AttributeTargets.Class)]
	public sealed class DefaultEventAttribute : Attribute
	{
		// Token: 0x06001E38 RID: 7736 RVA: 0x0006B9F2 File Offset: 0x00069BF2
		public DefaultEventAttribute(string name)
		{
			this.Name = name;
		}

		// Token: 0x1700061C RID: 1564
		// (get) Token: 0x06001E39 RID: 7737 RVA: 0x0006BA01 File Offset: 0x00069C01
		public string Name { get; }

		// Token: 0x06001E3A RID: 7738 RVA: 0x0006BA0C File Offset: 0x00069C0C
		public override bool Equals(object obj)
		{
			DefaultEventAttribute defaultEventAttribute = obj as DefaultEventAttribute;
			return defaultEventAttribute != null && defaultEventAttribute.Name == this.Name;
		}

		// Token: 0x06001E3B RID: 7739 RVA: 0x000678FA File Offset: 0x00065AFA
		public override int GetHashCode()
		{
			return base.GetHashCode();
		}

		// Token: 0x04000F19 RID: 3865
		public static readonly DefaultEventAttribute Default = new DefaultEventAttribute(null);
	}
}
