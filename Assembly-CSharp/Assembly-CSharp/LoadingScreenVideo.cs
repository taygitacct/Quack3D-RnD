using System;
using UnityEngine;
using UnityEngine.Video;

// Token: 0x020005E7 RID: 1511
public class LoadingScreenVideo : MonoBehaviour
{
	// Token: 0x17000464 RID: 1124
	// (get) Token: 0x060025C0 RID: 9664 RVA: 0x000DCE3C File Offset: 0x000DB03C
	// (set) Token: 0x060025C1 RID: 9665 RVA: 0x000DCE43 File Offset: 0x000DB043
	public static LoadingScreenVideo Instance { get; private set; }

	// Token: 0x140000CA RID: 202
	// (add) Token: 0x060025C2 RID: 9666 RVA: 0x000DCE4C File Offset: 0x000DB04C
	// (remove) Token: 0x060025C3 RID: 9667 RVA: 0x000DCE84 File Offset: 0x000DB084
	public event Action PictureChanged;

	// Token: 0x17000465 RID: 1125
	// (get) Token: 0x060025C4 RID: 9668 RVA: 0x000DCEB9 File Offset: 0x000DB0B9
	public Texture Picture
	{
		get
		{
			if (!this.hasFrame)
			{
				return null;
			}
			return this.target;
		}
	}

	// Token: 0x060025C5 RID: 9669 RVA: 0x000DCECB File Offset: 0x000DB0CB
	public static void Create(GameObject host, VideoClip clip)
	{
		if (clip == null || LoadingScreenVideo.Instance != null)
		{
			return;
		}
		LoadingScreenVideo.Instance = host.AddComponent<LoadingScreenVideo>();
		LoadingScreenVideo.Instance.Setup(clip);
	}

	// Token: 0x060025C6 RID: 9670 RVA: 0x000DCEFC File Offset: 0x000DB0FC
	private void Setup(VideoClip clip)
	{
		this.target = new RenderTexture((int)clip.width, (int)clip.height, 0, RenderTextureFormat.ARGB32);
		this.target.name = "LoadingScreenVideo";
		this.player = base.gameObject.AddComponent<VideoPlayer>();
		this.player.playOnAwake = false;
		this.player.source = VideoSource.VideoClip;
		this.player.clip = clip;
		this.player.isLooping = true;
		this.player.skipOnDrop = true;
		this.player.waitForFirstFrame = true;
		this.player.timeUpdateMode = VideoTimeUpdateMode.UnscaledGameTime;
		this.player.audioOutputMode = VideoAudioOutputMode.None;
		this.player.renderMode = VideoRenderMode.RenderTexture;
		this.player.aspectRatio = VideoAspectRatio.Stretch;
		this.player.targetTexture = this.target;
		this.player.errorReceived += this.OnError;
		this.player.frameReady += this.OnFrameReady;
		this.player.sendFrameReadyEvents = true;
		this.player.Prepare();
		base.enabled = false;
	}

	// Token: 0x060025C7 RID: 9671 RVA: 0x000DD018 File Offset: 0x000DB218
	public void AddViewer()
	{
		this.viewers++;
		this.idleSeconds = 0f;
		this.stoppedSeconds = 0f;
		if (this.failed)
		{
			return;
		}
		base.enabled = true;
		if (!this.player.isPlaying)
		{
			this.player.Play();
		}
	}

	// Token: 0x060025C8 RID: 9672 RVA: 0x000DD071 File Offset: 0x000DB271
	public void RemoveViewer()
	{
		this.viewers = Mathf.Max(0, this.viewers - 1);
		this.idleSeconds = 0f;
	}

	// Token: 0x060025C9 RID: 9673 RVA: 0x000DD092 File Offset: 0x000DB292
	private void OnFrameReady(VideoPlayer source, long frame)
	{
		this.player.sendFrameReadyEvents = false;
		this.SetHasFrame(true);
	}

	// Token: 0x060025CA RID: 9674 RVA: 0x000DD0A8 File Offset: 0x000DB2A8
	private void Update()
	{
		if (this.viewers > 0)
		{
			if (this.hasFrame && !this.target.IsCreated())
			{
				this.player.sendFrameReadyEvents = true;
				this.SetHasFrame(false);
			}
			if (!this.player.isPlaying)
			{
				this.stoppedSeconds += Time.unscaledDeltaTime;
				if (this.stoppedSeconds >= 2f)
				{
					this.stoppedSeconds = 0f;
					this.player.Play();
					return;
				}
			}
			else
			{
				this.stoppedSeconds = 0f;
				if (!this.hasFrame && this.player.frame > 0L && this.target.IsCreated())
				{
					this.SetHasFrame(true);
				}
			}
			return;
		}
		this.idleSeconds += Time.unscaledDeltaTime;
		if (this.idleSeconds >= 5f)
		{
			this.Release();
			return;
		}
		if (this.idleSeconds >= 0.5f && this.player.isPlaying)
		{
			this.player.Pause();
		}
	}

	// Token: 0x060025CB RID: 9675 RVA: 0x000DD1AE File Offset: 0x000DB3AE
	private void Release()
	{
		this.player.Stop();
		this.player.sendFrameReadyEvents = true;
		this.target.Release();
		this.SetHasFrame(false);
		base.enabled = false;
	}

	// Token: 0x060025CC RID: 9676 RVA: 0x000DD1E0 File Offset: 0x000DB3E0
	private void SetHasFrame(bool value)
	{
		if (this.hasFrame == value)
		{
			return;
		}
		this.hasFrame = value;
		if (this.PictureChanged != null)
		{
			this.PictureChanged();
		}
	}

	// Token: 0x060025CD RID: 9677 RVA: 0x000DD206 File Offset: 0x000DB406
	private void OnError(VideoPlayer source, string message)
	{
		this.failed = true;
		this.Release();
		Debug.LogWarning("Loading screen video could not play, the still image is shown instead: " + message);
	}

	// Token: 0x060025CE RID: 9678 RVA: 0x000DD225 File Offset: 0x000DB425
	private void OnDestroy()
	{
		if (this.target != null)
		{
			this.target.Release();
			UnityEngine.Object.Destroy(this.target);
		}
		if (LoadingScreenVideo.Instance == this)
		{
			LoadingScreenVideo.Instance = null;
		}
	}

	// Token: 0x040023A0 RID: 9120
	private const float PauseAfterSeconds = 0.5f;

	// Token: 0x040023A1 RID: 9121
	private const float ReleaseAfterSeconds = 5f;

	// Token: 0x040023A2 RID: 9122
	private const float RestartAfterSeconds = 2f;

	// Token: 0x040023A5 RID: 9125
	private VideoPlayer player;

	// Token: 0x040023A6 RID: 9126
	private RenderTexture target;

	// Token: 0x040023A7 RID: 9127
	private int viewers;

	// Token: 0x040023A8 RID: 9128
	private bool hasFrame;

	// Token: 0x040023A9 RID: 9129
	private bool failed;

	// Token: 0x040023AA RID: 9130
	private float idleSeconds;

	// Token: 0x040023AB RID: 9131
	private float stoppedSeconds;
}
