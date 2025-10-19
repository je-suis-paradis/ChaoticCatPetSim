

namespace ChaoticCatPetSim
{
    public class PetOwner
    {
        private int _levelOfFilth;
        public string Name { get; set; }
        public int LevelOfFilth
        {
            get { return _levelOfFilth; }
        }

        public PetOwner(string name)
        {
            Name = name;
            _levelOfFilth = 0;
        }
        public void Feed(Cat cat)
        {
            if (_levelOfFilth >= 7)
            {
                Console.WriteLine("Woof! You reek so bad you scared the cat. It refuses to eat: \nCat hunger increases +" + 3);
                cat.IncreaseHunger(3);
                return;
            }
            else if (_levelOfFilth >= 5)
            {
                Console.WriteLine("Whoa now! Did someone forget something? The cat thinks so, and loses its appetite.\nCat still not satiated, hunger +" + 1);
                cat.IncreaseHunger(1);
                return;
            }
            else
            {
                cat.EatStinkyFood();
                if (cat.hungerLevel <= 3)
                {
                    _levelOfFilth += 2;
                }
                else if (cat.hungerLevel >= 8)
                {
                    _levelOfFilth += 3;
                }
                else
                {
                    Console.WriteLine("That cat really likes you. No doubt about it.");
                }
            }
        }
        public void Scrub()
        {
            if (LevelOfFilth == 0)
            {
                Console.WriteLine("You don't need a shower. You're as fresh as they come!");
            }
            else
            {              
                _levelOfFilth -= 5;
                if (_levelOfFilth < 0)
                    _levelOfFilth = 0;                
                Console.WriteLine("Leviticus said: \"Cleanliness is next to godliness\"! That's true for both cat and owner.\nThat said, you should check on that cat.");
            }            
        }
    }
}