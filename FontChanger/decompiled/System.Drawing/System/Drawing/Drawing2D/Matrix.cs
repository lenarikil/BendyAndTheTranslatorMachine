using System;
using System.Runtime.InteropServices;

namespace System.Drawing.Drawing2D
{
	// Token: 0x02000157 RID: 343
	public sealed class Matrix : MarshalByRefObject, IDisposable
	{
		// Token: 0x06000EE0 RID: 3808 RVA: 0x00021F0B File Offset: 0x0002010B
		internal Matrix(IntPtr ptr)
		{
			this.nativeMatrix = ptr;
		}

		// Token: 0x06000EE1 RID: 3809 RVA: 0x00021F1A File Offset: 0x0002011A
		public Matrix()
		{
			GDIPlus.CheckStatus(GDIPlus.GdipCreateMatrix(out this.nativeMatrix));
		}

		// Token: 0x06000EE2 RID: 3810 RVA: 0x00021F32 File Offset: 0x00020132
		public Matrix(Rectangle rect, Point[] plgpts)
		{
			if (plgpts == null)
			{
				throw new ArgumentNullException("plgpts");
			}
			if (plgpts.Length != 3)
			{
				throw new ArgumentException("plgpts");
			}
			GDIPlus.CheckStatus(GDIPlus.GdipCreateMatrix3I(ref rect, plgpts, out this.nativeMatrix));
		}

		// Token: 0x06000EE3 RID: 3811 RVA: 0x00021F6C File Offset: 0x0002016C
		public Matrix(RectangleF rect, PointF[] plgpts)
		{
			if (plgpts == null)
			{
				throw new ArgumentNullException("plgpts");
			}
			if (plgpts.Length != 3)
			{
				throw new ArgumentException("plgpts");
			}
			GDIPlus.CheckStatus(GDIPlus.GdipCreateMatrix3(ref rect, plgpts, out this.nativeMatrix));
		}

		// Token: 0x06000EE4 RID: 3812 RVA: 0x00021FA6 File Offset: 0x000201A6
		public Matrix(float m11, float m12, float m21, float m22, float dx, float dy)
		{
			GDIPlus.CheckStatus(GDIPlus.GdipCreateMatrix2(m11, m12, m21, m22, dx, dy, out this.nativeMatrix));
		}

		// Token: 0x170003DE RID: 990
		// (get) Token: 0x06000EE5 RID: 3813 RVA: 0x00021FC8 File Offset: 0x000201C8
		public float[] Elements
		{
			get
			{
				float[] array = new float[6];
				IntPtr intPtr = Marshal.AllocHGlobal(Marshal.SizeOf(typeof(float)) * 6);
				try
				{
					GDIPlus.CheckStatus(GDIPlus.GdipGetMatrixElements(this.nativeMatrix, intPtr));
					Marshal.Copy(intPtr, array, 0, 6);
				}
				finally
				{
					Marshal.FreeHGlobal(intPtr);
				}
				return array;
			}
		}

		// Token: 0x170003DF RID: 991
		// (get) Token: 0x06000EE6 RID: 3814 RVA: 0x00022028 File Offset: 0x00020228
		public bool IsIdentity
		{
			get
			{
				bool flag;
				GDIPlus.CheckStatus(GDIPlus.GdipIsMatrixIdentity(this.nativeMatrix, out flag));
				return flag;
			}
		}

		// Token: 0x170003E0 RID: 992
		// (get) Token: 0x06000EE7 RID: 3815 RVA: 0x00022048 File Offset: 0x00020248
		public bool IsInvertible
		{
			get
			{
				bool flag;
				GDIPlus.CheckStatus(GDIPlus.GdipIsMatrixInvertible(this.nativeMatrix, out flag));
				return flag;
			}
		}

		// Token: 0x170003E1 RID: 993
		// (get) Token: 0x06000EE8 RID: 3816 RVA: 0x00022068 File Offset: 0x00020268
		public float OffsetX
		{
			get
			{
				return this.Elements[4];
			}
		}

		// Token: 0x170003E2 RID: 994
		// (get) Token: 0x06000EE9 RID: 3817 RVA: 0x00022072 File Offset: 0x00020272
		public float OffsetY
		{
			get
			{
				return this.Elements[5];
			}
		}

		// Token: 0x06000EEA RID: 3818 RVA: 0x0002207C File Offset: 0x0002027C
		public Matrix Clone()
		{
			IntPtr intPtr;
			GDIPlus.CheckStatus(GDIPlus.GdipCloneMatrix(this.nativeMatrix, out intPtr));
			return new Matrix(intPtr);
		}

