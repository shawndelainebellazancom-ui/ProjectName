namespace ProjectName.Application.Mappings
{
    public interface IDestination<TSource>
    {
        void FromSource(TSource source);
    }

    public interface ISource<TDestination>
    {
        TDestination ToDestination();
    }
}
