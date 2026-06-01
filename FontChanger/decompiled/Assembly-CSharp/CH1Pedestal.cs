using System;
using DG.Tweening;
using TMG.Core;
using UnityEngine;

// Token: 0x0200005C RID: 92
public class CH1Pedestal : TMGMonoBehaviour
{
	// Token: 0x14000005 RID: 5
	// (add) Token: 0x0600037E RID: 894 RVA: 0x00014BFC File Offset: 0x00012DFC
	// (remove) Token: 0x0600037F RID: 895 RVA: 0x00014C34 File Offset: 0x00012E34
	public event EventHandler OnCollect;

	// Token: 0x14000006 RID: 6
	// (add) Token: 0x06000380 RID: 896 RVA: 0x00014C6C File Offset: 0x00012E6C
	// (remove) Token: 0x06000381 RID: 897 RVA: 0x00014CA4 File Offset: 0x00012EA4
	public event EventHandler OnComplete;

	// Token: 0x170000A4 RID: 164
	// (get) Token: 0x06000382 RID: 898 RVA: 0x00014CD9 File Offset: 0x00012ED9
	public Transform Collectable
	{
		get
		{
			return this.m_Collectable.transform;
		}
	}

	// Token: 0x170000A5 RID: 165
	// (get) Token: 0x06000383 RID: 899 RVA: 0x00014CE6 File Offset: 0x00012EE6
	public Sprite MenuSprite
	{
		get
		{
			return this.m_MenuSprite;
		}
	}

	// Token: 0x170000A6 RID: 166
	// (get) Token: 0x06000384 RID: 900 RVA: 0x00014CEE File Offset: 0x00012EEE
	// (set) Token: 0x06000385 RID: 901 RVA: 0x00014CF6 File Offset: 0x00012EF6
	public bool isComplete { get; private set; }

	// Token: 0x06000386 RID: 902 RVA: 0x00014CFF File Offset: 0x00012EFF
	public override void InitOnComplete()
	{
		base.InitOnComplete();
		this.m_LightClip = GameManager.Instance.GetAudioClip("Audio/SFX/SFX_Light_Switch_Sammys_Room_01");
	}

	// Token: 0x06000387 RID: 903 RVA: 0x00014D1C File Offset: 0x00012F1C
	public void Initialize(Transform collectableLocation)
	{
		this.m_Collectable.transform.position = collectableLocation.position;
		this.m_Collectable.transform.eulerAngles = collectableLocation.eulerAngles;
		this.CheckCollectableType();
		this.isComplete = false;
		this.m_Pedestal.SetActive(false);
		this.m_Collectable.SetActive(false);
		this.m_Collected.SetActive(false);
		this.TurnLightOff();
		if (GameManager.Instance.GameData.CurrentSaveFile.CH1Data.CollectablesObjective.IsComplete || this.IsTypeComplete())
		{
			this.ForceComplete();
			return;
		}
		if (this.IsTypeCollected())
		{
			this.ForceCollected();
		}
	}

	// Token: 0x06000388 RID: 904 RVA: 0x00014DC9 File Offset: 0x00012FC9
	public void Activate()
	{
		this.m_Collectable.SetActive(true);
		this.m_Collectable.OnInteracted += this.HandleCollectableOnCollected;
	}

	// Token: 0x06000389 RID: 905 RVA: 0x00014DEE File Offset: 0x00012FEE
	public void TurnLightOff()
	{
		this.m_Light.TurnOff();
	}

	// Token: 0x0600038A RID: 906 RVA: 0x00014DFC File Offset: 0x00012FFC
	private void HandleCollectableOnCollected(object sender, EventArgs e)
	{
		this.m_Collectable.OnInteracted -= this.HandleCollectableOnCollected;
		GameManager.Instance.ShowCollectable(CollectableDataVO.Create(this.m_AudioKey, this.m_SpriteLookupKey, this.m_SpriteListKey));
		this.m_Collectable.Dispose();
		this.isCollected = true;
		this.SetTypeCollected();
		this.OnCollect.Send(this);
		this.m_Pedestal.OnInteracted += this.HandlePedestalOnInteracted;
		this.m_Pedestal.SetActive(true);
	}

