using System;
using DG.Tweening;
using S13Audio;
using TMG.Core;
using UnityEngine;

// Token: 0x020000CD RID: 205
public class CH4Cart : TMGMonoBehaviour
{
	// Token: 0x1400002D RID: 45
	// (add) Token: 0x060009D4 RID: 2516 RVA: 0x0003F690 File Offset: 0x0003D890
	// (remove) Token: 0x060009D5 RID: 2517 RVA: 0x0003F6C8 File Offset: 0x0003D8C8
	public event EventHandler OnComplete;

	// Token: 0x1400002E RID: 46
	// (add) Token: 0x060009D6 RID: 2518 RVA: 0x0003F700 File Offset: 0x0003D900
	// (remove) Token: 0x060009D7 RID: 2519 RVA: 0x0003F738 File Offset: 0x0003D938
	public event EventHandler OnStart;

	// Token: 0x1400002F RID: 47
	// (add) Token: 0x060009D8 RID: 2520 RVA: 0x0003F770 File Offset: 0x0003D970
	// (remove) Token: 0x060009D9 RID: 2521 RVA: 0x0003F7A8 File Offset: 0x0003D9A8
	public event EventHandler OnStop;

	// Token: 0x14000030 RID: 48
	// (add) Token: 0x060009DA RID: 2522 RVA: 0x0003F7E0 File Offset: 0x0003D9E0
	// (remove) Token: 0x060009DB RID: 2523 RVA: 0x0003F818 File Offset: 0x0003DA18
	public event EventHandler OnInteracted;

	// Token: 0x14000031 RID: 49
	// (add) Token: 0x060009DC RID: 2524 RVA: 0x0003F850 File Offset: 0x0003DA50
	// (remove) Token: 0x060009DD RID: 2525 RVA: 0x0003F888 File Offset: 0x0003DA88
	public event EventHandler OnBreakdown;

	// Token: 0x14000032 RID: 50
	// (add) Token: 0x060009DE RID: 2526 RVA: 0x0003F8C0 File Offset: 0x0003DAC0
	// (remove) Token: 0x060009DF RID: 2527 RVA: 0x0003F8F8 File Offset: 0x0003DAF8
	public event EventHandler OnSmash;

	// Token: 0x060009E0 RID: 2528 RVA: 0x0003F930 File Offset: 0x0003DB30
	public override void InitOnComplete()
	{
		base.InitOnComplete();
		this.m_ExternalCollision.SetActive(false);
		base.transform.localPosition = this.m_CartEndPosPos.localPosition;
		this.m_CartInteraction.SetActive(false);
		this.m_AudioSwitch = base.GetComponentInChildren<S13Switch>();
	}

	// Token: 0x060009E1 RID: 2529 RVA: 0x0003F97D File Offset: 0x0003DB7D
	public void ForceComplete()
	{
		base.transform.localPosition = this.m_CartEndPosPos.localPosition;
	}

	// Token: 0x060009E2 RID: 2530 RVA: 0x0003F995 File Offset: 0x0003DB95
	public void BeginSway()
	{
		this.DOSway(true);
	}

	// Token: 0x060009E3 RID: 2531 RVA: 0x0003F9A0 File Offset: 0x0003DBA0
	public void CallCart(float delay = 0f)
	{
		this.ResetCartSequence();
		this.m_CartSequence.InsertCallback(delay, delegate
		{
			this.OnStart.Send(this);
		});
		this.m_CartSequence.Insert(delay, base.transform.DOLocalMove(this.m_CartStartPos.localPosition, 20f, false).SetEase(Ease.InOutSine));
		this.m_CartSequence.OnComplete(new TweenCallback(this.CallCartOnComplete));
	}

	// Token: 0x060009E4 RID: 2532 RVA: 0x0003FA13 File Offset: 0x0003DC13
	private void CallCartOnComplete()
	{
		this.m_CartInteraction.OnInteracted += this.HandleCartInteractionOnInteracted;
		this.m_CartInteraction.SetActive(true);
		this.OnStop.Send(this);
		this.SendCart(6f);
	}

	// Token: 0x060009E5 RID: 2533 RVA: 0x0003FA50 File Offset: 0x0003DC50
	public void SendCart(float delay = 0f)
	{
		this.ResetCartSequence();
		this.m_CartSequence.InsertCallback(delay, delegate
		{
			this.OnStart.Send(this);
			this.m_CartInteraction.OnInteracted -= this.HandleCartInteractionOnInteracted;
			this.m_CartInteraction.SetActive(false);
		});
		this.m_CartSequence.Insert(delay, base.transform.DOLocalMove(this.m_CartEndPosPos.localPosition, 20f, false).SetEase(Ease.InOutSine));
		this.m_CartSequence.OnComplete(new TweenCallback(this.SendCartOnComplete));
	}

	// Token: 0x060009E6 RID: 2534 RVA: 0x0003FAC3 File Offset: 0x0003DCC3
	private void SendCartOnComplete()
	{
		this.OnStop.Send(this);
		this.CallCart(6f);
	}

