namespace OOPSession01.Struct
{
    internal struct Coin
    {
        public int Value;
        public string Currency;

        public Coin(int value, string currency)
        {
            Value = value;
            Currency = currency;
        }

        public Coin(int value)
        {
            Value = value;
            Currency = "LE";
        }

        public override string ToString()
        {
            return $"{Value} {Currency}";
        }

    }
}
