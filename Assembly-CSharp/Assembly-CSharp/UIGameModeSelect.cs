using System;
using UnityEngine;

// Token: 0x02000630 RID: 1584
public class UIGameModeSelect : ModalWindow
{
	// Token: 0x06002891 RID: 10385 RVA: 0x000EDA6C File Offset: 0x000EBC6C
	private void OnEnable()
	{
		UIEventListener uieventListener = UIEventListener.Get(this.BtnStart.gameObject);
		uieventListener.onClick = (UIEventListener.VoidDelegate)Delegate.Combine(uieventListener.onClick, new UIEventListener.VoidDelegate(this.OnStartClick));
		UIEventListener uieventListener2 = UIEventListener.Get(this.BtnBack.gameObject);
		uieventListener2.onClick = (UIEventListener.VoidDelegate)Delegate.Combine(uieventListener2.onClick, new UIEventListener.VoidDelegate(this.OnBackClick));
		UIEventListener uieventListener3 = UIEventListener.Get(this.BtnSaga.gameObject);
		uieventListener3.onClick = (UIEventListener.VoidDelegate)Delegate.Combine(uieventListener3.onClick, new UIEventListener.VoidDelegate(this.OnSagaClick));
		UIEventListener uieventListener4 = UIEventListener.Get(this.BtnClassic.gameObject);
		uieventListener4.onClick = (UIEventListener.VoidDelegate)Delegate.Combine(uieventListener4.onClick, new UIEventListener.VoidDelegate(this.OnClassicClick));
	}

	// Token: 0x06002892 RID: 10386 RVA: 0x000EDB40 File Offset: 0x000EBD40
	private void OnDisable()
	{
		UIEventListener uieventListener = UIEventListener.Get(this.BtnStart.gameObject);
		uieventListener.onClick = (UIEventListener.VoidDelegate)Delegate.Remove(uieventListener.onClick, new UIEventListener.VoidDelegate(this.OnStartClick));
		UIEventListener uieventListener2 = UIEventListener.Get(this.BtnBack.gameObject);
		uieventListener2.onClick = (UIEventListener.VoidDelegate)Delegate.Remove(uieventListener2.onClick, new UIEventListener.VoidDelegate(this.OnBackClick));
		UIEventListener uieventListener3 = UIEventListener.Get(this.BtnSaga.gameObject);
		uieventListener3.onClick = (UIEventListener.VoidDelegate)Delegate.Remove(uieventListener3.onClick, new UIEventListener.VoidDelegate(this.OnSagaClick));
		UIEventListener uieventListener4 = UIEventListener.Get(this.BtnClassic.gameObject);
		uieventListener4.onClick = (UIEventListener.VoidDelegate)Delegate.Remove(uieventListener4.onClick, new UIEventListener.VoidDelegate(this.OnClassicClick));
	}

	// Token: 0x06002893 RID: 10387 RVA: 0x000EDC11 File Offset: 0x000EBE11
	private void OnSagaClick(GameObject go)
	{
		this.isNewProgression = true;
		this.Refresh();
	}

	// Token: 0x06002894 RID: 10388 RVA: 0x000EDC20 File Offset: 0x000EBE20
	private void OnClassicClick(GameObject go)
	{
		this.isNewProgression = false;
		this.Refresh();
	}

	// Token: 0x06002895 RID: 10389 RVA: 0x000EDC2F File Offset: 0x000EBE2F
	private void Update()
	{
		if (Input.GetKeyDown(KeyCode.Return) || Input.GetKeyDown(KeyCode.KeypadEnter) || Input.GetKeyDown(KeyCode.Escape) || Input.GetKeyDown(KeyCode.X))
		{
			this.Close();
		}
	}

