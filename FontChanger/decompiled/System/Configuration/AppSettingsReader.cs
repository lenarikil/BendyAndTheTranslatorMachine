using System;
using System.Collections.Specialized;
using System.Reflection;

namespace System.Configuration
{
	// Token: 0x02000197 RID: 407
	public class AppSettingsReader
	{
		// Token: 0x06000AA8 RID: 2728 RVA: 0x0002DC3A File Offset: 0x0002BE3A
		public AppSettingsReader()
		{
			this.appSettings = ConfigurationSettings.AppSettings;
		}

		// Token: 0x06000AA9 RID: 2729 RVA: 0x0002DC50 File Offset: 0x0002BE50
		public object GetValue(string key, Type type)
		{
			if (key == null)
			{
				throw new ArgumentNullException("key");
			}
			if (type == null)
			{
				throw new ArgumentNullException("type");
			}
			string text = this.appSettings[key];
			if (text == null)
			{
				throw new InvalidOperationException("'" + key + "' could not be found.");
			}
			if (type == typeof(string))
			{
				return text;
			}
			MethodInfo method = type.GetMethod("Parse", new Type[] { typeof(string) });
			if (method == null)
			{
				throw new InvalidOperationException("Type " + ((type != null) ? type.ToString() : null) + " does not have a Parse method");
			}
			object obj = null;
			try
			{
				obj = method.Invoke(null, new object[] { text });
			}
			catch (Exception ex)
			{
				throw new InvalidOperationException("Parse error.", ex);
			}
			return obj;
		}

		// Token: 0x04000722 RID: 1826
		private NameValueCollection appSettings;
	}
}
