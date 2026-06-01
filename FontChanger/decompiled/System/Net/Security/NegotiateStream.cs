using System;
using System.IO;
using System.Security.Authentication.ExtendedProtection;
using System.Security.Principal;
using System.Threading.Tasks;

namespace System.Net.Security
{
	// Token: 0x0200085B RID: 2139
	public class NegotiateStream : AuthenticatedStream
	{
		// Token: 0x06004402 RID: 17410 RVA: 0x000EC870 File Offset: 0x000EAA70
		[MonoTODO]
		public NegotiateStream(Stream innerStream)
			: base(innerStream, false)
		{
		}

		// Token: 0x06004403 RID: 17411 RVA: 0x000EC87A File Offset: 0x000EAA7A
		[MonoTODO]
		public NegotiateStream(Stream innerStream, bool leaveInnerStreamOpen)
			: base(innerStream, leaveInnerStreamOpen)
		{
		}

		// Token: 0x17000F52 RID: 3922
		// (get) Token: 0x06004404 RID: 17412 RVA: 0x000EC884 File Offset: 0x000EAA84
		public override bool CanRead
		{
			get
			{
				return base.InnerStream.CanRead;
			}
		}

		// Token: 0x17000F53 RID: 3923
		// (get) Token: 0x06004405 RID: 17413 RVA: 0x000EC891 File Offset: 0x000EAA91
		public override bool CanSeek
		{
			get
			{
				return base.InnerStream.CanSeek;
			}
		}

		// Token: 0x17000F54 RID: 3924
		// (get) Token: 0x06004406 RID: 17414 RVA: 0x0000829A File Offset: 0x0000649A
		[MonoTODO]
		public override bool CanTimeout
		{
			get
			{
				throw new NotImplementedException();
			}
		}

		// Token: 0x17000F55 RID: 3925
		// (get) Token: 0x06004407 RID: 17415 RVA: 0x000EC89E File Offset: 0x000EAA9E
		public override bool CanWrite
		{
			get
			{
				return base.InnerStream.CanWrite;
			}
		}

		// Token: 0x17000F56 RID: 3926
		// (get) Token: 0x06004408 RID: 17416 RVA: 0x0000829A File Offset: 0x0000649A
		[MonoTODO]
		public virtual TokenImpersonationLevel ImpersonationLevel
		{
			get
			{
				throw new NotImplementedException();
			}
		}

		// Token: 0x17000F57 RID: 3927
		// (get) Token: 0x06004409 RID: 17417 RVA: 0x0000829A File Offset: 0x0000649A
		[MonoTODO]
		public override bool IsAuthenticated
		{
			get
			{
				throw new NotImplementedException();
			}
		}

		// Token: 0x17000F58 RID: 3928
		// (get) Token: 0x0600440A RID: 17418 RVA: 0x0000829A File Offset: 0x0000649A
		[MonoTODO]
		public override bool IsEncrypted
		{
			get
			{
				throw new NotImplementedException();
			}
		}

		// Token: 0x17000F59 RID: 3929
		// (get) Token: 0x0600440B RID: 17419 RVA: 0x0000829A File Offset: 0x0000649A
		[MonoTODO]
		public override bool IsMutuallyAuthenticated
		{
			get
			{
				throw new NotImplementedException();
			}
		}

		// Token: 0x17000F5A RID: 3930
		// (get) Token: 0x0600440C RID: 17420 RVA: 0x0000829A File Offset: 0x0000649A
		[MonoTODO]
		public override bool IsServer
		{
			get
			{
				throw new NotImplementedException();
			}
		}

		// Token: 0x17000F5B RID: 3931
		// (get) Token: 0x0600440D RID: 17421 RVA: 0x0000829A File Offset: 0x0000649A
		[MonoTODO]
		public override bool IsSigned
		{
			get
			{
				throw new NotImplementedException();
			}
		}

		// Token: 0x17000F5C RID: 3932
		// (get) Token: 0x0600440E RID: 17422 RVA: 0x00008083 File Offset: 0x00006283
		public override long Length
		{
			get
			{
				return base.InnerStream.Length;
			}
		}

		// Token: 0x17000F5D RID: 3933
		// (get) Token: 0x0600440F RID: 17423 RVA: 0x00008090 File Offset: 0x00006290
		// (set) Token: 0x06004410 RID: 17424 RVA: 0x000EC8AB File Offset: 0x000EAAAB
		public override long Position
		{
			get
			{
				return base.InnerStream.Position;
			}
			set
			{
				base.InnerStream.Position = value;
			}
		}

