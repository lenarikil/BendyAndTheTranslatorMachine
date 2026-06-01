using System;

namespace System.Xml
{
	// Token: 0x020001D2 RID: 466
	public class XmlNodeChangedEventArgs : EventArgs
	{
		// Token: 0x06001238 RID: 4664 RVA: 0x0006E4AA File Offset: 0x0006C6AA
		public XmlNodeChangedEventArgs(XmlNode node, XmlNode oldParent, XmlNode newParent, string oldValue, string newValue, XmlNodeChangedAction action)
		{
			this.node = node;
			this.oldParent = oldParent;
			this.newParent = newParent;
			this.action = action;
			this.oldValue = oldValue;
			this.newValue = newValue;
		}

		// Token: 0x17000349 RID: 841
		// (get) Token: 0x06001239 RID: 4665 RVA: 0x0006E4DF File Offset: 0x0006C6DF
		public XmlNodeChangedAction Action
		{
			get
			{
				return this.action;
			}
		}

		// Token: 0x1700034A RID: 842
		// (get) Token: 0x0600123A RID: 4666 RVA: 0x0006E4E7 File Offset: 0x0006C6E7
		public XmlNode Node
		{
			get
			{
				return this.node;
			}
		}

		// Token: 0x1700034B RID: 843
		// (get) Token: 0x0600123B RID: 4667 RVA: 0x0006E4EF File Offset: 0x0006C6EF
		public XmlNode OldParent
		{
			get
			{
				return this.oldParent;
			}
		}

		// Token: 0x1700034C RID: 844
		// (get) Token: 0x0600123C RID: 4668 RVA: 0x0006E4F7 File Offset: 0x0006C6F7
		public XmlNode NewParent
		{
			get
			{
				return this.newParent;
			}
		}

		// Token: 0x1700034D RID: 845
		// (get) Token: 0x0600123D RID: 4669 RVA: 0x0006E4FF File Offset: 0x0006C6FF
		public string OldValue
		{
			get
			{
				return this.oldValue;
			}
		}

		// Token: 0x1700034E RID: 846
		// (get) Token: 0x0600123E RID: 4670 RVA: 0x0006E507 File Offset: 0x0006C707
		public string NewValue
		{
			get
			{
				return this.newValue;
			}
		}

		// Token: 0x040010B9 RID: 4281
		private XmlNodeChangedAction action;

		// Token: 0x040010BA RID: 4282
		private XmlNode node;

		// Token: 0x040010BB RID: 4283
		private XmlNode oldParent;

		// Token: 0x040010BC RID: 4284
		private XmlNode newParent;

		// Token: 0x040010BD RID: 4285
		private string oldValue;

		// Token: 0x040010BE RID: 4286
		private string newValue;
	}
}
