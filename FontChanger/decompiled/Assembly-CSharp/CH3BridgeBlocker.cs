using System;
using DG.Tweening;
using S13Audio;
using TMG.Core;
using UnityEngine;

// Token: 0x020000A1 RID: 161
public class CH3BridgeBlocker : TMGMonoBehaviour
{
	// Token: 0x14000012 RID: 18
	// (add) Token: 0x06000773 RID: 1907 RVA: 0x00030B10 File Offset: 0x0002ED10
	// (remove) Token: 0x06000774 RID: 1908 RVA: 0x00030B48 File Offset: 0x0002ED48
	public event EventHandler OnOpen;

	// Token: 0x14000013 RID: 19
	// (add) Token: 0x06000775 RID: 1909 RVA: 0x00030B80 File Offset: 0x0002ED80
	// (remove) Token: 0x06000776 RID: 1910 RVA: 0x00030BB8 File Offset: 0x0002EDB8
	public event EventHandler OnClose;

	// Token: 0x06000777 RID: 1911 RVA: 0x00030BF0 File Offset: 0x0002EDF0
	public override void Init()
	{
		base.Init();
		this.m_Blocker.SetActive(false);
		this.m_LightController.TurnOff();
		this.m_GateOriginPosition = this.m_Gates[0].localPosition;
		this.m_GateDownPosition = this.m_GateOriginPosition;
		this.m_GateDownPosition.z = this.m_GateDownPosition.z - 7.75f;
	}

	// Token: 0x06000778 RID: 1912 RVA: 0x00030C50 File Offset: 0x0002EE50
	public void Close()
	{
		Sequence sequence = DOTween.Sequence();
		this.m_Blocker.SetActive(true);
		S13AudioManager.Instance.PlayAudio("sfx_bridge_blocker_door_close");
		for (int i = 0; i < this.m_Gates.Length; i++)
		{
			Transform transform = this.m_Gates[i];
			sequence.Insert(0f, transform.DOLocalMoveZ(this.m_GateDownPosition.z + (float)i, 0.5f, false).SetEase(Ease.OutQuad));
		}
		bool flag = false;
		for (int j = 0; j < this.m_Wheels.Length; j++)
		{
			Transform transform2 = this.m_Wheels[j];
			Vector3 vector = new Vector3(0f, flag ? (-360f) : 360f, 0f);
			sequence.Insert(0f, transform2.DOLocalRotate(vector, 0.5f, RotateMode.LocalAxisAdd).SetEase(Ease.OutQuad));
			flag = true;
		}
		sequence.OnComplete(new TweenCallback(this.CloseOnComplete));
	}

	// Token: 0x06000779 RID: 1913 RVA: 0x00030D40 File Offset: 0x0002EF40
	private void CloseOnComplete()
	{
		this.m_LightController.TurnOn();
		this.OnClose.Send(this);
	}

	// Token: 0x0600077A RID: 1914 RVA: 0x00030D5C File Offset: 0x0002EF5C
	public void ForceOpen()
	{
		for (int i = 0; i < this.m_Gates.Length; i++)
		{
			Transform transform = this.m_Gates[i];
			Vector3 localPosition = transform.localPosition;
			localPosition.z = this.m_GateOriginPosition.z;
			transform.localPosition = localPosition;
		}
		this.m_Blocker.SetActive(false);
		this.m_LightController.TurnOff();
	}

	// Token: 0x0600077B RID: 1915 RVA: 0x00030DBC File Offset: 0x0002EFBC
	public void Open()
	{
		Sequence sequence = DOTween.Sequence();
		S13AudioManager.Instance.PlayAudio("sfx_bridge_blocker_door_open");
		for (int i = 0; i < this.m_Gates.Length; i++)
		{
			Transform transform = this.m_Gates[i];
			sequence.Insert(0.5f, transform.DOLocalMoveZ(this.m_GateOriginPosition.z, 0.5f, false).SetEase(Ease.OutQuad));
		}
		bool flag = false;
		for (int j = 0; j < this.m_Wheels.Length; j++)
		{
			Transform transform2 = this.m_Wheels[j];
			Vector3 vector = new Vector3(0f, flag ? 360f : (-360f), 0f);
			sequence.Insert(0.5f, transform2.DOLocalRotate(vector, 0.5f, RotateMode.LocalAxisAdd).SetEase(Ease.OutQuad));
			flag = true;
		}
		sequence.OnComplete(new TweenCallback(this.OpenOnComplete));
	}

	// Token: 0x0600077C RID: 1916 RVA: 0x00030E9D File Offset: 0x0002F09D
	private void OpenOnComplete()
	{
		this.m_Blocker.SetActive(false);
		this.m_LightController.TurnOff();
		this.OnOpen.Send(this);
	}

	// Token: 0x0600077D RID: 1917 RVA: 0x00030EC2 File Offset: 0x0002F0C2
	protected override void OnDisposed()
	{
		base.OnDisposed();
	}

	// Token: 0x040006BB RID: 1723
	[SerializeField]
	private GameObject m_Blocker;

	// Token: 0x040006BC RID: 1724
	[SerializeField]
	private LightController m_LightController;

	// Token: 0x040006BD RID: 1725
	[SerializeField]
	private Transform[] m_Gates;

	// Token: 0x040006BE RID: 1726
	[SerializeField]
	private Transform[] m_Wheels;

	// Token: 0x040006BF RID: 1727
	private Vector3 m_GateOriginPosition;

	// Token: 0x040006C0 RID: 1728
	private Vector3 m_GateDownPosition;
}
