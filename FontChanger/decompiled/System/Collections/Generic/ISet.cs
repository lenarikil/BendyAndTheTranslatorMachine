using System;

namespace System.Collections.Generic
{
	// Token: 0x020004F1 RID: 1265
	public interface ISet<T> : ICollection<T>, IEnumerable<T>, IEnumerable
	{
		// Token: 0x0600295B RID: 10587
		bool Add(T item);

		// Token: 0x0600295C RID: 10588
		void UnionWith(IEnumerable<T> other);

		// Token: 0x0600295D RID: 10589
		void IntersectWith(IEnumerable<T> other);

		// Token: 0x0600295E RID: 10590
		void ExceptWith(IEnumerable<T> other);

		// Token: 0x0600295F RID: 10591
		void SymmetricExceptWith(IEnumerable<T> other);

		// Token: 0x06002960 RID: 10592
		bool IsSubsetOf(IEnumerable<T> other);

		// Token: 0x06002961 RID: 10593
		bool IsSupersetOf(IEnumerable<T> other);

		// Token: 0x06002962 RID: 10594
		bool IsProperSupersetOf(IEnumerable<T> other);

		// Token: 0x06002963 RID: 10595
		bool IsProperSubsetOf(IEnumerable<T> other);

		// Token: 0x06002964 RID: 10596
		bool Overlaps(IEnumerable<T> other);

		// Token: 0x06002965 RID: 10597
		bool SetEquals(IEnumerable<T> other);
	}
}