	// Token: 0x06002896 RID: 10390 RVA: 0x000EDC60 File Offset: 0x000EBE60
	private void Refresh()
	{
		if (this.isNewProgression)
		{
			this.CategoryTitle.text = this.SagaTitle;
			this.CategoryDescription.text = this.SagaDescription;
			this.VisibleTexture.mainTexture = this.SagaTexture.mainTexture;
		}
		else
		{
			this.CategoryTitle.text = this.ClassicTitle;
			this.CategoryDescription.text = this.ClassicDescription;
			this.VisibleTexture.mainTexture = this.ClassicTexture.mainTexture;
		}
		this.ButtonLabel.text = "Play " + this.CategoryTitle.text;
		this.BtnStart.isEnabled = true;
	}

	// Token: 0x06002897 RID: 10391 RVA: 0x000EDD13 File Offset: 0x000EBF13
	protected void OnStartClick(GameObject go)
	{
		Action<bool> action = this.onStart;
		if (action != null)
		{
			action(this.isNewProgression);
		}
		this.Close();
	}

	// Token: 0x06002898 RID: 10392 RVA: 0x000EDD32 File Offset: 0x000EBF32
	protected void OnBackClick(GameObject go)
	{
		this.Close();
	}

	// Token: 0x06002899 RID: 10393 RVA: 0x000EDD3A File Offset: 0x000EBF3A
	protected override void Close()
	{
		UIGameModeSelect.mInstance = null;
		base.Close();
	}

	// Token: 0x0600289A RID: 10394 RVA: 0x000EDD48 File Offset: 0x000EBF48
	public static void Show(GameObject prefab, Action<bool> onStart)
	{
		if (UIGameModeSelect.mInstance == null)
		{
			GameObject gameObject = UnityEngine.Object.Instantiate<GameObject>(prefab, UIManager.Instance.transform);
			gameObject.name = "GameModeSelect";
			UIGameModeSelect uigameModeSelect = UIGameModeSelect.mInstance = gameObject.GetComponent<UIGameModeSelect>();
			UIGameModeSelect.mInstance.onStart = onStart;
			uigameModeSelect.Refresh();
			uigameModeSelect.Init();
		}
	}

	// Token: 0x04002666 RID: 9830
	public UIButton BtnStart;

	// Token: 0x04002667 RID: 9831
	public UIButton BtnBack;

	// Token: 0x04002668 RID: 9832
	public UIButton BtnSaga;

	// Token: 0x04002669 RID: 9833
	public UIButton BtnClassic;

	// Token: 0x0400266A RID: 9834
	public UILabel CategoryTitle;

	// Token: 0x0400266B RID: 9835
	public UILabel ButtonLabel;

	// Token: 0x0400266C RID: 9836
	public UILabel CategoryDescription;

	// Token: 0x0400266D RID: 9837
	public UITexture VisibleTexture;

	// Token: 0x0400266E RID: 9838
	public UITexture SagaTexture;

	// Token: 0x0400266F RID: 9839
	public UITexture ClassicTexture;

	// Token: 0x04002670 RID: 9840
	protected static UIGameModeSelect mInstance;

	// Token: 0x04002671 RID: 9841
	private Action<bool> onStart;

	// Token: 0x04002672 RID: 9842
	private bool isNewProgression;

	// Token: 0x04002673 RID: 9843
	private readonly string SagaDescription = "(Recommended) Embark on our new, relaunched adventure where your max level matches the current chapter, letting you progress in sync with the unfolding saga.\r\n\r\nWhether you're new or returning, Saga Mode offers meaningful growth and exclusive account-wide rewards as you experience a world reborn, one chapter at a time.";

	// Token: 0x04002674 RID: 9844
	private readonly string ClassicDescription = "Explore the old world with no restrictions. In Classic Mode, characters can level up to 50 and revisit all legacy content at their own pace, perfect for questing, farming, or catching up.\r\n\r\nFor a more balanced experience, Saga Mode offers progression that grows with the tale, chapter by chapter.";

	// Token: 0x04002675 RID: 9845
	private readonly string SagaTitle = "Saga Mode";

	// Token: 0x04002676 RID: 9846
	private readonly string ClassicTitle = "Classic Mode";
}
