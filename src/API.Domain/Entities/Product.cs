namespace API.Domain.Entities;

public interface IProductBuilder
{
    IProductBuilder Id(Guid _id);
    IProductBuilder Name(string _name);
    IProductBuilder Categories(List<string> _categories);
    IProductBuilder Description(string _description);
    IProductBuilder Price(decimal _price);

    Product GetProduct();

}

public class Product
{
    public Guid Id { get; private set; }
    public string Name { get; private set; } = default!;
    public List<string> Categories { get; private set; } = [];
    public string Description { get; private set; } = default!;
    public decimal Price { get; private set; }

    private Product() { }

    public class ProductBuilder : IProductBuilder
    {
        private Product _product = new();

        public IProductBuilder Id(Guid _id)
        {
            if (_id == Guid.Empty)
                throw new ArgumentException("Id cannot be empty.", nameof(_id));

            _product.Id = _id;
            return this;
        }

        public IProductBuilder Name(string _name)
        {
            if (string.IsNullOrWhiteSpace(_name))
                throw new ArgumentException("Name cannot be null or empty.", nameof(_name));

            _product.Name = _name;
            return this;
        }

        public IProductBuilder Categories(List<string> _categories)
        {
            if (_categories is null || _categories.Count == 0)
                throw new ArgumentException("Categories cannot be null or empty.", nameof(_categories));

            _product.Categories = _categories;
            return this;
        }

        public IProductBuilder Description(string _description)
        {
            if (string.IsNullOrWhiteSpace(_description))
                throw new ArgumentException("Description cannot be null or empty.", nameof(_description));

            _product.Description = _description;
            return this;
        }

        public IProductBuilder Price(decimal _price)
        {
            if (_price < 0)
                throw new ArgumentOutOfRangeException(nameof(_price), "Price cannot be negative.");

            _product.Price = _price;
            return this;
        }


        public Product GetProduct()
        {
            if (_product.Id == Guid.Empty)
                throw new InvalidOperationException("Id must be set before building a Product.");
            if (string.IsNullOrWhiteSpace(_product.Name))
                throw new InvalidOperationException("Name must be set before building a Product.");
            if (string.IsNullOrWhiteSpace(_product.Description))
                throw new InvalidOperationException("Description must be set before building a Product.");
            if (_product.Categories.Count == 0)
                throw new InvalidOperationException("Categories must be set before building a Product.");

            return _product;
        }
    }
}