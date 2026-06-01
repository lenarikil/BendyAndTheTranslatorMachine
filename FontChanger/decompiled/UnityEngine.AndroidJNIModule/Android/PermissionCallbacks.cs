using System;
using System.Diagnostics;

namespace UnityEngine.Android
{
	// Token: 0x0200001E RID: 30
	public class PermissionCallbacks : AndroidJavaProxy
	{
		// Token: 0x14000001 RID: 1
		// (add) Token: 0x06000251 RID: 593 RVA: 0x00009D7C File Offset: 0x00007F7C
		// (remove) Token: 0x06000252 RID: 594 RVA: 0x00009DB4 File Offset: 0x00007FB4
		[field: DebuggerBrowsable(DebuggerBrowsableState.Never)]
		public event Action<string> PermissionGranted;

		// Token: 0x14000002 RID: 2
		// (add) Token: 0x06000253 RID: 595 RVA: 0x00009DEC File Offset: 0x00007FEC
		// (remove) Token: 0x06000254 RID: 596 RVA: 0x00009E24 File Offset: 0x00008024
		[field: DebuggerBrowsable(DebuggerBrowsableState.Never)]
		public event Action<string> PermissionDenied;

		// Token: 0x14000003 RID: 3
		// (add) Token: 0x06000255 RID: 597 RVA: 0x00009E5C File Offset: 0x0000805C
		// (remove) Token: 0x06000256 RID: 598 RVA: 0x00009E94 File Offset: 0x00008094
		[field: DebuggerBrowsable(DebuggerBrowsableState.Never)]
		public event Action<string> PermissionDeniedAndDontAskAgain;

		// Token: 0x06000257 RID: 599 RVA: 0x00009EC9 File Offset: 0x000080C9
		public PermissionCallbacks()
			: base("com.unity3d.player.IPermissionRequestCallbacks")
		{
		}

		// Token: 0x06000258 RID: 600 RVA: 0x00009ED8 File Offset: 0x000080D8
		private void onPermissionGranted(string permissionName)
		{
			Action<string> permissionGranted = this.PermissionGranted;
			if (permissionGranted != null)
			{
				permissionGranted(permissionName);
			}
		}

		// Token: 0x06000259 RID: 601 RVA: 0x00009EEE File Offset: 0x000080EE
		private void onPermissionDenied(string permissionName)
		{
			Action<string> permissionDenied = this.PermissionDenied;
			if (permissionDenied != null)
			{
				permissionDenied(permissionName);
			}
		}

		// Token: 0x0600025A RID: 602 RVA: 0x00009F04 File Offset: 0x00008104
		private void onPermissionDeniedAndDontAskAgain(string permissionName)
		{
			bool flag = this.PermissionDeniedAndDontAskAgain != null;
			if (flag)
			{
				this.PermissionDeniedAndDontAskAgain(permissionName);
			}
			else
			{
				Action<string> permissionDenied = this.PermissionDenied;
				if (permissionDenied != null)
				{
					permissionDenied(permissionName);
				}
			}
		}
	}
}
