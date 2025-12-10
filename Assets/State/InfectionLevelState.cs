using System;

[Serializable]
    public class InfectionLevelState
    {
        public int[] Traits = { 0, 0, 0 };
        public int GetTotal()
        {
            int total = 0;
            for (int i = 0; i < Traits.Length; i++)
            {
                total += Traits[i];
            }

            return total;
        }
    }