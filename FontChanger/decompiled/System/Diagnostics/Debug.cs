using System;
using System.Globalization;
using System.Security.Permissions;

namespace System.Diagnostics
{
	// Token: 0x02000215 RID: 533
	public static class Debug
	{
		// Token: 0x17000271 RID: 625
		// (get) Token: 0x06000F57 RID: 3927 RVA: 0x00044C16 File Offset: 0x00042E16
		public static TraceListenerCollection Listeners
		{
			[SecurityPermission(SecurityAction.LinkDemand, Flags = SecurityPermissionFlag.UnmanagedCode)]
			[HostProtection(SecurityAction.LinkDemand, SharedState = true)]
			get
			{
				return TraceInternal.Listeners;
			}
		}

		// Token: 0x17000272 RID: 626
		// (get) Token: 0x06000F58 RID: 3928 RVA: 0x00044C1D File Offset: 0x00042E1D
		// (set) Token: 0x06000F59 RID: 3929 RVA: 0x00044C24 File Offset: 0x00042E24
		public static bool AutoFlush
		{
			[SecurityPermission(SecurityAction.LinkDemand, Flags = SecurityPermissionFlag.UnmanagedCode)]
			get
			{
				return TraceInternal.AutoFlush;
			}
			[SecurityPermission(SecurityAction.LinkDemand, Flags = SecurityPermissionFlag.UnmanagedCode)]
			set
			{
				TraceInternal.AutoFlush = value;
			}
		}

		// Token: 0x17000273 RID: 627
		// (get) Token: 0x06000F5A RID: 3930 RVA: 0x00044C2C File Offset: 0x00042E2C
		// (set) Token: 0x06000F5B RID: 3931 RVA: 0x00044C33 File Offset: 0x00042E33
		public static int IndentLevel
		{
			get
			{
				return TraceInternal.IndentLevel;
			}
			set
			{
				TraceInternal.IndentLevel = value;
			}
		}

		// Token: 0x17000274 RID: 628
		// (get) Token: 0x06000F5C RID: 3932 RVA: 0x00044C3B File Offset: 0x00042E3B
		// (set) Token: 0x06000F5D RID: 3933 RVA: 0x00044C42 File Offset: 0x00042E42
		public static int IndentSize
		{
			get
			{
				return TraceInternal.IndentSize;
			}
			set
			{
				TraceInternal.IndentSize = value;
			}
		}

		// Token: 0x06000F5E RID: 3934 RVA: 0x00044C4A File Offset: 0x00042E4A
		[Conditional("DEBUG")]
		public static void Flush()
		{
			TraceInternal.Flush();
		}

		// Token: 0x06000F5F RID: 3935 RVA: 0x00044C51 File Offset: 0x00042E51
		[Conditional("DEBUG")]
		[SecurityPermission(SecurityAction.LinkDemand, Flags = SecurityPermissionFlag.UnmanagedCode)]
		public static void Close()
		{
			TraceInternal.Close();
		}

		// Token: 0x06000F60 RID: 3936 RVA: 0x00044C58 File Offset: 0x00042E58
		[Conditional("DEBUG")]
		public static void Assert(bool condition)
		{
			TraceInternal.Assert(condition);
		}

		// Token: 0x06000F61 RID: 3937 RVA: 0x00044C60 File Offset: 0x00042E60
		[Conditional("DEBUG")]
		public static void Assert(bool condition, string message)
		{
			TraceInternal.Assert(condition, message);
		}

		// Token: 0x06000F62 RID: 3938 RVA: 0x00044C69 File Offset: 0x00042E69
		[Conditional("DEBUG")]
		public static void Assert(bool condition, string message, string detailMessage)
		{
			TraceInternal.Assert(condition, message, detailMessage);
		}

		// Token: 0x06000F63 RID: 3939 RVA: 0x00044C73 File Offset: 0x00042E73
		[Conditional("DEBUG")]
		public static void Assert(bool condition, string message, string detailMessageFormat, params object[] args)
		{
			TraceInternal.Assert(condition, message, string.Format(CultureInfo.InvariantCulture, detailMessageFormat, args));
		}

		// Token: 0x06000F64 RID: 3940 RVA: 0x00044C88 File Offset: 0x00042E88
		[Conditional("DEBUG")]
		public static void Fail(string message)
		{
			TraceInternal.Fail(message);
		}

		// Token: 0x06000F65 RID: 3941 RVA: 0x00044C90 File Offset: 0x00042E90
		[Conditional("DEBUG")]
		public static void Fail(string message, string detailMessage)
		{
			TraceInternal.Fail(message, detailMessage);
		}

		// Token: 0x06000F66 RID: 3942 RVA: 0x00044C99 File Offset: 0x00042E99
		[Conditional("DEBUG")]
		public static void Print(string message)
		{
			TraceInternal.WriteLine(message);
		}

		// Token: 0x06000F67 RID: 3943 RVA: 0x00044CA1 File Offset: 0x00042EA1
		[Conditional("DEBUG")]
		public static void Print(string format, params object[] args)
		{
			TraceInternal.WriteLine(string.Format(CultureInfo.InvariantCulture, format, args));
		}

