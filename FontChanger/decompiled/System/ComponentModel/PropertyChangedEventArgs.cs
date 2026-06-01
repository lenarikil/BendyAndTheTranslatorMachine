using System;

namespace System.ComponentModel
{
	// Token: 0x02000403 RID: 1027
	public class PropertyChangedEventArgs : EventArgs
	{
		// Token: 0x06002149 RID: 8521 RVA: 0x00072188 File Offset: 0x00070388
		public PropertyChangedEventArgs(string propertyName)
		{
			this._propertyName = propertyName;
		}

		// Token: 0x170006D1 RID: 1745
		// (get) Token: 0x0600214A RID: 8522 RVA: 0x00072197 File Offset: 0x00070397
		public virtual string PropertyName
		{
			get
			{
				return this._propertyName;
			}
		}

		// Token: 0x04000FFC RID: 4092
		private readonly string _propertyName;
	}
}
