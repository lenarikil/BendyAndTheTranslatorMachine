using System;

namespace I2.Loc
{
	// Token: 0x0200049A RID: 1178
	[Serializable]
	public class LanguageData
	{
		// Token: 0x06002678 RID: 9848 RVA: 0x000F4840 File Offset: 0x000F2A40
		public bool IsEnabled()
		{
			return (this.Flags & 1) == 0;
		}

		// Token: 0x06002679 RID: 9849 RVA: 0x000F484D File Offset: 0x000F2A4D
		public void SetEnabled(bool bEnabled)
		{
			if (bEnabled)
			{
				this.Flags = (byte)((int)this.Flags & -2);
				return;
			}
			this.Flags |= 1;
		}

		// Token: 0x0600267A RID: 9850 RVA: 0x000F4872 File Offset: 0x000F2A72
		public bool IsLoaded()
		{
			return (this.Flags & 4) == 0;
		}

		// Token: 0x0600267B RID: 9851 RVA: 0x000F487F File Offset: 0x000F2A7F
		public bool CanBeUnloaded()
		{
			return (this.Flags & 2) == 0;
		}

		// Token: 0x0600267C RID: 9852 RVA: 0x000F488C File Offset: 0x000F2A8C
		public void SetLoaded(bool loaded)
		{
			if (loaded)
			{
				this.Flags = (byte)((int)this.Flags & -5);
				return;
			}
			this.Flags |= 4;
		}

		// Token: 0x0600267D RID: 9853 RVA: 0x000F48B1 File Offset: 0x000F2AB1
		public void SetCanBeUnLoaded(bool allowUnloading)
		{
			if (allowUnloading)
			{
				this.Flags = (byte)((int)this.Flags & -3);
				return;
			}
			this.Flags |= 2;
		}

		// Token: 0x04001EF6 RID: 7926
		public string Name;

		// Token: 0x04001EF7 RID: 7927
		public string Code;

		// Token: 0x04001EF8 RID: 7928
		public byte Flags;

		// Token: 0x04001EF9 RID: 7929
		[NonSerialized]
		public bool Compressed;
	}
}
