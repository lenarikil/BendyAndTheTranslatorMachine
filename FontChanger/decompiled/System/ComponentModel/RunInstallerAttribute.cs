using System;

namespace System.ComponentModel
{
	// Token: 0x020003E9 RID: 1001
	[AttributeUsage(AttributeTargets.Class)]
	public class RunInstallerAttribute : Attribute
	{
		// Token: 0x060020D1 RID: 8401 RVA: 0x0007176A File Offset: 0x0006F96A
		public RunInstallerAttribute(bool runInstaller)
		{
			this.RunInstaller = runInstaller;
		}

		// Token: 0x170006BE RID: 1726
		// (get) Token: 0x060020D2 RID: 8402 RVA: 0x00071779 File Offset: 0x0006F979
		public bool RunInstaller { get; }

		// Token: 0x060020D3 RID: 8403 RVA: 0x00071784 File Offset: 0x0006F984
		public override bool Equals(object obj)
		{
			if (obj == this)
			{
				return true;
			}
			RunInstallerAttribute runInstallerAttribute = obj as RunInstallerAttribute;
			return runInstallerAttribute != null && runInstallerAttribute.RunInstaller == this.RunInstaller;
		}

		// Token: 0x060020D4 RID: 8404 RVA: 0x000678FA File Offset: 0x00065AFA
		public override int GetHashCode()
		{
			return base.GetHashCode();
		}

		// Token: 0x060020D5 RID: 8405 RVA: 0x000717B1 File Offset: 0x0006F9B1
		public override bool IsDefaultAttribute()
		{
			return this.Equals(RunInstallerAttribute.Default);
		}

		// Token: 0x04000FE3 RID: 4067
		public static readonly RunInstallerAttribute Yes = new RunInstallerAttribute(true);

		// Token: 0x04000FE4 RID: 4068
		public static readonly RunInstallerAttribute No = new RunInstallerAttribute(false);

		// Token: 0x04000FE5 RID: 4069
		public static readonly RunInstallerAttribute Default = RunInstallerAttribute.No;
	}
}