		// Token: 0x06000EEB RID: 3819 RVA: 0x000220A1 File Offset: 0x000202A1
		public void Dispose()
		{
			if (this.nativeMatrix != IntPtr.Zero)
			{
				GDIPlus.CheckStatus(GDIPlus.GdipDeleteMatrix(this.nativeMatrix));
				this.nativeMatrix = IntPtr.Zero;
			}
			GC.SuppressFinalize(this);
		}

		// Token: 0x06000EEC RID: 3820 RVA: 0x000220D8 File Offset: 0x000202D8
		public override bool Equals(object obj)
		{
			Matrix matrix = obj as Matrix;
			if (matrix != null)
			{
				bool flag;
				GDIPlus.CheckStatus(GDIPlus.GdipIsMatrixEqual(this.nativeMatrix, matrix.nativeMatrix, out flag));
				return flag;
			}
			return false;
		}

		// Token: 0x06000EED RID: 3821 RVA: 0x0002210C File Offset: 0x0002030C
		~Matrix()
		{
			this.Dispose();
		}

		// Token: 0x06000EEE RID: 3822 RVA: 0x00003BAB File Offset: 0x00001DAB
		public override int GetHashCode()
		{
			return base.GetHashCode();
		}

		// Token: 0x06000EEF RID: 3823 RVA: 0x00022138 File Offset: 0x00020338
		public void Invert()
		{
			GDIPlus.CheckStatus(GDIPlus.GdipInvertMatrix(this.nativeMatrix));
		}

		// Token: 0x06000EF0 RID: 3824 RVA: 0x0002214A File Offset: 0x0002034A
		public void Multiply(Matrix matrix)
		{
			this.Multiply(matrix, MatrixOrder.Prepend);
		}

		// Token: 0x06000EF1 RID: 3825 RVA: 0x00022154 File Offset: 0x00020354
		public void Multiply(Matrix matrix, MatrixOrder order)
		{
			if (matrix == null)
			{
				throw new ArgumentNullException("matrix");
			}
			GDIPlus.CheckStatus(GDIPlus.GdipMultiplyMatrix(this.nativeMatrix, matrix.nativeMatrix, order));
		}

		// Token: 0x06000EF2 RID: 3826 RVA: 0x0002217B File Offset: 0x0002037B
		public void Reset()
		{
			GDIPlus.CheckStatus(GDIPlus.GdipSetMatrixElements(this.nativeMatrix, 1f, 0f, 0f, 1f, 0f, 0f));
		}

		// Token: 0x06000EF3 RID: 3827 RVA: 0x000221AB File Offset: 0x000203AB
		public void Rotate(float angle)
		{
			this.Rotate(angle, MatrixOrder.Prepend);
		}

		// Token: 0x06000EF4 RID: 3828 RVA: 0x000221B5 File Offset: 0x000203B5
		public void Rotate(float angle, MatrixOrder order)
		{
			GDIPlus.CheckStatus(GDIPlus.GdipRotateMatrix(this.nativeMatrix, angle, order));
		}

		// Token: 0x06000EF5 RID: 3829 RVA: 0x000221C9 File Offset: 0x000203C9
		public void RotateAt(float angle, PointF point)
		{
			this.RotateAt(angle, point, MatrixOrder.Prepend);
		}

		// Token: 0x06000EF6 RID: 3830 RVA: 0x000221D4 File Offset: 0x000203D4
		public void RotateAt(float angle, PointF point, MatrixOrder order)
		{
			if (order < MatrixOrder.Prepend || order > MatrixOrder.Append)
			{
				throw new ArgumentException("order");
			}
			angle *= 0.017453292f;
			float num = (float)Math.Cos((double)angle);
			float num2 = (float)Math.Sin((double)angle);
			float num3 = -point.X * num + point.Y * num2 + point.X;
			float num4 = -point.X * num2 - point.Y * num + point.Y;
			float[] elements = this.Elements;
			Status status;
			if (order == MatrixOrder.Prepend)
			{
				status = GDIPlus.GdipSetMatrixElements(this.nativeMatrix, num * elements[0] + num2 * elements[2], num * elements[1] + num2 * elements[3], -num2 * elements[0] + num * elements[2], -num2 * elements[1] + num * elements[3], num3 * elements[0] + num4 * elements[2] + elements[4], num3 * elements[1] + num4 * elements[3] + elements[5]);
			}
			else
			{
				status = GDIPlus.GdipSetMatrixElements(this.nativeMatrix, elements[0] * num + elements[1] * -num2, elements[0] * num2 + elements[1] * num, elements[2] * num + elements[3] * -num2, elements[2] * num2 + elements[3] * num, elements[4] * num + elements[5] * -num2 + num3, elements[4] * num2 + elements[5] * num + num4);
			}
			GDIPlus.CheckStatus(status);
		}

