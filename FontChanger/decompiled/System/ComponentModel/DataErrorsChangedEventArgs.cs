using System;

namespace System.ComponentModel
{
	// Token: 0x020003FF RID: 1023
	public class DataErrorsChangedEventArgs : EventArgs
	{
		// Token: 0x0600213F RID: 8511 RVA: 0x00072171 File Offset: 0x00070371
		public DataErrorsChangedEventArgs(string propertyName)
		{
			this._propertyName = propertyName;
		}

		// Token: 0x170006CF RID: 1743
		// (get) Token: 0x06002140 RID: 8512 RVA: 0x00072180 File Offset: 0x00070380
		public virtual string PropertyName
		{
			get
			{
				return this._propertyName;
			}
		}

		// Token: 0x04000FFB RID: 4091
		private readonly string _propertyName;
	}
}
