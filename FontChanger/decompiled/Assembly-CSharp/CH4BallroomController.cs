using System;
using DG.Tweening;
using S13Audio;
using UnityEngine;

// Token: 0x020000B7 RID: 183
public class CH4BallroomController : BaseController
{
	// Token: 0x0600089A RID: 2202 RVA: 0x000372DC File Offset: 0x000354DC
	public override void InitOnComplete()
	{
		base.InitOnComplete();
		this.m_AliceDialogueClips = GameManager.Instance.GetAudioClips("Audio/DIA/CH4/Alice/BorisReveal");
		this.m_AliceFinaleClips = GameManager.Instance.GetAudioClips("Audio/DIA/CH4/Alice/Finale");
		this.m_GentBreakClip = GameManager.Instance.GetAudioClip("Audio/SFX/Weapons/GentPipe/SFX_GentPipe_Pickup");
		this.m_PlungerBreakClip = GameManager.Instance.GetAudioClip("Audio/SFX/Weapons/Plunger/SFX_weapon_Plunger_Pickup");
		this.m_MusicDeathOfAFriend = GameManager.Instance.GetAudioClip("Audio/MUS/CH4/MUS_DeathOfAFriend");
		this.m_MusicDeathOfAFriendFinisher = GameManager.Instance.GetAudioClip("Audio/MUS/CH4/MUS_DeathOfAFriendFinisher");
		this.m_MeshDisabler = this.m_Boris.gameObject.AddComponent<MeshDisablerController>();
		this.m_MeshDisabler.SetSkinnedMeshEnabled(false);
		this.ResetDestructableObjects();
		this.m_DestructableObjectPrefab.SetActive(false);
		this.m_DarknessSecondary.SetActive(false);
		this.m_BrokenDoor.SetActive(false);
	}

	// Token: 0x0600089B RID: 2203 RVA: 0x000373BC File Offset: 0x000355BC
	public override void Activate()
	{
		this.m_HasPlunger = GameManager.Instance.GameData.CurrentSaveFile.CH4Data.HasPlunger;
		if (this.m_HasPlunger)
		{
			this.m_InkMakerController.GivePlunger();
		}
		GameManager.Instance.CurrentChapter.DeathController.OnDeath += this.HandleDeathControllerOnDeath;
		GameManager.Instance.CurrentChapter.DeathController.OnSpawned += this.HandleDeathControllerOnSpawned;
		this.m_Boris.OnBegin += this.HandleBorisOnBegin;
		this.m_Boris.OnCartSmashed += this.HandleBorisOnCartSmashed;
		this.m_Boris.OnDoorSmashed += this.HandleBorisOnDoorSmashed;
		this.m_Boris.OnTired += this.HandleBorisOnTired;
		this.m_Boris.OnHit += this.HandleBorisOnHit;
		this.m_Boris.OnDeath += this.HandleBorisOnDeath;
		this.m_Boris.OnComplete += this.HandleBorisOnComplete;
		this.m_Boris.DoRevealSequence();
		this.m_MeshDisabler.SetSkinnedMeshEnabled(true);
	}

	// Token: 0x0600089C RID: 2204 RVA: 0x000374F4 File Offset: 0x000356F4
	private void HandleBorisOnBegin(object sender, EventArgs e)
	{
		this.m_Boris.OnBegin -= this.HandleBorisOnBegin;
		this.m_DarknessSecondary.SetActive(true);
		this.m_Door.Close();
		this.m_MusicLoop = GameManager.Instance.AudioManager.Play(this.m_MusicDeathOfAFriend, AudioObjectType.MUSIC, -1, false);
		S13AudioManager.Instance.ToSnapshot("TMGAudioMixer", "mxs_alice_monologues", 1f);
		for (int i = 0; i < this.m_AliceDialogueClips.Length; i++)
		{
			AudioObject audioObject = GameManager.Instance.ShowDialogue(DialogueDataVO.Create(this.m_AliceDialogueClips[i], SubtitleConstants.DIA_CH4_ALICE_BORIS_REVEAL[i], true));
			if (i >= this.m_AliceDialogueClips.Length - 1)
			{
				audioObject.OnComplete += this.HandleAliceDialogueOnComplete;
			}
		}
	}

	// Token: 0x0600089D RID: 2205 RVA: 0x000375B8 File Offset: 0x000357B8
	private void HandleAliceDialogueOnComplete(object sender, EventArgs e)
	{
		(sender as AudioObject).OnComplete -= this.HandleAliceDialogueOnComplete;
		S13AudioManager.Instance.ToSnapshot("TMGAudioMixer", "mxs_base", 1f);
	}