	// Token: 0x0600038B RID: 907 RVA: 0x00014E88 File Offset: 0x00013088
	private void HandlePedestalOnInteracted(object sender, EventArgs e)
	{
		this.m_Pedestal.OnInteracted -= this.HandlePedestalOnInteracted;
		this.m_Pedestal.SetActive(false);
		this.DOCollect().OnComplete(new TweenCallback(this.HandleCollectOnComplete));
	}

	// Token: 0x0600038C RID: 908 RVA: 0x00014EC8 File Offset: 0x000130C8
	private Sequence DOCollect()
	{
		this.ResetSequence();
		this.m_Collected.SetActive(true);
		GameManager.Instance.AudioManager.Play(this.m_CollectClip, AudioObjectType.SOUND_EFFECT, 0, false);
		this.m_CollectSequence.Insert(0.1f, this.m_Pedestal.transform.DOLocalMoveY(-0.15f, 0.75f, false).SetEase(Ease.OutBack));
		this.m_CollectSequence.InsertCallback(0.6f, new TweenCallback(this.TurnLightOn));
		return this.m_CollectSequence;
	}

	// Token: 0x0600038D RID: 909 RVA: 0x00014F56 File Offset: 0x00013156
	private void TurnLightOn()
	{
		GameManager.Instance.AudioManager.PlayAtPosition(this.m_LightClip, base.transform.position, AudioObjectType.SOUND_EFFECT, 0, false, null);
		this.m_Light.TurnOn();
	}

	// Token: 0x0600038E RID: 910 RVA: 0x00014F88 File Offset: 0x00013188
	private void HandleCollectOnComplete()
	{
		this.isComplete = true;
		this.SetTypeComplete();
		this.OnComplete.Send(this);
	}

	// Token: 0x0600038F RID: 911 RVA: 0x00014FA4 File Offset: 0x000131A4
	private void CheckCollectableType()
	{
		if (this.m_CollectableType == CH1Pedestal.CollectableType.GEAR)
		{
			this.m_AudioKey = GameManager.Instance.GetAudioClip("Audio/SFX/Collectables/SFX_Gear_Pick_UP_Vanish_01");
			this.m_SpriteLookupKey = "UI/ChapterOneCollectables/ChapterOneCollectables";
			this.m_SpriteListKey = "collectable_gear";
			this.m_CollectClip = GameManager.Instance.GetAudioClip("Audio/SFX/Collectables/SFX_Gear_01");
			return;
		}
		if (this.m_CollectableType == CH1Pedestal.CollectableType.WRENCH)
		{
			this.m_AudioKey = GameManager.Instance.GetAudioClip("Audio/SFX/Collectables/SFX_Wrench_Pick_UP_Vanish_01");
			this.m_SpriteLookupKey = "UI/ChapterOneCollectables/ChapterOneCollectables";
			this.m_SpriteListKey = "collectable_wrench";
			this.m_CollectClip = GameManager.Instance.GetAudioClip("Audio/SFX/Collectables/SFX_Wrench_01");
			return;
		}
		if (this.m_CollectableType == CH1Pedestal.CollectableType.BOOK)
		{
			this.m_AudioKey = GameManager.Instance.GetAudioClip("Audio/SFX/Collectables/SFX_Book_Pick_Up_Vanish_01");
			this.m_SpriteLookupKey = "UI/ChapterOneCollectables/ChapterOneCollectables";
			this.m_SpriteListKey = "collectable_book";
			this.m_CollectClip = GameManager.Instance.GetAudioClip("Audio/SFX/Collectables/SFX_Book_01");
			return;
		}
		if (this.m_CollectableType == CH1Pedestal.CollectableType.DOLL)
		{
			this.m_AudioKey = GameManager.Instance.GetAudioClip("Audio/SFX/Collectables/SFX_Toy_Pick_UP_Vanish_01");
			this.m_SpriteLookupKey = "UI/ChapterOneCollectables/ChapterOneCollectables";
			this.m_SpriteListKey = "collectable_doll";
			this.m_CollectClip = GameManager.Instance.GetAudioClip("Audio/SFX/Collectables/SFX_Toy_01");
			return;
		}
		if (this.m_CollectableType == CH1Pedestal.CollectableType.RECORD)
		{
			this.m_AudioKey = GameManager.Instance.GetAudioClip("Audio/SFX/Collectables/SFX_Record_Pick_UP_Vanish_01");
			this.m_SpriteLookupKey = "UI/ChapterOneCollectables/ChapterOneCollectables";
			this.m_SpriteListKey = "collectable_record";
			this.m_CollectClip = GameManager.Instance.GetAudioClip("Audio/SFX/Collectables/SFX_Record_01");
			return;
		}
		if (this.m_CollectableType == CH1Pedestal.CollectableType.INKWELL)
		{
			this.m_AudioKey = GameManager.Instance.GetAudioClip("Audio/SFX/Collectables/SFX_Ink_Jar_Pick_UP_Vanish_01");
			this.m_SpriteLookupKey = "UI/ChapterOneCollectables/ChapterOneCollectables";
			this.m_SpriteListKey = "collectable_inkwell";
			this.m_CollectClip = GameManager.Instance.GetAudioClip("Audio/SFX/Collectables/SFX_Ink_Jar_01");
		}
	}

