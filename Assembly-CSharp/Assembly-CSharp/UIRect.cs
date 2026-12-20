using System;
using UnityEngine;

// Token: 0x0200020B RID: 523
public abstract class UIRect : MonoBehaviour
{
	// Token: 0x170000EE RID: 238
	// (get) Token: 0x06000B96 RID: 2966 RVA: 0x00044519 File Offset: 0x00042719
	public GameObject cachedGameObject
	{
		get
		{
			if (this.mGo == null)
			{
				this.mGo = base.gameObject;
			}
			return this.mGo;
		}
	}

	// Token: 0x170000EF RID: 239
	// (get) Token: 0x06000B97 RID: 2967 RVA: 0x0004453B File Offset: 0x0004273B
	public Transform cachedTransform
	{
		get
		{
			if (this.mTrans == null)
			{
				this.mTrans = base.transform;
			}
			return this.mTrans;
		}
	}

	// Token: 0x170000F0 RID: 240
	// (get) Token: 0x06000B98 RID: 2968 RVA: 0x0004455D File Offset: 0x0004275D
	public Camera anchorCamera
	{
		get
		{
			if (!this.mCam || !this.mAnchorsCached)
			{
				this.ResetAnchors();
			}
			return this.mCam;
		}
	}

	// Token: 0x170000F1 RID: 241
	// (get) Token: 0x06000B99 RID: 2969 RVA: 0x00044580 File Offset: 0x00042780
	public bool isFullyAnchored
	{
		get
		{
			return this.leftAnchor.target && this.rightAnchor.target && this.topAnchor.target && this.bottomAnchor.target;
		}
	}

	// Token: 0x170000F2 RID: 242
	// (get) Token: 0x06000B9A RID: 2970 RVA: 0x000445D5 File Offset: 0x000427D5
	public virtual bool isAnchoredHorizontally
	{
		get
		{
			return this.leftAnchor.target || this.rightAnchor.target;
		}
	}

	// Token: 0x170000F3 RID: 243
	// (get) Token: 0x06000B9B RID: 2971 RVA: 0x000445FB File Offset: 0x000427FB
	public virtual bool isAnchoredVertically
	{
		get
		{
			return this.bottomAnchor.target || this.topAnchor.target;
		}
	}

	// Token: 0x170000F4 RID: 244
	// (get) Token: 0x06000B9C RID: 2972 RVA: 0x00044621 File Offset: 0x00042821
	public virtual bool canBeAnchored
	{
		get
		{
			return true;
		}
	}

	// Token: 0x170000F5 RID: 245
	// (get) Token: 0x06000B9D RID: 2973 RVA: 0x00044624 File Offset: 0x00042824
	public UIRect parent
	{
		get
		{
			if (!this.mParentFound)
			{
				this.mParentFound = true;
				this.mParent = NGUITools.FindInParents<UIRect>(this.cachedTransform.parent);
			}
			return this.mParent;
		}
	}

	// Token: 0x170000F6 RID: 246
	// (get) Token: 0x06000B9E RID: 2974 RVA: 0x00044654 File Offset: 0x00042854
	public UIRoot root
	{
		get
		{
			if (this.parent != null)
			{
				return this.mParent.root;
			}
			if (!this.mRootSet)
			{
				this.mRootSet = true;
				this.mRoot = NGUITools.FindInParents<UIRoot>(this.cachedTransform);
			}
			return this.mRoot;
		}
	}

	// Token: 0x170000F7 RID: 247
	// (get) Token: 0x06000B9F RID: 2975 RVA: 0x000446A4 File Offset: 0x000428A4
	public bool isAnchored
	{
		get
		{
			return (this.leftAnchor.target || this.rightAnchor.target || this.topAnchor.target || this.bottomAnchor.target) && this.canBeAnchored;
		}
	}

	// Token: 0x170000F8 RID: 248
	// (get) Token: 0x06000BA0 RID: 2976
	// (set) Token: 0x06000BA1 RID: 2977
	public abstract float alpha { get; set; }

	// Token: 0x06000BA2 RID: 2978
	public abstract float CalculateFinalAlpha(int frameID);

	// Token: 0x170000F9 RID: 249
	// (get) Token: 0x06000BA3 RID: 2979
	public abstract Vector3[] localCorners { get; }

