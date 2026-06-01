using System;
using System.Globalization;

namespace System.ComponentModel
{
	// Token: 0x020003A5 RID: 933
	[AttributeUsage(AttributeTargets.All, AllowMultiple = true, Inherited = true)]
	public sealed class EditorAttribute : Attribute
	{
		// Token: 0x06001E7A RID: 7802 RVA: 0x0006C1A1 File Offset: 0x0006A3A1
		public EditorAttribute()
		{
			this.EditorTypeName = string.Empty;
			this.EditorBaseTypeName = string.Empty;
		}

		// Token: 0x06001E7B RID: 7803 RVA: 0x0006C1BF File Offset: 0x0006A3BF
		public EditorAttribute(string typeName, string baseTypeName)
		{
			typeName.ToUpper(CultureInfo.InvariantCulture);
			this.EditorTypeName = typeName;
			this.EditorBaseTypeName = baseTypeName;
		}

		// Token: 0x06001E7C RID: 7804 RVA: 0x0006C1E1 File Offset: 0x0006A3E1
		public EditorAttribute(string typeName, Type baseType)
		{
			typeName.ToUpper(CultureInfo.InvariantCulture);
			this.EditorTypeName = typeName;
			this.EditorBaseTypeName = baseType.AssemblyQualifiedName;
		}

		// Token: 0x06001E7D RID: 7805 RVA: 0x0006C208 File Offset: 0x0006A408
		public EditorAttribute(Type type, Type baseType)
		{
			this.EditorTypeName = type.AssemblyQualifiedName;
			this.EditorBaseTypeName = baseType.AssemblyQualifiedName;
		}

		// Token: 0x17000628 RID: 1576
		// (get) Token: 0x06001E7E RID: 7806 RVA: 0x0006C228 File Offset: 0x0006A428
		public string EditorBaseTypeName { get; }

		// Token: 0x17000629 RID: 1577
		// (get) Token: 0x06001E7F RID: 7807 RVA: 0x0006C230 File Offset: 0x0006A430
		public string EditorTypeName { get; }

		// Token: 0x1700062A RID: 1578
		// (get) Token: 0x06001E80 RID: 7808 RVA: 0x0006C238 File Offset: 0x0006A438
		public override object TypeId
		{
			get
			{
				if (this._typeId == null)
				{
					string text = this.EditorBaseTypeName;
					int num = text.IndexOf(',');
					if (num != -1)
					{
						text = text.Substring(0, num);
					}
					this._typeId = base.GetType().FullName + text;
				}
				return this._typeId;
			}
		}

		// Token: 0x06001E81 RID: 7809 RVA: 0x0006C288 File Offset: 0x0006A488
		public override bool Equals(object obj)
		{
			if (obj == this)
			{
				return true;
			}
			EditorAttribute editorAttribute = obj as EditorAttribute;
			return editorAttribute != null && editorAttribute.EditorTypeName == this.EditorTypeName && editorAttribute.EditorBaseTypeName == this.EditorBaseTypeName;
		}

		// Token: 0x06001E82 RID: 7810 RVA: 0x000678FA File Offset: 0x00065AFA
		public override int GetHashCode()
		{
			return base.GetHashCode();
		}

		// Token: 0x04000F36 RID: 3894
		private string _typeId;
	}
}
