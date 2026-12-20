using System;
using System.Collections.Generic;
using Assets.Scripts.UI;
using UnityEngine;

// Token: 0x02000306 RID: 774
public class InputManager
{
	// Token: 0x14000054 RID: 84
	// (add) Token: 0x0600197F RID: 6527 RVA: 0x000A330C File Offset: 0x000A150C
	// (remove) Token: 0x06001980 RID: 6528 RVA: 0x000A3340 File Offset: 0x000A1540
	public static event Action<InputAction> ActionEvent;

	// Token: 0x06001981 RID: 6529 RVA: 0x000A3374 File Offset: 0x000A1574
	static InputManager()
	{
		InputManager.InitMap();
		SettingsManager.KeyMappingUpdated += InputManager.OnKeysUpdated;
	}

	// Token: 0x06001982 RID: 6530 RVA: 0x000A3401 File Offset: 0x000A1601
	public static ActionBar.ActionSlotNumber GetSlotFromInputAction(InputAction action)
	{
		switch (action)
		{
		case InputAction.ActionSlot1:
			return ActionBar.ActionSlotNumber.Slot1;
		case InputAction.ActionSlot2:
			return ActionBar.ActionSlotNumber.Slot2;
		case InputAction.ActionSlot3:
			return ActionBar.ActionSlotNumber.Slot3;
		case InputAction.ActionSlot4:
			return ActionBar.ActionSlotNumber.Slot4;
		case InputAction.ActionSlot5:
			return ActionBar.ActionSlotNumber.Slot5;
		default:
			return ActionBar.ActionSlotNumber.NONE;
		}
	}

	// Token: 0x06001983 RID: 6531 RVA: 0x000A342D File Offset: 0x000A162D
	public static void EnableInput()
	{
		InputManager.allowInput = true;
	}

	// Token: 0x06001984 RID: 6532 RVA: 0x000A3435 File Offset: 0x000A1635
	public static void DisableInput()
	{
		InputManager.allowInput = false;
	}

	// Token: 0x06001985 RID: 6533 RVA: 0x000A3440 File Offset: 0x000A1640
	private static void InitMap()
	{
		foreach (Keybind keybind in SettingsManager.Keybinds.Values)
		{
			InputManager.SetActionKey(keybind.action, keybind.key);
		}
		InputManager.AddKeyToActionMap(InputAction.Forward, KeyCode.UpArrow);
		InputManager.AddKeyToActionMap(InputAction.Backward, KeyCode.DownArrow);
		InputManager.AddKeyToActionMap(InputAction.LeftRotate, KeyCode.LeftArrow);
		InputManager.AddKeyToActionMap(InputAction.RightRotate, KeyCode.RightArrow);
		InputManager.AddKeyToActionMap(InputAction.MouseLeft, KeyCode.Mouse0);
		InputManager.AddKeyToActionMap(InputAction.MouseRight, KeyCode.Mouse1);
		InputManager.AddKeyToActionMap(InputAction.MouseMiddle, KeyCode.Mouse2);
		InputManager.AddKeyToActionMap(InputAction.Cancel, KeyCode.Escape);
	}

	// Token: 0x06001986 RID: 6534 RVA: 0x000A34FC File Offset: 0x000A16FC
	public static void Update()
	{
		if (!Input.anyKey)
		{
			return;
		}
		using (Dictionary<int, List<KeyCode>>.KeyCollection.Enumerator enumerator = InputManager.map.Keys.GetEnumerator())
		{
			while (enumerator.MoveNext())
			{
				InputAction action = (InputAction)enumerator.Current;
				if (InputManager.GetActionKeyDown(action))
				{
					InputManager.OnActionEvent(action);
				}
			}
		}
	}

	// Token: 0x06001987 RID: 6535 RVA: 0x000A3564 File Offset: 0x000A1764
	public static void OnKeysUpdated()
	{
		InputManager.InitMap();
	}

	// Token: 0x06001988 RID: 6536 RVA: 0x000A356C File Offset: 0x000A176C
	private static void AddKeyToActionMap(InputAction action, KeyCode keyCode)
	{
		List<KeyCode> list;
		if (InputManager.map.TryGetValue((int)action, out list))
		{
			InputManager.map[(int)action].Add(keyCode);
			return;
		}
		InputManager.map[(int)action] = new List<KeyCode>
		{
			keyCode
		};
	}

