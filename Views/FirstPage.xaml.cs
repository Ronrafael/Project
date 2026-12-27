namespace Project;

public partial class FirstPage : ContentPage
{
    public FirstPage()
    {
        InitializeComponent();
    }

    private async void OnPlaceTapped(object? sender, TappedEventArgs e)
    {
        var key = e.Parameter as string;

        PlacePreviewPage? preview = key switch
        {
            "boqueria" => new PlacePreviewPage(
                "La Boqueria Tapas",
                "ברצלונה",
                "מחיר: €15–€30 לאדם",
                "שוק אוכל צבעוני עם מנות ים תיכוניות טריות, דוכני מיצים ואווירה תוססת לאורך כל היום.",
                "https://media-cdn.tripadvisor.com/media/photo-s/17/e5/ae/72/tapas.jpg"),
            "sky_bar" => new PlacePreviewPage(
                "Sky Bar Oriente",
                "ליסבון",
                "מחיר: €30–€50 לאדם",
                "בר על הגג עם נוף פנורמי לשקיעה מעל הנהר ומוזיקה שקטה.",
                "https://encrypted-tbn0.gstatic.com/images?q=tbn:ANd9GcTi1fkXe9iJBLrsnvjf37K_E02tPhs8f7XUpGEPiN8aqIj3-JspSe-lKBk&s=10"),
            "da_enzo" => new PlacePreviewPage(
                "Da Enzo al 29",
                "רומא",
                "מחיר: €18–€32 לאדם",
                "פסטה עבודת יד ומנות רומאיות קלאסיות בלב שכונת טרסטוורה.",
                "https://encrypted-tbn0.gstatic.com/images?q=tbn:ANd9GcQ7G6u7O7ReaF1zh5IYF7LfLYV3w4lRWvMcCuDDHPaVR67Wr2GtVQAVDFU&s=10"),
            _ => null
        };

        if (preview != null)
        {
            await Navigation.PushModalAsync(preview);
        }
    }
}