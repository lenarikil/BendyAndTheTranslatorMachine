using System;
using System.Collections.Generic;
using DG.Tweening;
using S13Audio;
using TMG.Core;
using UnityEngine;

// Token: 0x020000CE RID: 206
public class CH4CartRide : TMGMonoBehaviour
{
	// Token: 0x14000033 RID: 51
	// (add) Token: 0x060009F7 RID: 2551 RVA: 0x0003FEF8 File Offset: 0x0003E0F8
	// (remove) Token: 0x060009F8 RID: 2552 RVA: 0x0003FF30 File Offset: 0x0003E130
	public event EventHandler OnEnter;

	// Token: 0x170000D3 RID: 211
	// (get) Token: 0x060009F9 RID: 2553 RVA: 0x0003FF65 File Offset: 0x0003E165
	// (set) Token: 0x060009FA RID: 2554 RVA: 0x0003FF6D File Offset: 0x0003E16D
	public bool IsInCart { get; private set; }

	// Token: 0x060009FB RID: 2555 RVA: 0x0003FF78 File Offset: 0x0003E178
	public virtual void Update()
	{
		if (GameManager.Instance.isPaused || (GameManager.Instance.Player && GameManager.Instance.Player.CurrentStatus != CombatStatus.Hiding))
		{
			return;
		}
		if (this.IsInCart)
		{
			this.m_CharacterLook.Rotation(this.m_CameraPoint, GameManager.Instance.GameCamera.FreeRoamCam);
			this.m_CharacterLook.GetInput();
		}
	}

	// Token: 0x060009FC RID: 2556 RVA: 0x0003FFE8 File Offset: 0x0003E1E8
	private void HandleInteractableOnInteracted(object sender, EventArgs e)
	{
		this.m_Interactable.OnInteracted -= this.HandleInteractableOnInteracted;
		this.m_Interactable.Dispose();
		this.EnterCart();
	}

	// Token: 0x060009FD RID: 2557 RVA: 0x00040014 File Offset: 0x0003E214
	private void EnterCart()
	{
		S13AudioManager.Instance.PlayAudio("sfx_haunted_house_cart_enter");
		this.m_FreeRoamCam = GameManager.Instance.GameCamera.InitializeFreeRoamCam();
		if (GameManager.Instance.Player.WeaponGameObject)
		{
			GameManager.Instance.Player.WeaponGameObject.SetActive(false);
		}
		GameManager.Instance.Player.GoToAndLookAt(this.m_FreeRoamCam);
		GameManager.Instance.Player.transform.SetParent(this.m_FreeRoamCam);
		GameManager.Instance.Player.SetLock(true, false);
		GameManager.Instance.Player.transform.localEulerAngles = Vector3.zero;
		Sequence sequence = DOTween.Sequence();
		float num = 0f;
		sequence.Insert(num, this.m_FreeRoamCam.DOMove(this.m_CameraPoint.position, 2f, false).SetEase(Ease.InOutQuad));
		sequence.Insert(num, this.m_FreeRoamCam.DORotate(this.m_CameraPoint.eulerAngles, 2f, RotateMode.Fast).SetEase(Ease.InOutQuad));
		num += 2f;
		sequence.Insert(num, this.m_Handle.DORotate(new Vector3(-45f, 0f, 0f), 2f, RotateMode.Fast).SetEase(Ease.InQuad));
		sequence.OnComplete(new TweenCallback(this.OnCartEntered));
	}

	// Token: 0x060009FE RID: 2558 RVA: 0x00040178 File Offset: 0x0003E378
	private void OnCartEntered()
	{
		this.m_FreeRoamCam.SetParent(this.m_CameraPoint);
		this.m_CharacterLook.Init(this.m_CameraPoint, this.m_FreeRoamCam);
		this.m_CharacterLook.HorizontalClampSetActive(true);
		this.m_CharacterLook.SetHorizontalClamp(this.m_ViewAngleLock);
		GameManager.Instance.Player.SetCombatStatus(CombatStatus.Hiding);
		this.IsInCart = true;
		this.OnEnter.Send(this);
	}

	// Token: 0x060009FF RID: 2559 RVA: 0x000401ED File Offset: 0x0003E3ED
	public void SetWaypoints(List<Transform> waypoints)
	{
		this.m_Waypoints.Clear();
		this.m_Waypoints = waypoints;
	}

	// Token: 0x06000A00 RID: 2560 RVA: 0x00040201 File Offset: 0x0003E401
	public void SetActive(bool active)
	{
		this.m_Interactable.SetActive(active);
		if (active)
		{
			this.m_Interactable.OnInteracted += this.HandleInteractableOnInteracted;
			return;
		}
		this.m_Interactable.OnInteracted -= this.HandleInteractableOnInteracted;
	}

	// Token: 0x06000A01 RID: 2561 RVA: 0x00040241 File Offset: 0x0003E441
	protected override void OnDisposed()
	{
		base.OnDisposed();
	}

	// Token: 0x040008D6 RID: 2262
	[SerializeField]
	private Transform m_CameraPoint;

	// Token: 0x040008D7 RID: 2263
	[SerializeField]
	private Transform m_Handle;

	// Token: 0x040008D8 RID: 2264
	[SerializeField]
	private Interactable m_Interactable;

	// Token: 0x040008D9 RID: 2265
	[SerializeField]
	private CharacterLook m_CharacterLook;

	// Token: 0x040008DA RID: 2266
	[SerializeField]
	private float m_ViewAngleLock;

	// Token: 0x040008DB RID: 2267
	private List<Transform> m_Waypoints = new List<Transform>();

	// Token: 0x040008DC RID: 2268
	private Transform m_FreeRoamCam;
}
