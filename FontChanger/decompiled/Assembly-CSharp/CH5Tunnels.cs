using System;
using System.Collections.Generic;
using DG.Tweening;
using DG.Tweening.Core;
using DG.Tweening.Plugins.Core.PathCore;
using DG.Tweening.Plugins.Options;
using UnityEngine;

// Token: 0x020000F4 RID: 244
public class CH5Tunnels : BaseController
{
	// Token: 0x06000BA8 RID: 2984 RVA: 0x0004A2F0 File Offset: 0x000484F0
	public override void InitOnComplete()
	{
		base.InitOnComplete();
		List<Vector3> list = new List<Vector3>();
		foreach (object obj in this.m_NodeParent)
		{
			Transform transform = (Transform)obj;
			list.Add(transform.position);
		}
		this.m_Nodes = list.ToArray();
		this.m_HandTrigger.SetActive(false);
		for (int i = 0; i < this.m_HandTriggers.Length; i++)
		{
			this.m_HandTriggers[i].SetActive(false);
		}
		this.m_CaveSpawnPoint.SetActive(true);
		this.m_DockSpawnPoint.SetActive(false);
		this.m_HandChase.SetHandLocation(this.m_Boat.HandLocation, this.m_Boat.HandStartLocation);
		this.m_HenryClogClip = GameManager.Instance.GetAudioClip("Audio/DIA/CH5/Henry/DIA_CH5_henry_soundslikesomethingisstuckinthepaddlwheel");
		this.m_TunnelMusic = GameManager.Instance.GetAudioClip("Audio/MUS/CH5/MUS_TheInkRiver");
	}

	// Token: 0x06000BA9 RID: 2985 RVA: 0x0004A3FC File Offset: 0x000485FC
	public override void Activate()
	{
		if (GameManager.Instance.GameData.CurrentSaveFile.CH5Data.TunnelsObjective.IsComplete)
		{
			this.ForceComplete();
			return;
		}
		this.InternalActivate();
	}

	// Token: 0x06000BAA RID: 2986 RVA: 0x0004A42C File Offset: 0x0004862C
	private void InternalActivate()
	{
		this.m_BendyHandGrab.Activate();
		this.m_HandTrigger.OnEnter += this.HandleHandTriggerOnEnter;
		this.m_HandTrigger.SetActive(true);
		this.m_InitialPosition = this.m_Boat.transform.position;
		this.m_InitialRotation = this.m_Boat.transform.eulerAngles;
		this.m_Boat.OnThrottled += this.HandleBoatOnThrottled;
		this.m_Boat.Activate();
	}

	// Token: 0x06000BAB RID: 2987 RVA: 0x0004A4B8 File Offset: 0x000486B8
	private void ForceComplete()
	{
		this.m_Boat.transform.position = this.m_Nodes[this.m_Nodes.Length - 1];
		this.m_Boat.transform.eulerAngles = new Vector3(0f, 180f, 0f);
		this.m_Boat.Disable();
		this.m_Boat.RemoveColliders();
		this.m_Boat.ForceFinalPosition();
		this.m_CaveSpawnPoint.SetActive(false);
		this.m_DockSpawnPoint.SetActive(false);
		this.m_HandChase.gameObject.SetActive(false);
		this.m_BendyHandGrab.gameObject.SetActive(false);
		GameManager.Instance.UpdateObjective(ObjectiveDataVO.Create("OBJECTIVES/CURRENT_OBJECTIVE_HEADER", "OBJECTIVES/OBJECTIVE_FIND_A_NEW_EXIT", string.Empty, 0f, false, 0f));
		base.SendOnComplete();
	}

	// Token: 0x06000BAC RID: 2988 RVA: 0x0004A598 File Offset: 0x00048798
	private void HandleGameUnpaused(object sender, EventArgs e)
	{
		this.m_Boat.transform.DOPause();
		this.m_Boat.Release();
	}

	// Token: 0x06000BAD RID: 2989 RVA: 0x0004A5B8 File Offset: 0x000487B8
	private void HandleHandTriggerOnEnter(object sender, EventArgs e)
	{
		this.m_HandTrigger.OnEnter -= this.HandleHandTriggerOnEnter;
		this.m_IsClogged = true;
		this.m_Boat.Clog();
		Sequence sequence = DOTween.Sequence();
		sequence.InsertCallback(1f, delegate
		{
			GameManager.Instance.ShowDialogue(DialogueDataVO.Create(this.m_HenryClogClip, "DIACH5/DIA_CH5_HENRY_PADDLE_WHEEL", false));
		});
		if (GameManager.Instance.Player.WeaponGameObject)
		{
			sequence.Insert(4f, GameManager.Instance.Player.WeaponGameObject.transform.DOLocalMoveY(-5f, 0.5f, false));
			sequence.Insert(6f, GameManager.Instance.Player.WeaponGameObject.transform.DOLocalMoveY(0f, 0.5f, false));
		}
		sequence.InsertCallback(4.5f, delegate
		{
			GameManager.Instance.HideCrosshair();
			this.m_MusicObject = GameManager.Instance.AudioManager.Play(this.m_TunnelMusic, AudioObjectType.MUSIC, -1, false);
			Transform transform = GameManager.Instance.GameCamera.InitializeFreeRoamCam();
			transform.SetParent(this.m_Boat.Content);
			transform.DOLookAt(this.m_BendyHandGrab.transform.position, 1.5f, AxisConstraint.None, null);
			this.m_BendyHandGrab.OnComplete += this.HandleBendyHandGrabOnComplete;
			this.m_BendyHandGrab.Play();
		});
		sequence.InsertCallback(6f, delegate
		{
			GameManager.Instance.ShowCrosshair();
			GameManager.Instance.GameCamera.ExitFreeRoamCam();
		});
	}

