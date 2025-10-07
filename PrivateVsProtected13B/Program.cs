namespace PrivateVsProtected13B
{
    internal class Program
    {
        static void Main(string[] args)
        {
            PPP demoPPP = new PPP();
            demoPPP.AnyOne();
            PPPi p = new PPPi();
            p.WhatCanICall();
            
        }
    }
    class PPP
    {
        private void OnlyMe()
        {
            Console.WriteLine("Only this class can see me!");
        }
        protected void OnlyMeAndMyChildren()
        {
            Console.WriteLine("Me and my children!");
        }
        public void AnyOne()
        {
            Console.WriteLine("Anyone even the object");
            OnlyMe();
        }
    }
    class PPPi : PPP
    {
        public void WhatCanICall()
        {
         //   OnlyMe();
            OnlyMeAndMyChildren();
            AnyOne();
        }
    }
}
