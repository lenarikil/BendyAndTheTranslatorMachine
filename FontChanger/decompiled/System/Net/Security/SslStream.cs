using System;
using System.IO;
using System.Security.Authentication;
using System.Security.Cryptography.X509Certificates;
using System.Threading;
using System.Threading.Tasks;
using Mono.Net.Security;
using Mono.Net.Security.Private;
using Mono.Security.Interface;

namespace System.Net.Security
{
	// Token: 0x02000863 RID: 2147
	public class SslStream : AuthenticatedStream
	{
		// Token: 0x17000F61 RID: 3937
		// (get) Token: 0x06004453 RID: 17491 RVA: 0x000EC9D9 File Offset: 0x000EABD9
		internal MobileAuthenticatedStream Impl
		{
			get
			{
				this.CheckDisposed();
				return this.impl;
			}
		}

		// Token: 0x17000F62 RID: 3938
		// (get) Token: 0x06004454 RID: 17492 RVA: 0x000EC9E7 File Offset: 0x000EABE7
		internal MonoTlsProvider Provider
		{
			get
			{
				this.CheckDisposed();
				return this.provider;
			}
		}

		// Token: 0x17000F63 RID: 3939
		// (get) Token: 0x06004455 RID: 17493 RVA: 0x000EC9F5 File Offset: 0x000EABF5
		internal string InternalTargetHost
		{
			get
			{
				this.CheckDisposed();
				return this.impl.TargetHost;
			}
		}

		// Token: 0x06004456 RID: 17494 RVA: 0x000ECA08 File Offset: 0x000EAC08
		private static MobileTlsProvider GetProvider()
		{
			return (MobileTlsProvider)Mono.Security.Interface.MonoTlsProviderFactory.GetProvider();
		}

		// Token: 0x06004457 RID: 17495 RVA: 0x000ECA14 File Offset: 0x000EAC14
		public SslStream(Stream innerStream)
			: this(innerStream, false)
		{
		}

		// Token: 0x06004458 RID: 17496 RVA: 0x000ECA1E File Offset: 0x000EAC1E
		public SslStream(Stream innerStream, bool leaveInnerStreamOpen)
			: base(innerStream, leaveInnerStreamOpen)
		{
			this.provider = SslStream.GetProvider();
			this.settings = MonoTlsSettings.CopyDefaultSettings();
			this.impl = this.provider.CreateSslStream(this, innerStream, leaveInnerStreamOpen, this.settings);
		}

		// Token: 0x06004459 RID: 17497 RVA: 0x000ECA58 File Offset: 0x000EAC58
		public SslStream(Stream innerStream, bool leaveInnerStreamOpen, RemoteCertificateValidationCallback userCertificateValidationCallback)
			: this(innerStream, leaveInnerStreamOpen, userCertificateValidationCallback, null)
		{
		}

		// Token: 0x0600445A RID: 17498 RVA: 0x000ECA64 File Offset: 0x000EAC64
		public SslStream(Stream innerStream, bool leaveInnerStreamOpen, RemoteCertificateValidationCallback userCertificateValidationCallback, LocalCertificateSelectionCallback userCertificateSelectionCallback)
			: base(innerStream, leaveInnerStreamOpen)
		{
			this.provider = SslStream.GetProvider();
			this.settings = MonoTlsSettings.CopyDefaultSettings();
			this.SetAndVerifyValidationCallback(userCertificateValidationCallback);
			this.SetAndVerifySelectionCallback(userCertificateSelectionCallback);
			this.impl = this.provider.CreateSslStream(this, innerStream, leaveInnerStreamOpen, this.settings);
		}

		// Token: 0x0600445B RID: 17499 RVA: 0x000ECAB8 File Offset: 0x000EACB8
		[MonoLimitation("encryptionPolicy is ignored")]
		public SslStream(Stream innerStream, bool leaveInnerStreamOpen, RemoteCertificateValidationCallback userCertificateValidationCallback, LocalCertificateSelectionCallback userCertificateSelectionCallback, EncryptionPolicy encryptionPolicy)
			: this(innerStream, leaveInnerStreamOpen, userCertificateValidationCallback, userCertificateSelectionCallback)
		{
		}

