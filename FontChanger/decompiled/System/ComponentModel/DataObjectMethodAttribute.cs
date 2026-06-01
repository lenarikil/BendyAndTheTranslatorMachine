using System;

namespace System.ComponentModel
{
	// Token: 0x02000396 RID: 918
	[AttributeUsage(AttributeTargets.Method)]
	public sealed class DataObjectMethodAttribute : Attribute
	{
		// Token: 0x06001E1E RID: 7710 RVA: 0x0006B63B File Offset: 0x0006983B
		public DataObjectMethodAttribute(DataObjectMethodType methodType)
			: this(methodType, false)
		{
		}

		// Token: 0x06001E1F RID: 7711 RVA: 0x0006B645 File Offset: 0x00069845
		public DataObjectMethodAttribute(DataObjectMethodType methodType, bool isDefault)
		{
			this.MethodType = methodType;
			this.IsDefault = isDefault;
		}

		// Token: 0x17000617 RID: 1559
		// (get) Token: 0x06001E20 RID: 7712 RVA: 0x0006B65B File Offset: 0x0006985B
		public bool IsDefault { get; }

		// Token: 0x17000618 RID: 1560
		// (get) Token: 0x06001E21 RID: 7713 RVA: 0x0006B663 File Offset: 0x00069863
		public DataObjectMethodType MethodType { get; }

		// Token: 0x06001E22 RID: 7714 RVA: 0x0006B66C File Offset: 0x0006986C
		public override bool Equals(object obj)
		{
			if (obj == this)
			{
				return true;
			}
			DataObjectMethodAttribute dataObjectMethodAttribute = obj as DataObjectMethodAttribute;
			return dataObjectMethodAttribute != null && dataObjectMethodAttribute.MethodType == this.MethodType && dataObjectMethodAttribute.IsDefault == this.IsDefault;
		}

		// Token: 0x06001E23 RID: 7715 RVA: 0x0006B6A8 File Offset: 0x000698A8
		public override int GetHashCode()
		{
			return ((int)this.MethodType).GetHashCode() ^ this.IsDefault.GetHashCode();
		}

		// Token: 0x06001E24 RID: 7716 RVA: 0x0006B6D4 File Offset: 0x000698D4
		public override bool Match(object obj)
		{
			if (obj == this)
			{
				return true;
			}
			DataObjectMethodAttribute dataObjectMethodAttribute = obj as DataObjectMethodAttribute;
			return dataObjectMethodAttribute != null && dataObjectMethodAttribute.MethodType == this.MethodType;
		}
	}
}
