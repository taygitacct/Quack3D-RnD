using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace Facebook.Unity.Example
{
	// Token: 0x0200083D RID: 2109
	internal class ConsoleBase : MonoBehaviour
	{
		// Token: 0x1700055F RID: 1375
		// (get) Token: 0x060039EC RID: 14828 RVA: 0x0018D4D9 File Offset: 0x0018B6D9
		protected static int ButtonHeight
		{
			get
			{
				if (!Constants.IsMobile)
				{
					return 24;
				}
				return 60;
			}
		}

		// Token: 0x17000560 RID: 1376
		// (get) Token: 0x060039ED RID: 14829 RVA: 0x0018D4E7 File Offset: 0x0018B6E7
		protected static int MainWindowWidth
		{
			get
			{
				if (!Constants.IsMobile)
				{
					return 700;
				}
				return Screen.width - 30;
			}
		}

		// Token: 0x17000561 RID: 1377
		// (get) Token: 0x060039EE RID: 14830 RVA: 0x0018D4FE File Offset: 0x0018B6FE
		protected static int MainWindowFullWidth
		{
			get
			{
				if (!Constants.IsMobile)
				{
					return 760;
				}
				return Screen.width;
			}
		}

		// Token: 0x17000562 RID: 1378
		// (get) Token: 0x060039EF RID: 14831 RVA: 0x0018D512 File Offset: 0x0018B712
		protected static int MarginFix
		{
			get
			{
				if (!Constants.IsMobile)
				{
					return 48;
				}
				return 0;
			}
		}

		// Token: 0x17000563 RID: 1379
		// (get) Token: 0x060039F0 RID: 14832 RVA: 0x0018D51F File Offset: 0x0018B71F
		// (set) Token: 0x060039F1 RID: 14833 RVA: 0x0018D526 File Offset: 0x0018B726
		protected static Stack<string> MenuStack
		{
			get
			{
				return ConsoleBase.menuStack;
			}
			set
			{
				ConsoleBase.menuStack = value;
			}
		}

		// Token: 0x17000564 RID: 1380
		// (get) Token: 0x060039F2 RID: 14834 RVA: 0x0018D52E File Offset: 0x0018B72E
		// (set) Token: 0x060039F3 RID: 14835 RVA: 0x0018D536 File Offset: 0x0018B736
		protected string Status
		{
			get
			{
				return this.status;
			}
			set
			{
				this.status = value;
			}
		}

		// Token: 0x17000565 RID: 1381
		// (get) Token: 0x060039F4 RID: 14836 RVA: 0x0018D53F File Offset: 0x0018B73F
		// (set) Token: 0x060039F5 RID: 14837 RVA: 0x0018D547 File Offset: 0x0018B747
		protected Texture2D LastResponseTexture { get; set; }

		// Token: 0x17000566 RID: 1382
		// (get) Token: 0x060039F6 RID: 14838 RVA: 0x0018D550 File Offset: 0x0018B750
		// (set) Token: 0x060039F7 RID: 14839 RVA: 0x0018D558 File Offset: 0x0018B758
		protected string LastResponse
		{
			get
			{
				return this.lastResponse;
			}
			set
			{
				this.lastResponse = value;
			}
		}

		// Token: 0x17000567 RID: 1383
		// (get) Token: 0x060039F8 RID: 14840 RVA: 0x0018D561 File Offset: 0x0018B761
		// (set) Token: 0x060039F9 RID: 14841 RVA: 0x0018D569 File Offset: 0x0018B769
		protected Vector2 ScrollPosition
		{
			get
			{
				return this.scrollPosition;
			}
			set
			{
				this.scrollPosition = value;
			}
		}

		// Token: 0x17000568 RID: 1384
		// (get) Token: 0x060039FA RID: 14842 RVA: 0x0018D572 File Offset: 0x0018B772
		protected float ScaleFactor
		{
			get
			{
				if (this.scaleFactor == null)
				{
					this.scaleFactor = new float?(Screen.dpi / 160f);
				}
				return this.scaleFactor.Value;
			}
		}

		// Token: 0x17000569 RID: 1385
		// (get) Token: 0x060039FB RID: 14843 RVA: 0x0018D5A2 File Offset: 0x0018B7A2
		protected int FontSize
		{
			get
			{
				return (int)Math.Round((double)(this.ScaleFactor * 16f));
			}
		}

		// Token: 0x1700056A RID: 1386
		// (get) Token: 0x060039FC RID: 14844 RVA: 0x0018D5B8 File Offset: 0x0018B7B8
		protected GUIStyle TextStyle
		{
			get
			{
				if (this.textStyle == null)
				{
					this.textStyle = new GUIStyle(GUI.skin.textArea);
					this.textStyle.alignment = TextAnchor.UpperLeft;
					this.textStyle.wordWrap = true;
					this.textStyle.padding = new RectOffset(10, 10, 10, 10);
					this.textStyle.stretchHeight = true;
					this.textStyle.stretchWidth = false;
					this.textStyle.fontSize = this.FontSize;
				}
				return this.textStyle;
			}
		}

		// Token: 0x1700056B RID: 1387
		// (get) Token: 0x060039FD RID: 14845 RVA: 0x0018D641 File Offset: 0x0018B841
		protected GUIStyle ButtonStyle
		{
			get
			{
				if (this.buttonStyle == null)
				{
					this.buttonStyle = new GUIStyle(GUI.skin.button);
					this.buttonStyle.fontSize = this.FontSize;
				}
				return this.buttonStyle;
			}
		}

		// Token: 0x1700056C RID: 1388
		// (get) Token: 0x060039FE RID: 14846 RVA: 0x0018D677 File Offset: 0x0018B877
		protected GUIStyle TextInputStyle
		{
			get
			{
				if (this.textInputStyle == null)
				{
					this.textInputStyle = new GUIStyle(GUI.skin.textField);
					this.textInputStyle.fontSize = this.FontSize;
				}
				return this.textInputStyle;
			}
		}

		// Token: 0x1700056D RID: 1389
		// (get) Token: 0x060039FF RID: 14847 RVA: 0x0018D6AD File Offset: 0x0018B8AD
		protected GUIStyle LabelStyle
		{
			get
			{
				if (this.labelStyle == null)
				{
					this.labelStyle = new GUIStyle(GUI.skin.label);
					this.labelStyle.fontSize = this.FontSize;
				}
				return this.labelStyle;
			}
		}

		// Token: 0x06003A00 RID: 14848 RVA: 0x0018D6E3 File Offset: 0x0018B8E3
		protected virtual void Awake()
		{
			Application.targetFrameRate = 60;
		}

		// Token: 0x06003A01 RID: 14849 RVA: 0x0018D6EC File Offset: 0x0018B8EC
		protected bool Button(string label)
		{
			return GUILayout.Button(label, this.ButtonStyle, new GUILayoutOption[]
			{
				GUILayout.MinHeight((float)ConsoleBase.ButtonHeight * this.ScaleFactor),
				GUILayout.MaxWidth((float)ConsoleBase.MainWindowWidth)
			});
		}

		// Token: 0x06003A02 RID: 14850 RVA: 0x0018D724 File Offset: 0x0018B924
		protected void LabelAndTextField(string label, ref string text)
		{
			GUILayout.BeginHorizontal(Array.Empty<GUILayoutOption>());
			GUILayout.Label(label, this.LabelStyle, new GUILayoutOption[]
			{
				GUILayout.MaxWidth(200f * this.ScaleFactor)
			});
			text = GUILayout.TextField(text, this.TextInputStyle, new GUILayoutOption[]
			{
				GUILayout.MaxWidth((float)(ConsoleBase.MainWindowWidth - 150))
			});
			GUILayout.EndHorizontal();
		}

		// Token: 0x06003A03 RID: 14851 RVA: 0x0018D78F File Offset: 0x0018B98F
		protected bool IsHorizontalLayout()
		{
			return true;
		}

		// Token: 0x06003A04 RID: 14852 RVA: 0x0018D792 File Offset: 0x0018B992
		protected void SwitchMenu(Type menuClass)
		{
			ConsoleBase.menuStack.Push(base.GetType().Name);
			SceneManager.LoadScene(menuClass.Name);
		}

		// Token: 0x06003A05 RID: 14853 RVA: 0x0018D7B4 File Offset: 0x0018B9B4
		protected void GoBack()
		{
			if (ConsoleBase.menuStack.Any<string>())
			{
				SceneManager.LoadScene(ConsoleBase.menuStack.Pop());
			}
		}

		// Token: 0x04003941 RID: 14657
		private const int DpiScalingFactor = 160;

		// Token: 0x04003942 RID: 14658
		private static Stack<string> menuStack = new Stack<string>();

		// Token: 0x04003943 RID: 14659
		private string status = "Ready";

		// Token: 0x04003944 RID: 14660
		private string lastResponse = string.Empty;

		// Token: 0x04003945 RID: 14661
		private Vector2 scrollPosition = Vector2.zero;

		// Token: 0x04003946 RID: 14662
		private float? scaleFactor;

		// Token: 0x04003947 RID: 14663
		private GUIStyle textStyle;

		// Token: 0x04003948 RID: 14664
		private GUIStyle buttonStyle;

		// Token: 0x04003949 RID: 14665
		private GUIStyle textInputStyle;

		// Token: 0x0400394A RID: 14666
		private GUIStyle labelStyle;
	}
}