	// Token: 0x0600089E RID: 2206 RVA: 0x000375EA File Offset: 0x000357EA
	private void HandleBorisOnCartSmashed(object sender, EventArgs e)
	{
		this.m_Boris.OnCartSmashed -= this.HandleBorisOnCartSmashed;
		GameManager.Instance.AchievementManager.SetAchievement(AchievementName.REUNITED);
	}

	// Token: 0x0600089F RID: 2207 RVA: 0x00037614 File Offset: 0x00035814
	private void HandleBorisOnDoorSmashed(object sender, EventArgs e)
	{
		this.m_Boris.OnDoorSmashed -= this.HandleBorisOnDoorSmashed;
		this.m_GoodDoor.SetActive(false);
		this.m_BrokenDoor.SetActive(true);
	}

	// Token: 0x060008A0 RID: 2208 RVA: 0x00037645 File Offset: 0x00035845
	private void HandleBorisOnTired(object sender, EventArgs e)
	{
		if (this.m_Boris.CanSpawnInk)
		{
			DOTween.Sequence().InsertCallback(1f, delegate
			{
				RaycastHit raycastHit;
				if (Physics.Raycast(this.m_Boris.transform.position, this.m_Boris.transform.forward, out raycastHit, 10f, LayerMask.GetMask(new string[] { "Default" })))
				{
					Physics.Raycast(raycastHit.point, Vector3.down, out raycastHit, 50f, LayerMask.GetMask(new string[] { "Default" }));
				}
				else
				{
					Physics.Raycast(this.m_Boris.transform.position + this.m_Boris.transform.forward * 10f + Vector3.up * 5f, Vector3.down, out raycastHit, 50f, LayerMask.GetMask(new string[] { "Default" }));
				}
				if (!this.m_ThickInk)
				{
					this.m_ThickInk = Object.Instantiate<Holdable>(this.m_ThickInkPrefab, raycastHit.point, Quaternion.identity);
					this.m_ThickInk.OnHeld += this.HandleThickInkOnHeld;
					return;
				}
				if (this.m_ThickInk && !this.m_ThickInk.transform.parent)
				{
					this.m_ThickInk.transform.position = raycastHit.point;
				}
			});
		}
	}

	// Token: 0x060008A1 RID: 2209 RVA: 0x00037670 File Offset: 0x00035870
	private void HandleBorisOnHit(object sender, EventArgs e)
	{
		GameManager.Instance.AudioManager.Play(this.m_HasPlunger ? this.m_PlungerBreakClip : this.m_GentBreakClip, AudioObjectType.SOUND_EFFECT, 0, false);
		PlayerController player = GameManager.Instance.Player;
		if (player.WeaponGameObject && player.WeaponGameObject.GetComponent<MeleeWeapon>())
		{
			Object.Instantiate<BrokenWeapon>(this.m_HasPlunger ? this.m_BrokenPlungerPrefab : this.m_BrokenGentPrefab).Break(player.WeaponGameObject.transform, player.transform.position);
			Object.Destroy(player.WeaponGameObject);
			if (player.InactiveWeapon)
			{
				player.WeaponGameObject = player.InactiveWeapon;
				player.WeaponGameObject.SetActive(true);
				player.InactiveWeapon = null;
				return;
			}
			player.UnEquipWeapon();
		}
	}

