using System;
using UnityEngine;

// Token: 0x0200019E RID: 414
public class InteractableGeneric : Interactable
{
	// Token: 0x17000158 RID: 344
	// (get) Token: 0x06001212 RID: 4626 RVA: 0x00065B33 File Offset: 0x00063D33
	// (set) Token: 0x06001213 RID: 4627 RVA: 0x00065B3B File Offset: 0x00063D3B
	public bool isOn { get; private set; }

	// Token: 0x06001214 RID: 4628 RVA: 0x00065B44 File Offset: 0x00063D44
	public override void InitOnComplete()
	{
		base.InitOnComplete();
		if (this.m_Objects.Length != 0)
		{
			this.isOn = this.m_Objects[0].activeSelf;
		}
	}

	// Token: 0x06001215 RID: 4629 RVA: 0x00065B68 File Offset: 0x00063D68
	public override void OnInteract()
	{
		for (int i = 0; i < this.m_Objects.Length; i++)
		{
			GameObject gameObject = this.m_Objects[i];
			this.isOn = !gameObject.activeSelf;
			gameObject.SetActive(this.isOn);
		}
	}

	// Token: 0x04001184 RID: 4484
	[SerializeField]
	private GameObject[] m_Objects;
}