	// Token: 0x06000BAE RID: 2990 RVA: 0x0004A6C8 File Offset: 0x000488C8
	private void HandleBendyHandGrabOnComplete(object sender, EventArgs e)
	{
		this.m_BendyHandGrab.OnComplete -= this.HandleBendyHandGrabOnComplete;
		if (this.m_IsClogged)
		{
			this.m_HandChase.ActivateHand();
		}
		this.m_HandChase.OnHit += this.HandleHandChaseOnHit;
		for (int i = 0; i < this.m_HandTriggers.Length; i++)
		{
			this.m_HandTriggers[i].OnEnter += this.HandleHandTriggersOnEnter;
			this.m_HandTriggers[i].SetActive(true);
		}
	}

	// Token: 0x06000BAF RID: 2991 RVA: 0x0004A750 File Offset: 0x00048950
	private void HandleHandTriggersOnEnter(object sender, EventArgs e)
	{
		(sender as EventTrigger).OnEnter -= this.HandleHandTriggersOnEnter;
		if (this.m_MusicObject == null)
		{
			this.m_MusicObject = GameManager.Instance.AudioManager.Play(this.m_TunnelMusic, AudioObjectType.MUSIC, -1, false);
		}
		this.m_IsClogged = true;
		this.m_Boat.Clog();
		DOTween.Sequence().InsertCallback(2f, new TweenCallback(this.m_HandChase.ActivateHand));
	}

	// Token: 0x06000BB0 RID: 2992 RVA: 0x0004A7D4 File Offset: 0x000489D4
	private void HandleHandChaseOnHit(object sender, EventArgs e)
	{
		GameManager.Instance.Player.transform.SetParent(null);
		for (int i = 0; i < 5; i++)
		{
			GameManager.Instance.ShowHurtBorder(true);
		}
		GameManager.Instance.ShowHurtBorder(false);
		if (this.m_MusicObject)
		{
			this.m_MusicObject.AudioSource.DOFade(0f, 1f).OnComplete(delegate
			{
				if (this.m_MusicObject)
				{
					this.m_MusicObject.Clear();
					this.m_MusicObject = null;
				}
			});
		}
		this.m_Boat.transform.DOKill(false);
		this.m_Boat.transform.position = this.m_InitialPosition;
		this.m_Boat.transform.eulerAngles = this.m_InitialRotation;
		this.m_Boat.ForceMidPosition();
		this.m_Boat.ForceUnclog();
		this.m_Boat.UnlockBoat();
		this.m_IsStarted = false;
		this.m_FrontBoatCollider.SetActive(true);
		for (int j = 0; j < this.m_HandTriggers.Length; j++)
		{
			EventTrigger eventTrigger = this.m_HandTriggers[j];
			eventTrigger.OnEnter -= this.HandleHandTriggersOnEnter;
			eventTrigger.OnEnter += this.HandleHandTriggersOnEnter;
			eventTrigger.ResetTrigger();
			eventTrigger.SetActive(true);
		}
		this.m_Boat.OnReleased -= this.HandleBoatOnReleased;
		this.m_Boat.OnThrottled += this.HandleBoatOnThrottled;
	}

	// Token: 0x06000BB1 RID: 2993 RVA: 0x0004A93C File Offset: 0x00048B3C
	private void HandleBoatOnThrottled(object sender, EventArgs e)
	{
		this.m_Boat.OnThrottled -= this.HandleBoatOnThrottled;
		GameManager.Instance.OnUnpaused -= this.HandleGameUnpaused;
		GameManager.Instance.OnUnpaused += this.HandleGameUnpaused;
		this.m_HandTriggersParent.SetActive(true);
		if (!this.m_IsStarted)
		{
			this.m_IsStarted = true;
			this.m_CaveSpawnPoint.SetActive(false);
			this.m_DockSpawnPoint.SetActive(true);
			this.m_FrontBoatCollider.SetActive(false);
			this.m_Boat.transform.DOPath(this.m_Nodes, 140f, PathType.CatmullRom, PathMode.Full3D, 10, null).SetLookAt(0.01f, new Vector3?(base.transform.forward), null).SetEase(Ease.Linear)
				.OnComplete(new TweenCallback(this.BoatOnComplete));
		}
		else
		{
			this.m_Boat.transform.DOPlay();
		}
		this.m_Boat.OnReleased += this.HandleBoatOnReleased;
	}

