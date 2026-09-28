using System;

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
    public Type WorkerType { get; set;} = Type.Default;
    public enum Rarity
    {
        Common,
        Uncommon,
        Rare,
        Epic,
        Legendary

    }

    public Rarity WorkerRarity { get; set; }  = Rarity.Common;
    double moneyprod;
    double sellvalue;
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


}
