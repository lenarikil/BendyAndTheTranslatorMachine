using System;

namespace System.Net.WebSockets
{
	// Token: 0x0200083E RID: 2110
	public class WebSocketReceiveResult
	{
		// Token: 0x06004353 RID: 17235 RVA: 0x000EA4F8 File Offset: 0x000E86F8
		public WebSocketReceiveResult(int count, WebSocketMessageType messageType, bool endOfMessage)
			: this(count, messageType, endOfMessage, null, null)
		{
		}

		// Token: 0x06004354 RID: 17236 RVA: 0x000EA518 File Offset: 0x000E8718
		public WebSocketReceiveResult(int count, WebSocketMessageType messageType, bool endOfMessage, WebSocketCloseStatus? closeStatus, string closeStatusDescription)
		{
			if (count < 0)
			{
				throw new ArgumentOutOfRangeException("count");
			}
			this.Count = count;
			this.EndOfMessage = endOfMessage;
			this.MessageType = messageType;
			this.CloseStatus = closeStatus;
			this.CloseStatusDescription = closeStatusDescription;
		}

		// Token: 0x17000F1F RID: 3871
		// (get) Token: 0x06004355 RID: 17237 RVA: 0x000EA554 File Offset: 0x000E8754
		public int Count { get; }

		// Token: 0x17000F20 RID: 3872
		// (get) Token: 0x06004356 RID: 17238 RVA: 0x000EA55C File Offset: 0x000E875C
		public bool EndOfMessage { get; }

		// Token: 0x17000F21 RID: 3873
		// (get) Token: 0x06004357 RID: 17239 RVA: 0x000EA564 File Offset: 0x000E8764
		public WebSocketMessageType MessageType { get; }

		// Token: 0x17000F22 RID: 3874
		// (get) Token: 0x06004358 RID: 17240 RVA: 0x000EA56C File Offset: 0x000E876C
		public WebSocketCloseStatus? CloseStatus { get; }

		// Token: 0x17000F23 RID: 3875
		// (get) Token: 0x06004359 RID: 17241 RVA: 0x000EA574 File Offset: 0x000E8774
		public string CloseStatusDescription { get; }
	}
}
