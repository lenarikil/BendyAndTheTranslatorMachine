using System;
using System.Collections.Generic;
using System.Linq;

namespace System.Data
{
	// Token: 0x0200000D RID: 13
	public static class EnumerableRowCollectionExtensions
	{
		// Token: 0x06000041 RID: 65 RVA: 0x00002BE1 File Offset: 0x00000DE1
		public static EnumerableRowCollection<TRow> Where<TRow>(this EnumerableRowCollection<TRow> source, Func<TRow, bool> predicate)
		{
			EnumerableRowCollection<TRow> enumerableRowCollection = new EnumerableRowCollection<TRow>(source, source.Where<TRow>(predicate), null);
			enumerableRowCollection.AddPredicate(predicate);
			return enumerableRowCollection;
		}

		// Token: 0x06000042 RID: 66 RVA: 0x00002BF8 File Offset: 0x00000DF8
		public static OrderedEnumerableRowCollection<TRow> OrderBy<TRow, TKey>(this EnumerableRowCollection<TRow> source, Func<TRow, TKey> keySelector)
		{
			IEnumerable<TRow> enumerable = source.OrderBy<TRow, TKey>(keySelector);
			OrderedEnumerableRowCollection<TRow> orderedEnumerableRowCollection = new OrderedEnumerableRowCollection<TRow>(source, enumerable);
			orderedEnumerableRowCollection.AddSortExpression<TKey>(keySelector, false, true);
			return orderedEnumerableRowCollection;
		}

		// Token: 0x06000043 RID: 67 RVA: 0x00002C20 File Offset: 0x00000E20
		public static OrderedEnumerableRowCollection<TRow> OrderBy<TRow, TKey>(this EnumerableRowCollection<TRow> source, Func<TRow, TKey> keySelector, IComparer<TKey> comparer)
		{
			IEnumerable<TRow> enumerable = source.OrderBy<TRow, TKey>(keySelector, comparer);
			OrderedEnumerableRowCollection<TRow> orderedEnumerableRowCollection = new OrderedEnumerableRowCollection<TRow>(source, enumerable);
			orderedEnumerableRowCollection.AddSortExpression<TKey>(keySelector, comparer, false, true);
			return orderedEnumerableRowCollection;
		}

		// Token: 0x06000044 RID: 68 RVA: 0x00002C48 File Offset: 0x00000E48
		public static OrderedEnumerableRowCollection<TRow> OrderByDescending<TRow, TKey>(this EnumerableRowCollection<TRow> source, Func<TRow, TKey> keySelector)
		{
			IEnumerable<TRow> enumerable = source.OrderByDescending<TRow, TKey>(keySelector);
			OrderedEnumerableRowCollection<TRow> orderedEnumerableRowCollection = new OrderedEnumerableRowCollection<TRow>(source, enumerable);
			orderedEnumerableRowCollection.AddSortExpression<TKey>(keySelector, true, true);
			return orderedEnumerableRowCollection;
		}

		// Token: 0x06000045 RID: 69 RVA: 0x00002C70 File Offset: 0x00000E70
		public static OrderedEnumerableRowCollection<TRow> OrderByDescending<TRow, TKey>(this EnumerableRowCollection<TRow> source, Func<TRow, TKey> keySelector, IComparer<TKey> comparer)
		{
			IEnumerable<TRow> enumerable = source.OrderByDescending<TRow, TKey>(keySelector, comparer);
			OrderedEnumerableRowCollection<TRow> orderedEnumerableRowCollection = new OrderedEnumerableRowCollection<TRow>(source, enumerable);
			orderedEnumerableRowCollection.AddSortExpression<TKey>(keySelector, comparer, true, true);
			return orderedEnumerableRowCollection;
		}

