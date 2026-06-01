using System;
using System.Collections;
using System.ComponentModel;
using System.Runtime.Serialization;
using System.Security.Permissions;

namespace System.Security.Authentication.ExtendedProtection
{
	// Token: 0x020002A6 RID: 678
	[MonoTODO]
	[TypeConverter(typeof(ExtendedProtectionPolicyTypeConverter))]
	[Serializable]
	public class ExtendedProtectionPolicy : ISerializable
	{
		// Token: 0x06001530 RID: 5424 RVA: 0x0000219B File Offset: 0x0000039B
		[MonoTODO("Not implemented.")]
		public ExtendedProtectionPolicy(PolicyEnforcement policyEnforcement)
		{
		}

		// Token: 0x06001531 RID: 5425 RVA: 0x00055ABD File Offset: 0x00053CBD
		public ExtendedProtectionPolicy(PolicyEnforcement policyEnforcement, ChannelBinding customChannelBinding)
		{
			throw new NotImplementedException();
		}

		// Token: 0x06001532 RID: 5426 RVA: 0x00055ABD File Offset: 0x00053CBD
		public ExtendedProtectionPolicy(PolicyEnforcement policyEnforcement, ProtectionScenario protectionScenario, ICollection customServiceNames)
		{
			throw new NotImplementedException();
		}

		// Token: 0x06001533 RID: 5427 RVA: 0x00055ABD File Offset: 0x00053CBD
		public ExtendedProtectionPolicy(PolicyEnforcement policyEnforcement, ProtectionScenario protectionScenario, ServiceNameCollection customServiceNames)
		{
			throw new NotImplementedException();
		}

		// Token: 0x06001534 RID: 5428 RVA: 0x00055ABD File Offset: 0x00053CBD
		protected ExtendedProtectionPolicy(SerializationInfo info, StreamingContext context)
		{
			throw new NotImplementedException();
		}

		// Token: 0x170003FC RID: 1020
		// (get) Token: 0x06001535 RID: 5429 RVA: 0x0000829A File Offset: 0x0000649A
		public ChannelBinding CustomChannelBinding
		{
			get
			{
				throw new NotImplementedException();
			}
		}

		// Token: 0x170003FD RID: 1021
		// (get) Token: 0x06001536 RID: 5430 RVA: 0x0000829A File Offset: 0x0000649A
		public ServiceNameCollection CustomServiceNames
		{
			get
			{
				throw new NotImplementedException();
			}
		}

		// Token: 0x170003FE RID: 1022
		// (get) Token: 0x06001537 RID: 5431 RVA: 0x0000829A File Offset: 0x0000649A
		public static bool OSSupportsExtendedProtection
		{
			get
			{
				throw new NotImplementedException();
			}
		}

		// Token: 0x170003FF RID: 1023
		// (get) Token: 0x06001538 RID: 5432 RVA: 0x0000829A File Offset: 0x0000649A
		public PolicyEnforcement PolicyEnforcement
		{
			get
			{
				throw new NotImplementedException();
			}
		}

		// Token: 0x17000400 RID: 1024
		// (get) Token: 0x06001539 RID: 5433 RVA: 0x0000829A File Offset: 0x0000649A
		public ProtectionScenario ProtectionScenario
		{
			get
			{
				throw new NotImplementedException();
			}
		}

		// Token: 0x0600153A RID: 5434 RVA: 0x00055ACA File Offset: 0x00053CCA
		[MonoTODO]
		public override string ToString()
		{
			return base.ToString();
		}

		// Token: 0x0600153B RID: 5435 RVA: 0x0000829A File Offset: 0x0000649A
		[SecurityPermission(SecurityAction.LinkDemand, SerializationFormatter = true)]
		void ISerializable.GetObjectData(SerializationInfo info, StreamingContext context)
		{
			throw new NotImplementedException();
		}
	}
}
