using System;
using UnityEngine;

// Token: 0x0200002F RID: 47
public class UnityPhysicsEventsTrigger : MonoBehaviour
{
	// Token: 0x0600017E RID: 382 RVA: 0x000085E1 File Offset: 0x000067E1
	private void OnTriggerEnter(Collider collider)
	{
		this.OnTriggerEnterEvent.Invoke(collider);
	}

	// Token: 0x0600017F RID: 383 RVA: 0x000085EF File Offset: 0x000067EF
	private void OnTriggerExit(Collider collider)
	{
		this.OnTriggerExitEvent.Invoke(collider);
	}

	// Token: 0x0400010F RID: 271
	public UnityEventCollider OnTriggerEnterEvent;

	// Token: 0x04000110 RID: 272
	public UnityEventCollider OnTriggerExitEvent;
}