		// Token: 0x17000F5E RID: 3934
		// (get) Token: 0x06004411 RID: 17425 RVA: 0x000EC8B9 File Offset: 0x000EAAB9
		// (set) Token: 0x06004412 RID: 17426 RVA: 0x000EC8C1 File Offset: 0x000EAAC1
		public override int ReadTimeout
		{
			get
			{
				return this.readTimeout;
			}
			set
			{
				this.readTimeout = value;
			}
		}

		// Token: 0x17000F5F RID: 3935
		// (get) Token: 0x06004413 RID: 17427 RVA: 0x0000829A File Offset: 0x0000649A
		[MonoTODO]
		public virtual IIdentity RemoteIdentity
		{
			get
			{
				throw new NotImplementedException();
			}
		}

		// Token: 0x17000F60 RID: 3936
		// (get) Token: 0x06004414 RID: 17428 RVA: 0x000EC8CA File Offset: 0x000EAACA
		// (set) Token: 0x06004415 RID: 17429 RVA: 0x000EC8D2 File Offset: 0x000EAAD2
		public override int WriteTimeout
		{
			get
			{
				return this.writeTimeout;
			}
			set
			{
				this.writeTimeout = value;
			}
		}

		// Token: 0x06004416 RID: 17430 RVA: 0x0000829A File Offset: 0x0000649A
		[MonoTODO]
		public virtual IAsyncResult BeginAuthenticateAsClient(AsyncCallback asyncCallback, object asyncState)
		{
			throw new NotImplementedException();
		}

		// Token: 0x06004417 RID: 17431 RVA: 0x0000829A File Offset: 0x0000649A
		[MonoTODO]
		public virtual IAsyncResult BeginAuthenticateAsClient(NetworkCredential credential, ChannelBinding binding, string targetName, AsyncCallback asyncCallback, object asyncState)
		{
			throw new NotImplementedException();
		}

		// Token: 0x06004418 RID: 17432 RVA: 0x0000829A File Offset: 0x0000649A
		[MonoTODO]
		public virtual IAsyncResult BeginAuthenticateAsClient(NetworkCredential credential, string targetName, AsyncCallback asyncCallback, object asyncState)
		{
			throw new NotImplementedException();
		}

		// Token: 0x06004419 RID: 17433 RVA: 0x0000829A File Offset: 0x0000649A
		[MonoTODO]
		public virtual IAsyncResult BeginAuthenticateAsClient(NetworkCredential credential, string targetName, ProtectionLevel requiredProtectionLevel, TokenImpersonationLevel allowedImpersonationLevel, AsyncCallback asyncCallback, object asyncState)
		{
			throw new NotImplementedException();
		}

		// Token: 0x0600441A RID: 17434 RVA: 0x0000829A File Offset: 0x0000649A
		[MonoTODO]
		public virtual IAsyncResult BeginAuthenticateAsClient(NetworkCredential credential, ChannelBinding binding, string targetName, ProtectionLevel requiredProtectionLevel, TokenImpersonationLevel allowedImpersonationLevel, AsyncCallback asyncCallback, object asyncState)
		{
			throw new NotImplementedException();
		}

		// Token: 0x0600441B RID: 17435 RVA: 0x0000829A File Offset: 0x0000649A
		[MonoTODO]
		public override IAsyncResult BeginRead(byte[] buffer, int offset, int count, AsyncCallback asyncCallback, object asyncState)
		{
			throw new NotImplementedException();
		}

		// Token: 0x0600441C RID: 17436 RVA: 0x0000829A File Offset: 0x0000649A
		[MonoTODO]
		public virtual IAsyncResult BeginAuthenticateAsServer(AsyncCallback asyncCallback, object asyncState)
		{
			throw new NotImplementedException();
		}

		// Token: 0x0600441D RID: 17437 RVA: 0x0000829A File Offset: 0x0000649A
		[MonoTODO]
		public virtual IAsyncResult BeginAuthenticateAsServer(NetworkCredential credential, ExtendedProtectionPolicy policy, ProtectionLevel requiredProtectionLevel, TokenImpersonationLevel requiredImpersonationLevel, AsyncCallback asyncCallback, object asyncState)
		{
			throw new NotImplementedException();
		}

		// Token: 0x0600441E RID: 17438 RVA: 0x0000829A File Offset: 0x0000649A
		[MonoTODO]
		public virtual IAsyncResult BeginAuthenticateAsServer(NetworkCredential credential, ProtectionLevel requiredProtectionLevel, TokenImpersonationLevel requiredImpersonationLevel, AsyncCallback asyncCallback, object asyncState)
		{
			throw new NotImplementedException();
		}

