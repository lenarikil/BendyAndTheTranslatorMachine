using System;
using System.Drawing.Internal;
using System.Runtime.InteropServices;

namespace System.Drawing.Drawing2D
{
	// Token: 0x02000140 RID: 320
	public sealed class GraphicsPathIterator : MarshalByRefObject, IDisposable
	{
		// Token: 0x06000E2E RID: 3630 RVA: 0x00020148 File Offset: 0x0001E348
		public GraphicsPathIterator(GraphicsPath path)
		{
			IntPtr zero = IntPtr.Zero;
			int num = GDIPlus.GdipCreatePathIter(out zero, new HandleRef(path, (path == null) ? IntPtr.Zero : path.nativePath));
			if (num != 0)
			{
				throw SafeNativeMethods.Gdip.StatusException(num);
			}
			this.nativeIter = zero;
		}

		// Token: 0x06000E2F RID: 3631 RVA: 0x00020190 File Offset: 0x0001E390
		public void Dispose()
		{
			this.Dispose(true);
			GC.SuppressFinalize(this);
		}

		// Token: 0x06000E30 RID: 3632 RVA: 0x000201A0 File Offset: 0x0001E3A0
		private void Dispose(bool disposing)
		{
			if (this.nativeIter != IntPtr.Zero)
			{
				try
				{
					GDIPlus.GdipDeletePathIter(new HandleRef(this, this.nativeIter));
				}
				catch (Exception ex)
				{
					if (ClientUtils.IsSecurityOrCriticalException(ex))
					{
						throw;
					}
				}
				finally
				{
					this.nativeIter = IntPtr.Zero;
				}
			}
		}

		// Token: 0x06000E31 RID: 3633 RVA: 0x00020208 File Offset: 0x0001E408
		~GraphicsPathIterator()
		{
			this.Dispose(false);
		}

		// Token: 0x06000E32 RID: 3634 RVA: 0x00020238 File Offset: 0x0001E438
		public int NextSubpath(out int startIndex, out int endIndex, out bool isClosed)
		{
			int num2;
			int num3;
			int num4;
			int num = GDIPlus.GdipPathIterNextSubpath(new HandleRef(this, this.nativeIter), out num2, out num3, out num4, out isClosed);
			if (num != 0)
			{
				throw SafeNativeMethods.Gdip.StatusException(num);
			}
			startIndex = num3;
			endIndex = num4;
			return num2;
		}

		// Token: 0x06000E33 RID: 3635 RVA: 0x00020270 File Offset: 0x0001E470
		public int NextSubpath(GraphicsPath path, out bool isClosed)
		{
			int num2;
			int num = GDIPlus.GdipPathIterNextSubpathPath(new HandleRef(this, this.nativeIter), out num2, new HandleRef(path, (path == null) ? IntPtr.Zero : path.nativePath), out isClosed);
			if (num != 0)
			{
				throw SafeNativeMethods.Gdip.StatusException(num);
			}
			return num2;
		}

		// Token: 0x06000E34 RID: 3636 RVA: 0x000202B4 File Offset: 0x0001E4B4
		public int NextPathType(out byte pathType, out int startIndex, out int endIndex)
		{
			int num2;
			int num = GDIPlus.GdipPathIterNextPathType(new HandleRef(this, this.nativeIter), out num2, out pathType, out startIndex, out endIndex);
			if (num != 0)
			{
				throw SafeNativeMethods.Gdip.StatusException(num);
			}
			return num2;
		}

		// Token: 0x06000E35 RID: 3637 RVA: 0x000202E4 File Offset: 0x0001E4E4
		public int NextMarker(out int startIndex, out int endIndex)
		{
			int num2;
			int num = GDIPlus.GdipPathIterNextMarker(new HandleRef(this, this.nativeIter), out num2, out startIndex, out endIndex);
			if (num != 0)
			{
				throw SafeNativeMethods.Gdip.StatusException(num);
			}
			return num2;
		}

		// Token: 0x06000E36 RID: 3638 RVA: 0x00020314 File Offset: 0x0001E514
		public int NextMarker(GraphicsPath path)
		{
			int num2;
			int num = GDIPlus.GdipPathIterNextMarkerPath(new HandleRef(this, this.nativeIter), out num2, new HandleRef(path, (path == null) ? IntPtr.Zero : path.nativePath));
			if (num != 0)
			{
				throw SafeNativeMethods.Gdip.StatusException(num);
			}
			return num2;
		}

