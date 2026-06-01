using System;
using UnityEngine;

namespace DG.Tweening
{
	// Token: 0x020004DC RID: 1244
	public static class DOTweenCYInstruction
	{
		// Token: 0x02000686 RID: 1670
		public class WaitForCompletion : CustomYieldInstruction
		{
			// Token: 0x170004EE RID: 1262
			// (get) Token: 0x06002DDF RID: 11743 RVA: 0x0010A510 File Offset: 0x00108710
			public override bool keepWaiting
			{
				get
				{
					return this.t.active && !this.t.IsComplete();
				}
			}

			// Token: 0x06002DE0 RID: 11744 RVA: 0x0010A52F File Offset: 0x0010872F
			public WaitForCompletion(Tween tween)
			{
				this.t = tween;
			}

			// Token: 0x0400325D RID: 12893
			private readonly Tween t;
		}

		// Token: 0x02000687 RID: 1671
		public class WaitForRewind : CustomYieldInstruction
		{
			// Token: 0x170004EF RID: 1263
			// (get) Token: 0x06002DE1 RID: 11745 RVA: 0x0010A540 File Offset: 0x00108740
			public override bool keepWaiting
			{
				get
				{
					return this.t.active && (!this.t.playedOnce || this.t.position * (float)(this.t.CompletedLoops() + 1) > 0f);
				}
			}

			// Token: 0x06002DE2 RID: 11746 RVA: 0x0010A58C File Offset: 0x0010878C
			public WaitForRewind(Tween tween)
			{
				this.t = tween;
			}

			// Token: 0x0400325E RID: 12894
			private readonly Tween t;
		}

		// Token: 0x02000688 RID: 1672
		public class WaitForKill : CustomYieldInstruction
		{
			// Token: 0x170004F0 RID: 1264
			// (get) Token: 0x06002DE3 RID: 11747 RVA: 0x0010A59B File Offset: 0x0010879B
			public override bool keepWaiting
			{
				get
				{
					return this.t.active;
				}
			}

			// Token: 0x06002DE4 RID: 11748 RVA: 0x0010A5A8 File Offset: 0x001087A8
			public WaitForKill(Tween tween)
			{
				this.t = tween;
			}

			// Token: 0x0400325F RID: 12895
			private readonly Tween t;
		}

		// Token: 0x02000689 RID: 1673
		public class WaitForElapsedLoops : CustomYieldInstruction
		{
			// Token: 0x170004F1 RID: 1265
			// (get) Token: 0x06002DE5 RID: 11749 RVA: 0x0010A5B7 File Offset: 0x001087B7
			public override bool keepWaiting
			{
				get
				{
					return this.t.active && this.t.CompletedLoops() < this.elapsedLoops;
				}
			}

			// Token: 0x06002DE6 RID: 11750 RVA: 0x0010A5DB File Offset: 0x001087DB
			public WaitForElapsedLoops(Tween tween, int elapsedLoops)
			{
				this.t = tween;
				this.elapsedLoops = elapsedLoops;
			}

			// Token: 0x04003260 RID: 12896
			private readonly Tween t;

			// Token: 0x04003261 RID: 12897
			private readonly int elapsedLoops;
		}

		// Token: 0x0200068A RID: 1674
		public class WaitForPosition : CustomYieldInstruction
		{
			// Token: 0x170004F2 RID: 1266
			// (get) Token: 0x06002DE7 RID: 11751 RVA: 0x0010A5F1 File Offset: 0x001087F1
			public override bool keepWaiting
			{
				get
				{
					return this.t.active && this.t.position * (float)(this.t.CompletedLoops() + 1) < this.position;
				}
			}

			// Token: 0x06002DE8 RID: 11752 RVA: 0x0010A624 File Offset: 0x00108824
			public WaitForPosition(Tween tween, float position)
			{
				this.t = tween;
				this.position = position;
			}

			// Token: 0x04003262 RID: 12898
			private readonly Tween t;

			// Token: 0x04003263 RID: 12899
			private readonly float position;
		}

		// Token: 0x0200068B RID: 1675
		public class WaitForStart : CustomYieldInstruction
		{
			// Token: 0x170004F3 RID: 1267
			// (get) Token: 0x06002DE9 RID: 11753 RVA: 0x0010A63A File Offset: 0x0010883A
			public override bool keepWaiting
			{
				get
				{
					return this.t.active && !this.t.playedOnce;
				}
			}

			// Token: 0x06002DEA RID: 11754 RVA: 0x0010A659 File Offset: 0x00108859
			public WaitForStart(Tween tween)
			{
				this.t = tween;
			}

			// Token: 0x04003264 RID: 12900
			private readonly Tween t;
		}
	}
}
