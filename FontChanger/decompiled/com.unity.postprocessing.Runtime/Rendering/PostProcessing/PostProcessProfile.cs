using System;
using System.Collections.Generic;

namespace UnityEngine.Rendering.PostProcessing
{
	// Token: 0x02000084 RID: 132
	public sealed class PostProcessProfile : ScriptableObject
	{
		// Token: 0x06000259 RID: 601 RVA: 0x000118E1 File Offset: 0x0000FAE1
		private void OnEnable()
		{
			this.settings.RemoveAll((PostProcessEffectSettings x) => x == null);
		}

		// Token: 0x0600025A RID: 602 RVA: 0x0001190E File Offset: 0x0000FB0E
		public void Reset()
		{
			this.isDirty = true;
		}

		// Token: 0x0600025B RID: 603 RVA: 0x00011917 File Offset: 0x0000FB17
		public T AddSettings<T>() where T : PostProcessEffectSettings
		{
			return (T)((object)this.AddSettings(typeof(T)));
		}

		// Token: 0x0600025C RID: 604 RVA: 0x00011930 File Offset: 0x0000FB30
		public PostProcessEffectSettings AddSettings(Type type)
		{
			if (this.HasSettings(type))
			{
				throw new InvalidOperationException("Effect already exists in the stack");
			}
			PostProcessEffectSettings postProcessEffectSettings = (PostProcessEffectSettings)ScriptableObject.CreateInstance(type);
			postProcessEffectSettings.hideFlags = HideFlags.HideInHierarchy | HideFlags.HideInInspector;
			postProcessEffectSettings.name = type.Name;
			postProcessEffectSettings.enabled.value = true;
			this.settings.Add(postProcessEffectSettings);
			this.isDirty = true;
			return postProcessEffectSettings;
		}

		// Token: 0x0600025D RID: 605 RVA: 0x00011990 File Offset: 0x0000FB90
		public PostProcessEffectSettings AddSettings(PostProcessEffectSettings effect)
		{
			if (this.HasSettings(this.settings.GetType()))
			{
				throw new InvalidOperationException("Effect already exists in the stack");
			}
			this.settings.Add(effect);
			this.isDirty = true;
			return effect;
		}

		// Token: 0x0600025E RID: 606 RVA: 0x000119C4 File Offset: 0x0000FBC4
		public void RemoveSettings<T>() where T : PostProcessEffectSettings
		{
			this.RemoveSettings(typeof(T));
		}

		// Token: 0x0600025F RID: 607 RVA: 0x000119D8 File Offset: 0x0000FBD8
		public void RemoveSettings(Type type)
		{
			int num = -1;
			for (int i = 0; i < this.settings.Count; i++)
			{
				if (this.settings[i].GetType() == type)
				{
					num = i;
					break;
				}
			}
			if (num < 0)
			{
				throw new InvalidOperationException("Effect doesn't exist in the stack");
			}
			this.settings.RemoveAt(num);
			this.isDirty = true;
		}

		// Token: 0x06000260 RID: 608 RVA: 0x00011A3C File Offset: 0x0000FC3C
		public bool HasSettings<T>() where T : PostProcessEffectSettings
		{
			return this.HasSettings(typeof(T));
		}

		// Token: 0x06000261 RID: 609 RVA: 0x00011A50 File Offset: 0x0000FC50
		public bool HasSettings(Type type)
		{
			using (List<PostProcessEffectSettings>.Enumerator enumerator = this.settings.GetEnumerator())
			{
				while (enumerator.MoveNext())
				{
					if (enumerator.Current.GetType() == type)
					{
						return true;
					}
				}
			}
			return false;
		}

		// Token: 0x06000262 RID: 610 RVA: 0x00011AB0 File Offset: 0x0000FCB0
		public T GetSetting<T>() where T : PostProcessEffectSettings
		{
			foreach (PostProcessEffectSettings postProcessEffectSettings in this.settings)
			{
				if (postProcessEffectSettings is T)
				{
					return postProcessEffectSettings as T;
				}
			}
			return default(T);
		}

		// Token: 0x06000263 RID: 611 RVA: 0x00011B20 File Offset: 0x0000FD20
		public bool TryGetSettings<T>(out T outSetting) where T : PostProcessEffectSettings
		{
			Type typeFromHandle = typeof(T);
			outSetting = default(T);
			foreach (PostProcessEffectSettings postProcessEffectSettings in this.settings)
			{
				if (postProcessEffectSettings.GetType() == typeFromHandle)
				{
					outSetting = (T)((object)postProcessEffectSettings);
					return true;
				}
			}
			return false;
		}

		// Token: 0x040001DA RID: 474
		[Tooltip("A list of all settings & overrides.")]
		public List<PostProcessEffectSettings> settings = new List<PostProcessEffectSettings>();

		// Token: 0x040001DB RID: 475
		[NonSerialized]
		public bool isDirty = true;
	}
}
