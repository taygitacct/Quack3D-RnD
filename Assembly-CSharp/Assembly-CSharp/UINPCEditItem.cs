using System;
using System.Collections.Generic;
using UnityEngine;

// Token: 0x020006AD RID: 1709
public class UINPCEditItem : MonoBehaviour
{
	// Token: 0x06003083 RID: 12419 RVA: 0x0014DFFC File Offset: 0x0014C1FC
	public void ConfigurePropertyInputUI(string name, int type, object value, List<string> dropOptions)
	{
		this.name.text = name;
		this.type = type;
		this.textField.gameObject.SetActive(false);
		if (this.largeTextField != null)
		{
			this.largeTextField.gameObject.SetActive(false);
		}
		this.checkField.gameObject.SetActive(false);
		this.dropField.gameObject.SetActive(false);
		if (this.ApopsBtn != null)
		{
			this.ApopsBtn.SetActive(name == "Apop ID");
		}
		if (this.ApopBtn != null)
		{
			this.ApopBtn.SetActive(false);
		}
		switch (type)
		{
		case 0:
			this.textField.gameObject.SetActive(true);
			this.textField.value = (string)value;
			if (this.ApopBtn != null)
			{
				this.ApopBtn.SetActive(name == "Apop ID" && !string.IsNullOrEmpty((string)value));
				return;
			}
			break;
		case 1:
			this.checkField.gameObject.SetActive(true);
			this.checkField.value = (bool)value;
			return;
		case 2:
			this.dropField.gameObject.SetActive(true);
			this.dropField.items = new List<string>(dropOptions);
			this.dropField.value = (((int)value >= dropOptions.Count || (int)value < 0 || value == null) ? dropOptions[0] : dropOptions[(int)value]);
			return;
		case 3:
			this.largeTextField.gameObject.SetActive(true);
			this.largeTextField.value = (string)value;
			break;
		default:
			return;
		}
	}

	// Token: 0x06003084 RID: 12420 RVA: 0x0014E1C8 File Offset: 0x0014C3C8
	public string GetTextValue()
	{
		if (this.type == 0)
		{
			if (!string.IsNullOrEmpty(this.textField.value))
			{
				return this.textField.value;
			}
			return "";
		}
		else
		{
			if (!string.IsNullOrEmpty(this.largeTextField.value))
			{
				return this.largeTextField.value;
			}
			return "";
		}
	}

	// Token: 0x06003085 RID: 12421 RVA: 0x0014E224 File Offset: 0x0014C424
	public bool GetCheckValue()
	{
		return this.checkField.value;
	}

	// Token: 0x06003086 RID: 12422 RVA: 0x0014E231 File Offset: 0x0014C431
	public string GetDropValue()
	{
		return this.dropField.value;
	}

	// Token: 0x06003087 RID: 12423 RVA: 0x0014E23E File Offset: 0x0014C43E
	public int GetDropIndex()
	{
		return this.dropField.items.IndexOf(this.dropField.value);
	}

	// Token: 0x06003088 RID: 12424 RVA: 0x0014E25C File Offset: 0x0014C45C
	public void OpenApop()
	{
		if (string.IsNullOrEmpty(this.textField.value))
		{
			return;
		}
		int num = int.TryParse(this.textField.value, out num) ? num : -1;
		if (num > 0)
		{
			AEC.getInstance().sendRequest(new RequestOpenApopAdmin(new List<int>
			{
				num
			}));
		}
	}

	// Token: 0x06003089 RID: 12425 RVA: 0x0014E2B4 File Offset: 0x0014C4B4
	public void OpenApops()
	{
		AEC.getInstance().sendRequest(new RequestOpenApops());
	}

	// Token: 0x0600308A RID: 12426 RVA: 0x0014E2C5 File Offset: 0x0014C4C5
	private void OnClick()
	{
	}

	// Token: 0x0600308B RID: 12427 RVA: 0x0014E2C7 File Offset: 0x0014C4C7
	public void OnTooltip(bool show)
	{
	}

	// Token: 0x04002E80 RID: 11904
	public new UILabel name;

	// Token: 0x04002E81 RID: 11905
	public UIInput textField;

	// Token: 0x04002E82 RID: 11906
	public UIInput largeTextField;

	// Token: 0x04002E83 RID: 11907
	public UIToggle checkField;

	// Token: 0x04002E84 RID: 11908
	public UIPopupList dropField;

	// Token: 0x04002E85 RID: 11909
	public GameObject ApopsBtn;

	// Token: 0x04002E86 RID: 11910
	public GameObject ApopBtn;

	// Token: 0x04002E87 RID: 11911
	public int type;
}
