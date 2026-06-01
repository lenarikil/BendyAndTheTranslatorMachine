using System;
using System.IO;
using System.Runtime.Serialization.Formatters.Binary;
using TMG.Core;
using TMG.Data;
using UnityEngine;

// Token: 0x020001AD RID: 429
public class GameDataManager : TMGAbstractDisposable
{
	// Token: 0x14000098 RID: 152
	// (add) Token: 0x060012B1 RID: 4785 RVA: 0x00067A9C File Offset: 0x00065C9C
	// (remove) Token: 0x060012B2 RID: 4786 RVA: 0x00067AD4 File Offset: 0x00065CD4
	public event EventHandler OnLoad;

	// Token: 0x14000099 RID: 153
	// (add) Token: 0x060012B3 RID: 4787 RVA: 0x00067B0C File Offset: 0x00065D0C
	// (remove) Token: 0x060012B4 RID: 4788 RVA: 0x00067B44 File Offset: 0x00065D44
	public event EventHandler OnLoadComplete;

	// Token: 0x1400009A RID: 154
	// (add) Token: 0x060012B5 RID: 4789 RVA: 0x00067B7C File Offset: 0x00065D7C
	// (remove) Token: 0x060012B6 RID: 4790 RVA: 0x00067BB4 File Offset: 0x00065DB4
	public event EventHandler OnSave;

	// Token: 0x1400009B RID: 155
	// (add) Token: 0x060012B7 RID: 4791 RVA: 0x00067BEC File Offset: 0x00065DEC
	// (remove) Token: 0x060012B8 RID: 4792 RVA: 0x00067C24 File Offset: 0x00065E24
	public event EventHandler OnSaveComplete;

	// Token: 0x060012B9 RID: 4793 RVA: 0x00067C5C File Offset: 0x00065E5C
	public GameDataManager()
	{
		string text = Application.persistentDataPath.Replace("Joey Drew Studios", "TheMeatly Games");
		this.m_FullPathOld = text + "Saves//Saves/batim.game";
		this.m_FullPathOld = this.m_FullPathOld.Replace("/Saves/", "");
		this.m_FullPath = Application.persistentDataPath + "/Saves/batim.game";
		if (!Directory.Exists(Application.persistentDataPath + "/Saves/"))
		{
			Directory.CreateDirectory(Application.persistentDataPath + "/Saves/");
		}
		if (!File.Exists(this.m_FullPath) && Directory.Exists(text) && File.Exists(this.m_FullPathOld))
		{
			File.Copy(this.m_FullPathOld, this.m_FullPath, true);
		}
		GameManager.Instance.GameData = new GameData();
	}

	// Token: 0x060012BA RID: 4794 RVA: 0x00067D34 File Offset: 0x00065F34
	public void Save(bool isObjectiveDataOnly = false, bool shouldShowSaveIndicator = true)
	{
		if (GameManager.Instance.GameData.CurrentSaveFile != null)
		{
			if (GameManager.Instance.GameData.NoSaveFile != null && GameManager.Instance.GameData.CurrentSaveFile.ID == GameManager.Instance.GameData.NoSaveFile.ID)
			{
				return;
			}
			this.Save(GameManager.Instance.GameData.CurrentSaveFile, isObjectiveDataOnly, shouldShowSaveIndicator);
		}
	}

