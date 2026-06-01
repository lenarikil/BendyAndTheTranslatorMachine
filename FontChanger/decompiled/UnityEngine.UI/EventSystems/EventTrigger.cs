using System;
using System.Collections.Generic;
using System.ComponentModel;
using UnityEngine.Events;
using UnityEngine.Serialization;

namespace UnityEngine.EventSystems
{
	// Token: 0x02000066 RID: 102
	[AddComponentMenu("Event/Event Trigger")]
	public class EventTrigger : MonoBehaviour, IPointerEnterHandler, IEventSystemHandler, IPointerExitHandler, IPointerDownHandler, IPointerUpHandler, IPointerClickHandler, IInitializePotentialDragHandler, IBeginDragHandler, IDragHandler, IEndDragHandler, IDropHandler, IScrollHandler, IUpdateSelectedHandler, ISelectHandler, IDeselectHandler, IMoveHandler, ISubmitHandler, ICancelHandler
	{
		// Token: 0x17000193 RID: 403
		// (get) Token: 0x060005BB RID: 1467 RVA: 0x000190EE File Offset: 0x000172EE
		// (set) Token: 0x060005BC RID: 1468 RVA: 0x000190F6 File Offset: 0x000172F6
		[EditorBrowsable(EditorBrowsableState.Never)]
		[Obsolete("Please use triggers instead (UnityUpgradable) -> triggers", true)]
		public List<EventTrigger.Entry> delegates
		{
			get
			{
				return this.triggers;
			}
			set
			{
				this.triggers = value;
			}
		}

		// Token: 0x060005BD RID: 1469 RVA: 0x000190FF File Offset: 0x000172FF
		protected EventTrigger()
		{
		}

		// Token: 0x17000194 RID: 404
		// (get) Token: 0x060005BE RID: 1470 RVA: 0x00019107 File Offset: 0x00017307
		// (set) Token: 0x060005BF RID: 1471 RVA: 0x00019122 File Offset: 0x00017322
		public List<EventTrigger.Entry> triggers
		{
			get
			{
				if (this.m_Delegates == null)
				{
					this.m_Delegates = new List<EventTrigger.Entry>();
				}
				return this.m_Delegates;
			}
			set
			{
				this.m_Delegates = value;
			}
		}

		// Token: 0x060005C0 RID: 1472 RVA: 0x0001912C File Offset: 0x0001732C
		private void Execute(EventTriggerType id, BaseEventData eventData)
		{
			for (int i = 0; i < this.triggers.Count; i++)
			{
				EventTrigger.Entry entry = this.triggers[i];
				if (entry.eventID == id && entry.callback != null)
				{
					entry.callback.Invoke(eventData);
				}
			}
		}

		// Token: 0x060005C1 RID: 1473 RVA: 0x00019179 File Offset: 0x00017379
		public virtual void OnPointerEnter(PointerEventData eventData)
		{
			this.Execute(EventTriggerType.PointerEnter, eventData);
		}

		// Token: 0x060005C2 RID: 1474 RVA: 0x00019183 File Offset: 0x00017383
		public virtual void OnPointerExit(PointerEventData eventData)
		{
			this.Execute(EventTriggerType.PointerExit, eventData);
		}

		// Token: 0x060005C3 RID: 1475 RVA: 0x0001918D File Offset: 0x0001738D
		public virtual void OnDrag(PointerEventData eventData)
		{
			this.Execute(EventTriggerType.Drag, eventData);
		}

		// Token: 0x060005C4 RID: 1476 RVA: 0x00019197 File Offset: 0x00017397
		public virtual void OnDrop(PointerEventData eventData)
		{
			this.Execute(EventTriggerType.Drop, eventData);
		}

		// Token: 0x060005C5 RID: 1477 RVA: 0x000191A1 File Offset: 0x000173A1
		public virtual void OnPointerDown(PointerEventData eventData)
		{
			this.Execute(EventTriggerType.PointerDown, eventData);
		}

		// Token: 0x060005C6 RID: 1478 RVA: 0x000191AB File Offset: 0x000173AB
		public virtual void OnPointerUp(PointerEventData eventData)
		{
			this.Execute(EventTriggerType.PointerUp, eventData);
		}

		// Token: 0x060005C7 RID: 1479 RVA: 0x000191B5 File Offset: 0x000173B5
		public virtual void OnPointerClick(PointerEventData eventData)
		{
			this.Execute(EventTriggerType.PointerClick, eventData);
		}

		// Token: 0x060005C8 RID: 1480 RVA: 0x000191BF File Offset: 0x000173BF
		public virtual void OnSelect(BaseEventData eventData)
		{
			this.Execute(EventTriggerType.Select, eventData);
		}

		// Token: 0x060005C9 RID: 1481 RVA: 0x000191CA File Offset: 0x000173CA
		public virtual void OnDeselect(BaseEventData eventData)
		{
			this.Execute(EventTriggerType.Deselect, eventData);
		}

		// Token: 0x060005CA RID: 1482 RVA: 0x000191D5 File Offset: 0x000173D5
		public virtual void OnScroll(PointerEventData eventData)
		{
			this.Execute(EventTriggerType.Scroll, eventData);
		}

		// Token: 0x060005CB RID: 1483 RVA: 0x000191DF File Offset: 0x000173DF
		public virtual void OnMove(AxisEventData eventData)
		{
			this.Execute(EventTriggerType.Move, eventData);
		}

		// Token: 0x060005CC RID: 1484 RVA: 0x000191EA File Offset: 0x000173EA
		public virtual void OnUpdateSelected(BaseEventData eventData)
		{
			this.Execute(EventTriggerType.UpdateSelected, eventData);
		}

		// Token: 0x060005CD RID: 1485 RVA: 0x000191F4 File Offset: 0x000173F4
		public virtual void OnInitializePotentialDrag(PointerEventData eventData)
		{
			this.Execute(EventTriggerType.InitializePotentialDrag, eventData);
		}

		// Token: 0x060005CE RID: 1486 RVA: 0x000191FF File Offset: 0x000173FF
		public virtual void OnBeginDrag(PointerEventData eventData)
		{
			this.Execute(EventTriggerType.BeginDrag, eventData);
		}

		// Token: 0x060005CF RID: 1487 RVA: 0x0001920A File Offset: 0x0001740A
		public virtual void OnEndDrag(PointerEventData eventData)
		{
			this.Execute(EventTriggerType.EndDrag, eventData);
		}

		// Token: 0x060005D0 RID: 1488 RVA: 0x00019215 File Offset: 0x00017415
		public virtual void OnSubmit(BaseEventData eventData)
		{
			this.Execute(EventTriggerType.Submit, eventData);
		}

		// Token: 0x060005D1 RID: 1489 RVA: 0x00019220 File Offset: 0x00017420
		public virtual void OnCancel(BaseEventData eventData)
		{
			this.Execute(EventTriggerType.Cancel, eventData);
		}

		// Token: 0x040001E3 RID: 483
		[FormerlySerializedAs("delegates")]
		[SerializeField]
		private List<EventTrigger.Entry> m_Delegates;

		// Token: 0x020000C3 RID: 195
		[Serializable]
		public class TriggerEvent : UnityEvent<BaseEventData>
		{
		}

		// Token: 0x020000C4 RID: 196
		[Serializable]
		public class Entry
		{
			// Token: 0x04000353 RID: 851
			public EventTriggerType eventID = EventTriggerType.PointerClick;

			// Token: 0x04000354 RID: 852
			public EventTrigger.TriggerEvent callback = new EventTrigger.TriggerEvent();
		}
	}
}
