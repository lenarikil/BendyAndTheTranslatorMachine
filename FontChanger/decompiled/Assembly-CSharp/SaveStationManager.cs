using System;
using System.Collections.Generic;
using TMG.Core;
using UnityEngine;

// Token: 0x02000163 RID: 355
public class SaveStationManager : TMGAbstractDisposable
{
	// Token: 0x17000145 RID: 325
	// (get) Token: 0x060010FD RID: 4349 RVA: 0x00060C5B File Offset: 0x0005EE5B
	// (set) Token: 0x060010FE RID: 4350 RVA: 0x00060C63 File Offset: 0x0005EE63
	public List<SaveStation> SaveStations { get; private set; }

	// Token: 0x060010FF RID: 4351 RVA: 0x00060C6C File Offset: 0x0005EE6C
	public void Initialize()
	{
		this.ClearSaveStations();
		SaveStation[] array = Object.FindObjectsOfType<SaveStation>();
		for (int i = 0; i < array.Length; i++)
		{
			this.SaveStations.Add(array[i]);
		}
	}

	// Token: 0x06001100 RID: 4352 RVA: 0x00060CA4 File Offset: 0x0005EEA4
	public void DisableSaving()
	{
		for (int i = 0; i < this.SaveStations.Count; i++)
		{
			this.SaveStations[i].DisableSaving();
		}
	}

	// Token: 0x06001101 RID: 4353 RVA: 0x00060CD8 File Offset: 0x0005EED8
	public void EnableSaving()
	{
		for (int i = 0; i < this.SaveStations.Count; i++)
		{
			this.SaveStations[i].EnableSaving();
		}
	}

	// Token: 0x06001102 RID: 4354 RVA: 0x00060D0C File Offset: 0x0005EF0C
	private void ClearSaveStations()
	{
		if (this.SaveStations != null)
		{
			this.SaveStations.Clear();
			this.SaveStations = null;
		}
		this.SaveStations = new List<SaveStation>();
	}

	// Token: 0x06001103 RID: 4355 RVA: 0x00060D33 File Offset: 0x0005EF33
	protected override void OnDisposed()
	{
		this.ClearSaveStations();
		base.OnDisposed();
	}
}