		// Token: 0x0600445C RID: 17500 RVA: 0x000ECAC5 File Offset: 0x000EACC5
		internal SslStream(Stream innerStream, bool leaveInnerStreamOpen, MonoTlsProvider provider, MonoTlsSettings settings)
			: base(innerStream, leaveInnerStreamOpen)
		{
			this.provider = (MobileTlsProvider)provider;
			this.settings = settings.Clone();
			this.explicitSettings = true;
			this.impl = this.provider.CreateSslStream(this, innerStream, leaveInnerStreamOpen, settings);
		}

		// Token: 0x0600445D RID: 17501 RVA: 0x000ECB05 File Offset: 0x000EAD05
		internal static IMonoSslStream CreateMonoSslStream(Stream innerStream, bool leaveInnerStreamOpen, MobileTlsProvider provider, MonoTlsSettings settings)
		{
			return new SslStream(innerStream, leaveInnerStreamOpen, provider, settings).Impl;
		}

		// Token: 0x0600445E RID: 17502 RVA: 0x000ECB18 File Offset: 0x000EAD18
		private void SetAndVerifyValidationCallback(RemoteCertificateValidationCallback callback)
		{
			if (this.validationCallback == null)
			{
				this.validationCallback = callback;
				this.settings.RemoteCertificateValidationCallback = CallbackHelpers.PublicToMono(callback);
				return;
			}
			if ((callback != null && this.validationCallback != callback) || (this.explicitSettings & (this.settings.RemoteCertificateValidationCallback != null)))
			{
				throw new InvalidOperationException(SR.Format("The '{0}' option was already set in the SslStream constructor.", "RemoteCertificateValidationCallback"));
			}
		}

		// Token: 0x0600445F RID: 17503 RVA: 0x000ECB84 File Offset: 0x000EAD84
		private void SetAndVerifySelectionCallback(LocalCertificateSelectionCallback callback)
		{
			if (this.selectionCallback == null)
			{
				this.selectionCallback = callback;
				if (callback == null)
				{
					this.settings.ClientCertificateSelectionCallback = null;
					return;
				}
				this.settings.ClientCertificateSelectionCallback = (string t, X509CertificateCollection lc, X509Certificate rc, string[] ai) => callback(this, t, lc, rc, ai);
				return;
			}
			else
			{
				if ((callback != null && this.selectionCallback != callback) || (this.explicitSettings && this.settings.ClientCertificateSelectionCallback != null))
				{
					throw new InvalidOperationException(SR.Format("The '{0}' option was already set in the SslStream constructor.", "LocalCertificateSelectionCallback"));
				}
				return;
			}
		}

		// Token: 0x06004460 RID: 17504 RVA: 0x000ECC2C File Offset: 0x000EAE2C
		private MonoSslServerAuthenticationOptions CreateAuthenticationOptions(SslServerAuthenticationOptions sslServerAuthenticationOptions)
		{
			if (sslServerAuthenticationOptions.ServerCertificate == null && sslServerAuthenticationOptions.ServerCertificateSelectionCallback == null && this.selectionCallback == null)
			{
				throw new ArgumentNullException("ServerCertificate");
			}
			if ((sslServerAuthenticationOptions.ServerCertificate != null || this.selectionCallback != null) && sslServerAuthenticationOptions.ServerCertificateSelectionCallback != null)
			{
				throw new InvalidOperationException(SR.Format("The '{0}' option was already set in the SslStream constructor.", "ServerCertificateSelectionCallback"));
			}
			MonoSslServerAuthenticationOptions monoSslServerAuthenticationOptions = new MonoSslServerAuthenticationOptions(sslServerAuthenticationOptions);
			ServerCertificateSelectionCallback serverSelectionCallback = sslServerAuthenticationOptions.ServerCertificateSelectionCallback;
			if (serverSelectionCallback != null)
			{
				monoSslServerAuthenticationOptions.ServerCertSelectionDelegate = (string x) => serverSelectionCallback(this, x);
			}
			return monoSslServerAuthenticationOptions;
		}

		// Token: 0x06004461 RID: 17505 RVA: 0x000ECCC4 File Offset: 0x000EAEC4
		public virtual void AuthenticateAsClient(string targetHost)
		{
			this.AuthenticateAsClient(targetHost, new X509CertificateCollection(), SslProtocols.None, false);
		}

