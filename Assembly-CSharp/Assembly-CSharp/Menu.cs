using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

// Token: 0x0200003D RID: 61
public class Menu : MonoBehaviour
{
	// Token: 0x060001AB RID: 427 RVA: 0x0000C978 File Offset: 0x0000AB78
	private void Awake()
	{
		this._logScroller = base.transform.root.GetComponent<UIState>().logScroller;
		this._muted = (PlayerPrefs.GetInt("muted", 0) > 0);
		this._SetMuteBtnIcon();
		foreach (object obj in this._pages.transform)
		{
			((Transform)obj).gameObject.SetActive(false);
		}
		this._currentPage = this._pages.transform.GetChild(0).gameObject;
		this._currentPage.SetActive(true);
	}

	// Token: 0x060001AC RID: 428 RVA: 0x0000CA3C File Offset: 0x0000AC3C
	public void NavToPage(string pageName)
	{
		GameObject gameObject = this._FindChild(this._pages.transform, pageName);
		if (gameObject != null)
		{
			this._currentPage.SetActive(false);
			this._pagesStack.Push(this._currentPage);
			this._currentPage = gameObject;
			gameObject.SetActive(true);
			this._backBtn.interactable = true;
			return;
		}
		this._LogText("ERR: Missing page '" + pageName + "'");
	}

	// Token: 0x060001AD RID: 429 RVA: 0x0000CAB4 File Offset: 0x0000ACB4
	public void OnBackBtnClick()
	{
		if (this._pagesStack.Count > 0)
		{
			this._currentPage.SetActive(false);
			GameObject gameObject = this._pagesStack.Pop();
			this._currentPage = gameObject;
			gameObject.SetActive(true);
			if (this._pagesStack.Count == 0)
			{
				this._backBtn.interactable = false;
				return;
			}
		}
		else
		{
			this._LogText("ERR: On last page?");
		}
	}

	// Token: 0x060001AE RID: 430 RVA: 0x0000CB1A File Offset: 0x0000AD1A
	public void OnToggleMuteBtnClick()
	{
		this._muted = !this._muted;
		PlayerPrefs.SetInt("muted", this._muted ? 1 : 0);
		this._SetMuteBtnIcon();
	}

	// Token: 0x060001AF RID: 431 RVA: 0x0000CB48 File Offset: 0x0000AD48
	private GameObject _FindChild(Transform target, string name)
	{
		foreach (object obj in target)
		{
			Transform transform = (Transform)obj;
			if (transform.gameObject.name == name)
			{
				return transform.gameObject;
			}
		}
		return null;
	}

	// Token: 0x060001B0 RID: 432 RVA: 0x0000CBB4 File Offset: 0x0000ADB4
	private void _LogText(string text)
	{
		this._logScroller.Log(text);
	}

	// Token: 0x060001B1 RID: 433 RVA: 0x0000CBC4 File Offset: 0x0000ADC4
	private void _SetMuteBtnIcon()
	{
		Sprite sprite = this._muted ? this._mutedSprite : this._volumeSprite;
		this._mutedBtnImg.sprite = sprite;
		this._bgMusic.mute = this._muted;
	}

	// Token: 0x04000157 RID: 343
	[SerializeField]
	private Button _backBtn;

	// Token: 0x04000158 RID: 344
	[SerializeField]
	private Sprite _mutedSprite;

	// Token: 0x04000159 RID: 345
	[SerializeField]
	private Sprite _volumeSprite;

	// Token: 0x0400015A RID: 346
	[SerializeField]
	private Image _mutedBtnImg;

	// Token: 0x0400015B RID: 347
	[SerializeField]
	private AudioSource _bgMusic;

	// Token: 0x0400015C RID: 348
	[SerializeField]
	private GameObject _pages;

	// Token: 0x0400015D RID: 349
	private GameObject _currentPage;

	// Token: 0x0400015E RID: 350
	private LogScroller _logScroller;

	// Token: 0x0400015F RID: 351
	private bool _muted;

	// Token: 0x04000160 RID: 352
	private Stack<GameObject> _pagesStack = new Stack<GameObject>();
}
