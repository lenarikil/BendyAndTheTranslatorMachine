using System;
using System.Net.Sockets;

namespace System.Net
{
	// Token: 0x020005CB RID: 1483
	[Serializable]
	public abstract class EndPoint
	{
		// Token: 0x1700099B RID: 2459
		// (get) Token: 0x06003006 RID: 12294 RVA: 0x000A5C43 File Offset: 0x000A3E43
		public virtual AddressFamily AddressFamily
		{
			get
			{
				throw ExceptionHelper.PropertyNotImplementedException;
			}
		}

		// Token: 0x06003007 RID: 12295 RVA: 0x000A5C4A File Offset: 0x000A3E4A
		public virtual SocketAddress Serialize()
		{
			throw ExceptionHelper.MethodNotImplementedException;
		}

		// Token: 0x06003008 RID: 12296 RVA: 0x000A5C4A File Offset: 0x000A3E4A
		public virtual EndPoint Create(SocketAddress socketAddress)
		{
			throw ExceptionHelper.MethodNotImplementedException;
		}
	}
}
