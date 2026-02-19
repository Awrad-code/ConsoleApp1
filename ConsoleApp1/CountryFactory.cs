using System;
namespace AirlineSystem
{
    
    public static class CountryFactory
    {
        //Factory method to create country object based on user choice
        public static Country Create(int choice)
        {
        // Switch expression, arrow operator (=>) for concise country selection
            return choice switch
            {
                1 => new Jordan(),
                2 => new UAE(),
                3 => new Bahrain(),
                4 => new Iraq(),
                5 => new Kuwait(),
                6 => new Lebanon(),
                7 => new SaudiArabia(),
                8 => new Oman(),
                9 => new Palestine(),
                10 => new Syria(),
                11 => new Qatar(),
                12 => new Yemen(),
                13 => new Comoros(),
                14 => new Djibouti(),
                15 => new Sudan(),
                16 => new Somalia(),
                17 => new Morocco(),
                18 => new Mauritania(),
                19 => new Tunisia(),
                20 => new Libya(),
                21 => new Algeria(),
                _ => null
            };
        }
    }
}