	// Token: 0x06000BB2 RID: 2994 RVA: 0x0004AA5C File Offset: 0x00048C5C
	private void HandleBoatOnReleased(object sender, EventArgs e)
	{
		this.m_Boat.OnReleased -= this.HandleBoatOnReleased;
		this.m_HandTriggersParent.SetActive(false);
		this.m_Boat.transform.DOPause();
		this.m_Boat.OnThrottled += this.HandleBoatOnThrottled;
	}

	// Token: 0x06000BB3 RID: 2995 RVA: 0x0004AAB4 File Offset: 0x00048CB4
	private void BoatOnComplete()
	{
		GameManager.Instance.GameData.CurrentSaveFile.CH5Data.TunnelsObjective.IsComplete = true;
		GameManager.Instance.GameDataManager.Save(false, true);
		if (this.m_MusicObject)
		{
			this.m_MusicObject.AudioSource.DOFade(0f, 1f).OnComplete(delegate
			{
				if (this.m_MusicObject)
				{
					this.m_MusicObject.Clear();
					this.m_MusicObject = null;
				}
			});
		}
		this.m_Boat.Disable();
		this.m_Boat.RemoveColliders();
		this.m_Boat.ReleaseSequence().OnComplete(new TweenCallback(this.OnCompleteController));
	}

	// Token: 0x06000BB4 RID: 2996 RVA: 0x0004AB60 File Offset: 0x00048D60
	private void OnCompleteController()
	{
		GameManager.Instance.OnUnpaused -= this.HandleGameUnpaused;
		if (this.m_Boat != null)
		{
			this.m_Boat.OnReleased -= this.HandleBoatOnReleased;
			this.m_Boat.OnThrottled -= this.HandleBoatOnThrottled;
		}
		this.m_CaveSpawnPoint.SetActive(false);
		this.m_DockSpawnPoint.SetActive(false);
		this.m_Boat.FinalBoatPosition();
		GameManager.Instance.UpdateObjective(ObjectiveDataVO.Create("OBJECTIVES/CURRENT_OBJECTIVE_HEADER", "OBJECTIVES/OBJECTIVE_FIND_A_NEW_EXIT", string.Empty, 0f, false, 0f));
		base.SendOnComplete();
	}

	// Token: 0x06000BB5 RID: 2997 RVA: 0x0004AC14 File Offset: 0x00048E14
	protected override void OnDisposed()
	{
		GameManager.Instance.OnUnpaused -= this.HandleGameUnpaused;
		if (this.m_Boat != null)
		{
			this.m_Boat.OnReleased -= this.HandleBoatOnReleased;
			this.m_Boat.OnThrottled -= this.HandleBoatOnThrottled;
		}
		this.m_Nodes = null;
		this.m_TunnelMusic = null;
		if (this.m_MusicObject)
		{
			this.m_MusicObject.Clear();
			this.m_MusicObject = null;
		}
		base.OnDisposed();
	}

	// Token: 0x04000A76 RID: 2678
	[SerializeField]
	private CH5DemonWorthy m_Boat;

	// Token: 0x04000A77 RID: 2679
	[SerializeField]
	private Transform m_NodeParent;

	// Token: 0x04000A78 RID: 2680
	[SerializeField]
	private GameObject m_CaveSpawnPoint;

	// Token: 0x04000A79 RID: 2681
	[SerializeField]
	private GameObject m_DockSpawnPoint;

	// Token: 0x04000A7A RID: 2682
	[Header("Hand Boat Sequence")]
	[SerializeField]
	private EventTrigger m_HandTrigger;

	// Token: 0x04000A7B RID: 2683
	[SerializeField]
	private CH5BendyHandGrab m_BendyHandGrab;

	// Token: 0x04000A7C RID: 2684
	[SerializeField]
	private GameObject m_FrontBoatCollider;

	// Token: 0x04000A7D RID: 2685
	[SerializeField]
	private GameObject m_HandTriggersParent;

	// Token: 0x04000A7E RID: 2686
	[SerializeField]
	private EventTrigger[] m_HandTriggers;

	// Token: 0x04000A7F RID: 2687
	[Header("Hand Chase")]
	[SerializeField]
	private CH5BendyHandChase m_HandChase;

	// Token: 0x04000A80 RID: 2688
	private AudioClip m_HenryClogClip;

	// Token: 0x04000A81 RID: 2689
	private AudioClip m_TunnelMusic;

	// Token: 0x04000A82 RID: 2690
	private AudioObject m_MusicObject;

	// Token: 0x04000A83 RID: 2691
	private Vector3[] m_Nodes;

	// Token: 0x04000A84 RID: 2692
	private Vector3 m_InitialPosition;

	// Token: 0x04000A85 RID: 2693
	private Vector3 m_InitialRotation;

	// Token: 0x04000A86 RID: 2694
	private bool m_IsStarted;

	// Token: 0x04000A87 RID: 2695
	private bool m_IsClogged;
}
