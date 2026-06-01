using System;

namespace System.ComponentModel
{
	// Token: 0x020003F2 RID: 1010
	[AttributeUsage(AttributeTargets.All)]
	public sealed class TypeConverterAttribute : Attribute
	{
		// Token: 0x060020FB RID: 8443 RVA: 0x00071BAF File Offset: 0x0006FDAF
		public TypeConverterAttribute()
		{
			this.ConverterTypeName = string.Empty;
		}

		// Token: 0x060020FC RID: 8444 RVA: 0x00071BC2 File Offset: 0x0006FDC2
		public TypeConverterAttribute(Type type)
		{
			this.ConverterTypeName = type.AssemblyQualifiedName;
		}

		// Token: 0x060020FD RID: 8445 RVA: 0x00071BD6 File Offset: 0x0006FDD6
		public TypeConverterAttribute(string typeName)
		{
			this.ConverterTypeName = typeName;
		}

		// Token: 0x170006C6 RID: 1734
		// (get) Token: 0x060020FE RID: 8446 RVA: 0x00071BE5 File Offset: 0x0006FDE5
		public string ConverterTypeName { get; }

		// Token: 0x060020FF RID: 8447 RVA: 0x00071BF0 File Offset: 0x0006FDF0
		public override bool Equals(object obj)
		{
			TypeConverterAttribute typeConverterAttribute = obj as TypeConverterAttribute;
			return typeConverterAttribute != null && typeConverterAttribute.ConverterTypeName == this.ConverterTypeName;
		}

		// Token: 0x06002100 RID: 8448 RVA: 0x00071C1A File Offset: 0x0006FE1A
		public override int GetHashCode()
		{
			return this.ConverterTypeName.GetHashCode();
		}

		// Token: 0x04000FF1 RID: 4081
		public static readonly TypeConverterAttribute Default = new TypeConverterAttribute();
	}
}
