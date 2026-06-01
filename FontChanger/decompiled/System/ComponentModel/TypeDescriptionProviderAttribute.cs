using System;

namespace System.ComponentModel
{
	// Token: 0x020003F5 RID: 1013
	[AttributeUsage(AttributeTargets.Class, Inherited = true)]
	public sealed class TypeDescriptionProviderAttribute : Attribute
	{
		// Token: 0x06002112 RID: 8466 RVA: 0x00071E4F File Offset: 0x0007004F
		public TypeDescriptionProviderAttribute(string typeName)
		{
			if (typeName == null)
			{
				throw new ArgumentNullException("typeName");
			}
			this.TypeName = typeName;
		}

		// Token: 0x06002113 RID: 8467 RVA: 0x00071E6C File Offset: 0x0007006C
		public TypeDescriptionProviderAttribute(Type type)
		{
			if (type == null)
			{
				throw new ArgumentNullException("type");
			}
			this.TypeName = type.AssemblyQualifiedName;
		}

		// Token: 0x170006C7 RID: 1735
		// (get) Token: 0x06002114 RID: 8468 RVA: 0x00071E94 File Offset: 0x00070094
		public string TypeName { get; }
	}
}
