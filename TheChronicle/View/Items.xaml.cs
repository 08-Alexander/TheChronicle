namespace TheChronicle.View;

public partial class Items : ContentPage
{
    private int playersGold = 20;

    public Items()
	{
		InitializeComponent();
	}

    private async void GoToVillageClicked(object sender, EventArgs e)
    {
        await Navigation.PushAsync(new Village());
    }
    private void BuySwordClicked(object sender, EventArgs e)
    {
        if (playersGold >= 15)
        {
            playersGold = playersGold - 15;
            GoldLabel.Text = "Gold: " + playersGold;
        }
    }
    private void BuyAxeClicked(object sender, EventArgs e)
    {
        if (playersGold >= 7)
        {
            playersGold = playersGold - 7;
            GoldLabel.Text = "Gold: " + playersGold;
        }
    }
    private void BuyWoodArmorClicked(object sender, EventArgs e)
    {
        if (playersGold >= 5)
        {
            playersGold = playersGold - 5;
            GoldLabel.Text = "Gold: " + playersGold;
        }
    }
    private void BuySteelArmorClicked(object sender, EventArgs e)
    {
        if (playersGold >= 10)
        {
            playersGold = playersGold - 10;
            GoldLabel.Text = "Gold: " + playersGold;
        }
    }
    private void BuyPotionClicked(object sender, EventArgs e)
    {
        if (playersGold >= 3)
        {
            playersGold = playersGold - 3;
            GoldLabel.Text = "Gold: " + playersGold;
        }
    }
}