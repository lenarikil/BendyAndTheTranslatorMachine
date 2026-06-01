using System;

namespace System.ComponentModel
{
	// Token: 0x02000395 RID: 917
	[AttributeUsage(AttributeTargets.Property)]
	public sealed class DataObjectFieldAttribute : Attribute
	{
		// Token: 0x06001E14 RID: 7700 RVA: 0x0006B57A File Offset: 0x0006977A
		public DataObjectFieldAttribute(bool primaryKey)
			: this(primaryKey, false, false, -1)
		{
		}

		// Token: 0x06001E15 RID: 7701 RVA: 0x0006B586 File Offset: 0x00069786
		public DataObjectFieldAttribute(bool primaryKey, bool isIdentity)
			: this(primaryKey, isIdentity, false, -1)
		{
		}

		// Token: 0x06001E16 RID: 7702 RVA: 0x0006B592 File Offset: 0x00069792
		public DataObjectFieldAttribute(bool primaryKey, bool isIdentity, bool isNullable)
			: this(primaryKey, isIdentity, isNullable, -1)
		{
		}

		// Token: 0x06001E17 RID: 7703 RVA: 0x0006B59E File Offset: 0x0006979E
		public DataObjectFieldAttribute(bool primaryKey, bool isIdentity, bool isNullable, int length)
		{
			this.PrimaryKey = primaryKey;
			this.IsIdentity = isIdentity;
			this.IsNullable = isNullable;
			this.Length = length;
		}

		// Token: 0x17000613 RID: 1555
		// (get) Token: 0x06001E18 RID: 7704 RVA: 0x0006B5C3 File Offset: 0x000697C3
		public bool IsIdentity { get; }

		// Token: 0x17000614 RID: 1556
		// (get) Token: 0x06001E19 RID: 7705 RVA: 0x0006B5CB File Offset: 0x000697CB
		public bool IsNullable { get; }

		// Token: 0x17000615 RID: 1557
		// (get) Token: 0x06001E1A RID: 7706 RVA: 0x0006B5D3 File Offset: 0x000697D3
		public int Length { get; }

		// Token: 0x17000616 RID: 1558
		// (get) Token: 0x06001E1B RID: 7707 RVA: 0x0006B5DB File Offset: 0x000697DB
		public bool PrimaryKey { get; }

		// Token: 0x06001E1C RID: 7708 RVA: 0x0006B5E4 File Offset: 0x000697E4
		public override bool Equals(object obj)
		{
			if (obj == this)
			{
				return true;
			}
			DataObjectFieldAttribute dataObjectFieldAttribute = obj as DataObjectFieldAttribute;
			return dataObjectFieldAttribute != null && dataObjectFieldAttribute.IsIdentity == this.IsIdentity && dataObjectFieldAttribute.IsNullable == this.IsNullable && dataObjectFieldAttribute.Length == this.Length && dataObjectFieldAttribute.PrimaryKey == this.PrimaryKey;
		}

		// Token: 0x06001E1D RID: 7709 RVA: 0x000678FA File Offset: 0x00065AFA
		public override int GetHashCode()
		{
			return base.GetHashCode();
		}
	}
}
