namespace Project;

public partial class SecondPage : ContentPage
{
    public SecondPage()
    {
        InitializeComponent();
    }

    private async void OnPlaceTapped(object? sender, TappedEventArgs e)
    {
        var key = e.Parameter as string;

        PlacePreviewPage? preview = key switch
        {
            "montjuic" => new PlacePreviewPage(
                "מזרקת הקסם במונז'ואיק",
                "ברצלונה",
                "מחיר: חינם",
                "מופע אורות, מים ומוזיקה מרהיב בשעות הערב - הכניסה חופשית ומתאימה לכל המשפחה.",
                "https://dynamic-media.tacdn.com/media/photo-o/34/30/91/0f/caption.jpg?w=700&h=500&s=1"),
            "tagus_cruise" => new PlacePreviewPage(
                "שייט שקיעה בנהר הטז'ו",
                "ליסבון",
                "מחיר: €28 לאדם",
                "שייט רגוע לאורך קו החוף ומתחת לגשר 25 באפריל בשעות הזהב, כשעה וחצי.",
                "https://builder.livingtours.com/public/images/produtos/HAJcio2P6Q145%20(4).jpg"),
            "colosseum_night" => new PlacePreviewPage(
                "סיור לילה בקולוסיאום",
                "רומא",
                "מחיר: €35 לאדם",
                "הליכה מודרכת סביב הקולוסיאום והאתרים ההיסטוריים כשהם מוארים בלילה.",
                "https://media.istockphoto.com/id/1472286233/photo/aerial-view-of-the-colosseum.jpg?s=612x612&w=0&k=20&c=5Zrk5klN2E3Wxa-PHMoWw-_FnxcxfgM9Ft35tIujtME="),
            _ => null
        };

        if (preview != null)
        {
            await Navigation.PushModalAsync(preview);
        }
    }
}