using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using StatCurves;
using UnityEngine;

// Token: 0x020005DB RID: 1499
public class IMGUIColorPicker : IDisposable
{
	// Token: 0x06002572 RID: 9586 RVA: 0x000DB138 File Offset: 0x000D9338
	public void Dispose()
	{
		if (this.svTex != null)
		{
			UnityEngine.Object.Destroy(this.svTex);
			this.svTex = null;
		}
		if (this.hueTex != null)
		{
			UnityEngine.Object.Destroy(this.hueTex);
			this.hueTex = null;
		}
	}

	// Token: 0x06002573 RID: 9587 RVA: 0x000DB185 File Offset: 0x000D9385
	public static GUIContent Tip(string text, string tooltip)
	{
		return new GUIContent(text, tooltip);
	}

	// Token: 0x06002574 RID: 9588 RVA: 0x000DB190 File Offset: 0x000D9390
	public static void DropFocusOnLayoutChange(ref int lastControlCount)
	{
		int controlID = GUIUtility.GetControlID(FocusType.Passive);
		if (Event.current.type != EventType.Layout)
		{
			return;
		}
		if (lastControlCount != 0 && controlID != lastControlCount)
		{
			GUIUtility.keyboardControl = 0;
			GUIUtility.hotControl = 0;
		}
		lastControlCount = controlID;
	}

	// Token: 0x06002575 RID: 9589 RVA: 0x000DB1CC File Offset: 0x000D93CC
	public static void DrawTooltip(Rect windowRect)
	{
		string tooltip = GUI.tooltip;
		if (string.IsNullOrEmpty(tooltip) || Event.current.type != EventType.Repaint)
		{
			return;
		}
		Vector2 mousePosition = Event.current.mousePosition;
		if (mousePosition.x < 0f || mousePosition.y < 0f || mousePosition.x > windowRect.width || mousePosition.y > windowRect.height)
		{
			return;
		}
		if (tooltip != IMGUIColorPicker.hoverTip || Time.frameCount - IMGUIColorPicker.hoverFrame > 2)
		{
			IMGUIColorPicker.hoverTip = tooltip;
			IMGUIColorPicker.hoverSince = Time.unscaledTime;
		}
		IMGUIColorPicker.hoverFrame = Time.frameCount;
		float num = Time.unscaledTime - IMGUIColorPicker.hoverSince;
		if (num < 0.5f || num > 4.5f)
		{
			return;
		}
		if (IMGUIColorPicker.tooltipStyle == null)
		{
			IMGUIColorPicker.tooltipBg = new Texture2D(1, 1, TextureFormat.RGBA32, false)
			{
				hideFlags = HideFlags.HideAndDontSave
			};
			IMGUIColorPicker.tooltipBg.SetPixel(0, 0, new Color(0.02f, 0.02f, 0.03f, 0.97f));
			IMGUIColorPicker.tooltipBg.Apply();
			IMGUIColorPicker.tooltipStyle = new GUIStyle(GUI.skin.label)
			{
				wordWrap = true,
				padding = new RectOffset(6, 6, 4, 4)
			};
			IMGUIColorPicker.tooltipStyle.normal.background = IMGUIColorPicker.tooltipBg;
			IMGUIColorPicker.tooltipStyle.normal.textColor = new Color(0.95f, 0.95f, 0.85f);
		}
		GUIContent content = new GUIContent(tooltip);
		float num2 = Mathf.Min(new float[]
		{
			260f,
			IMGUIColorPicker.tooltipStyle.CalcSize(content).x + 2f,
			windowRect.width - 8f
		});
		float num3 = IMGUIColorPicker.tooltipStyle.CalcHeight(content, num2);
		float x = Mathf.Clamp(mousePosition.x + 12f, 4f, windowRect.width - num2 - 4f);
		float num4 = mousePosition.y + 18f;
		if (num4 + num3 > windowRect.height - 4f)
		{
			num4 = mousePosition.y - num3 - 6f;
		}
		GUI.Label(new Rect(x, num4, num2, num3), content, IMGUIColorPicker.tooltipStyle);
	}