		// Token: 0x0600441F RID: 17439 RVA: 0x0000829A File Offset: 0x0000649A
		[MonoTODO]
		public virtual IAsyncResult BeginAuthenticateAsServer(ExtendedProtectionPolicy policy, AsyncCallback asyncCallback, object asyncState)
		{
			throw new NotImplementedException();
		}

		// Token: 0x06004420 RID: 17440 RVA: 0x0000829A File Offset: 0x0000649A
		[MonoTODO]
		public override IAsyncResult BeginWrite(byte[] buffer, int offset, int count, AsyncCallback asyncCallback, object asyncState)
		{
			throw new NotImplementedException();
		}

		// Token: 0x06004421 RID: 17441 RVA: 0x0000829A File Offset: 0x0000649A
		[MonoTODO]
		public virtual void AuthenticateAsClient()
		{
			throw new NotImplementedException();
		}

		// Token: 0x06004422 RID: 17442 RVA: 0x0000829A File Offset: 0x0000649A
		[MonoTODO]
		public virtual void AuthenticateAsClient(NetworkCredential credential, string targetName)
		{
			throw new NotImplementedException();
		}

		// Token: 0x06004423 RID: 17443 RVA: 0x0000829A File Offset: 0x0000649A
		[MonoTODO]
		public virtual void AuthenticateAsClient(NetworkCredential credential, ChannelBinding binding, string targetName)
		{
			throw new NotImplementedException();
		}

		// Token: 0x06004424 RID: 17444 RVA: 0x0000829A File Offset: 0x0000649A
		[MonoTODO]
		public virtual void AuthenticateAsClient(NetworkCredential credential, ChannelBinding binding, string targetName, ProtectionLevel requiredProtectionLevel, TokenImpersonationLevel allowedImpersonationLevel)
		{
			throw new NotImplementedException();
		}

		// Token: 0x06004425 RID: 17445 RVA: 0x0000829A File Offset: 0x0000649A
		[MonoTODO]
		public virtual void AuthenticateAsClient(NetworkCredential credential, string targetName, ProtectionLevel requiredProtectionLevel, TokenImpersonationLevel allowedImpersonationLevel)
		{
			throw new NotImplementedException();
		}

		// Token: 0x06004426 RID: 17446 RVA: 0x0000829A File Offset: 0x0000649A
		[MonoTODO]
		public virtual void AuthenticateAsServer()
		{
			throw new NotImplementedException();
		}

		// Token: 0x06004427 RID: 17447 RVA: 0x0000829A File Offset: 0x0000649A
		[MonoTODO]
		public virtual void AuthenticateAsServer(ExtendedProtectionPolicy policy)
		{
			throw new NotImplementedException();
		}

		// Token: 0x06004428 RID: 17448 RVA: 0x0000829A File Offset: 0x0000649A
		[MonoTODO]
		public virtual void AuthenticateAsServer(NetworkCredential credential, ExtendedProtectionPolicy policy, ProtectionLevel requiredProtectionLevel, TokenImpersonationLevel requiredImpersonationLevel)
		{
			throw new NotImplementedException();
		}

		// Token: 0x06004429 RID: 17449 RVA: 0x0000829A File Offset: 0x0000649A
		[MonoTODO]
		public virtual void AuthenticateAsServer(NetworkCredential credential, ProtectionLevel requiredProtectionLevel, TokenImpersonationLevel requiredImpersonationLevel)
		{
			throw new NotImplementedException();
		}

		// Token: 0x0600442A RID: 17450 RVA: 0x000EC8DB File Offset: 0x000EAADB
		[MonoTODO]
		protected override void Dispose(bool disposing)
		{
		}

		// Token: 0x0600442B RID: 17451 RVA: 0x0000829A File Offset: 0x0000649A
		[MonoTODO]
		public virtual void EndAuthenticateAsClient(IAsyncResult asyncResult)
		{
			throw new NotImplementedException();
		}

		// Token: 0x0600442C RID: 17452 RVA: 0x0000829A File Offset: 0x0000649A
		[MonoTODO]
		public override int EndRead(IAsyncResult asyncResult)
		{
			throw new NotImplementedException();
		}

		// Token: 0x0600442D RID: 17453 RVA: 0x0000829A File Offset: 0x0000649A
		[MonoTODO]
		public virtual void EndAuthenticateAsServer(IAsyncResult asyncResult)
		{
			throw new NotImplementedException();
		}

		// Token: 0x0600442E RID: 17454 RVA: 0x0000829A File Offset: 0x0000649A
		[MonoTODO]
		public override void EndWrite(IAsyncResult asyncResult)
		{
			throw new NotImplementedException();
		}

		// Token: 0x0600442F RID: 17455 RVA: 0x00007E6C File Offset: 0x0000606C
		[MonoTODO]
		public override void Flush()
		{
			base.InnerStream.Flush();
		}

