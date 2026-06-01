using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.IO;
using UnityEngine;

namespace InControl
{
	// Token: 0x020002F4 RID: 756
	public class PlayerAction : OneAxisInputControl
	{
		// Token: 0x1700030E RID: 782
		// (get) Token: 0x06002060 RID: 8288 RVA: 0x000B5372 File Offset: 0x000B3572
		// (set) Token: 0x06002061 RID: 8289 RVA: 0x000B537A File Offset: 0x000B357A
		public string Name { get; private set; }

		// Token: 0x1700030F RID: 783
		// (get) Token: 0x06002062 RID: 8290 RVA: 0x000B5383 File Offset: 0x000B3583
		// (set) Token: 0x06002063 RID: 8291 RVA: 0x000B538B File Offset: 0x000B358B
		public PlayerActionSet Owner { get; private set; }

		// Token: 0x140000C6 RID: 198
		// (add) Token: 0x06002064 RID: 8292 RVA: 0x000B5394 File Offset: 0x000B3594
		// (remove) Token: 0x06002065 RID: 8293 RVA: 0x000B53CC File Offset: 0x000B35CC
		public event Action<BindingSourceType> OnLastInputTypeChanged;

		// Token: 0x140000C7 RID: 199
		// (add) Token: 0x06002066 RID: 8294 RVA: 0x000B5404 File Offset: 0x000B3604
		// (remove) Token: 0x06002067 RID: 8295 RVA: 0x000B543C File Offset: 0x000B363C
		public event Action OnBindingsChanged;

		// Token: 0x17000310 RID: 784
		// (get) Token: 0x06002068 RID: 8296 RVA: 0x000B5471 File Offset: 0x000B3671
		// (set) Token: 0x06002069 RID: 8297 RVA: 0x000B5479 File Offset: 0x000B3679
		public object UserData { get; set; }

		// Token: 0x0600206A RID: 8298 RVA: 0x000B5484 File Offset: 0x000B3684
		public PlayerAction(string name, PlayerActionSet owner)
		{
			this.Raw = true;
			this.Name = name;
			this.Owner = owner;
			this.bindings = new ReadOnlyCollection<BindingSource>(this.visibleBindings);
			this.unfilteredBindings = new ReadOnlyCollection<BindingSource>(this.regularBindings);
			owner.AddPlayerAction(this);
		}

		// Token: 0x0600206B RID: 8299 RVA: 0x000B54F8 File Offset: 0x000B36F8
		public void AddDefaultBinding(BindingSource binding)
		{
			if (binding == null)
			{
				return;
			}
			if (binding.BoundTo != null)
			{
				throw new InControlException("Binding source is already bound to action " + binding.BoundTo.Name);
			}
			if (!this.defaultBindings.Contains(binding))
			{
				this.defaultBindings.Add(binding);
				binding.BoundTo = this;
			}
			if (!this.regularBindings.Contains(binding))
			{
				this.regularBindings.Add(binding);
				binding.BoundTo = this;
				if (binding.IsValid)
				{
					this.visibleBindings.Add(binding);
				}
			}
		}

		// Token: 0x0600206C RID: 8300 RVA: 0x000B5588 File Offset: 0x000B3788
		public void AddDefaultBinding(params Key[] keys)
		{
			this.AddDefaultBinding(new KeyBindingSource(keys));
		}

		// Token: 0x0600206D RID: 8301 RVA: 0x000B5596 File Offset: 0x000B3796
		public void AddDefaultBinding(KeyCombo keyCombo)
		{
			this.AddDefaultBinding(new KeyBindingSource(keyCombo));
		}

		// Token: 0x0600206E RID: 8302 RVA: 0x000B55A4 File Offset: 0x000B37A4
		public void AddDefaultBinding(Mouse control)
		{
			this.AddDefaultBinding(new MouseBindingSource(control));
		}

		// Token: 0x0600206F RID: 8303 RVA: 0x000B55B2 File Offset: 0x000B37B2
		public void AddDefaultBinding(InputControlType control)
		{
			this.AddDefaultBinding(new DeviceBindingSource(control));
		}

