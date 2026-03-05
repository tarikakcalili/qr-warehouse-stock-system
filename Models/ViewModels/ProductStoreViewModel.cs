using System.Collections.Generic;

namespace Ben.Models.ViewModels
{
    public class ProductStoreViewModel
    {
        public Product Product { get; set; }
        public List<Section> Sections { get; set; }
    }
}
