using System;

namespace System.ComponentModel
{
	// Token: 0x020003E2 RID: 994
	[AttributeUsage(AttributeTargets.Class, AllowMultiple = true)]
	public sealed class ProvidePropertyAttribute : Attribute
	{
		// Token: 0x060020A5 RID: 8357 RVA: 0x00070C28 File Offset: 0x0006EE28
		public ProvidePropertyAttribute(string propertyName, Type receiverType)
		{
			this.PropertyName = propertyName;
			this.ReceiverTypeName = receiverType.AssemblyQualifiedName;
		}

		// Token: 0x060020A6 RID: 8358 RVA: 0x00070C43 File Offset: 0x0006EE43
		public ProvidePropertyAttribute(string propertyName, string receiverTypeName)
		{
			this.PropertyName = propertyName;
			this.ReceiverTypeName = receiverTypeName;
		}

		// Token: 0x170006B5 RID: 1717
		// (get) Token: 0x060020A7 RID: 8359 RVA: 0x00070C59 File Offset: 0x0006EE59
		public string PropertyName { get; }

		// Token: 0x170006B6 RID: 1718
		// (get) Token: 0x060020A8 RID: 8360 RVA: 0x00070C61 File Offset: 0x0006EE61
		public string ReceiverTypeName { get; }

		// Token: 0x060020A9 RID: 8361 RVA: 0x00070C6C File Offset: 0x0006EE6C
		public override bool Equals(object obj)
		{
			if (obj == this)
			{
				return true;
			}
			ProvidePropertyAttribute providePropertyAttribute = obj as ProvidePropertyAttribute;
			return providePropertyAttribute != null && providePropertyAttribute.PropertyName == this.PropertyName && providePropertyAttribute.ReceiverTypeName == this.ReceiverTypeName;
		}

		// Token: 0x060020AA RID: 8362 RVA: 0x00070CAF File Offset: 0x0006EEAF
		public override int GetHashCode()
		{
			return this.PropertyName.GetHashCode() ^ this.ReceiverTypeName.GetHashCode();
		}

		// Token: 0x170006B7 RID: 1719
		// (get) Token: 0x060020AB RID: 8363 RVA: 0x00070CC8 File Offset: 0x0006EEC8
		public override object TypeId
		{
			get
			{
				return base.GetType().FullName + this.PropertyName;
			}
		}
	}
}