		// Token: 0x06004462 RID: 17506 RVA: 0x000ECCD4 File Offset: 0x000EAED4
		public virtual void AuthenticateAsClient(string targetHost, X509CertificateCollection clientCertificates, bool checkCertificateRevocation)
		{
			this.AuthenticateAsClient(targetHost, clientCertificates, SslProtocols.None, checkCertificateRevocation);
		}

		// Token: 0x06004463 RID: 17507 RVA: 0x000ECCE0 File Offset: 0x000EAEE0
		public virtual void AuthenticateAsClient(string targetHost, X509CertificateCollection clientCertificates, SslProtocols enabledSslProtocols, bool checkCertificateRevocation)
		{
			this.Impl.AuthenticateAsClient(targetHost, clientCertificates, enabledSslProtocols, checkCertificateRevocation);
		}

		// Token: 0x06004464 RID: 17508 RVA: 0x000ECCF2 File Offset: 0x000EAEF2
		public virtual IAsyncResult BeginAuthenticateAsClient(string targetHost, AsyncCallback asyncCallback, object asyncState)
		{
			return this.BeginAuthenticateAsClient(targetHost, new X509CertificateCollection(), SslProtocols.None, false, asyncCallback, asyncState);
		}

		// Token: 0x06004465 RID: 17509 RVA: 0x000ECD04 File Offset: 0x000EAF04
		public virtual IAsyncResult BeginAuthenticateAsClient(string targetHost, X509CertificateCollection clientCertificates, bool checkCertificateRevocation, AsyncCallback asyncCallback, object asyncState)
		{
			return this.BeginAuthenticateAsClient(targetHost, clientCertificates, SslProtocols.None, checkCertificateRevocation, asyncCallback, asyncState);
		}

		// Token: 0x06004466 RID: 17510 RVA: 0x000ECD14 File Offset: 0x000EAF14
		public virtual IAsyncResult BeginAuthenticateAsClient(string targetHost, X509CertificateCollection clientCertificates, SslProtocols enabledSslProtocols, bool checkCertificateRevocation, AsyncCallback asyncCallback, object asyncState)
		{
			return TaskToApm.Begin(this.Impl.AuthenticateAsClientAsync(targetHost, clientCertificates, enabledSslProtocols, checkCertificateRevocation), asyncCallback, asyncState);
		}

		// Token: 0x06004467 RID: 17511 RVA: 0x0009571A File Offset: 0x0009391A
		public virtual void EndAuthenticateAsClient(IAsyncResult asyncResult)
		{
			TaskToApm.End(asyncResult);
		}

		// Token: 0x06004468 RID: 17512 RVA: 0x000ECD2F File Offset: 0x000EAF2F
		public virtual void AuthenticateAsServer(X509Certificate serverCertificate)
		{
			this.Impl.AuthenticateAsServer(serverCertificate, false, SslProtocols.None, false);
		}

		// Token: 0x06004469 RID: 17513 RVA: 0x000ECD40 File Offset: 0x000EAF40
		public virtual void AuthenticateAsServer(X509Certificate serverCertificate, bool clientCertificateRequired, bool checkCertificateRevocation)
		{
			this.Impl.AuthenticateAsServer(serverCertificate, clientCertificateRequired, SslProtocols.None, checkCertificateRevocation);
		}

		// Token: 0x0600446A RID: 17514 RVA: 0x000ECD51 File Offset: 0x000EAF51
		public virtual void AuthenticateAsServer(X509Certificate serverCertificate, bool clientCertificateRequired, SslProtocols enabledSslProtocols, bool checkCertificateRevocation)
		{
			this.Impl.AuthenticateAsServer(serverCertificate, clientCertificateRequired, enabledSslProtocols, checkCertificateRevocation);
		}

		// Token: 0x0600446B RID: 17515 RVA: 0x000ECD63 File Offset: 0x000EAF63
		public virtual IAsyncResult BeginAuthenticateAsServer(X509Certificate serverCertificate, AsyncCallback asyncCallback, object asyncState)
		{
			return this.BeginAuthenticateAsServer(serverCertificate, false, SslProtocols.None, false, asyncCallback, asyncState);
		}

		// Token: 0x0600446C RID: 17516 RVA: 0x000ECD71 File Offset: 0x000EAF71
		public virtual IAsyncResult BeginAuthenticateAsServer(X509Certificate serverCertificate, bool clientCertificateRequired, bool checkCertificateRevocation, AsyncCallback asyncCallback, object asyncState)
		{
			return this.BeginAuthenticateAsServer(serverCertificate, clientCertificateRequired, SslProtocols.None, checkCertificateRevocation, asyncCallback, asyncState);
		}

