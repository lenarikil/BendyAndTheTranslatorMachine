using System;
using System.Runtime.Serialization;
using System.Security;
using System.Security.Permissions;

namespace System.Drawing.Printing
{
	// Token: 0x020000B8 RID: 184
	[Serializable]
	public class InvalidPrinterException : SystemException
	{
		// Token: 0x06000A6E RID: 2670 RVA: 0x00017CEF File Offset: 0x00015EEF
		protected InvalidPrinterException(SerializationInfo info, StreamingContext context)
			: base(info, context)
		{
			this._settings = (PrinterSettings)info.GetValue("settings", typeof(PrinterSettings));
		}

		// Token: 0x06000A6F RID: 2671 RVA: 0x00017D19 File Offset: 0x00015F19
		[SecurityPermission(SecurityAction.Demand, SerializationFormatter = true)]
		public override void GetObjectData(SerializationInfo info, StreamingContext context)
		{
			base.GetObjectData(info, context);
			info.AddValue("settings", this._settings);
		}

		// Token: 0x06000A70 RID: 2672 RVA: 0x00017D34 File Offset: 0x00015F34
		public InvalidPrinterException(PrinterSettings settings)
			: base(InvalidPrinterException.GenerateMessage(settings))
		{
			this._settings = settings;
		}

		// Token: 0x06000A71 RID: 2673 RVA: 0x00017D4C File Offset: 0x00015F4C
		private static string GenerateMessage(PrinterSettings settings)
		{
			if (settings.IsDefaultPrinter)
			{
				return SR.Format("No printers are installed.", Array.Empty<object>());
			}
			string text;
			try
			{
				text = SR.Format("Settings to access printer '{0}' are not valid.", new object[] { settings.PrinterName });
			}
			catch (SecurityException)
			{
				text = SR.Format("Settings to access printer '{0}' are not valid.", new object[] { SR.Format("(printer name protected due to security restrictions)", Array.Empty<object>()) });
			}
			return text;
		}

		// Token: 0x04000662 RID: 1634
		private PrinterSettings _settings;
	}
}
