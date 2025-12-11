using Godot;
using System;
public partial class Main : Node2D
{
	double odds;
	int money;
	private bool calculatedOddsCoinFlip(bool my_choice) // True=Heads, False=Tails
	{
		var res = GD.RandRange(0.0f,1.0f);
		bool win = false;
		if (odds > res)
		{
			win=true;
		}

		return win!|my_choice; // house always wins
		
	}
	public override void _Ready()
	{
		odds = .30f;
		money = 400;
	}

	private void coinFlip(bool choice)
	{
		var result = calculatedOddsCoinFlip(choice);
		var label = GetNode<Label>("ui/score");
		switch (result)
		{
			case true:
			label.Text = "Heads";
			break;
			case false:
			label.Text = "Tails";
			break;
		}
	}

	public void onHeadsPressed()
	{
		coinFlip(true);
	}
	public void onTailsPressed()
	{
		coinFlip(false);
	}
}