	// Token: 0x060012BB RID: 4795 RVA: 0x00067DA8 File Offset: 0x00065FA8
	public void Save(SaveFileData saveFileData, bool isObjectiveDataOnly = false, bool shouldShowSaveIndicator = true)
	{
		this.HandleOnSave();
		if (!isObjectiveDataOnly && GameManager.Instance.Player)
		{
			if (GameManager.Instance.CurrentChapter.Chapter == Chapters.ONE)
			{
				saveFileData.CH1Data.PlayerPosition = new Vector3DataVO(GameManager.Instance.Player.transform.position);
				saveFileData.CH1Data.PlayerRotation = new Vector3DataVO(GameManager.Instance.Player.transform.eulerAngles);
			}
			else if (GameManager.Instance.CurrentChapter.Chapter == Chapters.TWO)
			{
				saveFileData.CH2Data.PlayerPosition = new Vector3DataVO(GameManager.Instance.Player.transform.position);
				saveFileData.CH2Data.PlayerRotation = new Vector3DataVO(GameManager.Instance.Player.transform.eulerAngles);
			}
			else if (GameManager.Instance.CurrentChapter.Chapter == Chapters.THREE)
			{
				saveFileData.CH3Data.PlayerPosition = new Vector3DataVO(GameManager.Instance.Player.transform.position);
				saveFileData.CH3Data.PlayerRotation = new Vector3DataVO(GameManager.Instance.Player.transform.eulerAngles);
			}
			else if (GameManager.Instance.CurrentChapter.Chapter == Chapters.FOUR)
			{
				saveFileData.CH4Data.PlayerPosition = new Vector3DataVO(GameManager.Instance.Player.transform.position);
				saveFileData.CH4Data.PlayerRotation = new Vector3DataVO(GameManager.Instance.Player.transform.eulerAngles);
			}
			else if (GameManager.Instance.CurrentChapter.Chapter == Chapters.FIVE)
			{
				saveFileData.CH5Data.PlayerPosition = new Vector3DataVO(GameManager.Instance.Player.transform.position);
				saveFileData.CH5Data.PlayerRotation = new Vector3DataVO(GameManager.Instance.Player.transform.eulerAngles);
			}
		}
		for (int i = 0; i < GameManager.Instance.GameData.SaveFiles.Length; i++)
		{
			if (GameManager.Instance.GameData.SaveFiles[i] != null && GameManager.Instance.GameData.SaveFiles[i].ID == saveFileData.ID)
			{
				GameManager.Instance.GameData.SaveFiles[i] = GameManager.Instance.GameData.CurrentSaveFile;
				break;
			}
		}
		this.SaveAsync(GameManager.Instance.GameData, shouldShowSaveIndicator);
	}

	// Token: 0x060012BC RID: 4796 RVA: 0x00068028 File Offset: 0x00066228
	private void SaveAsync(GameData data, bool shouldShowSaveIndicator = true)
	{
		if (!this.m_AsyncLoaderController)
		{
			this.m_AsyncLoaderController = GameManager.Instance.UIManager.Show<AsyncLoaderController>("UI/Loaders/AsyncLoader", "ASYNC LOADER", null);
		}
		if (shouldShowSaveIndicator)
		{
			this.m_AsyncLoaderController.Show();
		}
		AsyncFileAPI.OnFileWrittenEvent += this.OnFileWrittenEventCallback;
		AsyncFileAPI.SaveData(data, this.m_FullPath);
	}

	// Token: 0x060012BD RID: 4797 RVA: 0x0006808D File Offset: 0x0006628D
	private void OnFileWrittenEventCallback()
	{
		AsyncFileAPI.OnFileWrittenEvent -= this.OnFileWrittenEventCallback;
		this.HandleOnSaveComplete();
	}

	// Token: 0x060012BE RID: 4798 RVA: 0x000680A6 File Offset: 0x000662A6
	private void HandleOnSave()
	{
		this.OnSave.Send(this);
		this.Log("SAVING");
	}

	// Token: 0x060012BF RID: 4799 RVA: 0x000680BF File Offset: 0x000662BF
	private void HandleOnSaveComplete()
	{
		this.m_AsyncLoaderController.Hide();
		this.OnSaveComplete.Send(this);
		this.Log("SAVE COMPLETE");
	}

