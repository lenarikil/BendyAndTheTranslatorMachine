using System;

namespace Microsoft.SqlServer.Server
{
	// Token: 0x02000061 RID: 97
	public enum TriggerAction
	{
		// Token: 0x040005C8 RID: 1480
		Invalid,
		// Token: 0x040005C9 RID: 1481
		Insert,
		// Token: 0x040005CA RID: 1482
		Update,
		// Token: 0x040005CB RID: 1483
		Delete,
		// Token: 0x040005CC RID: 1484
		CreateTable = 21,
		// Token: 0x040005CD RID: 1485
		AlterTable,
		// Token: 0x040005CE RID: 1486
		DropTable,
		// Token: 0x040005CF RID: 1487
		CreateIndex,
		// Token: 0x040005D0 RID: 1488
		AlterIndex,
		// Token: 0x040005D1 RID: 1489
		DropIndex,
		// Token: 0x040005D2 RID: 1490
		CreateSynonym = 34,
		// Token: 0x040005D3 RID: 1491
		DropSynonym = 36,
		// Token: 0x040005D4 RID: 1492
		CreateSecurityExpression = 31,
		// Token: 0x040005D5 RID: 1493
		DropSecurityExpression = 33,
		// Token: 0x040005D6 RID: 1494
		CreateView = 41,
		// Token: 0x040005D7 RID: 1495
		AlterView,
		// Token: 0x040005D8 RID: 1496
		DropView,
		// Token: 0x040005D9 RID: 1497
		CreateProcedure = 51,
		// Token: 0x040005DA RID: 1498
		AlterProcedure,
		// Token: 0x040005DB RID: 1499
		DropProcedure,
		// Token: 0x040005DC RID: 1500
		CreateFunction = 61,
		// Token: 0x040005DD RID: 1501
		AlterFunction,
		// Token: 0x040005DE RID: 1502
		DropFunction,
		// Token: 0x040005DF RID: 1503
		CreateTrigger = 71,
		// Token: 0x040005E0 RID: 1504
		AlterTrigger,
		// Token: 0x040005E1 RID: 1505
		DropTrigger,
		// Token: 0x040005E2 RID: 1506
		CreateEventNotification,
		// Token: 0x040005E3 RID: 1507
		DropEventNotification = 76,
		// Token: 0x040005E4 RID: 1508
		CreateType = 91,
		// Token: 0x040005E5 RID: 1509
		DropType = 93,
		// Token: 0x040005E6 RID: 1510
		CreateAssembly = 101,
		// Token: 0x040005E7 RID: 1511
		AlterAssembly,
		// Token: 0x040005E8 RID: 1512
		DropAssembly,
		// Token: 0x040005E9 RID: 1513
		CreateUser = 131,
		// Token: 0x040005EA RID: 1514
		AlterUser,
		// Token: 0x040005EB RID: 1515
		DropUser,
		// Token: 0x040005EC RID: 1516
		CreateRole,
		// Token: 0x040005ED RID: 1517
		AlterRole,
		// Token: 0x040005EE RID: 1518
		DropRole,
		// Token: 0x040005EF RID: 1519
		CreateAppRole,
		// Token: 0x040005F0 RID: 1520
		AlterAppRole,
		// Token: 0x040005F1 RID: 1521
		DropAppRole,
		// Token: 0x040005F2 RID: 1522
		CreateSchema = 141,
		// Token: 0x040005F3 RID: 1523
		AlterSchema,
		// Token: 0x040005F4 RID: 1524
		DropSchema,
		// Token: 0x040005F5 RID: 1525
		CreateLogin,
		// Token: 0x040005F6 RID: 1526
		AlterLogin,
		// Token: 0x040005F7 RID: 1527
		DropLogin,
		// Token: 0x040005F8 RID: 1528
		CreateMsgType = 151,
		// Token: 0x040005F9 RID: 1529
		DropMsgType = 153,
		// Token: 0x040005FA RID: 1530
		CreateContract,
		// Token: 0x040005FB RID: 1531
		DropContract = 156,
		// Token: 0x040005FC RID: 1532
		CreateQueue,
		// Token: 0x040005FD RID: 1533
		AlterQueue,
		// Token: 0x040005FE RID: 1534
		DropQueue,
		// Token: 0x040005FF RID: 1535
		CreateService = 161,
		// Token: 0x04000600 RID: 1536
		AlterService,
		// Token: 0x04000601 RID: 1537
		DropService,
		// Token: 0x04000602 RID: 1538
		CreateRoute,
		// Token: 0x04000603 RID: 1539
		AlterRoute,
		// Token: 0x04000604 RID: 1540
		DropRoute,
		// Token: 0x04000605 RID: 1541
		GrantStatement,
		// Token: 0x04000606 RID: 1542
		DenyStatement,
		// Token: 0x04000607 RID: 1543
		RevokeStatement,
		// Token: 0x04000608 RID: 1544
		GrantObject,
		// Token: 0x04000609 RID: 1545
		DenyObject,
		// Token: 0x0400060A RID: 1546
		RevokeObject,
		// Token: 0x0400060B RID: 1547
		CreateBinding = 174,
		// Token: 0x0400060C RID: 1548
		AlterBinding,
		// Token: 0x0400060D RID: 1549
		DropBinding,
		// Token: 0x0400060E RID: 1550
		CreatePartitionFunction = 191,
		// Token: 0x0400060F RID: 1551
		AlterPartitionFunction,
		// Token: 0x04000610 RID: 1552
		DropPartitionFunction,
		// Token: 0x04000611 RID: 1553
		CreatePartitionScheme,
		// Token: 0x04000612 RID: 1554
		AlterPartitionScheme,
		// Token: 0x04000613 RID: 1555
		DropPartitionScheme
	}
}
