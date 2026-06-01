using System;

namespace System.ComponentModel
{
	// Token: 0x02000434 RID: 1076
	[AttributeUsage(AttributeTargets.Property)]
	public sealed class NotifyParentPropertyAttribute : Attribute
	{
		// Token: 0x0600235A RID: 9050 RVA: 0x00080C4E File Offset: 0x0007EE4E
		public NotifyParentPropertyAttribute(bool notifyParent)
		{
			this.notifyParent = notifyParent;
		}

		// Token: 0x17000729 RID: 1833
		// (get) Token: 0x0600235B RID: 9051 RVA: 0x00080C5D File Offset: 0x0007EE5D
		public bool NotifyParent
		{
			get
			{
				return this.notifyParent;
			}
		}

		// Token: 0x0600235C RID: 9052 RVA: 0x00080C65 File Offset: 0x0007EE65
		public override bool Equals(object obj)
		{
			return obj == this || (obj != null && obj is NotifyParentPropertyAttribute && ((NotifyParentPropertyAttribute)obj).NotifyParent == this.notifyParent);
		}

		// Token: 0x0600235D RID: 9053 RVA: 0x000678FA File Offset: 0x00065AFA
		public override int GetHashCode()
		{
			return base.GetHashCode();
		}

		// Token: 0x0600235E RID: 9054 RVA: 0x00080C8D File Offset: 0x0007EE8D
		public override bool IsDefaultAttribute()
		{
			return this.Equals(NotifyParentPropertyAttribute.Default);
		}

		// Token: 0x04001098 RID: 4248
		public static readonly NotifyParentPropertyAttribute Yes = new NotifyParentPropertyAttribute(true);

		// Token: 0x04001099 RID: 4249
		public static readonly NotifyParentPropertyAttribute No = new NotifyParentPropertyAttribute(false);

		// Token: 0x0400109A RID: 4250
		public static readonly NotifyParentPropertyAttribute Default = NotifyParentPropertyAttribute.No;

		// Token: 0x0400109B RID: 4251
		private bool notifyParent;
	}
}