	// Token: 0x06000390 RID: 912 RVA: 0x0001516B File Offset: 0x0001336B
	public void UpdateObjective()
	{
		this.IsTypeCollected();
	}

	// Token: 0x06000391 RID: 913 RVA: 0x00015174 File Offset: 0x00013374
	private bool IsTypeCollected()
	{
		if (this.m_CollectableType == CH1Pedestal.CollectableType.GEAR)
		{
			if (GameManager.Instance.GameData.CurrentSaveFile.CH1Data.Gear.IsStarted)
			{
				if (GameManager.Instance.CurrentObjective != null && GameManager.Instance.CurrentObjective.Collected != null)
				{
					GameManager.Instance.CurrentObjective.Collected[0] = true;
				}
				return true;
			}
			return false;
		}
		else if (this.m_CollectableType == CH1Pedestal.CollectableType.WRENCH)
		{
			if (GameManager.Instance.GameData.CurrentSaveFile.CH1Data.Wrench.IsStarted)
			{
				if (GameManager.Instance.CurrentObjective != null && GameManager.Instance.CurrentObjective.Collected != null)
				{
					GameManager.Instance.CurrentObjective.Collected[1] = true;
				}
				return true;
			}
			return false;
		}
		else if (this.m_CollectableType == CH1Pedestal.CollectableType.BOOK)
		{
			if (GameManager.Instance.GameData.CurrentSaveFile.CH1Data.Book.IsStarted)
			{
				if (GameManager.Instance.CurrentObjective != null && GameManager.Instance.CurrentObjective.Collected != null)
				{
					GameManager.Instance.CurrentObjective.Collected[2] = true;
				}
				return true;
			}
			return false;
		}
		else if (this.m_CollectableType == CH1Pedestal.CollectableType.DOLL)
		{
			if (GameManager.Instance.GameData.CurrentSaveFile.CH1Data.Doll.IsStarted)
			{
				if (GameManager.Instance.CurrentObjective != null && GameManager.Instance.CurrentObjective.Collected != null)
				{
					GameManager.Instance.CurrentObjective.Collected[3] = true;
				}
				return true;
			}
			return false;
		}
		else if (this.m_CollectableType == CH1Pedestal.CollectableType.RECORD)
		{
			if (GameManager.Instance.GameData.CurrentSaveFile.CH1Data.Record.IsStarted)
			{
				if (GameManager.Instance.CurrentObjective != null && GameManager.Instance.CurrentObjective.Collected != null)
				{
					GameManager.Instance.CurrentObjective.Collected[4] = true;
				}
				return true;
			}
			return false;
		}
		else
		{
			if (this.m_CollectableType != CH1Pedestal.CollectableType.INKWELL)
			{
				return false;
			}
			if (GameManager.Instance.GameData.CurrentSaveFile.CH1Data.Inkwell.IsStarted)
			{
				if (GameManager.Instance.CurrentObjective != null && GameManager.Instance.CurrentObjective.Collected != null)
				{
					GameManager.Instance.CurrentObjective.Collected[5] = true;
				}
				return true;
			}
			return false;
		}
	}

