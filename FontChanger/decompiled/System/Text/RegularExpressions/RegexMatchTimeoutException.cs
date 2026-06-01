using System;
using System.Runtime.Serialization;

namespace System.Text.RegularExpressions
{
	// Token: 0x02000206 RID: 518
	[Serializable]
	public class RegexMatchTimeoutException : TimeoutException, ISerializable
	{
		// Token: 0x06000E9B RID: 3739 RVA: 0x0003FF4C File Offset: 0x0003E14C
		public RegexMatchTimeoutException(string regexInput, string regexPattern, TimeSpan matchTimeout)
			: base("The RegEx engine has timed out while trying to match a pattern to an input string. This can occur for many reasons, including very large inputs or excessive backtracking caused by nested quantifiers, back-references and other factors.")
		{
			this.Input = regexInput;
			this.Pattern = regexPattern;
			this.MatchTimeout = matchTimeout;
		}

		// Token: 0x06000E9C RID: 3740 RVA: 0x0003FF9C File Offset: 0x0003E19C
		public RegexMatchTimeoutException()
		{
		}

		// Token: 0x06000E9D RID: 3741 RVA: 0x0003FFC7 File Offset: 0x0003E1C7
		public RegexMatchTimeoutException(string message)
			: base(message)
		{
		}

		// Token: 0x06000E9E RID: 3742 RVA: 0x0003FFF3 File Offset: 0x0003E1F3
		public RegexMatchTimeoutException(string message, Exception inner)
			: base(message, inner)
		{
		}

		// Token: 0x06000E9F RID: 3743 RVA: 0x00040020 File Offset: 0x0003E220
		protected RegexMatchTimeoutException(SerializationInfo info, StreamingContext context)
			: base(info, context)
		{
			this.Input = info.GetString("regexInput");
			this.Pattern = info.GetString("regexPattern");
			this.MatchTimeout = new TimeSpan(info.GetInt64("timeoutTicks"));
		}

		// Token: 0x06000EA0 RID: 3744 RVA: 0x00040090 File Offset: 0x0003E290
		void ISerializable.GetObjectData(SerializationInfo info, StreamingContext context)
		{
			base.GetObjectData(info, context);
			info.AddValue("regexInput", this.Input);
			info.AddValue("regexPattern", this.Pattern);
			info.AddValue("timeoutTicks", this.MatchTimeout.Ticks);
		}

		// Token: 0x17000264 RID: 612
		// (get) Token: 0x06000EA1 RID: 3745 RVA: 0x000400E0 File Offset: 0x0003E2E0
		public string Input { get; } = string.Empty;

		// Token: 0x17000265 RID: 613
		// (get) Token: 0x06000EA2 RID: 3746 RVA: 0x000400E8 File Offset: 0x0003E2E8
		public string Pattern { get; } = string.Empty;

		// Token: 0x17000266 RID: 614
		// (get) Token: 0x06000EA3 RID: 3747 RVA: 0x000400F0 File Offset: 0x0003E2F0
		public TimeSpan MatchTimeout { get; } = TimeSpan.FromTicks(-1L);
	}
}