	// Token: 0x170000FA RID: 250
	// (get) Token: 0x06000BA4 RID: 2980
	public abstract Vector3[] worldCorners { get; }

	// Token: 0x170000FB RID: 251
	// (get) Token: 0x06000BA5 RID: 2981 RVA: 0x00044704 File Offset: 0x00042904
	protected float cameraRayDistance
	{
		get
		{
			if (this.anchorCamera == null)
			{
				return 0f;
			}
			if (!this.mCam.orthographic)
			{
				Transform cachedTransform = this.cachedTransform;
				Transform transform = this.mCam.transform;
				Plane plane = new Plane(cachedTransform.rotation * Vector3.back, cachedTransform.position);
				Ray ray = new Ray(transform.position, transform.rotation * Vector3.forward);
				float result;
				if (plane.Raycast(ray, out result))
				{
					return result;
				}
			}
			return Mathf.Lerp(this.mCam.nearClipPlane, this.mCam.farClipPlane, 0.5f);
		}
	}

	// Token: 0x06000BA6 RID: 2982 RVA: 0x000447B0 File Offset: 0x000429B0
	public virtual void Invalidate(bool includeChildren)
	{
		this.mChanged = true;
		if (includeChildren)
		{
			for (int i = 0; i < this.mChildren.size; i++)
			{
				this.mChildren.buffer[i].Invalidate(true);
			}
		}
	}

	// Token: 0x06000BA7 RID: 2983 RVA: 0x000447F0 File Offset: 0x000429F0
	public virtual Vector3[] GetSides(Transform relativeTo)
	{
		if (this.anchorCamera != null)
		{
			return this.mCam.GetSides(this.cameraRayDistance, relativeTo);
		}
		Vector3 position = this.cachedTransform.position;
		for (int i = 0; i < 4; i++)
		{
			UIRect.mSides[i] = position;
		}
		if (relativeTo != null)
		{
			for (int j = 0; j < 4; j++)
			{
				UIRect.mSides[j] = relativeTo.InverseTransformPoint(UIRect.mSides[j]);
			}
		}
		return UIRect.mSides;
	}

	// Token: 0x06000BA8 RID: 2984 RVA: 0x00044878 File Offset: 0x00042A78
	protected Vector3 GetLocalPos(UIRect.AnchorPoint ac, Transform trans)
	{
		if (ac.targetCam == null)
		{
			this.FindCameraFor(ac);
		}
		if (this.anchorCamera == null || ac.targetCam == null)
		{
			return this.cachedTransform.localPosition;
		}
		Rect rect = ac.targetCam.rect;
		Vector3 vector = ac.targetCam.WorldToViewportPoint(ac.target.position);
		Vector3 vector2 = new Vector3(vector.x * rect.width + rect.x, vector.y * rect.height + rect.y, vector.z);
		vector2 = this.mCam.ViewportToWorldPoint(vector2);
		if (trans != null)
		{
			vector2 = trans.InverseTransformPoint(vector2);
		}
		vector2.x = Mathf.Floor(vector2.x + 0.5f);
		vector2.y = Mathf.Floor(vector2.y + 0.5f);
		return vector2;
	}

	// Token: 0x06000BA9 RID: 2985 RVA: 0x0004496D File Offset: 0x00042B6D
	protected virtual void OnEnable()
	{
		this.mUpdateFrame = -1;
		if (this.updateAnchors == UIRect.AnchorUpdate.OnEnable)
		{
			this.mAnchorsCached = false;
			this.mUpdateAnchors = true;
		}
		if (this.mStarted)
		{
			this.OnInit();
		}
		this.mUpdateFrame = -1;
	}

	// Token: 0x06000BAA RID: 2986 RVA: 0x000449A1 File Offset: 0x00042BA1
	protected virtual void OnInit()
	{
		this.mChanged = true;
		this.mRootSet = false;
		this.mParentFound = false;
		if (this.parent != null)
		{
			this.mParent.mChildren.Add(this);
		}
	}

	// Token: 0x06000BAB RID: 2987 RVA: 0x000449D7 File Offset: 0x00042BD7
	protected virtual void OnDisable()
	{
		if (this.mParent)
		{
			this.mParent.mChildren.Remove(this);
		}
		this.mParent = null;
		this.mRoot = null;
		this.mRootSet = false;
		this.mParentFound = false;
	}

