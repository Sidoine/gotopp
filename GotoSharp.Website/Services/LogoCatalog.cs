namespace GotoSharp.Website.Services;

public static class LogoCatalog
{
    private static readonly string[] Logos =
    [
        "logo0.jpg", "logo1.jpg", "logo2.png", "logo3.png", "logo4.png",
        "logo5.jpg", "logo6.png", "logo7.png", "logo8.png", "logo9.jpg",
        "logo10.jpg", "logo11.jpg", "logo12.png", "logo13.jpg", "logo14.jpg",
        "logo15.png", "logo16.png", "logo17.png", "logo18.png", "logocarre.png", "logopetit.png"
    ];

    public static string Selected { get; } = $"images/{Logos[Random.Shared.Next(Logos.Length)]}";
}
