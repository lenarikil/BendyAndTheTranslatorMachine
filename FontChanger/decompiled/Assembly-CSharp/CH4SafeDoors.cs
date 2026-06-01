using System;
using DG.Tweening;
using TMG.Core;
using UnityEngine;

// Token: 0x020000DB RID: 219
public class CH4SafeDoors : TMGMonoBehaviour
{
	// Token: 0x06000A6B RID: 2667 RVA: 0x00041C88 File Offset: 0x0003FE88
	public override void InitOnComplete()
	{
		base.InitOnComplete();
		this.m_Door.localEulerAngles = new Vector3(0f, Random.Range(0f, -40f), 0f);
		this.m_StartDoorRotaiton = this.m_Door.localEulerAngles;
	}

	// Token: 0x06000A6C RID: 2668 RVA: 0x00041CD8 File Offset: 0x0003FED8
	public void OpenAndShut()
	{
		this.KillSequence();
		this.m_Sequence = DOTween.Sequence();
		float num = 0f;
		float num2 = Random.Range(0.1f, 0.2f);
		this.m_Sequence.Insert(num, this.m_Door.transform.DOLocalRotate(new Vector3(0f, Random.Range(-25f, -35f), 0f), num2, RotateMode.Fast).SetEase(Ease.Linear));
		num += num2;
		this.m_Sequence.Insert(num, this.m_Door.transform.DOLocalRotate(Vector3.zero, num2 / 2f, RotateMode.Fast).SetEase(Ease.Linear));
		this.m_Sequence.OnComplete(new TweenCallback(this.OpenAndShut));
	}

	// Token: 0x06000A6D RID: 2669 RVA: 0x00041D9B File Offset: 0x0003FF9B
	public void ResetDoor()
	{
		this.KillSequence();
		this.m_Door.localEulerAngles = this.m_StartDoorRotaiton;
	}

	// Token: 0x06000A6E RID: 2670 RVA: 0x00041DB4 File Offset: 0x0003FFB4
	private void KillSequence()
	{
		if (this.m_Sequence != null)
		{
			this.m_Sequence.Kill(false);
		}
	}

	// Token: 0x06000A6F RID: 2671 RVA: 0x00041DCA File Offset: 0x0003FFCA
	protected override void OnDisposed()
	{
		this.KillSequence();
		base.OnDisposed();
	}

	// Token: 0x04000936 RID: 2358
	[SerializeField]
	private Transform m_Door;

	// Token: 0x04000937 RID: 2359
	private Sequence m_Sequence;

	// Token: 0x04000938 RID: 2360
	private Vector3 m_StartDoorRotaiton;
}
