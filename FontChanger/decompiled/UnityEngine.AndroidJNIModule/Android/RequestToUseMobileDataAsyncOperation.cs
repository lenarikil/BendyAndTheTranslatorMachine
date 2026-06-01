using System;

namespace UnityEngine.Android
{
	// Token: 0x02000019 RID: 25
	public class RequestToUseMobileDataAsyncOperation : CustomYieldInstruction
	{
		// Token: 0x1700001A RID: 26
		// (get) Token: 0x06000238 RID: 568 RVA: 0x00009B9C File Offset: 0x00007D9C
		public override bool keepWaiting
		{
			get
			{
				object operationLock = this.m_OperationLock;
				bool flag2;
				lock (operationLock)
				{
					flag2 = this.m_RequestResult == null;
				}
				return flag2;
			}
		}

		// Token: 0x1700001B RID: 27
		// (get) Token: 0x06000239 RID: 569 RVA: 0x00009698 File Offset: 0x00007898
		public bool isDone
		{
			get
			{
				return !this.keepWaiting;
			}
		}

		// Token: 0x1700001C RID: 28
		// (get) Token: 0x0600023A RID: 570 RVA: 0x00009BE8 File Offset: 0x00007DE8
		public AndroidAssetPackUseMobileDataRequestResult result
		{
			get
			{
				object operationLock = this.m_OperationLock;
				AndroidAssetPackUseMobileDataRequestResult requestResult;
				lock (operationLock)
				{
					requestResult = this.m_RequestResult;
				}
				return requestResult;
			}
		}

		// Token: 0x0600023B RID: 571 RVA: 0x00009C30 File Offset: 0x00007E30
		internal RequestToUseMobileDataAsyncOperation()
		{
			this.m_OperationLock = new object();
		}

		// Token: 0x0600023C RID: 572 RVA: 0x00009C48 File Offset: 0x00007E48
		internal void OnResult(AndroidAssetPackUseMobileDataRequestResult result)
		{
			object operationLock = this.m_OperationLock;
			lock (operationLock)
			{
				this.m_RequestResult = result;
			}
		}

		// Token: 0x0400004D RID: 77
		private AndroidAssetPackUseMobileDataRequestResult m_RequestResult;

		// Token: 0x0400004E RID: 78
		private readonly object m_OperationLock;
	}
}
