using System;

namespace System.ComponentModel
{
	// Token: 0x020003CC RID: 972
	[AttributeUsage(AttributeTargets.All)]
	public sealed class ListBindableAttribute : Attribute
	{
		// Token: 0x06001F6C RID: 8044 RVA: 0x0006D4BE File Offset: 0x0006B6BE
		public ListBindableAttribute(bool listBindable)
		{
			this.ListBindable = listBindable;
		}

		// Token: 0x06001F6D RID: 8045 RVA: 0x0006D4CD File Offset: 0x0006B6CD
		public ListBindableAttribute(BindableSupport flags)
		{
			this.ListBindable = flags > BindableSupport.No;
			this._isDefault = flags == BindableSupport.Default;
		}

		// Token: 0x17000664 RID: 1636
		// (get) Token: 0x06001F6E RID: 8046 RVA: 0x0006D4E9 File Offset: 0x0006B6E9
		public bool ListBindable { get; }

		// Token: 0x06001F6F RID: 8047 RVA: 0x0006D4F4 File Offset: 0x0006B6F4
		public override bool Equals(object obj)
		{
			if (obj == this)
			{
				return true;
			}
			ListBindableAttribute listBindableAttribute = obj as ListBindableAttribute;
			return listBindableAttribute != null && listBindableAttribute.ListBindable == this.ListBindable;
		}

		// Token: 0x06001F70 RID: 8048 RVA: 0x000678FA File Offset: 0x00065AFA
		public override int GetHashCode()
		{
			return base.GetHashCode();
		}

		// Token: 0x06001F71 RID: 8049 RVA: 0x0006D521 File Offset: 0x0006B721
		public override bool IsDefaultAttribute()
		{
			return this.Equals(ListBindableAttribute.Default) || this._isDefault;
		}

		// Token: 0x04000F59 RID: 3929
		public static readonly ListBindableAttribute Yes = new ListBindableAttribute(true);

		// Token: 0x04000F5A RID: 3930
		public static readonly ListBindableAttribute No = new ListBindableAttribute(false);

		// Token: 0x04000F5B RID: 3931
		public static readonly ListBindableAttribute Default = ListBindableAttribute.Yes;

		// Token: 0x04000F5C RID: 3932
		private bool _isDefault;
	}
}
