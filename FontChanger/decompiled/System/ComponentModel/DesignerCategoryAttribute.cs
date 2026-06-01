using System;

namespace System.ComponentModel
{
	// Token: 0x02000368 RID: 872
	[AttributeUsage(AttributeTargets.Class, AllowMultiple = false, Inherited = true)]
	public sealed class DesignerCategoryAttribute : Attribute
	{
		// Token: 0x06001CF0 RID: 7408 RVA: 0x00068145 File Offset: 0x00066345
		public DesignerCategoryAttribute()
		{
			this.Category = string.Empty;
		}

		// Token: 0x06001CF1 RID: 7409 RVA: 0x00068158 File Offset: 0x00066358
		public DesignerCategoryAttribute(string category)
		{
			this.Category = category;
		}

		// Token: 0x170005D5 RID: 1493
		// (get) Token: 0x06001CF2 RID: 7410 RVA: 0x00068167 File Offset: 0x00066367
		public string Category { get; }

		// Token: 0x06001CF3 RID: 7411 RVA: 0x00068170 File Offset: 0x00066370
		public override bool Equals(object obj)
		{
			if (obj == this)
			{
				return true;
			}
			DesignerCategoryAttribute designerCategoryAttribute = obj as DesignerCategoryAttribute;
			return designerCategoryAttribute != null && designerCategoryAttribute.Category == this.Category;
		}

		// Token: 0x06001CF4 RID: 7412 RVA: 0x000681A0 File Offset: 0x000663A0
		public override int GetHashCode()
		{
			return this.Category.GetHashCode();
		}

		// Token: 0x06001CF5 RID: 7413 RVA: 0x000681AD File Offset: 0x000663AD
		public override bool IsDefaultAttribute()
		{
			return this.Category.Equals(DesignerCategoryAttribute.Default.Category);
		}

		// Token: 0x170005D6 RID: 1494
		// (get) Token: 0x06001CF6 RID: 7414 RVA: 0x000681C4 File Offset: 0x000663C4
		public override object TypeId
		{
			get
			{
				return base.GetType().FullName + this.Category;
			}
		}

		// Token: 0x04000EA8 RID: 3752
		public static readonly DesignerCategoryAttribute Component = new DesignerCategoryAttribute("Component");

		// Token: 0x04000EA9 RID: 3753
		public static readonly DesignerCategoryAttribute Default = new DesignerCategoryAttribute();

		// Token: 0x04000EAA RID: 3754
		public static readonly DesignerCategoryAttribute Form = new DesignerCategoryAttribute("Form");

		// Token: 0x04000EAB RID: 3755
		public static readonly DesignerCategoryAttribute Generic = new DesignerCategoryAttribute("Designer");
	}
}
