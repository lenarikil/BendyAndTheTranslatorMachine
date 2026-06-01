using System;
using System.Collections.Generic;
using UnityEngine;

namespace ProBuilder2.Common
{
	// Token: 0x0200002E RID: 46
	public static class pb_Log
	{
		// Token: 0x060000F4 RID: 244 RVA: 0x00011819 File Offset: 0x0000FC19
		public static void PushLogLevel(pb_LogLevel level)
		{
			pb_Log.m_logStack.Push(pb_Log.m_LogLevel);
			pb_Log.m_LogLevel = level;
		}

		// Token: 0x060000F5 RID: 245 RVA: 0x00011830 File Offset: 0x0000FC30
		public static void PopLogLevel()
		{
			pb_Log.m_LogLevel = pb_Log.m_logStack.Pop();
		}

		// Token: 0x060000F6 RID: 246 RVA: 0x00011841 File Offset: 0x0000FC41
		public static void Log(string message)
		{
			if ((pb_Log.m_LogLevel & pb_LogLevel.Info) > pb_LogLevel.None)
			{
				Debug.Log(message);
			}
		}

		// Token: 0x060000F7 RID: 247 RVA: 0x00011856 File Offset: 0x0000FC56
		public static void LogWarning(string message)
		{
			if ((pb_Log.m_LogLevel & pb_LogLevel.Warning) > pb_LogLevel.None)
			{
				Debug.LogWarning(message);
			}
		}

		// Token: 0x060000F8 RID: 248 RVA: 0x0001186B File Offset: 0x0000FC6B
		public static void LogError(string message)
		{
			if ((pb_Log.m_LogLevel & pb_LogLevel.Error) > pb_LogLevel.None)
			{
				Debug.LogError(message);
			}
		}

		// Token: 0x0400011E RID: 286
		public static Stack<pb_LogLevel> m_logStack = new Stack<pb_LogLevel>();

		// Token: 0x0400011F RID: 287
		public static pb_LogLevel m_LogLevel = pb_LogLevel.All;
	}
}
