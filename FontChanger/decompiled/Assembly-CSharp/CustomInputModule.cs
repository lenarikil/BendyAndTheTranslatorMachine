using System;
using UnityEngine;
using UnityEngine.EventSystems;

// Token: 0x020001F8 RID: 504
public class CustomInputModule : StandaloneInputModule
{
	// Token: 0x06001578 RID: 5496 RVA: 0x000749B0 File Offset: 0x00072BB0
	protected override PointerInputModule.MouseState GetMousePointerEventData(int id = 0)
	{
		PointerEventData pointerEventData;
		bool pointerData = base.GetPointerData(-1, out pointerEventData, true);
		pointerEventData.Reset();
		if (pointerData)
		{
			pointerEventData.position = Input.mousePosition;
		}
		Vector2 vector = Input.mousePosition;
		pointerEventData.delta = vector - pointerEventData.position;
		pointerEventData.position = vector;
		pointerEventData.scrollDelta = Input.mouseScrollDelta;
		pointerEventData.button = PointerEventData.InputButton.Left;
		base.eventSystem.RaycastAll(pointerEventData, this.m_RaycastResultCache);
		RaycastResult raycastResult = BaseInputModule.FindFirstRaycast(this.m_RaycastResultCache);
		pointerEventData.pointerCurrentRaycast = raycastResult;
		this.m_RaycastResultCache.Clear();
		PointerEventData pointerEventData2;
		base.GetPointerData(-2, out pointerEventData2, true);
		base.CopyFromTo(pointerEventData, pointerEventData2);
		pointerEventData2.button = PointerEventData.InputButton.Right;
		PointerEventData pointerEventData3;
		base.GetPointerData(-3, out pointerEventData3, true);
		base.CopyFromTo(pointerEventData, pointerEventData3);
		pointerEventData3.button = PointerEventData.InputButton.Middle;
		this.m_MouseState.SetButtonState(PointerEventData.InputButton.Left, base.StateForMouseButton(0), pointerEventData);
		this.m_MouseState.SetButtonState(PointerEventData.InputButton.Right, base.StateForMouseButton(1), pointerEventData2);
		this.m_MouseState.SetButtonState(PointerEventData.InputButton.Middle, base.StateForMouseButton(2), pointerEventData3);
		return this.m_MouseState;
	}

	// Token: 0x06001579 RID: 5497 RVA: 0x00074AC0 File Offset: 0x00072CC0
	private void GetSelectState(PointerEventData data, PointerEventData.InputButton inputButton, bool wasPressed, bool wasReleased)
	{
		PointerEventData.FramePressState framePressState = PointerEventData.FramePressState.NotChanged;
		if (wasPressed)
		{
			framePressState = PointerEventData.FramePressState.Pressed;
		}
		else if (wasReleased)
		{
			framePressState = PointerEventData.FramePressState.Released;
		}
		this.m_MouseState.SetButtonState(inputButton, framePressState, data);
	}

	// Token: 0x04001407 RID: 5127
	private Vector2 m_cursorPos;

	// Token: 0x04001408 RID: 5128
	private readonly PointerInputModule.MouseState m_MouseState = new PointerInputModule.MouseState();
}
