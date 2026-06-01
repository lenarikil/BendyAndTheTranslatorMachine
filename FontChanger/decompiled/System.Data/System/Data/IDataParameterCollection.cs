using System;
using System.Collections;

namespace System.Data
{
	// Token: 0x02000100 RID: 256
	public interface IDataParameterCollection : IList, ICollection, IEnumerable
	{
		// Token: 0x17000296 RID: 662
		object this[string parameterName] { get; set; }

		// Token: 0x06000F22 RID: 3874
		bool Contains(string parameterName);

		// Token: 0x06000F23 RID: 3875
		int IndexOf(string parameterName);

		// Token: 0x06000F24 RID: 3876
		void RemoveAt(string parameterName);
	}
}
