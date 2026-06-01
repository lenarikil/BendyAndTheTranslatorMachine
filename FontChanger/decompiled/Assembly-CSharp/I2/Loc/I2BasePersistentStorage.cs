using System;
using System.IO;
using System.Text;
using UnityEngine;

namespace I2.Loc
{
	// Token: 0x0200048A RID: 1162
	public abstract class I2BasePersistentStorage
	{
		// Token: 0x0600261C RID: 9756 RVA: 0x000EEBF0 File Offset: 0x000ECDF0
		public virtual void SetSetting_String(string key, string value)
		{
			try
			{
				int length = value.Length;
				int num = 8000;
				if (length <= num)
				{
					PlayerPrefs.SetString(key, value);
				}
				else
				{
					int num2 = Mathf.CeilToInt((float)length / (float)num);
					for (int i = 0; i < num2; i++)
					{
						int num3 = num * i;
						PlayerPrefs.SetString(string.Format("[I2split]{0}{1}", i, key), value.Substring(num3, Mathf.Min(num, length - num3)));
					}
					PlayerPrefs.SetString(key, "[$I2#@div$]" + num2.ToString());
				}
			}
			catch (Exception)
			{
				Debug.LogError("Error saving PlayerPrefs " + key);
			}
		}

		// Token: 0x0600261D RID: 9757 RVA: 0x000EEC98 File Offset: 0x000ECE98
		public virtual string GetSetting_String(string key, string defaultValue)
		{
			string text2;
			try
			{
				string text = PlayerPrefs.GetString(key, defaultValue);
				if (!string.IsNullOrEmpty(text) && text.StartsWith("[I2split]"))
				{
					int num = int.Parse(text.Substring("[I2split]".Length));
					text = "";
					for (int i = 0; i < num; i++)
					{
						text += PlayerPrefs.GetString(string.Format("[I2split]{0}{1}", i, key), "");
					}
				}
				text2 = text;
			}
			catch (Exception)
			{
				Debug.LogError("Error loading PlayerPrefs " + key);
				text2 = defaultValue;
			}
			return text2;
		}

		// Token: 0x0600261E RID: 9758 RVA: 0x000EED38 File Offset: 0x000ECF38
		public virtual void DeleteSetting(string key)
		{
			try
			{
				string @string = PlayerPrefs.GetString(key, null);
				if (!string.IsNullOrEmpty(@string) && @string.StartsWith("[I2split]"))
				{
					int num = int.Parse(@string.Substring("[I2split]".Length));
					for (int i = 0; i < num; i++)
					{
						PlayerPrefs.DeleteKey(string.Format("[I2split]{0}{1}", i, key));
					}
				}
				PlayerPrefs.DeleteKey(key);
			}
			catch (Exception)
			{
				Debug.LogError("Error deleting PlayerPrefs " + key);
			}
		}

		// Token: 0x0600261F RID: 9759 RVA: 0x000EEDC8 File Offset: 0x000ECFC8
		public virtual void ForceSaveSettings()
		{
			PlayerPrefs.Save();
		}

		// Token: 0x06002620 RID: 9760 RVA: 0x000EEDCF File Offset: 0x000ECFCF
		public virtual bool HasSetting(string key)
		{
			return PlayerPrefs.HasKey(key);
		}

		// Token: 0x06002621 RID: 9761 RVA: 0x000EEDD7 File Offset: 0x000ECFD7
		public virtual bool CanAccessFiles()
		{
			return false;
		}

		// Token: 0x06002622 RID: 9762 RVA: 0x000EEDDC File Offset: 0x000ECFDC
		private string UpdateFilename(PersistentStorage.eFileType fileType, string fileName)
		{
			switch (fileType)
			{
			case PersistentStorage.eFileType.Persistent:
				fileName = Application.persistentDataPath + "/" + fileName;
				break;
			case PersistentStorage.eFileType.Temporal:
				fileName = Application.temporaryCachePath + "/" + fileName;
				break;
			case PersistentStorage.eFileType.Streaming:
				fileName = Application.streamingAssetsPath + "/" + fileName;
				break;
			}
			return fileName;
		}

		// Token: 0x06002623 RID: 9763 RVA: 0x000EEE3C File Offset: 0x000ED03C
		public virtual bool SaveFile(PersistentStorage.eFileType fileType, string fileName, string data, bool logExceptions = true)
		{
			if (!this.CanAccessFiles())
			{
				return false;
			}
			bool flag;
			try
			{
				fileName = this.UpdateFilename(fileType, fileName);
				File.WriteAllText(fileName, data, Encoding.UTF8);
				flag = true;
			}
			catch (Exception ex)
			{
				if (logExceptions)
				{
					string text = "Error saving file '";
					string text2 = fileName;
					string text3 = "'\n";
					Exception ex2 = ex;
					Debug.LogError(text + text2 + text3 + ((ex2 != null) ? ex2.ToString() : null));
				}
				flag = false;
			}
			return flag;
		}

		// Token: 0x06002624 RID: 9764 RVA: 0x000EEEAC File Offset: 0x000ED0AC
		public virtual string LoadFile(PersistentStorage.eFileType fileType, string fileName, bool logExceptions = true)
		{
			if (!this.CanAccessFiles())
			{
				return null;
			}
			string text;
			try
			{
				fileName = this.UpdateFilename(fileType, fileName);
				text = File.ReadAllText(fileName, Encoding.UTF8);
			}
			catch (Exception ex)
			{
				if (logExceptions)
				{
					string text2 = "Error loading file '";
					string text3 = fileName;
					string text4 = "'\n";
					Exception ex2 = ex;
					Debug.LogError(text2 + text3 + text4 + ((ex2 != null) ? ex2.ToString() : null));
				}
				text = null;
			}
			return text;
		}

		// Token: 0x06002625 RID: 9765 RVA: 0x000EEF18 File Offset: 0x000ED118
		public virtual bool DeleteFile(PersistentStorage.eFileType fileType, string fileName, bool logExceptions = true)
		{
			if (!this.CanAccessFiles())
			{
				return false;
			}
			bool flag;
			try
			{
				fileName = this.UpdateFilename(fileType, fileName);
				File.Delete(fileName);
				flag = true;
			}
			catch (Exception ex)
			{
				if (logExceptions)
				{
					string text = "Error deleting file '";
					string text2 = fileName;
					string text3 = "'\n";
					Exception ex2 = ex;
					Debug.LogError(text + text2 + text3 + ((ex2 != null) ? ex2.ToString() : null));
				}
				flag = false;
			}
			return flag;
		}

		// Token: 0x06002626 RID: 9766 RVA: 0x000EEF80 File Offset: 0x000ED180
		public virtual bool HasFile(PersistentStorage.eFileType fileType, string fileName, bool logExceptions = true)
		{
			if (!this.CanAccessFiles())
			{
				return false;
			}
			bool flag;
			try
			{
				fileName = this.UpdateFilename(fileType, fileName);
				flag = File.Exists(fileName);
			}
			catch (Exception ex)
			{
				if (logExceptions)
				{
					string text = "Error requesting file '";
					string text2 = fileName;
					string text3 = "'\n";
					Exception ex2 = ex;
					Debug.LogError(text + text2 + text3 + ((ex2 != null) ? ex2.ToString() : null));
				}
				flag = false;
			}
			return flag;
		}
	}
}
