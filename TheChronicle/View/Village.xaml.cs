namespace TheChronicle.View
{
    public partial class Village : ContentPage
    {
        public Village()
        {
            InitializeComponent();
        }

        private async void BackToMenuClicked(object? sender, EventArgs e)
        {
            await Navigation.PushAsync(new StartMenu());
        }

        private async void GoToShopClicked(object? sender, EventArgs e)
        {
            await Navigation.PushAsync(new Shop());
        }
        private async void GoToForestClicked(object? sender, EventArgs e)
        {
            await Navigation.PushAsync(new Forest());
        }
    }
}