		// Token: 0x06000EF7 RID: 3831 RVA: 0x00022326 File Offset: 0x00020526
		public void Scale(float scaleX, float scaleY)
		{
			this.Scale(scaleX, scaleY, MatrixOrder.Prepend);
		}

		// Token: 0x06000EF8 RID: 3832 RVA: 0x00022331 File Offset: 0x00020531
		public void Scale(float scaleX, float scaleY, MatrixOrder order)
		{
			GDIPlus.CheckStatus(GDIPlus.GdipScaleMatrix(this.nativeMatrix, scaleX, scaleY, order));
		}

		// Token: 0x06000EF9 RID: 3833 RVA: 0x00022346 File Offset: 0x00020546
		public void Shear(float shearX, float shearY)
		{
			this.Shear(shearX, shearY, MatrixOrder.Prepend);
		}

		// Token: 0x06000EFA RID: 3834 RVA: 0x00022351 File Offset: 0x00020551
		public void Shear(float shearX, float shearY, MatrixOrder order)
		{
			GDIPlus.CheckStatus(GDIPlus.GdipShearMatrix(this.nativeMatrix, shearX, shearY, order));
		}

		// Token: 0x06000EFB RID: 3835 RVA: 0x00022366 File Offset: 0x00020566
		public void TransformPoints(Point[] pts)
		{
			if (pts == null)
			{
				throw new ArgumentNullException("pts");
			}
			GDIPlus.CheckStatus(GDIPlus.GdipTransformMatrixPointsI(this.nativeMatrix, pts, pts.Length));
		}

		// Token: 0x06000EFC RID: 3836 RVA: 0x0002238A File Offset: 0x0002058A
		public void TransformPoints(PointF[] pts)
		{
			if (pts == null)
			{
				throw new ArgumentNullException("pts");
			}
			GDIPlus.CheckStatus(GDIPlus.GdipTransformMatrixPoints(this.nativeMatrix, pts, pts.Length));
		}

		// Token: 0x06000EFD RID: 3837 RVA: 0x000223AE File Offset: 0x000205AE
		public void TransformVectors(Point[] pts)
		{
			if (pts == null)
			{
				throw new ArgumentNullException("pts");
			}
			GDIPlus.CheckStatus(GDIPlus.GdipVectorTransformMatrixPointsI(this.nativeMatrix, pts, pts.Length));
		}

		// Token: 0x06000EFE RID: 3838 RVA: 0x000223D2 File Offset: 0x000205D2
		public void TransformVectors(PointF[] pts)
		{
			if (pts == null)
			{
				throw new ArgumentNullException("pts");
			}
			GDIPlus.CheckStatus(GDIPlus.GdipVectorTransformMatrixPoints(this.nativeMatrix, pts, pts.Length));
		}

		// Token: 0x06000EFF RID: 3839 RVA: 0x000223F6 File Offset: 0x000205F6
		public void Translate(float offsetX, float offsetY)
		{
			this.Translate(offsetX, offsetY, MatrixOrder.Prepend);
		}

		// Token: 0x06000F00 RID: 3840 RVA: 0x00022401 File Offset: 0x00020601
		public void Translate(float offsetX, float offsetY, MatrixOrder order)
		{
			GDIPlus.CheckStatus(GDIPlus.GdipTranslateMatrix(this.nativeMatrix, offsetX, offsetY, order));
		}

		// Token: 0x06000F01 RID: 3841 RVA: 0x00022416 File Offset: 0x00020616
		public void VectorTransformPoints(Point[] pts)
		{
			this.TransformVectors(pts);
		}

		// Token: 0x170003E3 RID: 995
		// (get) Token: 0x06000F02 RID: 3842 RVA: 0x0002241F File Offset: 0x0002061F
		// (set) Token: 0x06000F03 RID: 3843 RVA: 0x00022427 File Offset: 0x00020627
		internal IntPtr NativeObject
		{
			get
			{
				return this.nativeMatrix;
			}
			set
			{
				this.nativeMatrix = value;
			}
		}

		// Token: 0x04000B78 RID: 2936
		internal IntPtr nativeMatrix;
	}
}
