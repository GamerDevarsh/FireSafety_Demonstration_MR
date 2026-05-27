public interface IExtinguisher
{
    ExtinguisherType Type { get; }
    bool CanExtinguish(FireType fireType);
}