		// Token: 0x0600446D RID: 17517 RVA: 0x000ECD81 File Offset: 0x000EAF81
		public virtual IAsyncResult BeginAuthenticateAsServer(X509Certificate serverCertificate, bool clientCertificateRequired, SslProtocols enabledSslProtocols, bool checkCertificateRevocation, AsyncCallback asyncCallback, object asyncState)
		{
			return TaskToApm.Begin(this.Impl.AuthenticateAsServerAsync(serverCertificate, clientCertificateRequired, enabledSslProtocols, checkCertificateRevocation), asyncCallback, asyncState);
		}

		// Token: 0x0600446E RID: 17518 RVA: 0x0009571A File Offset: 0x0009391A
		public virtual void EndAuthenticateAsServer(IAsyncResult asyncResult)
		{
			TaskToApm.End(asyncResult);
		}

		// Token: 0x17000F64 RID: 3940
		// (get) Token: 0x0600446F RID: 17519 RVA: 0x00002F6A File Offset: 0x0000116A
		public TransportContext TransportContext
		{
			get
			{
				return null;
			}
		}

		// Token: 0x06004470 RID: 17520 RVA: 0x000ECD9C File Offset: 0x000EAF9C
		public virtual Task AuthenticateAsClientAsync(string targetHost)
		{
			return this.Impl.AuthenticateAsClientAsync(targetHost, new X509CertificateCollection(), SslProtocols.None, false);
		}

		// Token: 0x06004471 RID: 17521 RVA: 0x000ECDB1 File Offset: 0x000EAFB1
		public virtual Task AuthenticateAsClientAsync(string targetHost, X509CertificateCollection clientCertificates, bool checkCertificateRevocation)
		{
			return this.Impl.AuthenticateAsClientAsync(targetHost, clientCertificates, SslProtocols.None, checkCertificateRevocation);
		}

		// Token: 0x06004472 RID: 17522 RVA: 0x000ECDC2 File Offset: 0x000EAFC2
		public virtual Task AuthenticateAsClientAsync(string targetHost, X509CertificateCollection clientCertificates, SslProtocols enabledSslProtocols, bool checkCertificateRevocation)
		{
			return this.Impl.AuthenticateAsClientAsync(targetHost, clientCertificates, enabledSslProtocols, checkCertificateRevocation);
		}

		// Token: 0x06004473 RID: 17523 RVA: 0x000ECDD4 File Offset: 0x000EAFD4
		public Task AuthenticateAsClientAsync(SslClientAuthenticationOptions sslClientAuthenticationOptions, CancellationToken cancellationToken)
		{
			this.SetAndVerifyValidationCallback(sslClientAuthenticationOptions.RemoteCertificateValidationCallback);
			this.SetAndVerifySelectionCallback(sslClientAuthenticationOptions.LocalCertificateSelectionCallback);
			return this.Impl.AuthenticateAsClientAsync(new MonoSslClientAuthenticationOptions(sslClientAuthenticationOptions), cancellationToken);
		}

		// Token: 0x06004474 RID: 17524 RVA: 0x000ECE00 File Offset: 0x000EB000
		public virtual Task AuthenticateAsServerAsync(X509Certificate serverCertificate)
		{
			return this.Impl.AuthenticateAsServerAsync(serverCertificate, false, SslProtocols.None, false);
		}

		// Token: 0x06004475 RID: 17525 RVA: 0x000ECE11 File Offset: 0x000EB011
		public virtual Task AuthenticateAsServerAsync(X509Certificate serverCertificate, bool clientCertificateRequired, bool checkCertificateRevocation)
		{
			return this.Impl.AuthenticateAsServerAsync(serverCertificate, clientCertificateRequired, SslProtocols.None, checkCertificateRevocation);
		}

		// Token: 0x06004476 RID: 17526 RVA: 0x000ECE22 File Offset: 0x000EB022
		public virtual Task AuthenticateAsServerAsync(X509Certificate serverCertificate, bool clientCertificateRequired, SslProtocols enabledSslProtocols, bool checkCertificateRevocation)
		{
			return this.Impl.AuthenticateAsServerAsync(serverCertificate, clientCertificateRequired, enabledSslProtocols, checkCertificateRevocation);
		}

