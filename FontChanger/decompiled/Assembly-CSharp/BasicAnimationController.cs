using System;
using System.Collections.Generic;
using TMG.Core;
using UnityEngine;

// Token: 0x0200014C RID: 332
public class BasicAnimationController : TMGMonoBehaviour
{
	// Token: 0x0600103C RID: 4156 RVA: 0x0005D64B File Offset: 0x0005B84B
	public override void Init()
	{
		base.Init();
		if (this.m_IsAuto)
		{
			this.GetAnimators(base.gameObject);
		}
	}

	// Token: 0x0600103D RID: 4157 RVA: 0x0005D668 File Offset: 0x0005B868
	public void Play()
	{
		for (int i = 0; i < this.m_Animators.Count; i++)
		{
			this.m_Animators[i].speed = 1f;
		}
	}

	// Token: 0x0600103E RID: 4158 RVA: 0x0005D6A4 File Offset: 0x0005B8A4
	public void Stop()
	{
		for (int i = 0; i < this.m_Animators.Count; i++)
		{
			this.m_Animators[i].speed = 0f;
		}
	}

	// Token: 0x0600103F RID: 4159 RVA: 0x0005D6E0 File Offset: 0x0005B8E0
	private void GetAnimators(GameObject go)
	{
		Animator[] componentsInChildren = base.GetComponentsInChildren<Animator>();
		if (componentsInChildren != null)
		{
			foreach (Animator animator in componentsInChildren)
			{
				if (!this.m_Animators.Contains(animator))
				{
					this.m_Animators.Add(animator);
				}
			}
		}
		foreach (object obj in go.transform)
		{
			Transform transform = (Transform)obj;
			this.GetAnimators(transform.gameObject);
		}
	}

	// Token: 0x06001040 RID: 4160 RVA: 0x0005D780 File Offset: 0x0005B980
	protected override void OnDisposed()
	{
		base.OnDisposed();
	}

	// Token: 0x04000DA4 RID: 3492
	[SerializeField]
	private List<Animator> m_Animators = new List<Animator>();

	// Token: 0x04000DA5 RID: 3493
	[SerializeField]
	private bool m_IsAuto;
}
