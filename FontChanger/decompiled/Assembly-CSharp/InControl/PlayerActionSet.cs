using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.IO;
using System.Text;
using UnityEngine;

namespace InControl
{
	// Token: 0x020002F5 RID: 757
	public abstract class PlayerActionSet
	{
		// Token: 0x17000319 RID: 793
		// (get) Token: 0x06002093 RID: 8339 RVA: 0x000B6133 File Offset: 0x000B4333
		// (set) Token: 0x06002094 RID: 8340 RVA: 0x000B613B File Offset: 0x000B433B
		public InputDevice Device { get; set; }

		// Token: 0x1700031A RID: 794
		// (get) Token: 0x06002095 RID: 8341 RVA: 0x000B6144 File Offset: 0x000B4344
		// (set) Token: 0x06002096 RID: 8342 RVA: 0x000B614C File Offset: 0x000B434C
		public List<InputDevice> IncludeDevices { get; private set; }

		// Token: 0x1700031B RID: 795
		// (get) Token: 0x06002097 RID: 8343 RVA: 0x000B6155 File Offset: 0x000B4355
		// (set) Token: 0x06002098 RID: 8344 RVA: 0x000B615D File Offset: 0x000B435D
		public List<InputDevice> ExcludeDevices { get; private set; }

		// Token: 0x1700031C RID: 796
		// (get) Token: 0x06002099 RID: 8345 RVA: 0x000B6166 File Offset: 0x000B4366
		// (set) Token: 0x0600209A RID: 8346 RVA: 0x000B616E File Offset: 0x000B436E
		public ReadOnlyCollection<PlayerAction> Actions { get; private set; }

		// Token: 0x1700031D RID: 797
		// (get) Token: 0x0600209B RID: 8347 RVA: 0x000B6177 File Offset: 0x000B4377
		// (set) Token: 0x0600209C RID: 8348 RVA: 0x000B617F File Offset: 0x000B437F
		public ulong UpdateTick { get; protected set; }

		// Token: 0x140000C8 RID: 200
		// (add) Token: 0x0600209D RID: 8349 RVA: 0x000B6188 File Offset: 0x000B4388
		// (remove) Token: 0x0600209E RID: 8350 RVA: 0x000B61C0 File Offset: 0x000B43C0
		public event Action<BindingSourceType> OnLastInputTypeChanged;

		// Token: 0x1700031E RID: 798
		// (get) Token: 0x0600209F RID: 8351 RVA: 0x000B61F5 File Offset: 0x000B43F5
		// (set) Token: 0x060020A0 RID: 8352 RVA: 0x000B61FD File Offset: 0x000B43FD
		public bool Enabled { get; set; }

		// Token: 0x1700031F RID: 799
		// (get) Token: 0x060020A1 RID: 8353 RVA: 0x000B6206 File Offset: 0x000B4406
		// (set) Token: 0x060020A2 RID: 8354 RVA: 0x000B620E File Offset: 0x000B440E
		public bool PreventInputWhileListeningForBinding { get; set; }

		// Token: 0x17000320 RID: 800
		// (get) Token: 0x060020A3 RID: 8355 RVA: 0x000B6217 File Offset: 0x000B4417
		// (set) Token: 0x060020A4 RID: 8356 RVA: 0x000B621F File Offset: 0x000B441F
		public object UserData { get; set; }

		// Token: 0x060020A5 RID: 8357 RVA: 0x000B6228 File Offset: 0x000B4428
		protected PlayerActionSet()
		{
			this.Enabled = true;
			this.PreventInputWhileListeningForBinding = true;
			this.Device = null;
			this.IncludeDevices = new List<InputDevice>();
			this.ExcludeDevices = new List<InputDevice>();
			this.Actions = new ReadOnlyCollection<PlayerAction>(this.actions);
			InputManager.AttachPlayerActionSet(this);
		}

