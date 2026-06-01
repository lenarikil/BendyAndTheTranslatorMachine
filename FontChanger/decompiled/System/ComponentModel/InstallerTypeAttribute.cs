using System;

namespace System.ComponentModel
{
	// Token: 0x020003BE RID: 958
	[AttributeUsage(AttributeTargets.Class)]
	public class InstallerTypeAttribute : Attribute
	{
		// Token: 0x06001F24 RID: 7972 RVA: 0x0006CCAB File Offset: 0x0006AEAB
		public InstallerTypeAttribute(Type installerType)
		{
			this._typeName = installerType.AssemblyQualifiedName;
		}

		// Token: 0x06001F25 RID: 7973 RVA: 0x0006CCBF File Offset: 0x0006AEBF
		public InstallerTypeAttribute(string typeName)
		{
			this._typeName = typeName;
		}

		// Token: 0x17000658 RID: 1624
		// (get) Token: 0x06001F26 RID: 7974 RVA: 0x0006CCCE File Offset: 0x0006AECE
		public virtual Type InstallerType
		{
			get
			{
				return Type.GetType(this._typeName);
			}
		}

		// Token: 0x06001F27 RID: 7975 RVA: 0x0006CCDC File Offset: 0x0006AEDC
		public override bool Equals(object obj)
		{
			if (obj == this)
			{
				return true;
			}
			InstallerTypeAttribute installerTypeAttribute = obj as InstallerTypeAttribute;
			return installerTypeAttribute != null && installerTypeAttribute._typeName == this._typeName;
		}

		// Token: 0x06001F28 RID: 7976 RVA: 0x000678FA File Offset: 0x00065AFA
		public override int GetHashCode()
		{
			return base.GetHashCode();
		}

		// Token: 0x04000F4A RID: 3914
		private string _typeName;
	}
}
