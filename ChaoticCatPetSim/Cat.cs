using System;

namespace ChaoticCatPetSim
{
    public class Cat
    {
        private int _hungerLevel;
        private int _livesLived;

        public string Name { get; set; }
        public int Age { get; set; }
        public string Owner { get; set; }
        public int hungerLevel
        {
            get { return _hungerLevel; }
        }
        public int LivesRemaining  
        {
            get { return 9 - _livesLived; }
        }
        public Cat(string name, int age, string owner)
        {
            Name = name;
            Age = age;
            Owner = owner;
            _hungerLevel = 5;
            _livesLived = 0;
        }
        public void MakeCatSound()
        {
            Console.WriteLine("...prrrrrr, moaw..? No!? Meeeeaaahwo");
        }
        public void EatStinkyFood()
        {
            if (_hungerLevel <= 3)
            {
                Console.WriteLine($"Oh, yeah,{Name}, that's a cute way to thank me. \nNow I'll have to throw this stinky food in the bin.");
            }
            else if (_hungerLevel >= 8)
            {
                Console.WriteLine($"No! Bad kitty! Kitty, NooOO! Kitty... No, godda.... m, no, let go of the couch... \nHmpf, someone's hangry, huh!? I need to monitor your Hunger Level better. But first, a shower!");
            }
            else
                Console.WriteLine("Pheeew, that was better than close. It was perfect timing.");
        }
        public void PassTime()
        {
            _hungerLevel++;
        }
        public void IncreaseHunger(int amount)
        {
            _hungerLevel += amount;
            if (_hungerLevel > 10)
                _hungerLevel = 10;  // Cap at 10, can't go higher
        }
    }
}