using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

// Token: 0x02000663 RID: 1635
public class UIDevStringListView : MonoBehaviour
{
	// Token: 0x06002AA3 RID: 10915 RVA: 0x000FA2D0 File Offset: 0x000F84D0
	private void Awake()
	{
		this.itemGOpool = new ObjectPool<GameObject>(this.buttonObject, 0);
		this.autoclose = (PlayerPrefs.GetInt("UIDevStringListAutoclose") == 1);
		this.autocloseToggle.value = this.autoclose;
		this.buttonObject.SetActive(false);
		base.gameObject.SetActive(false);
	}

	// Token: 0x06002AA4 RID: 10916 RVA: 0x000FA32B File Offset: 0x000F852B
	private void Update()
	{
		if (this.filterInput.value != this.lastFilterEntry)
		{
			this.lastFilterEntry = this.filterInput.value;
			this.ApplyFilter();
		}
	}

	// Token: 0x06002AA5 RID: 10917 RVA: 0x000FA35C File Offset: 0x000F855C
	private void ApplyFilter()
	{
		if (!string.IsNullOrEmpty(this.filterInput.value))
		{
			using (IEnumerator<GameObject> enumerator = (from text in this.itemGOs
			where !text.name.ToLower().Contains(this.filterInput.value.ToLower())
			select text).GetEnumerator())
			{
				while (enumerator.MoveNext())
				{
					GameObject gameObject = enumerator.Current;
					gameObject.SetActive(false);
				}
				goto IL_85;
			}
		}
		foreach (GameObject gameObject2 in this.itemGOs)
		{
			gameObject2.SetActive(true);
		}
		IL_85:
		this.grid.Reposition();
	}

	// Token: 0x06002AA6 RID: 10918 RVA: 0x000FA418 File Offset: 0x000F8618
	public void Init(string[] list, Action<string> callback, Action<string> pressedCallback = null, bool _selectMultiple = false, string[] _initialSelection = null)
	{
		this.selectedItemGOs.Clear();
		this.onSelected = null;
		this.onPressed = null;
		this.lastFilterEntry = this.filterInput.defaultText;
		this.selectMultiple = _selectMultiple;
		this.saveButton.SetActive(this.selectMultiple);
		if (list == null)
		{
			return;
		}
		if (!this.ListIsSame(list))
		{
			this.loadedList = list;
			foreach (GameObject obj in this.itemGOs)
			{
				this.itemGOpool.Release(obj);
			}
			this.itemGOs.Clear();
			foreach (string text in list)
			{
				this.itemGOs.Add(this.itemGOpool.Get());
				this.itemGOs[this.itemGOs.Count - 1].transform.SetParent(this.buttonObject.transform.parent);
				this.itemGOs[this.itemGOs.Count - 1].transform.localScale = this.buttonObject.transform.localScale;
				this.itemGOs[this.itemGOs.Count - 1].name = text;
				this.itemGOs[this.itemGOs.Count - 1].GetComponentInChildren<UILabel>().text = text;
				this.itemGOs[this.itemGOs.Count - 1].SetActive(true);
			}
			this.grid.Reposition();
		}
		this.onSelected = (Action<string>)Delegate.Combine(this.onSelected, callback);
		this.onPressed = (Action<string>)Delegate.Combine(this.onPressed, pressedCallback);
		if (_selectMultiple && _initialSelection != null)
		{
			foreach (string s in _initialSelection)
			{
				for (int j = 0; j < this.itemGOs.Count; j++)
				{
					int num;
					int.TryParse(this.itemGOs[j].name.Split(' ', StringSplitOptions.None)[0], out num);
					int num2;
					int.TryParse(s, out num2);
					if (num2 == num)
					{
						this.itemGOs[j].GetComponentInChildren<UIButton>().defaultColor = Color.cyan;
						this.selectedItemGOs.Add(this.itemGOs[j]);
					}
				}
			}
		}
	}

	// Token: 0x06002AA7 RID: 10919 RVA: 0x000FA6B0 File Offset: 0x000F88B0
	public void ToggleAutoclose()
	{
		this.autoclose = UIToggle.current.value;
		PlayerPrefs.SetInt("UIDevStringListAutoclose", this.autoclose ? 1 : 0);
	}

	// Token: 0x06002AA8 RID: 10920 RVA: 0x000FA6D8 File Offset: 0x000F88D8
	public bool ListIsSame(string[] list)
	{
		return list == this.loadedList;
	}

