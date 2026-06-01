using System;
using System.Collections.Generic;
using UnityEngine;

namespace ProBuilder2.Common
{
	// Token: 0x0200003D RID: 61
	public class pb_Shortcut
	{
		// Token: 0x060001FA RID: 506 RVA: 0x0001C2FF File Offset: 0x0001A6FF
		public pb_Shortcut(string a, string d, KeyCode k, EventModifiers e)
		{
			this.action = a;
			this.description = d;
			this.key = k;
			this.eventModifiers = e;
		}

		// Token: 0x060001FB RID: 507 RVA: 0x0001C324 File Offset: 0x0001A724
		public pb_Shortcut(string str)
		{
			try
			{
				string[] array = str.Split(new char[] { '-' });
				this.action = array[0];
				this.description = array[1];
				int num;
				if (int.TryParse(array[2], out num))
				{
					this.key = (KeyCode)num;
				}
				if (int.TryParse(array[3], out num))
				{
					this.eventModifiers = (EventModifiers)num;
				}
			}
			catch
			{
				Debug.LogWarning("Failed parsing shortcut: " + str);
			}
		}

		// Token: 0x060001FC RID: 508 RVA: 0x0001C3B4 File Offset: 0x0001A7B4
		public bool Matches(KeyCode key, EventModifiers modifiers)
		{
			return this.key == key && this.eventModifiers == modifiers;
		}

		// Token: 0x060001FD RID: 509 RVA: 0x0001C3D0 File Offset: 0x0001A7D0
		public static int IndexOf(pb_Shortcut[] shortcuts, KeyCode k, EventModifiers e)
		{
			for (int i = 0; i < shortcuts.Length; i++)
			{
				if (shortcuts[i].key == k && shortcuts[i].eventModifiers == e)
				{
					return i;
				}
			}
			return -1;
		}

		// Token: 0x060001FE RID: 510 RVA: 0x0001C410 File Offset: 0x0001A810
		public static IEnumerable<pb_Shortcut> DefaultShortcuts()
		{
			return new List<pb_Shortcut>
			{
				new pb_Shortcut("Escape", "Top Level", KeyCode.Escape, EventModifiers.None),
				new pb_Shortcut("Toggle Geometry Mode", "Geometry Level", KeyCode.G, EventModifiers.None),
				new pb_Shortcut("Toggle Selection Mode", "Toggle Selection Mode.  If Toggle Mode Shortcuts is disabled, this shortcut does not apply.", KeyCode.H, EventModifiers.None),
				new pb_Shortcut("Set Trigger", "Sets all selected objects to entity type Trigger.", KeyCode.T, EventModifiers.None),
				new pb_Shortcut("Set Occluder", "Sets all selected objects to entity type Occluder.", KeyCode.O, EventModifiers.None),
				new pb_Shortcut("Set Collider", "Sets all selected objects to entity type Collider.", KeyCode.C, EventModifiers.None),
				new pb_Shortcut("Set Mover", "Sets all selected objects to entity type Mover.", KeyCode.M, EventModifiers.None),
				new pb_Shortcut("Set Detail", "Sets all selected objects to entity type Brush.", KeyCode.B, EventModifiers.None),
				new pb_Shortcut("Toggle Handle Pivot", "Toggles the orientation of the ProBuilder selection handle.", KeyCode.P, EventModifiers.None),
				new pb_Shortcut("Set Pivot", "Center pivot around current selection.", KeyCode.J, EventModifiers.Command),
				new pb_Shortcut("Delete Face", "Deletes all selected faces.", KeyCode.Backspace, EventModifiers.FunctionKey),
				new pb_Shortcut("Vertex Mode", "Enter Vertex editing mode.  Automatically swaps to Element level editing.", KeyCode.H, EventModifiers.None),
				new pb_Shortcut("Edge Mode", "Enter Edge editing mode.  Automatically swaps to Element level editing.", KeyCode.J, EventModifiers.None),
				new pb_Shortcut("Face Mode", "Enter Face editing mode.  Automatically swaps to Element level editing.", KeyCode.K, EventModifiers.None)
			};
		}

		// Token: 0x060001FF RID: 511 RVA: 0x0001C574 File Offset: 0x0001A974
		public static IEnumerable<pb_Shortcut> ParseShortcuts(string str)
		{
			if (str == null || str.Length < 3)
			{
				return pb_Shortcut.DefaultShortcuts();
			}
			string[] array = str.Split(new char[] { '*' });
			pb_Shortcut[] array2 = new pb_Shortcut[array.Length];
			for (int i = 0; i < array2.Length; i++)
			{
				array2[i] = new pb_Shortcut(array[i]);
			}
			return array2;
		}

		// Token: 0x06000200 RID: 512 RVA: 0x0001C5D4 File Offset: 0x0001A9D4
		public override string ToString()
		{
			return string.Format("{0}: {1}, {2} ({3})", new object[]
			{
				this.action,
				this.key.ToString(),
				this.eventModifiers.ToString(),
				(int)this.eventModifiers
			});
		}

		// Token: 0x06000201 RID: 513 RVA: 0x0001C630 File Offset: 0x0001AA30
		public string Serialize()
		{
			this.action = this.action.Replace("-", " ").Replace("*", string.Empty);
			this.description = this.description.Replace("-", " ").Replace("*", string.Empty);
			return string.Concat(new object[]
			{
				this.action,
				"-",
				this.description,
				"-",
				(int)this.key,
				"-",
				(int)this.eventModifiers
			});
		}

		// Token: 0x06000202 RID: 514 RVA: 0x0001C6E4 File Offset: 0x0001AAE4
		public static string ShortcutsToString(pb_Shortcut[] shortcuts)
		{
			string text = string.Empty;
			for (int i = 0; i < shortcuts.Length; i++)
			{
				text += shortcuts[i].Serialize();
				if (i != shortcuts.Length - 1)
				{
					text += "*";
				}
			}
			return text;
		}

		// Token: 0x0400016D RID: 365
		public string action;

		// Token: 0x0400016E RID: 366
		public string description;

		// Token: 0x0400016F RID: 367
		public KeyCode key;

		// Token: 0x04000170 RID: 368
		public EventModifiers eventModifiers;
	}
}
