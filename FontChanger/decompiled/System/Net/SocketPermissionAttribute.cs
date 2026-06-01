using System;
using System.Security;
using System.Security.Permissions;

namespace System.Net
{
	// Token: 0x020006B7 RID: 1719
	[AttributeUsage(AttributeTargets.Assembly | AttributeTargets.Class | AttributeTargets.Struct | AttributeTargets.Constructor | AttributeTargets.Method, AllowMultiple = true, Inherited = false)]
	[Serializable]
	public sealed class SocketPermissionAttribute : CodeAccessSecurityAttribute
	{
		// Token: 0x06003750 RID: 14160 RVA: 0x000A97B6 File Offset: 0x000A79B6
		public SocketPermissionAttribute(SecurityAction action)
			: base(action)
		{
		}

		// Token: 0x17000B87 RID: 2951
		// (get) Token: 0x06003751 RID: 14161 RVA: 0x000C23DB File Offset: 0x000C05DB
		// (set) Token: 0x06003752 RID: 14162 RVA: 0x000C23E3 File Offset: 0x000C05E3
		public string Access
		{
			get
			{
				return this.m_access;
			}
			set
			{
				if (this.m_access != null)
				{
					this.AlreadySet("Access");
				}
				this.m_access = value;
			}
		}

		// Token: 0x17000B88 RID: 2952
		// (get) Token: 0x06003753 RID: 14163 RVA: 0x000C23FF File Offset: 0x000C05FF
		// (set) Token: 0x06003754 RID: 14164 RVA: 0x000C2407 File Offset: 0x000C0607
		public string Host
		{
			get
			{
				return this.m_host;
			}
			set
			{
				if (this.m_host != null)
				{
					this.AlreadySet("Host");
				}
				this.m_host = value;
			}
		}

		// Token: 0x17000B89 RID: 2953
		// (get) Token: 0x06003755 RID: 14165 RVA: 0x000C2423 File Offset: 0x000C0623
		// (set) Token: 0x06003756 RID: 14166 RVA: 0x000C242B File Offset: 0x000C062B
		public string Port
		{
			get
			{
				return this.m_port;
			}
			set
			{
				if (this.m_port != null)
				{
					this.AlreadySet("Port");
				}
				this.m_port = value;
			}
		}

		// Token: 0x17000B8A RID: 2954
		// (get) Token: 0x06003757 RID: 14167 RVA: 0x000C2447 File Offset: 0x000C0647
		// (set) Token: 0x06003758 RID: 14168 RVA: 0x000C244F File Offset: 0x000C064F
		public string Transport
		{
			get
			{
				return this.m_transport;
			}
			set
			{
				if (this.m_transport != null)
				{
					this.AlreadySet("Transport");
				}
				this.m_transport = value;
			}
		}

		// Token: 0x06003759 RID: 14169 RVA: 0x000C246C File Offset: 0x000C066C
		public override IPermission CreatePermission()
		{
			if (base.Unrestricted)
			{
				return new SocketPermission(PermissionState.Unrestricted);
			}
			string text = string.Empty;
			if (this.m_access == null)
			{
				text += "Access, ";
			}
			if (this.m_host == null)
			{
				text += "Host, ";
			}
			if (this.m_port == null)
			{
				text += "Port, ";
			}
			if (this.m_transport == null)
			{
				text += "Transport, ";
			}
			if (text.Length > 0)
			{
				string text2 = global::Locale.GetText("The value(s) for {0} must be specified.");
				text = text.Substring(0, text.Length - 2);
				throw new ArgumentException(string.Format(text2, text));
			}
			int num = -1;
			NetworkAccess networkAccess;
			if (string.Compare(this.m_access, "Connect", true) == 0)
			{
				networkAccess = NetworkAccess.Connect;
			}
			else
			{
				if (string.Compare(this.m_access, "Accept", true) != 0)
				{
					throw new ArgumentException(string.Format(global::Locale.GetText("The parameter value for 'Access', '{1}, is invalid."), this.m_access));
				}
				networkAccess = NetworkAccess.Accept;
			}
			if (string.Compare(this.m_port, "All", true) != 0)
			{
				try
				{
					num = int.Parse(this.m_port);
				}
				catch
				{
					throw new ArgumentException(string.Format(global::Locale.GetText("The parameter value for 'Port', '{1}, is invalid."), this.m_port));
				}
				new IPEndPoint(1L, num);
			}
			TransportType transportType;
			try
			{
				transportType = (TransportType)Enum.Parse(typeof(TransportType), this.m_transport, true);
			}
			catch
			{
				throw new ArgumentException(string.Format(global::Locale.GetText("The parameter value for 'Transport', '{1}, is invalid."), this.m_transport));
			}
			SocketPermission socketPermission = new SocketPermission(PermissionState.None);
			socketPermission.AddPermission(networkAccess, transportType, this.m_host, num);
			return socketPermission;
		}

		// Token: 0x0600375A RID: 14170 RVA: 0x000C2610 File Offset: 0x000C0810
		internal void AlreadySet(string property)
		{
			throw new ArgumentException(string.Format(global::Locale.GetText("The parameter '{0}' can be set only once."), property), property);
		}

		// Token: 0x04002039 RID: 8249
		private string m_access;

		// Token: 0x0400203A RID: 8250
		private string m_host;

		// Token: 0x0400203B RID: 8251
		private string m_port;

		// Token: 0x0400203C RID: 8252
		private string m_transport;
	}
}