	// Token: 0x06002576 RID: 9590 RVA: 0x000DB400 File Offset: 0x000D9600
	public static Texture2D EyeIcon(bool open)
	{
		if (open && IMGUIColorPicker.eyeOpen != null)
		{
			return IMGUIColorPicker.eyeOpen;
		}
		if (!open && IMGUIColorPicker.eyeClosed != null)
		{
			return IMGUIColorPicker.eyeClosed;
		}
		Texture2D texture2D = new Texture2D(32, 32, TextureFormat.RGBA32, false)
		{
			hideFlags = HideFlags.HideAndDontSave,
			filterMode = FilterMode.Bilinear
		};
		Color[] array = new Color[1024];
		for (int i = 0; i < 32; i++)
		{
			for (int j = 0; j < 32; j++)
			{
				int num = 0;
				for (int k = 0; k < 4; k++)
				{
					for (int l = 0; l < 4; l++)
					{
						float num2 = ((float)j + ((float)l + 0.5f) / 4f) / 32f * 2f - 1f;
						float num3 = ((float)i + ((float)k + 0.5f) / 4f) / 32f * 2f - 1f;
						if (IMGUIColorPicker.EyeInk(num2 * 1.08f, num3 * 1.08f, open))
						{
							num++;
						}
					}
				}
				array[i * 32 + j] = new Color(1f, 1f, 1f, (float)num / 16f);
			}
		}
		texture2D.SetPixels(array);
		texture2D.Apply();
		if (open)
		{
			IMGUIColorPicker.eyeOpen = texture2D;
		}
		else
		{
			IMGUIColorPicker.eyeClosed = texture2D;
		}
		return texture2D;
	}

	// Token: 0x06002577 RID: 9591 RVA: 0x000DB55C File Offset: 0x000D975C
	private static bool EyeInk(float u, float v, bool open)
	{
		if (!open)
		{
			float num = Mathf.Abs(v - u) / 1.41421f;
			bool flag = Mathf.Abs(u) <= 0.85f && Mathf.Abs(v) <= 0.85f;
			if (flag && num <= 0.075f)
			{
				return true;
			}
			if (flag && num <= 0.19f)
			{
				return false;
			}
		}
		if (Mathf.Abs(u) > 1f)
		{
			return false;
		}
		float num2 = 0.58f * (1f - u * u);
		bool flag2 = Mathf.Abs(v) <= num2;
		bool flag3 = Mathf.Abs(v) <= num2 - 0.15f && Mathf.Abs(u) < 0.86f;
		bool flag4 = u * u + v * v <= 0.072900005f;
		return (flag2 && !flag3) || flag4;
	}

	// Token: 0x1700045B RID: 1115
	// (get) Token: 0x06002578 RID: 9592 RVA: 0x000DB624 File Offset: 0x000D9824
	public static GUIStyle HelpBoxStyle
	{
		get
		{
			if (IMGUIColorPicker.helpBoxStyle == null)
			{
				IMGUIColorPicker.helpBoxStyle = new GUIStyle(GUI.skin.box)
				{
					wordWrap = true,
					alignment = TextAnchor.UpperLeft,
					richText = true
				};
				IMGUIColorPicker.helpBoxStyle.normal.textColor = new Color(0.9f, 0.9f, 0.9f);
			}
			return IMGUIColorPicker.helpBoxStyle;
		}
	}

	// Token: 0x06002579 RID: 9593 RVA: 0x000DB68C File Offset: 0x000D988C
	public static bool ShowsColorChannel(EquipItemSlot slot, int itemID, int channel)
	{
		return Array.IndexOf<EquipItemSlot>(IMGUIColorPicker.CompositedSlots, slot) >= 0 || (AssetController.ItemShaderHas(itemID, IMGUIColorPicker.ColorChannelFeatures[channel]) ?? true);
	}

	// Token: 0x0600257A RID: 9594 RVA: 0x000DB6CC File Offset: 0x000D98CC
	public static int BlendModeChannels(EquipItemSlot slot, int itemID, byte colorType)
	{
		if (Array.IndexOf<EquipItemSlot>(IMGUIColorPicker.CompositedSlots, slot) >= 0)
		{
			if (colorType == 0)
			{
				return 0;
			}
			if (colorType != 2 && colorType != 4)
			{
				return 3;
			}
			return 2;
		}
		else
		{
			bool? flag = AssetController.ItemShaderHas(itemID, AssetController.ItemShaderFeatures.BlendModes);
			bool flag2 = true;
			if (!(flag.GetValueOrDefault() == flag2 & flag != null))
			{
				return 0;
			}
			return 3;
		}
	}

