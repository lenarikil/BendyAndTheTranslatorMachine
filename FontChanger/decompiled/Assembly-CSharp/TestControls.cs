using System;
using S13Audio;
using UnityEngine;

// Token: 0x02000045 RID: 69
[RequireComponent(typeof(S13AudioSource))]
public class TestControls : MonoBehaviour
{
	// Token: 0x060002A2 RID: 674 RVA: 0x0000F174 File Offset: 0x0000D374
	private void Awake()
	{
		this._testComponent = base.GetComponent<S13AudioSource>();
		this._controlsRect = new Rect(this.controlsPosition.x, this.controlsPosition.y, 200f, 300f);
		this._buttonRect = new Rect(0f, 20f, 180f, 24f);
	}

	// Token: 0x060002A3 RID: 675 RVA: 0x0000F1D8 File Offset: 0x0000D3D8
	private void OnGUI()
	{
		GUI.BeginGroup(this._controlsRect, "Test Controls");
		this._buttonRect.y = 20f;
		if (GUI.Button(this._buttonRect, "Play"))
		{
			this._testComponent.Play();
		}
		this._buttonRect.y = this._buttonRect.y + this._buttonRect.height;
		if (GUI.Button(this._buttonRect, "Stop"))
		{
			this._testComponent.Stop(false);
		}
		GUI.EndGroup();
	}

	// Token: 0x040001EF RID: 495
	public Vector2 controlsPosition;

	// Token: 0x040001F0 RID: 496
	private S13AudioSource _testComponent;

	// Token: 0x040001F1 RID: 497
	private Rect _controlsRect;

	// Token: 0x040001F2 RID: 498
	private Rect _buttonRect;
}
