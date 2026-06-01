using System;
using System.Collections;
using System.Collections.Generic;

namespace System.Linq
{
	// Token: 0x02000075 RID: 117
	public interface IQueryable<out T> : IEnumerable<T>, IEnumerable, IQueryable
	{
	}
}
