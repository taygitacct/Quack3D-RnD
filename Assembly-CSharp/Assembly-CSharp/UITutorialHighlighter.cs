using System;
using System.Collections;
using UnityEngine;

// Token: 0x020006DA RID: 1754
public class UITutorialHighlighter : MonoBehaviour
{
	// Token: 0x06003314 RID: 13076 RVA: 0x0016810A File Offset: 0x0016630A
	private void OnEnable()
	{
		HighlightTargets.TargetRemoved += this.OnTargetRemoved;
	}

	// Token: 0x06003315 RID: 13077 RVA: 0x0016811D File Offset: 0x0016631D
	private void OnDisable()
	{
		HighlightTargets.TargetRemoved -= this.OnTargetRemoved;
	}

	// Token: 0x06003316 RID: 13078 RVA: 0x00168130 File Offset: 0x00166330
	public void OnTargetRemoved(HighlightTarget removedTarget)
	{
		if (this.target == null)
		{
			return;
		}
		HighlightTarget component = this.target.GetComponent<HighlightTarget>();
		if (component != null && component == removedTarget)
		{
			this.StartTimeoutTimer(1f);
		}
	}

	// Token: 0x06003317 RID: 13079 RVA: 0x00168175 File Offset: 0x00166375
	public static void ShowFadeOnly()
	{
		UITutorialHighlighter.ShowFadeAndHighlightTarget(null);
	}

	// Token: 0x06003318 RID: 13080 RVA: 0x00168180 File Offset: 0x00166380
	public static void ShowFadeAndHighlightTarget(GameObject target)
	{
		UITutorialHighlighter.ShowFadeAndHighlightTarget(target, HighlightPointerLocation.None, default(Vector2), -1f);
	}

