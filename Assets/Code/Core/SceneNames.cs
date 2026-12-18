namespace Code.Core
{
    public static class SceneNames
    {
        public const string Main = "Main";
        public const string Aquarium = "Aquarium";
        public const string FishingPlace = "FishingPlaceScene1";

        public static bool IsAquarium(string sceneName) => sceneName.Contains(Aquarium);
    }
}