		// Token: 0x06002070 RID: 8304 RVA: 0x000B55C0 File Offset: 0x000B37C0
		public bool AddBinding(BindingSource binding)
		{
			if (binding == null)
			{
				return false;
			}
			if (binding.BoundTo != null)
			{
				Debug.LogWarning("Binding source is already bound to action " + binding.BoundTo.Name);
				return false;
			}
			if (this.regularBindings.Contains(binding))
			{
				return false;
			}
			this.regularBindings.Add(binding);
			binding.BoundTo = this;
			if (binding.IsValid)
			{
				this.visibleBindings.Add(binding);
			}
			this.triggerBindingChanged = true;
			return true;
		}

		// Token: 0x06002071 RID: 8305 RVA: 0x000B563C File Offset: 0x000B383C
		public bool InsertBindingAt(int index, BindingSource binding)
		{
			if (index < 0 || index > this.visibleBindings.Count)
			{
				throw new InControlException("Index is out of range for bindings on this action.");
			}
			if (index == this.visibleBindings.Count)
			{
				return this.AddBinding(binding);
			}
			if (binding == null)
			{
				return false;
			}
			if (binding.BoundTo != null)
			{
				Debug.LogWarning("Binding source is already bound to action " + binding.BoundTo.Name);
				return false;
			}
			if (this.regularBindings.Contains(binding))
			{
				return false;
			}
			int num = ((index == 0) ? 0 : this.regularBindings.IndexOf(this.visibleBindings[index]));
			this.regularBindings.Insert(num, binding);
			binding.BoundTo = this;
			if (binding.IsValid)
			{
				this.visibleBindings.Insert(index, binding);
			}
			this.triggerBindingChanged = true;
			return true;
		}

		// Token: 0x06002072 RID: 8306 RVA: 0x000B570C File Offset: 0x000B390C
		public bool ReplaceBinding(BindingSource findBinding, BindingSource withBinding)
		{
			if (findBinding == null || withBinding == null)
			{
				return false;
			}
			if (withBinding.BoundTo != null)
			{
				Debug.LogWarning("Binding source is already bound to action " + withBinding.BoundTo.Name);
				return false;
			}
			int num = this.regularBindings.IndexOf(findBinding);
			if (num < 0)
			{
				Debug.LogWarning("Binding source to replace is not present in this action.");
				return false;
			}
			findBinding.BoundTo = null;
			this.regularBindings[num] = withBinding;
			withBinding.BoundTo = this;
			num = this.visibleBindings.IndexOf(findBinding);
			if (num >= 0)
			{
				this.visibleBindings[num] = withBinding;
			}
			this.triggerBindingChanged = true;
			return true;
		}

		// Token: 0x06002073 RID: 8307 RVA: 0x000B57B0 File Offset: 0x000B39B0
		public bool HasBinding(BindingSource binding)
		{
			if (binding == null)
			{
				return false;
			}
			BindingSource bindingSource = this.FindBinding(binding);
			return !(bindingSource == null) && bindingSource.BoundTo == this;
		}

		// Token: 0x06002074 RID: 8308 RVA: 0x000B57E4 File Offset: 0x000B39E4
		public BindingSource FindBinding(BindingSource binding)
		{
			if (binding == null)
			{
				return null;
			}
			int num = this.regularBindings.IndexOf(binding);
			if (num >= 0)
			{
				return this.regularBindings[num];
			}
			return null;
		}

		// Token: 0x06002075 RID: 8309 RVA: 0x000B581C File Offset: 0x000B3A1C
		private void HardRemoveBinding(BindingSource binding)
		{
			if (binding == null)
			{
				return;
			}
			int num = this.regularBindings.IndexOf(binding);
			if (num >= 0)
			{
				BindingSource bindingSource = this.regularBindings[num];
				if (bindingSource.BoundTo == this)
				{
					bindingSource.BoundTo = null;
					this.regularBindings.RemoveAt(num);
					this.UpdateVisibleBindings();
					this.triggerBindingChanged = true;
				}
			}
		}

		// Token: 0x06002076 RID: 8310 RVA: 0x000B587C File Offset: 0x000B3A7C
		public void RemoveBinding(BindingSource binding)
		{
			BindingSource bindingSource = this.FindBinding(binding);
			if (bindingSource != null && bindingSource.BoundTo == this)
			{
				bindingSource.BoundTo = null;
				this.triggerBindingChanged = true;
			}
		}

		// Token: 0x06002077 RID: 8311 RVA: 0x000B58B1 File Offset: 0x000B3AB1
		public void RemoveBindingAt(int index)
		{
			if (index < 0 || index >= this.regularBindings.Count)
			{
				throw new InControlException("Index is out of range for bindings on this action.");
			}
			this.regularBindings[index].BoundTo = null;
			this.triggerBindingChanged = true;
		}

