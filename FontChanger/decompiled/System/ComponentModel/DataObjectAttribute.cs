using System;

namespace System.ComponentModel
{
	// Token: 0x02000394 RID: 916
	[AttributeUsage(AttributeTargets.Class)]
	public sealed class DataObjectAttribute : Attribute
	{
		// Token: 0x06001E0D RID: 7693 RVA: 0x0006B4DE File Offset: 0x000696DE
		public DataObjectAttribute()
			: this(true)
		{
		}

		// Token: 0x06001E0E RID: 7694 RVA: 0x0006B4E7 File Offset: 0x000696E7
		public DataObjectAttribute(bool isDataObject)
		{
			this.IsDataObject = isDataObject;
		}

		// Token: 0x17000612 RID: 1554
		// (get) Token: 0x06001E0F RID: 7695 RVA: 0x0006B4F6 File Offset: 0x000696F6
		public bool IsDataObject { get; }

		// Token: 0x06001E10 RID: 7696 RVA: 0x0006B500 File Offset: 0x00069700
		public override bool Equals(object obj)
		{
			if (obj == this)
			{
				return true;
			}
			DataObjectAttribute dataObjectAttribute = obj as DataObjectAttribute;
			return dataObjectAttribute != null && dataObjectAttribute.IsDataObject == this.IsDataObject;
		}

		// Token: 0x06001E11 RID: 7697 RVA: 0x0006B530 File Offset: 0x00069730
		public override int GetHashCode()
		{
			return this.IsDataObject.GetHashCode();
		}

		// Token: 0x06001E12 RID: 7698 RVA: 0x0006B54B File Offset: 0x0006974B
		public override bool IsDefaultAttribute()
		{
			return this.Equals(DataObjectAttribute.Default);
		}

		// Token: 0x04000F06 RID: 3846
		public static readonly DataObjectAttribute DataObject = new DataObjectAttribute(true);

		// Token: 0x04000F07 RID: 3847
		public static readonly DataObjectAttribute NonDataObject = new DataObjectAttribute(false);

		// Token: 0x04000F08 RID: 3848
		public static readonly DataObjectAttribute Default = DataObjectAttribute.NonDataObject;
	}
}