	// Token: 0x06002AA9 RID: 10921 RVA: 0x000FA6E4 File Offset: 0x000F88E4
	public void SelectString(UILabel label)
	{
		this.selectedString = label.text;
		if (!this.selectMultiple && Time.time - this.timeOfLastClick <= 0.2f)
		{
			if (this.onSelected != null)
			{
				this.onSelected(this.selectedString);
				if (this.autoclose)
				{
					base.gameObject.SetActive(false);
				}
			}
		}
		else
		{
			if (this.onPressed != null)
			{
				this.onPressed(this.selectedString);
			}
			if (this.selectMultiple)
			{
				this.ToggleSelected(null);
			}
		}
		this.timeOfLastClick = Time.time;
	}

	// Token: 0x06002AAA RID: 10922 RVA: 0x000FA77C File Offset: 0x000F897C
	private void ToggleSelected(GameObject manualGO = null)
	{
		UIButton uibutton;
		if (manualGO != null)
		{
			uibutton = manualGO.GetComponent<UIButton>();
		}
		else
		{
			uibutton = UIButton.current;
		}
		if (uibutton != null)
		{
			if (this.selectedItemGOs.Contains(uibutton.gameObject))
			{
				uibutton.defaultColor = this.defaultColor;
				this.selectedItemGOs.Remove(uibutton.gameObject);
				return;
			}
			uibutton.defaultColor = this.selectedColor;
			this.selectedItemGOs.Add(uibutton.gameObject);
		}
	}

	// Token: 0x06002AAB RID: 10923 RVA: 0x000FA7FC File Offset: 0x000F89FC
	public void SaveSelection()
	{
		if (this.onSelected != null)
		{
			this.selectedString = "";
			if (this.selectedItemGOs.Count <= 0)
			{
				this.onSelected("0");
			}
			else
			{
				for (int i = 0; i < this.selectedItemGOs.Count; i++)
				{
					this.selectedString = this.selectedString + this.selectedItemGOs[i].name.Split(" ", StringSplitOptions.None)[0] + ",";
				}
				this.selectedString = this.selectedString.Remove(this.selectedString.Length - 1);
				this.onSelected(this.selectedString);
			}
			if (this.autoclose)
			{
				base.gameObject.SetActive(false);
			}
		}
	}

	// Token: 0x06002AAC RID: 10924 RVA: 0x000FA8CC File Offset: 0x000F8ACC
	public void Close()
	{
		base.gameObject.SetActive(false);
	}

	// Token: 0x06002AAD RID: 10925 RVA: 0x000FA8DA File Offset: 0x000F8ADA
	private void OnDisable()
	{
		this.onSelected = null;
		this.onPressed = null;
	}

	// Token: 0x04002864 RID: 10340
	public GameObject buttonObject;

	// Token: 0x04002865 RID: 10341
	private ObjectPool<GameObject> itemGOpool;

	// Token: 0x04002866 RID: 10342
	private List<GameObject> itemGOs = new List<GameObject>();

	// Token: 0x04002867 RID: 10343
	private string[] loadedList = new string[0];

	// Token: 0x04002868 RID: 10344
	public UIGrid grid;

	// Token: 0x04002869 RID: 10345
	public Action<string> onSelected;

	// Token: 0x0400286A RID: 10346
	public Action<string> onPressed;

	// Token: 0x0400286B RID: 10347
	private string selectedString = "";

	// Token: 0x0400286C RID: 10348
	private float timeOfLastClick;

	// Token: 0x0400286D RID: 10349
	private bool autoclose;

	// Token: 0x0400286E RID: 10350
	private bool selectMultiple;

	// Token: 0x0400286F RID: 10351
	public UIToggle autocloseToggle;

	// Token: 0x04002870 RID: 10352
	public UIInput filterInput;

	// Token: 0x04002871 RID: 10353
	private string lastFilterEntry = "";

	// Token: 0x04002872 RID: 10354
	public GameObject saveButton;

	// Token: 0x04002873 RID: 10355
	private List<GameObject> selectedItemGOs = new List<GameObject>();

	// Token: 0x04002874 RID: 10356
	private Color defaultColor = new Color(0.294f, 0f, 0f);

	// Token: 0x04002875 RID: 10357
	private Color selectedColor = Color.cyan;
}
