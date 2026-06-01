using System;

namespace System.ComponentModel
{
	// Token: 0x020003A6 RID: 934
	public abstract class EventDescriptor : MemberDescriptor
	{
		// Token: 0x06001E83 RID: 7811 RVA: 0x0006C2CB File Offset: 0x0006A4CB
		protected EventDescriptor(string name, Attribute[] attrs)
			: base(name, attrs)
		{
		}

		// Token: 0x06001E84 RID: 7812 RVA: 0x0006C2D5 File Offset: 0x0006A4D5
		protected EventDescriptor(MemberDescriptor descr)
			: base(descr)
		{
		}

		// Token: 0x06001E85 RID: 7813 RVA: 0x0006C2DE File Offset: 0x0006A4DE
		protected EventDescriptor(MemberDescriptor descr, Attribute[] attrs)
			: base(descr, attrs)
		{
		}

		// Token: 0x1700062B RID: 1579
		// (get) Token: 0x06001E86 RID: 7814
		public abstract Type ComponentType { get; }

		// Token: 0x1700062C RID: 1580
		// (get) Token: 0x06001E87 RID: 7815
		public abstract Type EventType { get; }

		// Token: 0x1700062D RID: 1581
		// (get) Token: 0x06001E88 RID: 7816
		public abstract bool IsMulticast { get; }

		// Token: 0x06001E89 RID: 7817
		public abstract void AddEventHandler(object component, Delegate value);

		// Token: 0x06001E8A RID: 7818
		public abstract void RemoveEventHandler(object component, Delegate value);
	}
}
