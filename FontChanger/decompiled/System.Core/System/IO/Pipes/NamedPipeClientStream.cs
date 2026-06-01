using System;
using System.Runtime.InteropServices;
using System.Security.Principal;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.Win32.SafeHandles;

namespace System.IO.Pipes
{
	// Token: 0x02000341 RID: 833
	public sealed class NamedPipeClientStream : PipeStream
	{
		// Token: 0x06001938 RID: 6456 RVA: 0x000547DC File Offset: 0x000529DC
		private bool TryConnect(int timeout, CancellationToken cancellationToken)
		{
			global::Interop.Kernel32.SECURITY_ATTRIBUTES secAttrs = PipeStream.GetSecAttrs(this._inheritability);
			int num = (int)(this._pipeOptions & ~PipeOptions.CurrentUserOnly);
			if (this._impersonationLevel != TokenImpersonationLevel.None)
			{
				num |= 1048576;
				num |= this._impersonationLevel - TokenImpersonationLevel.Anonymous << 16;
			}
			int num2 = this._access;
			if ((PipeDirection.In & this._direction) != (PipeDirection)0)
			{
				num2 |= int.MinValue;
			}
			if ((PipeDirection.Out & this._direction) != (PipeDirection)0)
			{
				num2 |= 1073741824;
			}
			SafePipeHandle safePipeHandle = global::Interop.Kernel32.CreateNamedPipeClient(this._normalizedPipePath, num2, FileShare.None, ref secAttrs, FileMode.Open, num, IntPtr.Zero);
			if (safePipeHandle.IsInvalid)
			{
				int num3 = Marshal.GetLastWin32Error();
				if (num3 != 231 && num3 != 2)
				{
					throw Win32Marshal.GetExceptionForWin32Error(num3, "");
				}
				if (!global::Interop.Kernel32.WaitNamedPipe(this._normalizedPipePath, timeout))
				{
					num3 = Marshal.GetLastWin32Error();
					if (num3 == 2 || num3 == 121)
					{
						return false;
					}
					throw Win32Marshal.GetExceptionForWin32Error(num3, "");
				}
				else
				{
					safePipeHandle = global::Interop.Kernel32.CreateNamedPipeClient(this._normalizedPipePath, num2, FileShare.None, ref secAttrs, FileMode.Open, num, IntPtr.Zero);
					if (safePipeHandle.IsInvalid)
					{
						num3 = Marshal.GetLastWin32Error();
						if (num3 == 231)
						{
							return false;
						}
						throw Win32Marshal.GetExceptionForWin32Error(num3, "");
					}
				}
			}
			base.InitializeHandle(safePipeHandle, false, (this._pipeOptions & PipeOptions.Asynchronous) > PipeOptions.None);
			base.State = PipeState.Connected;
			this.ValidateRemotePipeUser();
			return true;
		}

		// Token: 0x17000457 RID: 1111
		// (get) Token: 0x06001939 RID: 6457 RVA: 0x00054924 File Offset: 0x00052B24
		public int NumberOfServerInstances
		{
			get
			{
				this.CheckPipePropertyOperations();
				int num;
				if (!global::Interop.Kernel32.GetNamedPipeHandleState(base.InternalHandle, IntPtr.Zero, out num, IntPtr.Zero, IntPtr.Zero, IntPtr.Zero, 0))
				{
					throw base.WinIOError(Marshal.GetLastWin32Error());
				}
				return num;
			}
		}

		// Token: 0x0600193A RID: 6458 RVA: 0x00054968 File Offset: 0x00052B68
		private void ValidateRemotePipeUser()
		{
			if (!base.IsCurrentUserOnly)
			{
				return;
			}
			IdentityReference owner = base.GetAccessControl().GetOwner(typeof(SecurityIdentifier));
			using (WindowsIdentity current = WindowsIdentity.GetCurrent())
			{
				SecurityIdentifier owner2 = current.Owner;
				if (owner != owner2)
				{
					base.State = PipeState.Closed;
					throw new UnauthorizedAccessException("Could not connect to the pipe because it was not owned by the current user.");
				}
			}
		}

		// Token: 0x0600193B RID: 6459 RVA: 0x000549D8 File Offset: 0x00052BD8
		public NamedPipeClientStream(string pipeName)
			: this(".", pipeName, PipeDirection.InOut, PipeOptions.None, TokenImpersonationLevel.None, HandleInheritability.None)
		{
		}

		// Token: 0x0600193C RID: 6460 RVA: 0x000549EA File Offset: 0x00052BEA
		public NamedPipeClientStream(string serverName, string pipeName)
			: this(serverName, pipeName, PipeDirection.InOut, PipeOptions.None, TokenImpersonationLevel.None, HandleInheritability.None)
		{
		}

