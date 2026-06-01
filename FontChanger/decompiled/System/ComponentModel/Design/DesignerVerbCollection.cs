using System;
using System.Collections;

namespace System.ComponentModel.Design
{
	// Token: 0x0200044C RID: 1100
	public class DesignerVerbCollection : CollectionBase
	{
		// Token: 0x060023C7 RID: 9159 RVA: 0x0004E358 File Offset: 0x0004C558
		public DesignerVerbCollection()
		{
		}

		// Token: 0x060023C8 RID: 9160 RVA: 0x000813BD File Offset: 0x0007F5BD
		public DesignerVerbCollection(DesignerVerb[] value)
		{
			this.AddRange(value);
		}

		// Token: 0x17000741 RID: 1857
		public DesignerVerb this[int index]
		{
			get
			{
				return (DesignerVerb)base.List[index];
			}
			set
			{
				base.List[index] = value;
			}
		}

		// Token: 0x060023CB RID: 9163 RVA: 0x00051042 File Offset: 0x0004F242
		public int Add(DesignerVerb value)
		{
			return base.List.Add(value);
		}

		// Token: 0x060023CC RID: 9164 RVA: 0x000813E0 File Offset: 0x0007F5E0
		public void AddRange(DesignerVerb[] value)
		{
			if (value == null)
			{
				throw new ArgumentNullException("value");
			}
			for (int i = 0; i < value.Length; i++)
			{
				this.Add(value[i]);
			}
		}

		// Token: 0x060023CD RID: 9165 RVA: 0x00081414 File Offset: 0x0007F614
		public void AddRange(DesignerVerbCollection value)
		{
			if (value == null)
			{
				throw new ArgumentNullException("value");
			}
			int count = value.Count;
			for (int i = 0; i < count; i++)
			{
				this.Add(value[i]);
			}
		}

		// Token: 0x060023CE RID: 9166 RVA: 0x00051107 File Offset: 0x0004F307
		public void Insert(int index, DesignerVerb value)
		{
			base.List.Insert(index, value);
		}

		// Token: 0x060023CF RID: 9167 RVA: 0x000510F9 File Offset: 0x0004F2F9
		public int IndexOf(DesignerVerb value)
		{
			return base.List.IndexOf(value);
		}

		// Token: 0x060023D0 RID: 9168 RVA: 0x000510DC File Offset: 0x0004F2DC
		public bool Contains(DesignerVerb value)
		{
			return base.List.Contains(value);
		}

		// Token: 0x060023D1 RID: 9169 RVA: 0x00051159 File Offset: 0x0004F359
		public void Remove(DesignerVerb value)
		{
			base.List.Remove(value);
		}

		// Token: 0x060023D2 RID: 9170 RVA: 0x000510EA File Offset: 0x0004F2EA
		public void CopyTo(DesignerVerb[] array, int index)
		{
			base.List.CopyTo(array, index);
		}

		// Token: 0x060023D3 RID: 9171 RVA: 0x00003917 File Offset: 0x00001B17
		protected override void OnSet(int index, object oldValue, object newValue)
		{
		}

		// Token: 0x060023D4 RID: 9172 RVA: 0x00003917 File Offset: 0x00001B17
		protected override void OnInsert(int index, object value)
		{
		}

		// Token: 0x060023D5 RID: 9173 RVA: 0x00003917 File Offset: 0x00001B17
		protected override void OnClear()
		{
		}

		// Token: 0x060023D6 RID: 9174 RVA: 0x00003917 File Offset: 0x00001B17
		protected override void OnRemove(int index, object value)
		{
		}

		// Token: 0x060023D7 RID: 9175 RVA: 0x00003917 File Offset: 0x00001B17
		protected override void OnValidate(object value)
		{
		}
	}
}