		// Token: 0x06002078 RID: 8312 RVA: 0x000B58EC File Offset: 0x000B3AEC
		private int CountBindingsOfType(BindingSourceType bindingSourceType)
		{
			int num = 0;
			int count = this.regularBindings.Count;
			for (int i = 0; i < count; i++)
			{
				BindingSource bindingSource = this.regularBindings[i];
				if (bindingSource.BoundTo == this && bindingSource.BindingSourceType == bindingSourceType)
				{
					num++;
				}
			}
			return num;
		}

		// Token: 0x06002079 RID: 8313 RVA: 0x000B5938 File Offset: 0x000B3B38
		private void RemoveFirstBindingOfType(BindingSourceType bindingSourceType)
		{
			int count = this.regularBindings.Count;
			for (int i = 0; i < count; i++)
			{
				BindingSource bindingSource = this.regularBindings[i];
				if (bindingSource.BoundTo == this && bindingSource.BindingSourceType == bindingSourceType)
				{
					bindingSource.BoundTo = null;
					this.regularBindings.RemoveAt(i);
					this.triggerBindingChanged = true;
					return;
				}
			}
		}

		// Token: 0x0600207A RID: 8314 RVA: 0x000B5998 File Offset: 0x000B3B98
		private int IndexOfFirstInvalidBinding()
		{
			int count = this.regularBindings.Count;
			for (int i = 0; i < count; i++)
			{
				if (!this.regularBindings[i].IsValid)
				{
					return i;
				}
			}
			return -1;
		}

		// Token: 0x0600207B RID: 8315 RVA: 0x000B59D4 File Offset: 0x000B3BD4
		public void ClearBindings()
		{
			int count = this.regularBindings.Count;
			for (int i = 0; i < count; i++)
			{
				this.regularBindings[i].BoundTo = null;
			}
			this.regularBindings.Clear();
			this.visibleBindings.Clear();
			this.triggerBindingChanged = true;
		}

		// Token: 0x0600207C RID: 8316 RVA: 0x000B5A28 File Offset: 0x000B3C28
		public void ResetBindings()
		{
			this.ClearBindings();
			this.regularBindings.AddRange(this.defaultBindings);
			int count = this.regularBindings.Count;
			for (int i = 0; i < count; i++)
			{
				BindingSource bindingSource = this.regularBindings[i];
				bindingSource.BoundTo = this;
				if (bindingSource.IsValid)
				{
					this.visibleBindings.Add(bindingSource);
				}
			}
			this.triggerBindingChanged = true;
		}

		// Token: 0x0600207D RID: 8317 RVA: 0x000B5A93 File Offset: 0x000B3C93
		public void ListenForBinding()
		{
			this.ListenForBindingReplacing(null);
		}

		// Token: 0x0600207E RID: 8318 RVA: 0x000B5A9C File Offset: 0x000B3C9C
		public void ListenForBindingReplacing(BindingSource binding)
		{
			(this.ListenOptions ?? this.Owner.ListenOptions).ReplaceBinding = binding;
			this.Owner.listenWithAction = this;
			int num = PlayerAction.bindingSourceListeners.Length;
			for (int i = 0; i < num; i++)
			{
				PlayerAction.bindingSourceListeners[i].Reset();
			}
		}

		// Token: 0x0600207F RID: 8319 RVA: 0x000B5AF0 File Offset: 0x000B3CF0
		public void StopListeningForBinding()
		{
			if (this.IsListeningForBinding)
			{
				this.Owner.listenWithAction = null;
				this.triggerBindingEnded = true;
			}
		}

		// Token: 0x17000311 RID: 785
		// (get) Token: 0x06002080 RID: 8320 RVA: 0x000B5B0D File Offset: 0x000B3D0D
		public bool IsListeningForBinding
		{
			get
			{
				return this.Owner.listenWithAction == this;
			}
		}

		// Token: 0x17000312 RID: 786
		// (get) Token: 0x06002081 RID: 8321 RVA: 0x000B5B1D File Offset: 0x000B3D1D
		public ReadOnlyCollection<BindingSource> Bindings
		{
			get
			{
				return this.bindings;
			}
		}

