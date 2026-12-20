using System;
using UnityEngine;
using UnityEngine.UI;
using XInputDotNetPure;

// Token: 0x0200004D RID: 77
public class FBWindowsPhysicalGamepadManager : MonoBehaviour
{
	// Token: 0x06000209 RID: 521 RVA: 0x0000E0EC File Offset: 0x0000C2EC
	private void Update()
	{
		this.state = GamePad.GetState(PlayerIndex.One);
		this.displayGamepadInputText.text = "";
		Text text = this.displayGamepadInputText;
		text.text += "--- Sticks ---\n";
		Text text2 = this.displayGamepadInputText;
		text2.text += string.Format("Left X: {0}\nLeft Y: {1}\nRight X: {2}\nRight Y: {3}\n", new object[]
		{
			this.state.ThumbSticks.Left.X,
			this.state.ThumbSticks.Left.Y,
			this.state.ThumbSticks.Right.X,
			this.state.ThumbSticks.Right.Y
		});
		Text text3 = this.displayGamepadInputText;
		text3.text += "\n--- Buttons ---\n";
		Text text4 = this.displayGamepadInputText;
		text4.text += string.Format("Start: {0} | Back: {1}\n", this.state.Buttons.Start, this.state.Buttons.Back);
		Text text5 = this.displayGamepadInputText;
		text5.text += string.Format("A: {0} | B: {1}  | X: {2} | Y: {3}\n", new object[]
		{
			this.state.Buttons.A,
			this.state.Buttons.B,
			this.state.Buttons.X,
			this.state.Buttons.Y
		});
		Text text6 = this.displayGamepadInputText;
		text6.text += string.Format("LeftShoulder: {0} | RightShoulder: {1}\n", this.state.Buttons.LeftShoulder, this.state.Buttons.RightShoulder);
		Text text7 = this.displayGamepadInputText;
		text7.text += string.Format("LeftStick: {0} | RightStick: {1}\n", this.state.Buttons.LeftStick, this.state.Buttons.RightStick);
		Text text8 = this.displayGamepadInputText;
		text8.text += "\n--- Triggers ---\n";
		Text text9 = this.displayGamepadInputText;
		text9.text += string.Format("Left Trigger: {0}\nRightTrigger: {1}\n", this.state.Triggers.Left, this.state.Triggers.Right);
		Text text10 = this.displayGamepadInputText;
		text10.text += "\n--- D-Pad ---\n";
		Text text11 = this.displayGamepadInputText;
		text11.text += string.Format("Up: {0} | Right: {1} | Down: {2} | Left: {3}\n", new object[]
		{
			this.state.DPad.Up,
			this.state.DPad.Right,
			this.state.DPad.Down,
			this.state.DPad.Left
		});
	}

	// Token: 0x0400018F RID: 399
	public Text displayGamepadInputText;

	// Token: 0x04000190 RID: 400
	public GamePadState state;
}
