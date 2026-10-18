namespace FinalProject
{
    using System;
    using System.Windows.Forms;
    using System.Collections.Generic;
    using System.ComponentModel;
    using System.Data;
    using System.Drawing;
    using System.Text;
    using static System.Drawing.Image;
    public class Worker
    {
        double defMoney = 100.00;
        double proMoney = 500.00;
        double farMoney = 1000.00;
        double racMoney = 5000.00;
        double popMoney = 10000.00;
        double spyMoney = 50000.00;
        double kinMoney = 100000.00;

        double cMult = 1;
        double unMult = 2;
        double rMult = 3;
        double eMult = 4;
        double lMult = 5;
        double fraction = 5.7;
        public enum Type
        {
            Default,
            Propeller,
            Farmer,
            Racer,
            Pop,
            Spy,
            King,
        }
        public Type WorkerType { get; set; } = Type.Default;
        public enum Rarity
        {
            Common,
            Uncommon,
            Rare,
            Epic,
            Legendary

        }

        public Rarity WorkerRarity { get; set; } = Rarity.Common;
        double moneyprod;
        double sellvalue;

        double cost;
        bool[] collected = new bool[35];
        Image workersprite;

        public Worker(Type type, Rarity rarity)
        {
            this.WorkerType = type;
            this.WorkerRarity = rarity;
        }
        
        public double MoneyProd
        {
            get
            {
                moneyprod = CalculateMoney(WorkerType, WorkerRarity);
                return moneyprod;
            }
        }
        public double SellValue
        {
            get
            {
                sellvalue = CalculateMoney(WorkerType, WorkerRarity) / fraction;
                return sellvalue;
            }
        }
        public double Cost
        {
            get
            {
                cost = CalculateMoney(WorkerType, WorkerRarity) * 1.2;
                return cost;
            }
        }
        public bool[] Collected
        {
            get
            {
                int i = GetCollected(WorkerType, WorkerRarity);
                collected[i] = true;
                return collected;
            }
        }
        

        public Image WorkerSprite
        {
            get
            {
                workersprite = GetSprite(WorkerType, WorkerRarity);
                return workersprite;
            }
        }

        private double CalculateMoney(Type workertype, Rarity workerrarity)
        {
            double money = 0;

            switch (workertype)
            {
                case Type.Default:
                    money = defMoney;
                    break;
                case Type.Propeller:
                    money = proMoney;
                    break;
                case Type.Farmer:
                    money = farMoney;
                    break;
                case Type.Racer:
                    money = racMoney;
                    break;
                case Type.Pop:
                    money = popMoney;
                    break;
                case Type.Spy:
                    money = spyMoney;
                    break;
                case Type.King:
                    money = kinMoney;
                    break;

            }
            double mult = 0;
            switch (workerrarity)
            {
                case Rarity.Common:
                    mult = cMult;
                    break;
                case Rarity.Uncommon:
                    mult = unMult;
                    break;
                case Rarity.Rare:
                    mult = rMult;
                    break;
                case Rarity.Epic:
                    mult = eMult;
                    break;
                case Rarity.Legendary:
                    mult = lMult;
                    break;

            }
            double calc = 1 + (money * mult);

            return calc;

        }
        private Image GetSprite(Type workertype, Rarity workerrarity)
        {
            Image sprite = Properties.Resources.common_default;
            switch (workerrarity)
            {
                case Rarity.Common:
                    if (workertype == Type.Default)
                    {
                        return sprite = Properties.Resources.common_default;
                    }
                    else if (workertype == Type.Propeller)
                    {
                        return sprite = Properties.Resources.common_propeller;
                    }
                    else if (workertype == Type.Farmer)
                    {
                        return sprite = Properties.Resources.common_farmer;
                    }
                    else if (workertype == Type.Racer)
                    {
                        return sprite = Properties.Resources.common_racer;
                    }
                    else if (workertype == Type.Spy)
                    {
                        return sprite = Properties.Resources.common_spy;
                    }
                    else if (workertype == Type.Pop)
                    {
                        return sprite = Properties.Resources.common_pop;
                    }
                    else if (workertype == Type.King)
                    {
                        return sprite = Properties.Resources.common_king;
                    }
                    break;
                case Rarity.Uncommon:
                    if (workertype == Type.Default)
                    {
                        return sprite = Properties.Resources.uncommon_default;
                    }
                    else if (workertype == Type.Propeller)
                    {
                        return sprite = Properties.Resources.uncommon_propeller;
                    }
                    else if (workertype == Type.Farmer)
                    {
                        return sprite = Properties.Resources.uncommon_farmer;
                    }
                    else if (workertype == Type.Racer)
                    {
                        return sprite = Properties.Resources.uncommon_racer;
                    }
                    else if (workertype == Type.Spy)
                    {
                        return sprite = Properties.Resources.uncommon_spy;
                    }
                    else if (workertype == Type.Pop)
                    {
                        return sprite = Properties.Resources.uncommon_pop;
                    }
                    else if (workertype == Type.King)
                    {
                        return sprite = Properties.Resources.uncommon_king;
                    }
                    break;
                case Rarity.Rare:
                    if (workertype == Type.Default)
                    {
                         sprite = Properties.Resources.rare_default;
                    }
                    else if (workertype == Type.Propeller)
                    {
                         sprite = Properties.Resources.rare_propeller;
                    }
                    else if (workertype == Type.Farmer)
                    {
                         sprite = Properties.Resources.rare_farmer;
                    }
                    else if (workertype == Type.Racer)
                    {
                         sprite = Properties.Resources.rare_racer;
                    }
                    else if (workertype == Type.Spy)
                    {
                         sprite = Properties.Resources.rare_spy;
                    }
                    else if (workertype == Type.Pop)
                    {
                         sprite = Properties.Resources.rare_pop;
                    }
                    else if (workertype == Type.King)
                    {
                         sprite = Properties.Resources.rare_king;
                    }
                    break;
                case Rarity.Epic:
                    if (workertype == Type.Default)
                    {
                         sprite = Properties.Resources.epic_default;
                    }
                    else if (workertype == Type.Propeller)
                    {
                         sprite = Properties.Resources.epic_propeller;
                    }
                    else if (workertype == Type.Farmer)
                    {
                         sprite = Properties.Resources.epic_farmer;
                    }
                    else if (workertype == Type.Racer)
                    {
                         sprite = Properties.Resources.epic_racer;
                    }
                    else if (workertype == Type.Spy)
                    {
                         sprite = Properties.Resources.epic_spy;
                    }
                    else if (workertype == Type.Pop)
                    {
                         sprite = Properties.Resources.epic_pop;
                    }
                    else if (workertype == Type.King)
                    {
                         sprite = Properties.Resources.epic_king;
                    }
                    break;
                case Rarity.Legendary:
                    if (workertype == Type.Default)
                    {
                         sprite = Properties.Resources.legendary_default;
                    }
                    else if (workertype == Type.Propeller)
                    {
                         sprite = Properties.Resources.legendary_propeller;
                    }
                    else if (workertype == Type.Farmer)
                    {
                         sprite = Properties.Resources.legendary_farmer;
                    }
                    else if (workertype == Type.Racer)
                    {
                         sprite = Properties.Resources.legendary_racer;
                    }
                    else if (workertype == Type.Spy)
                    {
                        sprite = Properties.Resources.legendary_spy;
                    }
                    else if (workertype == Type.Pop)
                    {
                        sprite = Properties.Resources.legendary_pop;
                    }
                    else if (workertype == Type.King)
                    {
                        sprite = Properties.Resources.legendary_king;
                    }
                    break;
                    
            }
            return sprite;
        }
        private static int GetCollected(Type workertype, Rarity workerrarity)
        {
            int workerIndex = 0;
            switch (workerrarity)
            {
                case Rarity.Common:
                    if (workertype == Type.Default)
                    {
                        workerIndex = 0; 
                    }
                    else if (workertype == Type.Propeller)
                    {
                        return workerIndex = 1;
                    }
                    else if (workertype == Type.Farmer)
                    {
                        return workerIndex = 2;
                    }
                    else if (workertype == Type.Racer)
                    {
                        return workerIndex = 3;
                    }
                    else if (workertype == Type.Spy)
                    {
                        return workerIndex = 4;
                    }
                    else if (workertype == Type.Pop)
                    {
                        return workerIndex = 5;
                    }
                    else if (workertype == Type.King)
                    {
                        return workerIndex = 6;
                    }
                    break;
                case Rarity.Uncommon:
                    if (workertype == Type.Default)
                    {
                        return workerIndex = 7;
                    }
                    else if (workertype == Type.Propeller)
                    {
                        return workerIndex = 8;
                    }
                    else if (workertype == Type.Farmer)
                    {
                        return workerIndex = 9;
                    }
                    else if (workertype == Type.Racer)
                    {
                        return workerIndex = 10;
                    }
                    else if (workertype == Type.Spy)
                    {
                        return workerIndex = 11;
                    }
                    else if (workertype == Type.Pop)
                    {
                        return workerIndex = 12;
                    }
                    else if (workertype == Type.King)
                    {
                        return workerIndex = 13;
                    }
                    break;
                case Rarity.Rare:
                    if (workertype == Type.Default)
                    {
                        return workerIndex = 14;
                    }
                    else if (workertype == Type.Propeller)
                    {
                        return workerIndex = 15;
                    }
                    else if (workertype == Type.Farmer)
                    {
                        return workerIndex = 16;
                    }
                    else if (workertype == Type.Racer)
                    {
                        return workerIndex = 17;
                    }
                    else if (workertype == Type.Spy)
                    {
                        return workerIndex = 18;
                    }
                    else if (workertype == Type.Pop)
                    {
                        return workerIndex = 19;
                    }
                    else if (workertype == Type.King)
                    {
                        return workerIndex = 20;
                    }
                    break;
                case Rarity.Epic:
                    if (workertype == Type.Default)
                    {
                        return workerIndex = 21;
                    }
                    else if (workertype == Type.Propeller)
                    {
                        return workerIndex = 22;
                    }
                    else if (workertype == Type.Farmer)
                    {
                        return workerIndex = 23;
                    }
                    else if (workertype == Type.Racer)
                    {
                        return workerIndex = 24;
                    }
                    else if (workertype == Type.Spy)
                    {
                        return workerIndex = 25;
                    }
                    else if (workertype == Type.Pop)
                    {
                        return workerIndex = 26;
                    }
                    else if (workertype == Type.King)
                    {
                        return workerIndex = 27;
                    }
                    break;
                case Rarity.Legendary:
                    if (workertype == Type.Default)
                    {
                        return workerIndex = 28;
                    }
                    else if (workertype == Type.Propeller)
                    {
                        return workerIndex = 29;
                    }
                    else if (workertype == Type.Farmer)
                    {
                        return workerIndex = 30;
                    }
                    else if (workertype == Type.Racer)
                    {
                        return workerIndex = 31;
                    }
                    else if (workertype == Type.Spy)
                    {
                        return workerIndex = 32;
                    }
                    else if (workertype == Type.Pop)
                    {
                        return workerIndex = 33;
                    }
                    else if (workertype == Type.King)
                    {
                        workerIndex = 34;
                    }
                    break;

            }
            return workerIndex;
        }
    }
    

}
