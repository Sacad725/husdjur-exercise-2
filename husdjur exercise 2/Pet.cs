

namespace husdjur_exercise_2
{

    // Skapat klass som heter pet som ska ha 3 attributer namn, animaltyp ,och favoritmat
    internal class Pet
    {
        public string Name;
        public string Animaltyp;
        public string Favoritfood;

        // Metod som frågar användaren dessa värde
        public void ReadInfo()
        {
            Console.WriteLine(" Vad heter din djur");
            Name = Console.ReadLine();
            Console.WriteLine(" Vilken slags djur är din husdjur");
            Animaltyp = Console.ReadLine();
            Console.WriteLine(" vad har din husdjurs favoritmat ");
            Favoritfood = Console.ReadLine();

        }

        // metod som ska skriva ut 
        public void Introduce()
        {
            Console.WriteLine($" Den heter {Name} och är animaltyp {Animaltyp} och den gillar {Favoritfood} ");
        }
    }
}
