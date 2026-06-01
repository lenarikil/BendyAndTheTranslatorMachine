using System;
using System.Configuration;

namespace System.Runtime.Serialization.Configuration
{
	// Token: 0x020001A9 RID: 425
	public sealed class SerializationSectionGroup : ConfigurationSectionGroup
	{
		// Token: 0x06001563 RID: 5475 RVA: 0x0005468B File Offset: 0x0005288B
		public static SerializationSectionGroup GetSectionGroup(Configuration config)
		{
			if (config == null)
			{
				throw DiagnosticUtility.ExceptionUtility.ThrowHelperArgumentNull("config");
			}
			return (SerializationSectionGroup)config.SectionGroups["system.runtime.serialization"];
		}

		// Token: 0x17000475 RID: 1141
		// (get) Token: 0x06001564 RID: 5476 RVA: 0x000546B0 File Offset: 0x000528B0
		public DataContractSerializerSection DataContractSerializer
		{
			get
			{
				return (DataContractSerializerSection)base.Sections["dataContractSerializer"];
			}
		}

		// Token: 0x17000476 RID: 1142
		// (get) Token: 0x06001565 RID: 5477 RVA: 0x000546C7 File Offset: 0x000528C7
		public NetDataContractSerializerSection NetDataContractSerializer
		{
			get
			{
				return (NetDataContractSerializerSection)base.Sections["netDataContractSerializer"];
			}
		}
	}
}
