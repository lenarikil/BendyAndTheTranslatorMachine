using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace ProBuilder2.Common
{
	// Token: 0x02000038 RID: 56
	public class pb_PreferenceDictionary : ScriptableObject, IEnumerable, ISerializationCallbackReceiver, pb_IHasDefault
	{
		// Token: 0x060001AC RID: 428 RVA: 0x00016BF4 File Offset: 0x00014FF4
		public void OnBeforeSerialize()
		{
			this.m_Bool_keys = this.m_Bool.Keys.ToList<string>();
			this.m_Int_keys = this.m_Int.Keys.ToList<string>();
			this.m_Float_keys = this.m_Float.Keys.ToList<string>();
			this.m_String_keys = this.m_String.Keys.ToList<string>();
			this.m_Color_keys = this.m_Color.Keys.ToList<string>();
			this.m_Material_keys = this.m_Material.Keys.ToList<string>();
			this.m_Bool_values = this.m_Bool.Values.ToList<bool>();
			this.m_Int_values = this.m_Int.Values.ToList<int>();
			this.m_Float_values = this.m_Float.Values.ToList<float>();
			this.m_String_values = this.m_String.Values.ToList<string>();
			this.m_Color_values = this.m_Color.Values.ToList<Color>();
			this.m_Material_values = this.m_Material.Values.ToList<Material>();
		}

		// Token: 0x060001AD RID: 429 RVA: 0x00016D0C File Offset: 0x0001510C
		public void OnAfterDeserialize()
		{
			for (int i = 0; i < this.m_Bool_keys.Count; i++)
			{
				this.m_Bool.Add(this.m_Bool_keys[i], this.m_Bool_values[i]);
			}
			for (int j = 0; j < this.m_Int_keys.Count; j++)
			{
				this.m_Int.Add(this.m_Int_keys[j], this.m_Int_values[j]);
			}
			for (int k = 0; k < this.m_Float_keys.Count; k++)
			{
				this.m_Float.Add(this.m_Float_keys[k], this.m_Float_values[k]);
			}
			for (int l = 0; l < this.m_String_keys.Count; l++)
			{
				this.m_String.Add(this.m_String_keys[l], this.m_String_values[l]);
			}
			for (int m = 0; m < this.m_Color_keys.Count; m++)
			{
				this.m_Color.Add(this.m_Color_keys[m], this.m_Color_values[m]);
			}
			for (int n = 0; n < this.m_Material_keys.Count; n++)
			{
				this.m_Material.Add(this.m_Material_keys[n], this.m_Material_values[n]);
			}
		}

		// Token: 0x17000031 RID: 49
		// (get) Token: 0x060001AE RID: 430 RVA: 0x00016E9F File Offset: 0x0001529F
		public int Length
		{
			get
			{
				return 6;
			}
		}

		// Token: 0x060001AF RID: 431 RVA: 0x00016EA2 File Offset: 0x000152A2
		IEnumerator IEnumerable.GetEnumerator()
		{
			return this.GetEnumerator();
		}

		// Token: 0x060001B0 RID: 432 RVA: 0x00016EAA File Offset: 0x000152AA
		public pb_PreferenceDictionaryEnumerator GetEnumerator()
		{
			return new pb_PreferenceDictionaryEnumerator(this);
		}

		// Token: 0x060001B1 RID: 433 RVA: 0x00016EB4 File Offset: 0x000152B4
		public void SetDefaultValues()
		{
			this.m_Bool.Clear();
			this.m_Int.Clear();
			this.m_Float.Clear();
			this.m_String.Clear();
			this.m_Color.Clear();
			this.m_Material.Clear();
		}

		// Token: 0x060001B2 RID: 434 RVA: 0x00016F04 File Offset: 0x00015304
		public bool HasKey(string key)
		{
			return this.m_Bool.ContainsKey(key) || this.m_Int.ContainsKey(key) || this.m_Float.ContainsKey(key) || this.m_String.ContainsKey(key) || this.m_Color.ContainsKey(key) || this.m_Material.ContainsKey(key);
		}

		// Token: 0x060001B3 RID: 435 RVA: 0x00016F78 File Offset: 0x00015378
		public bool HasKey<T>(string key)
		{
			Type typeFromHandle = typeof(T);
			if (typeFromHandle == typeof(int))
			{
				return this.m_Int.ContainsKey(key);
			}
			if (typeFromHandle == typeof(float))
			{
				return this.m_Float.ContainsKey(key);
			}
			if (typeFromHandle == typeof(bool))
			{
				return this.m_Bool.ContainsKey(key);
			}
			if (typeFromHandle == typeof(string))
			{
				return this.m_String.ContainsKey(key);
			}
			if (typeFromHandle == typeof(Color))
			{
				return this.m_Color.ContainsKey(key);
			}
			if (typeFromHandle == typeof(Material))
			{
				return this.m_Material.ContainsKey(key);
			}
			Debug.LogWarning(string.Format("HasKey<{0}>({1}) not valid preference type.", typeof(T).ToString(), key));
			return false;
		}

		// Token: 0x060001B4 RID: 436 RVA: 0x00017060 File Offset: 0x00015460
		public void DeleteKey(string key)
		{
			if (this.m_Bool.ContainsKey(key))
			{
				this.m_Bool.Remove(key);
			}
			if (this.m_Int.ContainsKey(key))
			{
				this.m_Int.Remove(key);
			}
			if (this.m_Float.ContainsKey(key))
			{
				this.m_Float.Remove(key);
			}
			if (this.m_String.ContainsKey(key))
			{
				this.m_String.Remove(key);
			}
			if (this.m_Color.ContainsKey(key))
			{
				this.m_Color.Remove(key);
			}
			if (this.m_Material.ContainsKey(key))
			{
				this.m_Material.Remove(key);
			}
		}

		// Token: 0x060001B5 RID: 437 RVA: 0x00017124 File Offset: 0x00015524
		public T Get<T>(string key, T fallback = default(T))
		{
			Type typeFromHandle = typeof(T);
			if (typeFromHandle == typeof(int))
			{
				if (this.m_Int.ContainsKey(key))
				{
					return (T)((object)this.GetInt(key, 0));
				}
			}
			else if (typeFromHandle == typeof(float))
			{
				if (this.m_Float.ContainsKey(key))
				{
					return (T)((object)this.GetFloat(key, 0f));
				}
			}
			else if (typeFromHandle == typeof(bool))
			{
				if (this.m_Bool.ContainsKey(key))
				{
					return (T)((object)this.GetBool(key, false));
				}
			}
			else if (typeFromHandle == typeof(string))
			{
				if (this.m_String.ContainsKey(key))
				{
					return (T)((object)this.GetString(key, null));
				}
			}
			else if (typeFromHandle == typeof(Color))
			{
				if (this.m_Color.ContainsKey(key))
				{
					return (T)((object)this.GetColor(key, default(Color)));
				}
			}
			else if (typeFromHandle == typeof(Material))
			{
				if (this.m_Material.ContainsKey(key))
				{
					return (T)((object)this.GetMaterial(key, null));
				}
			}
			else
			{
				Debug.LogWarning(string.Format("Get<{0}>({1}) not valid preference type.", typeof(T).ToString(), key));
			}
			return fallback;
		}

		// Token: 0x060001B6 RID: 438 RVA: 0x000172B4 File Offset: 0x000156B4
		public void Set<T>(string key, T value)
		{
			object obj = value;
			if (value is int)
			{
				this.SetInt(key, (int)obj);
			}
			else if (value is float)
			{
				this.SetFloat(key, (float)obj);
			}
			else if (value is bool)
			{
				this.SetBool(key, (bool)obj);
			}
			else if (value is string)
			{
				this.SetString(key, (string)obj);
			}
			else if (value is Color)
			{
				this.SetColor(key, (Color)obj);
			}
			else if (value is Material)
			{
				this.SetMaterial(key, (Material)obj);
			}
			else
			{
				Debug.LogWarning(string.Format("Set<{0}>({1}, {2}) not valid preference type.", typeof(T).ToString(), key, value.ToString()));
			}
		}

		// Token: 0x060001B7 RID: 439 RVA: 0x000173C0 File Offset: 0x000157C0
		public bool GetBool(string key, bool fallback = false)
		{
			bool flag;
			if (this.m_Bool.TryGetValue(key, out flag))
			{
				return flag;
			}
			return fallback;
		}

		// Token: 0x060001B8 RID: 440 RVA: 0x000173E4 File Offset: 0x000157E4
		public int GetInt(string key, int fallback = 0)
		{
			int num;
			if (this.m_Int.TryGetValue(key, out num))
			{
				return num;
			}
			return fallback;
		}

		// Token: 0x060001B9 RID: 441 RVA: 0x00017408 File Offset: 0x00015808
		public float GetFloat(string key, float fallback = 0f)
		{
			float num;
			if (this.m_Float.TryGetValue(key, out num))
			{
				return num;
			}
			return fallback;
		}

		// Token: 0x060001BA RID: 442 RVA: 0x0001742C File Offset: 0x0001582C
		public string GetString(string key, string fallback = null)
		{
			string text;
			if (this.m_String.TryGetValue(key, out text))
			{
				return text;
			}
			return fallback;
		}

		// Token: 0x060001BB RID: 443 RVA: 0x00017450 File Offset: 0x00015850
		public Color GetColor(string key, Color fallback = default(Color))
		{
			Color color;
			if (this.m_Color.TryGetValue(key, out color))
			{
				return color;
			}
			return fallback;
		}

		// Token: 0x060001BC RID: 444 RVA: 0x00017474 File Offset: 0x00015874
		public Material GetMaterial(string key, Material fallback = null)
		{
			Material material;
			if (this.m_Material.TryGetValue(key, out material))
			{
				return material;
			}
			return fallback;
		}

		// Token: 0x060001BD RID: 445 RVA: 0x00017497 File Offset: 0x00015897
		public void SetBool(string key, bool value)
		{
			if (this.m_Bool.ContainsKey(key))
			{
				this.m_Bool[key] = value;
			}
			else
			{
				this.m_Bool.Add(key, value);
			}
		}

		// Token: 0x060001BE RID: 446 RVA: 0x000174C9 File Offset: 0x000158C9
		public void SetInt(string key, int value)
		{
			if (this.m_Int.ContainsKey(key))
			{
				this.m_Int[key] = value;
			}
			else
			{
				this.m_Int.Add(key, value);
			}
		}

		// Token: 0x060001BF RID: 447 RVA: 0x000174FB File Offset: 0x000158FB
		public void SetFloat(string key, float value)
		{
			if (this.m_Float.ContainsKey(key))
			{
				this.m_Float[key] = value;
			}
			else
			{
				this.m_Float.Add(key, value);
			}
		}

		// Token: 0x060001C0 RID: 448 RVA: 0x0001752D File Offset: 0x0001592D
		public void SetString(string key, string value)
		{
			if (this.m_String.ContainsKey(key))
			{
				this.m_String[key] = value;
			}
			else
			{
				this.m_String.Add(key, value);
			}
		}

		// Token: 0x060001C1 RID: 449 RVA: 0x0001755F File Offset: 0x0001595F
		public void SetColor(string key, Color value)
		{
			if (this.m_Color.ContainsKey(key))
			{
				this.m_Color[key] = value;
			}
			else
			{
				this.m_Color.Add(key, value);
			}
		}

		// Token: 0x060001C2 RID: 450 RVA: 0x00017591 File Offset: 0x00015991
		public void SetMaterial(string key, Material value)
		{
			if (this.m_Material.ContainsKey(key))
			{
				this.m_Material[key] = value;
			}
			else
			{
				this.m_Material.Add(key, value);
			}
		}

		// Token: 0x060001C3 RID: 451 RVA: 0x000175C3 File Offset: 0x000159C3
		public Dictionary<string, bool> GetBoolDictionary()
		{
			return this.m_Bool;
		}

		// Token: 0x060001C4 RID: 452 RVA: 0x000175CB File Offset: 0x000159CB
		public Dictionary<string, int> GetIntDictionary()
		{
			return this.m_Int;
		}

		// Token: 0x060001C5 RID: 453 RVA: 0x000175D3 File Offset: 0x000159D3
		public Dictionary<string, float> GetFloatDictionary()
		{
			return this.m_Float;
		}

		// Token: 0x060001C6 RID: 454 RVA: 0x000175DB File Offset: 0x000159DB
		public Dictionary<string, string> GetStringDictionary()
		{
			return this.m_String;
		}

		// Token: 0x060001C7 RID: 455 RVA: 0x000175E3 File Offset: 0x000159E3
		public Dictionary<string, Color> GetColorDictionary()
		{
			return this.m_Color;
		}

		// Token: 0x060001C8 RID: 456 RVA: 0x000175EB File Offset: 0x000159EB
		public Dictionary<string, Material> GetMaterialDictionary()
		{
			return this.m_Material;
		}

		// Token: 0x060001C9 RID: 457 RVA: 0x000175F3 File Offset: 0x000159F3
		public void Clear()
		{
			this.m_Bool.Clear();
			this.m_Int.Clear();
			this.m_Float.Clear();
			this.m_String.Clear();
			this.m_Color.Clear();
		}

		// Token: 0x04000151 RID: 337
		private Dictionary<string, bool> m_Bool = new Dictionary<string, bool>();

		// Token: 0x04000152 RID: 338
		private Dictionary<string, int> m_Int = new Dictionary<string, int>();

		// Token: 0x04000153 RID: 339
		private Dictionary<string, float> m_Float = new Dictionary<string, float>();

		// Token: 0x04000154 RID: 340
		private Dictionary<string, string> m_String = new Dictionary<string, string>();

		// Token: 0x04000155 RID: 341
		private Dictionary<string, Color> m_Color = new Dictionary<string, Color>();

		// Token: 0x04000156 RID: 342
		private Dictionary<string, Material> m_Material = new Dictionary<string, Material>();

		// Token: 0x04000157 RID: 343
		[SerializeField]
		private List<string> m_Bool_keys;

		// Token: 0x04000158 RID: 344
		[SerializeField]
		private List<string> m_Int_keys;

		// Token: 0x04000159 RID: 345
		[SerializeField]
		private List<string> m_Float_keys;

		// Token: 0x0400015A RID: 346
		[SerializeField]
		private List<string> m_String_keys;

		// Token: 0x0400015B RID: 347
		[SerializeField]
		private List<string> m_Color_keys;

		// Token: 0x0400015C RID: 348
		[SerializeField]
		private List<string> m_Material_keys;

		// Token: 0x0400015D RID: 349
		[SerializeField]
		private List<bool> m_Bool_values;

		// Token: 0x0400015E RID: 350
		[SerializeField]
		private List<int> m_Int_values;

		// Token: 0x0400015F RID: 351
		[SerializeField]
		private List<float> m_Float_values;

		// Token: 0x04000160 RID: 352
		[SerializeField]
		private List<string> m_String_values;

		// Token: 0x04000161 RID: 353
		[SerializeField]
		private List<Color> m_Color_values;

		// Token: 0x04000162 RID: 354
		[SerializeField]
		private List<Material> m_Material_values;
	}
}