	// Token: 0x0600257B RID: 9595 RVA: 0x000DB71C File Offset: 0x000D991C
	public static bool DrawBlendMode(string channel, ref byte mode)
	{
		GUILayout.BeginHorizontal(Array.Empty<GUILayoutOption>());
		GUILayout.Label(IMGUIColorPicker.Tip(channel + " blend", "How the " + channel + " dye is applied"), new GUILayoutOption[]
		{
			GUILayout.Width(60f)
		});
		int num = ((int)mode < IMGUIColorPicker.BlendModeContents.Length) ? ((int)mode) : -1;
		int num2 = GUILayout.Toolbar(num, IMGUIColorPicker.BlendModeContents, Array.Empty<GUILayoutOption>());
		GUILayout.EndHorizontal();
		if (num2 == num || num2 < 0)
		{
			return false;
		}
		mode = (byte)num2;
		return true;
	}

	// Token: 0x0600257C RID: 9596 RVA: 0x000DB7A4 File Offset: 0x000D99A4
	public bool DrawChannel(int index, string label, ref string hex, ref Vector3 hsv, GUIStyle warnInlineStyle, Action<Action> defer)
	{
		bool result = false;
		GUILayout.BeginHorizontal(Array.Empty<GUILayoutOption>());
		Rect rect = GUILayoutUtility.GetRect(44f, 44f, new GUILayoutOption[]
		{
			GUILayout.Width(44f),
			GUILayout.Height(44f)
		});
		if (GUI.Button(rect, new GUIContent("", (this.OpenChannel == index) ? "Close the color picker" : ("Open the color picker for " + label)), GUIStyle.none))
		{
			defer(delegate
			{
				this.OpenChannel = ((this.OpenChannel == index) ? -1 : index);
				this.dragArea = IMGUIColorPicker.DragArea.None;
				this.anchorFrame = Time.frameCount;
				this.anchorMeasured = false;
			});
		}
		Color color = GUI.color;
		GUI.color = ((this.OpenChannel == index) ? Color.yellow : Color.gray);
		GUI.DrawTexture(rect, Texture2D.whiteTexture);
		GUI.color = IMGUIColorPicker.HexToColor(hex);
		GUI.DrawTexture(new Rect(rect.x + 2f, rect.y + 2f, rect.width - 4f, rect.height - 4f), Texture2D.whiteTexture);
		GUI.color = color;
		GUILayout.BeginVertical(Array.Empty<GUILayoutOption>());
		GUILayout.BeginHorizontal(Array.Empty<GUILayoutOption>());
		GUILayout.Label(label, new GUILayoutOption[]
		{
			GUILayout.Width((float)((label.Length > 1) ? 70 : 14))
		});
		string text = IMGUIColorPicker.NormalizeHex(GUILayout.TextField(hex, 7, new GUILayoutOption[]
		{
			GUILayout.Width(70f)
		}));
		if (text != hex)
		{
			hex = text;
			if (IMGUIColorPicker.IsValidHex(text))
			{
				hsv = IMGUIColorPicker.HexToHsv(text);
				result = true;
			}
		}
		GUILayout.Label((text.Length > 0 && !IMGUIColorPicker.IsValidHex(text)) ? "invalid" : "", warnInlineStyle, new GUILayoutOption[]
		{
			GUILayout.Width(60f)
		});
		GUILayout.EndHorizontal();
		GUILayout.Label((this.OpenChannel == index) ? "click swatch to close" : "click swatch to pick", Array.Empty<GUILayoutOption>());
		GUILayout.EndVertical();
		GUILayout.EndHorizontal();
		if (this.OpenChannel == index)
		{
			if (this.popupChanged)
			{
				this.popupChanged = false;
				hsv = this.popupHsv;
				hex = IMGUIColorPicker.HsvToHex(hsv);
				result = true;
			}
			else
			{
				this.popupHsv = hsv;
			}
			this.popupLabel = label;
			this.anchorFrame = Time.frameCount;
			if (Event.current.type == EventType.Repaint)
			{
				this.anchorScreen = GUIUtility.GUIToScreenRect(rect);
				this.anchorMeasured = true;
			}
		}
		GUILayout.Space(2f);
		return result;
	}