	// Token: 0x06000392 RID: 914 RVA: 0x000153C4 File Offset: 0x000135C4
	private bool IsTypeComplete()
	{
		if (this.m_CollectableType == CH1Pedestal.CollectableType.GEAR)
		{
			return GameManager.Instance.GameData.CurrentSaveFile.CH1Data.Gear.IsComplete;
		}
		if (this.m_CollectableType == CH1Pedestal.CollectableType.WRENCH)
		{
			return GameManager.Instance.GameData.CurrentSaveFile.CH1Data.Wrench.IsComplete;
		}
		if (this.m_CollectableType == CH1Pedestal.CollectableType.BOOK)
		{
			return GameManager.Instance.GameData.CurrentSaveFile.CH1Data.Book.IsComplete;
		}
		if (this.m_CollectableType == CH1Pedestal.CollectableType.DOLL)
		{
			return GameManager.Instance.GameData.CurrentSaveFile.CH1Data.Doll.IsComplete;
		}
		if (this.m_CollectableType == CH1Pedestal.CollectableType.RECORD)
		{
			return GameManager.Instance.GameData.CurrentSaveFile.CH1Data.Record.IsComplete;
		}
		return this.m_CollectableType == CH1Pedestal.CollectableType.INKWELL && GameManager.Instance.GameData.CurrentSaveFile.CH1Data.Inkwell.IsComplete;
	}

	// Token: 0x06000393 RID: 915 RVA: 0x000154C4 File Offset: 0x000136C4
	private void SetTypeCollected()
	{
		if (this.m_CollectableType == CH1Pedestal.CollectableType.GEAR)
		{
			if (GameManager.Instance.CurrentObjective != null && GameManager.Instance.CurrentObjective.Collected != null)
			{
				GameManager.Instance.CurrentObjective.Collected[0] = true;
			}
			GameManager.Instance.GameData.CurrentSaveFile.CH1Data.Gear.IsStarted = true;
		}
		else if (this.m_CollectableType == CH1Pedestal.CollectableType.WRENCH)
		{
			if (GameManager.Instance.CurrentObjective != null && GameManager.Instance.CurrentObjective.Collected != null)
			{
				GameManager.Instance.CurrentObjective.Collected[1] = true;
			}
			GameManager.Instance.GameData.CurrentSaveFile.CH1Data.Wrench.IsStarted = true;
		}
		else if (this.m_CollectableType == CH1Pedestal.CollectableType.BOOK)
		{
			if (GameManager.Instance.CurrentObjective != null && GameManager.Instance.CurrentObjective.Collected != null)
			{
				GameManager.Instance.CurrentObjective.Collected[2] = true;
			}
			GameManager.Instance.GameData.CurrentSaveFile.CH1Data.Book.IsStarted = true;
		}
		else if (this.m_CollectableType == CH1Pedestal.CollectableType.DOLL)
		{
			if (GameManager.Instance.CurrentObjective != null && GameManager.Instance.CurrentObjective.Collected != null)
			{
				GameManager.Instance.CurrentObjective.Collected[3] = true;
			}
			GameManager.Instance.GameData.CurrentSaveFile.CH1Data.Doll.IsStarted = true;
		}
		else if (this.m_CollectableType == CH1Pedestal.CollectableType.RECORD)
		{
			if (GameManager.Instance.CurrentObjective != null && GameManager.Instance.CurrentObjective.Collected != null)
			{
				GameManager.Instance.CurrentObjective.Collected[4] = true;
			}
			GameManager.Instance.GameData.CurrentSaveFile.CH1Data.Record.IsStarted = true;
		}
		else
		{
			if (this.m_CollectableType != CH1Pedestal.CollectableType.INKWELL)
			{
				return;
			}
			if (GameManager.Instance.CurrentObjective != null && GameManager.Instance.CurrentObjective.Collected != null)
			{
				GameManager.Instance.CurrentObjective.Collected[5] = true;
			}
			GameManager.Instance.GameData.CurrentSaveFile.CH1Data.Inkwell.IsStarted = true;
		}
		GameManager.Instance.GameDataManager.Save(false, true);
	}

	// Token: 0x06000394 RID: 916 RVA: 0x0001571C File Offset: 0x0001391C
	private void SetTypeComplete()
	{
		if (this.m_CollectableType == CH1Pedestal.CollectableType.GEAR)
		{
			GameManager.Instance.GameData.CurrentSaveFile.CH1Data.Gear.IsComplete = true;
		}
		else if (this.m_CollectableType == CH1Pedestal.CollectableType.WRENCH)
		{
			GameManager.Instance.GameData.CurrentSaveFile.CH1Data.Wrench.IsComplete = true;
		}
		else if (this.m_CollectableType == CH1Pedestal.CollectableType.BOOK)
		{
			GameManager.Instance.GameData.CurrentSaveFile.CH1Data.Book.IsComplete = true;
		}
		else if (this.m_CollectableType == CH1Pedestal.CollectableType.DOLL)
		{
			GameManager.Instance.GameData.CurrentSaveFile.CH1Data.Doll.IsComplete = true;
		}
		else if (this.m_CollectableType == CH1Pedestal.CollectableType.RECORD)
		{
			GameManager.Instance.GameData.CurrentSaveFile.CH1Data.Record.IsComplete = true;
		}
		else if (this.m_CollectableType == CH1Pedestal.CollectableType.INKWELL)
		{
			GameManager.Instance.GameData.CurrentSaveFile.CH1Data.Inkwell.IsComplete = true;
		}
		GameManager.Instance.GameDataManager.Save(false, true);
	}

