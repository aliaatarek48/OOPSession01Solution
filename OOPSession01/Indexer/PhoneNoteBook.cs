namespace OOPSession01.Indexer
{
    internal struct PhoneNoteBook
    {
        #region Attributes
        private string[]? Names; // 4 Bytes
        private int[]? Numbers; // 4 bytes
                                //private int size; // 4 bytes
        #endregion

        public int Size { get; }

        #region Constructor 
        public PhoneNoteBook(int _size)
        {
            Size = _size;
            Names = new string[Size];
            Numbers = new int[Size];
        }
        #endregion

        #region Methods 

        public void AddNewPerson(int Position, string Name, int Number)
        {
            if (Names is not null && Numbers is not null)
            {
                if (Position < Size)
                {
                    Names[Position] = Name;
                    Numbers[Position] = Number;
                }
            }
        }
        #endregion

        #region Getter Setter 
        // Getter 
        public int GetPersonNumber(string name)
        {
            if (Names is not null && Numbers is not null)
            {
                for (int i = 0; i < Names.Length; i++)
                {
                    if (Names[i] == name)
                        return Numbers[i];
                }
            }
            return -1;
        }


        // Setter 
        public void SetPersonNumber(string name, int newNumber)
        {
            if (Numbers is not null && Names is not null)
            {
                for (int i = 0; i < Names.Length; i++)
                {
                    if (Names[i] == name)
                    {
                        Numbers[i] = newNumber;
                        return;
                    }
                }

            }
        }


        #endregion

        #region Indexer
        // Note["Samy"] = 1000;
        // Note["Samy"]


        public int this[string name]
        {
            get
            {
                if (Names is not null && Numbers is not null)
                    for (int i = 0; i < Names.Length; i++)
                        if (Names[i] == name)
                            return Numbers[i];
                return -1;
            }
            set
            {
                if (Numbers is not null && Names is not null)
                    for (int i = 0; i < Names.Length; i++)
                        if (Names[i] == name)
                        {
                            Numbers[i] = value;
                            return;
                        }
            }
        }

        public string this[int index]
        {

            get
            {
                if (Names is not null && Numbers is not null)
                {
                    return $"{index + 1} :: {Names[index]} :: {Numbers[index]}";
                }
                return "";
            }
        }
        #endregion
    }
}