		// Token: 0x06000F68 RID: 3944 RVA: 0x00044CB4 File Offset: 0x00042EB4
		[Conditional("DEBUG")]
		public static void Write(string message)
		{
			TraceInternal.Write(message);
		}

		// Token: 0x06000F69 RID: 3945 RVA: 0x00044CBC File Offset: 0x00042EBC
		[Conditional("DEBUG")]
		public static void Write(object value)
		{
			TraceInternal.Write(value);
		}

		// Token: 0x06000F6A RID: 3946 RVA: 0x00044CC4 File Offset: 0x00042EC4
		[Conditional("DEBUG")]
		public static void Write(string message, string category)
		{
			TraceInternal.Write(message, category);
		}

		// Token: 0x06000F6B RID: 3947 RVA: 0x00044CCD File Offset: 0x00042ECD
		[Conditional("DEBUG")]
		public static void Write(object value, string category)
		{
			TraceInternal.Write(value, category);
		}

		// Token: 0x06000F6C RID: 3948 RVA: 0x00044C99 File Offset: 0x00042E99
		[Conditional("DEBUG")]
		public static void WriteLine(string message)
		{
			TraceInternal.WriteLine(message);
		}

		// Token: 0x06000F6D RID: 3949 RVA: 0x00044CD6 File Offset: 0x00042ED6
		[Conditional("DEBUG")]
		public static void WriteLine(object value)
		{
			TraceInternal.WriteLine(value);
		}

		// Token: 0x06000F6E RID: 3950 RVA: 0x00044CDE File Offset: 0x00042EDE
		[Conditional("DEBUG")]
		public static void WriteLine(string message, string category)
		{
			TraceInternal.WriteLine(message, category);
		}

		// Token: 0x06000F6F RID: 3951 RVA: 0x00044CE7 File Offset: 0x00042EE7
		[Conditional("DEBUG")]
		public static void WriteLine(object value, string category)
		{
			TraceInternal.WriteLine(value, category);
		}

		// Token: 0x06000F70 RID: 3952 RVA: 0x00044CA1 File Offset: 0x00042EA1
		[Conditional("DEBUG")]
		public static void WriteLine(string format, params object[] args)
		{
			TraceInternal.WriteLine(string.Format(CultureInfo.InvariantCulture, format, args));
		}

		// Token: 0x06000F71 RID: 3953 RVA: 0x00044CF0 File Offset: 0x00042EF0
		[Conditional("DEBUG")]
		public static void WriteIf(bool condition, string message)
		{
			TraceInternal.WriteIf(condition, message);
		}

		// Token: 0x06000F72 RID: 3954 RVA: 0x00044CF9 File Offset: 0x00042EF9
		[Conditional("DEBUG")]
		public static void WriteIf(bool condition, object value)
		{
			TraceInternal.WriteIf(condition, value);
		}

		// Token: 0x06000F73 RID: 3955 RVA: 0x00044D02 File Offset: 0x00042F02
		[Conditional("DEBUG")]
		public static void WriteIf(bool condition, string message, string category)
		{
			TraceInternal.WriteIf(condition, message, category);
		}

		// Token: 0x06000F74 RID: 3956 RVA: 0x00044D0C File Offset: 0x00042F0C
		[Conditional("DEBUG")]
		public static void WriteIf(bool condition, object value, string category)
		{
			TraceInternal.WriteIf(condition, value, category);
		}

		// Token: 0x06000F75 RID: 3957 RVA: 0x00044D16 File Offset: 0x00042F16
		[Conditional("DEBUG")]
		public static void WriteLineIf(bool condition, string message)
		{
			TraceInternal.WriteLineIf(condition, message);
		}

		// Token: 0x06000F76 RID: 3958 RVA: 0x00044D1F File Offset: 0x00042F1F
		[Conditional("DEBUG")]
		public static void WriteLineIf(bool condition, object value)
		{
			TraceInternal.WriteLineIf(condition, value);
		}

		// Token: 0x06000F77 RID: 3959 RVA: 0x00044D28 File Offset: 0x00042F28
		[Conditional("DEBUG")]
		public static void WriteLineIf(bool condition, string message, string category)
		{
			TraceInternal.WriteLineIf(condition, message, category);
		}

		// Token: 0x06000F78 RID: 3960 RVA: 0x00044D32 File Offset: 0x00042F32
		[Conditional("DEBUG")]
		public static void WriteLineIf(bool condition, object value, string category)
		{
			TraceInternal.WriteLineIf(condition, value, category);
		}

		// Token: 0x06000F79 RID: 3961 RVA: 0x00044D3C File Offset: 0x00042F3C
		[Conditional("DEBUG")]
		public static void Indent()
		{
			TraceInternal.Indent();
		}

		// Token: 0x06000F7A RID: 3962 RVA: 0x00044D43 File Offset: 0x00042F43
		[Conditional("DEBUG")]
		public static void Unindent()
		{
			TraceInternal.Unindent();
		}
	}
}
