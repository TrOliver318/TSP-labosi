namespace TSP_LAB1.Exceptions
{
    public class DuplicateCategorySlugException : Exception
    {
        public DuplicateCategorySlugException(string slug)
        : base($"Category with slug '{slug}' already exists.")
        {
        }
    }
}