		// Token: 0x060020A6 RID: 8358 RVA: 0x000B62B4 File Offset: 0x000B44B4
		public void Destroy()
		{
			this.OnLastInputTypeChanged = null;
			InputManager.DetachPlayerActionSet(this);
		}

		// Token: 0x060020A7 RID: 8359 RVA: 0x000B62C3 File Offset: 0x000B44C3
		protected PlayerAction CreatePlayerAction(string name)
		{
			return new PlayerAction(name, this);
		}

		// Token: 0x060020A8 RID: 8360 RVA: 0x000B62CC File Offset: 0x000B44CC
		internal void AddPlayerAction(PlayerAction action)
		{
			action.Device = this.FindActiveDevice();
			if (this.actionsByName.ContainsKey(action.Name))
			{
				throw new InControlException("Action '" + action.Name + "' already exists in this set.");
			}
			this.actions.Add(action);
			this.actionsByName.Add(action.Name, action);
		}

		// Token: 0x060020A9 RID: 8361 RVA: 0x000B6334 File Offset: 0x000B4534
		protected PlayerOneAxisAction CreateOneAxisPlayerAction(PlayerAction negativeAction, PlayerAction positiveAction)
		{
			PlayerOneAxisAction playerOneAxisAction = new PlayerOneAxisAction(negativeAction, positiveAction);
			this.oneAxisActions.Add(playerOneAxisAction);
			return playerOneAxisAction;
		}

		// Token: 0x060020AA RID: 8362 RVA: 0x000B6358 File Offset: 0x000B4558
		protected PlayerTwoAxisAction CreateTwoAxisPlayerAction(PlayerAction negativeXAction, PlayerAction positiveXAction, PlayerAction negativeYAction, PlayerAction positiveYAction)
		{
			PlayerTwoAxisAction playerTwoAxisAction = new PlayerTwoAxisAction(negativeXAction, positiveXAction, negativeYAction, positiveYAction);
			this.twoAxisActions.Add(playerTwoAxisAction);
			return playerTwoAxisAction;
		}

		// Token: 0x17000321 RID: 801
		public PlayerAction this[string actionName]
		{
			get
			{
				PlayerAction playerAction;
				if (this.actionsByName.TryGetValue(actionName, out playerAction))
				{
					return playerAction;
				}
				throw new KeyNotFoundException("Action '" + actionName + "' does not exist in this action set.");
			}
		}

		// Token: 0x060020AC RID: 8364 RVA: 0x000B63B4 File Offset: 0x000B45B4
		public PlayerAction GetPlayerActionByName(string actionName)
		{
			PlayerAction playerAction;
			if (this.actionsByName.TryGetValue(actionName, out playerAction))
			{
				return playerAction;
			}
			return null;
		}

		// Token: 0x060020AD RID: 8365 RVA: 0x000B63D4 File Offset: 0x000B45D4
		internal void Update(ulong updateTick, float deltaTime)
		{
			InputDevice inputDevice = this.Device ?? this.FindActiveDevice();
			BindingSourceType bindingSourceType = this.LastInputType;
			ulong num = this.LastInputTypeChangedTick;
			InputDeviceClass inputDeviceClass = this.LastDeviceClass;
			InputDeviceStyle inputDeviceStyle = this.LastDeviceStyle;
			int count = this.actions.Count;
			for (int i = 0; i < count; i++)
			{
				PlayerAction playerAction = this.actions[i];
				playerAction.Update(updateTick, deltaTime, inputDevice);
				if (playerAction.UpdateTick > this.UpdateTick)
				{
					this.UpdateTick = playerAction.UpdateTick;
					this.activeDevice = playerAction.ActiveDevice;
				}
				if (playerAction.LastInputTypeChangedTick > num)
				{
					bindingSourceType = playerAction.LastInputType;
					num = playerAction.LastInputTypeChangedTick;
					inputDeviceClass = playerAction.LastDeviceClass;
					inputDeviceStyle = playerAction.LastDeviceStyle;
				}
			}
			int count2 = this.oneAxisActions.Count;
			for (int j = 0; j < count2; j++)
			{
				this.oneAxisActions[j].Update(updateTick, deltaTime);
			}
			int count3 = this.twoAxisActions.Count;
			for (int k = 0; k < count3; k++)
			{
				this.twoAxisActions[k].Update(updateTick, deltaTime);
			}
			if (num > this.LastInputTypeChangedTick)
			{
				bool flag = bindingSourceType != this.LastInputType;
				this.LastInputType = bindingSourceType;
				this.LastInputTypeChangedTick = num;
				this.LastDeviceClass = inputDeviceClass;
				this.LastDeviceStyle = inputDeviceStyle;
				if (this.OnLastInputTypeChanged != null && flag)
				{
					this.OnLastInputTypeChanged(bindingSourceType);
				}
			}
		}