	// Token: 0x06000BAC RID: 2988 RVA: 0x00044A14 File Offset: 0x00042C14
	protected virtual void Awake()
	{
		NGUITools.CheckForPrefabStage(base.gameObject);
		this.mStarted = false;
		this.mGo = base.gameObject;
		this.mTrans = base.transform;
	}

	// Token: 0x06000BAD RID: 2989 RVA: 0x00044A40 File Offset: 0x00042C40
	protected void Start()
	{
		this.mStarted = true;
		this.OnInit();
		this.OnStart();
	}

	// Token: 0x06000BAE RID: 2990 RVA: 0x00044A58 File Offset: 0x00042C58
	public void Update()
	{
		if (!this.mCam)
		{
			this.ResetAndUpdateAnchors();
			this.mUpdateFrame = -1;
		}
		else if (!this.mAnchorsCached)
		{
			this.ResetAnchors();
		}
		int frameCount = Time.frameCount;
		if (this.mUpdateFrame != frameCount)
		{
			if (this.updateAnchors == UIRect.AnchorUpdate.OnUpdate || this.mUpdateAnchors)
			{
				this.UpdateAnchorsInternal(frameCount);
			}
			this.OnUpdate();
		}
	}

	// Token: 0x06000BAF RID: 2991 RVA: 0x00044ABC File Offset: 0x00042CBC
	protected void UpdateAnchorsInternal(int frame)
	{
		this.mUpdateFrame = frame;
		this.mUpdateAnchors = false;
		bool flag = false;
		if (this.leftAnchor.target)
		{
			flag = true;
			if (this.leftAnchor.rect != null && this.leftAnchor.rect.mUpdateFrame != frame)
			{
				this.leftAnchor.rect.Update();
			}
		}
		if (this.bottomAnchor.target)
		{
			flag = true;
			if (this.bottomAnchor.rect != null && this.bottomAnchor.rect.mUpdateFrame != frame)
			{
				this.bottomAnchor.rect.Update();
			}
		}
		if (this.rightAnchor.target)
		{
			flag = true;
			if (this.rightAnchor.rect != null && this.rightAnchor.rect.mUpdateFrame != frame)
			{
				this.rightAnchor.rect.Update();
			}
		}
		if (this.topAnchor.target)
		{
			flag = true;
			if (this.topAnchor.rect != null && this.topAnchor.rect.mUpdateFrame != frame)
			{
				this.topAnchor.rect.Update();
			}
		}
		if (flag)
		{
			this.OnAnchor();
		}
	}

	// Token: 0x06000BB0 RID: 2992 RVA: 0x00044C0A File Offset: 0x00042E0A
	public void UpdateAnchors()
	{
		if (this.isAnchored)
		{
			this.mUpdateFrame = -1;
			this.mUpdateAnchors = true;
			this.UpdateAnchorsInternal(Time.frameCount);
		}
	}

	// Token: 0x06000BB1 RID: 2993
	protected abstract void OnAnchor();

	// Token: 0x06000BB2 RID: 2994 RVA: 0x00044C2D File Offset: 0x00042E2D
	public void SetAnchor(Transform t)
	{
		this.leftAnchor.target = t;
		this.rightAnchor.target = t;
		this.topAnchor.target = t;
		this.bottomAnchor.target = t;
		this.ResetAnchors();
		this.UpdateAnchors();
	}

	// Token: 0x06000BB3 RID: 2995 RVA: 0x00044C6C File Offset: 0x00042E6C
	public void SetAnchor(GameObject go)
	{
		Transform target = (go != null) ? go.transform : null;
		this.leftAnchor.target = target;
		this.rightAnchor.target = target;
		this.topAnchor.target = target;
		this.bottomAnchor.target = target;
		this.ResetAnchors();
		this.UpdateAnchors();
	}

	// Token: 0x06000BB4 RID: 2996 RVA: 0x00044CC8 File Offset: 0x00042EC8
	public void SetAnchor(GameObject go, int left, int bottom, int right, int top)
	{
		Transform target = (go != null) ? go.transform : null;
		this.leftAnchor.target = target;
		this.rightAnchor.target = target;
		this.topAnchor.target = target;
		this.bottomAnchor.target = target;
		this.leftAnchor.relative = 0f;
		this.rightAnchor.relative = 1f;
		this.bottomAnchor.relative = 0f;
		this.topAnchor.relative = 1f;
		this.leftAnchor.absolute = left;
		this.rightAnchor.absolute = right;
		this.bottomAnchor.absolute = bottom;
		this.topAnchor.absolute = top;
		this.ResetAnchors();
		this.UpdateAnchors();
	}

