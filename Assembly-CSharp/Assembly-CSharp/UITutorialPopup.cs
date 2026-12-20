using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Serialization;

// Token: 0x020006DB RID: 1755
public class UITutorialPopup : MonoBehaviour
{
	// Token: 0x06003322 RID: 13090 RVA: 0x0016869C File Offset: 0x0016689C
	public static bool Show(Tutorial tutorial, Action<bool> callback = null, float timeout = -1f)
	{
		if (tutorial == Tutorial.SwapButton && UIGame.Instance.ActionBar.IsSwapActive)
		{
			TutorialSequenceManager.SkipToStep(2);
			return true;
		}
		if (UIGame.Instance == null)
		{
			return false;
		}
		string str = (UIGame.ControlScheme == ControlScheme.PC) ? "PC" : "Mobile";
		string str2 = "UIElements/Tutorial";
		int num = (int)tutorial;
		GameObject gameObject = Resources.Load<GameObject>(str2 + num.ToString() + str);
		if (gameObject == null)
		{
			return false;
		}
		GameObject gameObject2 = UnityEngine.Object.Instantiate<GameObject>(gameObject, UIGame.Instance.Container);
		UITutorialPopup.instances.Add(gameObject2);
		UITutorialPopup component = gameObject2.GetComponent<UITutorialPopup>();
		component.callback = callback;
		if (component.Timeout <= 0f && timeout > 0f)
		{
			component.StartCoroutine(component.PopupTimeout(timeout));
		}
		return true;
	}

	// Token: 0x06003323 RID: 13091 RVA: 0x0016875E File Offset: 0x0016695E
	public IEnumerator PopupTimeout(float timeout)
	{
		DateTime goal = DateTime.UtcNow.AddSeconds((double)timeout);
		while (DateTime.UtcNow < goal)
		{
			yield return null;
		}
		float num = 1f;
		goal = DateTime.UtcNow.AddSeconds((double)num);
		float alpha = (float)(goal - DateTime.UtcNow).TotalSeconds;
		UIPanel panel = base.gameObject.GetComponent<UIPanel>();
		while (alpha > 0f)
		{
			alpha = (float)(goal - DateTime.UtcNow).TotalSeconds;
			panel.alpha = alpha;
			yield return null;
		}
		this.Close(false);
		yield break;
	}

	// Token: 0x06003324 RID: 13092 RVA: 0x00168774 File Offset: 0x00166974
	public static bool IsPopupShown(Tutorial tutorial)
	{
		using (List<GameObject>.Enumerator enumerator = UITutorialPopup.instances.GetEnumerator())
		{
			while (enumerator.MoveNext())
			{
				if (enumerator.Current.GetComponent<UITutorialPopup>().Tutorial == tutorial)
				{
					return true;
				}
			}
		}
		return false;
	}

	// Token: 0x06003325 RID: 13093 RVA: 0x001687D4 File Offset: 0x001669D4
	public static void Clear()
	{
		foreach (GameObject obj in UITutorialPopup.instances)
		{
			UnityEngine.Object.Destroy(obj);
		}
		UITutorialPopup.instances.Clear();
	}

	// Token: 0x06003326 RID: 13094 RVA: 0x00168830 File Offset: 0x00166A30
	private void OnEnable()
	{
		Session.MyPlayerData.QuestObjectiveUpdated += this.OnQuestObjectiveUpdated;
		if (this.Tutorial == Tutorial.Look)
		{
			Game.Instance.camController.CameraMoved += this.OnCameraMoved;
			InputManager.DisableInput();
		}
		else if (this.Tutorial == Tutorial.SelectTarget)
		{
			Entities.Instance.me.TargetSelected += this.OnTargetSelected;
		}
		else if (this.Tutorial == Tutorial.QuestTracker)
		{
			UIGame.Instance.QuestTracker.Compass.IsFlashing = true;
			UIGame.Instance.QuestTracker.IsPulsing = true;
		}
		else if (this.Tutorial != Tutorial.Combat)
		{
			if (this.Tutorial == Tutorial.Jump)
			{
				Entities.Instance.me.moveController.Jumped += this.OnJumped;
			}
			else if (this.Tutorial == Tutorial.SwapButton || this.Tutorial == Tutorial.CloseSwapButton)
			{
				UIActionBar actionBar = UIGame.Instance.ActionBar;
				actionBar.SwapPressed = (Action)Delegate.Combine(actionBar.SwapPressed, new Action(this.OnSwapPressed));
			}
			else if (this.Tutorial == Tutorial.ActionBarSwap)
			{
				UICustomActionSelection.CustomActionSelectionOpened += this.OnCustomActionSelectionOpened;
			}
		}
		if (this.Timeout > 0f)
		{
			base.StartCoroutine(this.PopupTimeout(this.Timeout));
		}
	}