		// Token: 0x17000313 RID: 787
		// (get) Token: 0x06002082 RID: 8322 RVA: 0x000B5B25 File Offset: 0x000B3D25
		public ReadOnlyCollection<BindingSource> UnfilteredBindings
		{
			get
			{
				return this.unfilteredBindings;
			}
		}

		// Token: 0x06002083 RID: 8323 RVA: 0x000B5B30 File Offset: 0x000B3D30
		private void RemoveOrphanedBindings()
		{
			for (int i = this.regularBindings.Count - 1; i >= 0; i--)
			{
				if (this.regularBindings[i].BoundTo != this)
				{
					this.regularBindings.RemoveAt(i);
				}
			}
		}

		// Token: 0x06002084 RID: 8324 RVA: 0x000B5B78 File Offset: 0x000B3D78
		internal void Update(ulong updateTick, float deltaTime, InputDevice device)
		{
			this.Device = device;
			this.UpdateBindings(updateTick, deltaTime);
			if (this.triggerBindingChanged)
			{
				if (this.OnBindingsChanged != null)
				{
					this.OnBindingsChanged();
				}
				this.triggerBindingChanged = false;
			}
			if (this.triggerBindingEnded)
			{
				(this.ListenOptions ?? this.Owner.ListenOptions).CallOnBindingEnded(this);
				this.triggerBindingEnded = false;
			}
			this.DetectBindings();
		}

		// Token: 0x06002085 RID: 8325 RVA: 0x000B5BE8 File Offset: 0x000B3DE8
		private void UpdateBindings(ulong updateTick, float deltaTime)
		{
			bool flag = this.IsListeningForBinding || (this.Owner.IsListeningForBinding && this.Owner.PreventInputWhileListeningForBinding);
			BindingSourceType bindingSourceType = this.LastInputType;
			ulong num = this.LastInputTypeChangedTick;
			ulong updateTick2 = base.UpdateTick;
			InputDeviceClass inputDeviceClass = this.LastDeviceClass;
			InputDeviceStyle inputDeviceStyle = this.LastDeviceStyle;
			int count = this.regularBindings.Count;
			for (int i = count - 1; i >= 0; i--)
			{
				BindingSource bindingSource = this.regularBindings[i];
				if (bindingSource.BoundTo != this)
				{
					this.regularBindings.RemoveAt(i);
					this.visibleBindings.Remove(bindingSource);
					this.triggerBindingChanged = true;
				}
				else if (!flag)
				{
					float value = bindingSource.GetValue(this.Device);
					if (base.UpdateWithValue(value, updateTick, deltaTime))
					{
						bindingSourceType = bindingSource.BindingSourceType;
						num = updateTick;
						inputDeviceClass = bindingSource.DeviceClass;
						inputDeviceStyle = bindingSource.DeviceStyle;
					}
				}
			}
			if (flag || count == 0)
			{
				base.UpdateWithValue(0f, updateTick, deltaTime);
			}
			base.Commit();
			this.Enabled = this.Owner.Enabled;
			if (num > this.LastInputTypeChangedTick && (bindingSourceType != BindingSourceType.MouseBindingSource || Utility.Abs(base.LastValue - base.Value) >= MouseBindingSource.JitterThreshold))
			{
				bool flag2 = bindingSourceType != this.LastInputType;
				this.LastInputType = bindingSourceType;
				this.LastInputTypeChangedTick = num;
				this.LastDeviceClass = inputDeviceClass;
				this.LastDeviceStyle = inputDeviceStyle;
				if (this.OnLastInputTypeChanged != null && flag2)
				{
					this.OnLastInputTypeChanged(bindingSourceType);
				}
			}
			if (base.UpdateTick > updateTick2)
			{
				this.activeDevice = (this.LastInputTypeIsDevice ? this.Device : null);
			}
		}

