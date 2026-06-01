using System;

namespace System.Drawing
{
	// Token: 0x02000050 RID: 80
	public sealed class BufferedGraphicsContext : IDisposable
	{
		// Token: 0x060003A9 RID: 937 RVA: 0x00009B71 File Offset: 0x00007D71
		public BufferedGraphicsContext()
		{
			this.max_buffer = Size.Empty;
		}

		// Token: 0x060003AA RID: 938 RVA: 0x00009B84 File Offset: 0x00007D84
		~BufferedGraphicsContext()
		{
		}

		// Token: 0x060003AB RID: 939 RVA: 0x00009BAC File Offset: 0x00007DAC
		public BufferedGraphics Allocate(Graphics targetGraphics, Rectangle targetRectangle)
		{
			return new BufferedGraphics(targetGraphics, targetRectangle);
		}

		// Token: 0x060003AC RID: 940 RVA: 0x00009B6A File Offset: 0x00007D6A
		[MonoTODO("The targetDC parameter has no equivalent in libgdiplus.")]
		public BufferedGraphics Allocate(IntPtr targetDC, Rectangle targetRectangle)
		{
			throw new NotImplementedException();
		}

		// Token: 0x060003AD RID: 941 RVA: 0x00009BB5 File Offset: 0x00007DB5
		public void Dispose()
		{
			GC.SuppressFinalize(this);
		}

		// Token: 0x060003AE RID: 942 RVA: 0x000049FE File Offset: 0x00002BFE
		public void Invalidate()
		{
		}

		// Token: 0x170001A0 RID: 416
		// (get) Token: 0x060003AF RID: 943 RVA: 0x00009BBD File Offset: 0x00007DBD
		// (set) Token: 0x060003B0 RID: 944 RVA: 0x00009BC5 File Offset: 0x00007DC5
		public Size MaximumBuffer
		{
			get
			{
				return this.max_buffer;
			}
			set
			{
				if (value.Width <= 0 || value.Height <= 0)
				{
					throw new ArgumentException("The height or width of the size is less than or equal to zero.");
				}
				this.max_buffer = value;
			}
		}

		// Token: 0x04000432 RID: 1074
		private Size max_buffer;
	}
}
