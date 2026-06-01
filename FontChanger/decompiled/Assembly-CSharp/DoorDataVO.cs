using System;
using UnityEngine;

// Token: 0x02000173 RID: 371
[Serializable]
public class DoorDataVO : GameObjectDataVO
{
	// Token: 0x06001112 RID: 4370 RVA: 0x0006211A File Offset: 0x0006031A
	public void UpdateData(bool _isClosed, bool _isLocked, Vector3 rotation)
	{
		this.isClosed = _isClosed;
		this.isLocked = _isLocked;
		this.RotationX = rotation.x;
		this.RotationY = rotation.y;
		this.RotationZ = rotation.z;
	}

	// Token: 0x04001066 RID: 4198
	public bool isClosed;

	// Token: 0x04001067 RID: 4199
	public bool isLocked;
}
