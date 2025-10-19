namespace ChaoticCatPetSim
{
    public class Program
    {
        static void Main(string[] args)
        {
            PetOwner petOwner = new PetOwner(name: "me");

            Cat cat = new Cat(name: "Whiskers", age: 1, owner: "me");

            Random random = new Random();
            bool catAlive = true;

            while (catAlive)
            {
                cat.PassTime();

                if (cat.hungerLevel >= 10)
                {
                    Console.WriteLine("YOUR PET DIED");
                    catAlive = false;
                    break;
                }
                int choice = random.Next(0, 2);

                if (choice == 0)
                    petOwner.Feed(cat);
                else
                    petOwner.Scrub();

                Console.WriteLine($"[Round X] Hunger: {cat.hungerLevel}/10 | Filth: {petOwner.LevelOfFilth}/10 | Lives: {cat.LivesRemaining}");
            }
        }
    }
}