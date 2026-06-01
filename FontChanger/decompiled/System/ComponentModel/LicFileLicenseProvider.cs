using System;
using System.ComponentModel.Design;
using System.Globalization;
using System.IO;

namespace System.ComponentModel
{
	// Token: 0x020003C4 RID: 964
	public class LicFileLicenseProvider : LicenseProvider
	{
		// Token: 0x06001F3F RID: 7999 RVA: 0x0006CDFE File Offset: 0x0006AFFE
		protected virtual bool IsKeyValid(string key, Type type)
		{
			return key != null && key.StartsWith(this.GetKey(type));
		}

		// Token: 0x06001F40 RID: 8000 RVA: 0x0006CE12 File Offset: 0x0006B012
		protected virtual string GetKey(Type type)
		{
			return string.Format(CultureInfo.InvariantCulture, "{0} is a licensed component.", type.FullName);
		}

		// Token: 0x06001F41 RID: 8001 RVA: 0x0006CE2C File Offset: 0x0006B02C
		public override License GetLicense(LicenseContext context, Type type, object instance, bool allowExceptions)
		{
			LicFileLicenseProvider.LicFileLicense licFileLicense = null;
			if (context != null)
			{
				if (context.UsageMode == LicenseUsageMode.Runtime)
				{
					string savedLicenseKey = context.GetSavedLicenseKey(type, null);
					if (savedLicenseKey != null && this.IsKeyValid(savedLicenseKey, type))
					{
						licFileLicense = new LicFileLicenseProvider.LicFileLicense(this, savedLicenseKey);
					}
				}
				if (licFileLicense == null)
				{
					string text = null;
					if (context != null)
					{
						ITypeResolutionService typeResolutionService = (ITypeResolutionService)context.GetService(typeof(ITypeResolutionService));
						if (typeResolutionService != null)
						{
							text = typeResolutionService.GetPathOfAssembly(type.Assembly.GetName());
						}
					}
					if (text == null)
					{
						text = type.Module.FullyQualifiedName;
					}
					string text2 = Path.GetDirectoryName(text) + "\\" + type.FullName + ".lic";
					if (File.Exists(text2))
					{
						StreamReader streamReader = new StreamReader(new FileStream(text2, FileMode.Open, FileAccess.Read, FileShare.Read));
						string text3 = streamReader.ReadLine();
						streamReader.Close();
						if (this.IsKeyValid(text3, type))
						{
							licFileLicense = new LicFileLicenseProvider.LicFileLicense(this, this.GetKey(type));
						}
					}
					if (licFileLicense != null)
					{
						context.SetSavedLicenseKey(type, licFileLicense.LicenseKey);
					}
				}
			}
			return licFileLicense;
		}

		// Token: 0x020003C5 RID: 965
		private class LicFileLicense : License
		{
			// Token: 0x06001F43 RID: 8003 RVA: 0x0006CF20 File Offset: 0x0006B120
			public LicFileLicense(LicFileLicenseProvider owner, string key)
			{
				this._owner = owner;
				this.LicenseKey = key;
			}

			// Token: 0x1700065D RID: 1629
			// (get) Token: 0x06001F44 RID: 8004 RVA: 0x0006CF36 File Offset: 0x0006B136
			public override string LicenseKey { get; }

			// Token: 0x06001F45 RID: 8005 RVA: 0x0006CF3E File Offset: 0x0006B13E
			public override void Dispose()
			{
				GC.SuppressFinalize(this);
			}

			// Token: 0x04000F4B RID: 3915
			private LicFileLicenseProvider _owner;
		}
	}
}
