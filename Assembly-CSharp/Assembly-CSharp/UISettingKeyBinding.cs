using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

// Token: 0x02000612 RID: 1554
public class UISettingKeyBinding : MonoBehaviour
{
	// Token: 0x06002781 RID: 10113 RVA: 0x000E879F File Offset: 0x000E699F
	private void Awake()
	{
		this.Init();
	}

	// Token: 0x06002782 RID: 10114 RVA: 0x000E87A7 File Offset: 0x000E69A7
	private void OnEnable()
	{
		this.scrollView.ResetPosition();
		this.ResetKeys();
	}

	// Token: 0x06002783 RID: 10115 RVA: 0x000E87BA File Offset: 0x000E69BA
	private void OnDisable()
	{
		this.currentKeyBindCell = null;
		if (Game.Instance != null)
		{
			Game.Instance.EnableControls();
		}
	}

	// Token: 0x06002784 RID: 10116 RVA: 0x000E87DC File Offset: 0x000E69DC
	private void Init()
	{
		this.TitleBindObject.SetActive(false);
		this.KeyBindObject.SetActive(false);
		List<Keybind> list = (from entry in SettingsManager.Keybinds
		select entry.Value).ToList<Keybind>();
		GameObject gameObject = UnityEngine.Object.Instantiate<GameObject>(this.TitleBindObject);
		gameObject.GetComponent<UITableHeading>().Init("Movement");
		gameObject.transform.SetParent(this.KeyObjectParent, false);
		gameObject.SetActive(true);
		foreach (Keybind keybind in list)
		{
			if (keybind.action == InputAction.Target_Next)
			{
				GameObject gameObject2 = UnityEngine.Object.Instantiate<GameObject>(this.TitleBindObject);
				gameObject2.GetComponent<UITableHeading>().Init("Combat");
				gameObject2.transform.SetParent(this.KeyObjectParent, false);
				gameObject2.SetActive(true);
			}
			else if (keybind.action == InputAction.UI_Toggle_Inventory)
			{
				GameObject gameObject3 = UnityEngine.Object.Instantiate<GameObject>(this.TitleBindObject);
				gameObject3.GetComponent<UITableHeading>().Init("Interface");
				gameObject3.transform.SetParent(this.KeyObjectParent, false);
				gameObject3.SetActive(true);
			}
			GameObject gameObject4 = UnityEngine.Object.Instantiate<GameObject>(this.KeyBindObject);
			gameObject4.transform.SetParent(this.KeyObjectParent, false);
			gameObject4.SetActive(true);
			KeyBindCell component = gameObject4.GetComponent<KeyBindCell>();
			component.Init(keybind);
			KeyBindCell keyBindCell = component;
			keyBindCell.Clicked = (Action<KeyBindCell>)Delegate.Combine(keyBindCell.Clicked, new Action<KeyBindCell>(this.OnKeyBindClicked));
			this.Buttons.Add(component);
		}
		this.KeyObjectParent.GetComponent<UITable>().Reposition();
	}

	// Token: 0x06002785 RID: 10117 RVA: 0x000E898C File Offset: 0x000E6B8C
	private void ResetKeys()
	{
		foreach (KeyBindCell keyBindCell in this.Buttons)
		{
			keyBindCell.Init(SettingsManager.Keybinds[keyBindCell.keybind.action]);
		}
		this.currentKeyBindCell = null;
	}

	// Token: 0x06002786 RID: 10118 RVA: 0x000E89FC File Offset: 0x000E6BFC
	public void ResetToDefault()
	{
		foreach (KeyBindCell keyBindCell in this.Buttons)
		{
			keyBindCell.Init(SettingsManager.Default_Key_Maps[keyBindCell.keybind.action]);
		}
		this.currentKeyBindCell = null;
		if (Game.Instance != null)
		{
			Game.Instance.EnableControls();
		}
	}

	// Token: 0x06002787 RID: 10119 RVA: 0x000E8A84 File Offset: 0x000E6C84
	private void OnKeyBindClicked(KeyBindCell cell)
	{
		if (this.currentKeyBindCell != null)
		{
			this.currentKeyBindCell.Reset();
		}
		this.currentKeyBindCell = ((this.currentKeyBindCell == cell) ? null : cell);
		if (Game.Instance != null)
		{
			Game.Instance.DisableControls();
		}
	}

	// Token: 0x06002788 RID: 10120 RVA: 0x000E8ADC File Offset: 0x000E6CDC
	public void Save()
	{
		SettingsManager.SaveKeySettings((from p in this.Buttons
		select p.keybind).ToList<Keybind>());
		Notification.ShowText("Keybinds saved successfully!", 3f);
		if (Game.Instance != null)
		{
			Game.Instance.EnableControls();
		}
	}

	// Token: 0x06002789 RID: 10121 RVA: 0x000E8B44 File Offset: 0x000E6D44
	private bool IsKeyInUse(KeyCode code)
	{
		using (List<KeyBindCell>.Enumerator enumerator = this.Buttons.GetEnumerator())
		{
			while (enumerator.MoveNext())
			{
				if (enumerator.Current.keybind.key == code)
				{
					return true;
				}
			}
		}
		return false;
	}

	// Token: 0x0600278A RID: 10122 RVA: 0x000E8BA4 File Offset: 0x000E6DA4
	private KeyBindCell GetKeyBindCellByKeyCode(KeyCode code)
	{
		foreach (KeyBindCell keyBindCell in this.Buttons)
		{
			if (keyBindCell.keybind.key == code)
			{
				return keyBindCell;
			}
		}
		return null;
	}

	// Token: 0x0600278B RID: 10123 RVA: 0x000E8C08 File Offset: 0x000E6E08
	private void OnGUI()
	{
		if (this.currentKeyBindCell == null)
		{
			return;
		}
		if (!Event.current.isKey)
		{
			return;
		}
		KeyCode keyCode = Event.current.keyCode;
		KeyCode key = this.currentKeyBindCell.keybind.key;
		if (keyCode == KeyCode.Escape)
		{
			this.currentKeyBindCell.Reset();
			this.currentKeyBindCell = null;
			return;
		}
		if (!InputManager.KeyCodeBlackList.Contains(keyCode))
		{
			if (keyCode != key)
			{
				if (this.IsKeyInUse(keyCode))
				{
					KeyBindCell keyBindCellByKeyCode = this.GetKeyBindCellByKeyCode(keyCode);
					keyBindCellByKeyCode.SetKey(key);
					Notification.ShowWarning(keyBindCellByKeyCode.KeyLabel.text + " rebound to '" + key.ToString() + "'", 3f);
				}
				this.currentKeyBindCell.SetKey(keyCode);
			}
			else
			{
				this.currentKeyBindCell.Reset();
				if (Game.Instance != null)
				{
					Game.Instance.EnableControls();
				}
			}
			this.currentKeyBindCell = null;
		}
	}

	// Token: 0x04002558 RID: 9560
	public UIScrollView scrollView;

	// Token: 0x04002559 RID: 9561
	private List<KeyBindCell> Buttons = new List<KeyBindCell>();

	// Token: 0x0400255A RID: 9562
	public Transform KeyObjectParent;

	// Token: 0x0400255B RID: 9563
	public GameObject KeyBindObject;

	// Token: 0x0400255C RID: 9564
	public GameObject TitleBindObject;

	// Token: 0x0400255D RID: 9565
	private KeyBindCell currentKeyBindCell;
}
