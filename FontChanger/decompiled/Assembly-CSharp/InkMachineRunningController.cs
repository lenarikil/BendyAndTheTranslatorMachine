using System;
using DG.Tweening;
using TMG.Core;
using UnityEngine;

// Token: 0x02000155 RID: 341
public class InkMachineRunningController : TMGMonoBehaviour
{
	// Token: 0x0600107E RID: 4222 RVA: 0x0005E5C4 File Offset: 0x0005C7C4
	public void Activate()
	{
		this.m_Ink.SetActive(true);
		for (int i = 0; i < this.m_RotatorsNormal.Length; i++)
		{
			this.Rotate(this.m_RotatorsNormal[i], 1.8f, 1f);
		}
		for (int j = 0; j < this.m_RotatorsFast.Length; j++)
		{
			this.Rotate(this.m_RotatorsFast[j], 1f, -1f);
		}
		this.m_TopLever.DOLocalRotate(new Vector3(10f, 0f, 0f), 0.75f, RotateMode.LocalAxisAdd).SetEase(Ease.InOutQuad).SetLoops(-1, LoopType.Yoyo);
		this.m_TopPump.DOLocalMoveY(-0.02f, 0.75f, false).SetEase(Ease.InOutQuad).SetLoops(-1, LoopType.Yoyo)
			.SetRelative<Tweener>();
	}

	// Token: 0x0600107F RID: 4223 RVA: 0x0005E68F File Offset: 0x0005C88F
	private void Rotate(Transform trans, float speed, float direction = 1f)
	{
		trans.DOLocalRotate(new Vector3(360f * direction, 0f, 0f), speed * 3f, RotateMode.LocalAxisAdd).SetEase(Ease.Linear).SetLoops(-1);
	}

	// Token: 0x06001080 RID: 4224 RVA: 0x0005E6C4 File Offset: 0x0005C8C4
	protected override void OnDisposed()
	{
		for (int i = 0; i < this.m_RotatorsNormal.Length; i++)
		{
			this.m_RotatorsNormal[i].DOKill(false);
		}
		for (int j = 0; j < this.m_RotatorsFast.Length; j++)
		{
			this.m_RotatorsFast[j].DOKill(false);
		}
		base.OnDisposed();
	}

	// Token: 0x04000DCD RID: 3533
	[SerializeField]
	private GameObject m_Ink;

	// Token: 0x04000DCE RID: 3534
	[SerializeField]
	private Transform[] m_RotatorsNormal;

	// Token: 0x04000DCF RID: 3535
	[SerializeField]
	private Transform[] m_RotatorsFast;

	// Token: 0x04000DD0 RID: 3536
	[SerializeField]
	private Transform m_TopLever;

	// Token: 0x04000DD1 RID: 3537
	[SerializeField]
	private Transform m_TopPump;
}