		// Token: 0x06004430 RID: 17456 RVA: 0x0000829A File Offset: 0x0000649A
		[MonoTODO]
		public override int Read(byte[] buffer, int offset, int count)
		{
			throw new NotImplementedException();
		}

		// Token: 0x06004431 RID: 17457 RVA: 0x0000829A File Offset: 0x0000649A
		[MonoTODO]
		public override long Seek(long offset, SeekOrigin origin)
		{
			throw new NotImplementedException();
		}

		// Token: 0x06004432 RID: 17458 RVA: 0x0000829A File Offset: 0x0000649A
		[MonoTODO]
		public override void SetLength(long value)
		{
			throw new NotImplementedException();
		}

		// Token: 0x06004433 RID: 17459 RVA: 0x0000829A File Offset: 0x0000649A
		[MonoTODO]
		public override void Write(byte[] buffer, int offset, int count)
		{
			throw new NotImplementedException();
		}

		// Token: 0x06004434 RID: 17460 RVA: 0x000EC8DF File Offset: 0x000EAADF
		public virtual Task AuthenticateAsClientAsync()
		{
			return Task.Factory.FromAsync(new Func<AsyncCallback, object, IAsyncResult>(this.BeginAuthenticateAsClient), new Action<IAsyncResult>(this.EndAuthenticateAsClient), null);
		}

		// Token: 0x06004435 RID: 17461 RVA: 0x000EC906 File Offset: 0x000EAB06
		public virtual Task AuthenticateAsClientAsync(NetworkCredential credential, string targetName)
		{
			return Task.Factory.FromAsync<NetworkCredential, string>(new Func<NetworkCredential, string, AsyncCallback, object, IAsyncResult>(this.BeginAuthenticateAsClient), new Action<IAsyncResult>(this.EndAuthenticateAsClient), credential, targetName, null);
		}

		// Token: 0x06004436 RID: 17462 RVA: 0x000EC930 File Offset: 0x000EAB30
		public virtual Task AuthenticateAsClientAsync(NetworkCredential credential, string targetName, ProtectionLevel requiredProtectionLevel, TokenImpersonationLevel allowedImpersonationLevel)
		{
			return Task.Factory.FromAsync((AsyncCallback callback, object state) => this.BeginAuthenticateAsClient(credential, targetName, requiredProtectionLevel, allowedImpersonationLevel, callback, state), new Action<IAsyncResult>(this.EndAuthenticateAsClient), null);
		}

		// Token: 0x06004437 RID: 17463 RVA: 0x0000829A File Offset: 0x0000649A
		public virtual Task AuthenticateAsClientAsync(NetworkCredential credential, ChannelBinding binding, string targetName)
		{
			throw new NotImplementedException();
		}

		// Token: 0x06004438 RID: 17464 RVA: 0x0000829A File Offset: 0x0000649A
		public virtual Task AuthenticateAsClientAsync(NetworkCredential credential, ChannelBinding binding, string targetName, ProtectionLevel requiredProtectionLevel, TokenImpersonationLevel allowedImpersonationLevel)
		{
			throw new NotImplementedException();
		}

		// Token: 0x06004439 RID: 17465 RVA: 0x000EC98B File Offset: 0x000EAB8B
		public virtual Task AuthenticateAsServerAsync()
		{
			return Task.Factory.FromAsync(new Func<AsyncCallback, object, IAsyncResult>(this.BeginAuthenticateAsServer), new Action<IAsyncResult>(this.EndAuthenticateAsServer), null);
		}

		// Token: 0x0600443A RID: 17466 RVA: 0x0000829A File Offset: 0x0000649A
		public virtual Task AuthenticateAsServerAsync(ExtendedProtectionPolicy policy)
		{
			throw new NotImplementedException();
		}

		// Token: 0x0600443B RID: 17467 RVA: 0x0000829A File Offset: 0x0000649A
		public virtual Task AuthenticateAsServerAsync(NetworkCredential credential, ProtectionLevel requiredProtectionLevel, TokenImpersonationLevel requiredImpersonationLevel)
		{
			throw new NotImplementedException();
		}

		// Token: 0x0600443C RID: 17468 RVA: 0x0000829A File Offset: 0x0000649A
		public virtual Task AuthenticateAsServerAsync(NetworkCredential credential, ExtendedProtectionPolicy policy, ProtectionLevel requiredProtectionLevel, TokenImpersonationLevel requiredImpersonationLevel)
		{
			throw new NotImplementedException();
		}

		// Token: 0x0400291E RID: 10526
		private int readTimeout;

		// Token: 0x0400291F RID: 10527
		private int writeTimeout;
	}
}