	// Token: 0x06000BB5 RID: 2997 RVA: 0x00044D98 File Offset: 0x00042F98
	public void SetAnchor(GameObject go, float left, float bottom, float right, float top)
	{
		Transform target = (go != null) ? go.transform : null;
		this.leftAnchor.target = target;
		this.rightAnchor.target = target;
		this.topAnchor.target = target;
		this.bottomAnchor.target = target;
		this.leftAnchor.relative = left;
		this.rightAnchor.relative = right;
		this.bottomAnchor.relative = bottom;
		this.topAnchor.relative = top;
		this.leftAnchor.absolute = 0;
		this.rightAnchor.absolute = 0;
		this.bottomAnchor.absolute = 0;
		this.topAnchor.absolute = 0;
		this.ResetAnchors();
		this.UpdateAnchors();
	}

	// Token: 0x06000BB6 RID: 2998 RVA: 0x00044E58 File Offset: 0x00043058
	public void SetAnchor(GameObject go, float left, int leftOffset, float bottom, int bottomOffset, float right, int rightOffset, float top, int topOffset)
	{
		Transform target = (go != null) ? go.transform : null;
		this.leftAnchor.target = target;
		this.rightAnchor.target = target;
		this.topAnchor.target = target;
		this.bottomAnchor.target = target;
		this.leftAnchor.relative = left;
		this.rightAnchor.relative = right;
		this.bottomAnchor.relative = bottom;
		this.topAnchor.relative = top;
		this.leftAnchor.absolute = leftOffset;
		this.rightAnchor.absolute = rightOffset;
		this.bottomAnchor.absolute = bottomOffset;
		this.topAnchor.absolute = topOffset;
		this.ResetAnchors();
		this.UpdateAnchors();
	}

	// Token: 0x06000BB7 RID: 2999 RVA: 0x00044F1C File Offset: 0x0004311C
	public void SetAnchor(float left, int leftOffset, float bottom, int bottomOffset, float right, int rightOffset, float top, int topOffset)
	{
		Transform parent = this.cachedTransform.parent;
		this.leftAnchor.target = parent;
		this.rightAnchor.target = parent;
		this.topAnchor.target = parent;
		this.bottomAnchor.target = parent;
		this.leftAnchor.relative = left;
		this.rightAnchor.relative = right;
		this.bottomAnchor.relative = bottom;
		this.topAnchor.relative = top;
		this.leftAnchor.absolute = leftOffset;
		this.rightAnchor.absolute = rightOffset;
		this.bottomAnchor.absolute = bottomOffset;
		this.topAnchor.absolute = topOffset;
		this.ResetAnchors();
		this.UpdateAnchors();
	}

	// Token: 0x06000BB8 RID: 3000 RVA: 0x00044FD8 File Offset: 0x000431D8
	public void SetScreenRect(int left, int top, int width, int height)
	{
		this.SetAnchor(0f, left, 1f, -top - height, 0f, left + width, 1f, -top);
	}

	// Token: 0x06000BB9 RID: 3001 RVA: 0x0004500C File Offset: 0x0004320C
	public void ResetAnchors()
	{
		this.mAnchorsCached = true;
		this.leftAnchor.rect = (this.leftAnchor.target ? this.leftAnchor.target.GetComponent<UIRect>() : null);
		this.bottomAnchor.rect = (this.bottomAnchor.target ? this.bottomAnchor.target.GetComponent<UIRect>() : null);
		this.rightAnchor.rect = (this.rightAnchor.target ? this.rightAnchor.target.GetComponent<UIRect>() : null);
		this.topAnchor.rect = (this.topAnchor.target ? this.topAnchor.target.GetComponent<UIRect>() : null);
		this.mCam = NGUITools.FindCameraForLayer(this.cachedGameObject.layer);
		this.FindCameraFor(this.leftAnchor);
		this.FindCameraFor(this.bottomAnchor);
		this.FindCameraFor(this.rightAnchor);
		this.FindCameraFor(this.topAnchor);
		this.mUpdateAnchors = true;
	}