		// Token: 0x060020AE RID: 8366 RVA: 0x000B654C File Offset: 0x000B474C
		public void Reset()
		{
			int count = this.actions.Count;
			for (int i = 0; i < count; i++)
			{
				this.actions[i].ResetBindings();
			}
		}

		// Token: 0x060020AF RID: 8367 RVA: 0x000B6584 File Offset: 0x000B4784
		private InputDevice FindActiveDevice()
		{
			bool flag = this.IncludeDevices.Count > 0;
			bool flag2 = this.ExcludeDevices.Count > 0;
			if (flag || flag2)
			{
				InputDevice inputDevice = InputDevice.Null;
				int count = InputManager.Devices.Count;
				for (int i = 0; i < count; i++)
				{
					InputDevice inputDevice2 = InputManager.Devices[i];
					if (inputDevice2 != inputDevice && inputDevice2.LastInputAfter(inputDevice) && !inputDevice2.Passive && (!flag2 || !this.ExcludeDevices.Contains(inputDevice2)) && (!flag || this.IncludeDevices.Contains(inputDevice2)))
					{
						inputDevice = inputDevice2;
					}
				}
				return inputDevice;
			}
			return InputManager.ActiveDevice;
		}

		// Token: 0x060020B0 RID: 8368 RVA: 0x000B662C File Offset: 0x000B482C
		public void ClearInputState()
		{
			int count = this.actions.Count;
			for (int i = 0; i < count; i++)
			{
				this.actions[i].ClearInputState();
			}
			int count2 = this.oneAxisActions.Count;
			for (int j = 0; j < count2; j++)
			{
				this.oneAxisActions[j].ClearInputState();
			}
			int count3 = this.twoAxisActions.Count;
			for (int k = 0; k < count3; k++)
			{
				this.twoAxisActions[k].ClearInputState();
			}
		}

		// Token: 0x060020B1 RID: 8369 RVA: 0x000B66C0 File Offset: 0x000B48C0
		public bool HasBinding(BindingSource binding)
		{
			if (binding == null)
			{
				return false;
			}
			int count = this.actions.Count;
			for (int i = 0; i < count; i++)
			{
				if (this.actions[i].HasBinding(binding))
				{
					return true;
				}
			}
			return false;
		}

		// Token: 0x060020B2 RID: 8370 RVA: 0x000B6708 File Offset: 0x000B4908
		public void RemoveBinding(BindingSource binding)
		{
			if (binding == null)
			{
				return;
			}
			int count = this.actions.Count;
			for (int i = 0; i < count; i++)
			{
				this.actions[i].RemoveBinding(binding);
			}
		}

		// Token: 0x17000322 RID: 802
		// (get) Token: 0x060020B3 RID: 8371 RVA: 0x000B6749 File Offset: 0x000B4949
		public bool IsListeningForBinding
		{
			get
			{
				return this.listenWithAction != null;
			}
		}

		// Token: 0x17000323 RID: 803
		// (get) Token: 0x060020B4 RID: 8372 RVA: 0x000B6754 File Offset: 0x000B4954
		// (set) Token: 0x060020B5 RID: 8373 RVA: 0x000B675C File Offset: 0x000B495C
		public BindingListenOptions ListenOptions
		{
			get
			{
				return this.listenOptions;
			}
			set
			{
				this.listenOptions = value ?? new BindingListenOptions();
			}
		}

