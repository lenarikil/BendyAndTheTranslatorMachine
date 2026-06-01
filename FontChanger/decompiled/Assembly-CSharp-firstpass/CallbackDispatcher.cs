using System;
using UnityEngine;

namespace Steamworks
{
	// Token: 0x02000127 RID: 295
	public static class CallbackDispatcher
	{
		// Token: 0x0600068F RID: 1679 RVA: 0x00007FD3 File Offset: 0x000061D3
		public static void ExceptionHandler(Exception e)
		{
			Debug.LogException(e);
		}
	}
}