	// Token: 0x06000BBA RID: 3002 RVA: 0x0004512D File Offset: 0x0004332D
	public void ResetAndUpdateAnchors()
	{
		this.ResetAnchors();
		this.UpdateAnchors();
	}

	// Token: 0x06000BBB RID: 3003
	public abstract void SetRect(float x, float y, float width, float height);

	// Token: 0x06000BBC RID: 3004 RVA: 0x0004513C File Offset: 0x0004333C
	private void FindCameraFor(UIRect.AnchorPoint ap)
	{
		if (ap.target == null || ap.rect != null)
		{
			ap.targetCam = null;
			return;
		}
		ap.targetCam = NGUITools.FindCameraForLayer(ap.target.gameObject.layer);
	}

	// Token: 0x06000BBD RID: 3005 RVA: 0x00045188 File Offset: 0x00043388
	public virtual void ParentHasChanged()
	{
		this.mParentFound = false;
		UIRect y = NGUITools.FindInParents<UIRect>(this.cachedTransform.parent);
		if (this.mParent != y)
		{
			if (this.mParent)
			{
				this.mParent.mChildren.Remove(this);
			}
			this.mParent = y;
			if (this.mParent)
			{
				this.mParent.mChildren.Add(this);
			}
			this.mRootSet = false;
		}
	}

	// Token: 0x06000BBE RID: 3006
	protected abstract void OnStart();

	// Token: 0x06000BBF RID: 3007 RVA: 0x00045206 File Offset: 0x00043406
	protected virtual void OnUpdate()
	{
	}

	// Token: 0x04000923 RID: 2339
	public UIRect.AnchorPoint leftAnchor = new UIRect.AnchorPoint();

	// Token: 0x04000924 RID: 2340
	public UIRect.AnchorPoint rightAnchor = new UIRect.AnchorPoint(1f);

	// Token: 0x04000925 RID: 2341
	public UIRect.AnchorPoint bottomAnchor = new UIRect.AnchorPoint();

	// Token: 0x04000926 RID: 2342
	public UIRect.AnchorPoint topAnchor = new UIRect.AnchorPoint(1f);

	// Token: 0x04000927 RID: 2343
	public UIRect.AnchorUpdate updateAnchors = UIRect.AnchorUpdate.OnUpdate;

	// Token: 0x04000928 RID: 2344
	[NonSerialized]
	protected GameObject mGo;

	// Token: 0x04000929 RID: 2345
	[NonSerialized]
	protected Transform mTrans;

	// Token: 0x0400092A RID: 2346
	[NonSerialized]
	protected BetterList<UIRect> mChildren = new BetterList<UIRect>();

	// Token: 0x0400092B RID: 2347
	[NonSerialized]
	protected bool mChanged = true;

	// Token: 0x0400092C RID: 2348
	[NonSerialized]
	protected bool mParentFound;

	// Token: 0x0400092D RID: 2349
	[NonSerialized]
	private bool mUpdateAnchors = true;

	// Token: 0x0400092E RID: 2350
	[NonSerialized]
	private int mUpdateFrame = -1;

	// Token: 0x0400092F RID: 2351
	[NonSerialized]
	private bool mAnchorsCached;

	// Token: 0x04000930 RID: 2352
	[NonSerialized]
	private UIRoot mRoot;

	// Token: 0x04000931 RID: 2353
	[NonSerialized]
	private UIRect mParent;

	// Token: 0x04000932 RID: 2354
	[NonSerialized]
	private bool mRootSet;

	// Token: 0x04000933 RID: 2355
	[NonSerialized]
	protected Camera mCam;

	// Token: 0x04000934 RID: 2356
	protected bool mStarted;

	// Token: 0x04000935 RID: 2357
	[NonSerialized]
	public float finalAlpha = 1f;

	// Token: 0x04000936 RID: 2358
	protected static Vector3[] mSides = new Vector3[4];

	// Token: 0x02000970 RID: 2416
	[Serializable]
	public class AnchorPoint
	{
		// Token: 0x06003F32 RID: 16178 RVA: 0x0019D468 File Offset: 0x0019B668
		public AnchorPoint()
		{
		}

