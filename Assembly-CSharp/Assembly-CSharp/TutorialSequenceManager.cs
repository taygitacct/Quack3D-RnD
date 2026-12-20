using System;
using System.Collections;
using UnityEngine;

// Token: 0x020005A7 RID: 1447
public class TutorialSequenceManager : MonoBehaviour
{
	// Token: 0x06002440 RID: 9280 RVA: 0x000D5EC9 File Offset: 0x000D40C9
	private void Awake()
	{
		TutorialSequenceManager.instance = this;
	}

	// Token: 0x06002441 RID: 9281 RVA: 0x000D5ED4 File Offset: 0x000D40D4
	public static void SkipToStep(int stepNumber)
	{
		TutorialSequenceManager.instance.tutorialEnumerator.Current.Completed -= TutorialSequenceManager.instance.DoNextStep;
		int order = TutorialSequenceManager.instance.tutorialEnumerator.Current.Order;
		int num = stepNumber - order - 1;
		for (int i = 0; i < num; i++)
		{
			TutorialSequenceManager.instance.tutorialEnumerator.MoveNext();
		}
		TutorialSequenceManager.instance.DoNextStep();
	}

	// Token: 0x06002442 RID: 9282 RVA: 0x000D5F48 File Offset: 0x000D4148
	public static bool Show(Tutorial tutorial, Action callback = null)
	{
		if (TutorialSequenceManager.instance == null)
		{
			GameObject gameObject = new GameObject("Tutorial Sequence Manager");
			UnityEngine.Object.DontDestroyOnLoad(gameObject);
			TutorialSequenceManager.instance = gameObject.AddComponent<TutorialSequenceManager>();
		}
		TutorialStep[] array = Resources.LoadAll<TutorialStep>("TutorialSequences/" + tutorial.ToString());
		if (array == null || array.Length == 0)
		{
			return false;
		}
		if (TutorialSequenceManager.instance.isPlaying && TutorialSequenceManager.instance.Tutorial == tutorial)
		{
			return false;
		}
		TutorialSequenceManager.instance.Initialize(tutorial, array, callback);
		return true;
	}

	// Token: 0x06002443 RID: 9283 RVA: 0x000D5FCC File Offset: 0x000D41CC
	private void Initialize(Tutorial tutorial, TutorialStep[] tutorialSteps, Action callback)
	{
		if (this.tutorialEnumerator != null && this.tutorialEnumerator.Current != null)
		{
			this.tutorialEnumerator.Current.Completed -= this.DoNextStep;
			this.tutorialEnumerator.Dispose();
			this.tutorialEnumerator = null;
			if (this.coroutine != null)
			{
				base.StopCoroutine(this.coroutine);
			}
			if (this.subcoroutine != null)
			{
				base.StopCoroutine(this.subcoroutine);
			}
		}
		this.isPlaying = true;
		this.Tutorial = tutorial;
		this.callback = callback;
		this.tutorialEnumerator = new TutorialEnumerator(tutorialSteps);
		this.DoNextStep();
	}

	// Token: 0x06002444 RID: 9284 RVA: 0x000D6071 File Offset: 0x000D4271
	private void DoNextStep()
	{
		if (this.coroutine != null)
		{
			base.StopCoroutine(this.coroutine);
		}
		this.coroutine = base.StartCoroutine(this.DoNextStepCoroutine());
	}

	// Token: 0x06002445 RID: 9285 RVA: 0x000D6099 File Offset: 0x000D4299
	public static void NextStep()
	{
		TutorialSequenceManager.instance.DoNextStep();
	}

	// Token: 0x06002446 RID: 9286 RVA: 0x000D60A5 File Offset: 0x000D42A5
	private IEnumerator DoNextStepCoroutine()
	{
		if (this.tutorialEnumerator.Current != null)
		{
			this.tutorialEnumerator.Current.Completed -= this.DoNextStep;
		}
		if (this.tutorialEnumerator.MoveNext())
		{
			this.tutorialEnumerator.Current.Completed += this.DoNextStep;
			this.subcoroutine = base.StartCoroutine(this.tutorialEnumerator.Current.Start());
			while (!this.tutorialEnumerator.Current.IsStarted)
			{
				yield return new WaitForEndOfFrame();
			}
		}
		else
		{
			this.Close();
		}
		yield break;
	}

	// Token: 0x06002447 RID: 9287 RVA: 0x000D60B4 File Offset: 0x000D42B4
	public static void EndSequence()
	{
		if (TutorialSequenceManager.instance != null)
		{
			TutorialStep tutorialStep = TutorialSequenceManager.instance.tutorialEnumerator.Current;
			if (tutorialStep != null)
			{
				tutorialStep.Completed -= TutorialSequenceManager.instance.DoNextStep;
			}
			TutorialSequenceManager.instance.Close();
		}
	}

	// Token: 0x06002448 RID: 9288 RVA: 0x000D6108 File Offset: 0x000D4308
	private void Close()
	{
		if (this.coroutine != null)
		{
			base.StopCoroutine(this.coroutine);
		}
		this.tutorialEnumerator.Dispose();
		this.tutorialEnumerator = null;
		if (this.callback != null)
		{
			this.callback();
		}
		this.isPlaying = false;
	}

	// Token: 0x04002267 RID: 8807
	private static TutorialSequenceManager instance;

	// Token: 0x04002268 RID: 8808
	public Tutorial Tutorial;

	// Token: 0x04002269 RID: 8809
	private Action callback;

	// Token: 0x0400226A RID: 8810
	private TutorialEnumerator tutorialEnumerator;

	// Token: 0x0400226B RID: 8811
	private Coroutine coroutine;

	// Token: 0x0400226C RID: 8812
	private Coroutine subcoroutine;

	// Token: 0x0400226D RID: 8813
	private bool isPlaying;
}
