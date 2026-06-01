using System;
using System.Collections;
using Unity;

namespace System.Data
{
	// Token: 0x020000C2 RID: 194
	public sealed class DataRowCollection : InternalDataCollectionBase
	{
		// Token: 0x06000C03 RID: 3075 RVA: 0x00031FFC File Offset: 0x000301FC
		internal DataRowCollection(DataTable table)
		{
			this._list = new DataRowCollection.DataRowTree();
			base..ctor();
			this._table = table;
		}

		// Token: 0x1700020A RID: 522
		// (get) Token: 0x06000C04 RID: 3076 RVA: 0x00032016 File Offset: 0x00030216
		public override int Count
		{
			get
			{
				return this._list.Count;
			}
		}

		// Token: 0x1700020B RID: 523
		public DataRow this[int index]
		{
			get
			{
				return this._list[index];
			}
		}

		// Token: 0x06000C06 RID: 3078 RVA: 0x00032031 File Offset: 0x00030231
		public void Add(DataRow row)
		{
			this._table.AddRow(row, -1);
		}

		// Token: 0x06000C07 RID: 3079 RVA: 0x00032040 File Offset: 0x00030240
		public void InsertAt(DataRow row, int pos)
		{
			if (pos < 0)
			{
				throw ExceptionBuilder.RowInsertOutOfRange(pos);
			}
			if (pos >= this._list.Count)
			{
				this._table.AddRow(row, -1);
				return;
			}
			this._table.InsertRow(row, -1, pos);
		}

		// Token: 0x06000C08 RID: 3080 RVA: 0x00032078 File Offset: 0x00030278
		internal void DiffInsertAt(DataRow row, int pos)
		{
			if (pos < 0 || pos == this._list.Count)
			{
				this._table.AddRow(row, (pos > -1) ? (pos + 1) : (-1));
				return;
			}
			if (this._table.NestedParentRelations.Length == 0)
			{
				this._table.InsertRow(row, pos + 1, (pos > this._list.Count) ? (-1) : pos);
				return;
			}
			if (pos >= this._list.Count)
			{
				while (pos > this._list.Count)
				{
					this._list.Add(null);
					this._nullInList++;
				}
				this._table.AddRow(row, pos + 1);
				return;
			}
			if (this._list[pos] != null)
			{
				throw ExceptionBuilder.RowInsertTwice(pos, this._table.TableName);
			}
			this._list.RemoveAt(pos);
			this._nullInList--;
			this._table.InsertRow(row, pos + 1, pos);
		}

		// Token: 0x06000C09 RID: 3081 RVA: 0x00032172 File Offset: 0x00030372
		public int IndexOf(DataRow row)
		{
			if (row != null && row.Table == this._table && (row.RBTreeNodeId != 0 || row.RowState != DataRowState.Detached))
			{
				return this._list.IndexOf(row.RBTreeNodeId, row);
			}
			return -1;
		}

		// Token: 0x06000C0A RID: 3082 RVA: 0x000321AC File Offset: 0x000303AC
		internal DataRow AddWithColumnEvents(params object[] values)
		{
			DataRow dataRow = this._table.NewRow(-1);
			dataRow.ItemArray = values;
			this._table.AddRow(dataRow, -1);
			return dataRow;
		}

		// Token: 0x06000C0B RID: 3083 RVA: 0x000321DC File Offset: 0x000303DC
		public DataRow Add(params object[] values)
		{
			int num = this._table.NewRecordFromArray(values);
			DataRow dataRow = this._table.NewRow(num);
			this._table.AddRow(dataRow, -1);
			return dataRow;
		}

		// Token: 0x06000C0C RID: 3084 RVA: 0x00032211 File Offset: 0x00030411
		internal void ArrayAdd(DataRow row)
		{
			row.RBTreeNodeId = this._list.Add(row);
		}

		// Token: 0x06000C0D RID: 3085 RVA: 0x00032225 File Offset: 0x00030425
		internal void ArrayInsert(DataRow row, int pos)
		{
			row.RBTreeNodeId = this._list.Insert(pos, row);
		}

		// Token: 0x06000C0E RID: 3086 RVA: 0x0003223A File Offset: 0x0003043A
		internal void ArrayClear()
		{
			this._list.Clear();
		}

