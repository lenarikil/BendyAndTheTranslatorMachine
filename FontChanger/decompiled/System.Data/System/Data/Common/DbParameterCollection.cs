using System;
using System.Collections;
using System.ComponentModel;

namespace System.Data.Common
{
	// Token: 0x0200039C RID: 924
	public abstract class DbParameterCollection : MarshalByRefObject, IDataParameterCollection, IList, ICollection, IEnumerable
	{
		// Token: 0x170007A3 RID: 1955
		// (get) Token: 0x06002CD7 RID: 11479
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public abstract int Count { get; }

		// Token: 0x170007A4 RID: 1956
		// (get) Token: 0x06002CD8 RID: 11480 RVA: 0x00006D64 File Offset: 0x00004F64
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		[EditorBrowsable(EditorBrowsableState.Never)]
		public virtual bool IsFixedSize
		{
			get
			{
				return false;
			}
		}

		// Token: 0x170007A5 RID: 1957
		// (get) Token: 0x06002CD9 RID: 11481 RVA: 0x00006D64 File Offset: 0x00004F64
		[Browsable(false)]
		[EditorBrowsable(EditorBrowsableState.Never)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public virtual bool IsReadOnly
		{
			get
			{
				return false;
			}
		}

		// Token: 0x170007A6 RID: 1958
		// (get) Token: 0x06002CDA RID: 11482 RVA: 0x00006D64 File Offset: 0x00004F64
		[EditorBrowsable(EditorBrowsableState.Never)]
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public virtual bool IsSynchronized
		{
			get
			{
				return false;
			}
		}

		// Token: 0x170007A7 RID: 1959
		// (get) Token: 0x06002CDB RID: 11483
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[EditorBrowsable(EditorBrowsableState.Never)]
		[Browsable(false)]
		public abstract object SyncRoot { get; }

		// Token: 0x170007A8 RID: 1960
		object IList.this[int index]
		{
			get
			{
				return this.GetParameter(index);
			}
			set
			{
				this.SetParameter(index, (DbParameter)value);
			}
		}

		// Token: 0x170007A9 RID: 1961
		object IDataParameterCollection.this[string parameterName]
		{
			get
			{
				return this.GetParameter(parameterName);
			}
			set
			{
				this.SetParameter(parameterName, (DbParameter)value);
			}
		}

		// Token: 0x170007AA RID: 1962
		public DbParameter this[int index]
		{
			get
			{
				return this.GetParameter(index);
			}
			set
			{
				this.SetParameter(index, value);
			}
		}

		// Token: 0x170007AB RID: 1963
		public DbParameter this[string parameterName]
		{
			get
			{
				return this.GetParameter(parameterName);
			}
			set
			{
				this.SetParameter(parameterName, value);
			}
		}

		// Token: 0x06002CE4 RID: 11492
		public abstract int Add(object value);

		// Token: 0x06002CE5 RID: 11493
		public abstract void AddRange(Array values);

		// Token: 0x06002CE6 RID: 11494
		public abstract bool Contains(object value);

		// Token: 0x06002CE7 RID: 11495
		public abstract bool Contains(string value);

		// Token: 0x06002CE8 RID: 11496
		public abstract void CopyTo(Array array, int index);

		// Token: 0x06002CE9 RID: 11497
		public abstract void Clear();

		// Token: 0x06002CEA RID: 11498
		[EditorBrowsable(EditorBrowsableState.Never)]
		public abstract IEnumerator GetEnumerator();

		// Token: 0x06002CEB RID: 11499
		protected abstract DbParameter GetParameter(int index);

		// Token: 0x06002CEC RID: 11500
		protected abstract DbParameter GetParameter(string parameterName);

		// Token: 0x06002CED RID: 11501
		public abstract int IndexOf(object value);

		// Token: 0x06002CEE RID: 11502
		public abstract int IndexOf(string parameterName);

		// Token: 0x06002CEF RID: 11503
		public abstract void Insert(int index, object value);

		// Token: 0x06002CF0 RID: 11504
		public abstract void Remove(object value);

		// Token: 0x06002CF1 RID: 11505
		public abstract void RemoveAt(int index);

		// Token: 0x06002CF2 RID: 11506
		public abstract void RemoveAt(string parameterName);

		// Token: 0x06002CF3 RID: 11507
		protected abstract void SetParameter(int index, DbParameter value);

		// Token: 0x06002CF4 RID: 11508
		protected abstract void SetParameter(string parameterName, DbParameter value);
	}
}
