using System;
using TMG.Controls;
using TMG.Core;
using UnityEngine;

// Token: 0x0200019F RID: 415
[Serializable]
public class InteractableInputController : TMGAbstractDisposable
{
	// Token: 0x17000159 RID: 345
	// (get) Token: 0x06001217 RID: 4631 RVA: 0x00065BB4 File Offset: 0x00063DB4
	// (set) Token: 0x06001218 RID: 4632 RVA: 0x00065BBC File Offset: 0x00063DBC
	public Interactable Interactable { get; private set; }

	// Token: 0x06001219 RID: 4633 RVA: 0x00065BC5 File Offset: 0x00063DC5
	public void Init()
	{
	}

	// Token: 0x0600121A RID: 4634 RVA: 0x00065BC7 File Offset: 0x00063DC7
	public void UpdateInteraction(Vector3 origin, Vector3 direction)
	{
		if (!this.m_Active)
		{
			return;
		}
		this.UpdateInteraction(origin, direction, this.m_LookDistance);
	}

	// Token: 0x0600121B RID: 4635 RVA: 0x00065BE0 File Offset: 0x00063DE0
	public void UpdateInteraction(Vector3 origin, Vector3 direction, float distance)
	{
		if (!this.m_Active)
		{
			return;
		}
		RaycastHit raycastHit;
		if (!Physics.SphereCast(origin, this.m_SphereCastThickness, direction, out raycastHit, distance, ~this.m_IgnoreLayers))
		{
			this.ExitInteraction();
			return;
		}
		Interactable component = raycastHit.transform.GetComponent<Interactable>();
		if (!component)
		{
			this.ExitInteraction();
			return;
		}
		this.DrawDebugLine(origin, raycastHit.point, Color.yellow);
		if (this.Interactable != component)
		{
			this.ExitInteraction();
		}
		this.Interactable = component;
		if (PlayerInput.InteractOnPressed())
		{
			this.Interact();
			return;
		}
		this.EnterInteraction();
	}

	// Token: 0x0600121C RID: 4636 RVA: 0x00065C79 File Offset: 0x00063E79
	private void Interact()
	{
		if (this.Interactable)
		{
			this.Interactable.Interact();
		}
	}

	// Token: 0x0600121D RID: 4637 RVA: 0x00065C93 File Offset: 0x00063E93
	private void EnterInteraction()
	{
		if (this.Interactable)
		{
			this.Interactable.InteractEnter();
		}
	}

	// Token: 0x0600121E RID: 4638 RVA: 0x00065CAD File Offset: 0x00063EAD
	private void ExitInteraction()
	{
		if (this.Interactable)
		{
			this.Interactable.InteractExit();
			this.Interactable = null;
		}
	}

	// Token: 0x0600121F RID: 4639 RVA: 0x00065CCE File Offset: 0x00063ECE
	private void DrawDebugLine(Vector3 start, Vector3 end, Color color)
	{
	}

	// Token: 0x06001220 RID: 4640 RVA: 0x00065CD0 File Offset: 0x00063ED0
	public void SetActive(bool active)
	{
		this.m_Active = active;
	}

	// Token: 0x06001221 RID: 4641 RVA: 0x00065CD9 File Offset: 0x00063ED9
	private void SetDistance(float distance)
	{
		this.m_LookDistance = distance;
	}

	// Token: 0x06001222 RID: 4642 RVA: 0x00065CE2 File Offset: 0x00063EE2
	protected override void OnDisposed()
	{
		this.Interactable = null;
		base.OnDisposed();
	}

	// Token: 0x04001186 RID: 4486
	[SerializeField]
	private bool m_Active = true;

	// Token: 0x04001187 RID: 4487
	[SerializeField]
	private LayerMask m_IgnoreLayers;

	// Token: 0x04001188 RID: 4488
	[SerializeField]
	private float m_LookDistance = 8f;

	// Token: 0x04001189 RID: 4489
	[SerializeField]
	private float m_SphereCastThickness = 0.1f;

	// Token: 0x0400118A RID: 4490
	[SerializeField]
	private bool DebugLines = true;

	// Token: 0x0400118B RID: 4491
	public bool HasWeapon;
}
