using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;

namespace System.Data
{
	// Token: 0x02000011 RID: 17
	[Serializable]
	public abstract class TypedTableBase<T> : DataTable, IEnumerable<T>, IEnumerable where T : DataRow
	{
		// Token: 0x06000058 RID: 88 RVA: 0x000031A2 File Offset: 0x000013A2
		protected TypedTableBase()
		{
		}

		// Token: 0x06000059 RID: 89 RVA: 0x000031AA File Offset: 0x000013AA
		protected TypedTableBase(SerializationInfo info, StreamingContext context)
			: base(info, context)
		{
		}

		// Token: 0x0600005A RID: 90 RVA: 0x000031B4 File Offset: 0x000013B4
		public IEnumerator<T> GetEnumerator()
		{
			return base.Rows.Cast<T>().GetEnumerator();
		}

		// Token: 0x0600005B RID: 91 RVA: 0x000031C6 File Offset: 0x000013C6
		IEnumerator IEnumerable.GetEnumerator()
		{
			return this.GetEnumerator();
		}

		// Token: 0x0600005C RID: 92 RVA: 0x000031CE File Offset: 0x000013CE
		public EnumerableRowCollection<TResult> Cast<TResult>()
		{
			return new EnumerableRowCollection<T>(this).Cast<TResult>();
		}
	}
}
