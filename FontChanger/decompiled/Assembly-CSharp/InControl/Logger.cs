using System;

namespace InControl
{
	// Token: 0x0200030B RID: 779
	public class Logger
	{
		// Token: 0x140000CB RID: 203
		// (add) Token: 0x06002181 RID: 8577 RVA: 0x000B8678 File Offset: 0x000B6878
		// (remove) Token: 0x06002182 RID: 8578 RVA: 0x000B86AC File Offset: 0x000B68AC
		public static event Action<LogMessage> OnLogMessage;

		// Token: 0x06002183 RID: 8579 RVA: 0x000B86E0 File Offset: 0x000B68E0
		public static void LogInfo(string text)
		{
			if (Logger.OnLogMessage != null)
			{
				LogMessage logMessage = new LogMessage
				{
					text = text,
					type = LogMessageType.Info
				};
				Logger.OnLogMessage(logMessage);
			}
		}

		// Token: 0x06002184 RID: 8580 RVA: 0x000B871C File Offset: 0x000B691C
		public static void LogWarning(string text)
		{
			if (Logger.OnLogMessage != null)
			{
				LogMessage logMessage = new LogMessage
				{
					text = text,
					type = LogMessageType.Warning
				};
				Logger.OnLogMessage(logMessage);
			}
		}

		// Token: 0x06002185 RID: 8581 RVA: 0x000B8758 File Offset: 0x000B6958
		public static void LogError(string text)
		{
			if (Logger.OnLogMessage != null)
			{
				LogMessage logMessage = new LogMessage
				{
					text = text,
					type = LogMessageType.Error
				};
				Logger.OnLogMessage(logMessage);
			}
		}
	}
}
