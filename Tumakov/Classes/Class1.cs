using System;
using Enums;

namespace Classes
{
    class ShetBank
    {
        private static long nomer2 = 10000000;
        private long nomerInd;
        private decimal balans;
        private Bank shet;

        public ShetBank(decimal balans, Bank shet)
        {
            Balans = balans;
            Shet = shet;
            NomerUnik();
        }
        public decimal Perevod(ShetBank shet, decimal summa)
        {
            if (summa <= shet.balans)
            {
                shet.Zabiranie(summa);
                balans += summa;
                return balans;
            }
            else
            {
                Console.WriteLine("Недостаточно средств");
                return balans;
            }

        }
        public decimal Vlojenie(decimal vnesti)
        {
            Balans += vnesti;
            return Balans;
        }
        public decimal Zabiranie(decimal vziat)
        {
            if (vziat > balans)
            {
                Console.WriteLine("Много хочешь, мало имеешь");
                return balans;
            }
            else
            {
                Balans -= vziat;
                return Balans;
            }
        }
        public long NomerUnik()
        {
            nomerInd = nomer2;
            nomer2++;
            return nomerInd;
        }
        public decimal Balans
        {
            get { return balans; }
            set { balans = value; }
        }
        public Bank Shet
        {
            get { return shet; }
            set { shet = value; }
        }
        public void print()
        {
            Console.WriteLine($"Номер счета: {nomerInd}");
            Console.WriteLine($"Баланс: {balans}");
            Console.WriteLine($"Тип счета: {shet}");
        }
    }
}
