using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CSPS.Data.CSV;

public class ShopData
{
    public int id;
    public int type;
    public int package;
    public int priceType;
    public double priceValue;
    public PurchaseLimitType purchaseLimit;
    public int purchaseCount;
    public bool sendMail;

    public static PurchaseLimitType LimitFromNumber(int number)
    {
        switch(number)
        {
            case 1:
            case 101:
            case 102:
                return PurchaseLimitType.ACCOUNT;
            case 2:
            case 6:
                return PurchaseLimitType.WEEKLY;
            case 3:
            case 100:
            case 7:
                return PurchaseLimitType.MONTHLY;
            case 4:
            case 8:
                return PurchaseLimitType.DAILY;
            case 5:
                return PurchaseLimitType.WEEKLY_4;
            default:
                return PurchaseLimitType.NONE;
        }
    }
}

public enum PurchaseLimitType
{
    NONE,
    ACCOUNT,
    WEEKLY,
    MONTHLY,
    DAILY,
    WEEKLY_4
}