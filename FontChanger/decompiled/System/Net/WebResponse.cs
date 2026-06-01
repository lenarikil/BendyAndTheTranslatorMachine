using System;
using System.IO;
using System.Runtime.Serialization;
using System.Security.Permissions;

namespace System.Net
{
	// Token: 0x0200061C RID: 1564
	[Serializable]
	public abstract class WebResponse : MarshalByRefObject, ISerializable, IDisposable
	{
		// Token: 0x06003195 RID: 12693 RVA: 0x0002D758 File Offset: 0x0002B958
		protected WebResponse()
		{
		}

		// Token: 0x06003196 RID: 12694 RVA: 0x0002D758 File Offset: 0x0002B958
		protected WebResponse(SerializationInfo serializationInfo, StreamingContext streamingContext)
		{
		}

		// Token: 0x06003197 RID: 12695 RVA: 0x000ABB80 File Offset: 0x000A9D80
		[SecurityPermission(SecurityAction.LinkDemand, Flags = SecurityPermissionFlag.SerializationFormatter, SerializationFormatter = true)]
		void ISerializable.GetObjectData(SerializationInfo serializationInfo, StreamingContext streamingContext)
		{
			this.GetObjectData(serializationInfo, streamingContext);
		}

		// Token: 0x06003198 RID: 12696 RVA: 0x00003917 File Offset: 0x00001B17
		[SecurityPermission(SecurityAction.Demand, SerializationFormatter = true)]
		protected virtual void GetObjectData(SerializationInfo serializationInfo, StreamingContext streamingContext)
		{
		}

		// Token: 0x06003199 RID: 12697 RVA: 0x00003917 File Offset: 0x00001B17
		public virtual void Close()
		{
		}

		// Token: 0x0600319A RID: 12698 RVA: 0x000ABB8A File Offset: 0x000A9D8A
		public void Dispose()
		{
			this.Dispose(true);
			GC.SuppressFinalize(this);
		}

		// Token: 0x0600319B RID: 12699 RVA: 0x000ABB9C File Offset: 0x000A9D9C
		protected virtual void Dispose(bool disposing)
		{
			if (!disposing)
			{
				return;
			}
			try
			{
				this.Close();
			}
			catch
			{
			}
		}

		// Token: 0x170009F5 RID: 2549
		// (get) Token: 0x0600319C RID: 12700 RVA: 0x000ABBCC File Offset: 0x000A9DCC
		public virtual bool IsFromCache
		{
			get
			{
				return this.m_IsFromCache;
			}
		}

		// Token: 0x170009F6 RID: 2550
		// (set) Token: 0x0600319D RID: 12701 RVA: 0x000ABBD4 File Offset: 0x000A9DD4
		internal bool InternalSetFromCache
		{
			set
			{
				this.m_IsFromCache = value;
			}
		}

		// Token: 0x170009F7 RID: 2551
		// (get) Token: 0x0600319E RID: 12702 RVA: 0x000ABBDD File Offset: 0x000A9DDD
		internal virtual bool IsCacheFresh
		{
			get
			{
				return this.m_IsCacheFresh;
			}
		}

		// Token: 0x170009F8 RID: 2552
		// (set) Token: 0x0600319F RID: 12703 RVA: 0x000ABBE5 File Offset: 0x000A9DE5
		internal bool InternalSetIsCacheFresh
		{
			set
			{
				this.m_IsCacheFresh = value;
			}
		}

		// Token: 0x170009F9 RID: 2553
		// (get) Token: 0x060031A0 RID: 12704 RVA: 0x00003062 File Offset: 0x00001262
		public virtual bool IsMutuallyAuthenticated
		{
			get
			{
				return false;
			}
		}

		// Token: 0x170009FA RID: 2554
		// (get) Token: 0x060031A1 RID: 12705 RVA: 0x000A5C43 File Offset: 0x000A3E43
		// (set) Token: 0x060031A2 RID: 12706 RVA: 0x000A5C43 File Offset: 0x000A3E43
		public virtual long ContentLength
		{
			get
			{
				throw ExceptionHelper.PropertyNotImplementedException;
			}
			set
			{
				throw ExceptionHelper.PropertyNotImplementedException;
			}
		}

		// Token: 0x170009FB RID: 2555
		// (get) Token: 0x060031A3 RID: 12707 RVA: 0x000A5C43 File Offset: 0x000A3E43
		// (set) Token: 0x060031A4 RID: 12708 RVA: 0x000A5C43 File Offset: 0x000A3E43
		public virtual string ContentType
		{
			get
			{
				throw ExceptionHelper.PropertyNotImplementedException;
			}
			set
			{
				throw ExceptionHelper.PropertyNotImplementedException;
			}
		}

		// Token: 0x060031A5 RID: 12709 RVA: 0x000A5C4A File Offset: 0x000A3E4A
		public virtual Stream GetResponseStream()
		{
			throw ExceptionHelper.MethodNotImplementedException;
		}

		// Token: 0x170009FC RID: 2556
		// (get) Token: 0x060031A6 RID: 12710 RVA: 0x000A5C43 File Offset: 0x000A3E43
		public virtual Uri ResponseUri
		{
			get
			{
				throw ExceptionHelper.PropertyNotImplementedException;
			}
		}

		// Token: 0x170009FD RID: 2557
		// (get) Token: 0x060031A7 RID: 12711 RVA: 0x000A5C43 File Offset: 0x000A3E43
		public virtual WebHeaderCollection Headers
		{
			get
			{
				throw ExceptionHelper.PropertyNotImplementedException;
			}
		}

		// Token: 0x170009FE RID: 2558
		// (get) Token: 0x060031A8 RID: 12712 RVA: 0x00003062 File Offset: 0x00001262
		public virtual bool SupportsHeaders
		{
			get
			{
				return false;
			}
		}

		// Token: 0x04001CC7 RID: 7367
		private bool m_IsCacheFresh;

		// Token: 0x04001CC8 RID: 7368
		private bool m_IsFromCache;
	}
}
