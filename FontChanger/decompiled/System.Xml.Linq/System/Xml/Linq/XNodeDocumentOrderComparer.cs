using System;
using System.Collections;
using System.Collections.Generic;

namespace System.Xml.Linq
{
	// Token: 0x02000057 RID: 87
	public sealed class XNodeDocumentOrderComparer : IComparer, IComparer<XNode>
	{
		// Token: 0x06000313 RID: 787 RVA: 0x0000E1C4 File Offset: 0x0000C3C4
		public int Compare(XNode x, XNode y)
		{
			return XNode.CompareDocumentOrder(x, y);
		}

		// Token: 0x06000314 RID: 788 RVA: 0x0000E1D0 File Offset: 0x0000C3D0
		int IComparer.Compare(object x, object y)
		{
			XNode xnode = x as XNode;
			if (xnode == null && x != null)
			{
				throw new ArgumentException(global::SR.Format("The argument must be derived from {0}.", typeof(XNode)), "x");
			}
			XNode xnode2 = y as XNode;
			if (xnode2 == null && y != null)
			{
				throw new ArgumentException(global::SR.Format("The argument must be derived from {0}.", typeof(XNode)), "y");
			}
			return this.Compare(xnode, xnode2);
		}
	}
}