		// Token: 0x06004477 RID: 17527 RVA: 0x000ECE34 File Offset: 0x000EB034
		public Task AuthenticateAsServerAsync(SslServerAuthenticationOptions sslServerAuthenticationOptions, CancellationToken cancellationToken)
		{
			return this.Impl.AuthenticateAsServerAsync(this.CreateAuthenticationOptions(sslServerAuthenticationOptions), cancellationToken);
		}

		// Token: 0x06004478 RID: 17528 RVA: 0x000ECE49 File Offset: 0x000EB049
		public virtual Task ShutdownAsync()
		{
			return this.Impl.ShutdownAsync();
		}

		// Token: 0x17000F65 RID: 3941
		// (get) Token: 0x06004479 RID: 17529 RVA: 0x000ECE56 File Offset: 0x000EB056
		public override bool IsAuthenticated
		{
			get
			{
				return this.Impl.IsAuthenticated;
			}
		}

		// Token: 0x17000F66 RID: 3942
		// (get) Token: 0x0600447A RID: 17530 RVA: 0x000ECE63 File Offset: 0x000EB063
		public override bool IsMutuallyAuthenticated
		{
			get
			{
				return this.Impl.IsMutuallyAuthenticated;
			}
		}

		// Token: 0x17000F67 RID: 3943
		// (get) Token: 0x0600447B RID: 17531 RVA: 0x000ECE70 File Offset: 0x000EB070
		public override bool IsEncrypted
		{
			get
			{
				return this.Impl.IsEncrypted;
			}
		}

		// Token: 0x17000F68 RID: 3944
		// (get) Token: 0x0600447C RID: 17532 RVA: 0x000ECE7D File Offset: 0x000EB07D
		public override bool IsSigned
		{
			get
			{
				return this.Impl.IsSigned;
			}
		}

		// Token: 0x17000F69 RID: 3945
		// (get) Token: 0x0600447D RID: 17533 RVA: 0x000ECE8A File Offset: 0x000EB08A
		public override bool IsServer
		{
			get
			{
				return this.Impl.IsServer;
			}
		}

		// Token: 0x17000F6A RID: 3946
		// (get) Token: 0x0600447E RID: 17534 RVA: 0x000ECE97 File Offset: 0x000EB097
		public virtual SslProtocols SslProtocol
		{
			get
			{
				return this.Impl.SslProtocol;
			}
		}

		// Token: 0x17000F6B RID: 3947
		// (get) Token: 0x0600447F RID: 17535 RVA: 0x000ECEA4 File Offset: 0x000EB0A4
		public virtual bool CheckCertRevocationStatus
		{
			get
			{
				return this.Impl.CheckCertRevocationStatus;
			}
		}

		// Token: 0x17000F6C RID: 3948
		// (get) Token: 0x06004480 RID: 17536 RVA: 0x000ECEB1 File Offset: 0x000EB0B1
		public virtual X509Certificate LocalCertificate
		{
			get
			{
				return this.Impl.LocalCertificate;
			}
		}

		// Token: 0x17000F6D RID: 3949
		// (get) Token: 0x06004481 RID: 17537 RVA: 0x000ECEBE File Offset: 0x000EB0BE
		public virtual X509Certificate RemoteCertificate
		{
			get
			{
				return this.Impl.RemoteCertificate;
			}
		}

		// Token: 0x17000F6E RID: 3950
		// (get) Token: 0x06004482 RID: 17538 RVA: 0x000ECECB File Offset: 0x000EB0CB
		public virtual global::System.Security.Authentication.CipherAlgorithmType CipherAlgorithm
		{
			get
			{
				return this.Impl.CipherAlgorithm;
			}
		}

		// Token: 0x17000F6F RID: 3951
		// (get) Token: 0x06004483 RID: 17539 RVA: 0x000ECED8 File Offset: 0x000EB0D8
		public virtual int CipherStrength
		{
			get
			{
				return this.Impl.CipherStrength;
			}
		}

		// Token: 0x17000F70 RID: 3952
		// (get) Token: 0x06004484 RID: 17540 RVA: 0x000ECEE5 File Offset: 0x000EB0E5
		public virtual global::System.Security.Authentication.HashAlgorithmType HashAlgorithm
		{
			get
			{
				return this.Impl.HashAlgorithm;
			}
		}

