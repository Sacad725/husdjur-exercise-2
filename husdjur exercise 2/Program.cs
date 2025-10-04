namespace husdjur_exercise_2
{
    internal class Program
    {
        //        Skapa en klass Pet med Name, AnimalType (t.ex.hund / katt / kanin), och FavoriteFood.
        //Metod ReadInfo() frågar användaren om dessa värden.
       //Metod Introduce() skriver ut:
        //“Jag heter Fido, jag är en hund och jag älskar köttbullar!”
        static void Main(string[] args) 
        {

            // vi skapar objekt av pet klassen för att låta användaren mata sin svar
            Pet pet1 = new Pet();
            pet1.ReadInfo();
            pet1.Introduce();
            
        }
    }
}
