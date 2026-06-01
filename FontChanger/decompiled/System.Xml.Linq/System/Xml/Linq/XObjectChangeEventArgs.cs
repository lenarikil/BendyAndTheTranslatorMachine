using System;

namespace System.Xml.Linq
{
	// Token: 0x0200005E RID: 94
	public class XObjectChangeEventArgs : EventArgs
	{
		// Token: 0x06000389 RID: 905 RVA: 0x0001015F File Offset: 0x0000E35F
		public XObjectChangeEventArgs(XObjectChange objectChange)
		{
			this._objectChange = objectChange;
		}

		// Token: 0x17000082 RID: 130
		// (get) Token: 0x0600038A RID: 906 RVA: 0x0001016E File Offset: 0x0000E36E
		public XObjectChange ObjectChange
		{
			get
			{
				return this._objectChange;
			}
		}

		// Token: 0x040001D9 RID: 473
		private XObjectChange _objectChange;

		// Token: 0x040001DA RID: 474
		public static readonly XObjectChangeEventArgs Add = new XObjectChangeEventArgs(XObjectChange.Add);

		// Token: 0x040001DB RID: 475
		public static readonly XObjectChangeEventArgs Remove = new XObjectChangeEventArgs(XObjectChange.Remove);

		// Token: 0x040001DC RID: 476
		public static readonly XObjectChangeEventArgs Name = new XObjectChangeEventArgs(XObjectChange.Name);

		// Token: 0x040001DD RID: 477
		public static readonly XObjectChangeEventArgs Value = new XObjectChangeEventArgs(XObjectChange.Value);
	}
}
