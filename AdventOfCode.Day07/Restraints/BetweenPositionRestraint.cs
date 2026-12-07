namespace AdventOfCode.Day07.Restraints
{
    public class BetweenPositionRestraint : PositionRestraint
    {
        public BetweenPositionRestraint(string name, string other1, string other2) : base(name)
        {
            Other1 = other1;
            Other2 = other2;
        }
        
        public string Other1 { get; set; }
        public string Other2 { get; set; }

        public override string ToString()
        {
            return $"{Name} is between {Other1} and {Other2}";
        }
    }
}
