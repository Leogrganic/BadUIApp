namespace BadUIApp;

public partial class MainPage : ContentPage
{
    private Random _random = new Random();

    public MainPage()
    {
        InitializeComponent();
    }

    private void OnBadButtonClicked(object sender, EventArgs e)
    {
        // Svaki klik stvara 5 novih kvadrata koji se odmah počinju micati
        for (int i = 0; i < 5; i++)
        {
            var kvadrat = new BoxView
            {
                Color = Colors.Black,
                WidthRequest = 20,
                HeightRequest = 20,
                Rotation = _random.Next(0, 360)
            };

            // Postavljamo ih na nasumičnu početnu poziciju
            double startX = _random.NextDouble() * (this.Width > 0 ? this.Width : 300);
            double startY = _random.NextDouble() * (this.Height > 0 ? this.Height : 300);

            AbsoluteLayout.SetLayoutBounds(kvadrat, new Rect(startX, startY, 20, 20));

            GlavniKontejner.Add(kvadrat);

            // Pokrećemo beskonačno micanje za ovaj konkretni kvadrat
            _ = AnimirajKvadratVjecno(kvadrat);
        }
    }

    private async Task AnimirajKvadratVjecno(BoxView kvadrat)
    {
        while (true)
        {
            // Određujemo novu nasumičnu točku na ekranu
            // Koristimo Width i Height kontejnera da kvadrati ne pobjegnu skroz van
            double novaX = _random.NextDouble() * (GlavniKontejner.Width - 20);
            double novaY = _random.NextDouble() * (GlavniKontejner.Height - 20);

            // Brzina: Slider određuje koliko milisekundi traje putovanje
            // Što je slider više udesno (veća vrijednost), to je trajanje manje (brže micanje)
            // Dodajemo Math.Max da izbjegnemo dijeljenje s nulom
            double sliderVal = Math.Max(BrzinaSlider.Value, 1);
            uint trajanje = (uint)(10000 / sliderVal);

            // Izvršavamo micanje i rotaciju istovremeno
            await Task.WhenAll(
                kvadrat.TranslateTo(novaX - kvadrat.X, novaY - kvadrat.Y, trajanje, Easing.Linear),
                kvadrat.RotateTo(_random.Next(0, 360), trajanje)
            );

            // Mala pauza nije potrebna jer 'await' već čeka kraj animacije, 
            // pa odmah kreće na sljedeću lokaciju.
        }
    }
}