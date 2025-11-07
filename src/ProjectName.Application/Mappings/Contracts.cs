namespace ProjectName.Application.Mappings
{
    public interface IDestination<TSource>
    {
        void FromSource(TSource source);
    }

    public interface ISource<TDestination>
    {
        TDestination ToDestination();

        // NEW: Allow DTOs to update existing entities
    }
}
