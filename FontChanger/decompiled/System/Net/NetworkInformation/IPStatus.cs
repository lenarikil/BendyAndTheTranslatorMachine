using System;

namespace System.Net.NetworkInformation
{
	// Token: 0x020006E9 RID: 1769
	public enum IPStatus
	{
		// Token: 0x04002172 RID: 8562
		Success,
		// Token: 0x04002173 RID: 8563
		DestinationNetworkUnreachable = 11002,
		// Token: 0x04002174 RID: 8564
		DestinationHostUnreachable,
		// Token: 0x04002175 RID: 8565
		DestinationProtocolUnreachable,
		// Token: 0x04002176 RID: 8566
		DestinationPortUnreachable,
		// Token: 0x04002177 RID: 8567
		DestinationProhibited = 11004,
		// Token: 0x04002178 RID: 8568
		NoResources = 11006,
		// Token: 0x04002179 RID: 8569
		BadOption,
		// Token: 0x0400217A RID: 8570
		HardwareError,
		// Token: 0x0400217B RID: 8571
		PacketTooBig,
		// Token: 0x0400217C RID: 8572
		TimedOut,
		// Token: 0x0400217D RID: 8573
		BadRoute = 11012,
		// Token: 0x0400217E RID: 8574
		TtlExpired,
		// Token: 0x0400217F RID: 8575
		TtlReassemblyTimeExceeded,
		// Token: 0x04002180 RID: 8576
		ParameterProblem,
		// Token: 0x04002181 RID: 8577
		SourceQuench,
		// Token: 0x04002182 RID: 8578
		BadDestination = 11018,
		// Token: 0x04002183 RID: 8579
		DestinationUnreachable = 11040,
		// Token: 0x04002184 RID: 8580
		TimeExceeded,
		// Token: 0x04002185 RID: 8581
		BadHeader,
		// Token: 0x04002186 RID: 8582
		UnrecognizedNextHeader,
		// Token: 0x04002187 RID: 8583
		IcmpError,
		// Token: 0x04002188 RID: 8584
		DestinationScopeMismatch,
		// Token: 0x04002189 RID: 8585
		Unknown = -1
	}
}
