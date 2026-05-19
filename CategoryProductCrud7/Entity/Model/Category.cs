namespace CategoryProductCrud7.Entity.Model
{
    public class Category : BaseEntity
    {
        public string Name { get; set; }
         
        public string Description { get; set; }

            public ICollection<Product>? Products { get; set; }

    }
}