	// Token: 0x1700045C RID: 1116
	// (get) Token: 0x0600257D RID: 9597 RVA: 0x000DBA3B File Offset: 0x000D9C3B
	public bool PopupOpen
	{
		get
		{
			return this.OpenChannel >= 0 && Time.frameCount - this.anchorFrame <= 3;
		}
	}

	// Token: 0x0600257E RID: 9598 RVA: 0x000DBA5A File Offset: 0x000D9C5A
	public bool PopupContains(Vector2 guiPoint)
	{
		return this.PopupOpen && (this.popupRect.Contains(guiPoint) || this.dragArea > IMGUIColorPicker.DragArea.None);
	}

	// Token: 0x0600257F RID: 9599 RVA: 0x000DBA7F File Offset: 0x000D9C7F
	public void ClosePopup()
	{
		this.OpenChannel = -1;
		this.dragArea = IMGUIColorPicker.DragArea.None;
		this.popupChanged = false;
	}

	// Token: 0x06002580 RID: 9600 RVA: 0x000DBA98 File Offset: 0x000D9C98
	public void DrawPopup(int windowId, Rect hostRect, GUIStyle windowStyle)
	{
		if (this.OpenChannel < 0)
		{
			return;
		}
		if (!this.PopupOpen)
		{
			this.ClosePopup();
			return;
		}
		if (!this.anchorMeasured)
		{
			return;
		}
		Vector2 vector = GUIUtility.GUIToScreenPoint(Vector2.zero);
		float num = this.anchorScreen.y - vector.y;
		float width = this.popupRect.width;
		float height = this.popupRect.height;
		float num2 = hostRect.x - 6f;
		float num3 = (float)Screen.width - hostRect.xMax - 6f;
		float value = (num2 >= width) ? (hostRect.x - 6f - width) : ((num3 >= width) ? (hostRect.xMax + 6f) : ((num2 >= num3) ? 0f : ((float)Screen.width - width)));
		this.popupRect.x = Mathf.Clamp(value, 4f, Mathf.Max(4f, (float)Screen.width - width - 4f));
		this.popupRect.y = Mathf.Clamp(float.IsNaN(num) ? hostRect.y : num, 4f, Mathf.Max(4f, (float)Screen.height - height - 4f));
		this.popupRect = GUI.Window(windowId, this.popupRect, new GUI.WindowFunction(this.DrawPopupWindow), this.popupLabel + " color", windowStyle ?? GUI.skin.window);
		GUI.BringWindowToFront(windowId);
	}

	// Token: 0x06002581 RID: 9601 RVA: 0x000DBC14 File Offset: 0x000D9E14
	private void DrawPopupWindow(int id)
	{
		Event current = Event.current;
		if (current.type == EventType.KeyDown && current.keyCode == KeyCode.Escape)
		{
			this.ClosePopup();
			current.Use();
			return;
		}
		if (this.popupLabelStyle == null)
		{
			this.popupLabelStyle = new GUIStyle(GUI.skin.label)
			{
				alignment = TextAnchor.MiddleLeft
			};
		}
		GUILayout.BeginHorizontal(Array.Empty<GUILayoutOption>());
		Rect rect = GUILayoutUtility.GetRect(22f, 22f, new GUILayoutOption[]
		{
			GUILayout.Width(22f),
			GUILayout.Height(22f)
		});
		if (current.type == EventType.Repaint)
		{
			Color color = GUI.color;
			GUI.color = Color.gray;
			GUI.DrawTexture(rect, Texture2D.whiteTexture);
			GUI.color = IMGUIColorPicker.HSVToColor(this.popupHsv);
			GUI.DrawTexture(new Rect(rect.x + 1f, rect.y + 1f, rect.width - 2f, rect.height - 2f), Texture2D.whiteTexture);
			GUI.color = color;
		}
		string text = IMGUIColorPicker.IsTypingHex ? this.popupHex : IMGUIColorPicker.HsvToHex(this.popupHsv);
		GUI.SetNextControlName("IMGUIColorPicker.PopupHex");
		string text2 = IMGUIColorPicker.NormalizeHex(GUILayout.TextField(text, 7, new GUILayoutOption[]
		{
			GUILayout.Width(70f)
		}));
		this.popupHex = text2;
		if (text2 != text && IMGUIColorPicker.IsValidHex(text2))
		{
			this.popupHsv = IMGUIColorPicker.HexToHsv(text2);
			this.popupChanged = true;
		}
		GUILayout.FlexibleSpace();
		if (GUILayout.Button("Close", new GUILayoutOption[]
		{
			GUILayout.Width(50f)
		}))
		{
			this.ClosePopup();
		}
		GUILayout.EndHorizontal();
		Vector3 vector = this.popupHsv;
		if (this.DrawPicker(ref vector, 0f))
		{
			this.popupHsv = vector;
			this.popupChanged = true;
		}
	}

