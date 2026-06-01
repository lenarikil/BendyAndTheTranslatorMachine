using System;
using TMG.Core;
using UnityEngine;

// Token: 0x02000075 RID: 117
public class CH3AliceButtonController : TMGMonoBehaviour
{
	// Token: 0x1400000A RID: 10
	// (add) Token: 0x060004DD RID: 1245 RVA: 0x0001EAC0 File Offset: 0x0001CCC0
	// (remove) Token: 0x060004DE RID: 1246 RVA: 0x0001EAF8 File Offset: 0x0001CCF8
	public event EventHandler OnPressed;

	// Token: 0x060004DF RID: 1247 RVA: 0x0001EB30 File Offset: 0x0001CD30
	public void Activate()
	{
		this.m_AnimationController.SetTrigger("Activate");
		AnimationClip animationClip = null;
		for (int i = 0; i < this.m_AnimationController.runtimeAnimatorController.animationClips.Length; i++)
		{
			if (this.m_AnimationController.runtimeAnimatorController.animationClips[i].name.Contains("monologue"))
			{
				animationClip = this.m_AnimationController.runtimeAnimatorController.animationClips[i];
			}
		}
		if (animationClip != null)
		{
			animationClip.AddEvent(this.AddEvent("PressButton", 97.13333f));
		}
	}

	// Token: 0x060004E0 RID: 1248 RVA: 0x0001EBC1 File Offset: 0x0001CDC1
	public void PressButton()
	{
		this.OnPressed.Send(this);
	}

	// Token: 0x060004E1 RID: 1249 RVA: 0x0001EBCF File Offset: 0x0001CDCF
	private AnimationEvent AddEvent(string functionName, float time)
	{
		return new AnimationEvent
		{
			functionName = functionName,
			time = time,
			objectReferenceParameter = this
		};
	}

	// Token: 0x060004E2 RID: 1250 RVA: 0x0001EBEB File Offset: 0x0001CDEB
	protected override void OnDisposed()
	{
		base.OnDisposed();
	}

	// Token: 0x04000466 RID: 1126
	[SerializeField]
	private Animator m_AnimationController;
}