		// Token: 0x17000F71 RID: 3953
		// (get) Token: 0x06004485 RID: 17541 RVA: 0x000ECEF2 File Offset: 0x000EB0F2
		public virtual int HashStrength
		{
			get
			{
				return this.Impl.HashStrength;
			}
		}

		// Token: 0x17000F72 RID: 3954
		// (get) Token: 0x06004486 RID: 17542 RVA: 0x000ECEFF File Offset: 0x000EB0FF
		public virtual global::System.Security.Authentication.ExchangeAlgorithmType KeyExchangeAlgorithm
		{
			get
			{
				return this.Impl.KeyExchangeAlgorithm;
			}
		}

		// Token: 0x17000F73 RID: 3955
		// (get) Token: 0x06004487 RID: 17543 RVA: 0x000ECF0C File Offset: 0x000EB10C
		public virtual int KeyExchangeStrength
		{
			get
			{
				return this.Impl.KeyExchangeStrength;
			}
		}

		// Token: 0x17000F74 RID: 3956
		// (get) Token: 0x06004488 RID: 17544 RVA: 0x000ECF19 File Offset: 0x000EB119
		public SslApplicationProtocol NegotiatedApplicationProtocol
		{
			get
			{
				throw new PlatformNotSupportedException("https://github.com/mono/mono/issues/12880");
			}
		}

		// Token: 0x17000F75 RID: 3957
		// (get) Token: 0x06004489 RID: 17545 RVA: 0x00003062 File Offset: 0x00001262
		public override bool CanSeek
		{
			get
			{
				return false;
			}
		}

		// Token: 0x17000F76 RID: 3958
		// (get) Token: 0x0600448A RID: 17546 RVA: 0x000ECF25 File Offset: 0x000EB125
		public override bool CanRead
		{
			get
			{
				return this.impl != null && this.impl.CanRead;
			}
		}

		// Token: 0x17000F77 RID: 3959
		// (get) Token: 0x0600448B RID: 17547 RVA: 0x00008055 File Offset: 0x00006255
		public override bool CanTimeout
		{
			get
			{
				return base.InnerStream.CanTimeout;
			}
		}

		// Token: 0x17000F78 RID: 3960
		// (get) Token: 0x0600448C RID: 17548 RVA: 0x000ECF3C File Offset: 0x000EB13C
		public override bool CanWrite
		{
			get
			{
				return this.impl != null && this.impl.CanWrite;
			}
		}

		// Token: 0x17000F79 RID: 3961
		// (get) Token: 0x0600448D RID: 17549 RVA: 0x000ECF53 File Offset: 0x000EB153
		// (set) Token: 0x0600448E RID: 17550 RVA: 0x000ECF60 File Offset: 0x000EB160
		public override int ReadTimeout
		{
			get
			{
				return this.Impl.ReadTimeout;
			}
			set
			{
				this.Impl.ReadTimeout = value;
			}
		}

		// Token: 0x17000F7A RID: 3962
		// (get) Token: 0x0600448F RID: 17551 RVA: 0x000ECF6E File Offset: 0x000EB16E
		// (set) Token: 0x06004490 RID: 17552 RVA: 0x000ECF7B File Offset: 0x000EB17B
		public override int WriteTimeout
		{
			get
			{
				return this.Impl.WriteTimeout;
			}
			set
			{
				this.Impl.WriteTimeout = value;
			}
		}

		// Token: 0x17000F7B RID: 3963
		// (get) Token: 0x06004491 RID: 17553 RVA: 0x000ECF89 File Offset: 0x000EB189
		public override long Length
		{
			get
			{
				return this.Impl.Length;
			}
		}

		// Token: 0x17000F7C RID: 3964
		// (get) Token: 0x06004492 RID: 17554 RVA: 0x000ECF96 File Offset: 0x000EB196
		// (set) Token: 0x06004493 RID: 17555 RVA: 0x000ECFA3 File Offset: 0x000EB1A3
		public override long Position
		{
			get
			{
				return this.Impl.Position;
			}
			set
			{
				throw new NotSupportedException(SR.GetString("This stream does not support seek operations."));
			}
		}

		// Token: 0x06004494 RID: 17556 RVA: 0x000ECFB4 File Offset: 0x000EB1B4
		public override void SetLength(long value)
		{
			this.Impl.SetLength(value);
		}