	// Token: 0x1700045D RID: 1117
	// (get) Token: 0x06002582 RID: 9602 RVA: 0x000DBDE5 File Offset: 0x000D9FE5
	private static bool IsTypingHex
	{
		get
		{
			return GUI.GetNameOfFocusedControl() == "IMGUIColorPicker.PopupHex";
		}
	}

	// Token: 0x06002583 RID: 9603 RVA: 0x000DBDF6 File Offset: 0x000D9FF6
	private static Color HSVToColor(Vector3 hsv)
	{
		return Color.HSVToRGB(hsv.x, hsv.y, hsv.z);
	}

	// Token: 0x06002584 RID: 9604 RVA: 0x000DBE10 File Offset: 0x000DA010
	private bool DrawPicker(ref Vector3 hsv, float indent = 48f)
	{
		GUILayout.BeginHorizontal(Array.Empty<GUILayoutOption>());
		GUILayout.Space(indent);
		Rect rect = GUILayoutUtility.GetRect(160f, 160f, new GUILayoutOption[]
		{
			GUILayout.Width(160f),
			GUILayout.Height(160f)
		});
		GUILayout.Space(8f);
		Rect rect2 = GUILayoutUtility.GetRect(22f, 160f, new GUILayoutOption[]
		{
			GUILayout.Width(22f),
			GUILayout.Height(160f)
		});
		GUILayout.EndHorizontal();
		int controlID = GUIUtility.GetControlID(FocusType.Passive);
		int controlID2 = GUIUtility.GetControlID(FocusType.Passive);
		Event current = Event.current;
		Vector3 vector = hsv;
		EventType type = current.type;
		switch (type)
		{
		case EventType.MouseDown:
			if (current.button == 0 && rect.Contains(current.mousePosition))
			{
				this.dragArea = IMGUIColorPicker.DragArea.SaturationValue;
				this.dragControl = controlID;
			}
			else
			{
				if (current.button != 0 || !rect2.Contains(current.mousePosition))
				{
					break;
				}
				this.dragArea = IMGUIColorPicker.DragArea.Hue;
				this.dragControl = controlID2;
			}
			GUIUtility.hotControl = this.dragControl;
			GUIUtility.keyboardControl = 0;
			vector = this.Sample(current.mousePosition, rect, rect2, vector);
			current.Use();
			break;
		case EventType.MouseUp:
			if (this.dragArea != IMGUIColorPicker.DragArea.None && GUIUtility.hotControl == this.dragControl)
			{
				GUIUtility.hotControl = 0;
				this.dragArea = IMGUIColorPicker.DragArea.None;
				current.Use();
			}
			break;
		case EventType.MouseMove:
			break;
		case EventType.MouseDrag:
			if (this.dragArea != IMGUIColorPicker.DragArea.None && GUIUtility.hotControl == this.dragControl)
			{
				vector = this.Sample(current.mousePosition, rect, rect2, vector);
				current.Use();
			}
			break;
		default:
			if (type == EventType.Repaint)
			{
				this.EnsureTextures(vector.x);
				GUI.DrawTexture(rect, this.svTex);
				GUI.DrawTexture(rect2, this.hueTex);
				IMGUIColorPicker.DrawOutlinedBox(new Rect(rect.x + vector.y * rect.width - 5f, rect.y + (1f - vector.z) * rect.height - 5f, 10f, 10f));
				IMGUIColorPicker.DrawOutlinedBox(new Rect(rect2.x - 3f, rect2.y + (1f - vector.x) * rect2.height - 2f, rect2.width + 6f, 4f));
			}
			break;
		}
		if (vector == hsv)
		{
			return false;
		}
		hsv = vector;
		return true;
	}