	// Token: 0x06003327 RID: 13095 RVA: 0x00168990 File Offset: 0x00166B90
	private void OnDisable()
	{
		Session.MyPlayerData.QuestObjectiveUpdated -= this.OnQuestObjectiveUpdated;
		if (this.Tutorial == Tutorial.Look)
		{
			Game.Instance.camController.CameraMoved -= this.OnCameraMoved;
			Game.Instance.EnableControls();
			return;
		}
		if (this.Tutorial == Tutorial.SelectTarget)
		{
			Entities.Instance.me.TargetSelected -= this.OnTargetSelected;
			return;
		}
		if (this.Tutorial == Tutorial.QuestTracker)
		{
			UIGame.Instance.QuestTracker.Compass.IsFlashing = false;
			UIGame.Instance.QuestTracker.IsPulsing = false;
			return;
		}
		if (this.Tutorial == Tutorial.Jump)
		{
			Entities.Instance.me.moveController.Jumped -= this.OnJumped;
			return;
		}
		if (this.Tutorial == Tutorial.SwapButton)
		{
			UIActionBar actionBar = UIGame.Instance.ActionBar;
			actionBar.SwapPressed = (Action)Delegate.Remove(actionBar.SwapPressed, new Action(this.OnSwapPressed));
			return;
		}
		if (this.Tutorial == Tutorial.ActionBarSwap)
		{
			UICustomActionSelection.CustomActionSelectionOpened -= this.OnCustomActionSelectionOpened;
		}
	}

	// Token: 0x06003328 RID: 13096 RVA: 0x00168AB1 File Offset: 0x00166CB1
	private void OnSwapPressed()
	{
		this.Close(true);
	}

	// Token: 0x06003329 RID: 13097 RVA: 0x00168ABA File Offset: 0x00166CBA
	private void OnCustomActionSelectionOpened()
	{
		this.Close(true);
	}

	// Token: 0x0600332A RID: 13098 RVA: 0x00168AC3 File Offset: 0x00166CC3
	private void OnJumped()
	{
		if (this.Tutorial == Tutorial.Jump)
		{
			this.Close(true);
		}
	}

	// Token: 0x0600332B RID: 13099 RVA: 0x00168AD5 File Offset: 0x00166CD5
	private void OnTargetSelected(Entity entity)
	{
		if (this.Tutorial == Tutorial.SelectTarget)
		{
			this.Close(true);
		}
	}

	// Token: 0x0600332C RID: 13100 RVA: 0x00168AE7 File Offset: 0x00166CE7
	private void OnCameraMoved()
	{
		if (this.Tutorial == Tutorial.Look)
		{
			this.Close(true);
		}
	}

	// Token: 0x0600332D RID: 13101 RVA: 0x00168AF9 File Offset: 0x00166CF9
	private void OnQuestObjectiveUpdated(int index, int value)
	{
		if (this.Tutorial != Tutorial.Look)
		{
			this.Close(true);
		}
	}

	// Token: 0x0600332E RID: 13102 RVA: 0x00168B0B File Offset: 0x00166D0B
	private void Close(bool success = true)
	{
		UITutorialPopup.instances.Remove(base.gameObject);
		UnityEngine.Object.Destroy(base.gameObject);
		if (this.callback != null)
		{
			this.callback(success);
		}
	}

	// Token: 0x04003116 RID: 12566
	private static List<GameObject> instances = new List<GameObject>();

	// Token: 0x04003117 RID: 12567
	[FormerlySerializedAs("tutorial")]
	public Tutorial Tutorial;

	// Token: 0x04003118 RID: 12568
	public float Timeout = -1f;

	// Token: 0x04003119 RID: 12569
	private Action<bool> callback;
}
