using System;
using System.Collections;
using UnityEngine;

// Token: 0x0200073C RID: 1852
[AddComponentMenu("NGUI/Interaction/Drag Object")]
public class UIJoystick : MonoBehaviour
{
	// Token: 0x06003541 RID: 13633 RVA: 0x00175787 File Offset: 0x00173987
	private void Awake()
	{
		this.userInitTouchPos = Vector3.zero;
	}

	// Token: 0x06003542 RID: 13634 RVA: 0x00175794 File Offset: 0x00173994
	private void Start()
	{
	}

	// Token: 0x06003543 RID: 13635 RVA: 0x00175796 File Offset: 0x00173996
	private void OnEnable()
	{
		this.ResetJoystick();
	}

	// Token: 0x06003544 RID: 13636 RVA: 0x0017579E File Offset: 0x0017399E
	private void OnDisable()
	{
	}

	// Token: 0x06003545 RID: 13637 RVA: 0x001757A0 File Offset: 0x001739A0
	private IEnumerator fadeOutJoystick()
	{
		yield return new WaitForSeconds(this.fadeOutDelay);
		foreach (UIWidget uiwidget in this.widgetsToFade)
		{
			Color color = uiwidget.color;
			color.a = this.fadeOutAlpha;
			TweenColor.Begin(uiwidget.gameObject, 0.5f, color).method = UITweener.Method.EaseOut;
		}
		yield break;
	}

	// Token: 0x06003546 RID: 13638 RVA: 0x001757B0 File Offset: 0x001739B0
	public void OnPress(bool pressed)
	{
		if (Game.Instance.IsDragging() && pressed)
		{
			return;
		}
		if (this.target != null)
		{
			this.Pressed = pressed;
			if (pressed)
			{
				base.StopAllCoroutines();
				if (Time.time < this.lastTapTime + this.doubleTapTimeWindow)
				{
					if (this.doubleTapMessageTarget != null && this.doubleTabMethodName != "")
					{
						this.doubleTapMessageTarget.SendMessage(this.doubleTabMethodName, SendMessageOptions.DontRequireReceiver);
						this.tapCount++;
					}
				}
				else
				{
					this.tapCount = 1;
				}
				this.lastTapTime = Time.time;
				Ray ray = UICamera.currentCamera.ScreenPointToRay(UICamera.lastEventPosition);
				float distance = 0f;
				Vector3 point = ray.GetPoint(distance);
				point.z = 0f;
				UIWidget[] array = this.widgetsToFade;
				for (int i = 0; i < array.Length; i++)
				{
					TweenColor.Begin(array[i].gameObject, 0.1f, Color.white).method = UITweener.Method.EaseIn;
				}
				if (this.centerOnPress)
				{
					this.CenterWidgets(point);
					return;
				}
				this.userInitTouchPos = this.target.position;
				this.OnDrag(Vector2.zero);
				return;
			}
			else
			{
				this.ResetJoystick();
			}
		}
	}

	// Token: 0x06003547 RID: 13639 RVA: 0x001758F4 File Offset: 0x00173AF4
	private void OnDrag(Vector2 _)
	{
		if (Game.Instance.IsDragging())
		{
			return;
		}
		Ray ray = UICamera.currentCamera.ScreenPointToRay(UICamera.lastEventPosition);
		float distance = 0f;
		Vector3 b = ray.GetPoint(distance) - this.userInitTouchPos;
		Vector3 vector = this.userInitTouchPos + b;
		vector.z = 0f;
		this.target.position = vector;
		float magnitude = this.target.localPosition.magnitude;
		if (magnitude < this.deadZone)
		{
			this.position = Vector2.zero;
			this.target.localPosition = this.position;
		}
		else if (magnitude > this.radius)
		{
			if (this.allowDragReposition)
			{
				float maxLength = magnitude - this.radius;
				Vector3 vector2 = Vector3.ClampMagnitude(this.target.localPosition, maxLength);
				vector2 = this.target.TransformVector(vector2);
				Vector3 vector3 = this.userInitTouchPos + vector2;
				this.CenterWidgets(vector3);
			}
			this.target.localPosition = Vector3.ClampMagnitude(this.target.localPosition, this.radius);
			this.position = this.target.localPosition;
		}
		if (this.analogOutput)
		{
			this.position = this.target.localPosition;
		}
		if (this.normalize)
		{
			this.position = this.position / this.radius * Mathf.InverseLerp(this.radius, this.deadZone, 1f);
		}
	}

