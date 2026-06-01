using System;
using System.Collections;
using System.Collections.Specialized;
using System.Runtime.Serialization;
using System.Security.Permissions;
using Unity;

namespace System.Configuration
{
	// Token: 0x02000034 RID: 52
	[Serializable]
	public sealed class ConfigurationSectionGroupCollection : NameObjectCollectionBase
	{
		// Token: 0x060001DC RID: 476 RVA: 0x0000717F File Offset: 0x0000537F
		internal ConfigurationSectionGroupCollection(Configuration config, SectionGroupInfo group)
			: base(StringComparer.Ordinal)
		{
			this.config = config;
			this.group = group;
		}

		// Token: 0x1700008E RID: 142
		// (get) Token: 0x060001DD RID: 477 RVA: 0x0000719A File Offset: 0x0000539A
		public override NameObjectCollectionBase.KeysCollection Keys
		{
			get
			{
				return this.group.Groups.Keys;
			}
		}

		// Token: 0x1700008F RID: 143
		// (get) Token: 0x060001DE RID: 478 RVA: 0x000071AC File Offset: 0x000053AC
		public override int Count
		{
			get
			{
				return this.group.Groups.Count;
			}
		}

		// Token: 0x17000090 RID: 144
		public ConfigurationSectionGroup this[string name]
		{
			get
			{
				ConfigurationSectionGroup configurationSectionGroup = base.BaseGet(name) as ConfigurationSectionGroup;
				if (configurationSectionGroup == null)
				{
					SectionGroupInfo sectionGroupInfo = this.group.Groups[name] as SectionGroupInfo;
					if (sectionGroupInfo == null)
					{
						return null;
					}
					configurationSectionGroup = this.config.GetSectionGroupInstance(sectionGroupInfo);
					base.BaseSet(name, configurationSectionGroup);
				}
				return configurationSectionGroup;
			}
		}

		// Token: 0x17000091 RID: 145
		public ConfigurationSectionGroup this[int index]
		{
			get
			{
				return this[this.GetKey(index)];
			}
		}

		// Token: 0x060001E1 RID: 481 RVA: 0x0000721E File Offset: 0x0000541E
		public void Add(string name, ConfigurationSectionGroup sectionGroup)
		{
			this.config.CreateSectionGroup(this.group, name, sectionGroup);
		}

		// Token: 0x060001E2 RID: 482 RVA: 0x00007234 File Offset: 0x00005434
		public void Clear()
		{
			if (this.group.Groups != null)
			{
				foreach (object obj in this.group.Groups)
				{
					ConfigInfo configInfo = (ConfigInfo)obj;
					this.config.RemoveConfigInfo(configInfo);
				}
			}
		}

		// Token: 0x060001E3 RID: 483 RVA: 0x000072A4 File Offset: 0x000054A4
		public void CopyTo(ConfigurationSectionGroup[] array, int index)
		{
			for (int i = 0; i < this.group.Groups.Count; i++)
			{
				array[i + index] = this[i];
			}
		}

		// Token: 0x060001E4 RID: 484 RVA: 0x000072D8 File Offset: 0x000054D8
		public ConfigurationSectionGroup Get(int index)
		{
			return this[index];
		}

		// Token: 0x060001E5 RID: 485 RVA: 0x000072E1 File Offset: 0x000054E1
		public ConfigurationSectionGroup Get(string name)
		{
			return this[name];
		}

		// Token: 0x060001E6 RID: 486 RVA: 0x000072EA File Offset: 0x000054EA
		public override IEnumerator GetEnumerator()
		{
			return this.group.Groups.AllKeys.GetEnumerator();
		}

		// Token: 0x060001E7 RID: 487 RVA: 0x00007301 File Offset: 0x00005501
		public string GetKey(int index)
		{
			return this.group.Groups.GetKey(index);
		}

		// Token: 0x060001E8 RID: 488 RVA: 0x00007314 File Offset: 0x00005514
		public void Remove(string name)
		{
			SectionGroupInfo sectionGroupInfo = this.group.Groups[name] as SectionGroupInfo;
			if (sectionGroupInfo != null)
			{
				this.config.RemoveConfigInfo(sectionGroupInfo);
			}
		}

		// Token: 0x060001E9 RID: 489 RVA: 0x00007348 File Offset: 0x00005548
		public void RemoveAt(int index)
		{
			SectionGroupInfo sectionGroupInfo = this.group.Groups[index] as SectionGroupInfo;
			this.config.RemoveConfigInfo(sectionGroupInfo);
		}

		// Token: 0x060001EA RID: 490 RVA: 0x0000371B File Offset: 0x0000191B
		[MonoTODO]
		[SecurityPermission(SecurityAction.Demand, SerializationFormatter = true)]
		public override void GetObjectData(SerializationInfo info, StreamingContext context)
		{
			throw new NotImplementedException();
		}

		// Token: 0x060001EB RID: 491 RVA: 0x00003518 File Offset: 0x00001718
		internal ConfigurationSectionGroupCollection()
		{
			ThrowStub.ThrowNotSupportedException();
		}

		// Token: 0x040000CF RID: 207
		private SectionGroupInfo group;

		// Token: 0x040000D0 RID: 208
		private Configuration config;
	}
}
