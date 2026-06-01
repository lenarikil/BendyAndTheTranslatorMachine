using System;
using System.Runtime.Versioning;
using Unity;

namespace System.Configuration
{
	// Token: 0x02000033 RID: 51
	public class ConfigurationSectionGroup
	{
		// Token: 0x17000086 RID: 134
		// (get) Token: 0x060001CE RID: 462 RVA: 0x00007064 File Offset: 0x00005264
		private Configuration Config
		{
			get
			{
				if (this.config == null)
				{
					throw new InvalidOperationException("ConfigurationSectionGroup cannot be edited until it is added to a Configuration instance as its descendant");
				}
				return this.config;
			}
		}

		// Token: 0x060001CF RID: 463 RVA: 0x00007080 File Offset: 0x00005280
		internal void Initialize(Configuration config, SectionGroupInfo group)
		{
			if (this.initialized)
			{
				string text = "INTERNAL ERROR: this configuration section is being initialized twice: ";
				Type type = base.GetType();
				throw new SystemException(text + ((type != null) ? type.ToString() : null));
			}
			this.initialized = true;
			this.config = config;
			this.group = group;
		}

		// Token: 0x060001D0 RID: 464 RVA: 0x000070CC File Offset: 0x000052CC
		internal void SetName(string name)
		{
			this.name = name;
		}

		// Token: 0x060001D1 RID: 465 RVA: 0x000070D5 File Offset: 0x000052D5
		[MonoTODO]
		public void ForceDeclaration(bool force)
		{
			this.require_declaration = force;
		}

		// Token: 0x060001D2 RID: 466 RVA: 0x000070DE File Offset: 0x000052DE
		public void ForceDeclaration()
		{
			this.ForceDeclaration(true);
		}

		// Token: 0x17000087 RID: 135
		// (get) Token: 0x060001D3 RID: 467 RVA: 0x000023BB File Offset: 0x000005BB
		[MonoTODO]
		public bool IsDeclared
		{
			get
			{
				return false;
			}
		}

		// Token: 0x17000088 RID: 136
		// (get) Token: 0x060001D4 RID: 468 RVA: 0x000070E7 File Offset: 0x000052E7
		[MonoTODO]
		public bool IsDeclarationRequired
		{
			get
			{
				return this.require_declaration;
			}
		}

		// Token: 0x17000089 RID: 137
		// (get) Token: 0x060001D5 RID: 469 RVA: 0x000070EF File Offset: 0x000052EF
		public string Name
		{
			get
			{
				return this.name;
			}
		}

		// Token: 0x1700008A RID: 138
		// (get) Token: 0x060001D6 RID: 470 RVA: 0x000070F7 File Offset: 0x000052F7
		[MonoInternalNote("Check if this is correct")]
		public string SectionGroupName
		{
			get
			{
				return this.group.XPath;
			}
		}

		// Token: 0x1700008B RID: 139
		// (get) Token: 0x060001D7 RID: 471 RVA: 0x00007104 File Offset: 0x00005304
		public ConfigurationSectionGroupCollection SectionGroups
		{
			get
			{
				if (this.groups == null)
				{
					this.groups = new ConfigurationSectionGroupCollection(this.Config, this.group);
				}
				return this.groups;
			}
		}

		// Token: 0x1700008C RID: 140
		// (get) Token: 0x060001D8 RID: 472 RVA: 0x0000712B File Offset: 0x0000532B
		public ConfigurationSectionCollection Sections
		{
			get
			{
				if (this.sections == null)
				{
					this.sections = new ConfigurationSectionCollection(this.Config, this.group);
				}
				return this.sections;
			}
		}

		// Token: 0x1700008D RID: 141
		// (get) Token: 0x060001D9 RID: 473 RVA: 0x00007152 File Offset: 0x00005352
		// (set) Token: 0x060001DA RID: 474 RVA: 0x0000715A File Offset: 0x0000535A
		public string Type
		{
			get
			{
				return this.type_name;
			}
			set
			{
				this.type_name = value;
			}
		}

		// Token: 0x060001DB RID: 475 RVA: 0x00007164 File Offset: 0x00005364
		protected internal virtual bool ShouldSerializeSectionGroupInTargetVersion(FrameworkName targetFramework)
		{
			ThrowStub.ThrowNotSupportedException();
			return default(bool);
		}

		// Token: 0x040000C7 RID: 199
		private bool require_declaration;

		// Token: 0x040000C8 RID: 200
		private string name;

		// Token: 0x040000C9 RID: 201
		private string type_name;

		// Token: 0x040000CA RID: 202
		private ConfigurationSectionCollection sections;

		// Token: 0x040000CB RID: 203
		private ConfigurationSectionGroupCollection groups;

		// Token: 0x040000CC RID: 204
		private Configuration config;

		// Token: 0x040000CD RID: 205
		private SectionGroupInfo group;

		// Token: 0x040000CE RID: 206
		private bool initialized;
	}
}