		// Token: 0x06003F33 RID: 16179 RVA: 0x0019D470 File Offset: 0x0019B670
		public AnchorPoint(float relative)
		{
			this.relative = relative;
		}

		// Token: 0x06003F34 RID: 16180 RVA: 0x0019D47F File Offset: 0x0019B67F
		public void Set(float relative, float absolute)
		{
			this.relative = relative;
			this.absolute = Mathf.FloorToInt(absolute + 0.5f);
		}

		// Token: 0x06003F35 RID: 16181 RVA: 0x0019D49A File Offset: 0x0019B69A
		public void Set(Transform target, float relative, float absolute)
		{
			this.target = target;
			this.relative = relative;
			this.absolute = Mathf.FloorToInt(absolute + 0.5f);
		}

		// Token: 0x06003F36 RID: 16182 RVA: 0x0019D4BC File Offset: 0x0019B6BC
		public void SetToNearest(float abs0, float abs1, float abs2)
		{
			this.SetToNearest(0f, 0.5f, 1f, abs0, abs1, abs2);
		}

		// Token: 0x06003F37 RID: 16183 RVA: 0x0019D4D8 File Offset: 0x0019B6D8
		public void SetToNearest(float rel0, float rel1, float rel2, float abs0, float abs1, float abs2)
		{
			float num = Mathf.Abs(abs0);
			float num2 = Mathf.Abs(abs1);
			float num3 = Mathf.Abs(abs2);
			if (num < num2 && num < num3)
			{
				this.Set(rel0, abs0);
				return;
			}
			if (num2 < num && num2 < num3)
			{
				this.Set(rel1, abs1);
				return;
			}
			this.Set(rel2, abs2);
		}

		// Token: 0x06003F38 RID: 16184 RVA: 0x0019D52C File Offset: 0x0019B72C
		public void SetHorizontal(Transform parent, float localPos)
		{
			if (this.rect)
			{
				Vector3[] sides = this.rect.GetSides(parent);
				float num = Mathf.Lerp(sides[0].x, sides[2].x, this.relative);
				this.absolute = Mathf.FloorToInt(localPos - num + 0.5f);
				return;
			}
			Vector3 vector = this.target.position;
			if (parent != null)
			{
				vector = parent.InverseTransformPoint(vector);
			}
			this.absolute = Mathf.FloorToInt(localPos - vector.x + 0.5f);
		}

		// Token: 0x06003F39 RID: 16185 RVA: 0x0019D5C4 File Offset: 0x0019B7C4
		public void SetVertical(Transform parent, float localPos)
		{
			if (this.rect)
			{
				Vector3[] sides = this.rect.GetSides(parent);
				float num = Mathf.Lerp(sides[3].y, sides[1].y, this.relative);
				this.absolute = Mathf.FloorToInt(localPos - num + 0.5f);
				return;
			}
			Vector3 vector = this.target.position;
			if (parent != null)
			{
				vector = parent.InverseTransformPoint(vector);
			}
			this.absolute = Mathf.FloorToInt(localPos - vector.y + 0.5f);
		}

		// Token: 0x06003F3A RID: 16186 RVA: 0x0019D65C File Offset: 0x0019B85C
		public Vector3[] GetSides(Transform relativeTo)
		{
			if (this.target != null)
			{
				if (this.rect != null)
				{
					return this.rect.GetSides(relativeTo);
				}
				Camera component = this.target.GetComponent<Camera>();
				if (component != null)
				{
					return component.GetSides(relativeTo);
				}
			}
			return null;
		}

		// Token: 0x04003D4D RID: 15693
		public Transform target;

		// Token: 0x04003D4E RID: 15694
		public float relative;

		// Token: 0x04003D4F RID: 15695
		public int absolute;

		// Token: 0x04003D50 RID: 15696
		[NonSerialized]
		public UIRect rect;

		// Token: 0x04003D51 RID: 15697
		[NonSerialized]
		public Camera targetCam;
	}

	// Token: 0x02000971 RID: 2417
	[DoNotObfuscateNGUI]
	public enum AnchorUpdate
	{
		// Token: 0x04003D53 RID: 15699
		OnEnable,
		// Token: 0x04003D54 RID: 15700
		OnUpdate,
		// Token: 0x04003D55 RID: 15701
		OnStart
	}
}
