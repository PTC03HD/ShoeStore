namespace ShoeStore_View.Services.RandomUsername
{
    public class UsernameGenerator
    {
        private static readonly List<string> Adjectives = new List<string>
        {
            "Happy", "Brave", "Calm", "Smart", "Loyal", "Mighty", "Gentle", "Bold", "Swift", "Wise"
        };

            private static readonly List<string> Nouns = new List<string>
        {
            "Tiger", "Eagle", "Lion", "Panda", "Wolf", "Falcon", "Shark", "Bear", "Hawk", "Phoenix"
        };

        private static readonly Random Random = new Random();

        public static string GenerateUsername()
        {
            string adjective = Adjectives[Random.Next(Adjectives.Count)];
            string noun = Nouns[Random.Next(Nouns.Count)];
            int number = Random.Next(1000, 10000);
            return $"{adjective}{noun}#{number}";
        }
    }
}
