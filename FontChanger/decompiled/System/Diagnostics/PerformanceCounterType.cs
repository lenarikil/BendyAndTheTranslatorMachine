using System;
using System.ComponentModel;

namespace System.Diagnostics
{
	// Token: 0x0200027B RID: 635
	[TypeConverter(typeof(AlphabeticalEnumConverter))]
	public enum PerformanceCounterType
	{
		// Token: 0x04000B34 RID: 2868
		NumberOfItemsHEX32,
		// Token: 0x04000B35 RID: 2869
		NumberOfItemsHEX64 = 256,
		// Token: 0x04000B36 RID: 2870
		NumberOfItems32 = 65536,
		// Token: 0x04000B37 RID: 2871
		NumberOfItems64 = 65792,
		// Token: 0x04000B38 RID: 2872
		CounterDelta32 = 4195328,
		// Token: 0x04000B39 RID: 2873
		CounterDelta64 = 4195584,
		// Token: 0x04000B3A RID: 2874
		SampleCounter = 4260864,
		// Token: 0x04000B3B RID: 2875
		CountPerTimeInterval32 = 4523008,
		// Token: 0x04000B3C RID: 2876
		CountPerTimeInterval64 = 4523264,
		// Token: 0x04000B3D RID: 2877
		RateOfCountsPerSecond32 = 272696320,
		// Token: 0x04000B3E RID: 2878
		RateOfCountsPerSecond64 = 272696576,
		// Token: 0x04000B3F RID: 2879
		RawFraction = 537003008,
		// Token: 0x04000B40 RID: 2880
		CounterTimer = 541132032,
		// Token: 0x04000B41 RID: 2881
		Timer100Ns = 542180608,
		// Token: 0x04000B42 RID: 2882
		SampleFraction = 549585920,
		// Token: 0x04000B43 RID: 2883
		CounterTimerInverse = 557909248,
		// Token: 0x04000B44 RID: 2884
		Timer100NsInverse = 558957824,
		// Token: 0x04000B45 RID: 2885
		CounterMultiTimer = 574686464,
		// Token: 0x04000B46 RID: 2886
		CounterMultiTimer100Ns = 575735040,
		// Token: 0x04000B47 RID: 2887
		CounterMultiTimerInverse = 591463680,
		// Token: 0x04000B48 RID: 2888
		CounterMultiTimer100NsInverse = 592512256,
		// Token: 0x04000B49 RID: 2889
		AverageTimer32 = 805438464,
		// Token: 0x04000B4A RID: 2890
		ElapsedTime = 807666944,
		// Token: 0x04000B4B RID: 2891
		AverageCount64 = 1073874176,
		// Token: 0x04000B4C RID: 2892
		SampleBase = 1073939457,
		// Token: 0x04000B4D RID: 2893
		AverageBase,
		// Token: 0x04000B4E RID: 2894
		RawBase,
		// Token: 0x04000B4F RID: 2895
		CounterMultiBase = 1107494144
	}
}
