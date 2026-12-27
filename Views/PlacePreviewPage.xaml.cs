namespace Project;

public partial class PlacePreviewPage : ContentPage
{
    public PlacePreviewPage(string title, string city, string price, string description, string imageSource)
    {
        InitializeComponent();

        TitleLabel.Text = title;
        CityLabel.Text = city;
        PriceLabel.Text = price;
        DescriptionLabel.Text = description;

        if (Uri.TryCreate(imageSource, UriKind.Absolute, out var uri) &&
            (uri.Scheme == Uri.UriSchemeHttp || uri.Scheme == Uri.UriSchemeHttps))
        {
            PlaceImage.Source = ImageSource.FromUri(uri);
        }
        else
        {
            PlaceImage.Source = imageSource;
        }
    }

    private async void OnCloseClicked(object? sender, EventArgs e)
    {
        await Navigation.PopModalAsync();
    }
}