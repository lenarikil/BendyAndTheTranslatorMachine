using System;
using System.Collections;

namespace System.Data.SqlClient
{
	// Token: 0x020001AA RID: 426
	public sealed class SqlBulkCopyColumnMappingCollection : CollectionBase
	{
		// Token: 0x06001503 RID: 5379 RVA: 0x000604BA File Offset: 0x0005E6BA
		internal SqlBulkCopyColumnMappingCollection()
		{
		}

		// Token: 0x17000397 RID: 919
		// (get) Token: 0x06001504 RID: 5380 RVA: 0x000604C2 File Offset: 0x0005E6C2
		// (set) Token: 0x06001505 RID: 5381 RVA: 0x000604CA File Offset: 0x0005E6CA
		internal bool ReadOnly { get; set; }

		// Token: 0x17000398 RID: 920
		public SqlBulkCopyColumnMapping this[int index]
		{
			get
			{
				return (SqlBulkCopyColumnMapping)base.List[index];
			}
		}

		// Token: 0x06001507 RID: 5383 RVA: 0x000604E8 File Offset: 0x0005E6E8
		public SqlBulkCopyColumnMapping Add(SqlBulkCopyColumnMapping bulkCopyColumnMapping)
		{
			this.AssertWriteAccess();
			if ((string.IsNullOrEmpty(bulkCopyColumnMapping.SourceColumn) && bulkCopyColumnMapping.SourceOrdinal == -1) || (string.IsNullOrEmpty(bulkCopyColumnMapping.DestinationColumn) && bulkCopyColumnMapping.DestinationOrdinal == -1))
			{
				throw SQL.BulkLoadNonMatchingColumnMapping();
			}
			base.InnerList.Add(bulkCopyColumnMapping);
			return bulkCopyColumnMapping;
		}

		// Token: 0x06001508 RID: 5384 RVA: 0x0006053B File Offset: 0x0005E73B
		public SqlBulkCopyColumnMapping Add(string sourceColumn, string destinationColumn)
		{
			this.AssertWriteAccess();
			return this.Add(new SqlBulkCopyColumnMapping(sourceColumn, destinationColumn));
		}

		// Token: 0x06001509 RID: 5385 RVA: 0x00060550 File Offset: 0x0005E750
		public SqlBulkCopyColumnMapping Add(int sourceColumnIndex, string destinationColumn)
		{
			this.AssertWriteAccess();
			return this.Add(new SqlBulkCopyColumnMapping(sourceColumnIndex, destinationColumn));
		}

		// Token: 0x0600150A RID: 5386 RVA: 0x00060565 File Offset: 0x0005E765
		public SqlBulkCopyColumnMapping Add(string sourceColumn, int destinationColumnIndex)
		{
			this.AssertWriteAccess();
			return this.Add(new SqlBulkCopyColumnMapping(sourceColumn, destinationColumnIndex));
		}

		// Token: 0x0600150B RID: 5387 RVA: 0x0006057A File Offset: 0x0005E77A
		public SqlBulkCopyColumnMapping Add(int sourceColumnIndex, int destinationColumnIndex)
		{
			this.AssertWriteAccess();
			return this.Add(new SqlBulkCopyColumnMapping(sourceColumnIndex, destinationColumnIndex));
		}

		// Token: 0x0600150C RID: 5388 RVA: 0x0006058F File Offset: 0x0005E78F
		private void AssertWriteAccess()
		{
			if (this.ReadOnly)
			{
				throw SQL.BulkLoadMappingInaccessible();
			}
		}

		// Token: 0x0600150D RID: 5389 RVA: 0x0006059F File Offset: 0x0005E79F
		public new void Clear()
		{
			this.AssertWriteAccess();
			base.Clear();
		}

		// Token: 0x0600150E RID: 5390 RVA: 0x000605AD File Offset: 0x0005E7AD
		public bool Contains(SqlBulkCopyColumnMapping value)
		{
			return base.InnerList.Contains(value);
		}

		// Token: 0x0600150F RID: 5391 RVA: 0x000605BB File Offset: 0x0005E7BB
		public void CopyTo(SqlBulkCopyColumnMapping[] array, int index)
		{
			base.InnerList.CopyTo(array, index);
		}

		// Token: 0x06001510 RID: 5392 RVA: 0x000605CC File Offset: 0x0005E7CC
		internal void CreateDefaultMapping(int columnCount)
		{
			for (int i = 0; i < columnCount; i++)
			{
				base.InnerList.Add(new SqlBulkCopyColumnMapping(i, i));
			}
		}

		// Token: 0x06001511 RID: 5393 RVA: 0x000605F8 File Offset: 0x0005E7F8
		public int IndexOf(SqlBulkCopyColumnMapping value)
		{
			return base.InnerList.IndexOf(value);
		}

		// Token: 0x06001512 RID: 5394 RVA: 0x00060606 File Offset: 0x0005E806
		public void Insert(int index, SqlBulkCopyColumnMapping value)
		{
			this.AssertWriteAccess();
			base.InnerList.Insert(index, value);
		}

		// Token: 0x06001513 RID: 5395 RVA: 0x0006061B File Offset: 0x0005E81B
		public void Remove(SqlBulkCopyColumnMapping value)
		{
			this.AssertWriteAccess();
			base.InnerList.Remove(value);
		}

		// Token: 0x06001514 RID: 5396 RVA: 0x0006062F File Offset: 0x0005E82F
		public new void RemoveAt(int index)
		{
			this.AssertWriteAccess();
			base.RemoveAt(index);
		}

		// Token: 0x06001515 RID: 5397 RVA: 0x00060640 File Offset: 0x0005E840
		internal void ValidateCollection()
		{
			foreach (object obj in base.InnerList)
			{
				SqlBulkCopyColumnMapping sqlBulkCopyColumnMapping = (SqlBulkCopyColumnMapping)obj;
				SqlBulkCopyColumnMappingCollection.MappingSchema mappingSchema = ((sqlBulkCopyColumnMapping.SourceOrdinal != -1) ? ((sqlBulkCopyColumnMapping.DestinationOrdinal != -1) ? SqlBulkCopyColumnMappingCollection.MappingSchema.OrdinalsOrdinals : SqlBulkCopyColumnMappingCollection.MappingSchema.OrdinalsNames) : ((sqlBulkCopyColumnMapping.DestinationOrdinal != -1) ? SqlBulkCopyColumnMappingCollection.MappingSchema.NemesOrdinals : SqlBulkCopyColumnMappingCollection.MappingSchema.NamesNames));
				if (this._mappingSchema == SqlBulkCopyColumnMappingCollection.MappingSchema.Undefined)
				{
					this._mappingSchema = mappingSchema;
				}
				else if (this._mappingSchema != mappingSchema)
				{
					throw SQL.BulkLoadMappingsNamesOrOrdinalsOnly();
				}
			}
		}

		// Token: 0x04000D5D RID: 3421
		private SqlBulkCopyColumnMappingCollection.MappingSchema _mappingSchema;

		// Token: 0x020001AB RID: 427
		private enum MappingSchema
		{
			// Token: 0x04000D60 RID: 3424
			Undefined,
			// Token: 0x04000D61 RID: 3425
			NamesNames,
			// Token: 0x04000D62 RID: 3426
			NemesOrdinals,
			// Token: 0x04000D63 RID: 3427
			OrdinalsNames,
			// Token: 0x04000D64 RID: 3428
			OrdinalsOrdinals
		}
	}
}