		// Token: 0x170003C7 RID: 967
		// (get) Token: 0x06000E37 RID: 3639 RVA: 0x00020358 File Offset: 0x0001E558
		public int Count
		{
			get
			{
				int num2;
				int num = GDIPlus.GdipPathIterGetCount(new HandleRef(this, this.nativeIter), out num2);
				if (num != 0)
				{
					throw SafeNativeMethods.Gdip.StatusException(num);
				}
				return num2;
			}
		}

		// Token: 0x170003C8 RID: 968
		// (get) Token: 0x06000E38 RID: 3640 RVA: 0x00020384 File Offset: 0x0001E584
		public int SubpathCount
		{
			get
			{
				int num2;
				int num = GDIPlus.GdipPathIterGetSubpathCount(new HandleRef(this, this.nativeIter), out num2);
				if (num != 0)
				{
					throw SafeNativeMethods.Gdip.StatusException(num);
				}
				return num2;
			}
		}

		// Token: 0x06000E39 RID: 3641 RVA: 0x000203B0 File Offset: 0x0001E5B0
		public bool HasCurve()
		{
			bool flag;
			int num = GDIPlus.GdipPathIterHasCurve(new HandleRef(this, this.nativeIter), out flag);
			if (num != 0)
			{
				throw SafeNativeMethods.Gdip.StatusException(num);
			}
			return flag;
		}

		// Token: 0x06000E3A RID: 3642 RVA: 0x000203DC File Offset: 0x0001E5DC
		public void Rewind()
		{
			int num = GDIPlus.GdipPathIterRewind(new HandleRef(this, this.nativeIter));
			if (num != 0)
			{
				throw SafeNativeMethods.Gdip.StatusException(num);
			}
		}

		// Token: 0x06000E3B RID: 3643 RVA: 0x00020408 File Offset: 0x0001E608
		public int Enumerate(ref PointF[] points, ref byte[] types)
		{
			if (points.Length != types.Length)
			{
				throw SafeNativeMethods.Gdip.StatusException(2);
			}
			int num = 0;
			int num2 = Marshal.SizeOf(typeof(GPPOINTF));
			int num3 = points.Length;
			byte[] array = new byte[num3];
			IntPtr intPtr = Marshal.AllocHGlobal(checked(num3 * num2));
			try
			{
				int num4 = GDIPlus.GdipPathIterEnumerate(new HandleRef(this, this.nativeIter), out num, intPtr, array, num3);
				if (num4 != 0)
				{
					throw SafeNativeMethods.Gdip.StatusException(num4);
				}
				if (num < num3)
				{
					SafeNativeMethods.ZeroMemory(checked((long)intPtr + num * num2), (ulong)((long)((num3 - num) * num2)));
				}
				points = SafeNativeMethods.Gdip.ConvertGPPOINTFArrayF(intPtr, num3);
				array.CopyTo(types, 0);
			}
			finally
			{
				Marshal.FreeHGlobal(intPtr);
			}
			return num;
		}

		// Token: 0x06000E3C RID: 3644 RVA: 0x000204C0 File Offset: 0x0001E6C0
		public int CopyData(ref PointF[] points, ref byte[] types, int startIndex, int endIndex)
		{
			if (points.Length != types.Length || endIndex - startIndex + 1 > points.Length)
			{
				throw SafeNativeMethods.Gdip.StatusException(2);
			}
			int num = 0;
			int num2 = Marshal.SizeOf(typeof(GPPOINTF));
			int num3 = points.Length;
			byte[] array = new byte[num3];
			IntPtr intPtr = Marshal.AllocHGlobal(checked(num3 * num2));
			try
			{
				int num4 = GDIPlus.GdipPathIterCopyData(new HandleRef(this, this.nativeIter), out num, intPtr, array, startIndex, endIndex);
				if (num4 != 0)
				{
					throw SafeNativeMethods.Gdip.StatusException(num4);
				}
				if (num < num3)
				{
					SafeNativeMethods.ZeroMemory(checked((long)intPtr + num * num2), (ulong)((long)((num3 - num) * num2)));
				}
				points = SafeNativeMethods.Gdip.ConvertGPPOINTFArrayF(intPtr, num3);
				array.CopyTo(types, 0);
			}
			finally
			{
				Marshal.FreeHGlobal(intPtr);
			}
			return num;
		}

		// Token: 0x04000AE1 RID: 2785
		internal IntPtr nativeIter;
	}
}