	// Token: 0x06002585 RID: 9605 RVA: 0x000DC0BC File Offset: 0x000DA2BC
	private Vector3 Sample(Vector2 mouse, Rect svRect, Rect hueRect, Vector3 v)
	{
		if (this.dragArea == IMGUIColorPicker.DragArea.SaturationValue)
		{
			v.y = Mathf.Clamp01((mouse.x - svRect.x) / svRect.width);
			v.z = Mathf.Clamp01(1f - (mouse.y - svRect.y) / svRect.height);
		}
		else if (this.dragArea == IMGUIColorPicker.DragArea.Hue)
		{
			v.x = Mathf.Clamp01(1f - (mouse.y - hueRect.y) / hueRect.height);
		}
		return v;
	}

	// Token: 0x06002586 RID: 9606 RVA: 0x000DC154 File Offset: 0x000DA354
	private void EnsureTextures(float hue)
	{
		if (this.hueTex == null)
		{
			this.hueTex = new Texture2D(1, 128, TextureFormat.RGBA32, false)
			{
				hideFlags = HideFlags.HideAndDontSave,
				wrapMode = TextureWrapMode.Clamp
			};
			for (int i = 0; i < 128; i++)
			{
				this.hueTex.SetPixel(0, i, Color.HSVToRGB((float)i / 127f, 1f, 1f));
			}
			this.hueTex.Apply();
		}
		if (this.svTex == null)
		{
			this.svTex = new Texture2D(64, 64, TextureFormat.RGBA32, false)
			{
				hideFlags = HideFlags.HideAndDontSave,
				wrapMode = TextureWrapMode.Clamp
			};
		}
		if (!Mathf.Approximately(this.svTexHue, hue))
		{
			Color[] array = new Color[4096];
			for (int j = 0; j < 64; j++)
			{
				for (int k = 0; k < 64; k++)
				{
					array[j * 64 + k] = Color.HSVToRGB(hue, (float)k / 63f, (float)j / 63f);
				}
			}
			this.svTex.SetPixels(array);
			this.svTex.Apply();
			this.svTexHue = hue;
		}
	}

	// Token: 0x06002587 RID: 9607 RVA: 0x000DC274 File Offset: 0x000DA474
	private static void DrawOutlinedBox(Rect r)
	{
		Color color = GUI.color;
		GUI.color = Color.black;
		IMGUIColorPicker.DrawFrame(r, 2f);
		GUI.color = Color.white;
		IMGUIColorPicker.DrawFrame(new Rect(r.x + 1f, r.y + 1f, r.width - 2f, r.height - 2f), 1f);
		GUI.color = color;
	}

	// Token: 0x06002588 RID: 9608 RVA: 0x000DC2F0 File Offset: 0x000DA4F0
	private static void DrawFrame(Rect r, float t)
	{
		GUI.DrawTexture(new Rect(r.x, r.y, r.width, t), Texture2D.whiteTexture);
		GUI.DrawTexture(new Rect(r.x, r.yMax - t, r.width, t), Texture2D.whiteTexture);
		GUI.DrawTexture(new Rect(r.x, r.y, t, r.height), Texture2D.whiteTexture);
		GUI.DrawTexture(new Rect(r.xMax - t, r.y, t, r.height), Texture2D.whiteTexture);
	}

