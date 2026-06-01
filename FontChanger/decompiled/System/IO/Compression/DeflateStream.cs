using System;
using System.Runtime.Remoting.Messaging;
using System.Threading;
using System.Threading.Tasks;

namespace System.IO.Compression
{
	// Token: 0x02000546 RID: 1350
	public class DeflateStream : Stream
	{
		// Token: 0x06002BDE RID: 11230 RVA: 0x000958B7 File Offset: 0x00093AB7
		public DeflateStream(Stream stream, CompressionMode mode)
			: this(stream, mode, false, false)
		{
		}

		// Token: 0x06002BDF RID: 11231 RVA: 0x000958C3 File Offset: 0x00093AC3
		public DeflateStream(Stream stream, CompressionMode mode, bool leaveOpen)
			: this(stream, mode, leaveOpen, false)
		{
		}

		// Token: 0x06002BE0 RID: 11232 RVA: 0x000958CF File Offset: 0x00093ACF
		internal DeflateStream(Stream stream, CompressionMode mode, bool leaveOpen, int windowsBits)
			: this(stream, mode, leaveOpen, true)
		{
		}

		// Token: 0x06002BE1 RID: 11233 RVA: 0x000958DC File Offset: 0x00093ADC
		internal DeflateStream(Stream compressedStream, CompressionMode mode, bool leaveOpen, bool gzip)
		{
			if (compressedStream == null)
			{
				throw new ArgumentNullException("compressedStream");
			}
			if (mode != CompressionMode.Compress && mode != CompressionMode.Decompress)
			{
				throw new ArgumentException("mode");
			}
			this.base_stream = compressedStream;
			this.native = DeflateStreamNative.Create(compressedStream, mode, gzip);
			if (this.native == null)
			{
				throw new NotImplementedException("Failed to initialize zlib. You probably have an old zlib installed. Version 1.2.0.4 or later is required.");
			}
			this.mode = mode;
			this.leaveOpen = leaveOpen;
		}

		// Token: 0x06002BE2 RID: 11234 RVA: 0x00095946 File Offset: 0x00093B46
		public DeflateStream(Stream stream, CompressionLevel compressionLevel)
			: this(stream, compressionLevel, false, false)
		{
		}

		// Token: 0x06002BE3 RID: 11235 RVA: 0x00095952 File Offset: 0x00093B52
		public DeflateStream(Stream stream, CompressionLevel compressionLevel, bool leaveOpen)
			: this(stream, compressionLevel, leaveOpen, false)
		{
		}

		// Token: 0x06002BE4 RID: 11236 RVA: 0x0009595E File Offset: 0x00093B5E
		internal DeflateStream(Stream stream, CompressionLevel compressionLevel, bool leaveOpen, int windowsBits)
			: this(stream, compressionLevel, leaveOpen, true)
		{
		}

		// Token: 0x06002BE5 RID: 11237 RVA: 0x0009596A File Offset: 0x00093B6A
		internal DeflateStream(Stream stream, CompressionLevel compressionLevel, bool leaveOpen, bool gzip)
			: this(stream, CompressionMode.Compress, leaveOpen, gzip)
		{
		}

		// Token: 0x06002BE6 RID: 11238 RVA: 0x00095978 File Offset: 0x00093B78
		~DeflateStream()
		{
			this.Dispose(false);
		}

		// Token: 0x06002BE7 RID: 11239 RVA: 0x000959A8 File Offset: 0x00093BA8
		protected override void Dispose(bool disposing)
		{
			if (disposing)
			{
				GC.SuppressFinalize(this);
			}
			DeflateStreamNative deflateStreamNative = this.native;
			if (deflateStreamNative != null)
			{
				deflateStreamNative.Dispose(disposing);
			}
			if (disposing && !this.disposed)
			{
				this.disposed = true;
				if (!this.leaveOpen)
				{
					Stream stream = this.base_stream;
					if (stream != null)
					{
						stream.Close();
					}
					this.base_stream = null;
				}
			}
			base.Dispose(disposing);
		}

		// Token: 0x06002BE8 RID: 11240 RVA: 0x00095A08 File Offset: 0x00093C08
		private unsafe int ReadInternal(byte[] array, int offset, int count)
		{
			if (count == 0)
			{
				return 0;
			}
			byte* ptr;
			if (array == null || array.Length == 0)
			{
				ptr = null;
			}
			else
			{
				ptr = &array[0];
			}
			IntPtr intPtr = new IntPtr((void*)(ptr + offset));
			return this.native.ReadZStream(intPtr, count);
		}

		// Token: 0x06002BE9 RID: 11241 RVA: 0x00095A49 File Offset: 0x00093C49
		internal ValueTask<int> ReadAsyncMemory(Memory<byte> destination, CancellationToken cancellationToken)
		{
			return base.ReadAsync(destination, cancellationToken);
		}

