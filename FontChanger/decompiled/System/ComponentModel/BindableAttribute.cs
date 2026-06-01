using System;

namespace System.ComponentModel
{
	// Token: 0x02000382 RID: 898
	[AttributeUsage(AttributeTargets.All)]
	public sealed class BindableAttribute : Attribute
	{
		// Token: 0x06001D81 RID: 7553 RVA: 0x00069135 File Offset: 0x00067335
		public BindableAttribute(bool bindable)
			: this(bindable, BindingDirection.OneWay)
		{
		}

		// Token: 0x06001D82 RID: 7554 RVA: 0x0006913F File Offset: 0x0006733F
		public BindableAttribute(bool bindable, BindingDirection direction)
		{
			this.Bindable = bindable;
			this.Direction = direction;
		}

		// Token: 0x06001D83 RID: 7555 RVA: 0x00069155 File Offset: 0x00067355
		public BindableAttribute(BindableSupport flags)
			: this(flags, BindingDirection.OneWay)
		{
		}

		// Token: 0x06001D84 RID: 7556 RVA: 0x0006915F File Offset: 0x0006735F
		public BindableAttribute(BindableSupport flags, BindingDirection direction)
		{
			this.Bindable = flags > BindableSupport.No;
			this._isDefault = flags == BindableSupport.Default;
			this.Direction = direction;
		}

		// Token: 0x170005F3 RID: 1523
		// (get) Token: 0x06001D85 RID: 7557 RVA: 0x00069182 File Offset: 0x00067382
		public bool Bindable { get; }

		// Token: 0x170005F4 RID: 1524
		// (get) Token: 0x06001D86 RID: 7558 RVA: 0x0006918A File Offset: 0x0006738A
		public BindingDirection Direction { get; }

		// Token: 0x06001D87 RID: 7559 RVA: 0x00069192 File Offset: 0x00067392
		public override bool Equals(object obj)
		{
			return obj == this || (obj != null && obj is BindableAttribute && ((BindableAttribute)obj).Bindable == this.Bindable);
		}

		// Token: 0x06001D88 RID: 7560 RVA: 0x000691BC File Offset: 0x000673BC
		public override int GetHashCode()
		{
			return this.Bindable.GetHashCode();
		}

		// Token: 0x06001D89 RID: 7561 RVA: 0x000691D7 File Offset: 0x000673D7
		public override bool IsDefaultAttribute()
		{
			return this.Equals(BindableAttribute.Default) || this._isDefault;
		}

		// Token: 0x04000EDC RID: 3804
		public static readonly BindableAttribute Yes = new BindableAttribute(true);

		// Token: 0x04000EDD RID: 3805
		public static readonly BindableAttribute No = new BindableAttribute(false);

		// Token: 0x04000EDE RID: 3806
		public static readonly BindableAttribute Default = BindableAttribute.No;

		// Token: 0x04000EDF RID: 3807
		private bool _isDefault;
	}
}
