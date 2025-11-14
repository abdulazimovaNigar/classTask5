using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
/*
  Interface tapşırığı

IPayment adlı interface yarat. 
İçində iki metod olsun: Pay(amount) və GetPaymentInfo(). 
Bu interfeysi CardPayment və CashPayment adlı iki sinifdə tətbiq et. 
Əsas metodda bu obyektləri bir listə yığıb hər birinin Pay və GetPaymentInfo metodlarını çağır.

 */
namespace classtask5
{
    public interface IPayment
    {
        void Pay(double amount) { }
        string GetPaymentInfo();
    }
}