	// Token: 0x06001989 RID: 6537 RVA: 0x000A35B4 File Offset: 0x000A17B4
	private static List<KeyCode> GetActionKeys(InputAction action)
	{
		List<KeyCode> result;
		if (InputManager.map.TryGetValue((int)action, out result))
		{
			return result;
		}
		return null;
	}

	// Token: 0x0600198A RID: 6538 RVA: 0x000A35D3 File Offset: 0x000A17D3
	public static void OnActionEvent(InputAction action)
	{
		if (UICamera.inputHasFocus)
		{
			return;
		}
		Action<InputAction> actionEvent = InputManager.ActionEvent;
		if (actionEvent == null)
		{
			return;
		}
		actionEvent(action);
	}

	// Token: 0x0600198B RID: 6539 RVA: 0x000A35ED File Offset: 0x000A17ED
	private static void SetActionKey(InputAction action, KeyCode keyCode)
	{
		InputManager.map[(int)action] = new List<KeyCode>
		{
			keyCode
		};
	}

	// Token: 0x0600198C RID: 6540 RVA: 0x000A3608 File Offset: 0x000A1808
	public static bool GetActionKey(InputAction action)
	{
		if (!InputManager.InputEnabled)
		{
			return false;
		}
		using (List<KeyCode>.Enumerator enumerator = InputManager.GetActionKeys(action).GetEnumerator())
		{
			while (enumerator.MoveNext())
			{
				if (Input.GetKey(enumerator.Current))
				{
					return true;
				}
			}
		}
		return false;
	}

	// Token: 0x0600198D RID: 6541 RVA: 0x000A366C File Offset: 0x000A186C
	public static bool GetActionKeyDown(InputAction action)
	{
		if (!InputManager.InputEnabled)
		{
			return false;
		}
		using (List<KeyCode>.Enumerator enumerator = InputManager.GetActionKeys(action).GetEnumerator())
		{
			while (enumerator.MoveNext())
			{
				if (Input.GetKeyDown(enumerator.Current))
				{
					return true;
				}
			}
		}
		return false;
	}

	// Token: 0x0600198E RID: 6542 RVA: 0x000A36D0 File Offset: 0x000A18D0
	public static bool GetActionKeyUp(InputAction action)
	{
		if (!InputManager.InputEnabled)
		{
			return false;
		}
		using (List<KeyCode>.Enumerator enumerator = InputManager.GetActionKeys(action).GetEnumerator())
		{
			while (enumerator.MoveNext())
			{
				if (Input.GetKeyUp(enumerator.Current))
				{
					return true;
				}
			}
		}
		return false;
	}

	// Token: 0x0600198F RID: 6543 RVA: 0x000A3734 File Offset: 0x000A1934
	public static bool IsMouseInWindow()
	{
		Vector2 vector = Input.mousePosition;
		return vector.x >= 0f && vector.x <= (float)Screen.width && vector.y >= 0f && vector.y <= (float)Screen.height;
	}

	// Token: 0x1700032D RID: 813
	// (get) Token: 0x06001990 RID: 6544 RVA: 0x000A3787 File Offset: 0x000A1987
	public static bool InputEnabled
	{
		get
		{
			return !UICamera.inputHasFocus && InputManager.allowInput;
		}
	}

	// Token: 0x04001302 RID: 4866
	private static bool allowInput = true;

	// Token: 0x04001304 RID: 4868
	private static readonly Dictionary<int, List<KeyCode>> map = new Dictionary<int, List<KeyCode>>();

	// Token: 0x04001305 RID: 4869
	public static List<KeyCode> KeyCodeBlackList = new List<KeyCode>
	{
		KeyCode.None,
		KeyCode.Backspace,
		KeyCode.LeftArrow,
		KeyCode.RightArrow,
		KeyCode.UpArrow,
		KeyCode.DownArrow,
		KeyCode.Mouse0,
		KeyCode.Mouse1
	};
}
