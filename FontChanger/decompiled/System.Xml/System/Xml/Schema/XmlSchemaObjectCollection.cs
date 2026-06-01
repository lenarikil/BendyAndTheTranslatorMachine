using System;
using System.Collections;

namespace System.Xml.Schema
{
	// Token: 0x020005CB RID: 1483
	public class XmlSchemaObjectCollection : CollectionBase
	{
		// Token: 0x06003B8D RID: 15245 RVA: 0x0009B578 File Offset: 0x00099778
		public XmlSchemaObjectCollection()
		{
		}

		// Token: 0x06003B8E RID: 15246 RVA: 0x0014E544 File Offset: 0x0014C744
		public XmlSchemaObjectCollection(XmlSchemaObject parent)
		{
			this.parent = parent;
		}

		// Token: 0x17000B8A RID: 2954
		public virtual XmlSchemaObject this[int index]
		{
			get
			{
				return (XmlSchemaObject)base.List[index];
			}
			set
			{
				base.List[index] = value;
			}
		}

		// Token: 0x06003B91 RID: 15249 RVA: 0x0014E566 File Offset: 0x0014C766
		public new XmlSchemaObjectEnumerator GetEnumerator()
		{
			return new XmlSchemaObjectEnumerator(base.InnerList.GetEnumerator());
		}

		// Token: 0x06003B92 RID: 15250 RVA: 0x0009B522 File Offset: 0x00099722
		public int Add(XmlSchemaObject item)
		{
			return base.List.Add(item);
		}

		// Token: 0x06003B93 RID: 15251 RVA: 0x0009B530 File Offset: 0x00099730
		public void Insert(int index, XmlSchemaObject item)
		{
			base.List.Insert(index, item);
		}

		// Token: 0x06003B94 RID: 15252 RVA: 0x0009B53F File Offset: 0x0009973F
		public int IndexOf(XmlSchemaObject item)
		{
			return base.List.IndexOf(item);
		}

		// Token: 0x06003B95 RID: 15253 RVA: 0x0009B54D File Offset: 0x0009974D
		public bool Contains(XmlSchemaObject item)
		{
			return base.List.Contains(item);
		}

		// Token: 0x06003B96 RID: 15254 RVA: 0x0009B55B File Offset: 0x0009975B
		public void Remove(XmlSchemaObject item)
		{
			base.List.Remove(item);
		}

		// Token: 0x06003B97 RID: 15255 RVA: 0x0009B569 File Offset: 0x00099769
		public void CopyTo(XmlSchemaObject[] array, int index)
		{
			base.List.CopyTo(array, index);
		}

		// Token: 0x06003B98 RID: 15256 RVA: 0x0014E578 File Offset: 0x0014C778
		protected override void OnInsert(int index, object item)
		{
			if (this.parent != null)
			{
				this.parent.OnAdd(this, item);
			}
		}

		// Token: 0x06003B99 RID: 15257 RVA: 0x0014E58F File Offset: 0x0014C78F
		protected override void OnSet(int index, object oldValue, object newValue)
		{
			if (this.parent != null)
			{
				this.parent.OnRemove(this, oldValue);
				this.parent.OnAdd(this, newValue);
			}
		}

		// Token: 0x06003B9A RID: 15258 RVA: 0x0014E5B3 File Offset: 0x0014C7B3
		protected override void OnClear()
		{
			if (this.parent != null)
			{
				this.parent.OnClear(this);
			}
		}

		// Token: 0x06003B9B RID: 15259 RVA: 0x0014E5C9 File Offset: 0x0014C7C9
		protected override void OnRemove(int index, object item)
		{
			if (this.parent != null)
			{
				this.parent.OnRemove(this, item);
			}
		}

		// Token: 0x06003B9C RID: 15260 RVA: 0x0014E5E0 File Offset: 0x0014C7E0
		internal XmlSchemaObjectCollection Clone()
		{
			return new XmlSchemaObjectCollection { this };
		}

		// Token: 0x06003B9D RID: 15261 RVA: 0x0014E5EE File Offset: 0x0014C7EE
		private void Add(XmlSchemaObjectCollection collToAdd)
		{
			base.InnerList.InsertRange(0, collToAdd);
		}

		// Token: 0x04002B87 RID: 11143
		private XmlSchemaObject parent;
	}
}
