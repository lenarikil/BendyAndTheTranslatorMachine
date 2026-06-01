using System;

namespace System.ComponentModel
{
	// Token: 0x0200037F RID: 895
	[AttributeUsage(AttributeTargets.Property)]
	public class AttributeProviderAttribute : Attribute
	{
		// Token: 0x06001D6F RID: 7535 RVA: 0x00068F18 File Offset: 0x00067118
		public AttributeProviderAttribute(string typeName)
		{
			if (typeName == null)
			{
				throw new ArgumentNullException("typeName");
			}
			this.TypeName = typeName;
		}

		// Token: 0x06001D70 RID: 7536 RVA: 0x00068F35 File Offset: 0x00067135
		public AttributeProviderAttribute(string typeName, string propertyName)
		{
			if (typeName == null)
			{
				throw new ArgumentNullException("typeName");
			}
			if (propertyName == null)
			{
				throw new ArgumentNullException("propertyName");
			}
			this.TypeName = typeName;
			this.PropertyName = propertyName;
		}

		// Token: 0x06001D71 RID: 7537 RVA: 0x00068F67 File Offset: 0x00067167
		public AttributeProviderAttribute(Type type)
		{
			if (type == null)
			{
				throw new ArgumentNullException("type");
			}
			this.TypeName = type.AssemblyQualifiedName;
		}

		// Token: 0x170005EF RID: 1519
		// (get) Token: 0x06001D72 RID: 7538 RVA: 0x00068F8F File Offset: 0x0006718F
		public string TypeName { get; }

		// Token: 0x170005F0 RID: 1520
		// (get) Token: 0x06001D73 RID: 7539 RVA: 0x00068F97 File Offset: 0x00067197
		public string PropertyName { get; }
	}
}
