using System;
using Microsoft.Win32.SafeHandles;

namespace System.IO.Pipes
{
	// Token: 0x0200033D RID: 829
	public sealed class AnonymousPipeClientStream : PipeStream
	{
		// Token: 0x0600191D RID: 6429 RVA: 0x00054331 File Offset: 0x00052531
		public AnonymousPipeClientStream(string pipeHandleAsString)
			: this(PipeDirection.In, pipeHandleAsString)
		{
		}

		// Token: 0x0600191E RID: 6430 RVA: 0x0005433C File Offset: 0x0005253C
		public AnonymousPipeClientStream(PipeDirection direction, string pipeHandleAsString)
			: base(direction, 0)
		{
			if (direction == PipeDirection.InOut)
			{
				throw new NotSupportedException("Anonymous pipes can only be in one direction.");
			}
			if (pipeHandleAsString == null)
			{
				throw new ArgumentNullException("pipeHandleAsString");
			}
			long num = 0L;
			if (!long.TryParse(pipeHandleAsString, out num))
			{
				throw new ArgumentException("Invalid handle.", "pipeHandleAsString");
			}
			SafePipeHandle safePipeHandle = new SafePipeHandle((IntPtr)num, true);
			if (safePipeHandle.IsInvalid)
			{
				throw new ArgumentException("Invalid handle.", "pipeHandleAsString");
			}
			this.Init(direction, safePipeHandle);
		}

		// Token: 0x0600191F RID: 6431 RVA: 0x000543B8 File Offset: 0x000525B8
		public AnonymousPipeClientStream(PipeDirection direction, SafePipeHandle safePipeHandle)
			: base(direction, 0)
		{
			if (direction == PipeDirection.InOut)
			{
				throw new NotSupportedException("Anonymous pipes can only be in one direction.");
			}
			if (safePipeHandle == null)
			{
				throw new ArgumentNullException("safePipeHandle");
			}
			if (safePipeHandle.IsInvalid)
			{
				throw new ArgumentException("Invalid handle.", "safePipeHandle");
			}
			this.Init(direction, safePipeHandle);
		}

		// Token: 0x06001920 RID: 6432 RVA: 0x0005440A File Offset: 0x0005260A
		private void Init(PipeDirection direction, SafePipeHandle safePipeHandle)
		{
			base.ValidateHandleIsPipe(safePipeHandle);
			base.InitializeHandle(safePipeHandle, true, false);
			base.State = PipeState.Connected;
		}

		// Token: 0x06001921 RID: 6433 RVA: 0x00054424 File Offset: 0x00052624
		~AnonymousPipeClientStream()
		{
			this.Dispose(false);
		}

		// Token: 0x17000452 RID: 1106
		// (get) Token: 0x06001922 RID: 6434 RVA: 0x000023D1 File Offset: 0x000005D1
		public override PipeTransmissionMode TransmissionMode
		{
			get
			{
				return PipeTransmissionMode.Byte;
			}
		}

		// Token: 0x17000453 RID: 1107
		// (set) Token: 0x06001923 RID: 6435 RVA: 0x00054454 File Offset: 0x00052654
		public override PipeTransmissionMode ReadMode
		{
			set
			{
				this.CheckPipePropertyOperations();
				if (value < PipeTransmissionMode.Byte || value > PipeTransmissionMode.Message)
				{
					throw new ArgumentOutOfRangeException("value", "For named pipes, transmission mode can be TransmissionMode.Byte or PipeTransmissionMode.Message. For anonymous pipes, transmission mode can be TransmissionMode.Byte.");
				}
				if (value == PipeTransmissionMode.Message)
				{
					throw new NotSupportedException("Anonymous pipes do not support PipeTransmissionMode.Message ReadMode.");
				}
			}
		}
	}
}