		// Token: 0x06002BEA RID: 11242 RVA: 0x00095A54 File Offset: 0x00093C54
		internal int ReadCore(Span<byte> destination)
		{
			byte[] array = new byte[destination.Length];
			int num = this.Read(array, 0, array.Length);
			array.AsSpan<byte>(0, num).CopyTo(destination);
			return num;
		}

		// Token: 0x06002BEB RID: 11243 RVA: 0x00095A8C File Offset: 0x00093C8C
		public override int Read(byte[] array, int offset, int count)
		{
			if (this.disposed)
			{
				throw new ObjectDisposedException(base.GetType().FullName);
			}
			if (array == null)
			{
				throw new ArgumentNullException("Destination array is null.");
			}
			if (!this.CanRead)
			{
				throw new InvalidOperationException("Stream does not support reading.");
			}
			int num = array.Length;
			if (offset < 0 || count < 0)
			{
				throw new ArgumentException("Dest or count is negative.");
			}
			if (offset > num)
			{
				throw new ArgumentException("destination offset is beyond array size");
			}
			if (offset + count > num)
			{
				throw new ArgumentException("Reading would overrun buffer");
			}
			return this.ReadInternal(array, offset, count);
		}

		// Token: 0x06002BEC RID: 11244 RVA: 0x00095B14 File Offset: 0x00093D14
		private unsafe void WriteInternal(byte[] array, int offset, int count)
		{
			if (count == 0)
			{
				return;
			}
			fixed (byte[] array2 = array)
			{
				byte* ptr;
				if (array == null || array2.Length == 0)
				{
					ptr = null;
				}
				else
				{
					ptr = &array2[0];
				}
				IntPtr intPtr = new IntPtr((void*)(ptr + offset));
				this.native.WriteZStream(intPtr, count);
			}
		}

		// Token: 0x06002BED RID: 11245 RVA: 0x00095B56 File Offset: 0x00093D56
		internal ValueTask WriteAsyncMemory(ReadOnlyMemory<byte> source, CancellationToken cancellationToken)
		{
			return base.WriteAsync(source, cancellationToken);
		}

		// Token: 0x06002BEE RID: 11246 RVA: 0x00095B60 File Offset: 0x00093D60
		internal void WriteCore(ReadOnlySpan<byte> source)
		{
			this.Write(source.ToArray(), 0, source.Length);
		}

		// Token: 0x06002BEF RID: 11247 RVA: 0x00095B78 File Offset: 0x00093D78
		public override void Write(byte[] array, int offset, int count)
		{
			if (this.disposed)
			{
				throw new ObjectDisposedException(base.GetType().FullName);
			}
			if (array == null)
			{
				throw new ArgumentNullException("array");
			}
			if (offset < 0)
			{
				throw new ArgumentOutOfRangeException("offset");
			}
			if (count < 0)
			{
				throw new ArgumentOutOfRangeException("count");
			}
			if (!this.CanWrite)
			{
				throw new NotSupportedException("Stream does not support writing");
			}
			if (offset > array.Length - count)
			{
				throw new ArgumentException("Buffer too small. count/offset wrong.");
			}
			this.WriteInternal(array, offset, count);
		}

		// Token: 0x06002BF0 RID: 11248 RVA: 0x00095BF9 File Offset: 0x00093DF9
		public override void Flush()
		{
			if (this.disposed)
			{
				throw new ObjectDisposedException(base.GetType().FullName);
			}
			if (this.CanWrite)
			{
				this.native.Flush();
			}
		}

		// Token: 0x06002BF1 RID: 11249 RVA: 0x00095C28 File Offset: 0x00093E28
		public override IAsyncResult BeginRead(byte[] array, int offset, int count, AsyncCallback asyncCallback, object asyncState)
		{
			if (this.disposed)
			{
				throw new ObjectDisposedException(base.GetType().FullName);
			}
			if (!this.CanRead)
			{
				throw new NotSupportedException("This stream does not support reading");
			}
			if (array == null)
			{
				throw new ArgumentNullException("array");
			}
			if (count < 0)
			{
				throw new ArgumentOutOfRangeException("count", "Must be >= 0");
			}
			if (offset < 0)
			{
				throw new ArgumentOutOfRangeException("offset", "Must be >= 0");
			}
			if (count + offset > array.Length)
			{
				throw new ArgumentException("Buffer too small. count/offset wrong.");
			}
			return new DeflateStream.ReadMethod(this.ReadInternal).BeginInvoke(array, offset, count, asyncCallback, asyncState);
		}

		// Token: 0x06002BF2 RID: 11250 RVA: 0x00095CC4 File Offset: 0x00093EC4
		public override IAsyncResult BeginWrite(byte[] array, int offset, int count, AsyncCallback asyncCallback, object asyncState)
		{
			if (this.disposed)
			{
				throw new ObjectDisposedException(base.GetType().FullName);
			}
			if (!this.CanWrite)
			{
				throw new InvalidOperationException("This stream does not support writing");
			}
			if (array == null)
			{
				throw new ArgumentNullException("array");
			}
			if (count < 0)
			{
				throw new ArgumentOutOfRangeException("count", "Must be >= 0");
			}
			if (offset < 0)
			{
				throw new ArgumentOutOfRangeException("offset", "Must be >= 0");
			}
			if (count + offset > array.Length)
			{
				throw new ArgumentException("Buffer too small. count/offset wrong.");
			}
			return new DeflateStream.WriteMethod(this.WriteInternal).BeginInvoke(array, offset, count, asyncCallback, asyncState);
		}

