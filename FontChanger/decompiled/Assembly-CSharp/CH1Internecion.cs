using System;
using DG.Tweening;
using UnityEngine;

// Token: 0x0200004E RID: 78
public class CH1Internecion : BaseController
{
	// Token: 0x06000314 RID: 788 RVA: 0x000125FC File Offset: 0x000107FC
	public override void InitOnComplete()
	{
		base.InitOnComplete();
		string text = "onef";
		string text2 = "our";
		this.m_InternecionStr = "f" + text2 + text + text2;
		bool internecion = this.GetInternecion();
		this.m_Internecion.SetActive(internecion);
		this.m_Primary.SetActive(!internecion);
		if (internecion)
		{
			this.m_StartPosition.SetParent(null);
			this.m_Trigger.OnEnter += this.HandleTriggerOnEnter;
			this.m_Trigger.SetActive(true);
		}
	}

	// Token: 0x06000315 RID: 789 RVA: 0x00012684 File Offset: 0x00010884
	private void HandleTriggerOnEnter(object sender, EventArgs e)
	{
		this.m_Trigger.OnEnter -= this.HandleTriggerOnEnter;
		GameManager.Instance.ShowScreenBlocker(0f, 0f, null);
		Sequence sequence = DOTween.Sequence();
		sequence.InsertCallback(0.1f, delegate
		{
			GameManager.Instance.GameCamera.WeaponCamera.GetComponent<AmplifyPostProcess>().enabled = true;
			GameManager.Instance.Player.GoToAndLookAt(this.m_StartPosition);
			GameManager.Instance.Player.SetLock(true, false);
		});
		sequence.InsertCallback(0.3f, delegate
		{
			GameManager.Instance.Player.SetLock(false, false);
			GameManager.Instance.Player.PlayRespawnEffects();
			GameManager.Instance.HideScreenBlocker(0.11f, 0f, null);
		});
		sequence.OnComplete(delegate
		{
			this.m_Primary.SetActive(true);
			this.m_Internecion.SetActive(false);
			GameManager.Instance.GameData.CurrentSaveFile.Internecions[0] = 1;
			GameManager.Instance.GameDataManager.Save(false, false);
		});
	}

	// Token: 0x06000316 RID: 790 RVA: 0x00012718 File Offset: 0x00010918
	private bool GetInternecion()
	{
		return !GameManager.Instance.GameData.CurrentSaveFile.HasDied && GameManager.Instance.GameData.CurrentSaveFile.Internecions[0] == 0 && GameManager.Instance.GameData.CurrentSaveFile.Internecions[1] == 4 && GameManager.Instance.GameData.CurrentSaveFile.Internecions[2] == 1 && GameManager.Instance.GameData.CurrentSaveFile.Internecions[3] == 4 && GameManager.Instance.GameData.CurrentSaveFile.Internecions[4] == 0 && GameManager.Instance.GameData.CurrentSaveFile.Internecion == this.m_InternecionStr;
	}

	// Token: 0x06000317 RID: 791 RVA: 0x000127E0 File Offset: 0x000109E0
	protected override void OnDisposed()
	{
		if (this.m_Trigger != null)
		{
			this.m_Trigger.OnEnter -= this.HandleTriggerOnEnter;
		}
		base.OnDisposed();
	}

	// Token: 0x0400027C RID: 636
	[SerializeField]
	private GameObject m_Primary;

	// Token: 0x0400027D RID: 637
	[SerializeField]
	private GameObject m_Internecion;

	// Token: 0x0400027E RID: 638
	[SerializeField]
	private EventTrigger m_Trigger;

	// Token: 0x0400027F RID: 639
	[SerializeField]
	private Transform m_StartPosition;

	// Token: 0x04000280 RID: 640
	private string m_InternecionStr = "";
}
