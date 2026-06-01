using System;
using System.Collections;
using System.Runtime.InteropServices;

namespace System.EnterpriseServices
{
	// Token: 0x02000035 RID: 53
	[AttributeUsage(AttributeTargets.Class)]
	[ComVisible(false)]
	public sealed class ObjectPoolingAttribute : Attribute, IConfigurationAttribute
	{
		// Token: 0x060000A1 RID: 161 RVA: 0x000023FC File Offset: 0x000005FC
		public ObjectPoolingAttribute()
			: this(true)
		{
		}

		// Token: 0x060000A2 RID: 162 RVA: 0x00002405 File Offset: 0x00000605
		public ObjectPoolingAttribute(bool enable)
		{
			this.enabled = enable;
		}

		// Token: 0x060000A3 RID: 163 RVA: 0x00002414 File Offset: 0x00000614
		public ObjectPoolingAttribute(int minPoolSize, int maxPoolSize)
			: this(true, minPoolSize, maxPoolSize)
		{
		}

		// Token: 0x060000A4 RID: 164 RVA: 0x0000241F File Offset: 0x0000061F
		public ObjectPoolingAttribute(bool enable, int minPoolSize, int maxPoolSize)
		{
			this.enabled = enable;
			this.minPoolSize = minPoolSize;
			this.maxPoolSize = maxPoolSize;
		}

		// Token: 0x1700002E RID: 46
		// (get) Token: 0x060000A5 RID: 165 RVA: 0x0000243C File Offset: 0x0000063C
		// (set) Token: 0x060000A6 RID: 166 RVA: 0x00002444 File Offset: 0x00000644
		public int CreationTimeout
		{
			get
			{
				return this.creationTimeout;
			}
			set
			{
				this.creationTimeout = value;
			}
		}

		// Token: 0x1700002F RID: 47
		// (get) Token: 0x060000A7 RID: 167 RVA: 0x0000244D File Offset: 0x0000064D
		// (set) Token: 0x060000A8 RID: 168 RVA: 0x00002455 File Offset: 0x00000655
		public bool Enabled
		{
			get
			{
				return this.enabled;
			}
			set
			{
				this.enabled = value;
			}
		}

		// Token: 0x17000030 RID: 48
		// (get) Token: 0x060000A9 RID: 169 RVA: 0x0000245E File Offset: 0x0000065E
		// (set) Token: 0x060000AA RID: 170 RVA: 0x00002466 File Offset: 0x00000666
		public int MaxPoolSize
		{
			get
			{
				return this.maxPoolSize;
			}
			set
			{
				this.maxPoolSize = value;
			}
		}

		// Token: 0x17000031 RID: 49
		// (get) Token: 0x060000AB RID: 171 RVA: 0x0000246F File Offset: 0x0000066F
		// (set) Token: 0x060000AC RID: 172 RVA: 0x00002477 File Offset: 0x00000677
		public int MinPoolSize
		{
			get
			{
				return this.minPoolSize;
			}
			set
			{
				this.minPoolSize = value;
			}
		}

		// Token: 0x060000AD RID: 173 RVA: 0x00002085 File Offset: 0x00000285
		[MonoTODO]
		public bool AfterSaveChanges(Hashtable info)
		{
			throw new NotImplementedException();
		}

		// Token: 0x060000AE RID: 174 RVA: 0x00002085 File Offset: 0x00000285
		[MonoTODO]
		public bool Apply(Hashtable info)
		{
			throw new NotImplementedException();
		}

		// Token: 0x060000AF RID: 175 RVA: 0x00002085 File Offset: 0x00000285
		[MonoTODO]
		public bool IsValidTarget(string s)
		{
			throw new NotImplementedException();
		}

		// Token: 0x0400006F RID: 111
		private int creationTimeout;

		// Token: 0x04000070 RID: 112
		private bool enabled;

		// Token: 0x04000071 RID: 113
		private int minPoolSize;

		// Token: 0x04000072 RID: 114
		private int maxPoolSize;
	}
}