	// Token: 0x060012C0 RID: 4800 RVA: 0x000680E4 File Offset: 0x000662E4
	public void Load()
	{
		this.HandleOnLoad();
		if (File.Exists(this.m_FullPath))
		{
			BinaryFormatter binaryFormatter = new BinaryFormatter();
			FileStream fileStream = File.Open(this.m_FullPath, FileMode.Open);
			this.m_GameData = (GameData)binaryFormatter.Deserialize(fileStream);
			for (int i = 0; i < this.m_GameData.SaveFiles.Length; i++)
			{
				SaveFileData saveFileData = this.m_GameData.SaveFiles[i];
				if (saveFileData != null && (saveFileData.Internecions == null || saveFileData.Internecions.Length == 0))
				{
					saveFileData.Internecions = new int[5];
				}
			}
			if (this.m_GameData.CurrentSaveFile != null && (this.m_GameData.CurrentSaveFile.Internecions == null || this.m_GameData.CurrentSaveFile.Internecions.Length == 0))
			{
				this.m_GameData.CurrentSaveFile.Internecions = new int[5];
			}
			if (this.m_GameData.CH1AchievementData == null)
			{
				this.m_GameData.CH1AchievementData = new AchievementSaveData();
			}
			if (this.m_GameData.CH2AchievementData == null)
			{
				this.m_GameData.CH2AchievementData = new AchievementSaveData();
			}
			if (this.m_GameData.CH3AchievementData == null)
			{
				this.m_GameData.CH3AchievementData = new AchievementSaveData();
			}
			if (this.m_GameData.CH4AchievementData == null)
			{
				this.m_GameData.CH4AchievementData = new AchievementSaveData();
			}
			if (this.m_GameData.CH5AchievementData == null)
			{
				this.m_GameData.CH5AchievementData = new AchievementSaveData();
			}
			GameManager.Instance.GameData = this.m_GameData;
			fileStream.Close();
		}
		else
		{
			GameManager.Instance.GameData = new GameData();
		}
		this.HandleOnLoadComplete();
	}

	// Token: 0x060012C1 RID: 4801 RVA: 0x00068278 File Offset: 0x00066478
	private void HandleOnLoad()
	{
		this.OnLoad.Send(this);
		this.Log("LOADING");
	}

	// Token: 0x060012C2 RID: 4802 RVA: 0x00068291 File Offset: 0x00066491
	private void HandleOnLoadComplete()
	{
		this.OnLoadComplete.Send(this);
		this.Log("LOAD COMPLETE");
	}

	// Token: 0x060012C3 RID: 4803 RVA: 0x000682AA File Offset: 0x000664AA
	private void Log(string message)
	{
	}

	// Token: 0x060012C4 RID: 4804 RVA: 0x000682AC File Offset: 0x000664AC
	protected override void OnDisposed()
	{
		this.OnLoad = null;
		this.OnLoadComplete = null;
		this.OnSave = null;
		this.OnSaveComplete = null;
		this.m_AsyncLoaderController = null;
		this.m_GameData = null;
		base.OnDisposed();
	}

	// Token: 0x040011DA RID: 4570
	private const string OLD_COMPANY = "TheMeatly Games";

	// Token: 0x040011DB RID: 4571
	private const string NEW_COMPANY = "Joey Drew Studios";

	// Token: 0x040011DC RID: 4572
	private const string SAVE_FOLDER_OLD = "Saves/";

	// Token: 0x040011DD RID: 4573
	private const string SAVE_FOLDER = "/Saves/";

	// Token: 0x040011DE RID: 4574
	private const string FILE_NAME = "batim.game";

	// Token: 0x040011DF RID: 4575
	private const string SAVE_FILE = "/Saves/batim.game";

	// Token: 0x040011E0 RID: 4576
	private string m_FullPathOld;

	// Token: 0x040011E1 RID: 4577
	private string m_FullPath;

	// Token: 0x040011E2 RID: 4578
	private GameData m_GameData;

	// Token: 0x040011E3 RID: 4579
	private AsyncLoaderController m_AsyncLoaderController;
}