		// Token: 0x06000046 RID: 70 RVA: 0x00002C98 File Offset: 0x00000E98
		public static OrderedEnumerableRowCollection<TRow> ThenBy<TRow, TKey>(this OrderedEnumerableRowCollection<TRow> source, Func<TRow, TKey> keySelector)
		{
			IEnumerable<TRow> enumerable = ((IOrderedEnumerable<TRow>)source.EnumerableRows).ThenBy<TRow, TKey>(keySelector);
			OrderedEnumerableRowCollection<TRow> orderedEnumerableRowCollection = new OrderedEnumerableRowCollection<TRow>(source, enumerable);
			orderedEnumerableRowCollection.AddSortExpression<TKey>(keySelector, false, false);
			return orderedEnumerableRowCollection;
		}

		// Token: 0x06000047 RID: 71 RVA: 0x00002CC8 File Offset: 0x00000EC8
		public static OrderedEnumerableRowCollection<TRow> ThenBy<TRow, TKey>(this OrderedEnumerableRowCollection<TRow> source, Func<TRow, TKey> keySelector, IComparer<TKey> comparer)
		{
			IEnumerable<TRow> enumerable = ((IOrderedEnumerable<TRow>)source.EnumerableRows).ThenBy<TRow, TKey>(keySelector, comparer);
			OrderedEnumerableRowCollection<TRow> orderedEnumerableRowCollection = new OrderedEnumerableRowCollection<TRow>(source, enumerable);
			orderedEnumerableRowCollection.AddSortExpression<TKey>(keySelector, comparer, false, false);
			return orderedEnumerableRowCollection;
		}

		// Token: 0x06000048 RID: 72 RVA: 0x00002CFC File Offset: 0x00000EFC
		public static OrderedEnumerableRowCollection<TRow> ThenByDescending<TRow, TKey>(this OrderedEnumerableRowCollection<TRow> source, Func<TRow, TKey> keySelector)
		{
			IEnumerable<TRow> enumerable = ((IOrderedEnumerable<TRow>)source.EnumerableRows).ThenByDescending<TRow, TKey>(keySelector);
			OrderedEnumerableRowCollection<TRow> orderedEnumerableRowCollection = new OrderedEnumerableRowCollection<TRow>(source, enumerable);
			orderedEnumerableRowCollection.AddSortExpression<TKey>(keySelector, true, false);
			return orderedEnumerableRowCollection;
		}

		// Token: 0x06000049 RID: 73 RVA: 0x00002D2C File Offset: 0x00000F2C
		public static OrderedEnumerableRowCollection<TRow> ThenByDescending<TRow, TKey>(this OrderedEnumerableRowCollection<TRow> source, Func<TRow, TKey> keySelector, IComparer<TKey> comparer)
		{
			IEnumerable<TRow> enumerable = ((IOrderedEnumerable<TRow>)source.EnumerableRows).ThenByDescending<TRow, TKey>(keySelector, comparer);
			OrderedEnumerableRowCollection<TRow> orderedEnumerableRowCollection = new OrderedEnumerableRowCollection<TRow>(source, enumerable);
			orderedEnumerableRowCollection.AddSortExpression<TKey>(keySelector, comparer, true, false);
			return orderedEnumerableRowCollection;
		}

		// Token: 0x0600004A RID: 74 RVA: 0x00002D60 File Offset: 0x00000F60
		public static EnumerableRowCollection<S> Select<TRow, S>(this EnumerableRowCollection<TRow> source, Func<TRow, S> selector)
		{
			IEnumerable<S> enumerable = source.Select<TRow, S>(selector);
			return new EnumerableRowCollection<S>(source as EnumerableRowCollection<S>, enumerable, selector as Func<S, S>);
		}

		// Token: 0x0600004B RID: 75 RVA: 0x00002D88 File Offset: 0x00000F88
		public static EnumerableRowCollection<TResult> Cast<TResult>(this EnumerableRowCollection source)
		{
			if (source != null && source.ElementType.Equals(typeof(TResult)))
			{
				return (EnumerableRowCollection<TResult>)source;
			}
			return new EnumerableRowCollection<TResult>(source.Cast<TResult>(), typeof(TResult).IsAssignableFrom(source.ElementType) && typeof(DataRow).IsAssignableFrom(typeof(TResult)), source.Table);
		}
	}
}