		// Token: 0x0600193D RID: 6461 RVA: 0x000549F8 File Offset: 0x00052BF8
		public NamedPipeClientStream(string serverName, string pipeName, PipeDirection direction)
			: this(serverName, pipeName, direction, PipeOptions.None, TokenImpersonationLevel.None, HandleInheritability.None)
		{
		}

		// Token: 0x0600193E RID: 6462 RVA: 0x00054A06 File Offset: 0x00052C06
		public NamedPipeClientStream(string serverName, string pipeName, PipeDirection direction, PipeOptions options)
			: this(serverName, pipeName, direction, options, TokenImpersonationLevel.None, HandleInheritability.None)
		{
		}

		// Token: 0x0600193F RID: 6463 RVA: 0x00054A15 File Offset: 0x00052C15
		public NamedPipeClientStream(string serverName, string pipeName, PipeDirection direction, PipeOptions options, TokenImpersonationLevel impersonationLevel)
			: this(serverName, pipeName, direction, options, impersonationLevel, HandleInheritability.None)
		{
		}

		// Token: 0x06001940 RID: 6464 RVA: 0x00054A28 File Offset: 0x00052C28
		public NamedPipeClientStream(string serverName, string pipeName, PipeDirection direction, PipeOptions options, TokenImpersonationLevel impersonationLevel, HandleInheritability inheritability)
			: base(direction, 0)
		{
			if (pipeName == null)
			{
				throw new ArgumentNullException("pipeName");
			}
			if (serverName == null)
			{
				throw new ArgumentNullException("serverName", "serverName cannot be null. Use \\\".\\\" for current machine.");
			}
			if (pipeName.Length == 0)
			{
				throw new ArgumentException("pipeName cannot be an empty string.");
			}
			if (serverName.Length == 0)
			{
				throw new ArgumentException("serverName cannot be an empty string.  Use \\\\\\\".\\\\\\\" for current machine.");
			}
			if ((options & (PipeOptions)536870911) != PipeOptions.None)
			{
				throw new ArgumentOutOfRangeException("options", "options contains an invalid flag.");
			}
			if (impersonationLevel < TokenImpersonationLevel.None || impersonationLevel > TokenImpersonationLevel.Delegation)
			{
				throw new ArgumentOutOfRangeException("impersonationLevel", "TokenImpersonationLevel.None, TokenImpersonationLevel.Anonymous, TokenImpersonationLevel.Identification, TokenImpersonationLevel.Impersonation or TokenImpersonationLevel.Delegation required.");
			}
			if (inheritability < HandleInheritability.None || inheritability > HandleInheritability.Inheritable)
			{
				throw new ArgumentOutOfRangeException("inheritability", "HandleInheritability.None or HandleInheritability.Inheritable required.");
			}
			if ((options & PipeOptions.CurrentUserOnly) != PipeOptions.None)
			{
				base.IsCurrentUserOnly = true;
			}
			this._normalizedPipePath = PipeStream.GetPipePath(serverName, pipeName);
			this._direction = direction;
			this._inheritability = inheritability;
			this._impersonationLevel = impersonationLevel;
			this._pipeOptions = options;
		}

		// Token: 0x06001941 RID: 6465 RVA: 0x00054B10 File Offset: 0x00052D10
		public NamedPipeClientStream(PipeDirection direction, bool isAsync, bool isConnected, SafePipeHandle safePipeHandle)
			: base(direction, 0)
		{
			if (safePipeHandle == null)
			{
				throw new ArgumentNullException("safePipeHandle");
			}
			if (safePipeHandle.IsInvalid)
			{
				throw new ArgumentException("Invalid handle.", "safePipeHandle");
			}
			base.ValidateHandleIsPipe(safePipeHandle);
			base.InitializeHandle(safePipeHandle, true, isAsync);
			if (isConnected)
			{
				base.State = PipeState.Connected;
			}
		}

		// Token: 0x06001942 RID: 6466 RVA: 0x00054B6C File Offset: 0x00052D6C
		~NamedPipeClientStream()
		{
			this.Dispose(false);
		}

		// Token: 0x06001943 RID: 6467 RVA: 0x00054B9C File Offset: 0x00052D9C
		public void Connect()
		{
			this.Connect(-1);
		}

		// Token: 0x06001944 RID: 6468 RVA: 0x00054BA5 File Offset: 0x00052DA5
		public void Connect(int timeout)
		{
			this.CheckConnectOperationsClient();
			if (timeout < 0 && timeout != -1)
			{
				throw new ArgumentOutOfRangeException("timeout", "Timeout must be non-negative or equal to -1 (Timeout.Infinite)");
			}
			this.ConnectInternal(timeout, CancellationToken.None, Environment.TickCount);
		}

