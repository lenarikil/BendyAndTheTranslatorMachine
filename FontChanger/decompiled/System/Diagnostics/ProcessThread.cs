using System;
using System.ComponentModel;

namespace System.Diagnostics
{
	// Token: 0x0200027E RID: 638
	[Designer("System.Diagnostics.Design.ProcessThreadDesigner, System.Design, Version=4.0.0.0, Culture=neutral, PublicKeyToken=b03f5f7f11d50a3a")]
	public class ProcessThread : Component
	{
		// Token: 0x06001448 RID: 5192 RVA: 0x000507D0 File Offset: 0x0004E9D0
		[MonoTODO("Parse parameters")]
		internal ProcessThread()
		{
		}

		// Token: 0x170003CD RID: 973
		// (get) Token: 0x06001449 RID: 5193 RVA: 0x00003062 File Offset: 0x00001262
		[MonitoringDescription("The base priority of this thread.")]
		[MonoTODO]
		public int BasePriority
		{
			get
			{
				return 0;
			}
		}

		// Token: 0x170003CE RID: 974
		// (get) Token: 0x0600144A RID: 5194 RVA: 0x00003062 File Offset: 0x00001262
		[MonoTODO]
		[MonitoringDescription("The current priority of this thread.")]
		public int CurrentPriority
		{
			get
			{
				return 0;
			}
		}

		// Token: 0x170003CF RID: 975
		// (get) Token: 0x0600144B RID: 5195 RVA: 0x00003062 File Offset: 0x00001262
		[MonitoringDescription("The ID of this thread.")]
		[MonoTODO]
		public int Id
		{
			get
			{
				return 0;
			}
		}

		// Token: 0x170003D0 RID: 976
		// (set) Token: 0x0600144C RID: 5196 RVA: 0x00003917 File Offset: 0x00001B17
		[Browsable(false)]
		[MonoTODO]
		public int IdealProcessor
		{
			set
			{
			}
		}

		// Token: 0x170003D1 RID: 977
		// (get) Token: 0x0600144D RID: 5197 RVA: 0x00003062 File Offset: 0x00001262
		// (set) Token: 0x0600144E RID: 5198 RVA: 0x00003917 File Offset: 0x00001B17
		[MonitoringDescription("Thread gets a priority boot when interactively used by a user.")]
		[MonoTODO]
		public bool PriorityBoostEnabled
		{
			get
			{
				return false;
			}
			set
			{
			}
		}

		// Token: 0x170003D2 RID: 978
		// (get) Token: 0x0600144F RID: 5199 RVA: 0x00053124 File Offset: 0x00051324
		// (set) Token: 0x06001450 RID: 5200 RVA: 0x00003917 File Offset: 0x00001B17
		[MonoTODO]
		[MonitoringDescription("The priority level of this thread.")]
		public ThreadPriorityLevel PriorityLevel
		{
			get
			{
				return ThreadPriorityLevel.Idle;
			}
			set
			{
			}
		}

		// Token: 0x170003D3 RID: 979
		// (get) Token: 0x06001451 RID: 5201 RVA: 0x00053128 File Offset: 0x00051328
		[MonitoringDescription("The amount of CPU time used in privileged mode.")]
		[MonoTODO]
		public TimeSpan PrivilegedProcessorTime
		{
			get
			{
				return new TimeSpan(0L);
			}
		}

		// Token: 0x170003D4 RID: 980
		// (set) Token: 0x06001452 RID: 5202 RVA: 0x00003917 File Offset: 0x00001B17
		[Browsable(false)]
		[MonoTODO]
		public IntPtr ProcessorAffinity
		{
			set
			{
			}
		}

		// Token: 0x170003D5 RID: 981
		// (get) Token: 0x06001453 RID: 5203 RVA: 0x0004D218 File Offset: 0x0004B418
		[MonitoringDescription("The start address in memory of this thread.")]
		[MonoTODO]
		public IntPtr StartAddress
		{
			get
			{
				return (IntPtr)0;
			}
		}

		// Token: 0x170003D6 RID: 982
		// (get) Token: 0x06001454 RID: 5204 RVA: 0x00053131 File Offset: 0x00051331
		[MonoTODO]
		[MonitoringDescription("The time this thread was started.")]
		public DateTime StartTime
		{
			get
			{
				return new DateTime(0L);
			}
		}

		// Token: 0x170003D7 RID: 983
		// (get) Token: 0x06001455 RID: 5205 RVA: 0x00003062 File Offset: 0x00001262
		[MonitoringDescription("The current state of this thread.")]
		[MonoTODO]
		public ThreadState ThreadState
		{
			get
			{
				return ThreadState.Initialized;
			}
		}

		// Token: 0x170003D8 RID: 984
		// (get) Token: 0x06001456 RID: 5206 RVA: 0x00053128 File Offset: 0x00051328
		[MonitoringDescription("The total amount of CPU time used.")]
		[MonoTODO]
		public TimeSpan TotalProcessorTime
		{
			get
			{
				return new TimeSpan(0L);
			}
		}

		// Token: 0x170003D9 RID: 985
		// (get) Token: 0x06001457 RID: 5207 RVA: 0x00053128 File Offset: 0x00051328
		[MonoTODO]
		[MonitoringDescription("The amount of CPU time used in user mode.")]
		public TimeSpan UserProcessorTime
		{
			get
			{
				return new TimeSpan(0L);
			}
		}

		// Token: 0x170003DA RID: 986
		// (get) Token: 0x06001458 RID: 5208 RVA: 0x00003062 File Offset: 0x00001262
		[MonoTODO]
		[MonitoringDescription("The reason why this thread is waiting.")]
		public ThreadWaitReason WaitReason
		{
			get
			{
				return ThreadWaitReason.Executive;
			}
		}

		// Token: 0x06001459 RID: 5209 RVA: 0x00003917 File Offset: 0x00001B17
		[MonoTODO]
		public void ResetIdealProcessor()
		{
		}
	}
}
