using System;
using System.Collections.Generic;

// Token: 0x02000028 RID: 40
public static class ListsExtensionMethods
{
	// Token: 0x0600014E RID: 334 RVA: 0x000077D4 File Offset: 0x000059D4
	public static void RemoveRange<T>(this List<T> list, IEnumerable<T> collection)
	{
		using (IEnumerator<T> enumerator = collection.GetEnumerator())
		{
			while (enumerator.MoveNext())
			{
				T item = enumerator.Current;
				list.RemoveAll((T x) => x.Equals(item));
			}
		}
	}

	// Token: 0x0600014F RID: 335 RVA: 0x00007834 File Offset: 0x00005A34
	public static void RemoveRange<T>(this HashSet<T> hash, IEnumerable<T> collection)
	{
		foreach (T t in collection)
		{
			hash.Remove(t);
		}
	}

	// Token: 0x06000150 RID: 336 RVA: 0x00007880 File Offset: 0x00005A80
	public static void AddRange<T>(this HashSet<T> hash, IEnumerable<T> collection)
	{
		foreach (T t in collection)
		{
			hash.Add(t);
		}
	}

	// Token: 0x06000151 RID: 337 RVA: 0x000078CC File Offset: 0x00005ACC
	public static void ForEach<T>(this T[] array, Action<T> action)
	{
		foreach (T t in array)
		{
			action(t);
		}
	}

	// Token: 0x06000152 RID: 338 RVA: 0x000078F8 File Offset: 0x00005AF8
	public static void ForEach<T>(this HashSet<T> array, Action<T> action)
	{
		foreach (T t in array)
		{
			action(t);
		}
	}
}
