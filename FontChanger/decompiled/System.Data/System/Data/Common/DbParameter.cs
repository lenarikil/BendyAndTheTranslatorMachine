using System;
using System.ComponentModel;

namespace System.Data.Common
{
	// Token: 0x0200039B RID: 923
	public abstract class DbParameter : MarshalByRefObject, IDbDataParameter, IDataParameter
	{
		// Token: 0x17000796 RID: 1942
		// (get) Token: 0x06002CBB RID: 11451
		// (set) Token: 0x06002CBC RID: 11452
		[RefreshProperties(RefreshProperties.All)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public abstract DbType DbType { get; set; }

		// Token: 0x06002CBD RID: 11453
		[EditorBrowsable(EditorBrowsableState.Advanced)]
		public abstract void ResetDbType();

		// Token: 0x17000797 RID: 1943
		// (get) Token: 0x06002CBE RID: 11454
		// (set) Token: 0x06002CBF RID: 11455
		[DefaultValue(ParameterDirection.Input)]
		[RefreshProperties(RefreshProperties.All)]
		public abstract ParameterDirection Direction { get; set; }

		// Token: 0x17000798 RID: 1944
		// (get) Token: 0x06002CC0 RID: 11456
		// (set) Token: 0x06002CC1 RID: 11457
		[EditorBrowsable(EditorBrowsableState.Never)]
		[DesignOnly(true)]
		[Browsable(false)]
		public abstract bool IsNullable { get; set; }

		// Token: 0x17000799 RID: 1945
		// (get) Token: 0x06002CC2 RID: 11458
		// (set) Token: 0x06002CC3 RID: 11459
		[DefaultValue("")]
		public abstract string ParameterName { get; set; }

		// Token: 0x1700079A RID: 1946
		// (get) Token: 0x06002CC4 RID: 11460 RVA: 0x00006D64 File Offset: 0x00004F64
		// (set) Token: 0x06002CC5 RID: 11461 RVA: 0x00007EED File Offset: 0x000060ED
		byte IDbDataParameter.Precision
		{
			get
			{
				return 0;
			}
			set
			{
			}
		}

		// Token: 0x1700079B RID: 1947
		// (get) Token: 0x06002CC6 RID: 11462 RVA: 0x00006D64 File Offset: 0x00004F64
		// (set) Token: 0x06002CC7 RID: 11463 RVA: 0x00007EED File Offset: 0x000060ED
		byte IDbDataParameter.Scale
		{
			get
			{
				return 0;
			}
			set
			{
			}
		}

		// Token: 0x1700079C RID: 1948
		// (get) Token: 0x06002CC8 RID: 11464 RVA: 0x000BEEBF File Offset: 0x000BD0BF
		// (set) Token: 0x06002CC9 RID: 11465 RVA: 0x000BEEC7 File Offset: 0x000BD0C7
		public virtual byte Precision
		{
			get
			{
				return ((IDbDataParameter)this).Precision;
			}
			set
			{
				((IDbDataParameter)this).Precision = value;
			}
		}

		// Token: 0x1700079D RID: 1949
		// (get) Token: 0x06002CCA RID: 11466 RVA: 0x000BEED0 File Offset: 0x000BD0D0
		// (set) Token: 0x06002CCB RID: 11467 RVA: 0x000BEED8 File Offset: 0x000BD0D8
		public virtual byte Scale
		{
			get
			{
				return ((IDbDataParameter)this).Scale;
			}
			set
			{
				((IDbDataParameter)this).Scale = value;
			}
		}

		// Token: 0x1700079E RID: 1950
		// (get) Token: 0x06002CCC RID: 11468
		// (set) Token: 0x06002CCD RID: 11469
		public abstract int Size { get; set; }

		// Token: 0x1700079F RID: 1951
		// (get) Token: 0x06002CCE RID: 11470
		// (set) Token: 0x06002CCF RID: 11471
		[DefaultValue("")]
		public abstract string SourceColumn { get; set; }

		// Token: 0x170007A0 RID: 1952
		// (get) Token: 0x06002CD0 RID: 11472
		// (set) Token: 0x06002CD1 RID: 11473
		[DefaultValue(false)]
		[RefreshProperties(RefreshProperties.All)]
		[EditorBrowsable(EditorBrowsableState.Advanced)]
		public abstract bool SourceColumnNullMapping { get; set; }

		// Token: 0x170007A1 RID: 1953
		// (get) Token: 0x06002CD2 RID: 11474 RVA: 0x000BEEE1 File Offset: 0x000BD0E1
		// (set) Token: 0x06002CD3 RID: 11475 RVA: 0x00007EED File Offset: 0x000060ED
		[DefaultValue(DataRowVersion.Current)]
		public virtual DataRowVersion SourceVersion
		{
			get
			{
				return DataRowVersion.Default;
			}
			set
			{
			}
		}

		// Token: 0x170007A2 RID: 1954
		// (get) Token: 0x06002CD4 RID: 11476
		// (set) Token: 0x06002CD5 RID: 11477
		[RefreshProperties(RefreshProperties.All)]
		[DefaultValue(null)]
		public abstract object Value { get; set; }
	}
}
