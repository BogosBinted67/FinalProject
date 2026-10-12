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
            Image sprite;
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
                        return sprite = Properties.Resources.rare_default;
                    }
                    else if (workertype == Type.Propeller)
                    {
                        return sprite = Properties.Resources.rare_propeller;
                    }
                    else if (workertype == Type.Farmer)
                    {
                        return sprite = Properties.Resources.rare_farmer;
                    }
                    else if (workertype == Type.Racer)
                    {
                        return sprite = Properties.Resources.rare_racer;
                    }
                    else if (workertype == Type.Spy)
                    {
                        return sprite = Properties.Resources.rare_spy;
                    }
                    else if (workertype == Type.Pop)
                    {
                        return sprite = Properties.Resources.rare_pop;
                    }
                    else if (workertype == Type.King)
                    {
                        return sprite = Properties.Resources.rare_king;
                    }
                    break;
                case Rarity.Epic:
                    if (workertype == Type.Default)
                    {
                        return sprite = Properties.Resources.epic_default;
                    }
                    else if (workertype == Type.Propeller)
                    {
                        return sprite = Properties.Resources.epic_propeller;
                    }
                    else if (workertype == Type.Farmer)
                    {
                        return sprite = Properties.Resources.epic_farmer;
                    }
                    else if (workertype == Type.Racer)
                    {
                        return sprite = Properties.Resources.epic_racer;
                    }
                    else if (workertype == Type.Spy)
                    {
                        return sprite = Properties.Resources.epic_spy;
                    }
                    else if (workertype == Type.Pop)
                    {
                        return sprite = Properties.Resources.epic_pop;
                    }
                    else if (workertype == Type.King)
                    {
                        return sprite = Properties.Resources.epic_king;
                    }
                    break;
                case Rarity.Legendary:
                    if (workertype == Type.Default)
                    {
                        return sprite = Properties.Resources.legendary_default;
                    }
                    else if (workertype == Type.Propeller)
                    {
                        return sprite = Properties.Resources.legendary_propeller;
                    }
                    else if (workertype == Type.Farmer)
                    {
                        return sprite = Properties.Resources.legendary_farmer;
                    }
                    else if (workertype == Type.Racer)
                    {
                        return sprite = Properties.Resources.legendary_racer;
                    }
                    else if (workertype == Type.Spy)
                    {
                        return sprite = Properties.Resources.legendary_spy;
                    }
                    else if (workertype == Type.Pop)
                    {
                        return sprite = Properties.Resources.legendary_pop;
                    }
                    else if (workertype == Type.King)
                    {
                        return sprite = Properties.Resources.legendary_king;
                    }
                    break;

            }
        }
    }


}
