using System;
using System.Linq.Expressions;

namespace System.Dynamic
{
	// Token: 0x0200031B RID: 795
	public interface IDynamicMetaObjectProvider
	{
		// Token: 0x060017F7 RID: 6135
		DynamicMetaObject GetMetaObject(Expression parameter);
	}
}
