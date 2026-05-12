using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http.Headers;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp1
{
    public class muzeum
    {
        public string name {get; set;}
        public string city{get; set;}
        public string address { get; set; }
        public int price{get; set;}
        public double rating{get; set;}
        public string type {get; set;}


    }
    internal class model 
    {
        
        public List<muzeum> muzea = new();
        public model() 
        {
            Imporst(); 
        }
        private void Imporst() 
        {
            File.ReadAllLines("muzeumok.txt").Skip(1).Select(x => x.Split(";")).Select( x => new muzeum {
                name = x[0],
                city = x[1],
                address = x[2],
                price = int.Parse(x[3]),
                rating = double.Parse(x[4]),
                type = x[5]
            }).ToList();
        }
        // Készíts egy külön Model.cs file-t!
        // Ebben legyen egy struct, amely a txt fájl egy sorát reprezentálja:
        //
        // mezők: muzeumNeve, varos, cim, ar, ertekeles, tipus
        //
        // A Model osztály konstruktorában olvasd be a txt fájl adatait egy listába!

        // 1. Olvasd be a txt fájlt!
        // A beolvasást végző függvényt a Model osztály konstruktorából hívd meg!



        // 2. Írj egy függvényt, amely paraméterként megkap egy karaktert,
        // és visszaadja azoknak a múzeumoknak a nevét,
        // amelyek neve ezzel a karakterrel kezdődik!
        public List<string> MuseumsStartingWith(char c) 
        {
            return muzea.Where(x => x.name.StartsWith(c)).Select(x => x.name).ToList();
        }


        // 3. Határozd meg azt a múzeumot, amelynek a legalacsonyabb az értékelése!
        public muzeum LowestRating() 
        {
            return muzea.OrderBy(x => x.rating).First();
        }


        // 4. Írj egy függvényt, amely paraméterként megkap egy típus nevet,
        // és visszaadja az ehhez a típushoz tartozó legmagasabb értékelést!
        public double HighestRatingByType(string type) 
        {
            return muzea.Where(x => x.type == type).Max(x => x.rating);
        }

        // 5. Add meg a múzeumok átlagos értékelését!
        public double averageRating() 
        {
            return muzea.Average(x => x.rating);
        }

        // 6. Írj egy függvényt, amely paraméterként megkap egy város nevét,
        // és visszaadja, hány múzeum található ebben a városban!
        public int countmuseumincity(string city) 
        {
            return muzea.Where(x => x.city == city).Count();

        }

        // 7. Írj egy függvényt, amely paraméterként megkap egy értékelést,
        // és visszaadja azoknak a múzeumoknak a nevét,
        // amelyek értékelése pontosan megegyezik ezzel!
        public List<string> MuseumsWithExactRating(double rating) 
        {
           return muzea.Where(x => x.rating == rating).Select(x => x.name).ToList();
        }
        // 8. Számold meg, hány múzeum értékelése van 3,6 felett!
        public int stuff8 () 
        {
            return muzea.Where(x => x.rating > 3.6).Count();
        }
        // 9. Írj egy függvényt, amely paraméterként megkap egy típus nevet
        // és egy maximum értékelést,
        // majd visszaadja azokat a múzeumokat,
        // amelyek ebbe a típusba tartoznak ÉS az értékelésük ez alatt van!
        public List<string> stuff9(string type, double ertekeles) 
        {
            return muzea.Where(x => x.type == type && x.rating < ertekeles).Select(x => x.name).ToList();
        }

        // 10. Írj egy függvényt, amely paraméterként megkap egy városnév-részletet,
        // és visszaadja az ott található múzeumok neveit!
        public List<string> stuff10(string city) 
        {
            return muzea.Where(x=> x.city == city).Select(x => x.name).ToList();
        }


        // 11. Írj egy függvényt, amely paraméterként megkap egy minimum értékelést,
        // és visszaadja, hány múzeum ér el legalább ekkora értéket!
        public int stuff11(double minertek)
        {
            return muzea.Where(x => x.rating >= minertek).Count();
        }
        // 12. Írj egy függvényt, amely paraméterként megkap egy múzeum nevet,
        // és visszaadja az adott múzeum típusát!
        public List<string> stuff12(string muzeum)
        {
            return muzea.Where(x => x.name == muzeum).Select(x=>x.type).ToList();
        }

        // 13. Írj egy függvényt, amely paraméterként megkap
        // egy minimum és egy maximum értékelést,
        // és visszaadja az ezek közé eső értékelésű múzeumok neveit!
        public List<string> stuff13(double min, double max)
        {
            return muzea.Where(x => x.rating >min && x.rating<max).Select(x=> x.name).ToList();
        }
        // 14. Írj egy függvényt, amely paraméterként megkap egy típus nevet,
        // és visszaadja az ehhez a típushoz tartozó múzeumok neveit!
        public List<string> stuff14(string type)
        {
            return muzea.Where(x => x.type == type).Select(x => x.name).ToList();
        }
        // 15. Írj egy függvényt, amely paraméterként megkap
        // egy minimum névhosszt (karakterben),
        // és visszaadja azokat a múzeumokat,
        // amelyek neve hosszabb ennél!
        public List<string> stuff15(int minnvehos)
        {
            return muzea.Where(x => x.name.Count()> minnvehos).Select(x => x.name).ToList();
        }

        // 16. Írj egy függvényt, amely paraméterként megkap egy város nevet
        // és egy minimum értékelést,
        // majd visszaadja azokat a múzeumokat,
        // amelyek az adott városban vannak ÉS elérik a megadott értékelést!
        public List<string> stuff16(double min,string varos)
        {
            return muzea.Where(x => x.type == varos && x.rating >= min).Select(x => x.name).ToList();
        }
        // 17. Írj egy függvényt, amely paraméterként megkap egy számot
        // (hogy hány szóból áll a múzeum neve),
        // és visszaadja azokat a múzeumokat,
        // amelyek neve ennyi szóból áll!
        public List<string> stuff17(int szam)
        {
            return muzea.Where(x => x.name.Split(" ").Length ==szam).Select(x => x.name).ToList();
        }

        // 18. Írj egy függvényt, amely paraméterként megkap egy típus nevet
        // és egy minimum értékelést,
        // majd visszaadja az ehhez a típushoz tartozó,
        // és a megadott értékelést elérő múzeumok neveit!
        public List<string> stuff18(double min,string type)
        {
            return muzea.Where(x => x.rating >= min && x.type == type).Select(x => x.name).ToList();
        }
        // 19. Írj egy függvényt, amely paraméterként megkap egy város nevét,
        // és visszaadja az ott található múzeumok átlagos értékelését!
        public double stuff19(string city)
        {
            return muzea.Where(x => x.city == city).Average(x=>x.rating);
        }
        // 20. Írj egy függvényt, amely paraméterként megkap egy minimum értékelést,
        // és visszaadja, hány múzeum értékelése nagyobb ennél!
        public int stuff20(double min)
        {
            return muzea.Where(x => x.rating > min).Count();
        }
        // 21. Írj egy függvényt, amely paraméterként megkap
        // egy típus nevet és egy minimum névhosszt,
        // majd visszaadja azokat a múzeumokat,
        // amelyek ebbe a típusba tartoznak ÉS a nevük hosszabb a megadottnál!
        public List<string> stuff21(int minnevhosz, string type)
        {
            return muzea.Where(x => x.type == type && x.name.Count() > minnevhosz).Select(x => x.name).ToList();
        }
        // 22. Írj egy függvényt, amely paraméterként megkap egy típus nevet,
        // és visszaadja az ehhez a típushoz tartozó múzeumok átlagértékelését!
        public double stuff22(string type)
        {
            return muzea.Where(x => x.type == type ).Average(x=>x.rating);
        }

    }

}