		// Token: 0x17000324 RID: 804
		// (get) Token: 0x060020B6 RID: 8374 RVA: 0x000B676E File Offset: 0x000B496E
		public InputDevice ActiveDevice
		{
			get
			{
				if (this.activeDevice != null)
				{
					return this.activeDevice;
				}
				return InputDevice.Null;
			}
		}

		// Token: 0x060020B7 RID: 8375 RVA: 0x000B6784 File Offset: 0x000B4984
		public string Save()
		{
			string text;
			using (MemoryStream memoryStream = new MemoryStream())
			{
				using (BinaryWriter binaryWriter = new BinaryWriter(memoryStream, Encoding.UTF8))
				{
					binaryWriter.Write(66);
					binaryWriter.Write(73);
					binaryWriter.Write(78);
					binaryWriter.Write(68);
					binaryWriter.Write(2);
					int count = this.actions.Count;
					binaryWriter.Write(count);
					for (int i = 0; i < count; i++)
					{
						this.actions[i].Save(binaryWriter);
					}
				}
				text = Convert.ToBase64String(memoryStream.ToArray());
			}
			return text;
		}

		// Token: 0x060020B8 RID: 8376 RVA: 0x000B6840 File Offset: 0x000B4A40
		public void Load(string data)
		{
			if (data == null)
			{
				return;
			}
			try
			{
				using (MemoryStream memoryStream = new MemoryStream(Convert.FromBase64String(data)))
				{
					using (BinaryReader binaryReader = new BinaryReader(memoryStream))
					{
						if (binaryReader.ReadUInt32() != 1145981250U)
						{
							throw new Exception("Unknown data format.");
						}
						ushort num = binaryReader.ReadUInt16();
						if (num < 1 || num > 2)
						{
							throw new Exception("Unknown data format version: " + num.ToString());
						}
						int num2 = binaryReader.ReadInt32();
						for (int i = 0; i < num2; i++)
						{
							PlayerAction playerAction;
							if (this.actionsByName.TryGetValue(binaryReader.ReadString(), out playerAction))
							{
								playerAction.Load(binaryReader, num);
							}
						}
					}
				}
			}
			catch (Exception ex)
			{
				Debug.LogError("Provided state could not be loaded:\n" + ex.Message);
				this.Reset();
			}
		}

		// Token: 0x04001BB5 RID: 7093
		public BindingSourceType LastInputType;

		// Token: 0x04001BB7 RID: 7095
		public ulong LastInputTypeChangedTick;

		// Token: 0x04001BB8 RID: 7096
		public InputDeviceClass LastDeviceClass;

		// Token: 0x04001BB9 RID: 7097
		public InputDeviceStyle LastDeviceStyle;

		// Token: 0x04001BBD RID: 7101
		private List<PlayerAction> actions = new List<PlayerAction>();

		// Token: 0x04001BBE RID: 7102
		private List<PlayerOneAxisAction> oneAxisActions = new List<PlayerOneAxisAction>();

		// Token: 0x04001BBF RID: 7103
		private List<PlayerTwoAxisAction> twoAxisActions = new List<PlayerTwoAxisAction>();

		// Token: 0x04001BC0 RID: 7104
		private Dictionary<string, PlayerAction> actionsByName = new Dictionary<string, PlayerAction>();

		// Token: 0x04001BC1 RID: 7105
		private BindingListenOptions listenOptions = new BindingListenOptions();

		// Token: 0x04001BC2 RID: 7106
		internal PlayerAction listenWithAction;

		// Token: 0x04001BC3 RID: 7107
		private InputDevice activeDevice;

		// Token: 0x04001BC4 RID: 7108
		private const ushort currentDataFormatVersion = 2;
	}
}
