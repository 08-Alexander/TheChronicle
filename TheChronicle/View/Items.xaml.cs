namespace TheChronicle.View;

public partial class Items : ContentPage
{
	public Items()
	{
		InitializeComponent();
	}

    private async void GoToVillageClicked(object sender, EventArgs e)
    {
        await Navigation.PushAsync(new Village());
    }
}