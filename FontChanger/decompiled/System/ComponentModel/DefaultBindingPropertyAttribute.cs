using System;

namespace System.ComponentModel
{
	// Token: 0x0200039A RID: 922
	[AttributeUsage(AttributeTargets.Class)]
	public sealed class DefaultBindingPropertyAttribute : Attribute
	{
		// Token: 0x06001E32 RID: 7730 RVA: 0x00003D9F File Offset: 0x00001F9F
		public DefaultBindingPropertyAttribute()
		{
		}

		// Token: 0x06001E33 RID: 7731 RVA: 0x0006B9A5 File Offset: 0x00069BA5
		public DefaultBindingPropertyAttribute(string name)
		{
			this.Name = name;
		}

		// Token: 0x1700061B RID: 1563
		// (get) Token: 0x06001E34 RID: 7732 RVA: 0x0006B9B4 File Offset: 0x00069BB4
		public string Name { get; }

		// Token: 0x06001E35 RID: 7733 RVA: 0x0006B9BC File Offset: 0x00069BBC
		public override bool Equals(object obj)
		{
			DefaultBindingPropertyAttribute defaultBindingPropertyAttribute = obj as DefaultBindingPropertyAttribute;
			return defaultBindingPropertyAttribute != null && defaultBindingPropertyAttribute.Name == this.Name;
		}

		// Token: 0x06001E36 RID: 7734 RVA: 0x000678FA File Offset: 0x00065AFA
		public override int GetHashCode()
		{
			return base.GetHashCode();
		}

		// Token: 0x04000F17 RID: 3863
		public static readonly DefaultBindingPropertyAttribute Default = new DefaultBindingPropertyAttribute();
	}
}
