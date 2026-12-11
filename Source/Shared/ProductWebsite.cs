namespace CameraControlStudio
{
    internal static class ProductWebsite
    {
        internal static string ForLanguage(string language) =>
            "https://camera-control-studio.briankristensen.dk/?lang=" + UiText.ResolveLanguage(language, "en");
    }
}
