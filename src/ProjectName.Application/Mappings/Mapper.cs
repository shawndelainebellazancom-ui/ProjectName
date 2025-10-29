namespace ProjectName.Application.Mappings
{
    public static class Mapper
    {
        public static TDestination Map<TSource, TDestination>(TSource source)
            where TDestination : IDestination<TSource>, new()
        {
            var dest = new TDestination();
            dest.FromSource(source);
            return dest;
        }

        public static TSource MapBack<TSource, TDestination>(TDestination dest)
            where TDestination : ISource<TSource>
        {
            return dest.ToDestination();
        }
    }
}
