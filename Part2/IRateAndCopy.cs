namespace Part2
{
    public interface IRateAndCopy
    {
        double Rating { get; }
        object DeepCopy();
    }
}
