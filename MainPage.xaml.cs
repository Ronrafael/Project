namespace Project;

public partial class MainPage : ContentPage
{
    public MainPage()
    {
        InitializeComponent();
    }

    private async void OnPlaceTapped(object? sender, TappedEventArgs e)
    {
        var key = e.Parameter as string;

        PlacePreviewPage? preview = key switch
        {
            "el_born" => new PlacePreviewPage(
                "El Born",
                "ברצלונה",
                "מחיר ממוצע: €25–€40 לאדם",
                "שכונה תוססת עם סמטאות עתיקות, טאפאס ברים, בוטיקים ומוזיקה חיה בערב.",
                "https://encrypted-tbn0.gstatic.com/images?q=tbn:ANd9GcQYNW5CojjBo2qFGz8DOoYhO28EBeUieCwBiSqutUCrj2VzSt4z7ZfnRG4&s=10"),
            "bairro_alto" => new PlacePreviewPage(
                "Bairro Alto",
                "ליסבון",
                "מחיר ממוצע: €20–€35 לאדם",
                "אזור הבילויים המפורסם של ליסבון עם רופטופים, נוף לנהר וברים אותנטיים.",
                "https://dynamic-media-cdn.tripadvisor.com/media/photo-o/0b/14/08/7b/barrio-alto.jpg?w=900&h=500&s=1"),
            "trastevere" => new PlacePreviewPage(
                "Trastevere",
                "רומא",
                "מחיר ממוצע: €20–€35 לאדם",
                "שכונה רומאית קסומה עם סמטאות מרוצפות, מסעדות מסורתיות ואווירת ערב נהדרת.",
                "https://encrypted-tbn0.gstatic.com/images?q=tbn:ANd9GcTWxp11fIb-PyDkJcrjIB0uUSDgJiht2wsTtIdlhRErmw&s=10"),
            _ => null
        };

        if (preview != null)
        {
            await Navigation.PushModalAsync(preview);
        }
    }
}