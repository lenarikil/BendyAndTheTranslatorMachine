using System;

// Token: 0x020001A6 RID: 422
public interface ISavable
{
	// Token: 0x06001256 RID: 4694
	GameObjectDataVO Save();

	// Token: 0x06001257 RID: 4695
	void Load(GameObjectDataVO dataVO);
}