	// Token: 0x060008A2 RID: 2210 RVA: 0x00037748 File Offset: 0x00035948
	private void HandleBorisOnDeath(object sender, EventArgs e)
	{
		this.m_Boris.OnDeath -= this.HandleBorisOnDeath;
		if (GameManager.Instance.GameData.CurrentSaveFile.CH4Data.HasPlunger)
		{
			GameManager.Instance.AchievementManager.SetAchievement(AchievementName.UNLIKELY_VICTORY);
		}
		if (this.m_MusicLoop)
		{
			this.m_MusicLoop.Stop();
			this.m_MusicLoop = null;
		}
		if (GameManager.Instance.Player.WeaponGameObject)
		{
			GameManager.Instance.Player.WeaponGameObject.SetActive(false);
		}
		this.ClearThickInk();
		GameManager.Instance.AudioManager.Play(this.m_MusicDeathOfAFriendFinisher, AudioObjectType.MUSIC, 0, false);
		for (int i = 0; i < this.m_AliceFinaleClips.Length; i++)
		{
			GameManager.Instance.ShowDialogue(DialogueDataVO.Create(this.m_AliceFinaleClips[i], SubtitleConstants.DIA_CH4_ALICE_FINALE[i], true));
		}
		GameManager.Instance.LockPause();
		GameManager.Instance.HideCrosshair();
		GameManager.Instance.Player.SetCollision(false);
		GameManager.Instance.Player.SetCameraSway(true);
		Transform transform = GameManager.Instance.GameCamera.InitializeFreeRoamCam();
		Vector3 vector = this.m_Boris.transform.position;
		vector -= this.m_Boris.transform.forward * 5f;
		Sequence sequence = DOTween.Sequence();
		float num = 0.5f;
		sequence.Insert(num, transform.DOMove(this.m_PlayerEndLocation.position, 2f, false).SetEase(Ease.InOutQuad));
		sequence.Insert(num, transform.DORotate(this.m_PlayerEndLocation.eulerAngles, 2f, RotateMode.Fast).SetEase(Ease.InOutQuad));
		num += 2f;
		sequence.Insert(num, transform.DOLookAt(vector, 2f, AxisConstraint.None, null).SetEase(Ease.InOutQuad));
		sequence.OnComplete(new TweenCallback(base.SendOnComplete));
	}

	// Token: 0x060008A3 RID: 2211 RVA: 0x0003793E File Offset: 0x00035B3E
	private void HandleBorisOnComplete(object sender, EventArgs e)
	{
		this.m_Boris.OnComplete -= this.HandleBorisOnComplete;
		this.m_Boris.enabled = false;
		this.m_Door.ForceOpen();
	}

	// Token: 0x060008A4 RID: 2212 RVA: 0x00037970 File Offset: 0x00035B70
	private void HandleThickInkOnHeld(object sender, EventArgs e)
	{
		this.m_ThickInk.OnHeld -= this.HandleThickInkOnHeld;
		this.m_Boris.CanSpawnInk = false;
		this.m_InkMakerController.OnTrayInteracted += this.HandleInkMakerOnTrayInteracted;
		this.m_InkMakerController.OnComplete += this.HandleInkMakerOnComplete;
		this.m_InkMakerController.Activate();
	}

	// Token: 0x060008A5 RID: 2213 RVA: 0x000379D9 File Offset: 0x00035BD9
	private void HandleInkMakerOnTrayInteracted(object sender, EventArgs e)
	{
		this.m_InkMakerController.OnTrayInteracted -= this.HandleInkMakerOnTrayInteracted;
		this.ClearThickInk();
	}

	// Token: 0x060008A6 RID: 2214 RVA: 0x000379F8 File Offset: 0x00035BF8
	private void HandleInkMakerOnComplete(object sender, EventArgs e)
	{
		this.m_InkMakerController.OnComplete -= this.HandleInkMakerOnComplete;
		this.m_Boris.CanSpawnInk = true;
		this.m_InkMakerController.Deactivate();
	}

	// Token: 0x060008A7 RID: 2215 RVA: 0x00037A28 File Offset: 0x00035C28
	private void ClearThickInk()
	{
		if (this.m_ThickInk)
		{
			this.m_ThickInk.Remove();
			this.m_ThickInk.Dispose();
		}
	}

	// Token: 0x060008A8 RID: 2216 RVA: 0x00037A50 File Offset: 0x00035C50
	private void ResetDestructableObjects()
	{
		if (this.m_DestructableInstance)
		{
			Object.Destroy(this.m_DestructableInstance);
		}
		this.m_DestructableInstance = Object.Instantiate<GameObject>(this.m_DestructableObjectPrefab);
		this.m_DestructableInstance.SetActive(true);
		Broken_Mesh_Dissolve[] array = Object.FindObjectsOfType<Broken_Mesh_Dissolve>();
		for (int i = array.Length - 1; i >= 0; i--)
		{
			if (array[i].gameObject.activeSelf)
			{
				array[i].Dispose();
			}
		}
		this.m_GoodDoor.SetActive(true);
		this.m_BrokenDoor.SetActive(false);
	}

