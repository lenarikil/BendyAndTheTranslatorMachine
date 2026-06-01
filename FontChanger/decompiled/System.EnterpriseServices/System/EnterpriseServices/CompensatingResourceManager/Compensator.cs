using System;

namespace System.EnterpriseServices.CompensatingResourceManager
{
	// Token: 0x02000073 RID: 115
	public class Compensator : ServicedComponent
	{
		// Token: 0x060001C7 RID: 455 RVA: 0x00002794 File Offset: 0x00000994
		[MonoTODO]
		public Compensator()
		{
			throw new NotImplementedException();
		}

		// Token: 0x17000074 RID: 116
		// (get) Token: 0x060001C8 RID: 456 RVA: 0x00002085 File Offset: 0x00000285
		public Clerk Clerk
		{
			[MonoTODO]
			get
			{
				throw new NotImplementedException();
			}
		}

		// Token: 0x060001C9 RID: 457 RVA: 0x00002085 File Offset: 0x00000285
		[MonoTODO]
		public virtual bool AbortRecord(LogRecord rec)
		{
			throw new NotImplementedException();
		}

		// Token: 0x060001CA RID: 458 RVA: 0x00002085 File Offset: 0x00000285
		[MonoTODO]
		public virtual void BeginAbort(bool fRecovery)
		{
			throw new NotImplementedException();
		}

		// Token: 0x060001CB RID: 459 RVA: 0x00002085 File Offset: 0x00000285
		[MonoTODO]
		public virtual void BeginCommit(bool fRecovery)
		{
			throw new NotImplementedException();
		}

		// Token: 0x060001CC RID: 460 RVA: 0x00002085 File Offset: 0x00000285
		[MonoTODO]
		public virtual void BeginPrepare()
		{
			throw new NotImplementedException();
		}

		// Token: 0x060001CD RID: 461 RVA: 0x00002085 File Offset: 0x00000285
		[MonoTODO]
		public virtual bool CommitRecord(LogRecord rec)
		{
			throw new NotImplementedException();
		}

		// Token: 0x060001CE RID: 462 RVA: 0x00002085 File Offset: 0x00000285
		[MonoTODO]
		public virtual void EndAbort()
		{
			throw new NotImplementedException();
		}

		// Token: 0x060001CF RID: 463 RVA: 0x00002085 File Offset: 0x00000285
		[MonoTODO]
		public virtual void EndCommit()
		{
			throw new NotImplementedException();
		}

		// Token: 0x060001D0 RID: 464 RVA: 0x00002085 File Offset: 0x00000285
		[MonoTODO]
		public virtual bool EndPrepare()
		{
			throw new NotImplementedException();
		}

		// Token: 0x060001D1 RID: 465 RVA: 0x00002085 File Offset: 0x00000285
		[MonoTODO]
		public virtual bool PrepareRecord(LogRecord rec)
		{
			throw new NotImplementedException();
		}
	}
}