		// Token: 0x06002086 RID: 8326 RVA: 0x000B5D94 File Offset: 0x000B3F94
		private void DetectBindings()
		{
			if (this.IsListeningForBinding)
			{
				BindingSource bindingSource = null;
				BindingListenOptions bindingListenOptions = this.ListenOptions ?? this.Owner.ListenOptions;
				int num = PlayerAction.bindingSourceListeners.Length;
				for (int i = 0; i < num; i++)
				{
					bindingSource = PlayerAction.bindingSourceListeners[i].Listen(bindingListenOptions, this.device);
					if (bindingSource != null)
					{
						break;
					}
				}
				if (bindingSource == null)
				{
					return;
				}
				if (!bindingListenOptions.CallOnBindingFound(this, bindingSource))
				{
					return;
				}
				if (this.HasBinding(bindingSource))
				{
					if (bindingListenOptions.RejectRedundantBindings)
					{
						bindingListenOptions.CallOnBindingRejected(this, bindingSource, BindingSourceRejectionType.DuplicateBindingOnActionSet);
						return;
					}
					this.StopListeningForBinding();
					bindingListenOptions.CallOnBindingAdded(this, bindingSource);
					return;
				}
				else
				{
					if (bindingListenOptions.UnsetDuplicateBindingsOnSet)
					{
						int count = this.Owner.Actions.Count;
						for (int j = 0; j < count; j++)
						{
							this.Owner.Actions[j].HardRemoveBinding(bindingSource);
						}
					}
					if (!bindingListenOptions.AllowDuplicateBindingsPerSet && this.Owner.HasBinding(bindingSource))
					{
						bindingListenOptions.CallOnBindingRejected(this, bindingSource, BindingSourceRejectionType.DuplicateBindingOnActionSet);
						return;
					}
					this.StopListeningForBinding();
					if (bindingListenOptions.ReplaceBinding == null)
					{
						if (bindingListenOptions.MaxAllowedBindingsPerType > 0U)
						{
							while ((long)this.CountBindingsOfType(bindingSource.BindingSourceType) >= (long)((ulong)bindingListenOptions.MaxAllowedBindingsPerType))
							{
								this.RemoveFirstBindingOfType(bindingSource.BindingSourceType);
							}
						}
						else if (bindingListenOptions.MaxAllowedBindings > 0U)
						{
							while ((long)this.regularBindings.Count >= (long)((ulong)bindingListenOptions.MaxAllowedBindings))
							{
								int num2 = Mathf.Max(0, this.IndexOfFirstInvalidBinding());
								this.regularBindings.RemoveAt(num2);
								this.triggerBindingChanged = true;
							}
						}
						this.AddBinding(bindingSource);
					}
					else
					{
						this.ReplaceBinding(bindingListenOptions.ReplaceBinding, bindingSource);
					}
					this.UpdateVisibleBindings();
					bindingListenOptions.CallOnBindingAdded(this, bindingSource);
				}
			}
		}

		// Token: 0x06002087 RID: 8327 RVA: 0x000B5F44 File Offset: 0x000B4144
		private void UpdateVisibleBindings()
		{
			this.visibleBindings.Clear();
			int count = this.regularBindings.Count;
			for (int i = 0; i < count; i++)
			{
				BindingSource bindingSource = this.regularBindings[i];
				if (bindingSource.IsValid)
				{
					this.visibleBindings.Add(bindingSource);
				}
			}
		}

		// Token: 0x17000314 RID: 788
		// (get) Token: 0x06002088 RID: 8328 RVA: 0x000B5F95 File Offset: 0x000B4195
		// (set) Token: 0x06002089 RID: 8329 RVA: 0x000B5FBC File Offset: 0x000B41BC
		internal InputDevice Device
		{
			get
			{
				if (this.device == null)
				{
					this.device = this.Owner.Device;
					this.UpdateVisibleBindings();
				}
				return this.device;
			}
			set
			{
				if (this.device != value)
				{
					this.device = value;
					this.UpdateVisibleBindings();
				}
			}
		}

		// Token: 0x17000315 RID: 789
		// (get) Token: 0x0600208A RID: 8330 RVA: 0x000B5FD4 File Offset: 0x000B41D4
		public InputDevice ActiveDevice
		{
			get
			{
				return this.activeDevice ?? InputDevice.Null;
			}
		}

		// Token: 0x17000316 RID: 790
		// (get) Token: 0x0600208B RID: 8331 RVA: 0x000B5FE5 File Offset: 0x000B41E5
		private bool LastInputTypeIsDevice
		{
			get
			{
				return this.LastInputType == BindingSourceType.DeviceBindingSource || this.LastInputType == BindingSourceType.UnknownDeviceBindingSource;
			}
		}

