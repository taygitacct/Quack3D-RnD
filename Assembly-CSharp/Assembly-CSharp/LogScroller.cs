using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

// Token: 0x0200003B RID: 59
public class LogScroller : MonoBehaviour
{
	// Token: 0x0600019E RID: 414 RVA: 0x0000C68C File Offset: 0x0000A88C
	private void Start()
	{
	}

	// Token: 0x0600019F RID: 415 RVA: 0x0000C690 File Offset: 0x0000A890
	public void ClearLogs()
	{
		this.texts.Clear();
		foreach (object obj in this._content.transform)
		{
			UnityEngine.Object.Destroy(((Transform)obj).gameObject);
		}
	}

	// Token: 0x060001A0 RID: 416 RVA: 0x0000C6FC File Offset: 0x0000A8FC
	public void Log(string text)
	{
		string str = "text-";
		int num = this.index;
		this.index = num + 1;
		GameObject gameObject = new GameObject(str + num.ToString());
		gameObject.transform.parent = this._content.transform;
		gameObject.transform.localPosition = new Vector3(0f, 0f, 0f);
		gameObject.transform.localScale = new Vector3(1f, 1f, 1f);
		gameObject.transform.SetAsFirstSibling();
		string text2 = string.Format("{0}\n{1}\n", DateTime.Now.ToString(this.DATE_FORMAT), text);
		this.texts.Insert(0, text2);
		Text text3 = gameObject.AddComponent<Text>();
		text3.text = text2;
		text3.font = Resources.GetBuiltinResource<Font>("Arial.ttf");
		text3.color = new Color(1f, 1f, 1f, 1f);
	}

	// Token: 0x04000151 RID: 337
	[SerializeField]
	private GameObject _content;

	// Token: 0x04000152 RID: 338
	[HideInInspector]
	public List<string> texts = new List<string>();

	// Token: 0x04000153 RID: 339
	private string DATE_FORMAT = "M/d/yyyy hh:mm:ss tt";

	// Token: 0x04000154 RID: 340
	private int index;
}