	// Token: 0x060008A9 RID: 2217 RVA: 0x00037AD8 File Offset: 0x00035CD8
	private void HandleDeathControllerOnDeath(object sender, EventArgs e)
	{
		if (this.m_ThickInk)
		{
			this.m_ThickInk.Remove();
			this.m_ThickInk.Dispose();
		}
		PlayerController player = GameManager.Instance.Player;
		if (player.WeaponGameObject)
		{
			Object.Destroy(player.WeaponGameObject);
		}
		if (player.InactiveWeapon)
		{
			Object.Destroy(player.InactiveWeapon);
		}
		player.UnEquipWeapon();
		this.m_Boris.Reset();
		this.ResetDestructableObjects();
	}

	// Token: 0x060008AA RID: 2218 RVA: 0x00037B5A File Offset: 0x00035D5A
	private void HandleDeathControllerOnSpawned(object sender, EventArgs e)
	{
		this.m_Boris.WarpToStartLocation();
		this.m_Boris.SetThought(BruteBorisAi.BorisThought.PHASE1);
		this.m_Boris.OnDoorSmashed += this.HandleBorisOnDoorSmashed;
	}

	// Token: 0x060008AB RID: 2219 RVA: 0x00037B8C File Offset: 0x00035D8C
	protected override void OnDisposed()
	{
		GameManager.Instance.CurrentChapter.DeathController.OnDeath -= this.HandleDeathControllerOnDeath;
		GameManager.Instance.CurrentChapter.DeathController.OnSpawned -= this.HandleDeathControllerOnSpawned;
		if (this.m_Boris)
		{
			this.m_Boris.OnBegin -= this.HandleBorisOnBegin;
			this.m_Boris.OnCartSmashed -= this.HandleBorisOnCartSmashed;
			this.m_Boris.OnDoorSmashed -= this.HandleBorisOnDoorSmashed;
			this.m_Boris.OnTired -= this.HandleBorisOnTired;
			this.m_Boris.OnHit -= this.HandleBorisOnHit;
			this.m_Boris.OnDeath -= this.HandleBorisOnDeath;
			this.m_Boris.OnComplete -= this.HandleBorisOnComplete;
		}
		base.OnDisposed();
	}

	// Token: 0x0400079A RID: 1946
	[Header("Boris")]
	[SerializeField]
	private BruteBorisAi m_Boris;

	// Token: 0x0400079B RID: 1947
	[Header("[Ink Maker]")]
	[SerializeField]
	private InkMakerController m_InkMakerController;

	// Token: 0x0400079C RID: 1948
	[SerializeField]
	private Holdable m_ThickInkPrefab;

	// Token: 0x0400079D RID: 1949
	[Header("Scene")]
	[SerializeField]
	private GameObject m_DarknessSecondary;

	// Token: 0x0400079E RID: 1950
	[SerializeField]
	private GenericDoorController m_Door;

	// Token: 0x0400079F RID: 1951
	[SerializeField]
	private GameObject m_GoodDoor;

	// Token: 0x040007A0 RID: 1952
	[SerializeField]
	private GameObject m_BrokenDoor;

	// Token: 0x040007A1 RID: 1953
	[SerializeField]
	private Transform m_PlayerEndLocation;

	// Token: 0x040007A2 RID: 1954
	[Header("Prefabs")]
	[SerializeField]
	private GameObject m_DestructableObjectPrefab;

	// Token: 0x040007A3 RID: 1955
	[SerializeField]
	private BrokenWeapon m_BrokenGentPrefab;

	// Token: 0x040007A4 RID: 1956
	[SerializeField]
	private BrokenWeapon m_BrokenPlungerPrefab;

	// Token: 0x040007A5 RID: 1957
	private GameObject m_DestructableInstance;

	// Token: 0x040007A6 RID: 1958
	private MeshDisablerController m_MeshDisabler;

	// Token: 0x040007A7 RID: 1959
	private Holdable m_ThickInk;

	// Token: 0x040007A8 RID: 1960
	private AudioClip m_GentBreakClip;

	// Token: 0x040007A9 RID: 1961
	private AudioClip m_PlungerBreakClip;

	// Token: 0x040007AA RID: 1962
	private AudioClip m_MusicDeathOfAFriend;

	// Token: 0x040007AB RID: 1963
	private AudioClip m_MusicDeathOfAFriendFinisher;

	// Token: 0x040007AC RID: 1964
	private AudioObject m_MusicLoop;

	// Token: 0x040007AD RID: 1965
	private AudioClip[] m_AliceDialogueClips;

	// Token: 0x040007AE RID: 1966
	private AudioClip[] m_AliceFinaleClips;

	// Token: 0x040007AF RID: 1967
	private bool m_HasPlunger;
}
