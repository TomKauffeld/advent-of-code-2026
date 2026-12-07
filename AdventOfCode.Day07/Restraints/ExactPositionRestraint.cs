namespace AdventOfCode.Day07.Restraints
{
    public class ExactPositionRestraint : PositionRestraint
    {
        public ExactPositionRestraint(string name, int x, int y) : base(name)
        {
            X = x;
            Y = y;
        }
        
        public int X { get; set; }
        public int Y { get; set; }

        public override string ToString()
        {
            return $"{Name} is at {X},{Y}";
        }
    }
}
