using System;

namespace System.ComponentModel.Design.Serialization
{
	// Token: 0x02000483 RID: 1155
	public abstract class DesignerLoader
	{
		// Token: 0x1700077C RID: 1916
		// (get) Token: 0x0600250A RID: 9482 RVA: 0x00003062 File Offset: 0x00001262
		public virtual bool Loading
		{
			get
			{
				return false;
			}
		}

		// Token: 0x0600250B RID: 9483
		public abstract void BeginLoad(IDesignerLoaderHost host);

		// Token: 0x0600250C RID: 9484
		public abstract void Dispose();

		// Token: 0x0600250D RID: 9485 RVA: 0x00003917 File Offset: 0x00001B17
		public virtual void Flush()
		{
		}
	}
}
