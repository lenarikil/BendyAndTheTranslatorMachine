using System;
using System.Collections;

namespace System.Diagnostics
{
	// Token: 0x02000244 RID: 580
	public class ProcessModuleCollection : ReadOnlyCollectionBase
	{
		// Token: 0x060011CD RID: 4557 RVA: 0x0004DD52 File Offset: 0x0004BF52
		protected ProcessModuleCollection()
		{
		}

		// Token: 0x060011CE RID: 4558 RVA: 0x0004DD5A File Offset: 0x0004BF5A
		public ProcessModuleCollection(ProcessModule[] processModules)
		{
			base.InnerList.AddRange(processModules);
		}

		// Token: 0x17000320 RID: 800
		public ProcessModule this[int index]
		{
			get
			{
				return (ProcessModule)base.InnerList[index];
			}
		}

		// Token: 0x060011D0 RID: 4560 RVA: 0x0004DD81 File Offset: 0x0004BF81
		public int IndexOf(ProcessModule module)
		{
			return base.InnerList.IndexOf(module);
		}

		// Token: 0x060011D1 RID: 4561 RVA: 0x0004DD8F File Offset: 0x0004BF8F
		public bool Contains(ProcessModule module)
		{
			return base.InnerList.Contains(module);
		}

		// Token: 0x060011D2 RID: 4562 RVA: 0x0004DD9D File Offset: 0x0004BF9D
		public void CopyTo(ProcessModule[] array, int index)
		{
			base.InnerList.CopyTo(array, index);
		}
	}
}
