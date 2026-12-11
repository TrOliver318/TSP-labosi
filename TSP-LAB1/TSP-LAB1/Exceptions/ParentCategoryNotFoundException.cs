namespace TSP_LAB1.Exceptions
{
    public class ParentCategoryNotFoundException : Exception
    {
        public ParentCategoryNotFoundException(int parentCategoryId)
            : base($"Parent category with ID {parentCategoryId} does not exist.")
        {
        }
    }
}
