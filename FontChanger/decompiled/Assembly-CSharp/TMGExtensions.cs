using System;
using System.Collections.Generic;
using UnityEngine;

// Token: 0x0200020D RID: 525
public static class TMGExtensions
{
	// Token: 0x06001622 RID: 5666 RVA: 0x00077B24 File Offset: 0x00075D24
	public static int ParseInt(this string value)
	{
		int num = 0;
		foreach (char c in value)
		{
			num = 10 * num + (int)char.GetNumericValue(c);
		}
		return num;
	}

	// Token: 0x06001623 RID: 5667 RVA: 0x00077B5C File Offset: 0x00075D5C
	public static void Shuffle<T>(this IList<T> list)
	{
		Random random = new Random();
		int i = list.Count;
		while (i > 1)
		{
			i--;
			int num = random.Next(i + 1);
			T t = list[num];
			list[num] = list[i];
			list[i] = t;
		}
	}

	// Token: 0x06001624 RID: 5668 RVA: 0x00077BA8 File Offset: 0x00075DA8
	public static T RandomItem<T>(this IList<T> list)
	{
		if (list.Count == 0)
		{
			throw new IndexOutOfRangeException("Cannot select a random item from an empty list");
		}
		return list[Random.Range(0, list.Count)];
	}

	// Token: 0x06001625 RID: 5669 RVA: 0x00077BD0 File Offset: 0x00075DD0
	public static T RemoveRandom<T>(this IList<T> list)
	{
		if (list.Count == 0)
		{
			throw new IndexOutOfRangeException("Cannot remove a random item from an empty list");
		}
		int num = Random.Range(0, list.Count);
		T t = list[num];
		list.RemoveAt(num);
		return t;
	}

	// Token: 0x06001626 RID: 5670 RVA: 0x00077C0B File Offset: 0x00075E0B
	public static void Send(this EventHandler handler, object sender)
	{
		if (handler != null)
		{
			handler(sender, EventArgs.Empty);
		}
	}
}
