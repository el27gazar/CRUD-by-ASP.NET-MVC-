using Microsoft.AspNetCore.Http.HttpResults;

namespace MVC_CRUD.Models
{
    public class ProductService
    {
        private readonly List<Product> _products = [];
        

        public IEnumerable<Product> AllProducts()=> _products;


        public Product GetProductByid(Guid id) => _products.FirstOrDefault(x => x.Id == id);

        public void CreatProduct(Product product)=> _products.Add(product);
     

        public Product UpdateProduct(Product product)
        {
            var item=_products.FirstOrDefault(p=>p.Id == product.Id);

            item = new Product
            {
                Id = product.Id,
                Name = product.Name,
                Price = product.Price,
            };
            return item;
        }
 

        public void DeleteProduct(Guid id)
        {
            var item= _products.FirstOrDefault(p => p.Id == id);
            if (item != null)
            {
                _products.Remove(item);
            }
            else
            {
                throw new Exception("Product not found");
            }
        }
    }
}
