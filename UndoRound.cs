using System.Collections.Generic;

[System.Serializable]
public class UndoRound
{
    public int pHP;
    public int cHP;
    public List<string> pQ;   // žaidėjo kombo eilė
    public List<string> cQ;   // CPU kombo eilė
    public int round;         // kelintas round’as
}
