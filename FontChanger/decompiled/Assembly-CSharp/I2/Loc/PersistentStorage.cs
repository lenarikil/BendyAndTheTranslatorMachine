using System;

namespace I2.Loc
{
	// Token: 0x02000489 RID: 1161
	public static class PersistentStorage
	{
		// Token: 0x06002612 RID: 9746 RVA: 0x000EEABB File Offset: 0x000ECCBB
		public static void SetSetting_String(string key, string value)
		{
			if (PersistentStorage.mStorage == null)
			{
				PersistentStorage.mStorage = new I2CustomPersistentStorage();
			}
			PersistentStorage.mStorage.SetSetting_String(key, value);
		}

		// Token: 0x06002613 RID: 9747 RVA: 0x000EEADA File Offset: 0x000ECCDA
		public static string GetSetting_String(string key, string defaultValue)
		{
			if (PersistentStorage.mStorage == null)
			{
				PersistentStorage.mStorage = new I2CustomPersistentStorage();
			}
			return PersistentStorage.mStorage.GetSetting_String(key, defaultValue);
		}

		// Token: 0x06002614 RID: 9748 RVA: 0x000EEAF9 File Offset: 0x000ECCF9
		public static void DeleteSetting(string key)
		{
			if (PersistentStorage.mStorage == null)
			{
				PersistentStorage.mStorage = new I2CustomPersistentStorage();
			}
			PersistentStorage.mStorage.DeleteSetting(key);
		}

		// Token: 0x06002615 RID: 9749 RVA: 0x000EEB17 File Offset: 0x000ECD17
		public static bool HasSetting(string key)
		{
			if (PersistentStorage.mStorage == null)
			{
				PersistentStorage.mStorage = new I2CustomPersistentStorage();
			}
			return PersistentStorage.mStorage.HasSetting(key);
		}

		// Token: 0x06002616 RID: 9750 RVA: 0x000EEB35 File Offset: 0x000ECD35
		public static void ForceSaveSettings()
		{
			if (PersistentStorage.mStorage == null)
			{
				PersistentStorage.mStorage = new I2CustomPersistentStorage();
			}
			PersistentStorage.mStorage.ForceSaveSettings();
		}

		// Token: 0x06002617 RID: 9751 RVA: 0x000EEB52 File Offset: 0x000ECD52
		public static bool CanAccessFiles()
		{
			if (PersistentStorage.mStorage == null)
			{
				PersistentStorage.mStorage = new I2CustomPersistentStorage();
			}
			return PersistentStorage.mStorage.CanAccessFiles();
		}

		// Token: 0x06002618 RID: 9752 RVA: 0x000EEB6F File Offset: 0x000ECD6F
		public static bool SaveFile(PersistentStorage.eFileType fileType, string fileName, string data, bool logExceptions = true)
		{
			if (PersistentStorage.mStorage == null)
			{
				PersistentStorage.mStorage = new I2CustomPersistentStorage();
			}
			return PersistentStorage.mStorage.SaveFile(fileType, fileName, data, logExceptions);
		}

		// Token: 0x06002619 RID: 9753 RVA: 0x000EEB90 File Offset: 0x000ECD90
		public static string LoadFile(PersistentStorage.eFileType fileType, string fileName, bool logExceptions = true)
		{
			if (PersistentStorage.mStorage == null)
			{
				PersistentStorage.mStorage = new I2CustomPersistentStorage();
			}
			return PersistentStorage.mStorage.LoadFile(fileType, fileName, logExceptions);
		}

		// Token: 0x0600261A RID: 9754 RVA: 0x000EEBB0 File Offset: 0x000ECDB0
		public static bool DeleteFile(PersistentStorage.eFileType fileType, string fileName, bool logExceptions = true)
		{
			if (PersistentStorage.mStorage == null)
			{
				PersistentStorage.mStorage = new I2CustomPersistentStorage();
			}
			return PersistentStorage.mStorage.DeleteFile(fileType, fileName, logExceptions);
		}

		// Token: 0x0600261B RID: 9755 RVA: 0x000EEBD0 File Offset: 0x000ECDD0
		public static bool HasFile(PersistentStorage.eFileType fileType, string fileName, bool logExceptions = true)
		{
			if (PersistentStorage.mStorage == null)
			{
				PersistentStorage.mStorage = new I2CustomPersistentStorage();
			}
			return PersistentStorage.mStorage.HasFile(fileType, fileName, logExceptions);
		}

		// Token: 0x04001EC7 RID: 7879
		private static I2CustomPersistentStorage mStorage;

		// Token: 0x02000626 RID: 1574
		public enum eFileType
		{
			// Token: 0x04003197 RID: 12695
			Raw,
			// Token: 0x04003198 RID: 12696
			Persistent,
			// Token: 0x04003199 RID: 12697
			Temporal,
			// Token: 0x0400319A RID: 12698
			Streaming
		}
	}
}
