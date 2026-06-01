using System;
using System.Globalization;

namespace System.ComponentModel
{
	// Token: 0x020003A2 RID: 930
	[AttributeUsage(AttributeTargets.All)]
	public class ToolboxItemAttribute : Attribute
	{
		// Token: 0x06001E64 RID: 7780 RVA: 0x0006BF71 File Offset: 0x0006A171
		public override bool IsDefaultAttribute()
		{
			return this.Equals(ToolboxItemAttribute.Default);
		}

		// Token: 0x06001E65 RID: 7781 RVA: 0x0006BF7E File Offset: 0x0006A17E
		public ToolboxItemAttribute(bool defaultType)
		{
			if (defaultType)
			{
				this._toolboxItemTypeName = "System.Drawing.Design.ToolboxItem, System.Drawing, Version=4.0.0.0, Culture=neutral, PublicKeyToken=b03f5f7f11d50a3a";
			}
		}

		// Token: 0x06001E66 RID: 7782 RVA: 0x0006BF94 File Offset: 0x0006A194
		public ToolboxItemAttribute(string toolboxItemTypeName)
		{
			toolboxItemTypeName.ToUpper(CultureInfo.InvariantCulture);
			this._toolboxItemTypeName = toolboxItemTypeName;
		}

		// Token: 0x06001E67 RID: 7783 RVA: 0x0006BFAF File Offset: 0x0006A1AF
		public ToolboxItemAttribute(Type toolboxItemType)
		{
			this._toolboxItemType = toolboxItemType;
			this._toolboxItemTypeName = toolboxItemType.AssemblyQualifiedName;
		}

		// Token: 0x17000623 RID: 1571
		// (get) Token: 0x06001E68 RID: 7784 RVA: 0x0006BFCC File Offset: 0x0006A1CC
		public Type ToolboxItemType
		{
			get
			{
				if (this._toolboxItemType == null && this._toolboxItemTypeName != null)
				{
					try
					{
						this._toolboxItemType = Type.GetType(this._toolboxItemTypeName, true);
					}
					catch (Exception ex)
					{
						throw new ArgumentException(SR.Format("Failed to create ToolboxItem of type: {0}", this._toolboxItemTypeName), ex);
					}
				}
				return this._toolboxItemType;
			}
		}

		// Token: 0x17000624 RID: 1572
		// (get) Token: 0x06001E69 RID: 7785 RVA: 0x0006C034 File Offset: 0x0006A234
		public string ToolboxItemTypeName
		{
			get
			{
				if (this._toolboxItemTypeName == null)
				{
					return string.Empty;
				}
				return this._toolboxItemTypeName;
			}
		}

		// Token: 0x06001E6A RID: 7786 RVA: 0x0006C04C File Offset: 0x0006A24C
		public override bool Equals(object obj)
		{
			if (obj == this)
			{
				return true;
			}
			ToolboxItemAttribute toolboxItemAttribute = obj as ToolboxItemAttribute;
			return toolboxItemAttribute != null && toolboxItemAttribute.ToolboxItemTypeName == this.ToolboxItemTypeName;
		}

		// Token: 0x06001E6B RID: 7787 RVA: 0x0006C07C File Offset: 0x0006A27C
		public override int GetHashCode()
		{
			if (this._toolboxItemTypeName != null)
			{
				return this._toolboxItemTypeName.GetHashCode();
			}
			return base.GetHashCode();
		}

		// Token: 0x04000F2E RID: 3886
		private Type _toolboxItemType;

		// Token: 0x04000F2F RID: 3887
		private string _toolboxItemTypeName;

		// Token: 0x04000F30 RID: 3888
		public static readonly ToolboxItemAttribute Default = new ToolboxItemAttribute("System.Drawing.Design.ToolboxItem, System.Drawing, Version=4.0.0.0, Culture=neutral, PublicKeyToken=b03f5f7f11d50a3a");

		// Token: 0x04000F31 RID: 3889
		public static readonly ToolboxItemAttribute None = new ToolboxItemAttribute(false);
	}
}
