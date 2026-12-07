namespace AdventOfCode.Day07.Restraints
{
    public abstract class PositionRestraint
    {
        protected PositionRestraint(string name)
        {
            Name = name;
        }

        public string Name { get; set; }
    }
    
}