		// Token: 0x06002BF3 RID: 11251 RVA: 0x00095D60 File Offset: 0x00093F60
		public override int EndRead(IAsyncResult asyncResult)
		{
			if (asyncResult == null)
			{
				throw new ArgumentNullException("asyncResult");
			}
			AsyncResult asyncResult2 = asyncResult as AsyncResult;
			if (asyncResult2 == null)
			{
				throw new ArgumentException("Invalid IAsyncResult", "asyncResult");
			}
			DeflateStream.ReadMethod readMethod = asyncResult2.AsyncDelegate as DeflateStream.ReadMethod;
			if (readMethod == null)
			{
				throw new ArgumentException("Invalid IAsyncResult", "asyncResult");
			}
			return readMethod.EndInvoke(asyncResult);
		}

		// Token: 0x06002BF4 RID: 11252 RVA: 0x00095DB8 File Offset: 0x00093FB8
		public override void EndWrite(IAsyncResult asyncResult)
		{
			if (asyncResult == null)
			{
				throw new ArgumentNullException("asyncResult");
			}
			AsyncResult asyncResult2 = asyncResult as AsyncResult;
			if (asyncResult2 == null)
			{
				throw new ArgumentException("Invalid IAsyncResult", "asyncResult");
			}
			DeflateStream.WriteMethod writeMethod = asyncResult2.AsyncDelegate as DeflateStream.WriteMethod;
			if (writeMethod == null)
			{
				throw new ArgumentException("Invalid IAsyncResult", "asyncResult");
			}
			writeMethod.EndInvoke(asyncResult);
		}

		// Token: 0x06002BF5 RID: 11253 RVA: 0x000044FA File Offset: 0x000026FA
		public override long Seek(long offset, SeekOrigin origin)
		{
			throw new NotSupportedException();
		}

		// Token: 0x06002BF6 RID: 11254 RVA: 0x000044FA File Offset: 0x000026FA
		public override void SetLength(long value)
		{
			throw new NotSupportedException();
		}

		// Token: 0x170008F5 RID: 2293
		// (get) Token: 0x06002BF7 RID: 11255 RVA: 0x00095E0F File Offset: 0x0009400F
		public Stream BaseStream
		{
			get
			{
				return this.base_stream;
			}
		}

		// Token: 0x170008F6 RID: 2294
		// (get) Token: 0x06002BF8 RID: 11256 RVA: 0x00095E17 File Offset: 0x00094017
		public override bool CanRead
		{
			get
			{
				return !this.disposed && this.mode == CompressionMode.Decompress && this.base_stream.CanRead;
			}
		}

		// Token: 0x170008F7 RID: 2295
		// (get) Token: 0x06002BF9 RID: 11257 RVA: 0x00003062 File Offset: 0x00001262
		public override bool CanSeek
		{
			get
			{
				return false;
			}
		}

		// Token: 0x170008F8 RID: 2296
		// (get) Token: 0x06002BFA RID: 11258 RVA: 0x00095E36 File Offset: 0x00094036
		public override bool CanWrite
		{
			get
			{
				return !this.disposed && this.mode == CompressionMode.Compress && this.base_stream.CanWrite;
			}
		}

		// Token: 0x170008F9 RID: 2297
		// (get) Token: 0x06002BFB RID: 11259 RVA: 0x000044FA File Offset: 0x000026FA
		public override long Length
		{
			get
			{
				throw new NotSupportedException();
			}
		}

		// Token: 0x170008FA RID: 2298
		// (get) Token: 0x06002BFC RID: 11260 RVA: 0x000044FA File Offset: 0x000026FA
		// (set) Token: 0x06002BFD RID: 11261 RVA: 0x000044FA File Offset: 0x000026FA
		public override long Position
		{
			get
			{
				throw new NotSupportedException();
			}
			set
			{
				throw new NotSupportedException();
			}
		}

		// Token: 0x040017AC RID: 6060
		private Stream base_stream;

		// Token: 0x040017AD RID: 6061
		private CompressionMode mode;

		// Token: 0x040017AE RID: 6062
		private bool leaveOpen;

		// Token: 0x040017AF RID: 6063
		private bool disposed;

		// Token: 0x040017B0 RID: 6064
		private DeflateStreamNative native;

		// Token: 0x02000547 RID: 1351
		// (Invoke) Token: 0x06002BFF RID: 11263
		private delegate int ReadMethod(byte[] array, int offset, int count);

		// Token: 0x02000548 RID: 1352
		// (Invoke) Token: 0x06002C03 RID: 11267
		private delegate void WriteMethod(byte[] array, int offset, int count);
	}
}