	// Token: 0x06003319 RID: 13081 RVA: 0x001681A2 File Offset: 0x001663A2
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
		TutorialSequenceManager.EndSequence();
		UITutorialHighlighter.Close();
		yield break;
	}

	// Token: 0x0600331A RID: 13082 RVA: 0x001681B8 File Offset: 0x001663B8
	public static void ShowFadeAndHighlightTarget(GameObject target, HighlightPointerLocation pointerLocation, Vector2 pointerOffset, float timeout = -1f)
	{
		if (UITutorialHighlighter.instance != null)
		{
			UITutorialHighlighter.Close();
		}
		if (timeout <= 0f)
		{
			Game.Instance.DisableControls();
		}
		UITutorialHighlighter.instance = UnityEngine.Object.Instantiate<GameObject>(Resources.Load<GameObject>("TutorialHighlighter"), UIGame.Instance.Container).GetComponent<UITutorialHighlighter>();
		if (target != null)
		{
			UITutorialHighlighter.instance.Initialize(target, pointerLocation, pointerOffset);
		}
		else
		{
			UITutorialHighlighter.instance.LeftPointer.SetActive(false);
			UITutorialHighlighter.instance.RightPointer.SetActive(false);
			UITutorialHighlighter.instance.UpPointer.SetActive(false);
			UITutorialHighlighter.instance.DownPointer.SetActive(false);
			UITutorialHighlighter.instance.Glow.SetActive(false);
		}
		UITutorialHighlighter.instance.StopAllCoroutines();
		if (timeout > 0f)
		{
			UITutorialHighlighter.instance.StartTimeoutTimer(timeout);
			return;
		}
		UITutorialHighlighter.instance.Fade.SetActive(true);
	}

	// Token: 0x0600331B RID: 13083 RVA: 0x001682A2 File Offset: 0x001664A2
	private void StartTimeoutTimer(float timeout)
	{
		base.StopAllCoroutines();
		base.StartCoroutine(this.PopupTimeout(timeout));
	}

	// Token: 0x0600331C RID: 13084 RVA: 0x001682B8 File Offset: 0x001664B8
	private void Initialize(GameObject target, HighlightPointerLocation pointerLocation, Vector2 pointerOffset)
	{
		this.target = target;
		this.pointerLocation = pointerLocation;
		this.pointerOffset = pointerOffset;
		this.panel = target.AddComponent<UIPanel>();
		this.panel.depth = 100000;
		HighlightTargets.DetectRemoval = false;
		target.SetActive(false);
		target.SetActive(true);
		HighlightTargets.DetectRemoval = true;
		this.LeftPointer.SetActive(false);
		this.RightPointer.SetActive(false);
		this.UpPointer.SetActive(false);
		this.DownPointer.SetActive(false);
		this.Glow.SetActive(true);
		switch (pointerLocation)
		{
		case HighlightPointerLocation.Up:
			this.UpPointer.SetActive(true);
			this.ShineAnimator.SetTrigger("Play");
			break;
		case HighlightPointerLocation.Down:
			this.DownPointer.SetActive(true);
			this.ShineAnimator.SetTrigger("Play");
			break;
		case HighlightPointerLocation.Left:
			this.LeftPointer.SetActive(true);
			this.ShineAnimator.SetTrigger("Play");
			break;
		case HighlightPointerLocation.Right:
			this.RightPointer.SetActive(true);
			this.ShineAnimator.SetTrigger("Play");
			break;
		}
		this.UpdatePointerPosition();
	}

	// Token: 0x0600331D RID: 13085 RVA: 0x001683E0 File Offset: 0x001665E0
	private void Update()
	{
		this.UpdatePointerPosition();
	}

	// Token: 0x0600331E RID: 13086 RVA: 0x001683E8 File Offset: 0x001665E8
	private void UpdatePointerPosition()
	{
		if (this.target == null)
		{
			return;
		}
		Bounds bounds = NGUIMath.CalculateAbsoluteWidgetBounds(this.target.transform);
		if (Vector3.Distance(bounds.center, Vector3.positiveInfinity) < 1f)
		{
			return;
		}
		switch (this.pointerLocation)
		{
		case HighlightPointerLocation.Up:
			this.PointerTransform.position = bounds.max + Vector3.left * (bounds.size.x / 2f);
			break;
		case HighlightPointerLocation.Down:
			this.PointerTransform.position = bounds.min + Vector3.right * (bounds.size.x / 2f);
			break;
		case HighlightPointerLocation.Left:
			this.PointerTransform.position = bounds.min + Vector3.up * (bounds.size.y / 2f);
			break;
		case HighlightPointerLocation.Right:
			this.PointerTransform.position = bounds.max + Vector3.down * (bounds.size.y / 2f);
			break;
		}
		this.PointerTransform.localPosition += this.pointerOffset;
		Bounds bounds2 = NGUIMath.CalculateRelativeWidgetBounds(this.target.transform);
		this.ShineAnimator.transform.position = bounds.center;
		this.Glow.transform.position = bounds.center;
		this.Glow.GetComponent<UIWidget>().width = (int)(bounds2.size.x * 3f);
		this.Glow.GetComponent<UIWidget>().height = (int)(bounds2.size.y * 3f);
	}

	// Token: 0x0600331F RID: 13087 RVA: 0x001685CC File Offset: 0x001667CC
	public static void Close()
	{
		if (Game.Instance != null)
		{
			Game.Instance.EnableControls();
		}
		if (UITutorialHighlighter.instance != null)
		{
			UITutorialHighlighter.instance.StopAllCoroutines();
			UnityEngine.Object.Destroy(UITutorialHighlighter.instance.panel);
			UnityEngine.Object.Destroy(UITutorialHighlighter.instance.gameObject);
		}
	}

	// Token: 0x06003320 RID: 13088 RVA: 0x00168628 File Offset: 0x00166828
	public static void HidePointer()
	{
		if (UITutorialHighlighter.instance != null)
		{
			UITutorialHighlighter.instance.LeftPointer.SetActive(false);
			UITutorialHighlighter.instance.RightPointer.SetActive(false);
			UITutorialHighlighter.instance.UpPointer.SetActive(false);
			UITutorialHighlighter.instance.DownPointer.SetActive(false);
			UITutorialHighlighter.instance.Glow.SetActive(false);
		}
	}

	// Token: 0x04003107 RID: 12551
	private const int PanelDepth = 100000;

	// Token: 0x04003108 RID: 12552
	private const float GlowPaddingScaleFactor = 3f;

	// Token: 0x04003109 RID: 12553
	private static UITutorialHighlighter instance;

	// Token: 0x0400310A RID: 12554
	public Transform PointerTransform;

	// Token: 0x0400310B RID: 12555
	public GameObject LeftPointer;

	// Token: 0x0400310C RID: 12556
	public GameObject RightPointer;

	// Token: 0x0400310D RID: 12557
	public GameObject UpPointer;

	// Token: 0x0400310E RID: 12558
	public GameObject DownPointer;

	// Token: 0x0400310F RID: 12559
	public GameObject Glow;

	// Token: 0x04003110 RID: 12560
	public Animator ShineAnimator;

	// Token: 0x04003111 RID: 12561
	public GameObject Fade;

	// Token: 0x04003112 RID: 12562
	private UIPanel panel;

	// Token: 0x04003113 RID: 12563
	private GameObject target;

	// Token: 0x04003114 RID: 12564
	private HighlightPointerLocation pointerLocation;

	// Token: 0x04003115 RID: 12565
	private Vector2 pointerOffset;
}