		// Token: 0x06001945 RID: 6469 RVA: 0x00054BD8 File Offset: 0x00052DD8
		private void ConnectInternal(int timeout, CancellationToken cancellationToken, int startTime)
		{
			int num = 0;
			SpinWait spinWait = default(SpinWait);
			for (;;)
			{
				cancellationToken.ThrowIfCancellationRequested();
				int num2 = timeout - num;
				if (cancellationToken.CanBeCanceled && num2 > 50)
				{
					num2 = 50;
				}
				if (this.TryConnect(num2, cancellationToken))
				{
					break;
				}
				spinWait.SpinOnce();
				if (timeout != -1 && (num = Environment.TickCount - startTime) >= timeout)
				{
					goto Block_5;
				}
			}
			return;
			Block_5:
			throw new TimeoutException();
		}

		// Token: 0x06001946 RID: 6470 RVA: 0x00054C32 File Offset: 0x00052E32
		public Task ConnectAsync()
		{
			return this.ConnectAsync(-1, CancellationToken.None);
		}

		// Token: 0x06001947 RID: 6471 RVA: 0x00054C40 File Offset: 0x00052E40
		public Task ConnectAsync(int timeout)
		{
			return this.ConnectAsync(timeout, CancellationToken.None);
		}

		// Token: 0x06001948 RID: 6472 RVA: 0x00054C4E File Offset: 0x00052E4E
		public Task ConnectAsync(CancellationToken cancellationToken)
		{
			return this.ConnectAsync(-1, cancellationToken);
		}

		// Token: 0x06001949 RID: 6473 RVA: 0x00054C58 File Offset: 0x00052E58
		public Task ConnectAsync(int timeout, CancellationToken cancellationToken)
		{
			this.CheckConnectOperationsClient();
			if (timeout < 0 && timeout != -1)
			{
				throw new ArgumentOutOfRangeException("timeout", "Timeout must be non-negative or equal to -1 (Timeout.Infinite)");
			}
			if (cancellationToken.IsCancellationRequested)
			{
				return Task.FromCanceled(cancellationToken);
			}
			int startTime = Environment.TickCount;
			return Task.Run(delegate
			{
				this.ConnectInternal(timeout, cancellationToken, startTime);
			}, cancellationToken);
		}

		// Token: 0x0600194A RID: 6474 RVA: 0x00054CE3 File Offset: 0x00052EE3
		protected internal override void CheckPipePropertyOperations()
		{
			base.CheckPipePropertyOperations();
			if (base.State == PipeState.WaitingToConnect)
			{
				throw new InvalidOperationException("Pipe hasn't been connected yet.");
			}
			if (base.State == PipeState.Broken)
			{
				throw new IOException("Pipe is broken.");
			}
		}

		// Token: 0x0600194B RID: 6475 RVA: 0x00054D12 File Offset: 0x00052F12
		private void CheckConnectOperationsClient()
		{
			if (base.State == PipeState.Connected)
			{
				throw new InvalidOperationException("Already in a connected state.");
			}
			if (base.State == PipeState.Closed)
			{
				throw Error.GetPipeNotOpen();
			}
		}

		// Token: 0x0600194C RID: 6476 RVA: 0x00054D37 File Offset: 0x00052F37
		public NamedPipeClientStream(string serverName, string pipeName, PipeAccessRights desiredAccessRights, PipeOptions options, TokenImpersonationLevel impersonationLevel, HandleInheritability inheritability)
			: this(serverName, pipeName, (PipeDirection)(desiredAccessRights & (PipeAccessRights.ReadData | PipeAccessRights.WriteData)), options, impersonationLevel, inheritability)
		{
			if ((desiredAccessRights & ~(PipeAccessRights.ReadData | PipeAccessRights.WriteData | PipeAccessRights.ReadAttributes | PipeAccessRights.WriteAttributes | PipeAccessRights.ReadExtendedAttributes | PipeAccessRights.WriteExtendedAttributes | PipeAccessRights.CreateNewInstance | PipeAccessRights.Delete | PipeAccessRights.ReadPermissions | PipeAccessRights.ChangePermissions | PipeAccessRights.TakeOwnership | PipeAccessRights.Synchronize | PipeAccessRights.AccessSystemSecurity)) != (PipeAccessRights)0)
			{
				throw new ArgumentOutOfRangeException("desiredAccessRights", "Invalid PipeAccessRights flag.");
			}
			this._access = (int)desiredAccessRights;
		}

		// Token: 0x04000C12 RID: 3090
		private const int CancellationCheckInterval = 50;

		// Token: 0x04000C13 RID: 3091
		private readonly string _normalizedPipePath;

		// Token: 0x04000C14 RID: 3092
		private readonly TokenImpersonationLevel _impersonationLevel;

		// Token: 0x04000C15 RID: 3093
		private readonly PipeOptions _pipeOptions;

		// Token: 0x04000C16 RID: 3094
		private readonly HandleInheritability _inheritability;

		// Token: 0x04000C17 RID: 3095
		private readonly PipeDirection _direction;

		// Token: 0x04000C18 RID: 3096
		private int _access;
	}
}