	// Token: 0x060009E7 RID: 2535 RVA: 0x0003FADC File Offset: 0x0003DCDC
	private void HandleCartInteractionOnInteracted(object sender, EventArgs e)
	{
		this.m_CartInteraction.OnInteracted -= this.HandleCartInteractionOnInteracted;
		this.m_CartInteraction.SetActive(false);
		this.OnInteracted.Send(this);
		this.KillCartSequence();
		this.m_CartInteraction.GetComponent<Collider>().enabled = false;
		this.m_ExternalCollision.SetActive(true);
		Transform transform = GameManager.Instance.GameCamera.InitializeFreeRoamCam();
		GameManager.Instance.Player.GoToAndLookAt(this.m_CartInsidePos);
		transform.DORotate(this.m_CartInsidePos.eulerAngles, 2f, RotateMode.Fast).SetEase(Ease.InOutQuad);
		transform.DOMoveX(GameManager.Instance.Player.HeadContainer.position.x, 2f, false).SetEase(Ease.InOutQuad);
		transform.DOMoveY(GameManager.Instance.Player.HeadContainer.position.y, 2f, false).SetEase(Ease.InOutBack);
		transform.DOMoveZ(GameManager.Instance.Player.HeadContainer.position.z, 2f, false).SetEase(Ease.InOutQuad).OnComplete(delegate
		{
			GameManager.Instance.Player.transform.SetParent(this.m_PlayerParent);
			GameManager.Instance.GameCamera.ExitFreeRoamCam();
			this.DOAbyssCross().OnComplete(new TweenCallback(this.SendOnComplete));
		});
	}

	// Token: 0x060009E8 RID: 2536 RVA: 0x0003FC14 File Offset: 0x0003DE14
	private Sequence DOAbyssCross()
	{
		Sequence sequence = DOTween.Sequence();
		this.OnStart.Send(this);
		float num = 0f;
		sequence.Insert(num, base.transform.DOLocalMove(this.m_CartBreakdownPos.localPosition, 10f, false).SetEase(Ease.InQuad));
		num += 10f;
		sequence.Insert(num, GameManager.Instance.GameCamera.transform.DOShakePosition(2f, 0.7f, 10, 90f, false, true));
		sequence.InsertCallback(num, delegate
		{
			this.OnBreakdown.Send(this);
			this.OnStop.Send(this);
		});
		num += 5f;
		sequence.Insert(num, base.transform.DOLocalMove(this.m_CartEndPosPos.localPosition, 10f, false).SetEase(Ease.InQuad));
		sequence.InsertCallback(num, delegate
		{
			this.OnStart.Send(this);
		});
		num += 10f;
		sequence.Insert(num, GameManager.Instance.GameCamera.transform.DOShakePosition(2f, 0.7f, 10, 90f, false, true));
		sequence.InsertCallback(num, delegate
		{
			this.OnSmash.Send(this);
		});
		return sequence;
	}

	// Token: 0x060009E9 RID: 2537 RVA: 0x0003FD3E File Offset: 0x0003DF3E
	private void SendOnComplete()
	{
		this.OnComplete.Send(this);
	}

	// Token: 0x060009EA RID: 2538 RVA: 0x0003FD4C File Offset: 0x0003DF4C
	private void DOSway(bool isPositive)
	{
		this.m_AudioSwitch.Play("sway");
		this.m_CartInternal.DOLocalRotate(this.GetRandomRotation(isPositive), 3f, RotateMode.Fast).SetEase(Ease.InOutQuad).SetUpdate(UpdateType.Fixed)
			.OnComplete(delegate
			{
				this.DOSway(!isPositive);
			});
	}

	// Token: 0x060009EB RID: 2539 RVA: 0x0003FDB8 File Offset: 0x0003DFB8
	private Vector3 GetRandomRotation(bool isPositive)
	{
		return new Vector3(isPositive ? 1f : (-1f), 0f, 0f);
	}

	// Token: 0x060009EC RID: 2540 RVA: 0x0003FDD8 File Offset: 0x0003DFD8
	private float GetRandomValue(float min, float max)
	{
		return Random.Range(min, max);
	}

	// Token: 0x060009ED RID: 2541 RVA: 0x0003FDE1 File Offset: 0x0003DFE1
	private void KillCartSequence()
	{
		if (this.m_CartSequence != null)
		{
			this.m_CartSequence.Kill(false);
		}
	}

	// Token: 0x060009EE RID: 2542 RVA: 0x0003FDF7 File Offset: 0x0003DFF7
	private void ResetCartSequence()
	{
		this.KillCartSequence();
		this.m_CartSequence = DOTween.Sequence();
	}

	// Token: 0x060009EF RID: 2543 RVA: 0x0003FE0A File Offset: 0x0003E00A
	protected override void OnDisposed()
	{
		this.m_CartInternal.DOKill(false);
		this.m_CartSequence.Kill(false);
		base.OnDisposed();
	}

	// Token: 0x040008CA RID: 2250
	private const float SWAY_MIN_MAX = 1f;

	// Token: 0x040008CB RID: 2251
	[SerializeField]
	private Transform m_PlayerParent;

	// Token: 0x040008CC RID: 2252
	[SerializeField]
	private Transform m_CartInternal;

	// Token: 0x040008CD RID: 2253
	[SerializeField]
	private Transform m_CartStartPos;

	// Token: 0x040008CE RID: 2254
	[SerializeField]
	private Transform m_CartEndPosPos;

	// Token: 0x040008CF RID: 2255
	[SerializeField]
	private Transform m_CartBreakdownPos;

	// Token: 0x040008D0 RID: 2256
	[SerializeField]
	private GameObject m_ExternalCollision;

	// Token: 0x040008D1 RID: 2257
	[SerializeField]
	private Interactable m_CartInteraction;

	// Token: 0x040008D2 RID: 2258
	[SerializeField]
	private Transform m_CartInsidePos;

	// Token: 0x040008D3 RID: 2259
	private Sequence m_CartSequence;

	// Token: 0x040008D4 RID: 2260
	private S13Switch m_AudioSwitch;
}
