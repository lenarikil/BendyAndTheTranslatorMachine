using System;
using System.Collections.ObjectModel;
using System.Linq;
using System.Reflection;

namespace UnityEngine.Rendering.PostProcessing
{
	// Token: 0x0200007F RID: 127
	[Serializable]
	public class PostProcessEffectSettings : ScriptableObject
	{
		// Token: 0x06000218 RID: 536 RVA: 0x0000F628 File Offset: 0x0000D828
		private void OnEnable()
		{
			this.parameters = (from t in base.GetType().GetFields(BindingFlags.Instance | BindingFlags.Public)
				where t.FieldType.IsSubclassOf(typeof(ParameterOverride))
				orderby t.MetadataToken
				select (ParameterOverride)t.GetValue(this)).ToList<ParameterOverride>().AsReadOnly();
			foreach (ParameterOverride parameterOverride in this.parameters)
			{
				parameterOverride.OnEnable();
			}
		}

		// Token: 0x06000219 RID: 537 RVA: 0x0000F6E8 File Offset: 0x0000D8E8
		private void OnDisable()
		{
			if (this.parameters == null)
			{
				return;
			}
			foreach (ParameterOverride parameterOverride in this.parameters)
			{
				parameterOverride.OnDisable();
			}
		}

		// Token: 0x0600021A RID: 538 RVA: 0x0000F73C File Offset: 0x0000D93C
		public void SetAllOverridesTo(bool state, bool excludeEnabled = true)
		{
			foreach (ParameterOverride parameterOverride in this.parameters)
			{
				if (!excludeEnabled || parameterOverride != this.enabled)
				{
					parameterOverride.overrideState = state;
				}
			}
		}

		// Token: 0x0600021B RID: 539 RVA: 0x0000F798 File Offset: 0x0000D998
		public virtual bool IsEnabledAndSupported(PostProcessRenderContext context)
		{
			return this.enabled.value;
		}

		// Token: 0x0600021C RID: 540 RVA: 0x0000F7A8 File Offset: 0x0000D9A8
		public int GetHash()
		{
			int num = 17;
			foreach (ParameterOverride parameterOverride in this.parameters)
			{
				num = num * 23 + parameterOverride.GetHash();
			}
			return num;
		}

		// Token: 0x040001A9 RID: 425
		public bool active = true;

		// Token: 0x040001AA RID: 426
		public BoolParameter enabled = new BoolParameter
		{
			overrideState = true,
			value = false
		};

		// Token: 0x040001AB RID: 427
		internal ReadOnlyCollection<ParameterOverride> parameters;
	}
}
