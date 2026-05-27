public interface IFire
{
    FireType Type { get; }
    bool IsExtinguished { get; }
    void Extinguish();
}