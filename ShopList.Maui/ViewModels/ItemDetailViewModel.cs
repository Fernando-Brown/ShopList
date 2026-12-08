using CommunityToolkit.Mvvm.ComponentModel;
using ShopList.Maui.Models;

namespace ShopList.Maui.ViewModels
{
    public partial class ItemDetailViewModel : ObservableObject, IQueryAttributable
    {
        [ObservableProperty]
        private ShopListItem _item;

        public void ApplyQueryAttributes(IDictionary<string, object> query)
        {
            if (query.TryGetValue("Item", out var item))
            {
                Item = (ShopListItem) item;
            }
        }
    }
}