	// Token: 0x06003548 RID: 13640 RVA: 0x00175A94 File Offset: 0x00173C94
	private void CenterWidgets(Vector3 position)
	{
		this.userInitTouchPos = position;
		Transform[] array = this.widgetsToCenter;
		for (int i = 0; i < array.Length; i++)
		{
			array[i].position = this.userInitTouchPos;
		}
	}

	// Token: 0x06003549 RID: 13641 RVA: 0x00175ACC File Offset: 0x00173CCC
	private void ResetJoystick()
	{
		this.userInitTouchPos = base.transform.TransformPoint(Vector3.zero);
		Transform[] array = this.widgetsToCenter;
		for (int i = 0; i < array.Length; i++)
		{
			array[i].position = this.userInitTouchPos;
		}
		this.tapCount = 0;
		this.position = Vector2.zero;
		this.target.position = this.userInitTouchPos;
		base.StartCoroutine(this.fadeOutJoystick());
	}

	// Token: 0x0600354A RID: 13642 RVA: 0x00175B42 File Offset: 0x00173D42
	public void Disable()
	{
		base.gameObject.SetActive(false);
	}

	// Token: 0x140000E9 RID: 233
	// (add) Token: 0x0600354B RID: 13643 RVA: 0x00175B50 File Offset: 0x00173D50
	// (remove) Token: 0x0600354C RID: 13644 RVA: 0x00175B88 File Offset: 0x00173D88
	public event Action DoubleClicked;

	// Token: 0x0600354D RID: 13645 RVA: 0x00175BBD File Offset: 0x00173DBD
	private void OnDoubleClick()
	{
		if (Game.Instance.IsInteracting())
		{
			return;
		}
		Action doubleClicked = this.DoubleClicked;
		if (doubleClicked == null)
		{
			return;
		}
		doubleClicked();
	}

	// Token: 0x04003308 RID: 13064
	public Transform target;

	// Token: 0x04003309 RID: 13065
	public Vector3 scale = Vector3.one;

	// Token: 0x0400330A RID: 13066
	public float radius = 40f;

	// Token: 0x0400330B RID: 13067
	public bool Pressed;

	// Token: 0x0400330C RID: 13068
	public bool centerOnPress = true;

	// Token: 0x0400330D RID: 13069
	public bool allowDragReposition = true;

	// Token: 0x0400330E RID: 13070
	private Vector3 userInitTouchPos;

	// Token: 0x0400330F RID: 13071
	public int tapCount;

	// Token: 0x04003310 RID: 13072
	public bool analogOutput;

	// Token: 0x04003311 RID: 13073
	public bool normalize;

	// Token: 0x04003312 RID: 13074
	public Vector2 position;

	// Token: 0x04003313 RID: 13075
	public float deadZone = 2f;

	// Token: 0x04003314 RID: 13076
	public float fadeOutAlpha = 0.2f;

	// Token: 0x04003315 RID: 13077
	public float fadeOutDelay = 1f;

	// Token: 0x04003316 RID: 13078
	public UIWidget[] widgetsToFade;

	// Token: 0x04003317 RID: 13079
	public Transform[] widgetsToCenter;

	// Token: 0x04003318 RID: 13080
	private float lastTapTime;

	// Token: 0x04003319 RID: 13081
	public float doubleTapTimeWindow = 0.5f;

	// Token: 0x0400331A RID: 13082
	public GameObject doubleTapMessageTarget;

	// Token: 0x0400331B RID: 13083
	public string doubleTabMethodName;

	// Token: 0x02000DEC RID: 3564
	public enum Mode
	{
		// Token: 0x040052E2 RID: 21218
		Fixed,
		// Token: 0x040052E3 RID: 21219
		Drag,
		// Token: 0x040052E4 RID: 21220
		Follow
	}
}
