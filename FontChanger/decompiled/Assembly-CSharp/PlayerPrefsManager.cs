using System;
using UnityEngine;

// Token: 0x020001B1 RID: 433
public static class PlayerPrefsManager
{
	// Token: 0x06001312 RID: 4882 RVA: 0x000698A8 File Offset: 0x00067AA8
	public static void Save(string key, float value)
	{
		PlayerPrefs.SetFloat(key, value);
		PlayerPrefs.Save();
	}

	// Token: 0x06001313 RID: 4883 RVA: 0x000698B6 File Offset: 0x00067AB6
	public static void Save(string key, int value)
	{
		PlayerPrefs.SetInt(key, value);
		PlayerPrefs.Save();
	}

	// Token: 0x06001314 RID: 4884 RVA: 0x000698C4 File Offset: 0x00067AC4
	public static void Save(string key, string value)
	{
		PlayerPrefs.SetString(key, value);
		PlayerPrefs.Save();
	}

	// Token: 0x06001315 RID: 4885 RVA: 0x000698D2 File Offset: 0x00067AD2
	public static float GetFloat(string key)
	{
		if (PlayerPrefs.HasKey(key))
		{
			return PlayerPrefs.GetFloat(key);
		}
		PlayerPrefs.SetFloat(key, 0f);
		PlayerPrefs.Save();
		return PlayerPrefs.GetFloat(key);
	}

	// Token: 0x06001316 RID: 4886 RVA: 0x000698F9 File Offset: 0x00067AF9
	public static int GetInt(string key)
	{
		if (PlayerPrefs.HasKey(key))
		{
			return PlayerPrefs.GetInt(key);
		}
		PlayerPrefs.SetInt(key, 0);
		PlayerPrefs.Save();
		return PlayerPrefs.GetInt(key);
	}

	// Token: 0x06001317 RID: 4887 RVA: 0x0006991C File Offset: 0x00067B1C
	public static bool GetBool(string key)
	{
		return PlayerPrefs.HasKey(key) && PlayerPrefs.GetInt(key) > 0;
	}

	// Token: 0x06001318 RID: 4888 RVA: 0x00069934 File Offset: 0x00067B34
	public static string GetString(string key)
	{
		if (PlayerPrefs.HasKey(key))
		{
			return PlayerPrefs.GetString(key);
		}
		PlayerPrefs.SetString(key, "");
		PlayerPrefs.Save();
		return PlayerPrefs.GetString(key);
	}
}