	// Token: 0x06002589 RID: 9609 RVA: 0x000DC398 File Offset: 0x000DA598
	public static List<int> ParsePaste(string text, string[] labels, string[] hex, Dictionary<string, string> extra = null)
	{
		List<int> list = new List<int>();
		if (string.IsNullOrEmpty(text))
		{
			return list;
		}
		string[] array = text.Split(new char[]
		{
			' ',
			'\t',
			'\r',
			'\n',
			',',
			';'
		}, StringSplitOptions.RemoveEmptyEntries);
		string[] array2 = labels.Select(new Func<string, string>(IMGUIColorPicker.PasteKey)).ToArray<string>();
		List<string> list2 = new List<string>();
		foreach (string text2 in array)
		{
			int num = text2.IndexOfAny(new char[]
			{
				'=',
				':'
			});
			if (num < 0)
			{
				string text3 = IMGUIColorPicker.NormalizeHex(text2);
				if (IMGUIColorPicker.IsValidHex(text3))
				{
					list2.Add(text3);
				}
			}
			else
			{
				string text4 = IMGUIColorPicker.PasteKey(text2.Substring(0, num));
				string value = text2.Substring(num + 1);
				int num2 = Array.IndexOf<string>(array2, text4);
				string text5 = IMGUIColorPicker.NormalizeHex(value);
				if (num2 >= 0 && IMGUIColorPicker.IsValidHex(text5))
				{
					hex[num2] = text5;
					if (!list.Contains(num2))
					{
						list.Add(num2);
					}
				}
				else if (num2 < 0 && extra != null)
				{
					extra[text4] = value;
				}
			}
		}
		if (list.Count == 0)
		{
			int num3 = 0;
			while (num3 < list2.Count && num3 < hex.Length)
			{
				hex[num3] = list2[num3];
				list.Add(num3);
				num3++;
			}
		}
		return list;
	}

	// Token: 0x0600258A RID: 9610 RVA: 0x000DC4E8 File Offset: 0x000DA6E8
	public static string PasteKey(string key)
	{
		string text = key.Replace(" ", "").Replace("_", "").ToLowerInvariant();
		if (text.StartsWith("color") && text.Length > 5)
		{
			text = text.Substring(5);
		}
		if (text.StartsWith("body") && text.Length > 4)
		{
			text = text.Substring(4);
		}
		return text;
	}

	// Token: 0x0600258B RID: 9611 RVA: 0x000DC557 File Offset: 0x000DA757
	public static string NormalizeHex(string value)
	{
		if (string.IsNullOrEmpty(value))
		{
			return "";
		}
		return value.Trim().TrimStart('#').ToUpperInvariant();
	}

	// Token: 0x0600258C RID: 9612 RVA: 0x000DC57C File Offset: 0x000DA77C
	public static bool IsValidHex(string value)
	{
		if (value == null || value.Length != 6)
		{
			return false;
		}
		for (int i = 0; i < value.Length; i++)
		{
			if (!Uri.IsHexDigit(value[i]))
			{
				return false;
			}
		}
		return true;
	}

	// Token: 0x0600258D RID: 9613 RVA: 0x000DC5BC File Offset: 0x000DA7BC
	public static Color HexToColor(string value)
	{
		Color result;
		if (!IMGUIColorPicker.IsValidHex(value) || !ColorUtility.TryParseHtmlString("#" + value, out result))
		{
			return Color.black;
		}
		return result;
	}

	// Token: 0x0600258E RID: 9614 RVA: 0x000DC5EC File Offset: 0x000DA7EC
	public static Vector3 HexToHsv(string value)
	{
		float x;
		float y;
		float z;
		Color.RGBToHSV(IMGUIColorPicker.HexToColor(value), out x, out y, out z);
		return new Vector3(x, y, z);
	}

	// Token: 0x0600258F RID: 9615 RVA: 0x000DC612 File Offset: 0x000DA812
	public static string HsvToHex(Vector3 value)
	{
		return ColorUtility.ToHtmlStringRGB(Color.HSVToRGB(value.x, value.y, value.z));
	}

	// Token: 0x06002591 RID: 9617 RVA: 0x000DC694 File Offset: 0x000DA894
	// Note: this type is marked as 'beforefieldinit'.
	static IMGUIColorPicker()
	{
		EquipItemSlot[] array = new EquipItemSlot[4];
		RuntimeHelpers.InitializeArray(array, fieldof(<PrivateImplementationDetails>.7A63A52FCE3D104A8E279CF667C0963BDEDFB6A13CBCC0978DF6949074C8FD98).FieldHandle);
		IMGUIColorPicker.ColorTypeSlots = array;
		EquipItemSlot[] array2 = new EquipItemSlot[6];
		RuntimeHelpers.InitializeArray(array2, fieldof(<PrivateImplementationDetails>.E79874B36612E25756E0243677B418F0EE0724A7E41E1433388B6C1F76F3AB42).FieldHandle);
		IMGUIColorPicker.CompositedSlots = array2;
		IMGUIColorPicker.ColorChannelFeatures = new AssetController.ItemShaderFeatures[]
		{
			AssetController.ItemShaderFeatures.ColorR,
			AssetController.ItemShaderFeatures.ColorG,
			AssetController.ItemShaderFeatures.ColorB
		};
	}

