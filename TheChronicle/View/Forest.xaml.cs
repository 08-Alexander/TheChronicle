namespace TheChronicle.View;

public partial class Forest : ContentPage
{
	public Forest()
	{
		InitializeComponent();
	}


    private async void GoToVillageClicked(object sender, EventArgs e)
    {
        await Navigation.PushAsync(new Village());
    }

    private async void OnShopItemsClicked(object sender, EventArgs e)
    {
        await Navigation.PushAsync(new Items());
    }
}