using System;

namespace System.EnterpriseServices
{
	// Token: 0x02000048 RID: 72
	[Serializable]
	public abstract class ServicedComponent : ContextBoundObject, IDisposable, IRemoteDispatch, IServicedComponentInfo
	{
		// Token: 0x0600012F RID: 303 RVA: 0x000025AD File Offset: 0x000007AD
		public ServicedComponent()
		{
		}

		// Token: 0x06000130 RID: 304 RVA: 0x00002085 File Offset: 0x00000285
		[MonoTODO]
		protected internal virtual void Activate()
		{
			throw new NotImplementedException();
		}

		// Token: 0x06000131 RID: 305 RVA: 0x00002085 File Offset: 0x00000285
		[MonoTODO]
		protected internal virtual bool CanBePooled()
		{
			throw new NotImplementedException();
		}

		// Token: 0x06000132 RID: 306 RVA: 0x00002085 File Offset: 0x00000285
		[MonoTODO]
		protected internal virtual void Construct(string s)
		{
			throw new NotImplementedException();
		}

		// Token: 0x06000133 RID: 307 RVA: 0x00002085 File Offset: 0x00000285
		[MonoTODO]
		protected internal virtual void Deactivate()
		{
			throw new NotImplementedException();
		}

		// Token: 0x06000134 RID: 308 RVA: 0x00002085 File Offset: 0x00000285
		[MonoTODO]
		public void Dispose()
		{
			throw new NotImplementedException();
		}

		// Token: 0x06000135 RID: 309 RVA: 0x00002085 File Offset: 0x00000285
		[MonoTODO]
		protected virtual void Dispose(bool disposing)
		{
			throw new NotImplementedException();
		}

		// Token: 0x06000136 RID: 310 RVA: 0x00002085 File Offset: 0x00000285
		[MonoTODO]
		public static void DisposeObject(ServicedComponent sc)
		{
			throw new NotImplementedException();
		}

		// Token: 0x06000137 RID: 311 RVA: 0x00002085 File Offset: 0x00000285
		[MonoTODO]
		string IRemoteDispatch.RemoteDispatchAutoDone(string s)
		{
			throw new NotImplementedException();
		}

		// Token: 0x06000138 RID: 312 RVA: 0x00002085 File Offset: 0x00000285
		[MonoTODO]
		string IRemoteDispatch.RemoteDispatchNotAutoDone(string s)
		{
			throw new NotImplementedException();
		}

		// Token: 0x06000139 RID: 313 RVA: 0x00002085 File Offset: 0x00000285
		[MonoTODO]
		void IServicedComponentInfo.GetComponentInfo(ref int infoMask, out string[] infoArray)
		{
			throw new NotImplementedException();
		}
	}
}
