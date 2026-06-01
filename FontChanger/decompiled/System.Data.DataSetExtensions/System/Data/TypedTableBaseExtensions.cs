using System;
using System.Collections.Generic;

namespace System.Data
{
	// Token: 0x02000012 RID: 18
	public static class TypedTableBaseExtensions
	{
		// Token: 0x0600005D RID: 93 RVA: 0x000031DB File Offset: 0x000013DB
		public static EnumerableRowCollection<TRow> Where<TRow>(this TypedTableBase<TRow> source, Func<TRow, bool> predicate) where TRow : DataRow
		{
			DataSetUtil.CheckArgumentNull<TypedTableBase<TRow>>(source, "source");
			return new EnumerableRowCollection<TRow>(source).Where<TRow>(predicate);
		}

		// Token: 0x0600005E RID: 94 RVA: 0x000031F4 File Offset: 0x000013F4
		public static OrderedEnumerableRowCollection<TRow> OrderBy<TRow, TKey>(this TypedTableBase<TRow> source, Func<TRow, TKey> keySelector) where TRow : DataRow
		{
			DataSetUtil.CheckArgumentNull<TypedTableBase<TRow>>(source, "source");
			return new EnumerableRowCollection<TRow>(source).OrderBy<TRow, TKey>(keySelector);
		}

		// Token: 0x0600005F RID: 95 RVA: 0x0000320D File Offset: 0x0000140D
		public static OrderedEnumerableRowCollection<TRow> OrderBy<TRow, TKey>(this TypedTableBase<TRow> source, Func<TRow, TKey> keySelector, IComparer<TKey> comparer) where TRow : DataRow
		{
			DataSetUtil.CheckArgumentNull<TypedTableBase<TRow>>(source, "source");
			return new EnumerableRowCollection<TRow>(source).OrderBy<TRow, TKey>(keySelector, comparer);
		}

		// Token: 0x06000060 RID: 96 RVA: 0x00003227 File Offset: 0x00001427
		public static OrderedEnumerableRowCollection<TRow> OrderByDescending<TRow, TKey>(this TypedTableBase<TRow> source, Func<TRow, TKey> keySelector) where TRow : DataRow
		{
			DataSetUtil.CheckArgumentNull<TypedTableBase<TRow>>(source, "source");
			return new EnumerableRowCollection<TRow>(source).OrderByDescending<TRow, TKey>(keySelector);
		}

		// Token: 0x06000061 RID: 97 RVA: 0x00003240 File Offset: 0x00001440
		public static OrderedEnumerableRowCollection<TRow> OrderByDescending<TRow, TKey>(this TypedTableBase<TRow> source, Func<TRow, TKey> keySelector, IComparer<TKey> comparer) where TRow : DataRow
		{
			DataSetUtil.CheckArgumentNull<TypedTableBase<TRow>>(source, "source");
			return new EnumerableRowCollection<TRow>(source).OrderByDescending<TRow, TKey>(keySelector, comparer);
		}

		// Token: 0x06000062 RID: 98 RVA: 0x0000325A File Offset: 0x0000145A
		public static EnumerableRowCollection<S> Select<TRow, S>(this TypedTableBase<TRow> source, Func<TRow, S> selector) where TRow : DataRow
		{
			DataSetUtil.CheckArgumentNull<TypedTableBase<TRow>>(source, "source");
			return new EnumerableRowCollection<TRow>(source).Select<TRow, S>(selector);
		}

		// Token: 0x06000063 RID: 99 RVA: 0x00003273 File Offset: 0x00001473
		public static EnumerableRowCollection<TRow> AsEnumerable<TRow>(this TypedTableBase<TRow> source) where TRow : DataRow
		{
			DataSetUtil.CheckArgumentNull<TypedTableBase<TRow>>(source, "source");
			return new EnumerableRowCollection<TRow>(source);
		}

		// Token: 0x06000064 RID: 100 RVA: 0x00003288 File Offset: 0x00001488
		public static TRow ElementAtOrDefault<TRow>(this TypedTableBase<TRow> source, int index) where TRow : DataRow
		{
			if (index >= 0 && index < source.Rows.Count)
			{
				return (TRow)((object)source.Rows[index]);
			}
			return default(TRow);
		}
	}
}
