

public class ItemStack
{
    public ItemData ItemType {get; init; }
    public int Count {get; private set;}
    public Quality Quality {get;}

    public ItemStack(ItemData item, int count, Quality quality)
    {
        ItemType = item;
        Count = count;
        Quality = quality;
    }

    public ItemStack? PickHalf()
    {
        if (Count > 2)
        {
            var theHalf = Count / 2;
            Count -= theHalf;
            return new ItemStack(ItemType, theHalf, Quality);
        }
        return null;
    }

    public void Empty()
    {
        Count = 0;
    }

    public bool CanMerge(ItemStack other)
    {
        return other.ItemType.Id == ItemType.Id 
            && Quality == other.Quality;
    }

    public bool Merge(ItemStack other)
    {
        if (CanMerge(other))
        {
            Count += other.Count;
            other.Empty();
            return true;
        }
        return false;
    }

}