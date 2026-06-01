using System;

namespace System.Linq.Expressions
{
	// Token: 0x02000259 RID: 601
	public enum ExpressionType
	{
		// Token: 0x04000996 RID: 2454
		Add,
		// Token: 0x04000997 RID: 2455
		AddChecked,
		// Token: 0x04000998 RID: 2456
		And,
		// Token: 0x04000999 RID: 2457
		AndAlso,
		// Token: 0x0400099A RID: 2458
		ArrayLength,
		// Token: 0x0400099B RID: 2459
		ArrayIndex,
		// Token: 0x0400099C RID: 2460
		Call,
		// Token: 0x0400099D RID: 2461
		Coalesce,
		// Token: 0x0400099E RID: 2462
		Conditional,
		// Token: 0x0400099F RID: 2463
		Constant,
		// Token: 0x040009A0 RID: 2464
		Convert,
		// Token: 0x040009A1 RID: 2465
		ConvertChecked,
		// Token: 0x040009A2 RID: 2466
		Divide,
		// Token: 0x040009A3 RID: 2467
		Equal,
		// Token: 0x040009A4 RID: 2468
		ExclusiveOr,
		// Token: 0x040009A5 RID: 2469
		GreaterThan,
		// Token: 0x040009A6 RID: 2470
		GreaterThanOrEqual,
		// Token: 0x040009A7 RID: 2471
		Invoke,
		// Token: 0x040009A8 RID: 2472
		Lambda,
		// Token: 0x040009A9 RID: 2473
		LeftShift,
		// Token: 0x040009AA RID: 2474
		LessThan,
		// Token: 0x040009AB RID: 2475
		LessThanOrEqual,
		// Token: 0x040009AC RID: 2476
		ListInit,
		// Token: 0x040009AD RID: 2477
		MemberAccess,
		// Token: 0x040009AE RID: 2478
		MemberInit,
		// Token: 0x040009AF RID: 2479
		Modulo,
		// Token: 0x040009B0 RID: 2480
		Multiply,
		// Token: 0x040009B1 RID: 2481
		MultiplyChecked,
		// Token: 0x040009B2 RID: 2482
		Negate,
		// Token: 0x040009B3 RID: 2483
		UnaryPlus,
		// Token: 0x040009B4 RID: 2484
		NegateChecked,
		// Token: 0x040009B5 RID: 2485
		New,
		// Token: 0x040009B6 RID: 2486
		NewArrayInit,
		// Token: 0x040009B7 RID: 2487
		NewArrayBounds,
		// Token: 0x040009B8 RID: 2488
		Not,
		// Token: 0x040009B9 RID: 2489
		NotEqual,
		// Token: 0x040009BA RID: 2490
		Or,
		// Token: 0x040009BB RID: 2491
		OrElse,
		// Token: 0x040009BC RID: 2492
		Parameter,
		// Token: 0x040009BD RID: 2493
		Power,
		// Token: 0x040009BE RID: 2494
		Quote,
		// Token: 0x040009BF RID: 2495
		RightShift,
		// Token: 0x040009C0 RID: 2496
		Subtract,
		// Token: 0x040009C1 RID: 2497
		SubtractChecked,
		// Token: 0x040009C2 RID: 2498
		TypeAs,
		// Token: 0x040009C3 RID: 2499
		TypeIs,
		// Token: 0x040009C4 RID: 2500
		Assign,
		// Token: 0x040009C5 RID: 2501
		Block,
		// Token: 0x040009C6 RID: 2502
		DebugInfo,
		// Token: 0x040009C7 RID: 2503
		Decrement,
		// Token: 0x040009C8 RID: 2504
		Dynamic,
		// Token: 0x040009C9 RID: 2505
		Default,
		// Token: 0x040009CA RID: 2506
		Extension,
		// Token: 0x040009CB RID: 2507
		Goto,
		// Token: 0x040009CC RID: 2508
		Increment,
		// Token: 0x040009CD RID: 2509
		Index,
		// Token: 0x040009CE RID: 2510
		Label,
		// Token: 0x040009CF RID: 2511
		RuntimeVariables,
		// Token: 0x040009D0 RID: 2512
		Loop,
		// Token: 0x040009D1 RID: 2513
		Switch,
		// Token: 0x040009D2 RID: 2514
		Throw,
		// Token: 0x040009D3 RID: 2515
		Try,
		// Token: 0x040009D4 RID: 2516
		Unbox,
		// Token: 0x040009D5 RID: 2517
		AddAssign,
		// Token: 0x040009D6 RID: 2518
		AndAssign,
		// Token: 0x040009D7 RID: 2519
		DivideAssign,
		// Token: 0x040009D8 RID: 2520
		ExclusiveOrAssign,
		// Token: 0x040009D9 RID: 2521
		LeftShiftAssign,
		// Token: 0x040009DA RID: 2522
		ModuloAssign,
		// Token: 0x040009DB RID: 2523
		MultiplyAssign,
		// Token: 0x040009DC RID: 2524
		OrAssign,
		// Token: 0x040009DD RID: 2525
		PowerAssign,
		// Token: 0x040009DE RID: 2526
		RightShiftAssign,
		// Token: 0x040009DF RID: 2527
		SubtractAssign,
		// Token: 0x040009E0 RID: 2528
		AddAssignChecked,
		// Token: 0x040009E1 RID: 2529
		MultiplyAssignChecked,
		// Token: 0x040009E2 RID: 2530
		SubtractAssignChecked,
		// Token: 0x040009E3 RID: 2531
		PreIncrementAssign,
		// Token: 0x040009E4 RID: 2532
		PreDecrementAssign,
		// Token: 0x040009E5 RID: 2533
		PostIncrementAssign,
		// Token: 0x040009E6 RID: 2534
		PostDecrementAssign,
		// Token: 0x040009E7 RID: 2535
		TypeEqual,
		// Token: 0x040009E8 RID: 2536
		OnesComplement,
		// Token: 0x040009E9 RID: 2537
		IsTrue,
		// Token: 0x040009EA RID: 2538
		IsFalse
	}
}
