using System;
using System.Collections;
using System.Collections.Generic;

namespace System.Xml.Linq
{
	// Token: 0x02000058 RID: 88
	public sealed class XNodeEqualityComparer : IEqualityComparer, IEqualityComparer<XNode>
	{
		// Token: 0x06000316 RID: 790 RVA: 0x0000E23D File Offset: 0x0000C43D
		public bool Equals(XNode x, XNode y)
		{
			return XNode.DeepEquals(x, y);
		}

		// Token: 0x06000317 RID: 791 RVA: 0x0000E246 File Offset: 0x0000C446
		public int GetHashCode(XNode obj)
		{
			if (obj == null)
			{
				return 0;
			}
			return obj.GetDeepHashCode();
		}

		// Token: 0x06000318 RID: 792 RVA: 0x0000E254 File Offset: 0x0000C454
		bool IEqualityComparer.Equals(object x, object y)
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
			return this.Equals(xnode, xnode2);
		}

		// Token: 0x06000319 RID: 793 RVA: 0x0000E2C4 File Offset: 0x0000C4C4
		int IEqualityComparer.GetHashCode(object obj)
		{
			XNode xnode = obj as XNode;
			if (xnode == null && obj != null)
			{
				throw new ArgumentException(global::SR.Format("The argument must be derived from {0}.", typeof(XNode)), "obj");
			}
			return this.GetHashCode(xnode);
		}
	}
}