	// Token: 0x06000395 RID: 917 RVA: 0x00015839 File Offset: 0x00013A39
	private void ForceCollected()
	{
		this.m_Collectable.Dispose();
		this.isCollected = true;
		this.m_Pedestal.OnInteracted += this.HandlePedestalOnInteracted;
		this.m_Pedestal.SetActive(true);
	}

	// Token: 0x06000396 RID: 918 RVA: 0x00015870 File Offset: 0x00013A70
	private void ForceComplete()
	{
		this.isCollected = true;
		this.isComplete = true;
		this.m_Light.TurnOn();
		this.m_Collectable.Dispose();
		this.m_Collected.SetActive(true);
		this.m_Pedestal.transform.position += Vector3.down * 0.15f;
	}

	// Token: 0x06000397 RID: 919 RVA: 0x000158D7 File Offset: 0x00013AD7
	private void ResetSequence()
	{
		this.KillSequence();
		this.m_CollectSequence = DOTween.Sequence();
	}

	// Token: 0x06000398 RID: 920 RVA: 0x000158EA File Offset: 0x00013AEA
	private void KillSequence()
	{
		if (this.m_CollectSequence != null)
		{
			this.m_CollectSequence.Kill(false);
			this.m_CollectSequence = null;
		}
	}

	// Token: 0x06000399 RID: 921 RVA: 0x00015908 File Offset: 0x00013B08
	protected override void OnDisposed()
	{
		this.OnComplete = null;
		if (this.m_Pedestal)
		{
			this.m_Pedestal.OnInteracted -= this.HandlePedestalOnInteracted;
		}
		if (this.m_Collectable)
		{
			this.m_Collectable.OnInteracted -= this.HandleCollectableOnCollected;
		}
		this.m_LightClip = null;
		this.m_CollectClip = null;
		this.m_AudioKey = null;
		this.KillSequence();
		base.OnDisposed();
	}

	// Token: 0x040002E8 RID: 744
	[Header("Type")]
	[SerializeField]
	private CH1Pedestal.CollectableType m_CollectableType;

	// Token: 0x040002E9 RID: 745
	[SerializeField]
	private Sprite m_MenuSprite;

	// Token: 0x040002EA RID: 746
	[Header("Interactables")]
	[SerializeField]
	private Interactable m_Collectable;

	// Token: 0x040002EB RID: 747
	[SerializeField]
	private Interactable m_Pedestal;

	// Token: 0x040002EC RID: 748
	[Header("GameObject")]
	[SerializeField]
	private GameObject m_Collected;

	// Token: 0x040002ED RID: 749
	[Header("Light")]
	[SerializeField]
	private LightFixtureController m_Light;

	// Token: 0x040002EE RID: 750
	private Sequence m_CollectSequence;

	// Token: 0x040002EF RID: 751
	private AudioClip m_AudioKey;

	// Token: 0x040002F0 RID: 752
	private string m_SpriteLookupKey;

	// Token: 0x040002F1 RID: 753
	private string m_SpriteListKey;

	// Token: 0x040002F2 RID: 754
	private AudioClip m_CollectClip;

	// Token: 0x040002F3 RID: 755
	private AudioClip m_LightClip;

	// Token: 0x040002F4 RID: 756
	public bool isCollected;

	// Token: 0x0200050C RID: 1292
	public enum CollectableType
	{
		// Token: 0x040020B8 RID: 8376
		GEAR,
		// Token: 0x040020B9 RID: 8377
		WRENCH,
		// Token: 0x040020BA RID: 8378
		BOOK,
		// Token: 0x040020BB RID: 8379
		DOLL,
		// Token: 0x040020BC RID: 8380
		RECORD,
		// Token: 0x040020BD RID: 8381
		INKWELL
	}
}