		// Token: 0x06004495 RID: 17557 RVA: 0x000ECFA3 File Offset: 0x000EB1A3
		public override long Seek(long offset, SeekOrigin origin)
		{
			throw new NotSupportedException(SR.GetString("This stream does not support seek operations."));
		}

		// Token: 0x06004496 RID: 17558 RVA: 0x000ECFC2 File Offset: 0x000EB1C2
		public override Task FlushAsync(CancellationToken cancellationToken)
		{
			return base.InnerStream.FlushAsync(cancellationToken);
		}

		// Token: 0x06004497 RID: 17559 RVA: 0x00007E6C File Offset: 0x0000606C
		public override void Flush()
		{
			base.InnerStream.Flush();
		}

		// Token: 0x06004498 RID: 17560 RVA: 0x000ECFD0 File Offset: 0x000EB1D0
		private void CheckDisposed()
		{
			if (this.impl == null)
			{
				throw new ObjectDisposedException("SslStream");
			}
		}

		// Token: 0x06004499 RID: 17561 RVA: 0x000ECFE8 File Offset: 0x000EB1E8
		protected override void Dispose(bool disposing)
		{
			try
			{
				if (this.impl != null && disposing)
				{
					this.impl.Dispose();
					this.impl = null;
				}
			}
			finally
			{
				base.Dispose(disposing);
			}
		}

		// Token: 0x0600449A RID: 17562 RVA: 0x000ED030 File Offset: 0x000EB230
		public override int Read(byte[] buffer, int offset, int count)
		{
			return this.Impl.Read(buffer, offset, count);
		}

		// Token: 0x0600449B RID: 17563 RVA: 0x000ED040 File Offset: 0x000EB240
		public void Write(byte[] buffer)
		{
			this.Impl.Write(buffer);
		}

		// Token: 0x0600449C RID: 17564 RVA: 0x000ED053 File Offset: 0x000EB253
		public override void Write(byte[] buffer, int offset, int count)
		{
			this.Impl.Write(buffer, offset, count);
		}

		// Token: 0x0600449D RID: 17565 RVA: 0x000ED063 File Offset: 0x000EB263
		public override Task<int> ReadAsync(byte[] buffer, int offset, int count, CancellationToken cancellationToken)
		{
			return this.Impl.ReadAsync(buffer, offset, count, cancellationToken);
		}

		// Token: 0x0600449E RID: 17566 RVA: 0x000ED075 File Offset: 0x000EB275
		public override Task WriteAsync(byte[] buffer, int offset, int count, CancellationToken cancellationToken)
		{
			return this.Impl.WriteAsync(buffer, offset, count, cancellationToken);
		}

		// Token: 0x0600449F RID: 17567 RVA: 0x000ED087 File Offset: 0x000EB287
		public override IAsyncResult BeginRead(byte[] buffer, int offset, int count, AsyncCallback callback, object state)
		{
			return TaskToApm.Begin(this.Impl.ReadAsync(buffer, offset, count), callback, state);
		}

		// Token: 0x060044A0 RID: 17568 RVA: 0x0008F0E9 File Offset: 0x0008D2E9
		public override int EndRead(IAsyncResult asyncResult)
		{
			return TaskToApm.End<int>(asyncResult);
		}

		// Token: 0x060044A1 RID: 17569 RVA: 0x000ED0A0 File Offset: 0x000EB2A0
		public override IAsyncResult BeginWrite(byte[] buffer, int offset, int count, AsyncCallback callback, object state)
		{
			return TaskToApm.Begin(this.Impl.WriteAsync(buffer, offset, count), callback, state);
		}

		// Token: 0x060044A2 RID: 17570 RVA: 0x0009571A File Offset: 0x0009391A
		public override void EndWrite(IAsyncResult asyncResult)
		{
			TaskToApm.End(asyncResult);
		}

		// Token: 0x0400292A RID: 10538
		private MobileTlsProvider provider;

		// Token: 0x0400292B RID: 10539
		private MonoTlsSettings settings;

		// Token: 0x0400292C RID: 10540
		private RemoteCertificateValidationCallback validationCallback;

		// Token: 0x0400292D RID: 10541
		private LocalCertificateSelectionCallback selectionCallback;

		// Token: 0x0400292E RID: 10542
		private MobileAuthenticatedStream impl;

		// Token: 0x0400292F RID: 10543
		private bool explicitSettings;
	}
}