		// Token: 0x17000317 RID: 791
		// (get) Token: 0x0600208C RID: 8332 RVA: 0x000B5FFB File Offset: 0x000B41FB
		// (set) Token: 0x0600208D RID: 8333 RVA: 0x000B6002 File Offset: 0x000B4202
		[Obsolete("Please set this property on device controls directly. It does nothing here.")]
		public new float LowerDeadZone
		{
			get
			{
				return 0f;
			}
			set
			{
			}
		}

		// Token: 0x17000318 RID: 792
		// (get) Token: 0x0600208E RID: 8334 RVA: 0x000B6004 File Offset: 0x000B4204
		// (set) Token: 0x0600208F RID: 8335 RVA: 0x000B600B File Offset: 0x000B420B
		[Obsolete("Please set this property on device controls directly. It does nothing here.")]
		public new float UpperDeadZone
		{
			get
			{
				return 0f;
			}
			set
			{
			}
		}

		// Token: 0x06002090 RID: 8336 RVA: 0x000B6010 File Offset: 0x000B4210
		internal void Load(BinaryReader reader, ushort dataFormatVersion)
		{
			this.ClearBindings();
			int num = reader.ReadInt32();
			int i = 0;
			while (i < num)
			{
				BindingSourceType bindingSourceType = (BindingSourceType)reader.ReadInt32();
				BindingSource bindingSource;
				switch (bindingSourceType)
				{
				case BindingSourceType.None:
					IL_0081:
					i++;
					continue;
				case BindingSourceType.DeviceBindingSource:
					bindingSource = new DeviceBindingSource();
					break;
				case BindingSourceType.KeyBindingSource:
					bindingSource = new KeyBindingSource();
					break;
				case BindingSourceType.MouseBindingSource:
					bindingSource = new MouseBindingSource();
					break;
				case BindingSourceType.UnknownDeviceBindingSource:
					bindingSource = new UnknownDeviceBindingSource();
					break;
				default:
					throw new InControlException("Don't know how to load BindingSourceType: " + bindingSourceType.ToString());
				}
				bindingSource.Load(reader, dataFormatVersion);
				this.AddBinding(bindingSource);
				goto IL_0081;
			}
		}

		// Token: 0x06002091 RID: 8337 RVA: 0x000B60A8 File Offset: 0x000B42A8
		internal void Save(BinaryWriter writer)
		{
			this.RemoveOrphanedBindings();
			writer.Write(this.Name);
			int count = this.regularBindings.Count;
			writer.Write(count);
			for (int i = 0; i < count; i++)
			{
				BindingSource bindingSource = this.regularBindings[i];
				writer.Write((int)bindingSource.BindingSourceType);
				bindingSource.Save(writer);
			}
		}

		// Token: 0x04001B9E RID: 7070
		public BindingListenOptions ListenOptions;

		// Token: 0x04001B9F RID: 7071
		public BindingSourceType LastInputType;

		// Token: 0x04001BA1 RID: 7073
		public ulong LastInputTypeChangedTick;

		// Token: 0x04001BA2 RID: 7074
		public InputDeviceClass LastDeviceClass;

		// Token: 0x04001BA3 RID: 7075
		public InputDeviceStyle LastDeviceStyle;

		// Token: 0x04001BA6 RID: 7078
		private readonly List<BindingSource> defaultBindings = new List<BindingSource>();

		// Token: 0x04001BA7 RID: 7079
		private readonly List<BindingSource> regularBindings = new List<BindingSource>();

		// Token: 0x04001BA8 RID: 7080
		private readonly List<BindingSource> visibleBindings = new List<BindingSource>();

		// Token: 0x04001BA9 RID: 7081
		private readonly ReadOnlyCollection<BindingSource> bindings;

		// Token: 0x04001BAA RID: 7082
		private readonly ReadOnlyCollection<BindingSource> unfilteredBindings;

		// Token: 0x04001BAB RID: 7083
		private static readonly BindingSourceListener[] bindingSourceListeners = new BindingSourceListener[]
		{
			new DeviceBindingSourceListener(),
			new UnknownDeviceBindingSourceListener(),
			new KeyBindingSourceListener(),
			new MouseBindingSourceListener()
		};

		// Token: 0x04001BAC RID: 7084
		private bool triggerBindingEnded;

		// Token: 0x04001BAD RID: 7085
		private bool triggerBindingChanged;

		// Token: 0x04001BAE RID: 7086
		private InputDevice device;

		// Token: 0x04001BAF RID: 7087
		private InputDevice activeDevice;
	}
}
