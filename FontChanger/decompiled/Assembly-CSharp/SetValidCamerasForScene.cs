using System;
using System.Collections.Generic;
using UnityEngine;

// Token: 0x02000021 RID: 33
public class SetValidCamerasForScene : MonoBehaviour
{
	// Token: 0x0600012E RID: 302 RVA: 0x00006F5B File Offset: 0x0000515B
	private void Start()
	{
		if (this.m_ExecuteOnStart)
		{
			this.Execute();
		}
	}

	// Token: 0x0600012F RID: 303 RVA: 0x00006F6B File Offset: 0x0000516B
	private void OnValidate()
	{
		this.Execute();
	}

	// Token: 0x06000130 RID: 304 RVA: 0x00006F74 File Offset: 0x00005174
	public void Execute()
	{
		if (this.m_ClearCameraList)
		{
			DynamicDecals.validCameras.Clear();
		}
		foreach (Camera camera in this.m_CamerasToAdd)
		{
			DynamicDecals.validCameras.Add(camera);
		}
		foreach (Camera camera2 in this.m_CamerasToRemove)
		{
			do
			{
				DynamicDecals.validCameras.Remove(camera2);
			}
			while (DynamicDecals.validCameras.Contains(camera2));
		}
	}

	// Token: 0x040000EB RID: 235
	[SerializeField]
	private bool m_ExecuteOnStart = true;

	// Token: 0x040000EC RID: 236
	[SerializeField]
	private bool m_ClearCameraList = true;

	// Token: 0x040000ED RID: 237
	[SerializeField]
	private List<Camera> m_CamerasToAdd = new List<Camera>();

	// Token: 0x040000EE RID: 238
	[SerializeField]
	private List<Camera> m_CamerasToRemove = new List<Camera>();
}