	// Token: 0x0400236D RID: 9069
	private const int PickerSize = 160;

	// Token: 0x0400236E RID: 9070
	private const int HueStripWidth = 22;

	// Token: 0x0400236F RID: 9071
	private const int SvTexSize = 64;

	// Token: 0x04002370 RID: 9072
	private const int HueTexHeight = 128;

	// Token: 0x04002371 RID: 9073
	public int OpenChannel = -1;

	// Token: 0x04002372 RID: 9074
	private Texture2D svTex;

	// Token: 0x04002373 RID: 9075
	private Texture2D hueTex;

	// Token: 0x04002374 RID: 9076
	private float svTexHue = -1f;

	// Token: 0x04002375 RID: 9077
	private int dragControl;

	// Token: 0x04002376 RID: 9078
	private IMGUIColorPicker.DragArea dragArea;

	// Token: 0x04002377 RID: 9079
	private static GUIStyle tooltipStyle;

	// Token: 0x04002378 RID: 9080
	private static GUIStyle helpBoxStyle;

	// Token: 0x04002379 RID: 9081
	private static Texture2D tooltipBg;

	// Token: 0x0400237A RID: 9082
	private const float TooltipDelay = 0.5f;

	// Token: 0x0400237B RID: 9083
	private const float TooltipDuration = 4f;

	// Token: 0x0400237C RID: 9084
	private static string hoverTip;

	// Token: 0x0400237D RID: 9085
	private static float hoverSince;

	// Token: 0x0400237E RID: 9086
	private static int hoverFrame;

	// Token: 0x0400237F RID: 9087
	private static Texture2D eyeOpen;

	// Token: 0x04002380 RID: 9088
	private static Texture2D eyeClosed;

	// Token: 0x04002381 RID: 9089
	public static readonly GUIContent[] BlendModeContents = new GUIContent[]
	{
		new GUIContent("Multiply", "Dye x the texture's shading (the classic tint)"),
		new GUIContent("Color", "Photoshop Color: the dye's hue and saturation at the texture's brightness"),
		new GUIContent("Overlay", "Photoshop Overlay: the dye over the texture, keeping its highlights and shadows")
	};

	// Token: 0x04002382 RID: 9090
	public static readonly EquipItemSlot[] ColorTypeSlots;

	// Token: 0x04002383 RID: 9091
	public static readonly EquipItemSlot[] CompositedSlots;

	// Token: 0x04002384 RID: 9092
	private static readonly AssetController.ItemShaderFeatures[] ColorChannelFeatures;

	// Token: 0x04002385 RID: 9093
	private const float PopupGap = 6f;

	// Token: 0x04002386 RID: 9094
	private Vector3 popupHsv;

	// Token: 0x04002387 RID: 9095
	private bool popupChanged;

	// Token: 0x04002388 RID: 9096
	private string popupLabel = "";

	// Token: 0x04002389 RID: 9097
	private string popupHex = "";

	// Token: 0x0400238A RID: 9098
	private int anchorFrame = -10;

	// Token: 0x0400238B RID: 9099
	private bool anchorMeasured;

	// Token: 0x0400238C RID: 9100
	private Rect anchorScreen;

	// Token: 0x0400238D RID: 9101
	private Rect popupRect = new Rect(0f, 0f, 218f, 252f);

	// Token: 0x0400238E RID: 9102
	private GUIStyle popupLabelStyle;

	// Token: 0x0400238F RID: 9103
	private const string PopupHexName = "IMGUIColorPicker.PopupHex";

	// Token: 0x02000BCF RID: 3023
	private enum DragArea
	{
		// Token: 0x040048E4 RID: 18660
		None,
		// Token: 0x040048E5 RID: 18661
		SaturationValue,
		// Token: 0x040048E6 RID: 18662
		Hue
	}
}
