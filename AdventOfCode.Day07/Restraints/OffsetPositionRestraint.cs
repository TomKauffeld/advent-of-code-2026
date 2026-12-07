namespace AdventOfCode.Day07.Restraints
{
    public class OffsetPositionRestraint : PositionRestraint
    {
        public OffsetPositionRestraint(string name, string reference, int offsetX, int offsetY) : base(name)
        {
            Reference = reference;
            OffsetX = offsetX;
            OffsetY = offsetY;
        }
        
        public int OffsetX { get; set; }
        public int OffsetY { get; set; }
        public string Reference { get; set; }

        public override string ToString()
        {
            return $"{Name} is {OffsetX:+0;-0;+0},{OffsetY:+0;-0;+0} from {Reference}";
        }
    }
}
