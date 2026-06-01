using System;

namespace System.ComponentModel.Design
{
	// Token: 0x0200045F RID: 1119
	public interface IDictionaryService
	{
		// Token: 0x06002442 RID: 9282
		object GetKey(object value);

		// Token: 0x06002443 RID: 9283
		object GetValue(object key);

		// Token: 0x06002444 RID: 9284
		void SetValue(object key, object value);
	}
}