		// Token: 0x06000C0F RID: 3087 RVA: 0x00032247 File Offset: 0x00030447
		internal void ArrayRemove(DataRow row)
		{
			if (row.RBTreeNodeId == 0)
			{
				throw ExceptionBuilder.InternalRBTreeError(RBTreeError.AttachedNodeWithZerorbTreeNodeId);
			}
			this._list.RBDelete(row.RBTreeNodeId);
			row.RBTreeNodeId = 0;
		}

		// Token: 0x06000C10 RID: 3088 RVA: 0x00032272 File Offset: 0x00030472
		public DataRow Find(object key)
		{
			return this._table.FindByPrimaryKey(key);
		}

		// Token: 0x06000C11 RID: 3089 RVA: 0x00032280 File Offset: 0x00030480
		public DataRow Find(object[] keys)
		{
			return this._table.FindByPrimaryKey(keys);
		}

		// Token: 0x06000C12 RID: 3090 RVA: 0x0003228E File Offset: 0x0003048E
		public void Clear()
		{
			this._table.Clear(false);
		}

		// Token: 0x06000C13 RID: 3091 RVA: 0x0003229C File Offset: 0x0003049C
		public bool Contains(object key)
		{
			return this._table.FindByPrimaryKey(key) != null;
		}

		// Token: 0x06000C14 RID: 3092 RVA: 0x000322AD File Offset: 0x000304AD
		public bool Contains(object[] keys)
		{
			return this._table.FindByPrimaryKey(keys) != null;
		}

		// Token: 0x06000C15 RID: 3093 RVA: 0x000322BE File Offset: 0x000304BE
		public override void CopyTo(Array ar, int index)
		{
			this._list.CopyTo(ar, index);
		}

		// Token: 0x06000C16 RID: 3094 RVA: 0x000322CD File Offset: 0x000304CD
		public void CopyTo(DataRow[] array, int index)
		{
			this._list.CopyTo(array, index);
		}

		// Token: 0x06000C17 RID: 3095 RVA: 0x000322DC File Offset: 0x000304DC
		public override IEnumerator GetEnumerator()
		{
			return this._list.GetEnumerator();
		}

		// Token: 0x06000C18 RID: 3096 RVA: 0x000322EC File Offset: 0x000304EC
		public void Remove(DataRow row)
		{
			if (row == null || row.Table != this._table || -1L == row.rowID)
			{
				throw ExceptionBuilder.RowOutOfRange();
			}
			if (row.RowState != DataRowState.Deleted && row.RowState != DataRowState.Detached)
			{
				row.Delete();
			}
			if (row.RowState != DataRowState.Detached)
			{
				row.AcceptChanges();
			}
		}

		// Token: 0x06000C19 RID: 3097 RVA: 0x00032341 File Offset: 0x00030541
		public void RemoveAt(int index)
		{
			this.Remove(this[index]);
		}

		// Token: 0x06000C1A RID: 3098 RVA: 0x000108A6 File Offset: 0x0000EAA6
		internal DataRowCollection()
		{
			global::Unity.ThrowStub.ThrowNotSupportedException();
		}

		// Token: 0x040007E5 RID: 2021
		private readonly DataTable _table;

		// Token: 0x040007E6 RID: 2022
		private readonly DataRowCollection.DataRowTree _list;

		// Token: 0x040007E7 RID: 2023
		internal int _nullInList;

		// Token: 0x020000C3 RID: 195
		private sealed class DataRowTree : RBTree<DataRow>
		{
			// Token: 0x06000C1B RID: 3099 RVA: 0x00032350 File Offset: 0x00030550
			internal DataRowTree()
				: base(TreeAccessMethod.INDEX_ONLY)
			{
			}

			// Token: 0x06000C1C RID: 3100 RVA: 0x00032359 File Offset: 0x00030559
			protected override int CompareNode(DataRow record1, DataRow record2)
			{
				throw ExceptionBuilder.InternalRBTreeError(RBTreeError.CompareNodeInDataRowTree);
			}

			// Token: 0x06000C1D RID: 3101 RVA: 0x00032362 File Offset: 0x00030562
			protected override int CompareSateliteTreeNode(DataRow record1, DataRow record2)
			{
				throw ExceptionBuilder.InternalRBTreeError(RBTreeError.CompareSateliteTreeNodeInDataRowTree);
			}
		}
	}
}
