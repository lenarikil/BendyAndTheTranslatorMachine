using System;
using System.Collections.Generic;
using UnityEngine;

namespace S13Audio
{
	// Token: 0x0200025E RID: 606
	public class S13SoundBank : MonoBehaviour
	{
		// Token: 0x170001BA RID: 442
		public S13AudioSource this[string soundId]
		{
			get
			{
				S13AudioSource s13AudioSource = null;
				if (this._data.ContainsKey(soundId))
				{
					s13AudioSource = this._data[soundId];
				}
				return s13AudioSource;
			}
		}

		// Token: 0x170001BB RID: 443
		// (get) Token: 0x06001A70 RID: 6768 RVA: 0x00087C7B File Offset: 0x00085E7B
		public Dictionary<string, S13AudioSource>.KeyCollection SoundIDs
		{
			get
			{
				return this._data.Keys;
			}
		}

		// Token: 0x06001A71 RID: 6769 RVA: 0x00087C88 File Offset: 0x00085E88
		private void Awake()
		{
			int num = 0;
			num += this.RegisterSounds(this.sounds);
			num += this.RegisterSounds(base.GetComponentsInChildren<S13AudioSource>());
			Debug.Log(base.name + ": Initialized sound bank with " + num.ToString() + " sounds.");
		}

		// Token: 0x06001A72 RID: 6770 RVA: 0x00087CD6 File Offset: 0x00085ED6
		public void RemoveSoundFromBank(string soundIdToRemove)
		{
			this._data.Remove(soundIdToRemove);
		}

		// Token: 0x06001A73 RID: 6771 RVA: 0x00087CE8 File Offset: 0x00085EE8
		private int RegisterSounds(S13AudioSource[] sounds)
		{
			int num = 0;
			foreach (S13AudioSource s13AudioSource in sounds)
			{
				if (!this._data.ContainsKey(s13AudioSource.name))
				{
					this._data.Add(s13AudioSource.name, s13AudioSource);
					num++;
				}
				else
				{
					Debug.LogError(base.name + ": A sound with the name '" + s13AudioSource.name + "' already exists; sound was not added to the sound bank.");
				}
			}
			return num;
		}

		// Token: 0x0400168D RID: 5773
		public string soundBankId;

		// Token: 0x0400168E RID: 5774
		public S13AudioSource[] sounds;

		// Token: 0x0400168F RID: 5775
		private Dictionary<string, S13AudioSource> _data = new Dictionary<string, S13AudioSource>();
	}
}
